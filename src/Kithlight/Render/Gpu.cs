using System.Runtime.InteropServices; using System.Text; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
namespace Kithlight.Render;

/// <summary>Small helpers around Direct3D 11.</summary>
static unsafe class Gpu
{
    public const uint Constant = 0x4, Vertex = 0x1, Index = 0x2, Shader = 0x8, Target = 0x20, Depth = 0x40; // D3D11_BIND_FLAG
    public static void Check(HRESULT hr, string what) { if (hr.FAILED) throw new InvalidOperationException($"{what} failed (0x{hr.Value:X8})"); }
    public static void Free<T>(ref T* p) where T : unmanaged { if (p != null) ((IUnknown*)p)->Release(); p = null; }
    /// <summary>What has been compiled already, so that a second renderer, after a change of device or way of drawing, is there at once.</summary>
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(string, string, string, string?), byte[]> done = new();
    /// <summary>Compiles several at a time. Slow: for a worker thread. What fails here fails again, and says why, when it is asked for.</summary>
    public static void Warm(params (string Code, string Entry, string? Define)[] all) => Parallel.ForEach(all, new ParallelOptions { MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount - 1, 1, 4) }, x => { try { var b = Compile(x.Code, x.Entry, x.Entry == "VS" ? "vs_5_0" : "ps_5_0", x.Define); Free(ref b); } catch { } });
    public static ID3DBlob* Compile(string code, string entry, string profile, string? define = null)
    {
        if (done.TryGetValue((code, entry, profile, define), out var have)) { ID3DBlob* b = null; Check(DirectX.D3DCreateBlob((nuint)have.Length, &b), "D3DCreateBlob"); have.CopyTo(new Span<byte>(b->GetBufferPointer(), have.Length)); return b; }
        var src = Encoding.ASCII.GetBytes((define is null ? "" : $"#define {define}\n") + Shaders.Common + "\n" + code); var e = Encoding.ASCII.GetBytes(entry + "\0"); var t = Encoding.ASCII.GetBytes(profile + "\0"); ID3DBlob* blob = null, err = null;
        fixed (byte* s = src, en = e, pr = t)
        {
            var hr = DirectX.D3DCompile(s, (nuint)src.Length, null, null, null, (sbyte*)en, (sbyte*)pr, /*strict, best*/ 1u << 11 | 1u << 15, 0, &blob, &err); string? said = err == null ? null : Marshal.PtrToStringAnsi((nint)err->GetBufferPointer()); Free(ref err);
            if (hr.FAILED || blob == null) { Free(ref blob); throw new InvalidOperationException($"Shader {entry} {define}: 0x{hr.Value:X8} {said}"); } done[(code, entry, profile, define)] = new ReadOnlySpan<byte>(blob->GetBufferPointer(), (int)blob->GetBufferSize()).ToArray(); return blob;
        }
    }
    public static ID3D11Buffer* Buffer(ID3D11Device* d, uint bytes, uint bind, void* data = null, uint stride = 0, bool dynamic = false)
    {
        var desc = new D3D11_BUFFER_DESC { ByteWidth = bytes, BindFlags = bind, Usage = dynamic ? D3D11_USAGE.D3D11_USAGE_DYNAMIC : D3D11_USAGE.D3D11_USAGE_IMMUTABLE, CPUAccessFlags = dynamic ? 0x10000u : 0, StructureByteStride = stride, MiscFlags = stride > 0 ? 0x40u : 0 };
        var init = new D3D11_SUBRESOURCE_DATA { pSysMem = data }; ID3D11Buffer* b = null; Check(d->CreateBuffer(&desc, data == null ? null : &init, &b), "CreateBuffer"); return b;
    }
    public static ID3D11Texture2D* Texture(ID3D11Device* d, uint w, uint h, DXGI_FORMAT f, uint bind, uint samples = 1)
    {
        var desc = new D3D11_TEXTURE2D_DESC { Width = w, Height = h, MipLevels = 1, ArraySize = 1, Format = f, SampleDesc = new() { Count = samples }, BindFlags = bind }; ID3D11Texture2D* t = null; Check(d->CreateTexture2D(&desc, null, &t), "CreateTexture2D"); return t;
    }
    public static ID3D11ShaderResourceView* View(ID3D11Device* d, ID3D11Texture2D* t, DXGI_FORMAT f, bool many = false)
    {
        var v = new D3D11_SHADER_RESOURCE_VIEW_DESC { Format = f, ViewDimension = many ? D3D_SRV_DIMENSION.D3D11_SRV_DIMENSION_TEXTURE2DMS : D3D_SRV_DIMENSION.D3D11_SRV_DIMENSION_TEXTURE2D }; if (!many) v.Anonymous.Texture2D.MipLevels = 1; ID3D11ShaderResourceView* s = null; Check(d->CreateShaderResourceView((ID3D11Resource*)t, &v, &s), "CreateShaderResourceView"); return s;
    }
    public static ID3D11RenderTargetView* TargetView(ID3D11Device* d, ID3D11Texture2D* t, DXGI_FORMAT f, bool many = false)
    {
        var v = new D3D11_RENDER_TARGET_VIEW_DESC { Format = f, ViewDimension = many ? D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2DMS : D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2D }; ID3D11RenderTargetView* r = null; Check(d->CreateRenderTargetView((ID3D11Resource*)t, &v, &r), "CreateRenderTargetView"); return r;
    }
    static readonly Guid Unwrapped = new(0x7F2C9A11, 0x3B4E, 0x4D6A, 0x81, 0x2F, 0x5E, 0x9C, 0xD3, 0x7A, 0x1B, 0x42);
    /// <summary>
    /// The real object behind a device, context or swapchain that may be ReShade's stand-in, or the object itself when it is none. Either way with a reference added, to be released.
    /// What goes through the stand-in is seen, and may be changed, by ReShade's add-ons. Textures and views have no stand-ins, but under ReShade their GetDevice answers with one, so ask the real context for its device instead.
    /// </summary>
    public static T* Real<T>(T* maybeStandIn) where T : unmanaged
    {
        if (maybeStandIn == null) return null; void* real = null; var id = Unwrapped; if (((IUnknown*)maybeStandIn)->QueryInterface(&id, &real).SUCCEEDED && real != null) return (T*)real; ((IUnknown*)maybeStandIn)->AddRef(); return maybeStandIn;
    }
    /// <summary>What lies behind a view that is drawn through. The format is the view's own. Throws when it is no flat picture.</summary>
    public static (uint W, uint H, DXGI_FORMAT Format, uint Samples) PictureOf(ID3D11RenderTargetView* v)
    {
        D3D11_RENDER_TARGET_VIEW_DESC vd; v->GetDesc(&vd); uint mip = vd.ViewDimension switch { D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2D => vd.Anonymous.Texture2D.MipSlice, D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2DARRAY => vd.Anonymous.Texture2DArray.MipSlice, D3D11_RTV_DIMENSION.D3D11_RTV_DIMENSION_TEXTURE2DMS => 0, _ => throw new InvalidOperationException($"This is no flat picture ({vd.ViewDimension})") };
        ID3D11Resource* r = null; v->GetResource(&r); if (r == null) throw new InvalidOperationException("A view of nothing"); D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); r->Release(); return (Math.Max(1, d.Width >> (int)mip), Math.Max(1, d.Height >> (int)mip), vd.Format, d.SampleDesc.Count);
    }
    /// <summary>How to write to a picture of this format. A typeless one holds colours as they look on screen, so it gets the plain view, not the sRGB one.</summary>
    public static DXGI_FORMAT Picture(DXGI_FORMAT f) => f switch { DXGI_FORMAT_R8G8B8A8_TYPELESS => DXGI_FORMAT_R8G8B8A8_UNORM, DXGI_FORMAT_B8G8R8A8_TYPELESS => DXGI_FORMAT_B8G8R8A8_UNORM, DXGI_FORMAT_B8G8R8X8_TYPELESS => DXGI_FORMAT_B8G8R8X8_UNORM, DXGI_FORMAT_R10G10B10A2_TYPELESS => DXGI_FORMAT_R10G10B10A2_UNORM, DXGI_FORMAT_R16G16B16A16_TYPELESS => DXGI_FORMAT_R16G16B16A16_FLOAT, DXGI_FORMAT_R32G32B32A32_TYPELESS => DXGI_FORMAT_R32G32B32A32_FLOAT, _ => f };
    public static bool Srgb(DXGI_FORMAT f) => f is DXGI_FORMAT_R8G8B8A8_UNORM_SRGB or DXGI_FORMAT_B8G8R8A8_UNORM_SRGB or DXGI_FORMAT_B8G8R8X8_UNORM_SRGB;
    /// <summary>How to read a depth texture of this format, and what a copy of it has to be. Unknown when it holds no depth we can read.</summary>
    public static (DXGI_FORMAT Read, DXGI_FORMAT Copy) DepthFormats(DXGI_FORMAT f) => f switch
    {
        DXGI_FORMAT_R24G8_TYPELESS or DXGI_FORMAT_D24_UNORM_S8_UINT or DXGI_FORMAT_R24_UNORM_X8_TYPELESS => (DXGI_FORMAT_R24_UNORM_X8_TYPELESS, DXGI_FORMAT_R24G8_TYPELESS), DXGI_FORMAT_R32_TYPELESS or DXGI_FORMAT_D32_FLOAT or DXGI_FORMAT_R32_FLOAT => (DXGI_FORMAT_R32_FLOAT, DXGI_FORMAT_R32_TYPELESS),
        DXGI_FORMAT_R32G8X24_TYPELESS or DXGI_FORMAT_D32_FLOAT_S8X24_UINT or DXGI_FORMAT_R32_FLOAT_X8X24_TYPELESS => (DXGI_FORMAT_R32_FLOAT_X8X24_TYPELESS, DXGI_FORMAT_R32G8X24_TYPELESS), DXGI_FORMAT_R16_TYPELESS or DXGI_FORMAT_D16_UNORM or DXGI_FORMAT_R16_UNORM => (DXGI_FORMAT_R16_UNORM, DXGI_FORMAT_R16_TYPELESS), _ => (DXGI_FORMAT_UNKNOWN, DXGI_FORMAT_UNKNOWN),
    };
}

