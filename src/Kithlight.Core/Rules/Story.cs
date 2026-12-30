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
}
