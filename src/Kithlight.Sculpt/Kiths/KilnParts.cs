using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>What the kiln beetles (Kilnit, Kilnarch) share: jointed legs, chimneys, and clay that has been through the fire.</summary>
static class KilnParts
{
    public static readonly Coat Dark = new(Stuff.Chitin, 0x56302C, 0x2B161B, Gloss: -.35f), Horn = new(Stuff.Horn, 0xAE8856, 0x634230, Gloss: -.25f), Fire = new(Stuff.Ember, 0xFF9A30, Glow: .95f), Core = new(Stuff.Ember, 0xE8641C, Glow: .85f), Soot = new(Stuff.Clay, 0x1D1014);

    /// <summary>A beetle's leg: thigh, a shell cap over the knee, a ribbed shin with spurs, three small toe joints, two hooks. z is the size of it: 1 is Kilnox.</summary>
    public static void Leg(Sculpt s, string n, string on, Vector3 hip, Vector3 knee, Vector3 foot, float z, Coat skin, Coat cap, int spurs, float thick = 1)
    {
        string a = n + "1L", b = n + "2L", c = n + "3L"; s.Joint(a, on, hip.X, hip.Y, hip.Z, Anim.Hip).Joint(b, a, knee.X, knee.Y, knee.Z, Anim.Knee).Joint(c, b, foot.X, foot.Y, foot.Z, Anim.Foot);
        var o = Vector3.Normalize(V(foot.X - hip.X, 0, foot.Z - hip.Z)); var side = Vector3.Cross(o, Vector3.UnitY); var d = Vector3.Normalize(foot - knee); var up = Vector3.UnitY; float r = z * thick;
        s.Use("leg" + n, melt: .5f * z); var inn = hip - o * 1.5f * z;
        s.Loft([inn, Vector3.Lerp(hip, knee, .35f) + up * .5f * z, Vector3.Lerp(hip, knee, .7f) + up * .6f * z, knee], [1.9f * r, 2.3f * r, 2.1f * r, 1.25f * r], [2.1f * r, 2.9f * r, 2.4f * r, 1.35f * r], skin).On(a).Pair();
        s.Loft([knee, Vector3.Lerp(knee, foot, .3f) + o * .7f * z, Vector3.Lerp(knee, foot, .75f) + o * .25f * z, foot], [1.2f * r, 1.6f * r, 1.15f * r, .95f * r], [1.2f * r, 1.9f * r, 1.25f * r, .9f * r], skin, o).On(b).Tip(0x6E4836, .55f).Pair();
        s.Ball(foot, .98f * r, skin).On(b, c).Blend(.15f * z).Pair();
        // Toe joints, each a bead with a waist.
        var toe = V(foot.X + o.X * 1.1f * z, MathF.Min(foot.Y * .42f, .95f * z), foot.Z + o.Z * 1.1f * z); foreach (float k in new[] { .35f, .72f, 1 }) s.Ball(Vector3.Lerp(foot, toe, k), V(.68f, .62f, .68f) * r, skin).On(c).Colour(0x6E4836).Blend(.12f * z).Pair();
        float len = Vector3.Distance(knee, foot); s.Tint((ref Spot p) => { var q = p.P with { X = MathF.Abs(p.P.X) }; float rough = Noise(q * (1.1f / z)); p.C *= .76f + .46f * rough; p.C = Vector3.Lerp(p.C, Rgb(0x8A5B45), .38f * Smooth(.58f, .74f, Noise(q * (1.9f / z) + V(6, 1, 3))) * Smooth(-.2f, .6f, p.N.Y + .3f)); p.Gloss += .25f * (rough - .5f); float joint = MathF.Min(Vector3.Distance(q, knee), Vector3.Distance(q, foot)) / z; p.C = Vector3.Lerp(p.C, Rgb(0x2A1519), .55f * (1 - Smooth(1.2f, 2.6f, joint))); });
        // Long low ridges down the shin and the scars of a life in the undergrowth; no rings.
        var across = Vector3.Normalize(Vector3.Cross(d, o)); s.Relief(.3f * z, p => { var q = p with { X = MathF.Abs(p.X) }; float u = Vector3.Dot(q - knee, d) / len; if (u is < .05f or > .97f || (q - knee).Length() > len * 1.1f) return .07f * z * Noise(q * (1.3f / z)); var c0 = q - knee - d * (u * len); float ang = MathF.Atan2(Vector3.Dot(c0, across), Vector3.Dot(c0, o)); return .17f * z * Smooth(.3f, .9f, .5f - .5f * MathF.Cos(ang * 4)) * Smooth(.05f, .25f, u) * Smooth(.97f, .75f, u) + .07f * z * Noise(q * (1.3f / z)); });
        // The cap: a pointed plate lying over the joint.
        s.Use("knee" + n, melt: .3f * z).Loft([Vector3.Lerp(hip, knee, .58f) + up * 1.25f * z, knee + up * 1.05f * z - o * .3f * z, knee + o * 1.55f * r + d * 1.1f * z, knee + o * 1.3f * r + d * 4.4f * z], [.9f * r, 2 * r, 1.65f * r, .15f * r], [.7f * r, 1.3f * r, .95f * r, .15f * r], cap, V(0, 1, .01f)).On(a).Pair();
        s.Tint((ref Spot p) => { var q = p.P with { X = MathF.Abs(p.P.X) }; p.C *= .78f + .4f * Noise(q * (.8f / z)); p.C = Vector3.Lerp(p.C, Rgb(0x3A1517), .7f * Smooth(.62f, 1, p.U)); p.C = Vector3.Lerp(p.C, Rgb(0xC47A48), .30f * Smooth(.45f, 1, p.N.Y) * Smooth(.45f, .7f, Noise(q * (1.7f / z)))); p.Gloss += .5f * (Noise(q * (1.3f / z) + V(9, 2, 4)) - .6f); });
        var t = toe; foreach (float k in new[] { -1f, 1 }) s.Horn([t, t + o * 1.25f * z + side * k * .9f * z + up * .25f * z, t + o * 2.3f * z + side * k * 1.0f * z - up * (t.Y - .05f)], .6f * r, Horn).On(c).Pair();
        for (int i = 0; i < spurs; i++) { float u = .42f + .30f * i / MathF.Max(1, spurs - 1) * (spurs > 1 ? 1 : 0), w = 1 - .18f * i; var root = Vector3.Lerp(knee, foot, u) + o * .9f * r; s.Horn([root, root + (o * 1.5f + d * .3f) * z * w, root + (o * 2.5f + d * 1.9f) * z * w], .8f * r * w, skin).On(b).Tip(0x8A6244, .5f).Pair(); }
    }