/// <summary>A list the graphics card can read, written anew every frame. Grows, never shrinks.</summary>
unsafe struct Feed(uint stride, bool constant = false)
{
    public ID3D11Buffer* B; public ID3D11ShaderResourceView* V; uint room;
    /// <summary>Opens it for writing. Every byte of it that will be read has to be written.</summary>
    public void* Open(ID3D11Device* d, ID3D11DeviceContext* c, int n)
    {
        if (B == null || n > room)
        {
            Free(); room = System.Numerics.BitOperations.RoundUpToPowerOf2((uint)Math.Max(n, constant ? 1 : 64)); B = Gpu.Buffer(d, room * stride, constant ? Gpu.Constant : Gpu.Shader, null, constant ? 0 : stride, true); if (!constant) { ID3D11ShaderResourceView* v = null; int hr = d->CreateShaderResourceView((ID3D11Resource*)B, null, &v); if (hr < 0) Free(); Gpu.Check(hr, "CreateShaderResourceView"); V = v; }
        }
        D3D11_MAPPED_SUBRESOURCE m; Gpu.Check(c->Map((ID3D11Resource*)B, 0, D3D11_MAP.D3D11_MAP_WRITE_DISCARD, 0, &m), "Map"); return m.pData;
    }
    public readonly void Close(ID3D11DeviceContext* c) => c->Unmap((ID3D11Resource*)B, 0);
    public void Free() { Gpu.Free(ref V); Gpu.Free(ref B); room = 0; }
}

