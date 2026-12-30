using System.Globalization; using System.Numerics; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using static TerraFX.Interop.DirectX.DXGI_FORMAT;
/// <summary>
/// One real frame of FFXIV's (3440x1440, DLAA, scene at 99%), target by target as it was taped in the game (FrameTest/tapes), played with real Direct3D at three tenths of the size. Every pass paints something plain: the scene, or, once the interface has begun, a panel.
/// FrameWatch decides when kith are drawn, and what counts is the picture that is shown. 0.5.0's FrameWatch takes FFXIV's second full-size depth, in the middle of the scene, for the start of the interface, and everything after it paints over kith.
/// </summary>
static unsafe partial class Program
{
    sealed class Sheet { public ID3D11Texture2D* T; public nint[] R = []; public ID3D11ShaderResourceView* S; public ID3D11DepthStencilView* D; public int W, H; }
    readonly record struct Line(int N, string Colour, string Depth); static readonly List<Line> tape = new(); static readonly Dictionary<string, Sheet> sheets = new(); static ID3D11DepthStencilState* zOff; static string interfaceDepth = "", shownFrom = ""; static ID3D11PixelShader* zSmall;
    sealed class Views : ILooker { public Look At(nint v) { ID3D11Resource* r = null; ((ID3D11View*)v)->GetResource(&r); D3D11_TEXTURE2D_DESC d; ((ID3D11Texture2D*)r)->GetDesc(&d); r->Release(); return new((nint)r, (int)d.Width, (int)d.Height); } }

