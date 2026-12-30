namespace Kithlight.Core;

/// <summary>Who stands with whom. A group is one or more meetings side by side; each meeting (one kith, or two that fight together) is drawn exactly as a lone one would be,
/// so grouping them changes how the world looks and never what lives in it: species, levels, pairs, prismatic colours and the mythic keep their share of every kith met.</summary>
public static partial class Spawner
{
    /// <summary>Meetings in a cell on average. It was 0.38 up to 0.4, one kith for every 1800 square yalms. `Crowd` is how many times as many there are now.</summary>
    public const float Crowd = 2.25f, PerCell = .38f * Crowd;
    /// <summary>With more kith about, somebody who only walks and looks would find that many times more rare ones. So those are noticed from less far away: a zone's rare find and the mythic keep out of sight
    /// until you are this near (it was 48), and prismatic colours only catch the light up close, `Crowd` times closer than before. An hour of play turns up as many as it always did.</summary>
    public const float RareFrom = 30, PrismaticFrom = 48 / Crowd;

    /// <summary>One way for a group to be made up. Lead is met Weight times in a million, alone or with Least-1 to Most-1 more: of its own kind, or of Rest when that is set.</summary>
    readonly record struct Pack(SpawnEntry Lead, SpawnEntry Rest, int Least, int Most, int Upto, bool Mixed, bool Rare);
    sealed record Mix(Pack[] Packs, float Size);
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(uint, bool), Mix> mixes = new();
    static (int Least, int Most) Sizes(Company c) => c switch { Company.Pair => (2, 2), Company.Family => (3, 5), Company.Flock => (4, 7), _ => (1, 1) };
    static Mix MixOf(ZoneInfo z, bool night) => mixes.GetOrAdd((z.Territory, night), _ => Stir(z, Table(z, night), night && z.MaxLevel >= MythicFrom));
    /// <summary>Big groups have to be picked less often, or their species would crowd out the rest: each is picked its share of the table divided by its usual size.</summary>
    static Mix Stir(ZoneInfo z, IReadOnlyList<SpawnEntry> table, bool mythic)
    {
        var l = new List<(Pack P, double Picked)>(); var left = table.Select(e => (double)e.Percent).ToArray(); const double Young = 3;
        // A grown one with its young round it, where both live here.
        for (int g = 0; g < table.Count - 1; g++) for (int y = 0; y < table.Count - 1; y++)
            {
                if (GameData.GetSpecies(table[y].Species).EvolvesTo != table[g].Species) continue; double n = Math.Min(left[g] * .6, left[y] * .7 / Young); if (n <= 0) continue; left[g] -= n; left[y] -= n * Young; l.Add((new Pack(table[g], table[y], 3, 5, 0, true, false), n));
            }
        // The rare find is always by itself.
        for (int i = 0; i < table.Count; i++) { bool rare = i == table.Count - 1; var (a, b) = rare ? (1, 1) : Sizes(Habits.Of(table[i].Species).Company); l.Add((new Pack(table[i], table[i], a, b, 0, false, rare), left[i] / ((a + b) / 2.0))); }
        if (mythic) l.Add((new Pack(new SpawnEntry(Mythic, 0, Math.Max(MythicFrom, z.MinLevel), z.MaxLevel), default, 1, 1, 0, false, true), 100.0 / (MythicOdds - 1)));
        double all = l.Sum(x => x.Picked), kith = l.Sum(x => x.Picked * (x.P.Least + x.P.Most) / 2.0), sum = 0; return new Mix(l.Select(x => x.P with { Upto = (int)Math.Round((sum += x.Picked) / all * 1_000_000) }).ToArray(), (float)(kith / all));
    }
    const int Mythic = 24;

    // --- Quiet corners and favourite spots ---
    /// <summary>How busy a cell is: a quarter where hardly anyone goes, 1 usually, nearly 2 where everybody meets. It averages 1, changes over a hundred yalms or so, and moves on from day to day.</summary>
    public static float Bustle(uint territory, long cx, long cz, long day)
    {
        const int Wide = 4; long gx = Math.DivRem(cx, Wide).Quotient, gz = Math.DivRem(cz, Wide).Quotient; if (cx < gx * Wide) gx--; if (cz < gz * Wide) gz--; float tx = Ease((cx - gx * Wide + .5f) / Wide), tz = Ease((cz - gz * Wide + .5f) / Wide);
        float At(long x, long y) => new Rng(Rng.Hash(territory, x, y, day, 79)).Int(100) switch { < 35 => .25f, < 70 => 1, _ => 1.875f };
        return (At(gx, gz) * (1 - tx) + At(gx + 1, gz) * tx) * (1 - tz) + (At(gx, gz + 1) * (1 - tx) + At(gx + 1, gz + 1) * tx) * tz; static float Ease(float t) => t * t * (3 - 2 * t);
    }
    /// <summary>Which quarter of an hour a cell is in. Each keeps its own time, so a meadow never changes all at once.</summary>
    public static long SlotOf(uint territory, long cx, long cz, long unix) => Math.DivRem(unix + (long)((ulong)Rng.Hash(territory, cx, cz, 91) % SlotSeconds), SlotSeconds).Quotient;
    public static long CellOf(float v) => Floor(v);

