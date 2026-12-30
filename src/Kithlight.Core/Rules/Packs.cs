namespace Kithlight.Core;

/// <summary>Who stands with whom. Two kinds of wild kith share the land. The ordinary ones fill it: small groups of one to five meetings, common kith only, never prismatic.
/// The special ones, a zone's rare find, the mythic and anything prismatic, are drawn apart from them by the rules of 0.4, so that however many ordinary kith there are, an hour of play brings as much luck as it did.</summary>
public static partial class Spawner
{
    /// <summary>The land is a chequerboard of nests, each with room for one group. The black ones are what everybody sees, a quarter of the board (Tier 0) even with the fewest shown; the white ones (Tier 2) only show with "Many".</summary>
    public const float Nest = 14;
    /// <summary>Ordinary kith there should be within 40 yalms of you, on average, with the usual setting: more of them where they are small, because half a yalm of kith is only a speck thirty yalms away, and fewer where they are big.</summary>
    public const float ManySmall = 17.5f, FewBig = 12.5f;
    /// <summary>How much of that there really is, now that thickets hide the rest: in and round a thicket, and out in the open. Along the roads it comes to a little over half.</summary>
    public const float Gathered = .95f, Open = .4f;
    /// <summary>The same for special kith, on top of SpecialShare. They like thickets even better.</summary>
    public const float SpecialGathered = 1.5f, SpecialOpen = .45f;
    /// <summary>From how far a special kith can be seen (it was 48), how often one comes compared with 0.4, and how long it stays before moving on. Together they keep rare, prismatic and mythic kith an hour where they were,
    /// for somebody who battles as for somebody who walks: seen from further, there have to be fewer; and because you walk less between battles now, they have to come to you more often. Change one and WildTests will tell you what it did.</summary>
    public const float SpecialFrom = 60, SpecialShare = .8f; public const int SpecialSeconds = 330;

    /// <summary>One way for a group to be made up: Lead, with Least-1 to Most-1 more of its own kind, or of Rest when Mixed. Upto is where its part of a million ends.</summary>
    readonly record struct Pack(SpawnEntry Lead, SpawnEntry Rest, int Least, int Most, int Upto, bool Mixed);
    sealed record Mix(Pack[] Packs, float Size, float Near);
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(uint, bool), Mix> mixes = new();
    static (int Least, int Most) Sizes(Company c, bool small) => c switch { Company.Pair => (1, 2), Company.Family => small ? (1, 2) : (2, 4), Company.Flock => small ? (1, 2) : (2, 4), _ => (1, 1) };
    static Mix MixOf(ZoneInfo z, bool night) => mixes.GetOrAdd((z.Territory, night), _ => { var t = Table(z, night); var m = Stir(t, false); return m.Size > 1.4f ? Stir(t, true) : m; });
    /// <summary>Big groups have to be picked less often, or their species would crowd out the rest: each is picked its share of the table divided by its usual size. The last line of the table, the rare find, is left out.
    /// Where nearly everybody likes company, as in the first zones, big groups would leave wide gaps between them. There they are ones and twos, close enough together to make a loose herd.</summary>
    static Mix Stir(IReadOnlyList<SpawnEntry> table, bool small)
    {
        var l = new List<(Pack P, double Picked)>(); int many = table.Count - 1; var left = table.Take(many).Select(e => (double)e.Percent).ToArray(); double young = small ? 1 : 2.5;
        // A grown one with its young round it, where both live here.
        for (int g = 0; g < many; g++) for (int y = 0; y < many; y++)
            {
                if (GameData.GetSpecies(table[y].Species).EvolvesTo != table[g].Species) continue; double n = Math.Min(left[g] * .6, left[y] * .7 / young); if (n <= 0) continue; left[g] -= n; left[y] -= n * young; l.Add((new Pack(table[g], table[y], small ? 2 : 3, small ? 2 : 4, 0, true), n));
            }
        for (int i = 0; i < many; i++) { var (a, b) = Sizes(Habits.Of(table[i].Species).Company, small); l.Add((new Pack(table[i], table[i], a, b, 0, false), left[i] / ((a + b) / 2.0))); }
        double all = l.Sum(x => x.Picked), kith = l.Sum(x => x.Picked * (x.P.Least + x.P.Most) / 2.0), sum = 0; return new Mix(l.Select(x => x.P with { Upto = (int)Math.Round((sum += x.Picked) / all * 1_000_000) }).ToArray(), (float)(kith / all), ManySmall + (FewBig - ManySmall) * Math.Clamp((float)(table.Take(many).Sum(e => e.Percent * GameData.GetSpecies(e.Species).HeightYalms) / table.Take(many).Sum(e => e.Percent)) * 1.6f - 1.1f, 0, 1));
    }
    const int Mythic = 24;

