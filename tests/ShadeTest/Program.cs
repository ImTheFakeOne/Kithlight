using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core.Models; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
/// <summary>
/// A frame like FFXIV's, shown in a hidden window, with the real ReShade standing in front of Direct3D (the job downloads it, it is never kept here), and if its file lies beside it any add-on.
/// It draws kith the way 0.5.0 did and the way we do now, and counts what arrives in the picture that is really shown.
/// ShadeTest [folder for pictures] [plain | dxgi | d3d11 | early | swap]. dxgi and d3d11 say which file ReShade takes the place of; it has to lie beside this program already.
/// early: ReShade as dxgi, but the game makes its picture before RenoDX knows how large the screen is, so it stays as it is. swap: no ReShade, but a few lines of our own that bind a 16 bit copy whenever the game binds its picture.
/// ReShade leaves devices without a graphics card alone, so here the card gives a different number when asked.
/// </summary>
static unsafe partial class Program
{
    const int W = 1032, H = 432; /* three tenths of 3440 by 1440 */ static int bad; static bool Shade => kind is "dxgi" or "d3d11" or "early"; static string dir = "../out", kind = "plain"; static readonly Vector3 Home = new(1873.4f, 42.7f, -2961.8f);
    static void Ok(bool ok, string what) { if (!ok) bad++; Console.WriteLine($"{(ok ? "  ok  " : " FAIL ")} {kind}: {what}"); } static void Say(string s) => Console.WriteLine($"       {kind}: {s}");
    [DllImport("user32", CharSet = CharSet.Unicode)] static extern nint CreateWindowExW(uint ex, string cls, string name, uint style, int x, int y, int w, int h, nint parent, nint menu, nint inst, nint p);
    [DllImport("kernel32")] static extern int VirtualProtect(void* at, nuint n, uint how, uint* was);

    // --- The card without a card, under another number ---
    static delegate* unmanaged<IDXGIAdapter*, DXGI_ADAPTER_DESC*, int> asked;
    [UnmanagedCallersOnly] static int Named(IDXGIAdapter* a, DXGI_ADAPTER_DESC* d) { int hr = asked(a, d); if (hr >= 0 && d->VendorId == 0x1414 && d->DeviceId == 0x8C) d->DeviceId = 0x1; return hr; }
    static IDXGIAdapter* Card()
    {
        var make = (delegate* unmanaged<Guid*, void**, int>)NativeLibrary.GetExport(NativeLibrary.Load(@"C:\Windows\System32\dxgi.dll"), "CreateDXGIFactory1"); IDXGIFactory4* f = null; var id = IID.IID_IDXGIFactory4; Gpu.Check(make(&id, (void**)&f), "CreateDXGIFactory1"); IDXGIAdapter* a = null; id = IID.IID_IDXGIAdapter; Gpu.Check(f->EnumWarpAdapter(&id, (void**)&a), "EnumWarpAdapter"); f->Release();
        if (Shade) { var slot = *(void***)a + 8; uint was; asked = (delegate* unmanaged<IDXGIAdapter*, DXGI_ADAPTER_DESC*, int>)*slot; VirtualProtect(slot, 8, 0x40, &was); *slot = (delegate* unmanaged<IDXGIAdapter*, DXGI_ADAPTER_DESC*, int>)&Named; VirtualProtect(slot, 8, was, &was); } return a;
    }

