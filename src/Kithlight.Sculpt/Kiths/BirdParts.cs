using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>What the birds (Puffinch, Squallard) share: wings whose arm grows out of the body and carries its flight feathers in rows, tails, and real bird's feet.</summary>
static class BirdParts
{
    public static readonly Coat Shin = new(Stuff.Skin, 0x96602C, 0x643A1E, Gloss: 0), Claw = new(Stuff.Horn, 0x2C2326);
    static float Mix(float a, float b, float t) => a + (b - a) * t;
    /// <summary>A flight feather: a pale quill down its middle, barbs to both sides, darker towards the inner hem, a tip of its own colour.</summary>
    public static Piece Quill(Sculpt s, Vector3 root, Vector3 dir, float len, float w, Coat c, string on, float sag = .1f, uint? tip = null, float light = 0, int n = 5)
    {
        var p = s.Feather(root, root + Vector3.Normalize(dir) * len, w, c, V(0, 1, 0), sag * len, n).On(on).Light(light); var end = tip is { } t ? Rgb(t) : default; p.Tint((ref Spot q) => { float side = MathF.Abs(q.V - .5f) * 2; q.C *= .78f + .30f * side - .22f * Smooth(.5f, 0, q.U); q.C = Vector3.Lerp(q.C, q.C * 1.35f, 1 - Smooth(0, .18f, side)); if (tip is not null) q.C = Vector3.Lerp(q.C, end, Smooth(.80f, .88f, q.U)); }); return p;
    }
    /// <summary>A wing, half open. sh, el, wr, end: shoulder, elbow, wrist, and the end of the hand. prim, sec: how long its flight feathers are.</summary>
    public static void Wing(Sculpt s, string skin, string on, Vector3 sh, Vector3 el, Vector3 wr, Vector3 end, float r, Coat arm, Coat cover, Coat flight, float prim, float sec, int np, int ns, float w, float fold, uint? tip = null)
    {
        s.Joint("wingAL", on, sh.X, sh.Y, sh.Z, Anim.WingA, 1, fold).Joint("wingBL", "wingAL", el.X, el.Y, el.Z, Anim.WingB, 1, fold * .45f).Joint("wingCL", "wingBL", wr.X, wr.Y, wr.Z, Anim.WingC, 1, fold * .5f); var up = Vector3.UnitY;
        s.Use(skin); s.Loft([sh - (el - sh) * .35f, sh, el, wr, end], [r * 1.5f, r * 1.7f, r * 1.15f, r * .85f, r * .3f], [r * 1.5f, r * 1.3f, r * .75f, r * .55f, r * .25f], arm, up).On(on, "wingAL", "wingBL", "wingCL").Blend(r * 1.2f).Pair();
        static Vector3 Out(float deg) { float a = deg * MathF.PI / 180; return V(MathF.Sin(a), 0, -MathF.Cos(a)); }
        for (int i = 0; i < 3; i++) { float t = (i + .6f) / 3; Quill(s, Vector3.Lerp(el, sh, t) + up * (.12f * r + .05f * i), Out(Mix(36, 24, t)) - up * .05f, sec * Mix(.95f, .7f, t), w * 1.1f, flight, "wingAL", .06f, null, .05f).Pair(); }
        for (int i = 0; i < ns; i++) { float t = (i + .5f) / ns; Quill(s, Vector3.Lerp(el, wr, t) - up * .02f * i, Out(Mix(38, 47, t)) - up * .04f, sec * Mix(1, 1.05f, t), w, flight, "wingBL", .07f, tip, (i % 2) * .04f).Pair(); }
        for (int i = 0; i < np; i++) { float t = i / (np - 1f); Quill(s, Vector3.Lerp(wr, end, t * .95f) - up * (.02f * (i + ns)), Out(Mix(49, 78, MathF.Pow(t, 1.1f))) + up * .05f, prim * (.80f + .28f * MathF.Sin(MathF.PI * (.18f + .62f * t))), w * Mix(1, .8f, t), flight, "wingCL", .08f, tip, (i % 2) * .04f).Pair(); }
        // Coverts: two rows of smaller feathers lying over the roots of the large ones.
        foreach (var (len, lift, back, mul, lite) in new[] { (.50f, .42f, .10f, 1.15f, .02f), (.30f, .62f, -.35f, 1.1f, .09f) })
        {
            int m = ns + 1; for (int i = 0; i < m; i++) { float t = (i + .5f) / m; Quill(s, Vector3.Lerp(el, wr, t) + up * lift * r + Out(0) * back * r, Out(Mix(36, 46, t)) - up * .10f, sec * len, w * mul, cover, "wingBL", .12f, null, lite + (i % 2) * .05f, 3).Pair(); } m = np - 2; for (int i = 0; i < m; i++) { float t = (i + .3f) / m; Quill(s, Vector3.Lerp(wr, end, t * .85f) + up * lift * r * .8f + Out(0) * back * r, Out(Mix(48, 72, t)) - up * .08f, prim * len * .72f, w * mul * .85f, cover, "wingCL", .12f, null, lite + (i % 2) * .05f, 3).Pair(); } for (int i = 0; i < 3; i++) { float t = (i + .4f) / 3; Quill(s, Vector3.Lerp(el, sh, t) + up * lift * r * 1.3f + Out(0) * back * r, Out(Mix(34, 22, t)) - up * .14f, sec * len * .95f, w * mul * 1.1f, cover, "wingAL", .12f, null, lite, 3).Pair(); }
        }
    }
    /// <summary>Feathers of the shoulder that lie over the root of a folded wing.</summary>
    public static void Scapulars(Sculpt s, Vector3 sh, float len, float w, Coat c, string on) { foreach (var (x, y, z, l, a) in new[] { (-.6f, .10f, .25f, 1f, 8f), (-.25f, .09f, .16f, 1.05f, 16f), (.02f, .02f, .2f, .95f, 24f), (-.45f, .16f, -.1f, .9f, 4f), (.08f, -.14f, .28f, .8f, 26f) }) { float r = a * MathF.PI / 180; s.Feather(sh + V(x, y, z) * len * .45f, sh + V(x, y, z) * len * .45f + V(MathF.Sin(r) * .8f, -.42f, -MathF.Cos(r)) * len * l, w, c, V(.75f, 1, .1f), len * .13f, 5).On(on).Light(a * .003f - .02f).Pair().Tint((ref Spot q) => { float side = MathF.Abs(q.V - .5f) * 2; q.C *= .84f + .2f * side + .1f * q.U; }); } }
    /// <summary>A leg: feathered thigh from the present skin, scaled shin, three toes before and one behind. z: thickness.</summary>
    public static void Leg(Sculpt s, string skin, Vector3 hip, Vector3 heel, Vector3 foot, float z, float toe, Coat down)
    {
        s.Joint("leg1L", "root", hip.X, hip.Y, hip.Z, Anim.Hip).Joint("leg2L", "leg1L", heel.X, heel.Y, heel.Z, Anim.Knee).Joint("leg3L", "leg2L", foot.X, foot.Y, foot.Z, Anim.Foot); var up = V(0, 0, 1);
        s.Use(skin); s.Loft([hip + V(-.2f * z, 1.2f * z, 0), hip, Vector3.Lerp(hip, heel, .62f)], [2.6f * z, 2.4f * z, .95f * z], [3.3f * z, 3 * z, 1.05f * z], down, up).On("leg1L").Blend(1.4f * z).Pair();
        s.Use("shins", melt: .25f * z, fine: .12f * MathF.Sqrt(z)); s.Loft([Vector3.Lerp(hip, heel, .4f), heel, Vector3.Lerp(heel, foot, .5f), foot], [.72f * z, .66f * z, .50f * z, .60f * z], [.78f * z, .76f * z, .58f * z, .62f * z], Shin, up).On("leg1L", "leg2L", "leg3L").Pair(); s.Ball(heel, V(.74f, .80f, .84f) * z, Shin).On("leg1L", "leg2L").Pair();
        var ground = V(foot.X, .46f * z, foot.Z + .2f * z); s.Loft([foot, ground], [.6f * z, .72f * z], null, Shin, up).On("leg3L").Pair();
        foreach (var (deg, len) in new[] { (-32f, .9f), (0, 1.08f), (34, .95f), (186, .72f) }) { float a = deg * MathF.PI / 180; var d = V(MathF.Sin(a), 0, MathF.Cos(a)); var m = ground + d * toe * len * .55f + V(0, .16f * z, 0); var e = ground + d * toe * len + V(0, -.10f * z, 0); s.Loft([ground, m, e], [.50f * z, .40f * z, .34f * z], [.46f * z, .38f * z, .33f * z], Shin).On("leg3L").Ends(.7f).Pair(); s.Ball(m, V(.46f, .42f, .46f) * z, Shin).On("leg3L").Pair(); s.Horn([e - d * .1f * z + V(0, .08f * z, 0), e + d * .55f * z + V(0, .18f * z, 0), e + d * 1.05f * z - V(0, .30f * z, 0)], .27f * z, Claw).On("leg3L").Pair(); }
        s.Tint((ref Spot p) => { p.C *= .78f + .42f * Noise(p.P * (1.6f / z)); float ring = MathF.Abs(MathF.IEEERemainder(p.P.Y * (1.35f / z), 1)) * 2; p.C *= 1 - .38f * (1 - Smooth(0, .4f, ring)) * Smooth(.0f, .5f, p.N.Z); p.C = Vector3.Lerp(p.C, Rgb(0x5A3420), .5f * Smooth(.9f * z, .1f * z, p.P.Y)); });
    }
}
