using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A tardigrade grown to the size of a bear, grey and cratered as the moon it sat out, with the moon's own phases down its flanks.</summary>
public static class Moonlumber
{
    [Kith(48)] public static void Make(Sculpt s)
    {
        s.Near = 11000; var hide = new Coat(Stuff.Skin, 0xA39FA6, 0x474D72, Gloss: -.1f); var head = new Coat(Stuff.Skin, 0xABA5A8, 0x4E5476, Gloss: -.05f); var claw = new Coat(Stuff.Crystal, 0x5FA9BE, 0x3A7E9A, Gloss: .2f, Glow: .10f); var lip = new Coat(Stuff.WetSkin, 0x5A9DB2, 0x3A6E8C); var pit = new Coat(Stuff.Skin, 0x1A1626); var tooth = new Coat(Stuff.Horn, 0xE4DCC6); var lit = new Coat(Stuff.Ember, 0xF2E9C4, Glow: .62f); var dark = new Coat(Stuff.Stone, 0x3A3F5C, 0x2A2E46);

        s.Joint("spine1", "root", 0, 18, -2, Anim.Spine, .6f).Joint("chest", "spine1", 0, 18, 7, Anim.Chest, .7f).Joint("head", "chest", 0, 17.4f, 14, Anim.Skull).Joint("snout", "head", 0, 15.6f, 21.4f, Anim.Feeler, .35f);
        (string N, Vector3 Hip, Vector3 Knee, Vector3 Foot, string On, float R)[] legs = [("a", V(6, 13.4f, 11), V(8.9f, 7.8f, 13), V(9.9f, 1.8f, 14.6f), "chest", 1), ("b", V(6.8f, 13.4f, 2.6f), V(10, 7.8f, 3.1f), V(11.2f, 1.8f, 3.7f), "spine1", 1.05f), ("c", V(6.8f, 13.4f, -6), V(10, 7.8f, -6.9f), V(11.2f, 1.8f, -7.4f), "spine1", 1.03f), ("d", V(5.2f, 13.4f, -14.4f), V(7.5f, 7.9f, -17.6f), V(8.7f, 1.8f, -20), "root", .95f)];
        foreach (var l in legs) s.Joint(l.N + "1L", l.On, l.Hip.X, l.Hip.Y, l.Hip.Z, Anim.Hip).Joint(l.N + "2L", l.N + "1L", l.Knee.X, l.Knee.Y, l.Knee.Z, Anim.Knee).Joint(l.N + "3L", l.N + "2L", l.Foot.X, l.Foot.Y, l.Foot.Z, Anim.Foot);

        // --- Body: a barrel in five swollen rings, each overlapping the next ---
        s.Use("body", melt: 1.5f); (float Z, float Y, float W, float H)[] rings = [(-17.5f, 16.8f, 6.3f, 6.4f), (-12.6f, 18.2f, 8.7f, 9), (-6.4f, 19, 9.9f, 10.1f), (.4f, 19.3f, 10.2f, 10.4f), (7, 18.7f, 9.7f, 9.9f), (12.6f, 17.8f, 8.3f, 8.4f)]; for (int i = 0; i < rings.Length; i++) { var r = rings[i]; string j = i < 2 ? "root" : i < 4 ? "spine1" : "chest"; s.Ball(V(0, r.Y, r.Z), V(r.W, r.H, i == 0 ? 4.4f : 4.9f), hide).On(j).Blend(.9f).Bend(3); } s.Loft([V(0, 17, -17), V(0, 18, -6), V(0, 18.2f, 4), V(0, 17.4f, 13)], [4.6f, 7.9f, 8.3f, 6.6f], null, hide).On("root", "spine1", "chest").Blend(1.2f);
        // --- Legs: short, soft, pushed into themselves like a sleeve ---
        foreach (var l in legs) { var d = Vector3.Normalize(l.Foot - l.Hip); s.Loft([l.Hip - d * .5f, Vector3.Lerp(l.Hip, l.Knee, .55f), l.Knee], [4.2f * l.R, 4.15f * l.R, 3.7f * l.R], null, hide).On(l.N + "1L").Blend(1.4f).Pair(); s.Loft([l.Knee, Vector3.Lerp(l.Knee, l.Foot, .5f), l.Foot], [3.65f * l.R, 3.25f * l.R, 2.5f * l.R], null, hide).On(l.N + "2L").Blend(.6f).Pair(); foreach (var (u, r) in new[] { (.62f, 4.05f), (.98f, 3.95f) }) { var at = Vector3.Lerp(l.Hip, l.Knee, u); s.Ring(at, d, r * l.R - .55f, .75f, .8f, hide).On(l.N + "1L").Blend(.7f).Pair(); } foreach (var (u, r) in new[] { (.42f, 3.55f), (.78f, 3.05f) }) { var at = Vector3.Lerp(l.Knee, l.Foot, u); s.Ring(at, Vector3.Normalize(l.Foot - l.Knee), r * l.R - .5f, .62f, .66f, hide).On(l.N + "2L").Blend(.5f).Pair(); } }

        // --- Head: a hood with small eyes sunk in it, a soft snout, a mouth like an aperture ---
        s.Use("head", melt: 1.3f, fine: .2f, keep: 1.5f); s.Loft([V(0, 17.6f, 11), V(0, 17.9f, 15), V(0, 17.2f, 18.6f), V(0, 16.2f, 21)], [6.4f, 7, 5.8f, 4], [6.2f, 6.6f, 5.4f, 3.9f], head).On("head"); s.Loft([V(0, 16.3f, 20.4f), V(0, 15.6f, 22.8f), V(0, 15.1f, 24.6f)], [3.9f, 3.35f, 3.1f], null, head).On("head", "snout"); foreach (float z in new[] { 22, 23.3f }) s.Ring(V(0, 16.1f - (z - 21) * .31f, z), V(0, -.28f, 1), 3.05f, .42f, .5f, head).On("snout").Blend(.4f);
        s.Loft([V(1.6f, 22.4f, 18.9f), V(3.9f, 21.5f, 19.4f), V(5.4f, 19.4f, 18.9f)], [.7f, 1.05f, .6f], [.6f, .9f, .55f], head).On("head").Blend(1.1f).Pair(); s.Ball(V(4.7f, 18.9f, 19.6f), V(1.5f, 1.3f, 1.4f), new Coat(Stuff.Skin, 0x50546E)).Paint(1, .75f).Pair();
        s.Eye(V(4.15f, 18.9f, 19.25f), 1, V(.72f, .02f, .69f), 0x3E93B4, Pupil.Round, .95f, upper: 30, lower: 24, tilt: -3, joint: "head", glow: .15f, pit: 0x1E1C2C);
        var m = V(0, 14.9f, 25.1f); var ax = Vector3.Normalize(V(0, -.24f, 1)); var mx = Vector3.UnitX; var my = Vector3.Cross(ax, mx); s.Ball(m + ax * .9f, V(2.35f, 2.35f, 2.2f), pit).Carve(.3f); s.Use("lip", melt: .3f, fine: .18f); s.Ring(m, ax, 2.75f, .85f, .95f, lip).On("snout"); for (int i = 0; i < 14; i++) { float a = i * MathF.Tau / 14; var o = mx * MathF.Cos(a) + my * MathF.Sin(a); s.Ball(m + o * 2.85f + ax * .75f, V(.42f, .42f, .5f), lip).Blend(.25f).On("snout").Light(.08f); }
        for (int i = 0; i < 8; i++) { float a = (i + .5f) * MathF.Tau / 8; var o = mx * MathF.Cos(a) + my * MathF.Sin(a); s.Horn([m + o * 2.25f - ax * .5f, m + o * 1.4f + ax * .1f, m + o * .55f - ax * .15f], .42f, tooth).On("snout"); }

        // --- Claws of ice ---
        foreach (var l in legs) { float back = l.N == "d" ? -1 : 1; var f = l.Foot + V(.3f, 0, .5f * back); for (int i = 0; i < 4; i++) { float a = (-.62f + i * .44f) + .12f; var o = V(MathF.Sin(a), 0, MathF.Cos(a) * back); s.Horn([f + o * 1.5f + V(0, .4f, 0), f + o * 3.3f + V(0, .7f, 0), f + o * 4.9f + V(0, -.5f, 0), f + o * 5.7f + V(0, -1.75f, 0)], .92f, claw, .06f).On(l.N + "3L").Tip(0xC4ECF2, .5f, 1).Pair(); } }

        // --- Skin: craters, folds between the rings, fine pores ---
        Func<Vector3, float> land = p => { var (d, c) = Bowls(p * .27f, .5f); var (e, _) = Bowls(p * .62f + V(9, 9, 9), .42f); float bowl(float q) => .55f * (1 - Smooth(.15f, .9f, q)) - .22f * (1 - Smooth(0, .22f, MathF.Abs(q - 1.02f))); float up = Smooth(9, 14, p.Y); return (bowl(d) + bowl(e) * .45f) * (.15f + .85f * up) + .22f * (Noise(p * .8f) - .5f); };
        Painter dust = (ref Spot p) => { var (d, c) = Bowls(p.P * .27f, .5f); float k = Cloud(p.P, .16f); p.C *= .82f + .32f * k; p.C = Mix(p.C, 0x6E6F84, .5f * (1 - Smooth(.3f, 1, d))); p.C = Mix(p.C, 0xD0C8B6, .45f * (1 - Smooth(0, .25f, MathF.Abs(d - 1.08f)))); p.C = Mix(p.C, 0xC7BEA6, .5f * Smooth(.3f, 1, p.N.Y) * Smooth(.4f, .7f, k)); p.C = Mix(p.C, 0x6B6E8A, .45f * Smooth(.62f, .78f, Noise(p.P * .12f + V(3, 1, 7)))); };
        s.Use("body").Relief(.9f, land).Tint(dust); s.Use("head").Relief(.5f, p => p.Z > 20.6f ? 0 : land(p) * .55f).Tint(dust);

        // --- The phases: new at the tail, full at the shoulder ---
        for (int i = 0; i < 6; i++)
        {
            float z = -15.6f + i * 5.15f, lit_ = i / 5f; var b = rings[0]; float w = 0, h = 0, y = 0; for (int k = 0; k < rings.Length - 1; k++) if (z >= rings[k].Z && z <= rings[k + 1].Z) { float t = (z - rings[k].Z) / (rings[k + 1].Z - rings[k].Z); w = Lerp(rings[k].W, rings[k + 1].W, t); h = Lerp(rings[k].H, rings[k + 1].H, t); y = Lerp(rings[k].Y, rings[k + 1].Y, t); } const float a = .62f; var at = V(MathF.Cos(a) * w, y + MathF.Sin(a) * h, z); var n = Vector3.Normalize(V(MathF.Cos(a) / w, MathF.Sin(a) / h, 0)); var x = Vector3.UnitZ; var v2 = Vector3.Cross(n, x); float r = 1.6f + .65f * MathF.Sin(i / 5f * 3.1f * .8f + .3f); string j = i < 2 ? "root" : i < 4 ? "spine1" : "chest"; at -= n * .35f;
            s.Use("moon" + i, melt: .15f, fine: .16f); s.Loft([at - n * .7f, at + n * .30f], [r, r * .97f], null, dark, x).On(j).Ends(.05f).Pair(); s.Ring(at + n * .18f, n, r * 1.06f, .2f, .28f, hide).On(j).Light(-.1f).Pair();
            if (i > 0) s.Sheet((u, v) => { float q = (u - .5f) * MathF.PI, limb = MathF.Cos(q), term = -MathF.Cos(q) * (2 * lit_ - 1); float xx = Lerp(term, limb, v) * .95f, yy = MathF.Sin(q) * .95f; return at + x * (xx * r) + v2 * (yy * r) + n * (.47f + .25f * MathF.Max(0, 1 - (xx * xx + yy * yy))); }, 12, 4, lit).On(j).Tint((ref Spot p) => { p.C *= .82f + .25f * Noise(p.P * 1.3f); }).Pair().Keep = 2.2f;
        }
        s.KeepEyes();
    }
}
