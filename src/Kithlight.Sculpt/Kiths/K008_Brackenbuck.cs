using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A young buck with a bramble for antlers, in flower, and a mantle of bracken over its shoulders. The example of a furred animal on four legs.</summary>
public static class Brackenbuck
{
    [Kith(8)] public static void Make(Sculpt s)
    {
        s.Near = 11000; const uint red = 0x8C5630, back = 0x5E3622, cream = 0xD9BE98; var fur = new Coat(Stuff.ShortFur, red, 0xB98E62, Hair: .42f); var pale = new Coat(Stuff.ShortFur, cream, Hair: .5f); var nose = new Coat(Stuff.WetSkin, 0x1F1719, Gloss: .2f); var hoof = new Coat(Stuff.Horn, 0x2E2422, Gloss: .25f); var bramble = new Coat(Stuff.Bark, 0x6E4E3E, 0x4C352C);
        var fern = new Coat(Stuff.Leaf, 0x4F7F38, 0x3A6634); var leaf = new Coat(Stuff.Leaf, 0x4C8436, null, .15f); var petal = new Coat(Stuff.Petal, 0xF2DCDC); var haw = new Coat(Stuff.Horn, 0xC43A26, null, .5f); var ear = new Coat(Stuff.ShortFur, 0xCDA988, Hair: .35f);

        // --- Joints: pelvis, spine, chest, neck, head; four legs; a tail ---
        s.Joint("spine1", "root", 0, 28.5f, -4, Anim.Spine).Joint("chest", "spine1", 0, 28.5f, 4, Anim.Chest).Joint("neck1", "chest", 0, 30.5f, 9.5f, Anim.Neck).Joint("neck2", "neck1", 0, 38, 14, Anim.Neck).Joint("head", "neck2", 0, 45, 15.6f, Anim.Skull).Joint("jaw", "head", 0, 43.6f, 17.6f, Anim.Jaw, .30f).Joint("earL", "head", 2.5f, 47.8f, 15.6f, Anim.Ear).Joint("tail", "root", 0, 29.4f, -13.6f, Anim.Link);
        s.Joint("fore1L", "chest", 3.2f, 27.6f, 8.4f, Anim.Hip).Joint("fore2L", "fore1L", 3.5f, 20.6f, 6.4f, Anim.Knee).Joint("fore3L", "fore2L", 3.3f, 12, 8.3f, Anim.Foot).Joint("fore4L", "fore3L", 3.3f, 3.9f, 7.5f, Anim.Toe);
        s.Joint("hind1L", "root", 3.1f, 28.2f, -9.6f, Anim.Hip).Joint("hind2L", "hind1L", 4.1f, 20.6f, -6.6f, Anim.Knee).Joint("hind3L", "hind2L", 3.3f, 12.8f, -13.9f, Anim.Foot).Joint("hind4L", "hind3L", 3.3f, 4, -12.2f, Anim.Toe);

        // --- One body: deep in the chest, tucked at the loin, a high round rump ---
        s.Use("trunk", melt: 1.5f);
        s.Loft([V(0, 27.6f, -14), V(0, 28.2f, -11), V(0, 27.6f, -5), V(0, 27, 1.8f), V(0, 27.1f, 7.4f), V(0, 27.8f, 11.2f)], [2.6f, 4.7f, 3.9f, 4.9f, 4.7f, 2.9f], [3, 5.5f, 4.5f, 6.1f, 6.8f, 5], fur, sq: 2.15f).On("root", "spine1", "chest");
        s.Loft([V(0, 28.2f, 7.6f), V(0, 31.5f, 11.2f), V(0, 38, 14.6f), V(0, 45, 15.9f)], [4, 3.6f, 2.75f, 2.5f], [6, 5, 3.6f, 3], fur, V(0, .7f, -.7f)).On("chest", "neck1", "neck2", "head"); s.Ball(V(0, 24.3f, 10.6f), V(2.2f, 3, 2), fur).On("chest").Blend(2);
        // shoulder and upper arm, haunch and thigh: muscle under the skin
        s.Loft([V(2.6f, 32, 6.4f), V(3.4f, 27.4f, 8.2f), V(3.5f, 20.8f, 6.4f)], [1.5f, 2.3f, 1.6f], [2.2f, 3.5f, 2], fur, V(0, 0, 1)).On("chest", "fore1L", "fore2L").Blend(1.3f).Comb(.1f, -1, -.35f).Pair();
        s.Loft([V(2.2f, 31.6f, -9.6f), V(3.3f, 26.6f, -9.4f), V(4, 20.4f, -7.2f)], [1.8f, 2.7f, 1.7f], [3, 4.5f, 2.4f], fur, V(0, 0, 1)).On("root", "hind1L", "hind2L").Blend(1.4f).Comb(.1f, -1, -.35f).Pair();
        // the slender part: bone and sinew, knobs at the joints
        s.Loft([V(3.5f, 21.4f, 6.3f), V(3.45f, 16.5f, 7.2f), V(3.3f, 12, 8.2f)], [1.6f, 1.2f, 1.15f], [2, 1.5f, 1.25f], fur, V(0, 0, 1)).On("fore1L", "fore2L", "fore3L").Blend(.9f).Pair(); s.Ball(V(3.3f, 11.9f, 8.5f), V(1.3f, 1.6f, 1.45f), fur).On("fore2L", "fore3L").Blend(.7f).Pair();
        s.Loft([V(3.3f, 12, 8.1f), V(3.3f, 8, 7.8f), V(3.3f, 3.9f, 7.5f)], [1.1f, .82f, .98f], [1.2f, .95f, 1.1f], fur, V(0, 0, 1)).On("fore2L", "fore3L", "fore4L").Blend(.6f).Pair(); s.Loft([V(3.3f, 4.2f, 7.4f), V(3.35f, 1.9f, 8.7f)], [1.08f, 1], [1.2f, 1.15f], fur, V(0, 0, 1)).On("fore4L").Blend(.5f).Pair();
        s.Loft([V(4.05f, 21, -7), V(3.75f, 16.8f, -10.2f), V(3.35f, 13, -13.6f)], [1.7f, 1.25f, 1.05f], [2.5f, 1.8f, 1.35f], fur, V(0, 0, 1)).On("hind1L", "hind2L", "hind3L").Blend(.9f).Pair(); s.Loft([V(3.35f, 13.9f, -14.5f), V(3.3f, 12, -13.9f)], [.75f, 1.05f], [.8f, 1.3f], fur, V(0, 0, 1)).On("hind2L", "hind3L").Blend(.7f).Pair();
        s.Loft([V(3.3f, 12.8f, -13.7f), V(3.3f, 8.3f, -13), V(3.3f, 4, -12.2f)], [1.05f, .82f, .98f], [1.3f, .98f, 1.12f], fur, V(0, 0, 1)).On("hind2L", "hind3L", "hind4L").Blend(.6f).Pair(); s.Loft([V(3.3f, 4.3f, -12.3f), V(3.35f, 1.9f, -11)], [1.08f, 1], [1.2f, 1.15f], fur, V(0, 0, 1)).On("hind4L").Blend(.5f).Pair();
        // markings: a dark line down the back, pale throat, belly, rump and socks
        s.Tint((ref Spot p) =>
        {
            float x = MathF.Abs(p.P.X), up = Smooth(.35f, .95f, p.N.Y) * Smooth(24, 30, p.P.Y); p.C = Vector3.Lerp(p.C, Rgb(back), .75f * up * (1 - Smooth(1.2f, 4.2f, x))); float throat = Smooth(.15f, .75f, p.N.Z * .8f - p.N.Y * .5f) * Smooth(27, 32, p.P.Y) * (1 - Smooth(1.3f, 3, x)); p.C = Vector3.Lerp(p.C, Rgb(0xD2B188), .75f * throat);
            float rump = (1 - Smooth(2.2f, 3.8f, Vector3.Distance(p.P, V(0, 26.8f, -15.2f)) * .8f)); p.C = Vector3.Lerp(p.C, Rgb(cream), .9f * rump); p.Hair += .5f * rump; float leg = 1 - Smooth(13, 19, p.P.Y); p.C = Vector3.Lerp(p.C, Rgb(0x6B3F28), .55f * leg); float sock = 1 - Smooth(4.6f, 5.8f, p.P.Y + .5f * Noise(p.P * 2)); p.C = Vector3.Lerp(p.C, Rgb(cream), .9f * sock); p.Hair *= 1 - .45f * leg; p.C *= .93f + .16f * Noise(p.P * .45f);
            // a few pale spots left from its first summer
            if (p.P.Y > 25 && p.P.Z is > -13 and < -2) { var (_, id) = Cells(p.P * .42f); float q = Noise(p.P * 1.25f); p.C = Vector3.Lerp(p.C, Rgb(0xD8B88E), .55f * Smooth(.74f, .84f, q) * Smooth(1.5f, 3, x) * (id > .3f ? 1 : 0)); }
        });
        // cloven hooves
        s.Use("hooves", melt: .15f, fine: .16f); foreach (var (z, j) in new[] { (8.6f, "fore4L"), (-11.1f, "hind4L") }) foreach (float k in new[] { -.5f, .5f }) s.Loft([V(3.35f + k * .9f, 2.3f, z - .1f), V(3.35f + k * 1.1f, .95f, z + .6f), V(3.35f + k * .95f, .35f, z + 2)], [.55f, .68f, .3f], [.95f, 1, .35f], hoof, V(0, 1, .3f)).On(j).Ends(.4f).Pair();
        s.Use("tail", melt: .5f).Loft([V(0, 29.6f, -13.2f), V(0, 29.6f, -15.6f), V(0, 27, -17.4f)], [1.1f, 1.5f, .5f], [1, 1.15f, .4f], fur).On("tail").Tip(cream, .1f, .6f); for (int i = -2; i <= 2; i++) s.Lock(V(i * .45f, 29, -15.9f), V(i * .7f, 25.3f + MathF.Abs(i) * .5f, -17.6f), .75f, pale, V(0, .3f, -1), .4f).On("tail");

        // --- Head: long and fine, a straight nose, a soft cheek ---
        s.Use("head", melt: .9f, fine: .2f, keep: 1.7f);
        s.Loft([V(0, 45.3f, 13.9f), V(0, 45.9f, 16.8f), V(0, 45.2f, 20), V(0, 43.7f, 23.8f), V(0, 42.6f, 27.2f), V(0, 42.3f, 28.3f)], [2.1f, 3.3f, 3, 1.85f, 1.5f, 1], [2.3f, 3.35f, 3, 1.95f, 1.45f, .95f], fur, sq: 2.25f).On("head").Comb(0, .05f, -1); s.Ball(V(1.9f, 43.8f, 18.6f), V(1.35f, 1.9f, 2.4f), fur).On("head").Blend(1.1f).Pair();
        s.Loft([V(0, 42.9f, 18), V(0, 41.8f, 22.4f), V(0, 41.3f, 26.8f)], [1.7f, 1.25f, .95f], [1.4f, .95f, .7f], fur).On("jaw").Blend(.25f).Colour(0xC7A27A);
        s.Loft([V(1.5f, 48.1f, 16.8f), V(2.85f, 47.75f, 19.1f), V(2.35f, 46.2f, 22)], [.7f, .8f, .4f], [.55f, .62f, .3f], fur).On("head").Blend(.7f).Pair(); s.Ball(V(0, 42.9f, 28.1f), V(1.25f, .85f, .85f), nose).On("head").Blend(.35f); s.Ball(V(.72f, 42.9f, 28.75f), V(.3f, .24f, .5f), new Coat(Stuff.WetSkin, 0x0A0708), V(0, 25, 20)).Carve(.15f).Pair();
        s.Loft([V(.2f, 41.95f, 28.2f), V(1.15f, 42.1f, 26.8f), V(1.45f, 42.5f, 24.6f)], [.09f, .12f, .05f], null, new Coat(Stuff.Skin, 0x3A211B)).Carve(.12f).Pair();
        s.Tint((ref Spot p) => { float x = MathF.Abs(p.P.X); p.C = Vector3.Lerp(p.C, Rgb(0x6A3E26), .6f * (1 - Smooth(.5f, 1.7f, x)) * Smooth(44.4f, 46, p.P.Y - (22 - p.P.Z) * .35f)); float muzzle = Smooth(24.3f, 26.6f, p.P.Z) * (1 - Smooth(43.1f, 44, p.P.Y)); p.C = Vector3.Lerp(p.C, Rgb(0xE0C8A4), .8f * muzzle); float ring = 1 - Smooth(1.7f, 2.9f, Vector3.Distance(V(x, p.P.Y, p.P.Z), V(3, 46, 20))); p.C = Vector3.Lerp(p.C, Rgb(0xD8BA90), .45f * ring); p.C = Vector3.Lerp(p.C, Rgb(0x1F1719), Smooth(27.5f, 28, p.P.Z) * Smooth(42.1f, 42.5f, p.P.Y)); p.Hair *= .35f + .5f * (1 - Smooth(19, 24, p.P.Z)); });
        s.Eye(V(2.36f, 45.95f, 20.1f), 1.16f, V(.88f, .04f, .47f), 0x6E6A22, Pupil.Bar, 1, 50, 38, 10, "head", .10f, 0x1A1112);
        // ears: furred outside, a pale hollow inside
        s.Use("ears", melt: .3f, fine: .2f, keep: 1.3f); s.Loft([V(2, 47.4f, 15.8f), V(4.6f, 50, 15.1f), V(7.6f, 52.4f, 14.2f), V(10.4f, 54.2f, 13.3f)], [1, 2.1f, 2.05f, .15f], [.9f, .95f, .7f, .12f], fur, V(0, .36f, .94f)).On("earL").Pair(); s.Loft([V(3.4f, 48.9f, 16.5f), V(5, 50.3f, 16.2f), V(7.6f, 52.3f, 15.2f), V(9.5f, 53.5f, 14.3f)], [.6f, 1.45f, 1.4f, .15f], [.6f, 1, .85f, .1f], ear, V(0, .36f, .94f)).Carve(.3f).Pair();
        foreach (var (x, y, l) in new[] { (3.9f, 49.3f, 3.2f), (4.8f, 50, 3.4f), (5.6f, 50.9f, 2.9f) }) s.Lock(V(x, y, 15.7f), V(x + l * .75f, y + l * .62f, 16), .5f, pale, V(-.3f, .3f, 1), .25f).On("earL").Pair();

        // --- The bramble ---
        s.Use("antlers", melt: .5f, fine: .24f, keep: .9f); var tips = new List<(Vector3 At, Vector3 Way)>(); var forks = new List<Vector3>(); Sides(q => { float k = q > 0 ? 1.03f : .95f; Vector3 A(float x, float y, float z) => V(q * x * k, 47.5f + (y - 47.5f) * k, 15.5f + (z - 15.5f) * k); Vector3[][] canes = [[A(1.5f, 47.2f, 16.6f), A(3, 51.8f, 15.5f), A(6.6f, 55.6f, 14.5f), A(8.7f, 60.2f, 16.3f), A(8.1f, 64.9f, 19.2f)], [A(2.5f, 50.6f, 15.8f), A(4, 52.8f, 20), A(5, 56.3f, 22.6f)], [A(6, 55, 14.6f), A(9.9f, 56.6f, 13.9f), A(13.2f, 60, 14.3f)], [A(8.4f, 59.2f, 15.8f), A(5.9f, 61.5f, 13.7f), A(5.2f, 65, 13.1f)], [A(4.6f, 53.8f, 15), A(3.4f, 56.6f, 12.4f), A(3.6f, 59.4f, 11.2f)]]; float[] r = [1.35f, .86f, .9f, .74f, .6f]; for (int i = 0; i < canes.Length; i++) { s.Loft(canes[i], [r[i], r[i] * .82f, r[i] * .6f, r[i] * .3f], null, bramble).On("head").Tip(0x8C6A4E, .5f); tips.Add((canes[i][^1], Vector3.Normalize(canes[i][^1] - canes[i][^2]))); forks.Add(canes[i][canes[i].Length / 2]); } });
        s.Relief(.16f, p => .15f * Smooth(.25f, .8f, MathF.Abs(MathF.Sin(MathF.Atan2(p.X - MathF.Sign(p.X) * 6, p.Z - 15) * 5 + p.Y * .9f + 3 * Noise(p * .5f)))));
        for (int i = 0; i < forks.Count; i++) { var f = forks[i]; float a = i * 2.4f; var d = Vector3.Normalize(V(MathF.Cos(a), .25f, MathF.Sin(a))); s.Horn([f, f + d * 1.0f, f + d * 1.9f + V(0, -.25f, 0)], .32f, bramble, .05f).On("head").Colour(0x9A6A50); }
        for (int i = 0; i < tips.Count; i++)
        {
            var (t, w) = tips[i]; var side = Vector3.Normalize(Vector3.Cross(w, V(.2f, .3f, 1))); void L(Vector3 at, Vector3 d, float l, float wide, uint c) => s.Leaf(at, at + d * l, wide, leaf, Vector3.Normalize(V(0, .7f, .7f)), .5f).On("head").Tint((ref Spot p) => { p.C = Rgb(c) * (.80f + .35f * p.U) * (1 - .25f * (1 - Smooth(.03f, .14f, MathF.Abs(p.V - .5f)))); });
            L(t - w * .2f, Vector3.Normalize(w + side * .2f), 4.1f, 1.35f, 0x5A9438); if (i % 5 != 1) L(t - w * 2, Vector3.Normalize(w * .5f - side), 3.4f, 1.15f, 0x3E7433); if (i % 2 == 0) L(t - w * 3.4f, Vector3.Normalize(w * .3f + side + V(0, 0, .5f)), 3.2f, 1.05f, 0x4C8436);
        }
        // five in flower, three in berry
        foreach (var (i, r) in new[] { (0, 2.5f), (2, 2.2f), (6, 2.2f), (8, 2.4f), (5, 2) })
        {
            var c = forks[i] + Vector3.Normalize(V(forks[i].X * .12f, .25f, .9f)) * 1.15f; var o = Vector3.Normalize(V(forks[i].X * .06f, .25f, .9f)); var a = Vector3.Normalize(Vector3.Cross(o, V(.3f, 1, .2f))); var b = Vector3.Cross(o, a); for (int j = 0; j < 5; j++) { var d = a * MathF.Cos(j * 1.2566f + i) + b * MathF.Sin(j * 1.2566f + i); s.Petal(c, c + d * r + o * r * .30f, r * .50f, petal, o, -.18f).On("head").Tint((ref Spot p) => p.C = Vector3.Lerp(Rgb(0xE59DAE), Rgb(0xFAEEEA), Smooth(.05f, .6f, p.U))); }
            s.Ball(c + o * .25f, V(.42f, .42f, .35f), new Coat(Stuff.Petal, 0xC9A038)).On("head"); s.Alone(s.Ball(c + o * .3f, .45f, new Coat(Stuff.Petal, 0xD8AE3C))).On("head");
        }
        foreach (int i in new[] { 1, 7, 3 }) foreach (var (dx, dy) in new[] { (-.5f, -1.2f), (.6f, -1.5f) }) { var c = forks[i] + V(dx, dy, .5f); s.Alone(s.Ball(c, .78f, haw)).On("head"); s.Whisker([forks[i], c], .1f, bramble).On("head"); }

        // --- Bracken over the back: fronds that hang like a saddle cloth, and a bib ---
        void Frond(Vector3 a, Vector3 m, Vector3 e, float w, Vector3 face, uint c, string joint)
        {
            const int teeth = 9; var o0 = Vector3.Normalize(face); s.Sheet((u, v) => { float n = 1 - u; var p = a * n * n + m * 2 * u * n + e * u * u; var d = Vector3.Normalize((m - a) * 2 * n + (e - m) * 2 * u); var o = Vector3.Normalize(o0 - d * Vector3.Dot(o0, d)); var side = Vector3.Cross(o, d); int i = (int)MathF.Round(u * teeth * 2); float wide = w * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * (u * .93f + .05f))), .7f) * (i % 2 == 1 ? 1 : .52f), x = v * 2 - 1; return p + side * x * wide - d * MathF.Abs(x) * wide * -.35f - o * .22f * wide * x * x; }, teeth * 2, 2, fern).On(joint).Tint((ref Spot p) => { float rib = 1 - Smooth(.02f, .18f, MathF.Abs(p.V - .5f)); p.C = Vector3.Lerp(Rgb(c), Rgb(0x9DB452), .30f * p.U + .25f * rib) * (.86f + .2f * p.U); });
        }
        uint[] green = [0x46763A, 0x568B3C, 0x3A6634, 0x639544]; (float Z, string J)[] rows = [(10, "chest"), (7.2f, "chest"), (4.4f, "chest"), (1.4f, "chest"), (-1.8f, "spine1"), (-5, "spine1"), (-8, "root")];
        for (int i = 0; i < rows.Length; i++) { var (z, j) = rows[i]; float top = z > 8 ? 34.2f : z > 5 ? 33.6f : 32.4f + .1f * MathF.Max(0, -z), len = 1 - .035f * i; foreach (float q in new[] { 1f, -1 }) { float odd = ((i * 7 + (q > 0 ? 0 : 3)) % 5 - 2) * .22f; Frond(V(q * .3f, top + .2f, z), V(q * (5.6f + .2f * odd), top + .9f, z - 1.1f + odd), V(q * (6.2f - .1f * i), top - 7.6f * len + odd, z - 2.6f + odd), 2.15f - .07f * i, V(q * .8f, .6f, .05f), green[(i + (q > 0 ? 0 : 2)) % 4], j); if (i is > 0 and < 6) Frond(V(q * .3f, top + .35f, z + 1.4f), V(q * 4.2f, top + 1.3f, z + .4f), V(q * 5.4f, top - 3.9f * len, z - .6f), 1.65f, V(q * .6f, .8f, .05f), green[(i + 1) % 4], j); } }
        foreach (var (x, l, c) in new[] { (0f, 9.5f, 1), (-2f, 8, 0), (2f, 8, 2), (-3.4f, 7, 3), (3.4f, 7, 0) }) Frond(V(x, 35 - MathF.Abs(x) * .3f, 14.3f - MathF.Abs(x) * .75f), V(x * 1.35f, 33, 17 - MathF.Abs(x) * .8f), V(x * 1.25f, 35 - l - MathF.Abs(x) * .4f, 15.6f - MathF.Abs(x) * .8f), 1.95f, V(x * .25f, .1f, 1), green[c], "neck1");
    }
}
