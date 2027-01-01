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
        s.Relief(r * .24f, p => { var (t, k, turn, _) = Wind(p, a, b); float big = (1.05f - t) * r * Smooth(2.4f, -.6f, p.Z + .3f * (p.Y - 8)); return big * .17f * MathF.Pow(MathF.Abs(k * 2 - 1.06f), 3.2f) + big * .010f * (1 + MathF.Sin(turn * 150)); }); s.Tint(more);
    }
    [Kith(25)] public static void Make(Sculpt s) => Snail(s, Root, Top, 7.4f, false);
    /// <summary>Harbourne: the same animal many years on. People have built on it.</summary>
    [Kith(26)] public static void Grown(Sculpt s)
    {
        Vector3 a = V(0, 6, -3.2f), b = V(0, 23.4f, -8.8f); Snail(s, a, b, 9, true); var d = Vector3.Normalize(b - a); var f = Vector3.Normalize(Vector3.Cross(Vector3.UnitX, d)); var tip = a + (b - a) * .97f;
        var wood = new Coat(Stuff.Bark, 0x5A4431, 0x3B2C22); var old = new Coat(Stuff.Bark, 0x7A6248, 0x4C3B2C); var rope = new Coat(Stuff.Cloth, 0x94805C, 0x6C5C44); var iron = new Coat(Stuff.Metal, 0x2E3033, null, Gloss: -.5f); var copper = new Coat(Stuff.Metal, 0x8A6A3C, 0x5A4630, Gloss: -.3f); var lamp = new Coat(Stuff.Ember, 0xFFC766, Glow: .9f); var shellbit = new Coat(Stuff.Horn, 0x9A9890, 0x6E6A62); var weed = new Coat(Stuff.Leaf, 0x3C5A34, 0x2C4329);

        // --- The light at the top of the shell: a gallery, a glazed lamp in an iron cage, a beaten copper roof ---
        s.Use("light", melt: 0, fine: .16f, keep: 1.3f); s.Loft([tip - d * 1.8f, tip, tip + d * .4f], [1.9f, 1.55f, 1.5f], null, old, V(0, 0, 1)).Ends(.1f).On("shellJ"); s.Loft([tip + d * .35f, tip + d * .9f], [2.35f, 2.3f], null, wood, V(0, 0, 1)).Ends(.12f).On("shellJ"); s.Tint((ref Spot p) => { Life(ref p, .9f, 0x2F2219, .8f); To(ref p, 0x9A8768, .5f * Smooth(.6f, 1, p.N.Y)); });
        s.Alone(s.Loft([tip + d * .8f, tip + d * 2.2f, tip + d * 3.9f], [1.15f, 1.2f, 1.1f], null, lamp, V(0, 0, 1))).Ends(.1f).On("shellJ"); for (int i = 0; i < 6; i++) { float q = i * MathF.Tau / 6; var o = (V(1, 0, 0) * MathF.Cos(q) + f * MathF.Sin(q)) * 1.34f; s.Whisker([tip + d * .7f + o, tip + d * 2.3f + o * 1.04f, tip + d * 4 + o], .17f, iron, 1).On("shellJ"); } foreach (float h in new[] { 1.5f, 3.1f }) s.Whisker(Enumerable.Range(0, 13).Select(i => tip + d * h + (V(1, 0, 0) * MathF.Cos(i * MathF.Tau / 12) + f * MathF.Sin(i * MathF.Tau / 12)) * 1.36f).ToArray(), .09f, iron, 1).On("shellJ");
        s.Use("roof", melt: 0, fine: .16f); s.Loft([tip + d * 3.8f, tip + d * 4.1f, tip + d * 5, tip + d * 6, tip + d * 6.8f], [2, 2.05f, 1.25f, .55f, .2f], null, copper, V(0, 0, 1)).Ends(.08f).On("shellJ"); s.Ball(tip + d * 7, .36f, copper).On("shellJ"); s.Tint((ref Spot p) => { Life(ref p, .8f, 0x4E3B26, .7f); To(ref p, 0x5E8573, .8f * Smooth(.45f, .66f, Noise(p.P * .9f + V(2, 2, 2)))); var q = p.P - tip; float a1 = MathF.Atan2(Vector3.Dot(q, f), q.X); To(ref p, 0x2E241A, .7f * (1 - Smooth(.05f, .25f, MathF.Abs(MathF.Sin(a1 * 4))))); });

        // --- A jetty round the shell: weathered planks on brackets, posts, and a rope that sags between them ---
        var deck = a + (b - a) * .25f; Vector3 Rim(float q, float r) => deck + (V(1, 0, 0) * MathF.Sin(q) + f * MathF.Cos(q)) * r; s.Use("deck", melt: 0, fine: .2f, keep: .8f); int planks = 27;
        for (int i = 0; i < planks; i++) { float q = (i + .5f) / planks * MathF.Tau; if (MathF.Abs(q - 3.5f) < .28f) continue; float l = .5f * Noise(V(i * 1.3f, 0, 0)), r0 = 8, r1 = 12.3f + l * 2 - .5f; var p0 = Rim(q, r0) + d * (l * .3f); var p1 = Rim(q, r1) + d * (Noise(V(0, i * 1.3f, 0)) * .35f - .1f); s.Alone(s.Loft([p0, p1], [.98f, 1.22f], [.28f, .25f], i % 3 == 0 ? old : wood, d, 5)).Ends(.1f).On("shellJ").Light((Noise(V(3, 0, i * 1.3f)) - .5f) * .14f); }
        s.Loft(Enumerable.Range(0, 9).Select(i => Rim(-2.7f + i * .74f, 11.3f) - d * .5f).ToArray(), [.32f], [.42f], wood, d, 3).On("shellJ"); float[] posts = [-2.62f, -1.75f, -.95f, -.32f, .36f, 1.02f, 1.85f, 2.7f]; var heads = new List<Vector3>();
        for (int i = 0; i < posts.Length; i++) { float q = posts[i], tall = 4.3f + Noise(V(i * 2.3f, 1, 0)) * 1.2f; var o = Vector3.Normalize(Rim(q, 1) - deck); var c = Rim(q, 11.9f); var lean = o * .35f * (Noise(V(0, i * 2.3f, 0)) - .2f); s.Loft([c - d * 2.6f, c + d * tall * .5f + lean, c + d * tall + lean * 2], [.55f, .5f, .44f], null, i % 2 == 0 ? wood : old, V(0, 0, 1)).Ends(.25f).Blend(0).On("shellJ"); heads.Add(c + d * (tall - .6f) + lean * 1.9f); }
        s.Tint((ref Spot p) => { Life(ref p, .6f, 0x33271E, .8f, .3f); To(ref p, 0x8F8471, .5f * Smooth(.55f, 1, Vector3.Dot(p.N, d)) * Smooth(.3f, .7f, Noise(p.P * .9f))); float below = Vector3.Dot(p.P - deck, d); To(ref p, 0x3E4A2C, .7f * Smooth(-.6f, -2, below)); });
        for (int i = 0; i + 1 < heads.Count; i++) { var p0 = heads[i]; var p1 = heads[i + 1]; var m = (p0 + p1) / 2 - V(0, .12f * Vector3.Distance(p0, p1) + .2f, 0); s.Whisker([p0, Vector3.Lerp(p0, m, .55f) - V(0, .25f, 0), m, Vector3.Lerp(p1, m, .55f) - V(0, .25f, 0), p1], .23f, rope, 1).On("shellJ"); s.Use("knots", melt: 0, fine: .14f).Ball(p0, V(.62f, .32f, .62f), rope).On("shellJ"); }
        s.Whisker([heads[^1], heads[^1] - d * 3 + f * -.8f, heads[^1] - d * 6.4f - f * .6f], .2f, rope, .9f).On("shellJ");

        // --- What settles on anything that stands long in water ---
        int n = 0; foreach (var (x, y, z) in new[] { (5f, 2.3f, 4.5f), (5.5f, 2, 2.2f), (4.6f, 2.9f, 3.2f), (5.7f, 1.9f, -3.5f), (4.9f, 2.5f, -5.2f), (4.3f, 2.9f, 6.9f), (-5.2f, 2.2f, 3.4f), (-4.7f, 2.8f, 1.9f), (-5.6f, 1.9f, -1), (-4.6f, 2.6f, 6), (-4.9f, 2.4f, -6.2f) }) { var o = Vector3.Normalize(V(x, 2.2f, 0)); float r = .42f + .42f * Noise(V(++n * 1.9f, 0, 0)); var c = V(x, y, z); s.Use("barnacles", melt: 0, fine: .14f).Loft([c - o * .5f, c + o * r * .6f, c + o * r * 1.15f], [r * 1.45f, r * .95f, r * .52f], null, shellbit).Ends(.15f).On("root"); s.Ball(c + o * r * 1.3f, V(r * .34f, r * .5f, r * .34f), new Coat(Stuff.Skin, 0x1E2322)).Carve(.05f); }
        s.Use("barnacles").Tint((ref Spot p) => { p.C *= .75f + .45f * Noise(p.P * 2.4f); To(ref p, 0x55604A, .5f * Smooth(.5f, .7f, Noise(p.P * .8f))); });
        foreach (var (x, y, z, l, w) in new[] { (4.9f, 3.6f, .6f, 4.6f, .7f), (5, 3.4f, 1.3f, 3.8f, .6f), (4.8f, 3.4f, -4, 4.2f, .7f), (4.4f, 3.7f, 5.4f, 3.6f, .6f), (-4.9f, 3.6f, 0, 4.4f, .7f), (-4.9f, 3.4f, -2.6f, 3.8f, .65f), (-4.4f, 3.7f, 4.6f, 4, .6f) }) { float sx = MathF.Sign(x); Strap(s, V(x, y, z), V(x + sx * 2.1f, y - l * .78f, z - .8f), w, weed, V(sx, .6f, 0), .7f, 6, .25f).On("root").Tip(0x6B7A3A, .5f, 1); }
        foreach (float q in new[] { -1.3f, .95f, 1.5f, 2.3f }) { var c = Rim(q, 12.2f) - d * .4f; var o = Vector3.Normalize(Rim(q, 1) - deck); Strap(s, c, c + V(0, -4.2f, 0) + o * .5f, .55f, weed, o, .4f, 6, .25f).On("shellJ").Tip(0x6B7A3A, .5f, 1); }
    }
    static void Snail(Sculpt s, Vector3 Root, Vector3 Top, float R, bool old)
    {
        var flesh = new Coat(Stuff.WetSkin, 0x667F78, 0x8D988A); var sole = new Coat(Stuff.WetSkin, 0xB0A58C, 0x8E8570); var shell = new Coat(Stuff.Horn, 0x2F4A6C, 0x233653, Gloss: .15f); var water = new Coat(Stuff.WetSkin, 0x2A4F57, null, Gloss: .6f); var pit = new Coat(Stuff.WetSkin, 0x2B2C2E); s.Near = old ? 12000 : 9000; if (old) { flesh = new Coat(Stuff.WetSkin, 0x45605D, 0x73807A); sole = new Coat(Stuff.WetSkin, 0x8F8A78, 0x77705F); }
        s.Joint("chest", "root", 0, 4, 5, Anim.Chest).Joint("neck", "chest", 0, 5.5f, 9, Anim.Neck).Joint("head", "neck", 0, 8, 12.2f, Anim.Skull).Joint("shellJ", "root", 0, 5, -3, Anim.Spine, .5f); s.Chain("stalkL", "head", Anim.Feeler, [V(1.5f, 10.2f, 13), V(2.4f, 13.6f, 13.5f)], .7f); s.Joint("lipL", "head", 1.3f, 8.2f, 15, Anim.Feeler, 1).Chain("tail", "root", Anim.Link, [V(0, 2, -6), V(0, 1.6f, -10.5f)], .4f);

        // --- The soft body: a broad foot with a loose hem, a back that rises into the neck ---
        s.Use("body", melt: 1.5f, fine: .165f, keep: 1.2f);
        s.Loft([V(0, 1.1f, -15), V(0, 2, -11), V(0, 3.4f, -4), V(0, 4.1f, 3), V(0, 5.3f, 8.6f), V(0, 7.9f, 12.2f), V(0, 9, 14)], [.5f, 2.3f, 4.1f, 4.2f, 3.3f, 2.75f, 1.9f], [.5f, 1.6f, 3, 3.5f, 3.3f, 2.75f, 1.9f], flesh).On("tail2", "tail1", "root", "chest", "neck", "head");
        s.Loft([V(0, .75f, -15.6f), V(0, .8f, -11), V(0, .9f, -4), V(0, .95f, 3), V(0, 1, 8.4f), V(0, 1.1f, 11.8f)], [.7f, 3.3f, 5.5f, 5.6f, 4.6f, 2.1f], [.4f, .7f, .85f, .9f, .9f, .6f], sole, sq: 2.5f).On("tail2", "tail1", "root", "chest").Blend(.7f);
        s.Ball(V(0, 7.6f, 14.1f), V(2.1f, 1.6f, 1.6f), flesh).On("head"); s.Ball(V(.85f, 6.7f, 14.7f), V(1, .7f, .9f), flesh).On("head").Blend(.4f).Pair(); s.Loft([V(0, 7.1f, 15.7f), V(0, 6.2f, 15.5f)], [.34f, .2f], null, pit).Carve(.2f);
        s.Loft([V(1.2f, 9.3f, 12.8f), V(1.9f, 12, 13.3f), V(2.5f, 14.8f, 13.6f), V(3.1f, 17, 14.5f)], [1.25f, .78f, .66f, .74f], null, flesh, V(0, 0, 1)).On("head", "stalk1L", "stalk2L").Pair(); s.Ball(V(3.15f, 17.4f, 14.7f), .98f, flesh).On("stalk2L").Blend(.5f).Pair();
        s.Loft([V(1, 8, 14.4f), V(1.8f, 7.8f, 16.3f), V(2.3f, 6.6f, 17.3f)], [.72f, .55f, .5f], null, flesh).On("lipL").Blend(.6f).Pair();
        s.Relief(.3f, p =>
        {
            float up = Smooth(1.6f, 3, p.Y); var c = Cells(V(p.X * 1.55f, p.Y * 1.55f, p.Z * .95f)); float back = Smooth(13.5f, 9, p.Z) * Smooth(10, 7, p.Y), warts = (.055f + .085f * back) * (1 - Smooth(0, .30f, c.Edge)) * up * Smooth(15, 9.5f, p.Y);
            float hem = (1 - up) * .10f * (1 + MathF.Sin(MathF.Atan2(p.X, p.Z * .6f + 1) * 21 + MathF.Sin(p.Z * .9f) * 1.4f + 2 * Noise(p * .4f))) * Smooth(1, 3, MathF.Abs(p.X) + MathF.Abs(p.Z + 2) * .3f); float ring = p.Y > 10 && p.Z > 11 ? .03f * (1 + MathF.Sin(p.Y * 4)) : 0; return warts + hem + ring;
        });
        s.Tint((ref Spot p) =>
        {
            var q = p.P; var c = Cells(V(q.X * 1.55f, q.Y * 1.55f, q.Z * .95f)); float up = Smooth(1.5f, 2.6f, q.Y), crack = (1 - Smooth(.02f, .25f, c.Edge)) * up; Life(ref p, .35f, old ? 0x2E4340u : 0x4B5F55u, .6f, .2f); p.C *= 1 + (c.Piece - .5f) * .16f * up; To(ref p, 0x34443F, crack * .6f); p.Gloss += .30f;
            float top = Smooth(.2f, .95f, p.N.Y) * up; To(ref p, 0x3E534F, .5f * top); To(ref p, old ? 0x6F7F70u : 0x93A08Cu, .55f * (1 - Smooth(1.8f, 4.2f, q.Y)) * up); To(ref p, 0x2F403F, .8f * Smooth(.55f, .15f, MathF.Abs(MathF.Abs(q.X) - 1.2f)) * Smooth(4, 7, q.Z) * Smooth(13, 11, q.Z) * top);  // two dark lines down the neck
            To(ref p, 0x566F6B, .5f * Smooth(12, 16, q.Y)); To(ref p, 0x2F403F, .55f * Smooth(.60f, .78f, Noise(q * 2.2f)) * Smooth(8, 12, q.Z)); if (q.Y < 1.9f) { To(ref p, 0x7D7462, .6f * Smooth(.5f, .75f, Noise(q * .7f))); To(ref p, 0xC8BEA2, .5f * Smooth(1, 1.6f, q.Y)); }
        });
        s.Eye(V(3.28f, 17.5f, 14.95f), .74f, V(.55f, .05f, .84f), 0xC98A2C, Pupil.Round, .92f, old ? 24 : 36, old ? 28 : 34, 0, "stalk2L", .2f, 0x1E2223);

        // --- Shell: blue and old gold, wound in one line from the tip, its lip open towards the neck ---
        Painter bands = (ref Spot p) =>
        {
            var (t, k, turn, _) = Wind(p.P, Root, Top); float wob = .03f * MathF.Sin(turn * 31) + .05f * (Noise(p.P * .6f) - .5f); k += wob; float gold = Smooth(.40f, .48f, k) * (1 - Smooth(.86f, .92f, k)); p.C = Rgb(0x2C4767); To(ref p, 0x1E3150, Smooth(.3f, .05f, k) * .7f); To(ref p, 0x4D7290, .55f * Smooth(.15f, .28f, k) * (1 - Smooth(.28f, .40f, k)));
            To(ref p, 0xB98539, gold); To(ref p, 0xD3AC62, gold * .6f * Smooth(.55f, .66f, k) * (1 - Smooth(.7f, .82f, k))); To(ref p, 0x6B3A1E, .9f * Smooth(.05f, .0f, MathF.Abs(k - .93f)) ); To(ref p, 0x7A4522, .7f * Smooth(.035f, 0, MathF.Abs(k - .43f)));
            float line = Noise(V(turn * 46, 1, 2)); p.C *= .80f + .34f * line; float rest = Noise(V(turn * 9, 4, 2)); To(ref p, 0x2A2226, .55f * Smooth(.70f, .84f, rest));                                                          // growth: fine lines, and a dark one for every winter
            To(ref p, 0x56613A, .65f * Smooth(.50f, .74f, Noise(p.P * .45f)) * Smooth(.38f, .05f, t)); To(ref p, 0xBDB4A0, .75f * Smooth(.86f, .97f, t) + .5f * Smooth(.74f, .84f, Noise(p.P * .8f + V(5, 5, 5)))); p.Gloss -= .25f * Smooth(.4f, .7f, Noise(p.P * .5f));
        }; Shell(s, Root, Top, R, shell, "shellJ", bands);
        s.Use("shell").Plate([V(-.3f, 8, -2.4f), V(-.2f, 7.3f, .8f), V(-.1f, 6.5f, 3.2f), V(0, 6.1f, 4.8f)], old ? [7.2f, 6.6f, 5.8f, 6f] : [6.2f, 5.8f, 5.2f, 5.5f], old ? [7.8f, 6.8f, 5.4f, 5.2f] : [7, 6.1f, 4.9f, 4.9f], shell, .17f, .83f, .85f).On("shellJ").Comb(1, 0, 0).Blend(1.8f);
        s.Tint((ref Spot p) => { float e = p.P.Z + .3f * (p.P.Y - 8); float n = .5f * Noise(p.P * .8f); To(ref p, 0x8A5A2C, Smooth(1.6f, 3.4f, e + n) * .55f); To(ref p, 0xC6B38C, Smooth(2.9f, 4.4f, e + n)); if (Vector3.Dot(p.N, V(p.P.X, p.P.Y - 5, 0)) < 0 && p.P.Z > 1) { To(ref p, 0xA89A8C, .85f); p.Gloss += .2f; } });

        // --- The puddle it never leaves ---
        static float Shore(float a) => 1 + .07f * MathF.Sin(a * 3 + 1) + .05f * MathF.Sin(a * 5 + 2.2f) + .03f * MathF.Sin(a * 9);
        s.Sheet((u, v) => { float a = v * MathF.Tau, r = u * Shore(a); return V(MathF.Sin(a) * 9.6f * r, .30f + .07f * MathF.Cos(u * 17) * u - .26f * MathF.Pow(u, 8), -1.2f + MathF.Cos(a) * 15.2f * r); }, 7, 42, water).On("root").Tint((ref Spot p) => { To(ref p, 0x1C363D, .8f * Smooth(.95f, .5f, p.U)); To(ref p, 0x5E8C90, .5f * Smooth(.10f, 0, MathF.Abs(p.U - .72f))); To(ref p, 0x6F8F86, .55f * Smooth(.9f, 1, p.U)); p.C *= .9f + .2f * Noise(p.P * .5f); });
    }
}
