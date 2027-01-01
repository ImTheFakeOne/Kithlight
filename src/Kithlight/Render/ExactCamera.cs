using System.Numerics; using System.Runtime.InteropServices; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
namespace Kithlight.Render;

/// <summary>
/// The very camera the game's scene shaders had for this picture, handed to ours without the processor ever seeing it.
///
/// CameraProof has found out in which constants it stands. Each time the scene changes targets, those 64 bytes are copied on the graphics card (Take). When we draw, a compute shader
/// looks at the copies, throws out what can't be this camera, and writes the constants our shaders read (Aim): the matrix, the rays back into the world and the nudge, by which the depth is off.
/// Everything of ours is placed relative to the eye as the processor knows it, so the shader adds the difference between the two cameras, and where there is none, nothing changes at all.
/// If no copy makes sense, the processor's camera stands, in that same frame. What was found is read back some frames later, without waiting: that keeps watch over the choice and is what the report tells.
/// Knows nothing about FFXIV. One thread at a time. The context has to be the real one.
/// </summary>
sealed unsafe class ExactCamera : IDisposable
{
    public const int Most = 12, FrameRows = 22; const int AskRows = FrameRows + 7, NoteRows = 6, Ring = 5;
    struct Back { public ID3D11Buffer* B; public bool Out; public SceneCamera[] Then; }
    ID3D11Device* dev; ID3D11ComputeShader* cs; ID3D11Buffer* rows, made, note, ours, past; ID3D11ShaderResourceView* rowsV, pastV; ID3D11UnorderedAccessView* madeU, noteU; Feed ask = new(16); readonly Back[] back = new Back[Ring]; int next, oldest, count; bool turned, atZero;
    readonly SceneCamera[] then = new SceneCamera[CameraChoice.Choices]; Matrix4x4 raw; SceneCamera known; bool asked, havePast, nowPast;

    /// <summary>Our constants, with the exact camera in them. Good after Aim said true.</summary>
    public ID3D11Buffer* Frame => ours;
    /// <summary>Why it is off. Null while all is well.</summary>
    public string? Trouble { get; private set; }
    /// <summary>Frames in which the card found the camera among the copies, frames in which it didn't, and how many of those in a row just now.</summary>
    public long Used { get; private set; } public long Unused { get; private set; } public int Missing { get; private set; }
    /// <summary>True once when the camera hasn't been at its place for a second or so. The count begins again, so that the place found next gets its chance.</summary>
    public bool Astray() { if (Missing <= 60) return false; Missing = 0; Drift = 0; return true; }
    /// <summary>The farthest the processor's camera was from it lately, as a part of half the screen. It falls by a tenth each frame.</summary>
    public float Drift { get; private set; }
    /// <summary>The camera read back last, the law of its depth, and the choices of that moment, for whoever wants to compare. Called from Begin.</summary>
    public Action<SceneCamera, DepthLaw, bool, SceneCamera[]>? Found;