    /// <summary>A chimney thrown on a wheel: wide foot, turned rings, a burnt lip, fire down inside. b is where it stands, d the way it leans.</summary>
    public static void Chimney(Sculpt s, Vector3 b, Vector3 d, float r, float h, Coat pot, string on = "root", bool pair = false)
    {
        d = Vector3.Normalize(d); var t = b + d * h; var z = V(0, 0, 1); void P(Shape x) { if (pair) x.Pair(); }
        P(s.Loft([b - d * r * .9f, b + d * h * .18f, b + d * h * .55f, t], [r * 1.9f, r * 1.3f, r * .98f, r * 1.02f], null, pot, z).Ends(.08f).Blend(0).On(on)); P(s.Loft([t - d * r * .38f, t + d * r * .08f], [r * 1.2f, r * 1.15f], null, pot, z).Ends(.45f).Blend(r * .12f).On(on)); P(s.Loft([b + d * h * .42f, b + d * (h * .42f + r * .2f)], [r * 1.14f, r * 1.14f], null, pot, z).Ends(.5f).Blend(r * .12f).On(on));
        P(s.Loft([t - d * r * 1.1f, t, t + d * r], [r * .62f, r * .84f, r * .95f], null, Fire, z).Carve(r * .12f));
        P(s.Loft([t - d * r * .5f, t + d * r * .6f], [r * 1.5f, r * 1.5f], null, Soot, z).Paint(r * .8f, .9f)); P(s.Loft([t - d * r * 2.4f, t - d * r * .30f], [r * .88f, r * .88f], null, Fire, z).Ends(.1f).Paint(r * .2f, 1, true).Glow(1));
    }

    /// <summary>Glaze that came out of the fire unevenly: dark clouds, runs, pale wear where the back is rubbed, soot behind every chimney; and a shine as uneven as the colour.</summary>
    public static void Burn(ref Spot p, float z, float top, Vector3[]? vents = null)
    {
        var q = p.P / z; float n = Noise(q * .28f) * .6f + Noise(q * .75f) * .4f, run = Noise(new(q.X * 1.1f, q.Y * .16f, q.Z * 1.1f)), fine = Noise(q * 1.9f + V(3, 7, 1));
        p.C = Vector3.Lerp(p.C, Rgb(0x3A1719), .68f * Smooth(.50f, .74f, n)); p.C *= .82f + .34f * run; p.C = Vector3.Lerp(p.C, Rgb(0xC98A58), .42f * Smooth(.52f, .74f, fine * .55f + (1 - n) * .45f) * Smooth(.35f, .95f, p.N.Y)); float soot = 0;
        if (vents is not null) foreach (var v in vents) { var e = p.P - v; e.X = MathF.Abs(p.P.X) - MathF.Abs(v.X); if (e.Z < 0) e.Z *= .45f; soot = MathF.Max(soot, 1 - Smooth(1.5f * z, 5.2f * z, e.Length() * (.8f + .5f * fine))); }
        p.C = Vector3.Lerp(p.C, Rgb(0x1C1013), soot * .80f); p.Gloss += .55f * (fine - .5f) + .35f * (run - .5f) - .5f * Smooth(.5f, .75f, n) - .5f * soot; p.C *= 1 - .25f * Smooth(top * .55f, 0, p.P.Y);
    }
    /// <summary>The iron of a horn: shallow uneven rings, closer towards the end.</summary>
    public static float Rings(float u, float often, float deep, Vector3 p) => u is < .05f or > .92f ? 0 : deep * (.5f + .5f * MathF.Sin(MathF.Pow(u, 1.3f) * often * MathF.Tau + 2.5f * Noise(p * .6f))) * Smooth(.05f, .3f, u) * Smooth(.92f, .75f, u) * (.5f + Noise(p * .9f));
    /// <summary>Horn and claw: dark at the root, growth rings, a pale worn end. u runs from root to tip.</summary>
    public static void Grown(ref Spot p, float z) { float ring = Noise(V(p.U * 16, 1, 1)) * .5f + Noise(p.P * (1.5f / z)) * .5f; p.C *= .74f + .5f * ring; p.C = Vector3.Lerp(p.C, Rgb(0x5A3A2C), .7f * (1 - Smooth(.0f, .38f, p.U))); p.Gloss += .4f * (ring - .6f); }
    /// <summary>Fire under a crust that has cooled in places.</summary>
    public static void Crust(ref Spot p, float z) { float n = Noise(p.P * (.7f / z)) * .6f + Noise(p.P * (1.7f / z)) * .4f, c = Smooth(.46f, .62f, n); p.C = Vector3.Lerp(p.C, Rgb(0x8A2414), c * .8f); p.Glow *= 1 - .45f * c; }
}
