namespace Kithlight.Core;

/// <summary>Ways of travelling that the story opens one by one.</summary>
[Flags] public enum Travel { None = 0, Mount = 1, Teleport = 2, Fly = 4, All = 7 }
/// <summary>What a step of a quest asks for. Target says which: a place, a person, a species, an element, a zone.</summary>
public enum StepKind { Talk, Reach, Win, Befriend, BeatRival, Thicket, Bring, Rest, Watch, Elder }
/// <summary>Where: a territory, and in it a named place of FFXIV's own map, or "" for the aetheryte.</summary>
public readonly record struct Spot(uint Territory, string Place = "");
public sealed record QuestStep(StepKind Kind, Spot At, string Target, int Count, string Tracker);
public sealed record Quest(string Id, int Chapter, string Name, string Summary, QuestStep[] Steps, int Glimmer = 0, (string Item, int Count)[]? Gifts = null, bool Side = false, string After = "");
/// <summary>LevelCap holds until the chapter is finished. Opens is what finishing it adds.</summary>
public sealed record Chapter(int Number, string Name, int LevelCap, int Elder, Travel Opens);
/// <summary>How far a Keeper has come. Saved.</summary>
public sealed class JourneyState
{
    /// <summary>Quest id to the step it is at, for quests under way.</summary>
    public Dictionary<string, int> Under { get; set; } = new();
    /// <summary>How much of the current step's count is done, by quest id.</summary>
    public Dictionary<string, int> Counts { get; set; } = new();
    public HashSet<string> Finished { get; set; } = new();
    /// <summary>Aetherytes rested at, as "territory:name".</summary>
    public HashSet<string> Checkpoints { get; set; } = new();
    /// <summary>Areas walked into, as "territory:name".</summary>
    public HashSet<string> Areas { get; set; } = new();
    public string Tracked { get; set; } = "";
    [System.Text.Json.Serialization.JsonExtensionData] public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }
}
