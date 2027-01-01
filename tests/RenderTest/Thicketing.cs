using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
/// <summary>Thickets: pictures of all eight kinds to look at, and checks by numbers.</summary>
static unsafe partial class Program
{
    /// <summary>A thicket in the made-up corner. Its ground follows the steps and the slope, and has holes where the wall and the pillar stand.</summary>
    static ThicketDraw Patch(Scene s, ThicketKind kind, float x, float z, float radius, uint seed = 11, float alpha = 1, Func<float, float, float>? ground = null, int side = 33)
    {
        ground ??= static (x, z) => x is > -1.6f and < 3.6f && z is > -4.9f and < -3.6f || x is > 4.3f and < 5.4f && z is > -1.6f and < -.5f ? float.NaN : Scene.Floor(x, z);
        var g = new float[side * side]; for (int j = 0; j < side; j++) for (int i = 0; i < side; i++) g[j * side + i] = s.Home.Y + ground(x - radius + i * 2 * radius / (side - 1), z - radius + j * 2 * radius / (side - 1)); return new ThicketDraw { Shape = new Thicket($"t{(int)kind}_{seed}", 1, s.Home.X + x, s.Home.Z + z, radius, kind, seed * 7919 + 77), Ground = g, Side = side, Alpha = alpha };
    }
    static Vector4[] Shoot(WorldRenderer r, Shot shot, ID3D11Texture2D* z, WorldFrame f, string? what = null) { var pic = shot.Picture(); bool ok = Paint(r, shot, pic, z, 1, f); if (what != null) Ok(ok && r.Problem is null && r.ThicketTrouble is null, $"{what} draws ({r.Thickets?.Shown} thickets, {r.Thickets?.Plants} plants, {r.Thickets?.Triangles} triangles){r.Problem}{r.ThicketTrouble}"); var px = rig.Read(pic); Free((nint)pic); return px; }
    static int Diff(Vector4[] a, Vector4[] b, float by = .02f) { int n = 0; for (int i = 0; i < a.Length; i++) if (Vector4.Distance(a[i], b[i]) > by) n++; return n; }
    static void Sheet(string name, List<Vector4[]> all, int w, int h, int across, bool half = false) { if (half) { all = all.Select(a => { var o = new Vector4[w / 2 * (h / 2)]; for (int y = 0; y < h / 2; y++) for (int x = 0; x < w / 2; x++) { int i = y * 2 * w + x * 2; o[y * (w / 2) + x] = (a[i] + a[i + 1] + a[i + w] + a[i + w + 1]) / 4; } return o; }).ToList(); w /= 2; h /= 2; } var o = new Vector4[w * across * h * ((all.Count + across - 1) / across)]; for (int k = 0; k < all.Count; k++) for (int y = 0; y < h; y++) Array.Copy(all[k], y * w, o, ((k / across * h + y) * across + k % across) * w, w); Save(name, o, w * across); }

