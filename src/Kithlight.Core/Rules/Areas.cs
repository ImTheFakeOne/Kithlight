using System.Collections.Concurrent; using System.Globalization;
namespace Kithlight.Core;

/// <summary>A named stretch of a zone. Key is FFXIV's English name for the place in its middle, whatever language FFXIV runs in. The levels lie inside the zone's own: low where the road comes in, high where it goes on.</summary>
public sealed record Area(string Key, uint Territory, float X, float Z, int MinLevel, int MaxLevel, ThicketKind Grows, bool Aetheryte)
{
    /// <summary>How it is written in a save: "territory:name".</summary>
    public string Id => $"{Territory}:{Key}";
}

/// <summary>Which area a position is in, how strong its wild kith are, and what may live there. Worked out from the territory and the place alone, so it is the same for everybody and at any hour.</summary>
public static class Areas
{
    internal sealed record Ground(Area[] Areas, (float X, float Z)[] Easy, (float X, float Z)[] Hard, (float X, float Z)[] Exits, (float X, float Z)[] Places);
    static readonly ConcurrentDictionary<uint, Ground> known = new(); static readonly (float, float)[] none = [];
    internal static Ground Of(uint territory) => known.GetOrAdd(territory, Read);
    static float Far((float X, float Z) a, float x, float z) => MathF.Sqrt((a.X - x) * (a.X - x) + (a.Z - z) * (a.Z - z));
    static float Nearest((float X, float Z)[] l, float x, float z) { float d = float.MaxValue; foreach (var p in l) d = MathF.Min(d, Far(p, x, z)); return d; }
    static (float X, float Z) At(ReadOnlySpan<char> s) { int c = s.IndexOf(','); return (float.Parse(s[..c], CultureInfo.InvariantCulture), float.Parse(s[(c + 1)..], CultureInfo.InvariantCulture)); }
    static Ground Read(uint t)
    {
        if (!Land.Zones.TryGetValue(t, out var text)) return new([], none, none, none, none); var part = text.Split('|'); (float X, float Z)[] All(char c) => part.Where(p => p[0] == c && c is not ('A' or 'N')).SelectMany(p => p[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries)).Select(p => At(p)).ToArray();
        var easy = All('E'); var hard = All('H'); var zone = Zones.Get(t, false); int lo = zone?.MinLevel ?? 1, hi = zone?.MaxLevel ?? 1, span = hi - lo, wide = Math.Max(Math.Min(2, span), (int)MathF.Ceiling(span * .45f));
        float Along(float x, float z) { float e = Nearest(easy, x, z); return e / MathF.Max(1, e + Nearest(hard, x, z)); } var ways = part.Where(p => p[0] is 'A' or 'N').Select(p => At(p.AsSpan(1, p.IndexOf(' ') - 1))).Select(p => Along(p.X, p.Z)).ToList(); float near = ways.Min(), far = ways.Max(); // the first area is the easiest and the last the hardest, whatever the distances
        var l = new List<Area>(); foreach (var p in part) if (p[0] is 'A' or 'N')
            {
                int a = p.IndexOf(' '); var (x, z) = At(p.AsSpan(1, a - 1)); int from = lo + (int)MathF.Round((Along(x, z) - near) / MathF.Max(.01f, far - near) * (span - wide));
                l.Add(new Area(p[(a + 3)..], t, x, z, from, from + wide, p[a + 1] switch { 'R' => ThicketKind.Reeds, 'G' => ThicketKind.GlowFern, 'F' => ThicketKind.EmberBrush, 'W' => ThicketKind.FrostBloom, 'C' => ThicketKind.CrystalScrub, 'M' => ThicketKind.MistBells, 'H' => ThicketKind.SeaHolly, _ => ThicketKind.LanternGrass }, p[0] == 'A'));
            }
        return new(l.ToArray(), easy, hard, All('X'), All('P'));
    }
    /// <summary>Every area of a zone. None for lands Kithlight doesn't know yet: there the zone's own levels hold everywhere.</summary>
    public static IReadOnlyList<Area> In(uint territory) => Of(territory).Areas;
    /// <summary>The ways out of a zone, as FFXIV's map marks them.</summary>
    public static IReadOnlyList<(float X, float Z)> ExitsOf(uint territory) => Of(territory).Exits;
    /// <summary>The area a position is in, the one whose middle is nearest, or null in a land without any.</summary>
    public static Area? At(uint territory, float x, float z) { Area? best = null; float by = float.MaxValue; foreach (var a in Of(territory).Areas) { float d = (a.X - x) * (a.X - x) + (a.Z - z) * (a.Z - z); if (d < by) (best, by) = (a, d); } return best; }
    public static Area? Named(uint territory, string key) => Array.Find(Of(territory).Areas, a => a.Key == key);
    /// <summary>The levels a kind of kith is met at in one area: what the area and its own nature have in common, or failing that whichever of its levels comes nearest.</summary>
    public static SpawnEntry Within(SpawnEntry e, Area? a)
    {
        if (a is null) return e; int lo = Math.Max(e.MinLevel, a.MinLevel), hi = Math.Min(e.MaxLevel, a.MaxLevel); if (lo > hi) lo = hi = a.MaxLevel < e.MinLevel ? e.MinLevel : e.MaxLevel; return e with { MinLevel = lo, MaxLevel = hi };
    }
    /// <summary>What may live in an area, most common first, at the levels it has there. The last is the zone's rare find. The shares are those of its thickets.</summary>
    public static IReadOnlyList<SpawnEntry> Table(Area a, bool night) => Zones.Get(a.Territory, false) is { } z ? Thickets.Table(z, night, a.Grows).Select(e => Within(e, a)).ToList() : [];
}
