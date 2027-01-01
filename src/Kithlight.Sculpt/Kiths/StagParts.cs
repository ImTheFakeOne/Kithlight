using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>What the stags of the bramble (Burrling, Thornwold) share: cloven feet, legs with real joints, burrs.</summary>
static class StagParts
{
    /// <summary>A leg that grows out of the skin "trunk". top: the mass of shoulder or haunch. hip, knee, foot: elbow or stifle, wrist or hock, fetlock. z: how thick, 1 is a fawn.</summary>
    public static void Leg(Sculpt s, string n, string on, bool hind, Vector3 top, Vector3 hip, Vector3 knee, Vector3 foot, float z, Coat fur, Coat hoof, float mass = 1)
    {
        string a = n + "1L", b = n + "2L", c = n + "3L"; s.Joint(a, on, hip.X, hip.Y, hip.Z, Anim.Hip).Joint(b, a, knee.X, knee.Y, knee.Z, Anim.Knee).Joint(c, b, foot.X, foot.Y, foot.Z, Anim.Foot); var up = V(0, 0, 1); float m = mass * z;
        if (hind)
        {
            s.Loft([top, Vector3.Lerp(top, hip, .5f) + V(.25f * z, 0, -.4f * z), hip, Vector3.Lerp(hip, knee, .55f), knee], [1.9f * m, 2.05f * m, 1.5f * m, .95f * z, .85f * z], [3.3f * m, 3.5f * m, 2.5f * m, 1.35f * z, 1.35f * z], fur, up).On(a, b).Pair();
            s.Loft([Vector3.Lerp(hip, knee, .45f) + V(0, 0, -.9f * z), knee + V(0, .35f * z, -.95f * z)], [.42f * z, .5f * z], null, fur).On(a).Blend(.5f * z).Pair(); // the cord above the hock
        }
        else s.Loft([top, Vector3.Lerp(top, hip, .6f) + V(.15f * z, 0, -.1f * z), hip, Vector3.Lerp(hip, knee, .5f), knee], [1.5f * m, 1.75f * m, 1.25f * m, 1.0f * z, .98f * z], [3 * m, 2.9f * m, 1.9f * m, 1.2f * z, 1.15f * z], fur, up).On(a, b).Pair();
        s.Ball(knee + V(0, -.1f * z, hind ? -.15f * z : .2f * z), V(.98f * z, 1.25f * z, hind ? 1.15f * z : 1.05f * z), fur).On(a, b).Blend(.5f * z).Pair();
        s.Loft([knee, Vector3.Lerp(knee, foot, .35f), Vector3.Lerp(knee, foot, .8f), foot], [.84f * z, .66f * z, .66f * z, .86f * z], [1.05f * z, .9f * z, .82f * z, 1.0f * z], fur, up).On(b).Blend(.5f * z).Pair();
        var toe = V(foot.X, .95f * z, foot.Z + 1.25f * z); s.Loft([foot, Vector3.Lerp(foot, toe, .55f), toe + V(0, .25f * z, 0)], [.84f * z, .72f * z, .92f * z], [.95f * z, .78f * z, .95f * z], fur, up).On(c).Blend(.4f * z).Pair(); foreach (float k in new[] { -1f, 1 }) s.Ball(foot + V(k * .45f * z, -.45f * z, -.95f * z), V(.3f, .42f, .32f) * z, hoof).On(c).Blend(.15f * z).Pair();
        // Two hooves, cleft, blunt in front.
        const string home = "trunk"; s.Use("hoof" + n, melt: .1f * z, fine: .12f * MathF.Sqrt(z)); foreach (float k in new[] { -1f, 1 }) s.Loft([V(toe.X + k * .46f * z, 1.45f * z, toe.Z - .35f * z), V(toe.X + k * .55f * z, .75f * z, toe.Z + .25f * z), V(toe.X + k * .5f * z, .22f * z, toe.Z + 1.1f * z)], [.5f * z, .55f * z, .34f * z], [.9f * z, .85f * z, .3f * z], hoof, V(0, .8f, .6f), sq: 2.4f).Ends(.35f).Blend(.05f).On(c).Pair();
        s.Box(toe + V(0, -1.25f * z, .2f * z), V(2, .32f, 3) * z, .05f, hoof).Carve(.05f).Pair(); s.Tint((ref Spot p) => { p.C *= .75f + .5f * Noise(p.P * V(2.2f, .7f, 1.1f) / z); p.C = Vector3.Lerp(p.C, Rgb(0x8A7464), .35f * Smooth(.7f * z, .1f, p.P.Y)); }); s.Use(home);
    }
    /// <summary>Short hair with the life of a real coat: darker along the spine, warm flanks, drifting light and dark, dust low on the legs.</summary>
    public static void Pelt(ref Spot p, float z, Vector3 spine, Vector3 warm, float back)
    {
        float n = Noise(p.P * (.22f / z)) * .6f + Noise(p.P * (.6f / z)) * .4f; p.C *= .84f + .32f * n; p.C = Vector3.Lerp(p.C, warm, .30f * Smooth(.5f, .75f, Noise(p.P * (.16f / z) + V(7, 2, 5)))); float top = Smooth(.35f, .95f, p.N.Y) * Smooth(back - 7 * z, back - 1 * z, p.P.Y) * (1 - Smooth(1.2f * z, 4.2f * z, MathF.Abs(p.P.X))); p.C = Vector3.Lerp(p.C, spine, top * .8f);
        // Hair runs to the tail along the body and to the hoof down the legs, with no seam where haunch and flank meet.
        if (back < 900) { float leg = Smooth(back * .78f, back * .52f, p.P.Y); p.Flow = Vector3.Normalize(Vector3.Lerp(new(p.N.X * .15f, -.40f, -1), new(0, -1, -.12f), leg)); }
    }
    /// <summary>A burr: a seed head with hooks all over. Grows them on the present skin.</summary>
    public static void Burr(Sculpt s, Vector3 at, float r, Coat coat, string on) => s.Ball(at, V(r, r * .95f, r), coat).On(on).Blend(0);
    public static void Hooks(Sculpt s, int count, float r, Coat coat, int seed = 3) => s.Grow(count, _ => 1, (q, c) => s.Lock(q.P - q.N * r * .15f, q.P + Vector3.Normalize(q.N + V(c - .5f, .1f, .5f - c) * .7f) * r * (.62f + .35f * c), r * .17f, coat, V(0, 1, 0), .25f * r, 2).Tip(0xC9B46A, .3f), seed);
}
