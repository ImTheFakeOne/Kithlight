using System.Diagnostics; using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
/// <summary>Is everything really in the world? Walls hide kith to the pixel, words go with them, feet meet the ground, and none of it costs much. Runs with the layer on, or with LAYER=0 for the old painter.</summary>
static class InWorld
{
    static int fail; static bool on; static Action<Raster, ImDrawDataPtr> ink = null!; static string dir = ""; const float Dt = 1 / 60f;
    static void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; }
    static ImDrawDataPtr Show(Stage s, List<Actor> l, float dt = Dt) { ImGui.NewFrame(); s.Tick(l, dt); s.Draw(l); ImGui.Render(); return ImGui.GetDrawData(); }
    static SoftWorld Look(FakeHost h, ImDrawDataPtr dd, bool kith = true) { var w = new SoftWorld(h, (int)h.Size.X, (int)h.Size.Y); if (!kith) return w; if (h.World is SoftLayer { Working: true, Last: { } f }) w.Draw(f); ink(w.R, dd); return w; }
    static Actor Make(Stage s, int model, float x, float z, float yaw = 1.5f) { var a = new Actor { Model = model, Seed = model * 1.3f % 7, Yaw = yaw }; s.Warp(a, new(x, FakeHost.H(x, z), z)); return a; }
    static int Differ(SoftWorld a, SoftWorld b, bool[]? where = null) { int n = 0; for (int i = 0; i < a.R.Px.Length; i++) if ((a.R.Px[i] - b.R.Px[i]).LengthSquared() > 1e-6f) { n++; if (where is not null) where[i] = true; } return n; }

    public static int Run(bool layer, string outDir, ImFontPtr[] fonts, Action<Raster, ImDrawDataPtr> painter)
    {
        on = layer; ink = painter; dir = outDir; FakeHost.Course = true; var full = ImGui.GetIO().DisplaySize; try { Walls(); Ground(); Words(fonts); Crowd(); } finally { FakeHost.Course = false; ImGui.GetIO().DisplaySize = full; } return fail;
    }
    static FakeHost Host(float x, float z, float yaw, float w = 960, float hh = 540) { ImGui.GetIO().DisplaySize = new(w, hh); return new FakeHost { World = on ? new SoftLayer() : null, PlayerPos = new(x, FakeHost.H(x, z), z), PlayerRot = yaw, CamYaw = yaw, Size = new(w, hh) }; }

    static void Walls()
    {
        // You look west at the long wall; it is 4 yalms high.
        var h = Host(-13, 9, -MathF.PI / 2); int seen = 0, most = 0; foreach (int model in new[] { 9, 10, 4, 24, 1 }) foreach (float z in new[] { 5f, 9f, 13f })
        {
            var s = new Stage(h); var a = Make(s, model, -22.5f - KithModels.Get(model).Height, z); var l = new List<Actor> { a }; s.Rings.Add((a, 0xFFD36A, 1)); for (int i = 0; i < 90; i++) Show(s, l); var dd = Show(s, l); int n = Differ(Look(h, dd), Look(h, dd, false)); most = Math.Max(most, n); if (n > 0) seen++;
        }
        Check("a kith wholly behind a wall changes no pixel", seen == 0, $"{seen} of 15 showed, at most {most} pixels");
        // At the end of the wall, half in and half out. What the wall covers must stay wall, and the rest must be all there.
        double through = 0, lost = 0, least = 1, best = 0; h = Host(-13, 17, -MathF.PI / 2); SoftWorld? pic = null; foreach (int model in new[] { 9, 24, 7 }) foreach (float off in new[] { -.25f, 0, .25f })
        {
            var s = new Stage(h); float r = KithModels.Get(model).Height * .45f, x = -21.2f - r; var eye = h.View.CameraPos; float edge = eye.Z + (18 - eye.Z) * (eye.X - x) / (eye.X + 20.2f); var a = Make(s, model, x, edge + off * r); a.Yaw = MathF.PI * .3f; var l = new List<Actor> { a }; for (int i = 0; i < 150; i++) Show(s, l); var dd = Show(s, l); var bare = Look(h, dd, false); var both = Look(h, dd); var got = new bool[bare.D.Length]; Differ(both, bare, got); bool Plain(int i) => on || (both.R.Px[i] - bare.R.Px[i]).Length() > .12f;
            // The same moment with no wall there
            var kept = FakeHost.Solids.ToList(); FakeHost.Solids.RemoveAll(q => q.Lo.X < -19); var clear = Look(h, dd, false); var free = new bool[got.Length]; if (!on) { var s2 = new Stage(h) { Time = s.Time - Dt }; var a2 = Make(s2, model, a.Pos.X, a.Pos.Z, a.Yaw); a2.Pace = a.Pace; a2.Stride = a.Stride; l = [a2]; s2.Time -= 20 * Dt; for (int i = 0; i < 20; i++) Show(s2, l); dd = Show(s2, l); } Differ(Look(h, dd), clear, free); FakeHost.Solids.Clear(); FakeHost.Solids.AddRange(kept);
            int wall = 0, open = 0, bad = 0, gone = 0; for (int i = 0; i < got.Length; i++) { bool covered = bare.D[i] != clear.D[i]; if (covered) { if (got[i] && Plain(i)) bad++; if (free[i]) wall++; } else if (free[i]) { open++; if (!got[i]) gone++; } } through = Math.Max(through, bad / (double)Math.Max(1, wall)); lost = Math.Max(lost, gone / (double)Math.Max(1, open)); double share = open / (double)Math.Max(1, open + wall); least = Math.Min(least, share); best = Math.Max(best, share); if (Environment.GetEnvironmentVariable("SAY") == "1") Console.WriteLine($"  {model} {off}: wall {wall}, through {bad}, open {open}, missing {gone}"); if (model == 9 && off == 0) pic = both;
        }
        pic!.R.Save(Path.Combine(dir, on ? "world_01_half.png" : "world_01_half_painted.png")); Check("a half-hidden one shows only its visible half", through <= (on ? 0 : .35) && lost < (on ? .01 : .45) && least > .1 && best < .95, $"{through * 100:0.0}% of what the wall covers shows through it, {lost * 100:0.0}% of the open part is missing; {least * 100:0}-{best * 100:0}% was in the open");
        // A picture to look at: some behind, one in the doorway, one at the end, some in front
        h = Host(-9, 2.5f, -MathF.PI / 2, 1600, 900); h.CamDist = 9; h.CamPitch = .36f; { var s = new Stage(h); var l = new List<Actor> { Make(s, 9, -22.3f, 6), Make(s, 9, -22.2f, 1.75f, 1.2f), Make(s, 7, -21.6f, -.5f, 1.4f), Make(s, 20, -22.5f, -5), Make(s, 24, -17.5f, 5.5f, 2.2f), Make(s, 4, -16.5f, -2.2f, 1), Make(s, 12, -14.5f, 1.2f, 2.4f) }; for (int i = 0; i < 120; i++) Show(s, l); Look(h, Show(s, l)).R.Save(Path.Combine(dir, on ? "world_02_wall.png" : "world_02_wall_painted.png")); }
    }

    static void Ground()
    {
        // On the gentle hillside and on the ordinary hills: how far the feet are from the ground
        var h = Host(-10, -33, MathF.PI); float over = 0, under = 0; string who = ""; foreach (int model in new[] { 1, 7, 9, 10, 14 }) foreach (float yaw in new[] { 0, 1.6f, 3.1f })
        {
            var s = new Stage(h); var a = Make(s, model, -10, -36, yaw); var l = new List<Actor> { a }; for (int i = 0; i < 90; i++) { s.Settle(a, Dt); Show(s, l); } var m = KithModels.Get(model); if (m.Hover > 0) continue; var parts = new Matrix4x4[m.Parts.Length]; var f = (h.World as SoftLayer)?.Last; if (f is null) return; f.Parts.AsSpan(f.Kith[0].PartsAt, parts.Length).CopyTo(parts); float hi = -9, lo = 9;
            foreach (var v in m.V) if (v.P.Y < m.Height * .03f) { var p = Vector3.Transform(v.P, parts[v.Part]); float d = p.Y - FakeHost.H(p.X, p.Z); hi = MathF.Max(hi, d / m.Height); lo = MathF.Min(lo, d / m.Height); } if (hi > over) { over = hi; who = GameData.GetSpecies(model).Name; } under = MathF.Min(under, lo);
        }
        Check("feet stay on a hillside", over < .13f && under > -.13f, $"on a 19-degree slope soles are at most {over * 100:0}% of their height above it ({who}), {-under * 100:0}% below");
        // Appearing: up out of the ground, never in one jump
        { var s = new Stage(h); var a = Make(s, 9, -10, -38); a.Fade = 0; a.FadeRate = 2.2f; var l = new List<Actor> { a }; float was = 0, jump = 0, first = -1; int puffs = 0; for (int i = 0; i < 120; i++) { Show(s, l); var f = ((SoftLayer)h.World!).Last!; puffs = Math.Max(puffs, f.Motes.Count); float tall = 0; if (f.Kith.Count > 0) { var k = f.Kith[0]; tall = f.Parts[k.PartsAt].M22 * k.Alpha; if (first < 0) first = f.Parts[k.PartsAt].M22; } jump = MathF.Max(jump, MathF.Abs(tall - was)); was = tall; } Check("they grow up out of the grass", first is > 0 and < .5f && jump < .08f && was > .85f && puffs > 3, $"first seen at {first * 100:0}% of its size, biggest step in a frame {jump * 100:0.0}%, {puffs} bits of dust and grass"); }
        // The far edge
        { var s = new Stage(h); var alpha = new List<float>(); var cam = h.View.CameraPos; foreach (float d in new[] { 125f, 136f, 146f, 151f }) { var a = Make(s, 10, cam.X + MathF.Sin(h.CamYaw) * d, cam.Z + MathF.Cos(h.CamYaw) * d); a.Pos.Y = cam.Y; Show(s, [a]); var f = ((SoftLayer)h.World!).Last!; alpha.Add(f.Kith.Count > 0 ? f.Kith[0].Alpha : 0); } Check("gone gently by 150 yalms", alpha[0] > .99f && alpha[1] is > .5f and < .9f && alpha[2] is > .1f and < .5f && alpha[3] == 0, string.Join(", ", alpha.Select(a => $"{a:0.00}"))); }
        // A flier circling overhead: drawn up there, its shadow down here
        { var s = new Stage(h); var a = Make(s, 10, -10, -40); a.Lean = new(0, 4, 0); Show(s, [a]); var f = ((SoftLayer)h.World!).Last!; Check("a flier's shadow stays on the ground", f.Kith.Count == 1 && f.Kith[0].Centre.Y > a.GroundY + 4 && f.Shadows.Count == 1 && MathF.Abs(f.Shadows[0].Centre.Y - a.GroundY) < .01f, f.Shadows.Count == 1 ? $"alpha {f.Shadows[0].Alpha:0.00}" : "none"); }
    }

    static void Words(ImFontPtr[] fonts)
    {
        var h = Host(-13, 9, -MathF.PI / 2, 1920, 1080); h.Fonts = fonts; h.Territory = 9999; h.FieldZone = false; var g = new KithGame(h, new Settings { AutoJoin = false, BoldKith = false }, Directory.CreateTempSubdirectory().FullName, 5) { TimeSource = () => 1790000000 }; g.Enter(); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); /* the story is told already */ g.Save.Add(KithFactory.Create(1, 8, 3)); g.RefreshCompanion(); g.Hud.Ui.Trace = new UiTrace(); var said = g.Hud.Ui.Trace.Items;
        void Go(int n) { for (int i = 0; i < n; i++) { ImGui.NewFrame(); g.Update(Dt); said.Clear(); g.Draw(); ImGui.Render(); h.Down.Clear(); } } bool Named() => said.Any(t => t.Kind == "text" && t.Name == "Lv. 5" && t.Alpha > .05f);
        var a = new Actor { Model = 9, Seed = 2, Fade = 0, FadeRate = 4 }; g.Stage.Warp(a, new(-17, 0, 9)); var w = new WildOne { Spawn = new WildSpawn { Id = "w", X = -17, Z = 9, Kith = KithFactory.Create(9, 5, 7) }, A = a, Goal = a.Pos, Nature = Nature.Calm, Think = 999 }; Go(420); g.Wild.Add(w); Go(90); bool open = Named(); Look(h, ImGui.GetDrawData()).R.Save(Path.Combine(dir, on ? "world_03_words.png" : "world_03_words_painted.png"));
        g.Stage.Warp(a, new(-22.5f, 0, 9)); Go(60); bool behind = Named(); Check("a hidden kith's name is hidden too", open && !behind, $"in the open {open}, behind the wall {behind}");
        // Round the corner: how long until the name goes, and does it flicker at the edge?
        h.PlayerPos = new(-21.8f, 0, 13); h.CamYaw = MathF.PI; Go(90); bool there = Named(); h.PlayerPos = new(-13, 0, 9); h.CamYaw = -MathF.PI / 2; int late = 0; while (Named() && late < 300) { Go(1); late++; } Check("it goes soon after the kith does", there && late < 75, $"in view first {there}, {late / 60f:0.0} s after the camera moves behind the wall"); h.PlayerPos = new(-13, 0, 17); var eye = h.View.CameraPos; g.Stage.Warp(a, new(-22, 0, eye.Z + (18 - eye.Z) * (eye.X + 22) / (eye.X + 20.2f))); Go(120); int flips = 0; bool last = Named(); for (int i = 0; i < 600; i++) { h.CamYaw = -MathF.PI / 2 + MathF.Sin(i * .05f) * .03f; Go(1); if (Named() != last) { last = !last; flips++; } } Check("names don't flicker at a corner", flips <= 4, $"{flips} changes in 10 s of swaying");
        // Two in one line from the camera: the nearer keeps its name, the other gets its own back once there is room
        { h.PlayerPos = new(-9, 0, 9); h.CamYaw = -MathF.PI / 2; g.Stage.Warp(a, new(-13, 0, 9)); var b2 = new Actor { Model = 9, Seed = 3 }; g.Stage.Warp(b2, new(-15.5f, 0, 9)); var w2 = new WildOne { Spawn = new WildSpawn { Id = "w2", X = -15.5f, Z = 9, Kith = KithFactory.Create(9, 6, 8) }, A = b2, Goal = b2.Pos, Nature = Nature.Calm, Think = 999 }; g.Wild.Add(w2); bool Second() => said.Any(t => t.Kind == "text" && t.Name == "Lv. 6" && t.Alpha > .05f); Go(90); bool one = Named() && !Second(); g.Stage.Warp(b2, new(-15.5f, 0, 13)); Go(90); bool two = Named() && Second(); Check("names don't lie on each other", one && two, $"in line, only the nearer {one}; side by side, both {two}"); g.Wild.Remove(w2); }
        // In a battle the plates stay, whatever the camera thinks
        h.CamYaw = -MathF.PI / 2; h.PlayerPos = new(-13, 0, 9); g.Stage.Warp(a, new(-16, 0, 9)); Go(30); typeof(KithGame).GetMethod("StartWild", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(g, [w]); Go(200); bool plates = Named() && said.Any(t => t.Name == "Lv. 8"); h.CamAt = new(-26, 2.2f, 9); Go(120); bool still = Named() && said.Any(t => t.Name == "Lv. 8"); Check("a battle's own plates always show", plates && still && g.Battle is not null, $"in view {plates}, with a wall between {still}"); h.CamAt = null; g.Battle = null; g.Dispose();
    }

    static void Crowd()
    {
        FakeHost.Course = false; var h = Host(0, 0, .5f, 1920, 1080); h.CamDist = 11; h.CamPitch = .3f; var s = new Stage(h); var l = new List<Actor>(); var rng = new Random(4); int[] sort = Enumerable.Range(1, 26).ToArray(); for (int i = 0; l.Count < 40; i++) { float d = 6 + i * 1.5f, t = .5f + (rng.NextSingle() - .5f) * .8f; var a = Make(s, sort[i % sort.Length], MathF.Sin(t) * d, MathF.Cos(t) * d, rng.NextSingle() * 6); a.Prismatic = i == 5; l.Add(a); }
        void Step(float dt) { s.Gather(l, h.PlayerPos); for (int i = 0; i < l.Count; i++) { var a = l[i]; if (i % 5 == 0) s.Move(a, a.Home = a.Pos + new Vector3(MathF.Sin((float)s.Time * .3f + i), 0, MathF.Cos((float)s.Time * .3f + i)) * 3, 1.2f, dt, false); else s.Settle(a, dt); } }
        ImGui.NewFrame(); for (int i = 0; i < 200; i++) { Step(Dt); s.Tick(l, Dt); s.Draw(l); } ImGui.Render(); var sw = new Stopwatch(); long was = 0, bytes = 0; double worst = 0, sum = 0; int N = on ? 1200 : 200; for (int f = 0; f < N; f++) { ImGui.NewFrame(); Step(Dt); was = GC.GetAllocatedBytesForCurrentThread(); sw.Restart(); s.Tick(l, Dt); s.Draw(l); sw.Stop(); if (f >= 60) { bytes += GC.GetAllocatedBytesForCurrentThread() - was; sum += sw.Elapsed.TotalMilliseconds; worst = Math.Max(worst, sw.Elapsed.TotalMilliseconds); } ImGui.Render(); }
        double ms = sum / (N - 60), junk = bytes / (double)(N - 60); int shown = on ? ((SoftLayer)h.World!).Last!.Kith.Count : l.Count; Check("forty kith on screen are cheap", ms < (on ? .6 : 15) && shown == 40 && (!on || junk < 64), $"{ms:0.000} ms a frame to look at, pose and hand over {shown} kith, {worst:0.00} at worst, {junk:0} bytes of garbage"); var dd = Show(s, l); Look(h, dd).R.Save(Path.Combine(dir, on ? "world_04_crowd.png" : "world_04_crowd_painted.png")); FakeHost.Course = true;
    }
}
