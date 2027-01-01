using System.Numerics; using System.Reflection; using System.Runtime.InteropServices; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
/// <summary>A device without a graphics card (WARP on Windows, a stand-in elsewhere) and what is needed to feed it and look at the result.</summary>
sealed unsafe class Rig : IDisposable
{
    public ID3D11Device* D; public ID3D11DeviceContext* C; public readonly string Kind; ID3D11VertexShader* vs; ID3D11PixelShader* ps; ID3D11DepthStencilState* always; ID3D11InfoQueue* talk;
    static Rig()
    {
        if (OperatingSystem.IsWindows()) return; var d3d = Environment.GetEnvironmentVariable("D3D11_LIB") ?? "libdxvk_d3d11.so"; var hlsl = Environment.GetEnvironmentVariable("HLSL_LIB") ?? "libvkd3d-utils.so.1"; NativeLibrary.SetDllImportResolver(typeof(ID3D11Device).Assembly, (n, _, _) => n.StartsWith("d3d11") ? NativeLibrary.Load(d3d) : n.StartsWith("d3dcompiler") ? NativeLibrary.Load(hlsl) : 0);
    }
    /// <summary>On a device somebody else made. It is let go with this.</summary>
    public Rig(ID3D11Device* d, ID3D11DeviceContext* c) { D = d; C = c; Kind = "given"; d->AddRef(); c->AddRef(); Tools(); }
    public Rig(bool ask = true)
    {
        ID3D11Device* d = null; ID3D11DeviceContext* c = null; var type = OperatingSystem.IsWindows() ? D3D_DRIVER_TYPE.D3D_DRIVER_TYPE_WARP : D3D_DRIVER_TYPE.D3D_DRIVER_TYPE_HARDWARE; HRESULT Make(uint flags) { ID3D11Device* dd = null; ID3D11DeviceContext* cc = null; var hr = DirectX.D3D11CreateDevice(null, type, default, flags, null, 0, 7, &dd, null, &cc); D = dd; C = cc; return hr; }
        var debug = ask && OperatingSystem.IsWindows() && Make(2).SUCCEEDED; if (!debug) Gpu.Check(Make(0), "D3D11CreateDevice"); d = D; c = C; if (debug) { var id = IID.IID_ID3D11InfoQueue; ID3D11InfoQueue* q = null; if (d->QueryInterface(&id, (void**)&q).SUCCEEDED) { talk = q; q->SetMessageCountLimit(4096); } } Kind = $"{type}, feature level {(int)d->GetFeatureLevel():X}, debug layer {(debug ? "on" : "off")}";
        Tools();
    }
    void Tools()
    {
        var d = D;
        const string code = "Texture2D<float> T : register(t0); float4 VS(uint v : SV_VertexID) : SV_Position { return float4(v & 1 ? 3 : -1, v & 2 ? -3 : 1, .5, 1); } float PS(float4 p : SV_Position) : SV_Depth { return T.Load(int3(p.xy, 0)); }";
        var b = Gpu.Compile(code, "VS", "vs_5_0"); ID3D11VertexShader* v = null; Gpu.Check(d->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &v), "vs"); vs = v; b->Release(); b = Gpu.Compile(code, "PS", "ps_5_0"); ID3D11PixelShader* p = null; Gpu.Check(d->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &p), "ps"); ps = p; b->Release();
        var ds = new D3D11_DEPTH_STENCIL_DESC { DepthEnable = true, DepthWriteMask = D3D11_DEPTH_WRITE_MASK.D3D11_DEPTH_WRITE_MASK_ALL, DepthFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; ID3D11DepthStencilState* s = null; Gpu.Check(d->CreateDepthStencilState(&ds, &s), "ds"); always = s;
    }
    public static bool Half(DXGI_FORMAT f) => f is DXGI_FORMAT_R16G16B16A16_FLOAT or DXGI_FORMAT_R16G16B16A16_TYPELESS; public static bool Ten(DXGI_FORMAT f) => f is DXGI_FORMAT_R10G10B10A2_UNORM or DXGI_FORMAT_R10G10B10A2_TYPELESS; public static bool Bgr(DXGI_FORMAT f) => f is DXGI_FORMAT_B8G8R8A8_UNORM or DXGI_FORMAT_B8G8R8A8_TYPELESS or DXGI_FORMAT_B8G8R8A8_UNORM_SRGB or DXGI_FORMAT_B8G8R8X8_UNORM;
    /// <summary>A picture as the game would hold it, already holding a scene. Alpha is .5, which has to survive.</summary>
    public ID3D11Texture2D* Picture(int w, int h, Vector3[] px, DXGI_FORMAT f = DXGI_FORMAT_R8G8B8A8_UNORM, uint bind = 0x28)
    {
        int bytes = Half(f) ? 8 : 4; var raw = new byte[w * h * bytes]; fixed (byte* b = raw) for (int i = 0; i < px.Length; i++) { var c = Vector3.Clamp(px[i], Vector3.Zero, Vector3.One); if (Half(f)) { var o = (Half*)b + i * 4; o[0] = (Half)c.X; o[1] = (Half)c.Y; o[2] = (Half)c.Z; o[3] = (Half).5f; } else if (Ten(f)) ((uint*)b)[i] = (uint)(c.X * 1023 + .5f) | (uint)(c.Y * 1023 + .5f) << 10 | (uint)(c.Z * 1023 + .5f) << 20 | 1u << 30; else { if (Bgr(f)) c = new(c.Z, c.Y, c.X); ((uint*)b)[i] = (uint)(c.X * 255 + .5f) | (uint)(c.Y * 255 + .5f) << 8 | (uint)(c.Z * 255 + .5f) << 16 | 128u << 24; } }
        fixed (byte* b = raw) { var init = new D3D11_SUBRESOURCE_DATA { pSysMem = b, SysMemPitch = (uint)(w * bytes) }; var desc = new D3D11_TEXTURE2D_DESC { Width = (uint)w, Height = (uint)h, MipLevels = 1, ArraySize = 1, Format = f, SampleDesc = new() { Count = 1 }, BindFlags = bind }; ID3D11Texture2D* t = null; Gpu.Check(D->CreateTexture2D(&desc, &init, &t), "picture"); return t; }
    }
    /// <summary>A depth texture of `tw` by `th` with the scene in its top left corner. The rest is full of nonsense that says "very near", as last frame's might be.</summary>
    public ID3D11Texture2D* Depth(Func<int, int, float> z, int w, int h, int tw, int th, DXGI_FORMAT f = DXGI_FORMAT_R24G8_TYPELESS, bool readable = true)
    {
        var raw = new float[tw * th]; Array.Fill(raw, .9f); Parallel.For(0, h, y => { for (int x = 0; x < w; x++) raw[y * tw + x] = z(x, y); }); ID3D11Texture2D* src = null; fixed (float* p = raw) { var init = new D3D11_SUBRESOURCE_DATA { pSysMem = p, SysMemPitch = (uint)tw * 4 }; var desc = new D3D11_TEXTURE2D_DESC { Width = (uint)tw, Height = (uint)th, MipLevels = 1, ArraySize = 1, Format = DXGI_FORMAT_R32_FLOAT, SampleDesc = new() { Count = 1 }, BindFlags = Gpu.Shader }; Gpu.Check(D->CreateTexture2D(&desc, &init, &src), "depth source"); }
        var t = Gpu.Texture(D, (uint)tw, (uint)th, f, Gpu.Depth | (readable ? Gpu.Shader : 0)); var dsv = DepthView(t, f); var v = Gpu.View(D, src, DXGI_FORMAT_R32_FLOAT); var vp = new D3D11_VIEWPORT { Width = tw, Height = th, MaxDepth = 1 }; C->ClearState(); C->OMSetRenderTargets(0, null, dsv); C->OMSetDepthStencilState(always, 0); C->RSSetViewports(1, &vp); C->VSSetShader(vs, null, 0); C->PSSetShader(ps, null, 0); C->PSSetShaderResources(0, 1, &v); C->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); C->Draw(3, 0); C->ClearState(); v->Release(); dsv->Release(); src->Release(); return t;
    }
    public ID3D11DepthStencilView* DepthView(ID3D11Texture2D* t, DXGI_FORMAT f, uint flags = 0) { var dd = new D3D11_DEPTH_STENCIL_VIEW_DESC { Format = f switch { DXGI_FORMAT_R24G8_TYPELESS => DXGI_FORMAT_D24_UNORM_S8_UINT, DXGI_FORMAT_R32_TYPELESS => DXGI_FORMAT_D32_FLOAT, DXGI_FORMAT_R32G8X24_TYPELESS => DXGI_FORMAT_D32_FLOAT_S8X24_UINT, _ => f }, ViewDimension = D3D11_DSV_DIMENSION.D3D11_DSV_DIMENSION_TEXTURE2D, Flags = flags }; ID3D11DepthStencilView* dsv = null; Gpu.Check(D->CreateDepthStencilView((ID3D11Resource*)t, &dd, &dsv), "dsv"); return dsv; }
    /// <summary>The exact bytes of a texture, without padding.</summary>
    public byte[] Bytes(ID3D11Texture2D* t, out D3D11_TEXTURE2D_DESC d)
    {
        D3D11_TEXTURE2D_DESC e; t->GetDesc(&e); d = e; e.Usage = D3D11_USAGE.D3D11_USAGE_STAGING; e.BindFlags = 0; e.CPUAccessFlags = 0x20000; e.MiscFlags = 0; ID3D11Texture2D* s = null; Gpu.Check(D->CreateTexture2D(&e, null, &s), "staging"); C->CopyResource((ID3D11Resource*)s, (ID3D11Resource*)t); D3D11_MAPPED_SUBRESOURCE m; Gpu.Check(C->Map((ID3D11Resource*)s, 0, D3D11_MAP.D3D11_MAP_READ, 0, &m), "map");
        int row = (int)e.Width * (Half(e.Format) ? 8 : 4); var o = new byte[row * e.Height]; for (int y = 0; y < e.Height; y++) new Span<byte>((byte*)m.pData + y * m.RowPitch, row).CopyTo(o.AsSpan(y * row)); C->Unmap((ID3D11Resource*)s, 0); s->Release(); return o;
    }
    /// <summary>The same for four bytes a texel in the formats Bytes knows, and for movement, which has two halves.</summary>
    public byte[] Bytes2(ID3D11Texture2D* t) => Bytes(t, out _);
    public static Vector4[] Colours(byte[] raw, DXGI_FORMAT f)
    {
        int bytes = Half(f) ? 8 : 4; var o = new Vector4[raw.Length / bytes]; fixed (byte* b = raw) for (int i = 0; i < o.Length; i++) { if (Half(f)) { var h = (Half*)b + i * 4; o[i] = new((float)h[0], (float)h[1], (float)h[2], (float)h[3]); } else { uint u = ((uint*)b)[i]; o[i] = Ten(f) ? new((u & 1023) / 1023f, (u >> 10 & 1023) / 1023f, (u >> 20 & 1023) / 1023f, (u >> 30) / 3f) : new((u & 255) / 255f, (u >> 8 & 255) / 255f, (u >> 16 & 255) / 255f, (u >> 24) / 255f); if (Bgr(f)) o[i] = new(o[i].Z, o[i].Y, o[i].X, o[i].W); } } return o;
    }
    /// <summary>Draws through a view made and let go here, as if the game had it bound.</summary>
    public bool Draw(WorldRenderer r, ID3D11Texture2D* pic, ID3D11Texture2D* z, Vector2 size, bool reversed, in Matrix4x4 vp, Vector3 eye, WorldFrame f) { D3D11_TEXTURE2D_DESC d; pic->GetDesc(&d); var v = Gpu.TargetView(D, pic, Gpu.Picture(d.Format)); try { return r.Draw(C, v, z, size, reversed, vp, eye, f); } finally { v->Release(); } }
    public Vector4[] Read(ID3D11Texture2D* t) { var b = Bytes(t, out var d); return Colours(b, d.Format); }
    public static uint Refs(void* p) { ((IUnknown*)p)->AddRef(); return ((IUnknown*)p)->Release(); }
    public void Finish() { var q = new D3D11_QUERY_DESC { Query = D3D11_QUERY.D3D11_QUERY_EVENT }; ID3D11Query* e = null; Gpu.Check(D->CreateQuery(&q, &e), "query"); C->End((ID3D11Asynchronous*)e); C->Flush(); BOOL ok = false; while (C->GetData((ID3D11Asynchronous*)e, &ok, 4, 0).Value != 0) Thread.Yield(); e->Release(); }
    /// <summary>What Direct3D itself complains about, where it can be asked. It also notes every view it drops when a texture becomes a target: that is meant to happen, and States checks that they all come back.</summary>
    public List<string> Complaints() { var l = new List<string>(); if (talk == null) return l; ulong n = talk->GetNumStoredMessages(); for (ulong i = 0; i < n; i++) { nuint len = 0; talk->GetMessage(i, null, &len); var b = new byte[(int)len]; fixed (byte* p = b) { var m = (D3D11_MESSAGE*)p; talk->GetMessage(i, m, &len); if (m->Severity <= D3D11_MESSAGE_SEVERITY.D3D11_MESSAGE_SEVERITY_WARNING && !m->ID.ToString().EndsWith("_HAZARD")) l.Add($"{m->ID}: {Marshal.PtrToStringAnsi((nint)m->pDescription)}"); } } talk->ClearStoredMessages(); return l; }
    public void Dispose() { C->ClearState(); C->Flush(); if (talk != null) talk->Release(); vs->Release(); ps->Release(); always->Release(); C->Release(); D->Release(); }

    /// <summary>Everything bound to the context, as text, read by code that shares nothing with the renderer.</summary>
    public Dictionary<string, string> State()
    {
        var o = new Dictionary<string, string>(); var c = C; var p = stackalloc void*[128]; void Drop(int n) { for (int i = 0; i < n; i++) { if (p[i] != null) ((IUnknown*)p[i])->Release(); p[i] = null; } } void Note(string k, int n) { for (int i = 0; i < n; i++) if (p[i] != null) o[$"{k}{i}"] = ((nint)p[i]).ToString("X"); Drop(n); }
        var views = (ID3D11ShaderResourceView**)p; var bufs = (ID3D11Buffer**)p; var sam = (ID3D11SamplerState**)p; for (int i = 0; i < 128; i++) p[i] = null;
        c->VSGetShaderResources(0, 128, views); Note("vs view ", 128); c->PSGetShaderResources(0, 128, views); Note("ps view ", 128); c->GSGetShaderResources(0, 128, views); Note("gs view ", 128); c->HSGetShaderResources(0, 128, views); Note("hs view ", 128); c->DSGetShaderResources(0, 128, views); Note("ds view ", 128); c->CSGetShaderResources(0, 128, views); Note("cs view ", 128);
        c->VSGetConstantBuffers(0, 14, bufs); Note("vs const ", 14); c->PSGetConstantBuffers(0, 14, bufs); Note("ps const ", 14); c->GSGetConstantBuffers(0, 14, bufs); Note("gs const ", 14); c->HSGetConstantBuffers(0, 14, bufs); Note("hs const ", 14); c->DSGetConstantBuffers(0, 14, bufs); Note("ds const ", 14); c->CSGetConstantBuffers(0, 14, bufs); Note("cs const ", 14); c->VSGetSamplers(0, 16, sam); Note("vs sampler ", 16); c->PSGetSamplers(0, 16, sam); Note("ps sampler ", 16);
        uint n = 0; c->VSGetShader((ID3D11VertexShader**)p, null, &n); Note("vs", 1); c->PSGetShader((ID3D11PixelShader**)p, null, &n); Note("ps", 1); c->GSGetShader((ID3D11GeometryShader**)p, null, &n); Note("gs", 1); c->HSGetShader((ID3D11HullShader**)p, null, &n); Note("hs", 1); c->DSGetShader((ID3D11DomainShader**)p, null, &n); Note("ds", 1); c->CSGetShader((ID3D11ComputeShader**)p, null, &n); Note("cs", 1);
        ID3D11DepthStencilView* z = null; c->OMGetRenderTargetsAndUnorderedAccessViews(8, (ID3D11RenderTargetView**)p, &z, 0, 8, (ID3D11UnorderedAccessView**)(p + 8)); o["depth target"] = ((nint)z).ToString("X"); if (z != null) z->Release(); Note("target or write view ", 16); c->CSGetUnorderedAccessViews(0, 8, (ID3D11UnorderedAccessView**)p); Note("cs write view ", 8);
        c->IAGetInputLayout((ID3D11InputLayout**)p); Note("layout", 1); D3D_PRIMITIVE_TOPOLOGY t; c->IAGetPrimitiveTopology(&t); o["topology"] = t.ToString(); DXGI_FORMAT f; uint u; c->IAGetIndexBuffer(bufs, &f, &u); Note("index", 1); o["index format"] = $"{f} {u}"; var a = stackalloc uint[32]; c->IAGetVertexBuffers(0, 16, bufs, a, a + 16); Note("vertex ", 16); for (int i = 0; i < 16; i++) o[$"vertex step {i}"] = $"{a[i]} {a[i + 16]}";
        c->RSGetState((ID3D11RasterizerState**)p); Note("raster", 1); var bf = stackalloc float[4]; c->OMGetBlendState((ID3D11BlendState**)p, bf, &u); Note("blend", 1); o["blend factor"] = $"{bf[0]} {bf[1]} {bf[2]} {bf[3]} {u:X}"; c->OMGetDepthStencilState((ID3D11DepthStencilState**)p, &u); Note("depth state", 1); o["stencil"] = u.ToString(); BOOL v; c->GetPredication((ID3D11Predicate**)p, &v); Note("predicate", 1); o["predicate value"] = v.ToString();
        u = 16; var vp = stackalloc D3D11_VIEWPORT[16]; c->RSGetViewports(&u, vp); for (int i = 0; i < u; i++) o[$"viewport {i}"] = $"{vp[i].TopLeftX} {vp[i].TopLeftY} {vp[i].Width} {vp[i].Height} {vp[i].MinDepth} {vp[i].MaxDepth}"; u = 16; var sc = stackalloc RECT[16]; c->RSGetScissorRects(&u, sc); for (int i = 0; i < u; i++) o[$"scissor {i}"] = $"{sc[i].left} {sc[i].top} {sc[i].right} {sc[i].bottom}";
        ID3D11DeviceContext1* c1 = null; var id = IID.IID_ID3D11DeviceContext1; if (c->QueryInterface(&id, (void**)&c1).SUCCEEDED) { c1->VSGetConstantBuffers1(0, 14, bufs, a, a + 14); for (int i = 0; i < 14; i++) if (p[i] != null) o[$"vs const range {i}"] = $"{a[i]} {a[i + 14]}"; Drop(14); c1->PSGetConstantBuffers1(0, 14, bufs, a, a + 14); for (int i = 0; i < 14; i++) if (p[i] != null) o[$"ps const range {i}"] = $"{a[i]} {a[i + 14]}"; Drop(14); c1->Release(); } return o;
    }
}
