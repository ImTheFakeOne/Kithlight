using System.Text.RegularExpressions;
using Kithlight.Core;

/// <summary>The moves themselves: how many team up, whether they stay in fair bands, whether each element plays its own way, whether every word is true, and how even it all is from the first level to the last.</summary>
static class MoveTests
{
    static readonly string[] Ids = ["em", "ti", "mo", "ga", "fl", "fr", "gl", "lu", "st", "me", "ve", "mi"];
    /// <summary>Never given by a move on purpose. Slowed is only for old saves, and Frozen comes from a second chill.</summary>
    static readonly Status[] Unused = [Status.None, Status.Slowed, Status.Frozen];
    static IEnumerable<Move> Of(string end) => Ids.SelectMany(i => end == "s" ? [GameData.GetMove(i + end)] : new[] { GameData.GetMove(i + end + "p"), GameData.GetMove(i + end + "m") });
    static string Shape(Move m) => $"{m.Power}/{m.Stamina}/{m.Hold}/{m.Pace}/{m.Aim}/" + string.Join(",", m.Effects.Select(e => $"{e.Kind}{e.On}{e.Value}{e.Status}{e.Stat}"));

    public static void Run(Action<string, bool, string> ok)
    {
        var all = GameData.Moves.Values.ToList(); var signs = all.Where(m => m.Key[0] == 'x').ToList();
        ok("no move key was lost", Ids.SelectMany(i => new[] { "1p", "1m", "2p", "2m", "4p", "4m", "s", "h" }.Select(e => i + e)).Concat(Enumerable.Range(1, 29).Select(n => "x" + n)).Concat(["bump", "hum", "dart", "allin", "glower", "trip", "breather"]).All(GameData.Moves.ContainsKey), $"{all.Count} moves");

        // Team-ups
        var joined = all.Where(m => m.TeamUp is not null).ToList(); double share = 100.0 * joined.Count / all.Count;
        ok("about one move in six teams up", share is >= 15 and <= 25 && joined.All(m => m.Kind != MoveKind.Support && m.Element != Element.None && !m.Key.EndsWith("4p") && !m.Key.EndsWith("4m") && m.TeamUp!.Text != "" && m.TeamUp.Extra.Length > 0), $"{joined.Count} of {all.Count}, {share:0}%");
        var count = new int[5]; foreach (var s in GameData.AllSpecies) for (int lv = 5; lv <= 100; lv += 5) count[KithFactory.DefaultMoves(s.No, lv).Count(k => GameData.GetMove(k).TeamUp is not null)]++;
        ok("at most two in any set, mostly none or one", count[3] + count[4] == 0 && count[2] < .1 * count.Sum(), $"none {count[0]}, one {count[1]}, two {count[2]}");

        // Bands
        bool In(IEnumerable<Move> l, int p0, int p1, int c0, int c1, int h0, int h1) { bool fine = true; foreach (var m in l) if (m.Power < p0 || m.Power > p1 || m.Stamina < c0 || m.Stamina > c1 || m.Hold < h0 || m.Hold > h1) { Console.WriteLine($"  out of band: {m.Name} {Shape(m)}"); fine = false; } return fine; }
        var heavy = Of("4").ToList(); ok("power, cost and hold stay in fair bands", In(Of("1"), 40, 55, 5, 9, 0, 0) & In(Of("2"), 54, 82, 12, 15, 0, 1) & In(heavy.Where(m => m.Aim == Aim.Foe), 100, 150, 22, 29, 0, 2) & In(heavy.Where(m => m.Aim == Aim.BothFoes), 62, 98, 20, 28, 1, 2) & In(heavy.Where(m => m.Aim == Aim.AllOthers), 98, 110, 21, 27, 1, 2) & In(signs, 58, 124, 15, 20, 0, 2) & In(all.Where(m => m.Kind == MoveKind.Support), 0, 0, 5, 14, 0, 2), "");
        double per(IEnumerable<Move> l) => l.Average(m => m.Power / (double)m.Stamina); double a1 = per(Of("1")), a2 = per(Of("2")), a4 = per(heavy.Where(m => m.Aim == Aim.Foe)); ok("light moves stretch stamina furthest, heavy ones least", a1 > a2 * 1.2 && a2 > a4, $"power for each point: light {a1:0.0}, middle {a2:0.0}, heavy {a4:0.0}");
        ok("every element has its own shape", Ids.Select(i => string.Join("|", new[] { "1p", "2p", "4p", "4m", "s" }.Select(e => Shape(GameData.GetMove(i + e))))).Distinct().Count() == 12 && Ids.Select(i => { var m = GameData.GetMove(i + "2p"); return $"{m.Power}/{m.Stamina}/{m.Pace}/{Shape(m)}"; }).Distinct().Count() >= 11 && all.Count(m => m.Aim == Aim.AllOthers) is >= 2 and <= 5, $"{string.Join(", ", all.Where(m => m.Aim == Aim.AllOthers).Select(m => m.Name))} can hit the partner");
        var given = all.SelectMany(m => m.Effects).Where(e => e.Kind == EffectKind.Afflict).Select(e => e.Status).ToHashSet(); ok("every condition is used", Enum.GetValues<Status>().All(s => given.Contains(s) != Unused.Contains(s)), string.Join(", ", Enum.GetValues<Status>().Where(s => !given.Contains(s) && !Unused.Contains(s))));
        ok("every signature is its own", signs.Select(m => $"{m.Element}{m.Kind}{Shape(m)}").Distinct().Count() == signs.Count && signs.All(m => GameData.AllSpecies.Any(s => s.Learnset.Any(l => l.MoveKey == m.Key))), $"{signs.Count}");

        var hits = all.Where(m => m.Kind != MoveKind.Support).ToList(); double Of100(Func<Move, bool> f) => 100.0 * hits.Count(f) / hits.Count; double help = 100.0 * (all.Count - hits.Count) / all.Count, now = Of100(m => m.Hold == 0), odd = Of100(m => m.Pace != Pace.Normal), many = Of100(m => m.Aim is Aim.BothFoes or Aim.AllOthers);
        ok("a healthy mix of moves", help is >= 20 and <= 32 && now is >= 48 and <= 62 && odd is >= 18 and <= 34 && many is >= 11 and <= 19, $"{help:0}% help; of the attacks {now:0}% need no wait, {Of100(m => m.Hold == 1):0}% one turn, {Of100(m => m.Hold == 2):0}% two; {odd:0}% come early or late, {many:0}% hit more than one, {Of100(m => m.Power is >= 100 and < 120):0}% have 100-119 power");
        double middle = Of("2").Concat(signs).Average(m => m.Power / (double)m.Stamina), wide = hits.Where(m => m.Aim is Aim.BothFoes or Aim.AllOthers).Average(m => m.Power / (double)m.Stamina); ok("hitting more than one costs more for what it does to each", wide < middle * .85, $"{wide:0.0} against {middle:0.0}");

        // Learnsets
        var wrong = new List<string>(); foreach (var s in GameData.AllSpecies)
        {
            var l = s.Learnset; if (l.Select(x => x.MoveKey).Distinct().Count() != l.Length || !l.Select(x => x.Level).SequenceEqual(l.Select(x => x.Level).Order()) || l.Any(x => !GameData.Moves.ContainsKey(x.MoveKey) || x.Level is < 1 or > 100)) wrong.Add(s.Name + " (list)");
            foreach (var m in l.Where(x => x.Level <= 17).Select(x => GameData.GetMove(x.MoveKey))) if (m.Power > 55 || m.TeamUp is not null || m.Kind != MoveKind.Support && (m.Hold > 0 || m.Effects.Length > 0 || m.Aim != Aim.Foe)) wrong.Add($"{s.Name} knows {m.Name} early");
            if (s.WildFrom <= 17 && (s.Secondary != Element.None || s.Vigor + s.Might + s.Ward + s.Spirit + s.Swift > (s.Stage == 1 ? 320 : 480))) wrong.Add(s.Name + " is too much, too early");
        }
        var crowded = GameData.AllSpecies.Where(s => { var l = s.Learnset.Where(x => GameData.GetMove(x.MoveKey).Kind != MoveKind.Support).Select(x => GameData.GetMove(x.MoveKey).TeamUp is not null).ToList(); return l.Count(t => t) > 2 || Enumerable.Range(1, l.Count - 1).Any(i => l[i] && l[i - 1]); }).Select(s => s.Name).ToList(); ok("nobody learns more than two team-ups, or two attacks in a row with one", crowded.Count == 0, string.Join(", ", crowded));
        ok("learnsets are legal, and simple up to level 17", wrong.Count == 0, string.Join(", ", wrong.Take(6)));
        ok("every move is learned by somebody", all.All(m => !Reachable(m) || GameData.AllSpecies.Any(s => s.Learnset.Any(l => l.MoveKey == m.Key))), "waiting for an owner: " + string.Join(", ", all.Where(m => GameData.AllSpecies.All(s => s.Learnset.All(l => l.MoveKey != m.Key))).Select(m => m.Name)));
        Words(ok); First(ok); Even(ok);
    }
    /// <summary>Some elements have no physical, or no mystic, kith yet, so that half of their moves waits.</summary>
    static bool Reachable(Move m) => m.Key[0] == 'x' || m.Element == Element.None || m.Kind == MoveKind.Support;

