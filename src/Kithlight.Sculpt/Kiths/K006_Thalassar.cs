using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>The great ray of the upper currents: a crown of amber horns, a mouth full of needles between two lobes, rings on its wings and ribbons that read the weather.</summary>
public static class Thalassar
{
    [Kith(6)] public static void Make(Sculpt s)
    {
        const float k = 1.5f; var back = new Coat(Stuff.WetSkin, 0x234562, 0x7F929C, Gloss: -.3f); var amber = new Coat(Stuff.Petal, 0xB5722C, 0x8E5424); var horn = new Coat(Stuff.Horn, 0xB0762F, 0x6B4023, Gloss: -.1f); var maw = new Coat(Stuff.WetSkin, 0x24131C); var tooth = new Coat(Stuff.Horn, 0xCFC7B0, 0x8E8068);
        var b = new RayParts(s, k, 24) { Lead = [23.5f, 16.6f, 11, 1.2f, -10.5f], Trail = [-11, -10.6f, -10.8f, -12.6f, -12], Lift = [0, .1f, .3f, 0, 2], Thick = [4, 3.2f, 2.1f, 1.15f, .45f], Span = 36 }; s.Hover = 13;
        Vector3[] tail = [b.P(0, 1, -9), b.P(0, .4f, -17), b.P(0, .9f, -25), b.P(0, 2.4f, -33), b.P(0, 4.8f, -41)]; b.Joints(tail, .35f); s.Chain("ribbonL", "wingCL", Anim.Hang, [b.P(35.4f, 2, -11.5f), b.P(36.2f, 1.6f, -18), b.P(36.3f, .6f, -24.5f), b.P(36.1f, .2f, -30)], .8f).Joint("jaw", "head", 0, 24 + 1.5f * k, 16 * k, Anim.Jaw, .3f);

        s.Use("body", melt: 3.8f, fine: .42f); b.Disc(back);
        s.Loft([b.P(0, 2.6f, 23.5f), b.P(0, 4.2f, 19), b.P(0, 6.2f, 12.5f), b.P(0, 6.6f, 5), b.P(0, 3.9f, -3.5f), b.P(0, 1, -12)], [3.9f * k, 5.3f * k, 6.6f * k, 6.9f * k, 5.3f * k, 2.9f * k], [1.9f * k, 3.5f * k, 5.6f * k, 6.3f * k, 5 * k, 2.8f * k], back).On("root", "chest", "head").Blend(6);
        s.Loft([b.P(0, 1, -7), b.P(0, .4f, -17), b.P(0, .9f, -25), b.P(0, 2.4f, -33), b.P(0, 4.8f, -41), b.P(0, 8, -48)], [5.2f, 3.3f, 2.5f, 2.1f, 1.8f, 1.3f], null, back).On("tail1", "tail2", "tail3", "tail4", "tail5").Blend(3);
        s.Loft([b.P(3.6f, -2, -8), b.P(8, -3.6f, -17), b.P(10, -5, -28)], [3.4f, 5.4f, .8f], [1.9f, 1.25f, .5f], back).On("root").Blend(2.6f).Pair(); s.Loft([b.P(0, 10.6f, 1), b.P(0, 14.3f, -5.4f), b.P(0, 16.6f, -12.5f)], [1.7f, 1.05f, .5f], [7, 4.6f, .7f], back, V(0, .25f, 1)).On("chest").Blend(3);
        // Lobes, eye ridges, spiracles.
        s.Loft([b.P(4.1f, 2, 17), b.P(6.5f, 2.3f, 23), b.P(6.6f, 2, 29), b.P(4.3f, .9f, 33)], [2.5f, 2.3f, 1.75f, .6f], [3.4f, 3.1f, 2.2f, .6f], back).On("head").Blend(2.4f).Pair(); s.Loft([b.P(5.8f, 6.8f, 3.5f), b.P(7.9f, 7.3f, 8.4f), b.P(6.7f, 5.6f, 13.6f)], [2.5f, 2.9f, 1.4f], [2.1f, 2.6f, 1.2f], back).On("head").Blend(2.6f).Pair(); s.Loft([b.P(6.4f, 9.6f, 5), b.P(9.7f, 9.1f, 8.8f), b.P(8.9f, 7.3f, 12.6f)], [1, 1.25f, .6f], [.8f, .9f, .5f], back).On("head").Blend(1).Pair();
        s.Ball(b.P(7.6f, 5.3f, 1.8f), V(1.5f, .9f, 1.8f), maw, V(0, 20, 0)).Carve(.4f).Pair(); s.Loft([b.P(0, 1.2f, 15), b.P(0, 1.1f, 20), b.P(0, .9f, 27)], [3.6f * k, 3.9f * k, 4 * k], [1.5f * k, 1.9f * k, 2.1f * k], maw).Carve(.7f);
        s.Relief(.8f, p => { float ax = MathF.Abs(p.X); return .4f * (Noise(p * .35f) - .5f) + .32f * (1 - Smooth(.1f, .5f, MathF.Abs(MathF.IEEERemainder(p.Z * .16f + ax * .05f, 1)) * 2)) * Smooth(3, 6, ax) * (1 - Smooth(13, 18, ax)) * Smooth(-.1f, .0f, 21 - p.Y) * Smooth(20, 14, p.Z); });
        s.Tint((ref Spot p) =>
        {
            b.Hide(ref p, Rgb(0x17304A), Rgb(0x2C5F7C), Rgb(0x96602A), Rgb(0x8E9CA0), .75f); var q = (p.P - b.P(0, 0, 0)) / k; float ax = MathF.Abs(q.X), onTail = Smooth(-14, -18, q.Z) * (1 - Smooth(4, 7, ax));
            if (onTail < .5f && ax > 9) { b.Ring(ref p, 20.6f, -1.8f, 0, 7.6f, Rgb(0x12293F), .7f, .82f); b.Ring(ref p, 20.6f, -1.8f, 0, 2.3f, Rgb(0xB4742F), 1, .82f); foreach (var (rr, w) in new[] { (3.9f, .55f), (6, .5f), (8, .42f) }) b.Ring(ref p, 20.6f, -1.8f, rr, w * 1.3f, Rgb(0x8FB9BE), .8f, .82f); }
            if (onTail > .5f) { float band = MathF.Abs(MathF.IEEERemainder((q.Z + 2) / 5.4f, 1)) * 5.4f; p.C = Vector3.Lerp(p.C, Rgb(0x8FB9BE), (1 - Smooth(.3f, .65f, band)) * .75f); }
            p.C = Vector3.Lerp(p.C, Rgb(0xA86C2C), Smooth(30.4f, 32.4f, q.Z) * Smooth(2.4f, 3.4f, ax)); if (ax < 3) p.C = Vector3.Lerp(p.C, Rgb(0xA86C2C), Smooth(14, 16.5f, q.Y) * Smooth(-5, -8, q.Z)); p.C = Vector3.Lerp(p.C, Rgb(0x0B1722), .8f * (1 - Smooth(1.7f, 3, Vector3.Distance(q with { X = ax }, V(9.5f, 6.9f, 10.2f)))));
            float scar = MathF.Abs(q.Z - 3 - (q.X - 12) * .8f); if (q.X is > 9 and < 17 && p.N.Y > .3f) p.C = Vector3.Lerp(p.C, Rgb(0x7FA0A6), .6f * (1 - Smooth(.1f, .32f, scar)) * Smooth(9, 11, q.X) * Smooth(17, 15, q.X)); // an old net, long ago
        });
        s.Eye(b.P(8.75f, 6.9f, 9.9f), 1.95f, V(.86f, .12f, .48f), 0xFFC858, Pupil.Slit, .84f, upper: 17, lower: 21, tilt: -14, joint: "head", glow: .65f, pit: 0x0A1018);
        // The lower jaw and its needles.
        s.Use("jaw", melt: 1.5f, fine: .36f); s.Loft([b.P(0, .2f, 14), b.P(0, -1, 19), b.P(0, -.5f, 23.2f)], [3.9f * k, 4 * k, 2.6f * k], [1.5f * k, 1.15f * k, .6f * k], back).On("jaw"); s.Loft([b.P(0, .9f, 14), b.P(0, .3f, 19), b.P(0, .6f, 23.4f)], [3 * k, 3.1f * k, 1.8f * k], [.9f * k, .85f * k, .5f * k], maw).Carve(.4f); s.Tint((ref Spot p) => { float n = Noise(p.P * .3f); p.C *= .8f + .4f * n; });
        for (int i = -4; i <= 4; i++) { float a = i * .27f, x = MathF.Sin(a) * 3.9f, z = 18.6f + MathF.Cos(a) * 4.1f - 1; float l = 1.7f + .5f * MathF.Cos(i * 2.1f); s.Horn([b.P(x * .98f, 2.9f, z + .5f), b.P(x, 1.9f, z + .9f), b.P(x * .97f, 2.9f - l, z + .6f)], .42f, tooth).On("head"); if (i % 2 == 0) s.Horn([b.P(x * .86f, -.4f, z - .2f), b.P(x * .88f, .5f, z + .15f), b.P(x * .86f, 1.2f, z - .1f)], .4f, tooth).On("jaw"); }

        // The crown.
        s.Use("crown", melt: .8f, fine: .34f); s.Loft([b.P(0, 10.6f, 6.5f), b.P(0, 16.6f, 4.6f), b.P(0, 21.5f, .4f), b.P(0, 23, -5)], [2.9f, 2.1f, 1.35f, .14f], null, horn).On("head"); s.Loft([b.P(3.1f, 9.6f, 5.8f), b.P(4.1f, 14.8f, 3.9f), b.P(4.9f, 18.6f, .2f), b.P(4.9f, 19.8f, -4.4f)], [2.6f, 1.9f, 1.2f, .14f], null, horn).On("head").Pair(); s.Loft([b.P(5.9f, 7.6f, 4.6f), b.P(7.6f, 11.4f, 3), b.P(8.9f, 14, .2f), b.P(8.9f, 14.8f, -3)], [2.1f, 1.5f, .95f, .14f], null, horn).On("head").Pair();
        s.Relief(.5f, p => (.30f * Smooth(.45f, .75f, Noise(V(p.X * .9f, p.Y * .13f + p.Z * .1f, p.Z * .5f))) + .12f * (Noise(p * .7f) - .5f)) * Smooth(-1, 6, p.Z)); s.Tint((ref Spot p) => { p.C *= .72f + .5f * Noise(p.P * V(.9f, .25f, .7f)); p.C = Vector3.Lerp(p.C, Rgb(0x4E3224), .7f * (1 - Smooth(.0f, .35f, p.U))); p.C = Vector3.Lerp(p.C, Rgb(0xE0B878), .7f * Smooth(.55f, 1, p.U)); });
        // Fins down the tail, and the ribbons.
        foreach (var (z0, h0, z1, h1, top, j) in new[] { (-19f, 2.4f, -24.4f, 2.4f, 5.4f, "tail2"), (-25, 2.4f, -30.4f, 3.2f, 5.3f, "tail3"), (-31, 3.2f, -36, 4.4f, 4.8f, "tail4"), (-36.6f, 4.5f, -41.4f, 6.1f, 4.3f, "tail5"), (-42, 6.2f, -46, 8, 3.6f, "tail5") }) b.Fin(b.P(0, h0 - .4f, z0), b.P(0, h1 - .4f, z1), b.P(0, h1 + top, z1 - 3.4f), amber, j, .14f); b.Fluke(b.P(0, 7.8f, -47.4f), V(0, .3f, -1), 21, 3.2f, amber, "tail5");
        s.Sheet((u, v) => { float x = v * 2 - 1, w = (1.5f + 1.7f * MathF.Sin(MathF.PI * MathF.Pow(u, .8f))) * (1 - MathF.Pow(u, 9)) + .05f; var c = b.P(35.3f + 1.2f * MathF.Sin(u * 2.6f), 2.1f - 2.6f * u + .9f * MathF.Sin(u * 7), -11 - 24.5f * u); return c + V(x * w * .9f, x * w * .35f * MathF.Cos(u * 6), 0); }, 14, 3, amber).On("ribbon1L", "ribbon2L", "ribbon3L", "ribbon4L").Pair().Tint((ref Spot p) => { p.C *= .72f + .34f * Smooth(0, .3f, MathF.Abs(p.V - .5f)); p.C = Vector3.Lerp(p.C, Rgb(0xD9A85C), .5f * Smooth(.6f, 1, p.U)); });
    }
}
