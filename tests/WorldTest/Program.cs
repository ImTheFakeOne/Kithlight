using System.Numerics; using System.Reflection; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render; using TerraFX.Interop.DirectX; using TerraFX.Interop.Windows;
/// <summary>The game's own code, playing in the pretend field, drawn by the real renderer with real Direct3D. Pictures are set beside those of SoftWorld, kith by kith. Without Windows it only plays, which is enough to find the moments worth a picture.</summary>
static unsafe class Program
{
    static int fail, frames, drawn, sizes; static string dir = "../out", trouble = ""; static Rig? rig; static WorldRenderer? r; static FakeHost h = null!; static KithGame g = null!; static readonly Layer layer = new();
    static void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; }

    /// <summary>Hands every frame to the renderer as soon as it is complete.</summary>
    sealed class Layer : IWorldLayer
    {
        readonly WorldFrame[] two = [new(), new()]; int turn; public bool Working => true; public WorldFrame Last = new(); public WorldFrame Begin() { turn ^= 1; two[turn].Clear(); return two[turn]; } public void Submit(WorldFrame f) { Last = f; Live(f); }
    }
    // --- Every frame of play goes through the renderer, onto a small picture with coarse depth ---
    static ID3D11Texture2D* pic, depth; static Vector2 size, scene;
    static Matrix4x4 Turned(Matrix4x4 m) { m.M13 = m.M14 - m.M13; m.M23 = m.M24 - m.M23; m.M33 = m.M34 - m.M33; m.M43 = m.M44 - m.M43; return m; } // near is 1 and far is 0, as in the game
    static float Z(float inv) => inv <= 0 ? 0 : Math.Clamp(1 - 500 / 499.9f * (1 - .1f * inv), 0, 1);
    static void Drop() { r?.ReleaseTargets(); if (pic != null) { pic->Release(); depth->Release(); } pic = depth = null; }
    static void Live(WorldFrame f)
    {
        if (r is null || rig is null) return; if (size != h.Size) { Drop(); size = h.Size; sizes++; int w = (int)size.X / 2, hh = (int)size.Y / 2, sw = (int)(w * .6f), sh = (int)(hh * .6f); scene = new(sw, sh); var s = new SoftWorld(h, sw, sh); pic = rig.Picture(w, hh, new Vector3[w * hh]); depth = rig.Depth((x, y) => Z(s.D[y * sw + x]), sw, sh, w, hh); }
        bool ok = rig.Draw(r, pic, depth, scene, true, Turned(f.ViewProj), f.Eye, f); drawn++; if (!ok || r.Problem is not null) trouble = $"frame {frames}: {ok} {r.Problem}";
    }

    // --- Pictures ---
    static WorldFrame Only(WorldFrame f, int kith = -1, bool motes = false, bool shadows = false, bool rings = false) { var o = new WorldFrame { ViewProj = f.ViewProj, Eye = f.Eye, Time = f.Time, Light = f.Light, Parts = f.Parts, PartCount = f.PartCount }; if (kith >= 0) o.Kith.Add(f.Kith[kith]); if (motes) o.Motes.AddRange(f.Motes); if (shadows) o.Shadows.AddRange(f.Shadows); if (rings) o.Rings.AddRange(f.Rings); return o; }
    static int leaks, hidden, compared, strange; static double worst = 1; static string worstOf = "";
    static void Shot(string name)
    {
        var f = layer.Last; int w = (int)h.Size.X, hh = (int)h.Size.Y; var soft = new SoftWorld(h, w, hh); var px = (Vector3[])soft.R.Px.Clone(); var d = (float[])soft.D.Clone(); void Clean() { px.CopyTo(soft.R.Px, 0); d.CopyTo(soft.D, 0); }
        Console.WriteLine($"  {name}: {f.Kith.Count} kith, {f.Shadows.Count} shadows, {f.Rings.Count} rings, {f.Motes.Count} motes, nearest {(f.Kith.Count > 0 ? f.Kith.Min(k => Vector3.Distance(k.Centre, f.Eye)) : 0):0.0} away"); soft.Draw(f); soft.R.Save(Path.Combine(dir, name + "_soft.png")); if (rig is null || r is null) return;
        var z = rig.Depth((x, y) => Z(d[y * w + x]), w, hh, w, hh); var clean = rig.Picture(w, hh, px); var on = rig.Picture(w, hh, px); var before = rig.Read(clean);
        Vector4[] Real(WorldFrame q, bool hides = true) { rig.C->CopyResource((ID3D11Resource*)on, (ID3D11Resource*)clean); r.Ready(q); rig.Draw(r, on, hides ? z : null, new(w, hh), true, Turned(q.ViewProj), q.Eye, q); if (r.Problem is { } p) trouble = $"{name}: {p}"; return rig.Read(on); }
        var full = Real(f); var pict = new Raster(w, hh); pict.Fill((x, y) => { var c = full[y * w + x]; return new(c.X, c.Y, c.Z); }); pict.Save(Path.Combine(dir, name + ".png"));
        static float Off(Vector4 a, Vector4 b) => MathF.Abs(a.X - b.X) + MathF.Abs(a.Y - b.Y) + MathF.Abs(a.Z - b.Z); static float Off3(Vector3 a, Vector3 b) => MathF.Abs(a.X - b.X) + MathF.Abs(a.Y - b.Y) + MathF.Abs(a.Z - b.Z);
        foreach (var (what, q, any) in new[] { ("motes", Only(f, motes: true), f.Motes.Count), ("shadows", Only(f, shadows: true), f.Shadows.Count), ("rings", Only(f, rings: true), f.Rings.Count) }) { if (any == 0) continue; var a = Real(q); Clean(); soft.Draw(q); double ours = 0, theirs = 0; for (int i = 0; i < a.Length; i++) { ours += Off(a[i], before[i]); theirs += Off3(soft.R.Px[i], px[i]); } if (theirs > 30) Check($"{name}: {what} about as strong as in the stand-in", ours / theirs is > .5 and < 2, $"{ours / theirs:0.00} times"); }
        foreach (int k in Enumerable.Range(0, f.Kith.Count).OrderBy(i => Vector3.DistanceSquared(f.Kith[i].Centre, f.Eye)).Take(10))
        {
            var kd = f.Kith[k]; if (kd.Alpha < .3f) continue; var q = Only(f, k); q.Kith[0] = kd with { Flash = 1, FlashColor = new(1, 0, 1) }; /* in one loud colour, or a dark one at night counts only where it happens to show */ var a = Real(q); var all = Real(q, false); Clean(); soft.Draw(q); float near = 1e9f; foreach (ref var v in kd.Mesh.V.AsSpan()) near = MathF.Min(near, Vector4.Transform(new Vector4(Vector3.Transform(v.P, f.Parts[kd.PartsAt + v.Part]), 1), f.ViewProj).W); float wall = near > .3f ? 1 / (near - .15f) : 99; int both = 0, either = 0, mine = 0, his = 0, bad = 0, cov = 0; Vector2 cm = default, cs = default;
            for (int y = 3; y < hh - 3; y++) for (int x = 3; x < w - 3; x++) { int i = y * w + x; bool m = Off(a[i], before[i]) > .03f, s = Off3(soft.R.Px[i], px[i]) > .03f; if (m) { mine++; cm += new Vector2(x, y); } if (s) { his++; cs += new Vector2(x, y); } if (m && s) both++; if (m || s) either++; if (all[i] == before[i] && a[i] == before[i]) continue; bool covered = true; for (int e = 0; e < 49 && covered; e++) covered = d[(y + e / 7 - 3) * w + x + e % 7 - 3] > wall; if (!covered) continue; if (all[i] != before[i]) cov++; if (a[i] != before[i]) bad++; }
            leaks += bad; hidden += cov; if (Math.Max(mine, his) < 200) continue; compared++; double same = both / (double)either; float apart = Vector2.Distance(cm / Math.Max(1, mine), cs / Math.Max(1, his)); string who = $"{name}: model {Enumerable.Range(1, 160).FirstOrDefault(i => { try { return KithModels.Get(i) == kd.Mesh; } catch { return false; } })}, {mine} pixels against {his}, {same * 100:0}% the same, middles {apart:0.0} apart"; if (same < worst) { worst = same; worstOf = who; } if (same < .8 && apart > 2 || same < .6) { strange++; Console.WriteLine("  strange " + who); }
        }
        clean->Release(); on->Release(); z->Release();
    }

    // --- Playing ---
    static void Frame(float dt = 1 / 30f) { h.PlayerPos = new(h.PlayerPos.X, FakeHost.H(h.PlayerPos.X, h.PlayerPos.Z), h.PlayerPos.Z); var io = ImGui.GetIO(); io.DisplaySize = h.Size; io.DeltaTime = dt; ImGui.NewFrame(); g.Update(dt); h.Down.Clear(); g.Draw(); ImGui.Render(); frames++; }
    static bool Until(Func<bool> f, float sec, Action? each = null) { for (float t = 0; t < sec; t += 1 / 30f) { if (f()) return true; each?.Invoke(); Frame(); } return f(); }
    static void Run(float sec) => Until(() => false, sec);
    static void Step(Vector3 d, float speed) { d.Y = 0; d = Vector3.Normalize(d); h.PlayerPos += d * speed / 30; h.PlayerRot = h.CamYaw = MathF.Atan2(d.X, d.Z); }
    static bool Meet() { Until(() => g.Wild.Count > 2, 60, () => Step(new(1, 0, 1), 5)); return g.Wild.Count > 0; }
    static WildOne Nearest() => g.Wild.OrderBy(x => Vector3.Distance(x.A.Pos, h.PlayerPos)).First();
    static void Start(WildOne w) => typeof(KithGame).GetMethod("StartWild", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(g, [w]);
    static int aim = 2, to; static bool lit;
    static void Press(Battle b, bool light)
    {
        int key = 4; if (b.MustSwap) key = b.Bench().First(i => b.Plan[1 - b.Slot]?.Index != i || b.At(0, 1 - b.Slot).On); else if (b.Menu == BattleMenu.Aim) key = Math.Max(0, g.AimSpots(b).IndexOf(aim)); else if (b.Menu == BattleMenu.Lanterns) key = Math.Max(0, g.Carried.FindIndex(l => l.Key == "paper")); else if (b.Menu == BattleMenu.Team) key = to; else if (b.Menu == BattleMenu.Items) key = 8;
        else { var soft = light && !lit && g.Carried.Count > 0 ? new[] { 2, 3 }.Where(t => b.Target(t).On).ToList() : []; if (soft.Count > 0) { aim = soft[0]; lit = true; key = 5; } else if (b.Engine is { } e) { var a = e.ChooseAi(0)[b.Slot]; if (a is { Type: ActionType.Move }) { key = a.Index; aim = a.Target; } else if (a is { Type: ActionType.Swap } && b.Bench().Contains(a.Index) && b.Plan[0]?.Index != a.Index) { key = 6; to = a.Index; } } }
        h.Down.Add(GameKey.D1 + key);
    }

    static int Main(string[] args)
    {
        if (args.Length > 0) dir = args[0]; Directory.CreateDirectory(dir); if (OperatingSystem.IsWindows()) { rig = new Rig(); r = new WorldRenderer(rig.D); Console.WriteLine($"Device: {rig.Kind}"); } else Console.WriteLine("Device: none, playing only");
        ImGui.CreateContext(); var io = ImGui.GetIO(); io.IniFilename = null; io.DisplaySize = new(1600, 900); io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset; var ttf = OperatingSystem.IsWindows() ? @"C:\Windows\Fonts\arial.ttf" : "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"; h = new FakeHost { World = layer, Size = new(1600, 900) }; h.Fonts = [io.Fonts.AddFontFromFileTTF(ttf, 20), io.Fonts.AddFontFromFileTTF(ttf, 32), io.Fonts.AddFontFromFileTTF(ttf, 54)]; io.Fonts.Build(); byte* p = null; int tw = 0, th = 0; io.Fonts.GetTexDataAsRGBA32(0, &p, &tw, &th);
        g = new KithGame(h, new Settings { AutoJoin = false, BoldKith = false }, Directory.CreateTempSubdirectory().FullName, 3) { TimeSource = () => 1790000000 }; g.Enter(); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); /* the story is told already */ foreach (int id in new[] { 1, 5, 9 }) { var k = KithFactory.Create(id, 12, id); g.Save.Add(k); } g.Save.Items["paper"] = 30; g.RefreshCompanion(); Run(3);
        Walk(); Fight(); Night(); Walls(); Drop();
        Check("every frame of play was drawn without a problem", rig is null || trouble == "" && drawn >= frames, $"{drawn} of {frames} frames, {sizes} picture sizes{(trouble == "" ? "" : ", last trouble: " + trouble)}"); if (rig is not null) { Check("nothing shows through what stands before it", leaks == 0 && hidden > 2000, $"{hidden} pixels of kith were behind something, {leaks} of them changed"); Check("everybody is where the stand-in has them, and as large", strange == 0 && compared > 15, $"{compared} kith compared, {strange} strange, the least alike {worstOf}"); foreach (var m in rig.Complaints().Distinct().Take(9)) Check("Direct3D is content", false, m); r!.Dispose(); rig.Dispose(); }
        Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail > 0 ? 1 : 0;
    }

    static void Walk()
    {
        Check("wild kith around", Meet(), $"{g.Wild.Count}"); var w = Nearest(); Until(() => Vector3.Distance(w.A.Pos, h.PlayerPos) < 6, 20, () => Step(w.A.Pos - h.PlayerPos, 5)); h.CamYaw -= .25f; Frame(); Shot("game_1_walk");
        // Through a few zones and window sizes, the way a session goes
        foreach (var (zone, sz) in new[] { (141u, new Vector2(1280, 720)), (156u, new Vector2(1720, 720)), (148u, new Vector2(800, 1000)), (148u, new Vector2(1600, 900)) }) { h.Territory = zone; h.Size = sz; Run(1.5f); Meet(); Run(.5f); } Check("zones and sizes change", g.Companion is not null && g.Wild.Count > 0, $"{g.Wild.Count} wild kith after them");
    }
    static void Fight()
    {
        h.CamPitch = .42f; h.CamDist = 9; int fx = 0, lamps = 0, last = -99, tries = 0; bool two = false;
        while ((fx < 4 || lamps < 2) && tries++ < 5)
        {
            if (!Meet()) break; foreach (var k in g.Save.Team) KithFactory.Heal(k); var t = Nearest(); t.Spawn.Partner ??= KithFactory.Create(10, Math.Max(4, t.Spawn.Kith.Level), 77); Until(() => Vector3.Distance(t.A.Pos, h.PlayerPos) < 3 || g.Battle is not null, 30, () => Step(t.A.Pos - h.PlayerPos, 5)); if (g.Battle is null) Start(t); lit = false; int from = frames, best = 0; two |= g.Battle?.Foes.Count == 2;
            Until(() => g.Battle is null, 150, () =>
            {
                if (g.Battle is not { } b) return; var f = layer.Last; int n = f.Motes.Count; best = Math.Max(best, n);
                if (g.Lamp.Prop is { } lamp && lamps < 2 && frames - last > 20 && (lamps == 0 ? lamp.Pos.Y - h.PlayerPos.Y > 1.2f : g.Lamp.Alive > 12)) { lamps++; last = frames; Shot($"game_3_lantern{lamps}"); }
                else if (g.Lamp.Prop is null && fx < 4 && g.Fx.Alive > 24 && n > 60 && frames - last > 75) { fx++; last = frames; Shot($"game_2_fight{fx}"); }
                if (b.Choosing) Press(b, true); else if (b.Finished) h.Down.Add(GameKey.Interact);
            }); g.Battle = null; while (g.Learning.Count > 0) { g.Learn(0); Frame(); } Console.WriteLine($"  a fight of {frames - from} frames, up to {best} motes"); Run(.5f);
        }
        Check("a fight, two against two, and a lantern", two && fx >= 2 && lamps >= 1, $"{fx} effects and {lamps} lanterns seen");
    }
    static void Night()
    {
        h.CamPitch = .30f; h.CamDist = 7.5f; h.EorzeaHour = 22; h.Territory = 156; Run(3); Meet(); var w = Nearest(); w.A.Prismatic = true; Until(() => Vector3.Distance(w.A.Pos, h.PlayerPos) < 5.5f, 20, () => Step(w.A.Pos - h.PlayerPos, 5)); h.CamYaw += .3f; Run(1); Shot("game_4_night"); h.EorzeaHour = 13;
    }
    static void Walls()
    {
        // The long wall with its doorway, looked at from the east
        FakeHost.Course = true; g.Dispose(); var keep = h; void Look(float x, float z, float dist, float pitch) { h = new FakeHost { World = layer, Size = new(1600, 900), PlayerPos = new(x, 0, z), PlayerRot = -MathF.PI / 2, CamYaw = -MathF.PI / 2, CamDist = dist, CamPitch = pitch, Fonts = keep.Fonts }; Drop(); size = default; }
        void Play(Stage s, List<Actor> l, int n) { ImGui.GetIO().DisplaySize = h.Size; for (int i = 0; i < n; i++) { ImGui.NewFrame(); s.Tick(l, 1 / 60f); s.Draw(l); ImGui.Render(); frames++; } } static Actor Make(Stage s, int model, float x, float z, float yaw = 1.5f) { var a = new Actor { Model = model, Seed = model * 1.3f % 7, Yaw = yaw }; s.Warp(a, new(x, FakeHost.H(x, z), z)); return a; }
        Look(-9, 2.5f, 9, .36f); { var s = new Stage(h); var l = new List<Actor> { Make(s, 9, -22.3f, 6), Make(s, 9, -22.2f, 1.75f, 1.2f), Make(s, 7, -21.6f, -.5f, 1.4f), Make(s, 20, -22.5f, -5), Make(s, 24, -17.5f, 5.5f, 2.2f), Make(s, 4, -16.5f, -2.2f, 1), Make(s, 12, -14.5f, 1.2f, 2.4f) }; Play(s, l, 120); Shot("game_5_wall"); }
        // At the corner: half of it seen
        Look(-13, 17, 7.5f, .3f); { var s = new Stage(h); float x = -21.2f - KithModels.Get(9).Height * .45f; var eye = h.View.CameraPos; var a = Make(s, 9, x, eye.Z + (18 - eye.Z) * (eye.X - x) / (eye.X + 20.2f), .9f); Play(s, [a], 90); Shot("game_6_corner"); }
        // Wholly behind it, glittering, with a ring at its feet
        Look(-13, 9, 7.5f, .3f); int changed = 0; foreach (int model in new[] { 9, 10, 4, 24, 1 }) { var s = new Stage(h); var a = Make(s, model, -22.5f - KithModels.Get(model).Height, 9); a.Prismatic = a.Elder = true; var l = new List<Actor> { a }; for (int i = 0; i < 60; i++) { s.Rings.Clear(); s.Rings.Add((a, 0xFFD36A, 1)); if (i % 20 == 0) s.Burst(a.Mid, 0xFFC040, 30, 1.5f); Play(s, l, 1); }
            if (rig is null || r is null) continue; var f = layer.Last; int w = 1600, hh = 900; var soft = new SoftWorld(h, w, hh); var z = rig.Depth((x, y) => Z(soft.D[y * w + x]), w, hh, w, hh); var on = rig.Picture(w, hh, soft.R.Px); var was = rig.Bytes(on, out _); rig.Draw(r, on, z, new(w, hh), true, Turned(f.ViewProj), f.Eye, f); var now = rig.Bytes(on, out _); for (int i = 0; i < was.Length; i += 4) if (!was.AsSpan(i, 4).SequenceEqual(now.AsSpan(i, 4))) changed++; on->Release(); z->Release(); if (f.Kith.Count == 0 || f.Motes.Count == 0 || f.Rings.Count == 0) Check("the frame behind the wall holds something", false, $"{f.Kith.Count} {f.Motes.Count} {f.Rings.Count}"); }
        if (rig is not null) Check("kith, ring and sparks wholly behind a wall change nothing", changed == 0, $"{changed} pixels over five kith"); FakeHost.Course = false;
    }
}
