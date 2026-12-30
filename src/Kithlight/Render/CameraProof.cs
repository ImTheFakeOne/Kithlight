using System.Numerics; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// Reads back, now and then and without waiting, the constants the game's own scene shaders were given, and looks in them for the
/// camera. That settles which of our choices the picture was drawn with, how depth is stored, and the upscaler's nudge.
/// It is only a check: when it finds nothing, the usual answers are used. Only one copy of 28 KB is ever in flight, and it stops once sure.
/// </summary>
sealed unsafe class CameraProof : IDisposable
{
    const int Slots = 14, Piece = 1024, Most = 400; ID3D11Buffer* copy; readonly int[] lengths = new int[Slots * 2]; readonly SceneCamera[] then = new SceneCamera[CameraChoice.Choices]; Vector2 nudgeThen; bool waiting; int age, turn, nudgeRight, nudgeWrong;
    public readonly CameraChoice Choice = new(); public int Taken { get; private set; } public int Found { get; private set; } public DepthLaw? Law { get; private set; } public Vector2 RealJitter { get; private set; } /// <summary>The nudge we read each frame was seen to be the one the picture was drawn with.</summary>
    public bool NudgeKnown => nudgeRight >= 3 && nudgeWrong * 5 < nudgeRight;
    public bool Done => copy == null || Taken >= Most || Choice.Settled && Law is not null;

    public CameraProof(ID3D11Device* device)
    {
        var d = new D3D11_BUFFER_DESC { ByteWidth = Slots * 2 * Piece, Usage = D3D11_USAGE.D3D11_USAGE_STAGING, CPUAccessFlags = (uint)D3D11_CPU_ACCESS_FLAG.D3D11_CPU_ACCESS_READ }; ID3D11Buffer* b = null; if (device->CreateBuffer(&d, null, &b).SUCCEEDED) copy = b;
    }
    public void Dispose() { var b = copy; copy = null; if (b != null) b->Release(); }

    /// <summary>Call once a frame, then again each time the scene changes targets, until it says it took one. Different frames look at different passes.</summary>
    public bool Sample(ID3D11DeviceContext* c, int pass, ReadOnlySpan<SceneCamera> choices, Vector2 nudge)
    {
        if (Done || waiting || pass != turn % 8) return false; ID3D11Buffer** held = stackalloc ID3D11Buffer*[Slots]; uint* first = stackalloc uint[Slots], num = stackalloc uint[Slots]; ID3D11DeviceContext1* c1 = null; if (c->QueryInterface(TerraFX.Interop.Windows.Windows.__uuidof<ID3D11DeviceContext1>(), (void**)&c1).FAILED) c1 = null;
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
        if (c1 != null) c1->Release(); choices.CopyTo(then); nudgeThen = nudge; waiting = true; age = 0; Taken++; return true;
    }

    /// <summary>Call once a frame. Reads the copy when the graphics card is done with it.</summary>
    public void Read(ID3D11DeviceContext* c)
    {
        if (copy == null || !waiting || ++age < 4) return; D3D11_MAPPED_SUBRESOURCE map; var hr = c->Map((ID3D11Resource*)copy, 0, D3D11_MAP.D3D11_MAP_READ, (uint)D3D11_MAP_FLAG.D3D11_MAP_FLAG_DO_NOT_WAIT, &map);
        if (hr.FAILED) { if (hr != DXGI.DXGI_ERROR_WAS_STILL_DRAWING || age > 600) Dispose(); return; }
        bool hit = false; if (map.pData != null) for (int i = 0; i < lengths.Length && !hit; i++) if (lengths[i] >= 16 && Choice.Search(new ReadOnlySpan<float>((byte*)map.pData + i * Piece, lengths[i]), then, out var real, out var law))
        {
            hit = true; Found++; RealJitter = real.Jitter; if (law.Sane) Law = law; if (nudgeThen.LengthSquared() > 1e-10f || real.Jitter.LengthSquared() > 1e-10f) if (Vector2.Distance(nudgeThen, real.Jitter) < .05f * real.Jitter.Length()) nudgeRight++; else nudgeWrong++;
        }
        c->Unmap((ID3D11Resource*)copy, 0); waiting = false; if (!hit) turn++; // This pass had no camera in it. Look at another one next time.
    }
}
