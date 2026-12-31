namespace Kithlight.Core;

/// <summary>A lamp of the Wickway: an old iron one beside a place the story comes to.</summary>
public sealed record RoadLamp(string Id, uint Territory, string Place);
public enum LampLight { Dark, Blinking, Lit }
/// <summary>Where the road's lamps stand, and which of them burn for this Keeper. Everybody sees their own story.</summary>
public static class Lamps
{
    public static readonly IReadOnlyList<RoadLamp> All =
    [
        new("shroud", 148, "East Vein"), new("thanalan", 140, "Scorpion Crossing"), new("noscea", 134, "Seasong Grotto"), new("bronze", 139, "Camp Bronze Lake"), new("skyfire", 155, "Skyfire Locks"), new("dragonhead", 155, "Camp Dragonhead"), new("toll", 156, "Revenant's Toll"),
    ];
    public static LampLight Of(SaveData d, RoadLamp l)
    {
        bool snow = d.Journey.Chapters.Contains(6) || Journey.Done(d, "c6-elder"); switch (l.Id)
        {
            case "toll": return d.Journey.Chapters.Contains(8) || Journey.Done(d, "c8-elder") ? LampLight.Lit : LampLight.Dark;
            // Pace lit his too early, and put it out again when he saw what it burned
            case "bronze": return snow || d.Journey.Chapters.Contains(4) && !d.Journey.Chapters.Contains(5) && !Journey.Done(d, "c5-elder") && d.Journey.Under.GetValueOrDefault("c5-elder") == 0 ? LampLight.Lit : LampLight.Dark;
            case "shroud" or "thanalan" or "noscea": return snow ? LampLight.Lit : d.Journey.Home == l.Id && d.Journey.Under.TryGetValue("p-blink", out int s) && s <= 1 ? LampLight.Blinking : LampLight.Dark;
            default: return snow ? LampLight.Lit : LampLight.Dark;
        }
    }
    /// <summary>Two short, one long, and then a rest. How bright the light is at this moment, 0 to 1, t in seconds.</summary>
    public static float Blink(double t)
    {
        float p = (float)(t % 6.4); static float On(float p, float from, float to) => p < from || p > to + .22f ? 0 : p < from + .07f ? (p - from) / .07f : p <= to ? 1 : 1 - (p - to) / .22f;
        return MathF.Max(On(p, 0, .24f), MathF.Max(On(p, .8f, 1.04f), On(p, 1.6f, 3f)));
    }
}
