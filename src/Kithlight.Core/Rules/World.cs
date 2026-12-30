namespace Kithlight.Core;

public sealed record ElementWeight(Element Element, int Weight);
/// <summary>Which part of the world a zone belongs to. Some kith live in one of the far lands only.</summary>
public enum Expansion { Realm, Heavensward, Stormblood, Shadowbringers, Endwalker, Dawntrail }
public sealed record ZoneInfo(uint Territory, string Name, ElementWeight[] Elements, int MinLevel, int MaxLevel, Expansion Expansion = Expansion.Realm);
public sealed record ElderInfo(int Index, string Name, string SigilName, uint Territory, string ZoneName, int Species, int Level, string Greeting);
public sealed class WildSpawn { public string Id = ""; public float X, Z, Facing; public required Kith Kith; }
public enum SightKind { Rival, Pickup }
/// <summary>A rival Keeper to battle, or something lying on the ground.</summary>
public sealed class Sight { public string Id = ""; public SightKind Kind; public float X, Z, Facing; public string Name = "", Line = "", Defeat = "", Item = ""; public Element Element; public List<Kith> Team = new(); }

public static class Zones
{
    static readonly Dictionary<uint, ZoneInfo> map = Build(); public static IReadOnlyList<ZoneInfo> All { get; } = map.Values.ToList();
    static Dictionary<uint, ZoneInfo> Build()
    {
        var d = new Dictionary<uint, ZoneInfo>(); const Element E = Element.Fire, T = Element.Water, M = Element.Plant, G = Element.Wind, F = Element.Earth, I = Element.Ice, D = Element.Shadow, L = Element.Light, Z = Element.Storm, K = Element.Metal, V = Element.Venom, Y = Element.Mind;
        var part = Expansion.Realm; void Zn(uint id, string n, int lo, int hi, params Element[] e) => d[id] = new ZoneInfo(id, n, e.Select((x, i) => new ElementWeight(x, i switch { 0 => 6, 1 => 5, 2 => 4, _ => 2 })).ToArray(), lo, hi, part);
        // Levels follow FFXIV's own zones: A Realm Reborn to 50, then ten levels for each expansion.
        // First steps
        Zn(134, "Middle La Noscea", 2, 6, G, T, E); Zn(148, "Central Shroud", 2, 6, V, G, D, M); Zn(140, "Western Thanalan", 2, 6, F, E, Z);
        Zn(141, "Central Thanalan", 5, 10, E, F, K); Zn(135, "Lower La Noscea", 6, 12, T, G, Z); Zn(154, "North Shroud", 6, 13, V, I, T, Y);
        Zn(152, "East Shroud", 10, 16, D, L, V); Zn(145, "Eastern Thanalan", 15, 21, F, Z, K); Zn(138, "Western La Noscea", 11, 17, T, D, G);
        // The middle road: grown and two-element kith begin to appear
        Zn(153, "South Shroud", 20, 27, D, V, M, T); Zn(137, "Eastern La Noscea", 29, 35, T, L, M, Z); Zn(139, "Upper La Noscea", 31, 37, G, F, L, Y); Zn(146, "Southern Thanalan", 25, 31, F, E, K); Zn(155, "Coerthas Central Highlands", 35, 42, I, G, K); Zn(147, "Northern Thanalan", 44, 49, E, D, V);
        Zn(180, "Outer La Noscea", 40, 46, F, Z, G); Zn(156, "Mor Dhona", 45, 50, D, Y, I, L);
        // The far lands, each with kith of its own
        part = Expansion.Heavensward;
        Zn(397, "Coerthas Western Highlands", 50, 53, I, F, D); Zn(398, "The Dravanian Forelands", 52, 55, M, G, E); Zn(399, "The Dravanian Hinterlands", 57, 59, Y, T, M); Zn(400, "The Churning Mists", 54, 57, G, L, Z); Zn(401, "The Sea of Clouds", 50, 53, G, Z, I); Zn(402, "Azys Lla", 58, 60, K, Z, D);
        part = Expansion.Stormblood;
        Zn(612, "The Fringes", 60, 62, M, G, F); Zn(613, "The Ruby Sea", 61, 63, T, E, Z); Zn(614, "Yanxia", 63, 66, M, T, V); Zn(620, "The Peaks", 61, 64, F, G, K); Zn(621, "The Lochs", 67, 70, F, T, L); Zn(622, "The Azim Steppe", 65, 67, G, Z, F);
        part = Expansion.Shadowbringers;
        Zn(813, "Lakeland", 70, 72, Y, M, L); Zn(814, "Kholusia", 70, 73, K, F, T); Zn(815, "Amh Araeng", 71, 75, F, L, E); Zn(816, "Il Mheg", 72, 75, M, Y, L); Zn(817, "The Rak'tika Greatwood", 74, 77, V, M, D); Zn(818, "The Tempest", 77, 80, T, D, Y);
        part = Expansion.Endwalker;
        Zn(956, "Labyrinthos", 80, 83, K, Y, M); Zn(957, "Thavnair", 80, 83, E, V, T); Zn(958, "Garlemald", 82, 84, I, K, D); Zn(959, "Mare Lamentorum", 83, 85, D, L, F); Zn(961, "Elpis", 85, 88, L, G, Y); Zn(960, "Ultima Thule", 88, 90, D, Y, I);
        part = Expansion.Dawntrail;
        Zn(1187, "Urqopacha", 90, 92, F, G, I); Zn(1188, "Kozama'uka", 90, 92, T, V, G); Zn(1189, "Yak T'el", 93, 95, V, D, M); Zn(1190, "Shaaloani", 95, 97, F, E, Z); Zn(1191, "Heritage Found", 97, 99, Z, K, D); Zn(1192, "Living Memory", 98, 100, L, Y, T);
        return d;
    }
    public static ZoneInfo? Get(uint t, bool isField)
    {
        if (map.TryGetValue(t, out var z)) return z; if (!isField) return null;
        var r = new Rng(t * 7919L); var e = Enumerable.Range(1, 12).Select(i => (Element)i).OrderBy(_ => r.Int(1000)).Take(3).ToArray();
        return map[t] = new ZoneInfo(t, "", e.Select((x, i) => new ElementWeight(x, 6 - 2 * i)).ToArray(), 95, 100);
    }
    /// <summary>Zones worth searching for this kith's line, best first within its own land.</summary>
    public static IEnumerable<ZoneInfo> WhereFound(Species s)
    {
        var home = GameData.HomeOf(s.No); if (home == Expansion.Realm) return All.Where(z => z.Elements.Any(e => e.Element == s.Primary && e.Weight >= 4)).OrderBy(z => z.MinLevel);
        int young = GameData.AllSpecies.FirstOrDefault(p => p.EvolvesTo == s.No)?.EvolveLevel + 2 ?? 0, old = s.EvolvesTo != 0 ? s.EvolveLevel + 1 : 100; return All.Where(z => z.Expansion == home && z.MaxLevel >= young && z.MinLevel <= old).OrderByDescending(z => Spawner.Suits(s, z, false)).ThenBy(z => z.MinLevel);
    }
    public static readonly IReadOnlyList<ElderInfo> Elders =
    [
        new(0, "Oldmother Bramble", "Leaf Sigil", 148, "Central Shroud", 9, 14, "Small light, small Keeper. Show me you know how to walk softly."),
        new(1, "Hearthkeep", "Kiln Sigil", 141, "Central Thanalan", 3, 20, "The desert forgets its fires. I do not. Warm your hands, then raise them."),
        new(2, "The Standing Judge", "Stone Sigil", 146, "Southern Thanalan", 13, 29, "I have been standing here a very long time, waiting for a good argument."),
        new(3, "Long Tide", "Wave Sigil", 137, "Eastern La Noscea", 6, 34, "I have carried ships on my back. Let us see what you carry."),
        new(4, "First Morning", "Dawn Sigil", 139, "Upper La Noscea", 19, 37, "Every road you walked was lit from here. Now, shine back."),
        new(5, "Whitewhisker", "Rime Sigil", 155, "Coerthas Central Highlands", 15, 42, "The snow took this land quietly. I taught it how."),
        new(6, "Stormwarden Keth", "Feather Sigil", 180, "Outer La Noscea", 11, 46, "You are late! Or early. The wind will not say."),
        new(7, "Moonhusk", "Dusk Sigil", 156, "Mor Dhona", 17, 50, "Your lantern is very bright. May I have some?"),
    ];
    public static ElderInfo? ElderIn(uint territory) => Elders.FirstOrDefault(e => e.Territory == territory);
}

