using System.Numerics; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>Where the scene's shaders have their camera: vertex (0) or pixel (1) constants, which slot, how many bytes in, how it is stored, and after how many passes of the scene it was there.</summary>
public readonly record struct CameraPlace(int Stage, int Slot, int Offset, bool Turned, bool AtZero, int Pass) { public bool Alike(in CameraPlace o) => this with { Pass = o.Pass } == o; public override string ToString() => $"{(Stage == 0 ? "vertex" : "pixel")} constants {Slot}+{Offset}{(Turned ? ", turned" : "")}{(AtZero ? ", from the eye" : "")}, pass {Pass + 1}"; }

/// <summary>
/// Reads back, now and then and without waiting, the constants the game's own scene shaders were given, and looks in them for the
/// camera. That settles where it stands, so that ExactCamera can hand it to our shaders, which of our choices the picture is drawn with, how depth is stored, and the upscaler's nudge.
/// It is only a check: when it finds nothing, the usual answers are used. Only one copy of 28 KB is ever in flight. Once the place is known it rests, until Again.
/// </summary>
sealed unsafe class CameraProof : IDisposable
{
    const int Slots = 14, Piece = 1024, Passes = 12; ID3D11Buffer* copy; readonly int[] lengths = new int[Slots * 2]; readonly SceneCamera[] then = new SceneCamera[CameraChoice.Choices]; bool waiting; int age, turn, thenPass, rest, alike, idle;
    public readonly CameraChoice Choice = new(); public int Taken { get; private set; } public int Found { get; private set; } /// <summary>Looks that found only last picture's camera, beside signs of a newer one. They count for nothing.</summary>
    public int Older { get; private set; } public DepthLaw? Law { get; private set; } public Vector2 RealJitter { get; private set; }
    /// <summary>Where the camera stands. Only believed when two looks taken while it turned agree: at rest last frame's camera looks the same.</summary>
    public CameraPlace? Place => alike >= 2 ? place : null; CameraPlace place;
    /// <summary>Nobody else watches, so go on looking now and then when all is known.</summary>
    public bool Keep;
    /// <summary>Nothing more to look for.</summary>
    public bool Done => copy == null || !Keep && Place is not null && Choice.Settled && Law is not null;

    public CameraProof(ID3D11Device* device)
    {
        var d = new D3D11_BUFFER_DESC { ByteWidth = Slots * 2 * Piece, Usage = D3D11_USAGE.D3D11_USAGE_STAGING, CPUAccessFlags = (uint)D3D11_CPU_ACCESS_FLAG.D3D11_CPU_ACCESS_READ }; ID3D11Buffer* b = null; if (device->CreateBuffer(&d, null, &b).SUCCEEDED) copy = b;
    }
    public void Dispose() { var b = copy; copy = null; if (b != null) b->Release(); }
    /// <summary>The camera isn't where it was: look for it once more.</summary>
    public void Again() { alike = 0; rest = 0; }
    /// <summary>What ExactCamera has read: the same knowledge, every frame.</summary>
    public void Tell(in SceneCamera real, in DepthLaw law) { RealJitter = real.Jitter; if (law.Sane) Law = law; }

