// Plays pretend frames of FFXIV to FrameWatch, hands frames between two threads, and checks the camera, size and light maths.
using System.Numerics; using Kithlight.Render;

int bad = 0, good = 0; void Check(bool ok, string what) { if (ok) good++; else { bad++; Console.WriteLine("FAILED: " + what); } }

// --- The moment ---
{
    var g = new Game(); g.Play(8, g.Normal); Check(g.Moments.Count == 6, $"normal: draws from the third frame on ({g.Moments.Count} of 8)"); Check(g.Moments.All(m => m == ("P", "interface")), "normal: on the picture, as the interface begins"); Check(g.Watch.Certain && g.Watch.Where.Kind == FrameWatch.Kind.Follow, "normal: certain, by the interface picking up the copied depth");
}
{
    var g = new Game(); g.Play(8, g.Upscaled); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "upscaler: found after upscaling, on the large picture");
    g = new Game { SceneW = 2560, SceneH = 1440 }; g.Play(8, g.Upscaled); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "DLAA: found although the scene is as large as the screen");
}
{
    var g = new Game(); g.Play(8, g.HistoryCopy); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "an earlier depth copy (for history) isn't taken for the moment");
    g = new Game(); g.Play(8, g.LateTransparent); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "a depth copy in the middle of the scene isn't either");
}
{
    var g = new Game(); g.Play(8, g.NoPlates); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "no name plates: before the interface begins on its own depth");
    g = new Game(); g.Play(6, g.Normal); g.Moments.Clear(); g.Play(6, g.NoPlates); Check(g.Moments.Count == 4 && g.Moments.All(m => m.Before == "interface"), "name plates switched off: found again after two frames"); g.Moments.Clear(); g.Play(6, g.Normal); Check(g.Moments.Count >= 4 && g.Moments.TakeLast(4).All(m => m.Before == "interface"), "and on again");
}
{
    var g = new Game(); g.Play(8, g.ReShade); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "ReShade-like passes after the interface change nothing"); g = new Game(); g.Play(8, g.EarlyEffects); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "effects put in just before the copy: still the game's own picture");
}
{
    var g = new Game(); g.Play(5, g.Normal); g.Moments.Clear(); g.Scene(); g.Post(); g.Resize(3440, 1440); g.Interface(); g.Shown(); Check(g.Moments.Count == 0, "resize in the middle of a frame: that frame is left alone"); g.Play(8, g.Normal); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), $"after a resize: found again on the new picture ({g.Moments.Count})");
}
{
    var g = new Game(); g.Play(50, g.NothingKnown); Check(g.Moments.Count == 0 && !g.Watch.Certain && g.Watch.Unknown > 40, "nothing recognised: never draws, and says so"); Check(g.ScenesSeen > 40, "nothing recognised: but the scene was seen, so the fallback may draw"); g.Play(50, g.TitleOnly); Check(g.Moments.Count == 0, "no scene at all: never draws");
}
{
    var g = new Game(); g.Play(8, g.TwoScenes); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "two scenes in one frame: once, in the last one"); g = new Game(); g.Play(8, g.Portraits); Check(g.Moments.Count == 6 && g.Moments.All(m => m == ("P", "interface")), "menus drawing characters of their own: only the world counts"); g.Play(4, g.Normal); Check(g.Moments.Count == 10, "closing that menu loses no frame");
}
{
    // Two pictures taken in turn, as some effects chains do.
    var g = new Game(); g.Play(8, g.PingPong); Check(g.Moments.Count == 6 && Enumerable.Range(0, 6).All(i => g.Moments[i].On == g.Asked[i + 2]), "pictures that swap places each frame: always the one the interface goes onto");
    // The backbuffer is never seen (a wrapper has its own), so only Present ends a frame.
    g = new Game { HideBack = true }; g.Play(8, g.Normal); Check(g.Moments.Count == 6, $"no backbuffer seen: Present ends the frame ({g.Moments.Count})");
    // Present is told in the middle of the next scene, because drawing runs behind on another thread.
    g = new Game { HideBack = true }; for (int i = 0; i < 8; i++) { g.Scene(); g.Watch.Presented(); g.Post(); g.Copy(); g.Interface(); } Check(g.Moments.Count >= 5 && g.Moments.All(m => m == ("P", "interface")), $"drawing a frame behind ({g.Moments.Count})");
    var r = new Random(5); g = new Game(); for (int i = 0; i < 200000; i++) g.Bind(r.Next(4), g.Any(r), g.Any(r), "noise"); g.Moments.Clear(); g.Shown(); g.Play(8, g.Normal); Check(g.Moments.Count(m => m == ("P", "interface")) >= 5, "200,000 random calls do no harm, and it finds its way back");
}
{
    var g = new Game(); g.Play(10, g.Normal); long before = GC.GetAllocatedBytesForCurrentThread(); var w = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 20000; i++) g.Quiet(); double each = w.Elapsed.TotalNanoseconds / (20000.0 * g.QuietCalls); long got = GC.GetAllocatedBytesForCurrentThread() - before; Check(got < 4096, $"watching allocates nothing ({got} bytes)"); Console.WriteLine($"FrameWatch: {each:0} ns a call");
}

