// Plays pretend frames of FFXIV to FrameWatch, hands frames between two threads, and checks the camera, size and light maths.
using System.Numerics; using Kithlight.Render;

int bad = 0, good = 0; void Check(bool ok, string what) { if (ok) good++; else { bad++; Console.WriteLine("FAILED: " + what); } }

// --- The moment ---
{
    var g = new Game(); g.Play(8, g.Normal); Check(g.Moments.Count == 6, $"normal: draws from the third frame on ({g.Moments.Count} of 8)"); Check(g.Moments.All(m => m == ("P", "plate copy")), "normal: on the picture, just before the depth copy"); Check(g.Watch.Certain && g.Watch.Where.Copy, "normal: certain, by the copy");
}
{
    var g = new Game(); g.Play(8, g.Upscaled); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "upscaler: found after upscaling, on the large picture");
    g = new Game { SceneW = 2560, SceneH = 1440 }; g.Play(8, g.Upscaled); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "DLAA: found although the scene is as large as the screen");
}
{
    var g = new Game(); g.Play(8, g.HistoryCopy); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "an earlier depth copy (for history) isn't taken for the moment");
    g = new Game(); g.Play(8, g.LateTransparent); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "a depth copy in the middle of the scene isn't either");
}
{
    var g = new Game(); g.Play(8, g.NoPlates); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "no name plates: before the interface begins on its own depth");
    g = new Game(); g.Play(6, g.Normal); g.Moments.Clear(); g.Play(6, g.NoPlates); Check(g.Moments.Count == 4 && g.Moments.All(m => m.Before == "interface"), "name plates switched off: found again after two frames"); g.Moments.Clear(); g.Play(6, g.Normal); Check(g.Moments.Count >= 4 && g.Moments.TakeLast(4).All(m => m.Before == "plate copy"), "and on again");
}
{
    var g = new Game(); g.Play(8, g.ReShade); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "ReShade-like passes after the interface change nothing"); g = new Game(); g.Play(8, g.EarlyEffects); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "effects put in just before the copy: still the game's own picture");
}
{
    var g = new Game(); g.Play(5, g.Normal); g.Moments.Clear(); g.Scene(); g.Post(); g.Resize(3440, 1440); g.Interface(); g.Shown(); Check(g.Moments.Count == 0, "resize in the middle of a frame: that frame is left alone"); g.Play(8, g.Normal); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), $"after a resize: found again on the new picture ({g.Moments.Count})");
}
{
    var g = new Game(); g.Play(50, g.NothingKnown); Check(g.Moments.Count == 0 && !g.Watch.Certain && g.Watch.Unknown > 40, "nothing recognised: never draws, and says so"); Check(g.ScenesSeen > 40, "nothing recognised: but the scene was seen, so the fallback may draw"); g.Play(50, g.TitleOnly); Check(g.Moments.Count == 0, "no scene at all: never draws");
}
{
    var g = new Game(); g.Play(8, g.TwoScenes); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy 2")), "two scenes in one frame: once, in the last one"); g = new Game(); g.Play(8, g.Portraits); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "plate copy")), "menus drawing characters of their own: only the world counts"); g.Play(4, g.Normal); Check(g.Moments.Count == 10, "closing that menu loses no frame");
}
{
    // Two pictures taken in turn, as some effects chains do.
    var g = new Game(); g.Play(8, g.PingPong); Check(g.Moments.Count == 6 && Enumerable.Range(0, 6).All(i => g.Moments[i].On == g.Asked[i + 2]), "pictures that swap places each frame: always the one the interface goes onto");
    // The backbuffer is never seen (a wrapper has its own), so only Present ends a frame.
    g = new Game { HideBack = true }; g.Play(8, g.Normal); Check(g.Moments.Count == 6, $"no backbuffer seen: Present ends the frame ({g.Moments.Count})");
    // Present is told in the middle of the next scene, because drawing runs behind on another thread.
    g = new Game { HideBack = true }; for (int i = 0; i < 8; i++) { g.Scene(); g.Watch.Presented(); g.Post(); g.Copy(); g.Interface(); } Check(g.Moments.Count >= 5 && g.Moments.All(m => m == ("P", "plate copy")), $"drawing a frame behind ({g.Moments.Count})");
    var r = new Random(5); g = new Game(); for (int i = 0; i < 200000; i++) g.Bind(r.Next(4), g.Any(r), g.Any(r), "noise"); g.Moments.Clear(); g.Shown(); g.Play(8, g.Normal); Check(g.Moments.Count(m => m == ("P", "plate copy")) >= 5, "200,000 random calls do no harm, and it finds its way back");
}
{
    var g = new Game(); g.Play(10, g.Normal); long before = GC.GetAllocatedBytesForCurrentThread(); var w = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 20000; i++) g.Quiet(); double each = w.Elapsed.TotalNanoseconds / (20000.0 * g.QuietCalls); long got = GC.GetAllocatedBytesForCurrentThread() - before; Check(got < 4096, $"watching allocates nothing ({got} bytes)"); Console.WriteLine($"FrameWatch: {each:0} ns a call");
}