    /// <summary>Call once a frame, then again each time the scene changes targets, until it says it took one. Different frames look at different passes.</summary>
    public bool Sample(ID3D11DeviceContext* c, int pass, ReadOnlySpan<SceneCamera> choices)
    {
        if (Done || waiting || pass != turn % Passes) return false; idle = 0; if (rest > 0) { rest--; return true; } if (Found > 0 && choices.Length > 1 && SceneCamera.Apart(choices[0], choices[1]) < CameraChoice.Turning) return true; /* at rest there is nothing more to learn */
        ID3D11Buffer** held = stackalloc ID3D11Buffer*[Slots]; uint* first = stackalloc uint[Slots], num = stackalloc uint[Slots]; ID3D11DeviceContext1* c1 = null; if (c->QueryInterface(TerraFX.Interop.Windows.Windows.__uuidof<ID3D11DeviceContext1>(), (void**)&c1).FAILED) c1 = null;
        for (int stage = 0; stage < 2; stage++)
        {
            for (int i = 0; i < Slots; i++) { held[i] = null; first[i] = num[i] = 0; }
            if (c1 != null) { if (stage == 0) c1->VSGetConstantBuffers1(0, Slots, held, first, num); else c1->PSGetConstantBuffers1(0, Slots, held, first, num); } else if (stage == 0) c->VSGetConstantBuffers(0, Slots, held); else c->PSGetConstantBuffers(0, Slots, held);
            for (int i = 0; i < Slots; i++)
            {
                int at = stage * Slots + i; lengths[at] = 0; var b = held[i]; if (b == null) continue; D3D11_BUFFER_DESC d; b->GetDesc(&d); uint from = first[i] * 16;
                if (from < d.ByteWidth && d.ByteWidth - from >= 64) { uint n = Math.Min(Piece, d.ByteWidth - from) & ~15u; var box = new D3D11_BOX { left = from, right = from + n, top = 0, bottom = 1, front = 0, back = 1 }; c->CopySubresourceRegion((ID3D11Resource*)copy, 0, (uint)(at * Piece), 0, 0, (ID3D11Resource*)b, 0, &box); lengths[at] = (int)n / 4; }
                b->Release();
            }
        }
        if (c1 != null) c1->Release(); choices.CopyTo(then); thenPass = pass; waiting = true; age = 0; Taken++; if (Found == 0 && Taken > 400) rest = 60; else if (Choice.Settled && (Keep || Choice.Votes > 200)) rest = 20; return true;
    }

    /// <summary>Call once a frame. Reads the copy when the graphics card is done with it.</summary>
    public void Read(ID3D11DeviceContext* c)
    {
        if (copy != null && !waiting && ++idle > 30) { idle = 0; turn++; } /* this scene hasn't so many passes */ if (copy == null || !waiting || ++age < 4) return; D3D11_MAPPED_SUBRESOURCE map; var hr = c->Map((ID3D11Resource*)copy, 0, D3D11_MAP.D3D11_MAP_READ, (uint)D3D11_MAP_FLAG.D3D11_MAP_FLAG_DO_NOT_WAIT, &map);
        if (hr.FAILED) { if (hr != DXGI.DXGI_ERROR_WAS_STILL_DRAWING || age > 600) Dispose(); return; }
        CameraHit best = default; int where = -1; float newest = 9; try
        {
            if (map.pData != null) for (int i = 0; i < lengths.Length; i++) if (lengths[i] >= 16 && CameraChoice.Find(new ReadOnlySpan<float>((byte*)map.pData + i * Piece, lengths[i]), then, out var h) && (where < 0 || CameraChoice.Better(h.Apart, h.Real, best))) { best = h; where = i; }
            if (where >= 0 && best.Apart > CameraChoice.Turning) for (int i = 0; i < lengths.Length; i++) newest = MathF.Min(newest, CameraChoice.Turn(new ReadOnlySpan<float>((byte*)map.pData + i * Piece, lengths[i]), then[0].Ahead));
        }
        finally { c->Unmap((ID3D11Resource*)copy, 0); waiting = false; }
        if (where >= 0 && best.Apart > CameraChoice.Turning && newest < .25f * Vector3.Distance(best.Real.Ahead, then[0].Ahead)) { Older++; alike = 0; turn++; return; }
        if (where < 0) { turn++; return; } // This pass had no camera in it. Look at another one next time.
        int votes = Choice.Votes; Choice.Judge(best, then); Found++; RealJitter = best.Real.Jitter; if (best.Law.Sane) Law = best.Law; if (Choice.Votes == votes) return;
        var here = new CameraPlace(where / Slots, where % Slots, best.At * 4, best.Turned, best.AtZero, thenPass); alike = alike > 0 && place.Alike(here) ? alike + 1 : 1; place = here;
    }
}