{
    // The world stops being drawn after a frame whose moment never came, and the loading screen has the very passes we look for.
    foreach (bool hide in new[] { false, true })
    {
        var g = new Game { HideBack = hide }; g.Play(6, g.Normal); g.Moments.Clear(); g.NothingKnown(); g.Shown(); if (hide) { g.Shown(); g.Shown(); } g.Play(30, g.Loading); Check(g.Moments.Count == 0, $"a loading screen gets no kith, backbuffer hidden {hide} ({g.Moments.Count})"); Check(!g.Watch.SceneSeen, "and isn't taken for the world"); g.Play(8, g.Normal); Check(g.Moments.Count >= 5 && g.Moments.All(m => m == ("P", "interface")), "after it the moment is found again");
    }
    var o = new Game { HideBack = true }; o.Play(6, o.Normal); o.Moments.Clear(); for (int i = 0; i < 10; i++) { o.Scene(); o.Watch.Presented(); o.Post(); o.Watch.Presented(); o.Copy(); o.Interface(); } Check(o.Moments.Count >= 8 && o.Moments.All(m => m == ("P", "interface")), $"two pictures shown for each one drawn, as frame generation does ({o.Moments.Count})");
    // A character in a window, drawn with the world's own depth after the interface began.
    var d = new Game(); d.Play(4, d.Normal); d.Moments.Clear(); for (int i = 0; i < 12; i++) { int had = d.Moments.Count; d.DollOnSceneDepth(); d.Shown(); Check(d.Moments.Count - had <= 1, "never twice in a frame"); }
}

// --- A frame of the real game (3440x1440, DLAA, name plates on), as it was recorded, and what may become of it ---
{
    string file = Path.Combine(AppContext.BaseDirectory, "tapes", "ffxiv-3440x1440-dlaa.txt"); const string P = "T57", D = "T58", Second = "T30"; var none = new Tape.Pass(0, "", "");
    // Everything happens on P, at the interface's first use of the copied depth, or at the copy itself.
    void Same(string what, Func<Tape, List<Tape.Pass>, int, List<Tape.Pass>> change, int frames = 12, int missing = 2, bool atCopy = false, bool copied = false, int shownAt = int.MaxValue)
    {
        var t = new Tape(); t.Watch.AtCopy = atCopy; var tape = t.Read(file); int wrong = 0; string where = ""; for (int i = 0; i < frames; i++)
        {
            var f = change(t, tape, i); int had = t.Drawn.Count; t.Play(f, shownAt); int copy = f.FindLastIndex(p => p is { N: 0, Depth: D }), right = atCopy || copied ? copy : f.FindIndex(Math.Max(0, copy), p => p is { Colour: P, Depth: D });
            for (int k = had; k < t.Drawn.Count; k++) if (t.Drawn[k].Pass != right || t.Drawn[k].Picture != P || t.Watch.After == (atCopy || copied) || !t.Watch.Bound || k > had) { wrong++; where = $"frame {i} line {t.Drawn[k].Pass + 1} of {f.Count}, not {right + 1}, on {t.Drawn[k].Picture}"; }
        }
        Check(wrong == 0, $"tape, {what}: {wrong} times at a wrong place ({where})"); Check(t.Drawn.Count >= frames - missing, $"tape, {what}: drawn in {t.Drawn.Count} of {frames} frames");
    }
    { var t = new Tape(); var f = t.Read(file); Check(f.Count > 130 && t.W == 3440 && t.H == 1440 && f.Count(p => p.OnScene) > 25, $"the tape is read whole ({f.Count} passes)"); for (int i = 0; i < 6; i++) t.Play(f); int copy = f.FindIndex(p => p is { N: 0, Depth: D }); Check(t.Drawn.Count == 4 && t.Drawn.All(d => d.Pass == copy + 2 && d.Picture == P), $"the tape as it is: {string.Join(" ", t.Drawn)}"); Check(f.FindIndex(p => p is { N: 0, Depth: Second }) < copy, "0.5.0 drew at the second depth, long before"); }
    Same("as it is", (_, f, _) => f); Same("second choice", (_, f, _) => f, atCopy: true); foreach (int at in new[] { 1, 20, 38, 60, 100, 127, 129, 133 }) Same($"a picture shown at pass {at}, by another thread", (_, f, _) => f, shownAt: at);
    static int Post(List<Tape.Pass> f) => f.FindIndex(p => p.Colour == "T57"); static List<Tape.Pass> With(List<Tape.Pass> f, int at, params Tape.Pass[] more) { var g = f.ToList(); g.InsertRange(at, more); return g; }
    foreach (bool atCopy in new[] { false, true }) for (int seed = 0; seed < 20; seed++)
    {
        // Weather and effects: any pass of the scene may be missing, and others come in between, different ones each frame.
        var r = new Random(seed); Same($"weather and effects come and go, {seed}", (t, f, _) => { int end = Post(f); var g = new List<Tape.Pass>(); for (int i = 0; i < f.Count; i++) { if (i >= end || r.Next(8) > 0) g.Add(f[i]); if (i < end - 1 && r.Next(10) == 0) g.Add(r.Next(5) switch { 0 => new(1, "T15", Tape.Scene), 1 => new(1, "T23", ""), 2 => new(0, "", Second), 3 => new(4, "T31", Second), _ => new(1, t.Add("X" + r.Next(9), 860, 360), "") }); } int last = g.FindLastIndex(p => p.OnScene); return last < 0 || last > g.FindIndex(p => p.Colour == P) ? f : g; }, 200, 2, atCopy);
    }
    Same("the second depth set alone five times", (_, f, _) => { var g = f; for (int i = 0; i < 5; i++) g = With(g, 40 + i * 7, new Tape.Pass(0, "", Second), new(4, "T31", Second)); return g; }); Same("the second depth now and then copied to like the real one", (_, f, i) => i % 3 == 0 ? With(f, 60, new(1, "T15", ""), new(0, "", Second), new(3, "T31", Second)) : f); Same("the real one's depth used in the scene too, every frame", (_, f, _) => With(f, 60, new(1, "T15", ""), new(0, "", D), new(1, "T15", D)));
    Same("a portrait with a depth of its own, now and then", (t, f, i) => i % 2 == 0 ? f : With(f, i % 4 == 1 ? 13 : f.Count - 6, new(4, t.Add("doll", 1024, 1024), t.Add("doll depth", 1024, 1024)), new(1, t.Add("doll out", 1024, 1024), ""))); Same("a window with a portrait on the scene's own depth opens after the interface began", (t, f, i) => i < 5 ? f : With(f, f.Count - 5, new(4, "T13", Tape.Scene), new(1, "T15", ""), new(1, P, D)));
    // The interface doesn't use the copied depth: name plates off, or all of it hidden. Then the copy is all there is.
    Same("name plates off, the copy still made", (_, f, _) => f.Select(p => p is { Colour: P, Depth: D } ? p with { Depth = "" } : p).ToList(), copied: true); Same("interface hidden", (_, f, _) => { int copy = f.FindIndex(p => p is { N: 0, Depth: D }); return f.Where((p, i) => i <= copy || i >= f.Count - 2).ToList(); }, copied: true);
    Same("no copy, but the interface on a depth of its own", (_, f, _) => f.Where(p => p is not { N: 0, Depth: D }).ToList());
    { var t = new Tape(); var f = t.Read(file).Where(p => p is not { N: 0, Depth: D }).Select(p => p.Depth == D ? p with { Depth = "" } : p).ToList(); for (int i = 0; i < 20; i++) t.Play(f); Check(t.Drawn.Count == 0 && t.Watch.Unknown >= 18, $"tape, no copy and no depth at all: never drawn at a wrong place, left to the next way ({t.Drawn.Count})"); }
    { var t = new Tape(); var on = t.Read(file); var off = on.Select(p => p is { Colour: P, Depth: D } ? p with { Depth = "" } : p).ToList(); int wrong = 0, had = 0; for (int i = 0; i < 80; i++) { var f = i / 8 % 2 == 0 ? on : off; int before = t.Drawn.Count; t.Play(f); int copy = f.FindIndex(p => p is { N: 0, Depth: D }); foreach (var d in t.Drawn.Skip(before)) { had++; if (d.Picture != P || d.Pass < copy) wrong++; } } Check(wrong == 0 && had >= 55, $"tape, name plates on and off again and again: {had} of 80 drawn, {wrong} at a wrong place"); }
}

