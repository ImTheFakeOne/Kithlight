namespace Kithlight.Core;

/// <summary>Small deterministic generator, identical on every machine.</summary>
public struct Rng
{
    ulong s;
    public Rng(long seed) { s = Mix((ulong)seed); if (s == 0) s = 0x9E3779B97F4A7C15; }
    public static ulong Mix(ulong z) { z += 0x9E3779B97F4A7C15; z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9; z = (z ^ (z >> 27)) * 0x94D049BB133111EB; return z ^ (z >> 31); }
    public static long Hash(params ReadOnlySpan<long> v) { ulong h = 0x51ED270B; foreach (var x in v) h = Mix(h ^ (ulong)x); return (long)h; }
    public ulong Next() { s ^= s << 13; s ^= s >> 7; s ^= s << 17; return s * 0x2545F4914F6CDD1D; }
    public int Int(int maxExclusive) => maxExclusive <= 1 ? 0 : (int)((Next() >> 33) % (ulong)maxExclusive);
    public int Range(int min, int maxInclusive) => min + Int(maxInclusive - min + 1);
    public float Float() => (Next() >> 40) / 16777216f;
    public bool Percent(int p) => Int(100) < p;
}

public sealed class GrowthResult
{
    public int LevelsGained { get; set; }
    public List<string> LearnedMoves { get; } = new();
    public List<string> PendingMoves { get; } = new();
    public int EvolvedFrom { get; set; }
    public int EvolvedTo { get; set; }
}

public static class KithFactory
{
    public static Kith Create(int species, int level, int seed, bool prismatic = false)
    {
        var r = new Rng(Rng.Hash(seed, species, level)); level = Math.Clamp(level, 1, BattleRules.MaxLevel);
        var k = new Kith { Species = Math.Clamp(species, 1, GameData.AllSpecies.Count), Level = level, Xp = XpForLevel(level), Prismatic = prismatic, Temperament = r.Int(20) };
        for (int i = 0; i < 5; i++) k.Talents[i] = r.Int(16);
        k.Moves = DefaultMoves(k.Species, level); k.Hp = MaxHp(k); return k;
    }
    /// <summary>The most recent moves, always keeping the free opener.</summary>
    public static List<string> DefaultMoves(int species, int level)
    {
        var all = GameData.GetSpecies(species).Learnset.Where(m => m.Level <= level).Select(m => m.MoveKey).ToList();
        return all.Count <= 4 ? all : all.Take(1).Concat(all.Skip(all.Count - 3)).ToList();
    }
    static int Base(Species s, Stat t) => t switch { Stat.Vigor => s.Vigor, Stat.Might => s.Might, Stat.Ward => s.Ward, Stat.Spirit => s.Spirit, _ => s.Swift };
    public static int GetStat(Kith k, Stat s)
    {
        int b = 2 * Base(GameData.GetSpecies(k.Species), s) + k.Talents[(int)s]; var (up, down) = GameData.TemperamentStats(k.Temperament);
        float mod = s == up ? 1.1f : s == down ? .9f : 1f;
        int v = s == Stat.Vigor ? b * k.Level / 100 + k.Level + 12 : b * k.Level / 100 + 6;
        return Math.Max(1, (int)(v * mod * (k.Elder ? ElderBoost(k.Level, s) : 1f)));
    }
    /// <summary>Elders start gentle, since the first is met by a team that has barely grown, and end formidable.</summary>
    static float ElderBoost(int level, Stat s) { float t = Math.Clamp((level - 14) / 42f, 0, 1), first = Math.Clamp((level - 14) / 6f, 0, 1); return s == Stat.Vigor ? 1.42f + .38f * first + 1.0f * t : .87f + .08f * first + .24f * t; }
    public static int MaxHp(Kith k) => GetStat(k, Stat.Vigor);
    public static int XpForLevel(int level) => level <= 1 ? 0 : (int)(0.6 * level * level * level + 6 * level);
    public static int XpReward(Kith foe, bool trainer) => Math.Max(4, (int)(GameData.GetSpecies(foe.Species).XpYield * foe.Level / 5.5f * (trainer ? 1.5f : 1f) * (foe.Elder ? 2.5f : 1f)));
    public static void Heal(Kith k) { k.Hp = MaxHp(k); k.Status = Status.None; }
    public static string DisplayName(Kith k) => string.IsNullOrWhiteSpace(k.Nickname) ? GameData.GetSpecies(k.Species).Name : k.Nickname;
    /// <summary>Everything this species, or an earlier form of it, could have learned by now.</summary>
    public static IEnumerable<string> KnowableMoves(Kith k)
    {
        var keys = GameData.GetSpecies(k.Species).Learnset.Where(m => m.Level <= k.Level).Select(m => m.MoveKey).ToList();
        for (int n = k.Species, guard = 0; guard < 3; guard++)
        {
            var p = GameData.AllSpecies.FirstOrDefault(s => s.EvolvesTo == n); if (p is null) break;
            keys.AddRange(p.Learnset.Where(m => m.Level <= k.Level).Select(m => m.MoveKey)); n = p.No;
        }
        return keys.Distinct();
    }

