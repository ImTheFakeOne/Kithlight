using System.Collections.Concurrent;
namespace Kithlight.Core;

public enum ThicketKind { LanternGrass, Reeds, GlowFern, EmberBrush, FrostBloom, CrystalScrub, MistBells, SeaHolly }
/// <summary>One patch of strange growth. Always in the same place, for everybody. An uneven round: Edge(angle) gives how far out it reaches.</summary>
public sealed record Thicket(string Id, uint Territory, float X, float Z, float Radius, ThicketKind Kind, uint Seed)
{
    /// <summary>How far the growth reaches in this direction, between 0.7 and 1 times Radius.</summary>
    public float Edge(float angle) { float a = Seed % 628 / 100f, b = Seed / 628 % 628 / 100f; return Radius * (.85f + .09f * MathF.Sin(angle * 3 + a) + .06f * MathF.Sin(angle * 5 + b)); }
    /// <summary>How deep inside the growth a spot lies, in yalms, and less than 0 outside. Its rim wanders in and out by another yalm, so that it is no round. MeadowShaders and ThicketShaders say the same: change all three.</summary>
    public float Deep(float x, float z)
    {
        float dx = x - X, dz = z - Z, a = Seed % 628 / 100f, b = Seed / 628 % 628 / 100f; return Edge(MathF.Atan2(dz, dx)) - MathF.Sqrt(dx * dx + dz * dz) + .8f * MathF.Sin(dx * .83f + a) * MathF.Sin(dz * .71f + b) + .45f * MathF.Sin(dx * 1.9f - dz * 1.3f + a + b);
    }
    /// <summary>From where the growth begins to where it is full, as Deep counts: it thins out over so much.</summary>
    public const float Out = -1.9f, In = 1.8f;
    /// <summary>How wild it grows at a spot: 0 as everywhere, 1 as in the middle.</summary>
    public float Growth(float x, float z) => Soft(Out, In, Deep(x, z));
    /// <summary>The plants that give a thicket its name stand in drifts of a few yalms, with plain grass between them: 0 there, 1 in the middle of one.</summary>
    public float Drift(float x, float z)
    {
        float dx = x - X, dz = z - Z, a = Seed % 628 / 100f, b = Seed / 628 % 628 / 100f; return Soft(-.12f, .42f, MathF.Sin(dx * 1.15f + a + 1.5f * MathF.Sin(dz * .47f + b)) * MathF.Sin(dz * 1.02f + b * 1.7f + 1.2f * MathF.Sin(dx * .55f + a * .6f)));
    }
    static float Soft(float a, float b, float v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
    public bool Holds(float x, float z) { float dx = x - X, dz = z - Z, d = dx * dx + dz * dz; return d < Radius * Radius && MathF.Sqrt(d) < Edge(MathF.Atan2(dz, dx)); }
}
/// <summary>A place a thicket could stand. We don't know the ground here, only FFXIV does: the live game looks at it and says yes or no. Rank 0 stands wherever the ground allows.
/// Ranks 1 and 2 are spares: one stands only if its own ground is good and none of Before, its betters close by, stands. All of that comes from the map alone, so everybody ends up with the same ones.</summary>
public sealed record ThicketSite(Thicket Thicket, int Rank, ThicketSite[] Before);

/// <summary>Where thickets stand, and what grows there. From the territory and, for the last few yalms, FFXIV's own files: never the clock, the instance or who is asking.
/// They keep near FFXIV's named places and along the likely ways from one place or way out to the next, a little to one side, so that there is always a way round.</summary>
public static class Thickets
{
    /// <summary>Middle to middle, yalms. Closest is what never happens, Apart how the first choice is laid out.</summary>
    public const float Closest = 46, Apart = 52;
    /// <summary>Clear ground between the edge of a thicket and an aetheryte, a way out, or the middle of a place where people may live.</summary>
    public const float FromAetheryte = 25, FromExit = 15, FromPlace = 12;
    sealed class Zone { public ThicketSite[] Sites = []; public readonly Dictionary<(int, int), List<ThicketSite>> Near = new(); }
    static readonly ConcurrentDictionary<uint, Lazy<Zone>> zones = new(); 
    /// <summary>Nothing of ours stands in a land that isn't one: a city, a housing ward, an inn, a duty. That answer isn't kept, because the host may still say that a land is an open field (Zones.Get).</summary>
    static Zone Of(uint t) => Zones.Get(t, false) is null ? nowhere : zones.GetOrAdd(t, k => new Lazy<Zone>(() => Lay(k))).Value; static readonly Zone nowhere = new();
    const float Block = 64; static int B(float v) => (int)MathF.Floor(v / Block);
    /// <summary>Every place in this zone where one could stand, the first choices first. None anywhere but in open fields.</summary>
    public static IReadOnlyList<ThicketSite> In(uint territory) => Of(territory).Sites;
    /// <summary>Those with their middle within `radius` of a spot.</summary>
    public static void Near(uint territory, float x, float z, float radius, List<ThicketSite> into)
    {
        into.Clear(); if (!float.IsFinite(x + z + radius)) return; var zone = Of(territory); for (int i = B(x - radius); i <= B(x + radius); i++) for (int j = B(z - radius); j <= B(z + radius); j++) if (zone.Near.TryGetValue((i, j), out var l)) foreach (var s in l) if (Sq(s.Thicket, x, z) <= radius * radius) into.Add(s);
    }
    /// <summary>Whether this is land wild kith gather on: in or close round a first-choice thicket.</summary>
    public static bool Draws(uint territory, float x, float z)
    {
        const float Round = 11; var zone = Of(territory); for (int i = B(x - 22); i <= B(x + 22); i++) for (int j = B(z - 22); j <= B(z + 22); j++) if (zone.Near.TryGetValue((i, j), out var l)) foreach (var s in l) if (s.Rank == 0 && Sq(s.Thicket, x, z) < (s.Thicket.Radius + Round) * (s.Thicket.Radius + Round)) return true; return false;
    }
    static float Sq(Thicket t, float x, float z) => (t.X - x) * (t.X - x) + (t.Z - z) * (t.Z - z);