// --- One odd frame among many ---
{
    string file = Path.Combine(AppContext.BaseDirectory, "tapes", "ffxiv-3440x1440-dlaa.txt"); const string P = "T57", D = "T58"; static List<Tape.Pass> Put(List<Tape.Pass> f, int at, params Tape.Pass[] more) { var g = f.ToList(); g.InsertRange(at, more); return g; }
    void Odd(string what, Func<List<Tape.Pass>, List<Tape.Pass>> change, int lost = 0, int run = 1, bool hide = false)
    {
        var t = new Tape(); var f = t.Read(file); var odd = change(f); int missing = 0, wrong = 0, gap = 0, longest = 0; for (int i = 0; i < 120; i++) { bool now = i > 30 && i % 20 < run; var g = now ? odd : f; int had = t.Drawn.Count; t.Play(g); int n = t.Drawn.Count - had, copy = g.FindLastIndex(p => p is { N: 0, Depth: D }), begin = g.FindIndex(p => p is { Colour: P, Depth: D }); if (i > 2) { gap = n == 0 ? gap + 1 : 0; longest = Math.Max(longest, gap); if (n == 0) missing++; if (n > 1 || n == 1 && (t.Drawn[^1].Picture != P || t.Drawn[^1].Pass < begin)) wrong++; } }
        Check(longest <= lost && wrong == 0, $"{what}: {missing} of 117 without ours, {longest} in a row, {wrong} at a wrong place");
    }
    int Copy(List<Tape.Pass> f) => f.FindIndex(p => p is { N: 0, Depth: D });
    Odd("one more depth copy", f => Put(f, Copy(f), new Tape.Pass(0, "", D), new(1, P, ""))); Odd("no depth copy", f => f.Where(p => p is not { N: 0, Depth: D }).ToList()); Odd("the interface's depth used in the scene", f => Put(f, 60, new(1, "T15", ""), new(0, "", D), new(1, "T15", D))); Odd("the second depth copied to like the real one", f => Put(f, 60, new(1, "T15", ""), new(0, "", "T30"), new(3, "T31", "T30")));
    Odd("no interface at all", f => f.Where(p => p.Depth != D).ToList(), 1); Odd("no interface twice", f => f.Where(p => p.Depth != D).ToList(), 2, 2); Odd("a call unseen: the copy", f => { var g = f.ToList(); g.RemoveAt(Copy(f)); return g; }); Odd("a call unseen: the picture before the copy", f => { var g = f.ToList(); g.RemoveAt(Copy(f) - 1); return g; });
    {   // In every frame the interface's depth is copied to twice, and the first time something is drawn with it at once. The second is the moment, and stays it, also once it has held for long.
        var t = new Tape(); var f = t.Read(file); f = Put(f, Copy(f), new(0, "", D), new(1, P, D), new(1, P, "")); int copy = f.FindLastIndex(p => p is { N: 0, Depth: D }), early = 0, none = 0; for (int i = 0; i < 200; i++) { int had = t.Drawn.Count; t.Play(f); if (i > 2 && t.Drawn.Count == had) none++; early += t.Drawn.Skip(had).Count(d => d.Pass < copy); } Check(early <= 1 && none == 0, $"two beginnings in every frame: {early} of 200 drawn at the wrong one, {none} without");
    }
    {   // Loading after a long time in the world, with the very passes we look for.
        var g = new Game(); g.Play(60, g.Normal); g.Moments.Clear(); g.NothingKnown(); g.Shown(); g.Play(30, g.Loading); Check(g.Moments.Count == 0, $"a loading screen after a long time in the world gets none ({g.Moments.Count})"); g.Play(8, g.Normal); Check(g.Moments.Count >= 5, "and then it goes on"); g = new Game(); g.Play(60, g.Normal); g.Moments.Clear(); g.Play(8, g.NoPlates); Check(g.Moments.Count == 8 && g.Moments.All(m => m == ("P", "interface")), $"name plates off after a long time: not one frame without ({g.Moments.Count} of 8)"); g.Moments.Clear(); g.Play(8, g.Corrected); Check(g.PaintedOver == 0, $"gamma changed after a long time: never painted over ({g.PaintedOver}, {g.Moments.Count} of 8)"); Check(g.Moments.Count >= 6, "and found again");
    }
}