    static void Words(Action<string, bool, string> ok)
    {
        var bad = new List<string>(); void One(string name, string text, IEnumerable<Effect> fx)
        {
            string t = text.ToLowerInvariant(); var l = fx.ToList(); HashSet<int> Said(string p) => Regex.Matches(t, p).Select(m => int.Parse(m.Groups[1].Value)).ToHashSet();
            var steps = l.Where(e => e.Kind == EffectKind.Shift).Select(e => Math.Abs(e.Value)).ToHashSet(); if (!Said(@"(\d+) steps?").Concat(Said(@", and \w+ by (\d+)")).ToHashSet().SetEquals(steps)) bad.Add($"{name}: steps");
            var parts = l.Where(e => e.Kind is EffectKind.Heal or EffectKind.Stamina or EffectKind.Drain or EffectKind.Recoil && true).Select(e => Math.Abs(e.Value)).ToHashSet(); if (t.Contains("a third")) parts.Remove(33); if (t.Contains("a quarter")) parts.Remove(25); if (!Said(@"(\d+)%").SetEquals(parts)) bad.Add($"{name}: percent");
        }
        foreach (var m in GameData.Moves.Values) { One(m.Name, m.Description, m.Effects); if (m.TeamUp is { } u) One(m.Name + ", together", u.Text, u.Extra); if (m.Description.Contains("later than most") != (m.Pace == Pace.Low)) bad.Add(m.Name + ": later"); if (m.Description.Contains("the user's partner too") != (m.Aim == Aim.AllOthers)) bad.Add(m.Name + ": partner"); if (m.Description.Length > 100) bad.Add(m.Name + ": too long to fit"); }
        ok("every number a move mentions is true", bad.Count == 0, string.Join(", ", bad));
    }

