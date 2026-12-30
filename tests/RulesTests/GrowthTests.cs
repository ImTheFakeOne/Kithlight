using Kithlight.Core;
/// <summary>Capture, growth, money, and what lives where.</summary>
static class GrowthTests
{
    static Action<string, bool, string> check = (_, _, _) => { }; static void Check(string n, bool ok, string info = "") => check(n, ok, info);
    static string Name(int no) => GameData.GetSpecies(no).Name;
    static ZoneInfo Z(uint id) => Zones.Get(id, true)!;
    public static void Run(Action<string, bool, string> c) { check = c; Capture(); Families(); Tables(); Pairs(); Rivals(); Money(); Climb(8, 1); Climb(8, 1, 3, 3, 40); Climb(12, 2); Climb(18, 3); Old(); }

    static void Capture()
    {
        // The formula against the same sums done the long way, in whole numbers: a = (3M - 2H) x rate x lantern x condition / 3M, then four checks of 65536 / (255 / a)^0.1875 out of 65536.
        double worst = 0; foreach (int sp in new[] { 10, 12, 19, 21, 22, 11, 1, 24 }) foreach (var (key, bonus) in new[] { ("paper", 1.0), ("glass", 1.5), ("silver", 2.0) }) foreach (int hp in new[] { 100, 50, 25, 1 }) foreach (var (st, s) in new[] { (Status.None, 1.0), (Status.Scorched, 1.5), (Status.Dazed, 2.5) })
        {
            var m = new Moment(3, false, false, GameData.GetSpecies(sp), 30, 30); double a = Math.Clamp((300.0 - 2 * hp) / 300 * m.Species.CatchRate * bonus * s, 1, 255), b = 65536 / Math.Pow(255 / a, .1875), p = a >= 255 ? 1 : Math.Pow(Math.Min(1, b / 65536), 4); float pull = Lanterns.Pull(hp, 100, key, m, [st]); worst = Math.Max(worst, Math.Abs(p - Lanterns.Chance(pull, 0)));
        }
        Check("lanterns follow the known sum", worst < .001, $"off by at most {worst:0.00000}");
        // And the battle itself, thrown for real: how often it stays, and how many times the light flickers when it doesn't
        foreach (var (sp, key, known) in new[] { (12, "paper", 0), (1, "paper", 0), (1, "silver", 0), (24, "silver", 0), (1, "silver", 48) })
        {
            const int N = 6000; var shows = new int[4]; int stay = 0, bright = 0; float want = 0, pull = 0; var book = Enumerable.Range(1, known).Where(x => x != sp).ToHashSet();
            for (int i = 0; i < N; i++)
            {
                var w = KithFactory.Create(sp, 40, 7); w.Hp = KithFactory.MaxHp(w) / 4; var g = new BattleEngine([KithFactory.Create(4, 40, 3)], [w], true, i * 31 + 5) { Known = book }; g.Start(); want = g.Chance(key, 2); pull = Lanterns.Pull(w.Hp, KithFactory.MaxHp(w), key, new Moment(1, false, false, GameData.GetSpecies(sp), 40, 40), []);
                var ev = g.Resolve([new BattleAction { Type = ActionType.Lantern, Item = key, Target = 2 }, null], [new BattleAction { Type = ActionType.Rest }, null]); if (ev.Any(e => e.Kind == EventKind.Throw && e.Critical)) bright++; if (ev.Any(e => e.Kind == EventKind.Bonded)) stay++; else if (ev.All(e => !e.Critical)) shows[ev.Count(e => e.Kind == EventKind.Flicker)]++;
            }
            float h = Lanterns.Holds(pull), br = Lanterns.Bright(pull, book.Count); double seen = (double)stay / N; bool flick = true; for (int i = 0; i < 4; i++) flick &= Math.Abs(shows[i] / (double)N - (1 - br) * Math.Pow(h, i) * (1 - h)) < .025;
            Check($"{Name(sp)}, {key}, {book.Count} in the book", Math.Abs(seen - want) < .022 && flick && Math.Abs(bright / (double)N - br) < .02, $"stays {100 * seen:0.0}% (sum says {100 * want:0.0}%), bright {100.0 * bright / N:0.0}%, gets away after 0-3 flickers {string.Join("/", shows.Select(x => $"{100.0 * x / N:0}%"))}");
        }
        float ch(int sp, int hp, string key, Status s = Status.None) => 100 * Lanterns.Chance(Lanterns.Pull(hp, 100, key, new Moment(3, false, false, GameData.GetSpecies(sp), 30, 30), [s]), 5);
        Console.WriteLine($"  chance at full / a quarter / a quarter and Dazed, paper then silver: " + string.Join("; ", new[] { 10, 16, 19, 11, 22, 1, 3, 24 }.Select(s => $"{Name(s)} {ch(s, 100, "paper"):0}/{ch(s, 25, "paper"):0}/{ch(s, 25, "paper", Status.Dazed):0}% {ch(s, 100, "silver"):0}/{ch(s, 25, "silver"):0}/{ch(s, 25, "silver", Status.Dazed):0}%")));
        Check("the Everlight never fails", Lanterns.Chance(Lanterns.Pull(100, 100, "everlight", new Moment(1, false, false, GameData.GetSpecies(24), 100, 1), []), 0) == 1);
    }
    static void Families()
    {
        var bad = GameData.AllSpecies.Where(s => s.CatchRate is < 3 or > 255 || s.EvolvesTo != 0 && (GameData.GetSpecies(s.EvolvesTo) is var e && (e.CatchRate >= s.CatchRate || e.Growth != s.Growth || e.XpYield <= s.XpYield || e.WildFrom < s.EvolveLevel))).Select(s => s.Name).ToList();
        Check("grown kith are harder to win over, worth more, and keep their curve", bad.Count == 0 && GameData.GetSpecies(24).CatchRate == 3, string.Join(", ", bad)); Check("all four curves are used", GameData.AllSpecies.Select(s => s.Growth).Distinct().Count() == 4);
        bool up = GameData.AllSpecies.All(s => Enumerable.Range(1, 99).All(l => KithFactory.XpForLevel(s.No, l + 1) > KithFactory.XpForLevel(s.No, l))); int at(Growth g, int l) => KithFactory.XpForLevel(GameData.AllSpecies.First(s => s.Growth == g).No, l);
        Check("curves", up && at(Growth.Fast, 100) == 800000 && at(Growth.Steady, 100) == 1000000 && at(Growth.Late, 100) == 1059860 && at(Growth.Slow, 100) == 1250000 && at(Growth.Late, 20) < at(Growth.Fast, 20), "800,000 / 1,000,000 / 1,059,860 / 1,250,000 in all; the late ones start out quickest");
    }
    /// <summary>Not for anyone below level 20: two elements, a grown form, or as strong as one.</summary>
    static bool TooMuch(Species s) => s.Secondary != Element.None || s.Stage > 1 || GameData.AllSpecies.Any(p => p.EvolvesTo == s.No) || s.Vigor + s.Might + s.Ward + s.Spirit + s.Swift >= 330;
    static void Tables()
    {
        var met = new HashSet<int>(); var bad = new List<string>(); int swaps = 0; double same = 0, pairs = 0;
        foreach (var z in Zones.All) foreach (bool night in new[] { false, true })
        {
            var t = Spawner.Table(z, night); foreach (var e in t) met.Add(e.Species); string where = $"{z.Name} {(night ? "night" : "day")}"; int own = t.Where(e => GameData.HomeOf(e.Species) != Expansion.Realm).Sum(e => e.Percent);
            if (t.Sum(e => e.Percent) != 100 || t.Any(e => e.Percent < 1) || t.Count is < 6 or > 10 || t.Select(e => e.Species).Distinct().Count() != t.Count || t[^1].Percent > 4) bad.Add(where + " shape"); if (z.Expansion == Expansion.Realm ? own != 0 : own is < 36 or > 44) bad.Add($"{where} {own}% its own");
            foreach (var e in t) { var s = GameData.GetSpecies(e.Species); if (e.MinLevel < z.MinLevel || e.MaxLevel > z.MaxLevel || e.MinLevel > e.MaxLevel || GameData.HomeOf(s.No) is var h && h != Expansion.Realm && h != z.Expansion || s.Rarity == Rarity.Mythic) bad.Add($"{where} {s.Name}"); if (e.MinLevel < 20 && TooMuch(s)) bad.Add($"{where} {s.Name} too strong"); if (e.MinLevel < s.WildFrom) bad.Add($"{where} {s.Name} too young {e.MinLevel}"); }
            Console.WriteLine($"  {where} ({z.MinLevel}-{z.MaxLevel}): " + string.Join(", ", t.Select(e => $"{Name(e.Species)} {e.Percent}%{(e.MinLevel != z.MinLevel || e.MaxLevel != z.MaxLevel ? $" ({e.MinLevel}-{e.MaxLevel})" : "")}")));
            if (night) { var d = Spawner.Table(z, false); if (d.Any(e => t.All(x => x.Species != e.Species))) swaps++; }
        }
        Check("encounter tables", bad.Count == 0, string.Join("; ", bad.Take(12))); var lost = GameData.AllSpecies.Where(s => !met.Contains(s.No) && s.Rarity != Rarity.Mythic).Select(s => s.Name).ToList(); Check("everything but the mythic is in a table", lost.Count == 0, string.Join(", ", lost)); Check("day and night differ", swaps >= Zones.All.Count * 9 / 10, $"{swaps} of {Zones.All.Count} zones");
        var early = Zones.All.Where(z => z.Expansion == Expansion.Realm).ToList(); foreach (var a in early) foreach (var b in early) if (a.Territory < b.Territory) { pairs++; same += Spawner.Table(a, false).Select(e => e.Species).SequenceEqual(Spawner.Table(b, false).Select(e => e.Species)) ? 1 : 0; } Check("no two zones alike", same == 0);
        Check("the field book agrees", GameData.AllSpecies.Where(s => s.Rarity != Rarity.Mythic).All(s => Zones.WhereFound(s).ToHashSet().SetEquals(Zones.All.Where(z => new[] { false, true }.Any(n => Spawner.Table(z, n).Any(e => e.Species == s.No))))) && Zones.WhereFound(GameData.GetSpecies(24)).Any());
        // What really appears matches the table. Its last line, prismatic kith and the mythic are drawn apart, and measured by the hour in WildTests
        double off = 0; int total = 0, pris = 0, mythic = 0; foreach (uint id in new[] { 134u, 145u, 156u, 397u, 1192u }) foreach (bool night in new[] { false, true }) { var all = new List<WildSpawn>(); for (int q = 0; q < 4; q++) { var l = new List<WildSpawn>(); Spawner.SpawnsNear(id, 0, q * 5000, 0, 1790000000 + q * 900, night, 1800, l); all.AddRange(l.Where(w => !w.Notable)); } total += all.Count; pris += all.Count(w => w.Kith.Prismatic); mythic += all.Count(w => w.Kith.Species == 24); var t = Spawner.Table(Z(id), night); foreach (var e in t.SkipLast(1)) { off = Math.Max(off, Math.Abs(100.0 * e.Percent / (100 - t[^1].Percent) - 100.0 * all.Count(w => w.Kith.Species == e.Species) / all.Count)); if (all.Any(w => w.Kith.Species == e.Species && (w.Kith.Level < e.MinLevel || w.Kith.Level > e.MaxLevel))) off = 99; } }
        Check("the world follows its tables", off < 2.5 && pris + mythic == 0, $"{total:N0} ordinary kith, {off:0.0} points off at most");
        { int n = 0; var strong = new HashSet<string>(); foreach (var z in Zones.All.Where(z => z.MinLevel < 20)) foreach (bool night in new[] { false, true }) { var l = new List<WildSpawn>(); Spawner.SpawnsNear(z.Territory, 0, 0, 0, 1790000000, night, 1800, l); var r = new List<Sight>(); Spawner.SightsNear(z.Territory, 0, 0, 0, 1790000000 + (night ? 86400 : 0), 1800, r); foreach (var k in l.Select(w => w.Kith).Concat(l.Where(w => w.Partner is not null).Select(w => w.Partner!)).Concat(r.SelectMany(s => s.Team))) { n++; if (k.Level < 20 && TooMuch(GameData.GetSpecies(k.Species))) strong.Add($"{Name(k.Species)} {k.Level} in {z.Name}"); } } Check("nothing grown or strong below level 20, wild, paired or with a rival", strong.Count == 0, $"{n:N0} kith {string.Join(", ", strong.Take(8))}"); }
        // How many a walking player passes in an hour, for the prismatic odds
        { var ids = new HashSet<string>(); var l = new List<WildSpawn>(); for (int s = 0; s < 3600; s += 2) { if (s / 20 % 3 == 2) continue; Spawner.SpawnsNear(148, 0, s * 3f, 0, 1790000000 + s, false, 40, l); foreach (var w in l) ids.Add(w.Id); } Console.WriteLine($"  an hour of play, a third of it standing still, passes about {ids.Count} kith: a prismatic every {(double)Spawner.PrismaticOdds / ids.Count:0.0} hours"); }
    }
    static void Pairs()
    {
        var line = new List<string>(); bool ok = true; foreach (var z in Zones.All) { var l = new List<WildSpawn>(); Spawner.SpawnsNear(z.Territory, 0, 0, 0, 1790000000, false, 1300, l); var again = new List<WildSpawn>(); Spawner.SpawnsNear(z.Territory, 0, 30, 0, 1790000000, false, 1300, again); var map = again.ToDictionary(w => w.Id); double p = 100.0 * l.Count(w => w.Partner is not null) / l.Count; if (z.MinLevel < 8 ? p != 0 : Math.Abs(p - Spawner.PairPercent(z)) > 4.5) ok = false; if (z.MinLevel >= 50 && Spawner.PairPercent(z) is < 30 or > 35) ok = false; foreach (var w in l) { if (w.Partner is { } q && (q.Level < z.MinLevel || q.Level > z.MaxLevel || q.Level < GameData.GetSpecies(q.Species).WildFrom && q.Species != 24)) ok = false; if (map.TryGetValue(w.Id, out var m) && (m.Partner?.Species != w.Partner?.Species || m.Partner?.Level != w.Partner?.Level)) ok = false; } if (line.Count < 40 && z.MinLevel % 5 == 0) line.Add($"{z.MinLevel}:{p:0}%"); }
        Check("pairs", ok, string.Join(" ", line.Distinct()));
    }
    static void Rivals()
    {
        var line = new List<string>(); bool ok = true; foreach (var z in Zones.All) { var all = new List<Sight>(); Spawner.SightsNear(z.Territory, 0, 0, 0, 1790000000, 1000, all); var r = all.Where(s => s.Kind == SightKind.Rival).ToList(); var (lo, hi) = Spawner.TeamSize(z); ok &= r.Count > 20 && r.All(s => s.Team.Count >= lo && s.Team.Count <= hi && s.Team.Select(k => k.Species).Distinct().Count() == s.Team.Count && s.Team.All(k => k.Level >= z.MinLevel - 2 && k.Level <= z.MaxLevel + 1 && (GameData.GetSpecies(k.Species).WildFrom is var from && (from < 20 || k.Level >= from))) && s.Team[^1].Level == s.Team.Max(k => k.Level)); if (!ok) { Check("rivals in " + z.Name, false, $"{r.Count}"); return; } }
        Check("rival teams", ok);
        // Fought by a team of the zone's own kith, played by the same head
        foreach (var (id, lv, size) in new[] { (134u, 5, 2), (141u, 9, 3), (152u, 14, 3), (145u, 19, 4), (146u, 29, 4), (155u, 39, 5), (156u, 48, 5), (398u, 54, 6), (614u, 65, 6), (817u, 76, 6), (961u, 87, 6), (1192u, 99, 6) })
        {
            var z = Z(id); var all = new List<Sight>(); Spawner.SightsNear(id, 0, 0, 0, 1790000000, 900, all); var r = all.Where(s => s.Kind == SightKind.Rival).ToList(); var t = Spawner.Table(z, false); var rnd = new Rng(id); int win = 0, wildWin = 0; double turns = 0; const int N = 300; var wl = new List<WildSpawn>(); Spawner.SpawnsNear(id, 0, 0, 0, 1790000000, false, 700, wl);
            List<Kith> team(int i) { var l = new List<Kith> { KithFactory.Create(Spawner.Grow(1 + 3 * (i % 3), lv), lv, i) }; while (l.Count < size) l.Add(KithFactory.Create(Spawner.Grow(t[rnd.Int(t.Count)].Species, lv), Math.Max(2, lv - l.Count / 2), rnd.Int(1 << 30))); return l; }
            for (int i = 0; i < N; i++) { var g = Play(team(i), r[rnd.Int(r.Count)].Team.Select(Fresh).ToList(), false, i); if (g.Result == 0) win++; turns += g.Turn; var w = wl[rnd.Int(wl.Count)]; var foes = new List<Kith> { Fresh(w.Kith) }; if (w.Partner is { } p) foes.Add(Fresh(p)); if (Play(team(i), foes, true, i).Result == 0) wildWin++; }
            Check($"fights in {z.Name}, {size} kith around level {lv}", wildWin > N * .9 && win > N * .5, $"rivals {100 * win / N}% in {turns / N:0.0} turns, wild {100 * wildWin / N}%");
        }
    }
    static Kith Fresh(Kith k) { k = KithFactory.Clone(k); KithFactory.Heal(k); return k; }
    static BattleEngine Play(List<Kith> a, List<Kith> b, bool wild, int seed) { var g = new BattleEngine(a, b, wild, seed); g.Start(); for (int i = 0; i < 500 && !g.Over; i++) g.Resolve(g.ChooseAi(0), g.ChooseAi(1)); return g; }