// --- Inside the scene: which picture is lit, when, how bright, and how movement is written ---
{
    string file = Path.Combine(AppContext.BaseDirectory, "tapes", "ffxiv-3440x1440-dlaa.txt"); var t = new Tape(); var tape = t.Read(file); var w = new SceneWatch(); var ids = new Dictionary<string, nint>(); nint Id(string n) { if (n == "") return 0; if (!ids.TryGetValue(n, out var v)) ids[n] = v = 1000 + ids.Count; return v; }
    List<(int Line, int Pass)> Play(List<Tape.Pass> f) { var o = new List<(int, int)>(); for (int i = 0; i < f.Count; i++) { var p = f[i]; int k = w.Leave(p.N, Id(p.Colour), Id(p.Depth)); if (k >= 0) o.Add((i, k)); w.Bind(p.N, Id(p.Colour), Id(p.Depth), Id(p.Colour), p.Depth == Tape.Scene, true, false, false); } w.End(); return o; }
    Check(Play(tape).Count == 0, "nothing is known in the first frame"); var got = Play(tape); int last = tape.FindLastIndex(p => p.N >= 4 && p.Depth == Tape.Scene); Check(w.Lit == Id("T15") && got.Count == w.Passes && got.Count > 12 && got.All(g => tape[g.Line - 1].Colour == "T15" && tape[g.Line - 1].OnScene && g.Line > last) && got.Select(g => g.Pass).SequenceEqual(Enumerable.Range(0, got.Count)), $"the real frame: the lit picture is T15, with {got.Count} passes after the G-buffer, the first ends before line {got.FirstOrDefault().Line + 1}");
    var again = tape.SelectMany(p => p.Colour == "T15" ? new[] { p, p } : [p]).ToList(); Play(again); Check(Play(again).Count == got.Count, "the same targets set twice are one pass");
    // Together with FrameWatch, which says where a frame ends, in the order of WorldLayer.Listen. Also when the G-buffer is the very first pass and ends the last frame by itself, because a picture shown is heard of late.
    foreach (bool bare in new[] { false, true }) foreach (int shownAt in new[] { int.MaxValue, 9 })
    {
        var t2 = new Tape(); var f = t2.Read(file); if (bare) f = f.Skip(f.FindLastIndex(p => p.N >= 4 && p.Depth == Tape.Scene)).ToList(); var s = new SceneWatch(); long number = t2.Watch.Number; int after = 0; for (int i = 0; i < 12; i++) t2.Play(f, shownAt, (p, before) => { if (before) { if (s.Leave(p.N, Id(p.Colour), Id(p.Depth)) >= 0) after++; return; } if (t2.Watch.Number != number) { number = t2.Watch.Number; s.End(); if (i < 6) after = 0; } s.Bind(p.N, Id(p.Colour), Id(p.Depth), Id(p.Colour), p.Depth == Tape.Scene, true, false, false); });
        Check(s.Lit == Id("T15") && after >= got.Count * 5, $"with FrameWatch{(bare ? ", the G-buffer first" : "")}{(shownAt < 99 ? ", the picture heard of late" : "")}: the lit picture is found, {after} passes on it in six frames of {got.Count}");
    }
    // How bright: the finished picture is a curve of the lit one. Before the light it is something else.
    for (int seed = 0; seed < 12; seed++)
    {
        var r = new Random(seed); float e = MathF.Exp(r.NextSingle() * 10 - 6); int lit = r.Next(4); var law = new SceneLaw(); for (int i = 0; i < 90; i++)
        {
            int pass = law.Next(7); var a = new Vector4[SceneLaw.Spots]; var b = new Vector4[SceneLaw.Spots]; for (int k = 0; k < a.Length; k++) { float x = MathF.Exp(r.NextSingle() * 3.5f - 3.5f), y = x * (1 + .25f * x) / (1 + .6f * x), seen = y * (1 + .1f * (r.NextSingle() - .5f)); float q = pass < lit ? r.NextSingle() * 3 : x * (pass > lit && k % 9 == 0 ? 1.8f : 1); float s = seen <= .0031f ? seen * 12.92f : 1.055f * MathF.Pow(seen, 1 / 2.4f) - .055f; a[k] = new(new Vector3(q / e), 0); b[k] = new(new Vector3(s), 1); } law.Light(pass, a, b, 7);
        }
        Check(law.Moment == lit && law.Exposure > e * .6f && law.Exposure < e * 1.2f, $"lit after pass {lit}, {e:0.####} bright: {law}");
    }
    // As it goes in the game: once ours is drawn after pass Use, later passes of that frame are never asked about, answers come three pictures late, and the light goes on changing (dusk, a cave).
    for (int lit = 0; lit < 3; lit++) for (int forced = -1; forced < 2; forced += 2)
    {
        var r = new Random(lit); var law = new SceneLaw { Forced = forced < 0 ? -1 : lit }; var late = new Queue<(int Pass, Vector4[] A, Vector4[] B)>(); float e = .1f; int asked = 0; for (int i = 0; i < 400; i++)
        {
            if (i > 100) e = MathF.Min(e * 1.02f, 2); int pass = law.Next(7); if (law.Use < 0 || pass <= law.Use) { var a = new Vector4[SceneLaw.Spots]; var b = new Vector4[SceneLaw.Spots]; for (int k = 0; k < a.Length; k++) { float x = MathF.Exp(r.NextSingle() * 3.5f - 3.5f), q = pass < lit ? r.NextSingle() * 3 : x; a[k] = new(new Vector3(q / e), 0); b[k] = new(new Vector3(x <= .0031f ? x * 12.92f : 1.055f * MathF.Pow(x, 1 / 2.4f) - .055f), 1); } late.Enqueue((pass, a, b)); if (i > 200) asked++; } else late.Enqueue((-1, [], [])); if (late.Count > 3 && late.Dequeue() is { Pass: >= 0 } o) law.Light(o.Pass, o.A, o.B, 7);
        }
        Check(law.Use == lit && asked > 150 && law.Exposure > 1.8f && law.Exposure < 2.2f, $"drawn after pass {lit}{(forced < 0 ? "" : " by hand")}, the light is followed: {law.Exposure:0.##} for 2, {asked} of 199 pictures could be asked");
    }
    {   // A turn of the camera brings much glass into view, and every pass gets more uneven: no reason to draw elsewhere. But when the pass has become another thing, all are asked anew.
        var law = new SceneLaw(); var r = new Random(5); int moved = 0, lost = -1; for (int i = 0; i < 300; i++)
        {
            int pass = law.Next(5), had = law.Moment; float rough = i < 60 ? .2f : i < 200 ? .55f : 4; var a = new Vector4[SceneLaw.Spots]; var b = new Vector4[SceneLaw.Spots]; for (int k = 0; k < a.Length; k++) { float x = MathF.Exp(r.NextSingle() * 3 - 3.5f), q = pass < 1 ? r.NextSingle() * 3 : x * MathF.Exp((r.NextSingle() - .5f) * (pass == 1 ? rough : .15f)); a[k] = new(new Vector3(q), 0); b[k] = new(new Vector3(x <= .0031f ? x * 12.92f : 1.055f * MathF.Pow(x, 1 / 2.4f) - .055f), 1); }
            law.Light(pass, a, b, 5); if (had >= 0 && law.Moment != had) { if (i < 200) moved++; else if (lost < 0) lost = i; }
        }
        Check(moved == 0 && lost is > 200 and < 230 && law.Moment == 2, $"more glass in view changes nothing ({moved}), a pass that is no longer lit does (after {lost - 200} looks, then {law})");
    }
    { var law = new SceneLaw(); var r = new Random(1); for (int i = 0; i < 100; i++) { var a = new Vector4[SceneLaw.Spots]; var b = new Vector4[SceneLaw.Spots]; for (int k = 0; k < a.Length; k++) { a[k] = new(new Vector3(MathF.Exp(r.NextSingle() * 8)), 0); b[k] = new(new Vector3(r.NextSingle()), 1); } law.Light(law.Next(5), a, b, 5); } Check(law.Moment < 0, "when nothing looks like the finished picture there is no moment"); }
    foreach (var (name, k, c, nudged) in new[] { ("then minus now, -1 to 1", new Vector2(1, 1), new Vector2(0, 0), false), ("now minus then, in parts of the screen", new Vector2(-.5f, .5f), default, false), ("the same with the nudge", new Vector2(-.5f, .5f), default, true), ("in pixels", new Vector2(1703, -713), default, false), ("packed round a half", new Vector2(.5f, .5f), new Vector2(.5f, .5f), true) })
    {
        var law = new SceneLaw(); var r = new Random(4); for (int i = 0; i < 20; i++)
        {
            var jitter = new Vector2(r.NextSingle() - .5f, r.NextSingle() - .5f) * new Vector2(2f / 3406, 2f / 1426); float turn = .004f + .02f * r.NextSingle(); var v = new Vector4[SceneLaw.Spots]; var e = new Vector4[SceneLaw.Spots]; for (int q = 0; q < v.Length; q++) { float x = (q % 16 + .5f) / 8 - 1, y = (q / 16 + .5f) / 4.5f - 1; var d = new Vector2(turn * (1 + .3f * x * x), turn * .3f * x * y + .002f * (1 - y)); e[q] = new(d, 20, 1); if (q % 11 == 0) d += new Vector2(.01f, .02f) * r.NextSingle(); /* somebody walks */ var s = (d + (nudged ? jitter : default)) * k + c; v[q] = c == default ? new((float)(Half)s.X, (float)(Half)s.Y, 0, 0) : new(MathF.Round(s.X * 65535) / 65535, MathF.Round(s.Y * 65535) / 65535, 0, 0); } law.Move(v, e, jitter);
        }
        Check(law.Motion is { } m && MathF.Abs(m.X / k.X - 1) < .02f && MathF.Abs(m.Y / k.Y - 1) < .03f && MathF.Abs(m.Z - c.X) < .002f * MathF.Abs(k.X) + 1e-4f && MathF.Abs(m.W - c.Y) < .002f * MathF.Abs(k.Y) + 1e-4f && law.Nudged == nudged, $"movement written {name}: {law.Said}");
    }
    foreach (var (name, f) in new (string, Func<Vector2, Random, Vector2>)[] { ("not for the ground", (d, r) => default), ("as its root", (d, r) => new(MathF.Sign(d.X) * MathF.Sqrt(MathF.Abs(d.X)), MathF.Sqrt(MathF.Abs(d.Y)))), ("as something else", (d, r) => new(r.NextSingle(), r.NextSingle())) })
    { var law = new SceneLaw(); var r = new Random(4); for (int i = 0; i < 20; i++) { var v = new Vector4[SceneLaw.Spots]; var e = new Vector4[SceneLaw.Spots]; for (int q = 0; q < v.Length; q++) { float x = (q % 16 + .5f) / 8 - 1, y = (q / 16 + .5f) / 4.5f - 1; var d = new Vector2(.02f * x, .015f * y); e[q] = new(d, 20, 1); var s = f(d, r); v[q] = new(s, 0, 0); } law.Move(v, e, default); } Check(law.Motion is null, $"movement written {name} is left alone: {law.Said}"); }
}

