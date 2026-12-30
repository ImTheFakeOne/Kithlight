using Kithlight.Core;
/// <summary>How many wild kith there are, how they stand together, and proof that more of them is not more luck: everything is measured against the spawner of 0.4, kept here as it was.</summary>
static class WildTests
{
    const int Slot = 900; const long T0 = 1790000000;
    static SpawnEntry Roll(ref Rng r, IReadOnlyList<SpawnEntry> t) { int n = r.Int(100); foreach (var e in t) if ((n -= e.Percent) < 0) return e; return t[0]; }
    static Kith OldMeet(ref Rng r, ZoneInfo z, IReadOnlyList<SpawnEntry> t, bool night, int seed) { bool pris = r.Int(Spawner.PrismaticOdds) == 0; if (night && z.MaxLevel >= Spawner.MythicFrom && r.Int(Spawner.MythicOdds) == 0) return KithFactory.Create(24, r.Range(Math.Max(Spawner.MythicFrom, z.MinLevel), z.MaxLevel), seed, pris); var e = Roll(ref r, t); return KithFactory.Create(e.Species, r.Range(e.MinLevel, e.MaxLevel), seed, pris); }
    static void Old(ZoneInfo zone, long cx, long cz, long slot, bool night, List<WildSpawn> into)
    {
        long seed = Rng.Hash(zone.Territory, 0, cx, cz, slot, night ? 1 : 0); var r = new Rng(seed); if (!r.Percent(38)) return; var table = Spawner.Table(zone, night);
        float px = (cx + .12f + r.Float() * .76f) * 26, pz = (cz + .12f + r.Float() * .76f) * 26; var w = new WildSpawn { Id = $"o{cx}.{cz}.{slot}", X = px, Z = pz, Facing = r.Float(), Kith = OldMeet(ref r, zone, table, night, (int)seed) };
        if (r.Percent(Spawner.PairPercent(zone))) { int second = (int)Rng.Hash(seed, 2), lv = Math.Max(zone.MinLevel, w.Kith.Level - r.Range(0, 2)); w.Partner = w.Kith.Species != 24 && r.Percent(50) ? KithFactory.Create(w.Kith.Species, Math.Max(lv, GameData.GetSpecies(w.Kith.Species).WildFrom), second, r.Int(Spawner.PrismaticOdds) == 0) : OldMeet(ref r, zone, table, false, second); }
        w.Notable = w.Kith.Species == 24 || w.Kith.Species == table[^1].Species || w.Partner?.Species == table[^1].Species; into.Add(w);
    }
    static IEnumerable<Kith> Kiths(WildSpawn w) { yield return w.Kith; if (w.Partner is { } p) yield return p; }

