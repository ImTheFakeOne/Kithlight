using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A young skate, pointed in front and round behind, with eyes that stand up out of its back and thorns no bigger than a rose's.</summary>
public static class Skatelet
{
    [Kith(4)] public static void Make(Sculpt s)
    {
        var back = new Coat(Stuff.WetSkin, 0x35708A, 0x9DB0AE, Gloss: -.25f); var amber = new Coat(Stuff.Petal, 0xB87530, 0x9A5C28); var dark = new Coat(Stuff.WetSkin, 0x141820); var thorn = new Coat(Stuff.Horn, 0xA87038, 0x6E4426);
        var b = new RayParts(s, .75f, 10.6f) { Lead = [27.5f, 17, 12.6f, 6, -2.4f], Trail = [-10, -11.4f, -12.5f, -11, -6], Lift = [0, .1f, .2f, .5f, 1.4f], Thick = [3.3f, 2.7f, 2.0f, 1.4f, .65f], Span = 34 }; s.Hover = 6; s.Near = 11000;
        Vector3[] tail = [b.P(0, .3f, -9), b.P(0, .2f, -17), b.P(0, .9f, -25), b.P(0, 2.3f, -33), b.P(0, 4.3f, -40)]; b.Joints(tail);
        s.Use("body", melt: 2, fine: .2f); b.Disc(back);
        s.Loft([b.P(0, -.7f, 28.2f), b.P(0, .3f, 23), b.P(0, 2.2f, 14), b.P(0, 2.9f, 6), b.P(0, 1.7f, -3), b.P(0, .3f, -11)], [.5f * .75f, 4.6f * .75f, 8.2f * .75f, 7 * .75f, 4.8f * .75f, 1.7f], [.45f * .75f, 1.4f * .75f, 3.6f * .75f, 5.2f * .75f, 3.9f * .75f, 1.6f], back).On("root", "chest", "head").Blend(3);
        s.Loft([b.P(0, .4f, -7), b.P(0, .2f, -17), b.P(0, .9f, -25), b.P(0, 2.3f, -33), b.P(0, 4.3f, -40), b.P(0, 6.9f, -46)], [2, 1.35f, 1.05f, .9f, .75f, .55f], null, back).On("tail1", "tail2", "tail3", "tail4", "tail5").Blend(1.5f);
        s.Loft([b.P(2.6f, -.2f, -8), b.P(6, -.5f, -15), b.P(7.6f, -.3f, -21)], [1.5f, 2.3f, .7f], [.9f, .6f, .32f], back).On("root").Blend(1.2f).Pair();
        s.Loft([b.P(4, 3.1f, 4.4f), b.P(5.4f, 4.9f, 9), b.P(4.6f, 3, 13.4f)], [1.05f, 1.5f, .8f], [.9f, 1.35f, .7f], back).On("head").Blend(1.2f).Pair(); s.Loft([b.P(5, 6.9f, 7), b.P(6.5f, 6.8f, 9.6f), b.P(6.3f, 5.6f, 12)], [.4f, .45f, .25f], [.3f, .34f, .2f], back).On("head").Blend(.5f).Pair();
        s.Ball(b.P(5.6f, 3.4f, 4), V(.75f, .42f, .85f), dark, V(0, 20, 0)).Carve(.25f).Pair(); s.Loft([b.P(2.4f, -3.1f, 15), b.P(0, -3, 16.4f), b.P(-2.4f, -3.1f, 15)], [.3f, .4f, .3f], null, dark).Carve(.25f);
        s.Relief(.3f, p => .16f * (Noise(p * .7f) - .5f));
        s.Tint((ref Spot p) =>
        {
            b.Hide(ref p, Rgb(0x2A5C74), Rgb(0x4B8A98), Rgb(0xA4692C), Rgb(0xB0BCB6), .9f); var q = (p.P - b.P(0, 0, 0)) / b.K; float ax = MathF.Abs(q.X), onTail = Smooth(-14, -18, q.Z) * (1 - Smooth(4, 6, ax));
            if (onTail < .5f && ax > 8) { b.Ring(ref p, 18.5f, -1, 0, 6, Rgb(0x23506A), .6f, .8f); b.Ring(ref p, 18.5f, -1, 0, 2.9f, Rgb(0xB98A4A), .95f, .75f); foreach (var (x, z, r) in new[] { (12.5f, 4.6f, .7f), (25, -3.4f, .7f), (12.8f, -6.6f, .6f), (24.6f, 3, .5f), (17, 7.2f, .5f) }) b.Ring(ref p, x, z, 0, r * 1.7f, Rgb(0xB98A4A), .85f); }
            p.C = Vector3.Lerp(p.C, Rgb(0x7FA9AC), .5f * Smooth(15, 26, q.Z) * Smooth(0, .6f, p.N.Y) * (1 - Smooth(1, 4, ax))); // the snout is nearly clear
            p.C = Vector3.Lerp(p.C, Rgb(0x142833), .7f * (1 - Smooth(1.2f, 2.1f, Vector3.Distance(p.P with { X = MathF.Abs(p.P.X) }, b.P(6.9f, 5, 10.2f)))));
        });
        s.Eye(b.P(5.95f, 5.0f, 9.9f), 1.3f, V(.84f, .2f, .5f), 0xD99838, Pupil.Round, .86f, upper: 30, lower: 28, tilt: -2, joint: "head", glow: .2f, pit: 0x0E151E);
        foreach (var (z, h, l, j) in new[] { (10.5f, 6.6f, 1.2f, "chest"), (7, 7.9f, 1.5f, "chest"), (3.4f, 7.9f, 1.7f, "chest"), (-.4f, 6.8f, 1.5f, "chest"), (-4.2f, 5.1f, 1.3f, "root"), (-8, 3.5f, 1.1f, "root") }) s.Horn([b.P(0, h - .5f, z), b.P(0, h + l * .55f, z - l * .5f), b.P(0, h + l, z - l * 1.7f)], .42f, thorn).On(j).Tip(0xDDB070);
        foreach (var (a, e, t, j) in new[] { (b.P(0, 2.7f, -29), b.P(0, 3.6f, -33), b.P(0, 7.4f, -36.6f), "tail4"), (b.P(0, 4.2f, -35.6f), b.P(0, 5.4f, -39), b.P(0, 8.9f, -42.6f), "tail5") }) b.Fin(a, e, t, amber, j); b.Fluke(b.P(0, 6.7f, -45), V(0, .26f, -1), 8, 1.5f, amber, "tail5");
    }
}