    // --- Quiet corners and favourite spots ---
    /// <summary>How busy a nest is: seven tenths of the usual where few go, a quarter more where everybody meets. It averages 1, changes over a hundred yalms or so, and moves on from day to day.</summary>
    public static float Bustle(uint territory, long cx, long cz, long day)
    {
        const int Wide = 7; long gx = Math.DivRem(cx, Wide).Quotient, gz = Math.DivRem(cz, Wide).Quotient; if (cx < gx * Wide) gx--; if (cz < gz * Wide) gz--; float tx = Ease((cx - gx * Wide + .5f) / Wide), tz = Ease((cz - gz * Wide + .5f) / Wide);
        float At(long x, long y) => new Rng(Rng.Hash(territory, x, y, day, 79)).Int(100) switch { < 30 => .7f, < 60 => 1, _ => 1.225f };
        return (At(gx, gz) * (1 - tx) + At(gx + 1, gz) * tx) * (1 - tz) + (At(gx, gz + 1) * (1 - tx) + At(gx + 1, gz + 1) * tx) * tz; static float Ease(float t) => t * t * (3 - 2 * t);
    }
    static long Part(long c, int wide) => c >= 0 ? c / wide : (c - wide + 1) / wide;
    public static long NestOf(float v) => (long)MathF.Floor(v / Nest);
    static int TierOf(long cx, long cz) => ((cx + cz) & 1) != 0 ? 2 : (cx & 1) != 0 ? 1 : 0;
    /// <summary>Which quarter of an hour a nest is in, or for special kith which SpecialSeconds. Each keeps its own time, so a meadow never changes all at once.</summary>
    public static long SlotOf(uint territory, long cx, long cz, long unix, bool special = false) { int len = special ? SpecialSeconds : SlotSeconds; return Math.DivRem(unix + (long)((ulong)Rng.Hash(territory, cx, cz, special ? 92 : 91) % (ulong)len), len).Quotient; }

