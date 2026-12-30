namespace Kithlight.Core;

/// <summary>Somebody in the story. Model is a figure the game can already draw (100 is the guide). Look is a tint. Idle is what they say when no quest needs them.</summary>
public sealed record StoryPerson(string Id, string Name, int Model, Spot At, uint Look, string[] Idle);
/// <summary>What the story is: its people, chapters, quests and words. Data only. A Spot whose place FFXIV doesn't have falls back to the zone's aetheryte.</summary>
public static class Story
{
    public static readonly IReadOnlyList<StoryPerson> People = [new("tallow", "Tallow", 100, new(148), 0, ["Mind the thickets."])];
    public static readonly IReadOnlyList<Chapter> Chapters = [new(1, "Softly, Now", 16, 0, Travel.None)];
    public static readonly IReadOnlyList<Quest> Quests = [new("c1-first", 1, "Softly, Now", "Tallow has something to show you.", [new(StepKind.Talk, new(148), "tallow", 1, "Talk to Tallow")])];
    /// <summary>What is said at a step, page by page. Empty when nothing is. Step -1 is the offer, and step Steps.Length the thanks.</summary>
    public static string[] Lines(string quest, int step) => [];
    /// <summary>Who somebody in the story brings to a battle, by quest id.</summary>
    public static (int Species, int Level)[] Team(string quest) => [];
    /// <summary>Where the story begins for a Keeper who first stands here.</summary>
    public static string HomeOf(uint territory) => territory switch { 130 or 131 or 140 or 141 or 145 or 146 => "thanalan", 128 or 129 or 134 or 135 or 137 or 138 or 139 => "noscea", _ => "shroud" };
}