{
    // The world stops being drawn after a frame whose moment never came, and the loading screen has the very passes we look for.
    foreach (bool hide in new[] { false, true })
    {
        var g = new Game { HideBack = hide }; g.Play(6, g.Normal); g.Moments.Clear(); g.NothingKnown(); g.Shown(); if (hide) { g.Shown(); g.Shown(); } g.Play(30, g.Loading); Check(g.Moments.Count == 0, $"a loading screen gets no kith, backbuffer hidden {hide} ({g.Moments.Count})"); Check(!g.Watch.SceneSeen, "and isn't taken for the world"); g.Play(8, g.Normal); Check(g.Moments.Count >= 5 && g.Moments.All(m => m == ("P", "plate copy")), "after it the moment is found again");
    }
    var o = new Game { HideBack = true }; o.Play(6, o.Normal); o.Moments.Clear(); for (int i = 0; i < 10; i++) { o.Scene(); o.Watch.Presented(); o.Post(); o.Watch.Presented(); o.Copy(); o.Interface(); } Check(o.Moments.Count >= 8 && o.Moments.All(m => m == ("P", "plate copy")), $"two pictures shown for each one drawn, as frame generation does ({o.Moments.Count})");
    // A character in a window, drawn with the world's own depth after the interface began.
    var d = new Game(); d.Play(4, d.Normal); d.Moments.Clear(); for (int i = 0; i < 12; i++) { int had = d.Moments.Count; d.DollOnSceneDepth(); d.Shown(); Check(d.Moments.Count - had <= 1, "never twice in a frame"); }
}

// --- What is bound at the moment ---
{
    void Bound(string what, Action<Game> play, string view, bool bound) { var g = new Game(); g.Play(8, () => play(g)); Check(g.Bounds.Count == 6 && g.Bounds.All(b => b == (view, bound)), $"{what}: {string.Join(" ", g.Bounds)}"); }
    Bound("normal: the picture is still bound", g => g.Normal(), "P", true); Bound("no name plates: still bound", g => g.NoPlates(), "P", true); Bound("somebody's pass in between: it has to be bound again", g => g.EarlyEffects(), "P", false);
    Bound("nothing bound in between: again", g => { g.Scene(); g.Post(); g.Bind(0, 0, 0, "nothing"); g.Copy(); g.Interface(); }, "P", false); Bound("a small picture in between: again", g => { g.Scene(); g.Post(); g.Bind(1, g.Named("small", 256, 256), 0, "small"); g.Copy(); g.Interface(); }, "P", false);
    Bound("two views of one picture: the newer one, and it is bound", g => { g.Scene(); g.Post(); g.Bind(1, g.Second("P"), 0, "through another view"); g.Copy(); g.Interface(); }, "P'", true);
    var s = new Game(); Check(!s.Watch.SeesScreen && !s.Watch.Finished, "the screen isn't seen at first"); s.Scene(); s.Post(); s.Copy(); Check(!s.Watch.Finished, "before the interface the frame isn't on the screen"); s.Interface(); Check(s.Watch.Finished && s.Watch.SeesScreen, "after it, it is"); s.Shown(); s.Scene(); Check(!s.Watch.Finished && s.Watch.SeesScreen, "the next frame starts over, but the screen is known"); s.Watch.Forget(); Check(!s.Watch.SeesScreen && s.Watch.View == 0 && !s.Watch.Bound, "after a resize nothing is kept");
    s = new Game { HideBack = true }; s.Play(5, s.Normal); Check(!s.Watch.SeesScreen, "a hidden backbuffer isn't seen");
}

