using System.Numerics;
namespace Kithlight.Render;

/// <summary>What the sky is doing to the light. Sun: how much of it comes through. Haze: how thick the air is.</summary>
public readonly record struct Sky(float Sun, float Haze, Vector3 Tint)
{
    public static readonly Sky Clear = new(1, 0, Vector3.One);
    /// <summary>From the English name of the weather.</summary>
    public static Sky Named(string name)
    {
        bool Has(string s) => name.Contains(s, StringComparison.OrdinalIgnoreCase);
        if (Has("blizzard")) return new(.35f, .9f, new(.94f, .98f, 1.06f)); if (Has("snow")) return new(.5f, .55f, new(.95f, .99f, 1.05f)); if (Has("fog")) return new(.45f, .9f, new(.98f, 1, 1.02f)); if (Has("thunder")) return new(.32f, .5f, new(.92f, .96f, 1.08f));
        if (Has("rain") || Has("shower")) return new(.4f, .45f, new(.94f, .98f, 1.06f)); if (Has("dust") || Has("sand")) return new(.55f, .8f, new(1.12f, 1, .84f)); if (Has("gloom") || Has("umbral")) return new(.4f, .5f, new(.98f, .94f, 1.08f)); if (Has("heat")) return new(1, .25f, new(1.06f, 1, .92f)); if (Has("cloud") || Has("gale") || Has("wind")) return new(.65f, .2f, new(.98f, 1, 1.03f)); return Clear;
    }
    public static Sky Mix(in Sky a, in Sky b, float t) => new(float.Lerp(a.Sun, b.Sun, t), float.Lerp(a.Haze, b.Haze, t), Vector3.Lerp(a.Tint, b.Tint, t));
}

/// <summary>Light worked out from Eorzea's clock and weather: warm at dawn and dusk, white at noon, blue at night. SunDir points towards the sun, or the moon at night.</summary>
public static class Daylight
{
    public static SceneLight At(float hour) => At(hour, Sky.Clear, null);
    public static SceneLight At(float hour, in Sky sky, Vector3? towardsLight)
    {
        if (!float.IsFinite(hour)) hour = 12; hour = (hour % 24 + 24) % 24; float height = MathF.Sin((hour - 5.5f) / 13 * MathF.PI), day = hour is < 5.5f or > 18.5f ? 0 : Math.Clamp(height * 1.6f, 0, 1), low = Math.Max(0, 1 - MathF.Abs(hour - 18) / 1.8f) + Math.Max(0, 1 - MathF.Abs(hour - 6) / 1.5f);
        // Swings from east to west by day, then back again by night, so it never jumps.
        float swing = -MathF.Cos((hour - 6) / 12 * MathF.PI); var dir = towardsLight ?? Vector3.Normalize(new Vector3(-swing * .8f, .9f, .45f));
        var sun = (Vector3.Lerp(new(.46f, .52f, .74f), new(1, .95f, .86f), day) + new Vector3(.16f, .02f, -.08f) * Math.Min(1, low)) * sky.Sun * sky.Tint;
        // Clouds take light from the sun and give part of it back from all around.
        var ambient = Vector3.Lerp(new(.40f, .43f, .58f), new(.60f, .62f, .70f), day) * sky.Tint * (1 + (1 - sky.Sun) * .12f);
        var fog = Vector3.Lerp(new(.10f, .13f, .24f), new(.66f, .76f, .88f), day) + new Vector3(.22f, .06f, -.08f) * Math.Min(1, low) * (1 - sky.Haze); fog = Vector3.Lerp(fog, new Vector3(float.Lerp(.14f, .72f, day)) * sky.Tint, sky.Haze);
        return new() { SunDir = dir, SunColour = Vector3.Max(sun, Vector3.Zero), Ambient = Vector3.Max(ambient, Vector3.Zero), FogColour = Vector3.Clamp(fog, Vector3.Zero, Vector3.One), FogStart = float.Lerp(45, 6, sky.Haze), FogEnd = float.Lerp(320, 85, sky.Haze), FogMost = float.Lerp(.35f, .85f, sky.Haze) };
    }
}
