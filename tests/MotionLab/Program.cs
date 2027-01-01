using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Render;
/// <summary>Films of the made-up land with a moving camera, and what in the grass changes that shouldn't. dotnet run -c Release -- census|... [film=] [fps=]</summary>
static partial class Program
{
    static int good, bad; static void Ok(bool ok, string what) { if (ok) good++; else bad++; Console.WriteLine($"{(ok ? "  ok  " : " FAIL ")} {what}"); }
    static string[] args = []; static string Of(string k, string d) => args.FirstOrDefault(x => x.StartsWith(k + "="))?[(k.Length + 1)..] ?? d;
    static IEnumerable<Film> Films => Film.All.Where(f => Of("film", "") is var n && (n == "" || n.Split(',').Contains(f.Name)));
    static int Main(string[] a)
    {
        args = a; var sw = Stopwatch.StartNew(); string what = a.Length > 0 && !a[0].Contains('=') ? a[0] : "all"; if (what is "all" or "census") CensusAll(); if (what is "all" or "ease") Eases(); if (what == "why") Why(); if (what == "film") Pictures(Of("out", "/tmp/mo")); if (what is "all" or "moment") Moments(); if (what is "all" or "proof") Proofs(); if (what is "all" or "swim") Swim(); if (what is "all" or "shimmer") Shimmers(); if (what is "all" or "between") Betweens(); Console.WriteLine($"{sw.Elapsed.TotalSeconds:F0} s"); return bad > 0 ? 1 : 0;
    }
    static void CensusAll() { foreach (int fps in Of("fps", "60").Split(',').Select(int.Parse)) foreach (var f in Films)
        {
            var r = Census.Run(f, fps, r => { r.Lanes = Of("lanes", "1") == "1"; }, feet: Of("feet", "0") == "1", detail: int.Parse(Of("detail", "1"))); Census.Table([r]); // A twentieth of a patch's grass within a quarter of a second is what wind does anyway; brightness may move by a 255th, which is the smallest step a screen can show.
            Ok(r.Worst[1] < .05 && r.Worst[2] < .05 && r.Worst[6] < .05, $"{f.Name}, {fps} fps: nothing comes or goes because of the budget, of squares that arrive, or by being left out ({r.Worst[1]:P0}, {r.Worst[2]:P0}, {r.Worst[6]:P0}; {r.Jumps[6]} plants missing that were in sight)"); Ok(r.Worst[4] < .10, $"{f.Name}: grass lifted or laid by the lanes round kith: {r.Worst[4]:P0} of the worst patch in a quarter of a second, limit 10%"); Ok(r.LightWorst < 1, $"{f.Name}: brightness drifts by {r.LightWorst:F1}/255 in the worst patch, limit 1");
        } }