    // --- Laying them out ---
    // Only adding, multiplying and square roots here, which every PC does alike to the last bit.
    static Zone Lay(uint t)
    {
        var land = Areas.Of(t); var stops = new List<(float X, float Z)>(); void Stop((float X, float Z) p) { foreach (var q in stops) if (Far(p, q) < 25) return; stops.Add(p); }
        foreach (var a in land.Areas) Stop((a.X, a.Z)); foreach (var p in land.Exits) Stop(p); foreach (var p in land.Places) Stop(p);
        // An open field we have no places for, such as one FFXIV has just added: pretend there are some, evenly spread.
        if (stops.Count == 0) for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) stops.Add((i * 300, j * 300));
        var r = new Rng(Rng.Hash(t, 6001)); var spots = new List<(float X, float Z, float R, ulong Order)>(); float Jitter() => r.Float() * 2 - 1;
        void Try(float x, float z, int eager)
        {
            float size = 5 + 6 * r.Float(); ulong order = (r.Next() >> 4) + (ulong)eager * (1ul << 59); if (MathF.Abs(x) > 1000 || MathF.Abs(z) > 1000) return; x = MathF.Round(x * 4) / 4; z = MathF.Round(z * 4) / 4; size = MathF.Round(size * 4) / 4;
            foreach (var a in land.Areas) if (a.Aetheryte && Far((a.X, a.Z), (x, z)) < FromAetheryte + size + 1) return; foreach (var p in land.Exits) if (Far(p, (x, z)) < FromExit + size + 1) return; foreach (var p in stops) if (Far(p, (x, z)) < FromPlace + size) return; spots.Add((x, z, size, order));
        }
        // A road leads from one stop to another when no third lies between them, nearer to both than they are to each other.
        for (int i = 0; i < stops.Count; i++) for (int j = 0; j < i; j++)
            {
                var (a, b) = (stops[i], stops[j]); float l = Far(a, b); bool road = l < 900; for (int k = 0; road && k < stops.Count; k++) road = k == i || k == j || Far(stops[k], a) >= l || Far(stops[k], b) >= l; if (!road) continue; float dx = (b.X - a.X) / l, dz = (b.Z - a.Z) / l;
                for (float s = 20; s < l - 15; s += 13) { float on = s + Jitter() * 5, off = (12 + 16 * r.Float()) * (r.Int(2) * 2 - 1); Try(a.X + dx * on - dz * off, a.Z + dz * on + dx * off, 0); }
            }
        // And round each stop, for whoever looks about.
        foreach (var p in stops) for (int i = 0; i < 9; i++) { float x = Jitter() * 62, z = Jitter() * 62; if (x * x + z * z > 24 * 24) Try(p.X + x, p.Z + z, i < 5 ? 0 : 1); }
        var left = spots.OrderBy(s => s.Order).ToList(); var chosen = new List<ThicketSite>(); for (int rank = 0; rank < 3; rank++)
        {
            int from = chosen.Count; var rest = new List<(float X, float Z, float R, ulong Order)>(); foreach (var s in left)
            {
                bool clash = false, same = false; foreach (var c in chosen) { float d = Far((c.Thicket.X, c.Thicket.Z), (s.X, s.Z)); if (c.Rank == rank && d < Apart) { clash = true; break; } if (c.Rank < rank && d < 13) { same = true; break; } } if (same) continue; if (clash) { rest.Add(s); continue; }
                var better = rank == 0 ? [] : chosen.Take(from).Where(c => Far((c.Thicket.X, c.Thicket.Z), (s.X, s.Z)) < Closest).ToArray(); uint seed = (uint)Rng.Hash(t, (long)(s.X * 4), (long)(s.Z * 4)); chosen.Add(new ThicketSite(new Thicket($"{t}.{chosen.Count}", t, s.X, s.Z, s.R, KindAt(t, land.Areas, s.X, s.Z, seed), seed), rank, better));
            }
            left = rest;
        }
        var zone = new Zone { Sites = chosen.ToArray() }; foreach (var c in chosen) { var k = (B(c.Thicket.X), B(c.Thicket.Z)); if (!zone.Near.TryGetValue(k, out var l)) zone.Near[k] = l = new(); l.Add(c); } return zone;
    }
    static float Far((float X, float Z) a, (float X, float Z) b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Z - b.Z) * (a.Z - b.Z));
    /// <summary>Three in four are what the area grows. The others are what suits the zone, so that no road looks the same all the way.</summary>
    static ThicketKind KindAt(uint t, Area[] areas, float x, float z, uint seed)
    {
        var here = areas.Length == 0 ? null : Areas.At(t, x, z); if (here is not null && seed % 4 != 0) return here.Grows; var e = Zones.Get(t, false)!.Elements; var el = e[(int)(seed / 4 % (uint)Math.Min(3, e.Length))].Element; for (int k = 0; k < 8; k++) if (here is null || (ThicketKind)k != here.Grows) if (Likes((ThicketKind)k).First == el) return (ThicketKind)k; return here?.Grows ?? ThicketKind.LanternGrass;
    }

    // --- On the land itself ---
    /// <summary>What the files say about a site. Silent: they know nothing of this land, so the live game has to look for itself. Wait: not read yet.</summary>
    public enum Ground { Silent, Wait, No, Yes }
    /// <summary>So much of a thicket has to stand where the meadow does. Below Barren the land round about counts as one without grass, and there any soft ground will do.</summary>
    public const float Enough = .66f, Barren = .2f, Covered = .4f; /// <summary>How far a site may move to find better ground.</summary>
    public const float Moves = 8;
    /// <summary>
    /// Settles where a site's thicket really stands, or whether it does, from the land in FFXIV's own files alone: everybody has the same files, so everybody gets the same answer, from wherever they ask.
    /// It stays where it was laid out if the meadow covers enough of it. Otherwise it goes to the best of the spots four and eight yalms round about, and if none of those will do there is none.
    /// </summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public static Ground Settle(IMeadowSource land, ThicketSite site, out Thicket at, out bool barren)
    {
        at = site.Thicket; barren = false; if (land.Known is not { } known) return Ground.Wait; if (!known) return Ground.Silent; var t = at; const float See = 24; int x0 = (int)MathF.Floor((t.X - See) / MeadowTile.Size), x1 = (int)MathF.Floor((t.X + See) / MeadowTile.Size), z0 = (int)MathF.Floor((t.Z - See) / MeadowTile.Size), z1 = (int)MathF.Floor((t.Z + See) / MeadowTile.Size); bool wait = false;
        for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) if (land.Tile(x, z) is null && land.Coming(x, z)) wait = true; /* all of them are asked for at once */ if (wait) return Ground.Wait;
        int green = 0, solid = 0, all = 0; for (int j = -3; j <= 3; j++) for (int i = -3; i <= 3; i++) { all++; if (!land.Ask(t.X + i * See / 3, t.Z + j * See / 3, out float c, out float y, out _) || float.IsNaN(y)) continue; solid++; if (c >= Covered) green++; } if (solid == 0) return Ground.Silent; /* islands built of something else than ground */ barren = green < Barren * all;
        float best = 0; var found = t; foreach (var (dx, dz) in tries) { var q = dx == 0 && dz == 0 ? t : t with { X = t.X + dx, Z = t.Z + dz }; if (q != t && !Clear(q, site)) continue; float share = Share(land, q, barren); if (share > best + .04f) (best, found) = (share, q); if (q == t && share >= Enough) break; } if (best < Enough) return Ground.No; at = found; return Ground.Yes;
    }
    static readonly (float X, float Z)[] tries = [(0, 0), (4, 0), (0, 4), (-4, 0), (0, -4), (2.75f, 2.75f), (-2.75f, 2.75f), (-2.75f, -2.75f), (2.75f, -2.75f), (8, 0), (0, 8), (-8, 0), (0, -8), (5.5f, 5.5f), (-5.5f, 5.5f), (-5.5f, -5.5f), (5.5f, -5.5f)];
    /// <summary>Whether a site may move there: still clear of aetherytes and ways out, and no nearer to any other than they are laid out.</summary>
    static bool Clear(Thicket q, ThicketSite own)
    {
        var land = Areas.Of(q.Territory); foreach (var a in land.Areas) if (a.Aetheryte && Far((a.X, a.Z), (q.X, q.Z)) < FromAetheryte + q.Radius) return false; foreach (var p in land.Exits) if (Far(p, (q.X, q.Z)) < FromExit + q.Radius) return false; foreach (var p in land.Places) if (Far(p, (q.X, q.Z)) < FromPlace + q.Radius) return false;
        var zone = Of(q.Territory); for (int i = B(q.X - Closest); i <= B(q.X + Closest); i++) for (int j = B(q.Z - Closest); j <= B(q.Z + Closest); j++) if (zone.Near.TryGetValue((i, j), out var l)) foreach (var s in l) if (s != own && Sq(s.Thicket, q.X, q.Z) < (Closest - 4) * (Closest - 4) && Array.IndexOf(own.Before, s) < 0 && Array.IndexOf(s.Before, own) < 0) return false; return true;
    }
    /// <summary>How much of a thicket there would stand on good ground. 0 where that is steep or broken.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    static float Share(IMeadowSource land, Thicket t, bool barren)
    {
        float gap = t.Radius / 9; int all = 0, good = 0, solid = 0; double sy = 0, sxy = 0, szy = 0, sxx = 0, szz = 0, syy = 0, mid = double.NaN; for (int j = -9; j <= 9; j++) for (int i = -9; i <= 9; i++)
        {
            float dx = i * gap, dz = j * gap, d = dx * dx + dz * dz; if (d > t.Radius * t.Radius || !t.Holds(t.X + dx, t.Z + dz)) continue; all++; if (!land.Ask(t.X + dx, t.Z + dz, out float c, out float y, out _) || float.IsNaN(y)) continue; if (double.IsNaN(mid)) mid = y; double h = y - mid; solid++; sy += h; sxy += dx * h; szy += dz * h; sxx += dx * dx; szz += dz * dz; syy += h * h; if (c >= Covered || barren && land.Wild(t.X + dx, t.Z + dz) >= .5f) good++;
        }
        if (all == 0 || solid < all * .8f) return 0; double ax = sxy / Math.Max(1e-6, sxx), az = szy / Math.Max(1e-6, szz), a0 = sy / solid, off = syy / solid - a0 * a0 - (ax * ax * sxx + az * az * szz) / solid; if (ax * ax + az * az > .42 * .42 || off > .6 * .6) return 0; return good / (float)all;
    }

    // --- Who hides in them ---
    /// <summary>The two elements a kind of thicket is home to.</summary>
    public static (Element First, Element Second) Likes(ThicketKind k) => k switch
    {
        ThicketKind.Reeds => (Element.Water, Element.Venom), ThicketKind.GlowFern => (Element.Plant, Element.Venom), ThicketKind.EmberBrush => (Element.Fire, Element.Earth), ThicketKind.FrostBloom => (Element.Ice, Element.Light),
        ThicketKind.CrystalScrub => (Element.Metal, Element.Storm), ThicketKind.MistBells => (Element.Shadow, Element.Mind), ThicketKind.SeaHolly => (Element.Water, Element.Wind), _ => (Element.Wind, Element.Light),
    };
    public static string NameOf(ThicketKind k) => k switch { ThicketKind.Reeds => "Reeds", ThicketKind.GlowFern => "Glowing fern", ThicketKind.EmberBrush => "Ember brush", ThicketKind.FrostBloom => "Frost bloom", ThicketKind.CrystalScrub => "Crystal scrub", ThicketKind.MistBells => "Mist bells", ThicketKind.SeaHolly => "Sea holly", _ => "Lantern grass" };
    static readonly ConcurrentDictionary<(uint, bool, ThicketKind), IReadOnlyList<SpawnEntry>> tables = new();
    /// <summary>The zone's own table for the hour, with those at home in this growth about half as common again. The rare find keeps its share.</summary>
    public static IReadOnlyList<SpawnEntry> Table(ZoneInfo zone, bool night, ThicketKind kind) => tables.GetOrAdd((zone.Territory, night, kind), _ =>
    {
        var t = Spawner.Table(zone, night); var (a, b) = Likes(kind); int all = 100 - t[^1].Percent; var w = t.SkipLast(1).Select(e => (E: e, W: e.Percent * (GameData.GetSpecies(e.Species) is var s && (s.Primary == a || s.Primary == b) ? 1.6f : s.Secondary != Element.None && (s.Secondary == a || s.Secondary == b) ? 1.4f : 1))).ToList(); float sum = w.Sum(x => x.W);
        var l = w.Select(x => x.E with { Percent = Math.Max(1, (int)(x.W / sum * all)) }).ToList(); for (int i = 0; l.Sum(e => e.Percent) < all; i++) l[i % l.Count] = l[i % l.Count] with { Percent = l[i % l.Count].Percent + 1 }; l = l.OrderByDescending(e => e.Percent).ToList(); l.Add(t[^1]); return l;
    });
}