// --- Leaving a way nobody sees ---
{
    long now = 1000; bool Tell(StepDown d, Seen what, long time, out long took) { long from = now; for (; now - from < time;) { now += 16; if (d.Tell(what, now)) { took = now - from; return true; } } took = time; return false; } bool Says(StepDown d, Seen what, long time) => Tell(d, what, time, out _);
    var d = new StepDown(); d.Start(); Check(Tell(d, Seen.Lost, 10000, out long t) && t is > 500 and < 1000, $"kith that never reach the screen: left after {t} ms"); d.Start(); Check(!Says(d, Seen.Unsure, 60000), "nobody in sight for a minute says nothing"); Check(Tell(d, Seen.Nothing, 10000, out t) && t < 1000, $"nothing drawn: left after {t} ms");
    d.Start(); Check(!Says(d, Seen.Arrives, 60000) && d.Proven, "kith that arrive stay"); Check(!Says(d, Seen.Lost, 1000) && !Says(d, Seen.Arrives, 50) && !Says(d, Seen.Lost, 1200), "short bad news changes nothing once it worked"); Check(Tell(d, Seen.Lost, 10000, out t) && t < 5000, "but news that stays bad does: another tool was switched on"); d.Start(); Check(!d.Proven && d.Last == Seen.Unsure && d.Looks == 0, "a new way starts over");
    Says(d, Seen.Arrives, 100); Check(!Says(d, Seen.Blind, 60000), "a way that worked isn't left because it can't be checked any more"); d.Start(); Check(Tell(d, Seen.Blind, 10000, out t) && t is > 3000 and < 6000, $"one that never could be checked is: {t} ms"); d.Start(); d.Tell(Seen.Lost, now); now += 3600000; Check(!d.Tell(Seen.Lost, now), "an hour without drawing isn't an hour of bad news");
    d.Start(); bool left = false; for (int i = 0; i < 600 && !left; i++) left = d.Tell(i % 10 == 0 ? Seen.Lost : Seen.Unsure, now += 16); Check(!left, "one odd look in ten changes nothing");
    string disk = ""; FirstSteps Start(string v = "1.0") => new(v, disk, m => disk = m); var s = Start(); s.Begin(1, 0); s.Leave(1, (int)Seen.Lost); Check(!s.Trying && s.Banned == 1, "left while on trial: no crash mark stays"); s = Start(); Check(s.Banned == 1 && s.Why == (int)Seen.Lost, "remembered at the next start, with the reason"); s.Begin(2, 0); s = Start(); Check(s.Banned == 2 && s.Why == 0, "a crash after that has its own reason");
    s.Forgive(); s = Start(); s.Leave(1, (int)Seen.Lost); s.Begin(2, 0); s.Leave(2, (int)Seen.Nothing); s.Leave(1, (int)Seen.Lost); s = Start(); Check(s.Banned == 2 && s.Why == (int)Seen.Nothing, "both ways left: simple, for the last reason"); Check(Start("1.1").Banned == 0, "a new version tries again"); s.Forgive(); s = Start(); Check(s.Banned == 0 && s.Why == 0 && disk == "", "unticking and ticking too"); disk = "1.0|1|0"; s = Start(); Check(s.Banned == 1 && s.Why == 0, "a mark of 0.5.0 is still read");
    foreach (int way in new[] { 1, 2 }) foreach (var why in Enum.GetValues<Seen>()) { string line = StepDown.Line(way, (int)why); Check(line.StartsWith(way == 1 ? "On top, because " : "Simple drawing, because ") && line.Length < 130, $"{line.Length}: {line}"); }
}

