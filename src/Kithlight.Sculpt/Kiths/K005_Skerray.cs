using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A reef ray that has learned to swim in air: amber hems, a target on each wing, two horns that feel the wind, a sail on its back.</summary>
public static class Skerray
{
    [Kith(5)] public static void Make(Sculpt s)
    {
        var back = new Coat(Stuff.WetSkin, 0x2A5878, 0x8FA6AC, Gloss: -.25f); var amber = new Coat(Stuff.Petal, 0xB87530, 0x9A5C28); var dark = new Coat(Stuff.WetSkin, 0x141820); var b = new RayParts(s, 1, 14.4f); s.Hover = 8;
        Vector3[] tail = [b.P(0, .4f, -9), b.P(0, .3f, -17), b.P(0, 1, -25), b.P(0, 2.3f, -33), b.P(0, 4.3f, -41)]; b.Joints(tail);
        s.Use("body", melt: 2.6f, fine: .27f); b.Disc(back);
        s.Loft([b.P(0, -.1f, 23), b.P(0, 1, 18.6f), b.P(0, 2.4f, 12), b.P(0, 2.9f, 4.5f), b.P(0, 1.7f, -4), b.P(0, .3f, -12)], [3.2f, 4.9f, 6.2f, 6.3f, 4.8f, 2.4f], [1.2f, 2.9f, 4.7f, 5.2f, 4, 2.2f], back).On("root", "chest", "head").Blend(3.6f);
        s.Loft([b.P(0, .4f, -7), b.P(0, .3f, -17), b.P(0, 1, -25), b.P(0, 2.3f, -33), b.P(0, 4.3f, -41), b.P(0, 7.2f, -48)], [3, 1.9f, 1.45f, 1.2f, 1, .75f], null, back).On("tail1", "tail2", "tail3", "tail4", "tail5").Blend(2);
        s.Loft([b.P(2.8f, -.2f, -7), b.P(6.2f, -.5f, -14), b.P(8.6f, -.2f, -21.5f)], [2, 3.1f, .7f], [1.2f, .75f, .36f], back).On("root").Blend(1.6f).Pair(); // claspers, spread like a rudder
        // Sail, horns beside the mouth, and the ridges that carry the eyes.
        s.Loft([b.P(0, 5.4f, 1), b.P(0, 9.6f, -3.4f), b.P(0, 13, -9.6f)], [.95f, .62f, .36f], [5.2f, 3.4f, .42f], back, V(0, .25f, 1)).On("chest").Blend(1.7f); s.Loft([b.P(3.9f, -.1f, 17.5f), b.P(6, -.1f, 22.6f), b.P(5.9f, -.5f, 27), b.P(4, -1.5f, 30.3f)], [1.5f, 1.4f, 1.1f, .42f], [2, 1.9f, 1.4f, .42f], back).On("head").Blend(1.3f).Pair();
        s.Loft([b.P(5.2f, 3.3f, 4), b.P(7, 3.9f, 8.8f), b.P(5.8f, 2.5f, 13.6f)], [1.5f, 1.9f, 1], [1.2f, 1.7f, .8f], back).On("head").Blend(1.6f).Pair(); s.Loft([b.P(6.4f, 5.5f, 6.4f), b.P(8.2f, 5.35f, 9.4f), b.P(7.5f, 4, 12.4f)], [.5f, .6f, .35f], [.4f, .45f, .3f], back).On("head").Blend(.6f).Pair();
        s.Ball(b.P(6.5f, 2.9f, 3), V(.9f, .5f, 1.1f), dark, V(0, 20, 0)).Carve(.3f).Pair(); s.Loft([b.P(3.1f, -.75f, 23.4f), b.P(0, -.55f, 24.6f), b.P(-3.1f, -.75f, 23.4f)], [.9f, 1.2f, .9f], [.42f, .6f, .42f], dark, V(0, 1, 0)).Carve(.35f);
        s.Relief(.35f, p => { var q = p with { X = MathF.Abs(p.X) }; return .22f * (Noise(p * .5f) - .5f); });
        s.Tint((ref Spot p) =>
        {
            b.Hide(ref p, Rgb(0x1B3D58), Rgb(0x35718A), Rgb(0x9C6229), Rgb(0xA3B0AE), .8f); var q = p.P; float ax = MathF.Abs(q.X), onTail = Smooth(-14, -18, q.Z) * (1 - Smooth(4, 6, ax));
            if (onTail < .5f && ax > 9) { b.Ring(ref p, 20, -2.2f, 0, 5.6f, Rgb(0x15344F), .75f, .8f); b.Ring(ref p, 20, -2.2f, 2.4f, 1.05f, Rgb(0xB98442), 1, .8f); foreach (var (x, z, r) in new[] { (13.5f, 3.4f, .8f), (26, -5.4f, .7f), (14.2f, -5.6f, .6f), (25.6f, 1, .6f), (29.4f, -8.4f, .5f), (17, 5.2f, .5f) }) b.Ring(ref p, x, z, 0, r * 1.5f, Rgb(0xB07C3E), .9f); }
            if (onTail > .5f) { float band = MathF.Abs(MathF.IEEERemainder((q.Z + 2) / 6.2f, 1)) * 6.2f; p.C = Vector3.Lerp(p.C, Rgb(0xA8C4C4), (1 - Smooth(.35f, .75f, band)) * .85f); } p.C = Vector3.Lerp(p.C, Rgb(0x9C6229), Smooth(27.4f, 29.4f, q.Z) * Smooth(2.2f, 2.8f, ax)); if (ax < 3) p.C = Vector3.Lerp(p.C, Rgb(0x9C6229), Smooth(24.6f, 27, q.Y) * Smooth(0, -3, q.Z) * Smooth(-15, -12, q.Z));
            p.C = Vector3.Lerp(p.C, Rgb(0x10202E), .7f * (1 - Smooth(1.6f, 2.8f, Vector3.Distance(q with { X = ax }, b.P(8.6f, 3.7f, 10.2f)))));
        });
        foreach (var (z, h, l) in new[] { (11.5f, 7, 1.3f), (8.6f, 7.9f, 1.7f), (5.6f, 8.1f, 1.9f), (-11.2f, 2.5f, 1.4f), (-14, 1.9f, 1.1f) }) s.Horn([b.P(0, h - .5f, z), b.P(0, h + l * .55f, z - l * .5f), b.P(0, h + l, z - l * 1.7f)], .62f, new Coat(Stuff.Horn, 0xA87038, 0x6E4426)).On(z < 0 ? "root" : "chest").Tip(0xDDB070);
        s.Eye(b.P(7.75f, 3.75f, 9.9f), 1.4f, V(.88f, .16f, .45f), 0xE0A03C, Pupil.Bar, .84f, upper: 25, lower: 26, tilt: -6, joint: "head", glow: .3f, pit: 0x0E151E);
        foreach (var (a, e, t, j) in new[] { (b.P(0, 2.9f, -29), b.P(0, 3.9f, -33.6f), b.P(0, 8.9f, -37.6f), "tail4"), (b.P(0, 4.5f, -36), b.P(0, 5.9f, -40.2f), b.P(0, 10.1f, -44), "tail5") }) b.Fin(a, e, t, amber, j); b.Fluke(b.P(0, 7, -47), V(0, .28f, -1), 13, 2.1f, amber, "tail5");
    }
}
