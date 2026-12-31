using Kithlight.Core;
/// <summary>How many wild kith there are and how they stand together, on FFXIV's own maps. The special ones are measured against the spawner of 0.4, kept here as it was.</summary>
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
        // What fills the land, over every zone, by day and night
        {
            double worstShare = 0, worstLevel = 0, worstPair = 0, grouped = 0, meetings = 0, few = 0, usual = 0; string where = "", thin = ""; int tight = 0, wide = 0; bool levels = true, simple = true, order = true, plain = true; float nearest = 9; double fewest = 99, most = 0; var sizes = new Dictionary<Company, int[]>(); long draws = 0, pris = 0, night40 = 0, mythic = 0, rares = 0, oldRares = 0, oldPris = 0, oldMythic = 0; double lean = 0, set = 0;
            foreach (var z in Zones.All) foreach (bool night in new[] { false, true })
                {
                    var table = Spawner.Table(z, night); var last = table[^1].Species; var l = new List<WildSpawn>(); const int N = 144; /* the whole of a map */ for (long cx = -N / 2; cx < N / 2; cx++) for (long cz = -N / 2; cz < N / 2; cz++) Spawner.Nestful(z, 0, cx, cz, 5, night, l); double land = N * N * Spawner.Nest * Spawner.Nest, disc = Math.PI * 1600;
                    double near = l.Where(w => w.Tier < 2).Sum(w => Kiths(w).Count()) * disc / land; if (near < fewest) { fewest = near; thin = z.Name; } most = Math.Max(most, near); few += l.Count(w => w.Tier == 0); usual += l.Count(w => w.Tier < 2); meetings += l.Count; if (l.Any(w => w.Notable || Kiths(w).Any(k => k.Prismatic || k.Species == last || k.Species == 24))) plain = false;
                    foreach (var e in table.SkipLast(1)) { double share = 100.0 * e.Percent / (100 - table[^1].Percent), p = 100.0 * l.Count(w => w.Kith.Species == e.Species) / l.Count, off = Math.Abs(p - share); if (off > worstShare) { worstShare = off; where = $"{GameData.GetSpecies(e.Species).Name} in {z.Name}"; } var lv = l.Where(w => w.Kith.Species == e.Species).Select(w => w.Kith.Level).ToList(); if (lv.Count > 0) { if (lv.Min() < e.MinLevel || lv.Max() > e.MaxLevel) levels = false; worstLevel = Math.Max(worstLevel, Math.Abs(lv.Average() - (e.MinLevel + e.MaxLevel) / 2.0) / Math.Max(1, z.MaxLevel - z.MinLevel)); } }
                    double pp = 100.0 * l.Count(w => w.Partner is not null) / l.Count; worstPair = Math.Max(worstPair, Math.Abs(pp - Spawner.PairPercent(z))); if (z.MinLevel < 8 && pp > 0) simple = false;
                    foreach (var g in l.GroupBy(w => w.Band))
                    {
                        var m = g.ToList(); if (m.Any(w => w.Of != m.Count || w.Tier != m[0].Tier) || m.Select(w => w.Place).Distinct().Count() != m.Count) order = false; if (m.Count > 1) grouped += m.Count; var kinds = m.Select(w => w.Kith.Species).Distinct().ToList(); bool mixed = kinds.Count == 2 && GameData.GetSpecies(m[1].Kith.Species).EvolvesTo == m[0].Kith.Species; if (kinds.Count > 1 && !mixed || !mixed && m.Any(w => w.Kith.Level > m[0].Kith.Level)) order = false; if (!mixed) { var c = Habits.Of(m[0].Kith.Species).Company; if (!sizes.TryGetValue(c, out var s)) sizes[c] = s = new int[9]; s[m.Count]++; }
                        for (int i = 0; i < m.Count; i++) for (int j = 0; j < i; j++) { float d = MathF.Sqrt((m[i].X - m[j].X) * (m[i].X - m[j].X) + (m[i].Z - m[j].Z) * (m[i].Z - m[j].Z)), gap = d - .45f * (GameData.GetSpecies(m[i].Kith.Species).HeightYalms * m[i].Size + GameData.GetSpecies(m[j].Kith.Species).HeightYalms * m[j].Size); nearest = MathF.Min(nearest, gap); if (gap < .3f) tight++; if (d > 14) wide++; }
                    }
                    // The special ones, against 0.4 on the same amount of land
                    var sp = new List<WildSpawn>(); for (int slot = 0; slot < 9; slot++) for (long cx = -N / 2; cx < N / 2; cx++) for (long cz = -N / 2; cz < N / 2; cz++) { Spawner.Special(z, 0, cx, cz, slot, night, sp); if (slot == 0) { set++; lean += Thickets.Draws(z.Territory, (cx + .5f) * Spawner.Nest, (cz + .5f) * Spawner.Nest) ? Spawner.SpecialGathered : Spawner.SpecialOpen; } } if (sp.Any(w => !w.Notable || !Kiths(w).Any(k => k.Prismatic || k.Species == last || k.Species == 24))) plain = false; pris += sp.Sum(w => Kiths(w).Count(k => k.Prismatic)); rares += sp.Sum(w => Kiths(w).Count(k => k.Species == last)); mythic += sp.Count(w => w.Kith.Species == 24);
                    var o = new List<WildSpawn>(); int M = (int)Math.Round(N * Spawner.Nest / 26); for (int slot = 0; slot < 9; slot++) for (long cx = 0; cx < M; cx++) for (long cz = 0; cz < M; cz++) Old(z, cx, cz, slot, night, o); oldPris += o.Sum(w => Kiths(w).Count(k => k.Prismatic)); oldRares += o.Sum(w => Kiths(w).Count(k => k.Species == last)); oldMythic += o.Count(w => w.Kith.Species == 24);
                }
            Check("enough kith in every zone, day and night", fewest > 3.5 && most < 10, $"{fewest:0.0} ({thin}) to {most:0.0} within 40 yalms on average, {100 * grouped / meetings:0}% of them in company"); Check("few is half as many, and many twice", usual / few is > 1.9 and < 2.1 && meetings / usual is > 1.9 and < 2.1, $"{few / usual:0.00} and {meetings / usual:0.00}");
            Check("ordinary kith are never special, and the special ones always are", plain); Check("each ordinary species keeps its share", worstShare < 3, $"furthest from its table: {worstShare:0.0} points ({where})"); Check("levels stay inside the table's, and lean neither way", levels && worstLevel < .3, $"average off by {100 * worstLevel:0}% of the zone's range at most"); Check("as many meetings are with two, and none in the first zones", simple && worstPair < 2, $"{worstPair:0.0} points off at most");
            Check("rare, prismatic and mythic kith come in the proportions of 0.4", new[] { (rares, oldRares, .04), (pris, oldPris, .15), (mythic, oldMythic, .15) }.All(q => Math.Abs(q.Item1 / (double)q.Item2 / (Spawner.SpecialShare * lean / set) - 1) < q.Item3), $"on the same land at one time {(double)rares / oldRares:0.00}, {(double)pris / oldPris:0.00} and {(double)mythic / oldMythic:0.00} times as many, set at {Spawner.SpecialShare * lean / set:0.00} over a whole map");
            Check("groups suit their kind, the biggest at their head", order && sizes[Company.Loner][1] > 0 && sizes[Company.Loner].Skip(2).Sum() == 0 && sizes[Company.Pair].Skip(3).Sum() == 0 && sizes[Company.Family].Skip(5).Sum() == 0 && sizes[Company.Flock].Skip(6).Sum() == 0, string.Join(", ", sizes.OrderBy(q => q.Key).Select(q => $"{q.Key} {string.Join("/", q.Value.Skip(1).Take(5))}"))); Check("nobody stands in anybody, and nobody strays", tight == 0 && wide == 0, $"closest {nearest:0.00} apart, {tight} too close, {wide} too far");
        }
        // Quiet corners and busy ones
        {
            var by = new List<int>(); var b = new List<float>(); var l = new List<WildSpawn>(); for (int i = 0; i < 2500; i++) { Spawner.SpawnsNear(148, 0, (i % 50 - 25) * 36, (i / 50 - 25) * 36, T0, false, 40, l); by.Add(l.Where(w => w.Tier < 2).Sum(w => Kiths(w).Count())); } for (int x = 0; x < 400; x++) for (int y = 0; y < 400; y++) b.Add(Spawner.Bustle(148, x, y, 20000)); by.Sort(); b.Sort();
            Check("busy meadows and quiet corners", by[250] is >= 1 and < 9 && by[^250] >= by[250] * 1.5 + 2 && Math.Abs(b.Average() - 1) < .05, $"kith within 40 yalms: {by[250]} in a quiet spot, {by[1250]} usually, {by[^250]} in a busy one; bustle {b[8000]:0.0} to {b[^8000]:0.0}, average {b.Average():0.00}");
        }
        // What an hour of play brings is measured in tests/WildsTest, thickets and all.
    }
}