// --- After a crash ---
{
    string disk = ""; int writes = 0; FirstSteps Start(string v = "1.0") => new(v, disk, m => { disk = m; writes++; });
    var s = Start(); Check(s.Banned == 0 && writes == 0, "a first start allows everything and writes nothing"); s.Begin(1, 0); Check(disk != "", "the mark is written before the first drawing"); int w = writes; for (int i = 0; i < 100; i++) { s.Begin(1, i); s.Drew(1, i); } Check(writes == w, "and only once");
    s = Start(); Check(s.Banned == 1, "crashed inside the frame: on top now"); s.Begin(1, 0); Check(!s.Trying, "the banned way isn't tried"); s.Begin(2, 0); for (int i = 0; i <= FirstSteps.Enough; i++) s.Drew(2, FirstSteps.Long); Check(!s.Trying, "on top works"); s = Start(); Check(s.Banned == 1, "still on top at the next start, not back into the crash");
    s.Begin(2, 0); s = Start(); Check(s.Banned == 2, "crashed on top as well: simple"); s = Start(); Check(s.Banned == 2, "and it stays so"); s.Forgive(); Check(s.Banned == 0 && Start().Banned == 0, "until the player asks again");
    s = Start(); s.Begin(1, 0); s.Rest(); Check(Start().Banned == 0, "leaving in peace wipes the mark"); s.Begin(1, 0); for (int i = 0; i < 1000; i++) s.Drew(1, 500); Check(s.Trying, "many frames in a moment prove nothing"); for (int i = 0; i < 1000; i++) s.Drew(1, FirstSteps.Long); Check(!s.Trying && disk == "", "ten good seconds do"); w = writes; s.Begin(1, 0); Check(writes == w, "and then no more writing in this session");
    s = Start(); s.Begin(1, 0); for (int i = 0; i < 1000; i++) s.Drew(2, FirstSteps.Long); Check(s.Trying && !s.Proven(1), "drawing on top proves nothing about drawing inside the frame"); s.Rest();
    s = Start(); s.Begin(1, 0); Check(Start("1.1").Banned == 0, "a new version tries again"); foreach (var junk in new[] { null, "", "x", "1.0|", "1.0|a|b", "1.0|9|9", "||", "1.0|-5|0" }) { disk = junk!; Check(Start().Banned is >= 0 and <= 2, $"a spoiled mark: {junk}"); }
}