/// <summary>Remembers everything we are about to change on the context, and puts it all back. The game keeps its own notes of what is bound and will not set it again.</summary>
sealed unsafe class Saved : IDisposable
{
    const int Stages = 6, Views = 128, Shaders = 6, Classes = 256; readonly nint* mem; readonly ID3D11ShaderResourceView** srv, now; readonly ID3D11ClassInstance** cls; readonly ID3D11UnorderedAccessView** uav, csUav, csNow; readonly ID3D11RenderTargetView** rtv; readonly uint* keep; readonly uint uavs;
    readonly nint[] shader = new nint[Shaders]; readonly uint[] classes = new uint[Shaders]; readonly bool offsets; ID3D11DeviceContext1* c1; ID3D11DepthStencilView* dsv; ID3D11InputLayout* layout; D3D_PRIMITIVE_TOPOLOGY topo; ID3D11Buffer* ib; DXGI_FORMAT ibF; uint ibO; readonly ID3D11Buffer*[] vb = new ID3D11Buffer*[2]; readonly uint[] vbS = new uint[2], vbO = new uint[2];
    readonly ID3D11Buffer*[] cb = new ID3D11Buffer*[2]; readonly uint[] cbF = new uint[2], cbN = new uint[2]; ID3D11RasterizerState* rs; ID3D11BlendState* blend; ID3D11DepthStencilState* ds; readonly float[] factor = new float[4]; uint mask, sref, vps, scs; readonly D3D11_VIEWPORT[] vp = new D3D11_VIEWPORT[16]; readonly RECT[] sc = new RECT[16]; ID3D11Predicate* pred; BOOL predV; readonly ID3D11SamplerState*[] sam = new ID3D11SamplerState*[2]; public const uint Slot = 13, /*and the one after it*/ Samplers = 12;

