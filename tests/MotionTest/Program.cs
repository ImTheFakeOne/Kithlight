using System.Diagnostics; using System.Numerics; using System.Reflection; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net; using Kithlight.Game; using Kithlight.Render;
// Does everything that lives move smoothly? Plays the same things at 30, 60 and 144 frames a second and measures how fast any part ever turns or travels from one frame to the next.
// A real movement has the same top speed at every frame rate. A jump doesn't: it takes one frame however short that is, so at 144 it shows up as an enormous speed.
// Also: nobody may hold the same pose for two frames running, and nobody may stop in mid-stride.
int fail = 0; void Check(string n, bool ok, string i) { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n}: {i}"); if (!ok) fail++; }

// The blow has to be there when the battle says so, whatever it is and however fast FFXIV runs
void Blows()
{
    float worst = 0; foreach (int fps in new[] { 30, 60, 144 }) foreach (float due in new[] { .16f, .26f, .38f, .5f }) { var h = new FakeHost { World = new SoftLayer() }; var s = new Stage(h); var a = new Actor { Model = 14, Pos = new(2, FakeHost.H(2, 2), 2) }; s.Warp(a, a.Pos); var l = new List<Actor> { a }; for (int i = 0; i < 20; i++) s.Tick(l, 1f / fps); a.Attack = 0; a.Strikes = due; float t = 0, at = 9; while (a.Attack >= 0 && t < 3) { s.Tick(l, 1f / fps); t += 1f / fps; if (a.Attack >= Joints.Lands - .002f && at > 8) at = t; } worst = MathF.Max(worst, MathF.Abs(at - due) * fps); } Check("a blow lands when it should", worst <= 1.01f, $"at most {worst:0.00} frames off, for blows due after .16 to .5 seconds at 30, 60 and 144");
}
string only = Environment.GetEnvironmentVariable("ONLY") ?? ""; int[] rates = [30, 60, 144]; const float JointTurn = 70, JointWay = 18; // radians a second, and yalms a second for each yalm of a kith's height if it is taller than one
if (only is "" or "one")
{
    var worst = new Dictionary<int, Gauge>(); foreach (int fps in rates) { var g = worst[fps] = new Gauge(); for (int no = 1; no <= GameData.AllSpecies.Count; no++) Play(no, fps, 1800, g); Play(KithModels.Guide, fps, 1800, g); }
    foreach (int fps in rates) Check($"stand, walk, turn, run, attack, hurt and faint at {fps}", worst[fps].Turn < JointTurn && worst[fps].Way < JointWay && worst[fps].Turn < worst[30].Turn * 1.5f && worst[fps].Same == 0, worst[fps].ToString());
    var wrap = new Gauge(); for (int no = 1; no <= GameData.AllSpecies.Count; no++) Play(no, 144, 3597.5, wrap, 5); Check("the clock starting again after an hour", wrap.Turn < JointTurn && wrap.Way < JointWay, wrap.ToString());
}
if (only is "" or "joints") JointTest.Smooth(Check); if (only is "" or "sculpts") JointTest.Sculpts(Check); if (only == "look") JointTest.Look(args[0], float.Parse(args[1]), float.Parse(args[2]), int.Parse(args[3])); if (only == "strips") { Directory.CreateDirectory("../out"); JointTest.Strips("../out"); }
if (only is "" or "herd") foreach (int fps in rates)
{
    var e = new Herd(fps); e.Run(6); e.G0 = new(); e.Run(fps == 144 ? 10 : 16); var still = e.G0; e.G0 = new(); e.Run(fps == 144 ? 8 : 14, 6); var run = e.G0;
    foreach (var (n, g) in new[] { ("standing among them", still), ("running past them", run) }) Check($"a wild herd at {fps}, {n}", g.Turn < JointTurn && g.Way < JointWay && g.Same < 4 && g.Stalls == 0 && g.Seen > 1000, g + $"; {e.Count} about, the furthest drawn at {e.Furthest:0} yalms, rays {e.Game.Life.WorstRays} at most");
}
if (only is "" or "cost")
{
    var e = new Herd(60); e.Run(10); e.All = true; var t = new List<double>(); for (int i = 0; i < 600; i++) { e.Run(1 / 60f); t.Add(e.Took); } t.Sort(); int kith = e.Layer.Last!.Kith.Count; double mid = t[300], each = mid / kith; Check("cost of posing and filling 64 kith", each * 64 < .5, $"{each * 64:0.000} ms ({kith} drawn in {mid:0.000} ms, {t[570]:0.000} at the 95th percentile, {e.Layer.Last.PartCount} parts)");
}
if (only is "" or "crew")
{
    // The same meadow once more, with every kith a puppet with joints
    var cache = (Dictionary<int, KithMesh>)typeof(KithModels).GetField("cache", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!; for (int i = 1; i <= GameData.AllSpecies.Count; i++) { KithModels.Get(i); cache[i] = Puppets.All[i % Puppets.All.Length].M; }
    foreach (int fps in rates) { var e = new Herd(fps); e.Run(6); e.G0 = new(); e.Run(10); e.Run(6, 6); var g = e.G0; Check($"a herd with joints at {fps}", g.Turn < 55 && g.Way < 18 && g.Same < 4 + g.Seen / 20000 /* a small one at the top of its breath */ && g.Stalls == 0, g.ToString()); }
    { var e = new Herd(60); e.Run(10); e.All = true; var t = new List<double>(); for (int i = 0; i < 600; i++) { e.Run(1 / 60f); t.Add(e.Took); } t.Sort(); int kith = e.Layer.Last!.Kith.Count; double draw = t[300] / kith * 64; var m = Puppets.All[0].M; var rig = Rig.Of_(m); var b = new Motion[64]; var d = new Doings { Scale = 1, At = new(1, 0, 1) }; for (int i = 0; i < 64; i++) { b[i] = new(); b[i].Wear(m); } t.Clear(); var at = new Matrix4x4[m.Parts.Length]; double pose = 0; for (int f = 0; f < 800; f++) { d.At.Z += .05f; long a = Stopwatch.GetTimestamp(); for (int i = 0; i < 64; i++) b[i].Step(rig, d, 1 / 60f, i); long c = Stopwatch.GetTimestamp(); for (int i = 0; i < 64; i++) KithRenderer.Pose(m, new KithPose { Time = f / 60f, Seed = i, Body = b[i] }, Matrix4x4.CreateTranslation(d.At), at); t.Add(Stopwatch.GetElapsedTime(a).TotalMilliseconds); if (f == 799) pose = Stopwatch.GetElapsedTime(c).TotalMilliseconds; } t.Sort();
        Check("cost of 64 with joints", t[400] < .7, $"{t[400]:0.000} ms to move and pose 64 running four-legged ones of {m.Parts.Length} parts ({pose:0.000} of it posing); posing and filling a mixed herd {draw:0.000} ms for 64 ({e.Layer.Last.PartCount / kith} parts each)"); }
}
if (only is "" or "fellow") Fellow();
if (only is "" or "blow") Blows();
if (only is "" or "land")
{
    // The land far off is not loaded until you come nearer, as may well be so in FFXIV.
    var e = new Herd(60); e.H.Loaded = 60; e.Run(12); int near = e.Count; long r0 = e.H.Rays; e.Run(20); float per = (e.H.Rays - r0) / 20f; bool on = e.Game.Wild.All(w => w.Doing == Doing.Fly || MathF.Abs(w.A.Pos.Y - FakeHost.H(w.A.Pos.X, w.A.Pos.Z)) < .5f); e.H.Loaded = 120; e.Run(14); int far = e.Count; Check("land that is not there yet", near > 15 && far > near * 1.6f && on && per < 130, $"{near} kith while 60 yalms were loaded, {per:0} rays a second meanwhile, {far} within 14 seconds of more being there; all on the ground: {on}");
}
if (only is "" or "clock")
{
    // A frame clock that trembles by a tenth, and one in whole milliseconds as Dalamud may hand it out
    var r = new Random(4); var s = new Steady(); double real = 0, got = 0, lo = 9, hi = 0; for (int i = 0; i < 3000; i++) { double raw = (1 + (r.NextDouble() - .5) * .2) / 144; if (i == 1500) raw = .2; real += raw; float d = s.Next(raw); got += d; if (i > 200 && i is < 1499 or > 1520) { lo = Math.Min(lo, d * 144); hi = Math.Max(hi, d * 144); } } Check("the frame clock", lo > .94 && hi < 1.06 && Math.Abs(real - got) < .005, $"frames that tremble by 10% come out within {(1 - lo) * 100:0.0}% and {(hi - 1) * 100:0.0}%, and {Math.Abs(real - got) * 1000:0.0} ms are lost in {real:0} seconds");
}
Console.WriteLine(fail == 0 ? "ALL SMOOTH" : $"{fail} FAILED"); return fail == 0 ? 0 : 1;

// One kith goes through everything it can do.
static void Play(int model, int fps, double from, Gauge g, float until = 15)
{
    FakeHost.Course = false; var layer = new SoftLayer(); var h = new FakeHost { World = layer, PlayerPos = new(0, 0, 0), CamAt = new(9, 6, -4) }; h.PlayerPos = h.PlayerPos with { Y = FakeHost.H(0, 0) }; var s = new Stage(h) { Time = from }; var a = new Actor { Model = model, Seed = model % 10, Pos = new(2, FakeHost.H(2, 2), 2) }; s.Warp(a, a.Pos); var all = new List<Actor> { a }; float dt = 1f / fps; bool hit = false, struck = false, again = false; g.Forget();
    for (int i = 0; i * dt < until; i++)
    {
        float t = i * dt; if (t is > 1 and < 4) s.Move(a, new(2, 0, 14), (t < 2.6f ? 1.6f : 4) * MathF.Min(1, KithModels.Get(model).Height / .8f), dt); else if (t is >= 4 and < 5) s.Settle(a, dt); else if (t is >= 5 and < 7) { a.Face(a.Pos + new Vector3(0, 0, t < 6 ? -5 : 5), dt, 7); s.Settle(a, dt); } else if (t is >= 7 and < 8) s.Move(a, new(8, 0, 6), 2.2f, dt); else s.Settle(a, dt);
        if (t > 8.5f && !struck) { struck = true; a.Attack = 0; } if (t > 9.5f && !hit) { hit = true; a.Hurt = 1; } if (t > 10.5f && !again) { again = true; a.Attack = 0; } a.Fainting = t is > 11 and < 13.5f; s.Tick(all, dt); s.Draw(all); if (Environment.GetEnvironmentVariable("LEGS") is { } lg && lg.Split(',') is [var l0, var l1, var l2] && int.Parse(l0) == model && t > float.Parse(l1) && t < float.Parse(l2) && a.Body is { } bo) { var rg = Rig.Of_(KithModels.Get(model)); var fr = layer.Last!; var kd = fr.Kith[0]; var pm = fr.Parts.AsSpan(kd.PartsAt, kd.Mesh.Parts.Length); string line = $"{fps} {t:0.000} c{bo.At.Cycle:0.00} d{bo.At.Duty:0.00} v{a.Pace:0.0}"; for (int q = 0; q < rg.Legs.Length && q < 4; q++) { var H = Vector3.Transform(rg.Legs[q].H, pm[rg.Legs[q].Hip]); var A = Vector3.Transform(rg.Legs[q].A, pm[rg.Legs[q].Foot]); var e = (A - H) / (rg.Legs[q].La + rg.Legs[q].Lb); line += $" | {(bo.FootAt(q).Stands ? "_" : "^")} {e.X:0.00} {e.Y:0.00} {e.Z:0.00}"; } Console.WriteLine(line); }
        g.Take(layer.Last!, dt, $"{(model <= GameData.AllSpecies.Count ? GameData.GetSpecies(model).Name : "person")} at {t:0.00}");
    }
}
// Another Keeper, whose place only changes ten times a second, with a kith at their heels.
void Fellow()
{
    using var srv = new WorldServer(0, "", 10) { MessagesPerSecond = 5000 }; srv.Start(); var e = new Herd(60); var g = e.Game; g.Cfg.WildKith = 0; g.Join("127.0.0.1", srv.Port, ""); using var other = new WorldClient(); other.Connect("127.0.0.1", srv.Port, "", "Mira Vell", "Lich"); var at = e.H.PlayerPos + new Vector3(3, 0, 3);
    void P() { other.Poll(); other.SetPresence(148, "Lich", 0, KithFactory.Create(5, 20, 2), false); Thread.Sleep(1); } e.H.Others = [new("Mira Vell", "Lich", at, 0)]; for (int i = 0; i < 400 && g.Fellows.Count == 0; i++) { P(); e.Run(1 / 60f); } for (int i = 0; i < 90; i++) { P(); e.Run(1 / 60f); } if (g.Fellows.Count == 0) { Check("another Keeper's kith", false, "never came"); return; }
    var a = g.Fellows.Values.First().A; float worst = 0, was = 0, jerk = 0; int still = 0, n = 0; var last = a.Pos; for (int i = 0; i < 60 * 8; i++) { P(); if (i % 6 == 0) { at += new Vector3(.6f * MathF.Sin(i * .004f), 0, .6f * MathF.Cos(i * .004f)); at.Y = FakeHost.H(at.X, at.Z); e.H.Others = [new("Mira Vell", "Lich", at, i * .004f)]; } e.Run(1 / 60f); float v = Vector3.Distance(a.Pos, last) * 60; last = a.Pos; if (i > 120) { worst = MathF.Max(worst, v); jerk = MathF.Max(jerk, MathF.Abs(v - was)); if (v < .5f) still++; n++; } was = v; }
    Check("another Keeper's kith glides, though their place comes in steps", still == 0 && worst < 11 && jerk < 1.2f, $"at most {worst:0.0} yalms a second while they run at 6, {jerk:0.00} more or less from one frame to the next, {still} of {n} frames standing");
}

/// <summary>The fastest anything moved.</summary>
sealed class Gauge
{
    sealed class Was { public Matrix4x4[] M = []; public int Frame = -9; } readonly Dictionary<(KithMesh, float), Was> was = new(); int frame; public float Turn, Way; public int Same, Stalls; public long Seen; readonly Dictionary<string, (float V, string S)> bad = new(); static string Who(KithMesh m) { if (Puppets.All.FirstOrDefault(q => q.M == m).Name is { } n) return n; for (int i = 1; i <= GameData.AllSpecies.Count; i++) if (KithModels.Get(i).Parts.Length == m.Parts.Length && KithModels.Get(i).Height == m.Height) return GameData.GetSpecies(i).Name; return "?"; }
    string turn = "", way = "", same = "", stall = "";
    public void Forget() { was.Clear(); } public void Stall(string s) { if (Stalls++ == 0) stall = " first " + s; }
    public override string ToString() => $"turns {Turn:0.0} rad/s{(turn == "" ? "" : $" ({turn})")}, travels {Way:0.0} yalms/s{(way == "" ? "" : $" ({way})")}, {Same} frozen of {Seen} poses{same}, {Stalls} stalls{stall}{string.Concat(bad.Values.OrderByDescending(b => b.V).Take(12).Select(b => $"\n         too fast: {b.S}"))}";
    public void Take(WorldFrame f, float dt, string what)
    {
        frame++; var twice = f.Kith.GroupBy(k => (k.Mesh, k.Seed)).Where(q => q.Count() > 1).Select(q => q.Key).ToHashSet(); foreach (var k in f.Kith)
        {
            if (k.Mesh.Still || twice.Contains((k.Mesh, k.Seed))) continue; int n = k.Mesh.Parts.Length; if (!was.TryGetValue((k.Mesh, k.Seed), out var w)) was[(k.Mesh, k.Seed)] = w = new(); if (w.M.Length < n) w.M = new Matrix4x4[n]; var now = f.Parts.AsSpan(k.PartsAt, n);
            if (w.Frame == frame - 1 && Vector3.Distance(w.M[0].Translation, now[0].Translation) < 3 && /* faded away, and sprouting anew */ now[0].GetDeterminant() > .2f * w.M[0].GetDeterminant())
            {
                Seen++; bool same = true; for (int i = 0; i < n; i++) { ref var a = ref w.M[i]; ref var b = ref now[i]; if (a == b) continue; same = false; float d = 0; for (int r = 0; r < 3; r++) { Vector3 p = new(a[r, 0], a[r, 1], a[r, 2]), q = new(b[r, 0], b[r, 1], b[r, 2]); d += (Vector3.Normalize(p) - Vector3.Normalize(q)).LengthSquared(); } float v = 2 * MathF.Asin(MathF.Min(1, MathF.Sqrt(d / 8))) / dt, m = Vector3.Distance(Vector3.Transform(k.Mesh.Parts[i].Pivot, a), Vector3.Transform(k.Mesh.Parts[i].Pivot, b)) / dt / MathF.Max(1, k.Mesh.Height); if (v > 70 || m > 18) { string id = $"{k.Mesh.Parts[i].Anim} of {what} {Who(k.Mesh)}"; var key = Who(k.Mesh) + k.Mesh.Parts[i].Anim; if (!bad.TryGetValue(key, out var had) || v + m > had.V) bad[key] = (v + m, $"{id}: {v:0} rad/s, {m:0} yalms/s"); } if (m > 17 && Environment.GetEnvironmentVariable("LEGS") == "fast") Console.WriteLine($"{what} {Who(k.Mesh)} {k.Seed:0.00} part {i}/{n} {k.Mesh.Parts[i].Anim} way {m:0}: {w.M[0].Translation:0.00} > {now[0].Translation:0.00}, size {new Vector3(w.M[0].M21, w.M[0].M22, w.M[0].M23).Length():0.00} > {new Vector3(now[0].M21, now[0].M22, now[0].M23).Length():0.00}, pivot {Vector3.Transform(k.Mesh.Parts[i].Pivot, a):0.00} > {Vector3.Transform(k.Mesh.Parts[i].Pivot, b):0.00}"); if (v > 70 && Environment.GetEnvironmentVariable("LEGS") == "fast") { var rg = Rig.Of_(k.Mesh); string line = $"{what} {Who(k.Mesh)} {k.Seed:0.00} part {i} {k.Mesh.Parts[i].Anim} {v:0}:"; for (int q = 0; q < rg.Legs.Length && q < 4; q++) { foreach (var z in new[] { a, b }) { } Vector3 E(ReadOnlySpan<Matrix4x4> pm) { var H = Vector3.Transform(rg.Legs[q].H, pm[rg.Legs[q].Hip]); var A = Vector3.Transform(rg.Legs[q].A, pm[rg.Legs[q].Foot]); return (A - H) / (rg.Legs[q].La + rg.Legs[q].Lb) / new Vector3(pm[0].M11, pm[0].M12, pm[0].M13).Length(); } line += $" | {E(w.M):0.00} > {E(now):0.00}"; } if (k.Mesh.Parts[i].Anim == Anim.Link) foreach (var z in new[] { 0, 1 }) { var pm = z == 0 ? w.M.AsSpan() : now; line += "\n    "; for (int q = 1; q < n; q++) if (k.Mesh.Parts[q].Anim == Anim.Link) { var at = Vector3.Transform(k.Mesh.Parts[q].Pivot, pm[q]) - pm[0].Translation; line += $" {at:0.00}"; } } Console.WriteLine(line); }
                    if (v > Turn) { Turn = v; turn = $"{k.Mesh.Parts[i].Anim} of {what} {Who(k.Mesh)}"; } if (m > Way) { Way = m; way = $"{k.Mesh.Parts[i].Anim} of {what} {Who(k.Mesh)}"; } }
                if (same && Same++ == 0) same_(what, k);
            }
            now.CopyTo(w.M); w.Frame = frame;
        }
        void same_(string s, KithDraw k) => same = $" first {k.Centre:0} {s}";
    }
}
/// <summary>A busy meadow, drawn every frame.</summary>
sealed class Herd
{
    public readonly SoftLayer Layer = new(); public readonly FakeHost H; public readonly KithGame Game; public Gauge? G0; public double Took; public float Furthest; public bool All; readonly float dt; readonly List<Actor> all; double t; readonly Dictionary<Actor, (Vector3 P, bool On)> last = new(); public int Count => Game.Wild.Sum(w => w.Pal is null ? 1 : 2);
    public Herd(int fps)
    {
        dt = 1f / fps; FakeHost.Course = false; long day = 1790000000 / 86400; float best = -9; Vector3 at = default; for (int i = 0; i < 60; i++) for (int j = 0; j < 60; j++) { float sum = 0; for (int a = -3; a <= 3; a++) for (int b = -3; b <= 3; b++) sum += Spawner.Bustle(148, i + a, j + b, day); if (sum > best) { best = sum; at = new((i + .5f) * Spawner.Nest, 0, (j + .5f) * Spawner.Nest); } }
        H = new FakeHost { World = Layer, PlayerPos = at with { Y = FakeHost.H(at.X, at.Z) } }; Game = new KithGame(H, new Settings { AutoJoin = false, BoldKith = false, WildKith = 2 }, Directory.CreateTempSubdirectory().FullName, 5) { TimeSource = () => 1790000000 + (long)t }; Game.Life.Unlimited = true; Game.Stage.Time = 1800; Game.Enter(); Game.Save.Started = true; Game.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); Game.Save.Add(KithFactory.Create(2, 60, 3)); Game.RefreshCompanion();
        all = (List<Actor>)typeof(KithGame).GetField("all", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(Game)!;
    }
    public void Run(float sec, float speed = 0)
    {
        for (float s = 0; s < sec - .0001f; s += dt)
        {
            t += dt; if (speed > 0) { H.PlayerRot = H.CamYaw = .6f; H.PlayerPos += new Vector3(MathF.Sin(.6f), 0, MathF.Cos(.6f)) * speed * dt; H.PlayerPos = H.PlayerPos with { Y = FakeHost.H(H.PlayerPos.X, H.PlayerPos.Z) }; } else H.CamYaw += All ? 0 : dt * .05f; if (All) { H.CamAt = H.PlayerPos + new Vector3(0, 130, .1f) ; H.Size = new(1000, 1000); }
            Game.Update(dt); long a = Stopwatch.GetTimestamp(); Game.Stage.Draw(all); Took = Stopwatch.GetElapsedTime(a).TotalMilliseconds; if (G0 is not { } g) continue; g.Take(Layer.Last!, dt, $"somebody at {t:0.0}"); foreach (var k in Layer.Last!.Kith) Furthest = MathF.Max(Furthest, Vector3.Distance(k.Centre, Layer.Last.Eye));
            foreach (var w in Game.Wild) { bool on = w.Doing == Doing.Stroll && w.A.Speed > .3f; if (on && last.TryGetValue(w.A, out var was) && was.On && was.P == w.A.Pos) g.Stall($"{w.Key} {Vector3.Distance(w.A.Pos, H.PlayerPos):0} yalms off at {t:0.0}"); last[w.A] = (w.A.Pos, on); }
        }
    }
}