    static void Thicket(WorldRenderer r)
    {
        if (r.Thickets is not { } grow) { Ok(false, "thickets can be drawn: " + r.ThicketTrouble); return; }
        var kinds = Enum.GetValues<ThicketKind>(); int w = 1280, h = 800;
        foreach (var s in new[] { day, night })
        {   // As a player sees them: somebody in the growth, a kith beside, a wall behind
            string tag = s.Night ? "night" : "day"; var shot = new Shot(s, new(1.2f, 2.9f, 8.2f), new(.9f, .55f, .4f), w, h); var z = shot.Depth(tw: w, th: h); var near = new Shot(s, new(-.6f, .95f, 5.4f), new(-.3f, .52f, 2.4f), w, h); var nz = near.Depth(tw: w, th: h); List<Vector4[]> all = new(), close = new();
            foreach (var k in kinds) { var f = Frame(s); f.Time = 5 + (int)k; f.Thickets.Add(Patch(s, k, .4f, .6f, 5, (uint)k + 3)); f.Walkers.Add(new(s.Home + new Vector3(1.1f, 0, 1.6f), .3f)); f.Walkers.Add(new(s.Home + new Vector3(-1.4f, 0, 1.2f), .3f)); Add(f, s, 8, -1.4f, 1.2f, .5f); all.Add(Shoot(r, shot, z, f, $"{tag}: {k}")); close.Add(Shoot(r, near, nz, f)); } Sheet($"thicket_{tag}.png", all, w, h, 2, true); Sheet($"thicket_{tag}_near.png", close, w, h, 2, true); Free((nint)z, (nint)nz);
        }
        foreach (var s in new[] { day, night })
        {   // All eight from thirty yalms away, on open ground
            var shot = new Shot(s, new(-20, 7.5f, 60), new(-20, 1, 31), 1600, 700); var z = shot.Depth(tw: 1600, th: 700); var f = Frame(s); for (int i = 0; i < 8; i++) f.Thickets.Add(Patch(s, kinds[i], -37.5f + i % 4 * 11 + i / 4 * 4, 34.5f - i / 4 * 13, 5.4f, (uint)i + 20, ground: (_, _) => 0)); var px = Shoot(r, shot, z, f, "all eight, thirty yalms off"); Save($"thicket_far_{(s.Night ? "night" : "day")}.png", px, 1600); Free((nint)z);
        }
        Views(r); Lying(r); Switch(r, grow); Hides(r, grow); Moves(r); Odd(r, grow); Steady(r);
        {   // The sketch for the old painter
            var into = new Stroke[90]; var feet = new Vector4[] { new(Home + new Vector3(-1, 0, 0), .4f) }; bool fine = true; long was = 0; foreach (var k in kinds) { var t = Patch(day, k, 0, 0, 6, (uint)k, ground: (x, _) => x > 3 ? float.NaN : 0); if (k == kinds[1]) was = GC.GetAllocatedBytesForCurrentThread(); int n = ThicketSketch.Fill(t, 3, feet, into); long made = GC.GetAllocatedBytesForCurrentThread() - was; fine &= n is > 40 and < 90; for (int i = 0; i < n; i++) { var q = into[i]; fine &= t.Shape.Holds(q.Root.X, q.Root.Z) && q.Root.X - Home.X <= 3.01f && q.Tip.Y - q.Root.Y is > .2f and < 1.3f; } was = GC.GetAllocatedBytesForCurrentThread(); ThicketSketch.Fill(t, 3, feet, into); fine &= GC.GetAllocatedBytesForCurrentThread() == was; } Ok(fine && ThicketSketch.Fill(default, 0, feet, into) == 0, "the sketch for the old painter stays inside the rim, off missing ground, and makes no garbage");
        }
    }
    /// <summary>The soil alone: what is there with plants of no height worth speaking of, seen where the plants themselves are not.</summary>
    static Vector4[] Soil(WorldRenderer r, Shot shot, ID3D11Texture2D* z, WorldFrame f) { var grow = r.Thickets!; grow.Bare = true; try { return Shoot(r, shot, z, f); } finally { grow.Bare = false; } }
    /// <summary>Somebody battles in there: the field lies low, still closed, and hides nobody. Near and far, by day and by night.</summary>
    static void Lying(WorldRenderer r)
    {
        const float Low = .3f; var centre = Home + new Vector3(-.6f, 0, .6f); (int Id, float X, float Z, float Yaw)[] four = [(8, -2.6f, 2.6f, 2.6f), (5, -.4f, 3.0f, 2.8f), (14, -2.2f, -1.4f, -.3f), (1, .2f, -1.8f, .2f)];
        WorldFrame Fight(Scene s, ThicketKind? k, float height = Low, float alpha = 1, bool kith = true, float back = 0) { var f = Frame(s); f.Time = 9; f.Light.FogStart = 45; f.Light.FogEnd = 320; f.Light.FogMost = .35f; if (k is { } kind) f.Thickets.Add(Patch(s, kind, 0, 0, 9, (uint)kind + 3, alpha, side: 21) with { Height = height, From = centre }); f.Walkers.Add(new(s.Home + new Vector3(1.1f, 0, 1.6f), .45f)); foreach (var q in four) { f.Walkers.Add(new(s.Home + new Vector3(q.X, 0, q.Z), .6f)); if (kith) Add(f, s, q.Id, q.X, q.Z, q.Yaw, shadow: false); } return f; }
        foreach (var (tag, eye, fov, s) in new[] { ("day", new Vector3(.4f, 4.6f, 10.5f), .78f, day), ("night", new Vector3(.4f, 4.6f, 10.5f), .78f, night), ("far", new Vector3(-6, 9, 32), .30f, day) })
        {
            var air = new Scene(Home, s.Night) { Air = new(45, 275, .35f) }; var shot = new Shot(air, eye, new(-.4f, .3f, .2f), 1000, 560, fov: fov); var z = shot.Depth(tw: 1000, th: 560); var none = Shoot(r, shot, z, new WorldFrame { Light = Fight(air, null).Light }); var alone = Shoot(r, shot, z, Fight(air, null)); var all = new List<Vector4[]>(); string said = ""; bool fine = true; var e = shot.Cam.Eye - Home;
            foreach (var k in Enum.GetValues<ThicketKind>())
            {
                var px = Shoot(r, shot, z, Fight(air, k)); all.Add(px); int body = 0, hid = 0, legs = 0, legsHid = 0; for (int i = 1001; i < px.Length - 1001; i++)
                {   // Only what lies well inside a kith or a leg: along an edge the ground shines through and changes with it
                    bool gone = Vector4.Distance(alone[i], px[i]) > .03f; bool Kith(int i) => Vector4.Distance(alone[i], none[i]) > .05f; if (Kith(i)) { if (!Kith(i - 1) || !Kith(i + 1) || !Kith(i - 1000) || !Kith(i + 1000)) continue; body++; if (gone) hid++; continue; }
                    var ray = shot.Cam.Ray((i % 1000 + .5f) / 1000, (i / 1000 + .5f) / 560); var hit = Scene.Trace(e, ray); if (hit.What >= 5 && (e + ray * hit.T).Y < .45f) { legs++; if (gone) legsHid++; }
                }
                fine &= body > 300 && hid < body * .15f && legs > 20 && legsHid < legs * .45f; said += $" {k} {100 * hid / Math.Max(1, body)}%/{100 * legsHid / Math.Max(1, legs)}%";
            }
            Ok(fine, $"battle, {tag}: of four kith, and of a person's legs, hidden by a field that lies low:{said}"); Sheet($"grass_low_{tag}.png", all, 1000, 560, 2); Free((nint)z);
        }
        {   // Still a closed field? Without the scene's depth no soil is drawn, so what shows is plants alone.
            var shot = new Shot(day, new(0, 7, 12), new(0, 0, 0), 640, 400, ss: 1); string said = ""; bool fine = true; var e = shot.Cam.Eye - Home; foreach (var k in Enum.GetValues<ThicketKind>())
            {
                var t = Patch(day, k, 0, 0, 9, (uint)k + 3, ground: (_, _) => 0); float Share(float height, float alpha) { var f = Frame(day); f.Time = 9; f.Thickets.Add(t with { Height = height, Alpha = alpha, From = centre }); var px = Shoot(r, shot, null, f); int all = 0, on = 0; for (int i = 0; i < px.Length; i++) { var ray = shot.Cam.Ray((i % 640 + .5f) / 640, (i / 640 + .5f) / 400); var p = e + ray * (-e.Y / ray.Y); if (ray.Y >= 0 || p.X * p.X + p.Z * p.Z > MathF.Pow(t.Shape.Edge(MathF.Atan2(p.Z, p.X)) - 1.2f, 2)) continue; all++; if (Vector4.Distance(px[i], new(shot.Px[i], .5f)) > .03f) on++; } return on / (float)Math.Max(1, all); }
                float up = Share(1, 1), low = Share(Low, 1), was = Share(1, .2f); fine &= low > up * .85f && was < low * .75f; said += $" {k} {up:P0}, {low:P0} ({was:P0})";
            }
            Ok(fine, "ground covered by plants alone, standing and low (and by the old way, a fifth of the plants):" + said);
        }
        {   // The soil lies on the ground and not on feet: asked with the plants left away
            var shot = new Shot(day, new(1.4f, 1.3f, 4.6f), new(1.1f, .3f, 1.6f), 640, 400, ss: 1); var z = shot.Depth(tw: 640, th: 400); var none = Shoot(r, shot, z, new WorldFrame { Light = Frame(day).Light }); var f = Frame(day); var t = Patch(day, ThicketKind.LanternGrass, 1.1f, 1.6f, 5, 9, ground: (_, _) => 0); f.Thickets.Add(t); int feet = 0, painted = 0, floor = 0, laid = 0; var e = shot.Cam.Eye - Home; var px = Soil(r, shot, z, f); for (int i = 0; i < px.Length; i++) { var ray = shot.Cam.Ray((i % 640 + .5f) / 640, (i / 640 + .5f) / 400); var hit = Scene.Trace(e, ray); var at = e + ray * hit.T; bool c = Vector4.Distance(px[i], none[i]) > .03f; if (hit.What == 5 && at.Y < .3f && hit.N.Y < .3f) { feet++; if (c) painted++; } else if (hit.What == 1 && new Vector2(at.X - 1.1f, at.Z - 1.6f).Length() < 2.4f) { floor++; if (c) laid++; } } Ok(feet > 100 && painted < feet * .06f && laid > floor * .9f, $"soil covers {100 * laid / Math.Max(1, floor)}% of the ground and {100 * painted / Math.Max(1, feet)}% of somebody's feet"); Free((nint)z);
        }
        foreach (var k in new[] { ThicketKind.LanternGrass, ThicketKind.MistBells })
        {   // The clock starts again after an hour, and nothing may jump
            var shot = new Shot(night, new(0, 2.2f, 7), new(0, .5f, 0), 640, 400, ss: 1); Vector4[] At(float time) { var f = Frame(night); f.Time = time; f.Thickets.Add(Patch(night, k, 0, 0, 6, 9, ground: (_, _) => 0) with { Stir = 1, At = Home }); return Shoot(r, shot, null, f); } var a = At(0); int jump = Diff(a, At(3600), .03f), step = Diff(a, At(.033f), .03f), sec = Diff(a, At(1), .03f); Ok(jump < sec * .03f && step > 0, $"{k} when the clock starts again after an hour: {jump} pixels differ, against {step} from one frame to the next and {sec} in a second");
        }
        {   // Lying down, in six steps
            var shot = new Shot(day, new(.4f, 4.6f, 10.5f), new(-.4f, .3f, .2f), 1000, 420); var z = shot.Depth(tw: 1000, th: 420); var all = new List<Vector4[]>(); for (int i = 0; i < 6; i++) all.Add(Shoot(r, shot, z, Fight(day, ThicketKind.LanternGrass, 1 - .14f * i))); Sheet("grass_low_steps.png", all, 1000, 420, 2); Free((nint)z);
        }
    }
    /// <summary>Detail can be changed while playing: the next frame has it, and nothing is planted anew.</summary>
    static void Switch(WorldRenderer r, ThicketPainter grow)
    {
        var shot = new Shot(day, new(.4f, 2.6f, 8), new(0, .5f, 0), 1280, 720, ss: 1); var z = shot.Depth(tw: 1280, th: 720); var f = Frame(day); f.Thickets.Add(Patch(day, ThicketKind.LanternGrass, 0, 0, 9, ground: (_, _) => 0)); f.Thickets.Add(Patch(day, ThicketKind.Reeds, -40, -170, 9, 12, ground: (_, _) => 0)); var n = new long[3]; var seen = new int[3]; var all = new List<Vector4[]>(); int kept = 0;
        try { for (int d = 0; d < 3; d++) { ThicketPainter.Detail = d; all.Add(Shoot(r, shot, z, f)); n[d] = grow.Triangles; seen[d] = grow.Shown; if (d == 0) kept = grow.Kept; } } finally { ThicketPainter.Detail = 1; } Ok(n[0] < n[1] * .8 && n[1] < n[2] * .8 && seen[0] == 1 && seen[2] == 2 && grow.Kept == kept && r.ThicketTrouble is null, $"detail low, normal, high: {n[0]}, {n[1]}, {n[2]} triangles, {seen[0]}, {seen[1]}, {seen[2]} thickets in sight, none planted anew"); Sheet("grass_detail.png", all, 1280, 720, 1); Free((nint)z);
    }
    static bool Nap() { Thread.Sleep(2); return true; }
    /// <summary>Thickets and nothing else, for a quick look.</summary>
    static int Grass(WorldRenderer r) { Wilding(r); Thicket(r); r.Dispose(); Leaks(); rig.Dispose(); rig = new Rig(false); r = new WorldRenderer(rig.D); ThicketSpeed(r); r.Dispose(); rig.Dispose(); Console.WriteLine($"{good} checks passed, {bad} failed"); return bad > 0 ? 1 : 0; }
    /// <summary>Fields of all kinds strewn over open land, as far as anybody can see.</summary>
    static void Land(WorldFrame f, Scene s, int seed = 5) { var rnd = new Random(seed); var all = new List<Vector2> { new(-3, -7) }; f.Thickets.Add(Patch(s, ThicketKind.LanternGrass, -3, -7, 9, 71, ground: (_, _) => 0, side: 11)); for (int i = 0; i < 4000 && all.Count < 46; i++) { var at = new Vector2(rnd.NextSingle() * 222 - 200, -rnd.NextSingle() * 240 + 4); if (at.X > 2 && at.Y > -30 || all.Any(q => Vector2.Distance(q, at) < 34)) continue; all.Add(at); f.Thickets.Add(Patch(s, (ThicketKind)(all.Count % 8), at.X, at.Y, 5 + 6 * rnd.NextSingle(), (uint)i + 300, side: 11, ground: (x, z) => Scene.Floor(x, z))); } }
    /// <summary>What a player would see: pictures in the air FFXIV really has, to be looked at.</summary>
    static void Views(WorldRenderer r)
    {
        var clear = new Scene(Home) { Air = new(45, 275, .35f) }; var dark = new Scene(Home, true) { Air = new(45, 275, .35f) }; WorldFrame Air(Scene s, float time = 9) { var f = Frame(s); f.Time = time; f.Light.FogStart = 45; f.Light.FogEnd = 320; f.Light.FogMost = .35f; return f; }
        void Body(WorldFrame f, Scene s) { f.Walkers.Add(new(s.Home + new Vector3(1.1f, 0, 1.6f), .45f)); Add(f, s, 8, -1.5f, 1.0f, .5f); f.Walkers.Add(new(s.Home + new Vector3(-1.5f, 0, 1.0f), .45f)); }
        foreach (var k in Enum.GetValues<ThicketKind>())
        {   // Behind somebody's shoulder, in the field
            foreach (var s in k is ThicketKind.LanternGrass or ThicketKind.GlowFern or ThicketKind.MistBells or ThicketKind.EmberBrush ? new[] { clear, dark } : [clear]) { var shot = new Shot(s, new(.4f, 2.0f, 7.4f), new(.5f, .75f, 0), 1600, 800); var z = shot.Depth(tw: 1600, th: 800); var f = Air(s); f.Thickets.Add(Patch(s, k, .6f, -1f, 9.5f, (uint)k + 3, side: 21)); Body(f, s); Save($"grass_walk_{(int)k}_{k}{(s.Night ? "_night" : "")}.png", Shoot(r, shot, z, f), 1600); Free((nint)z); }
        }
        foreach (var k in new[] { ThicketKind.LanternGrass, ThicketKind.FrostBloom, ThicketKind.EmberBrush, ThicketKind.SeaHolly })
        {   // On one's knees
            var shot = new Shot(clear, new(.2f, .75f, 4.4f), new(.1f, .42f, 1.5f), 1200, 800, fov: .7f); var z = shot.Depth(tw: 1200, th: 800); var f = Air(clear); f.Thickets.Add(Patch(clear, k, .6f, -1.6f, 7f, (uint)k + 3)); Save($"grass_close_{k}.png", Shoot(r, shot, z, f), 1200); Free((nint)z);
        }
        {   // Against the sun, which stands low
            var low = new Scene(Home) { Air = new(45, 275, .35f) }; var shot = new Shot(low, new(-9, 2.0f, 9), new(-2, 1.1f, -4), 1600, 800); var z = shot.Depth(tw: 1600, th: 800); var f = Air(low); f.Light.SunDir = Vector3.Normalize(new(.45f, .30f, -.9f)); f.Light.SunColour = new(1.1f, .88f, .66f); f.Thickets.Add(Patch(low, ThicketKind.Reeds, -3, 0, 9.5f, 9, ground: (_, _) => 0)); f.Thickets.Add(Patch(low, ThicketKind.LanternGrass, 12, -24, 10, 10, ground: (_, _) => 0)); Save("grass_sun.png", Shoot(r, shot, z, f), 1600); Free((nint)z);
        }
        foreach (var s in new[] { clear, dark })
        {   // The whole land, from a low hill
            var shot = new Shot(s, new(0, 6.5f, 16), new(-14, 0, -40), 2000, 840); var z = shot.Depth(tw: 2000, th: 840); var f = Air(s); Land(f, s); Save($"grass_vista{(s.Night ? "_night" : "")}.png", Shoot(r, shot, z, f, "a whole land"), 2000); Free((nint)z); if (s.Night) continue;
            shot = new Shot(s, new(0, 2.4f, 12), new(-16, .8f, -40), 2000, 840, fov: .32f); z = shot.Depth(tw: 2000, th: 840); Save("grass_far.png", Shoot(r, shot, z, f), 2000); Free((nint)z);
        }
        {   // Wind: a third of a second from frame to frame
            var shot = new Shot(clear, new(0, 4.4f, 15), new(0, .2f, -1), 1300, 400, fov: .5f); var z = shot.Depth(tw: 1300, th: 400); var all = new List<Vector4[]>(); for (int i = 0; i < 6; i++) { var f = Air(clear, 20 + i * .5f); f.Thickets.Add(Patch(clear, ThicketKind.LanternGrass, 0, 0, 11, 5, ground: (_, _) => 0)); all.Add(Shoot(r, shot, z, f)); } Sheet("grass_wind.png", all, 1300, 400, 1); Free((nint)z);
        }
        {   // Somebody runs through: the growth before, as they pass, a second and a half later, and when it has stood up again. The same moment of wind each time, so that only the track differs.
            const int w = 1300, h = 460; var shot = new Shot(clear, new(-1, 3.1f, 9.6f), new(-1, .1f, 3), w, h); var z = shot.Depth(tw: w, th: h); var t = Patch(clear, ThicketKind.LanternGrass, -1, 3, 8, 5, ground: (_, _) => 0); var all = new List<Vector4[]>(); Vector4[] Look(float time, float? x) { var f = Air(clear, time); f.Thickets.Add(t); if (x is { } at) { f.Walkers.Add(new(Home + new Vector3(at, 0, 4.2f), .45f)); Add(f, clear, 8, at, 4.2f, 1.57f, walk: 5); } return Shoot(r, shot, z, f); }
            Vector4[] Never(float time) { Look(0, null); return Look(time, null); } int Track(Vector4[] a, Vector4[] b) { int n = 0; for (int x = -5; x <= 0; x++) { var c = shot.Screen(new(x, .25f, 4.2f)); for (int y = -12; y < 12; y++) for (int q = -12; q < 12; q++) { int i = ((int)c.Y + y) * w + (int)c.X + q; if (Vector4.Distance(a[i], b[i]) > .05f) n++; } } return n; }
            var was = Never(42); var later = Never(43.5f); var end = Never(47); Look(0, null); Vector4[] passing = []; for (int i = 0; i <= 50; i++) passing = Look(39.5f + i * .05f, -8 + i * .2f); var lying = Look(43.5f, null); var up = Look(47, null); foreach (var px in new[] { was, passing, later, lying, up }) all.Add(px); Sheet("grass_track.png", all, w, h, 1); int n1 = Track(passing, was), n2 = Track(lying, later), n3 = Track(up, end); Ok(n1 > 1500 && n2 > 1200 && n3 == 0, $"a track lies behind somebody who ran through: {n1} of 3456 pixels along it differ as they pass, {n2} a second and a half later, {n3} after five"); Free((nint)z);
        }
    }
    /// <summary>Nothing may be seen to change with distance. The eye backs off a little at a time while the wind stands still, and no step may change the picture much more than the steps around it do.</summary>
    static void Steady(WorldRenderer r)
    {
        foreach (var kind in new[] { ThicketKind.LanternGrass, ThicketKind.GlowFern, ThicketKind.CrystalScrub })
        {
            string said = ""; float worst = 0; foreach (float from in new[] { 12f, 17, 29, 41, 70, 99 })
            {
                var t = Patch(day, kind, 0, 0, 6, 3, ground: (_, _) => 0); var steps = new List<double>(); Vector4[]? was = null; for (int i = 0; i < 9; i++) { float d = from * (1 + i * .0035f); var e = new Vector3(0, 2.2f + d * .05f, d); var cam = new Cam(Home + e, Home + new Vector3(0, .5f, 0), 480, 300, 7.5f / from); var pic = rig.Picture(480, 300, new Vector3[480 * 300]); var f = Frame(day); f.Thickets.Add(t); r.Ready(f); rig.Draw(r, pic, null, default, true, cam.VP, cam.Eye, f); var px = rig.Read(pic); Free((nint)pic); if (was != null) { double sum = 0; for (int k = 0; k < px.Length; k++) sum += Vector4.Distance(px[k], was[k]); steps.Add(sum / px.Length); } was = px; }
                var sorted = steps.Order().ToList(); float ratio = (float)(sorted[^1] / Math.Max(1e-5, sorted[sorted.Count / 2])); worst = Math.Max(worst, ratio); said += $" {from}: {sorted[sorted.Count / 2]:F4} x{ratio:F2}";
            }
            Ok(worst < 1.7f, $"{kind} backing off, change from step to step, usual and worst:{said}");
        }
    }
    static void Hides(WorldRenderer r, ThicketPainter grow)
    {
        {   // Behind the wall nothing may show
            var shot = new Shot(day, new(1, 1.5f, 6), new(1, 1.1f, -4), ss: 1); foreach (float scale in new[] { 1, .6f }) { var z = shot.Depth(scale); var pic = shot.Picture(); var before = rig.Bytes(pic, out _); var f = Frame(day); f.Thickets.Add(Patch(day, ThicketKind.LanternGrass, 1, -7.4f, 2.1f, ground: (_, _) => 0)); bool ok = Paint(r, shot, pic, z, scale, f); int n = Changed(before, rig.Bytes(pic, out _)); Ok(ok && n == 0 && grow.Plants > 50, $"depth at {scale:P0}: a thicket right behind a wall ({grow.Plants} plants) changes {n} pixels"); Free((nint)pic, (nint)z); }
        }
        {   // Somebody of the game's stands in it: head free, legs hidden. The scene knows them as 5 and 6.
            var shot = new Shot(day, new(1.2f, 2.9f, 8.2f), new(.9f, .55f, .4f), ss: 1); var z = shot.Depth(); var none = Shoot(r, shot, z, new WorldFrame { Light = Frame(day).Light }); var e = shot.Cam.Eye - Home; string said = ""; bool fine = true;
            foreach (var k in Enum.GetValues<ThicketKind>())
            {
                var f = Frame(day); f.Thickets.Add(Patch(day, k, .4f, .6f, 5)); f.Walkers.Add(new(Home + new Vector3(1.1f, 0, 1.6f), .3f)); var px = Shoot(r, shot, z, f); int legs = 0, hid = 0, top = 0, gone = 0; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var ray = shot.Cam.Ray((x + .5f) / W, (y + .5f) / H); var hit = Scene.Trace(e, ray); if (hit.What < 5) continue; float up = (e + ray * hit.T).Y; bool c = Vector4.Distance(px[y * W + x], none[y * W + x]) > .03f; if (up < .45f) { legs++; if (c) hid++; } else if (up > 1.15f) { top++; if (c) gone++; } }
                fine &= hid > legs * .45f && gone < top * .5f; said += $" {k} {100 * hid / Math.Max(1, legs)}%/{100 * gone / Math.Max(1, top)}%";
            }
            Ok(fine, "of somebody standing in it, legs and head hidden:" + said);
            // The same for a kith, against itself on open ground
            var g = Frame(day); Add(g, day, 8, -1.4f, 1.2f, shadow: false); var alone = Shoot(r, shot, z, g); g.Thickets.Add(Patch(day, ThicketKind.SeaHolly, .4f, .6f, 5)); g.Walkers.Add(new(Home + new Vector3(-1.4f, 0, 1.2f), .3f)); var both = Shoot(r, shot, z, g); int low = 0, lowHid = 0, high = 0, highHid = 0, y0 = H, y1 = 0; for (int i = 0; i < alone.Length; i++) if (Vector4.Distance(alone[i], none[i]) > .05f) { y0 = Math.Min(y0, i / W); y1 = Math.Max(y1, i / W); } for (int i = 0; i < alone.Length; i++) { if (Vector4.Distance(alone[i], none[i]) <= .05f) continue; bool c = Vector4.Distance(alone[i], both[i]) > .03f; float at = (i / W - y0) / (float)Math.Max(1, y1 - y0); if (at > .75f) { low++; if (c) lowHid++; } else if (at < .3f) { high++; if (c) highHid++; } } Ok(low > 100 && lowHid > low * .6f && highHid < high * .55f, $"of a kith in it, {100 * lowHid / Math.Max(1, low)}% of the lower quarter is hidden and {100 * highHid / Math.Max(1, high)}% of the top"); Free((nint)z);
        }
    }
    static void Moves(WorldRenderer r)
    {
        var shot = new Shot(day, new(0, 3.2f, 7.5f), new(0, .5f, 1.2f), 640, 400); var z = shot.Depth(tw: 640, th: 400); var t = Patch(day, ThicketKind.Reeds, 0, 1, 3.4f, ground: (_, _) => 0); var f = Frame(day); f.Thickets.Add(t); List<Vector4[]> all = new(); all.Add(Shoot(r, shot, z, f)); f.Walkers.Add(new(Home + new Vector3(0, 0, 1.6f), .5f)); all.Add(Shoot(r, shot, z, f)); f.Walkers.Clear(); t.Stir = 1; t.At = Home + new Vector3(0, 0, 1.6f); f.Thickets[0] = t; all.Add(Shoot(r, shot, z, f)); t.Stir = 0; f.Thickets[0] = t; f.Time += .5f; all.Add(Shoot(r, shot, z, f)); f.Time -= .5f;
        foreach (float a in new[] { .55f, .25f }) { t.Alpha = a; f.Thickets[0] = t; all.Add(Shoot(r, shot, z, f)); } Sheet("thicket_moves.png", all, 640, 400, 2);
        // Close to the walker much changes, over by the rim nothing does
        int In(Vector4[] a, Vector4[] b, float x) { var c = shot.Screen(new(x, .5f, 1.6f)); int n = 0; for (int y = -30; y < 30; y++) for (int q = -30; q < 30; q++) if (Vector4.Distance(a[((int)c.Y + y) * 640 + (int)c.X + q], b[((int)c.Y + y) * 640 + (int)c.X + q]) > .04f) n++; return n; }
        int here = In(all[0], all[1], 0), far = In(all[0], all[1], -2.3f), shook = In(all[0], all[2], 0), wind = In(all[0], all[3], -2.3f); Ok(here > 900 && far == 0 && shook > 900 && wind > 300, $"a walker moves the growth where they stand ({here} of 3600 pixels) and not two yalms off ({far}); stirring moves {shook}, half a second of wind {wind}"); int full = Diff(all[0], all[0].Select((c, i) => new Vector4(shot.Px[i], .5f)).ToArray(), .05f), half = Diff(all[4], all[0].Select((c, i) => new Vector4(shot.Px[i], .5f)).ToArray(), .05f), least = Diff(all[5], all[0].Select((c, i) => new Vector4(shot.Px[i], .5f)).ToArray(), .05f); Ok(full > half && half > least && least > 0, $"it comes up with Alpha: {least} pixels at a quarter, {half} at half, {full} in full"); Free((nint)z);
    }
    static void Odd(WorldRenderer r, ThicketPainter grow)
    {
        var shot = new Shot(day, new(0, 3.2f, 9), new(0, .5f, 0), 640, 400, ss: 1); var z = shot.Depth(tw: 640, th: 400); var clean = Shoot(r, shot, z, new WorldFrame { Light = Frame(day).Light });
        {   // Nothing where the ground is not a number
            var f = Frame(day); var t = Patch(day, ThicketKind.EmberBrush, 0, 1.5f, 4, ground: (x, _) => x < 0 ? float.NaN : 0); f.Thickets.Add(t); var px = Shoot(r, shot, z, f); int left = 0, right = 0; float mid = shot.Screen(new(0, 0, 1.5f)).X; for (int i = 0; i < px.Length; i++) if (Vector4.Distance(px[i], clean[i]) > .03f) { if (i % 640 < mid - 60) left++; else if (i % 640 > mid + 20) right++; } Ok(left == 0 && right > 8000, $"where the ground is not a number nothing grows: {left} pixels there, {right} on the other side");
            f.Thickets.Clear(); f.Thickets.Add(Patch(day, ThicketKind.Reeds, 0, 0, 5, ground: (_, _) => float.NaN)); f.Thickets.Add(default); f.Thickets.Add(new ThicketDraw { Shape = t.Shape, Ground = new float[3], Side = 9, Alpha = 1 }); f.Thickets.Add(t with { Alpha = float.NaN }); f.Walkers.Add(new(float.NaN)); px = Shoot(r, shot, z, f, "thickets that make no sense"); Ok(Diff(px, clean) == 0, "and leave the picture alone");
        }
        {   // The rim: outside it nothing, inside it plenty
            var top = new Shot(day, new(0, 26, 8), new(0, 0, 7.99f), 640, 640, ss: 1); var tz = top.Depth(tw: 640, th: 640); var was = Shoot(r, top, tz, new WorldFrame { Light = Frame(day).Light }); var t = Patch(day, ThicketKind.GlowFern, 0, 8, 6, ground: (_, _) => 0); var f = Frame(day); f.Thickets.Add(t); var px = Shoot(r, top, tz, f); int inside = 0, on = 0, outside = 0, stray = 0; for (int i = 0; i < px.Length; i++) { var ray = top.Cam.Ray((i % 640 + .5f) / 640, (i / 640 + .5f) / 640); var e = top.Cam.Eye - Home; var p = e + ray * (-e.Y / ray.Y); float dx = p.X, dz = p.Z - 8, deep = t.Shape.Deep(t.Shape.X + dx, t.Shape.Z + dz); bool c = Vector4.Distance(px[i], was[i]) > .03f; if (deep > 1.2f) { inside++; if (c) on++; } else if (deep < Kithlight.Core.Thicket.Out - 1.4f) { outside++; if (c) stray++; } } Ok(on > inside * .9f && stray < outside * .002f, $"from above {100 * on / Math.Max(1, inside)}% of the inside is overgrown and {stray} pixels outside"); Save("thicket_rim.png", px, 640); Free((nint)tz);
        }
        {   // Twelve at once, then none: what was kept is let go
            var f = Frame(day); for (int i = 0; i < 12; i++) f.Thickets.Add(Patch(day, (ThicketKind)(i % 8), -20 + i % 4 * 13, -i / 4 * 14, 6 + i % 5, (uint)i + 40, ground: (_, _) => 0)); r.Ready(f); int kept = grow.Kept; Shoot(r, shot, z, f, "twelve thickets"); bool many = grow.Shown > 4 && kept >= 12; f.Thickets.Clear(); for (int i = 0; i < 300; i++) grow.Idle(); int still = grow.Kept; for (int i = 0; i < 400; i++) grow.Idle(); int left = grow.Kept; var px = Shoot(r, shot, z, f); Ok(many && still >= 12 && left == 0 && Diff(px, clean) == 0, $"twelve are kept ({kept}), still there after 300 frames without them ({still}), and gone after 700 ({left})");
            for (int turn = 0; turn < 4; turn++) { f.Thickets.Clear(); for (int i = 0; i < 12; i++) f.Thickets.Add(Patch(day, (ThicketKind)(i % 8), -20 + i % 4 * 13, -i / 4 * 14, 6, (uint)(i + turn * 100), ground: (_, _) => 0, side: 9)); for (int i = 0; i < 3; i++) Shoot(r, shot, z, f); } Ok(grow.Kept <= ThicketPainter.Most && r.ThicketTrouble is null, $"walking past 48 of them keeps no more than there is room for ({grow.Kept})");
        }
        Free((nint)z);
    }
    /// <summary>What the card had to do, counted by Direct3D itself.</summary>
    static string Work(Action draw) { var q = new D3D11_QUERY_DESC { Query = D3D11_QUERY.D3D11_QUERY_PIPELINE_STATISTICS }; ID3D11Query* e = null; if (rig.D->CreateQuery(&q, &e).FAILED) return "nothing counted"; rig.C->Begin((ID3D11Asynchronous*)e); draw(); rig.C->End((ID3D11Asynchronous*)e); rig.C->Flush(); D3D11_QUERY_DATA_PIPELINE_STATISTICS s; while (rig.C->GetData((ID3D11Asynchronous*)e, &s, (uint)sizeof(D3D11_QUERY_DATA_PIPELINE_STATISTICS), 0).Value != 0) Thread.Yield(); e->Release(); return $"{s.VSInvocations:N0} corners and {s.PSInvocations:N0} pixels worked out, {s.CPrimitives:N0} triangles sent on"; }
    static void ThicketSpeed(WorldRenderer r)
    {
        if (r.Thickets is null) return; int w = 3440, h = 1440; var shot = new Shot(day, new(0, 4, 13), new(0, .5f, -4), w, h, ss: 1); var z = shot.Depth(tw: w, th: h); var pic = shot.Picture(); var f = Frame(day); rig.Draw(r, pic, z, shot.Size(1), true, shot.Cam.VP, shot.Cam.Eye, f); for (int i = 0; i < 12; i++) f.Thickets.Add(Patch(day, (ThicketKind)(i % 8), i == 0 ? 0 : -39 + i % 4 * 26 + i / 4 * 5, i == 0 ? 3 : -8 - i / 4 * 24, 5 + i % 4 * 2, (uint)i + 40, ground: (_, _) => 0)); f.Walkers.Add(new(Home, .4f)); var times = new List<string>(); int n = 0;
        do { long t = Stopwatch.GetTimestamp(); rig.Draw(r, pic, z, shot.Size(1), true, shot.Cam.VP, shot.Cam.Eye, f); times.Add(Stopwatch.GetElapsedTime(t).TotalMilliseconds.ToString("F1")); n++; } while (r.Thickets!.Waiting > 0 && n < 400 && Nap()); Ok(r.Thickets.Waiting == 0, $"twelve new thickets are planted over {n} frames, of {string.Join(", ", times)} ms"); rig.Finish(); const int N = 6; double cpu = 0; long was = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < N; i++) { f.Time += .02f; long t = Stopwatch.GetTimestamp(); rig.Draw(r, pic, z, shot.Size(1), true, shot.Cam.VP, shot.Cam.Eye, f); cpu += Stopwatch.GetElapsedTime(t).TotalMilliseconds; } long made = GC.GetAllocatedBytesForCurrentThread() - was; rig.Finish();
        Console.WriteLine("       " + Work(() => rig.Draw(r, pic, z, shot.Size(1), true, shot.Cam.VP, shot.Cam.Eye, f)));
        Console.WriteLine($"       {w}x{h}: {r.Thickets.Shown} thickets, {r.Thickets.Plants:N0} plants, {r.Thickets.Triangles:N0} triangles in {r.Thickets.Calls} calls: {r.Thickets.Took:F3} ms to work out, {cpu / N:F2} ms a frame with much of the drawing done by the processor"); Ok(made == 0, $"{made} bytes of garbage in {N} frames of thickets"); Ok(r.Thickets.Triangles < 800_000, $"no more triangles than a card shrugs off ({r.Thickets.Triangles:N0})"); Save("thicket_wide.png", rig.Read(pic), w);
        long most = 0; string said = ""; foreach (var k in Enum.GetValues<ThicketKind>()) { f.Thickets.Clear(); f.Thickets.Add(Patch(day, k, 0, 5, 11, (uint)k + 90, ground: (_, _) => 0)); r.Ready(f); rig.Draw(r, pic, z, shot.Size(1), true, shot.Cam.VP, shot.Cam.Eye, f); most = Math.Max(most, r.Thickets.Triangles); said += $" {k} {r.Thickets.Triangles / 1000}k"; } Ok(most < 1_100_000, "standing in the largest there can be, without a meadow to be its body, triangles:" + said); Free((nint)pic, (nint)z);
    }
}
