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
        s.Loft([P(0, .78f, -.62f), P(0, .72f, 0), P(0, .5f, .75f)], [.50f * r, .82f * r, .8f * r], [.56f * r, .66f * r, .44f * r], fur).On(joint).Pair();
        s.Ball(P(0, .24f, -.72f), V(.42f, .24f, .34f) * r, fur).On(joint).Blend(.12f * r).Pair(); s.Loft([P(-.66f, .30f, -.30f), P(0, .22f, -.42f), P(.66f, .30f, -.30f)], [.05f * r, .07f * r, .05f * r], null, fur).Carve(.1f * r).Pair();   // the heel pad, parted from the rest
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
    /// <summary>A wing laid against the flank: a flat body in a skin of its own, and rows of feathers on it like tiles. b: how high on the wing a row sits, -1 its lower edge to 1 its upper; from, to: where along it; len, wide: the size of a feather at both ends of the row.</summary>
    public static void Folded(Sculpt s, string skin, Vector3[] at, float[] high, float[] thick, Coat coat, Vector3 outward, string[] joints, params (float B, float From, float To, int N, float Len, float Len2, float Wide, float Drop, Coat Coat, Painter? Paint)[] rows)
    {
        s.Use(skin, melt: .5f); s.Loft(at, high, thick, coat, outward).On(joints).Pair(); var (S, T, X, Y) = Shape.Frames(at, 41, outward); var hi = Shape.Spline(high, 41); var th = Shape.Spline(thick, 41); int r = 0;
        foreach (var w in rows)
        {
            r++; for (int i = 0; i < w.N; i++)
            {
                float u = w.N == 1 ? w.From : Mix(w.From, w.To, i / (w.N - 1f)); int k = Math.Clamp((int)(u * 40), 0, 40); var up = X[k].Y >= 0 ? X[k] : -X[k]; var root = S[k] + up * hi[k] * w.B + Y[k] * (th[k] * MathF.Sqrt(MathF.Max(0, 1 - w.B * w.B)) + .04f * r); float len = Mix(w.Len, w.Len2, w.N == 1 ? 0 : i / (w.N - 1f));
                var d = Vector3.Normalize(T[k] - up * w.Drop); var f = s.Feather(root - d * len * .12f, root + d * len - Y[k] * len * .05f, w.Wide, w.Coat, Y[k], .06f, 8).On(joints[Math.Min(joints.Length - 1, (int)(u * joints.Length))]).Light((i % 2 - .5f) * .05f).Pair(); if (w.Paint is { } p) f.Tint(p);
            }
        }
    }
    /// <summary>A bird's foot: toes forward and one back, with knuckles and claws. at: where the toes meet, a little above the ground.</summary>
    public static void Claws(Sculpt s, Vector3 at, float len, float r, Coat toe, Coat claw, string joint, float[]? yaws = null, float hook = 1)
    {
        foreach (float a in yaws ?? [-34, 0, 34, 180]) { float l = len * (a == 180 ? .62f : a == 0 ? 1.12f : 1), y = a * MathF.PI / 180; var d = V(MathF.Sin(y), 0, MathF.Cos(y)); var e = at + d * l; e.Y = r * .62f; s.Loft([at, at + d * l * .33f + V(0, r * .25f, 0), at + d * l * .66f - V(0, at.Y * .5f - r * .3f, 0), e], [r, r * .78f, r * .82f, r * .58f], [r * .95f, r * .80f, r * .84f, r * .6f], toe).On(joint).Blend(r * .5f).Pair(); s.Horn([e - d * r * .2f + V(0, r * .1f, 0), e + d * r * 1.0f * hook + V(0, r * .25f, 0), e + d * r * 1.9f * hook + V(0, -r * .55f, 0)], r * .5f, claw).On(joint).Pair(); }
    }
    /// <summary>A long strap of a leaf, folded along its middle, that bows under its own weight: reeds, grass, iris.</summary>
    public static Piece Strap(Sculpt s, Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float bow, int n = 8, float fold = .45f)
    {
        var d = Vector3.Normalize(tip - root); var o = Vector3.Normalize(face - d * Vector3.Dot(face, d)); var side = Vector3.Cross(o, d); var mid = root + (tip - root) * .58f + o * bow * 2; Vector3 On(float u) { float q = 1 - u; return root * q * q + mid * 2 * u * q + tip * u * u; }
        return s.Sheet((u, v) => { float x = v * 2 - 1, k = w * MathF.Min(1, .55f + u * 1.6f) * MathF.Pow(MathF.Max(0, 1 - u * u * u), .8f) + .002f; return On(u) + side * x * k + o * MathF.Abs(x) * k * fold; }, n, 2, coat);
    }
    /// <summary>Where along a curve a place lies, 0 to 1. Mirrored places count as their twin. For reliefs, which are told only the place.</summary>
    public static Func<Vector3, float> Along(Vector3[] at, int n = 72)
    {
        var (S, _, _, _) = Shape.Frames(at, n, Vector3.UnitY); float sx = at.Sum(p => p.X) >= 0 ? 1 : -1; return p => { if (p.X * sx < 0) p.X = -p.X; float best = 1e9f, u = 0; for (int i = 0; i < n - 1; i++) { var d = S[i + 1] - S[i]; float t = Math.Clamp(Vector3.Dot(p - S[i], d) / MathF.Max(d.LengthSquared(), 1e-9f), 0, 1), q = Vector3.DistanceSquared(p, S[i] + d * t); if (q < best) { best = q; u = (i + t) / (n - 1); } } return u; };
    }
    /// <summary>A cloven hoof in the present skin. at: the middle of the fetlock's end, on the ground below it; r: half its width, h: how high it is.</summary>
    public static void Hoof(Sculpt s, Vector3 at, float r, float h, Coat coat, string joint)
    {
        foreach (float k in new[] { -1f, 1 }) s.Loft([at + V(k * .40f * r, h, -.15f * r), at + V(k * .48f * r, h * .5f, .22f * r), at + V(k * .50f * r, h * .1f, .55f * r)], [.46f * r, .50f * r, .46f * r], [.74f * r, .95f * r, 1.08f * r], coat, V(0, 0, 1)).Ends(.22f).Blend(0).On(joint).Pair();
        foreach (float k in new[] { -1f, 1 }) s.Ball(at + V(k * .5f * r, h * 1.15f, -1.05f * r), V(.25f, .34f, .28f) * r, coat).On(joint).Blend(0).Pair();
    }
    /// <summary>A long body along a path, from the head to the tail, in several skins, so that turns which lie on each other never grow together. at: points evenly spread; joints: each with the place on the path where it begins. Gives back the path, sampled.</summary>
    public static Vector3[] Tube(Sculpt s, string skin, Vector3[] at, float[] w, float[]? h, int parts, Coat coat, (string Name, float U)[] joints, float fine, Action? after = null, Vector3? up = null, float keep = 1, bool one = false)
    {
        int n = parts * 24 + 1; var S = Shape.Spline(at, n); var W = Shape.Spline(w, n); var H = Shape.Spline(h ?? w, n);
        for (int k = 0; k < parts; k++)
        {
            int a = Math.Max(0, k * 24 - 4), b = Math.Min(n - 1, (k + 1) * 24 + 4); float ua = a / (n - 1f), ub = b / (n - 1f), less = one || k % 2 == 0 ? 1 : .985f; var on = new List<string>(); string last = joints[0].Name; foreach (var (name, u) in joints) { if (u <= ua + .004f) last = name; else if (u < ub) on.Add(name); } on.Insert(0, last);
            s.Use(one ? skin : skin + k, melt: one ? .2f : .5f, fine: fine, keep: keep); var piece = s.Loft(S[a..(b + 1)], W[a..(b + 1)].Select(x => x * less).ToArray(), H[a..(b + 1)].Select(x => x * less).ToArray(), coat, up).On([.. on]).Ends(.9f); if (one) piece.Blend(.05f).Bend(.2f); if (!one || k == parts - 1) after?.Invoke();
        }
        return S;
    }
}
