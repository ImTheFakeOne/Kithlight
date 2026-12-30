namespace Kithlight.Core;

/// <summary>A lantern you throw to offer a wild kith your company. Sigils is how many you need before shops will sell it; Price 0 is never for sale.</summary>
public sealed record Lantern(string Key, string Name, int Price, int Sigils, uint Colour, string Description);
/// <summary>What the moment is like when a lantern is thrown.</summary>
public readonly record struct Moment(int Turn, bool Night, bool Known, Species Species, int Level, int YourLevel);

/// <summary>Lanterns, and how likely a wild kith is to step into one and stay.</summary>
public static class Lanterns
{
    public static readonly IReadOnlyList<Lantern> All =
    [
        new("paper", "Paper Lantern", 20, 0, 0xFFC65A, "A folded paper light. It does the job."), new("glass", "Glass Lantern", 60, 1, 0x7FD0E8, "Burns steadier than paper. Half as good again."),
        new("silver", "Silver Lantern", 120, 3, 0xDCE6F2, "Twice as good as paper."), new("moonlit", "Moonlit Lantern", 100, 1, 0x9A7BE0, "Three times as good at night. By day, the same as paper."),
        new("dawn", "Dawn Lantern", 100, 1, 0xFF9E7A, "Five times as good on the first turn, and no better after."), new("patient", "Patient Lantern", 100, 2, 0x8CD08A, "Gets better every turn, until it is four times as good."),
        new("kindred", "Kindred Lantern", 100, 2, 0xF08FB4, "Three and a half times as good for kinds you have befriended before."), new("cradle", "Cradle Lantern", 80, 1, 0xC9A06A, "Best for the very young. From level 31, no better than paper."),
        new("everlight", "Everlight", 0, 9, 0xFFF3C4, "No kith has ever turned away from it. There is only one."),
    ];
    public static Lantern Get(string key) => All.FirstOrDefault(l => l.Key == key) ?? All[0];
    public static bool Is(string key) => All.Any(l => l.Key == key);
    public static float Bonus(string key, Moment m) => key switch
    {
        "glass" => 1.5f, "silver" => 2f, "moonlit" => m.Night ? 3f : 1f, "dawn" => m.Turn <= 1 ? 5f : 1f, "patient" => MathF.Min(4f, 1f + .3f * Math.Max(0, m.Turn - 1)),
        "kindred" => m.Known ? 3.5f : 1f, "cradle" => MathF.Max(1f, (41 - m.Level) / 10f), "everlight" => 255f, _ => 1f,
    };
    public static float ConditionBonus(IEnumerable<Status> s) { float b = 1; foreach (var x in s) b = MathF.Max(b, x is Status.Dazed or Status.Frozen ? 2.5f : x is Status.Scorched or Status.Blighted or Status.Chilled or Status.Weary or Status.Rooted ? 1.5f : 1f); return b; }
    /// <summary>0 to 255. Full health with a plain lantern gives a third of the kith's own rate, and one Vigor left nearly all of it.</summary>
    public static float Pull(int hp, int max, string key, Moment m, IEnumerable<Status> conditions) => key == "everlight" ? 255 : Math.Clamp((3f * max - 2f * hp) / (3f * max) * m.Species.CatchRate * Bonus(key, m) * ConditionBonus(conditions), 1f, 255f);
    /// <summary>The chance that the light holds through one flicker. Four in a row and the kith stays.</summary>
    public static float Holds(float pull) => pull >= 255 ? 1 : MathF.Pow(pull / 255f, .1875f);
    /// <summary>The chance of an extra bright light, which needs only one flicker. Grows with your field book.</summary>
    public static float Bright(float pull, int befriended) { float share = befriended / (float)GameData.AllSpecies.Count; return pull / 255f / 6f * (share > .9f ? 2.5f : share > .75f ? 2f : share > .5f ? 1.5f : share > .25f ? 1f : share > .05f ? .5f : 0); }
    public static float Chance(float pull, int befriended) { float h = Holds(pull), b = MathF.Min(1, Bright(pull, befriended)); return pull >= 255 ? 1 : b * h + (1 - b) * h * h * h * h; }
}