    /// <summary>The very first fights: nobody falls to one ordinary hit, and seldom to a strong one.</summary>
    static void First(Action<string, bool, string> ok)
    {
        var pool = BattleSim.At(5); int plain = 0, fell = 0, strong = 0, down = 0, worst = 0; for (int i = 0; i < 6000; i++)
        {
            var r = new Rng(Rng.Hash(i, 88)); var g = new BattleEngine([BattleSim.New(pool[r.Int(pool.Count)], 5, ref r)], [BattleSim.New(pool[r.Int(pool.Count)], 5, ref r)], false, i); g.Start(); int max = g.View(1, 0)!.MaxHp;
            for (int m = 0; m < g.Active(0, 0)!.Moves.Count; m++) { if (GameData.GetMove(g.Active(0, 0)!.Moves[m]).Power == 0) continue; int n = g.Forecast(0, 0, m, 2); if (g.Suits(0, 0, m, 2) > 1.1f) { strong++; if (n >= max) down++; } else { plain++; worst = Math.Max(worst, 100 * n / max); if (n >= max) fell++; } }
        }
        ok("level 5: no ordinary hit ends it, and few strong ones do", fell == 0 && down < .2 * strong, $"ordinary hits take at most {worst}%; {100.0 * down / strong:0.0}% of strong hits end it");
    }

    static void Even(Action<string, bool, string> ok)
    {
        foreach (int lv in new[] { 5, 15, 30, 50, 75, 100 })
        {
            var pool = lv >= 50 ? BattleSim.Grown : BattleSim.At(lv); if (lv == 30) pool = pool.Where(s => s.EvolvesTo == 0).ToList(); var r = BattleSim.Field(pool, lv, 3, 5000, lv);
            var s = r.Species.OrderBy(p => p.Value.Rate).ToList(); var e = r.Elements.OrderBy(p => p.Value.Rate).ToList(); string N(KeyValuePair<int, BattleSim.Tally> p) => $"{GameData.GetSpecies(p.Key).Name} {p.Value.Rate:0}%";
            ok($"even at level {lv}", s.All(p => p.Value.Rate is > 41 and < 59) && e.All(p => p.Value.Rate is > 41 and < 59) && r.Kinds.Values.All(p => p.Rate is > 46 and < 54) && r.Mean is > 4 and < 12 && r.DrawRate < .2, $"{N(s[0])} to {N(s[^1])}; {e[0].Key} {e[0].Value.Rate:0}% to {e[^1].Key} {e[^1].Value.Rate:0}%; physical {r.Kinds[true].Rate:0.0}%; {r.Mean:0.0} turns, one in twenty over {r.At(.95)}");
        }
    }
}
