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

/// <summary>How each family takes to people, and how fast it grows. Set by hand; anything new gets a sensible guess.</summary>
public static class Upbringing
{
    /// <summary>255 joins almost anyone, 3 almost nobody. Early commons are easy, grown forms are harder than their young, and the three first companions' families are wary out in the wild.</summary>
    public static int CatchRate(string name, Rarity r) => name switch
    {
        "Kilnit" or "Skatelet" or "Burrling" => 45, "Kilnox" or "Skerray" or "Brackenbuck" => 35, "Kilnarch" or "Thalassar" or "Thornwold" => 25,
        "Puffinch" or "Puddlop" or "Cindrick" => 255, "Cobblet" or "Statling" or "Gillcap" => 225, "Rimekit" or "Dimmoth" or "Latchling" => 190, "Glintlet" or "Musette" => 150,
        "Squallard" or "Harbourne" or "Emberjack" => 90, "Menhirn" or "Rimelynx" or "Umbrimoth" or "Thunderquill" or "Portcullin" or "Mirecap" => 75, "Halorbit" or "Reverowl" => 60, "Bitterush" => 90, "Crageram" or "Auroreel" => 60, "Ashwyrm" => 45,
        "Snowpip" or "Tussle" or "Peerling" or "Footnote" or "Wellsprig" => 120, "Edelhare" or "Haybellow" or "Parallizard" or "Arachnotate" or "Lilypaddle" => 75, "Orielight" or "Bathyscamp" or "Verdigrove" => 60, "Moonlumber" or "Hailfellow" => 45,
        _ => r switch { Rarity.Common => 120, Rarity.Uncommon => 75, Rarity.Rare => 45, _ => 3 },
    };
    /// <summary>A whole family has to share one curve, or growing up would change how far along it is.</summary>
    public static Growth GrowthOf(string name) => name switch
    {
        "Puddlop" or "Harbourne" or "Cindrick" or "Emberjack" or "Musette" or "Reverowl" or "Snowpip" or "Edelhare" or "Footnote" or "Arachnotate" => Growth.Fast,
        "Kilnit" or "Kilnox" or "Kilnarch" or "Skatelet" or "Skerray" or "Thalassar" or "Burrling" or "Brackenbuck" or "Thornwold" or "Puffinch" or "Squallard" or "Cobblet" or "Menhirn" or "Wellsprig" or "Lilypaddle" or "Bathyscamp" => Growth.Late,
        "Crageram" or "Ashwyrm" or "Auroreel" or "Vesperine" or "Moonlumber" or "Hailfellow" or "Verdigrove" => Growth.Slow, _ => Growth.Steady,
    };
    /// <summary>Worth around 60 when young, 110 half grown and 135 to 175 at the end, so that a dozen or so fights a zone keep a team level with the road.</summary>
    public static int XpYield(int sum, int stage, bool grows) => (int)(sum * (grows ? sum < 330 ? .2f : .3f : stage == 3 ? .39f : .33f));
}

