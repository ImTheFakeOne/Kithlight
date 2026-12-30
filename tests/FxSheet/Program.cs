using System.Diagnostics; using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
// Contact sheets of lanterns, the capture and every element's moves, plus checks on time, particle count and tidying up. Usage: FxSheet [folder] [models|capture|moves|states|checks ...]
string outDir = Path.GetFullPath(args.Length > 0 ? args[0] : "../out"); Directory.CreateDirectory(outDir); bool Want(string s) => args.Length < 2 || args.Skip(1).Contains(s);
if (Want("models")) Lamps.Sheets(outDir);
if (Want("capture")) Sheets.Capture(outDir); if (Want("moves")) Sheets.Moves(outDir); if (Want("states")) Sheets.States(outDir);
return Want("checks") ? Sheets.Checks() : 0;

static class Lamps
{
    static void Cell(Raster r, int x, int y, int size, int id, float yaw, float t, int ss, bool sky)
    {
        // Same camera as Stage.Portrait, so this is also what a shop icon looks like.
        var m = KithModels.Get(id); float h = m.Height + m.Hover; var cam = new Vector3(0, h * .72f, h * 2.6f); var v = new RenderView { CameraPos = cam, Origin = new(x, y), Size = new(size), ViewProj = Matrix4x4.CreateLookAt(cam, new(0, h * .47f, 0), Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.60f, 1, .05f, 100) };
        for (int j = 0; j < size; j++) for (int i = 0; i < size; i++) r.Px[(y + j) * r.W + x + i] = sky ? Vector3.Lerp(new(.46f, .62f, .78f), new(.45f, .55f, .34f), Math.Clamp((j / (float)size - .55f) * 8, 0, 1)) : new Vector3(.133f, .157f, .259f);
        var st = new RenderStyle { LightDir = new(.5f, 1, .8f), LightColor = new(1.02f, .96f, .88f), Ambient = new(.60f, .60f, .70f), Alpha = 1 }; var f = new MeshFrame(); if (!KithRenderer.Build(m, new KithPose { Time = t }, Matrix4x4.CreateRotationY(yaw), v, st, f)) return;
        for (int k = 0; k < f.IndexCount; k += 3) { int a = f.Indices[k], b = f.Indices[k + 1], c = f.Indices[k + 2]; r.Tri(f.Pos[a], f.Pos[b], f.Pos[c], f.Color[a], f.Color[b], f.Color[c], clip: new(x, y, x + size, y + size)); }
    }
    public static void Sheets(string dir)
    {
        const int S = 2; int n = Lanterns.All.Count; var r = new Raster(5 * 300 * S, 2 * 300 * S); r.Fill((_, _) => new(.133f, .157f, .259f)); for (int i = 0; i < n; i++) Cell(r, i % 5 * 300 * S, i / 5 * 300 * S, 300 * S, KithModels.Lantern + i, .35f, 1.1f, S, true); Cell(r, 4 * 300 * S, 300 * S, 300 * S, KithModels.Pickup, .35f, 1.1f, S, true); r.Save(Path.Combine(dir, "fx_lanterns.png"), S);
        r = new Raster(n * 64 * S, 4 * 64 * S); for (int i = 0; i < n; i++) for (int j = 0; j < 4; j++) Cell(r, i * 64 * S, j * 64 * S, 64 * S, KithModels.Lantern + i, j == 1 ? 1.5f : j == 2 ? .8f : .35f, .4f + j * .37f, S, j == 3); r.Save(Path.Combine(dir, "fx_lantern_icons.png"), S);
        Console.WriteLine(string.Join(", ", Enumerable.Range(0, n).Select(i => $"{Lanterns.All[i].Key} {KithModels.Get(KithModels.Lantern + i).V.Length}v")));
    }
}
/// <summary>A small field with fighters on it, driven the way a battle drives the effects.</summary>
sealed unsafe class Scene : IDisposable
{
    public const int CW = 480, CH = 360; public readonly FakeHost H = new(); public readonly Stage Stage; public readonly LanternShow Lamp; public readonly BattleFx Fx; public readonly Actor[] Us, Them; readonly byte[] px; readonly int tw, th; public double Ms; public int Frames;
    public Scene(int[] us, int[] them)
    {
        FakeHost.Course = true; ImGui.CreateContext(); var io = ImGui.GetIO(); io.IniFilename = null; io.DisplaySize = new(CW * 2, CH * 2); io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset; io.Fonts.AddFontDefault(); io.Fonts.Build(); byte* q = null; io.Fonts.GetTexDataAsRGBA32(0, &q, ref tw, ref th); px = new Span<byte>(q, tw * th * 4).ToArray();
        if (Environment.GetEnvironmentVariable("LAYER") == "1") H.World = new SoftLayer(); H.Size = new(CW * 2, CH * 2); H.CamYaw = .45f; H.CamDist = 8.2f; H.CamPitch = .34f; H.PlayerPos = new(-2.2f, 0, 0); H.PlayerRot = .2f; H.CamAt = null; Stage = new(H); Lamp = new(Stage, H); Fx = new(Stage, H); for (int i = 0; i < 2; i++) { var draw = Stage.Painters[i]!; Stage.Painters[i] = (d, front) => { var sw = Stopwatch.StartNew(); draw(d, front); Ms += sw.Elapsed.TotalMilliseconds; }; }
        Us = us.Select((m, i) => Make(m, new(i * 2.1f - .2f, 0, 1.2f), 0)).ToArray(); Them = them.Select((m, i) => Make(m, new(3.6f + i * 2.3f, 0, 5.4f), MathF.PI)).ToArray(); Fx.PartnerOf = a => Us.FirstOrDefault(u => u != a && Us.Contains(a)) ?? Them.FirstOrDefault(u => u != a && Them.Contains(a)); for (int i = 0; i < 20; i++) Step(1 / 60f);
    }
    Actor Make(int model, Vector3 p, float yaw) { var a = new Actor { Model = model, Yaw = yaw, Seed = model % 7 }; Stage.Warp(a, p); a.Fade = 1; return a; }
    IEnumerable<Actor> Everyone => Us.Concat(Them).Concat(Lamp.Prop is { } p ? [p] : Array.Empty<Actor>());
    public ImDrawDataPtr Step(float dt, float pace = 1) { ImGui.GetIO().DeltaTime = dt; ImGui.NewFrame(); var sw = Stopwatch.StartNew(); Fx.Tick(dt * pace); Lamp.Tick(dt * pace); Ms += sw.Elapsed.TotalMilliseconds; Stage.Tick(Everyone, dt); var dl = ImGui.GetBackgroundDrawList(); dl.PushTextureID(ImGui.GetFontTexIdWhitePixel()); Stage.Draw(Everyone); dl.PopTextureID(); Frames++; ImGui.Render(); return ImGui.GetDrawData(); }
    public void Run(float s, float pace = 1, float dt = 1 / 60f) { for (float t = 0; t < s - .001f; t += dt) Step(dt, pace); }
    /// <summary>Paints the last frame into one cell of a sheet, zoomed about a point of the world.</summary>
    public void Shot(Raster sheet, int cx, int cy, float zoom = 1, Vector3? about = null, bool night = false)
    {
        var dd = ImGui.GetDrawData(); var r = new Raster(CW * 2, CH * 2); if (H.World is SoftLayer { Last: { } wf }) { var world = new SoftWorld(H, CW * 2, CH * 2); world.Draw(wf); r = world.R; } float k = night ? .4f : 1; if (H.World is null) r.Fill((x, y) => Vector3.Lerp(new(.40f, .62f, .82f), new(.82f, .88f, .88f), Math.Clamp(y / 240f, 0, 1)) * k); var v = H.View;
        Vector2? P(float x, float z) { var c = Vector4.Transform(new Vector4(x, FakeHost.H(x, z), z, 1), v.ViewProj); return c.W < .3f ? null : new Vector2(.5f * (c.X / c.W + 1), .5f * (1 - c.Y / c.W)) * v.Size; }
        if (H.World is null) for (int i = -30; i < 30; i++) for (int j = 40; j > -14; j--) if (P(i, j) is { } a && P(i + 1, j) is { } b && P(i + 1, j + 1) is { } c && P(i, j + 1) is { } d) { float n = MathF.Sin(i * 1.7f) * MathF.Sin(j * 2.1f) * .035f; var q = Vector3.Lerp(new(.38f + n, .50f + n, .27f), new(.70f, .80f, .80f), Math.Clamp(j / 60f, 0, .7f)) * k; uint u = 0xFF000000 | (uint)(q.Z * 255) << 16 | (uint)(q.Y * 255) << 8 | (uint)(q.X * 255); r.Tri(a, b, c, u, u, u); r.Tri(a, c, d, u, u, u); }
        for (int n = 0; n < dd.CmdListsCount; n++) { var l = new ImDrawListPtr(dd.CmdLists[n]); for (int c = 0; c < l.CmdBuffer.Size; c++) { var cmd = l.CmdBuffer[c]; for (uint i = 0; i < cmd.ElemCount; i += 3) { ImDrawVert V(uint e) => l.VtxBuffer[(int)(cmd.VtxOffset + l.IdxBuffer[(int)(cmd.IdxOffset + e)])]; var a = V(i); var b = V(i + 1); var d = V(i + 2); r.Tri(a.Pos, b.Pos, d.Pos, a.Col, b.Col, d.Col, clip: cmd.ClipRect); } } }
        var mid = about is { } w && Stage.Project(w, out var s) ? s : v.Size / 2; float span = CW * 2 / zoom, tall = CH * 2 / zoom; mid = new(Math.Clamp(mid.X, span / 2, CW * 2 - span / 2), Math.Clamp(mid.Y, tall / 2, CH * 2 - tall / 2));
        for (int y = 0; y < CH; y++) for (int x = 0; x < CW; x++) { Vector3 sum = default; for (int j = 0; j < 2; j++) for (int i = 0; i < 2; i++) { int sx = (int)(mid.X - span / 2 + (x + .25f + i * .5f) / CW * span), sy = (int)(mid.Y - tall / 2 + (y + .25f + j * .5f) / CH * tall); sum += r.Px[Math.Clamp(sy, 0, r.H - 1) * r.W + Math.Clamp(sx, 0, r.W - 1)]; } int o = (cy * CH + y) * sheet.W + cx * CW + x; if (o < sheet.Px.Length) sheet.Px[o] = x < 2 || y < 2 ? new(.08f, .08f, .14f) : sum / 4; }
    }
    public void Dispose() => ImGui.DestroyContext();
}
static class Sheets
{
    static Raster New(int cols, int rows) => new(cols * Scene.CW, rows * Scene.CH);
    public static void Capture(string dir)
    {
        foreach (var (file, key, bright, stays, sways, night, foe) in new[] { ("fx_capture_stay", "paper", false, true, 3, false, 2), ("fx_capture_free", "moonlit", false, false, 2, true, 5), ("fx_capture_bright", "silver", true, true, 1, false, 14) })
        {
            using var s = new Scene([8], [foe]); if (night) s.H.EorzeaHour = 23; var r = New(4, 3); int cell = 0; var foeAt = s.Them[0].Mid; void Snap(float z = 2.0f, Vector3? at = null) { if (cell < 12) s.Shot(r, cell % 4, cell++ / 4, z, at ?? foeAt, night); }
            float wait = s.Lamp.Throw(key, s.H.PlayerPos + new Vector3(0, 1.3f, 0), s.Them[0], bright), at = 0; void To(float t) { s.Run(t - at); at = t; } To(.25f); Snap(1); To(.68f); Snap(); To(.90f); Snap(); To(1.15f); Snap(); To(1.35f); Snap(); To(wait); at = 0;
            for (int i = 1; i <= sways; i++) { float w = s.Lamp.Flicker(i); at = 0; To(.17f); Snap(2.4f); To(w * .5f); if (sways < 3) Snap(2.4f); To(w); } at = 0;
            if (stays) { float w = s.Lamp.Stay(); To(.2f); Snap(); To(.55f); Snap(); To(1.15f); Snap(); To(1.5f); Snap(1); To(w); } else { float w = s.Lamp.BreakFree(); To(.09f); Snap(); To(.24f); Snap(); To(.45f); Snap(); To(w); } while (cell < 12) Snap(1); r.Save(Path.Combine(dir, file + ".png"));
        }
    }
    static Move Made(Element e, MoveKind k, int power, int hold = 0, Aim aim = Aim.Foe, TeamUp? up = null) => new("x", "x", e, k, power, 10, hold, Pace.Normal, aim, "", [], up);
    static void Row(Raster r, int cx, int cy, Move m, float mult, bool team = false, bool both = false, bool self = false, float zoom = 1.35f)
    {
        using var s = new Scene(team ? [7, 16] : [8], both ? [12, 14] : [12]); if (team) s.Us[0].Model = 11; var from = s.Us[0]; var to = self ? new List<Actor> { from } : s.Them.Take(both ? 2 : 1).ToList(); from.Attack = 0; float w = s.Fx.Cast(m, from, to, team); s.Run(w * (m.Kind == MoveKind.Support ? .9f : .68f)); s.Shot(r, cx, cy, zoom, Vector3.Lerp(from.Mid, s.Them[^1].Mid, .5f)); if (m.Kind == MoveKind.Support) return;
        s.Run(w * .32f); foreach (var t in to) { t.Hurt = 1; t.Flash = .8f; s.Fx.Land(m, t, 30, mult); } s.Run(.13f); s.Shot(r, cx + 1, cy, both ? 1.5f : 2.2f, both ? Vector3.Lerp(to[0].Mid, to[1].Mid, .5f) : to[0].Mid);
    }
    public static void Moves(string dir)
    {
        var all = Enum.GetValues<Element>(); foreach (var (file, k, power) in new[] { ("fx_mystic", MoveKind.Mystic, 95), ("fx_physical", MoveKind.Physical, 80) }) { var r = New(6, 5); for (int i = 0; i < all.Length; i++) Row(r, i % 3 * 2, i / 3, Made(all[i], k, power), 1); r.Save(Path.Combine(dir, file + ".png")); }
        { var r = New(5, 3); for (int i = 0; i < all.Length; i++) Row(r, i % 5, i / 5, Made(all[i], MoveKind.Support, 0, 0, Aim.Self), 1, self: i % 2 == 0, zoom: 1.2f); r.Save(Path.Combine(dir, "fx_support.png")); }
        { var r = New(4, 4); Row(r, 0, 0, Made(Element.Fire, MoveKind.Mystic, 45), 1); Row(r, 2, 0, Made(Element.Fire, MoveKind.Mystic, 130, 2), 1); Row(r, 0, 1, Made(Element.Water, MoveKind.Mystic, 80), .5f); Row(r, 2, 1, Made(Element.Water, MoveKind.Mystic, 80), 2); Row(r, 0, 2, Made(Element.Metal, MoveKind.Physical, 120, 1), .5f); Row(r, 2, 2, Made(Element.Metal, MoveKind.Physical, 120, 1), 4); Row(r, 0, 3, Made(Element.Fire, MoveKind.Mystic, 90, 0, Aim.Foe, new(Element.Wind, 20, [], "")), 1, team: true); Row(r, 2, 3, Made(Element.Storm, MoveKind.Mystic, 100, 0, Aim.BothFoes), 1, both: true); r.Save(Path.Combine(dir, "fx_strength.png")); }
    }
    public static void States(string dir)
    {
        var st = Enum.GetValues<Status>().Where(x => x is not (Status.None or Status.Slowed)).ToArray(); var r = New(7, 4); for (int i = 0; i < st.Length; i++) { using var s = new Scene([8], [12]); var a = s.Them[0]; s.H.CamAt = a.Pos + new Vector3(-1.5f, 1.2f, -2.2f); s.H.PlayerPos = a.Pos + new Vector3(1.5f, -1.75f, 2.2f); s.Fx.Condition(st[i], a, false); s.Run(.26f); s.Shot(r, i % 7, i / 7 * 2, 1.5f, a.Mid); for (int k = 0; k < 170; k++) { s.Fx.Linger(st[i], a, 1 / 60f); s.Step(1 / 60f); } s.Shot(r, i % 7, i / 7 * 2 + 1, 1.5f, a.Mid); } r.Save(Path.Combine(dir, "fx_conditions.png"));
    }
    public static int Checks()
    {
        int fail = 0; void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; } var real = Enum.GetValues<Element>().SelectMany(e => new[] { MoveKind.Physical, MoveKind.Mystic, MoveKind.Support }.SelectMany(k => new[] { 40, 140 }.Select(p => Made(e, k, p, p > 100 ? 2 : 0, Aim.BothFoes, new(Element.Fire, 1, [], ""))))).ToList();
        {
            using var s = new Scene([8, 16], [12, 14]); float lo = 9, hi = 0; int peak = 0; foreach (var m in real) foreach (bool up in new[] { false, true }) { float w = s.Fx.Cast(m, s.Us[0], m.Kind == MoveKind.Support ? s.Us : s.Them, up); lo = MathF.Min(lo, w); hi = MathF.Max(hi, w); s.Run(w, 1, 1 / 30f); if (m.Kind != MoveKind.Support) { s.Fx.Land(m, s.Them[0], 9, 4); s.Fx.Land(m, s.Them[1], 9, 2); } foreach (var a in s.Us.Concat(s.Them)) { s.Fx.Linger(Status.Scorched, a, .1f); s.Fx.Linger(Status.Mending, a, .1f); } s.Run(.75f, 1, 1 / 30f); peak = Math.Max(peak, s.Fx.Alive); }
            Check("casts take .25 to .7 s", lo >= .25f && hi <= .7001f, $"{lo:0.00} to {hi:0.00}"); Check("never more than 120 motes", s.Fx.Peak <= 120, $"peak {s.Fx.Peak} with team-ups on two weak spots"); s.Ms = 0; s.Frames = 0; foreach (var m in real) { float w = s.Fx.Cast(m, s.Us[0], s.Them, true); s.Run(w); foreach (var t in s.Them) s.Fx.Land(m, t, 9, 4); s.Run(.3f); } Check("effects under .3 ms a frame", s.Ms / s.Frames < .3, $"{s.Ms / s.Frames:0.000} ms"); s.Fx.Cast(real[4], s.Us[0], s.Them, true); s.Run(.1f); s.Fx.Clear(); s.Step(1 / 60f); Check("battle effects clear at once", s.Fx.Alive == 0);
            s.Fx.Peak = 0; for (int i = 0; i < 1200; i++) { foreach (var a in s.Us.Concat(s.Them)) { s.Fx.Linger(Status.Scorched, a, 1 / 60f); s.Fx.Linger(Status.Veiled, a, 1 / 60f); } s.Step(1 / 60f); } Check("eight conditions stay quiet", s.Fx.Peak is >= 14 and <= 32, $"{s.Fx.Peak} motes at most");
        }
        foreach (float pace in new[] { 1f, 2.4f }) foreach (float dt in new[] { 1 / 144f, 1 / 30f }) foreach (bool stay in new[] { false, true })
        {
            using var s = new Scene([8], [2]); var k = s.Them[0]; bool ok = true; void Go(float w) { for (float t = 0; t < w; t += dt * pace) s.Step(dt, pace); } Go(s.Lamp.Throw("dawn", new(0, 1.3f, 0), k, false)); ok &= k.Hidden && k.Fade < .02f && s.Lamp.Prop is not null; for (int i = 1; i <= 3; i++) { Go(s.Lamp.Flicker(i)); ok &= k.Hidden && k.Fade < .05f; } Go(stay ? s.Lamp.Stay() : s.Lamp.BreakFree()); ok &= s.Lamp.Prop is null && k.Hidden == stay && (stay ? k.Fade < .05f : k.Fade > .95f && k.Flash < .05f); Check($"capture {(stay ? "stays" : "breaks free")} at {pace}x, {1 / dt:0} fps", ok, $"fade {k.Fade:0.00}, peak {s.Lamp.Peak}");
        }
        { bool ok = true; for (int stop = 0; stop < 24; stop += 3) { using var s = new Scene([8], [2]); s.Lamp.Throw("paper", new(0, 1.3f, 0), s.Them[0], stop % 2 == 0); s.Run(stop * .08f); if (stop > 18) s.Lamp.Flicker(2); s.Lamp.Clear(); s.Run(.8f, 1, 1 / 30f); ok &= s.Lamp.Prop is null && s.Lamp.Alive == 0 && !s.Them[0].Hidden && s.Them[0].Fade > .9f && s.Them[0].Flash < .05f; } Check("clearing at any moment brings the kith back", ok); }
        foreach (var n in Enum.GetValues<Sfx>()) { var o = Kithlight.Core.Audio.Synth.Effect(n.ToString()); if (o.Any(v => !float.IsFinite(v) || MathF.Abs(v) > 1) || MathF.Abs(o[^1]) > .02f) Check("sound " + n, false); } var names = Enum.GetValues<Sfx>().Where(x => x >= Sfx.LanternThrow).Select(x => Kithlight.Core.Audio.Synth.Effect(x.ToString())).ToList(); Check("each lantern sound is its own", names.Select(o => o.Take(9000).Sum(v => MathF.Abs(v))).Distinct().Count() == names.Count); Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail;
    }
}
