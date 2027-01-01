using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using Country = Land;
/// <summary>The meadow with real Direct3D: pictures to look at, and checks by numbers. What needs no card is checked in tests/MeadowTest.</summary>
static unsafe partial class Program
{
    /// <summary>A view of the made-up land.</summary>
    sealed class Glade
    {
        public readonly Land L; public readonly Cam Cam; public readonly int W, H; public readonly Vector3[] Px; public readonly float[] Z;
        public Glade(Land l, Vector3 eye, Vector3 at, int w, int h, float fov = .78f) { L = l; W = w; H = h; Cam = new(Home + eye, Home + at, w, h, fov); var c = Cam; var px = new Vector3[w * h]; var z = new float[w * h]; Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { var d = c.Ray((x + .5f) / w, (y + .5f) / h); var t = l.Trace(eye, d, l.Most); z[y * w + x] = t.T; px[y * w + x] = l.Shade(eye, d, t); } }); Px = px; Z = z; }
        public ID3D11Texture2D* Depth() { var (z, w, c) = (Z, W, Cam); return rig.Depth((x, y) => c.Z(z[y * w + x]), W, H, W, H); } public ID3D11Texture2D* Picture(DXGI_FORMAT f = DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM) => rig.Picture(W, H, Px, f);
        public WorldFrame Frame(float time = 9) { var f = new WorldFrame { Time = time, Light = L.Light }; if (L.Person is { } p) f.Walkers.Add(new(Home + On(p.X, p.Y, 0), .45f)); return f; }
    }
    static Vector3 On(float x, float z, float up) => new(x, Country.Height(x, z) + up, z);
    static Land Ground(float hour = 12, MeadowKind? kind = null) => new(kind, hour) { Home = Home };
    static Vector4[] Graze(WorldRenderer r, Glade g, WorldFrame f, string? what = null, int frames = 12, ID3D11Texture2D* z = null, Vector3 but = default)
    {
        bool mine = z == null; if (mine) z = g.Depth(); MeadowPainter.Source = g.L; r.Ready(f); r.Meadow?.Ready(rig.C, g.Cam.VP, g.Cam.Eye, (uint)g.H); Vector4[] px = []; bool ok = true; for (int i = 0; i < frames; i++) { var pic = g.Picture(); ok &= rig.Draw(r, pic, z, new(g.W, g.H), true, g.Cam.VP, g.Cam.Eye, f); if (i == frames - 1) px = rig.Read(pic); Free((nint)pic); f.Time += .016f; } if (mine) Free((nint)z);
        if (what != null) Ok(ok && r.Problem is null && r.MeadowTrouble is null && r.Meadow!.Shown > 0, $"{what} draws: {r.Meadow}{r.Problem}{r.MeadowTrouble}"); if (what != null)
        {   // Is it really there? No square may be missing, and its colour is the one the same shader gives without a card.
            var (all, worst, mean, n) = g.L.Grown(g.Cam.Eye - Home, g.Cam.Ray, g.W, g.H, g.Z, i => Vector3.Distance(new(px[i].X, px[i].Y, px[i].Z), g.Px[i]) > .006f, i => new(px[i].X, px[i].Y, px[i].Z), but); Ok(all > .95f && worst > .70f && n > 5, $"{what}: {all:P0} of the open ground within 40 yalms is overgrown, {worst:P0} in the barest of {n} patches"); if (Known.TryGetValue(what, out var c)) Ok(Vector3.Distance(mean, c) < .02f, $"{what}: its colour is {mean.X:F3} {mean.Y:F3} {mean.Z:F3}, and without a card {c.X:F3} {c.Y:F3} {c.Z:F3}");
        }
        return px;
    }
    static int Meadows(WorldRenderer r) { Meadow(r); r.Dispose(); foreach (var m in rig.Complaints().Distinct().Take(20)) Ok(false, "Direct3D: " + m); rig.Dispose(); rig = new Rig(false); r = new WorldRenderer(rig.D); MeadowSpeed(r); r.Dispose(); rig.Dispose(); Console.WriteLine($"{good} checks passed, {bad} failed"); return bad > 0 ? 1 : 0; }
    static void Meadow(WorldRenderer r)
    {
        if (r.Meadow is not { } grass) { Ok(false, "a meadow can be drawn: " + r.MeadowTrouble); return; } try
        {
            const int w = 1720, h = 720; foreach (var (name, hour) in new[] { ("day", 12f), ("dusk", 19), ("night", 0) }) { var l = Ground(hour); var g = new Glade(l, On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); var f = g.Frame(); Stand(f, l, 8, -2.2f, 1.6f, .5f); Save($"meadow-{name}.png", Graze(r, g, f, $"the meadow by {name}"), w); }
            var day = Ground();
            {   // A thicket in it: the same grass, grown tall, and the kind's own plants among it
                var g = new Glade(day, On(0, 9, 3.3f), On(-1, -6, .5f), w, h); var f = g.Frame(); f.Thickets.Add(Bush(day, ThicketKind.LanternGrass, -4, -1.5f, 7)); Save("meadow-thicket.png", Graze(r, g, f, "the meadow with a thicket", but: new(-4, -1.5f, 7.6f)), w); f.Thickets[0] = f.Thickets[0] with { Height = .3f, From = Home + On(-4, -1.5f, 0) }; Stand(f, day, 8, -5.2f, .4f, .6f); Stand(f, day, 5, -2.6f, -3.2f, -2.4f); Save("meadow-battle.png", Graze(r, g, f), w);
            }
            foreach (var (name, eye, at) in new[] { ("far", On(-62, 26, 7), On(20, -60, 0)), ("slope", On(38, -62, 2.6f), On(70, -96, -1)), ("road", On(-6, -7.5f, 1.9f), On(3, -17, .1f)), ("pond", On(24, -18, 3), On(35, -32, 0)) }) { var g = new Glade(day, eye, at, w, h); Save($"meadow-{name}.png", Graze(r, g, g.Frame(), name), w); }
            foreach (var (name, hour) in new[] { ("horizon", 12f), ("horizon-dusk", 19), ("horizon-night", 0) }) { var g = new Glade(new Land(null, hour) { Home = Home, Haze = .62f, Most = 2200, Coarse = 16 }, On(-62, 26, 9), On(120, -60, 2), w, h); Save($"meadow-{name}.png", Graze(r, g, g.Frame(), hour == 12 ? "to the horizon" : null), w); }
            { var g = new Glade(day, On(2, 9, 15), On(2.5f, -3, 0), w, h); Save("meadow-above.png", Graze(r, g, g.Frame(), "from above"), w); }
            { var l = new Land(MeadowKind.Lush, 0) { Home = Home }; foreach (var (x, z) in new[] { (-3.5f, .5f), (4f, -3f), (-1f, -9f) }) l.Lamps.Add((On(x, z, .8f), new Vector3(1.5f, 1.25f, .95f) * 1.2f)); var g = new Glade(l, On(0, 9, 4.6f), On(.4f, -3, .2f), w, h); var px = Graze(r, g, g.Frame(), frames: 30); Save("meadow-lamps.png", px, w); double a = 0, b = 0; for (int i = 0; i < px.Length; i++) { if (g.Z[i] > 40 || g.Px[i].X + g.Px[i].Y < .32f) continue; a += px[i].X + px[i].Y; b += g.Px[i].X + g.Px[i].Y; } Ok(a > b * .9, $"beside lamps the grass is {a / Math.Max(b, 1e-6):F2} times as bright as the ground was"); }
            Roomy(r); Faces(r); Learned(r); Mended(r, grass); Silent(r);
        }
        finally { MeadowPainter.Source = null; MeadowPainter.Battles = []; }
    }
    /// <summary>What tests/MeadowTest says about the same views (look name w=1720).</summary>
    static readonly Dictionary<string, Vector3> Known = new() { ["the meadow by day"] = new(0.284f, 0.305f, 0.113f), ["the meadow by dusk"] = new(0.231f, 0.210f, 0.075f), ["the meadow by night"] = new(0.100f, 0.120f, 0.060f), ["far"] = new(0.286f, 0.303f, 0.111f), ["slope"] = new(0.266f, 0.289f, 0.113f), ["road"] = new(0.336f, 0.356f, 0.130f), ["pond"] = new(0.292f, 0.308f, 0.111f) };
    static void Stand(WorldFrame f, Land l, int id, float x, float z, float yaw) { Add(f, day, id, x, z, yaw, y: Country.Height(x, z), shadow: false); ref var k = ref System.Runtime.InteropServices.CollectionsMarshal.AsSpan(f.Kith)[^1]; f.Walkers.Add(new(k.Centre with { Y = Home.Y + Country.Height(x, z) }, .5f)); f.Shadows.Add(new ShadowDraw { Centre = Home + On(x, z, 0), Radius = .4f, Height = .7f, Alpha = .5f }); }
    static ThicketDraw Bush(Land l, ThicketKind kind, float x, float z, float radius) => Grown(l, kind, x, z, radius);
    /// <summary>Round something the server has put there nothing stands, and right beside that round everything does.</summary>
    static void Roomy(WorldRenderer r)
    {
        const int w = 1720, h = 720; var l = Ground(kind: MeadowKind.Lush); var g = new Glade(l, On(0, 8, 4.5f), On(0, -3, 0), w, h); var before = Graze(r, g, g.Frame()); var f = g.Frame(); f.Bare.Add(new(Home + On(-1, -2, 0), 3)); var px = Graze(r, g, f); Save("meadow-room.png", px, w); int inside = 0, left = 0, near = 0, kept = 0;
        for (int i = 0; i < px.Length; i += 3) { if (float.IsInfinity(g.Z[i])) continue; var p = g.Cam.Eye - Home + g.Cam.Ray((i % w + .5f) / w, (i / w + .5f) / h) * g.Z[i]; if (MathF.Abs(p.Y - Country.Height(p.X, p.Z)) > .05f) continue; float d = new Vector2(p.X + 1, p.Z + 2).Length(); bool on = Vector3.Distance(new(px[i].X, px[i].Y, px[i].Z), g.Px[i]) > .006f, had = Vector3.Distance(new(before[i].X, before[i].Y, before[i].Z), g.Px[i]) > .006f; if (!had) continue; if (d < 2 && p.Z > -3) { inside++; if (on) left++; } else if (d is > 5 and < 8) { near++; if (on) kept++; } }
        Ok(inside > 2000 && left < inside * .12f && near > 2000 && kept > near * .9f, $"an aetheryte gets room: of the ground under it {100 * left / Math.Max(1, inside)}% is still covered, beside it {100 * kept / Math.Max(1, near)}%");
    }
    /// <summary>Small kith in the grass: their feet may hide, their faces not.</summary>
    static void Faces(WorldRenderer r)
    {
        const int w = 1720, h = 720; var l = Ground(kind: MeadowKind.Lush); l.Person = new(3.4f, -1); var g = new Glade(l, On(0, 6.5f, 2.9f), On(0, -4, .3f), w, h); (int Id, float X, float Z, float Scale)[] who = [(8, -3.4f, 1.2f, .5f), (1, -1.3f, .6f, .4f), (5, .8f, 1.0f, .5f), (16, 2.2f, -2.6f, .6f), (30, -2.2f, -3.2f, .7f)]; WorldFrame With(bool kith) { var f = g.Frame(); if (kith) foreach (var q in who) { Add(f, day, q.Id, q.X, q.Z, .2f, q.Scale, y: Country.Height(q.X, q.Z), shadow: false); f.Walkers.Add(new(Home + On(q.X, q.Z, 0), .35f)); } return f; }
        MeadowPainter.Enabled = false; var alone = Graze(r, g, With(true), frames: 1); MeadowPainter.Enabled = true; var px = Graze(r, g, With(true), frames: 50); Save("meadow-small-kith.png", px, w); string said = ""; bool fine = true; var vp = g.Cam.VP; foreach (var q in who)
        {
            var m = Kithlight.Core.Models.KithModels.Get(q.Id); float tall = (m.Height + m.Hover) * q.Scale; Vector2 At(float y) { var c = Vector4.Transform(new Vector4(Home + On(q.X, q.Z, y), 1), vp); return new((c.X / c.W * .5f + .5f) * w, (.5f - c.Y / c.W * .5f) * h); } var head = At(tall); var feet = At(0); int all = 0, hid = 0; float wide = (feet.Y - head.Y) * .8f; for (int y = (int)head.Y; y < (int)float.Lerp(head.Y, feet.Y, .45f); y++) for (int x = (int)(head.X - wide); x < head.X + wide; x++) { int i = y * w + x; if (i < 0 || i >= px.Length || Vector3.Distance(new(alone[i].X, alone[i].Y, alone[i].Z), g.Px[i]) < .04f) continue; all++; if (Vector4.Distance(alone[i], px[i]) > .04f) hid++; } fine &= all > 40 && hid < all * .2f; said += $" {100 * hid / Math.Max(1, all)}% of {tall:F2} yalms";
        }
        Ok(fine, $"of the upper half of small kith the grass hides:{said}");
    }
    /// <summary>The grass takes its light from the ground FFXIV drew: in a picture half as bright it is half as bright, on every kind of picture, and where nobody can see the ground it does as its neighbours.</summary>
    static void Learned(WorldRenderer r)
    {
        const int w = 860, h = 360; var l = Ground(); float Bright(Glade g, Vector4[] px) { double sum = 0; int n = 0; for (int i = w * h / 2; i < px.Length; i++) if (Vector4.Distance(px[i], new(g.Px[i], px[i].W)) > .01f) { sum += px[i].X + px[i].Y + px[i].Z; n++; } return (float)(sum / Math.Max(1, n)); }
        var g = new Glade(l, On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); float full = Bright(g, Graze(r, g, g.Frame(), frames: 40)); for (int i = 0; i < g.Px.Length; i++) g.Px[i] *= .55f; var z = g.Depth(); float half = Bright(g, Graze(r, g, g.Frame(), frames: 60, z: z)); Ok(half / full is > .48f and < .64f, $"in a picture of .55 the brightness the grass has {half / full:F2} of it");
        foreach (var f in new[] { DXGI_FORMAT.DXGI_FORMAT_B8G8R8A8_UNORM, DXGI_FORMAT.DXGI_FORMAT_B8G8R8A8_TYPELESS, DXGI_FORMAT.DXGI_FORMAT_R10G10B10A2_UNORM, DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT }) { var pic = g.Picture(f); var fr = g.Frame(); bool ok = true; ok &= rig.Draw(r, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, fr); ok &= r.Problem is null && r.MeadowTrouble is null; float b = Bright(g, rig.Read(pic)); Free((nint)pic); Ok(ok && MathF.Abs(b / half - 1) < .06f, $"{f}: {b / half:F2} times as bright as on the usual picture {r.Problem}{r.MeadowTrouble}"); }
        Free((nint)z); var none = r.DrawApart(rig.C, w, h, null, default, true, g.Cam.VP, g.Cam.Eye, g.Frame()); Ok(none != null && r.Problem is null && r.MeadowTrouble is null && r.Meadow!.Shown == 0, "drawn apart, to lie over the interface, there is no meadow");
    }
    /// <summary>Everything on the context is as it was, nothing of the game's is held, and it all goes when the renderer goes.</summary>
    static void Mended(WorldRenderer r, MeadowPainter grass)
    {
        const int w = 640, h = 360; var g = new Glade(Ground(), On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); var z = g.Depth(); var pic = g.Picture(); MeadowPainter.Source = g.L; var view = Gpu.TargetView(rig.D, pic, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM); grass.Ready(rig.C, g.Cam.VP, g.Cam.Eye, h); var other = Gpu.Buffer(rig.D, 256, Gpu.Shader | Gpu.Vertex, null, 0, true); var sm = new D3D11_VIEWPORT { Width = 77, Height = 33, MaxDepth = .5f }; var c = rig.C; c->ClearState(); c->RSSetViewports(1, &sm); uint st = 12, of = 24; c->IASetVertexBuffers(1, 1, &other, &st, &of); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_LINELIST); c->OMSetRenderTargets(1, &view, null);
        var was = rig.State(); var f = g.Frame(); bool drew = r.Draw(c, view, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, f); var now = rig.State(); var wrong = was.Keys.Union(now.Keys).Where(k => was.GetValueOrDefault(k) != now.GetValueOrDefault(k)).ToList(); Ok(drew && grass.Shown > 0 && wrong.Count == 0, $"{was.Count} pieces of state are back in place {string.Join(", ", wrong.Take(6))}"); c->ClearState(); Free((nint)other);
        rig.Finish(); void Once() { using var q = new WorldRenderer(rig.D); q.Meadow!.Ready(rig.C, g.Cam.VP, g.Cam.Eye, h); var fr = g.Frame(); rig.Draw(q, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, fr); rig.Draw(q, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, fr); } Once(); c->ClearState(); rig.Finish(); uint d0 = Rig.Refs(rig.D), c0 = Rig.Refs(rig.C), p0 = Rig.Refs(pic), z0 = Rig.Refs(z); GC.Collect(); long m0 = Process.GetCurrentProcess().PrivateMemorySize64; for (int i = 0; i < 5; i++) Once(); c->ClearState(); rig.Finish(); GC.Collect(); long mm = Process.GetCurrentProcess().PrivateMemorySize64; for (int i = 0; i < 5; i++) Once(); c->ClearState(); rig.Finish(); GC.Collect(); long m1 = Process.GetCurrentProcess().PrivateMemorySize64;
        Ok(d0 == Rig.Refs(rig.D) && c0 == Rig.Refs(rig.C) && p0 == Rig.Refs(pic) && z0 == Rig.Refs(z) && m1 - mm < 30_000_000, $"10 meadows made and thrown away: device {d0}>{Rig.Refs(rig.D)}, context {c0}>{Rig.Refs(rig.C)}, picture {p0}>{Rig.Refs(pic)}, depth {z0}>{Rig.Refs(z)} holds, memory {(mm - m0) / 1048576.0:+0.0;-0.0} MB after five, {(m1 - mm) / 1048576.0:+0.0;-0.0} after five more"); view->Release(); Free((nint)pic, (nint)z);
    }
    sealed class Broken : IMeadowSource { public uint Territory { get; set; } public MeadowTile? Tile(int x, int z) => throw new InvalidOperationException("no such file"); public bool Coming(int x, int z) => true; }
    /// <summary>Off is off, and when the ground can't be read only the meadow stays away.</summary>
    static void Silent(WorldRenderer old)
    {
        const int w = 640, h = 360; var g = new Glade(Ground(), On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); var z = g.Depth(); MeadowPainter.Source = g.L; int Drawn(WorldRenderer r, WorldFrame f) { var pic = g.Picture(); var was = rig.Bytes(pic, out _); rig.Draw(r, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, f); int n = Changed(was, rig.Bytes(pic, out _)); Free((nint)pic); return n; }
        MeadowPainter.Enabled = false; int off = Drawn(old, g.Frame()); MeadowPainter.Enabled = true; Ok(off == 0, $"switched off it changes {off} pixels"); using var r = new WorldRenderer(rig.D); MeadowPainter.Source = new Broken(); var f = g.Frame(); f.Thickets.Add(Bush(g.L, ThicketKind.Reeds, 0, 0, 4)); Stand(f, g.L, 8, 1, 2, 0); r.Ready(f); int n = Drawn(r, f); Ok(r.MeadowTrouble is "no such file" && r.Problem is null && r.Shown == 1 && r.Thickets!.Shown == 1 && n > 2000, $"when its ground can't be read ({r.MeadowTrouble}) thickets and kith are drawn all the same ({n} pixels)"); MeadowPainter.Source = g.L; Free((nint)z);
    }
    /// <summary>At the director's size, beside 60 kith and 12 thickets.</summary>
    static void MeadowSpeed(WorldRenderer r)
    {
        if (r.Meadow is not { } grass) return; const int w = 3440, h = 1440; var l = Ground(); var g = new Glade(l, On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); var z = g.Depth(); var pic = g.Picture(); MeadowPainter.Source = l; var size = new Vector2(w, h); try
        {
            // The squares are made beforehand, as the game's side makes them on its own workers. Before each frame the card, which here is the processor, gets to finish: what is measured is our work and not its queue.
            int hx = (int)MathF.Floor(Home.X / 32), hz = (int)MathF.Floor(Home.Z / 32); Parallel.For(-15, 18, x => { for (int q = -15; q < 16; q++) l.Tile(hx + x, hz + q); }); IMeadowSource all = l; int bx = (int)MathF.Floor(Home.X / 128), bz = (int)MathF.Floor(Home.Z / 128); Parallel.For(-14, 15, x => { for (int q = -14; q < 15; q++) all.Broad(bx + x, bz + q); }); var f = g.Frame(); var took = new List<(double All, double Card)>(); int kb = 0, frames = 0; void One(in Cam cam, WorldFrame f) { rig.Finish(); rig.Draw(r, pic, z, size, true, cam.VP, cam.Eye, f); took.Add((grass.Took, grass.TookCard)); kb = Math.Max(kb, grass.Put0); f.Time += .016f; frames++; }
            string Said() { var o = took.OrderBy(t => t.All).ToList(); var (m, n, w0) = (o[o.Count / 2], o[(int)(o.Count * .95)], o[^1]); return $"{m.All:F2} ms in the middle, {n.All:F2} in the worst twentieth, {w0.All:F2} at worst (of it inside Direct3D {m.Card:F2}, {n.Card:F2}, {w0.Card:F2}), at most {kb} KB put on the card in a frame"; } /* a shared test machine that also plays the graphics card: the middle is ours, and the worst twentieth may be a neighbour's */ bool Quick(bool high) { var o = took.Select(t => t.All - t.Card).Order().ToList(); return o[o.Count / 2] < (high ? 1.5 : 1) && o[(int)(o.Count * .95)] < (high ? 2 : 1.6); }
            Lavish.Level = 1; {   // Seen small, or the processor in place of a card would draw for minutes: what is put on the card is the same
                var g0 = new Glade(l, On(0, 8, 3.1f), On(1.2f, -6, .6f), 430, 180); var p0 = g0.Picture(); var z0 = g0.Depth(); void Some() { rig.Finish(); rig.Draw(r, p0, z0, new(430, 180), true, g0.Cam.VP, g0.Cam.Eye, f); took.Add((grass.Took, grass.TookCard)); kb = Math.Max(kb, grass.Put0); f.Time += .016f; frames++; } Some(); took.Clear(); do Some(); while (grass.Waiting > 0 && frames < 6000); Free((nint)p0, (nint)z0);
            } Ok(grass.Waiting == 0 && grass.Problem is null && kb <= 260, $"a new zone is overgrown after {frames} frames: {Said()}");
            for (int detail = 0; detail < 3; detail++)
            {
                Lavish.Level = detail; grass.Ready(rig.C, g.Cam.VP, g.Cam.Eye, h); int before = frames; for (int i = 0; i < 20 && (i < 6 || grass.Waiting > 0); i++) { One(g.Cam, f); f.Time += .1f; if (grass.Waiting > 0) Thread.Sleep(20); } Console.WriteLine($"       detail {detail}: settled for {frames - before} frames, {grass.Waiting} squares to come, {grass.Kept} kept, {grass.KeptClose} fine"); took.Clear(); kb = 0; for (int i = 0; i < 12; i++) One(g.Cam, f); rig.Finish(); long was = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 3; i++) { rig.Draw(r, pic, z, size, true, g.Cam.VP, g.Cam.Eye, f); f.Time += .016f; } long made = GC.GetAllocatedBytesForCurrentThread() - was; rig.Finish(); int most = MeadowField.Details[detail].Most; Ok(grass.Triangles <= most && grass.Calls <= 90 && grass.Memory + grass.PictureMemory < 150 << 20 && made == 0 && grass.Waiting == 0 && Quick(detail == 2), $"{w}x{h}, detail {detail}, all squares there, {(detail == 2 ? "1.5 ms in the middle and 2" : "1 ms in the middle and 1.6")} in the worst twentieth allowed: {Said()}; {made} bytes of garbage; coarsened to {grass.Ease:F2}; {grass}"); Console.WriteLine("       " + Work(() => rig.Draw(r, pic, z, size, true, g.Cam.VP, g.Cam.Eye, f))); var p2 = g.Picture(); rig.Draw(r, p2, z, size, true, g.Cam.VP, g.Cam.Eye, f); Save($"meadow-wide-{detail}.png", rig.Read(p2), w); Free((nint)p2);
            }
            Lavish.Level = 1; for (int i = 0; i < 10; i++) One(g.Cam, f); took.Clear(); kb = 0; int late = 0, n0 = 0; for (float x = 0; x < 14; x += .16f) { var e = On(x, 8 + 3 * MathF.Sin(x * .1f), 3.1f); var cam = new Cam(Home + e, Home + e + new Vector3(1, -.22f, -.3f), w, h); One(cam, f); n0++; if (grass.Waiting > 0) late++; } Ok(Quick(false) && grass.Problem is null, $"walking 14 yalms at 10 a second: {Said()}; in {100 * late / n0}% of the frames a square was on its way; at the end {grass}");
        }
        finally { Lavish.Level = 1; MeadowPainter.Source = null; Free((nint)z, (nint)pic); }
    }
}