    // --- The game ---
    static ID3D11Device* dev, realDev; static ID3D11DeviceContext* c, real; static IDXGISwapChain* chain, realChain; static Rig rig = null!; // dev and c are what the game holds: ReShade's stand-ins, if it is there. rig reads and works on the real ones.
    static ID3D11Texture2D* scene, picture, depth, depth2; static ID3D11RenderTargetView* sceneR, pictureR; static ID3D11ShaderResourceView* sceneV, pictureV, depthV, wallV; static ID3D11DepthStencilView* depthD, depth2D; static ID3D11VertexShader* vs; static ID3D11PixelShader* copyPs, tintPs, zPs, quadPs; static ID3D11DepthStencilState* zAlways; static ID3D11BlendState* lay; static Cam cam; static Vector3[] truth = [];
    static ID3D11PixelShader* Ps(string body) { var b = Gpu.Compile("Texture2D T : register(t0); " + body, "PS", "ps_5_0"); ID3D11PixelShader* p = null; Gpu.Check(dev->CreatePixelShader(b->GetBufferPointer(), b->GetBufferSize(), null, &p), "ps"); b->Release(); return p; }
    static ID3D11RenderTargetView* Rtv(ID3D11Texture2D* t) { ID3D11RenderTargetView* v = null; Gpu.Check(dev->CreateRenderTargetView((ID3D11Resource*)t, null, &v), "CreateRenderTargetView"); return v; } static ID3D11ShaderResourceView* Srv(ID3D11Texture2D* t) { ID3D11ShaderResourceView* v = null; Gpu.Check(dev->CreateShaderResourceView((ID3D11Resource*)t, null, &v), "CreateShaderResourceView"); return v; }
    static DXGI_FORMAT Format(ID3D11Texture2D* t) { D3D11_TEXTURE2D_DESC d; t->GetDesc(&d); return d.Format; } static nint TextureOf(ID3D11RenderTargetView* v) { ID3D11Resource* r = null; v->GetResource(&r); r->Release(); return (nint)r; }
    static void Start()
    {
        var card = Card(); nint d3d = NativeLibrary.Load(@"C:\Windows\System32\d3d11.dll"); if (Shade) { var there = NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, (kind == "early" ? "dxgi" : kind) + ".dll")); if (kind == "d3d11") d3d = there; }
        var wnd = CreateWindowExW(0, "STATIC", "FINAL FANTASY XIV", 0x80000000, 0, 0, W, H, 0, 0, 0, 0); var sd = new DXGI_SWAP_CHAIN_DESC { BufferCount = 2, BufferDesc = new() { Width = W, Height = H, Format = DXGI_FORMAT_B8G8R8A8_UNORM }, BufferUsage = 0x20, OutputWindow = (HWND)wnd, SampleDesc = new() { Count = 1 }, Windowed = true, SwapEffect = DXGI_SWAP_EFFECT.DXGI_SWAP_EFFECT_FLIP_SEQUENTIAL };
        ID3D11Device* d = null; ID3D11DeviceContext* cc = null; IDXGISwapChain* sc = null; bool early = kind == "early"; Gpu.Check(((delegate* unmanaged<IDXGIAdapter*, D3D_DRIVER_TYPE, nint, uint, void*, uint, uint, DXGI_SWAP_CHAIN_DESC*, IDXGISwapChain**, ID3D11Device**, void*, ID3D11DeviceContext**, int>)NativeLibrary.GetExport(d3d, "D3D11CreateDeviceAndSwapChain"))(card, D3D_DRIVER_TYPE.D3D_DRIVER_TYPE_UNKNOWN, 0, 0, null, 0, 7, early ? null : &sd, early ? null : &sc, &d, null, &cc), "D3D11CreateDeviceAndSwapChain"); dev = d; c = cc;
        void MakePicture() { picture = Gpu.Texture(dev, W, H, DXGI_FORMAT_B8G8R8A8_UNORM, Gpu.Target | Gpu.Shader); pictureR = Rtv(picture); pictureV = Srv(picture); }
        if (early) { MakePicture(); IDXGIDevice* dx = null; var id = IID.IID_IDXGIDevice; Gpu.Check(dev->QueryInterface(&id, (void**)&dx), "IDXGIDevice"); IDXGIAdapter* ad = null; dx->GetAdapter(&ad); IDXGIFactory* fa = null; id = IID.IID_IDXGIFactory; Gpu.Check(ad->GetParent(&id, (void**)&fa), "IDXGIFactory"); Gpu.Check(fa->CreateSwapChain((IUnknown*)dev, &sd, &sc), "CreateSwapChain"); fa->Release(); ad->Release(); dx->Release(); } chain = sc;
        real = Gpu.Real(c); realDev = Gpu.Real(dev); realChain = Gpu.Real(chain); ID3D11Device* asked = null; real->GetDevice(&asked); Ok(asked == realDev, "the real context names the real device"); asked->Release(); var twice = Gpu.Real(real); Ok(twice == real, "what is real already stays what it is"); twice->Release(); Ok(!Shade ? real == c && realDev == dev : real != c && realDev != dev && realChain != chain, !Shade ? "nothing stands in front of Direct3D" : "ReShade stands in front of the device, the context and the swapchain, and Gpu.Real gets behind it"); rig = new Rig(realDev, real);

        var s = new Scene(Home); cam = new(Home + new Vector3(1.6f, 2.5f, 8.6f), Home + new Vector3(.7f, .75f, -1.2f), W, H); truth = new Vector3[W * H]; var z = new float[W * H]; var e = cam.Eye - Home; Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { var r = cam.Ray((x + .5f) / W, (y + .5f) / H); var hit = Scene.Trace(e, r); truth[y * W + x] = s.Shade(e, r, hit); z[y * W + x] = cam.Z(hit.T); } });
        // What the game would have painted, from a texture no add-on has a reason to touch.
        var px = new Vector4[W * H]; for (int i = 0; i < px.Length; i++) px[i] = new(truth[i], z[i]); ID3D11Texture2D* wall = null; fixed (Vector4* p = px) { var init = new D3D11_SUBRESOURCE_DATA { pSysMem = p, SysMemPitch = W * 16 }; var td = new D3D11_TEXTURE2D_DESC { Width = W, Height = H, MipLevels = 1, ArraySize = 1, Format = DXGI_FORMAT_R32G32B32A32_FLOAT, SampleDesc = new() { Count = 1 }, BindFlags = Gpu.Shader }; Gpu.Check(dev->CreateTexture2D(&td, &init, &wall), "wall"); } wallV = Srv(wall);
        scene = Gpu.Texture(dev, W, H, DXGI_FORMAT_R11G11B10_FLOAT, Gpu.Target | Gpu.Shader); sceneR = Rtv(scene); sceneV = Srv(scene); if (!early) MakePicture(); if (kind == "swap") Swap();
        depth = Gpu.Texture(dev, W, H, DXGI_FORMAT_R24G8_TYPELESS, Gpu.Depth | Gpu.Shader); depth2 = Gpu.Texture(dev, W, H, DXGI_FORMAT_R24G8_TYPELESS, Gpu.Depth | Gpu.Shader); depthV = Gpu.View(dev, depth, DXGI_FORMAT_R24_UNORM_X8_TYPELESS); ID3D11DepthStencilView* Dsv(ID3D11Texture2D* t) { var dd = new D3D11_DEPTH_STENCIL_VIEW_DESC { Format = DXGI_FORMAT_D24_UNORM_S8_UINT, ViewDimension = D3D11_DSV_DIMENSION.D3D11_DSV_DIMENSION_TEXTURE2D }; ID3D11DepthStencilView* v = null; Gpu.Check(dev->CreateDepthStencilView((ID3D11Resource*)t, &dd, &v), "dsv"); return v; } depthD = Dsv(depth); depth2D = Dsv(depth2);
        var b = Gpu.Compile("float4 VS(uint v : SV_VertexID) : SV_Position { return float4(v & 1 ? 3 : -1, v & 2 ? -3 : 1, .5, 1); }", "VS", "vs_5_0"); ID3D11VertexShader* vv = null; Gpu.Check(dev->CreateVertexShader(b->GetBufferPointer(), b->GetBufferSize(), null, &vv), "vs"); vs = vv; b->Release();
        copyPs = Ps("float4 PS(float4 p : SV_Position) : SV_Target { return float4(T.Load(int3(p.xy, 0)).rgb, 1); }"); tintPs = Ps("float4 PS(float4 p : SV_Position) : SV_Target { return float4(.10, .12, .18, 1) + step(frac(p.y / 24), .3) * step(frac(p.x / 9), .6) * .6; }"); zPs = Ps("float PS(float4 p : SV_Position) : SV_Depth { return T.Load(int3(p.xy, 0)).a; }"); quadPs = Ps("float4 PS(float4 p : SV_Position) : SV_Target { return T.Load(int3(p.xy, 0)); }");
        var ds = new D3D11_DEPTH_STENCIL_DESC { DepthEnable = true, DepthWriteMask = D3D11_DEPTH_WRITE_MASK.D3D11_DEPTH_WRITE_MASK_ALL, DepthFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; ID3D11DepthStencilState* zz = null; Gpu.Check(dev->CreateDepthStencilState(&ds, &zz), "ds"); zAlways = zz; var bd = new D3D11_BLEND_DESC(); bd.RenderTarget[0] = new() { BlendEnable = true, SrcBlend = D3D11_BLEND.D3D11_BLEND_SRC_ALPHA, DestBlend = D3D11_BLEND.D3D11_BLEND_INV_SRC_ALPHA, BlendOp = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD, SrcBlendAlpha = D3D11_BLEND.D3D11_BLEND_ONE, DestBlendAlpha = D3D11_BLEND.D3D11_BLEND_INV_SRC_ALPHA, BlendOpAlpha = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD, RenderTargetWriteMask = 15 }; ID3D11BlendState* bl = null; Gpu.Check(dev->CreateBlendState(&bd, &bl), "blend"); lay = bl; wall->Release(); card->Release();
    }
    // --- A tool of our own that swaps the game's picture, for the setup "swap" ---
    static ID3D11RenderTargetView* copyR; static delegate* unmanaged<ID3D11DeviceContext*, uint, ID3D11RenderTargetView**, ID3D11DepthStencilView*, void> bind;
    [UnmanagedCallersOnly] static void Bound(ID3D11DeviceContext* on, uint n, ID3D11RenderTargetView** v, ID3D11DepthStencilView* z) { bind(on, n, v, z); if (n == 1 && v != null && v[0] == pictureR) { var r = copyR; bind(on, 1, &r, z); } }
    static void Swap()
    {
        var t = Gpu.Texture(dev, W, H, DXGI_FORMAT_R16G16B16A16_FLOAT, Gpu.Target | Gpu.Shader); copyR = Rtv(t); pictureV->Release(); pictureV = Srv(t); t->Release(); var r = pictureR; c->OMSetRenderTargets(1, &r, null); c->OMSetRenderTargets(0, null, null); var slot = *(void***)c + 33; uint was; bind = (delegate* unmanaged<ID3D11DeviceContext*, uint, ID3D11RenderTargetView**, ID3D11DepthStencilView*, void>)*slot; Gpu.Check(VirtualProtect(slot, 8, 0x40, &was) != 0 ? 0 : -1, "VirtualProtect"); *slot = (delegate* unmanaged<ID3D11DeviceContext*, uint, ID3D11RenderTargetView**, ID3D11DepthStencilView*, void>)&Bound; VirtualProtect(slot, 8, was, &was);
    }

    static void Pass(ID3D11PixelShader* ps, ID3D11ShaderResourceView* from, int x = 0, int y = 0, int w = W, int h = H) { var vp = new D3D11_VIEWPORT { TopLeftX = x, TopLeftY = y, Width = w, Height = h, MaxDepth = 1 }; c->RSSetViewports(1, &vp); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST); c->IASetInputLayout(null); c->VSSetShader(vs, null, 0); c->PSSetShader(ps, null, 0); c->PSSetShaderResources(0, 1, &from); c->Draw(3, 0); ID3D11ShaderResourceView* none = null; c->PSSetShaderResources(0, 1, &none); }
    const int PanelX = 150, PanelY = H - 150, PanelW = 240, PanelH = 126; // over the feet of one kith and its ring, which must not show on it
    /// <summary>One frame, scene to Present. `moment` runs where kith are drawn, before the depth copy. `late` runs when all is done, with the backbuffer bound, as ImGui does.</summary>
    static void Frame(Action? moment, Action? late = null)
    {
        var r = sceneR; c->OMSetRenderTargets(1, &r, depthD); c->OMSetDepthStencilState(zAlways, 0); Pass(copyPs, wallV); c->OMSetRenderTargets(0, null, depthD); Pass(zPs, wallV); c->OMSetDepthStencilState(null, 0);
        r = pictureR; c->OMSetRenderTargets(1, &r, null); Pass(copyPs, sceneV); moment?.Invoke();
        c->OMSetRenderTargets(0, null, depth2D); c->OMSetDepthStencilState(zAlways, 0); Pass(zPs, wallV); c->OMSetDepthStencilState(null, 0); r = pictureR; c->OMSetRenderTargets(1, &r, null); Pass(tintPs, null, PanelX, PanelY, PanelW, PanelH);
        ID3D11Texture2D* bb = null; var id = IID.IID_ID3D11Texture2D; Gpu.Check(chain->GetBuffer(0, &id, (void**)&bb), "GetBuffer"); r = Rtv(bb); c->OMSetRenderTargets(1, &r, null); Pass(copyPs, pictureV); late?.Invoke(); c->OMSetRenderTargets(0, null, null); r->Release(); bb->Release(); Gpu.Check(chain->Present(0, 0), "Present"); frames++;
    }
    static int frames;
    /// <summary>What the last frames left in the picture that is shown, as colours on a screen. All frames before it have to be alike: the buffers take turns.</summary>
    static Vector4[] Shown()
    {
        ID3D11Texture2D* bb = null; var id = IID.IID_ID3D11Texture2D; Gpu.Check(realChain->GetBuffer(0, &id, (void**)&bb), "GetBuffer"); var f = Format(bb); var px = rig.Read(bb); bb->Release(); if (!Rig.Ten(f) && !Rig.Half(f)) return px;
        static float Pq(float e) { float p = MathF.Pow(MathF.Max(e, 0), 1 / 78.84375f); return MathF.Pow(MathF.Max(p - .8359375f, 0) / (18.8515625f - 18.6875f * p), 1 / .1593017578125f) * 10000; }
        for (int i = 0; i < px.Length; i++) { var v = new Vector3(px[i].X, px[i].Y, px[i].Z); if (Rig.Ten(f)) { v = new Vector3(Pq(v.X), Pq(v.Y), Pq(v.Z)) / 203; v = new(1.6605f * v.X - .5876f * v.Y - .0728f * v.Z, -.1246f * v.X + 1.1329f * v.Y - .0083f * v.Z, -.0182f * v.X - .1006f * v.Y + 1.1187f * v.Z); } else v *= 80f / 203; v = Vector3.Clamp(v, Vector3.Zero, Vector3.One); px[i] = new(MathF.Pow(v.X, 1 / 2.2f), MathF.Pow(v.Y, 1 / 2.2f), MathF.Pow(v.Z, 1 / 2.2f), 1); } return px;
    }
    static void Save(string name, Vector4[] px) { var r = new Raster(W, H); r.Fill((x, y) => { var v = px[y * W + x]; return new(v.X, v.Y, v.Z); }); r.Save(Path.Combine(dir, $"shade_{kind}_{name}.png")); }

    static WorldFrame Kith()
    {
        var f = new WorldFrame { Time = 1.1f, Light = new() { SunDir = new(-.55f, .9f, .45f), SunColour = new(1, .95f, .86f), Ambient = new(.60f, .62f, .70f), FogColour = new(.66f, .74f, .80f), FogStart = 18, FogEnd = 88, FogMost = .8f } };
        foreach (var (id, x, z, yaw) in new[] { (1, -.9f, 1.6f, .3f), (8, 2.6f, .6f, -.5f), (5, -4.1f, .2f, .9f), (14, .4f, -.9f, .1f), (21, 3.4f, -5.4f, -.2f), (26, -1.5f, -5f, .3f), (30, 5.9f, -2.1f, -.6f), (12, 1.75f, 1.2f, -.2f) })
        {
            var m = KithModels.Get(id); var at = Home + new Vector3(x, Scene.Floor(x, z), z); KithRenderer.Pose(m, new KithPose { Time = f.Time }, Matrix4x4.CreateRotationY(yaw) * Matrix4x4.CreateTranslation(at), f.Rent(m.Parts.Length, out int p)); f.Kith.Add(new KithDraw { Mesh = m, PartsAt = p, Centre = at + new Vector3(0, m.Height * .5f, 0), Radius = m.Height * .8f, Alpha = 1, Time = f.Time }); f.Shadows.Add(new ShadowDraw { Centre = at, Radius = m.Height * .5f, Height = .7f, Alpha = .5f });
        }
        f.Rings.Add(new RingDraw { Centre = Home + new Vector3(-.9f, 0, 1.6f), Inner = .62f, Outer = .72f, Alpha = .85f, Colour = new(1, .85f, .45f) }); return f;
    }

    static int Main(string[] args)
    {
        if (args.Length > 0) dir = args[0]; if (args.Length > 1) kind = args[1]; Directory.CreateDirectory(dir); if (!OperatingSystem.IsWindows()) { Console.WriteLine("Only on Windows"); return 0; }
        SkinPainter.Quality = 0; /* all of it is drawn by the processor here */ try { Start(); Try(); Taped(); } catch (Exception e) { Ok(false, e.ToString()); }
        Console.WriteLine($"{kind}: {frames} frames, {bad} failed"); Console.Out.Flush(); Environment.Exit(bad > 0 ? 1 : 0); return 0; // straight out: nobody has to be taken down in order
    }
    static void Try()
    {
        for (int i = 0; i < 4; i++) Frame(null); Thread.Sleep(Shade ? 6000 : 0); /* ReShade greets for five seconds */ for (int i = 0; i < 6; i++) Frame(null); var none = Shown(); Save("none", none); var f = Kith(); var size = new Vector2(W, H);
        {   ID3D11Texture2D* bb = null; var id = IID.IID_ID3D11Texture2D; realChain->GetBuffer(0, &id, (void**)&bb); var r = pictureR; c->OMSetRenderTargets(1, &r, null); ID3D11RenderTargetView* v = null; real->OMGetRenderTargets(1, &v, null); D3D11_RENDER_TARGET_VIEW_DESC a, b; pictureR->GetDesc(&a); v->GetDesc(&b); Say($"the game made a {DXGI_FORMAT_B8G8R8A8_UNORM} picture. The texture it got is {Format(picture)}, its view {a.Format}. It sets that view, and really bound is {(v == pictureR ? "that same view" : TextureOf(v) == (nint)picture ? "another view of the same texture" : "a view of ANOTHER texture")}, {b.Format}, texture {Format((ID3D11Texture2D*)TextureOf(v))}"); v->Release();
            ID3D11Texture2D* gb = null; chain->GetBuffer(0, &id, (void**)&gb); r = Rtv(gb); c->OMSetRenderTargets(1, &r, null); real->OMGetRenderTargets(1, &v, null); Say($"the backbuffer is {Format(bb)}. Bound for it is {(TextureOf(v) == (nint)gb ? "the same texture" : "ANOTHER texture")}, {Format((ID3D11Texture2D*)TextureOf(v))}"); v->Release(); r->Release(); gb->Release(); bb->Release(); c->OMSetRenderTargets(0, null, null); }

        // Where kith are to be seen, from a frame nobody meddles with: our own picture, on the real device.
        var mine = new WorldRenderer(realDev); mine.Ready(f); int due = 0; var must = new bool[W * H]; { var t = rig.Picture(W, H, truth); var was = rig.Read(t); for (int i = 0; i < 2; i++) Frame(null); if (!rig.Draw(mine, t, depth, size, true, cam.VP, cam.Eye, f)) Ok(false, "the measure: " + mine.Problem); var now = rig.Read(t); for (int i = 0; i < must.Length; i++) { int x = i % W, y = i / W; must[i] = Vector4.Distance(was[i], now[i]) > .12f && !(x >= PanelX - 1 && x <= PanelX + PanelW && y >= PanelY - 1 && y <= PanelY + PanelH); if (must[i]) due++; } t->Release(); }
        (int Share, int Else) Look(string name, Vector4[] px) { int there = 0, stray = 0; for (int i = 0; i < px.Length; i++) { bool changed = Vector4.Distance(px[i], none[i]) > .03f; if (must[i] && changed) there++; int x = i % W, y = i / W; if (changed && x >= PanelX && x < PanelX + PanelW && y >= PanelY && y < PanelY + PanelH) stray++; } Save(name, px); return (there * 100 / Math.Max(1, due), stray); }
        // The game's own textures and the stand-ins, all as 0.5.0 had it.
        var old = new WorldRenderer(dev); old.Ready(f); string trouble = ""; bool OldDraw(ID3D11DeviceContext* on, ID3D11Device* from, WorldRenderer r) { D3D11_TEXTURE2D_DESC d; picture->GetDesc(&d); ID3D11RenderTargetView* v = null; try { v = Gpu.TargetView(from, picture, Gpu.Picture(d.Format)); bool ok = r.Draw(on, v, depth, size, true, cam.VP, cam.Eye, f) && r.Problem is null; if (!ok) trouble = r.Problem ?? "no depth"; return ok; } catch (Exception e) { trouble = e.Message; return false; } finally { if (v != null) v->Release(); } }
        int fine = 0; for (int i = 0; i < 6; i++) Frame(() => { if (OldDraw(c, dev, old)) fine++; }); var o = Look("old", Shown()); Say($"0.5.0's way, a view of the game's texture through the stand-ins: {fine} of 6 calls went well {trouble}, {o.Share}% of {due} pixels of kith are in the picture shown"); int oldWay = o.Share; trouble = "";
        fine = 0; for (int i = 0; i < 6; i++) Frame(() => { if (OldDraw(real, realDev, mine)) fine++; }); o = Look("own_view", Shown()); Say($"a view of the game's texture through the real context: {fine} of 6 calls went well {trouble}, {o.Share}% of kith are shown"); int ownShare = o.Share; trouble = "";
        fine = 0; for (int i = 0; i < 6; i++) Frame(() => { ID3D11RenderTargetView* v = null; real->OMGetRenderTargets(1, &v, null); if (v == null) return; if (mine.Draw(real, v, depth, size, true, cam.VP, cam.Eye, f) && mine.Problem is null) fine++; else trouble = mine.Problem ?? "no depth"; v->Release(); }); o = Look("new", Shown()); Ok(fine == 6 && o.Share > 97 && o.Else == 0, $"the way now, the real context and what is really bound: {fine} of 6 calls went well {trouble}, {o.Share}% of kith are shown, {o.Else} pixels of the interface changed"); if (kind == "swap") Ok(oldWay < 5, "this setup hides 0.5.0's kith, as it was made to"); else Say(oldWay < 5 ? "so this setup hides 0.5.0's kith" : "so this setup does NOT hide 0.5.0's kith");
        // And does Arrival see it? Half a minute of play, a quarter of a second a frame, with the same picture on screen.
        foreach (bool now in new[] { false, true })
        {
            long clock = 0; using var a = new Arrival { Clock = () => clock }; mine.Watch = a; int n = 0; for (; n < 120 && a.Now == Verdict.Unsure; n++) { clock += 250; Frame(() => { ID3D11RenderTargetView* v = null; if (now) real->OMGetRenderTargets(1, &v, null); else { D3D11_TEXTURE2D_DESC d; picture->GetDesc(&d); v = Gpu.TargetView(realDev, picture, Gpu.Picture(d.Format)); } a.Before(real, v, f, cam.VP, cam.Eye); mine.Draw(real, v, depth, size, true, cam.VP, cam.Eye, f); a.After(real, v); v->Release(); }, () => { ID3D11Texture2D* bb = null; var id = IID.IID_ID3D11Texture2D; realChain->GetBuffer(0, &id, (void**)&bb); a.Final(real, bb); bb->Release(); }); }
            mine.Watch = null; bool good = now || ownShare > 90; Ok(good ? a.Now == Verdict.Arrives : a.Now is Verdict.Lost or Verdict.NothingDrawn, $"Arrival, {(now ? "the way now" : "a view of our own")}: {a.Now} after {n} frames, and {ownShare}% are shown with a view of our own ({a.Tell()})");
        }
        foreach (bool now in new[] { false, true })
        {
            fine = 0; for (int i = 0; i < 6; i++) Frame(null, () => { var r = now ? mine : old; var v = r.DrawApart(now ? real : c, W, H, depth, size, true, cam.VP, cam.Eye, f); if (v == null) { trouble = r.Problem ?? ""; return; } fine++; c->OMSetBlendState(lay, null, ~0u); Pass(quadPs, v); c->OMSetBlendState(null, null, ~0u); }); o = Look(now ? "apart_new" : "apart_old", Shown()); string said = $"laid on top, {(now ? "made with the real device" : "made as in 0.5.0")}: {fine} of 6 calls went well {trouble}, {o.Share}% of kith are shown"; if (now) Ok(fine == 6 && o.Share > 97, said); else Say(said); trouble = "";
        }
    }
}
