// Shared types every other part of Kithlight builds on.
using System.Numerics;
using System.Text.Json.Serialization;
namespace Kithlight.Core;

public enum Element { None, Fire, Water, Plant, Wind, Earth, Ice, Shadow, Light, Storm, Metal, Venom, Mind }
public enum MoveKind { Physical, Mystic, Support }
public enum Rarity { Common, Uncommon, Rare, Mythic }
/// <summary>Conditions last a set number of turns. A kith can carry two at once; a third pushes out the oldest.
/// Scorched: loses 1/16 Vigor a turn, Might and Spirit down 30%. Blighted: loses 1/8 Vigor a turn. Chilled: harmless, but a second chill freezes. Dazed: can't act until hit.
/// Frozen: can't use moves, can rest. Weary: moves cost half as much stamina again. Rooted: can't swap out. Fading: worn out when the count runs down. Alone: no team-up bonuses.
/// Mending: gains 1/10 Vigor a turn. Veiled: the next attack does nothing. Sheltered: no new conditions. Eager: moves cost half the stamina. Unmoored: strengths and weaknesses don't count.
/// Slowed is only here for old saves.</summary>
public enum Status { None, Scorched, Blighted, Slowed, Chilled, Dazed, Frozen, Weary, Rooted, Fading, Alone, Mending, Veiled, Sheltered, Eager, Unmoored }
/// <summary>Vigor is health. Might and Ward are physical, Spirit and Poise mystic. The order is saved, so only ever add to the end.</summary>
public enum Stat { Vigor, Might, Ward, Spirit, Swift, Stamina, Poise }

/// <summary>When in the turn a move lands. Low halves Swift for the order, High is 1.5x and VeryHigh 1.75x. First comes before swaps and items, Last after everyone.</summary>
public enum Pace { Last, Low, Normal, High, VeryHigh, First }
public enum Aim { Foe, Any, Self, Ally, BothFoes, AllOthers, OwnSide, Everyone }
public enum EffectOn { Target, User, Ally, OwnSide }
public enum EffectKind { Afflict, Shift, Heal, Drain, Recoil, Stamina, Cleanse, Ready }
/// <summary>Always happens: nothing in battle is left to luck. Afflict uses Status for Value turns. Shift moves Stat by Value steps. Heal and Stamina give Value percent of the maximum.
/// Drain gives back, and Recoil costs, Value percent of the damage done. Ready takes Value turns off every hold.</summary>
public sealed record Effect(EffectKind Kind, EffectOn On, int Value, Status Status = Status.None, Stat Stat = Stat.Vigor);
/// <summary>What a move gains when the user's partner has this element.</summary>
public sealed record TeamUp(Element With, int Power, Effect[] Extra, string Text);
/// <summary>Stamina is the cost. Hold is how many turns must pass after stepping in, and after each use, before it can be used.</summary>
public sealed record Move(string Key, string Name, Element Element, MoveKind Kind, int Power, int Stamina, int Hold, Pace Pace, Aim Aim, string Description, Effect[] Effects, TeamUp? TeamUp = null);

public enum Growth { Fast, Steady, Late, Slow }
/// <summary>Base stats are roughly 35-130. EvolvesTo is a species number, 0 for none.
/// WildFrom is the lowest level it is ever met at in the wild, so strong and two-element kith stay out of the first zones. CatchRate runs from 3, very wary, to 255, very trusting.</summary>
public sealed record Species(int No, string Name, Element Primary, Element Secondary, int Stage, int EvolvesTo, int EvolveLevel,
    int Vigor, int Might, int Ward, int Spirit, int Swift, int Stamina, int Poise, Rarity Rarity, int WildFrom, int CatchRate, int XpYield, Growth Growth,
    float HeightYalms, string Trait, string Lore, (int Level, string MoveKey)[] Learnset);