// --- The hand-over ---
{
    var s = new FrameSwap(); Check(s.Take(0) is null, "nothing to draw at first"); var f = s.Begin(); f.PartCount = 7; Check(s.Submit(f, 100) && !s.Submit(f, 100), "a frame is handed over once"); Check(s.Take(110) == f && s.Take(120) == f && s.Take(130) is null, "shown twice at most"); s.Submit(s.Begin(), 200); Check(s.Take(1300) is null, "an old frame isn't shown"); Check(s.Begin().Empty && s.Begin().PartCount == 0, "Begin gives an empty frame");
}
{
    var s = new FrameSwap(); const int N = 400000; bool done = false; int torn = 0, back = 0, taken = 0; Exception? broke = null;
    var reader = new Thread(() => { try { int newest = 0; while (!Volatile.Read(ref done)) if (s.Take(0) is { } f) { taken++; int id = (int)f.Time; if (id < newest) back++; newest = id; int n = 1 + id % 40; if (f.PartCount != n || f.Motes.Count != n) torn++; else for (int i = 0; i < n; i++) if (f.Parts[i].M11 != id || f.Motes[i].Size != id) { torn++; break; } if (f.Time != id || f.Eye.X != id) torn++; } } catch (Exception e) { broke = e; } });
    void Fill(int id) { var f = s.Begin(); f.Time = id; f.Eye = new(id); int n = 1 + id % 40; var p = f.Rent(n, out _); for (int i = 0; i < n; i++) { p[i].M11 = id; f.Motes.Add(new() { Size = id }); } s.Submit(f, 0); }
    for (int i = 1; i <= 200; i++) Fill(i); long mem = GC.GetAllocatedBytesForCurrentThread(); reader.Start(); for (int i = 201; i <= N; i++) { Fill(i); if (i % 64 == 0) Thread.Yield(); } mem = GC.GetAllocatedBytesForCurrentThread() - mem; Volatile.Write(ref done, true); reader.Join(); Check(broke is null, "reader broke: " + broke); Check(torn == 0, $"torn frames: {torn}"); Check(back == 0, $"went back in time: {back}"); Check(taken > 1000, $"frames taken: {taken}"); Check(mem < 16384, $"filling allocates nothing ({mem} bytes)"); Console.WriteLine($"Hand-over: {N} filled, {taken} drawn, none torn");
}

// --- The camera ---
static Matrix4x4 Cam(Vector3 eye, float yaw, float pitch, Vector2 nudge, DepthLaw law, out Matrix4x4 clean)
{
    var ahead = new Vector3(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch)); float f = 1 / MathF.Tan(.39f); var proj = new Matrix4x4 { M11 = f / (21f / 9), M22 = f, M34 = -1, M33 = -law.B, M43 = law.A }; var view = Matrix4x4.CreateLookAt(eye, eye + ahead, Vector3.UnitY); clean = view * proj; proj.M31 = -nudge.X; proj.M32 = -nudge.Y; return view * proj;
}
{
    var law = DepthLaw.OfPlanes(.1f, 0, false, false); var nudge = new Vector2(.0004f, -.0007f); var eye = new Vector3(412.5f, 38.2f, -655.1f); var m = Cam(eye, 1.1f, -.3f, nudge, law, out var clean); Check(SceneCamera.From(m, out var c), "a camera is read"); Check(Vector3.Distance(c.Eye, eye) < .02f, $"the eye is right ({c.Eye})"); Check(Vector2.Distance(c.Jitter, nudge) < 2e-5f, $"the nudge is found ({c.Jitter})"); SceneCamera.From(clean, out var k); Check(SceneCamera.Apart(c, k) < 1e-4f, "and taken out"); Check(k.Jitter.Length() < 1e-5f, "a clean camera has none");
    var l = DepthLaw.Of(m); Check(MathF.Abs(l.Near - .1f) < .003f && l.Reversed && l.Sane, $"depth from the matrix: {l}, near {l.Near}"); foreach (var (std, fin) in new[] { (false, false), (false, true), (true, false), (true, true) }) { var q = DepthLaw.OfPlanes(.1f, 10000, std, fin); var put = q.PutInto(clean); var w = Vector4.Transform(new Vector4(eye + c.Ahead * .1f, 1), put); var far = Vector4.Transform(new Vector4(eye + c.Ahead * 9999, 1), put); Check(MathF.Abs(w.Z / w.W - (std ? 0 : 1)) < .01f && MathF.Abs(far.Z / far.W - (std ? 1 : 0)) < .01f && q.Reversed == !std && q.Sane, $"depth by planes, standard {std}, finite {fin}"); }
    Check(!SceneCamera.From(default, out _) && !SceneCamera.From(Matrix4x4.Identity, out _) && !SceneCamera.From(Matrix4x4.CreateOrthographic(10, 10, .1f, 100), out _), "what isn't a camera is refused"); var odd = Cam(eye, 1, 0, new(.2f, 0), law, out _); Check(SceneCamera.From(odd, out var o) && o.Jitter.X == 0, "a camera made off-centre on purpose is left so");
    // Turning quickly: which of three frames was it?
    for (int real = 0; real < 3; real++) for (int way = 0; way < 3; way++)
    {
        var choice = new CameraChoice(); var data = new float[256]; var r = new Random(real * 3 + way); for (int step = 0; step < 14; step++)
        {
            var three = new SceneCamera[3]; for (int i = 0; i < 3; i++) SceneCamera.From(Cam(eye + new Vector3(.03f * (step - i), 0, 0), .02f * (step - i), -.2f, default, law, out _), out three[i]); for (int i = 0; i < data.Length; i++) data[i] = r.NextSingle() * 2 - 1;
            var truth = Cam(eye + new Vector3(.03f * (step - real), 0, 0), .02f * (step - real), -.2f, new(.0003f * MathF.Sin(step), .0002f), law, out _); if (way == 1) truth = Matrix4x4.Transpose(truth); if (way == 2) { truth = Matrix4x4.CreateTranslation(three[real].Eye) * truth; } float[] raw = [truth.M11, truth.M12, truth.M13, truth.M14, truth.M21, truth.M22, truth.M23, truth.M24, truth.M31, truth.M32, truth.M33, truth.M34, truth.M41, truth.M42, truth.M43, truth.M44]; raw.CopyTo(data, 64); Check(choice.Search(data, three, out _, out var found) && found.Sane, $"found in the constants (real {real}, stored way {way}, step {step})");
        }
        Check(choice.Settled && choice.Use == real, $"the right camera is chosen (real {real}, stored way {way}, chose {choice.Use}, {choice.Votes} votes)");
    }
    { var still = new CameraChoice(); SceneCamera.From(clean, out var s); var three = new[] { s, s, s }; for (int i = 0; i < 20; i++) still.Judge(s, three); Check(still.Votes == 0 && still.Use == 0, "a camera at rest says nothing"); SceneCamera.From(Cam(eye, 2, 0, default, law, out _), out var other); Check(!still.Judge(other, three), "somebody else's camera is no vote"); }
}