    public static GrowthResult AddXp(Kith k, int xp, int levelCap)
    {
        var res = new GrowthResult(); levelCap = Math.Min(levelCap, BattleRules.MaxLevel);
        if (k.Level >= levelCap || xp <= 0) return res;
        k.Xp = Math.Min(k.Xp + xp, XpForLevel(levelCap));
        while (k.Level < levelCap && k.Xp >= XpForLevel(k.Level + 1))
        {
            int before = MaxHp(k); k.Level++; res.LevelsGained++;
            if (k.Hp > 0) k.Hp += MaxHp(k) - before;
            Learn(k, res);
            var s = GameData.GetSpecies(k.Species);
            if (s.EvolvesTo != 0 && k.Level >= s.EvolveLevel)
            {
                before = MaxHp(k); if (res.EvolvedFrom == 0) res.EvolvedFrom = k.Species;
                k.Species = res.EvolvedTo = s.EvolvesTo; if (k.Hp > 0) k.Hp += Math.Max(0, MaxHp(k) - before);
                Learn(k, res);
            }
        }
        return res;
    }
    static void Learn(Kith k, GrowthResult res)
    {
        foreach (var (lv, key) in GameData.GetSpecies(k.Species).Learnset)
        {
            if (lv != k.Level || k.Moves.Contains(key) || res.PendingMoves.Contains(key)) continue;
            if (k.Moves.Count < 4) { k.Moves.Add(key); res.LearnedMoves.Add(key); } else res.PendingMoves.Add(key);
        }
    }

    public static string CleanName(string? s, int max = 16)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return new string(s.Take(200).Where(c => !char.IsControl(c) && !char.IsSurrogate(c) && c != '#').Take(max).ToArray()).Trim();
    }
    /// <summary>Repairs a kith from an untrusted source. False means it cannot be used at all.</summary>
    public static bool Sanitize(Kith? k, int maxLevel = BattleRules.MaxLevel)
    {
        if (k is null || !GameData.SpeciesExists(k.Species)) return false;
        k.Elder = false; k.Level = Math.Clamp(k.Level, 1, maxLevel); k.Temperament = Math.Clamp(k.Temperament, 0, 19);
        k.Nickname = CleanName(k.Nickname); k.BondedAt = CleanName(k.BondedAt, 40); k.BondedBy = CleanName(k.BondedBy, 40);
        var t = new int[5]; for (int i = 0; i < 5; i++) t[i] = Math.Clamp(k.Talents is not null && i < k.Talents.Length ? k.Talents[i] : 0, 0, 15); k.Talents = t;
        var can = KnowableMoves(k).ToHashSet();
        k.Moves = (k.Moves ?? new()).Where(m => m is not null && can.Contains(m)).Distinct().Take(4).ToList();
        if (k.Moves.Count == 0) k.Moves = DefaultMoves(k.Species, k.Level);
        k.Xp = Math.Clamp(k.Xp, XpForLevel(k.Level), k.Level >= BattleRules.MaxLevel ? XpForLevel(k.Level) : XpForLevel(k.Level + 1) - 1);
        k.Hp = Math.Clamp(k.Hp, 0, MaxHp(k)); if (!Enum.IsDefined(k.Status)) k.Status = Status.None;
        return true;
    }
    public static Kith Clone(Kith k) => new()
    {
        Id = k.Id, Species = k.Species, Nickname = k.Nickname, Level = k.Level, Xp = k.Xp, Hp = k.Hp, Status = k.Status, Talents = (int[])k.Talents.Clone(),
        Temperament = k.Temperament, Prismatic = k.Prismatic, Elder = k.Elder, Moves = new(k.Moves), BondedAt = k.BondedAt, BondedBy = k.BondedBy,
    };
}
