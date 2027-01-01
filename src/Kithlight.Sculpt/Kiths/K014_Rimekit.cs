using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>A lynx cub of the high snows: long legs, feet too large for it, frost growing out of its back.</summary>
public static class Rimekit
{
    [Kith(14)] public static void Make(Sculpt s)
    {
        var fur = new Coat(Stuff.ShortFur, 0x7F929E, 0xA9B7BB, Hair: 1.1f); var face = new Coat(Stuff.ShortFur, 0x8798A2, 0xB9C4C5, Hair: .45f); var leg = new Coat(Stuff.ShortFur, 0x75899A, 0x8C9DA6, Hair: .5f); var foot = new Coat(Stuff.ShortFur, 0x35526C, 0x274158, Hair: .35f); var pale = new Coat(Stuff.ShortFur, 0xC6CFCC, 0xA9B5B8, Hair: .5f); var ruff = new Coat(Stuff.ShortFur, 0x6F8290, 0x5A6C7A, Hair: .5f); var wire = new Coat(Stuff.Horn, 0xD5DAD6);
        var dark = new Coat(Stuff.Skin, 0x232A38); var nose = new Coat(Stuff.WetSkin, 0x17171F, Gloss: .2f); var inner = new Coat(Stuff.Skin, 0x5A6674); var claw = new Coat(Stuff.Horn, 0xA9C6CE, Gloss: .3f); var ice = new Coat(Stuff.Crystal, 0x8FC9D6, 0x4E8FAE, Gloss: .3f, Glow: .10f);

        s.Joint("spine", "root", 0, 14, -2.5f, Anim.Spine).Joint("chest", "spine", 0, 14, 3, Anim.Chest).Joint("neck", "chest", 0, 16, 6.4f, Anim.Neck).Joint("head", "neck", 0, 19.6f, 9, Anim.Skull).Joint("jaw", "head", 0, 18.7f, 11.6f, Anim.Jaw, .4f).Joint("earL", "head", 2.9f, 23.8f, 8.9f, Anim.Ear);
        s.Joint("fore1L", "chest", 2.9f, 14, 5, Anim.Hip).Joint("fore2L", "fore1L", 3.1f, 8.8f, 3.7f, Anim.Knee).Joint("fore3L", "fore2L", 3.0f, 2.9f, 5.1f, Anim.Foot);
        s.Joint("hind1L", "root", 2.7f, 13.2f, -6.8f, Anim.Hip).Joint("hind2L", "hind1L", 3.3f, 8.6f, -4.6f, Anim.Knee).Joint("hind3L", "hind2L", 3.2f, 4.2f, -9.4f, Anim.Foot);
        s.Chain("tail", "root", Anim.Link, [V(0, 15, -10.2f), V(0, 16, -13.6f), V(0, 19, -15.9f), V(0, 22.5f, -16.3f)]);

        // --- Trunk: a cub's round ribs, a tucked waist, high haunches ---
        s.Use("trunk", melt: 1.5f, fine: .22f);
        s.Loft([V(0, 14, -11), V(0, 14.1f, -8), V(0, 13.6f, -3.4f), V(0, 13.3f, 1.4f), V(0, 13.5f, 5), V(0, 14.4f, 8)], [2.2f, 3.7f, 3.5f, 3.9f, 3.6f, 2.1f], [2.4f, 3.7f, 3.5f, 4.3f, 4.2f, 2.9f], fur).On("root", "spine", "chest");
        s.Loft([V(0, 14.6f, 4.4f), V(0, 17, 6.9f), V(0, 20, 9)], [3.1f, 2.9f, 2.9f], [3.9f, 3.3f, 2.9f], fur, V(0, .7f, -.7f)).On("chest", "neck", "head");
        // fore leg: shoulder blade, upper arm, lean wrist
        s.Loft([V(1.9f, 16.6f, 3.6f), V(2.8f, 13.6f, 5.3f), V(3.1f, 10.6f, 4.4f), V(3.1f, 8.8f, 3.7f)], [1.1f, 1.7f, 1.6f, 1.35f], [1.7f, 2.5f, 2.1f, 1.7f], fur, V(0, 0, 1)).On("fore1L").Pair();
        s.Loft([V(3.1f, 9.2f, 3.6f), V(3.1f, 7, 4.1f), V(3.02f, 4.4f, 4.8f), V(3, 2.2f, 5.3f)], [1.35f, 1.28f, 1.05f, 1.15f], [1.65f, 1.45f, 1.15f, 1.2f], leg, V(0, 0, 1)).On("fore2L", "fore3L").Blend(1).Pair();
        // hind leg: a heavy thigh, a thin shin, the hock held high
        s.Loft([V(2, 15.2f, -8.4f), V(2.8f, 12.2f, -7), V(3.3f, 9.2f, -5)], [1.5f, 2.15f, 1.5f], [2.3f, 3.3f, 1.9f], fur, V(0, 0, 1)).On("hind1L").Pair();
        s.Loft([V(3.3f, 9.2f, -4.9f), V(3.3f, 7, -6.9f), V(3.2f, 4.5f, -9.2f)], [1.45f, 1.25f, .85f], [1.8f, 1.5f, 1], leg, V(0, 0, 1)).On("hind2L").Blend(1).Pair();
        s.Loft([V(3.2f, 4.7f, -9.6f), V(3.2f, 2.9f, -8.9f), V(3.25f, 1.4f, -7.8f)], [.85f, .9f, 1.15f], [1, .95f, 1.05f], leg, V(0, 0, 1)).On("hind3L").Blend(.7f).Pair();
        // tail: thick with winter fur, banded, its end dipped in snow
        s.Loft([V(0, 14.9f, -9.8f), V(0, 15.1f, -13), V(0, 18, -15.9f), V(0, 22, -16.6f), V(0, 24.6f, -15.6f)], [1.5f, 1.55f, 1.85f, 2.1f, 1.1f], null, fur, V(1, 0, 0)).On("tail1", "tail2", "tail3", "tail4").Hair(1.3f);
        s.Tint((ref Spot p) =>
        {
            var q = p.P; Life(ref p, .22f, 0x5C7082, .5f);
            float back = Smooth(.35f, .95f, p.N.Y) * Smooth(13, 17, q.Y); To(ref p, 0x566A7C, back * .55f);                                      // a darker saddle
            float low = Smooth(-.1f, -.8f, p.N.Y) * Smooth(8, 10, q.Y); To(ref p, 0xB9C3C3, low * .7f);                                             // pale below
            if (q.Z > -12 && q.Y > 8) { var c = Cells(V(MathF.Abs(q.X) * .42f + 5, q.Y * .42f, q.Z * .36f)); To(ref p, 0x35475A, .85f * Smooth(.12f, .30f, c.Edge) * (c.Piece > .4f ? 1 : 0) * Smooth(.15f, .5f, MathF.Abs(p.N.X)) * (1 - low)); } // rosettes of a young lynx
            if (q.Z < -12.4f || q.Z < -10.5f && q.Y > 18) { float a = MathF.Atan2(q.Y - 21, -(q.Z + 9)); float ring = MathF.Sin(a * 7); To(ref p, 0x2E4054, Smooth(-.2f, .4f, ring) * (1 - Smooth(21.5f, 22.5f, q.Y)) * .85f); To(ref p, 0xD3DAD6, Smooth(22.2f, 23.2f, q.Y)); }
            float sock = Smooth(5.4f, 2.4f, q.Y); To(ref p, 0x35526C, sock); if (q.Y < 8.5f && q.Y > 4) To(ref p, 0x465A6D, .5f * Smooth(.45f, .8f, MathF.Sin(q.Y * 3.1f + q.Z * .6f)) * Smooth(0, .5f, MathF.Abs(p.N.X)));
        });
        s.Use("feet", melt: .5f, fine: .16f, keep: 1.3f); s.Loft([V(3, 3.2f, 5), V(3, 1.7f, 5.5f)], [1.12f, 1.35f], [1.15f, 1.4f], foot, V(0, 0, 1)).On("fore3L").Pair(); Paw(s, V(3.05f, 0, 5.9f), 1.95f, foot, claw, "fore3L", 4, .32f, .12f, .08f);
        s.Loft([V(3.2f, 2.9f, -8.9f), V(3.25f, 1.6f, -8.1f)], [.94f, 1f], [.98f, 1.05f], foot, V(0, 0, 1)).On("hind3L").Pair(); Paw(s, V(3.3f, 0, -7.3f), 1.8f, foot, claw, "hind3L", 4, .32f, .12f, .08f);
        s.Tint((ref Spot p) => { Life(ref p, .5f, 0x5F7F94, .5f); To(ref p, 0x7F9AA9, .35f * Smooth(.5f, 1, p.N.Y)); });

        // --- Head: short and broad, with a real cat's muzzle ---
        s.Use("head", melt: 1, fine: .14f, keep: 1.8f);
        s.Ball(V(0, 21.6f, 9.9f), V(3.9f, 3.35f, 3.9f), face).On("head"); s.Loft([V(0, 21.5f, 11), V(0, 21, 13.2f), V(0, 20.2f, 15.1f)], [3.1f, 1.9f, 1.2f], [2.7f, 1.8f, .95f], face).On("head"); s.Ball(V(2.55f, 20, 11.2f), V(1.5f, 1.7f, 2.1f), face).On("head").Pair();
        s.Ball(V(.82f, 19.3f, 14.7f), V(1.2f, .92f, 1.2f), pale).On("head").Blend(.45f).Pair(); s.Ball(V(0, 18.35f, 13.9f), V(1.15f, .65f, 1.35f), pale).On("jaw").Blend(.3f);
        s.Loft([V(.7f, 22.3f, 13.9f), V(1.9f, 22.65f, 13.2f), V(3.35f, 22.2f, 11.7f)], [.4f, .65f, .35f], [.35f, .5f, .3f], face).Blend(.6f).On("head").Pair();
        Ear(s, [V(2.45f, 23.4f, 9), V(3.3f, 25.6f, 8.6f), V(4, 27.4f, 8.1f)], [1.55f, 1.25f, .16f], .36f, face, inner, V(.25f, .1f, 1), "earL");
        s.Loft([V(0, 20.1f, 15.8f), V(0, 19.45f, 16.0f), V(0, 18.8f, 15.6f)], [.09f, .07f, .06f], null, dark).Carve(.12f); s.Loft([V(0, 18.8f, 15.6f), V(.85f, 18.6f, 15.2f), V(1.75f, 18.85f, 13.9f)], [.1f, .11f, .05f], null, dark).Carve(.14f).Pair();
        s.Loft([V(0, 20.75f, 15.4f), V(0, 20.55f, 15.85f), V(0, 20.0f, 16.0f)], [.62f, .66f, .18f], [.25f, .42f, .22f], nose).On("head").Blend(.12f); s.Ball(V(.36f, 20.25f, 16.15f), V(.2f, .13f, .25f), dark).Carve(.06f).Pair();
        s.Tint((ref Spot p) =>
        {
            if (p.Stuff != Stuff.ShortFur) return; var q = V(MathF.Abs(p.P.X), p.P.Y, p.P.Z); Life(ref p, .35f, 0x64788A, .4f, .12f);
            To(ref p, 0xC9D1CE, Spotted(q, V(.8f, 19, 15.2f), V(1.9f, 1.5f, 2.2f), .6f)); To(ref p, 0xC3CCCA, .8f * Spotted(q, V(1.7f, 20.35f, 13.6f), V(1.1f, .7f, 1.4f)));   // muzzle, and light under the eye
            To(ref p, 0x1E2938, Spotted(q, V(2, 21.3f, 13.1f), V(1.5f, 1.15f, 1.5f), .6f)); To(ref p, 0x222F3F, .95f * Spotted(q, V(3.5f, 20.6f, 11.1f), V(1, .55f, 2.2f), .5f)); To(ref p, 0x2A384A, .8f * Spotted(q, V(1.15f, 20.1f, 14.1f), V(.35f, 1, 1.3f), .6f)); // dark round the eye, and the line behind it
            float crown = Smooth(22.2f, 23.4f, q.Y) * (1 - Smooth(3, 4, q.X)); To(ref p, 0x2C3B4D, crown * .9f * Smooth(.3f, .7f, MathF.Abs(MathF.Sin(q.X * 1.55f + .7f)))); To(ref p, 0x566A7C, .4f * Smooth(.9f, .2f, q.X) * Smooth(20.6f, 21.6f, q.Y));
            p.Hair *= Mix(.45f, 1, Smooth(13.6f, 11, q.Z)); To(ref p, 0x1F3044, Smooth(25, 26.6f, q.Y)); if (p.N.Z < -.2f) To(ref p, 0x3E5468, .7f * Smooth(23.8f, 25, q.Y));
        });
        s.Eye(V(1.95f, 21.35f, 12.65f), .84f, V(.40f, 0, .9f), 0x36869B, Pupil.Slit, .94f, 24, 23, 9, "head", .22f, 0x1B2230);

        // --- Locks: ruff, chest, elbows, ear tufts ---
        foreach (var (a, b, w) in new[] { (V(3.1f, 21, 10.4f), V(5.7f, 19.4f, 9.2f), .95f), (V(3.3f, 20, 11), V(5.9f, 17.6f, 9.9f), 1.05f), (V(3.1f, 19.2f, 11.5f), V(5.1f, 16.1f, 10.7f), 1.05f), (V(2.5f, 18.7f, 12), V(3.9f, 15.4f, 11.5f), .95f), (V(1.6f, 18.5f, 11.8f), V(2.4f, 15.3f, 11.6f), .9f), (V(3, 20.4f, 9.6f), V(5, 17.9f, 7.9f), 1.1f), (V(2.7f, 19.3f, 9.9f), V(4, 15.9f, 8.6f), 1.1f), (V(3, 21.6f, 9.4f), V(5.2f, 20.2f, 7.6f), 1), (V(2.9f, 20.9f, 8.8f), V(4.7f, 18.8f, 6.8f), 1), (V(3.2f, 20.4f, 10.8f), V(5.3f, 18.4f, 10.5f), 1), (V(2.9f, 19.2f, 10.8f), V(4.4f, 16.2f, 9.9f), 1) }) s.Lock(a, b, w, ruff, V(.6f, .3f, .7f), .35f).On("head").Tip(0xD3DAD6, .15f, .75f).Pair();
        foreach (var (x, y, z, l) in new[] { (0f, 16.6f, 8.6f, 3.6f), (1.2f, 16.2f, 8.2f, 3.4f), (2.2f, 15.2f, 7.4f, 3), (.6f, 14.4f, 8.8f, 3.2f), (1.6f, 13.4f, 8, 2.9f) }) { s.Lock(V(x, y, z), V(x * 1.25f, y - l, z + .9f), .85f, ruff, V(0, .2f, 1), .4f).On("chest").Tip(0xB9C4C3, .3f, 1).Pair(); }
        s.Lock(V(3.4f, 9.2f, 2.3f), V(3.6f, 7.2f, .9f), .6f, leg, V(.3f, .2f, -1), .2f).On("fore1L").Pair(); s.Lock(V(3, 10.3f, 2.2f), V(3.3f, 8.5f, .4f), .7f, fur, V(.3f, .2f, -1), .2f).On("fore1L").Pair(); s.Lock(V(3.3f, 9, -7.4f), V(3.4f, 6.9f, -9), .65f, fur, V(.2f, 0, -1), .2f).On("hind2L").Pair();
        foreach (float k in new[] { -.3f, 0, .3f }) s.Lock(V(3.9f + k * .3f, 26.9f, 8.2f), V(4.7f + k, 29.5f - MathF.Abs(k), 7.3f), .3f, foot, V(1, 0, .3f), .15f).On("earL").Pair(); foreach (float k in new[] { 0f, .5f, 1 }) s.Lock(V(2.6f + k * .3f, 23.6f + k, 9.7f), V(3.3f + k * .5f, 25.3f + k * .8f, 9.6f), .3f, pale, V(-.3f, 0, 1), .15f).On("earL").Pair();
        foreach (var (x, y, z) in new[] { (1.3f, 19.5f, 15.6f), (1.45f, 19.2f, 15.4f), (1.35f, 19, 15.1f) }) s.Whisker([V(x, y, z), V(x + 2.3f, y + .1f, z - .3f), V(x + 4.2f, y - .7f + (y - 19.2f) * 2, z - 1.6f)], .035f, wire).On("head").Pair();

        // --- Rime: splinters of ice that come up through the fur, tallest over the shoulders ---
        int n = 0; Row([V(0, 23.9f, 11.4f), V(0, 23.6f, 7.5f), V(0, 19.7f, 5.2f), V(0, 18, 1.5f), V(0, 17.5f, -3), V(0, 18, -7)], 11, (i, u, at, along) =>
        {
            float big = .55f + .6f * MathF.Exp(-MathF.Pow((u - .5f) / .25f, 2)), side = (i % 2 * 2 - 1) * .35f; var up = Vector3.Normalize(V(side * .5f, 1, -.45f)); string j = u < .2f ? "head" : u < .38f ? "neck" : u < .62f ? "chest" : "spine";
            s.Crystal(at - up * .8f + V(side, 0, 0), at + up * 3.1f * big + V(side, 0, 0), .52f * big, ice, 5, .35f).On(j).Tip(0xE6F6F4, .3f); var o = V(side < 0 ? .5f : -.5f, 0, .5f); s.Crystal(at - up * .7f + o, at + up * 1.6f * big + o * 1.9f, .36f * big, ice, 5, .35f).On(j).Tip(0xE6F6F4, .3f); n++;
        });
    }
}