    /// <summary>What a long time in one zone brings, for somebody who battles whoever is nearest but always goes for a rare one, or who only walks and looks.</summary>
    sealed class Play
    {
        public double Hours, Fights, Kith, Xp, RareMet, RareSeen, Shown, PrisSeen, MythSeen, Looks, Around;
        readonly Dictionary<(long, long), (long Slot, List<WildSpawn> L)> cells = new(); readonly HashSet<string> done = new(), seen = new(), pris = new();
        public void Run(ZoneInfo z, bool old, bool night, bool fights, double hours, int seed)
        {
            var r = new Random(seed); double t = 0, end = hours * 3600; float x = seed * 3000, y = 0; double ang = r.NextDouble() * 6.28, look = 0; int lv = (z.MinLevel + z.MaxLevel) / 2; var table = Spawner.Table(z, night); int rare = table[^1].Species; Hours += hours; const double Fight = 45; var near = new List<(WildSpawn W, float D)>(); const float far = 90;
            while (t < end)
            {
                // Look round once a second.
                near.Clear(); float reach = old ? 48 : far; long at = T0 + (long)t; long c(float v) => (long)MathF.Floor(v / 26);
                for (long cx = c(x - reach - 7); cx <= c(x + reach + 7); cx++) for (long cz = c(y - reach - 7); cz <= c(y + reach + 7); cz++)
                    {
                        long slot = old ? at / Slot : Spawner.SlotOf(z.Territory, cx, cz, at); if (!cells.TryGetValue((cx, cz), out var e) || e.Slot != slot) { var l = new List<WildSpawn>(); if (old) Old(z, cx, cz, slot, night, l); else Spawner.Cellful(z, 0, cx, cz, slot, night, l); cells[(cx, cz)] = e = (slot, l); }
                        foreach (var w in e.L) { float d = MathF.Sqrt((w.X - x) * (w.X - x) + (w.Z - y) * (w.Z - y)); if (d > (w.Notable && !old ? Spawner.RareFrom : reach) || done.Contains(w.Id)) continue; near.Add((w, d)); }
                    }
                if (cells.Count > 4000) cells.Clear();
                Looks++; Around += near.Sum(n => Kiths(n.W).Count()); foreach (var (w, d) in near) { if (seen.Add(w.Id)) { Shown += Kiths(w).Count(); RareSeen += Kiths(w).Count(k => k.Species == rare); MythSeen += Kiths(w).Count(k => k.Species == 24); } if (d <= (old ? 48 : Spawner.PrismaticFrom) && pris.Add(w.Id)) PrisSeen += Kiths(w).Count() / (double)Spawner.PrismaticOdds; }
                t += 1; if (fights && near.Count > 0)
                {
                    var (w, d) = near.OrderBy(n => n.W.Notable ? n.D - 1000 : n.D).First(); if (d > 6) { float k = 6 / d; x += (w.X - x) * k; y += (w.Z - y) * k; continue; }
                    done.Add(w.Id); Fights++; t += Fight; foreach (var k in Kiths(w)) { Kith++; Xp += KithFactory.XpReward(k, lv, true); if (k.Species == rare || k.Species == 24) RareMet++; } continue;
                }
                if (t > look) { look = t + 20; ang += (r.NextDouble() - .5) * 1.2; } x += (float)Math.Cos(ang) * 6; y += (float)Math.Sin(ang) * 6;
            }
        }
    }
    public static void Run(Action<string, bool, string> check)
    {
        void Check(string n, bool ok, string i = "") => check(n, ok, i);
        Check("every species has habits of its own", GameData.AllSpecies.All(Habits.Knows));
        // The same for everyone: another corner of the zone, another moment of the same quarter hour, asked for cell by cell.
        {
            var a = new List<WildSpawn>(); var b = new List<WildSpawn>(); Spawner.SpawnsNear(148, 2, -40, 12, T0, true, 90, a); Spawner.SpawnsNear(148, 2, 30, -25, T0, true, 90, b); var ids = b.ToDictionary(w => w.Id); var both = a.Where(w => ids.ContainsKey(w.Id)).ToList();
            static string Say(Kith? k) => k is null ? "" : $"{k.Species} {k.Level} {k.Prismatic} {k.Temperament} {string.Join(",", k.Talents)} {string.Join(",", k.Moves)}"; bool same = both.All(w => { var q = ids[w.Id]; return q.X == w.X && q.Z == w.Z && q.Facing == w.Facing && q.Band == w.Band && q.Place == w.Place && q.Of == w.Of && q.Size == w.Size && q.Notable == w.Notable && Say(q.Kith) == Say(w.Kith) && Say(q.Partner) == Say(w.Partner); });
            Check("two players see the same groups, places and kith", same && both.Count > 8 && a.Select(w => w.Id).Distinct().Count() == a.Count, $"{a.Count} and {b.Count} near them, {both.Count} shared");
            var c = new List<WildSpawn>(); Spawner.SpawnsNear(148, 3, -40, 12, T0, true, 90, c); var d = new List<WildSpawn>(); Spawner.SpawnsNear(148, 2, -40, 12, T0, false, 90, d); Check("another instance, and the day, are different", !c.Any(w => a.Any(q => q.X == w.X)) && !d.Any(w => a.Any(q => q.Id == w.Id)));
            int moved = 0, cells = 0; var turn = new int[90]; for (long x = 0; x < 30; x++) for (long y = 0; y < 30; y++) { cells++; for (int m = 0; m < 90; m++) if (Spawner.SlotOf(148, x, y, T0 + m * 10) != Spawner.SlotOf(148, x, y, T0 + m * 10 + 10)) { moved++; turn[m]++; } } Check("cells change over one by one, each once a quarter of an hour", moved == cells && turn.Max() < cells / 30, $"never more than {turn.Max()} of {cells} within ten seconds");
        }
        // Shares, levels, pairs and colours, over every zone, by day and night
        {
            double worstShare = 0, worstRare = 0, worstLevel = 0, worstPair = 0, dense = 0, grouped = 0, meetings = 0; string where = ""; long kith = 0, pris = 0, mythic = 0, mythicOf = 0, oldKith = 0; int tight = 0, wide = 0, zones = 0; bool levels = true, rareAlone = true, simple = true, order = true; var sizes = new Dictionary<Company, List<int>>(); double rareNew = 0, rareOld = 0; float nearest = 9;
            foreach (var z in Zones.All) foreach (bool night in new[] { false, true })
                {
                    zones++; var table = Spawner.Table(z, night); var l = new List<WildSpawn>(); var o = new List<WildSpawn>(); for (long cx = 0; cx < 150; cx++) for (long cz = 0; cz < 150; cz++) { Spawner.Cellful(z, 0, cx, cz, 5, night, l); Old(z, cx, cz, 5, night, o); }
                    dense += l.Count / (double)o.Count; meetings += l.Count; oldKith += o.Sum(w => Kiths(w).Count()); kith += l.Sum(w => Kiths(w).Count()); pris += l.Sum(w => Kiths(w).Count(k => k.Prismatic)); if (night && z.MaxLevel >= Spawner.MythicFrom) { mythic += l.Count(w => w.Kith.Species == 24); mythicOf += l.Count; }
                    foreach (var e in table) { double p = 100.0 * l.Count(w => w.Kith.Species == e.Species) / l.Count, off = Math.Abs(p - e.Percent); if (off > worstShare) { worstShare = off; where = $"{GameData.GetSpecies(e.Species).Name} in {z.Name}"; } var lv = l.Where(w => w.Kith.Species == e.Species).Select(w => w.Kith.Level).ToList(); if (lv.Count > 0) { if (lv.Min() < e.MinLevel || lv.Max() > e.MaxLevel) levels = false; worstLevel = Math.Max(worstLevel, Math.Abs(lv.Average() - (e.MinLevel + e.MaxLevel) / 2.0) / Math.Max(1, e.MaxLevel - e.MinLevel)); } }
                    double Rare(List<WildSpawn> q) => 100.0 * q.Sum(w => Kiths(w).Count(k => k.Species == table[^1].Species)) / q.Sum(w => Kiths(w).Count()); double rn = Rare(l), ro = Rare(o); rareNew += rn; rareOld += ro; worstRare = Math.Max(worstRare, Math.Abs(rn - ro)); double pp = 100.0 * l.Count(w => w.Partner is not null) / l.Count; worstPair = Math.Max(worstPair, Math.Abs(pp - Spawner.PairPercent(z))); if (z.MinLevel < 8 && pp > 0) simple = false;
                    foreach (var g in l.GroupBy(w => w.Band))
                    {
                        var m = g.ToList(); var c = m[0].Notable && m.Count == 1 ? Company.Loner : Habits.Of(m[0].Kith.Species).Company; if (m.Any(w => w.Of != m.Count) || m.Select(w => w.Place).Distinct().Count() != m.Count) order = false; if (m.Count > 1) grouped += m.Count; if (m.Any(w => w.Kith.Species == table[^1].Species || w.Kith.Species == 24) && m.Count > 1) rareAlone = false; var kinds = m.Select(w => w.Kith.Species).Distinct().ToList(); bool mixed = kinds.Count == 2 && GameData.GetSpecies(m[1].Kith.Species).EvolvesTo == m[0].Kith.Species; if (kinds.Count > 1 && !mixed) order = false; if (!mixed && m.Count > 2 && m.Any(w => w.Kith.Level > m[0].Kith.Level)) order = false; if (!mixed) { if (!sizes.TryGetValue(c, out var s)) sizes[c] = s = new(); s.Add(m.Count); }
                        for (int i = 0; i < m.Count; i++) for (int j = 0; j < i; j++) { float d = MathF.Sqrt((m[i].X - m[j].X) * (m[i].X - m[j].X) + (m[i].Z - m[j].Z) * (m[i].Z - m[j].Z)), gap = d - .45f * (GameData.GetSpecies(m[i].Kith.Species).HeightYalms * m[i].Size + GameData.GetSpecies(m[j].Kith.Species).HeightYalms * m[j].Size); nearest = MathF.Min(nearest, gap); if (gap < .3f) tight++; if (d > 14) wide++; }
                    }
                }
            Check("more kith: about twice as many meetings everywhere", dense / zones is > 1.9 and < 2.4, $"{dense / zones:0.00} times, {100 * grouped / meetings:0}% of them in company"); Check("each species keeps its share of all kith met", worstShare < 2.5, $"furthest from its table: {worstShare:0.0} points ({where})"); Check("levels stay inside the table's, and as evenly spread", levels && worstLevel < .12, $"average off by {100 * worstLevel:0}% of the range at most"); Check("the rare find is as rare among kith met", Math.Abs(rareNew - rareOld) / rareOld < .06 && worstRare < 1.2, $"{rareOld / zones:0.00}% before, {rareNew / zones:0.00}% now, {worstRare:0.0} points apart at most in one zone");
            Check("prismatic kith are as rare", Math.Abs(pris * (double)Spawner.PrismaticOdds / kith - 1) < .15, $"1 in {kith / Math.Max(1.0, pris):0} of {kith}, set at 1 in {Spawner.PrismaticOdds}"); Check("so is the mythic", Math.Abs(mythic * (double)Spawner.MythicOdds / mythicOf - 1) < .2, $"1 in {mythicOf / Math.Max(1.0, mythic):0} at night, set at 1 in {Spawner.MythicOdds}"); Check("as many meetings are with two, and none in the first zones", simple && worstPair < 1.6, $"{worstPair:0.0} points off at most"); Check("rare ones are always by themselves", rareAlone);
            Check("groups suit their kind, the biggest at their head", order && sizes[Company.Loner].All(n => n == 1) && sizes[Company.Pair].All(n => n == 2) && sizes[Company.Family].All(n => n is >= 3 and <= 5) && sizes[Company.Flock].All(n => n is >= 4 and <= 7)); Check("nobody stands in anybody, and nobody strays", tight == 0 && wide == 0, $"closest {nearest:0.00} apart, {tight} too close, {wide} too far");
        }
        // Quiet corners and busy ones
        {
            var z = Zones.Get(148, true)!; var by = new List<int>(); var b = new List<float>(); var l = new List<WildSpawn>(); for (int i = 0; i < 900; i++) { Spawner.SpawnsNear(148, 0, i % 30 * 180, i / 30 * 180, T0, false, 90, l); by.Add(l.Sum(w => Kiths(w).Count())); } for (int x = 0; x < 400; x++) for (int y = 0; y < 400; y++) b.Add(Spawner.Bustle(148, x, y, 20000)); by.Sort(); b.Sort();
            Check("busy meadows and quiet corners", by[45] is > 4 and < 20 && by[^45] > 40 && Math.Abs(b.Average() - 1) < .05, $"kith within 90 yalms: {by[45]} in a quiet spot, {by[450]} usually, {by[^45]} in a busy one; bustle {b[8000]:0.0} to {b[^8000]:0.0}, average {b.Average():0.00}");
        }
        // An hour of play
        {
            Console.WriteLine("  an hour of play, before -> now             fights       xp        rare met   rare seen  prismatic   mythic   kith around you"); bool xp = true, rare = true, pri = true, walk = true; foreach (var (id, night) in new[] { (148u, false), (141u, false), (155u, true), (614u, true), (1190u, false) }) foreach (bool fights in new[] { true, false })
                {
                    var z = Zones.Get(id, true)!; Play a = new(), b = new(); for (int s = 0; s < 40; s++) { a.Run(z, true, night, fights, 2, s); b.Run(z, false, night, fights, 2, s); } string F(double x, double y, string f) => (x / a.Hours).ToString(f) + " -> " + (y / b.Hours).ToString(f);
                    Console.WriteLine($"  {(fights ? "battling" : "walking "),-9}{z.Name,-28}{F(a.Fights, b.Fights, "0"),-13}{F(a.Xp, b.Xp, "0"),-17}{F(a.RareMet, b.RareMet, "0.0"),-13}{F(a.RareSeen, b.RareSeen, "0.0"),-13}{F(a.PrisSeen, b.PrisSeen, "0.000"),-18}{F(a.MythSeen, b.MythSeen, "0.00"),-14}{a.Around / a.Looks:0.0} -> {b.Around / b.Looks:0.0}");
                    if (fights) { xp &= b.Xp / a.Xp is > .9 and < 1.15; rare &= b.RareMet <= a.RareMet * 1.25 && b.RareMet >= a.RareMet * .55; pri &= b.PrisSeen <= a.PrisSeen * 1.05; } else walk &= b.RareSeen <= a.RareSeen * 1.6 && b.PrisSeen <= a.PrisSeen * 1.05;
                }
            Check("xp an hour hardly changes, because battles take the time", xp); Check("about as many rare kith an hour", rare); Check("no more prismatic kith an hour", pri); Check("and not too many for somebody who only walks and looks", walk);
        }
    }
}