    /// <summary>Everyone who lives in one cell during one slot: nobody, or one group, its head first. The same for every player, with nothing sent between them.</summary>
    public static void Cellful(ZoneInfo zone, uint instance, long cx, long cz, long slot, bool night, List<WildSpawn> into)
    {
        long seed = Rng.Hash(zone.Territory, instance, cx, cz, slot, night ? 1 : 0); var r = new Rng(seed); var mix = MixOf(zone, night); float odds = MathF.Min(.96f, PerCell * Bustle(zone.Territory, cx, cz, Math.DivRem(slot * SlotSeconds, 86400).Quotient) / mix.Size); if (r.Float() >= odds) return;
        int roll = r.Int(1_000_000), at = 0; while (at < mix.Packs.Length - 1 && roll >= mix.Packs[at].Upto) at++; var p = mix.Packs[at]; int n = r.Range(p.Least, p.Most); var table = Table(zone, night);
        // Levels first, each drawn as it always was; whoever drew the highest is the head of the family.
        Span<int> level = stackalloc int[n]; for (int i = 0; i < n; i++) level[i] = p.Mixed && i > 0 ? r.Range(p.Rest.MinLevel, p.Rest.MaxLevel) : r.Range(p.Lead.MinLevel, p.Lead.MaxLevel); if (!p.Mixed && n > 2) { int top = 0; for (int i = 1; i < n; i++) if (level[i] > level[top]) top = i; (level[0], level[top]) = (level[top], level[0]); }
        float x = (cx + .25f + r.Float() * .5f) * Cell, z = (cz + .25f + r.Float() * .5f) * Cell; Span<float> px = stackalloc float[n], pz = stackalloc float[n], room = stackalloc float[n]; string id = $"{zone.Territory}.{instance}.{cx}.{cz}.{slot}.{(night ? 1 : 0)}";
        for (int i = 0; i < n; i++)
        {
            var e = p.Mixed && i > 0 ? p.Rest : p.Lead; int own = (int)Rng.Hash(seed, 3, i); var w = new WildSpawn { Id = i == 0 ? id : $"{id}.{i}", Band = seed, Place = i, Of = n, Kith = KithFactory.Create(e.Species, level[i], own, r.Int(PrismaticOdds) == 0), Facing = r.Float() * MathF.Tau, Notable = p.Rare };
            w.Size = n < 3 ? .95f + r.Float() * .1f : i == 0 ? p.Mixed ? 1.04f : 1.12f : .88f + r.Float() * .1f;
            // Half of all pairs are two of a kind.
            if (r.Percent(PairPercent(zone))) { int second = (int)Rng.Hash(seed, 2, i), lv = Math.Max(zone.MinLevel, w.Kith.Level - r.Range(0, 2)); w.Partner = w.Kith.Species != Mythic && r.Percent(50) ? KithFactory.Create(w.Kith.Species, Math.Max(lv, GameData.GetSpecies(w.Kith.Species).WildFrom), second, r.Int(PrismaticOdds) == 0) : Stray(ref r, table, second); if (w.Partner.Species == table[^1].Species) w.Notable = true; }
            room[i] = Broad(w.Kith) * w.Size + (w.Partner is { } two ? Broad(two) + .35f : 0); float wide = MathF.Min(4.4f, 1.3f + n * .45f + room[0]);
            for (int t = 0; i > 0 && t < 80; t++)
            {
                float dx = (r.Float() * 2 - 1) * wide, dz = (r.Float() * 2 - 1) * wide; if (t % 8 == 7 && wide < 6.5f) wide *= 1.1f; bool ok = dx * dx + dz * dz <= wide * wide || t > 70; for (int j = 0; ok && j < i; j++) { float ax = dx - px[j], az = dz - pz[j], need = room[i] + room[j] + .55f; ok = ax * ax + az * az >= need * need; } px[i] = dx; pz[i] = dz; if (ok) break;
            }
            w.X = x + px[i]; w.Z = z + pz[i]; into.Add(w);
        }
    }
    static float Broad(Kith k) => GameData.GetSpecies(k.Species).HeightYalms * .45f;
    static Kith Stray(ref Rng r, IReadOnlyList<SpawnEntry> t, int seed) { bool pris = r.Int(PrismaticOdds) == 0; var e = Roll(ref r, t); return KithFactory.Create(e.Species, r.Range(e.MinLevel, e.MaxLevel), seed, pris); }

    [ThreadStatic] static List<WildSpawn>? cell;
    /// <summary>Everyone within `radius` of a spot. The game keeps cells and asks for them one at a time instead; this is for looking at a stretch of land in one go.</summary>
    public static void SpawnsNear(uint territory, uint instance, float x, float z, long unix, bool night, float radius, List<WildSpawn> into)
    {
        into.Clear(); var zone = Zones.Get(territory, false); if (zone is null || !float.IsFinite(x + z)) return; float far = radius + 7; var l = cell ??= new();
        for (long cx = Floor(x - far); cx <= Floor(x + far); cx++) for (long cz = Floor(z - far); cz <= Floor(z + far); cz++) { l.Clear(); Cellful(zone, instance, cx, cz, SlotOf(territory, cx, cz, unix), night, l); foreach (var w in l) if ((w.X - x) * (w.X - x) + (w.Z - z) * (w.Z - z) <= radius * radius) into.Add(w); }
    }
}
