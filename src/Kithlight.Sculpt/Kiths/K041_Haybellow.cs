using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A storm-dark ox that has worn the same haystack for so long that poppies grow in it. Its horns are the lightning that never let go.</summary>
public static class Haybellow
{
    static readonly uint[] Straw = [0xB39760, 0x8A6E46, 0xCBB685, 0xA08452, 0x6A5236];
    [Kith(41)] public static void Make(Sculpt s)
    {
        var hide = new Coat(Stuff.ShortFur, 0x3C4864, 0x1E2640, Hair: .7f); var face = new Coat(Stuff.ShortFur, 0x45526E, 0x242C46, Hair: .35f); var thatch = new Coat(Stuff.LongFur, 0x8E7444, 0x4A3826, Hair: 2.2f); var hay = new Coat(Stuff.Leaf, 0xB48C48, 0x6F4E2C); var pad = new Coat(Stuff.WetSkin, 0x6E5A62, 0x4A3B44); var pit = new Coat(Stuff.Skin, 0x14131C); var hoof = new Coat(Stuff.Horn, 0x2F2B33, 0x1E1B22, Gloss: .1f); var horn = new Coat(Stuff.Horn, 0x4A3C34, 0x2A2226); var bolt = new Coat(Stuff.Ember, 0xFFC552, Glow: 1); var poppy = new Coat(Stuff.Petal, 0xC8402A, 0x92281E); var stalk = new Coat(Stuff.Leaf, 0x6E7436, 0x4A4E28);

        s.Joint("spine1", "root", 0, 26, -5, Anim.Spine).Joint("chest", "spine1", 0, 26, 4, Anim.Chest).Joint("neck1", "chest", 0, 28, 11, Anim.Neck).Joint("head", "neck1", 0, 28.5f, 17, Anim.Skull).Joint("jaw", "head", 0, 24.6f, 21.5f, Anim.Jaw, .25f).Joint("earL", "head", 4.3f, 28.4f, 18.2f, Anim.Ear);
        s.Joint("fore1L", "chest", 5.6f, 21, 8.4f, Anim.Hip).Joint("fore2L", "fore1L", 6, 11, 8.8f, Anim.Knee).Joint("fore3L", "fore2L", 6, 4, 8.9f, Anim.Foot); s.Joint("hind1L", "root", 5.4f, 21, -11, Anim.Hip).Joint("hind2L", "hind1L", 6.3f, 14, -9, Anim.Knee).Joint("hind3L", "hind2L", 6, 8, -13.6f, Anim.Foot);
        s.Joint("skirtL", "spine1", 10, 20, -3, Anim.Hang, .5f).Joint("bibL", "chest", 8, 22, 9, Anim.Hang, .5f).Chain("tail", "root", Anim.Link, [V(0, 26, -17.4f), V(0, 20, -19.6f), V(0, 14, -20.4f)]).Joint("beard", "jaw", 0, 21, 23.5f, Anim.Hang);

        // --- The ox: legs, belly, neck ---
        s.Use("ox", melt: 2.4f); s.Loft([V(0, 22.5f, -15), V(0, 23, -7), V(0, 23, 2), V(0, 24, 10)], [6, 7.6f, 7.8f, 6.6f], [7, 8.6f, 9, 8.6f], hide).On("root", "spine1", "chest"); s.Loft([V(0, 26, 9), V(0, 27.6f, 14), V(0, 27.6f, 18)], [6, 4.7f, 3.8f], [8, 6, 4.2f], hide).On("chest", "neck1", "head");
        s.Loft([V(5.2f, 21, 8), V(6, 15.5f, 8.2f), V(6, 11, 8.8f)], [3.4f, 3.1f, 2.5f], [4.6f, 3.8f, 2.75f], hide, V(0, 0, 1)).On("fore1L").Pair(); s.Loft([V(6, 11.2f, 8.8f), V(6, 7.4f, 8.6f), V(6, 4, 8.9f)], [2.5f, 1.85f, 2], [2.75f, 2.1f, 2.1f], hide, V(0, 0, 1)).On("fore2L").Pair();
        s.Loft([V(5, 21, -11.5f), V(6.2f, 17, -10.5f), V(6.3f, 13.5f, -9.6f)], [3.8f, 3.8f, 2.8f], [6, 5, 3.4f], hide, V(0, 0, 1)).On("hind1L").Pair(); s.Loft([V(6.3f, 14, -9.6f), V(6.1f, 11, -11.8f), V(6, 8, -13.5f)], [2.8f, 2.3f, 1.9f], [3.3f, 2.7f, 2.3f], hide, V(0, 0, 1)).On("hind2L").Pair(); s.Loft([V(6, 8.6f, -13.7f), V(6, 6, -13), V(6, 3.8f, -12.6f)], [1.95f, 1.75f, 2], [2.2f, 1.95f, 2.05f], hide, V(0, 0, 1)).On("hind3L").Pair();
        s.Use("feet", melt: .5f, fine: .24f); foreach (var (z, j) in new[] { (9.2f, "fore3L"), (-12.2f, "hind3L") }) foreach (float k in new[] { -1f, 1 }) { s.Alone(s.Loft([V(6 + k * .85f, 4, z - .2f), V(6 + k * 1.15f, 2.2f, z + .6f), V(6 + k * 1.4f, .25f, z + 1.3f)], [1.1f, 1.35f, 1.5f], [1.5f, 1.9f, 2.3f], hoof, V(0, 0, 1), 2.3f)).On(j).Ends(.12f).Pair(); s.Horn([V(6 + k * .9f, 4, z - 1.9f), V(6 + k * 1.1f, 2.7f, z - 2.5f)], .6f, hoof, .4f).On(j).Pair(); }
        // Straw over the hooves
        foreach (var (z, j) in new[] { (8.9f, "fore3L"), (-12.6f, "hind3L") }) for (int i = 0; i < 9; i++) { float a = i / 9f * MathF.Tau + .2f, c = Noise(V(i * 4.1f, z, 3)); var o = V(MathF.Sin(a), 0, MathF.Cos(a)); var b = V(6, 5.6f + c, z) + o * 1.5f; s.Lock(b, b + o * (1.6f + c * .8f) - Vector3.UnitY * (3.6f + c * 1.6f), 1, Of(hay, i), o + V(0, .3f, 0), .5f, 3).On(j).Tint(Stalks).Pair(); }

        // --- The haystack ---
        s.Use("thatch", melt: 3); s.Loft([V(0, 24, -16.2f), V(0, 23.6f, -11), V(0, 23.4f, -3), V(0, 24.4f, 5), V(0, 26, 11.4f)], [5.6f, 9.4f, 10.3f, 10.7f, 7.8f], [7, 11.8f, 13.2f, 13.8f, 10], thatch, sq: 2.35f).On("root", "spine1", "chest").Comb(0, -1, -.15f); s.Ball(V(0, 34, 4), V(5.6f, 4.4f, 7), thatch).On("chest").Comb(0, -1, -.2f); s.Ball(V(0, 31.4f, -9), V(5.6f, 4, 6), thatch).On("spine1").Comb(0, -1, -.2f);
        s.Loft([V(0, 11, -15), V(0, 12.5f, -4), V(0, 12, 8)], [6.8f, 8, 7.4f], [6, 6, 6], thatch).Carve(1); s.Ball(V(0, 20, 19), V(5.6f, 9, 5.5f), thatch).Carve(1.5f); s.Ball(V(0, 16, -19), V(5, 8, 4.5f), thatch).Carve(1.5f);
        s.Relief(1.1f, p => { float a = MathF.Atan2(p.X, p.Y - 22) * 11, r = Noise(V(a * .5f, p.Z * .55f, p.Y * .09f)); return (r - .45f) * 1.5f; }); s.Tint((ref Spot p) => { float a = MathF.Atan2(p.P.X, p.P.Y - 22) * 11, r = Noise(V(a * .5f, p.P.Z * .55f, p.P.Y * .09f)), c = Noise(V(a * .9f, p.P.Z * .9f, p.P.Y * .12f) + V(3, 9, 1)); p.C *= .72f + .5f * c; p.C = Mix(p.C, 0x3E2A18, .7f * Smooth(.45f, .75f, r)); p.C = Mix(p.C, 0xC2A060, .35f * Smooth(30, 38, p.P.Y)); });
        s.Grow(250, p => p.P.Y < 12 ? .1f : 1, (p, c) =>
        {
            float side = p.P.X > 0 ? 1 : -1, top = Smooth(.3f, .9f, p.N.Y); var run = V(side * (.25f + top), -1, -.10f + .25f * (c - .5f)); run = Vector3.Normalize(run - p.N * Vector3.Dot(run, p.N)); float len = (7 + 4.2f * c) * (1 - .3f * top); string j = top > .35f || p.P.Y > 30 ? "" : p.P.Z > 6.5f ? side > 0 ? "bibL" : "bibR" : p.P.Z > -12 ? side > 0 ? "skirtL" : "skirtR" : ""; int tone = (int)(c * 97);
            for (int k = 0; k < 2; k++) { var x = Vector3.Cross(p.N, run) * ((k - .5f) * 1.3f); var l = s.Lock(p.P + x - p.N * .5f, p.P + x * (1.7f + c) + run * len * (k == 0 ? 1 : .8f) + p.N * (.25f + .75f * c * c + .8f * top), .95f + .5f * c, Of(hay, tone + k), p.N, .9f, 3).Light(-.12f + .16f * top + .1f * c).Tint(Stalks); if (j != "") l.On(j); }
        }, 41);
        // The hem: longer, thinner, darker where the mud gets it
        for (int i = 0; i < 76; i++) { float u = (i % 38 + .4f * Noise(V(i * 1.7f, 2, 2))) / 37.5f, side = i < 38 ? 1 : -1, c = Noise(V(i * 2.7f, 5, 1)), z = Lerp(-15.4f, 12.4f, u), w = 9.9f * MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((z + 1.5f) / 17.5f, 4))) ; var b = V(side * w, 16 + c * 3, z); var o = V(side, 0, (z + 1.5f) * .04f); s.Lock(b, b + o * (1.1f + c) + V(0, -5 - 5.5f * c, (c - .5f) * 3.4f), .75f + .5f * c, Of(hay, i * 3 + (int)(c * 9)), o, .7f, 4).Tip(0x4A3420, .6f, 1).On(z > 6.5f ? side > 0 ? "bibL" : "bibR" : side > 0 ? "skirtL" : "skirtR").Tint(Stalks); }

        // --- Head ---
        s.Use("head", melt: 1.3f, fine: .24f, keep: 1.7f);
        s.Loft([V(0, 27.6f, 15.5f), V(0, 28.2f, 18.6f), V(0, 27.3f, 21.8f), V(0, 25.4f, 25), V(0, 24, 27.8f), V(0, 23.4f, 29.4f)], [3.6f, 4.5f, 3.9f, 3, 3, 2.5f], [3.4f, 4.1f, 3.7f, 2.9f, 2.5f, 1.9f], face, sq: 2.3f).On("head"); s.Ball(V(2.7f, 25.6f, 20.6f), V(1.5f, 2.8f, 3), face).On("head").Comb(0, -.6f, -1).Pair();
        s.Ball(V(1.35f, 23.9f, 29.2f), V(1.75f, 1.65f, 1.3f), pad).On("head").Blend(.5f).Pair(); s.Ball(V(0, 23.4f, 29.5f), V(1.6f, 1.5f, 1.1f), pad).On("head").Blend(.5f); s.Loft([V(0, 22.3f, 30), V(1.4f, 22, 29.2f), V(2.6f, 22.3f, 27.4f)], [.9f, .9f, .5f], [.6f, .55f, .4f], pad).On("head").Blend(.5f).Pair();
        s.Loft([V(1.35f, 24, 30.9f), V(1.95f, 24.2f, 30.2f), V(2.35f, 23.7f, 29.4f)], [.42f, .55f, .3f], [.36f, .42f, .25f], pit).Carve(.25f).Pair(); s.Loft([V(0, 22.9f, 30.7f), V(0, 21.6f, 30.4f)], [.12f, .12f], null, pit).Carve(.2f);
        s.Loft([V(1.9f, 30, 22.6f), V(3.8f, 29.6f, 21.6f), V(4.8f, 28.4f, 19.8f)], [.7f, 1, .6f], [.65f, .9f, .6f], face).On("head").Blend(.9f).Pair(); s.Loft([V(3.2f, 26.5f, 23.4f), V(4, 26.2f, 22), V(4.2f, 26.4f, 20.4f)], [.35f, .5f, .3f], null, face).On("head").Blend(.7f).Pair();
        s.Ball(V(3.9f, 27.9f, 21.8f), V(1.6f, 1.5f, 2), pit).Paint(1, .7f).Pair(); s.Loft([V(0, 30.5f, 23), V(0, 27, 27.4f)], [1, 1.6f], [1, 1], new Coat(Stuff.Skin, 0x6A7892)).Paint(1.6f, .55f);
        foreach (var (y, z) in new[] { (26.6f, 26.6f), (27.5f, 25.5f), (25.8f, 27.7f) }) s.Loft([V(0, y + .35f, z), V(1.4f, y, z - .1f), V(2.4f, y - .8f, z - .5f)], [.16f, .15f, .1f], null, face).Carve(.25f).Pair();
        s.Eye(V(3.38f, 27.75f, 21.9f), 1.15f, V(.82f, .02f, .57f), 0xDCA93A, Pupil.Round, .95f, upper: 27, lower: 24, tilt: 2, joint: "head", glow: .5f, pit: 0x14131C);
        s.Use("jaw", melt: .9f, fine: .24f); s.Loft([V(0, 24.4f, 20), V(0, 22.4f, 24.2f), V(0, 21.3f, 27.8f), V(0, 21.3f, 29)], [2.9f, 2.3f, 1.9f, 1.3f], [2, 1.5f, 1.1f, .8f], face).On("jaw"); s.Ball(V(0, 21.2f, 28.5f), V(1.9f, 1, 1.3f), pad).On("jaw").Blend(.5f);
        s.Use("ears", melt: .5f, fine: .24f); s.Loft([V(3.6f, 28.5f, 18.2f), V(6, 28.1f, 17.9f), V(8.4f, 26.9f, 18), V(10.4f, 25.2f, 18.4f)], [1, 1.9f, 1.75f, .35f], [.9f, .75f, .6f, .25f], face, V(0, .6f, -.8f)).On("earL").Hair(.45f).Comb(1, -.4f, 0).Pair(); s.Loft([V(5, 28, 19), V(7.4f, 27.2f, 18.8f), V(9.6f, 25.8f, 19)], [.6f, 1.1f, .4f], [.5f, .6f, .4f], new Coat(Stuff.Skin, 0x5B4A54), V(0, .6f, -.8f)).Carve(.3f).Pair();
        for (int i = 0; i < 7; i++) { float u = i / 6f, c = Noise(V(i * 3.3f, 8, 8)); var b = V(5.6f + 4.2f * u, 27.5f - 2 * u, 18.3f); s.Lock(b, b + V(.9f * u, -4.4f - 2.4f * c, .5f - c), .75f, Of(hay, i + 1), V(0, .2f, 1), .4f, 3).On("earL").Tint(Stalks).Pair(); }

        // Fringe over the eyes, beard under the jaw, ruff round the neck
        for (int i = 0; i < 21; i++) { float x = (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * .42f, c = Noise(V(i * 5.1f, 1, 4)), m = 1 - MathF.Abs(x) / 5.5f; var b = V(x * .7f, 31.9f - .06f * x * x, 17.6f + (i % 3) * .8f); s.Lock(b, b + V(x * .62f, -2.1f - 1.5f * c - .12f * x * x, 4.6f + 2 * m + c), 1.05f, Of(hay, i * 2), V(x * .1f, 1, .6f), 1.5f, 5).On("head").Light(.04f).Tint(Stalks); }
        for (int i = 0; i < 11; i++) { float x = (i - 5) * .42f, c = Noise(V(i * 2.3f, 6, 4)); var b = V(x, 21.4f, 22.3f + (i % 3) * 1.3f); s.Lock(b, b + V(x * .5f, -4.4f - 2.2f * c, -.6f), .72f, Of(hay, i), V(x, 0, 1), .4f, 3).On("beard").Tint(Stalks); }
        for (int i = 0; i < 26; i++) { float a = (i + .5f) / 26 * MathF.Tau, c = Noise(V(i * 1.9f, 3, 3)); var o = V(MathF.Sin(a), MathF.Cos(a), 0); var b = V(0, 27.4f, 13.2f - (i % 2)) + o * V(5.6f, 6, 0); s.Lock(b, b + o * V(3.4f, 1.6f, 0) + V(0, -5.5f - 3 * c, 1.4f), 1.35f, Of(hay, i * 3 + 1), o + V(0, 0, .5f), .8f, 4).On("neck1").Light(-.05f).Tint(Stalks); }

        // --- Tail ---
        s.Use("tail", melt: .5f); s.Loft([V(0, 27, -17), V(0, 22, -19.3f), V(0, 16, -20.3f), V(0, 12.6f, -20.5f)], [1.2f, .8f, .65f, .6f], null, hide).On("tail1", "tail2", "tail3"); for (int i = 0; i < 9; i++) { float a = i / 9f * MathF.Tau, c = Noise(V(i * 3.9f, 2, 2)); var o = V(MathF.Sin(a), 0, MathF.Cos(a)); var b = V(0, 13.8f, -20.4f) + o * .4f; s.Lock(b, b + o * (.9f + c) + V(0, -6 - 2.4f * c, -.3f), .8f, Of(hay, i), o, .5f, 4).On("tail3").Tint(Stalks); }

        // --- Horns: a burnt stump on either side, and the bolt that stands in it ---
        s.Alone(s.Loft([V(2.2f, 30.3f, 18.4f), V(4.4f, 30.9f, 18.1f), V(6.2f, 31.2f, 18)], [1.75f, 1.55f, 1.25f], null, horn)).On("head").Ends(.15f).Tip(0xC87A2C, .7f, 1).Pair(); Vector3[] z0 = [V(5.2f, 31.1f, 18), V(9.4f, 31.5f, 18), V(8.5f, 35.6f, 18.7f), V(14.6f, 36.6f, 18.9f), V(13.1f, 41.4f, 20.1f), V(17.8f, 44.9f, 21), V(17, 50.5f, 22)];
        float[] r0 = [1.05f, 1.15f, 1, .95f, .75f, .55f, .03f]; s.Bolt(z0, u => r0[(int)MathF.Round(u * 6)], bolt, .85f).On("head").Tint(Hot).Pair(); s.Bolt([V(14.2f, 36.5f, 18.9f), V(17.2f, 35.9f, 18.7f), V(17.6f, 38, 19), V(20, 38.4f, 19.2f)], u => .5f * (1 - u) + .03f, bolt, .85f).On("head").Tint(Hot).Pair(); s.Bolt([V(13.3f, 41.2f, 20), V(11.1f, 43, 20.2f), V(11.9f, 44.8f, 20.5f), V(10.6f, 47, 21)], u => .42f * (1 - u) + .03f, bolt, .85f).On("head").Tint(Hot).Pair(); s.Bolt([V(8.8f, 35, 18.6f), V(6.9f, 36.4f, 18.8f), V(7.2f, 38.6f, 19)], u => .4f * (1 - u) + .03f, bolt, .85f).On("head").Tint(Hot).Pair();

        // --- Poppies ---
        var q = new Random(7); foreach (var (x, y, z, h, r) in new[] { (-1.8f, 37.2f, 4.6f, 4.8f, 1.9f), (.9f, 37.3f, 6.2f, 3, 1.4f), (3.2f, 35.6f, -1, 4, 1.7f), (-1.2f, 34.3f, -9.6f, 4.4f, 1.8f), (1.1f, 34.2f, -8.2f, 2.8f, 1.3f) })
        {
            var b = V(x, y - 1, z); var t = b + V((q.NextSingle() - .5f) * 1.4f, h, .7f); string j = z > 0 ? "chest" : "spine1"; s.Whisker([b, (b + t) / 2 + V(.3f, 0, -.3f), t], .2f, stalk, .7f).On(j); var up = Vector3.Normalize(V((q.NextSingle() - .5f) * .7f, 1, .45f)); var ex = Vector3.Normalize(Vector3.Cross(up, Vector3.UnitZ)); var ez = Vector3.Cross(ex, up);
            for (int i = 0; i < 5; i++) { float a = i * 1.2566f + x; var o = ex * MathF.Cos(a) + ez * MathF.Sin(a); s.Spoon(t, t + o * r * 1.25f + up * r * .55f, r * .95f, poppy, up - o * .6f, -.35f * r, .7f, .66f, .42f, 5, 4).On(j).Light((i % 2 - .5f) * .12f).Tint((ref Spot p) => { p.C = Mix(p.C, 0x1E1014, .9f * Smooth(.34f, .14f, p.U)); p.C *= .85f + .25f * Noise(p.P * 2); }); }
            s.Alone(s.Ball(t + up * .35f, V(.42f, .42f, .42f) * (r / 1.7f), new Coat(Stuff.Moss, 0x2A2A22))).On(j);
        }
        s.Use("ox").Tint((ref Spot p) => { float c = Cloud(p.P, .2f); p.C *= .8f + .36f * c; p.C = Mix(p.C, 0x6B5A48, .55f * Smooth(7, 2.5f, p.P.Y) * Smooth(.3f, .7f, c)); }); s.Use("head").Tint((ref Spot p) => p.C *= .84f + .3f * Cloud(p.P, .35f));
    }
    static Coat Of(Coat c, int i) => c with { Colour = Straw[((i * 7 + i / 3) % 5 + 5) % 5] };
    static void Stalks(ref Spot p) { float q = p.V * 2 - 1; p.C *= .74f + .34f * Smooth(0, .7f, p.U) + .12f * MathF.Abs(q); p.C *= .88f + .24f * Noise(p.P * .6f); }
    static void Hot(ref Spot p) { p.C = Mix(p.C, 0xFFE8A0, .5f * Smooth(.1f, .9f, p.U)); p.C = Mix(p.C, 0xE07A20, .8f * Smooth(.2f, 0, p.U)); }
}
