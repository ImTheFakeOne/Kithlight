using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
/// <summary>A land full of wild kith: how many there are, where they stand and walk, what they cost, and that nobody is forced into a fight. Run alone with ONLY=crowd.</summary>
static class CrowdTest
{
    static int fail; static void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} crowd: {n} {i}"); if (!ok) fail++; }
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }
    static long T0 => 1790000000;
    sealed class Eye
    {
        public readonly FakeHost H; public readonly KithGame G; public double T; public Action? Each; readonly HashSet<string> known = new(); public int Frames, Popped, Walls, Roofs, Sunk, Touch, OnYou, InRing, Fights, New, OnMost; public float Tightest = 9, Worst, Total; public int WorstWild; public string Said = ""; public readonly HashSet<Doing> Seen = new(); public double Ms, WorstMs; public readonly List<double> Times = new();
        public Eye(uint zone, float x, float z, int level = 60, bool bold = true)
        {
            H = new FakeHost { World = Environment.GetEnvironmentVariable("LAYER") != "0" ? new SoftLayer() : null, Territory = zone, PlayerPos = new(x, FakeHost.H(x, z), z) }; G = new KithGame(H, new Settings { AutoJoin = false, BoldKith = bold, WildKith = 2 }, Directory.CreateTempSubdirectory().FullName, 5) { TimeSource = () => T0 + (long)T }; G.Life.Unlimited = true; G.Enter(); G.Save.Started = true; G.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); /* the story is told already */ G.Save.Add(KithFactory.Create(1, level, 3)); G.Save.Add(KithFactory.Create(4, level, 4)); G.RefreshCompanion();
        }
        public int Bodies => G.Wild.Sum(w => (w.A.Hidden ? 0 : 1) + (w.Pal is { Hidden: false } ? 1 : 0));
        public int Near(float r) => G.Wild.Sum(w => (!w.A.Hidden && Flat(w.A.Pos, H.PlayerPos) <= r ? 1 : 0) + (w.Pal is { Hidden: false } q && Flat(q.Pos, H.PlayerPos) <= r ? 1 : 0));
        bool InView(Vector3 p) => G.Stage.Project(p + new Vector3(0, .6f, 0), out var s) && s.X is > 0 and < 1920 && s.Y is > 0 and < 1080;
        public void Frame(float dt = 1 / 60f)
        {
            T += dt; Frames++; H.PlayerPos = H.PlayerPos with { Y = FakeHost.H(H.PlayerPos.X, H.PlayerPos.Z) }; int was = H.Rays; bool calm = G.Battle is null; var sw = System.Diagnostics.Stopwatch.StartNew(); G.Update(dt); double took = sw.Elapsed.TotalMilliseconds; Ms += took; WorstMs = Math.Max(WorstMs, took); if (Times.Count < 200000) Times.Add(took); if (Environment.GetEnvironmentVariable("SLOW") is not null && took > 2) Console.WriteLine($"  slow: {took:0.0} ms at {T:0.0}, wild {G.Wild.Count}, collections {GC.CollectionCount(0)}/{GC.CollectionCount(1)}/{GC.CollectionCount(2)}, rays {G.Life.Rays}"); H.Down.Clear(); Total += H.Rays - was; Worst = MathF.Max(Worst, H.Rays - was); WorstWild = Math.Max(WorstWild, T > 7 ? G.Life.Rays : 0); if (calm && G.Battle is not null) Fights++; Look(); Each?.Invoke();
        }
        void Look()
        {
            var on = new List<(Actor A, string N)>(); int bodies = 0; foreach (var w in G.Wild)
            {
                Seen.Add(w.Doing); if (known.Add(w.Key)) { New++; if (T > 6 && !w.Key.EndsWith('+') && Flat(w.A.Pos, H.PlayerPos) < 24.5f && InView(w.A.Pos)) { Popped++; Said += $" pop {Flat(w.A.Pos, H.PlayerPos):0}"; } } if (G.Battle?.Wild == w.Spawn) continue;
                foreach (var a in new[] { w.A, w.Pal }) { if (a is null || a.Hidden) continue; bodies++; if (G.Battle is { } b && Flat(a.Pos, b.Centre) < 10.9f && a.Fade > .5f && Frames % 4 == 0) InRing++; /* fliers may pass low over a friend */ if (a.Lean.Y < .3f && w.Doing != Doing.Fly) on.Add((a, $"{GameData.GetSpecies(a.Model).Name} {w.Doing}")); }
            }
            OnMost = Math.Max(OnMost, bodies); if (Frames % 3 != 0) return;
            foreach (var (a, n) in on)
            {
                float r = a.Radius * .7f; for (int k = 0; k < 5; k++) { var p = a.Pos + (k == 4 ? default : new Vector3(MathF.Sin(k * MathF.PI / 2), 0, MathF.Cos(k * MathF.PI / 2)) * r); if (FakeHost.Course && FakeHost.Solids.Any(s => p.X > s.Lo.X && p.X < s.Hi.X && p.Z > s.Lo.Z && p.Z < s.Hi.Z && p.Y + .75f > s.Lo.Y && p.Y + .75f < s.Hi.Y)) { Walls++; if (Said.Length < 300) Said += $" wall {n} {a.Pos:0.0}"; break; } }
                float land = FakeHost.H(a.Pos.X, a.Pos.Z); if (!a.InAir && a.Pos.Y > land + 1.2f) { Roofs++; if (Said.Length < 300) Said += $" high {n} {a.Pos.Y - land:0.0}"; } if (a.Pos.Y < land - .45f) Sunk++;
                if (Flat(a.Pos, H.PlayerPos) < a.Radius && a.Speed > .3f) OnYou++;
            }
            for (int i = 0; i < on.Count; i++) for (int j = 0; j < i; j++) { var (a, n) = on[i]; var (b, m) = on[j]; float gap = Flat(a.Pos, b.Pos) - a.Radius - b.Radius; if (a.Fade < .3f || b.Fade < .3f) continue; Tightest = MathF.Min(Tightest, gap); if (gap < -.12f) { Touch++; if (Said.Length < 300) Said += $" touch {n}/{m} {gap:0.00}"; } }
        }
        public void Wait(float sec) { for (float t = 0; t < sec; t += 1 / 60f) Frame(); }
        public void Go(float x, float z, float speed = 6) { for (int i = 0; i < 60 * 300 && G.Battle is null; i++) { var d = new Vector3(x, 0, z) - H.PlayerPos; d.Y = 0; float l = d.Length(); if (l < .1f) return; d /= l; H.PlayerPos += d * MathF.Min(l, speed / 60); H.PlayerRot = H.CamYaw = MathF.Atan2(d.X, d.Z); Frame(); } }
        public string Faults => $"{Frames} frames: in walls {Walls}, on roofs {Roofs}, sunk {Sunk}, in each other {Touch} (closest {Tightest:0.00}), walking into you {OnYou}, popping up {Popped}, forced fights {Fights}{Said}"; public bool Fine => Walls + Roofs + Sunk + Touch + OnYou + Popped + Fights + InRing == 0;
    }
    static double Hundredth(Eye e, int n) { var l = e.Times.TakeLast(5000).Order().ToList(); return l[l.Count * n / 100]; }
    public static int Run()
    {
        fail = 0; bool course = FakeHost.Course; FakeHost.Course = false; var z = Zones.Get(148, true)!;
        // The busiest and quietest places around, by the same rule the game goes by
        (float X, float Z) Spot(bool busy) { float best = busy ? -9 : 9; var at = (0f, 0f); for (int i = 0; i < 60; i++) for (int j = 0; j < 60; j++) { float sum = 0; for (int a = -3; a <= 3; a++) for (int b = -3; b <= 3; b++) sum += Spawner.Bustle(148, i + a, j + b, T0 / 86400); sum /= 49; if (busy ? sum > best : sum < best) { best = sum; at = ((i + .5f) * Spawner.Nest, (j + .5f) * Spawner.Nest); } } return at; }
        int Around(Eye e) { var l = new List<WildSpawn>(); Spawner.SpawnsNear(148, 0, e.H.PlayerPos.X, e.H.PlayerPos.Z, T0 + (long)e.T, false, WildLife.Far, l); return l.Sum(w => w.Partner is null ? 1 : 2); }
        Eye busy, quiet; { var (x, y) = Spot(true); busy = new Eye(148, x, y); busy.G.Cfg.WildKith = 1; busy.Wait(8); (x, y) = Spot(false); quiet = new Eye(148, x, y); quiet.G.Cfg.WildKith = 1; quiet.Wait(8); int nb = busy.Near(40), nq = quiet.Near(40); Check("a busy place and a quiet one", busy.Bodies is >= 60 and <= 82 && nb >= 8 && nq is >= 2 && nq < nb * .85f, $"within 40 yalms {nb} and {nq}; {busy.Bodies} shown of {Around(busy)} that live within 145, and {quiet.Bodies} of {Around(quiet)}"); busy.G.Cfg.WildKith = 2; busy.Wait(12); }
        // Staying a while among many of them
        {
            var e = busy; e.Total = 0; e.Ms = e.WorstMs = 0; int f0 = e.Frames; e.WorstWild = 0; e.Worst = 0; e.Wait(90); int n = e.Frames - f0; Check("they live: walk, graze, talk, look round and sleep", e.Seen.Contains(Doing.Stroll) && e.Seen.Contains(Doing.Graze) && e.Seen.Contains(Doing.Chat) && e.Seen.Contains(Doing.Sleep), string.Join(", ", e.Seen)); Check("nobody in anybody, under the ground or upon you, in a minute and a half", e.Fine, e.Faults);
            Check("rays of a crowd, standing still", e.WorstWild <= WildLife.RaysPerFrame && e.Total / n * 60 < 110, $"{e.Bodies} kith, {e.Total / n * 60:0} a second, wild kith {e.WorstWild} in the worst frame, everybody {e.Worst:0}; thinking takes {e.Ms / n:0.00} ms a frame, {e.WorstMs:0.0} at worst, {Hundredth(e, 98):0.00} when it looks who is around");
            double Litter() { double sum = 0; for (int i = 0; i < 1200; i++) { e.T += 1 / 60f; long b0 = GC.GetAllocatedBytesForCurrentThread(); e.G.Update(1 / 60f); sum += GC.GetAllocatedBytesForCurrentThread() - b0; } return sum / 1200; } double full = Litter();
            e.G.Cfg.WildKith = 0; e.Wait(20); double less = Litter(); Check("a crowd leaves hardly any garbage", full - less < 250, $"{full:0} bytes a frame for the whole game with {e.OnMost} about, {less:0} with {e.Bodies}"); int few = e.Bodies, fn = e.Near(40); e.G.Cfg.WildKith = 1; e.Wait(20); int usual = e.Bodies, un = e.Near(40); e.G.Cfg.WildKith = 2; e.Wait(20); int mn = e.Near(40); Check("few, normal and many, felt close by", few <= 30 && usual is >= 60 and <= 82 && e.Bodies > 100 && fn < un * .75f && mn >= un * 1.15f, $"{few}, {usual}, {e.Bodies} shown; {fn}, {un}, {mn} within 40 yalms");
        }
        { var (x, y) = Spot(true); var e = new Eye(148, x, y); e.H.World = null; e.G.Life.Unlimited = false; e.Wait(12); Check("with the old painter, only as many as it draws, and it says so", e.Bodies is > 8 and <= 16 && e.G.Life.Held, $"{e.Bodies} about"); }
        // Walking right through, at a run and at a stroll: nothing pops up, nobody makes you fight, however bold
        foreach (float speed in new[] { 6f, 2.4f }) { var (x, y) = Spot(true); var e = new Eye(148, x - 198, y, 4); /* arriving at a run: whoever stands about for a while has it coming */ int bold = 0; e.Each = () => { foreach (var w in e.G.Wild) { if (w.Nature != Nature.Bold) bold++; w.Nature = Nature.Bold; } }; e.Go(x - 150, y); e.Total = 0; int f0 = e.Frames; e.Ms = e.WorstMs = 0; e.WorstWild = 0; e.Go(x + 150, y, speed); int n = e.Frames - f0; Check($"300 yalms at {speed} a second, no forced fight", e.Fine && e.OnMost <= 150 && bold > 100 && e.H.PlayerPos.X > x + 149, $"past {e.New} meetings, {e.OnMost} at most at once, every one of the {bold} made bold; {e.Total / n * 60:0} rays a second, {e.WorstWild} at worst for wild kith, {e.Ms / n:0.00} ms; {e.Faults}"); }
        // Stop beside a bold one, and it does come: once, and then there is peace
        { var (x, y) = Spot(true); var e = new Eye(148, x, y, 4); e.Wait(8); var w = e.G.Wild.Where(q => q.Doing != Doing.Sleep && !q.Aloft).OrderBy(q => Flat(q.A.Pos, e.H.PlayerPos)).First(); w.Nature = Nature.Bold; e.H.PlayerPos = w.A.Pos + new Vector3(6, 0, 0); for (int i = 0; i < 60 * 25 && e.G.Battle is null; i++) e.Frame(); bool met = e.G.Battle is not null; if (met) { typeof(KithGame).GetMethod("Abandon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(e.G, [2]); foreach (var q in e.G.Wild) q.Nature = Nature.Bold; } e.Fights = 0; for (int i = 0; i < 60 * 28; i++) e.Frame(); Check("stand beside a bold one and it runs at you, once", met && e.Fights == 0, $"fight {met}, {e.Fights} more in the next half minute among nothing but bold ones"); }
        // Two players in the same meadow
        {
            var (x, y) = Spot(true); var a = new Eye(148, x, y); var b = new Eye(148, x + 14, y - 9); a.Wait(9); b.Wait(9); var ids = b.G.Wild.ToDictionary(w => w.Key); var near = a.G.Wild.Where(w => Vector2.Distance(new(w.Spawn.X, w.Spawn.Z), new(x + 7, y - 4)) < 34).ToList(); int both = near.Count(w => ids.ContainsKey(w.Key)); bool same = near.All(w => !ids.TryGetValue(w.Key, out var o) || o.Spawn.Kith.Species == w.Spawn.Kith.Species && o.Spawn.Kith.Level == w.Spawn.Kith.Level && Flat(o.A.Home, w.A.Home) < .01f && o.Spawn.Partner?.Species == w.Spawn.Partner?.Species); Check("two players see the same kith in the same places", same && both >= near.Count - 2 && both > 6, $"{both} of the {near.Count} near them both");
        }
        // A battle in the thick of it
        {
            var (x, y) = Spot(true); var e = new Eye(148, x, y, 60, false); e.Wait(8); var w = e.G.Wild.Where(q => !q.Aloft).OrderBy(q => Flat(q.A.Pos, e.H.PlayerPos)).First(); e.H.PlayerPos = w.A.Pos + new Vector3(2.5f, 0, 0); e.Wait(1); int before = e.G.Wild.Count; w = e.G.Wild.OrderBy(q => Flat(q.A.Pos, e.H.PlayerPos)).First(); var group = e.G.Wild.Where(q => q.Spawn.Band == w.Spawn.Band && q != w).Select(q => q.Key).ToList(); typeof(KithGame).GetMethod("StartWild", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(e.G, [w]); e.Wait(1.5f); e.InRing = 0; e.Wait(20); Check("the others keep out of a battle", e.G.Battle is not null && e.InRing == 0, $"{e.InRing} frames with somebody in the ring");
            var b = e.G.Battle!; b.Result = 0; foreach (var f in b.Foes) f.Hp = 0; typeof(KithGame).GetMethod("EndBattle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(e.G, null); e.G.Learning.Clear(); e.Wait(12); Check("the one you beat stays gone, its friends stay", !e.G.Wild.Any(q => q.Key == w.Key) && group.All(k => e.G.Wild.Any(q => q.Key == k)), $"{group.Count} friends, {before} then {e.G.Wild.Count} meetings around");
        }
        // Night: many sleep. Fliers take to the air.
        { var (x, y) = Spot(true); var e = new Eye(148, x, y); e.H.EorzeaHour = 23; e.Wait(9); int asleep = e.G.Wild.Count(w => w.Doing == Doing.Sleep); int up = 0; float top = 0; e.Each = () => { foreach (var w in e.G.Wild) if (w.Aloft) { up++; top = MathF.Max(top, w.A.Lean.Y); } }; e.Wait(60); Check("some sleep at night, and moths circle", asleep > 1 && asleep < e.G.Wild.Count * .8f && up > 60 && top > 2, $"{asleep} of {e.G.Wild.Count} asleep, {up / 3600f:0.0} in the air on average, up to {top:0.0} yalms"); }
        // A town: houses with flat roofs, garden walls and a pit, none of which anybody may be in or upon
        {
            FakeHost.Course = true; int own = FakeHost.Solids.Count; var r = new Random(4); for (int i = 0; i < 90; i++) { float hx = 300 + r.Next(-130, 130), hz = 200 + r.Next(-130, 130), w = 3 + r.NextSingle() * 6, d = 3 + r.NextSingle() * 6, tall = i % 3 == 0 ? 2.4f : 3 + r.NextSingle() * 7; if (i % 4 == 0) { w = .3f; d = 9; } FakeHost.Solids.Add((new(hx - w, -1, hz - d), new(hx + w, tall, hz + d))); }
            bool Clear(float x, float z) => !FakeHost.Solids.Any(s => x > s.Lo.X - 1 && x < s.Hi.X + 1 && z > s.Lo.Z - 1 && z < s.Hi.Z + 1); var e = new Eye(148, 300, 200); float px = 300, pz = 200; while (!Clear(px, pz)) px++; e.H.PlayerPos = new(px, 0, pz); e.Wait(9); int seen = e.Bodies; for (int leg = 0; leg < 8 && e.G.Battle is null; leg++) { float gx, gz; do { gx = 300 + r.Next(-90, 90); gz = 200 + r.Next(-90, 90); } while (!Clear(gx, gz)); e.H.PlayerPos = new(gx, 0, gz); e.Wait(9); seen += e.Bodies; }
            // The player is moved from street to street here, so popping up is not judged: it is a new arrival each time.
            Check("a town of 90 houses: none in walls, none on roofs", e.Walls + e.Roofs + e.Sunk + e.Touch == 0 && seen / 9 > 12, $"{seen / 9} around you on average; {e.Faults}"); FakeHost.Solids.RemoveRange(own, FakeHost.Solids.Count - own);
        }
        FakeHost.Course = course; return fail;
    }
}
