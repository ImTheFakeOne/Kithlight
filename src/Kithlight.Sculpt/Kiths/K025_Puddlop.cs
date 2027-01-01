using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>A pond snail that carries its own puddle. Its shell is grown in one winding line, as real ones are.</summary>
public static class Puddlop
{
    internal static readonly Vector3 Root = V(0, 5.6f, -3.4f), Top = V(0, 25.4f, -9.4f);
    /// <summary>A wound shell about an axis: how far up (0 to 1), how far into its whorl (0 in the seam below, 1 in the seam above), and the angle in turns.</summary>
    internal static (float T, float In, float Turn, float R) Wind(Vector3 p, Vector3 a, Vector3 b) { var d = b - a; float t = Math.Clamp(Vector3.Dot(p - a, d) / d.LengthSquared(), 0, 1); var n = Vector3.Normalize(d); var x = Vector3.Normalize(Vector3.Cross(n, Vector3.UnitZ)); var y = Vector3.Cross(n, x); var q = p - a - d * t; float ang = MathF.Atan2(Vector3.Dot(q, y), Vector3.Dot(q, x)) / MathF.Tau, w = -MathF.Log(1.07f - t) / .50f - ang + 8; return (t, w - MathF.Floor(w), MathF.Floor(w) + ang, q.Length()); }
    internal static void Shell(Sculpt s, Vector3 a, Vector3 b, float r, Coat coat, string joint, Painter more)
    {
        s.Use("shell", melt: 1.2f, fine: .2f, keep: 1.2f); var d = b - a; s.Loft([a - d * .02f, a + d * .2f, a + d * .4f, a + d * .6f, a + d * .8f, b], [r * .80f, r * 1.02f, r * .87f, r * .60f, r * .32f, r * .05f], null, coat, V(0, 0, 1)).On(joint).Ends(.5f).Comb(1, .1f, 0);
        s.Relief(r * .24f, p => { var (t, k, turn, _) = Wind(p, a, b); float big = (1.05f - t) * r; return big * .17f * MathF.Pow(MathF.Abs(k * 2 - 1.06f), 3.2f) + big * .010f * (1 + MathF.Sin(turn * 150)); }); s.Tint(more);
    }
    [Kith(25)] public static void Make(Sculpt s)
    {
        var flesh = new Coat(Stuff.WetSkin, 0x667F78, 0x8D988A); var sole = new Coat(Stuff.WetSkin, 0xB0A58C, 0x8E8570); var shell = new Coat(Stuff.Horn, 0x2F4A6C, 0x233653, Gloss: .15f); var water = new Coat(Stuff.WetSkin, 0x2A4F57, null, Gloss: .6f); var pit = new Coat(Stuff.WetSkin, 0x2B2C2E); s.Near = 9000;
        s.Joint("chest", "root", 0, 4, 5, Anim.Chest).Joint("neck", "chest", 0, 5.5f, 9, Anim.Neck).Joint("head", "neck", 0, 8, 12.2f, Anim.Skull).Joint("shellJ", "root", 0, 5, -3, Anim.Spine, .5f); s.Chain("stalkL", "head", Anim.Feeler, [V(1.5f, 10.2f, 13), V(2.4f, 13.6f, 13.5f)], .7f); s.Joint("lipL", "head", 1.3f, 8.2f, 15, Anim.Feeler, 1).Chain("tail", "root", Anim.Link, [V(0, 2, -6), V(0, 1.6f, -10.5f)], .4f);

        // --- The soft body: a broad foot with a loose hem, a back that rises into the neck ---
        s.Use("body", melt: 1.5f, fine: .2f, keep: 1.2f);
        s.Loft([V(0, 1.1f, -15), V(0, 2, -11), V(0, 3.4f, -4), V(0, 4.1f, 3), V(0, 5.3f, 8.6f), V(0, 7.9f, 12.2f), V(0, 9, 14)], [.5f, 2.3f, 4.1f, 4.2f, 3.3f, 2.75f, 1.9f], [.5f, 1.6f, 3, 3.5f, 3.3f, 2.75f, 1.9f], flesh).On("tail2", "tail1", "root", "chest", "neck", "head");
        s.Loft([V(0, .75f, -15.6f), V(0, .8f, -11), V(0, .9f, -4), V(0, .95f, 3), V(0, 1, 8.4f), V(0, 1.1f, 11.8f)], [.7f, 3.3f, 5.5f, 5.6f, 4.6f, 2.1f], [.4f, .7f, .85f, .9f, .9f, .6f], sole, sq: 2.5f).On("tail2", "tail1", "root", "chest").Blend(.7f);
        s.Ball(V(0, 7.6f, 14.1f), V(2.1f, 1.6f, 1.6f), flesh).On("head"); s.Ball(V(.85f, 6.7f, 14.7f), V(1, .7f, .9f), flesh).On("head").Blend(.4f).Pair(); s.Loft([V(0, 7.1f, 15.7f), V(0, 6.2f, 15.5f)], [.34f, .2f], null, pit).Carve(.2f);
        s.Loft([V(1.2f, 9.3f, 12.8f), V(1.9f, 12, 13.3f), V(2.5f, 14.8f, 13.6f), V(3.1f, 17, 14.5f)], [1.25f, .78f, .66f, .74f], null, flesh, V(0, 0, 1)).On("head", "stalk1L", "stalk2L").Pair(); s.Ball(V(3.15f, 17.4f, 14.7f), .98f, flesh).On("stalk2L").Blend(.5f).Pair();
        s.Loft([V(1, 8, 14.4f), V(1.8f, 7.8f, 16.3f), V(2.3f, 6.6f, 17.3f)], [.72f, .55f, .5f], null, flesh).On("lipL").Blend(.6f).Pair();
        s.Relief(.3f, p =>
        {
            float up = Smooth(1.6f, 3, p.Y); var c = Cells(V(p.X * 1.15f, p.Y * 1.15f, p.Z * .62f)); float warts = .15f * (1 - Smooth(0, .30f, c.Edge)) * up * Smooth(13, 9, p.Z) * Smooth(9.5f, 7, p.Y);
            float hem = (1 - up) * .10f * (1 + MathF.Sin(MathF.Atan2(p.X, p.Z * .6f + 1) * 21 + MathF.Sin(p.Z * .9f) * 1.4f + 2 * Noise(p * .4f))) * Smooth(1, 3, MathF.Abs(p.X) + MathF.Abs(p.Z + 2) * .3f); float ring = p.Y > 10 && p.Z > 11 ? .03f * (1 + MathF.Sin(p.Y * 4)) : 0; return warts + hem + ring;
        });
        s.Tint((ref Spot p) =>
        {
            var q = p.P; var c = Cells(V(q.X * 1.15f, q.Y * 1.15f, q.Z * .62f)); float up = Smooth(1.5f, 2.6f, q.Y), crack = (1 - Smooth(.02f, .25f, c.Edge)) * up; Life(ref p, .35f, 0x4B5F55, .6f, .2f); p.C *= 1 + (c.Piece - .5f) * .16f * up; To(ref p, 0x34443F, crack * .55f);
            float top = Smooth(.2f, .95f, p.N.Y) * up; To(ref p, 0x3E534F, .5f * top); To(ref p, 0x93A08C, .55f * (1 - Smooth(1.8f, 4.2f, q.Y)) * up); To(ref p, 0x2F403F, .8f * Smooth(.55f, .15f, MathF.Abs(MathF.Abs(q.X) - 1.2f)) * Smooth(4, 7, q.Z) * Smooth(13, 11, q.Z) * top);  // two dark lines down the neck
            To(ref p, 0x566F6B, .5f * Smooth(12, 16, q.Y)); To(ref p, 0x2F403F, .55f * Smooth(.60f, .78f, Noise(q * 2.2f)) * Smooth(8, 12, q.Z)); if (q.Y < 1.9f) { To(ref p, 0x7D7462, .6f * Smooth(.5f, .75f, Noise(q * .7f))); To(ref p, 0xC8BEA2, .5f * Smooth(1, 1.6f, q.Y)); }
        });
        s.Eye(V(3.28f, 17.5f, 14.95f), .74f, V(.55f, .05f, .84f), 0xC98A2C, Pupil.Round, .92f, 36, 34, 0, "stalk2L", .2f, 0x1E2223);

        // --- Shell: blue and old gold, wound in one line from the tip, its lip open towards the neck ---
        Painter bands = (ref Spot p) =>
        {
            var (t, k, turn, _) = Wind(p.P, Root, Top); float wob = .03f * MathF.Sin(turn * 31) + .05f * (Noise(p.P * .6f) - .5f); k += wob; float gold = Smooth(.40f, .48f, k) * (1 - Smooth(.86f, .92f, k)); p.C = Rgb(0x2C4767); To(ref p, 0x1E3150, Smooth(.3f, .05f, k) * .7f); To(ref p, 0x4D7290, .55f * Smooth(.15f, .28f, k) * (1 - Smooth(.28f, .40f, k)));
            To(ref p, 0xB98539, gold); To(ref p, 0xD3AC62, gold * .6f * Smooth(.55f, .66f, k) * (1 - Smooth(.7f, .82f, k))); To(ref p, 0x6B3A1E, .9f * Smooth(.05f, .0f, MathF.Abs(k - .93f)) ); To(ref p, 0x7A4522, .7f * Smooth(.035f, 0, MathF.Abs(k - .43f)));
            float line = Noise(V(turn * 46, 1, 2)); p.C *= .80f + .34f * line; float rest = Noise(V(turn * 9, 4, 2)); To(ref p, 0x2A2226, .55f * Smooth(.70f, .84f, rest));                                                          // growth: fine lines, and a dark one for every winter
            To(ref p, 0x56613A, .65f * Smooth(.50f, .74f, Noise(p.P * .45f)) * Smooth(.38f, .05f, t)); To(ref p, 0xBDB4A0, .75f * Smooth(.86f, .97f, t) + .5f * Smooth(.74f, .84f, Noise(p.P * .8f + V(5, 5, 5)))); p.Gloss -= .25f * Smooth(.4f, .7f, Noise(p.P * .5f));
        }; Shell(s, Root, Top, 7.4f, shell, "shellJ", bands);
        s.Use("lip", melt: .5f, fine: .18f).Plate([V(-.3f, 8, -2.4f), V(-.2f, 7.3f, .8f), V(-.1f, 6.5f, 3.2f), V(0, 6.1f, 4.8f)], [6.6f, 5.9f, 5.2f, 5.4f], [7.4f, 6.2f, 4.9f, 4.8f], shell, .17f, .83f, .55f).On("shellJ").Comb(1, 0, 0);
        s.Tint((ref Spot p) => { bands(ref p); float e = p.P.Z + .3f * (p.P.Y - 8); To(ref p, 0x6B3A1E, Smooth(3, 3.7f, e) * .8f); To(ref p, 0xCDBB95, Smooth(3.8f, 4.5f, e)); p.C *= .84f + .28f * Noise(V(0, 1, p.P.Z * 3.2f)); To(ref p, 0x56613A, .5f * Smooth(.55f, .75f, Noise(p.P * .5f)) * Smooth(9, 5, p.P.Y)); if (Vector3.Dot(p.N, V(p.P.X, p.P.Y - 5, 0)) < 0) To(ref p, 0x9C8F86, .8f); });

        // --- The puddle it never leaves ---
        static float Shore(float a) => 1 + .07f * MathF.Sin(a * 3 + 1) + .05f * MathF.Sin(a * 5 + 2.2f) + .03f * MathF.Sin(a * 9);
        s.Sheet((u, v) => { float a = v * MathF.Tau, r = u * Shore(a); return V(MathF.Sin(a) * 9.6f * r, .30f + .07f * MathF.Cos(u * 17) * u - .26f * MathF.Pow(u, 8), -1.2f + MathF.Cos(a) * 15.2f * r); }, 7, 42, water).On("root").Tint((ref Spot p) => { To(ref p, 0x1C363D, .8f * Smooth(.95f, .5f, p.U)); To(ref p, 0x5E8C90, .5f * Smooth(.10f, 0, MathF.Abs(p.U - .72f))); To(ref p, 0x6F8F86, .55f * Smooth(.9f, 1, p.U)); p.C *= .9f + .2f * Noise(p.P * .5f); });
    }
}