    static void Money()
    {
        var d = new SaveData(); Check("a new Keeper sets out with", d.Glimmer == 200 && d.Items["paper"] == 10 && d.Oil == 0);
        d.Glimmer = 0; d.Items.Clear(); int gift = Shop.Rest(d); Check("nobody is left without a lantern", gift == 3 && d.Items["paper"] == 3 && Shop.Rest(d) == 0 && Shop.LossCost(new SaveData { Glimmer = 90, Team = { KithFactory.Create(1, 50, 1) } }) == 0);
        var keys = new HashSet<string>(Shop.Items.Select(i => i.Key).Concat(Lanterns.All.Select(l => l.Key))) { "glimmer" }; var seen = new HashSet<string>(); foreach (var z in Zones.All) { var l = new List<Sight>(); Spawner.SightsNear(z.Territory, 0, 0, 0, 1790000000, 1500, l); foreach (var s in l) if (s.Kind == SightKind.Pickup) { seen.Add(s.Item); if (s.Amount < 1) seen.Add("?"); } } Check("everything lying around is real, and never the Everlight", seen.IsSubsetOf(keys) && !seen.Contains("everlight"), string.Join(", ", seen));
        var e = new SaveData { Sigils = 0xFF }; Check("the last Elder gives the Everlight", Shop.SigilPrize(e, 50) is { Lantern: "everlight", Count: 1 } && !Shop.Sells(e, Lanterns.Get("everlight")));
    }