    /// <summary>One cause after another switched off, in the film that shows it best.</summary>
    static void Why() { foreach (var f in Films) foreach (var (name, how) in new (string, Action<Rig>)[] { ("as it is", r => { }), ("all squares there at once", r => r.AtOnce = true), ("no lanes round kith", r => r.Lanes = false), ("light known at once", r => r.Learns = 9) }) { Console.WriteLine("-- " + name); Census.Table([Census.Run(f, 60, how)]); } }
    /// <summary>Turning once round in two seconds at forty places, choosing only: how often the whole meadow is made coarser because of where somebody looks, and by how much from one frame to the next. Also what the choosing costs.</summary>
    static void Eases()
    {
        const int w = 3440, h = 1440; foreach (var (detail, full) in new[] { (1, false), (1, true), (2, false), (2, true) })
        {
            var land = new Land(full ? MeadowKind.Lush : null) { Person = null }; if (full) land.Change = t => Array.Fill(t.Cover, (byte)255);
            var rig = new Rig(); int n = 0, low = 0, hard = 0; double step = 0, least = 1, took = 0; var times = new List<(double Ms, int Puts, int KB, int Plants)>(); var px = new Vector3[16]; var z = new float[16]; for (int place = 0; place < 8; place++)
            {
                float a = place * 2.39996f, r = 9 * MathF.Sqrt(place * 20); Vector2 at = new(MathF.Cos(a) * r, MathF.Sin(a) * r); float ease = 1, high = Land.Height(at.X, at.Y); for (int i = -1; i < 120; i++)
                {
                    float yaw = MathF.Max(i, 0) / 120f * MathF.Tau; var to = new Vector3(at.X, high + 1.4f, at.Y); var eye = to + new Vector3(MathF.Sin(yaw), .32f, MathF.Cos(yaw)) * 8; eye.Y = MathF.Max(eye.Y, Land.Height(eye.X, eye.Z) + .8f); var v = new View(eye, to, 4, 4, .78f); var wide = new View(eye, to, w, h); rig.AtOnce = i < 0; if (i < 0) rig.Ease = 1; else rig.Ease = null; Array.Fill(z, 1e9f);
                    rig.Step(land, v, px, z, h * .5f / MathF.Tan(.39f), 9 + place * 10 + i / 60f, 1 / 60f, null, null, wide, detail); if (i < 1) { ease = rig.Field.Ease; continue; } float e = rig.Field.Ease; n++; if (e < .999f) low++; if (MathF.Abs(e - ease) > .004f) hard++; step = Math.Max(step, Math.Abs(e - ease)); least = Math.Min(least, e); ease = e; times.Add((rig.Took, rig.Puts, rig.Bytes / 1024, rig.Field.Total));
                }
            }
            times.Sort((a, b) => b.Ms.CompareTo(a.Ms)); Ok(step < .002, $"detail {detail}{(full ? ", grass everywhere" : "")}: turning round at 8 places, coarser than it should be in {100 * low / n}% of frames, down to {least:F2}; in {hard} of {n} frames by a jump, at most {step:F3}. Choosing takes {times[times.Count / 2].Ms:F2} ms, {times[times.Count / 100].Ms:F2} in the worst hundredth, worst: {string.Join("; ", times.Take(6).Select(t => $"{t.Ms:F1} ms with {t.Puts} squares, {t.KB} KB, {t.Plants / 1000}k plants"))}");
        }
    }

