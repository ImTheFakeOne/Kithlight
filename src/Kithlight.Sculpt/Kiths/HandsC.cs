using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>Small things that several kith between 37 and 51 share: mottled coats, petals that cup, paws.</summary>
static class HandsC
{
    public static Vector3 Mix(Vector3 a, uint b, float k) => Vector3.Lerp(a, Rgb(b), Math.Clamp(k, 0, 1));
    public static float Lerp(float a, float b, float t) => a + (b - a) * t;
    /// <summary>Two sizes of soft cloud, about 0 to 1 with a wide middle.</summary>
    public static float Cloud(Vector3 p, float often) => Noise(p * often) * .62f + Noise(p * often * 2.7f + new Vector3(7, 3, 11)) * .38f;
    /// <summary>A petal like a spoon: narrow foot, widest at `belly`, pointed or round end, its sides curling towards the inside.</summary>
    public static Piece Spoon(this Sculpt s, Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float sag, float cup, float belly = .58f, float point = .7f, int nu = 7, int nv = 4)
    {
        var d = Vector3.Normalize(tip - root); var o = Vector3.Normalize(face - d * Vector3.Dot(face, d)); var x = Vector3.Cross(o, d); var mid = (root + tip) / 2 + o * sag * 2; float pw = MathF.Log(.5f) / MathF.Log(belly);
        var made = s.Sheet((u, v) => { float q = v * 2 - 1, a = 1 - u, t = MathF.Pow(u, pw), wide = w * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * t)), point) + w * .10f * a + .002f; var on = root * a * a + mid * 2 * u * a + tip * u * u; float turn = q * cup; return on + x * (MathF.Abs(cup) < .01f ? q * wide : MathF.Sin(turn) / cup * wide) - o * ((1 - MathF.Cos(turn)) / MathF.Max(.01f, MathF.Abs(cup)) * wide); }, nu, nv, coat); made.Keep = 2; return made;
    }
    /// <summary>A paw with toes that are part of it: call it in the leg's or the paw's own skin. at: middle of the sole, on the ground.</summary>
    public static void Paw(this Sculpt s, Vector3 at, float w, float h, float l, int toes, Coat fur, string joint, float claw = 0, Coat? nail = null, float turn = 0)
    {
        float c = MathF.Cos(turn), n = MathF.Sin(turn); Vector3 P(float x, float y, float z) => at + new Vector3(x * c + z * n, y, z * c - x * n);
        s.Loft([P(0, h * .95f, -l * .55f), P(0, h * .78f, l * .05f), P(0, h * .52f, l * .55f)], [w * .78f, w * .96f, w * .80f], [h * .85f, h * .74f, h * .46f], fur).Ends(.7f).On(joint).Pair();
        for (int i = 0; i < toes; i++) { float q = toes == 1 ? 0 : i / (toes - 1f) * 2 - 1, x = q * w * .72f, z = l * (.78f - .20f * q * q), r = w * 1.02f / toes; s.Loft([P(x * .8f, h * .62f, z - l * .42f), P(x, h * .60f, z), P(x * 1.04f, h * .34f, z + l * .26f)], [r * .9f, r * 1.02f, r * .72f], [h * .44f, h * .50f, h * .32f], fur).Blend(r * .28f).Ends(.8f).On(joint).Pair(); if (claw > 0) s.Horn([P(x * 1.05f, h * .42f, z + l * .36f), P(x * 1.1f, h * .36f, z + l * .36f + claw * .6f), P(x * 1.12f, h * .06f, z + l * .36f + claw)], r * .42f, nail!).On(joint).Pair(); }
    }
}