    /// <summary>The ordinary kith of one nest during one slot: nobody, or one group, its head first. The same for every player, with nothing sent between them.</summary>
    public static void Nestful(ZoneInfo zone, uint instance, long cx, long cz, long slot, bool night, List<WildSpawn> into)
    {
        long seed = Rng.Hash(zone.Territory, instance, cx, cz, slot, night ? 1 : 0); var r = new Rng(seed); var mix = MixOf(zone, night);
        // Two nests to a black one: that much land has so many kith on it, shared out over groups of the usual size.
        const float Each = Nest * Nest * 2 / (3.14159f * 40 * 40); float odds = Each * mix.Near * (Thickets.Draws(zone.Territory, (cx + .5f) * Nest, (cz + .5f) * Nest) ? Gathered : Open) / (mix.Size * (1 + PairPercent(zone) / 100f)) * Bustle(zone.Territory, cx, cz, Math.DivRem(slot * SlotSeconds, 86400).Quotient); if (r.Float() >= MathF.Min(.97f, odds)) return;
        // Neighbours are often of one kind: a loose herd over a stretch of meadow, for a few hours.
        int roll = r.Int(1_000_000), at = 0; if (r.Percent(55)) roll = new Rng(Rng.Hash(zone.Territory, instance, Part(cx, 3), Part(cz, 3), slot / 12, night ? 5 : 4)).Int(1_000_000); while (at < mix.Packs.Length - 1 && roll >= mix.Packs[at].Upto) at++; var p = mix.Packs[at]; int n = r.Range(p.Least, p.Most), tier = TierOf(cx, cz); var table = Table(zone, night);
        // Levels first, each drawn as it always was; whoever drew the highest is the head of the family.
        var area = AreaOf(zone, cx, cz); p = p with { Lead = Areas.Within(p.Lead, area), Rest = Areas.Within(p.Rest, area) }; Span<int> level = stackalloc int[n]; for (int i = 0; i < n; i++) level[i] = p.Mixed && i > 0 ? r.Range(p.Rest.MinLevel, p.Rest.MaxLevel) : r.Range(p.Lead.MinLevel, p.Lead.MaxLevel); if (!p.Mixed && n > 1) { int top = 0; for (int i = 1; i < n; i++) if (level[i] > level[top]) top = i; (level[0], level[top]) = (level[top], level[0]); }
        float x = (cx + .27f + r.Float() * .46f) * Nest, z = (cz + .27f + r.Float() * .46f) * Nest; Span<float> px = stackalloc float[n], pz = stackalloc float[n], room = stackalloc float[n]; string id = $"{zone.Territory}.{instance}.{cx}.{cz}.{slot}.{(night ? 1 : 0)}";
        for (int i = 0; i < n; i++)
        {
            var e = p.Mixed && i > 0 ? p.Rest : p.Lead; var w = new WildSpawn { Id = i == 0 ? id : $"{id}.{i}", Band = seed, Place = i, Of = n, Tier = tier, Kith = KithFactory.Create(e.Species, level[i], (int)Rng.Hash(seed, 3, i)), Facing = r.Float() * MathF.Tau };
            w.Size = n < 3 && !p.Mixed ? .95f + r.Float() * .1f : i == 0 ? p.Mixed ? 1.04f : 1.12f : .88f + r.Float() * .1f;
            // Half of all pairs are two of a kind.
            if (r.Percent(PairPercent(zone))) { int second = (int)Rng.Hash(seed, 2, i); if (r.Percent(50)) w.Partner = Twin(ref r, zone, area, w.Kith, second, false); else { SpawnEntry o; do o = Roll(ref r, table); while (o.Species == table[^1].Species); o = Areas.Within(o, area); w.Partner = KithFactory.Create(o.Species, r.Range(o.MinLevel, o.MaxLevel), second); } }
            room[i] = Broad(w.Kith) * w.Size + (w.Partner is { } two ? Broad(two) + .35f : 0); float wide = MathF.Min(4.2f, 2.2f + n * .4f + room[0]);
            for (int t = 0; i > 0 && t < 80; t++)
            {
                float dx = (r.Float() * 2 - 1) * wide, dz = (r.Float() * 2 - 1) * wide; if (t % 8 == 7 && wide < 6.5f) wide *= 1.1f; bool ok = dx * dx + dz * dz <= wide * wide || t > 70; for (int j = 0; ok && j < i; j++) { float ax = dx - px[j], az = dz - pz[j], need = room[i] + room[j] + .8f; ok = ax * ax + az * az >= need * need; } px[i] = dx; pz[i] = dz; if (ok) break;
            }
            w.X = x + px[i]; w.Z = z + pz[i]; into.Add(w);
        }
    }
    /// <summary>The special kith of one nest, nearly always nobody. This is the draw of 0.4 as it was, the mythic, colours, pairs and all; whoever turns out to be nothing special simply isn't there.</summary>
    public static void Special(ZoneInfo zone, uint instance, long cx, long cz, long slot, bool night, List<WildSpawn> into)
    {
        long seed = Rng.Hash(zone.Territory, instance, cx, cz, slot, night ? 3 : 2); var r = new Rng(seed); if (r.Float() >= .38f * SpecialShare * (Thickets.Draws(zone.Territory, (cx + .5f) * Nest, (cz + .5f) * Nest) ? SpecialGathered : SpecialOpen) * (Nest * Nest) / (Cell * Cell)) return;
        var w = Draw(ref r, zone, Table(zone, night), AreaOf(zone, cx, cz), night, seed); if (!w.Notable) return; w.Id = $"s{zone.Territory}.{instance}.{cx}.{cz}.{slot}.{(night ? 1 : 0)}"; w.X = (cx + .2f + r.Float() * .6f) * Nest; w.Z = (cz + .2f + r.Float() * .6f) * Nest; w.Facing = r.Float() * MathF.Tau; w.Size = .97f + r.Float() * .08f; into.Add(w);
    }
    /// <summary>Who jumps out of a thicket: its own table, at the levels of the area, with pairs, colours and the mythic at the odds everything else goes by. Only for the one whose steps woke it.</summary>
    public static WildSpawn Meet(ZoneInfo zone, Thicket t, bool night, long luck) { var r = new Rng(luck); var w = Draw(ref r, zone, Thickets.Table(zone, night, t.Kind), Areas.At(t.Territory, t.X, t.Z), night, luck); w.Id = $"h{t.Id}.{(ulong)luck:x}"; w.X = t.X; w.Z = t.Z; w.Size = .97f + r.Float() * .08f; return w; }
    static Area? AreaOf(ZoneInfo zone, long cx, long cz) => Areas.At(zone.Territory, (cx + .5f) * Nest, (cz + .5f) * Nest);
    /// <summary>One meeting by the rules of 0.4: somebody from the table or the mythic, perhaps with company, perhaps prismatic. Notable says whether that made it something special.</summary>
    static WildSpawn Draw(ref Rng r, ZoneInfo zone, IReadOnlyList<SpawnEntry> table, Area? area, bool night, long seed)
    {
        int rare = table[^1].Species; bool pris = r.Int(PrismaticOdds) == 0, mythic = night && zone.MaxLevel >= MythicFrom && r.Int(MythicOdds) == 0; var e = mythic ? new SpawnEntry(Mythic, 0, Math.Max(MythicFrom, zone.MinLevel), zone.MaxLevel) : Roll(ref r, table); bool two = r.Percent(PairPercent(zone)), like = !mythic && r.Percent(50), pris2 = two && r.Int(PrismaticOdds) == 0; var o = like ? e : Roll(ref r, table); bool notable = mythic || pris || pris2 || e.Species == rare || two && o.Species == rare; e = Areas.Within(e, area); o = Areas.Within(o, area);
        var w = new WildSpawn { Band = seed, Notable = notable, Kith = KithFactory.Create(e.Species, r.Range(e.MinLevel, e.MaxLevel), (int)seed, pris) };
        if (two) { int second = (int)Rng.Hash(seed, 2); w.Partner = like ? Twin(ref r, zone, area, w.Kith, second, pris2) : KithFactory.Create(o.Species, r.Range(o.MinLevel, o.MaxLevel), second, pris2); } return w;
    }
    static Kith Twin(ref Rng r, ZoneInfo zone, Area? area, Kith of, int seed, bool pris) => KithFactory.Create(of.Species, Math.Max(Math.Max(Math.Min(of.Level, area?.MinLevel ?? zone.MinLevel), of.Level - r.Range(0, 2)), GameData.GetSpecies(of.Species).WildFrom), seed, pris);
    static float Broad(Kith k) => GameData.GetSpecies(k.Species).HeightYalms * .45f;

    [ThreadStatic] static List<WildSpawn>? nest;
    /// <summary>Everyone within `radius` of a spot, of every tier. The game keeps nests and asks for them one at a time instead; this is for looking at a stretch of land in one go.</summary>
    public static void SpawnsNear(uint territory, uint instance, float x, float z, long unix, bool night, float radius, List<WildSpawn> into)
    {
        into.Clear(); var zone = Zones.Get(territory, false); if (zone is null || !float.IsFinite(x + z)) return; float far = radius + 7; var l = nest ??= new();
        for (long cx = NestOf(x - far); cx <= NestOf(x + far); cx++) for (long cz = NestOf(z - far); cz <= NestOf(z + far); cz++) { l.Clear(); Nestful(zone, instance, cx, cz, SlotOf(territory, cx, cz, unix), night, l); Special(zone, instance, cx, cz, SlotOf(territory, cx, cz, unix, true), night, l); foreach (var w in l) if ((w.X - x) * (w.X - x) + (w.Z - z) * (w.Z - z) <= radius * radius) into.Add(w); }
    }
}