// --- The part of the depth in use ---
{
    void Size(string what, (Vector2 Size, string From) got, float w, float h) => Check(got.Size == new Vector2(w, h), $"{what}: {got}");
    Size("native", SceneSize.Pick(2560, 1440, new(2560, 1440), new(2560, 1440), 1440, 2560, 1440), 2560, 1440); Size("the director's screen", SceneSize.Pick(3440, 1440, new(3406, 1426), new(3406, 1426), 1426, 3440, 1440), 3406, 1426); Size("upscaler: the used size", SceneSize.Pick(2560, 1440, new(1280, 720), default, 0, 2560, 1440), 1280, 720); Size("nonsense there: the resolution", SceneSize.Pick(2560, 1440, new(9999, 3), new(1707, 960), 0, 2560, 1440), 1707, 960); Size("nonsense everywhere: the height", SceneSize.Pick(3440, 1440, new(9999, 3), new(0, 0), 720, 3440, 1440), 1720, 720); Size("nothing at all: the whole", SceneSize.Pick(3440, 1440, default, default, 0, 3440, 1440), 3440, 1440); Size("ultrawide odd scale", SceneSize.Pick(3440, 1440, new(1995, 835), default, 0, 3440, 1440), 1995, 835); Size("larger than the texture is refused", SceneSize.Pick(1280, 720, new(2560, 1440), new(1280, 720), 0, 2560, 1440), 1280, 720);
}

