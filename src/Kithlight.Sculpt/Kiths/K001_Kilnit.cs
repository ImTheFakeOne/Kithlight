using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A young kiln beetle: round as a loaf, one small chimney, a stub of a horn.</summary>
public static class Kilnit
{
    [Kith(1)] public static void Make(Sculpt s)
    {
        const float z = .68f; var shell = new Coat(Stuff.Chitin, 0x94451F, 0x43191A, Gloss: 0); var pot = new Coat(Stuff.Clay, 0x8A5440, 0x4E2A26); var dark = KilnParts.Dark; var horn = KilnParts.Horn; var fire = KilnParts.Fire;
        s.Joint("chest", "root", 0, 9.6f, 3.6f, Anim.Chest).Joint("head", "chest", 0, 9.4f, 8, Anim.Skull).Joint("jawL", "head", 1.9f, 7.1f, 15.4f, Anim.Jaw, .35f, 0, V(0, 1, 0)).Joint("feelL", "head", 3.9f, 8.3f, 14.2f, Anim.Feeler, .6f).Joint("caseL", "root", .5f, 18, .8f, Anim.Case, .5f, 0, V(0, .35f, 1));
        KilnParts.Leg(s, "a", "chest", V(5.2f, 7.2f, 4.6f), V(10.2f, 10.9f, 8.6f), V(11.9f, 2, 12), z, dark, shell, 1, 1.12f); KilnParts.Leg(s, "b", "root", V(5.4f, 7.2f, -1), V(11.5f, 10.9f, -1.1f), V(14, 2, -1.2f), z, dark, shell, 1, 1.12f); KilnParts.Leg(s, "c", "root", V(5.2f, 7.2f, -5), V(10.3f, 10.9f, -8.8f), V(11.9f, 2, -12.4f), z, dark, shell, 1, 1.12f);

        // Belly: dark rings with the fire between them.
        s.Use("belly", melt: 1); s.Loft([V(0, 7.6f, -12.4f), V(0, 7, -7.4f), V(0, 7.3f, 1.4f), V(0, 9, 6.3f)], [2.4f, 7.9f, 8.3f, 4.9f], [1.9f, 4.9f, 5, 3.4f], dark).On("root"); s.Ball(V(0, 8.5f, 4.4f), V(6.4f, 4.7f, 4.2f), dark).On("chest");
        foreach (float q in new[] { -7.6f, -2.6f }) s.Loft([V(0, 7.3f, q), V(0, 7.3f, q + .95f)], [10, 10], [7, 7], fire).Ends(.05f).Paint(.4f, 1, true);
        s.Relief(.5f, p => p.Z is > -11 and < 0 ? .42f * (1 - Smooth(.35f, .9f, MathF.Min(MathF.Abs(p.Z + 7.1f), MathF.Abs(p.Z + 2.1f)))) : 0); s.Tint((ref Spot p) => { float side = MathF.Abs(p.P.X) / 7.5f; if (p.P.Y > 9 || side < .3f) { p.Glow *= .15f; p.C = Vector3.Lerp(p.C, Rgb(0x2B161B), .8f); } p.C *= .8f + .4f * Noise(p.P * 1.2f); });
        s.Use("core").Loft([V(0, 11.3f, -11.8f), V(0, 11.4f, -8.4f), V(0, 11.5f, -3.4f), V(0, 11.7f, 1.2f)], [1.2f, 6.5f, 7.9f, 6.2f], [.9f, 5.1f, 6.6f, 5.1f], KilnParts.Core).On("root"); s.Tint((ref Spot p) => KilnParts.Crust(ref p, z));

        // Wing covers: one pair, with faint furrows, lifted along the seam, open where the chimney draws.
        var vent = V(0, 20.6f, -6.9f);
        s.Use("cases", melt: .3f).Plate([V(.18f, 10.6f, -13.6f), V(.18f, 11, -10.6f), V(.18f, 11.3f, -7.5f), V(.18f, 11.4f, -4.5f), V(.18f, 11.5f, -1.5f), V(.18f, 11.6f, 1.7f)], [1.4f, 7.2f, 9.5f, 10.2f, 9.9f, 8.5f], [1, 5.7f, 8.2f, 8.9f, 8.5f, 7], shell, .517f, .865f, .85f).On("caseL").Blend(0).Pair();
        s.Loft([V(0, 20.4f, -3.4f), V(0, 20.1f, -1), V(0, 18.6f, 2)], [1.15f, .65f, .25f], [2.5f, 2.5f, 2.5f], dark).Carve(.25f); s.Loft([V(0, 19.4f, -9.2f), V(0, 17.6f, -11), V(0, 14.6f, -13.4f)], [.9f, .5f, .18f], [2, 2, 2], dark).Carve(.25f);
        s.Relief(.35f, p => { float seam = MathF.Abs(p.X), a = MathF.Atan2(seam, p.Y - 10.5f); float g = MathF.Abs(MathF.IEEERemainder(a * 2.6f + .42f, 1)) * 2; return .15f * (1 - Smooth(.0f, .6f, g)) * Smooth(1.2f, 2.6f, seam) * Smooth(-12.5f, -9, p.Z) * Smooth(1.6f, .2f, p.Z) - .25f * (1 - Smooth(.5f, 1.2f, MathF.Abs(p.Z - 1.1f))) + .05f * (Noise(p * .5f) - .5f); });
        s.Tint((ref Spot p) => { float seam = MathF.Abs(p.P.X), a = MathF.Atan2(seam, p.P.Y - 10.5f), g = MathF.Abs(MathF.IEEERemainder(a * 2.6f + .42f, 1)) * 2; KilnParts.Burn(ref p, z, 20, [vent]); p.C *= 1 - .24f * (1 - Smooth(.0f, .4f, g)) * Smooth(1.2f, 2.6f, seam); p.C *= 1 - .4f * (1 - Smooth(.1f, .9f, 1.8f - p.P.Z)); p.C = Vector3.Lerp(p.C, Rgb(0x3E1316), .7f * Smooth(10.5f, 6, p.P.Y)); float hot = (1 - Smooth(.5f, 1.5f, seam)) * Smooth(11, 15, p.P.Y); p.C = Vector3.Lerp(p.C, Rgb(0x2A1012), hot * .6f); p.C = Vector3.Lerp(p.C, Rgb(0xE05A1C), (1 - Smooth(.25f, .7f, seam)) * Smooth(11, 15, p.P.Y) * .8f); });

        // The shield over the chest.
        s.Use("shield", melt: .4f).Plate([V(0, 10.8f, .4f), V(0, 10.7f, 2.2f), V(0, 10.3f, 4), V(0, 9.7f, 5.6f), V(0, 8.9f, 7.1f), V(0, 8, 8.7f)], [8.6f, 9.4f, 9, 7.9f, 6.3f, 4.5f], [7.9f, 8.6f, 8.2f, 7.1f, 5.4f, 3.5f], shell, .13f, .87f, .8f).On("chest");
        s.Relief(.4f, p => -.26f * (1 - Smooth(.3f, .9f, MathF.Abs(p.Z - 1.1f))) + .2f * (1 - Smooth(.1f, .6f, MathF.Abs(p.X))) * Smooth(8.5f, 5, p.Z) + .25f * (1 - Smooth(.2f, .7f, Vector2.Distance(new(MathF.Abs(p.X), p.Z), new(4.6f, 3.9f)))) + .10f * (Noise(p * .5f) - .5f));
        s.Tint((ref Spot p) => { KilnParts.Burn(ref p, z, 20); p.C *= 1 - .4f * (1 - Smooth(.1f, .8f, p.P.Z - .2f)); p.C *= 1 - .3f * (1 - Smooth(.05f, .5f, MathF.Abs(p.P.X))); p.C = Vector3.Lerp(p.C, Rgb(0x3E1316), .7f * Smooth(10, 5.5f, p.P.Y)); });

        s.Use("vent", melt: .3f, fine: .11f, keep: 1.8f); KilnParts.Chimney(s, V(0, 18.6f, -6.4f), V(0, 1, -.25f), 1.75f, 3.9f, pot); s.Tint((ref Spot p) => { p.C *= .8f + .4f * Noise(p.P * 1.3f); });

        // Head: blunt, heavy in the brow, the eye still large for it.
        s.Use("head", melt: .6f, fine: .14f, keep: 1.6f); s.Loft([V(0, 9.3f, 5.8f), V(0, 10, 10.6f), V(0, 9.4f, 14), V(0, 8, 17)], [4.6f, 5.2f, 4.3f, 2.5f], [3.8f, 4.3f, 3.3f, 1.6f], shell, sq: 2.3f).On("head"); s.Loft([V(0, 7.1f, 11.5f), V(0, 6.8f, 15.6f), V(0, 6.8f, 17.6f)], [3.6f, 2.9f, 1.7f], [1.7f, 1.35f, .8f], dark).On("head").Blend(.2f);
        s.Loft([V(0, 8.1f, 15.6f), V(0, 7.6f, 17.8f)], [2.3f, 1.9f], [.7f, .4f], shell, sq: 2.6f).On("head").Blend(.25f).Light(-.05f); s.Loft([V(2.5f, 12.9f, 10.6f), V(4.7f, 12.3f, 13.4f), V(3.5f, 10.6f, 16.2f)], [.85f, 1.05f, .4f], [.65f, .75f, .35f], shell).On("head").Blend(.35f).Pair();
        s.Tint((ref Spot p) => { KilnParts.Burn(ref p, z * .8f, 14); p.C = Vector3.Lerp(p.C, Rgb(0x2B1216), .5f * (1 - Smooth(1.5f, 2.6f, Vector3.Distance(p.P with { X = MathF.Abs(p.P.X) }, V(4.4f, 10, 14))))); });
        s.Eye(V(3.72f, 10.05f, 14.15f), 1.22f, V(.84f, .08f, .54f), 0xD98E2C, Pupil.Round, size: .86f, upper: 24, lower: 27, tilt: -9, joint: "head", glow: .28f, pit: 0x180C10);
        s.Use("jaws", melt: 0, fine: .12f).Loft([V(1.6f, 7, 15), V(3.1f, 6.5f, 17.5f), V(2.5f, 6.4f, 19.3f), V(.7f, 6.6f, 20)], [.95f, 1, .65f, .1f], [.75f, .75f, .5f, .1f], horn).On("jawL").Tip(0xE0C898, .5f).Pair(); s.Tint((ref Spot p) => KilnParts.Grown(ref p, z));
        // Feelers with a small club.
        s.Use("feel", melt: .1f, fine: .12f); s.Alone(s.Loft([V(3.6f, 8.3f, 14), V(5, 8.6f, 15.6f), V(5.5f, 7.6f, 17.6f)], [.42f, .32f, .28f], null, dark)).On("feelL").Pair(); s.Alone(s.Loft([V(5.5f, 7.7f, 17.3f), V(5.5f, 7.2f, 18.4f), V(5.4f, 6.9f, 19.3f)], [.3f, .62f, .3f], [.3f, .42f, .25f], dark)).On("feelL").Tip(0xA0643C, .2f).Pair();

        // The horn: a short iron, just beginning to fork.
        s.Use("horn", melt: .4f); s.Loft([V(0, 11, 11), V(0, 12.4f, 12.9f), V(0, 14, 15.8f), V(0, 16.4f, 17.5f), V(0, 18.5f, 17.7f)], [2.9f, 2.2f, 1.5f, 1.2f, 1.35f], [3, 2.6f, 1.75f, 1.3f, 1.1f], dark).On("head").Ends(.2f); s.Relief(.3f, p => KilnParts.Rings((p.Y - 11.5f) / 7, 6, .11f, p)); s.Tint((ref Spot p) => { p.C *= .8f + .4f * Noise(p.P * 1.4f); p.C = Vector3.Lerp(p.C, Rgb(0x8E3A20), .8f * (1 - Smooth(11.5f, 14, p.P.Y))); });
        s.Use("fork", melt: .3f); s.Loft([V(-.2f, 18.1f, 17.7f), V(1.9f, 19.2f, 17.9f), V(3, 21.9f, 17.4f)], [1.35f, 1, .1f], null, horn).On("head").Tip(0xE0C898, .3f).Pair(); s.Tint((ref Spot p) => KilnParts.Grown(ref p, z));
    }
}