    /// <summary>How far grass slides over its ground when it is drawn with a camera that is late, on the whole 3440x1440. By how much it was late: a whole frame, or part of one.</summary>
    static void Swim()
    {
        Console.WriteLine("Grass drawn with a camera that is late: pixels it stands beside its place (middle of all, worst twentieth)"); foreach (var (name, speed, orbit) in new[] { ("turning round oneself", 100f, .05f), ("turning round oneself", 300, .05f), ("swinging round the player", 100, 8), ("swinging round the player", 200, 8), ("swinging round the player", 300, 8), ("running, no turn", 0, 8) }) foreach (int fps in new[] { 60, 120 })
        {
            string said = ""; foreach (float part in new[] { 1f, .25f, .05f })
            {
                View At(float back) { float yaw = .35f - speed * MathF.PI / 180 * back; var who = new Vector2(.9f, 3.4f) - new Vector2(.3f, -1) * (speed == 0 ? 5.75f * back : 0); var to = new Vector3(who.X, Land.Height(.9f, 3.4f) + 1.4f, who.Y); var eye = to + new Vector3(MathF.Sin(yaw), .36f, MathF.Cos(yaw)) * orbit * .94f; if (orbit < 1) { to.Y += 1.5f; eye.Y = to.Y + .012f; } return new(eye, to, 3440, 1440); } var now = At(0); var old = At(part / fps); var all = new List<float>(); for (int y = 40; y < 1440; y += 40) for (int x = 40; x < 3440; x += 40) { var d = now.Ray(x / 3440f, y / 1440f); if (d.Y > -.02f) continue; float w = (Land.Height(.9f, 3.4f) - now.Eye.Y) / d.Y; if (w > 300) continue; var p = now.Eye + d * w; var q = old.Seen(p); if (q.Z > .1f) all.Add(Vector2.Distance(new(q.X, q.Y), new(x, y))); } all.Sort(); said += $"   {part * 100,3:F0}% late {all[all.Count / 2],6:F1} {all[all.Count * 19 / 20],6:F1}";
            }
            Console.WriteLine($"  {name,-26} {speed,3:F0} degrees/s {fps,3} fps {said}");
        }
    }
    static readonly string[] places = ["near", "middle", "far"]; static float Rad(float d) => d * MathF.PI / 180;
    static Func<float, Vector2, View> Slow(string place, float speed, float run) => (t, n) => { var (e, to) = Motion.Look(place, .35f + Rad(speed) * t, new Vector2(.9f, 3.4f) + new Vector2(.3f, -1) * run * t); return new(e, to, Motion.W, Motion.H, .78f, 4, n); };
    /// <summary>What flickers where somebody walks slowly and looks.</summary>
    static void Shimmers()
    {
        int n = int.Parse(Of("n", "10")); Console.WriteLine("Flicker under slow movement (255ths, the eye following), real pixels"); foreach (var (move, speed, run) in new[] { ("turning slowly", 6f, 0f), ("walking", 0, 2.3f) }) foreach (var place in places)
        {
            var land = new Land { Person = null }; var cam = Slow(place, speed, run); var plain = Motion.Shoot(land, cam, n, 1 / 60f); var still = Motion.Shoot(land, cam, n, 1 / 60f, wind: false); var wob = Motion.Shoot(land, cam, n, 1 / 60f, nudged: true); var inside = Motion.Shoot(land, cam, n, 1 / 60f, jitter: true); var calm = Motion.Settle(inside); int m = n / 2;
            float G(List<Frame> f, int from = 1) => Motion.Shimmer(f, i => f[i].Px, from: from); Console.WriteLine($"  {move,-15} {place,-7} the land behind {Motion.Shimmer(plain, i => plain[i].Scene, true),5:F1}   grass {G(plain),5:F1}   without wind {G(still),5:F1}   with the depth nudged, as it is {G(wob),5:F1}   drawn in the scene and settled like it {Motion.Shimmer(inside, i => calm[i], from: m),5:F1}");
        }
    }
    /// <summary>The picture a frame generator puts between two of ours.</summary>
    static void Betweens()
    {
        Console.WriteLine("One made-up frame between two (how far off in 255ths, and how much of the grass is more than 24 off)"); foreach (var (move, speed, run) in new[] { ("turning", 30f, 0f), ("turning", 120, 0), ("running", 0, 5.75f) }) foreach (var place in places) foreach (int fps in new[] { 60 })
        {
            var land = new Land { Person = null }; var cam = Slow(place, speed, run); var f = Motion.Shoot(land, cam, 3, .5f / fps); var (a, b, c) = (f[0], f[1], f[2]); string T((float, float) q) => $"{q.Item1,5:F1} {q.Item2 * 100,3:F0}%"; bool G(int k) => b.Grass(k); var g1 = Motion.Between(a, c, b, true, a.Px, c.Px); var g2 = Motion.Between(a, c, b, false, a.Px, c.Px); var g3 = Motion.Guess(a.Px, c.Px, out _); var bare = Motion.Between(a, c, b, true, a.Scene, c.Scene); var bareG = Motion.Guess(a.Scene, c.Scene, out _); var held = a.Px;
            Console.WriteLine($"  {move,-8}{speed,4:F0} {place,-7} vectors of the ground behind {T(Motion.Wrong(g1, b.Px, G))}   own vectors and depth {T(Motion.Wrong(g2, b.Px, G))}   guessed from the picture {T(Motion.Wrong(g3, b.Px, G))}   | the bare land: {T(Motion.Wrong(bare, b.Scene, G))}, guessed {T(Motion.Wrong(bareG, b.Scene, G))}   | no frame made {T(Motion.Wrong(held, b.Px, G))}"); if (Of("out", "") is { Length: > 0 } dir) { Save(dir, $"{move}{speed}-{place}-true", b.Px); Save(dir, $"{move}{speed}-{place}-ground", g1); Save(dir, $"{move}{speed}-{place}-own", g2); Save(dir, $"{move}{speed}-{place}-guess", g3); }
        }
    }
    static void Save(string dir, string name, Vector3[] px, int w = Motion.W) { Directory.CreateDirectory(dir); var r = new Raster(w, px.Length / w); px.CopyTo(r.Px, 0); r.Save(Path.Combine(dir, name + ".png")); }