/// <summary>Decides where everything stands from the zone and the clock alone, so every player sees the same world without a server.</summary>
public static class Spawner
{
    public const float Cell = 26f; public const int SlotSeconds = 900;
    static long Floor(float v) => (long)MathF.Floor(v / Cell);
    /// <summary>How well a kith's elements suit a zone: 0 for not at all, up to 36 at the right hour.</summary>
    public static int Suits(Species s, ZoneInfo z, bool night)
    {
        int e = 0; foreach (var x in z.Elements) { int v = x.Weight * (x.Element == Element.Shadow ? night ? 3 : 1 : x.Element == Element.Light ? night ? 1 : 2 : 2); if (s.Primary == x.Element) e += v * 2; else if (s.Secondary == x.Element) e += v; } return e;
    }
    /// <summary>Whether this kith can ever be met in this zone: those of the far lands never leave home.</summary>
    static bool LivesIn(Species s, ZoneInfo z) => GameData.HomeOf(s.No) is var h && (h == Expansion.Realm || h == z.Expansion);
    static readonly HashSet<int> grown = GameData.AllSpecies.Where(s => s.EvolvesTo != 0).Select(s => s.EvolvesTo).ToHashSet(); static readonly Species[] young = GameData.AllSpecies.Where(s => !grown.Contains(s.No) && s.Rarity != Rarity.Mythic).ToArray();
    static int PickSpecies(ref Rng r, ZoneInfo z, int level, bool night)
    {
        if (night && level >= 40 && r.Int(700) == 0) return 24;
        // In the far lands about two in five are kith found nowhere else, a little more where the land suits them.
        bool local = false; if (z.Expansion != Expansion.Realm) { int best = 0; foreach (var s in young) if (GameData.HomeOf(s.No) == z.Expansion) best = Math.Max(best, Suits(s, z, night)); local = r.Percent(36 + Math.Min(8, best / 3)); }
        int total = 0; Span<int> w = stackalloc int[young.Length];
        for (int i = 0; i < young.Length; i++)
        {
            var s = young[i]; if (s.WildFrom > level || !LivesIn(s, z) || (GameData.HomeOf(s.No) != Expansion.Realm) != local) continue;
            int e = Suits(s, z, night); if (local) e += 6; w[i] = e * s.Rarity switch { Rarity.Common => 10, Rarity.Uncommon => local ? 8 : 5, _ => 2 }; total += w[i];
        }
        if (total == 0) return Grow(25, level); int roll = r.Int(total); for (int i = 0; i < young.Length; i++) { roll -= w[i]; if (w[i] > 0 && roll < 0) return Grow(young[i].No, level); }
        return Grow(10, level);
    }
    public static int Grow(int no, int level) { for (var s = GameData.GetSpecies(no); s.EvolvesTo != 0 && level >= s.EvolveLevel + 2; s = GameData.GetSpecies(no)) no = s.EvolvesTo; return no; }

