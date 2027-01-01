using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>What walking cairns (Cobblet, Menhirn) are made of: field stones split along their grain, lichen, moss with a hem, and the dark earth that holds it all together.</summary>
static class RockParts
{
    public static readonly Coat Moss = new(Stuff.Moss, 0x485C32, 0x2C3F28), Earth = new(Stuff.Clay, 0x3A2F26, 0x241D18), Dark = new(Stuff.Stone, 0x141013);
    static float Rnd(int seed, int i) => Noise(V(seed * 7.31f + .5f, i * 3.77f + .5f, (seed + i) * 1.93f + .5f));
    static int count;
    /// <summary>One boulder: a rounded block with some of its corners split off. half: its half sizes. The bigger z, the coarser its detail.</summary>
    public static void Stone(Sculpt s, string name, Vector3 at, Vector3 half, Vector3 turn, int seed, string joint, uint colour, float z = 1, float round = .78f, int cuts = 7, float? fine = null, float keep = 1, Func<Vector3, float>? cut = null, Painter? paint = null)
    {
        var coat = new Coat(Stuff.Stone, colour); float small = MathF.Min(half.X, MathF.Min(half.Y, half.Z)); s.Use(name, melt: .2f * z, fine: fine, keep: keep); s.Box(at, half, small * round, coat, turn).On(joint); var q = Quaternion.CreateFromYawPitchRoll(turn.Y * MathF.PI / 180, turn.X * MathF.PI / 180, turn.Z * MathF.PI / 180);
        for (int i = 0; i < cuts; i++)
        {   // a plane through a shoulder of the stone, seen from its middle
            float y = Rnd(seed, i) * 1.7f - .85f, a = (i + Rnd(seed, i + 40) * .9f) * 2.4f; var n = Vector3.Normalize(V(MathF.Cos(a), y * 1.25f, MathF.Sin(a))); float reach = (n * half).Length() * (.93f + .10f * Rnd(seed, i + 80)); var w = Vector3.Transform(n, q); float big = 40 * z;
            s.Box(at + w * (reach + big), V(big, big, big), .01f, coat, V(-MathF.Asin(w.Y) * 180 / MathF.PI, MathF.Atan2(w.X, w.Z) * 180 / MathF.PI, 0)).Carve(small * .11f);
        }
        float often = 1 / (small * 1.9f); var grain = Vector3.Normalize(Vector3.Transform(V(.25f, 1, .12f), q)); var o = V(seed * 3.1f, seed * 1.7f, seed * .9f);
        s.Relief(small * .22f + (cut is null ? 0 : .8f), p => { var v = (p - at) * often + o; var (e, piece) = Cells(v * .62f); float crack = (1 - Smooth(.01f, .07f, e)) * Smooth(.35f, .55f, Noise(v * .7f + V(5, 5, 5))); float layer = MathF.Abs(MathF.IEEERemainder(Vector3.Dot(p - at, grain) * often * 1.5f + Noise(v * 1.2f) * .7f, 1)) * 2; return (cut?.Invoke(p) ?? 0) + small * (.11f * crack + .030f * (1 - Smooth(0, .35f, layer)) + .050f * (Noise(v * 2.6f) - .5f) + .045f * Smooth(.66f, .78f, Noise(v * 4.2f))); });
        s.Tint((ref Spot p) => Weather(ref p, at, often, o, grain, z)); if (paint is not null) s.Tint(paint);
    }
    static void Weather(ref Spot p, Vector3 at, float often, Vector3 o, Vector3 grain, float z)
    {
        if (p.Stuff != Stuff.Stone || p.Glow > .05f) return; var v = (p.P - at) * often + o; float n = Noise(v * 1.1f), m = Noise(v * 3.1f), layer = MathF.Abs(MathF.IEEERemainder(Vector3.Dot(p.P - at, grain) * often * 1.5f + Noise(v * 1.2f) * .7f, 1)) * 2; p.C *= .74f + .32f * n + .20f * m; p.C *= .90f + .14f * Smooth(0, .5f, layer); p.C = Vector3.Lerp(p.C, p.C * new Vector3(1.08f, .99f, .88f), Smooth(.5f, .75f, Noise(v * .8f + V(7, 1, 3)))); p.C = Vector3.Lerp(p.C, p.C * .60f, .6f * Smooth(.1f, -.8f, p.N.Y)); p.C = Vector3.Lerp(p.C, p.C * 1.22f, .5f * Smooth(.45f, .95f, p.N.Y));
        // Lichen in round patches, ochre and grey-green, never underneath.
        float l = Smooth(.70f, .735f, Noise(p.P * (.42f / z) + V(11, 3, 8))) * Smooth(.42f, .5f, m + .1f) * Smooth(-.35f, .1f, p.N.Y); p.C = Vector3.Lerp(p.C, Rgb(0x86703A) * (.8f + .4f * m), l * .85f); float l2 = Smooth(.68f, .71f, Noise(p.P * (.55f / z) + V(2, 13, 5))) * Smooth(-.2f, .3f, p.N.Y); p.C = Vector3.Lerp(p.C, Rgb(0x7E8768) * (.8f + .4f * m), l2 * .7f);
        // Moss starts where rain stays.
        float g = Smooth(.70f, .92f, p.N.Y * .75f + Noise(p.P * (.5f / z) + V(6, 6, 2)) * .55f) * Smooth(.3f, .5f, m + .2f); if (g > .6f) { p.Stuff = Stuff.Moss; p.Gloss = 0; } p.C = Vector3.Lerp(p.C, Rgb(0x435632) * (.75f + .5f * m), g);
    }
    /// <summary>A cushion of moss with a hem of hanging tufts and some blades of grass standing in it.</summary>
    public static void Cushion(Sculpt s, string name, Vector3 at, Vector3 r, string joint, int tufts, int blades, float len, float z = 1, Func<Vector3, float>? where = null)
    {
        s.Use(name, melt: .6f * z); s.Ball(at, r, Moss).On(joint); s.Relief(.9f * z, p => .55f * z * (Noise(p * (.9f / z)) - .5f) + .5f * z * (Noise(p * (.35f / z)) - .5f)); s.Tint(Green); int seed = ++count;
        s.Grow(tufts, q => (q.N.Y < .35f && q.N.Y > -.5f ? 1 : 0) * (where?.Invoke(q.P) ?? 1), (q, c) => s.Lock(q.P - q.N * .25f * z, q.P + Vector3.Normalize(q.N * (.45f + .2f * c) - Vector3.UnitY) * len * (.75f + .6f * c), (.55f + .25f * c) * z, Moss, q.N, .14f * len, 3).Light(c * .12f - .06f).Tip(0x687C42, .3f), seed);
        if (blades > 0) s.Grow(blades, q => q.N.Y > .55f ? 1 : 0, (q, c) => s.Lock(q.P - q.N * .2f * z, q.P + Vector3.Normalize(q.N + V(c - .5f, .5f, MathF.Sin(c * 9) * .5f)) * len * (.7f + .7f * c), .16f * z, new Coat(Stuff.Leaf, 0x5E7F34), V(c - .5f, 0, .5f), .2f * len, 4).Tip(0x93A04E, .5f), seed + 50);
    }
    static void Green(ref Spot p) { float n = Noise(p.P * .6f) * .5f + Noise(p.P * 1.7f) * .5f; p.C *= .70f + .6f * n; p.C = Vector3.Lerp(p.C, Rgb(0x74803E), .45f * Smooth(.55f, .75f, Noise(p.P * .4f + V(3, 3, 9))) * Smooth(.2f, .8f, p.N.Y)); p.C = Vector3.Lerp(p.C, Rgb(0x223A22), .5f * Smooth(.1f, -.6f, p.N.Y)); }
    /// <summary>A small white flower on its stem: the one soft thing about them. It nods.</summary>
    public static void Daisy(Sculpt s, string on, Vector3 root, Vector3 head, float z)
    {
        s.Joint("stem", on, root.X, root.Y, root.Z, Anim.Feeler, .8f); var mid = (root + head) / 2 + V(.35f, .1f, -.25f) * z; var green = new Coat(Stuff.Leaf, 0x4E7230); s.Whisker([root, mid, head], .17f * z, green, .7f).On("stem"); s.Leaf(mid - V(0, .5f * z, 0), mid + V(-1.5f, .5f, .5f) * z, .42f * z, green, V(0, 1, 0), .2f).On("stem"); s.Leaf(mid - V(0, .9f * z, 0), mid + V(1.2f, -.1f, -.8f) * z, .36f * z, green, V(0, 1, 0), .2f).On("stem");
        var up = Vector3.Normalize(V(.15f, 1, .55f)); var x = Vector3.Normalize(Vector3.Cross(up, Vector3.UnitZ)); var y = Vector3.Cross(x, up); var white = new Coat(Stuff.Petal, 0xD6D2C4); for (int i = 0; i < 10; i++) { float a = i * MathF.Tau / 10 + .15f * MathF.Sin(i * 5); var d = x * MathF.Cos(a) + y * MathF.Sin(a); s.Petal(head + d * .25f * z, head + d * (1.45f + .15f * MathF.Sin(i * 3)) * z + up * .22f * z, .36f * z, white, up).On("stem").Light(-.02f * (i % 3)); }
        s.Use("daisy", fine: .09f * z).Ball(head + up * .12f * z, V(.44f, .32f, .44f) * z, new Coat(Stuff.Moss, 0xB88A28)).On("stem");
    }
}
