using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A young chameleon the colour of dusk, with prisms coming through along its spine and two eyes that never agree.</summary>
public static class Peerling
{
    [Kith(43)] public static void Make(Sculpt s)
    {
        s.Near = 11000; var skin = new Coat(Stuff.Skin, 0x75659A, 0x857B90, Gloss: .22f); var fine = new Coat(Stuff.Skin, 0x7D6DA2, 0x90869A, Gloss: .22f); var belly = new Coat(Stuff.Skin, 0xAFA69C, 0x8E8580); var teal = new Coat(Stuff.Skin, 0x3A8E92, 0x2C6C76, Gloss: .1f); var pit = new Coat(Stuff.Skin, 0x1A1424); var claw = new Coat(Stuff.Horn, 0xB3A68E, 0x6E6456);

        s.Joint("spine1", "root", 0, 10.5f, -3, Anim.Spine).Joint("chest", "spine1", 0, 11, 2, Anim.Chest).Joint("neck1", "chest", 0, 11.8f, 5.4f, Anim.Neck).Joint("head", "neck1", 0, 13, 7, Anim.Skull).Joint("jaw", "head", 0, 12, 8.4f, Anim.Jaw, .5f);
        s.Joint("fore1L", "chest", 2.4f, 9.2f, 4.2f, Anim.Hip).Joint("fore2L", "fore1L", 5.3f, 6.4f, 3.7f, Anim.Knee).Joint("fore3L", "fore2L", 4.9f, 1.9f, 6, Anim.Foot); s.Joint("hind1L", "root", 2.2f, 9, -6.2f, Anim.Hip).Joint("hind2L", "hind1L", 5.2f, 6.6f, -4.4f, Anim.Knee).Joint("hind3L", "hind2L", 4.7f, 1.9f, -7, Anim.Foot);
        Vector3 Curl(float deg) { float u = (deg + 35) / 560, r = Lerp(5.1f, .95f, MathF.Pow(u, .8f)), a = deg * MathF.PI / 180; return V(.9f * u, 9.4f + r * MathF.Sin(a), -14.6f + r * MathF.Cos(a) + 1.1f * u); }
        s.Chain("tail", "root", Anim.Link, [V(0, 9.4f, -8.6f), Curl(40), Curl(120), Curl(200), Curl(300), Curl(410)], .5f);

        // --- Body: narrow and high, like a leaf on edge ---
        s.Use("trunk", melt: 1.3f); s.Loft([V(0, 9.1f, -9.4f), V(0, 9.9f, -6.6f), V(0, 10.9f, -2.6f), V(0, 11.1f, 1.6f), V(0, 11.3f, 4.8f), V(0, 12.2f, 7)], [1.5f, 2.3f, 2.9f, 2.9f, 2.5f, 2.4f], [1.7f, 3.3f, 4.7f, 4.5f, 3.5f, 2.9f], skin).On("root", "spine1", "chest", "neck1");
        s.Loft([V(0, 9.4f, -7), .. Enumerable.Range(0, 14).Select(i => Curl(12 + 39 * i))], [1.75f, 1.62f, 1.45f, 1.25f, 1.05f, .85f, .66f, .5f, .34f], null, skin, V(1, 0, 0)).On("tail1", "tail2", "tail3", "tail4", "tail5", "tail6").Blend(1).Ends(1).Bend(1);
        s.Loft([V(1.6f, 10, 4.2f), V(3.6f, 8.6f, 4), V(5.3f, 6.4f, 3.7f)], [1.5f, 1.35f, 1], null, skin).On("fore1L").Blend(1.4f).Pair(); s.Loft([V(5.3f, 6.5f, 3.7f), V(5.2f, 4.2f, 4.9f), V(4.9f, 2, 6)], [1.08f, 1.02f, .72f], null, skin).On("fore2L").Blend(.5f).Pair();
        s.Loft([V(1.4f, 9.8f, -6.4f), V(3.5f, 8.8f, -5.2f), V(5.2f, 6.6f, -4.4f)], [1.7f, 1.55f, 1.1f], null, skin).On("hind1L").Blend(1.4f).Pair(); s.Loft([V(5.2f, 6.7f, -4.4f), V(5.1f, 4.3f, -5.8f), V(4.7f, 2, -7)], [1.15f, 1.08f, .74f], null, skin).On("hind2L").Blend(.5f).Pair();
        for (int i = 0; i < 5; i++) { float z = -5 + i * 1.9f; s.Loft([V(1.9f, 13.4f, z + .3f), V(2.9f, 11.2f, z), V(2.4f, 8.6f, z - .6f)], [.28f, .34f, .2f], null, skin).On(i < 2 ? "root" : i < 4 ? "spine1" : "chest").Blend(.9f).Pair(); } // ribs, just felt
        // --- Hands like tongs: two toes one way, two or three the other ---
        s.Use("hands", melt: .35f, fine: .09f); foreach (var (x, z, j, d) in new[] { (4.9f, 6f, "fore3L", 1f), (4.7f, -7f, "hind3L", 1f) })
        {
            s.Loft([V(x, 3, z - .45f * d), V(x, 1.9f, z), V(x, 1.05f, z + .3f)], [.72f, .86f, .8f], null, teal, V(0, 0, 1)).On(j).Pair(); foreach (var (dx, dz, n) in new[] { (.84f, .54f, 2), (-.42f, .9f, 3) }) for (int i = 0; i < n; i++) { float q = (i - (n - 1) / 2f) * .62f; var o = V(dx, 0, dz); var side = V(-dz, 0, dx); var b = V(x, 1.1f, z + .2f) + side * q * .7f; var e = b + o * 1.9f + side * q * .35f; s.Loft([b, b + o * 1.1f + V(0, .12f, 0), V(e.X, .42f, e.Z)], [.5f, .46f, .36f], null, teal).Blend(.2f).On(j).Pair(); s.Horn([V(e.X, .5f, e.Z), e + o * .4f + V(0, -.5f, 0), V(e.X + o.X * .75f, .08f, e.Z + o.Z * .75f)], .2f, claw).On(j).Pair(); }
        }

        // --- Head: a helmet with a raised ridge, a wide flat mouth, eyes on turrets ---
        s.Use("head", melt: .9f, fine: .11f, keep: 1.6f); s.Loft([V(0, 13.1f, 5.2f), V(0, 14.3f, 7.4f), V(0, 14.7f, 10.2f), V(0, 14.2f, 13.2f), V(0, 13.7f, 15.6f), V(0, 13.5f, 16.4f)], [2.5f, 3.4f, 3.3f, 2.65f, 2.1f, 1.5f], [2.7f, 3, 2.6f, 2.05f, 1.5f, 1.05f], fine, sq: 2.2f).On("head");
        s.Loft([V(0, 16.2f, 11.5f), V(0, 17.3f, 7.8f), V(0, 17.6f, 4.6f), V(0, 16.7f, 3.1f)], [.5f, .8f, .7f, .25f], [.9f, 1.3f, 1.3f, .4f], fine).On("head").Blend(1.1f); s.Loft([V(1, 14.9f, 15.6f), V(2.1f, 16.1f, 12.6f), V(2.6f, 16.7f, 9), V(1.5f, 17, 5), V(.3f, 17.2f, 3.4f)], [.3f, .42f, .5f, .45f, .25f], null, fine).On("head").Blend(.7f).Light(.06f).Pair();
        s.Loft([V(1.6f, 13, 7.3f), V(3, 12.8f, 9.2f), V(2.9f, 12.9f, 12.2f), V(1.9f, 13, 15), V(0, 13, 16.6f)], [.4f, .45f, .42f, .36f, .34f], [.35f, .4f, .36f, .32f, .3f], fine).On("head").Blend(.35f).Pair(); s.Ball(V(.72f, 14.35f, 16.2f), V(.2f, .17f, .32f), pit).Carve(.1f).Pair();
        var eL = V(3.55f, 14.9f, 10); var lookL = Vector3.Normalize(V(.72f, -.06f, .69f)); var eR = V(-3.55f, 15, 9.8f); var lookR = Vector3.Normalize(V(-.80f, .46f, .38f));
        foreach (var (e, l) in new[] { (eL, lookL), (eR, lookR) }) { s.Ball(e - l * .6f, V(2, 2, 2), fine).On("head").Blend(.7f); s.Loft([e - l * .2f, e + l * .75f, e + l * 1.5f], [1.95f, 1.6f, 1.16f], null, fine, V(0, 1, .01f)).On("head").Blend(.3f).Ends(.35f); for (int i = 0; i < 3; i++) s.Loft(Enumerable.Range(0, 13).Select(k => { float a = k / 12f * MathF.Tau; var x = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, l)); var y = Vector3.Cross(l, x); return e + l * (.25f + .45f * i) + (x * MathF.Cos(a) + y * MathF.Sin(a)) * (1.95f - .25f * i); }).ToArray(), [.14f, .14f], null, fine).On("head").Blend(.2f); }
        s.Eye(eL + lookL * .95f, .95f, lookL, 0xD9932E, Pupil.Round, .78f, upper: 30, lower: 30, joint: "head", glow: .25f, pit: 0x1A1424, pair: false, name: "a"); s.Eye(eR + lookR * .95f, .95f, lookR, 0xD9932E, Pupil.Round, .78f, upper: 30, lower: 30, joint: "head", glow: .25f, pit: 0x1A1424, pair: false, name: "b");
        // jaw and throat
        s.Use("jaw", melt: .8f, fine: .11f); s.Loft([V(0, 11.6f, 6.6f), V(0, 11.8f, 9.6f), V(0, 12.3f, 12.8f), V(0, 12.65f, 15.2f), V(0, 12.7f, 16.3f)], [2.3f, 2.85f, 2.55f, 1.95f, 1.2f], [1.5f, 1.2f, .85f, .6f, .4f], belly, sq: 2.3f).On("jaw"); s.Ball(V(0, 11, 8.2f), V(1.5f, 1.6f, 2.8f), belly).On("jaw");
        s.Use("gums").Loft([V(0, 12.9f, 8), V(0, 13, 12), V(0, 13.1f, 15.6f)], [2.6f, 2.3f, 1.2f], [.5f, .45f, .35f], pit).On("head");

        // Granules, and folds round the joints
        s.Use("trunk").Relief(.10f, p => { var c = Cells(p * 1.35f); return .085f * (1 - Smooth(.05f, .45f, c.Edge)); }); s.Use("head").Relief(.10f, p => { var c = Cells(p * 1.5f); return .06f * (1 - Smooth(.05f, .45f, c.Edge)); });
        // --- Paint ---
        Painter dusk = (ref Spot p) => { float w = p.P.Z + 1.4f * Noise(V(p.P.Y * .35f, p.P.Z * .2f, 3)) * 2, band = Smooth(.38f, .6f, MathF.Abs(MathF.IEEERemainder(w * .27f, 1)) * 2), c = Cloud(p.P, .5f), side = Smooth(6.6f, 9.5f, p.P.Y); bool tail = p.P.Z < -9.3f; if (tail) { var d = p.P - V(0, 9.4f, -14.6f); float a = MathF.Atan2(d.Y, d.Z) * 2.55f; band = Smooth(.35f, .6f, MathF.Abs(MathF.IEEERemainder(a * .32f, 1)) * 2); side = 1; } p.C = Mix(p.C, 0x382D5E, band * side * .92f); p.C *= .84f + .30f * c; p.C = Mix(p.C, 0x3F8E94, .6f * Smooth(.66f, .84f, Noise(p.P * .8f)) * side * (1 - band)); if (!tail) p.C = Mix(p.C, 0xB2A898, .85f * Smooth(8.4f, 6.6f, p.P.Y) * Smooth(3, 1.4f, MathF.Abs(p.P.X))); p.C = Mix(p.C, 0x2F7F88, .85f * Smooth(4.6f, 2.8f, p.P.Y) * (tail ? 0 : 1)); };
        s.Use("trunk").Tint(dusk); s.Use("head").Tint((ref Spot p) => { float c = Cloud(p.P, .55f); p.C *= .84f + .30f * c; var q = p.P; foreach (var (e, l) in new[] { (eL, lookL), (eR, lookR) }) { float along = Vector3.Dot(q - e, l), off = (q - e - l * along).Length(); if (off < 2.2f && along > -.1f) { p.C = Mix(p.C, 0x3A9BA0, .85f * Smooth(.0f, .3f, along) * Smooth(1.15f, .75f, along)); p.C = Mix(p.C, 0x3B2F5C, .7f * Smooth(.95f, 1.35f, along)); } } float line = MathF.Abs(q.Y - 14.6f - (q.Z - 10) * -.10f); if (q.Z > 11.4f) p.C = Mix(p.C, 0x463A6C, .6f * Smooth(.8f, .2f, line)); p.C = Mix(p.C, 0x463A6C, .55f * Smooth(6.5f, 4, q.Z)); });
        s.Use("hands").Tint((ref Spot p) => p.C *= .8f + .36f * Cloud(p.P, .9f)); s.Use("jaw").Tint((ref Spot p) => { p.C *= .86f + .25f * Cloud(p.P, .6f); p.C = Mix(p.C, 0x8A7FA0, .5f * Smooth(9, 6.5f, p.P.Z)); });

        // --- Prisms: each face breaks the light another way ---
        uint[] hue = [0x6FE0E0, 0xF0B04A, 0xD8688A, 0x86C8F0, 0x6FE0E0]; foreach (var (y, z, h, w, lean, j) in new[] { (14.9f, 4, 2.6f, .75f, .1f, "chest"), (15.3f, 1.4f, 4.4f, 1.05f, -.12f, "chest"), (15.1f, -.3f, 3, .8f, -.3f, "spine1"), (14.5f, -2.6f, 3.3f, .85f, -.35f, "spine1"), (13.2f, -5, 2.2f, .7f, -.5f, "root"), (12, -7.1f, 1.5f, .5f, -.6f, "root") })
        {
            int k = (int)(z * 3.3f + 40); var b = V(.15f * ((k % 3) - 1), y - .9f, z); var d = Vector3.Normalize(V(.12f * ((k % 3) - 1), 1, lean)); void Face(ref Spot p) { var n = p.N; uint c = n.Z > .45f ? hue[1] : n.Z < -.45f ? hue[2] : n.X > 0 ? hue[0] : hue[3]; p.C = Mix(p.C, c, .85f); p.C *= .75f + .5f * p.U; }
            s.Crystal(b, b + d * (h + .9f), w, new Coat(Stuff.Crystal, 0x8ED6DA, Glow: .42f), 6, .62f, .75f).On(j).Tint(Face); s.Crystal(b + V(.3f, 0, -.5f), b + V(.75f, h * .5f + .8f, -.9f), w * .5f, new Coat(Stuff.Crystal, 0x8ED6DA, Glow: .42f), 5, .6f).On(j).Tint(Face); s.Crystal(b + V(-.3f, 0, .5f), b + V(-.8f, h * .42f + .8f, .8f), w * .45f, new Coat(Stuff.Crystal, 0x8ED6DA, Glow: .42f), 5, .6f).On(j).Tint(Face);
        }
    }
}