// --- Painted over after the depth copy ---
{
    // FFXIV with its gamma away from 50 or a colour filter: a correction pass over the whole picture stands between the depth copy and the interface. Whoever draws at the copy is painted over.
    void Late(string what, Action<Game> play, string on = "A") { var g = new Game(); g.Play(10, () => play(g)); Check(g.Moments.Count == 8, $"{what}: {g.Moments.Count} moments in 10 frames"); Check(g.PaintedOver == 0, $"{what}: painted over in {g.PaintedOver} frames"); Check(g.Moments.All(m => m.On == on), $"{what}: on {string.Join(" ", g.Moments.Select(m => m.On).Distinct())}"); }
    Late("colour correction after the copy", g => g.Corrected()); Late("the same onto a picture nobody used before", g => g.CorrectedFresh()); Late("the same with name plates off", g => g.CorrectedNoPlates()); Late("two such passes", g => { g.Scene(); g.Post("A"); g.Post("B"); g.Copy(); g.Whole("A"); g.Whole("B"); g.Whole("A"); g.Interface("A"); });
    Late("the interface on a layer of its own", g => { g.Scene(); g.Post("A"); g.Copy(); g.Bind(1, g.Named("layer", 2560, 1440), g.Named("plate depth", 2560, 1440), "interface"); g.Bind(1, g.Named("back", 2560, 1440), 0, "to the screen"); });
    var t = new Game(); t.Play(6, t.Normal); t.Moments.Clear(); t.Play(6, t.Corrected); Check(t.PaintedOver == 0 && t.Moments.Count >= 4, $"gamma changed while playing ({t.Moments.Count}, painted over {t.PaintedOver})");
}