    public static void SpawnsNear(uint territory, uint instance, float x, float z, long unix, bool night, float radius, List<WildSpawn> into)
    {
        into.Clear(); var zone = Zones.Get(territory, false); if (zone is null || !float.IsFinite(x + z)) return; long slot = Math.DivRem(unix, SlotSeconds).Quotient;
        for (long cx = Floor(x - radius); cx <= Floor(x + radius); cx++) for (long cz = Floor(z - radius); cz <= Floor(z + radius); cz++)
        {
            long seed = Rng.Hash(territory, instance, cx, cz, slot, night ? 1 : 0); var r = new Rng(seed); if (!r.Percent(38)) continue;
            float px = (cx + .12f + r.Float() * .76f) * Cell, pz = (cz + .12f + r.Float() * .76f) * Cell; if ((px - x) * (px - x) + (pz - z) * (pz - z) > radius * radius) continue;
            int lv = r.Range(zone.MinLevel, zone.MaxLevel); bool pris = r.Int(400) == 0; int sp = PickSpecies(ref r, zone, lv, night);
            into.Add(new WildSpawn { Id = $"{territory}.{instance}.{cx}.{cz}.{slot}.{(night ? 1 : 0)}", X = px, Z = pz, Facing = r.Float() * MathF.Tau, Kith = KithFactory.Create(sp, lv, (int)seed, pris) });
        }
    }

