using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A leveret that slept the winter through under the snow, and the snowdrop that came up between its ears, which are its leaves.</summary>
public static class Snowpip
{
    [Kith(37)] public static void Make(Sculpt s)
    {
        s.Near = 11000; var fur = new Coat(Stuff.ShortFur, 0xDAE3E4, 0x8496AC, Hair: .55f); var coat = new Coat(Stuff.ShortFur, 0xDDE5E5, 0x8A9BB0, Hair: .26f); var sock = new Coat(Stuff.ShortFur, 0xC2C2C2, 0x8E8F98, Hair: .14f); var nose = new Coat(Stuff.WetSkin, 0x4A3A40); var snow = new Coat(Stuff.Petal, 0xE2EAEE, 0xB0C2D2); var leaf = new Coat(Stuff.Leaf, 0x3E7A52, 0x2B5B46, Gloss: .1f); var stem = new Coat(Stuff.Leaf, 0x4C8453, 0x2F6044, Gloss: .1f); var petal = new Coat(Stuff.Petal, 0xE6ECE4, 0xC4D2CE); var nail = new Coat(Stuff.Horn, 0x3B3438);

        s.Joint("spine1", "root", 0, 8.6f, -3.6f, Anim.Spine).Joint("chest", "spine1", 0, 8.4f, .6f, Anim.Chest).Joint("neck1", "chest", 0, 10, 3, Anim.Neck).Joint("head", "neck1", 0, 12.4f, 4.4f, Anim.Skull).Joint("tail1", "root", 0, 8.4f, -7.8f, Anim.Link);
        s.Joint("fore1L", "chest", 2.3f, 7.6f, 2.6f, Anim.Hip).Joint("fore2L", "fore1L", 2.7f, 4.6f, 1.9f, Anim.Knee).Joint("fore3L", "fore2L", 2.5f, 1.3f, 3, Anim.Foot);
        s.Joint("hind1L", "root", 3.2f, 8.8f, -4.6f, Anim.Hip).Joint("hind2L", "hind1L", 4.7f, 4.6f, -.6f, Anim.Knee).Joint("hind3L", "hind2L", 3.9f, 1.5f, -5, Anim.Foot);
        s.Joint("earL", "head", 1.9f, 16.1f, 3.6f, Anim.Ear).Joint("stem1", "head", 0, 16.6f, 4.8f, Anim.Feeler, .6f).Joint("stem2", "stem1", -.1f, 22, 4, Anim.Feeler, .7f).Joint("bell", "stem2", -.45f, 26, 10.2f, Anim.Hang);

        // --- Body: haunches high, back sloping to the shoulders, belly tucked up ---
        s.Use("trunk", melt: 1.7f);
        s.Loft([V(0, 6.9f, -7.6f), V(0, 8.3f, -5.4f), V(0, 8.9f, -2), V(0, 8.5f, 1.2f), V(0, 9, 3.6f)], [2.6f, 4.9f, 5, 3.9f, 2.9f], [3, 4.8f, 4.7f, 4, 3.4f], fur).On("root", "spine1", "chest");
        s.Loft([V(0, 8.6f, 2), V(0, 10.6f, 3.7f), V(0, 12.6f, 4.8f)], [3.5f, 3.2f, 3], [3.6f, 3.1f, 3], fur).On("chest", "neck1", "head"); s.Ball(V(0, 8.2f, 4.1f), V(2.7f, 2.9f, 2), fur).On("chest").Comb(0, -1, .1f);
        s.Loft([V(2.6f, 9.6f, -5.2f), V(4.1f, 7.4f, -3.6f), V(4.6f, 4.4f, -1.1f)], [2.4f, 2.7f, 1.7f], [3.3f, 3.8f, 2.1f], fur, V(0, 0, 1)).On("hind1L").Blend(1.3f).Pair();
        s.Loft([V(4.6f, 4.5f, -1), V(4.2f, 3, -3.2f), V(3.9f, 1.5f, -4.9f)], [1.7f, 1.35f, 1.05f], null, coat, V(0, 0, 1)).On("hind2L").Blend(.9f).Pair();
        s.Loft([V(2, 8.8f, 1.8f), V(2.5f, 6.8f, 2.2f), V(2.7f, 4.6f, 2)], [1.6f, 1.7f, 1.3f], [2.1f, 2, 1.45f], coat, V(0, 0, 1)).On("fore1L").Blend(1.3f).Pair(); s.Loft([V(2.7f, 4.7f, 1.9f), V(2.6f, 2.8f, 2.5f), V(2.5f, 1.2f, 3)], [1.3f, 1.08f, .98f], null, coat, V(0, 0, 1)).On("fore2L").Blend(.9f).Pair();
        s.Use("scut", melt: .8f).Ball(V(0, 8.8f, -8.2f), V(1.9f, 2, 1.7f), fur).On("tail1").Comb(0, .5f, -1); s.Ball(V(0, 9.9f, -8.7f), V(1.2f, 1.2f, 1.1f), fur).On("tail1").Light(.05f).Comb(0, .8f, -1);

        // --- Feet: short ones in front, long snow-shoes behind ---
        s.Use("paws", melt: .5f, fine: .1f); s.Loft([V(2.5f, 2, 2.8f), V(2.5f, 1.1f, 3)], [1.0f, 1.05f], null, sock, V(0, 0, 1)).On("fore3L").Pair(); s.Paw(V(2.5f, 0, 3.6f), 1.32f, 1.5f, 1.7f, 3, sock, "fore3L", .55f, nail);
        s.Loft([V(3.9f, 1.5f, -5.3f), V(3.9f, 1.15f, -3), V(3.9f, 1, -.6f)], [1, 1.15f, 1.25f], [1.25f, 1.05f, .9f], sock).On("hind3L").Ends(.8f).Pair(); s.Paw(V(3.9f, 0, .2f), 1.4f, 1.55f, 1.9f, 3, sock, "hind3L", .6f, nail);

        // --- Head ---
        s.Use("head", melt: 1.1f, fine: .13f, keep: 1.7f);
        s.Loft([V(0, 13, 2.2f), V(0, 13.9f, 4.4f), V(0, 13.8f, 7), V(0, 12.9f, 9.3f), V(0, 12.3f, 10.9f)], [2.4f, 3.7f, 3.7f, 2.5f, 1.55f], [2.5f, 3.3f, 3.2f, 2.35f, 1.5f], coat).On("head"); s.Ball(V(2.7f, 12.1f, 6.2f), V(1.7f, 1.9f, 2.4f), coat).On("head").Comb(.3f, -.4f, -1).Pair();
        s.Ball(V(.72f, 11.85f, 10.9f), V(.95f, .85f, 1), coat).On("head").Blend(.35f).Comb(.5f, -.2f, -1).Pair(); s.Loft([V(0, 11.3f, 8.2f), V(0, 11, 9.8f), V(0, 11, 10.9f)], [1.5f, 1.05f, .6f], [.8f, .65f, .45f], coat).On("head").Blend(.35f);
        s.Loft([V(1.5f, 15.5f, 9.1f), V(3, 15.6f, 8), V(3.9f, 14.7f, 6)], [.45f, .72f, .45f], [.45f, .62f, .4f], coat).On("head").Blend(1.1f).Pair(); s.Loft([V(2.5f, 12.95f, 9.2f), V(3.6f, 12.85f, 8), V(3.75f, 13.2f, 6.5f)], [.25f, .4f, .25f], [.25f, .36f, .25f], coat).On("head").Blend(.6f).Pair();
        s.Loft([V(.1f, 11.55f, 11.9f), V(.9f, 11.15f, 11.4f), V(1.9f, 11.1f, 9.9f)], [.12f, .13f, .08f], null, new Coat(Stuff.Skin, 0x54454C)).Carve(.12f).Pair(); s.Loft([V(0, 12.2f, 12.1f), V(0, 11.5f, 12)], [.10f, .09f], null, new Coat(Stuff.Skin, 0x54454C)).Carve(.15f);
        s.Ball(V(0, 12.75f, 11.75f), V(.74f, .46f, .5f), nose).On("head").Blend(.12f); s.Ball(V(.36f, 12.6f, 12.15f), V(.2f, .13f, .3f), new Coat(Stuff.Skin, 0x1D1418)).Carve(.06f).Pair();
        s.Ball(V(3.5f, 14.2f, 8), V(1.9f, 1.5f, 2), new Coat(Stuff.Skin, 0x9AA6B2)).Paint(1.1f, .5f).Pair(); s.Ball(V(0, 12, 11.6f), V(2, 1.2f, 1.6f), new Coat(Stuff.Skin, 0xA9A6AB)).Paint(1, .5f);
        s.Eye(V(2.86f, 14.05f, 7.9f), .88f, V(.90f, .08f, .44f), 0xA8661C, Pupil.Round, .96f, upper: 33, lower: 25, tilt: 5, joint: "head", pit: 0x231A20);
        Sides(k => { for (int i = 0; i < 4; i++) { var a = V(k * 1.25f, 11.9f - .24f * i, 11.2f - .15f * (i % 2)); s.Whisker([a, a + V(k * 1.5f, .25f - .2f * i, .35f), a + V(k * 3.1f, .1f - .55f * i, -.1f - .1f * i)], .035f, new Coat(Stuff.Horn, 0xB9C0C4)); } });

        // --- Where the coat meets the sky ---
        s.Use("trunk"); s.Grow(26, p => p.P.Z > 1.5f && p.P.Y > 6.5f && p.P.Y < 12.5f ? 1 : p.N.Y < -.3f && p.P.Z < 1 && MathF.Abs(p.P.X) < 3.5f ? .5f : p.P.Z < -6.2f ? .5f : 0, (p, c) => s.Lock(p.P - p.N * .2f, p.P + p.Flow * (1.5f + c * .8f) + p.N * (.25f + .2f * c), .42f, fur, p.N, .3f, 3).Like("trunk"));
        s.Use("head"); s.Grow(14, p => p.P.Z < 6.6f && p.P.Y < 14.2f && MathF.Abs(p.P.X) > 1.8f ? 1 : 0, (p, c) => s.Lock(p.P - p.N * .15f, p.P + p.Flow * (1.1f + c * .6f) + p.N * .25f, .34f, coat, p.N, .25f, 3).Like("head"));
        Painter shade = (ref Spot p) => { float c = Cloud(p.P, .33f); p.C *= .94f + .12f * c; p.C = Mix(p.C, 0x8EA1B4, .45f * Smooth(.55f, .85f, c)); p.C = Mix(p.C, 0xA79F98, .35f * Smooth(4.5f, 1.5f, p.P.Y)); p.C = Mix(p.C, 0xF0F3F0, .35f * Smooth(.3f, 1, p.N.Y)); };
        s.Use("trunk").Tint(shade); s.Use("head").Tint(shade); s.Use("paws").Tint((ref Spot p) => p.C *= .88f + .22f * Cloud(p.P, .8f));

        // --- Snow that has not noticed it is standing up: on its back, and round the foot of the stem ---
        s.Use("snow", melt: 1.1f); foreach (var (x, y, z, a, b) in new[] { (-.9f, 13.25f, -3.4f, 2.5f, 2.2f), (1.3f, 13.1f, -1.9f, 2, 1.7f), (.4f, 12.9f, -5.4f, 2, 1.5f), (-.4f, 12.55f, -.2f, 1.5f, 1.6f) }) s.Ball(V(x, y, z), V(a, .95f, b), snow).On("spine1"); s.Ball(V(-2.6f, 12.5f, -2.5f), V(.8f, .5f, 1.1f), snow).On("spine1");
        s.Relief(.35f, p => (Noise(p * .9f) - .5f) * .55f); s.Use("drift", melt: .7f, fine: .12f); s.Ball(V(0, 17.05f, 4.5f), V(1.8f, .75f, 1.5f), snow).On("head"); s.Ball(V(-.9f, 16.95f, 5.3f), V(.9f, .45f, .8f), snow).On("head"); s.Ball(V(1, 16.95f, 4), V(.9f, .5f, 1), snow).On("head"); s.Relief(.2f, p => (Noise(p * 1.5f) - .5f) * .35f);

        // --- Leaves for ears: two long ones, a little folded, their veins drawn lighter ---
        foreach (var (root, tip, w) in new[] { (V(1.7f, 16.1f, 3.6f), V(8, 21.6f, -2.6f), 2.3f) }) s.Spoon(root, tip, w, leaf, V(-.35f, .55f, .9f), -.9f, -.55f, .52f, .85f, 10, 6).On("earL").Tint(Veins).Pair();
        s.Alone(s.Loft([V(1.4f, 15.6f, 4), V(2, 16.4f, 3.4f), V(2.9f, 17.2f, 2.5f)], [.55f, .42f, .2f], null, stem)).On("earL").Pair();

        // --- The snowdrop ---
        s.Use("stem", melt: .2f, fine: .1f); s.Alone(s.Loft([V(0, 16.4f, 4.9f), V(.05f, 20, 4.5f), V(-.1f, 24.2f, 4.7f), V(-.3f, 27.3f, 6.7f), V(-.42f, 27.5f, 9), V(-.45f, 26.2f, 10.2f)], [.62f, .52f, .46f, .38f, .27f, .24f], null, stem)).On("stem1", "stem2").Bend(3).Ends(.5f);
        s.Spoon(V(0, 23, 4.2f), V(-.1f, 28.6f, 3.1f), .75f, leaf, V(0, .2f, -1), .5f, 1.3f, .35f, .9f, 7, 4).On("stem2").Tint(Veins); s.Alone(s.Loft([V(-.45f, 26.5f, 10.15f), V(-.45f, 25.9f, 10.35f), V(-.45f, 25.3f, 10.5f)], [.3f, .68f, .6f], null, leaf)).On("bell").Ends(.6f);
        var bell = V(-.45f, 25.4f, 10.5f); var down = Vector3.Normalize(V(.02f, -1, .26f)); var ax = Vector3.Normalize(Vector3.Cross(down, Vector3.UnitZ)); var az = Vector3.Cross(ax, down);
        for (int i = 0; i < 3; i++) { float a = i * MathF.Tau / 3 + .35f; var o = ax * MathF.Cos(a) + az * MathF.Sin(a); s.Spoon(bell + o * .25f, bell + down * 4.5f + o * 1.55f, 1.42f, petal, o, .62f, 1.05f, .62f, .62f, 9, 6).On("bell").Tint((ref Spot p) => { float m = MathF.Abs(p.V - .5f) * 2; p.C *= .93f + .10f * MathF.Abs(MathF.Sin(p.V * 16)); p.C = Mix(p.C, 0x9FBE8E, .6f * Smooth(.22f, 0, p.U)); }); float b = a + MathF.PI / 3; var q = ax * MathF.Cos(b) + az * MathF.Sin(b); s.Spoon(bell + q * .2f, bell + down * 2.7f + q * .75f, .85f, petal, q, .35f, 1.3f, .7f, .5f, 5, 4).On("bell").Tint((ref Spot p) => p.C = Mix(p.C, 0x3F8A4A, .9f * Smooth(.62f, .78f, p.U) * Smooth(1, .9f, p.U))); }
        s.Alone(s.Loft([bell + down * .8f, bell + down * 2.2f], [.34f, .16f], null, new Coat(Stuff.Petal, 0xD79A34))).On("bell");
    }
    static void Veins(ref Spot p) { float q = MathF.Abs(p.V * 2 - 1); p.C = Mix(p.C, 0x9CC08C, .55f * Smooth(.22f, .02f, q)); p.C = Mix(p.C, 0x24503E, .45f * Smooth(.6f, 1, q)); p.C = Mix(p.C, 0x86AE76, .45f * Smooth(.55f, 1, p.U)); p.C *= .9f + .2f * Noise(p.P * 1.3f); }
}
