using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows; using Country = Land;
/// <summary>The meadow with real Direct3D: pictures to look at, and checks by numbers. What needs no card is checked in tests/MeadowTest.</summary>
static unsafe partial class Program
{
    /// <summary>A view of the made-up land.</summary>
    sealed class Glade
    {
        public readonly Land L; public readonly Cam Cam; public readonly int W, H; public readonly Vector3[] Px; public readonly float[] Z;
        public Glade(Land l, Vector3 eye, Vector3 at, int w, int h, float fov = .78f) { L = l; W = w; H = h; Cam = new(Home + eye, Home + at, w, h, fov); var c = Cam; var px = new Vector3[w * h]; var z = new float[w * h]; Parallel.For(0, h, y => { for (int x = 0; x < w; x++) { var d = c.Ray((x + .5f) / w, (y + .5f) / h); var t = l.Trace(eye, d); z[y * w + x] = t.T; px[y * w + x] = l.Shade(eye, d, t); } }); Px = px; Z = z; }
        public ID3D11Texture2D* Depth() { var (z, w, c) = (Z, W, Cam); return rig.Depth((x, y) => c.Z(z[y * w + x]), W, H, W, H); } public ID3D11Texture2D* Picture(DXGI_FORMAT f = DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM) => rig.Picture(W, H, Px, f);
        public WorldFrame Frame(float time = 9) { var f = new WorldFrame { Time = time, Light = L.Light }; if (L.Person is { } p) f.Walkers.Add(new(Home + On(p.X, p.Y, 0), .45f)); return f; }
    }
    static Vector3 On(float x, float z, float up) => new(x, Country.Height(x, z) + up, z);
    static Land Ground(float hour = 12, MeadowKind? kind = null) => new(kind, hour) { Home = Home with { X = MathF.Round(Home.X / 32) * 32, Z = MathF.Round(Home.Z / 32) * 32 } };
    static Vector4[] Graze(WorldRenderer r, Glade g, WorldFrame f, string? what = null, int frames = 12, ID3D11Texture2D* z = null)
    {
        bool mine = z == null; if (mine) z = g.Depth(); MeadowPainter.Source = g.L; r.Ready(f); r.Meadow?.Ready(rig.C, g.Cam.VP, g.Cam.Eye, (uint)g.H); Vector4[] px = []; bool ok = true; for (int i = 0; i < frames; i++) { var pic = g.Picture(); ok &= rig.Draw(r, pic, z, new(g.W, g.H), true, g.Cam.VP, g.Cam.Eye, f); if (i == frames - 1) px = rig.Read(pic); Free((nint)pic); f.Time += .016f; } if (mine) Free((nint)z);
        if (what != null) Ok(ok && r.Problem is null && r.MeadowTrouble is null && r.Meadow!.Shown > 0, $"{what} draws: {r.Meadow}{r.Problem}"); return px;
    }
    static int Meadows(WorldRenderer r) { Meadow(r); r.Dispose(); foreach (var m in rig.Complaints().Distinct().Take(20)) Ok(false, "Direct3D: " + m); rig.Dispose(); rig = new Rig(false); r = new WorldRenderer(rig.D); MeadowSpeed(r); r.Dispose(); rig.Dispose(); Console.WriteLine($"{good} checks passed, {bad} failed"); return bad > 0 ? 1 : 0; }
    static void Meadow(WorldRenderer r)
    {
        if (r.Meadow is not { } grass) { Ok(false, "a meadow can be drawn: " + r.MeadowTrouble); return; } try
        {
            const int w = 1720, h = 720; foreach (var (name, hour) in new[] { ("day", 12f), ("dusk", 19), ("night", 0) }) { var l = Ground(hour); var g = new Glade(l, On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); var f = g.Frame(); Stand(f, l, 8, -2.2f, 1.6f, .5f); Save($"meadow-{name}.png", Graze(r, g, f, $"the meadow by {name}"), w); }
            var day = Ground();
            {   // A thicket in it: taller, stranger, and no grass of the meadow inside
                var g = new Glade(day, On(0, 9, 3.3f), On(-1, -6, .5f), w, h); var f = g.Frame(); f.Thickets.Add(Bush(day, ThicketKind.LanternGrass, -4, -1.5f, 7)); Save("meadow-thicket.png", Graze(r, g, f, "the meadow with a thicket"), w); f.Thickets[0] = f.Thickets[0] with { Height = .3f, From = Home + On(-4, -1.5f, 0) }; Stand(f, day, 8, -5.2f, .4f, .6f); Stand(f, day, 5, -2.6f, -3.2f, -2.4f); Save("meadow-battle.png", Graze(r, g, f), w);
            }
            foreach (var (name, eye, at) in new[] { ("far", On(-62, 26, 7), On(20, -60, 0)), ("slope", On(38, -62, 2.6f), On(70, -96, -1)), ("road", On(-6, -7.5f, 1.9f), On(3, -17, .1f)), ("pond", On(24, -18, 3), On(35, -32, 0)) }) { var g = new Glade(day, eye, at, w, h); Save($"meadow-{name}.png", Graze(r, g, g.Frame(), name), w); }
            Learned(r); Mended(r, grass); Silent(r);
        }
        finally { MeadowPainter.Source = null; MeadowPainter.Battles = []; }
    }
    static void Stand(WorldFrame f, Land l, int id, float x, float z, float yaw) { Add(f, day, id, x, z, yaw, y: Country.Height(x, z), shadow: false); ref var k = ref System.Runtime.InteropServices.CollectionsMarshal.AsSpan(f.Kith)[^1]; f.Walkers.Add(new(k.Centre with { Y = Home.Y + Country.Height(x, z) }, .5f)); f.Shadows.Add(new ShadowDraw { Centre = Home + On(x, z, 0), Radius = .4f, Height = .7f, Alpha = .5f }); }
    static ThicketDraw Bush(Land l, ThicketKind kind, float x, float z, float radius) { const int side = 33; var g = new float[side * side]; for (int j = 0; j < side; j++) for (int i = 0; i < side; i++) { float gx = x - radius + i * 2 * radius / (side - 1), gz = z - radius + j * 2 * radius / (side - 1); g[j * side + i] = l.CoverAt(gx, gz) > 0 ? Home.Y + Country.Height(gx, gz) : float.NaN; } return new ThicketDraw { Shape = new Thicket("m", 1, Home.X + x, Home.Z + z, radius, kind, 7996), Ground = g, Side = side, Alpha = 1 }; }
    /// <summary>The grass takes its light from the ground FFXIV drew: in a picture half as bright it is half as bright, on every kind of picture, and where nobody can see the ground it does as its neighbours.</summary>
    static void Learned(WorldRenderer r)
    {
        const int w = 860, h = 360; var l = Ground(); float Bright(Glade g, Vector4[] px) { double sum = 0; int n = 0; for (int i = w * h / 2; i < px.Length; i++) if (Vector4.Distance(px[i], new(g.Px[i], px[i].W)) > .01f) { sum += px[i].X + px[i].Y + px[i].Z; n++; } return (float)(sum / Math.Max(1, n)); }
        var g = new Glade(l, On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); float full = Bright(g, Graze(r, g, g.Frame(), frames: 40)); for (int i = 0; i < g.Px.Length; i++) g.Px[i] *= .55f; var z = g.Depth(); float half = Bright(g, Graze(r, g, g.Frame(), frames: 60, z: z)); Ok(half / full is > .48f and < .64f, $"in a picture of .55 the brightness the grass has {half / full:F2} of it");
        foreach (var f in new[] { DXGI_FORMAT.DXGI_FORMAT_B8G8R8A8_UNORM, DXGI_FORMAT.DXGI_FORMAT_B8G8R8A8_TYPELESS, DXGI_FORMAT.DXGI_FORMAT_R10G10B10A2_UNORM, DXGI_FORMAT.DXGI_FORMAT_R16G16B16A16_FLOAT }) { var pic = g.Picture(f); var fr = g.Frame(); bool ok = true; ok &= rig.Draw(r, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, fr); ok &= r.Problem is null && r.MeadowTrouble is null; float b = Bright(g, rig.Read(pic)); Free((nint)pic); Ok(ok && MathF.Abs(b / half - 1) < .06f, $"{f}: {b / half:F2} times as bright as on the usual picture {r.Problem}{r.MeadowTrouble}"); }
        Free((nint)z); var none = r.DrawApart(rig.C, w, h, null, default, true, g.Cam.VP, g.Cam.Eye, g.Frame()); Ok(none != null && r.Problem is null && r.MeadowTrouble is null && r.Meadow!.Shown > 0, "without the scene's depth, drawn apart, it still grows");
    }
    /// <summary>Everything on the context is as it was, nothing of the game's is held, and it all goes when the renderer goes.</summary>
    static void Mended(WorldRenderer r, MeadowPainter grass)
    {
        const int w = 640, h = 360; var g = new Glade(Ground(), On(0, 8, 3.1f), On(1.2f, -6, .6f), w, h); var z = g.Depth(); var pic = g.Picture(); MeadowPainter.Source = g.L; var view = Gpu.TargetView(rig.D, pic, DXGI_FORMAT.DXGI_FORMAT_R8G8B8A8_UNORM); grass.Ready(rig.C, g.Cam.VP, g.Cam.Eye, h); var other = Gpu.Buffer(rig.D, 256, Gpu.Shader | Gpu.Vertex, null, 0, true); var sm = new D3D11_VIEWPORT { Width = 77, Height = 33, MaxDepth = .5f }; var c = rig.C; c->ClearState(); c->RSSetViewports(1, &sm); uint st = 12, of = 24; c->IASetVertexBuffers(1, 1, &other, &st, &of); c->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D11_PRIMITIVE_TOPOLOGY_LINELIST); c->OMSetRenderTargets(1, &view, null);
        var was = rig.State(); var f = g.Frame(); bool drew = r.Draw(c, view, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, f); var now = rig.State(); var wrong = was.Keys.Union(now.Keys).Where(k => was.GetValueOrDefault(k) != now.GetValueOrDefault(k)).ToList(); Ok(drew && grass.Shown > 0 && wrong.Count == 0, $"{was.Count} pieces of state are back in place {string.Join(", ", wrong.Take(6))}"); c->ClearState(); Free((nint)other);
        rig.Finish(); void Once() { using var q = new WorldRenderer(rig.D); q.Meadow!.Ready(rig.C, g.Cam.VP, g.Cam.Eye, h); var fr = g.Frame(); rig.Draw(q, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, fr); rig.Draw(q, pic, z, new(w, h), true, g.Cam.VP, g.Cam.Eye, fr); } Once(); c->ClearState(); rig.Finish(); uint d0 = Rig.Refs(rig.D), c0 = Rig.Refs(rig.C), p0 = Rig.Refs(pic), z0 = Rig.Refs(z); GC.Collect(); long m0 = Process.GetCurrentProcess().PrivateMemorySize64; for (int i = 0; i < 5; i++) Once(); c->ClearState(); rig.Finish(); GC.Collect(); long m1 = Process.GetCurrentProcess().PrivateMemorySize64;
        Ok(d0 == Rig.Refs(rig.D) && c0 == Rig.Refs(rig.C) && p0 == Rig.Refs(pic) && z0 == Rig.Refs(z), $"5 meadows made and thrown away: device {d0}>{Rig.Refs(rig.D)}, context {c0}>{Rig.Refs(rig.C)}, picture {p0}>{Rig.Refs(pic)}, depth {z0}>{Rig.Refs(z)} holds, memory {(m1 - m0) / 1048576.0:+0.0;-0.0} MB"); view->Release(); Free((nint)pic, (nint)z);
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
            for (int x = -9; x < 9; x++) for (int q = -9; q < 9; q++) l.Tile((int)MathF.Floor(Home.X / 32) + x, (int)MathF.Floor(Home.Z / 32) + q); var f = g.Frame(); int frames = 0; var times = new List<double>(); do { long t = Stopwatch.GetTimestamp(); rig.Draw(r, pic, z, size, true, g.Cam.VP, g.Cam.Eye, f); times.Add(grass.Took); f.Time += .016f; frames++; rig.Finish(); } while (grass.Waiting > 0 && frames < 400); Ok(grass.Waiting == 0 && grass.Problem is null, $"a new zone is overgrown after {frames} frames; the longest took {times.Max():F2} ms, the middle one {times.Order().ElementAt(times.Count / 2):F2} ms of ours");
            for (int detail = 0; detail < 3; detail++) { Lavish.Level = detail; for (int i = 0; i < 40; i++) { rig.Draw(r, pic, z, size, true, g.Cam.VP, g.Cam.Eye, f); f.Time += .05f; if (grass.Waiting > 0) Thread.Sleep(5); } rig.Finish(); long was = GC.GetAllocatedBytesForCurrentThread(); double took = 0; var sw = Stopwatch.StartNew(); for (int i = 0; i < 4; i++) { rig.Draw(r, pic, z, size, true, g.Cam.VP, g.Cam.Eye, f); took += grass.Took; f.Time += .016f; } long made = GC.GetAllocatedBytesForCurrentThread() - was; rig.Finish(); var (_, _, most) = MeadowField.Details[detail]; Ok(grass.Triangles <= most && grass.Calls <= 60 && made == 0, $"{w}x{h}, detail {detail}: {grass}, coarsened to {grass.Ease:F2}; {took / 4:F2} ms of ours, {sw.Elapsed.TotalMilliseconds / 4:F0} ms with the drawing done by the processor, {made} bytes of garbage"); Console.WriteLine("       " + Work(() => rig.Draw(r, pic, z, size, true, g.Cam.VP, g.Cam.Eye, f))); var p2 = g.Picture(); rig.Draw(r, p2, z, size, true, g.Cam.VP, g.Cam.Eye, f); Save($"meadow-wide-{detail}.png", rig.Read(p2), w); Free((nint)p2); }
        }
        finally { Lavish.Level = 1; MeadowPainter.Source = null; Free((nint)z, (nint)pic); }
    }
}