    /// <summary>A Keeper walks through every zone in order: some wild fights, a rival or two, a few catches, the Elder if there is one, then on.</summary>
    static void Climb(int wild, int rivals, int size = 6, int seed = 99, int slips = 0)
    {
        var rnd = new Rng(seed); var save = new SaveData(); var team = save.Team; team.Add(KithFactory.Create(1 + 3 * (seed % 3), 5, seed)); int fights = 0, wildN = 0, rivalN = 0, catches = 0, thrown = 0, behind = 0, broke = 0, capped = 0, treats = 0, lossTotal = 0; var line = new List<string>(); var seen = new HashSet<uint>(); double most = -99, least = 99; var perLevel = new SortedDictionary<int, (int F, double L)>(); double worst = 0;
int lost = 0, rests = 0, tried = 0;
        // Every battle is really played, by the same head that rivals use. Whoever was beaten teaches the team, even if the day was lost, as in the game.
        bool Fight(IEnumerable<Kith> against, bool wildOnes)
        {
            if (team.Average(k => (double)k.Hp / KithFactory.MaxHp(k)) < .55 || team.Count(k => k.Hp > 0) < Math.Min(2, team.Count)) { rests++; Shop.Rest(save); }
            team.Add(team[0]); team.RemoveAt(0); fights++; var foes = against.Select(k => { bool elder = k.Elder; k = Fresh(k); k.Elder = elder; k.Hp = KithFactory.MaxHp(k); return k; }).ToList(); var g = new BattleEngine(team, foes, wildOnes, rnd.Int(1 << 30)); g.Start(); var fought = new HashSet<int>(); for (int i = 0; i < 500 && !g.Over; i++) { for (int q = 0; q < 2; q++) if (g.Standing(0, q)) fought.Add(g.ActiveIndex(0, q)); var mine = g.ChooseAi(0); for (int q = 0; q < 2; q++) if (rnd.Percent(slips) && mine[q]?.Type == ActionType.Move && g.Active(0, q) is { } me) { var other = new BattleAction { Type = ActionType.Move, Index = rnd.Int(me.Moves.Count), Target = 2 + rnd.Int(2) }; if (g.IsLegal(0, q, other, out _)) mine[q] = other; } g.Resolve(mine, g.ChooseAi(1)); }
            var done = foes.Where(k => k.Hp <= 0).ToList(); for (int i = 0; i < team.Count; i++) { var k = team[i]; bool there = fought.Contains(i), down = k.Hp <= 0; if (down && !there) continue; int was = k.Level; if (there) foreach (var x in done) KithFactory.Train(k, x); if (was >= save.LevelCap && was < 100) capped++; var res = KithFactory.AddXp(k, done.Sum(x => KithFactory.XpReward(x, was, there)), save.LevelCap); if (res.PendingMoves.Count > 0) k.Moves = KithFactory.DefaultMoves(k.Species, k.Level); if (down) k.Hp = 0; }
            if (g.Result == 0) return true; if (g.Result == 1) { lost++; int cost = Shop.LossCost(save); save.Glimmer -= cost; lossTotal += cost; Shop.Rest(save); rests++; } return false;
        }
        foreach (var z in Zones.All.Where(z => z.Territory is not (134 or 140)).OrderBy(z => z.MinLevel + z.MaxLevel))
        {
            var wl = new List<WildSpawn>(); var sl = new List<Sight>(); for (int q = 0; q < 2; q++) { var l = new List<WildSpawn>(); Spawner.SpawnsNear(z.Territory, 0, q * 3000, 0, 1790000000, q == 1, 500, l); wl.AddRange(l); } Spawner.SightsNear(z.Territory, 0, 0, 0, 1790000000, 900, sl); var rl = sl.Where(s => s.Kind == SightKind.Rival).ToList(); var pl = sl.Where(s => s.Kind == SightKind.Pickup).ToList(); double before = team.Average(k => k.Level); int f0 = fights, g0 = save.Glimmer;
            for (int i = 0; i < wild; i++)
            {
                var w = wl[rnd.Int(wl.Count)]; var foes = new List<Kith> { w.Kith }; if (w.Partner is { } p && team.Count > 1) foes.Add(p); wildN++; bool won = Fight(foes, true); if (won) save.Glimmer += Shop.WildPrize(foes);
                if (won && i % 5 == 2)
                {   // A catch: weakened to a quarter, with the best lantern in the bag, buying paper when out
                    for (int n = 0; n < 12; n++) { string key = new[] { "silver", "glass", "paper" }.FirstOrDefault(x => save.Items.GetValueOrDefault(x) > 0) ?? ""; if (key == "") { var want = Shop.Sells(save, Lanterns.Get("silver")) && save.Glimmer > 1200 ? "silver" : Shop.Sells(save, Lanterns.Get("glass")) && save.Glimmer > 500 ? "glass" : "paper"; if (!Shop.Buy(save, Lanterns.Get(want), want == "paper" ? Math.Clamp(save.Glimmer / 20, 1, 5) : 5)) { broke++; break; } key = want; } save.Items[key]--; thrown++; if (key == "silver") treats++; if (rnd.Float() < Lanterns.Chance(Lanterns.Pull(25, 100, key, new Moment(3, false, false, GameData.GetSpecies(w.Kith.Species), w.Kith.Level, 1), []), save.Befriended.Count)) { catches++; var k = Fresh(w.Kith); save.Befriended.Add(k.Species); if (team.Count < Math.Min(size, 3 + z.MinLevel / 10)) team.Add(k); break; } }
                }
                if (i % 6 == 5) { var t = pl[rnd.Int(pl.Count)]; Shop.Give(save, t.Item, t.Amount); } if (i % 8 == 7 && save.Glimmer >= 180) Shop.Buy(save, Shop.Items[0]);
                if (i % (wild / rivals) == wild / rivals - 1) { var r = rl[rnd.Int(rl.Count)]; rivalN++; if (Fight(r.Team, false)) save.Glimmer += Shop.RivalPrize(r.Team); }
            }
            double lv = team.Average(k => k.Level); int whole = (int)before / 10; var pp = perLevel.GetValueOrDefault(whole); perLevel[whole] = (pp.F + fights - f0, pp.L + lv - before);
            // Elders are met in order, once their land has been seen and somebody is about as strong as they are
            seen.Add(z.Territory); for (int t = 0; t < 4 && Zones.Elders.FirstOrDefault(e => !save.HasSigil(e.Index)) is { } el && (seen.Contains(el.Territory) || el.Territory == 148) && team.Max(k => k.Level) >= el.Level - 1; t++) { var boss = KithFactory.Create(el.Species, el.Level, 4242 + el.Index); boss.Elder = true; Shop.Rest(save); tried++; if (!Fight([boss], true)) continue; save.Sigils |= 1 << el.Index; var (g, l, n) = Shop.SigilPrize(save, el.Level); save.Glimmer += g; Shop.Give(save, l, n); }
            double gap = (before + lv) / 2 - (z.MinLevel + z.MaxLevel) / 2.0; if (z.MinLevel >= 5) { worst = Math.Max(worst, Math.Abs(gap)); most = Math.Max(most, gap); least = Math.Min(least, gap); } if (lv < z.MinLevel - 2) behind++; line.Add($"{z.Name} {z.MinLevel}-{z.MaxLevel}: {before:0.0}>{lv:0.0}, {save.Glimmer} glimmer");
        }
        if (wild == 12) foreach (var l in line) Console.WriteLine("  " + l);
        Check($"the road at {wild} wild and {rivals} rival fights a zone, {size} kith{(slips > 0 ? $", {slips}% careless" : "")}", save.SigilCount == 8 && (wild switch { 8 => least > -10 && most < 7 && team.Average(k => k.Level) > 88, 12 => least > -5 && most < 9 && behind == 0, _ => least > -4 && most < 18 }), $"{fights} fights to level {team.Average(k => k.Level):0.0} ({wildN} wild, {rivalN} rivals); {least:+0.0;-0.0} to {most:+0.0;-0.0} levels from the middle of each zone; fights per level by tens: {string.Join(" ", perLevel.Where(p => p.Value.L > 1).Select(p => $"{p.Key * 10}s:{p.Value.F / Math.Max(.1, p.Value.L):0.0}"))}; {lost} lost, {save.SigilCount} sigils in {tried} tries, {capped} lessons lost to the cap");
        Check("there is always light to carry", broke == 0, $"{catches} joined with {thrown} lanterns, {treats} of them silver; {save.Glimmer:N0} glimmer left, {lossTotal:N0} dropped in defeats");
    }

