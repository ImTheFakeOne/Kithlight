using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
/// <summary>Can you see everybody when a battle starts? Real meshes, drawn small, for every kith against every other.</summary>
static class InBattle
{
    static int fail; static void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; }
    const int W = 384, H = 216; static readonly float[][] depth = [new float[W * H], new float[W * H], new float[W * H], new float[W * H]]; static Vector3[] at = new Vector3[8000]; static readonly Matrix4x4[] parts = new Matrix4x4[256];
    /// <summary>Draws one fighter alone into its own depths, standing still, and says how many dots it fills.</summary>
    static int Alone(float[] z, Actor a, Vector3 pos, float yaw, in RenderView v)
    {
        Array.Clear(z); var m = KithModels.Get(a.Model); KithRenderer.Pose(m, new KithPose { Seed = a.Seed }, Matrix4x4.CreateScale(a.Scale) * Matrix4x4.CreateRotationY(yaw) * Matrix4x4.CreateTranslation(pos), parts); if (at.Length < m.V.Length) at = new Vector3[m.V.Length];
        for (int i = 0; i < m.V.Length; i++) { var c = Vector4.Transform(new Vector4(Vector3.Transform(m.V[i].P, parts[m.V[i].Part]), 1), v.ViewProj); at[i] = c.W < .2f ? new(float.NaN) : new((c.X / c.W * .5f + .5f) * W, (.5f - c.Y / c.W * .5f) * H, 1 / c.W); }
        for (int i = 0; i < m.I.Length; i += 3)
        {
            Vector3 p = at[m.I[i]], q = at[m.I[i + 1]], r = at[m.I[i + 2]]; float A = (q.X - p.X) * (r.Y - p.Y) - (q.Y - p.Y) * (r.X - p.X); if (!(MathF.Abs(A) > 1e-6f)) continue; int x0 = Math.Max(0, (int)MathF.Min(p.X, MathF.Min(q.X, r.X))), x1 = Math.Min(W - 1, (int)MathF.Max(p.X, MathF.Max(q.X, r.X))), y0 = Math.Max(0, (int)MathF.Min(p.Y, MathF.Min(q.Y, r.Y))), y1 = Math.Min(H - 1, (int)MathF.Max(p.Y, MathF.Max(q.Y, r.Y)));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float X = x + .5f, Y = y + .5f, u = ((q.X - X) * (r.Y - Y) - (q.Y - Y) * (r.X - X)) / A, w = ((r.X - X) * (p.Y - Y) - (r.Y - Y) * (p.X - X)) / A; if (u < 0 || w < 0 || u + w > 1) continue; float d = p.Z * u + q.Z * w + r.Z * (1 - u - w); if (d > z[y * W + x]) z[y * W + x] = d; }
        }
        int n = 0; foreach (float d in z) if (d > 0) n++; return n;
    }
    sealed class Tally { public double Worst, Apart = 9; public int Over, Off, Battles; public long Rays; public int Most; public string Who = "", Where = ""; }
    static void Meet(KithGame g, FakeHost h, int[] own, int[] foes, Tally t, float turn = 0, bool keep = false)
    {
        g.Battle = null; g.Wild.Clear(); g.Satchel.Open = false; g.Save.Team.Clear(); foreach (int s in own) g.Save.Team.Add(KithFactory.Create(s, 30, 3)); var foe = KithFactory.Create(foes[0], 30, 7); var a = new Actor { Model = foes[0], Seed = 2 }; var d = new Vector3(MathF.Sin(h.CamYaw + turn), 0, MathF.Cos(h.CamYaw + turn)); var p = h.PlayerPos + d * 3; g.Stage.Warp(a, p with { Y = FakeHost.H(p.X, p.Z) }); var w = new WildOne { Spawn = new WildSpawn { Id = "b", X = p.X, Z = p.Z, Kith = foe, Partner = foes.Length > 1 ? KithFactory.Create(foes[1], 30, 8) : null }, A = a, Goal = a.Pos, Nature = Nature.Calm, Think = 999 }; g.Wild.Add(w); int was = h.Rays;
        typeof(KithGame).GetMethod("StartWild", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(g, [w]); if (keep) return; int rays = h.Rays - was; t.Rays += rays; t.Most = Math.Max(t.Most, rays); t.Battles++; var b = g.Battle!; var v = h.View; var l = new List<(Actor A, Vector3 P, float Yaw, int N, int I)>(); float yaw = MathF.Atan2(b.Field.Axis.X, b.Field.Axis.Z);
        for (int i = 0; i < 4; i++) { if (i % 2 >= (i < 2 ? own : foes).Length) continue; var x = new Actor { Model = (i < 2 ? own : foes)[i % 2], Seed = i * 1.7f }; var q = b.Spots[i / 2][i % 2].Place; float y = yaw + (i < 2 ? 0 : MathF.PI); l.Add((x, q, y, Alone(depth[i], x, q, y, v), i)); if (!g.Stage.Project(q, out var s) || s.X < 0 || s.X > h.Size.X || s.Y > h.Size.Y) t.Off++; }
        foreach (var x in l) foreach (var y in l) if (x.I != y.I)
        {
            // Wings and tails on the ground: the free space between the two, along or across the field
            var f = b.Field.Axis; var o = y.P - x.P; float along = o.X * f.X + o.Z * f.Z, side = MathF.Abs(o.X * f.Z - o.Z * f.X); if (x.I < y.I) { Body p1 = Body.Of(x.A.Model), p2 = Body.Of(y.A.Model); float Ahead(Body w, int i, bool plus) => i < 2 == plus ? w.Front : w.Back; float gap = MathF.Max(side - p1.Side - p2.Side, along > 0 ? along - Ahead(p1, x.I, true) - Ahead(p2, y.I, false) : -along - Ahead(p1, x.I, false) - Ahead(p2, y.I, true)); if (gap < t.Apart) { t.Apart = gap; t.Where = $"{GameData.GetSpecies(x.A.Model).Name} and {GameData.GetSpecies(y.A.Model).Name}"; } }

            int hid = 0; float[] zx = depth[x.I], zy = depth[y.I]; for (int i = 0; i < zx.Length; i++) if (zx[i] > 0 && zy[i] > zx[i]) hid++; double share = hid / (double)Math.Max(1, x.N); if (share > 1 / 3d) t.Over++; if (share > t.Worst) { t.Worst = share; t.Who = $"{GameData.GetSpecies(x.A.Model).Name} {(x.I < 2 ? "of yours" : "of theirs")} behind {GameData.GetSpecies(y.A.Model).Name} {(y.I < 2 ? "of yours" : "of theirs")}"; }
        }
        g.Battle = null;
    }
    public static int Run(string dir, ImFontPtr[] fonts, Action<Raster, ImDrawDataPtr> ink)
    {
        FakeHost.Course = true; var h = new FakeHost { Territory = 9999, FieldZone = false, PlayerPos = new(8, 0, 10), Fonts = fonts }; var g = new KithGame(h, new Settings { AutoJoin = false }, Directory.CreateTempSubdirectory().FullName, 5) { TimeSource = () => 1790000000 }; g.Enter(); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); /* the story is told already */ g.Save.Add(KithFactory.Create(1, 8, 3)); g.RefreshCompanion(); g.Update(1 / 60f); int all = GameData.AllSpecies.Count; bool fast = Environment.GetEnvironmentVariable("PAIRS") != "all"; var sw = System.Diagnostics.Stopwatch.StartNew();
        void Say(string n, Tally t) => Check(n, t.Over == 0 && t.Off == 0 && t.Apart > .2, $"{t.Battles} battles, the most covered is {t.Worst * 100:0}% ({t.Who}), {t.Over} over a third, {t.Off} off the screen, never closer than {t.Apart:0.0} ({t.Where}); {t.Rays / (double)t.Battles:0} rays each, {t.Most} at most");
        var one = new Tally(); var two = new Tally(); var odd = new Tally(); for (int i = 1; i <= all; i++) for (int j = 1; j <= all; j++) { Meet(g, h, [i], [j], one); if (!fast || (i * 7 + j) % 5 == 0) { Meet(g, h, [i, i], [j, j], two); Meet(g, h, [i, 1 + (i * 5 + j) % all], [j, 1 + (j * 11 + i) % all], odd); } }
        Say("one on one, nobody hides anybody", one); Say("two of a kind on each side, likewise", two); Say("mixed pairs, likewise", odd); 
        foreach (var (name, dist, pitch, turn) in new[] { ("close", 4.5f, .25f, 0f), ("low", 8, .12f, 0), ("high and far", 12, .6f, 0), ("from the side", 7.5f, .3f, 1.2f) })
        {
            h.CamDist = dist; h.CamPitch = pitch; var t = new Tally(); for (int i = 1; i <= all; i++) for (int j = 1; j <= all; j++) { if ((i * 3 + j) % 4 == 0) Meet(g, h, [i], [j], t, turn); if ((i * 5 + j) % 8 == 0) Meet(g, h, [i, 1 + (i * 5 + j) % all], [j, 1 + (j * 11 + i) % all], t, turn); }
            Check($"camera {name}", t.Over <= t.Battles / 50 && t.Off <= t.Battles / 50, $"{t.Battles} battles, the most covered is {t.Worst * 100:0}% ({t.Who}), {t.Over} over a third, {t.Off} off the screen, {t.Rays / (double)t.Battles:0} rays each"); } h.CamDist = 7.5f; h.CamPitch = .3f;
        // To look at: wide ones on both sides, and one ray before something small, when it is time to choose
        void Picture(string name, int[] own, int[] foes) { h.World = new SoftLayer(); Meet(g, h, own, foes, new Tally(), 0, true); for (int i = 0; i < 600 && g.Battle is not { Choosing: true }; i++) Step(); for (int i = 0; i < 40; i++) Step(); void Step() { ImGui.NewFrame(); g.Update(1 / 60f); h.Down.Clear(); g.Draw(); ImGui.Render(); } var w = new SoftWorld(h, 1920, 1080); w.Draw(((SoftLayer)h.World).Last!); ink(w.R, ImGui.GetDrawData()); w.R.Save(Path.Combine(dir, name)); g.Battle = null; h.World = null; }
        for (int i = 0; i < 300; i++) { ImGui.NewFrame(); g.Update(1 / 60f); g.Draw(); ImGui.Render(); } Picture("battle_wide.png", [6, 5], [6, 50]); Picture("battle_ray.png", [4], [10]); Picture("battle_ray_big.png", [6], [4]); Console.WriteLine($"  took {sw.Elapsed.TotalSeconds:0.0} s"); g.Dispose(); FakeHost.Course = false; return fail;
    }
}
