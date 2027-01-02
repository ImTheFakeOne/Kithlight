using System.Numerics; using Kithlight.Core; using Kithlight.Render;
/// <summary>Thickets on the meadow, by numbers: nothing on bare ground, the meadow's own grass grown tall, and no edge anybody could point at.</summary>
static partial class Program
{
    static MeadowSpot Spot(Thicket t, Vector3 at) => new() { At = at, R = t.Radius, EdgeA = t.Seed % 628 / 100f, EdgeB = t.Seed / 628 % 628 / 100f, Wild = 1, Part = ThicketPainter.Part(t.Kind), Height = 1, Reach = t.Radius + 3 };
    static ThicketGarden Planted(IMeadowSource land, Thicket t, bool barren) { var under = MeadowPatch.Under(land, t, barren); var d = new ThicketDraw { Shape = t, Land = under, Ground = under.Heights(t, out int side), Side = side, Alpha = 1 }; var g = new ThicketGarden(); g.Set(d); g.Run(); if (g.Fault is { } f) throw new Exception(f); return g; }
    static void Wilds()
    {
        {   // Across a road, at a pond, round a wall, on rock: not one plant where the meadow has none
            var land = new Land(); int n = 0, bare = 0, off = 0; var times = new List<double>(); int most = 0; foreach (var (x, z) in new[] { (0f, Land.Road(0) + 2), (-14, -19), (34, -24), (-22, -24), (55, -84), (70, -80), (-60, Land.Road(-60)) }) foreach (var k in Enum.GetValues<ThicketKind>())
            {
                var t = new Thicket("t", 1, x, z, 10.5f, k, (uint)k * 7717 + 5); var w = System.Diagnostics.Stopwatch.StartNew(); var g = Planted(land, t, false); times.Add(w.Elapsed.TotalMilliseconds); most = Math.Max(most, g.Count); for (int i = 0; i < g.Count; i++) { var at = g.Stands[i].At; float px = t.X + at.X, pz = t.Z + at.Z; n++; int ix = (int)MathF.Round(px), iz = (int)MathF.Round(pz); var tile = land.Tile((int)MathF.Floor(px / 32), (int)MathF.Floor(pz / 32))!; if (tile.Cover[(iz - tile.Z * 32) * 33 + ix - tile.X * 32] == 0) bare++; if (MathF.Abs(at.Y + g.Mid.Y - Land.Height(px, pz)) > .06f) off++; }
            }
            Ok(n > 50_000 && bare == 0 && off < n * .002, $"{n:N0} plants of thickets across a road, a pond, walls and rock: {bare} stand where the meadow has none, {off} off the ground; {most:N0} at most in one, {times.Order().ElementAt(times.Count / 2):F1} ms to plant one");
            var sand = new Land { Sand = true }; var s = Planted(sand, new Thicket("s", 1, 0, Land.Road(0) + 7, 10, ThicketKind.EmberBrush, 77), true); int road = 0; for (int i = 0; i < s.Count; i++) if (sand.WildAt(MathF.Round(s.Stands[i].At.X), MathF.Round(s.Stands[i].At.Z + Land.Road(0) + 7)) == 0) road++; Ok(s.Count > 1000 && road == 0, $"on sand, where no meadow grows, it brings its own {s.Count:N0} plants, {road} on the road");
        }
        {   // Who stands there: a quarter to a third is the kind's own
            var land = new Land(MeadowKind.Lush); var g = new MeadowGarden(); string said = ""; bool fine = true; const float Shown = .5f; foreach (var k in Enum.GetValues<ThicketKind>())
            {
                var t = new Thicket("t", 1, 8, 4, 10, k, (uint)k * 97 + 3); float E(float x, float z) => t.Growth(x, z); int grass = 0, own = 0, drift = 0; for (int x = -1; x <= 0; x++) for (int z = -1; z <= 0; z++) foreach (var (at, q) in Grow(land, x, z, g)) if (E(at.X, at.Z) > .5f && (q.W >> 16 & 4095) / 4095f < Shown) grass++; var o = Planted(land, t, false); foreach (var q in o.Tiles) if (q.Layer is 1 or 2) for (int i = q.At; i < q.At + q.N; i++) { var at = o.Stands[i].At; if (E(t.X + at.X, t.Z + at.Z) > .5f && (float)o.Stands[i].Rank < .72f) { own++; if (t.Drift(t.X + at.X, t.Z + at.Z) > .3f) drift++; } }
                float share = own / (float)(own + grass); fine &= share is > .17f and < .36f && drift > own * .8f; said += $" {k} {100 * share:0}%";
            }
            Ok(fine, $"of the plants that show a few yalms off so many are the kind's own, nearly all of them in drifts:{said}");
        }
        foreach (float hour in new[] { 12f, 0 })
        {   // From the meadow into the thicket, seen from above: how high it stands and how it looks, half a yalm at a time
            const int W = 900, H = 900; var land = new Land(MeadowKind.Lush, hour) { Home = Home, Person = null }; var t = new Thicket("t", 1, Home.X - 4, Home.Z - 4, 9, ThicketKind.LanternGrass, 7996); var eye = Home + On(-4, -4, 30); var v = new View(eye, Home + On(-4, -4.01f, 0), W, H, .78f); var bare = new View(eye - Home, On(-4, -4.01f, 0), W, H, .78f); var (px, z) = Trace(land, bare, W, H); var ours = new float[W * H]; var s = new Soft(); var o = s.Shoot(land, eye, v.VP, W, H, px, z, spots: [Spot(t, Home + On(-4, -4, 0))], ours: ours);
            var high = new SortedDictionary<int, (float Sum, Vector3 C, int N, List<float> L)>(); for (int i = 0; i < ours.Length; i++) { if (!(ours[i] > 0)) continue; var at = eye + v.Ray((i % W + .5f) / W, (i / W + .5f) / H) / ours[i]; float deep = t.Deep(at.X, at.Z); if (deep is < -4 or > 5) continue; int k = (int)MathF.Floor(deep * 2); var q = high.GetValueOrDefault(k, (0, default, 0, [])); float up = at.Y - Home.Y - Land.Height(at.X - Home.X, at.Z - Home.Z); q.L.Add(up); high[k] = (q.Sum + up, q.C + o[i], q.N + 1, q.L); }
            float step = 0, tint = 0; (float, Vector3)? was = null; string said = ""; foreach (var (k, q) in high) { if (q.N < 400) continue; q.L.Sort(); float h = q.L[q.L.Count * 9 / 10]; var c = q.C / q.N; if (was is { } w) { step = MathF.Max(step, MathF.Abs(h - w.Item1)); tint = MathF.Max(tint, Vector3.Distance(c, w.Item2)); } was = (h, c); if (k % 2 == 0) said += $" {k / 2f}: {h:F2}"; }
            float Top(Func<int, bool> where) { var l = high.Where(q => where(q.Key)).SelectMany(q => q.Value.L).Order().ToList(); return l.Count == 0 ? 0 : l[l.Count * 9 / 10]; } Vector3 Mean(Func<int, bool> where) { var l = high.Where(q => where(q.Key)).Select(q => q.Value).ToList(); return l.Aggregate(Vector3.Zero, (a, q) => a + q.C) / Math.Max(1, l.Sum(q => q.N)); }
            float inside = Top(k => k >= 5), outside = Top(k => k < -4), apart = Vector3.Distance(Mean(k => k >= 5), Mean(k => k < -4)); Ok(inside is > 1.15f and < 1.7f && inside > outside * 1.3f && step < .24f && tint < .03f && apart < .05f, $"by {(hour == 0 ? "night" : "day")}: {outside:F2} yalms high outside and {inside:F2} inside, no step over {step:F2} nor in colour over {tint:F3} from one half yalm to the next, {apart:F3} apart in all; height by depth:{said}");
        }
    }
}
