using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>An old kiln beetle. Its wing covers have burnt to slag and cracked, four chimneys draw, and two horns have grown out of the shield.</summary>
public static class Kilnarch
{
    [Kith(3)] public static void Make(Sculpt s)
    {
        const float z = 1.5f; var shell = new Coat(Stuff.Chitin, 0x7E3D1E, 0x3A1618, Gloss: -.1f); var slag = new Coat(Stuff.Stone, 0x574B48, 0x2F272C, Gloss: .1f); var dark = KilnParts.Dark; var horn = KilnParts.Horn; var fire = KilnParts.Fire;
        s.Joint("chest", "root", 0, 21.5f, 8, Anim.Chest).Joint("head", "chest", 0, 20.8f, 19, Anim.Skull).Joint("jawL", "head", 4, 16.6f, 32, Anim.Jaw, .35f, 0, V(0, 1, 0)).Joint("feelL", "head", 5.6f, 18.4f, 27.5f, Anim.Feeler, .5f).Joint("caseL", "root", 1, 38, 1, Anim.Case, .32f, 0, V(0, .35f, 1));
        KilnParts.Leg(s, "a", "chest", V(9.6f, 16.2f, 10), V(22.2f, 28.3f, 20.7f), V(27.3f, 3, 30.1f), z, dark, shell, 3, 1.14f); KilnParts.Leg(s, "b", "root", V(9.8f, 16.2f, -3.8f), V(25.8f, 28.3f, -4), V(33.8f, 3, -4.3f), z, dark, shell, 3, 1.14f); KilnParts.Leg(s, "c", "root", V(9.6f, 16.2f, -12.8f), V(22.2f, 28.3f, -25), V(27.3f, 3, -35.6f), z, dark, shell, 3, 1.14f);

        s.Use("belly", melt: 2.2f, keep: 2.5f); s.Loft([V(0, 16.6f, -30), V(0, 16.4f, -17.4f), V(0, 18.4f, 1.3f), V(0, 21.5f, 13)], [5, 14.6f, 15.4f, 10], [3.8f, 9.6f, 9.7f, 6.3f], dark).On("root"); s.Ball(V(0, 20.8f, 9), V(13, 8.8f, 9), dark).On("chest");
        foreach (float q in new[] { -21.5f, -12.4f, -3.4f }) s.Loft([V(0, 17, q), V(0, 17, q + 1.7f)], [18, 18], [12, 12], fire).Ends(.05f).Paint(.8f, 1, true);
        s.Relief(1, p => p.Z is > -28 and < 2 ? .85f * (1 - Smooth(.6f, 1.8f, MathF.Min(MathF.Abs(p.Z + 20.6f), MathF.Min(MathF.Abs(p.Z + 11.5f), MathF.Abs(p.Z + 2.5f))))) : 0); s.Tint((ref Spot p) => { float side = MathF.Abs(p.P.X) / 14.5f; if (p.P.Y > 19.5f || side < .25f) { p.Glow *= .12f; p.C = Vector3.Lerp(p.C, Rgb(0x2B161B), .8f); } p.C *= .8f + .4f * Noise(p.P * .55f); });
        s.Use("core").Loft([V(0, 22.6f, -29), V(0, 23.5f, -19), V(0, 25, -6.7f), V(0, 26, 1)], [3.4f, 14, 15.6f, 12.8f], [3, 11.6f, 13.3f, 10.8f], KilnParts.Core).On("root"); s.Tint((ref Spot p) => KilnParts.Crust(ref p, z));

        // Two rings of slag on each side. Broken into slabs; where the cracks run near a chimney the fire shows.
        Vector3[] vents = [V(0, 43, -8.5f), V(8.2f, 38.6f, -18.5f), V(0, 34.6f, -26.6f)];
        foreach (var (name, z0, z1, w, h, y0, y1) in new[] { ("rear", -32.5f, -15.4f, new[] { 3f, 10.8f, 14.6f, 16.6f, 17.6f, 17.9f }, new[] { 2.6f, 8.4f, 11.8f, 13.7f, 15, 15.3f }, 22.3f, 24.4f), ("front", -16.4f, 1.9f, new[] { 19.1f, 19.5f, 19.3f, 18.5f, 17.2f, 15.2f }, new[] { 16.4f, 16.8f, 16.7f, 15.7f, 14.4f, 12.4f }, 24.2f, 26.8f) })
        {
            s.Use(name, melt: .7f).Plate([V(.35f, y0, z0), V(.35f, (y0 + y1) / 2, (z0 + z1) / 2), V(.35f, y1, z1)], w, h, slag, .518f, .868f, 1.7f).On("caseL").Blend(0).Pair();
            s.Relief(1.1f, p => { var q = p with { X = MathF.Abs(p.X) }; var wob = new Vector3(Noise(p * .22f), Noise(p * .22f + V(5, 1, 9)), Noise(p * .22f + V(2, 8, 4))) * 3.5f; var (e, piece) = Cells((q + wob) * .105f); float cr = 1 - Smooth(.015f, .11f, e); return .85f * cr + .30f * (piece - .5f) + .35f * (Noise(p * .55f) - .5f); });
            s.Tint((ref Spot p) =>
            {
                var q = p.P with { X = MathF.Abs(p.P.X) }; var wob = new Vector3(Noise(p.P * .22f), Noise(p.P * .22f + V(5, 1, 9)), Noise(p.P * .22f + V(2, 8, 4))) * 3.5f; var (e, piece) = Cells((q + wob) * .105f); float hot = 0; foreach (var v in vents) hot = MathF.Max(hot, 1 - Smooth(7, 17, Vector3.Distance(q, v))); hot = MathF.Max(hot, .9f * (1 - Smooth(2, 7, q.X)) * Smooth(18, 24, p.P.Y));
                p.C = Vector3.Lerp(p.C, Rgb(piece > .6f ? 0x6E5E54u : piece < .25f ? 0x463C40u : 0x574B48u), .6f); p.C *= .78f + .45f * Noise(p.P * .5f); float red = Smooth(.48f, .72f, Noise(p.P * .16f + V(4, 4, 4))); p.C = Vector3.Lerp(p.C, Rgb(0x6B3A2C), red * .55f); float ash = Smooth(.55f, .95f, p.N.Y) * Smooth(.5f, .7f, Noise(p.P * .8f)); p.C = Vector3.Lerp(p.C, Rgb(0x8E8176), ash * .45f);
                float soot = 0; foreach (var v in vents) soot = MathF.Max(soot, 1 - Smooth(3, 8, Vector3.Distance(q, v))); p.C = Vector3.Lerp(p.C, Rgb(0x1E1417), soot * .75f); float seam = 1 - Smooth(.5f, 1.6f, q.X); float cr = 1 - Smooth(.02f, .075f, e), near = 1 - Smooth(.05f, .18f, e); p.C = Vector3.Lerp(p.C, Rgb(0x22171A), near * .55f); p.C = Vector3.Lerp(p.C, Rgb(0xFF8A26), cr * hot); p.Glow = MathF.Max(p.Glow, cr * hot * .95f); p.C = Vector3.Lerp(p.C, Rgb(0x2A1012), seam * .6f); p.C *= 1 - .4f * Smooth(20, 11, p.P.Y); p.Gloss -= .4f * ash;
            });
        }

        // The shield: heavy, scarred, a raised rim and a keel; the two horns grow out of it.
        s.Use("shield", melt: 1.6f).Plate([V(0, 24.5f, -.9f), V(0, 24.7f, 3), V(0, 24.3f, 6.8f), V(0, 23.5f, 10.5f), V(0, 22.2f, 14.3f), V(0, 20.5f, 18.4f)], [17.5f, 19.3f, 18.7f, 16.3f, 13, 9], [15.9f, 17.7f, 17, 14.6f, 11.2f, 7], shell, .13f, .87f, 1.7f).On("chest");
        s.Loft([V(8.6f, 34.2f, 5.4f), V(12, 38.2f, 12.6f), V(13.2f, 41.2f, 20), V(11.4f, 46, 26.4f)], [5.2f, 3.4f, 2.2f, .25f], [5.2f, 3.5f, 2.3f, .25f], dark).On("chest").Blend(3.2f).Pair();
        s.Relief(.9f, p => { var q = p with { X = MathF.Abs(p.X) }; float keel = -.45f * (1 - Smooth(.2f, 2.4f, q.X)) * Smooth(18, 10, p.Z) * Smooth(0, 4, p.Z), rim = -.35f * (1 - Smooth(.7f, 2, MathF.Abs(p.Z - .6f))) + .22f * (1 - Smooth(.4f, 1.3f, MathF.Abs(p.Z - 3.4f))); float horns = Smooth(9, 14, p.Z) * Smooth(35, 37, p.Y); return keel + rim + horns * .35f * MathF.Max(0, MathF.Sin(p.Z * 1.25f + 2 * Noise(p * .4f))) + .22f * Smooth(.62f, .85f, Noise(p * .33f + V(8, 3, 2))) + .15f * (Noise(p * .5f) - .5f); });
        s.Tint((ref Spot p) => { var q = p.P with { X = MathF.Abs(p.P.X) }; float onHorn = Smooth(34, 38.5f, p.P.Y + (q.Z - 8) * .35f) * Smooth(5, 8, q.X); if (onHorn < 1) { var k = p; KilnParts.Burn(ref k, z, 42, [V(0, 40, -3), V(11, 37, 9)]); k.C *= 1 - .4f * (1 - Smooth(.2f, 1.6f, MathF.Abs(p.P.Z - 3.2f))); k.C = Vector3.Lerp(k.C, Rgb(0x3A1215), .75f * Smooth(23, 12, p.P.Y)); p.C = Vector3.Lerp(k.C, p.C, onHorn); p.Gloss = k.Gloss; } p.C = Vector3.Lerp(p.C, Rgb(0x9C7B58), .8f * Smooth(17, 25.5f, p.P.Z) * Smooth(37, 42, p.P.Y)); p.C *= .84f + .32f * Noise(p.P * .8f); });

        s.Use("vents", melt: .7f, fine: .26f, keep: 1.5f); KilnParts.Chimney(s, V(0, 39.8f, -7), V(0, 1, -.48f), 3.5f, 7.6f, slag); KilnParts.Chimney(s, V(0, 32.2f, -25.6f), V(0, 1, -.5f), 2.5f, 4.9f, slag); KilnParts.Chimney(s, V(7.2f, 36, -17.4f), V(.33f, 1, -.45f), 2.7f, 6.2f, slag, pair: true);
        s.Relief(.25f, p => .18f * (Noise(p * .5f) - .5f)); s.Tint((ref Spot p) => { if (p.Glow < .3f) { p.C *= .7f + .5f * Noise(p.P * .7f); p.C = Vector3.Lerp(p.C, Rgb(0x6B3A2C), .5f * Smooth(.5f, .7f, Noise(p.P * .3f))); } });

        // Head: a wedge under a brow like an anvil. The eye is small, deep, and burns.
        s.Use("head", melt: 1.2f, fine: .28f, keep: 1.7f); s.Loft([V(0, 20.6f, 14), V(0, 21.6f, 22), V(0, 20.1f, 28.4f), V(0, 17.9f, 33)], [7.6f, 8.6f, 6.4f, 3.9f], [6.2f, 7, 4.9f, 2.5f], shell, sq: 2.5f).On("head"); s.Loft([V(0, 17, 23), V(0, 16.4f, 29.6f), V(0, 16.5f, 34)], [5.7f, 4.7f, 2.7f], [2.9f, 2.4f, 1.3f], dark).On("head").Blend(.4f);
        s.Loft([V(0, 18.1f, 30.5f), V(0, 17.3f, 34.4f)], [3.9f, 3.1f], [1.2f, .6f], shell, sq: 2.8f).On("head").Blend(.4f).Light(-.06f); s.Ball(V(7.9f, 21.3f, 26.3f), V(2.7f, 2.5f, 3.9f), KilnParts.Soot).Carve(.7f).Pair(); s.Loft([V(4.6f, 26.4f, 19), V(8.9f, 25.7f, 25.4f), V(6.4f, 22.2f, 32)], [1.7f, 2.4f, .8f], [1.4f, 1.8f, .7f], shell).On("head").Blend(.7f).Pair();
        s.Loft([V(6.8f, 18.4f, 22.5f), V(7.4f, 18.6f, 26.5f), V(5.4f, 18.4f, 30)], [1.3f, 1.3f, .6f], null, shell).On("head").Blend(.8f).Light(-.05f).Pair(); s.Relief(.4f, p => .3f * (Noise(p * .6f) - .5f));
        s.Tint((ref Spot p) => { KilnParts.Burn(ref p, z * .8f, 28); var q = p.P with { X = MathF.Abs(p.P.X) }; p.C = Vector3.Lerp(p.C, Rgb(0x201014), .75f * (1 - Smooth(2.2f, 4.2f, Vector3.Distance(q, V(7.2f, 21.3f, 26.4f))))); });
        s.Eye(V(6.25f, 21.3f, 26.5f), 1.75f, V(.86f, .08f, .5f), 0xFFB43C, Pupil.Slit, size: .82f, upper: 17, lower: 21, tilt: -16, joint: "head", glow: .85f, pit: 0x160A0E);
        s.Use("jaws", melt: .5f, fine: .26f); s.Loft([V(3.7f, 16.9f, 30.8f), V(7.5f, 16, 36.3f), V(6.4f, 15.7f, 41.6f), V(1.6f, 16.3f, 45)], [2.3f, 2.5f, 1.8f, .15f], [1.7f, 1.8f, 1.3f, .15f], horn).On("jawL").Tip(0xD8BC88, .5f).Pair(); s.Loft([V(6.6f, 15.8f, 39.2f), V(4.3f, 16, 40.1f), V(3, 16.2f, 40.3f)], [1.2f, .75f, .1f], null, horn).On("jawL").Blend(.3f).Pair(); s.Loft([V(7, 16, 35.4f), V(4.8f, 16, 36.3f), V(3.9f, 16.1f, 36.6f)], [1.1f, .7f, .1f], null, horn).On("jawL").Blend(.3f).Pair(); s.Tint((ref Spot p) => { p.C = Vector3.Lerp(p.C, Rgb(0x4E3026), .8f * (1 - Smooth(31, 37, p.P.Z))); p.C *= .76f + .45f * Noise(p.P * V(1.6f, .5f, .7f)); });
        s.Use("feel", melt: .2f, fine: .25f); s.Alone(s.Loft([V(5.4f, 18.4f, 27.3f), V(8, 18.8f, 30.4f), V(9.2f, 17, 34.4f)], [.8f, .6f, .5f], null, dark)).On("feelL").Pair(); s.Alone(s.Loft([V(9.2f, 17.1f, 34), V(9.2f, 16, 36.4f), V(8.9f, 15.4f, 38.4f)], [.55f, 1.15f, .5f], [.5f, .75f, .4f], dark)).On("feelL").Tip(0xA0643C, .2f).Pair();

        // The horn: a great iron, hammered, forked, fire between its points.
        s.Use("horn", melt: .9f); s.Loft([V(0, 21.5f, 21), V(0, 24.5f, 24.7f), V(0, 30.5f, 37.3f), V(0, 41.3f, 45.7f), V(0, 52.4f, 45.7f)], [5.9f, 4.9f, 3.5f, 2.7f, 2.7f], [6, 5.4f, 4, 3, 2.4f], dark).On("head").Ends(.2f);
        s.Relief(.8f, p => KilnParts.Rings((p.Y - 23) / 30, 8.5f, .42f, p * .6f) + .2f * (Noise(p * .7f) - .5f)); s.Tint((ref Spot p) => { p.C *= .72f + .5f * Noise(p.P * .9f); p.C = Vector3.Lerp(p.C, Rgb(0x7E3418), .8f * (1 - Smooth(22, 28, p.P.Y))); p.C = Vector3.Lerp(p.C, Rgb(0x1D1014), .6f * Smooth(44, 51, p.P.Y)); });
        s.Use("fork", melt: .8f); s.Loft([V(-.5f, 51.3f, 45.7f), V(5.2f, 54.2f, 46.1f), V(8.8f, 63, 44.2f)], [2.9f, 2.2f, .12f], null, horn).On("head").Tip(0xDEC392, .35f).Pair(); s.Tint((ref Spot p) => KilnParts.Grown(ref p, z)); s.Use("pearl", fine: .2f, keep: 4).Ball(V(0, 54.9f, 46.4f), V(1.9f, 1.8f, 1.7f), fire).On("head"); s.Tint((ref Spot p) => KilnParts.Crust(ref p, 1));
    }
}