// --- Light ---
{
    var was = Daylight.At(0); float jump = 0; for (int i = 0; i <= 2400; i++) { var l = Daylight.At(i / 100f); Check(MathF.Abs(l.SunDir.Length() - 1) < .001f && l.SunDir.Y > .3f && l.SunColour.X >= 0 && l.Ambient.X > .2f && l.FogEnd > l.FogStart, $"light at {i / 100f}"); jump = MathF.Max(jump, MathF.Max(Vector3.Distance(l.SunColour, was.SunColour), MathF.Max(Vector3.Distance(l.SunDir, was.SunDir), Vector3.Distance(l.FogColour, was.FogColour)))); was = l; }
    Check(jump < .02f, $"light never jumps in a day ({jump})"); var noon = Daylight.At(12); var night = Daylight.At(0); var dusk = Daylight.At(18); Check(noon.SunColour.X > night.SunColour.X && night.SunColour.Z > night.SunColour.X && dusk.SunColour.X > dusk.SunColour.Z, "noon is bright, night is blue, dusk is warm"); var rain = Daylight.At(12, Sky.Named("Rain"), null); Check(rain.SunColour.X < noon.SunColour.X * .6f && rain.FogEnd < noon.FogEnd, "rain dims the sun and thickens the air"); Check(Sky.Named("Clear Skies") == Sky.Clear && Sky.Named("Thunderstorms").Sun < .5f && Sky.Named("Fog").Haze > .8f, "weather names"); Check(float.IsFinite(Daylight.At(float.NaN).SunDir.X), "a broken clock is noon");
}

Console.WriteLine(bad == 0 ? $"FrameTest: all {good} checks passed" : $"FrameTest: {bad} of {good + bad} checks FAILED"); return bad == 0 ? 0 : 1;

