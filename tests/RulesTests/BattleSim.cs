using System.Diagnostics;
using Kithlight.Core;

/// <summary>Plays battles by the thousand to see how even the game is.</summary>
static class BattleSim
{
    public static readonly List<Species> Grown = GameData.AllSpecies.Where(s => s.EvolvesTo == 0 && s.Rarity != Rarity.Mythic).ToList();
    /// <summary>Young kith met before level 16 or so.</summary>
    public static readonly List<Species> Young = GameData.AllSpecies.Where(s => s.Stage == 1 && s.EvolvesTo != 0 && s.WildFrom < 40).ToList();
    public static readonly List<Species> Middle = GameData.AllSpecies.Where(s => s.EvolvesTo != 0 && (s.Stage == 2 || s.WildFrom >= 40)).ToList();
    /// <summary>What a team of the first lands looks like at this level.</summary>
    public static List<Species> At(int level) => GameData.AllSpecies.Where(s => s.Rarity != Rarity.Mythic && s.WildFrom <= Math.Max(5, level) && GameData.HomeOf(s.No) == Expansion.Realm && GameData.AllSpecies.All(p => p.EvolvesTo != s.No)).Select(s => GameData.GetSpecies(Spawner.Grow(s.No, level))).Distinct().ToList();
    public static Kith New(Species s, int level, ref Rng r) => KithFactory.Create(s.No, level, (int)(r.Next() >> 34));
    public static List<Kith> Team(List<Species> pool, int level, int size, ref Rng r) { var l = new List<Kith>(); while (l.Count < size) { var s = pool[r.Int(pool.Count)]; if (l.All(k => k.Species != s.No)) l.Add(New(s, level, ref r)); } return l; }
    public sealed record Outcome(int Result, int Turns, BattleEngine Game);
    public static Outcome Play(BattleEngine g, Action<BattleEngine, BattleEvent>? see = null, Action<BattleEngine, BattleAction?[], BattleAction?[]>? choose = null)
    {
        foreach (var e in g.Start()) see?.Invoke(g, e); int guard = 0; while (!g.Over && guard++ < 700) { var a = g.ChooseAi(0); var b = g.ChooseAi(1); choose?.Invoke(g, a, b); foreach (var e in g.Resolve(a, b)) see?.Invoke(g, e); } return new(g.Over ? g.Result : -1, g.Turn, g);
    }
    /// <summary>Percent won by side 0, leaving out draws.</summary>
    public static (double Win, double Draw, double Turns) Rate(int n, Func<int, BattleEngine> make) { int w = 0, l = 0, d = 0; long t = 0; Parallel.For(0, n, i => { var o = Play(make(i)); if (o.Result is 0 or 3) Interlocked.Increment(ref w); else if (o.Result == 1) Interlocked.Increment(ref l); else Interlocked.Increment(ref d); Interlocked.Add(ref t, o.Turns); }); return (100.0 * w / Math.Max(1, w + l), 100.0 * d / n, t / (double)n); }

    public delegate List<Kith> Picker(List<Species> pool, int level, int size, ref Rng r);
    /// <summary>How often a normal side beats one with a handicap, when both have teams from the same bag.</summary>
    public static double Versus(int n, Picker pick, Action<BattleEngine> hinder) => Rate(n, i => { var r = new Rng(Rng.Hash(i / 2, 58)); var a = pick(Grown, 50, 3, ref r); var b = pick(Grown, 50, 3, ref r); var g = i % 2 == 0 ? new BattleEngine(a, b, false, i) { Expert = true } : new BattleEngine(b, a, false, i) { Expert = true }; hinder(g); return g; }).Win;
    static IEnumerable<string> Lifted(Kith a, Kith b, bool any) { var s = GameData.GetSpecies(b.Species); return (any ? KithFactory.KnowableMoves(a) : a.Moves).Where(m => GameData.GetMove(m).TeamUp is { } t && (t.With == s.Primary || t.With == s.Secondary)); }
    /// <summary>A team built around a team-up: one of the first two knows a move the other lifts, and brings it.</summary>
    public static List<Kith> Built(List<Species> pool, int level, int size, ref Rng r) { while (true) { var l = Team(pool, level, size, ref r); bool any = false; foreach (var (a, b) in new[] { (l[0], l[1]), (l[1], l[0]) }) { if (Lifted(a, b, false).Any()) { any = true; continue; } if (Lifted(a, b, true).FirstOrDefault() is not { } m) continue; any = true; int at = a.Moves.FindLastIndex(k => GameData.GetMove(k).Kind != MoveKind.Support && GameData.GetMove(k).Hold > 0); a.Moves[at < 0 ? a.Moves.Count - 1 : at] = m; } if (any) return l; } }
    /// <summary>A team where nobody lifts anybody.</summary>
    public static List<Kith> Mixed(List<Species> pool, int level, int size, ref Rng r) { while (true) { var l = Team(pool, level, size, ref r); if (l.All(a => l.All(b => a == b || !Lifted(a, b, false).Any()))) return l; } }
    public static double BuiltVMixed(int n) => Rate(n, i => { var r = new Rng(Rng.Hash(i, 68)); var a = Built(Grown, 50, 3, ref r); var b = Mixed(Grown, 50, 3, ref r); return new BattleEngine(a, b, false, i) { Expert = true }; }).Win;
    /// <summary>The percent of moves used that a partner lifts, with random teams.</summary>
    public static double HowOften(int n) { var f = Field(Grown, 50, 3, n, 12); return 100.0 * f.Events.GetValueOrDefault(EventKind.TeamUp) / f.Events[EventKind.Use]; }

