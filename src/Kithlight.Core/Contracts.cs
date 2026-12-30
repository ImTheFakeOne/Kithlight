// Shared types every other part of Kithlight builds on.
using System.Numerics;
using System.Text.Json.Serialization;
namespace Kithlight.Core;

public enum Element { None, Fire, Water, Plant, Wind, Earth, Ice, Shadow, Light, Storm, Metal, Venom, Mind }
public enum MoveKind { Physical, Mystic, Support }
public enum Rarity { Common, Uncommon, Rare, Mythic }
/// <summary>Scorched: loses Vigor each turn and hits softer with physical moves. Blighted: loses more Vigor every turn.
/// Slowed: Swift is halved. Chilled: mystic moves hit softer. These four last until cured. Dazed: may lose its turn, for a few turns.</summary>
public enum Status { None, Scorched, Blighted, Slowed, Chilled, Dazed }
public enum Stat { Vigor, Might, Ward, Spirit, Swift }

public sealed record Move(string Key, string Name, Element Element, MoveKind Kind, int Power, int Uses,
    int Accuracy, int Priority, string Description, MoveEffect Effect, int EffectChance = 100, float EffectValue = 0);
public enum MoveEffect { None, Scorch, Blight, Slow, Chill, Daze, HealSelf, Regen, Cleanse, Drain, Keen, Recoil,
    RaiseOffence, RaiseWard, RaiseSwift, LowerOffence, LowerWardSwift, LowerSwift, LowerWard, RaiseAll, SureCritical, HitsTwice, Finisher, Ambush }

/// <summary>Base stats are roughly 35-130. EvolvesTo is a species number, 0 for none.
/// WildFrom is the lowest level it is ever met at in the wild, so strong and two-element kith stay out of the first zones.</summary>
public sealed record Species(int No, string Name, Element Primary, Element Secondary, int Stage, int EvolvesTo, int EvolveLevel,
    int Vigor, int Might, int Ward, int Spirit, int Swift, Rarity Rarity, int WildFrom, int TrustBase, int XpYield,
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
    public int[] Talents { get; set; } = new int[5]; // 0..15, indexed by Stat
    public int Temperament { get; set; }        // 0..19, index into Temperaments
    public bool Prismatic { get; set; }         // rare alternate colours
    public bool Elder { get; set; }             // boss only, never owned
    public List<string> Moves { get; set; } = new(); // up to 4 move keys
    public Dictionary<string, int> Spent { get; set; } = new(); // uses already spent, restored by resting
    public string BondedAt { get; set; } = "";
    public string BondedBy { get; set; } = "";
}

public enum ActionType { Move, Guard, Swap, Kindle, Item, Flee }
public sealed class BattleAction { public ActionType Type { get; set; } public int Index { get; set; } public string Item { get; set; } = ""; }

/// <summary>What the screen needs to know about the fighter currently out on one side.</summary>
public sealed class FighterView
{
    public int Species { get; set; } public string Name { get; set; } = ""; public int Level { get; set; }
    public bool Prismatic { get; set; } public bool Elder { get; set; }
    public int Hp { get; set; } public int MaxHp { get; set; }
    /// <summary>Uses left for each known move. Only ever filled in for your own kith.</summary>
    public List<int>? Uses { get; set; }
    public int Offence { get; set; } public int Ward { get; set; } public int Swift { get; set; }   // -4..4, changes made during this battle
    public Status Status { get; set; } public int Trust { get; set; }        // trust: 0..100, wild only
    public int TeamIndex { get; set; } public int TeamAlive { get; set; } public int TeamSize { get; set; }
}
public enum EventKind { Text, Use, Damage, Heal, Trait, Status, StatChange, Miss, Guard, Faint, Switch, Trust, Bonded, NeedSwap, End }
/// <summary>One thing that happened, in play order. Side 0 is the first player. View is the fighter on Side AFTER this event.</summary>
public sealed class BattleEvent
{
    public EventKind Kind { get; set; } public int Side { get; set; } public string Text { get; set; } = "";
    public string MoveKey { get; set; } = ""; public int Value { get; set; }
    public float Multiplier { get; set; } = 1f;     // element multiplier on Damage
    public bool Critical { get; set; }
    public FighterView? View { get; set; }
    /// <summary>For End: 0/1 winning side, 2 fled or draw, 3 wild kith bonded.</summary>
    public int Result { get; set; }
}
public static class BattleRules { public const int MaxTeam = 6, MaxLevel = 100; }