// --- What is bound at the moment ---
{
    void Bound(string what, Action<Game> play, string view, bool bound, bool after, bool atCopy = false) { var g = new Game(); g.Watch.AtCopy = atCopy; g.Play(8, () => play(g)); Check(g.Bounds.Count == 6 && g.Bounds.All(b => b == (view, bound, after)), $"{what}: {string.Join(" ", g.Bounds)}"); }
    Bound("normal: after the call that binds the picture", g => g.Normal(), "P", true, true); Bound("no name plates: the same", g => g.NoPlates(), "P", true, true); Bound("somebody's pass in between: no matter", g => g.EarlyEffects(), "P", true, true); Bound("nothing bound before the copy: found by the interface's own beginning", g => { g.Scene(); g.Post(); g.Bind(0, 0, 0, "nothing"); g.Copy(); g.Interface(); }, "P", true, true);
    Bound("another view of the picture: the one the interface binds", g => { g.Scene(); g.Post(); g.Copy(); g.Bind(1, g.Second("P"), g.Named("plate depth", 2560, 1440), "interface"); g.Bind(1, g.Named("back", 2560, 1440), 0, "to the screen"); }, "P'", true, true);
    Bound("a layer of its own: before it, on the finished picture, which has to be bound again", g => { g.Scene(); g.Post(); g.Copy(); g.Bind(1, g.Named("layer", 2560, 1440), g.Named("plate depth", 2560, 1440), "interface"); g.Bind(1, g.Named("back", 2560, 1440), 0, "to the screen"); }, "P", false, false);
    // The copy itself: when the interface never uses its depth, and as the second choice.
    Bound("flat interface: at the copy, where the picture is bound", g => { g.Scene(); g.Post(); g.Copy(); g.Flat(); }, "P", true, false); Bound("two views of one picture: the one bound", g => { g.Scene(); g.Post(); g.Bind(1, g.Second("P"), 0, "through another view"); g.Copy(); g.Flat(); }, "P'", true, false); Bound("second choice: at the copy", g => g.Normal(), "P", true, false, true); Bound("second choice after somebody's pass: the interface's picture, bound again", g => g.EarlyEffects(), "P", false, false, true);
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
    s.Forgive(); s = Start(); s.Leave(1, (int)Seen.Lost); s.Begin(2, 0); s.Leave(2, (int)Seen.Nothing); s.Leave(1, (int)Seen.Lost); s = Start(); Check(s.Banned == 2 && s.Why == (int)Seen.Nothing, "both ways left: simple, for the last reason"); Check(Start("1.1").Banned == 0, "a new version tries again"); s.Forgive(); s = Start(); Check(s.Banned == 0 && s.Why == 0 && disk == "", "unticking and ticking too"); s.TrySecond(); s = Start(); Check(s.SecondMoment && s.Banned == 0, "the second moment is remembered"); s.Begin(1, 0); s.Rest(); s = Start(); Check(s.SecondMoment && s.Banned == 0, "also after a session"); s.Forgive(); Check(!s.SecondMoment && disk == "", "until the player ticks again"); disk = "1.0|1|0"; s = Start(); Check(s.Banned == 1 && s.Why == 0, "a mark of 0.5.0 is still read");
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
    var s = new FrameSwap(); Check(s.Take(0) is null, "nothing to draw at first"); var f = s.Begin(); f.PartCount = 7; Check(s.Submit(f, 100) && !s.Submit(f, 100), "a frame is handed over once"); Check(s.Take(110) == f && s.Take(120) == f && s.Take(130) == f, "shown again while the next is late"); for (int i = 3; i < FrameSwap.Uses; i++) s.Take(130); Check(s.Take(130) is null, "but not for long"); s.Submit(s.Begin(), 200); Check(s.Take(1300) is null, "an old frame isn't shown"); Check(s.Begin().Empty && s.Begin().PartCount == 0, "Begin gives an empty frame");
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
    // The constants hold the camera of the picture before as well, for motion, and before or after the real one: the newer one is the picture's.
    foreach (bool first in new[] { false, true }) for (int lag = 0; lag < 2; lag++)
    {
        var choice = new CameraChoice(); int wrong = 0; for (int step = 0; step < 14; step++)
        {
            SceneCamera At(int s) { SceneCamera.From(Cam(eye + new Vector3(.03f * s, 0, 0), .02f * s, -.2f, default, law, out _), out var o); return o; } var three = new[] { At(step), At(step - 1), At(step - 2) }; var data = new float[128]; void Put(int at, int s, Vector2 by) { var q = Cam(eye + new Vector3(.03f * s, 0, 0), .02f * s, -.2f, by, law, out _); System.Runtime.InteropServices.MemoryMarshal.Cast<Matrix4x4, float>(new[] { q }).CopyTo(data.AsSpan(at)); }
            Put(first ? 16 : 64, step - lag, new(.0003f, -.0002f)); Put(first ? 64 : 16, step - lag - 1, new(-.0001f, .0001f)); Put(96, step - lag, default); if (!CameraChoice.Find(data, three, out var h) || h.At != (first ? 16 : 64) || Vector2.Distance(h.Real.Jitter, new(.0003f, -.0002f)) > 2e-5f) wrong++; choice.Judge(h, three);
        }
        Check(wrong == 0 && choice.Use == lag, $"with the last picture's camera beside it {(first ? "behind" : "before")}: the newer, and the nudged one ({wrong} wrong, chose {choice.Use} for {lag})");
    }
    {   // A whole matrix only of the last picture, and the newest camera in parts.
        static float[] Rows(Matrix4x4 v, bool back) { if (back) Matrix4x4.Invert(v, out v); return [v.M11, v.M21, v.M31, v.M41, v.M12, v.M22, v.M32, v.M42, v.M13, v.M23, v.M33, v.M43]; } var then = Matrix4x4.CreateLookAt(eye, eye + new Vector3(.3f, -.2f, 1), Vector3.UnitY); var now = Matrix4x4.CreateLookAt(eye, eye + new Vector3(.34f, -.2f, 1), Vector3.UnitY); var ahead = Vector3.Normalize(new(.34f, -.2f, 1)); var r = new Random(3); var noise = Enumerable.Range(0, 256).Select(_ => r.NextSingle() * 2 - 1).ToArray();
        foreach (bool back in new[] { false, true }) { var data = noise.ToArray(); Rows(then, back).CopyTo(data, 32); float old = CameraChoice.Turn(data, ahead); Rows(now, back).CopyTo(data, 96); float fresh = CameraChoice.Turn(data, ahead); Check(old is > .02f and < .06f && fresh < 1e-4f, $"a newer camera in parts is noticed ({old}, {fresh})"); } Check(CameraChoice.Turn(noise, ahead) > 1, "and not in noise");
    }
    {   // A tool moves the camera after the game told of it: none of ours is right, and the nearest counts. Later it is switched off.
        var choice = new CameraChoice(); void Turn(int from, float ahead) { for (int s = from; s < from + 20; s++) { SceneCamera At(float q) { SceneCamera.From(Cam(eye, .02f * q, -.2f, default, law, out _), out var o); return o; } Check(choice.Judge(At(s - ahead), new[] { At(s), At(s - 1), At(s - 2) }), "a camera between two of ours is still this camera"); } }
        Turn(0, .3f); Check(choice.Use == 0 && choice.Agree == 0 && choice.Worst[0] is > .005f and < .05f, $"between two, nearer to now: now ({choice.Use}, off by {choice.Worst[0]})"); Turn(20, 1); Check(choice.Use == 1, "then a picture late: it follows, settled or not"); choice.Afresh(); Turn(40, 1); Check(choice.Worst[1] < 1e-4f && choice.Worst[0] > .01f, "and the diary starts again"); Turn(60, 0); Check(choice.Use == 0, "and back");
    }
    { var still = new CameraChoice(); SceneCamera.From(clean, out var s); var three = new[] { s, s, s }; for (int i = 0; i < 20; i++) still.Judge(s, three); Check(still.Votes == 0 && still.Use == 0 && !still.Settled, "a camera at rest says nothing"); SceneCamera.From(Cam(eye, 2, 0, default, law, out _), out var other); Check(!still.Judge(other, three), "somebody else's camera is no vote"); }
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
    public readonly FrameWatch Watch; public readonly List<(string On, string Before)> Moments = new(); public readonly List<(string View, bool Bound, bool After)> Bounds = new(); public readonly List<string> Asked = new(); readonly Dictionary<nint, Look> looks = new(); readonly Dictionary<string, nint> named = new(); int next = 0x1000, frame, w = 2560, h = 1440; public int SceneW = 1280, SceneH = 720, ScenesSeen, QuietCalls; public bool HideBack;
    public Game() => Watch = new(this); public Look At(nint view) => looks.TryGetValue(view, out var l) ? l : default;
    nint T(string name, int tw, int th) { if (named.TryGetValue(name, out var v)) return v; v = next += 16; named[name] = v; looks[v] = new(v + 1000000, tw, th); return v; }
    string NameOf(nint texture) => named.First(n => looks[n.Value].Texture == texture).Key; public nint Any(Random r) => named.Count == 0 || r.Next(4) == 0 ? 0 : named.ElementAt(r.Next(named.Count)).Value;
    public void Bind(int n, nint c, nint d, string what) { Watch.SceneDepth = looks[T("depth", SceneW, SceneH)].Texture; Watch.BackBuffer = HideBack ? 1 : looks[T("back", w, h)].Texture; Watch.ScreenW = w; Watch.ScreenH = h; bool full = n > 0 && c != 0 && d == 0 && whole; if (full && drawnOn != 0 && looks[c].Texture == drawnOn) PaintedOver++; if (Watch.Bind(n, c, d) && !Silent) { drawnOn = Watch.Picture; Moments.Add((NameOf(Watch.Picture), what)); Bounds.Add((named.FirstOrDefault(x => x.Value == Watch.View).Key ?? "?", Watch.Bound, Watch.After)); } }
    /// <summary>Another view of the same texture.</summary>
    public nint Second(string name) { string n = name + "'"; if (named.TryGetValue(n, out var v)) return v; v = next += 16; named[n] = v; looks[v] = looks[named[name]]; return v; } public nint Named(string name, int tw, int th) => T(name, tw, th);
    public void Play(int frames, Action one) { for (int i = 0; i < frames; i++) { one(); if (Watch.SceneSeen) ScenesSeen++; Shown(); } }
    public void Shown() { Watch.Presented(); frame++; drawnOn = 0; }
    public void Resize(int nw, int nh) { Watch.Forget(); named.Clear(); w = nw; h = nh; }
    nint Depth => T("depth", SceneW, SceneH); nint Colour(string n) => T(n, SceneW, SceneH); nint Big(string n) => T(n, w, h);
    public void Scene() { Bind(0, 0, T("shadow", 2048, 2048), "shadow"); Bind(0, 0, Depth, "early depth"); Bind(5, Colour("g0"), Depth, "g-buffer"); Bind(1, Colour("light"), 0, "light"); Bind(1, Colour("light"), Depth, "transparent"); }
    public void Post(string onto = "P") { Bind(1, T("half", SceneW / 2, SceneH / 2), 0, "bloom"); Bind(1, Colour("tone"), 0, "tone"); Bind(1, Big(onto), 0, "final"); }
    public void Copy(string what = "plate copy") => Bind(0, 0, Big("plate depth"), what);
    public void Interface(string onto = "P") { Bind(1, Big(onto), Big("plate depth"), "interface"); Bind(1, T("icon", 256, 256), 0, "small ui"); Bind(1, Big(onto), 0, "windows"); Bind(1, Big("back"), 0, "to the screen"); }
    public void Flat() { Bind(1, Big("P"), 0, "flat interface"); Bind(1, Big("back"), 0, "to the screen"); }
    nint drawnOn; bool whole; public int PaintedOver;
    /// <summary>A pass that paints the whole picture anew.</summary>
    public void Whole(string onto) { whole = true; Bind(1, Big(onto), 0, "whole"); whole = false; }
    public void Corrected() { Scene(); Post("A"); Post("B"); Copy(); Whole("A"); Interface("A"); } public void CorrectedFresh() { Scene(); Post("B"); Copy(); Whole("A"); Interface("A"); } public void CorrectedNoPlates() { Scene(); Post("A"); Post("B"); Whole("A"); Interface("A"); }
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
