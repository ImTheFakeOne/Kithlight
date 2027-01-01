using Kithlight.Core;
/// <summary>Where thickets stand and what the areas are like, in every zone, by the rules alone.</summary>
static class LandTest
{
    static float Far(Thicket a, Thicket b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Z - b.Z) * (a.Z - b.Z));
    /// <summary>Who stands when the ground says no to this share of all sites, by the rule the live game goes by.</summary>
    public static List<Thicket> Standing(uint zone, double lost, int seed)
    {
        var r = new Random(seed); var up = new HashSet<ThicketSite>(); foreach (var s in Thickets.In(zone)) if (r.NextDouble() >= lost && !s.Before.Any(up.Contains)) up.Add(s); return up.Select(s => s.Thicket).ToList();
    }
    public static void Run(Action<string, bool, string> check)
    {
        void Check(string n, bool ok, string i = "") => check(n, ok, i);
        int fewest = 999, most = 0, spare = 999, total = 0; string where = ""; float closest = 999, aether = 999, exit = 999; double within = 1, alone = 0, middle = 0, half = 1; bool sizes = true, fits = true; var kinds = new Dictionary<ThicketKind, int>(); string lines = "", unlike = ""; int fewKinds = 9;
        foreach (var z in Zones.All)
        {
            var all = Thickets.In(z.Territory); var first = all.Where(s => s.Rank == 0).Select(s => s.Thicket).ToList(); total += first.Count; if (first.Count < fewest) { fewest = first.Count; where = z.Name; } most = Math.Max(most, first.Count); spare = Math.Min(spare, all.Count - first.Count); sizes &= all.All(s => s.Thicket.Radius is >= 5 and <= 11);
            foreach (double lost in new[] { 0, .3, .5 })
            {
                var l = Standing(z.Territory, lost, 7); var near = l.Select(t => l.Where(o => o != t).Min(o => Far(t, o))).ToList(); closest = Math.Min(closest, near.Min()); if (lost == 0) { within = Math.Min(within, near.Count(d => d is >= 45 and <= 80) / (double)near.Count); middle += near.Average(); alone += near.Count(d => d > 80); } else if (lost == .5) half = Math.Min(half, l.Count / (double)first.Count);
            }
            var land = PlaceTable(z.Territory); foreach (var s in all) { foreach (var (x, y) in land.Aetherytes) aether = Math.Min(aether, MathF.Sqrt((s.Thicket.X - x) * (s.Thicket.X - x) + (s.Thicket.Z - y) * (s.Thicket.Z - y)) - s.Thicket.Radius); foreach (var (x, y) in land.Exits) exit = Math.Min(exit, MathF.Sqrt((s.Thicket.X - x) * (s.Thicket.X - x) + (s.Thicket.Z - y) * (s.Thicket.Z - y)) - s.Thicket.Radius); }
            var here = first.GroupBy(t => t.Kind).ToDictionary(g => g.Key, g => g.Count()); foreach (var (k, n) in here) kinds[k] = kinds.GetValueOrDefault(k) + n; if (here.Count < fewKinds) { fewKinds = here.Count; unlike = z.Name; } if (Environment.GetEnvironmentVariable("SAY") == "1") lines += $"  {z.Name,-28}{first.Count,4} and {all.Count - first.Count,3} spare  {string.Join(", ", here.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}"))}\n";
            // From FFXIV's places: how far to the nearest thicket from any of them
            fits &= all.All(s => MathF.Abs(s.Thicket.X) <= 1000 && MathF.Abs(s.Thicket.Z) <= 1000);
        }
        Console.Write(lines); Check("every zone has enough thickets", fewest >= 40, $"{fewest} ({where}) to {most}, {total} in {Zones.All.Count} zones, and at least {spare} spare sites each"); Check("they stand 45 to 80 yalms apart", closest >= 45 && within > .85, $"never nearer than {closest:0.0}, {100 * within:0}% within 80 of the next at worst, {middle / Zones.All.Count:0} on average");
        Check("clear of aetherytes and ways out", aether >= 25 && exit >= 15, $"{aether:0.0} and {exit:0.0} yalms from edge at least"); Check("of a fair size, inside the map", sizes && fits); Check("half the ground being bad still leaves enough", half > .5, $"{100 * half:0}% of the usual number at worst"); Check("every kind grows somewhere, and no zone is all one", kinds.Count == 8 && fewKinds >= 2, string.Join(", ", kinds.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")) + $"; fewest in {unlike}: {fewKinds}");
        // Always the same: a fingerprint of all of them. If this changes, thickets have moved for everybody: raise Wire.Version, then put the new number here.
        long mark = 17; foreach (var z in Zones.All) foreach (var s in Thickets.In(z.Territory)) mark = Rng.Hash(mark, (long)(s.Thicket.X * 4), (long)(s.Thicket.Z * 4), (long)(s.Thicket.Radius * 4), (long)s.Thicket.Kind, s.Rank, s.Thicket.Seed, s.Before.Length); Check("always in the same places", mark == Mark, $"fingerprint {mark}");
        // Nowhere but in the wild: every number FFXIV has or may have that isn't one of our fields, asked before anybody has said what it is
        {
            var fields = Zones.All.Select(z => z.Territory).ToHashSet(); string bad = ""; int asked = 0; var near = new List<ThicketSite>(); var kith = new List<WildSpawn>(); var sights = new List<Sight>();
            for (uint t = 0; t < 1500; t++) { if (fields.Contains(t)) continue; asked++; Thickets.Near(t, 0, 0, 2000, near); Spawner.SpawnsNear(t, 0, 0, 0, 1790000000, t % 2 == 0, 120, kith); Spawner.SightsNear(t, 0, 0, 0, 1790000000, 120, sights); bool draws = false; for (int i = -20; i <= 20; i++) draws |= Thickets.Draws(t, i * 31, i * 17); if (Thickets.In(t).Count + near.Count + kith.Count + sights.Count > 0 || draws || Zones.Get(t, false) is not null) bad += $" {t}"; }
            Check("nothing but in the fields: no thicket, no wild kith", bad == "" && asked > 1400 && fields.Count == Zones.All.Count, $"{asked} other lands, cities, wards and inns among them{bad}"); Check("a city is none, whoever says so", Journey.Cities.Keys.All(c => Zones.Get(c, true) is null && Thickets.In(c).Count == 0), $"{Journey.Cities.Count} cities");
            Check("every thicket the story asks for stands in a field", Journey.Book.Quests.SelectMany(q => q.Steps).Where(s => s.Kind == StepKind.Thicket).All(s => fields.Contains(s.At.Territory) && Thickets.In(s.At.Territory).Count(x => x.Rank == 0) >= 10 * s.Count), $"{Journey.Book.Quests.SelectMany(q => q.Steps).Count(s => s.Kind == StepKind.Thicket)} steps ask for a thicket, all in fields");
            bool none = Thickets.In(99999).Count == 0; Zones.Get(99999, true); Check("an open field FFXIV adds gets some too, once the host has said it is one", none && Thickets.In(99999).Count > 40 && Areas.At(99999, 0, 0) is null, $"{Thickets.In(99999).Count}");
        }

        // Areas
        int a0 = 999, a1 = 0; bool inside = true, rises = true, names = true, folk = true; double lift = 9; string flat = ""; foreach (var z in Zones.All)
        {
            var l = Areas.In(z.Territory); a0 = Math.Min(a0, l.Count); a1 = Math.Max(a1, l.Count); inside &= l.All(a => a.MinLevel >= z.MinLevel && a.MaxLevel <= z.MaxLevel && a.MinLevel <= a.MaxLevel); names &= l.Select(a => a.Key).Distinct().Count() == l.Count && l.All(a => Areas.At(z.Territory, a.X, a.Z) == a); int lo = l.Min(a => a.MinLevel), hi = l.Max(a => a.MaxLevel); if (lo != z.MinLevel || hi != z.MaxLevel) { rises = false; flat += $" {z.Name} {lo}-{hi}"; } lift = Math.Min(lift, (l.Max(a => a.MinLevel) - lo) / (double)Math.Max(1, z.MaxLevel - z.MinLevel));
            foreach (var a in l) foreach (bool night in new[] { false, true }) { var t = Areas.Table(a, night); folk &= t.Count >= 5 && t.Sum(e => e.Percent) is >= 99 and <= 101 && t[^1].Species == Spawner.Table(z, night)[^1].Species && t[^1].Percent == Spawner.Table(z, night)[^1].Percent && t.All(e => e.MinLevel <= e.MaxLevel); }
        }
        Check("areas in every zone, each with a name", a0 >= 8 && names, $"{a0} to {a1}, {Zones.All.Sum(z => Areas.In(z.Territory).Count)} in all"); Check("levels rise from the zone's lowest to its highest", inside && rises, $"{flat}"); Check("and each says who may live there", folk); foreach (uint id in new uint[] { 148, 134, 141 }) Console.WriteLine($"  {Zones.Get(id, true)!.Name}: " + string.Join(", ", Areas.In(id).OrderBy(a => a.MinLevel).Select(a => $"{a.Key} {a.MinLevel}-{a.MaxLevel}")));

        // Meetings by steps, for whoever stays inside and whoever crosses one after another
        {
            var r = new Random(5); double Rate(Func<Random, float> cross, out float soonest, out float after) { var f = new Footsteps(r.NextDouble); double walked = 0; int met = 0; float since = 0, last = 99; soonest = after = 99; while (met < 6000) { float left = cross(r), into = 0; f.Step(0, false); while (left > 0) { float s = MathF.Min(left, .1f); left -= s; into += s; since += s; walked += s; if (f.Step(s, true)) { met++; soonest = MathF.Min(soonest, into); after = MathF.Min(after, since); since = 0; } } last = into; } return walked / met; }
            double stay = Rate(_ => 5000, out _, out float a1x), through = Rate(q => 8 + q.NextSingle() * 12, out float s2, out float a2x); Check("a meeting in every 25 to 40 yalms walked inside", stay is > 25 and < 40 && through is > 25 and < 40, $"{stay:0} when walking about in one, {through:0} when crossing them"); Check("never in the first 4 yalms, nor in the 12 after a battle", s2 >= 4 && Math.Min(a1x, a2x) >= 12, $"{s2:0.0} and {Math.Min(a1x, a2x):0.0}");
            var still = new Footsteps(r.NextDouble); bool any = false; for (int i = 0; i < 100000; i++) any |= still.Step(0, true); Check("standing still wakes nobody", !any);
        }
        // Who jumps out
        {
            var r = new Random(9); int n = 0, rare = 0, pris = 0, two = 0, home = 0, usual = 0; bool levels = true; foreach (var z in Zones.All) foreach (bool night in new[] { false, true }) foreach (var s in Thickets.In(z.Territory).Take(20)) { var t = Spawner.Table(z, night); var a = Areas.At(z.Territory, s.Thicket.X, s.Thicket.Z)!; var (e1, _) = Thickets.Likes(s.Thicket.Kind); home += t.SkipLast(1).Where(e => GameData.GetSpecies(e.Species).Primary == e1).Sum(e => e.Percent) * 30; for (int i = 0; i < 30; i++) { var w = Spawner.Meet(z, s.Thicket, night, r.NextInt64()); n++; if (w.Kith.Species == t[^1].Species) rare++; if (GameData.GetSpecies(w.Kith.Species).Primary == e1) usual++; if (w.Partner is not null) two++; if (w.Kith.Prismatic) pris++; if (w.Kith.Species != 24 && Areas.Within(t.First(e => e.Species == w.Kith.Species), a) is var b && (w.Kith.Level < b.MinLevel || w.Kith.Level > b.MaxLevel)) levels = false; } }
            Check("the thicket leans who jumps out, at the levels of the area", levels && usual / (home / 100.0) is > 1.15 and < 1.7, $"{usual / (home / 100.0):0.00} times as many of its first element, {100.0 * rare / n:0.0}% rare finds, {100.0 * two / n:0}% pairs, {pris} prismatic in {n}");
        }
    }
    const long Mark = 3694765643532009910;
    static (List<(float, float)> Aetherytes, List<(float, float)> Exits) PlaceTable(uint t) => (Areas.In(t).Where(a => a.Aetheryte).Select(a => (a.X, a.Z)).ToList(), Exits(t));
    static List<(float, float)> Exits(uint t) => Areas.ExitsOf(t).ToList();
}
