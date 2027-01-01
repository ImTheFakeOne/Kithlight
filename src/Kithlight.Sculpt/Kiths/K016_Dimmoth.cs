using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A dusk moth as soft as soot, with lamps painted on its wings: amber before, and amber on wine red behind.</summary>
public static class Dimmoth
{
    [Kith(16)] public static void Make(Sculpt s)
    {
        s.Hover = 3; var m = new MothParts(s, 1); Vector3 P(float x, float y, float z) => V(x, y, z); var dusk = MothParts.Dusk; var pale = MothParts.Pale;
        s.Joint("chest", "root", 0, 15.2f, 1, Anim.Chest).Joint("head", "chest", 0, 17.6f, 3.6f, Anim.Skull).Chain("tail", "root", Anim.Link, [P(0, 12.2f, -2.2f), P(0, 9.4f, -5.2f), P(0, 6.8f, -7.8f)], .6f);
        s.Use("body", melt: 1, fine: .17f); s.Loft([P(0, 12.4f, -1.9f), P(0, 14, -.3f), P(0, 15.8f, 1.6f), P(0, 17.6f, 3.4f)], [2.3f, 3.4f, 3.5f, 2.2f], [2.2f, 3.1f, 3.2f, 2.1f], dusk).On("chest"); s.Loft([P(0, 13, -1.4f), P(0, 11, -3.5f), P(0, 8.6f, -6), P(0, 6.2f, -8.4f), P(0, 4.4f, -10.2f)], [2.3f, 2.6f, 2.35f, 1.55f, .35f], null, MothParts.Short).On("chest", "tail1", "tail2", "tail3").Blend(.5f);
        s.Ball(P(0, 18.7f, 4.7f), V(2.35f, 2.1f, 2.1f), dusk).On("head").Blend(.7f); s.Ball(P(0, 18.4f, 5.7f), V(1.5f, 1.5f, 1.5f), pale).On("head").Blend(.6f); s.Loft([P(.55f, 17.6f, 6.6f), P(.75f, 17.3f, 7.5f), P(.6f, 17.9f, 8.1f)], [.55f, .6f, .25f], null, pale).On("head").Blend(.3f).Pair();
        s.Relief(.4f, p => { float u = (13 - p.Y) / 1.45f; return p.Y > 12.6f || p.Z > -1 ? 0 : .30f * (1 - Smooth(.0f, .4f, MathF.Abs(MathF.IEEERemainder(u, 1)) * 2)); });
        s.Tint((ref Spot p) => { var q = p.P; float n = Noise(q * .7f) * .5f + Noise(q * 1.9f) * .5f; p.C *= .76f + .48f * n; bool belly = q.Y < 12.4f && q.Z < -1.5f; if (belly) { float ring = MathF.Abs(MathF.IEEERemainder((13 - q.Y) / 1.45f, 1)) * 2; p.C = Vector3.Lerp(p.C, Rgb(0x8A7A96), .55f * Smooth(.55f, .85f, ring)); p.C = Vector3.Lerp(p.C, Rgb(0x1B1526), .5f * (1 - Smooth(0, .35f, ring))); } float mask = Smooth(4.6f, 6, q.Z) * Smooth(16.6f, 17.4f, q.Y) * (1 - Smooth(18.9f, 19.5f, q.Y) * Smooth(.7f, 1.2f, MathF.Abs(q.X))); p.C = Vector3.Lerp(p.C, Rgb(0xA89CAA) * (.8f + .4f * n), mask * .8f); float ruff = Smooth(15.2f, 16.8f, q.Y + q.Z * .25f) * Smooth(19, 17.2f, q.Y); p.C = Vector3.Lerp(p.C, Rgb(0x85778E) * (.8f + .4f * n), ruff * .75f); p.Flow = belly ? -MothParts.Up : Vector3.Normalize(-MothParts.Up + V(0, -.25f, 0)); if (mask > .5f) { p.Flow = V(p.N.X, .3f, -.6f); p.Hair *= .5f; } });
        s.Eye(P(1.56f, 18.9f, 5.7f), 1.02f, V(.74f, .10f, .66f), 0x3A2458, Pupil.None, 1, upper: 30, lower: 30, tilt: -8, joint: "head", glow: .1f, pit: 0x120C18, lid: new Coat(Stuff.Skin, 0x3A2F46));
        m.Collar(85, q => q.P.Y > 12.8f && q.P.Y < 17.9f - .55f * MathF.Max(0, q.P.Z - 3.6f) ? 1 : 0, 2.1f, 0x9C90A2, 3); m.Legs(1); m.Feeler([P(.75f, 20.3f, 5.3f), P(2.3f, 23.2f, 6.4f), P(5, 25.2f, 6.2f), P(8, 25.3f, 4.6f)], 2, 24);

        static float End(float u) => MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow(u, 9))); static float Bow(float u, float a) => MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(Math.Clamp(u, 0, 1), a))), .72f);
        var wing = new Coat(Stuff.Petal, 0x4A3B66, 0x3A2E52); var wine = new Coat(Stuff.Petal, 0x7C3340, 0x5E2634);
        var hind = new MothParts.Plan(P(2.2f, 12.6f, -1.6f), -30, 10.5f, u => (.05f + .30f * Bow(u, .72f)) * End(u), u => (.05f + .30f * Bow(u, .8f)) * End(u), .05f); m.Wing("hind", hind, 24, 18, wine, .56f, .52f, .17f, (at, u, v, side, c) =>
        {
            float hem = 1 - u + .025f * MathF.Sin(v * 40); c = Vector3.Lerp(c, Rgb(0x3A1626), .75f * (1 - Smooth(.03f, .16f, hem))); c = Vector3.Lerp(c, Rgb(0x35152A), .6f * (1 - Smooth(.1f, .4f, u))); return Glass(c, at);
        });
        var fore = new MothParts.Plan(P(2.3f, 15.8f, 1), 27, 16.5f, u => (.03f + .13f * Bow(u, .85f)) * End(u), u => (.06f + .27f * Bow(u, .78f)) * End(u), .07f); m.Wing("wing", fore, 28, 18, wing, .61f, .60f, .115f, (at, u, v, side, c) =>
        {
            float hem = 1 - u + .016f * MathF.Sin(v * 44); c = Vector3.Lerp(c, Rgb(0x7B6C92), .55f * (1 - Smooth(.0f, .10f, hem))); c = Vector3.Lerp(c, Rgb(0x1E1730), .75f * (1 - Smooth(.015f, .05f, MathF.Abs(hem - .15f)))); c = Vector3.Lerp(c, Rgb(0x251C38), .6f * (1 - Smooth(.02f, .06f, MathF.Abs(u - .30f - .03f * MathF.Sin(v * 17))))); c = Vector3.Lerp(c, Rgb(0x8C7EA0), .6f * Smooth(.88f, 1, v)); return Glass(c, at);
        });
    }
    /// <summary>A lamp of amber with a dark rim and a bright middle.</summary>
    public static Vector3 Glass(Vector3 c, Vector2 q) { float a = q.Length(); c = Vector3.Lerp(c, Rgb(0x150F1E), 1 - Smooth(.95f, 1.08f, a)); c = Vector3.Lerp(c, Vector3.Lerp(Rgb(0xC98C34), Rgb(0x9A5A1E), Smooth(-.5f, .7f, q.X)), 1 - Smooth(.74f, .84f, a)); c = Vector3.Lerp(c, Rgb(0x241620), 1 - Smooth(.46f, .55f, a)); return Vector3.Lerp(c, Rgb(0xE2C67E), 1 - Smooth(.22f, .31f, a)); }
}
