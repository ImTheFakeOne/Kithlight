using Kithlight.Core;
/// <summary>An hour of play now, against an hour by the rules of 0.4, which are kept here as they were: xp, rare finds, prismatic kith. Everybody is on foot, at a run.</summary>
static class HourTest
{
    const int Slot = 900; const long T0 = 1790000000; const double Fight = 45; const float Pace = 6;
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

    /// <summary>Hunts: goes for whoever is nearest, a rare one first, and walks about in thickets on the way. Travels: keeps to the road from place to place, through whatever thicket lies on it. Looks: the same, but round the thickets, and battles nobody.</summary>
    public enum Style { Hunts, Travels, Looks }
    public sealed class Play
    {
        public double Hours, Fights, Hidden, Kith, Xp, RareMet, RareSeen, PrisDue, Looks, Around, Inside;
        readonly Dictionary<(long, long, int), (long Slot, List<WildSpawn> L)> cells = new(); readonly HashSet<string> done = new(), seen = new();
        public void Run(ZoneInfo z, bool old, bool night, Style style, double hours, int seed)
        {
            var r = new Random(seed); double t = 0, end = hours * 3600; var stops = Areas.In(z.Territory).ToList(); var goal = stops[r.Next(stops.Count)]; float x = goal.X, y = goal.Z; int lv = (z.MinLevel + z.MaxLevel) / 2; var table = Spawner.Table(z, night); int rare = table[^1].Species; Hours += hours; var near = new List<(WildSpawn W, float D)>(); var steps = new Footsteps(r.NextDouble); var close = new List<ThicketSite>(); Thicket? turn = null; float ang = (float)r.NextDouble() * 6.28f; double tired = 0, look = 0; if (old && style == Style.Hunts) { x = seed * 3000; y = 0; }
            var stand = LandTest.Standing(z.Territory, .3, 3); void Meet(WildSpawn w, bool hidden) { Fights++; if (hidden) Hidden++; t += Fight; steps.Rest(); foreach (var k in Kiths(w)) { Kith++; Xp += KithFactory.XpReward(k, lv, true); if (k.Species == rare || k.Species == 24) RareMet++; if (hidden) { PrisDue += 1.0 / Spawner.PrismaticOdds; if (k.Species == rare) RareSeen++; } } }
            while (t < end)
            {
                near.Clear(); float reach = old ? 48 : 75, cell = old ? 26 : Spawner.Nest; long at = T0 + seed * 612_345L + (long)t; /* every run on a day of its own */ long c(float v) => (long)MathF.Floor(v / cell);
                for (long cx = c(x - reach - 7); cx <= c(x + reach + 7); cx++) for (long cz = c(y - reach - 7); cz <= c(y + reach + 7); cz++) for (int kind = 0; kind < (old ? 1 : 2); kind++)
                        {
                            long slot = old ? at / Slot : Spawner.SlotOf(z.Territory, cx, cz, at, kind == 1); if (!cells.TryGetValue((cx, cz, kind), out var e) || e.Slot != slot) { var l = new List<WildSpawn>(); if (old) Old(z, cx, cz, slot, night, l); else if (kind == 0) { Spawner.Nestful(z, 0, cx, cz, slot, night, l); l.RemoveAll(w => w.Tier > 1); } else Spawner.Special(z, 0, cx, cz, slot, night, l); cells[(cx, cz, kind)] = e = (slot, l); }
                            foreach (var w in e.L) { float d = MathF.Sqrt((w.X - x) * (w.X - x) + (w.Z - y) * (w.Z - y)); if (d > (w.Notable && !old ? Spawner.SpecialFrom : reach) || done.Contains(w.Id)) continue; near.Add((w, d)); }
                        }
                Looks++; Around += near.Where(n => n.D <= 40).Sum(n => Kiths(n.W).Count()); foreach (var (w, _) in near) if (seen.Add(w.Id)) { int n = Kiths(w).Count(k => k.Species == rare); RareSeen += n; if (old) PrisDue += Kiths(w).Count() / (double)Spawner.PrismaticOdds; else if (w.Notable) PrisDue += n * 100.0 / table[^1].Percent / Spawner.PrismaticOdds; }
                t += 1; var patch = old ? null : stand.FirstOrDefault(q => q.Holds(x, y)); float to = Pace; void Go(float gx, float gz) { float dx = gx - x, dz = gz - y, d = MathF.Sqrt(dx * dx + dz * dz); if (d < .01f) return; float s = MathF.Min(1, to / d); x += dx * s; y += dz * s; if (patch is null) { steps.Step(0, false); return; } if (style == Style.Looks) return; Inside += d * s; if (steps.Step(d * s, true)) Meet(Spawner.Meet(z, patch, night, r.NextInt64()), true); }
                if (style == Style.Hunts)
                {
                    var best = near.OrderBy(n => n.W.Notable ? n.D - 1000 : n.D).FirstOrDefault(); if (best.W is { Notable: true } || best.W is not null && (old || patch is null && best.D < stand.Min(q => MathF.Sqrt((q.X - x) * (q.X - x) + (q.Z - y) * (q.Z - y)) - q.Radius))) { if (best.D > 6) { Go(best.W!.X, best.W.Z); continue; } done.Add(best.W!.Id); Meet(best.W, false); continue; }
                    if (!old)
                    {
                        // Nobody nearer than the next thicket: walk about in there, and on to another after a few meetings.
                        if (patch is null || turn == patch && t > tired) { if (patch is not null) turn = null; var next = stand.Where(q => q != patch).OrderBy(q => MathF.Sqrt((q.X - x) * (q.X - x) + (q.Z - y) * (q.Z - y)) + r.Next(40)).First(); Go(next.X, next.Z); if (next.Holds(x, y)) { turn = next; tired = t + 240; } continue; }
                        turn = patch; ang += 1.3f; Go(patch.X + MathF.Cos(ang) * patch.Radius * .6f, patch.Z + MathF.Sin(ang) * patch.Radius * .6f); continue;
                    }
                }
                // By the old rules somebody hunting wandered off across the open land, where nobody had been beaten yet.
                if (old && style == Style.Hunts) { if (t > look) { look = t + 20; ang += (float)(r.NextDouble() - .5) * 1.2f; } x += MathF.Cos(ang) * Pace; y += MathF.Sin(ang) * Pace; continue; }
                if (MathF.Abs(goal.X - x) + MathF.Abs(goal.Z - y) < 12) { var from = goal; goal = stops.Where(a => a != from).OrderBy(a => MathF.Sqrt((a.X - x) * (a.X - x) + (a.Z - y) * (a.Z - y)) * (.5 + r.NextDouble())).First(); } Go(goal.X, goal.Z);
            }
        }
    }
    public static void Run(Action<string, bool, string> check)
    {
        void Check(string n, bool ok, string i = "") => check(n, ok, i); var log = new List<(Style S, Play A, Play B)>();
        Console.WriteLine("  an hour of play, before -> now             battles             xp                 rare met       rare seen      prismatic seen   kith within 40"); foreach (var (id, night) in new[] { (148u, false), (134u, false), (141u, true), (137u, true), (155u, false), (614u, true), (1190u, false) }) foreach (var style in new[] { Style.Hunts, Style.Travels, Style.Looks })
            {
                var z = Zones.Get(id, true)!; Play a = new(), b = new(); for (int s = 0; s < 60; s++) { a.Run(z, true, night, style, 2, s); b.Run(z, false, night, style, 2, s); } log.Add((style, a, b)); string F(double x, double y, string f) => (x / a.Hours).ToString(f) + " -> " + (y / b.Hours).ToString(f);
                Console.WriteLine($"  {style,-8}{z.Name,-28}{F(a.Fights, b.Fights, "0") + $" ({b.Hidden / b.Hours:0} hidden)",-22}{F(a.Xp, b.Xp, "0"),-19}{F(a.RareMet, b.RareMet, "0.0"),-15}{F(a.RareSeen, b.RareSeen, "0.0"),-15}{F(a.PrisDue, b.PrisDue, "0.000"),-17}{a.Around / a.Looks:0.0} -> {b.Around / b.Looks:0.0}");
            }
        double R(Style s, Func<Play, double> f) => log.Where(l => l.S == s).Sum(l => f(l.B)) / log.Where(l => l.S == s).Sum(l => f(l.A)); double xp = log.Where(l => l.S == Style.Hunts).Min(l => l.B.Xp / l.A.Xp), xq = log.Where(l => l.S == Style.Hunts).Max(l => l.B.Xp / l.A.Xp);
        Check("xp an hour is what it was, for whoever battles", xp > .85 && xq < 1.15, $"{xp:0.00} to {xq:0.00} times"); Check("as many rare finds an hour, met by battling", R(Style.Hunts, p => p.RareMet) is > .8 and < 1.25, $"{R(Style.Hunts, p => p.RareMet):0.00} times"); Check("and seen by walking", R(Style.Looks, p => p.RareSeen) is > .8 and < 1.25 && R(Style.Travels, p => p.RareSeen) is > .8 and < 1.3, $"{R(Style.Looks, p => p.RareSeen):0.00} times, {R(Style.Travels, p => p.RareSeen):0.00} through the thickets"); Check("prismatic kith too", R(Style.Hunts, p => p.PrisDue) is > .7 and < 1.3 && R(Style.Looks, p => p.PrisDue) is > .8 and < 1.25, $"{R(Style.Hunts, p => p.PrisDue):0.00}, {R(Style.Travels, p => p.PrisDue):0.00} and {R(Style.Looks, p => p.PrisDue):0.00} times");
        double met = log.Where(l => l.S == Style.Travels).Sum(l => l.B.Hidden) / log.Where(l => l.S == Style.Travels).Sum(l => l.B.Hours), rate = log.Sum(l => l.B.Inside) / log.Sum(l => l.B.Hidden); Check("a road is not a string of battles", met is > 3 and < 25, $"{met:0.0} hidden meetings an hour for somebody who never goes round a thicket; one in {rate:0} yalms inside, all told");
        double half = log.Where(l => l.S == Style.Looks).Average(l => l.B.Around / l.B.Looks); Check("about half as many out in the open", half is > 5 and < 11, $"{half:0.0} within 40 yalms along the roads, it was about 15");
    }
}
