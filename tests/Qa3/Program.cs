// The tester's own look at 0.8.0. "saves": writing on a worker, killed and interrupted. "game": the same through KithGame. "map": zones in quick succession. "files <sqpack> <zone folder> ...": the same with real files, which are not in this repository.
using System.Diagnostics; using System.Numerics; using Kithlight.Core; using Kithlight.Game;
int failed = 0; void Check(string what, bool ok, object? more = null) { Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {what}{(more is null ? "" : "  " + more)}"); if (!ok) failed++; }
string mode = args.Length > 0 ? args[0] : "all"; bool Want(string m) => mode == m || mode == "all"; static string Temp() => Directory.CreateTempSubdirectory("qa3").FullName;
// Everything that counts goes up together, so that a save put together from two moments shows
static void Count(SaveData d, int n) { d.Glimmer = n; d.Items["paper"] = n % Shop.MaxStack; d.BattlesWon = n; if (d.Den.Count > 400) d.Den.RemoveRange(0, 300); var k = KithFactory.Create(1 + n % 30, 5, n); k.Nickname = "n" + n; d.Den.Add(k); d.Done["at"] = n; d.Journey.Counts["c"] = n; }
static string Whole(SaveData d) { int n = d.Glimmer; return d.BattlesWon == n && d.Items.GetValueOrDefault("paper") == n % Shop.MaxStack && (n == 0 || d.Done.GetValueOrDefault("at") == n && d.Den.Count > 0 && d.Den[^1].Nickname == "n" + n) ? "" : $"glimmer {n}, won {d.BattlesWon}, done {d.Done.GetValueOrDefault("at")}, last {d.Den.LastOrDefault()?.Nickname}"; }
if (mode == "victim")
{
    // Writes until somebody kills it. Says a number only once Now has promised that it is on disk
    var d = SaveStore.Load(args[1]); var w = new SaveWriter(args[1]); for (int n = d.Glimmer + 1; ; n++) { Count(d, n); if (n % 7 == 0) { if (w.Now(d)) { Console.WriteLine(n); Console.Out.Flush(); } } else w.Later(d); if (n % 5 == 0) Thread.Sleep(1); }
}
if (Want("saves"))
{
    string path = Path.Combine(Temp(), "saves", "a.json"); var d = SaveStore.Load(path); using (var w = new SaveWriter(path))
    {
        d.Add(KithFactory.Create(1, 5, 1)); /* or the first one in the den is moved into the empty team */ Count(d, 1); w.Now(d); bool stop = false; int seen = 0, back = 0, torn = 0, reads = 0; string odd = ""; var reader = Task.Run(() => { while (!Volatile.Read(ref stop)) { byte[] b; try { b = File.ReadAllBytes(path); } catch (IOException) { continue; } string copy = Path.Combine(Temp(), "x.json"); File.WriteAllBytes(copy, b); var r = SaveStore.Load(copy); Directory.Delete(Path.GetDirectoryName(copy)!, true); reads++; if (r.Note != "") torn++; if (r.Glimmer < seen) back++; seen = Math.Max(seen, r.Glimmer); var wrong = Whole(r); if (wrong != "") odd = wrong; } });
        var q = new Random(3); int late = 0; var t = Stopwatch.StartNew(); var took = new List<double>(); int n = 1; while (t.Elapsed.TotalSeconds < 12) { Count(d, ++n); var one = Stopwatch.StartNew(); if (q.Next(12) == 0) { w.Now(d); var b = File.ReadAllBytes(path); string s = System.Text.Encoding.UTF8.GetString(b); if (!s.Contains($"\"Glimmer\":{n},")) late++; } else { w.Later(d); took.Add(one.Elapsed.TotalMilliseconds); } if (q.Next(3) == 0) Thread.Sleep(q.Next(3)); }
        w.Later(d); w.Dispose(); stop = true; reader.Wait(); var last = SaveStore.Load(path); Check("never torn, never back, never mixed while the game goes on", torn == 0 && back == 0 && odd == "", $"{n} changes, {reads} reads, torn {torn}, back {back}, {odd}"); Check("Now is on disk when it returns", late == 0, late); Check("the last one wins", last.Glimmer == n && last.Note == "", $"{last.Glimmer} of {n}"); took.Sort(); Check("handing over is quick", took[took.Count / 2] < 1, $"{took[took.Count / 2]:F3} ms in the middle, {took[^1]:F1} at worst");
    }
}
if (Want("kill"))
{
    string path = Path.Combine(Temp(), "saves", "k.json"); int promised = 0, bad = 0, notes = 0; var q = new Random(5); string odd = ""; for (int i = 0; i < 25; i++)
    {
        using var p = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, ["victim", path]) { RedirectStandardOutput = true })!; var said = Task.Run(() => { int m = 0; while (p.StandardOutput.ReadLine() is { } l) if (int.TryParse(l, out int v)) m = v; return m; }); Thread.Sleep(350 + q.Next(300)); p.Kill(); p.WaitForExit(); promised = Math.Max(promised, said.Result);
        var d = SaveStore.Load(path); if (d.Note != "") notes++; if (d.Glimmer < promised || Whole(d) != "") { bad++; odd = $"{d.Glimmer} of {promised} {Whole(d)}"; }
    }
    Check("killed 25 times in the middle: nothing promised is lost", bad == 0 && promised > 100, $"up to {promised}, {notes} from a copy, {odd}");
}
if (Want("full") && Environment.GetEnvironmentVariable("SMALL") is { } small)
{
    // SMALL: a folder on a disk with next to no room
    string path = Path.Combine(small, "saves", "f.json"); var d = SaveStore.Load(path); var w = new SaveWriter(path); int good = 0, n = 0; string? said = null; while (n < 400) { n++; d.Glimmer = d.BattlesWon = n; for (int i = 0; i < 4; i++) d.Den.Add(KithFactory.Create(3, 5, n * 4 + i)); if (w.Now(d)) good = n; else { said = w.Problem; break; } }
    Check("a full disk is noticed", said is not null, $"after {good}: {said}"); var r = SaveStore.Load(path); Check("and the last good save still stands", r.Glimmer == good && r.Note == "", $"{r.Glimmer} of {good} {r.Note}"); foreach (var f in Directory.GetFiles(small, "*", SearchOption.AllDirectories)) Console.WriteLine($"     {Path.GetFileName(f)} {new FileInfo(f).Length}");
    w.Later(d); for (int i = 0; i < 200 && w.Busy; i++) Thread.Sleep(10); Check("on a worker too", w.Problem is not null && !w.Busy, w.Problem); d.Den.Clear(); Check("room again: it goes on", w.Now(d) && w.Problem is null && SaveStore.Load(path).Glimmer == n);
}
if (Want("game"))
{
    string dir = Temp(); var h = new FakeHost { Live = true, PlayerPos = new(10, FakeHost.H(10, 10), 10) }; KithGame New() => new(h, new Settings { AutoJoin = false, BoldKith = false }, dir, 1); var g = New(); void Go(Func<bool> until) { for (int i = 0; i < 2000 && !until(); i++) { g.Update(1 / 60f); Thread.Sleep(1); } }
    g.Enter(); Go(() => g.Active); Check("begins on a worker", g.Active); g.Save.Started = true; g.Save.Add(KithFactory.Create(1, 15, 1)); g.Touch(); int lost = 0; var q = new Random(2); for (int i = 0; i < 60; i++)
    {
        // A save on its way, a change after it, and then out: logged out, switched off or unloaded. Straight back in
        int v = 1000 + i; for (int k = 0; k < q.Next(1, 30); k++) { g.Save.Glimmer = v - 1; g.Touch(); g.Update(1 / 60f); } typeof(KithGame).GetMethod("Flush", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(g, [false]); g.Save.Glimmer = v; g.Touch(); switch (i % 4) { case 0: g.Leave(); break; case 1: h.Ready = false; g.Update(1 / 60f); h.Ready = true; break; case 2: g.Dispose(); g = New(); break; default: g.Toggle(); break; }
        if (i % 5 == 0) { g.Enter(); g.Toggle(); /* changed their mind while it was read */ } if (i % 7 == 0) { g.Enter(); h.Name = "Somebody Else"; for (int k = 0; k < 30; k++) { g.Update(1 / 60f); Thread.Sleep(1); } if (g.Active) lost += 100; h.Name = "Test Keeper"; }
        g.Enter(); Go(() => g.Active); if (g.Save.Glimmer != v) lost++;
    }
    Check("in and out 60 times, nothing lost", lost == 0, lost);
    // Something breaks inside a battle's end: is what was played still written?
    g.Save.Glimmer = 7777; g.Touch(); g.Battle = (Battle)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Battle)); string threw = ""; try { g.Dispose(); } catch (Exception e) { threw = e.GetType().Name; } g = New(); g.Enter(); Go(() => g.Active); Check("leaving with a battle that can't be ended still writes the save", g.Save.Glimmer == 7777, $"{g.Save.Glimmer}, leaving threw {threw}"); g.Dispose();
}
if (Want("old")) foreach (var f in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "saves"), "0.*.json"))
{
    // Written by those versions themselves. Opened, handed to the worker, opened again: every kith as it was, and every field still there
    string path = Path.Combine(Temp(), "saves", "o.json"), v = Path.GetFileNameWithoutExtension(f); Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.Copy(f, path); var was = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(f)).RootElement; var d = SaveStore.Load(path); var w = new SaveWriter(path); w.Later(d); w.Dispose(); var now = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(path)).RootElement; var gone = new List<string>();
    void Same(System.Text.Json.JsonElement a, System.Text.Json.JsonElement b, string at) { if (a.ValueKind == System.Text.Json.JsonValueKind.Object) { foreach (var p in a.EnumerateObject()) if (!b.TryGetProperty(p.Name, out var q)) gone.Add(at + p.Name); else Same(p.Value, q, at + p.Name + "."); } else if (a.ValueKind == System.Text.Json.JsonValueKind.Array) { if (a.GetArrayLength() != b.GetArrayLength()) gone.Add(at + "length"); else for (int i = 0; i < a.GetArrayLength(); i++) Same(a[i], b[i], at + i + "."); } else if (a.GetRawText() != b.GetRawText() && at is not ("Version." or "Needs.")) gone.Add($"{at} {a} now {b}"); }
    Same(was, now, ""); Check($"a save of {v}", d.Note == "" && d.Team.Count == 6 && d.Den.Count == 34 && d.Trades.Open.Count == 1 && File.Exists(path + ".bak"), gone.Count == 0 ? "nothing different" : "different: " + string.Join(", ", gone.Take(12))); if (gone.Count > 0) failed++;
}
if (Want("soak"))
{
    // Two hours of play at 30 pictures a second, in a hurry: walking on and on, and every three minutes another zone
    var map = new MeadowMap(new MadeUp()); var h = new FakeHost { Live = true, PlayerPos = new(10, FakeHost.H(10, 10), 10), Meadow = map, MeadowLand = true }; var g = new KithGame(h, new Settings { AutoJoin = false, BoldKith = false }, Temp(), 1); g.Enter(); while (!g.Active) { g.Update(0); Thread.Sleep(1); } g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3]); g.Save.Add(KithFactory.Create(1, 15, 1)); g.RefreshCompanion(); uint[] zones = [148, 134, 397, 135, 152, 401];
    var mem = new List<long>(); long made = 0, frames = 0; double worst = 0; for (int part = 0; part < 40; part++)
    {
        h.Territory = zones[part % zones.Length]; for (int i = 0; i < 500 && !g.Settled(); i++) { g.Update(0); Thread.Sleep(1); } long a0 = GC.GetAllocatedBytesForCurrentThread(); for (int f = 0; f < 5400; f++) { h.PlayerPos += new Vector3(.2f * MathF.Cos(part), 0, .2f * MathF.Sin(part)); h.PlayerPos = h.PlayerPos with { Y = FakeHost.H(h.PlayerPos.X, h.PlayerPos.Z) }; var t = Stopwatch.GetTimestamp(); g.Update(1 / 30f); if (f % 30 == 0 && h.Grown is { } from) for (int x = -3; x <= 3; x++) for (int z = -3; z <= 3; z++) from.Tile((int)MathF.Floor(h.PlayerPos.X / 32) + x, (int)MathF.Floor(h.PlayerPos.Z / 32) + z); worst = Math.Max(worst, Stopwatch.GetElapsedTime(t).TotalMilliseconds); frames++; } made += GC.GetAllocatedBytesForCurrentThread() - a0; GC.Collect(); mem.Add(GC.GetTotalMemory(true));
    }
    double early = mem.Skip(12).Take(6).Average() / 1048576, last = mem.TakeLast(6).Average() / 1048576; Check("two hours of walking and zones: nothing grows", last < early * 1.1 + 5, $"{early:F1} MB after an hour's third, {last:F1} MB at the end, {made / 1024.0 / frames:F2} KB made a frame, worst tick {worst:F1} ms"); g.Dispose(); map.Dispose();
}
if (Want("hop"))
{
    // Teleports faster than anything can be laid out, loading screens, logging out and in, and switching on and off in between
    string dir = Temp(); var map = new MeadowMap(new MadeUp()); var h = new FakeHost { Live = true, PlayerPos = new(10, FakeHost.H(10, 10), 10), Meadow = map, MeadowLand = true }; var g = new KithGame(h, new Settings { AutoJoin = false, BoldKith = false }, dir, 1); var q = new Random(4); int threw = 0, most = 0, runs = 0; string why = ""; uint[] zones = [148, 134, 397, 135, 152, 401, 129, 0, 9999];
    for (int i = 0; i < 30000; i++)
    {
        try { if (q.Next(9) == 0) h.Territory = zones[q.Next(zones.Length)]; if (q.Next(60) == 0) h.Ready = !h.Ready; if (q.Next(12) == 0) h.MeadowLand = !h.MeadowLand; if (q.Next(50) == 0) g.Toggle(); if (!g.Active && q.Next(4) == 0) g.Enter(); if (g.Active && !g.Save.Started) { g.Save.Started = true; g.Save.Add(KithFactory.Create(1, 15, 1)); g.RefreshCompanion(); } h.PlayerPos = new(q.Next(-500, 500), 2, q.Next(-500, 500)); g.Touch(); g.Update(q.Next(5) == 0 ? .1f : 1 / 60f); if (h.Grown is { } from) from.Tile(q.Next(-3, 3), q.Next(-3, 3)); if (g.Active) runs++; if (i % 50 == 0) Thread.Sleep(1); most = Math.Max(most, ThreadPool.ThreadCount); } catch (Exception e) { threw++; why = e.ToString(); }
    }
    bool off = true; h.Ready = true; if (g.Active) g.Leave(); off = h.Grown is null; var t = Stopwatch.StartNew(); g.Dispose(); map.Dispose(); Check("zones, loading screens and switching, all at random", threw == 0 && off, $"{runs} frames played, {threw} threw, {most} pool threads, closed in {t.ElapsedMilliseconds} ms {(off ? "" : "the meadow was left on")} {why}");
}
if (mode == "small") foreach (var s in GameData.AllSpecies.Where(s => s.HeightYalms < .8f).OrderBy(s => s.HeightYalms)) Console.WriteLine($"     {s.Name} {s.HeightYalms:F2}");
if (Want("map")) Hop(new MadeUp(), [1, 2, 3], 300);
if (mode == "files")
{
    var data = new Lumina.GameData(args[1], new Lumina.LuminaOptions { PanicOnSheetChecksumMismatch = false }); var zones = args[2..]; var files = new GameFiles(data, t => t > 0 && t <= zones.Length ? zones[t - 1] + "/level/x" : null); var paths = new System.Collections.Concurrent.ConcurrentDictionary<string, int>(); static int Sum(byte[] b) { var h = new HashCode(); h.AddBytes(b); return h.ToHashCode(); }
    var note = new Noting(files, (p, b) => { if (b is not null) paths.TryAdd(p, Sum(b)); }); for (uint z = 1; z <= zones.Length; z++) { var t = Stopwatch.StartNew(); long before = GC.GetTotalAllocatedBytes(); var l = MeadowLand.Open(note, files.Zone(z)!, () => false)!; Console.WriteLine($"     zone {z}: open {t.ElapsedMilliseconds} ms, {(GC.GetTotalAllocatedBytes() - before) >> 20} MB made, {paths.Count} files"); }
    // Lumina from several threads, as Dalamud and other plugins use the same one beside us
    var all = paths.ToArray(); int wrong = 0, read = 0; string first = ""; var at = Stopwatch.StartNew(); var threads = Enumerable.Range(0, 4).Select(i => new Thread(() => { var q = new Random(i); while (at.Elapsed.TotalSeconds < 12) { var (p, s) = all[q.Next(all.Length)]; try { var f = data.GetFile<Lumina.Data.FileResource>(p); Interlocked.Increment(ref read); if (f is null || Sum(f.Data) != s) { Interlocked.Increment(ref wrong); first = p; } } catch (Exception e) { Interlocked.Increment(ref wrong); first = e.ToString(); } } })).ToArray(); foreach (var t in threads) t.Start(); foreach (var t in threads) t.Join(); Check("Lumina from four threads gives the same bytes", wrong == 0, $"{read} reads, {wrong} wrong {first}");
    Hop(files, [.. Enumerable.Range(1, zones.Length).Select(i => (uint)i)], 60, 25);
    // Damaged real files
    var rnd = new Random(9); double slow = 0; int threw = 0, runs = 0; string why = ""; long most = 0; var clock = Stopwatch.StartNew(); while (clock.Elapsed.TotalSeconds < 60) { int seed = rnd.Next(); string kind = new[] { ".pcb", ".lgb", ".mdl", ".tera", ".gzd", ".ggd", ".mtrl", ".sgb" }[runs % 8]; var bad = new Spoiling(files, kind, seed); var t = Stopwatch.StartNew(); long was = GC.GetTotalAllocatedBytes(); try { if (MeadowLand.Open(bad, files.Zone((uint)(runs % zones.Length + 1))!, () => t.Elapsed.TotalSeconds > 20) is { } l) for (int i = 0; i < 4; i++) l.Make(rnd.Next(-20, 25), rnd.Next(-10, 15)); } catch (Exception e) { threw++; why = kind + " " + e; } runs++; if (t.Elapsed.TotalMilliseconds > slow) { slow = t.Elapsed.TotalMilliseconds; why += $" slowest {kind}"; } most = Math.Max(most, GC.GetTotalAllocatedBytes() - was); }
    Check("damaged files", threw == 0, $"{runs} runs, {threw} threw, slowest {slow:F0} ms, most {most >> 20} MB, {why}");
}
void Hop(IGameFiles files, uint[] zones, int times, int stay = 3)
{
    var map = new MeadowMap(files); var ground = new MeadowGround(map); var q = new Random(1); GC.Collect(); long first = 0; var proc = Process.GetCurrentProcess(); int handles = 0, got = 0; double ask = 0; for (int i = 0; i < times; i++)
    {
        ground.Territory = zones[i % zones.Length]; Vector3 you = new(q.Next(-600, 700), 10, q.Next(-300, 400)); map.Near = you; for (int f = 0; f < (i % 4 == 3 ? stay * 12 : q.Next(stay)); f++) { you.X += 2; map.Near = you; var t = Stopwatch.GetTimestamp(); for (int x = -7; x <= 7; x++) for (int z = -7; z <= 7; z++) if (ground.Tile((int)MathF.Floor(you.X / 32) + x, (int)MathF.Floor(you.Z / 32) + z) is not null) got++; ground.Look(you, i, 3, (Vector3 a, float d, out Vector3 p) => { p = a; return false; }); ask = Math.Max(ask, Stopwatch.GetElapsedTime(t).TotalMilliseconds); Thread.Sleep(2); }
        if (i == times / 3) { GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); first = GC.GetTotalMemory(true); proc.Refresh(); handles = proc.HandleCount; }
    }
    GC.Collect(); GC.WaitForPendingFinalizers(); long end = GC.GetTotalMemory(true); proc.Refresh(); Check("zones in quick succession don't pile up", end < first + (60 << 20), $"{first >> 20} MB then {end >> 20} MB, handles {handles} then {proc.HandleCount}, {got} squares had, asking took {ask:F1} ms at worst, trouble {map.Trouble ?? "none"}");
    // Unloaded at any moment
    double longest = 0; map.Dispose(); for (int i = 0; i < 12; i++) { var m = new MeadowMap(files); m.Territory = zones[i % zones.Length]; for (int k = 0; k < 50; k++) m.Tile(k % 7 + 12, k / 7 + 3); Thread.Sleep(i * 120); var t = Stopwatch.StartNew(); m.Dispose(); longest = Math.Max(longest, t.Elapsed.TotalMilliseconds); } Check("unloading waits for it only a moment", longest < 250, $"{longest:F0} ms at worst");
}
Console.WriteLine(failed == 0 ? "all well" : failed + " failed"); return failed;

static class Peek { static readonly System.Reflection.PropertyInfo P = typeof(KithGame).GetProperty("Settled", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!; public static bool Settled(this KithGame g) => (bool)P.GetValue(g)!; }
sealed class Noting(IGameFiles f, Action<string, byte[]?> seen) : IGameFiles { public string? Zone(uint t) => f.Zone(t); public byte[]? File(string p) { var b = f.File(p); seen(p, b); return b; } }
sealed class Spoiling(IGameFiles f, string kind, int seed) : IGameFiles
{
    readonly Random q = new(seed); public string? Zone(uint t) => f.Zone(t);
    public byte[]? File(string p) { var b = f.File(p); if (b is null || !p.EndsWith(kind) || b.Length < 16) return b; b = (byte[])b.Clone(); int how = q.Next(4); if (how == 0) return b[..q.Next(b.Length)]; int n = q.Next(1, 30), within = how == 1 ? Math.Min(b.Length, 400) : b.Length; for (int i = 0; i < n; i++) b[q.Next(within)] = how == 3 ? (byte)255 : (byte)q.Next(256); return b; }
}