    static void Old()
    {
        var dir = Directory.CreateTempSubdirectory().FullName; string? at([System.Runtime.CompilerServices.CallerFilePath] string p = "") => Path.GetDirectoryName(p); var fixtures = new[] { Path.Combine(at()!, "..", "NetTests", "fixtures"), Path.Combine(at()!, "fixtures") }.SelectMany(p => Directory.GetFiles(p, "save-*.json")).Order().ToList(); Check("old saves to open", fixtures.Count >= 3, $"{fixtures.Count}");
        foreach (var f in fixtures)
        {
            string p = Path.Combine(dir, Path.GetFileName(f)); File.Copy(f, p); var raw = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(p))!; var d = SaveStore.Load(p); var all = d.Team.Concat(d.Den).ToList(); var was = raw["Team"]!.AsArray().Concat(raw["Den"]!.AsArray()).ToDictionary(x => x!["Id"]!.GetValue<Guid>()); var bad = new List<string>(); int moves = 0;
            foreach (var k in all) { var w = was[k.Id]!; var old = w["Moves"]!.AsArray().Select(m => m!.GetValue<string>()).ToList(); if (w["Species"]!.GetValue<int>() != k.Species || w["Level"]!.GetValue<int>() != k.Level || w["Nickname"]!.GetValue<string>() != k.Nickname) bad.Add(k.Nickname); foreach (var m in old) if (k.Moves.Contains(m) || k.Moves.Contains(m + "p") || k.Moves.Contains(m + "m")) moves++; else bad.Add($"{k.Nickname} lost {m}"); if (k.Moves.Count < old.Count) bad.Add(k.Nickname + " has fewer moves"); bool hits(string m) => GameData.GetMove(m) is var v && v.Power > 0 && v.Element != Element.None && (v.Element == GameData.GetSpecies(k.Species).Primary || v.Element == GameData.GetSpecies(k.Species).Secondary); if (old.Any(m => hits(GameData.Moves.ContainsKey(m) ? m : m + "p")) && !k.Moves.Any(hits)) bad.Add(k.Nickname + " can't use its own element"); var t = w["Talents"]!.AsArray().Select(x => x!.GetValue<int>()).ToList(); if (k.Talents.Length != 7 || k.Talents.Any(x => x is < 0 or > 31) || t.Count == 5 && Enumerable.Range(0, 5).Any(i => k.Talents[i] / 2 != t[i]) || k.Training.Length != 7) bad.Add(k.Nickname + " talents"); if (k.Xp < KithFactory.XpForLevel(k.Species, k.Level) || k.Level < 100 && k.Xp >= KithFactory.XpForLevel(k.Species, k.Level + 1)) bad.Add(k.Nickname + " xp"); if (w["Hp"]!.GetValue<int>() > 0 && k.Hp != KithFactory.MaxHp(k)) bad.Add(k.Nickname + " hp"); }
            int paper = d.Items["paper"]; SaveStore.Save(p, d); var e = SaveStore.Load(p); bool once = e.Items["paper"] == paper && e.Oil == 0 && e.Team.Concat(e.Den).Zip(all).All(x => x.First.Talents.SequenceEqual(x.Second.Talents) && x.First.Xp == x.Second.Xp && x.First.Moves.SequenceEqual(x.Second.Moves));
            Check($"{Path.GetFileName(f)} opens as it was", all.Count == was.Count && bad.Count == 0 && paper == Math.Clamp(raw["Oil"]?.GetValue<int>() ?? 10, 10, 20) && once, $"{all.Count} kith, {moves} moves kept, oil {raw["Oil"]} became {paper} paper lanterns {string.Join(", ", bad.Take(8))}");
        }
        var odd = Path.Combine(dir, "odd.json"); File.WriteAllText(odd, "{\"Version\":3,\"Needs\":3,\"Oil\":-5,\"Glimmer\":-9,\"Sigils\":-1,\"Items\":{\"paper\":-4,\"silver\":99999},\"Team\":[{\"Species\":1,\"Level\":500,\"Xp\":-7,\"Hp\":-3,\"Talents\":[99,-5,3,4,5,6,7,8,9],\"Training\":[9999,-1,300,300,2],\"Lantern\":\"torch\",\"Moves\":[\"hax\"]},{\"Species\":4,\"Level\":3,\"Talents\":null,\"Training\":null,\"Lantern\":null,\"Moves\":null}]}"); var o = SaveStore.Load(odd);
        Check("nonsense is put right", o is { Glimmer: 0, Sigils: 255, Oil: 0 } && o.Items["paper"] == 0 && o.Items["silver"] == Shop.MaxStack && o.Team.Count == 2 && o.Team.All(k => k.Talents.Length == 7 && k.Training.Length == 7 && k.Training.Sum() <= 510 && k.Training.All(v => v is >= 0 and <= 252) && k.Talents.All(v => v is >= 0 and <= 31) && k.Lantern == "" && k.Moves.Count > 0 && k.Hp >= 0) && o.Team[0].Level == 100);
        var early = KithFactory.Create(21, 28, 1); early.Moves = ["bump", "scuffle", "breather", "fl2p"]; var mine = KithFactory.Clone(early); KithFactory.Sanitize(mine, own: true); var theirs = KithFactory.Fair(early); Check("an early move is kept at home and refused from strangers", mine.Moves.Contains("breather") && mine.Moves.Count == 4 && mine.Moves.Distinct().Count() == 4 && !theirs.Moves.Contains("breather") && early.Moves.Count == 4); Directory.Delete(dir, true);
    }
}