    static readonly string[] First = ["Maren", "Odd", "Fenwick", "Ysolde", "Tamsin", "Corviner", "Bertrand", "Hesper", "Joss", "Linnet", "Orrin", "Petra", "Quill", "Rowan", "Sabine", "Tobin", "Una", "Wystan", "Isaura", "Dov"];
    static readonly string[] Title = ["Kiln-tender", "Tidewalker", "Moss-reader", "Kite-flyer", "Cairn-stacker", "Snow-sweeper", "Dusk-lister", "Lamplighter", "Storm-counter", "Hinge-oiler", "Mushroom-taster", "Daydreamer"];
    static readonly string[] Lines = ["Your lantern's crooked. Mine isn't. Shall we?", "I've been practising on this rock all week. The rock is winning.", "Two Keepers on one road? You know what that means.", "My kith like you. That won't stop them.", "Hold up! My team needs the exercise.", "I was about to go home, but one more won't hurt.", "Quiet out here. Let's fix that.", "Show me what you walk with."];
    static readonly string[] Losses = ["Well walked. Take this, you've earned it.", "Ha! The rock was easier.", "I'll be thinking about that one all the way home.", "Your lantern can be as crooked as it likes.", "Good. Now I know what to practise."];
    /// <summary>Rival Keepers (one battle each per day) and pickups (new ones every hour).</summary>
    public static void SightsNear(uint territory, uint instance, float x, float z, long unix, float radius, List<Sight> into)
    {
        into.Clear(); var zone = Zones.Get(territory, false); if (zone is null || !float.IsFinite(x + z)) return; long day = unix / 86400, hour = unix / 3600;
        for (long cx = Floor(x - radius); cx <= Floor(x + radius); cx++) for (long cz = Floor(z - radius); cz <= Floor(z + radius); cz++)
        {
            var r = new Rng(Rng.Hash(territory, cx, cz, day, 77)); bool near(float a, float b) => (a - x) * (a - x) + (b - z) * (b - z) <= radius * radius;
            if (r.Percent(7))
            {
                float px = (cx + .2f + r.Float() * .6f) * Cell, pz = (cz + .2f + r.Float() * .6f) * Cell; var el = zone.Elements[r.Int(zone.Elements.Length)].Element;
                var s = new Sight { Id = $"r{territory}.{cx}.{cz}.{day}", Kind = SightKind.Rival, X = px, Z = pz, Facing = r.Float() * MathF.Tau, Element = el, Name = $"{First[r.Int(First.Length)]} the {Title[(int)el - 1]}", Line = Lines[r.Int(Lines.Length)], Defeat = Losses[r.Int(Losses.Length)] };
                int n = zone.MaxLevel < 12 ? r.Range(1, 2) : zone.MaxLevel < 22 ? 2 : r.Range(2, 3); var pool = young.Where(q => (q.Primary == el || q.Secondary == el) && q.WildFrom <= Math.Max(5, zone.MinLevel) && LivesIn(q, zone)).ToList();
                for (int i = 0; i < n; i++) { int lv = Math.Clamp(r.Range(zone.MinLevel, zone.MaxLevel) + (zone.MaxLevel < 10 ? -1 : zone.MaxLevel < 22 ? 1 : -2) + (i == n - 1 ? 1 : 0), 2, BattleRules.MaxLevel); s.Team.Add(KithFactory.Create(Grow(i == 0 || r.Percent(50) ? pool[r.Int(pool.Count)].No : PickSpecies(ref r, zone, lv, false), lv), lv, (int)Rng.Hash(cx, cz, day, i))); }
                if (near(px, pz)) into.Add(s);
            }
            var q2 = new Rng(Rng.Hash(territory, cx, cz, hour, 78));
            if (q2.Percent(9)) { float px = (cx + q2.Float()) * Cell, pz = (cz + q2.Float()) * Cell; int k = q2.Int(100); if (near(px, pz)) into.Add(new Sight { Id = $"p{territory}.{cx}.{cz}.{hour}", Kind = SightKind.Pickup, X = px, Z = pz, Item = k < 50 ? "paper" : k < 75 ? "glimmer" : k < 90 ? "salve" : k < 98 ? "tonic" : "starbell" }); }
        }
    }
}