/// <summary>One creature a player owns, or a wild one.</summary>
public sealed class Kith
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Species { get; set; }
    public string Nickname { get; set; } = "";
    public int Level { get; set; } = 1;
    public int Xp { get; set; }                 // total xp
    public int Hp { get; set; }
    public Status Status { get; set; }
    public int[] Talents { get; set; } = new int[7]; // 0..31, born with, indexed by Stat
    public int[] Training { get; set; } = new int[7]; // 0..252 each, 510 in all, earned from battles
    public int Temperament { get; set; }        // 0..19, index into Temperaments
    public bool Prismatic { get; set; }         // rare alternate colours
    public bool Elder { get; set; }             // boss only, never owned
    public List<string> Moves { get; set; } = new(); // up to 4 move keys
    /// <summary>From before 0.4, when moves had uses. Always empty now.</summary>
    public Dictionary<string, int> Spent { get; set; } = new();
    public string BondedAt { get; set; } = "";
    public string BondedBy { get; set; } = "";
    /// <summary>The key of the lantern it stepped into.</summary>
    public string Lantern { get; set; } = "";
    /// <summary>One that shares nothing that can change. See SaveData.Copy.</summary>
    public Kith Copy() { var c = (Kith)MemberwiseClone(); c.Talents = [.. Talents]; c.Training = [.. Training]; c.Moves = new(Moves); c.Spent = new(Spent); return c; }
}

public enum ActionType { Move, Rest, Swap, Lantern, Item, Flee }
/// <summary>What one kith does this turn. Index is the move, or the team place to swap in. Item is the item or lantern key.
/// Target is a spot seen from the actor's own side: 0 and 1 are its own two spots, 2 and 3 the two across from it.</summary>
public sealed class BattleAction { public ActionType Type { get; set; } public int Index { get; set; } public string Item { get; set; } = ""; public int Target { get; set; } = 2; }

public sealed class Condition { public Status Status { get; set; } public int Turns { get; set; } }
/// <summary>What the screen needs to know about one fighter.</summary>
public sealed class FighterView
{
    public int Slot { get; set; } public int Species { get; set; } public string Name { get; set; } = ""; public int Level { get; set; }
    public bool Prismatic { get; set; } public bool Elder { get; set; }
    public int Hp { get; set; } public int MaxHp { get; set; } public int Stamina { get; set; } public int MaxStamina { get; set; }
    /// <summary>Turns until each known move is ready, 0 for now. Only ever filled in for your own kith.</summary>
    public List<int>? Holds { get; set; }
    /// <summary>It overexerted itself, and has to rest this turn.</summary>
    public bool Spent { get; set; }
    /// <summary>Changes made during this battle, -8..8, a quarter each, indexed by Stat. They stay through swaps.</summary>
    public int[] Steps { get; set; } = new int[7];
    public List<Condition> Conditions { get; set; } = new();
    public int TeamIndex { get; set; } public int TeamAlive { get; set; } public int TeamSize { get; set; }
}
/// <summary>Overexert: Value Vigor lost by pushing past its stamina. Rest: Value stamina gained. Throw: a lantern goes out to the fighter on Side and Slot, MoveKey is its key and Critical means it burns extra bright.
/// Flicker: one sway of the lantern, Value counts from 1. BreakFree: it got away. Bonded: it stays. StepBack: a fighter leaves its spot. TeamUp: the move about to land is boosted by the partner.</summary>
public enum EventKind { Text, Use, Damage, Heal, Trait, Status, StatChange, Blocked, Rest, Faint, Switch, Throw, Bonded, NeedSwap, End, Flicker, BreakFree, Overexert, TeamUp, StaminaChange, StatusEnd, TurnEnd }
/// <summary>One thing that happened, in play order. Side 0 is the first player. View is the fighter on Side and Slot AFTER this event.</summary>
public sealed class BattleEvent
{
    public EventKind Kind { get; set; } public int Side { get; set; } public int Slot { get; set; } public string Text { get; set; } = "";
    public string MoveKey { get; set; } = ""; public int Value { get; set; }
    /// <summary>For Use: the main target, or -1 when there is none.</summary>
    public int TargetSide { get; set; } = -1; public int TargetSlot { get; set; } = -1;
    public float Multiplier { get; set; } = 1f;     // element multiplier on Damage
    public bool Critical { get; set; }
    public Status Status { get; set; } public Stat Stat { get; set; }
    public FighterView? View { get; set; }
    /// <summary>For End: 0/1 winning side, 2 fled or draw, 3 every wild kith is gone and at least one of them came along.</summary>
    public int Result { get; set; }
}
public static class BattleRules { public const int MaxTeam = 6, MaxLevel = 100, Spots = 2, MaxStep = 8, MaxConditions = 2, DuelTurns = 25, MaxTurns = 150; }