    public sealed class Tally { public double Won, Seen; public double Rate => 100 * Won / Math.Max(1, Seen); public void Add(bool w) { Won += w ? 1 : 0; Seen++; } }
    public sealed class Report
    {
        public readonly Dictionary<int, Tally> Species = new(); public readonly Dictionary<Element, Tally> Elements = new(); public readonly Dictionary<bool, Tally> Kinds = new(); public readonly Dictionary<string, (double Ready, double Used)> Moves = new();
        public readonly List<int> Turns = new(); public int First, Second, Draws; public readonly Dictionary<EventKind, int> Events = new(); public double Even => 100.0 * First / Math.Max(1, First + Second); public double DrawRate => 100.0 * Draws / Turns.Count; public double Mean => Turns.Average(); public int At(double p) => Turns.Order().ElementAt((int)(p * (Turns.Count - 1)));
    }
    /// <summary>Random teams at one level, both sides at their best.</summary>
    public static Report Field(List<Species> pool, int level, int size, int n, int seed)
    {
        var rep = new Report(); Parallel.For(0, n, i =>
        {
            var r = new Rng(Rng.Hash(seed, i)); var a = Team(pool, level, size, ref r); var b = Team(pool, level, size, ref r); var used = new List<(string K, double Ready, double Used)>(); var ev = new Dictionary<EventKind, int>();
            var o = Play(new BattleEngine(a, b, false, i) { Expert = true }, (_, e) => ev[e.Kind] = ev.GetValueOrDefault(e.Kind) + 1, (g, x, y) => { for (int s = 0; s < 2; s++) for (int q = 0; q < 2; q++) { var act = (s == 0 ? x : y)[q]; if (act is null || g.View(s, q) is not { } v || v.Spent) continue; var k = g.Active(s, q)!; int open = 0; for (int m = 0; m < k.Moves.Count; m++) if (v.Holds![m] == 0) open++; for (int m = 0; m < k.Moves.Count; m++) if (v.Holds![m] == 0) used.Add((k.Moves[m], 1.0 / open, act.Type == ActionType.Move && act.Index == m ? 1 : 0)); } });
            lock (rep)
            {
                rep.Turns.Add(o.Turns); if (o.Result == 0) rep.First++; else if (o.Result == 1) rep.Second++; else rep.Draws++; foreach (var (k, c) in ev) rep.Events[k] = rep.Events.GetValueOrDefault(k) + c; foreach (var (k, x, u) in used) { var was = rep.Moves.GetValueOrDefault(k); rep.Moves[k] = (was.Ready + 1, was.Used + u); }
                if (o.Result < 2) for (int s = 0; s < 2; s++) foreach (var k in s == 0 ? a : b) { var sp = GameData.GetSpecies(k.Species); bool w = o.Result == s; Of(rep.Species, sp.No).Add(w); Of(rep.Elements, sp.Primary).Add(w); if (sp.Secondary != Element.None) Of(rep.Elements, sp.Secondary).Add(w); Of(rep.Kinds, sp.Might >= sp.Spirit).Add(w); }
            }
        }); return rep;
    }
    static Tally Of<K>(Dictionary<K, Tally> d, K k) where K : notnull => d.TryGetValue(k, out var t) ? t : d[k] = new();
    public static void Print(string name, Report r, bool moves)
    {
        Console.WriteLine($"== {name}: side 0 wins {r.Even:0.0}%, draws {r.DrawRate:0.00}%, turns {r.Mean:0.0} (5% {r.At(.05)}, half {r.At(.5)}, 95% {r.At(.95)}, most {r.Turns.Max()})");
        Console.WriteLine("  " + string.Join(", ", r.Species.OrderByDescending(p => p.Value.Rate).Select(p => $"{GameData.GetSpecies(p.Key).Name} {p.Value.Rate:0.0}")));
        Console.WriteLine("  elements " + string.Join(", ", r.Elements.OrderByDescending(p => p.Value.Rate).Select(p => $"{p.Key} {p.Value.Rate:0.0}")) + $"; physical {(r.Kinds.TryGetValue(true, out var a) ? a.Rate : 0):0.0}, mystic {(r.Kinds.TryGetValue(false, out var b) ? b.Rate : 0):0.0}");
        double per(EventKind k) => r.Events.GetValueOrDefault(k) / (double)r.Turns.Count; Console.WriteLine($"  each battle: {per(EventKind.Use):0.0} moves, {per(EventKind.Rest):0.0} rests, {per(EventKind.Overexert):0.0} overexertions, {per(EventKind.TeamUp):0.0} team-ups, {per(EventKind.Switch):0.0} arrivals, {per(EventKind.Heal):0.0} heals, {per(EventKind.Blocked):0.0} blocked");
        if (moves) Console.WriteLine("  used when ready: " + string.Join(", ", r.Moves.OrderByDescending(p => p.Value.Used / p.Value.Ready).Select(p => $"{p.Key} {100 * p.Value.Used / p.Value.Ready:0}")));
    }
    public static double Millis(int side, bool wild) { var r = new Rng(4); long t = 0; int n = 0; for (int i = 0; i < 60; i++) { var g = new BattleEngine(Team(Grown, 50, 4, ref r), Team(Grown, 50, wild ? 2 : 4, ref r), wild, i); g.Start(); while (!g.Over) { var a = g.ChooseAi(0); long was = Stopwatch.GetTimestamp(); var b = g.ChooseAi(1); if (i > 5) { t += Stopwatch.GetTimestamp() - was; n++; } g.Resolve(a, b); } } return 1000.0 * t / Stopwatch.Frequency / n; }
}