/// <summary>Counts steps taken inside thickets until somebody jumps out. Only yalms count, never time: whoever stands still is left alone.
/// The next meeting is drawn after each one, so that it comes sooner or later but never at once: one in every 25 to 40 yalms walked inside, however that walk is cut up.</summary>
public sealed class Footsteps(Func<double> chance)
{
    /// <summary>Yalms nobody comes on: after stepping in, and after a battle.</summary>
    public const float Fresh = 4, Breather = 12; const float Spread = 15;
    float free = Fresh, walked, due = -1; bool was;
    /// <summary>How likely somebody is by now, 0 to 1. For a hint of movement, never for numbers on screen.</summary>
    public float Tension => due < 0 ? 0 : Math.Clamp(1 - MathF.Exp(-walked * walked / (2 * Spread * Spread)), 0, 1);
    /// <summary>True when this step wakes somebody.</summary>
    public bool Step(float yalms, bool inside)
    {
        if (!inside) { was = false; return false; } if (!was) { was = true; free = MathF.Max(free, Fresh); } if (yalms <= 0) return false; float counts = MathF.Max(0, yalms - free); free = MathF.Max(0, free - yalms); if (counts <= 0) return false;
        if (due < 0) due = Spread * MathF.Sqrt(-2 * MathF.Log(MathF.Max(1e-6f, 1 - (float)chance()))); walked += counts; if (walked < due) return false; Rest(); return true;
    }
    /// <summary>After any battle, or running from one: peace for a while.</summary>
    public void Rest() { free = Breather; walked = 0; due = -1; }
}
