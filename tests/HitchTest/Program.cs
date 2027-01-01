using System.Diagnostics; using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Game;
// How long Kithlight keeps the game's thread, tick by tick, in a process that has never run it before: the plugin loads, a Keeper switches on, and travels.
// Everything is compiled and set up for the first time here, as it is on a player's PC, so this has to be a process of its own, and its first part can only be measured once.
unsafe
{
    // Time this thread really worked: the machine is shared, and a neighbour's work is no hitch of ours
    static double Cpu() { long* t = stackalloc long[2]; return OperatingSystem.IsLinux() && clock_gettime(3, t) == 0 ? t[0] * 1e3 + t[1] / 1e6 : Stopwatch.GetTimestamp() * 1e3 / Stopwatch.Frequency; } [System.Runtime.InteropServices.DllImport("libc")] static extern int clock_gettime(int clock, long* t);
    double budget = double.TryParse(Environment.GetEnvironmentVariable("BUDGET"), out var b0) ? b0 : 4, usual = 2; int fail = 0; void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) fail++; }
    ImGui.CreateContext(); var io = ImGui.GetIO(); io.IniFilename = null; io.DisplaySize = new(3440, 1440); io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset; const string ttf = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"; ImFontPtr[] fonts = [io.Fonts.AddFontFromFileTTF(ttf, 20), io.Fonts.AddFontFromFileTTF(ttf, 32), io.Fonts.AddFontFromFileTTF(ttf, 54)]; io.Fonts.Build();
    ImGui.NewFrame(); ImGui.Render(); string dir = Directory.CreateTempSubdirectory().FullName; double T(Action a) { double c = Cpu(); a(); return Cpu() - c; }
    using var map = new MeadowMap(new Everywhere()); var h = new FakeHost { Meadow = map, MeadowLand = true, Live = true, Territory = 134, World = new SoftLayer(), Fonts = fonts, Size = new(3440, 1440), PlayerPos = new(0, FakeHost.H(0, 0), 0) }; KithGame g = null!;
    double load = T(() => g = new KithGame(h, new Settings { AutoJoin = false }, dir, 3) { TimeSource = () => 1790000000 }); long freshAt = Stopwatch.GetTimestamp();
    double longest = 0, pause = 0; int was = 0; var paused = GC.GetTotalPauseDuration(); long squares = 0; var all = new List<(double Tick, double Draw, string When)>(); string when = ""; int inPhase = 0;
    void Frame()
    {
        h.PlayerPos = h.PlayerPos with { Y = FakeHost.H(h.PlayerPos.X, h.PlayerPos.Z) }; io.DeltaTime = 1 / 60f; ImGui.NewFrame(); double c0 = Cpu(); var w = Stopwatch.StartNew(); g.Update(1 / 60f); double wall = w.Elapsed.TotalMilliseconds, c1 = Cpu(), tick = c1 - c0; longest = Math.Max(longest, wall); g.Draw(); double draw = Cpu() - c1; ImGui.Render(); h.Down.Clear(); pause = Math.Max(pause, (GC.GetTotalPauseDuration() - paused).TotalMilliseconds); if (Environment.GetEnvironmentVariable("GC") == "1" && GC.CollectionCount(0) != was) { was = GC.CollectionCount(0); var m = GC.GetGCMemoryInfo(GCKind.Any); Console.WriteLine($"   collection {m.Index}, generation {m.Generation}, {(m.Concurrent ? "beside us" : "all stand still")}, {string.Join(" + ", m.PauseDurations.ToArray().Select(p => $"{p.TotalMilliseconds:0.0}"))} ms, heap {m.HeapSizeBytes / 1e6:0} MB, promoted {m.PromotedBytes / 1e6:0}: {when} {inPhase}, tick {tick:0.0}"); } paused = GC.GetTotalPauseDuration();
        // What the painter does, on FFXIV's drawing thread
        if (h.Grown is { } land) { map.Near = h.PlayerPos; int ex = (int)MathF.Floor(h.PlayerPos.X / 32), ez = (int)MathF.Floor(h.PlayerPos.Z / 32); for (int x = -4; x <= 4; x++) for (int z = -4; z <= 4; z++) if (land.Tile(ex + x, ez + z) is not null) squares++; } all.Add((tick, draw, $"{when} {inPhase++}")); _ = g.Wilds.News(); double left = 1000 / 60.0 - tick - draw; if (left > 0) Thread.Sleep((int)left);
    }
    void Phase(string name, int frames, Action? first = null, float walk = 0) { when = name; inPhase = 0; if (first is not null) all.Add((T(first), 0, name + ", the press itself")); for (int i = 0; i < frames; i++) { h.PlayerPos += new Vector3(walk / 60, 0, 0); Frame(); } }
    // The character screen and the way in take longer than this on any PC
    Phase("switched off", 180); double wait = Stopwatch.GetElapsedTime(freshAt).TotalSeconds;
    Phase("switching on", 60, () => { g.Enter(); });
    Check("it is on within a second", g.Active); Phase("the story begins", 20, () => { g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); g.Save.Add(KithFactory.Create(1, 30, 3)); g.Save.Add(KithFactory.Create(4, 30, 4)); g.RefreshCompanion(); g.Talk = null; });
    Phase("looking round in 134", 240); Phase("walking in 134", 300, null, 6);
    foreach (uint z in new uint[] { 148, 135, 397, 612, 813, 956, 1187 }) { Phase($"entering {z}", 90, () => { h.Territory = z; h.PlayerPos = new(100, 0, 100); }); Phase($"walking in {z}", 90, null, 9); }
    // Somebody who has played for weeks: a full den, written and read again
    var luck = new Random(4); for (int i = 0; i < 240; i++) g.Save.Den.Add(KithFactory.Create(1 + luck.Next(GameData.AllSpecies.Count), 5 + luck.Next(60), i)); g.Touch(); Phase("a full den is saved", 1500 / 2, () => { h.Territory = 134; h.PlayerPos = new(0, 0, 0); });
    double off = T(() => g.Leave()); Phase("switched off again", 30); Phase("switching on with a full den", 120, () => { g.Enter(); }); Check("the den is there again", g.Active && g.Save.Den.Count == 240, $"{g.Save.Den.Count}, switching off took {off:0.0} ms");
    // ---
    Console.WriteLine($"rehearsed {Kithlight.Rehearsal.Methods} methods in {Kithlight.Rehearsal.Seconds:0.0} s"); Check("the rehearsal was played to its end", Kithlight.Rehearsal.Done && Kithlight.Rehearsal.Trouble == "", Kithlight.Rehearsal.Trouble); g.Dispose();
    var worst = all.OrderByDescending(x => x.Tick).Take(12).ToList(); Console.WriteLine($"the plugin loads: {load:0.0} ms, {wait:0.0} s before switching on"); foreach (var x in worst) Console.WriteLine($"  tick {x.Tick,7:0.00} ms  {x.When}"); foreach (var x in all.OrderByDescending(x => x.Draw).Take(6)) Console.WriteLine($"  draw {x.Draw,7:0.00} ms  {x.When}");
    var s = all.Select(x => x.Tick).Order().ToArray(); Console.WriteLine($"{s.Length} ticks: half under {s[s.Length / 2]:0.00} ms, 99 of 100 under {s[s.Length * 99 / 100]:0.00} ms, worst {s[^1]:0.0} ms (on the clock {longest:0.0})");
    Console.WriteLine($"{GC.CollectionCount(0)} collections, {GC.CollectionCount(2)} of them full, the longest pause in a frame {pause:0.0} ms, {GC.GetTotalAllocatedBytes() / 1e6:0} MB allocated"); Check("a meadow was running all the while", squares > 20000 && map.Trouble is null, $"{squares} squares handed out, {g.Greens.Ground?.Rays} rays {map.Trouble}");
    Check($"no tick over {budget} ms", s[^1] <= budget, $"{s.Count(x => x > budget)} are"); Check($"no drawing over {budget} ms", all.Max(x => x.Draw) <= budget, $"{all.Count(x => x.Draw > budget)} are"); Check($"99 of 100 under {usual} ms", s[s.Length * 99 / 100] <= usual);
    Console.WriteLine(fail == 0 ? "ALL PASS" : $"{fail} FAILED"); return fail;
}

/// <summary>The made-up zone, whatever land is asked for.</summary>
sealed class Everywhere : IGameFiles { readonly MadeUp made = new(); public string? Zone(uint t) => MadeUp.Root; public byte[]? File(string path) => made.File(path); }
