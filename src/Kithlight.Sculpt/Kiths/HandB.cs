using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>Things several kith share: paws, ears, and the small unevenness that keeps a coat from looking like plastic.</summary>
static class HandB
{
    public static float Mix(float a, float b, float t) => a + (b - a) * t;
    /// <summary>A coat that has been lived in: slow clouds towards another colour, and a little light and dark. often: clouds to a unit.</summary>
    public static void Life(ref Spot p, float often, uint towards, float strength = .35f, float shade = .16f)
    {
        float a = Noise(p.P * often + V(7, 3, 11)) * .65f + Noise(p.P * often * 2.7f) * .35f; p.C = Vector3.Lerp(p.C, Rgb(towards), strength * Smooth(.42f, .78f, a)); p.C *= 1 - shade * .5f + shade * Noise(p.P * often * 1.6f + V(31, 5, 2));
    }
    /// <summary>A soft patch: 1 in the middle of an egg, 0 outside.</summary>
    public static float Spotted(Vector3 p, Vector3 at, Vector3 r, float soft = .5f) => 1 - Smooth(1 - soft, 1 + soft * .3f, ((p - at) / r).Length());
    public static void To(ref Spot p, uint c, float k) { if (k > 0) p.C = Vector3.Lerp(p.C, Rgb(c), MathF.Min(k, 1)); }
    /// <summary>A paw with its toes in the present skin, and claws of their own. at: its middle on the ground. Made on the left, and mirrored.</summary>
    public static void Paw(Sculpt s, Vector3 at, float r, Coat fur, Coat claw, string joint, int toes = 4, float length = .6f, float thick = .15f, float yaw = 0, uint? toe = null)
    {
        float cy = MathF.Cos(yaw), sy = MathF.Sin(yaw); Vector3 P(float x, float y, float z) => at + V(x * cy + z * sy, y, z * cy - x * sy) * r;
        s.Loft([P(0, .85f, -.75f), P(0, .74f, 0), P(0, .5f, .75f)], [.62f * r, .86f * r, .8f * r], [.66f * r, .68f * r, .44f * r], fur).On(joint).Pair();
        for (int i = 0; i < toes; i++)
        {
            float k = toes == 1 ? 0 : i * 2f / (toes - 1) - 1, x = k * .74f, end = 1.34f - .26f * k * k; var t = s.Loft([P(x * .8f, .62f, .35f), P(x, .56f, .35f + (end - .35f) * .55f), P(x * 1.06f, .29f, end)], [.23f * r, .27f * r, .21f * r], [.28f * r, .34f * r, .25f * r], fur).Blend(.16f * r).On(joint).Pair(); if (toe is { } c) t.Colour(c);
            if (length > 0) s.Horn([P(x * 1.05f, .36f, end - .02f), P(x * 1.10f, .36f, end + length * .5f), P(x * 1.12f, .06f, end + length)], thick * r, claw).On(joint).Pair();
        }
    }
    /// <summary>A cupped ear in the present skin: root, middle and tip, half widths, and which way it opens.</summary>
    public static void Ear(Sculpt s, Vector3[] at, float[] w, float thick, Coat fur, Coat inside, Vector3 open, string joint)
    {
        open = Vector3.Normalize(open); s.Loft(at, w, w.Select((x, i) => Mix(thick * 1.5f, thick, i / (w.Length - 1f))).ToArray(), fur, open).On(joint).Blend(.5f).Ends(.5f).Pair();
        s.Loft(at.Select((p, i) => p + open * thick * 1.25f).ToArray(), w.Select((x, i) => i == w.Length - 1 ? x * .4f : x * .74f).ToArray(), w.Select((x, i) => thick * 1.15f).ToArray(), inside, open).Carve(.25f).On(joint).Pair();
    }
}