    public Saved(ID3D11Device* d)
    {
        uavs = d->GetFeatureLevel() >= D3D_FEATURE_LEVEL.D3D_FEATURE_LEVEL_11_1 ? 64u : 8u; D3D11_FEATURE_DATA_D3D11_OPTIONS o; offsets = d->CheckFeatureSupport(D3D11_FEATURE.D3D11_FEATURE_D3D11_OPTIONS, &o, (uint)sizeof(D3D11_FEATURE_DATA_D3D11_OPTIONS)).SUCCEEDED && o.ConstantBufferOffsetting;
        mem = (nint*)NativeMemory.AllocZeroed((nuint)(Stages * Views + Views + Shaders * Classes + 64 * 4 + 8), (nuint)sizeof(nint)); var p = mem; srv = (ID3D11ShaderResourceView**)p; p += Stages * Views; now = (ID3D11ShaderResourceView**)p; p += Views; cls = (ID3D11ClassInstance**)p; p += Shaders * Classes; uav = (ID3D11UnorderedAccessView**)p; p += 64; csUav = (ID3D11UnorderedAccessView**)p; p += 64; csNow = (ID3D11UnorderedAccessView**)p; p += 64; keep = (uint*)p; p += 64; rtv = (ID3D11RenderTargetView**)p; for (int i = 0; i < 64; i++) keep[i] = uint.MaxValue;
    }
    static void GetViews(ID3D11DeviceContext* c, int stage, ID3D11ShaderResourceView** v) { switch (stage) { case 0: c->VSGetShaderResources(0, Views, v); break; case 1: c->PSGetShaderResources(0, Views, v); break; case 2: c->GSGetShaderResources(0, Views, v); break; case 3: c->HSGetShaderResources(0, Views, v); break; case 4: c->DSGetShaderResources(0, Views, v); break; default: c->CSGetShaderResources(0, Views, v); break; } }
    static void SetViews(ID3D11DeviceContext* c, int stage, uint at, uint n, ID3D11ShaderResourceView** v) { switch (stage) { case 0: c->VSSetShaderResources(at, n, v); break; case 1: c->PSSetShaderResources(at, n, v); break; case 2: c->GSSetShaderResources(at, n, v); break; case 3: c->HSSetShaderResources(at, n, v); break; case 4: c->DSSetShaderResources(at, n, v); break; default: c->CSSetShaderResources(at, n, v); break; } }