    /// <summary>The game's frame as it was recorded, over and over, and one of them is a little different: in how many is nothing of ours drawn? A meadow that is away for a frame is a flash over the whole picture.</summary>
    static void Moments()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "tapes", "ffxiv-3440x1440-dlaa.txt"); const string P = "T57", D = "T58"; foreach (var (name, change) in new (string, Func<Tape, List<Tape.Pass>, int, List<Tape.Pass>>)[] {
            ("nothing different", (_, f, _) => f), ("one frame copies depth once more before the real copy", (_, f, i) => i == 20 ? Put(f, f.FindIndex(p => p.Depth == D) - 1, new(1, P, ""), new(0, "", D)) : f), ("one frame has no copy of the depth (no name plates)", (_, f, i) => i == 20 ? f.Where(p => !(p.N == 0 && p.Depth == D)).ToList() : f),
            ("one frame uses the interface's depth in its scene", (_, f, i) => i == 20 ? Put(f, 60, new(1, "T15", ""), new(0, "", D), new(1, "T15", Tape.Scene)) : f), ("one frame ends on another picture", (t, f, i) => i == 20 ? f.Select(p => p.Colour == P ? p with { Colour = t.Add("T57b", 3440, 1440) } : p).ToList() : f), ("the picture is another each time, of three", (t, f, i) => f.Select(p => p.Colour == P && i % 3 > 0 ? p with { Colour = t.Add("T57" + i % 3, 3440, 1440) } : p).ToList()) })
        {
            var t = new Tape(); var f = t.Read(file); for (int i = 0; i < 60; i++) t.Play(change(t, f, i)); var got = t.Drawn.Select(d => d.Frame).ToHashSet(); int lost = Enumerable.Range(4, 56).Count(i => !got.Contains(i)); Ok(lost <= (name.StartsWith("one") ? 1 : 0), $"{name}: the meadow is away for {lost} frames of 56");
        }
        static List<Tape.Pass> Put(List<Tape.Pass> f, int at, params Tape.Pass[] more) { var g = f.ToList(); g.InsertRange(at, more); return g; }
    }
    /// <summary>Which of the last three cameras the picture is of: somebody stands still for a while at first, then turns. And how exact a camera far from the middle of a zone is.</summary>
    static void Proofs()
    {
        var r = new Random(5); double worst = 0, worstNear = 0; for (int i = 0; i < 400; i++)
        {
            var eye = new Vector3(r.Next(-1000, 1000) + r.NextSingle(), r.Next(-20, 200) + r.NextSingle(), r.Next(-1000, 1000) + r.NextSingle()); float yaw = r.NextSingle() * 6.28f; var v = new View(eye, eye + new Vector3(MathF.Sin(yaw), -.3f, MathF.Cos(yaw)), 3440, 1440, nudge: new(.4f, -.3f)); var even = new View(eye, eye + new Vector3(MathF.Sin(yaw), -.3f, MathF.Cos(yaw)), 3440, 1440); if (!SceneCamera.From(v.VP, out var cam)) { worst = 99; continue; } var L = Lens.Of(cam.ViewProj, cam.Eye, true);
            for (int k = 0; k < 20; k++) { float d = MathF.Pow(2, 1 + k * .4f); var at = eye + even.Ray(r.NextSingle(), r.NextSingle()) * d; double T(int c) { float[] q = c == 0 ? [v.VP.M11, v.VP.M21, v.VP.M31, v.VP.M41] : c == 1 ? [v.VP.M12, v.VP.M22, v.VP.M32, v.VP.M42] : [v.VP.M14, v.VP.M24, v.VP.M34, v.VP.M44]; return (double)q[0] * at.X + (double)q[1] * at.Y + (double)q[2] * at.Z + q[3]; } double w = T(2), x = T(0) / w - cam.Jitter.X, y = T(1) / w - cam.Jitter.Y; var rel = new Vector3((float)((double)at.X - cam.Eye.X), (float)((double)at.Y - cam.Eye.Y), (float)((double)at.Z - cam.Eye.Z)); var s = Vector4.Transform(new Vector4(rel, 1), L.VP); double off = Math.Sqrt(Math.Pow((s.X / s.W - x) * 1720, 2) + Math.Pow((s.Y / s.W - y) * 720, 2)); worst = Math.Max(worst, off); if (d < 10) worstNear = Math.Max(worstNear, off); }
        }
        Ok(worst < .5, $"the camera taken out of FFXIV's matrix, up to 1000 yalms from the middle of a zone: what we draw is at most {worst:F2} pixels beside its place ({worstNear:F2} within ten yalms), limit .5");
        foreach (float still in new[] { 0f, 10, 20, 30, 60 }) foreach (int fps in new[] { 60, 120 })
        {
            var c = new CameraChoice(); int taken = 0; SceneCamera Cam(int i) { float t = MathF.Max(0, i / (float)fps - still), yaw = t * 1.2f; var to = new Vector3(400, 21.4f, -300); var v = new View(to + new Vector3(MathF.Sin(yaw), .4f, MathF.Cos(yaw)) * 8, to, 3440, 1440); SceneCamera.From(v.VP, out var q); return q; }
            for (int i = 2; i < fps * 90 && taken < 400 && !c.Settled; i += 4) { taken++; c.Judge(Cam(i - 1), [Cam(i), Cam(i - 1), Cam(i - 2)]); } Ok(c.Best == 1, $"the picture is of the last camera, and somebody stands still for {still:F0} s first ({fps} fps): we take {CameraChoice.Names[c.Best]} after {taken} looks");
        }
    }

    /// <summary>Pictures for looking at: a turn with the grass a frame late, and frames a generator made up between ours.</summary>
    static void Pictures(string dir)
    {
        var land = new Land(); var f = Film.All.First(q => q.Name == "flick"); View Cam(float t, Vector2 n) => f.Cam(t + .12f, Motion.W, Motion.H); int n = 14; if (Of("only", "") is "" or "late") { var good = Motion.Shoot(land, Cam, n, 1 / 60f); var late = Motion.Shoot(land, Cam, n, 1 / 60f, apart: t => Cam(t - 1 / 60f, default)); for (int i = 0; i < n; i++) { Save(dir, $"late-{i:00}-a", late[i].Px); Save(dir, $"late-{i:00}-b", good[i].Px); } }
        if (Of("only", "") is "" or "between") foreach (var place in new[] { "near", "middle" }) { land = new Land { Person = null }; var g = Motion.Shoot(land, Slow(place, 90, 0), 13, 1 / 120f); for (int i = 0; i + 2 < g.Count; i += 2) { var (a, b, c) = (g[i], g[i + 1], g[i + 2]); Save(dir, $"btw-{place}-{i:00}-a", a.Px); Save(dir, $"btw-{place}-{i:00}-b", a.Px); Save(dir, $"btw-{place}-{i + 1:00}-a", Motion.Between(a, c, b, true, a.Px, c.Px)); Save(dir, $"btw-{place}-{i + 1:00}-b", Motion.Between(a, c, b, false, a.Px, c.Px)); } }
    }
}
