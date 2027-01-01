using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A thunderhead with a face: a broad anvil for a hat, a beard of icicles, one hand raised in greeting, standing on its own lightning.</summary>
public static class Hailfellow
{
    [Kith(51)] public static void Make(Sculpt s)
    {
        s.Hover = 4; s.Wear = 1.5f; var heap = new Coat(Stuff.Petal, 0xB4BEC8, 0x56637F); var scud = new Coat(Stuff.Petal, 0x5C6880, 0x343F5A); var gloom = new Coat(Stuff.Petal, 0x2C3650, 0x1A2136); var pit = new Coat(Stuff.Skin, 0x0E1220); var ice = new Coat(Stuff.Crystal, 0x9CCAD6, 0x6FA6C0, Gloss: .3f, Glow: .08f); var hail = new Coat(Stuff.Crystal, 0xA6D8E2, Glow: .12f); var bolt = new Coat(Stuff.Ember, 0xFFC552, Glow: 1);

        s.Joint("spine1", "root", 0, 24, 0, Anim.Spine).Joint("chest", "spine1", 0, 34, 1, Anim.Chest).Joint("head", "chest", 0, 42, 4, Anim.Skull).Joint("hat", "head", 0, 48, 6, Anim.Hang, .25f).Joint("beard", "head", 0, 38.4f, 13, Anim.Hang, .5f);
        s.Joint("arm1L", "chest", 13.5f, 39, 1, Anim.Arm).Joint("arm2L", "arm1L", 23.4f, 35.5f, 3.4f, Anim.Elbow).Joint("arm3L", "arm2L", 27, 46, 8, Anim.Hand).Chain("bolt", "root", Anim.Link, [V(0, 13.4f, .4f), V(0, 8.6f, .6f), V(0, 4, .8f)], .5f).Joint("hail1", "root", 0, 22, 0, Anim.Fin, .5f).Joint("hail2", "root", 0, 18, 0, Anim.Fin, .7f, .4f);

        // Clouds do not have a skin, they boil: big heads, smaller heads on them, and creases between.
        static float Boil(Vector3 p, float big, float deep) { var w = p + new Vector3(Noise(p * big * .8f), Noise(p * big * .8f + V(9, 1, 4)), Noise(p * big * .8f + V(3, 8, 2))) * (.5f / big); return deep * (1.15f - Puffs(w * big) - .30f * Puffs(w * big * 2.4f + V(4, 7, 2), .2f)); }
        static float Crease(Vector3 p, float big) { var w = p + new Vector3(Noise(p * big * .8f), Noise(p * big * .8f + V(9, 1, 4)), Noise(p * big * .8f + V(3, 8, 2))) * (.5f / big); return Smooth(.42f, .78f, Puffs(w * big)) * (.75f + .25f * Smooth(.4f, .75f, Puffs(w * big * 2.4f + V(4, 7, 2), .2f))); }
        Painter Sky(float floor, float top, float big) => (ref Spot p) => { float k = Crease(p.P, big), lift = Smooth(floor, top, p.P.Y) , up = Smooth(-.5f, .8f, p.N.Y); p.C = Vector3.Lerp(Rgb(0x343F5C), p.C, .30f + .70f * lift); p.C = Mix(p.C, 0xF1F3F2, .70f * up * lift); p.C = Mix(p.C, 0x5B6884, .50f * (1 - k) * (1 - .25f * lift)); p.C = Mix(p.C, 0xE0D2BE, .10f * Smooth(.3f, .9f, p.N.Z) * lift); p.C *= .92f + .16f * Noise(p.P * .3f); };

        // --- Body: a funnel of storm that swells into shoulders ---
        s.Use("funnel", melt: 3); s.Loft([V(0, 12.4f, .3f), V(.5f, 15.6f, .4f), V(0, 20.4f, .8f), V(0, 26, 1.2f), V(0, 31, 1.4f)], [1.8f, 4.8f, 8.6f, 12, 12.6f], [1.7f, 4.3f, 7.6f, 10.4f, 10.6f], gloom, V(0, 0, 1)).On("root", "spine1"); s.Relief(2.2f, p => { float a = MathF.Atan2(p.X, p.Z), t = a * .95f + p.Y * .16f; return -.9f * Smooth(.25f, .9f, MathF.Abs(MathF.IEEERemainder(t, 1)) * 2) + .5f + Boil(p, .16f, .8f); }); s.Tint((ref Spot p) => { float a = MathF.Atan2(p.P.X, p.P.Z), t = MathF.Abs(MathF.IEEERemainder(a * .95f + p.P.Y * .16f, 1)) * 2; p.C *= .74f + .5f * Smooth(.3f, 1, t); p.C = Mix(p.C, 0x4A5878, .45f * Smooth(19, 29, p.P.Y)); p.C = Mix(p.C, 0x9A7A4C, .35f * Smooth(17, 12.5f, p.P.Y)); });
        s.Use("skirt", melt: 3.4f); for (int i = 0; i < 11; i++) { float a = i * MathF.Tau / 11 + .2f, c = Noise(V(i * 3.1f, 2, 6)); s.Ball(V(MathF.Sin(a) * 10.6f, 27 + 2.6f * c, 1.2f + MathF.Cos(a) * 9), V(4.6f + 1.4f * c, 3.5f + 1.2f * c, 4.3f + c), scud).On("spine1"); } s.Relief(3, p => Boil(p, .18f, 2)); s.Tint(Sky(18, 44, .18f));
        s.Use("heap", melt: 4.5f); s.Ball(V(0, 35.6f, .6f), V(13.6f, 9, 10), heap).On("chest"); s.Ball(V(0, 39.4f, -2.4f), V(11, 6.4f, 7.6f), heap).On("chest"); foreach (float k in new[] { 1f, -1 }) { string d = k > 0 ? "L" : "R"; s.Ball(V(k * 13.4f, 39.2f, .8f), V(6.6f, 5.8f, 6.3f), heap).On("chest", "arm1" + d).Blend(3.5f); s.Ball(V(k * 8, 33, 6.8f), V(6, 4.9f, 4.6f), heap).On("chest"); } s.Ball(V(0, 32.4f, 5.6f), V(5, 4.4f, 4.2f), heap).On("chest"); s.Ball(V(0, 34, -8.4f), V(7.6f, 6, 4.4f), heap).On("chest"); s.Relief(3.4f, p => Boil(p, .155f, 2.5f)); s.Tint(Sky(25, 40, .155f));

        // --- Head: grown out of the cloud, brows like two small squalls ---
        s.Use("head", melt: 2.2f, fine: .34f, keep: 1.5f); s.Loft([V(0, 42, 0), V(0, 42.8f, 4.6f), V(0, 42.4f, 9.6f), V(0, 41.4f, 13)], [6.4f, 7.9f, 7.3f, 4.9f], [5.4f, 6.5f, 6.2f, 4.3f], heap).On("head"); s.Ball(V(0, 41, 14.2f), V(1.7f, 1.6f, 2), heap).On("head").Blend(1.2f);
        s.Ball(V(3.5f, 42, 14.3f), V(2.9f, 1.7f, 2.4f), pit).Carve(.9f).Pair(); foreach (var (x, y, z, r) in new[] { (1.7f, 43.9f, 14.6f, 1.5f), (3.9f, 44.8f, 14, 1.9f), (6.2f, 45.5f, 12.2f, 1.75f) }) s.Ball(V(x, y, z), V(r * 1.2f, r * .8f, r), heap).On("head").Blend(.9f).Light(.05f).Pair(); foreach (var (x, y, z, r) in new[] { (1.5f, 38.8f, 14.7f, 1.9f), (4, 38.9f, 13.9f, 2.1f), (6.5f, 39.9f, 12.2f, 1.9f), (8.3f, 41.2f, 9.8f, 1.6f) }) s.Ball(V(x, y, z), V(r * 1.15f, r * .9f, r), heap).On("head").Blend(.9f).Light(.06f).Pair();
        s.Relief(1, p => MathF.Abs(p.X) < 6.8f && p.Z > 12 && p.Y > 40.6f && p.Y < 43.4f ? 0 : Boil(p, .26f, .95f)); s.Tint(Sky(33, 46, .26f)); s.Ball(V(3.6f, 41.9f, 13.6f), V(2.5f, 1.5f, 2.2f), pit).Paint(1.2f, .9f).Pair();
        s.Eye(V(3.35f, 41.95f, 11.9f), 1.75f, V(.22f, -.04f, .97f), 0xD6F4FF, Pupil.None, 1, upper: 17, lower: 19, tilt: 15, joint: "head", glow: .95f, pit: 0x0C1020);

        // --- The anvil it wears for a hat ---
        s.Use("anvil", melt: 4); s.Loft([V(0, 44.9f, 6), V(0, 47.5f, 6.4f), V(0, 50.1f, 6.8f), V(0, 52.1f, 7)], [6.6f, 8.8f, 15, 14], [5.6f, 7.4f, 11.6f, 11], heap, V(0, 0, 1)).On("head", "hat").Ends(.35f); for (int i = 0; i < 17; i++) { float a = i * MathF.Tau / 17, c = Noise(V(i * 2.7f, 9, 1)); s.Ball(V(MathF.Sin(a) * (15 + 1.2f * c), 50.7f + 1.3f * c, 7 + MathF.Cos(a) * (11.4f + c)), V(3.4f + 1.3f * c, 1.7f + .8f * c, 3 + 1.1f * c), heap).On("hat"); } s.Ball(V(-2.6f, 53.5f, 6.4f), V(8.8f, 3.2f, 6.4f), heap).On("hat"); s.Ball(V(-4.4f, 55.5f, 5.4f), V(4.6f, 2.3f, 3.8f), heap).On("hat"); s.Ball(V(4.4f, 53.5f, 9), V(5, 2.2f, 4), heap).On("hat"); s.Relief(2.8f, p => Boil(p, .16f, 1.9f)); s.Tint(Sky(43, 50, .16f)); s.Tint((ref Spot p) => p.C = Mix(p.C, 0x4A5674, .6f * Smooth(.1f, -.7f, p.N.Y)));

        // --- Icicles: a moustache frozen stiff ---
        foreach (var (x, len, r) in new[] { (0f, 16f, 1.75f), (2.1f, 11.5f, 1.25f), (-2, 13, 1.35f), (3.9f, 13.6f, 1.4f), (-4.1f, 10.4f, 1.3f), (5.7f, 8.4f, 1.05f), (-5.9f, 9.2f, 1.1f), (7.2f, 5, .8f), (-7.3f, 4.6f, .8f) }) { float z = 14.1f - .055f * x * x; s.Alone(s.Loft([V(x, 39, z - .6f), V(x * 1.01f, 38 - len * .22f, z), V(x * .98f, 38 - len * .42f, z - .1f), V(x * .97f, 38 - len * .7f, z - .5f), V(x * .93f, 38 - len, z - 1.3f)], [r * .9f, r, r * .74f, r * .42f, .05f], null, ice)).On("beard").Tip(0xD4F2F4, .55f, 1); }

        // --- Arms: ropes of rain cloud; white cuffs, broad hands ---
        Vector3[] sh = [V(13.6f, 39, 1), V(-13.6f, 38.6f, 1)], el = [V(23.4f, 35.5f, 3.4f), V(-22, 30, 3)], wr = [V(27, 46, 8), V(-23.4f, 19.4f, 9.4f)];
        // the joints above are laid out for both sides alike; the right arm hangs, so its own are set where it really bends
        foreach (var (n, at) in new[] { ("arm1R", sh[1]), ("arm2R", el[1]), ("arm3R", wr[1]) }) s.Limbs.Find(l => l.Name == n)!.At = at;
        for (int h = 0; h < 2; h++)
        {
            string d = h == 0 ? "L" : "R"; var s0 = sh[h]; var e0 = el[h]; float k = h == 0 ? 1 : -1; var up = Vector3.Normalize(wr[h] - el[h]); s.Use("arm" + d, melt: 1.6f); var mid = (sh[h] + el[h]) / 2 + V(k * .6f, h == 0 ? -1.2f : .8f, 0); s.Loft([sh[h], mid, el[h]], [5, 4.7f, 4.2f], null, scud).On("arm1" + d); s.Loft([el[h], Vector3.Lerp(el[h], wr[h], .5f) + V(k * .8f, 0, -.4f), wr[h]], [4.2f, 3.9f, 3.1f], null, scud).On("arm2" + d);
            s.Relief(1.8f, p => Boil(p, .20f, 1.5f)); s.Tint((ref Spot p) => { p.C = Mix(p.C, 0xB4BEC8, .9f * Smooth(8.5f, 3, Vector3.Distance(p.P, s0))); p.C = Mix(p.C, 0xA4B0BE, .5f * Smooth(0, .9f, p.N.Y)); p.C = Mix(p.C, 0x2C3650, .5f * (1 - Crease(p.P, .20f))); p.C *= .86f + .26f * Noise(p.P * .25f); });
            // hand
            var palm = wr[h] + up * 3.4f; var fw = h == 0 ? Vector3.Normalize(V(-.25f, .05f, 1)) : Vector3.Normalize(V(.75f, .25f, .6f)); fw = Vector3.Normalize(fw - up * Vector3.Dot(fw, up)); var side = Vector3.Cross(up, fw) * k; s.Use("hand" + d, melt: 1.1f, fine: .3f); for (int i = 0; i < 6; i++) { float a = i * MathF.Tau / 6; var o = Vector3.Cross(up, fw) * MathF.Cos(a) + fw * MathF.Sin(a); s.Ball(wr[h] + o * 2.5f - up * .3f, V(2, 1.8f, 2), heap).On("arm2" + d, "arm3" + d).Blend(1.2f); } s.Loft([wr[h], palm, palm + up * 1.9f], [2.9f, 3.5f, 3.3f], [2.3f, 2.3f, 1.9f], heap, fw).On("arm3" + d);
            for (int i = 0; i < 4; i++) { float q = (i - 1.5f); var b = palm + up * 1.7f + side * q * 1.62f; float l = 3.5f - .32f * q * q + (i == 1 ? .2f : 0), curl = h == 0 ? .45f : 1.5f; s.Loft([b, b + up * l * .55f + side * q * .28f + fw * curl * .2f, b + up * l + side * q * .45f + fw * curl], [1.05f, 1.02f, .72f], null, heap).Blend(.45f).On("arm3" + d); } { var b = palm - side * 2.2f; s.Loft([b, b - side * 1.7f + up * 1 + fw * .6f, b - side * 2.1f + up * 2.9f + fw * 1.1f], [1.25f, 1.1f, .75f], null, heap).Blend(.7f).On("arm3" + d); }
            s.Relief(.6f, p => Boil(p, .40f, .35f)); s.Tint((ref Spot p) => { p.C = Mix(p.C, 0xEDEFE8, .45f * Smooth(-.3f, .8f, p.N.Y)); p.C = Mix(p.C, 0x56637F, .5f * (1 - Crease(p.P, .40f))); });
        }

        // --- The lightning it stands on, and what flickers inside ---
        float[] br = [1.5f, 1.7f, 1.6f, 1.35f, 1.1f, .7f, .05f]; s.Bolt([V(.6f, 14.6f, .3f), V(-2.1f, 10.6f, .4f), V(1.4f, 9.4f, .5f), V(-2.2f, 5.6f, .7f), V(1.6f, 4.2f, .8f), V(-.6f, 2, .9f), V(.2f, .1f, 1)], u => br[(int)MathF.Round(u * 6)], bolt, .8f).On("bolt1", "bolt2", "bolt3").Tint((ref Spot p) => p.C = Mix(p.C, 0xFFF2C4, .5f * Smooth(0, .6f, p.U))); s.Bolt([V(1.2f, 9.3f, .5f), V(3.4f, 8.2f, .9f), V(3, 6.8f, 1.2f), V(4.6f, 5.4f, 1.5f)], u => .6f * (1 - u) + .04f, bolt, .8f).On("bolt2"); s.Bolt([V(-2, 5.5f, .7f), V(-3.8f, 4.8f, .3f), V(-3.5f, 3.4f, .1f), V(-4.8f, 2.4f, 0)], u => .5f * (1 - u) + .04f, bolt, .8f).On("bolt3");
        foreach (var (a, b, c, e) in new[] { (V(3, 24, 11.4f), V(4.8f, 21.6f, 10), V(3.2f, 20.6f, 9.8f), V(4.4f, 17.6f, 7.4f)), (V(-7.4f, 23.6f, 8.6f), V(-6.6f, 21, 7.8f), V(-7.6f, 20.2f, 6.6f), V(-5.6f, 17, 5.2f)), (V(6, 24, -7.6f), V(6.8f, 21.4f, -6.2f), V(5, 20.4f, -6.6f), V(5, 17.2f, -4.4f)) }) s.Bolt([a, b, c, e], u => .34f * (1 - u) + .05f, bolt, .8f, Vector3.Normalize(V(a.X, 0, a.Z))).On("spine1");

        // --- Hail, on its way down and in no hurry ---
        var q2 = new Random(51); for (int i = 0; i < 15; i++) { float a = q2.NextSingle() * MathF.Tau, r = 9 + 8 * q2.NextSingle(), y = 8 + 16 * q2.NextSingle(), w = .55f + .6f * q2.NextSingle(); s.Use("hail" + i, melt: .2f, fine: .24f); s.Alone(s.Ball(V(MathF.Sin(a) * r, y, MathF.Cos(a) * r), V(w, w * .92f, w), hail)).On(i % 2 == 0 ? "hail1" : "hail2"); }
        s.KeepEyes();
    }
}