    public void Take(ID3D11DeviceContext* c)
    {
        if (offsets) { ID3D11DeviceContext1* x = null; var id = IID.IID_ID3D11DeviceContext1; c1 = c->QueryInterface(&id, (void**)&x).SUCCEEDED ? x : null; }
        for (int s = 0; s < Stages; s++) GetViews(c, s, srv + s * Views); ID3D11DepthStencilView* z = null; c->OMGetRenderTargetsAndUnorderedAccessViews(8, rtv, &z, 0, uavs, uav); dsv = z; c->CSGetUnorderedAccessViews(0, uavs, csUav);
        fixed (uint* n = classes) fixed (nint* sh = shader) { for (int i = 0; i < Shaders; i++) n[i] = Classes; c->VSGetShader((ID3D11VertexShader**)sh, cls, n); c->PSGetShader((ID3D11PixelShader**)(sh + 1), cls + Classes, n + 1); c->GSGetShader((ID3D11GeometryShader**)(sh + 2), cls + 2 * Classes, n + 2); c->HSGetShader((ID3D11HullShader**)(sh + 3), cls + 3 * Classes, n + 3); c->DSGetShader((ID3D11DomainShader**)(sh + 4), cls + 4 * Classes, n + 4); c->CSGetShader((ID3D11ComputeShader**)(sh + 5), cls + 5 * Classes, n + 5); }
        ID3D11InputLayout* l = null; c->IAGetInputLayout(&l); layout = l; D3D_PRIMITIVE_TOPOLOGY t; c->IAGetPrimitiveTopology(&t); topo = t; ID3D11Buffer* b = null; DXGI_FORMAT f; uint u; c->IAGetIndexBuffer(&b, &f, &u); ib = b; ibF = f; ibO = u; fixed (ID3D11Buffer** v = vb) fixed (uint* a = vbS, o = vbO) c->IAGetVertexBuffers(0, 2, v, a, o);
        fixed (ID3D11Buffer** v = cb) fixed (uint* a = cbF, n = cbN) if (c1 != null) { c1->VSGetConstantBuffers1(Slot, 1, v, a, n); c1->PSGetConstantBuffers1(Slot, 1, v + 1, a + 1, n + 1); } else { c->VSGetConstantBuffers(Slot, 1, v); c->PSGetConstantBuffers(Slot, 1, v + 1); }
        ID3D11RasterizerState* r = null; c->RSGetState(&r); rs = r; ID3D11BlendState* bl = null; fixed (float* fa = factor) { c->OMGetBlendState(&bl, fa, &u); } blend = bl; mask = u; ID3D11DepthStencilState* dd = null; c->OMGetDepthStencilState(&dd, &u); ds = dd; sref = u;
        uint k = 16; fixed (D3D11_VIEWPORT* v = vp) c->RSGetViewports(&k, v); vps = k; k = 16; fixed (RECT* v = sc) c->RSGetScissorRects(&k, v); scs = k; ID3D11Predicate* pr = null; BOOL pv; c->GetPredication(&pr, &pv); pred = pr; predV = pv;
        fixed (ID3D11SamplerState** v = sam) c->PSGetSamplers(Samplers, 2, v);
        // A clean slate: nothing of the game's bound as a target, no other stages at work, nothing hidden by a query.
        c->OMSetRenderTargets(0, null, null); c->GSSetShader(null, null, 0); c->HSSetShader(null, null, 0); c->DSSetShader(null, null, 0); if (pred != null) c->SetPredication(null, false);
    }