    static void Load()
    {
        static string Name(string s) => s.Split(' ')[^1].Split('(')[0]; foreach (var l in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "frame.txt")))
        {
            var p = l.Split("   <-")[0].Split("  depth "); var q = p[0].Split(" colours "); tape.Add(new(int.Parse(q[0]), q[1].Trim() == "-" ? "" : q[1].Contains("BACKBUFFER") ? "BACK" : Name(q[1].Trim()), p[1].Trim() == "-" ? "" : p[1].Contains("SCENE") ? "SCENE" : Name(p[1].Trim())));
            foreach (var (part, isDepth) in new[] { (q[1].Trim(), false), (p[1].Trim(), true) })
            {
                if (part == "-" || part.Contains("BACKBUFFER")) continue; string key = part.Contains("SCENE") ? "SCENE" : Name(part); var size = part.Split('(')[1].TrimEnd(')').Split('x').Select(int.Parse).ToArray(); int w = Math.Max(1, size[0] * 3 / 10), h = Math.Max(1, size[1] * 3 / 10); if (!sheets.TryGetValue(key, out var s)) sheets[key] = s = new Sheet { W = w, H = h };
                if (isDepth) { if (s.T == null) { s.T = Gpu.Texture(dev, (uint)w, (uint)h, DXGI_FORMAT_R24G8_TYPELESS, Gpu.Depth | Gpu.Shader); var dd = new D3D11_DEPTH_STENCIL_VIEW_DESC { Format = DXGI_FORMAT_D24_UNORM_S8_UINT, ViewDimension = D3D11_DSV_DIMENSION.D3D11_DSV_DIMENSION_TEXTURE2D }; ID3D11DepthStencilView* v = null; Gpu.Check(dev->CreateDepthStencilView((ID3D11Resource*)s.T, &dd, &v), "dsv"); s.D = v; } }
                else { int had = s.R.Length, n = int.Parse(q[0]); if (n <= had) continue; Array.Resize(ref s.R, n); for (int i = had; i < n; i++) { var t = Gpu.Texture(dev, (uint)w, (uint)h, DXGI_FORMAT_B8G8R8A8_UNORM, Gpu.Target | Gpu.Shader); s.R[i] = (nint)Rtv(t); if (i == 0) { s.T = t; s.S = Srv(t); } else t->Release(); } }
            }
        }
        int back = tape.FindIndex(x => x.Colour == "BACK"); shownFrom = tape[back - 1].Colour; interfaceDepth = tape.Last(x => x.N == 0 && x.Depth != "").Depth; var ds = new D3D11_DEPTH_STENCIL_DESC(); ds.FrontFace = ds.BackFace = new() { StencilFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilDepthFailOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilPassOp = D3D11_STENCIL_OP.D3D11_STENCIL_OP_KEEP, StencilFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS }; ds.DepthFunc = D3D11_COMPARISON_FUNC.D3D11_COMPARISON_ALWAYS; ID3D11DepthStencilState* z = null; Gpu.Check(dev->CreateDepthStencilState(&ds, &z), "ds"); zOff = z;
        zSmall = Ps($"float PS(float4 p : SV_Position) : SV_Depth {{ return T.Load(int3(p.xy * float2({(W / inUse.X).ToString("R", CultureInfo.InvariantCulture)}, {(H / inUse.Y).ToString("R", CultureInfo.InvariantCulture)}), 0)).a; }}"); Say($"the tape: {tape.Count} changes of target, {sheets.Count} textures, shown from {shownFrom}, the interface's depth is {interfaceDepth}");
    }
    /// <summary>The part of the scene's depth in use, 3406 by 1426 in the game.</summary>
    static readonly Vector2 inUse = new(1021, 427);

    delegate bool Asked(int n, nint colour, nint depth);
    /// <summary>One frame. `watch` is told of every change of target and says when; `draw` draws, before the change goes through or, if `after` says so, right after it.</summary>
    static void Play(Asked? watch, Func<bool>? after, Action<string>? draw, Action<nint>? final)
    {
        ID3D11Texture2D* bb = null; var id = IID.IID_ID3D11Texture2D; Gpu.Check(chain->GetBuffer(0, &id, (void**)&bb), "GetBuffer"); var bbR = Rtv(bb); bool interfaceBegun = false; int panels = 0; back = (nint)bb;
        var zs = sheets["SCENE"]; c->OMSetRenderTargets(0, null, zs.D); c->OMSetDepthStencilState(zAlways, 0); Pass(zSmall, wallV, 0, 0, (int)inUse.X, (int)inUse.Y); var none = stackalloc ID3D11RenderTargetView*[8]; var v = stackalloc ID3D11RenderTargetView*[8];
        for (int i = 0; i < tape.Count; i++)
        {
            var l = tape[i]; for (int k = 0; k < 8; k++) v[k] = null; if (l.Colour == "BACK") v[0] = bbR; else if (l.Colour != "") for (int k = 0; k < l.N; k++) v[k] = (ID3D11RenderTargetView*)sheets[l.Colour].R[k]; var z = l.Depth == "" ? null : sheets[l.Depth].D;
            bool now = watch?.Invoke(l.N, (nint)v[0], (nint)z) ?? false, late = now && after!(); string where = $"{(late ? "after" : "before")} change {i + 1} ({l.N} colours {l.Colour}, depth {l.Depth})"; if (now && !late) draw!(where); c->OMSetRenderTargets((uint)l.N, v, z); if (late) draw!(where);
            if (l.N == 0 && l.Depth == interfaceDepth) { interfaceBegun = true; c->OMSetDepthStencilState(zAlways, 0); Pass(zPs, wallV); } c->OMSetDepthStencilState(zOff, 0); if (l.Colour == "") continue;
            if (l.Colour == "BACK") Pass(copyPs, sheets[shownFrom].S); else if (interfaceBegun && l.Colour == shownFrom) { Pass(tintPs, null, PanelX + panels * 60, PanelY, 56, PanelH); panels = (panels + 1) % 5; } else Pass(copyPs, wallV, 0, 0, sheets[l.Colour].W, sheets[l.Colour].H);
        }
        c->OMSetRenderTargets(0, null, null); if (final != null) { ID3D11Texture2D* rb = null; realChain->GetBuffer(0, &id, (void**)&rb); final((nint)rb); rb->Release(); } bbR->Release(); bb->Release(); Gpu.Check(chain->Present(0, 0), "Present"); frames++;
    }
    static nint back;

    static void Taped()
    {
        Load(); for (int i = 0; i < 6; i++) Play(null, null, null, null); var none = Shown(); Save("tape_none", none); var f = Kith(); var depthOf = sheets["SCENE"].T; var mine = new WorldRenderer(realDev); mine.Ready(f); var old = new WorldRenderer(dev); old.Ready(f); var look = new Views();
        int due = 0; var must = new bool[W * H]; { var t = rig.Picture(W, H, truth); var was = rig.Read(t); rig.Draw(mine, t, depthOf, inUse, true, cam.VP, cam.Eye, f); var now = rig.Read(t); for (int i = 0; i < must.Length; i++) { int x = i % W, y = i / W; must[i] = Vector4.Distance(was[i], now[i]) > .12f && !(x >= PanelX - 1 && x <= PanelX + PanelW && y >= PanelY - 1 && y <= PanelY + PanelH); if (must[i]) due++; } t->Release(); }
        (int Share, int Else) Count(string name) { var px = Shown(); int there = 0, stray = 0; for (int i = 0; i < px.Length; i++) { bool changed = Vector4.Distance(px[i], none[i]) > .03f; if (must[i] && changed) there++; int x = i % W, y = i / W; if (changed && x >= PanelX && x < PanelX + PanelW && y >= PanelY && y < PanelY + PanelH) stray++; } Save(name, px); return (there * 100 / Math.Max(1, due), stray); }

        {   // 0.5.0 as it was: its FrameWatch, a view of its own, all through what the game holds.
            var watch = new Then.FrameWatch(look) { SceneDepth = (nint)depthOf, ScreenW = W, ScreenH = H }; int calls = 0, fine = 0; string at = ""; long clock = 0; using var a = new Arrival { Clock = () => clock }; mine.Watch = a;
            void Draw(string where) { calls++; at = where; var p = (ID3D11Texture2D*)watch.Picture; var v = Gpu.TargetView(dev, p, Gpu.Picture(Format(p))); var rv = Gpu.TargetView(realDev, p, Gpu.Picture(Format(p))); a.Before(real, rv, f, cam.VP, cam.Eye); if (old.Draw(c, v, depthOf, inUse, true, cam.VP, cam.Eye, f) && old.Problem is null) fine++; a.After(real, rv); rv->Release(); v->Release(); }
            for (int i = 0; i < 40; i++) { clock += 250; Play((n, x, z) => { watch.BackBuffer = back; return watch.Bind(n, x, z); }, () => false, Draw, bb => a.Final(real, (ID3D11Texture2D*)bb)); watch.Presented(); } mine.Watch = null;
            var o = Count("tape_050"); Ok(calls > 30 && fine == calls && o.Share < 3, $"the taped frame with 0.5.0's FrameWatch: drawn {calls} times in 40 frames, {at}, {fine} calls went well, and {o.Share}% of {due} pixels of kith are in the picture shown"); Ok(a.Now != Verdict.Arrives, $"Arrival isn't fooled by it ({a.Tell()})");
        }
        {   // As it is now, the way WorldLayer does it.
            var watch = new FrameWatch(look) { SceneDepth = (nint)depthOf, ScreenW = W, ScreenH = H }; int calls = 0, fine = 0; string at = "", trouble = ""; long clock = 0; using var a = new Arrival { Clock = () => clock }; mine.Watch = a; int arrived = 0; var aside = new Saved(realDev);
            ID3D11RenderTargetView* Bound() { ID3D11RenderTargetView* v = null; real->OMGetRenderTargets(1, &v, null); return v; }
            void Draw(string where)
            {
                calls++; at = where; bool moved = false; ID3D11RenderTargetView* v = null; if (watch.Bound) v = Bound(); if (v == null && !watch.After && watch.View != 0) { aside.Take(real); moved = true; var g = (ID3D11RenderTargetView*)watch.View; c->OMSetRenderTargets(1, &g, null); v = Bound(); } if (v == null) { trouble = "nothing is bound"; return; }
                a.Before(real, v, f, cam.VP, cam.Eye); if (mine.Draw(real, v, depthOf, inUse, true, cam.VP, cam.Eye, f) && mine.Problem is null) fine++; else trouble = mine.Problem ?? "no depth"; a.After(real, v); v->Release(); if (moved) aside.Restore(real);
            }
            for (int i = 0; i < 40; i++) { clock += 250; Play((n, x, z) => { watch.BackBuffer = back; return watch.Bind(n, x, z); }, () => watch.After, Draw, bb => a.Final(real, (ID3D11Texture2D*)bb)); watch.Presented(); if (arrived == 0 && a.Now == Verdict.Arrives) arrived = i + 1; } mine.Watch = null; aside.Dispose();
            var o = Count("tape_now"); Ok(calls > 30 && fine == calls && o.Share > 97 && o.Else == 0, $"the taped frame with FrameWatch as it is now: drawn {calls} times in 40 frames, {at}, {fine} calls went well {trouble}, {o.Share}% of {due} pixels of kith are in the picture shown, {o.Else} pixels of the interface changed"); Ok(a.Now == Verdict.Arrives, $"and Arrival sees it after {arrived} frames ({a.Tell()})");
        }
    }
}
