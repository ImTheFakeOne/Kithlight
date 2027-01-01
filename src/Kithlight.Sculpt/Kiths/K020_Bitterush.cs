using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>A bittern that stood in the reeds until they took root in it.</summary>
public static class Bitterush
{
    [Kith(20)] public static void Make(Sculpt s)
    {
        var buff = new Coat(Stuff.Feather, 0x97713F, 0xB08C5A); var down = new Coat(Stuff.ShortFur, 0x97713F, 0xB08C5A, Hair: .2f); var pale = new Coat(Stuff.ShortFur, 0xBFA375, 0xA98E64, Hair: .16f); var cream = new Coat(Stuff.Feather, 0xBFA375, 0xA98E64); var brown = new Coat(Stuff.Feather, 0x4A3022, 0x33211B); var marsh = new Coat(Stuff.Feather, 0x2C5D5C, 0x1F4447); var garter = new Coat(Stuff.ShortFur, 0x2C5D5C, 0x1F4447, Hair: .4f); var shank = new Coat(Stuff.Horn, 0x565F2C, 0x424B25, Gloss: -.1f); var beak = new Coat(Stuff.Horn, 0xA8924A, 0x8B7B45, Gloss: .25f); var claw = new Coat(Stuff.Horn, 0x3C3226); var pit = new Coat(Stuff.Skin, 0x2A1D16);
        var stem = new Coat(Stuff.Leaf, 0x566F35, 0x3D5229); var blade = new Coat(Stuff.Leaf, 0x4F6C32, 0x38502A); var mace = new Coat(Stuff.ShortFur, 0x6F3B20, 0x4A2617, Hair: .22f); var spike = new Coat(Stuff.Leaf, 0xB79A62); var fluff = new Coat(Stuff.LongFur, 0xC8B48C, 0xA8946E, Hair: .6f); var moss = new Coat(Stuff.Moss, 0x4C5A2A, 0x36401F);

        s.Face = 34.5f; s.Joint("chest", "root", 0, 16.5f, .5f, Anim.Chest).Joint("neck1", "chest", 0, 21.5f, 6, Anim.Neck).Joint("neck2", "neck1", 0, 28, 7, Anim.Neck).Joint("head", "neck2", 0, 33.6f, 5.2f, Anim.Skull).Joint("jaw", "head", 0, 34.1f, 7.2f, Anim.Jaw, .3f);
        s.Joint("leg1L", "root", 2.4f, 12.6f, -2.2f, Anim.Hip).Joint("leg2L", "leg1L", 2.5f, 6.5f, -3.9f, Anim.Knee).Joint("leg3L", "leg2L", 2.4f, 1, -1.2f, Anim.Foot); s.Joint("wing1L", "chest", 4.2f, 18.6f, 2.6f, Anim.WingA, 1.7f, .06f); s.Joint("wing2L", "wing1L", 4.8f, 15.5f, -5, Anim.WingB, 1, .06f); s.Chain("tail", "root", Anim.Link, [V(0, 13.2f, -8.6f)], .6f);

        // --- Body and neck: a keel low in front, the neck carried in a curve ---
        s.Use("trunk", melt: 2, fine: .2f);
        s.Loft([V(0, 12.2f, -11), V(0, 13.8f, -7.6f), V(0, 15.6f, -2), V(0, 17.6f, 3), V(0, 20.6f, 6)], [1.5f, 3.6f, 4.9f, 4.5f, 2.9f], [1.2f, 3.2f, 4.9f, 5, 3.3f], down).On("tail1", "root", "chest");
        s.Loft([V(0, 20, 5.4f), V(0, 22.4f, 7.2f), V(0, 25, 7.9f)], [3, 2.6f, 1.9f], [3.5f, 3, 2.2f], down, V(0, .3f, -1)).On("chest", "neck1");
        s.Loft([V(2.1f, 14.2f, -1.4f), V(2.45f, 10.8f, -2.4f), V(2.5f, 7.1f, -3.8f)], [1.9f, 1.45f, .72f], [2.7f, 1.95f, .85f], garter, V(0, 0, 1)).On("leg1L").Blend(1.2f).Pair();
        Painter coat = (ref Spot p) =>
        {
            var q = p.P; float v = MathF.Min(p.V, 1 - p.V) * 2, high = Smooth(20, 24, q.Y); bool leg = q.Y < 12.5f && MathF.Abs(q.X) > .8f && q.Z < 2 && q.Z > -5.5f;
            Life(ref p, .3f, 0x6E4E2C, .5f); if (leg) { To(ref p, 0x2C5D5C, 1); Life(ref p, .5f, 0x1D3F42, .6f); return; }
            float front = 1 - Smooth(.50f, .66f, v); To(ref p, 0xC2A87B, front * .8f); float wave = MathF.Cos((v + .012f * MathF.Sin(q.Y * .9f)) * MathF.PI * Mix(13, 10, high)), dark = Smooth(.05f, .55f, wave) * front; To(ref p, 0x3E281C, dark * .92f);      // long stripes, as the reeds throw their shade
            float back = Smooth(.58f, .8f, v), bar = Noise(V(q.X * .5f, q.Y * 1.5f + q.Z * 1.1f, 3)); To(ref p, 0x3B271C, back * (.25f + .65f * Smooth(.45f, .7f, bar)));
            To(ref p, 0x25494B, Smooth(-5.5f, -8, q.Z) * Smooth(.55f, .2f, v) * .85f + Smooth(13.5f, 11.8f, q.Y) * Smooth(3, 0, q.Z) * .8f);
        }; s.Tint(coat);
        // tail: short, blue-green under brown
        for (int i = -3; i <= 3; i++) { float k = i / 3f; s.Feather(V(k * 1.1f, 12.9f - .25f * MathF.Abs(k), -9.6f), V(k * 2.3f, 10.2f - .3f * MathF.Abs(k), -16.4f + 1.1f * k * k), .85f, i % 2 == 0 ? marsh : brown, V(0, 1, -.4f), .1f).On("tail1"); }

        // --- Wings folded along the flanks ---
        Painter bars = (ref Spot p) => { float b = MathF.Sin(p.U * 23); To(ref p, 0x3A251B, Smooth(.0f, .7f, b) * .85f); To(ref p, 0xD2B887, .5f * Smooth(.80f, 1, p.U)); To(ref p, 0x2E1E17, .6f * (1 - Smooth(.04f, .16f, MathF.Abs(p.V - .5f)))); };
        Painter quill = (ref Spot p) => { To(ref p, 0x2A4C4E, Smooth(.35f, .9f, p.U) * .6f); To(ref p, 0x8A663B, .6f * Smooth(.35f, 0, p.V) * Smooth(0, .5f, MathF.Sin(p.U * 19))); };
        Folded(s, "wing", [V(3.5f, 19.6f, 4), V(4.6f, 17.6f, .2f), V(4.7f, 15.2f, -5), V(3.2f, 12.9f, -9.6f)], [1.7f, 3.3f, 2.9f, 1.1f], [1.1f, 1.25f, 1, .45f], buff, V(1, .25f, 0), ["wing1L", "wing2L"],
            (-.80f, .46f, .96f, 7, 9.2f, 5.6f, 1.1f, .10f, brown, quill), (-.42f, .28f, .92f, 8, 5.4f, 4.2f, 1.15f, .26f, buff, bars), (.02f, .16f, .84f, 8, 4, 3.4f, 1.1f, .30f, buff, bars), (.45f, .08f, .76f, 8, 3.2f, 2.8f, 1, .34f, buff, bars), (.80f, .04f, .62f, 7, 2.7f, 2.5f, .95f, .30f, brown, bars));
        s.Use("wing").Tint((ref Spot p) => { Life(ref p, .5f, 0x3E291D, .9f); });

        // --- Legs: thick green shanks that bend backwards at the heel ---
        s.Use("legs", melt: .5f, fine: .13f); s.Loft([V(2.5f, 7.6f, -3.6f), V(2.5f, 6.4f, -3.9f), V(2.45f, 4, -2.7f), V(2.4f, 1.6f, -1.5f), V(2.4f, .8f, -1.2f)], [.55f, .78f, .5f, .52f, .7f], [.6f, .85f, .58f, .58f, .62f], shank, V(0, 0, 1)).On("leg2L", "leg3L").Pair(); Claws(s, V(2.4f, .75f, -1.1f), 4.3f, .5f, shank, claw, "leg3L");
        s.Relief(.06f, q => q.Y > 1.3f && q.Y < 6 ? .055f * Smooth(.7f, .95f, MathF.Abs(MathF.Sin(q.Y * 2.6f))) : 0); s.Tint((ref Spot p) => { Life(ref p, .7f, 0x3E4724, .7f); To(ref p, 0x76753C, .5f * Smooth(.3f, .9f, p.N.Z)); });

        // --- Head: flat-browed, the eye hard against the bill ---
        s.Use("head", melt: .8f, fine: .13f, keep: 1.6f); s.Loft([V(0, 21, 6.3f), V(0, 24.4f, 7.95f), V(0, 28.6f, 7.5f), V(0, 31.8f, 5.5f), V(0, 34.4f, 5.1f)], [2.75f, 2.4f, 1.92f, 1.68f, 1.55f], [3.25f, 2.85f, 2.25f, 1.95f, 1.6f], down, V(0, .3f, -1)).On("neck1", "neck2", "head"); s.Tint((ref Spot p) => { if (p.P.Y < 33.2f) coat(ref p); });
        s.Loft([V(0, 34.3f, 2.9f), V(0, 34.9f, 4.9f), V(0, 34.9f, 7), V(0, 34.7f, 8.9f)], [1.35f, 1.95f, 1.6f, .85f], [1.45f, 1.85f, 1.5f, .8f], down).On("head"); s.Loft([V(0, 33.6f, 4), V(0, 33.5f, 6.2f), V(0, 34, 8.4f)], [1.4f, 1.3f, .75f], [1.1f, 1.0f, .5f], pale).On("head");
        s.Loft([V(.75f, 35.7f, 8.4f), V(1.45f, 36, 7.1f), V(1.75f, 35.7f, 5.4f)], [.3f, .5f, .35f], [.25f, .36f, .25f], down).Blend(.5f).On("head").Pair();
        s.Tint((ref Spot p) =>
        {
            if (p.P.Y < 32.6f) return; var q = V(MathF.Abs(p.P.X), p.P.Y, p.P.Z); p.Hair *= .7f; Life(ref p, .5f, 0x6E4E2C, .4f); float cap = Smooth(35.5f, 35.95f, q.Y + .12f * (6 - q.Z)); To(ref p, 0x2C1C17, cap); To(ref p, 0xC8B084, (1 - Smooth(34.2f, 34.8f, q.Y)) * .8f * Smooth(32.6f, 33.4f, q.Y));
            To(ref p, 0x2C1C17, .95f * Spotted(q, V(1.5f, 33.9f - .12f * (7 - q.Z), 5.2f), V(.8f, .42f, 3), .5f)); To(ref p, 0x8F8A4A, .8f * Spotted(q, V(.95f, 34.95f, 8.5f), V(.6f, .5f, .9f), .6f));
        });
        s.Eye(V(1.16f, 35.15f, 7.25f), .62f, V(.80f, -.05f, .55f), 0xD99A2E, Pupil.Round, .82f, 23, 26, -6, "head", .25f, 0x241712);
        s.Use("bill", melt: .2f, fine: .1f); s.Loft([V(0, 34.95f, 7.9f), V(0, 34.95f, 10), V(0, 34.85f, 13.4f), V(0, 34.5f, 17.4f)], [1, .66f, .4f, .06f], [.72f, .55f, .36f, .06f], beak).On("head").Ends(.3f).Tip(0x5C5136, .55f, 1); s.Loft([V(.45f, 35.1f, 9), V(.36f, 35.05f, 10.6f)], [.14f, .05f], null, pit).Carve(.06f).Pair(); s.Tint((ref Spot p) => { Life(ref p, .9f, 0x6C6336, .5f); To(ref p, 0x463B2A, .7f * Smooth(.5f, 1, p.N.Y) * Smooth(9, 12, p.P.Z)); });
        s.Use("bill2", melt: .2f, fine: .1f); s.Loft([V(0, 34.3f, 7.7f), V(0, 34.35f, 10), V(0, 34.4f, 13.2f), V(0, 34.4f, 16.8f)], [.9f, .56f, .34f, .05f], [.45f, .36f, .26f, .05f], beak).On("jaw").Ends(.3f).Light(-.06f).Tip(0x6A5E3C, .55f, 1);
        foreach (var (x, y, z, x2, y2, z2) in new[] { (0f, 36.5f, 4.8f, 0f, 36.1f, .2f), (.6f, 36.2f, 4.3f, 1, 35.5f, -.1f), (1.1f, 35.7f, 3.9f, 1.6f, 34.5f, .4f) }) { var c = s.Feather(V(x, y, z), V(x2, y2, z2), .62f, brown, V(x * .3f, 1, 0), .12f).On("head"); if (x > 0) c.Pair(); }

        // --- The loose feathers of the throat, over the breast ---
        foreach (var (x, y, z, l, c) in new[] { (0f, 27.4f, 9.3f, 5.8f, cream), (.95f, 26.6f, 9.4f, 5.6f, brown), (1.75f, 25.4f, 9.3f, 5.3f, cream), (2.35f, 24.2f, 8.6f, 4.8f, brown), (0, 24, 10.5f, 5, brown), (1, 23.2f, 10.2f, 4.8f, cream) }) { var f = s.Feather(V(x, y, z), V(x * 1.35f, y - l, z + .9f), .78f, c, V(x * .25f, .1f, 1), .1f).On("neck1").Tint((ref Spot p) => To(ref p, 0x3E281C, .75f * (1 - Smooth(.10f, .22f, MathF.Abs(p.V - .5f))) * (p.C.X > .45f ? 1 : 0))); if (x > 0) f.Pair(); }

        // --- Reeds, rooted in moss between the shoulders ---
        s.Use("moss", melt: .8f); foreach (var (x, y, z, r) in new[] { (0f, 18.3f, -4.4f, 2.5f), (1.6f, 18.7f, -2.2f, 1.9f), (-1.5f, 18.6f, -2.6f, 2), (-.5f, 17.2f, -7, 1.9f), (1.2f, 17.3f, -6.2f, 1.9f) }) s.Ball(V(x, y, z), V(r, r * .72f, r * 1.15f), moss).On("root"); s.Tint((ref Spot p) => Life(ref p, .7f, 0x2C331B, .8f));
        int n = 0; foreach (var (a, b, seed) in new[] { (V(-1.2f, 17.7f, -7.4f), V(-3.4f, 29.3f, -14.3f), false), (V(1.4f, 18.4f, -5.2f), V(2.8f, 33.8f, -14), false), (V(-.7f, 19.2f, -3.4f), V(-2.4f, 36.6f, -13.4f), false), (V(.4f, 18, -6.4f), V(.1f, 27.6f, -12.4f), true), (V(1.8f, 19.4f, -2.2f), V(4.7f, 31.8f, -8.6f), false) })
        {
            string j = "reed" + ++n + "x"; s.Joint(j, "root", a.X, a.Y, a.Z, Anim.Hang, .25f); var d = Vector3.Normalize(b - a); var bow = V(0, .9f, -.6f); var mid = (a + b) / 2 - bow; s.Alone(s.Loft([a, mid, b], [.48f, .38f, .26f], null, stem)).On(j); var e = Vector3.Normalize(b - mid);
            s.Use("mace", melt: .2f, fine: .14f); var m = s.Loft([b - e * .4f, b + e * .5f, b + e * 3.2f, b + e * 4.1f], [.5f, 1.12f, 1.16f, .55f], null, mace).On(j).Ends(.6f); if (seed) { m.Tip(0xA08358, .3f, .8f); for (int i = 0; i < 9; i++) { float t = i * 2.4f; var o = Vector3.Normalize(Vector3.Cross(e, V(MathF.Cos(t), .2f, MathF.Sin(t)))); s.Lock(b + e * (1.2f + i * .28f) + o * .7f, b + e * (1.2f + i * .28f) + o * 2.1f + V(0, -.6f - i * .05f, 0), .55f, fluff, e, .2f).On(j); } }
            s.Alone(s.Loft([b + e * 3.9f, b + e * 5.6f, b + e * 7], [.24f, .16f, .05f], null, spike)).On(j);
        }
        s.Use("mace").Tint((ref Spot p) => Life(ref p, 1.1f, 0x45231A, .7f));
        foreach (var (a, b, w) in new[] { (V(1.2f, 17.4f, -7.6f), V(4.6f, 27.6f, -16.4f), .8f), (V(-1.9f, 18, -6.2f), V(-7.6f, 28.4f, -14.2f), .85f), (V(2.3f, 18.8f, -3.9f), V(6.6f, 28.2f, -10.8f), .8f), (V(-2.1f, 19.1f, -2.4f), V(-5.4f, 29.4f, -8.4f), .8f), (V(0, 18.4f, -5.6f), V(1.6f, 31, -15.4f), .85f), (V(-.9f, 17.2f, -8.4f), V(-3, 23.6f, -17.2f), .7f), (V(.9f, 19.3f, -3), V(1.9f, 29, -7.4f), .7f) }) Strap(s, a, b, w, blade, V(0, 1, -.4f), 1.1f).On("root").Tip(0x9A8348, .72f, 1);
    }
}