    public void Restore(ID3D11DeviceContext* c)
    {
        // Our own views go first, or the game's targets could not be bound again.
        ID3D11ShaderResourceView* none = null; for (uint i = 0; i < 6; i++) { c->VSSetShaderResources(i, 1, &none); c->PSSetShaderResources(i, 1, &none); }
        uint n = 0, w = 0; for (uint i = 0; i < 8; i++) if (rtv[i] != null) n = i + 1; for (uint i = n; i < uavs; i++) if (uav[i] != null) w = i + 1; if (w > n) c->OMSetRenderTargetsAndUnorderedAccessViews(n, rtv, dsv, n, w - n, uav + n, keep); else c->OMSetRenderTargets(n, rtv, dsv);
        // Direct3D quietly drops views of a texture that becomes a target, in every stage. Compare, and mend only what changed.
        for (int s = 0; s < Stages; s++)
        {
            var was = srv + s * Views; GetViews(c, s, now); for (int i = 0; i < Views; i++) { if (now[i] == was[i]) continue; int j = i + 1; while (j < Views && now[j] != was[j]) j++; SetViews(c, s, (uint)i, (uint)(j - i), was + i); i = j; }
            for (int i = 0; i < Views; i++) { Gpu.Free(ref now[i]); Gpu.Free(ref was[i]); }
        }
        c->CSGetUnorderedAccessViews(0, uavs, csNow); for (uint i = 0; i < uavs; i++) { if (csNow[i] != csUav[i]) c->CSSetUnorderedAccessViews(i, 1, csUav + i, keep); Gpu.Free(ref csNow[i]); Gpu.Free(ref csUav[i]); Gpu.Free(ref uav[i]); } for (int i = 0; i < 8; i++) Gpu.Free(ref rtv[i]); Gpu.Free(ref dsv);
        fixed (nint* sh = shader) { c->VSSetShader((ID3D11VertexShader*)sh[0], cls, classes[0]); c->PSSetShader((ID3D11PixelShader*)sh[1], cls + Classes, classes[1]); c->GSSetShader((ID3D11GeometryShader*)sh[2], cls + 2 * Classes, classes[2]); c->HSSetShader((ID3D11HullShader*)sh[3], cls + 3 * Classes, classes[3]); c->DSSetShader((ID3D11DomainShader*)sh[4], cls + 4 * Classes, classes[4]); c->CSSetShader((ID3D11ComputeShader*)sh[5], cls + 5 * Classes, classes[5]); }
        for (int s = 0; s < Shaders; s++) { for (uint i = 0; i < classes[s]; i++) Gpu.Free(ref cls[s * Classes + i]); if (shader[s] != 0) ((IUnknown*)shader[s])->Release(); shader[s] = 0; }
        c->IASetInputLayout(layout); Gpu.Free(ref layout); c->IASetPrimitiveTopology(topo); c->IASetIndexBuffer(ib, ibF, ibO); Gpu.Free(ref ib); fixed (ID3D11Buffer** v = vb) fixed (uint* a = vbS, o = vbO) { c->IASetVertexBuffers(0, 2, v, a, o); Gpu.Free(ref v[0]); Gpu.Free(ref v[1]); }
        fixed (ID3D11Buffer** v = cb) fixed (uint* a = cbF, k = cbN) { if (c1 != null && v[0] != null) c1->VSSetConstantBuffers1(Slot, 1, v, a, k); else c->VSSetConstantBuffers(Slot, 1, v); if (c1 != null && v[1] != null) c1->PSSetConstantBuffers1(Slot, 1, v + 1, a + 1, k + 1); else c->PSSetConstantBuffers(Slot, 1, v + 1); Gpu.Free(ref v[0]); Gpu.Free(ref v[1]); }
        fixed (ID3D11SamplerState** v = sam) { c->PSSetSamplers(Samplers, 2, v); Gpu.Free(ref v[0]); Gpu.Free(ref v[1]); }
        c->RSSetState(rs); Gpu.Free(ref rs); fixed (float* fa = factor) c->OMSetBlendState(blend, fa, mask); Gpu.Free(ref blend); c->OMSetDepthStencilState(ds, sref); Gpu.Free(ref ds); fixed (D3D11_VIEWPORT* v = vp) c->RSSetViewports(vps, vps > 0 ? v : null); fixed (RECT* v = sc) c->RSSetScissorRects(scs, scs > 0 ? v : null); if (pred != null) c->SetPredication(pred, predV); Gpu.Free(ref pred); Gpu.Free(ref c1);
    }
    public void Dispose() => NativeMemory.Free(mem);
}