/// <summary>A pretend FFXIV. Views are textures plus a little, so several views can look at one texture.</summary>
sealed class Game : ILooker
{
    public readonly FrameWatch Watch; public readonly List<(string On, string Before)> Moments = new(); public readonly List<(string View, bool Bound)> Bounds = new(); public readonly List<string> Asked = new(); readonly Dictionary<nint, Look> looks = new(); readonly Dictionary<string, nint> named = new(); int next = 0x1000, frame, w = 2560, h = 1440; public int SceneW = 1280, SceneH = 720, ScenesSeen, QuietCalls; public bool HideBack;
    public Game() => Watch = new(this); public Look At(nint view) => looks.TryGetValue(view, out var l) ? l : default;
    nint T(string name, int tw, int th) { if (named.TryGetValue(name, out var v)) return v; v = next += 16; named[name] = v; looks[v] = new(v + 1000000, tw, th); return v; }
    string NameOf(nint texture) => named.First(n => looks[n.Value].Texture == texture).Key; public nint Any(Random r) => named.Count == 0 || r.Next(4) == 0 ? 0 : named.ElementAt(r.Next(named.Count)).Value;
    public void Bind(int n, nint c, nint d, string what) { Watch.SceneDepth = looks[T("depth", SceneW, SceneH)].Texture; Watch.BackBuffer = HideBack ? 1 : looks[T("back", w, h)].Texture; Watch.ScreenW = w; Watch.ScreenH = h; if (Watch.Bind(n, c, d) && !Silent) { Moments.Add((NameOf(Watch.Picture), what)); Bounds.Add((named.FirstOrDefault(x => x.Value == Watch.View).Key ?? "?", Watch.Bound)); } }
    /// <summary>Another view of the same texture.</summary>
    public nint Second(string name) { string n = name + "'"; if (named.TryGetValue(n, out var v)) return v; v = next += 16; named[n] = v; looks[v] = looks[named[name]]; return v; } public nint Named(string name, int tw, int th) => T(name, tw, th);
    public void Play(int frames, Action one) { for (int i = 0; i < frames; i++) { one(); if (Watch.SceneSeen) ScenesSeen++; Shown(); } }
    public void Shown() { Watch.Presented(); frame++; }
    public void Resize(int nw, int nh) { Watch.Forget(); named.Clear(); w = nw; h = nh; }
    nint Depth => T("depth", SceneW, SceneH); nint Colour(string n) => T(n, SceneW, SceneH); nint Big(string n) => T(n, w, h);
    public void Scene() { Bind(0, 0, T("shadow", 2048, 2048), "shadow"); Bind(0, 0, Depth, "early depth"); Bind(5, Colour("g0"), Depth, "g-buffer"); Bind(1, Colour("light"), 0, "light"); Bind(1, Colour("light"), Depth, "transparent"); }
    public void Post(string onto = "P") { Bind(1, T("half", SceneW / 2, SceneH / 2), 0, "bloom"); Bind(1, Colour("tone"), 0, "tone"); Bind(1, Big(onto), 0, "final"); }
    public void Copy(string what = "plate copy") => Bind(0, 0, Big("plate depth"), what);
    public void Interface(string onto = "P") { Bind(1, Big(onto), Big("plate depth"), "interface"); Bind(1, T("icon", 256, 256), 0, "small ui"); Bind(1, Big(onto), 0, "windows"); Bind(1, Big("back"), 0, "to the screen"); }
    public void Normal() { Scene(); Post(); Copy(); Interface(); }
    public void Upscaled() { Scene(); Bind(1, T("half", SceneW / 2, SceneH / 2), 0, "bloom"); Bind(1, Big("upscaled"), 0, "upscale"); Bind(1, Big("sharp"), 0, "sharpen"); Bind(1, Big("P"), 0, "final"); Copy(); Interface(); }
    public void HistoryCopy() { Scene(); Bind(1, Big("motion"), 0, "motion"); Bind(0, 0, Big("history"), "history copy"); Bind(1, Big("smooth"), 0, "smooth"); Post(); Copy(); Interface(); }
    public void LateTransparent() { Bind(5, Colour("g0"), Depth, "g"); Bind(1, Big("reflect"), 0, "reflect"); Bind(0, 0, Big("water depth"), "water copy"); Bind(3, Colour("s0"), Depth, "transparent g"); Post(); Copy(); Interface(); }
    public void NoPlates() { Scene(); Post(); Interface(); }
    public void ReShade() { Normal(); Bind(1, Big("fx1"), 0, "fx"); Bind(1, Big("fx2"), Big("fx depth"), "fx"); Bind(0, 0, Big("fx depth"), "fx depth only"); Bind(1, Big("back"), 0, "fx out"); }
    public void EarlyEffects() { Scene(); Post(); Bind(1, Big("neural"), 0, "somebody's pass"); Copy(); Interface(); }
    public void NothingKnown() { Scene(); Bind(1, T("odd", 1000, 1000), 0, "odd"); Bind(1, Big("back"), 0, "to the screen"); }
    public void Loading() { Bind(1, Big("P"), 0, "loading picture"); Copy("loading copy"); Interface(); }
    public void DollOnSceneDepth() { Normal(); Bind(5, T("doll g", 512, 512), Depth, "doll"); Bind(1, T("doll out", 512, 512), 0, "doll"); Bind(1, Big("P"), Big("plate depth"), "interface again"); Bind(1, Big("back"), 0, "to the screen"); }
    public void TitleOnly() { Bind(1, Big("P"), Big("plate depth"), "interface"); Bind(1, Big("back"), 0, "to the screen"); }
    public void TwoScenes() { Scene(); Post(); Copy("plate copy 1"); Bind(1, Big("P"), Big("plate depth"), "first interface"); Scene(); Post(); Copy("plate copy 2"); Interface(); }
    public void Portraits() { var d = T("doll depth", 512, 512); Bind(5, T("doll g", 512, 512), d, "doll"); Scene(); Bind(3, T("doll s", 512, 512), d, "doll"); Bind(1, T("doll out", 512, 512), 0, "doll"); Post(); Copy(); Interface(); }
    public void PingPong() { string a = frame % 2 == 0 ? "A" : "B", b = frame % 2 == 0 ? "B" : "A"; Asked.Add(a); Scene(); Bind(1, Big(b), 0, "effects"); Bind(1, Big(a), 0, "effects"); Copy(); Interface(a); }
    public bool Silent; public void Quiet() { QuietCalls = 13; Silent = true; Normal(); Shown(); }
}
