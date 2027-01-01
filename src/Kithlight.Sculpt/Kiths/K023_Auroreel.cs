using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>An eel of the upper air, with the northern lights for a fin.</summary>
public static class Auroreel
{
    static readonly Vector3[] Way = [V(0, 12.9f, 18), V(.5f, 12.1f, 14.6f), V(1.9f, 11.2f, 11), V(3.1f, 10.6f, 7), V(2.6f, 10.2f, 2.8f), V(0, 10, -1.6f), V(-3.2f, 9.5f, -5.4f), V(-4.7f, 8.7f, -9.4f), V(-3.2f, 8, -13.6f), V(.6f, 8, -17.4f), V(4, 9.2f, -21), V(5.6f, 11.4f, -24.8f)];
    static readonly float[] Wide = [2.6f, 2.95f, 2.95f, 2.95f, 2.75f, 2.5f, 2.25f, 2, 1.7f, 1.35f, .9f, .22f], High = [2.9f, 3.3f, 3.5f, 3.5f, 3.3f, 3, 2.75f, 2.45f, 2.1f, 1.7f, 1.2f, .3f];
    [Kith(23)] public static void Make(Sculpt s)
    {
        var skin = new Coat(Stuff.WetSkin, 0x5C7488, 0x9FB2B8, Gloss: .05f); var pale = new Coat(Stuff.WetSkin, 0x93A6AC); var pit = new Coat(Stuff.WetSkin, 0x171D2C); var light = new Coat(Stuff.Petal, 0x69B894, null, Glow: .3f); var web = new Coat(Stuff.Petal, 0x3E6F80); s.Hover = 5.4f; s.Near = 10000;
        float U(int i) => i / (Way.Length - 1f); s.Joint("neck", "root", .5f, 12.1f, 14.6f, Anim.Neck).Joint("head", "neck", 0, 12.9f, 18, Anim.Skull).Joint("jaw", "head", 0, 12.2f, 20.4f, Anim.Jaw, .35f); var js = new List<(string, float)> { ("head", 0), ("neck", U(1)), ("mid", U(2)) }; var back = new List<Vector3>(); for (int i = 3; i < Way.Length - 1; i++) { back.Add(Way[i]); js.Add(("coil" + back.Count, U(i))); } s.Chain("coil", "root", Anim.Coil, back, .9f); s.Joint("finL", "root", 3.4f, 9.6f, 10.4f, Anim.Fin); s.Chain("barbL", "head", Anim.Hang, [V(1.7f, 12.2f, 23.6f), V(3.6f, 10.4f, 24.2f)], 1);
        var (S, T, X, Y) = Shape.Frames(Way, 181, Vector3.UnitY); var H = Shape.Spline(High, 181); var W = Shape.Spline(Wide, 181); var on = Along(Way, 120);

        // --- Body: dark above, pale below, a line of cold lamps along the flank ---
        Painter paint = (ref Spot p) =>
        {
            float u = on(p.P); int k = Math.Clamp((int)(u * 180), 0, 180); float y = Vector3.Dot(p.P - S[k], Y[k]) / H[k]; Life(ref p, .3f, 0x40566E, .6f, .2f); float edge = .28f + .16f * MathF.Sin(u * 70) * Noise(p.P * .3f) + .22f * (Noise(p.P * .55f) - .5f); To(ref p, 0x1B2744, .93f * Smooth(edge, edge + .22f, y)); To(ref p, 0xA5B4B4, .8f * Smooth(-.25f, -.75f, y)); To(ref p, 0x2A3C5C, .6f * Smooth(.70f, .8f, Noise(p.P * 1.3f)) * Smooth(-.5f, 0, y));
            float line = MathF.Abs(y + .02f); To(ref p, 0x22304C, .5f * Smooth(.07f, .0f, line)); float bead = MathF.Abs(MathF.IEEERemainder(u * 34, 1)), lamp = (1 - Smooth(.10f, .22f, MathF.Sqrt(bead * bead * 1.6f + (y + .16f) * (y + .16f) * 2.2f))) * Smooth(.97f, .85f, u) * Smooth(.02f, .06f, u); To(ref p, 0x9FE8BE, lamp); p.Glow = MathF.Max(p.Glow, lamp * .9f);
        };
        s.Joint("mid", "root", Way[2].X, Way[2].Y, Way[2].Z, Anim.Fin, 0); Tube(s, "body", Way[2..], Wide[2..], High[2..], 1, skin, [("mid", 0), .. js.Where(j => j.Item1.StartsWith("coil")).Select(j => (j.Item1, (j.Item2 - U(2)) / (1 - U(2))))], .2f, () => s.Tint(paint), Vector3.UnitY);
        s.Use("nape", melt: .5f, fine: .18f).Loft(Way[..4].Reverse().ToArray(), Wide[..4].Reverse().Select(x => x * 1.012f).ToArray(), High[..4].Reverse().Select(x => x * 1.012f).ToArray(), skin).On("mid", "neck", "head").Ends(.9f); s.Tint(paint);

        // --- Head: flat and broad, catfish and eel, small eyes set far forward ---
        s.Use("head", melt: .9f, fine: .15f, keep: 1.7f); s.Loft([V(0, 12.8f, 16.4f), V(0, 13.3f, 19.2f), V(0, 13.2f, 22), V(0, 12.7f, 24.6f), V(0, 12.4f, 25.9f)], [2.2f, 3.3f, 3.25f, 2.2f, 1.25f], [2.5f, 2.75f, 2.2f, 1.3f, .7f], skin, sq: 2.3f).On("head"); s.Loft([V(0, 11.2f, 18.4f), V(0, 11, 22), V(0, 11.5f, 25.2f)], [2.3f, 2.2f, 1], [1, .8f, .45f], pale).On("jaw").Blend(.5f);
        s.Loft([V(0, 11.95f, 26.3f), V(1.35f, 11.85f, 25.1f), V(2.55f, 11.9f, 22.2f), V(2.9f, 12.1f, 20.6f)], [.1f, .13f, .13f, .05f], null, pit).Carve(.13f).Pair(); s.Loft([V(.9f, 14.6f, 23.6f), V(2.2f, 14.8f, 22.4f), V(2.9f, 14.3f, 20.2f)], [.4f, .62f, .4f], [.32f, .45f, .3f], skin).On("head").Blend(.6f).Pair(); s.Ball(V(.7f, 13.2f, 25.9f), V(.17f, .15f, .25f), pit).Carve(.08f).Pair();
        foreach (float z in new[] { 17.1f, 17.9f, 18.7f }) s.Loft([V(2.5f, 13.6f, z - .3f), V(3.3f, 12.4f, z), V(2.5f, 11.2f, z + .2f)], [.5f, .5f, .5f], [.07f, .09f, .05f], pit, V(0, 0, 1)).Carve(.1f).Pair();   // gills
        s.Tint((ref Spot p) => { if (p.C == Rgb(0x171D2C)) return; var q = V(MathF.Abs(p.P.X), p.P.Y, p.P.Z); Life(ref p, .4f, 0x40566E, .5f, .2f); float y = (q.Y - 12.8f) / 2.4f; To(ref p, 0x1B2744, .93f * Smooth(.12f, .55f, y + .3f * (Noise(q * .8f) - .5f))); To(ref p, 0xA5B4B4, .85f * Smooth(-.1f, -.5f, y)); To(ref p, 0x121A30, .9f * Spotted(q, V(2.5f, 13.9f, 22.4f), V(1, .8f, 1.3f), .6f)); float dot = Cells(V(q.X * 1.1f, q.Y * 1.1f, q.Z * 1.1f)).Edge; To(ref p, 0x86C6AE, .5f * Smooth(.62f, .8f, dot) * Smooth(.3f, .8f, y)); });
        s.Eye(V(2.35f, 13.85f, 22.5f), .72f, V(.78f, .12f, .6f), 0x5E9C86, Pupil.Slit, .92f, 25, 25, 0, "head", .22f, 0x101626);
        s.Use("barbs", melt: .2f, fine: .12f); s.Loft([V(1.35f, 12.3f, 25), V(3.2f, 10.9f, 25.4f), V(4.6f, 9.4f, 23.6f), V(5.6f, 9.1f, 20.6f), V(6.9f, 9.9f, 18)], [.36f, .3f, .25f, .2f, .13f], null, skin).On("barb1L", "barb2L").Tip(0x8FD9B8, .5f, 1).Pair(); s.Loft([V(.7f, 10.9f, 24.8f), V(1, 9.6f, 24.9f), V(1.3f, 8.6f, 23.9f)], [.24f, .2f, .13f], null, skin).On("barb1L").Pair();

        // --- The sail: a curtain of light, hung in folds, torn along its upper hem ---
        float Tall(float u) => 13.5f * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(Math.Clamp(u, 0, 1), .80f))), .62f) * (.80f + .30f * Noise(V(u * 7, 2, 0))) * (1 - .10f * MathF.Pow(MathF.Abs(MathF.Sin(u * 31)), 6)); const float A = .13f, B = .93f;
        Vector3 Sail(float u, float v, float side) { float p = Mix(A, B, u) * 180; int k = Math.Min(179, (int)p); float f = p - k; var c = Vector3.Lerp(S[k], S[k + 1], f); var x = Vector3.Normalize(Vector3.Lerp(X[k], X[k + 1], f)); float h = Mix(H[k], H[k + 1], f), t = Tall(u) * v; return c + V(0, h * .86f + t, 0) - T[k] * -(t * .24f) + x * (MathF.Sin(u * 27 + v * 1.3f) * .95f * v + MathF.Sin(u * 11 - v * 2) * 1.5f * v * v + side); }
        string[] all = js.Where(j => j.Item1.StartsWith("coil") || j.Item1 == "mid").Select(j => j.Item1).ToArray(); s.Sheet((u, v) => Sail(u, v, 0), 64, 8, light).On(all).Tint((ref Spot p) =>
        {
            float ray = Noise(V(p.U * 46, 0, 1)) * .6f + Noise(V(p.U * 110, 3, 1)) * .4f, v = p.V + (ray - .5f) * .34f; p.C = Rgb(0xB4E3B4); To(ref p, 0x4FAE7C, Smooth(.08f, .32f, v)); To(ref p, 0x2A7C8A, Smooth(.34f, .56f, v)); To(ref p, 0x4A4490, Smooth(.58f, .78f, v)); To(ref p, 0x6A3E86, Smooth(.82f, 1, v));
            p.C *= .72f + .5f * ray; p.Glow = Mix(.52f, .10f, Smooth(0, .8f, v)) * (.6f + .8f * ray); To(ref p, 0x1E2A4C, .5f * (1 - Smooth(0, .05f, p.V)));
        });
        // rays that carry it
        for (int i = 0; i < 15; i++) { float u = (i + .5f) / 15; string j = js.Last(q => q.Item2 <= Mix(A, B, u) + .001f).Item1; s.Whisker([Sail(u, -.02f, .05f), Sail(u, .35f, .05f), Sail(u, .68f, .05f), Sail(u, .97f, .03f)], .17f, web).On(j).Tint((ref Spot p) => { To(ref p, 0x2C5B74, 1); To(ref p, 0x6A3E86, Smooth(.5f, 1, p.U)); p.Glow = .1f; }); }

        // --- Paired fins behind the gills ---
        s.Sheet((u, v) => { float a = Mix(-.35f, 1.05f, v), l = 6.4f * u * (1 - .22f * MathF.Pow(MathF.Abs(MathF.Sin(v * 9.5f)), 3)) * (1 - .35f * v); return V(3.0f + MathF.Cos(a) * l * .92f, 10 - .7f * u - .14f * l * MathF.Sin(a * 3), 11.2f - v * 1.4f - MathF.Sin(a) * l * .95f + .4f * MathF.Sin(v * 19) * u * .4f); }, 5, 9, web).On("finL").Tint((ref Spot p) => { float ray = MathF.Abs(MathF.Sin(p.V * 14.1f)); To(ref p, 0x22304C, .8f * Smooth(.45f, 0, p.U)); To(ref p, 0x6FC29A, .7f * Smooth(.3f, .65f, p.U) * ray); To(ref p, 0x6A3E86, Smooth(.72f, 1, p.U)); p.Glow = .18f * ray * p.U; }).Pair();
    }
}