public static class KithFactory
{
    public static Kith Create(int species, int level, int seed, bool prismatic = false)
    {
        var r = new Rng(Rng.Hash(seed, species, level)); level = Math.Clamp(level, 1, BattleRules.MaxLevel);
        var k = new Kith { Species = Math.Clamp(species, 1, GameData.AllSpecies.Count), Level = level, Xp = XpForLevel(species, level), Prismatic = prismatic, Temperament = r.Int(20) };
        for (int i = 0; i < 7; i++) k.Talents[i] = r.Int(32);
        k.Moves = DefaultMoves(k.Species, level); k.Hp = MaxHp(k); return k;
    }
    /// <summary>A sensible four for a kith that grew up in the wild: its best own-element attack, its best other attack, its support move, and the newest thing it picked up.</summary>
    public static List<string> DefaultMoves(int species, int level)
    {
        var sp = GameData.GetSpecies(species); var all = sp.Learnset.Where(m => m.Level <= level).Select(m => GameData.GetMove(m.MoveKey)).ToList(); if (all.Count <= 4) return all.Select(m => m.Key).ToList();
        bool own(Move m) => m.Element == sp.Primary || m.Element == sp.Secondary; float worth(Move m) => m.Power * (own(m) ? BattleEngine.SameElement : 1) * (m.Aim == Aim.BothFoes ? 1.5f : 1) / (1 + .25f * m.Hold); var pick = new List<Move>(); void Take(IEnumerable<Move> from) { var m = from.FirstOrDefault(x => !pick.Contains(x)); if (m is not null && pick.Count < 4) pick.Add(m); }
        // Always something it can use straight away and often, then its best (some families are fondest of their signature), then help, then something of another element for what the rest can't reach.
        var attacks = all.Where(m => m.Kind != MoveKind.Support).OrderByDescending(worth).ToList(); Take(attacks.Where(m => own(m) && m.Hold == 0)); if (sp.No % 2 == 1) Take(attacks.Where(m => own(m) && m.Key[0] == 'x')); if (pick.Count < 2) Take(attacks.Where(own)); Take(all.Where(m => m.Kind == MoveKind.Support && m.Element == sp.Primary)); Take(attacks.Where(m => m.Element != Element.None && pick.All(p => p.Kind == MoveKind.Support || p.Element != m.Element))); Take(attacks); Take(Enumerable.Reverse(all)); return pick.Select(m => m.Key).ToList();
    }
    static int Base(Species s, Stat t) => t switch { Stat.Vigor => s.Vigor, Stat.Might => s.Might, Stat.Ward => s.Ward, Stat.Spirit => s.Spirit, Stat.Swift => s.Swift, Stat.Stamina => s.Stamina, _ => s.Poise };
    static float StaminaAt(int b, int level, int talent, int training) => b / 4f + 6 * MathF.Pow(level, .35f) + talent * level * b / 12400f + training * level * b / 15120f;
    public static int GetStat(Kith k, Stat s)
    {
        int i = (int)s, b = 2 * Base(GameData.GetSpecies(k.Species), s) + k.Talents.ElementAtOrDefault(i) + k.Training.ElementAtOrDefault(i) / 4; var (up, down) = GameData.TemperamentStats(k.Temperament);
        float mod = s == up ? 1.1f : s == down ? .9f : 1f;
        // Stamina hardly grows by itself: talent and above all training make the difference.
        int v = s switch { Stat.Vigor => b * k.Level / 100 + k.Level + 16, Stat.Stamina => (int)StaminaAt(Base(GameData.GetSpecies(k.Species), s), k.Level, k.Talents.ElementAtOrDefault(i), k.Training.ElementAtOrDefault(i)), _ => b * k.Level / 100 + 5 };
        return Math.Max(1, (int)(v * mod * (k.Elder ? ElderBoost(k.Species, s) : 1f)));
    }
    /// <summary>How much more an Elder has than others of its kind: Vigor, then what it hits with, then the rest. Set for each by playing them against teams that walked there,
    /// so that whoever follows the story without stopping to train wins about two first tries in three (tests/ElderTest).</summary>
    static readonly Dictionary<int, (float Vigor, float Strike, float Others)> elders = new() { [9] = (1.6f, 1.57f, 1.57f), [3] = (1.9f, 1.22f, 1.22f), [13] = (2.3f, 1.6f, 1.5f), [6] = (2.2f, 1.75f, 1.25f), [19] = (2.2f, 2.1f, 1.45f), [15] = (2.8f, 2.2f, 1.8f), [11] = (2.3f, 2f, 1.65f), [17] = (1.75f, 2f, 1.45f) };
    static float ElderBoost(int species, Stat s)
    {
        var (vigor, strike, rest) = elders.GetValueOrDefault(species, (2f, 1.3f, 1.3f));
        return s switch { Stat.Vigor => vigor, Stat.Stamina => 1.8f, Stat.Might or Stat.Spirit => strike, _ => rest };
    }
    public static int MaxHp(Kith k) => GetStat(k, Stat.Vigor);
    /// <summary>All the xp a species needs to reach a level. The curves rise with the cube of the level, some families faster than others.</summary>
    public static int XpForLevel(int species, int level)
    {
        if (level <= 1) return 0; double n = level, c = n * n * n; return (int)(GameData.GetSpecies(species).Growth switch { Growth.Fast => .8 * c, Growth.Steady => c, Growth.Late => Math.Max(n * n, 1.2 * c - 15 * n * n + 100 * n - 140), _ => 1.25 * c });
    }
    /// <summary>What one of yours learns from a foe. Kith below the foe's level learn more and those above it less; the ones that stayed out get half.
    /// A kith more than two levels behind its foe gets 6% extra for each further level, up to 60%, so that nobody who travels light is left behind by the road.</summary>
    public static int XpReward(Kith foe, int level, bool fought) => Math.Max(1, (int)(GameData.GetSpecies(foe.Species).XpYield * foe.Level / 5.0 * (fought ? 1 : .5) * Math.Pow((2.0 * foe.Level + 10) / (foe.Level + level + 10), 2.5) * (1 + Math.Clamp(.06 * (foe.Level - level - 2), 0, .6)) * (foe.Elder ? 2 : 1)) + 1);
    /// <summary>Everyone who fought is trained a little by the foe, in whatever that foe is best at.</summary>
    public static void Train(Kith k, Kith foe)
    {
        var sp = GameData.GetSpecies(foe.Species); int best = 0; for (int i = 1; i < 7; i++) if (Base(sp, (Stat)i) > Base(sp, (Stat)best)) best = i; int room = Math.Min(252 - k.Training[best], 510 - k.Training.Sum()), was = MaxHp(k); if (room <= 0) return; k.Training[best] += Math.Min(room, sp.Stage + (sp.EvolvesTo == 0 && sp.Stage == 1 ? 1 : 0)); if (k.Hp > 0) k.Hp += MaxHp(k) - was;
    }
    public static void Heal(Kith k) { k.Hp = MaxHp(k); k.Status = Status.None; k.Spent.Clear(); }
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
        k.Xp = Math.Min(k.Xp + xp, XpForLevel(k.Species, levelCap));
        while (k.Level < levelCap && k.Xp >= XpForLevel(k.Species, k.Level + 1))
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
    /// <summary>Repairs a kith from an untrusted source. False means it cannot be used at all.
    /// Own is for the player's own save, and never for anything that came over the network: it keeps every move the game knows, even one learned at a lower level than it is taught at now.</summary>
    public static bool Sanitize(Kith? k, int maxLevel = BattleRules.MaxLevel, bool own = false)
    {
        if (k is null || !GameData.SpeciesExists(k.Species)) return false;
        k.Elder = false; k.Level = Math.Clamp(k.Level, 1, maxLevel); k.Temperament = Math.Clamp(k.Temperament, 0, 19);
        k.Nickname = CleanName(k.Nickname); k.BondedAt = CleanName(k.BondedAt, 40); k.BondedBy = CleanName(k.BondedBy, 40);
        // Talents went from five of 0-15 to seven of 0-31 in 0.4. The two new ones come from its id, so they are the same everywhere.
        bool old = k.Talents is null || k.Talents.Length < 7; var seed = new Rng(Rng.Hash(k.Id.GetHashCode(), 41)); var t = new int[7]; for (int i = 0; i < 7; i++) t[i] = k.Talents is not null && i < k.Talents.Length ? Math.Clamp(k.Talents[i] * (old ? 2 : 1) + (old && k.Talents[i] >= 15 ? 1 : 0), 0, 31) : seed.Int(32); k.Talents = t;
        var tr = new int[7]; int sum = 0; for (int i = 0; i < 7; i++) sum += tr[i] = Math.Clamp(k.Training is not null && i < k.Training.Length ? k.Training[i] : 0, 0, Math.Min(252, 510 - sum)); k.Training = tr; if (k.Lantern != "" && !Lanterns.Is(k.Lantern ?? "")) k.Lantern = "";
        // Moves from before 0.2 that were split into physical and mystic versions
        var sp = GameData.GetSpecies(k.Species); k.Moves = (k.Moves ?? new()).Select(m => m is { Length: 3 } && m[2] == '2' && !GameData.Moves.ContainsKey(m) ? m + (sp.Might >= sp.Spirit ? 'p' : 'm') : m).ToList();
        // If a kith's leaning changes between versions, its moves change with it, physical for mystic
        int had = Math.Min(4, k.Moves.Count); var can = own ? GameData.Moves.Keys.ToHashSet() : KnowableMoves(k).ToHashSet(); string turned(string m) => m is { Length: 4 } && !can.Contains(m) && m[^1] is 'p' or 'm' ? m[..^1] + (m[^1] == 'p' ? 'm' : 'p') : m;
        k.Moves = k.Moves.Where(m => m is not null).Select(m => m == "scuffle" ? "bump" : turned(m)).Where(can.Contains).Distinct().Take(4).ToList();
        if (k.Moves.Count == 0) k.Moves = DefaultMoves(k.Species, k.Level); else if (own && k.Moves.Count < had) k.Moves.AddRange(DefaultMoves(k.Species, k.Level).Except(k.Moves).Take(had - k.Moves.Count).ToList());
        k.Xp = Math.Clamp(k.Xp, XpForLevel(k.Species, k.Level), k.Level >= BattleRules.MaxLevel ? XpForLevel(k.Species, k.Level) : XpForLevel(k.Species, k.Level + 1) - 1);
        k.Hp = Math.Clamp(k.Hp, 0, MaxHp(k)); k.Status = Status.None; k.Spent = new();
        return true;
    }
    /// <summary>A copy as other players' games will see it, after their strict check. Show this one in duels, so that a move's place in the list means the same on both sides.</summary>
    public static Kith Fair(Kith k) { k = Clone(k); Sanitize(k); return k; }
    public static Kith Clone(Kith k) => new()
    {
        Id = k.Id, Species = k.Species, Nickname = k.Nickname, Level = k.Level, Xp = k.Xp, Hp = k.Hp, Status = k.Status, Talents = (int[])k.Talents.Clone(), Training = (int[])k.Training.Clone(), Lantern = k.Lantern,
        Temperament = k.Temperament, Prismatic = k.Prismatic, Elder = k.Elder, Moves = new(k.Moves), Spent = new(k.Spent), BondedAt = k.BondedAt, BondedBy = k.BondedBy,
    };
}
