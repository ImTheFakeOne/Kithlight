using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A great moth that carries four moons on its wings, each at another age, no two sides alike. Its eyes are the last of the sunset.</summary>
public static class Umbrimoth
{
    [Kith(17)] public static void Make(Sculpt s)
    {
        const float k = 1.45f; s.Hover = 3.5f; var m = new MothParts(s, k); Vector3 P(float x, float y, float z) => m.P(x, y, z); var dusk = MothParts.Dusk with { Colour = 0x40325A, Under = 0x241C38, Hair = 1.5f }; var pale = MothParts.Pale with { Hair = 1.3f }; var belt = MothParts.Short with { Hair = .6f };
        s.Joint("chest", "root", 0, 15.4f * k, 1 * k, Anim.Chest).Joint("head", "chest", 0, 18 * k, 3.7f * k, Anim.Skull).Chain("tail", "root", Anim.Link, [P(0, 12, -2.4f), P(0, 8.8f, -5.8f), P(0, 5.8f, -8.8f)], .6f);
        s.Use("body", melt: 1.4f, fine: .24f); s.Loft([P(0, 12.2f, -2), P(0, 14, -.3f), P(0, 16, 1.7f), P(0, 17.9f, 3.5f)], [2.1f * k, 3.1f * k, 3.2f * k, 2 * k], [2 * k, 2.9f * k, 3 * k, 1.9f * k], dusk).On("chest"); s.Loft([P(0, 12.9f, -1.5f), P(0, 10.4f, -4.2f), P(0, 7.6f, -7), P(0, 4.9f, -9.7f), P(0, 2.9f, -11.8f)], [2 * k, 2.3f * k, 2 * k, 1.3f * k, .22f * k], null, belt).On("chest", "tail1", "tail2", "tail3").Blend(.7f);
        s.Ball(P(0, 19, 4.7f), V(2.05f, 1.85f, 1.9f) * k, dusk).On("head").Blend(1); s.Loft([P(0, 19, 5.2f), P(0, 18.5f, 6.3f), P(0, 17.9f, 7)], [1.35f * k, 1 * k, .5f * k], [1.4f * k, 1.05f * k, .5f * k], pale).On("head").Blend(.7f); s.Loft([P(.55f, 17.9f, 6.2f), P(.75f, 17.1f, 6.9f), P(.6f, 16.9f, 7.5f)], [.42f * k, .38f * k, .15f * k], null, pale).On("head").Blend(.4f).Pair(); s.Loft([P(.5f, 19.75f, 6.7f), P(1.5f, 20.15f, 6.5f), P(2.5f, 20.5f, 5.3f)], [.3f * k, .42f * k, .25f * k], null, pale).On("head").Blend(.5f).Pair();
        s.Relief(.6f, p => { var q = p / k; float u = (13 - q.Y) / 1.3f; return q.Y > 12.4f || q.Z > -1 ? 0 : .42f * (1 - Smooth(.0f, .4f, MathF.Abs(MathF.IEEERemainder(u, 1)) * 2)); });
        s.Tint((ref Spot p) =>
        {
            var q = p.P / k; float n = Noise(q * .7f) * .5f + Noise(q * 1.9f) * .5f; p.C *= .74f + .50f * n; bool belly = q.Y < 12.2f && q.Z < -1.5f; if (belly) { float ring = MathF.Abs(MathF.IEEERemainder((13 - q.Y) / 1.3f, 1)) * 2; p.C = Vector3.Lerp(p.C, Rgb(0x85769A), .6f * Smooth(.62f, .88f, ring)); p.C = Vector3.Lerp(p.C, Rgb(0x15101F), .6f * (1 - Smooth(0, .4f, ring))); }
            float face = Smooth(4.9f, 6, q.Z) * Smooth(16.4f, 17.2f, q.Y) * (1 - .8f * Smooth(1.1f, 1.9f, MathF.Abs(q.X)) * Smooth(19.9f, 18.6f, q.Y)); p.C = Vector3.Lerp(p.C, Rgb(0xB0A5B2) * (.8f + .4f * n), face * .85f); float ruff = Smooth(15.4f, 17, q.Y + q.Z * .25f) * Smooth(19, 17.4f, q.Y) * Smooth(-.4f, .2f, p.N.Z + .2f); p.C = Vector3.Lerp(p.C, Rgb(0x8E8198) * (.8f + .4f * n), ruff * .8f); float back = Smooth(14.6f, 15.6f, q.Y) * Smooth(17.4f, 16.6f, q.Y) * Smooth(.1f, -.3f, p.N.Z); p.C = Vector3.Lerp(p.C, Rgb(0xA79CB0), back * .6f); p.Flow = belly ? -MothParts.Up : Vector3.Normalize(-MothParts.Up + V(0, -.25f, 0)); if (face > .5f) { p.Flow = V(p.N.X, .1f, -.6f); p.Hair *= .45f; }
            p.C = Vector3.Lerp(p.C, Rgb(0x120C18), .9f * (1 - Smooth(.9f, 1.5f, Vector3.Distance(q with { X = MathF.Abs(q.X) }, V(1.75f, 19.1f, 6)))));
        });
        s.Eye(P(1.38f, 19.1f, 5.75f), .74f * k, V(.64f, .02f, .77f), 0xF0702C, Pupil.Slit, .9f, upper: 19, lower: 24, tilt: -14, joint: "head", glow: .9f, pit: 0x100A14);
        foreach (var (a, b, w) in new[] { (P(.5f, 20.2f, 6.2f), P(2.6f, 21.5f, 5.2f), .5f), (P(1.1f, 20.4f, 6), P(3.3f, 21, 4.3f), .5f), (P(1.6f, 20.2f, 5.7f), P(3.5f, 20.1f, 3.6f), .45f) }) s.Lock(a, b, w * k, MothParts.Pale, V(.2f, .6f, .8f), .35f * k).On("head").Pair().Tip(0xD0C8D0, .2f);
        m.Collar(105, q => q.P.Y > 12.8f * k && q.P.Y < (18 - .5f * MathF.Max(0, q.P.Z / k - 3.6f)) * k ? 1 : 0, 2.5f, 0xA89CAE, 3); m.Legs(1.25f); m.Feeler([P(.65f, 20.5f, 5.4f), P(2.5f, 23.6f, 6.4f), P(5.6f, 25.4f, 6), P(8.8f, 25, 4)], 2.1f * k, 27);

        static float End(float u) => MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow(u, 9))); static float Bow(float u, float a) => MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(Math.Clamp(u, 0, 1), a))), .72f); static float Tailed(float u, float a, float wide) { float t = Smooth(.50f, .72f, u); return ((.05f + wide * Bow(u / .74f, a)) * (1 - t) + (.055f + .02f * MathF.Sin(u * 9)) * t) * End(u); }
        var wing = new Coat(Stuff.Petal, 0x41325F, 0x332748); var wine = new Coat(Stuff.Petal, 0x7A2F3E, 0x5A2230);
        var hind = new MothParts.Plan(P(2, 12.4f, -1.8f), -58, 17 * k, u => Tailed(u, .74f, .22f), u => Tailed(u, .82f, .17f), .05f); m.Wing("hind", hind, 30, 18, wine, .36f, .56f, .135f, (at, u, v, side, c) =>
        {
            float hem = MathF.Min(MathF.Min(v, 1 - v) * .55f, 1 - u) + .012f * MathF.Sin(u * 60); c = Vector3.Lerp(c, Rgb(0x34121F), .8f * (1 - Smooth(.02f, .09f, hem))); c = Vector3.Lerp(c, Rgb(0x2C1020), .6f * (1 - Smooth(.04f, .2f, u))); c = Vector3.Lerp(c, Rgb(0xA0565C), .35f * Smooth(.55f, .75f, u) * Smooth(.3f, .5f, MathF.Min(v, 1 - v))); return Moon(c, at, side > 0 ? 9 : .30f, side);
        });
        var fore = new MothParts.Plan(P(2.1f, 16.1f, 1), 30, 17.5f * k, u => (.03f + .14f * Bow(u, .95f)) * End(u), u => (.05f + .30f * Bow(u, .74f)) * End(u), .08f); m.Wing("wing", fore, 32, 20, wing, .63f, .64f, .125f, (at, u, v, side, c) =>
        {
            float hem = 1 - u + .014f * MathF.Sin(v * 48); c = Vector3.Lerp(c, Rgb(0x72628C), .5f * (1 - Smooth(.0f, .08f, hem))); c = Vector3.Lerp(c, Rgb(0x181226), .8f * (1 - Smooth(.012f, .04f, MathF.Abs(hem - .12f)))); foreach (float b in new[] { .24f, .33f }) c = Vector3.Lerp(c, Rgb(0x1E1630), .65f * (1 - Smooth(.012f, .035f, MathF.Abs(u - b - .025f * MathF.Sin(v * 19))))); c = Vector3.Lerp(c, Rgb(0x93869F), .6f * Smooth(.90f, 1, v)); return Moon(c, at, side > 0 ? .95f : .52f, -side);
        });
    }
    /// <summary>A moon in a black ring. age: how far the shadow has moved off it; large is full.</summary>
    static Vector3 Moon(Vector3 c, Vector2 q, float age, float way)
    {
        float a = q.Length(); c = Vector3.Lerp(c, Rgb(0x0E0A16), 1 - Smooth(.95f, 1.06f, a)); float lit = (1 - Smooth(.76f, .84f, a)) * Smooth(.76f, .84f, (q - new Vector2(age * way, .12f * age)).Length()); float sea = Noise(new Vector3(q * 2.6f + new Vector2(5, 9), 2)); return Vector3.Lerp(c, Vector3.Lerp(Rgb(0xA99C7C), Rgb(0xDED3B2), Smooth(.3f, .65f, sea)), lit);
    }
}