    /// <summary>Slow, safe on a worker thread, throws on failure.</summary>
    public ExactCamera(ID3D11Device* device)
    {
        dev = device; dev->AddRef(); try
        {
            var b = Gpu.Compile(Code, "CS", "cs_5_0"); try { ID3D11ComputeShader* s = null; Gpu.Check(dev->CreateComputeShader(b->GetBufferPointer(), b->GetBufferSize(), null, &s), "CreateComputeShader"); cs = s; } finally { Gpu.Free(ref b); }
            rows = Make(Most * 64, Gpu.Shader); made = Make(FrameRows * 16, Writable); note = Make(NoteRows * 16, Writable); past = Make(NoteRows * 16, Gpu.Shader); ours = Make(FrameRows * 16, Gpu.Constant); for (int i = 0; i < Ring; i++) { back[i].B = Make(NoteRows * 16, 0, true); back[i].Then = new SceneCamera[CameraChoice.Choices]; }
            var v = new D3D11_SHADER_RESOURCE_VIEW_DESC { Format = F, ViewDimension = D3D_SRV_DIMENSION.D3D11_SRV_DIMENSION_BUFFER }; v.Anonymous.Buffer.Anonymous1.FirstElement = 0; v.Anonymous.Buffer.Anonymous2.NumElements = Most * 4; ID3D11ShaderResourceView* sv = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)rows, &v, &sv), "CreateShaderResourceView"); rowsV = sv; v.Anonymous.Buffer.Anonymous2.NumElements = NoteRows; sv = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)past, &v, &sv), "CreateShaderResourceView"); pastV = sv; madeU = Write(made, FrameRows); noteU = Write(note, NoteRows);
        }
        catch { Dispose(); throw; }
    }
    const uint Writable = 0x80; const DXGI_FORMAT F = DXGI_FORMAT.DXGI_FORMAT_R32G32B32A32_FLOAT;
    ID3D11Buffer* Make(int bytes, uint bind, bool read = false) { var d = new D3D11_BUFFER_DESC { ByteWidth = (uint)bytes, BindFlags = bind, Usage = read ? D3D11_USAGE.D3D11_USAGE_STAGING : D3D11_USAGE.D3D11_USAGE_DEFAULT, CPUAccessFlags = read ? 0x20000u : 0 }; ID3D11Buffer* b = null; Gpu.Check(dev->CreateBuffer(&d, null, &b), "CreateBuffer"); return b; }
    ID3D11UnorderedAccessView* Write(ID3D11Buffer* b, uint n) { var d = new D3D11_UNORDERED_ACCESS_VIEW_DESC { Format = F, ViewDimension = D3D11_UAV_DIMENSION.D3D11_UAV_DIMENSION_BUFFER }; d.Anonymous.Buffer.NumElements = n; ID3D11UnorderedAccessView* u = null; Gpu.Check(dev->CreateUnorderedAccessView((ID3D11Resource*)b, &d, &u), "CreateUnorderedAccessView"); return u; }

    /// <summary>A new frame of the game's begins: the copies of the last one are no good any more, and what it found may be there to read.</summary>
    public void Begin(ID3D11DeviceContext* c) { count = 0; asked = false; havePast = nowPast; nowPast = false; if (Trouble is null) try { Read(c); } catch (Exception e) { Trouble = e.Message; } }

    /// <summary>The scene was drawn on until now: copies what stands at that place in its constants.</summary>
    public void Take(ID3D11DeviceContext* c, in CameraPlace at, int pass)
    {
        if (Trouble is not null || count >= Most || pass < at.Pass - Most / 2) return; if (count > 0 && (turned != at.Turned || atZero != at.AtZero)) count = 0; turned = at.Turned; atZero = at.AtZero; ID3D11Buffer* b = null; uint first = 0, num = 0; ID3D11DeviceContext1* c1 = null;
        if (c->QueryInterface(TerraFX.Interop.Windows.Windows.__uuidof<ID3D11DeviceContext1>(), (void**)&c1).SUCCEEDED && c1 != null) { if (at.Stage == 0) c1->VSGetConstantBuffers1((uint)at.Slot, 1, &b, &first, &num); else c1->PSGetConstantBuffers1((uint)at.Slot, 1, &b, &first, &num); c1->Release(); } else if (at.Stage == 0) c->VSGetConstantBuffers((uint)at.Slot, 1, &b); else c->PSGetConstantBuffers((uint)at.Slot, 1, &b); if (b == null) return;
        D3D11_BUFFER_DESC d; b->GetDesc(&d); uint from = first * 16 + (uint)at.Offset; if (from + 64 <= d.ByteWidth) { var box = new D3D11_BOX { left = from, right = from + 64, bottom = 1, back = 1 }; c->CopySubresourceRegion((ID3D11Resource*)rows, 0, (uint)count * 64, 0, 0, (ID3D11Resource*)b, 0, &box); count++; } b->Release();
    }

    /// <summary>What the processor knows about this frame: the matrix as the game has it, nudge and all, the same without the nudge, and all choices of this moment.</summary>
    public void Knows(in Matrix4x4 asGiven, in SceneCamera camera, ReadOnlySpan<SceneCamera> choices) { inside = false; raw = asGiven; known = camera; choices.CopyTo(then); asked = true; }

    /// <summary>The same for drawing inside the scene, nudged as the scene is. camera is the matrix with its nudge in place and taken for none, and this remembers the picture's camera for the movement in the next one.</summary>
    public void KnowsInside(in Matrix4x4 asGiven, in SceneCamera camera, ReadOnlySpan<SceneCamera> choices) { Knows(asGiven, camera, choices); inside = true; } bool inside;
    /// <summary>Writes Frame: the given constants, but with the picture's own camera. False: use the given ones. Changes the compute shader and its slots, which Saved puts back.</summary>
    public bool Aim(ID3D11DeviceContext* c, ReadOnlySpan<Vector4> frame)
    {
        if (Trouble is not null || !asked || frame.Length != FrameRows) return false; if (count == 0) { Unused++; Missing++; return false; } try
        {
            var to = new Span<Vector4>(ask.Open(dev, c, AskRows), AskRows); frame.CopyTo(to); fixed (Matrix4x4* m = &raw) new ReadOnlySpan<Vector4>(m, 4).CopyTo(to[FrameRows..]); to[FrameRows + 4] = new(known.Eye, count); to[FrameRows + 5] = new(inside ? default : known.Jitter, turned ? 1 : 0, atZero ? 1 : 0); to[FrameRows + 6] = new(inside ? 1 : 0, inside && havePast && !atZero ? 1 : 0, known.Jitter.X, known.Jitter.Y); ask.Close(c);
            var v = stackalloc ID3D11ShaderResourceView*[3]; v[0] = ask.V; v[1] = rowsV; v[2] = pastV; var u = stackalloc ID3D11UnorderedAccessView*[2]; u[0] = madeU; u[1] = noteU; var keep = stackalloc uint[2]; keep[0] = keep[1] = uint.MaxValue; c->CSSetShader(cs, null, 0); c->CSSetShaderResources(1, 3, v); c->CSSetUnorderedAccessViews(0, 2, u, keep); c->Dispatch(1, 1, 1);
            v[0] = v[1] = v[2] = null; u[0] = u[1] = null; c->CSSetShaderResources(1, 3, v); c->CSSetUnorderedAccessViews(0, 2, u, keep); if (inside) { c->CopyResource((ID3D11Resource*)past, (ID3D11Resource*)note); nowPast = true; } c->CopyResource((ID3D11Resource*)ours, (ID3D11Resource*)made); ref var b = ref back[next]; if (!b.Out) { c->CopyResource((ID3D11Resource*)b.B, (ID3D11Resource*)note); then.CopyTo(b.Then, 0); b.Out = true; next = (next + 1) % Ring; } return true;
        }
        catch (Exception e) { Trouble = e.Message; return false; }
    }
    void Read(ID3D11DeviceContext* c)
    {
        while (back[oldest].Out)
        {
            ref var b = ref back[oldest]; D3D11_MAPPED_SUBRESOURCE m; var hr = c->Map((ID3D11Resource*)b.B, 0, D3D11_MAP.D3D11_MAP_READ, (uint)D3D11_MAP_FLAG.D3D11_MAP_FLAG_DO_NOT_WAIT, &m); if (hr == DXGI.DXGI_ERROR_WAS_STILL_DRAWING) return; Gpu.Check(hr, "Map"); var got = new ReadOnlySpan<Vector4>(m.pData, NoteRows); var real = MemoryMarshal.Cast<Vector4, Matrix4x4>(got[..4])[0]; var said = got[4]; c->Unmap((ID3D11Resource*)b.B, 0); b.Out = false; oldest = (oldest + 1) % Ring;
            Drift *= .9f; if (said.X < 0) { Unused++; Missing++; continue; } Used++; Missing = 0; Drift = MathF.Max(Drift, said.Z); if (SceneCamera.From(real, out var cam)) Found?.Invoke(cam, DepthLaw.Of(real), said.W > 0, b.Then);
        }
    }
    public void Dispose()
    {
        Trouble ??= "closed"; foreach (ref var b in back.AsSpan()) { Gpu.Free(ref b.B); b.Out = false; } ask.Free(); Gpu.Free(ref pastV); Gpu.Free(ref past); Gpu.Free(ref noteU); Gpu.Free(ref madeU); Gpu.Free(ref rowsV); Gpu.Free(ref rows); Gpu.Free(ref made); Gpu.Free(ref note); Gpu.Free(ref ours); Gpu.Free(ref cs); Gpu.Free(ref dev);
    }

    /// <summary>
    /// Points are rows here: the x, y and w of a place are its coordinates times the first three rows, plus the fourth. The fourth is what the eye's place gives, which the processor made nothing.
    /// Two cameras a frame apart differ by little, so their difference is exact, and the large numbers of a place far from the middle of a zone fall out before they can spoil anything.
    /// </summary>
    const string Code = """
    StructuredBuffer<float4> Ask : register(t1); Buffer<float4> Rows : register(t2); Buffer<float4> Past : register(t3); RWBuffer<float4> Made : register(u0); RWBuffer<float4> Notes : register(u1);
    bool Whole(float4 v) { return all((asuint(v) & 0x7f800000u) != 0x7f800000u); }
    [numthreads(1, 1, 1)] void CS()
    {
        uint i; for (i = 0; i < 22; i++) Made[i] = Ask[i]; float4x4 R = float4x4(Ask[0], Ask[1], Ask[2], Ask[3]), P = float4x4(Ask[22], Ask[23], Ask[24], Ask[25]), best = R, seen = P; float4 eye = Ask[26], how = Ask[27], in_ = Ask[28]; float3 rx = Ask[7].xyz, ry = Ask[8].xyz, r0 = Ask[9].xyz, ro = Ask[10].xyz, ahead = float3(R[0].w, R[1].w, R[2].w);
        float low = .6, which = -1; float2 nudge = in_.x > 0 ? in_.zw : how.xy; uint n = (uint)eye.w;
        for (i = 0; i < n; i++)
        {
            float4x4 m = float4x4(Rows[i * 4], Rows[i * 4 + 1], Rows[i * 4 + 2], Rows[i * 4 + 3]); if (!(Whole(m[0]) && Whole(m[1]) && Whole(m[2]) && Whole(m[3]))) continue; if (how.z > 0) m = transpose(m);
            precise float4 d0 = m[0] - P[0], d1 = m[1] - P[1], d2 = m[2] - P[2], d3 = how.w > 0 ? float4(0, 0, 0, 0) : (m[3] - P[3]) + (d0 * eye.x + d1 * eye.y + d2 * eye.z); float4x4 q = R; q[0].xy += how.xy * R[0].w; q[1].xy += how.xy * R[1].w; q[2].xy += how.xy * R[2].w; q[3].xy += how.xy * R[3].w; q[0] += d0; q[1] += d1; q[2] += d2; q[3] += d3;
            float3 a = float3(q[0].x, q[1].x, q[2].x), b = float3(q[0].y, q[1].y, q[2].y), c = float3(q[0].w, q[1].w, q[2].w); float cc = dot(c, c); if (!(abs(cc - 1) < .05) || !(dot(c, ahead) > .8) || !(max(max(abs(q[3].x), abs(q[3].y)), abs(q[3].w)) < 16)) continue;
            float2 j = float2(dot(a, c), dot(b, c)) / cc; if (abs(j.x) > .02) j.x = 0; if (abs(j.y) > .02) j.y = 0; q[0].xy -= j * q[0].w; q[1].xy -= j * q[1].w; q[2].xy -= j * q[2].w; q[3].xy -= j * q[3].w;
            float off = 0; for (uint k = 0; k < 8; k++) { float2 s = float2((k & 1) ? .9 : -.9, (k & 2) ? .9 : -.9); float3 p = (r0 + rx * s.x + ry * s.y) * ((k & 4) ? 20 : 5) + ro; float4 t = q[0] * p.x + q[1] * p.y + q[2] * p.z + q[3]; off = max(off, t.w > .1 ? length(t.xy / t.w - s) : 10); }
            if (off < low) { low = off; which = i; best = q; nudge = j; seen = m; }
        }
        if (which >= 0)
        {
            if (in_.x > 0) { best[0].xy += nudge * best[0].w; best[1].xy += nudge * best[1].w; best[2].xy += nudge * best[2].w; best[3].xy += nudge * best[3].w; } // inside the scene everything is nudged as the scene is
            for (i = 0; i < 4; i++) Made[i] = float4(best[i].xy, 0, best[i].w); float3 a = float3(best[0].x, best[1].x, best[2].x), b = float3(best[0].y, best[1].y, best[2].y), c = float3(best[0].w, best[1].w, best[2].w); float det = dot(a, cross(b, c)); rx = cross(b, c) / det; ry = cross(c, a) / det; r0 = cross(a, b) / det;
            Made[7] = float4(rx, 0); Made[8] = float4(ry, 0); Made[9] = float4(r0, 0); Made[10] = float4(-(rx * best[3].x + ry * best[3].y + r0 * best[3].w), 0); Made[5] = float4(Ask[5].xy, in_.x > 0 ? float2(0, 0) : nudge * float2(.5, -.5) * Ask[5].xy); if (in_.x > 0) Made[20] = float4(Ask[20].xy, nudge);
        }
        if (in_.y > 0)
        {   // The picture's own camera of the last frame, for places relative to the eye as it is now.
            precise float4 d0 = Past[0] - P[0], d1 = Past[1] - P[1], d2 = Past[2] - P[2], d3 = (Past[3] - P[3]) + (d0 * eye.x + d1 * eye.y + d2 * eye.z); float4x4 w = R; w[0] += d0; w[1] += d1; w[2] += d2; w[3] += d3; float2 j = Ask[20].y > 0 ? float2(0, 0) : Past[5].xy;
            for (i = 0; i < 4; i++) Made[16 + i] = float4(w[i].xy - j * w[i].w, 0, w[i].w);
        }
        for (i = 0; i < 4; i++) Notes[i] = seen[i]; Notes[4] = float4(which, n, which < 0 ? 0 : low, how.w); Notes[5] = float4(nudge, 0, 0);
    }
    """;
}
