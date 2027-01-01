using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>A mountain ram: a fleece like scree, and horns of layered rock with cold light in the seams.</summary>
public static class Crageram
{
    static readonly Vector3[] Horn = [V(1.7f, 31, 14.6f), V(2.7f, 35.6f, 13), V(4.3f, 38, 8.4f), V(6.4f, 35.6f, 3.4f), V(8.7f, 29.8f, 2), V(10.2f, 25.1f, 5), V(11, 23.8f, 9.8f), V(11.9f, 26, 14), V(13.2f, 29.6f, 15.2f)];
    [Kith(21)] public static void Make(Sculpt s)
    {
        var wool = new Coat(Stuff.LongFur, 0x918D86, 0x5E5B5C, Hair: 1.5f); var lock_ = new Coat(Stuff.LongFur, 0x7E7A76, 0x5A5758, Hair: .7f); var hide = new Coat(Stuff.ShortFur, 0x4B3427, 0x382620, Hair: .4f); var skin = new Coat(Stuff.Skin, 0x6B4A40); var nose = new Coat(Stuff.WetSkin, 0x241A1B); var pit = new Coat(Stuff.Skin, 0x191214); var hoof = new Coat(Stuff.Horn, 0x332A2A, 0x211B1D, Gloss: .1f); var rock = new Coat(Stuff.Stone, 0x77726D, 0x524F50); var chip = new Coat(Stuff.Stone, 0x6C6864, 0x4A4748);

        s.Joint("spine", "root", 0, 22, -3, Anim.Spine).Joint("chest", "spine", 0, 22, 4, Anim.Chest).Joint("neck", "chest", 0, 25, 10, Anim.Neck).Joint("head", "neck", 0, 29, 13.5f, Anim.Skull).Joint("jaw", "head", 0, 27.2f, 16.4f, Anim.Jaw, .3f).Joint("earL", "head", 3.4f, 29, 14.4f, Anim.Ear);
        s.Joint("fore1L", "chest", 4.3f, 20, 7, Anim.Hip).Joint("fore2L", "fore1L", 4.5f, 10.6f, 6.6f, Anim.Knee).Joint("fore3L", "fore2L", 4.5f, 4, 7.2f, Anim.Foot);
        s.Joint("hind1L", "root", 4.2f, 20, -8.6f, Anim.Hip).Joint("hind2L", "hind1L", 4.9f, 13.4f, -6.2f, Anim.Knee).Joint("hind3L", "hind2L", 4.6f, 4, -9.6f, Anim.Foot); s.Joint("tail1", "root", 0, 23.4f, -15, Anim.Link, .7f);

        // --- Fleece: one body, broken into clods like a hillside after rain ---
        s.Use("wool", melt: 2.4f, fine: .32f);
        s.Loft([V(0, 21, -15), V(0, 22.6f, -11), V(0, 22.4f, -3), V(0, 22.6f, 4.5f), V(0, 23.4f, 10.5f)], [4.4f, 7.2f, 8, 8.1f, 5.6f], [5, 7.4f, 8, 8.8f, 7.3f], wool).On("root", "spine", "chest");
        s.Loft([V(0, 22.6f, 8.6f), V(0, 26, 11.4f), V(0, 29.6f, 12.6f)], [6.2f, 5, 3.6f], [7.2f, 5.6f, 3.6f], wool, V(0, .7f, -.7f)).On("chest", "neck", "head");
        s.Loft([V(4.1f, 23, 7), V(4.5f, 17.6f, 7.4f), V(4.6f, 13.2f, 6.6f)], [2.6f, 2.9f, 2.1f], [3.8f, 3.7f, 2.4f], wool, V(0, 0, 1)).On("fore1L").Hair(1.1f).Pair(); s.Loft([V(3.7f, 23, -9.4f), V(4.6f, 17.6f, -8), V(5, 12.8f, -6.4f)], [2.8f, 3.3f, 2.1f], [4.6f, 5, 2.7f], wool, V(0, 0, 1)).On("hind1L").Hair(1.1f).Pair(); s.Loft([V(0, 23.4f, -14.6f), V(0, 21, -17), V(0, 17.6f, -17.4f)], [1.9f, 2, .8f], [1.6f, 1.7f, .7f], wool, V(0, 0, 1)).On("tail1").Blend(1);
        static Vector3 Clod(Vector3 p) => V(p.X * .235f + .25f * Noise(p * .3f), p.Y * .25f + 4, p.Z * .215f + .25f * Noise(p * .3f + V(9, 0, 0)));
        s.Relief(1.7f, p => { var c = Cells(Clod(p)); float low = Smooth(12, 16.5f, p.Y); return 1.65f * MathF.Pow(1 - Smooth(0, .62f, c.Edge), 1.4f) * low; });
        s.Tint((ref Spot p) =>
        {
            var q = p.P; var c = Cells(Clod(q)); float crack = 1 - Smooth(.02f, .30f, c.Edge); p.C *= .86f + .26f * c.Piece; To(ref p, 0x6D625A, .5f * Smooth(.55f, .8f, Noise(q * .16f))); Life(ref p, .3f, 0xA39E93, .5f);
            To(ref p, 0x383436, crack * .75f); To(ref p, 0xB9B7AE, .6f * Smooth(.55f, 1, p.N.Y) * Smooth(24, 30, q.Y) * (1 - crack)); To(ref p, 0x6B6A45, .55f * Smooth(.62f, .76f, Noise(q * .33f + V(4, 9, 1))) * Smooth(.1f, .8f, p.N.Y));  // old snow on top, lichen in patches
            To(ref p, 0x4E4643, Smooth(17, 12, q.Y) * .6f);
            if (c.Piece > .60f && q.Y > 16.5f && c.Edge > .13f) { p.Stuff = Stuff.Stone; p.Hair = 0; p.C *= .86f; To(ref p, 0x5F5B59, .4f); To(ref p, 0x6B6A45, .5f * Smooth(.55f, .7f, Noise(q * .6f)) * Smooth(0, .8f, p.N.Y)); }   // some clods are stones, held in the wool
        });
        // skirts of wool, chest, and a little over the knees
        int n = 0; for (int i = 0; i < 15; i++) { float u = i / 14f, z = Mix(-12, 9, u); foreach (float y in new[] { 0f, 1 }) { float x = (6.2f - MathF.Abs(u - .5f) * 2.4f) * (1 - .22f * y); n++; s.Lock(V(x, 17.6f - y * 1.5f, z + y * .7f), V(x * (1.02f - .1f * y), 12.4f - y * .6f + 1.4f * Noise(V(n * .7f, 0, 0)), z - 1.1f + .6f * y), 1.15f, lock_, V(1, .2f, 0), .5f).On(u < .4f ? "root" : u < .6f ? "spine" : "chest").Tip(0x4A4443, .3f).Pair(); } }
        foreach (var (x, y, z, l) in new[] { (0f, 21.6f, 15.6f, 7.6f), (1.9f, 21.4f, 15.2f, 7.2f), (3.7f, 20.6f, 14, 6.6f), (1, 18.6f, 15.4f, 6.8f), (2.9f, 18, 14.4f, 6.2f), (4.7f, 18.4f, 12.4f, 5.6f), (0, 16.6f, 14.4f, 6) }) { var k = s.Lock(V(x, y, z - .6f), V(x * 1.05f, y - l, z - .4f), 1.35f, lock_, V(x * .15f, .2f, 1), .9f).On("chest").Tip(0x565050, .3f); if (x > 0) k.Pair(); }
        foreach (var (x, y, z, r, a) in new[] { (2.2f, 30f, -2.8f, 1.5f, 20f), (-3.6f, 29.4f, -6.4f, 1.3f, 70f), (-1f, 30.6f, 2f, 1.7f, 130f), (4.4f, 28.9f, 3f, 1.2f, 50f), (.7f, 29.6f, -9f, 1.2f, 10f), (-4.7f, 28.6f, .2f, 1.1f, 95f) }) { s.Use("stones", melt: 0, fine: .2f).Box(V(x, y - .35f, z), V(r, r * .5f, r * .85f), r * .22f, chip, V(12, a, 9)).On("spine"); } s.Use("stones").Tint((ref Spot p) => { Life(ref p, .5f, 0x8D887F, .7f, .3f); To(ref p, 0x6B6A45, .6f * Smooth(.3f, 1, p.N.Y)); });

        // --- Legs: dark, dry and hard, hocks set well back ---
        s.Use("legs", melt: .7f, fine: .18f, keep: 1.1f);
        s.Loft([V(4.6f, 14.4f, 6.8f), V(4.55f, 10.6f, 6.6f), V(4.5f, 7, 7), V(4.5f, 4.2f, 7.1f), V(4.5f, 2.4f, 7.9f)], [1.7f, 1.45f, .98f, 1.15f, 1.05f], [2, 1.7f, 1.15f, 1.3f, 1.2f], hide, V(0, 0, 1)).On("fore1L", "fore2L", "fore3L").Pair(); s.Ball(V(4.55f, 10.3f, 7.1f), V(1.35f, 1.6f, 1.2f), hide).On("fore2L").Pair();
        s.Loft([V(5, 14.4f, -5.9f), V(4.9f, 11.8f, -7.4f), V(4.7f, 9.2f, -10.6f)], [1.9f, 1.45f, 1], [2.4f, 1.8f, 1.2f], hide, V(0, 0, 1)).On("hind2L").Pair(); s.Loft([V(4.7f, 9.5f, -10.9f), V(4.62f, 6.4f, -10.2f), V(4.6f, 4, -9.6f), V(4.6f, 2.4f, -8.8f)], [1.1f, .95f, 1.15f, 1.05f], [1.3f, 1.1f, 1.3f, 1.2f], hide, V(0, 0, 1)).On("hind2L", "hind3L").Blend(.9f).Pair();
        s.Tint((ref Spot p) => { Life(ref p, .5f, 0x3A241C, .7f); To(ref p, 0x2C1D19, .8f * Smooth(6.2f, 3.2f, p.P.Y)); To(ref p, 0x7A5A44, .35f * Smooth(.4f, 1, -p.N.Z)); });
        s.Use("hooves", melt: 0, fine: .14f); Hoof(s, V(4.5f, 0, 8.2f), 1.55f, 2.3f, hoof, "fore3L"); Hoof(s, V(4.6f, 0, -8.5f), 1.5f, 2.3f, hoof, "hind3L"); s.Tint((ref Spot p) => { p.C *= .8f + .4f * Noise(V(0, p.P.Y * 3.4f, 0)); To(ref p, 0x6F6259, .6f * Smooth(.6f, 0, p.P.Y)); });
        foreach (var (z, j) in new[] { (7.6f, "fore3L"), (-9.1f, "hind3L") }) for (int i = 0; i < 9; i++) { float a = i * MathF.Tau / 9; var o = V(MathF.Cos(a), 0, MathF.Sin(a)); var b = V(4.55f, 4.3f, z); s.Lock(b + o * 1.05f, b + o * 1.6f + V(0, -2.5f + .3f * (i % 2), .3f), .62f, lock_, o, .3f).On(j).Pair(); }

        // --- Head: long, Roman-nosed, carried low under the weight ---
        s.Use("head", melt: 1, fine: .17f, keep: 1.7f);
        s.Loft([V(0, 29.4f, 11.6f), V(0, 30.2f, 14.6f), V(0, 29.7f, 17.6f), V(0, 28.1f, 20.8f), V(0, 26.3f, 23.2f), V(0, 25, 24.2f)], [2.7f, 3.3f, 2.6f, 1.75f, 1.45f, .95f], [3, 3.4f, 3.05f, 2.5f, 1.8f, 1], hide, sq: 2.3f).On("head");
        s.Loft([V(0, 27.4f, 14.8f), V(0, 26, 18.6f), V(0, 24.4f, 22.4f)], [2.1f, 1.45f, 1], [1.8f, 1.2f, .75f], hide).On("jaw").Blend(.6f); s.Loft([V(1.5f, 31.5f, 18.2f), V(3.1f, 31.1f, 17.4f), V(3.7f, 30, 15.6f)], [.5f, .8f, .5f], [.45f, .6f, .4f], hide).Blend(.7f).On("head").Pair(); s.Ball(V(2.2f, 28, 17), V(1, 1.9f, 2.4f), hide).On("head").Pair();
        s.Loft([V(0, 24.2f, 24.9f), V(.9f, 24.3f, 24), V(1.75f, 25.1f, 21.4f)], [.12f, .14f, .06f], null, pit).Carve(.16f).Pair(); s.Ball(V(0, 25.5f, 24.3f), V(1.25f, .85f, .75f), nose).On("head").Blend(.5f); s.Loft([V(.45f, 25.4f, 25), V(.95f, 25.8f, 24.5f), V(1.3f, 26.4f, 23.5f)], [.2f, .28f, .1f], null, pit).Carve(.15f).Pair();
        s.Tint((ref Spot p) => { var q = V(MathF.Abs(p.P.X), p.P.Y, p.P.Z); if (p.Stuff != Stuff.ShortFur) return; Life(ref p, .5f, 0x2F2019, .6f); To(ref p, 0x8F7B66, .85f * Spotted(q, V(0, 25, 23.4f), V(2.3f, 1.6f, 2.2f), .7f)); To(ref p, 0x1F1513, .95f * Spotted(q, V(2.7f, 29.7f, 17.9f), V(1.5f, 1.2f, 1.8f), .6f)); To(ref p, 0x33201A, .7f * Smooth(1.3f, .2f, q.X) * Smooth(26, 28, q.Y)); To(ref p, 0x8F7B66, .7f * Spotted(q, V(2.5f, 28.1f, 18.8f), V(.9f, .8f, 2.2f), .7f)); To(ref p, 0x8F7B66, .55f * Spotted(q, V(1.9f, 31.2f, 18.3f), V(1.2f, .5f, 1), .6f)); p.Hair *= Smooth(26, 17, q.Z) * .6f + .4f; });
        s.Eye(V(2.5f, 29.75f, 17.9f), .88f, V(.84f, 0, .5f), 0x7FB5AE, Pupil.Bar, .95f, 25, 25, -8, "head", .22f, 0x1A1113);
        s.Use("ears", melt: .4f, fine: .15f); Ear(s, [V(2.9f, 29.2f, 14.3f), V(5.1f, 28.6f, 14.9f), V(7.3f, 27.2f, 15.6f)], [.75f, 1.2f, .25f], .3f, hide, skin, V(.15f, -.35f, 1), "earL");
        // the poll: wool pushed up between the horns
        s.Use("poll", melt: .9f, fine: .2f); s.Loft([V(0, 32.6f, 13.4f), V(0, 33.6f, 15.6f), V(0, 32.9f, 17.6f)], [2.6f, 2.5f, 1.6f], [1.4f, 1.3f, .7f], wool).On("head").Hair(.9f); s.Tint((ref Spot p) => Life(ref p, .7f, 0x5A5454, .6f));
        foreach (var (x, y, z, x2, y2, z2) in new[] { (0f, 33.6f, 16.9f, 0f, 30.9f, 19.9f), (1, 33.4f, 16.8f, 1.2f, 31.3f, 19.4f), (1.9f, 32.8f, 16.4f, 2.5f, 31.2f, 18.6f), (.5f, 34.3f, 15.6f, .7f, 32.6f, 18.9f) }) { var k = s.Lock(V(x, y, z), V(x2, y2, z2), .95f, lock_, V(0, 1, .6f), .8f).On("head").Light(.06f); if (x > 0) k.Pair(); }
        foreach (var (y, z) in new[] { (26.6f, 13.6f), (25.2f, 15f), (24, 13) }) s.Lock(V(1.4f, y, z), V(1.7f, y - 4.4f, z + .2f), 1.2f, lock_, V(.3f, .1f, 1), .6f).On("neck").Pair();

        // --- Horns ---
        var on = Along(Horn); s.Use("horns", melt: 0, fine: .2f, keep: 1.2f); s.Loft(Horn, [2.15f, 2.5f, 2.45f, 2.25f, 2, 1.65f, 1.3f, .85f, .16f], [2.75f, 3, 2.85f, 2.55f, 2.2f, 1.8f, 1.35f, .85f, .16f], rock, V(0, .2f, 1), 2.5f).On("head").Pair();
        static float Ring(float u) => MathF.Abs(MathF.Sin(MathF.PI * (u * 23 + .9f * MathF.Sin(u * 9)))); static bool Seam(float u) { int k = (int)MathF.Round(u * 23 + .9f * MathF.Sin(u * 9)); return k is 3 or 7 or 8 or 12 or 15 or 18; }
        s.Relief(.62f, p => { float u = on(p); float g = Ring(u); return (.36f * (1 - Smooth(0, .5f, g)) + (Seam(u) ? .22f * (1 - Smooth(0, .3f, g)) : 0)) * (1 - u * .6f) + .12f * (1 - Smooth(.02f, .12f, Cells(p * .42f).Edge)); });
        s.Tint((ref Spot p) =>
        {
            float u = on(p.P), g = Ring(u); p.C *= .84f + .32f * Noise(V(MathF.Floor(u * 23 + .9f * MathF.Sin(u * 9) ) * 3.7f, .5f, 0)); Life(ref p, .4f, 0x554A42, .5f, .25f); To(ref p, 0x2B282B, .7f * (1 - Smooth(.05f, .4f, g))); To(ref p, 0xA8A49A, .5f * Smooth(.5f, 1, p.N.Y)); To(ref p, 0x6B6A45, .5f * Smooth(.62f, .78f, Noise(p.P * .5f)) * Smooth(.2f, .8f, p.N.Y)); To(ref p, 0x3A3436, .6f * Smooth(.8f, 1, u));
            if (Seam(u)) { float hot = (1 - Smooth(.16f, .42f, g)) * Smooth(.25f, .42f, Noise(p.P * .55f + V(3, 3, 3))); To(ref p, 0x86EDE4, hot); p.Glow = MathF.Max(p.Glow, hot); }
        });
    }
}
