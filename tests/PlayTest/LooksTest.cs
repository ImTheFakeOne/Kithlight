using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
/// <summary>What a player really sees: from random spots in every zone, by day and by night, looking eight ways, how often is nobody within 40 yalms in the picture? Run alone with ONLY=looks.</summary>
static class LooksTest
{
    public sealed class Seen { public int Looks, Empty, Spots; public double Near, Within40; public int Special, Shown, Bare; public double Due; public double Bareness => 100.0 * Bare / Math.Max(1, Looks); public readonly List<int> Counts = new(); public double Share => 100.0 * Empty / Math.Max(1, Looks); public int At(double p) { Counts.Sort(); return Counts[(int)Math.Min(Counts.Count - 1, p * Counts.Count)]; } }
    static readonly FakeHost h = new() { World = new SoftLayer() }; static KithGame? g; static double t; static readonly List<WildSpawn> land = new();
    static KithGame Game()
    {
        if (g is not null) return g; g = new KithGame(h, new Settings { AutoJoin = false, BoldKith = false }, Directory.CreateTempSubdirectory().FullName, 5) { TimeSource = () => 1790000000 + (long)t }; g.Life.Unlimited = true; h.Territory = 148; g.Enter(); g.Save.Started = true; g.Save.Journey.Chapters.UnionWith([0, 1, 2, 3, 4, 5, 6, 7, 8]); /* the story is told already */ g.Save.Add(KithFactory.Create(1, 40, 3)); g.RefreshCompanion(); return g;
    }
    /// <summary>Goes to `spots` places far apart and looks round. How: 0 few, 1 normal, 2 many.</summary>
    public static Seen Measure(uint zone, bool night, int spots, int how, int seed = 1)
    {
        var g = Game(); var s = new Seen(); var r = new Random(seed * 7919 + (int)zone * 2 + (night ? 1 : 0)); h.Territory = zone; h.EorzeaHour = night ? 23 : 13; g.Cfg.WildKith = how;
        for (int i = 0; i < spots; i++)
        {
            float x = (float)(r.NextDouble() - .5) * 3000, z = (float)(r.NextDouble() - .5) * 3000; h.PlayerPos = new(x, FakeHost.H(x, z), z); for (int f = 0; f < 90; f++) { t += .05; g.Update(.05f); }
            Spawner.SpawnsNear(zone, 0, x, z, 1790000000 + (long)t, night, 50, land); foreach (var w in land) if (w.Tier <= how && Math.Sqrt((w.X - x) * (w.X - x) + (w.Z - z) * (w.Z - z)) is > 8 and < 40) s.Due += w.Partner is null ? 1 : 2; foreach (var w in land) if (w.Notable && Math.Sqrt((w.X - x) * (w.X - x) + (w.Z - z) * (w.Z - z)) > 9) { s.Special++; if (g.Wild.Any(q => q.Key == w.Id && !q.A.Hidden && q.A.Fade > .5f && q.A.Prismatic == w.Kith.Prismatic)) s.Shown++; }
            int n = 0; double near = 90; var at = new List<(Vector3 P, bool Fills)>(); foreach (var w in g.Wild) foreach (var a in new[] { w.A, w.Pal }) { if (a is null || a.Hidden) continue; float d = Vector2.Distance(new(a.Pos.X, a.Pos.Z), new(x, z)); near = Math.Min(near, d); if (d <= 40) { n++; at.Add((a.Mid, d <= 25 || KithModels.Get(a.Model).Height * a.Scale >= .9f)); } } s.Spots++; s.Near += near; s.Within40 += n; s.Counts.Add(n);
            for (int k = 0; k < 8; k++) { h.CamYaw = h.PlayerRot = k * MathF.PI / 4; s.Looks++; bool any = false, fills = false; foreach (var (p, f) in at) if (g.Stage.Project(p, out var q) && q.X is > 0 and < 1920 && q.Y is > 0 and < 1080) { any = true; fills |= f; } if (!any) s.Empty++; if (!fills) s.Bare++; }
        }
        return s;
    }
    public static string Line(Seen s) => $"{s.Bareness,3:0}% bare, {s.Share,2:0}% empty, {s.Within40 / s.Spots,4:0.0} within 40 ({s.At(.1)}-{s.At(.9)}), nearest {s.Near / s.Spots,4:0.0}, of {s.Due / s.Spots:0.0} due";
    public static int Run()
    {
        int fail = 0; void Check(string n, bool ok, string i) { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} looks: {n} {i}"); if (!ok) fail++; }
        var all = new List<(string N, Seen S)>(); foreach (var z in Zones.All.Where(z => z.Name != "").ToList()) foreach (bool night in new[] { false, true }) all.Add(($"{z.Name} by {(night ? "night" : "day")}", Measure(z.Territory, night, 80, 1))); var worst = all.MaxBy(a => a.S.Share); var least = all.MinBy(a => a.S.Within40); var most = all.MaxBy(a => a.S.Within40);
        // Since 0.6 the thickets hide half of those who used to stand about in the open.
        Check("in every zone, day and night, somebody is close by more often than not", worst.S.Share <= 52 && all.Average(a => a.S.Share) <= 40, $"nobody within 40 yalms in {all.Average(a => a.S.Share):0}% of looks, {worst.S.Share:0}% at worst ({worst.N}); {all.Count} times 80 spots, 8 ways"); var bare = all.MaxBy(a => a.S.Bareness); Check("somebody often fills the eye: within 25 yalms, or 40 if they are big", bare.S.Bareness <= 68 && all.Average(a => a.S.Bareness) <= 50, $"in all but {all.Average(a => a.S.Bareness):0}% of looks, {bare.S.Bareness:0}% at worst ({bare.N}); emptiest " + string.Join(", ", all.OrderByDescending(a => a.S.Bareness).Skip(1).Take(5).Select(a => $"{a.N} {a.S.Bareness:0}%"))); Check("usually four to nine within 40 yalms", all.All(a => a.S.At(.5) is >= 3 and <= 9), $"{least.S.Within40 / 80:0.0} ({least.N}) to {most.S.Within40 / 80:0.0} ({most.N}) on average, {all.Average(a => a.S.At(.1)):0}-{all.Average(a => a.S.At(.9)):0} at most spots, the nearest {all.Average(a => a.S.Near) / 80:0} yalms off");
        int due = all.Sum(a => a.S.Special), there = all.Sum(a => a.S.Shown); Check("a special kith within 50 yalms is there to be seen", due > 100 && there >= due * .9, $"{there} of {due}");
        foreach (uint z in new uint[] { 148, 155, 1187 }) { Seen f = Measure(z, false, 40, 0), u = Measure(z, false, 40, 1), m = Measure(z, false, 40, 2); Check($"few is calmer and many livelier, close by, in {Zones.Get(z, true)!.Name}", f.Within40 < u.Within40 * .7 && m.Within40 > u.Within40 * 1.5, $"{f.Within40 / 40:0.0}, {u.Within40 / 40:0.0} and {m.Within40 / 40:0.0} within 40, {f.Bareness:0}%, {u.Bareness:0}% and {m.Bareness:0}% of looks bare"); } return fail;
    }
    public static void Show() { Measure(612, false, 60, 1); Console.WriteLine("  turned down in The Fringes, by step: " + string.Join(" ", Game().Life.Refused)); foreach (uint z in new uint[] { 148, 141, 145, 137, 155, 612, 1187 }) for (int how = 0; how < 3; how++) Console.WriteLine($"  {Zones.Get(z, true)!.Name,-28}{new[] { "few", "normal", "many" }[how],-7} day {Line(Measure(z, false, 60, how))}   night {Line(Measure(z, true, 60, how))}"); }
}
