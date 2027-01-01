using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A mountain hare sitting up to listen: leaves for ears, a collar of woolly bracts and an edelweiss at its throat.</summary>
public static class Edelhare
{
    [Kith(38)] public static void Make(Sculpt s)
    {
        var fur = new Coat(Stuff.ShortFur, 0xEEF2F2, 0x98AEC8, Hair: .6f); var coat = new Coat(Stuff.ShortFur, 0xF1F4F3, 0xA0B4CC, Hair: .26f); var sock = new Coat(Stuff.ShortFur, 0xDAD4C4, 0xA39C94, Hair: .22f); var felt = new Coat(Stuff.Cloth, 0xD9D5C2, 0xA9A596); var gold = new Coat(Stuff.Fungus, 0xC98E2A, 0x8A5A1E); var leaf = new Coat(Stuff.Leaf, 0x37704C, 0x27543F, Gloss: .1f); var stem = new Coat(Stuff.Leaf, 0x4C8453, 0x2F6044); var nose = new Coat(Stuff.WetSkin, 0x3F343A); var line = new Coat(Stuff.Skin, 0x4A3E45); var nail = new Coat(Stuff.Horn, 0x3B3438);

        s.Joint("spine1", "root", 0, 11, -3.6f, Anim.Spine).Joint("chest", "spine1", 0, 16.5f, -1.4f, Anim.Chest).Joint("neck1", "chest", 0, 24.5f, .6f, Anim.Neck).Joint("neck2", "neck1", 0, 28, 1, Anim.Neck).Joint("head", "neck2", 0, 30.6f, 1, Anim.Skull).Joint("tail1", "root", 0, 6, -7.4f, Anim.Link);
        s.Joint("arm1L", "chest", 3.1f, 21.6f, .8f, Anim.Arm).Joint("arm2L", "arm1L", 3.9f, 17, 1.5f, Anim.Elbow).Joint("arm3L", "arm2L", 2.6f, 16.7f, 5.4f, Anim.Hand);
        s.Joint("leg1L", "root", 3, 9.8f, -5, Anim.Hip).Joint("leg2L", "leg1L", 5.2f, 7.4f, 2, Anim.Knee).Joint("leg3L", "leg2L", 4.2f, 2, -4.8f, Anim.Foot);
        s.Joint("earL", "head", 1.5f, 33.6f, .6f, Anim.Ear).Joint("tipL", "earL", 3.6f, 42.5f, -1.2f, Anim.Ear, .7f).Joint("bloom", "neck1", 0, 25.4f, 5, Anim.Hang, .4f);

        // --- Body: heavy haunches, a narrow waist, a deep chest, all weight on the hind feet ---
        s.Use("trunk", melt: 1.9f);
        s.Loft([V(0, 5.6f, -6), V(0, 8.2f, -4.9f), V(0, 12.5f, -3), V(0, 17.5f, -1.2f), V(0, 21.5f, -.1f), V(0, 24.6f, .6f)], [3, 4.9f, 4.2f, 4, 3.8f, 2.7f], [3, 5.1f, 4.5f, 4.3f, 4, 2.9f], fur, V(0, .3f, -1)).On("root", "spine1", "chest"); s.Ball(V(0, 19.6f, 2), V(2.9f, 4, 2.3f), fur).On("chest").Comb(0, -1, .1f); s.Ball(V(0, 11.2f, -.4f), V(3.3f, 5, 2.9f), fur).On("spine1").Comb(0, -1, 0);
        s.Loft([V(0, 23, .4f), V(0, 27, .7f), V(0, 31.2f, .5f)], [3, 1.95f, 1.75f], [3.2f, 2.2f, 1.95f], fur, V(0, .2f, -1)).On("neck1", "neck2", "head").Comb(0, -1, -.1f);
        s.Loft([V(2.2f, 10.6f, -5.6f), V(4.2f, 9, -2.2f), V(5.2f, 7.3f, 1.9f)], [2.6f, 2.9f, 1.75f], [4, 4.1f, 2.2f], fur, V(0, 1, .25f)).On("leg1L").Blend(1.6f).Comb(0, -.35f, -1).Pair(); s.Ball(V(3.9f, 8, -3.6f), V(1.9f, 3.9f, 3.6f), fur).On("leg1L").Blend(1.6f).Comb(0, -.5f, -1).Pair();
        s.Loft([V(5.2f, 7.2f, 1.8f), V(4.8f, 4.7f, -1.2f), V(4.3f, 2.3f, -4.5f)], [1.75f, 1.4f, .95f], [1.9f, 1.6f, 1.1f], coat, V(0, .7f, .7f)).On("leg2L").Blend(.9f).Pair();
        s.Loft([V(2.4f, 22.6f, .5f), V(3.6f, 20.4f, .9f), V(3.9f, 17.2f, 1.4f)], [1.35f, 1.2f, .85f], [2, 1.6f, 1], coat, V(0, 0, 1)).On("arm1L").Blend(1.4f).Pair(); s.Loft([V(3.9f, 17.1f, 1.3f), V(3.3f, 16.8f, 3.5f), V(2.6f, 16.7f, 5.3f)], [.92f, .72f, .6f], null, coat).On("arm2L").Blend(.7f).Pair();
        s.Use("scut", melt: .9f).Ball(V(0, 6.2f, -8.5f), V(2, 2.2f, 1.9f), fur).On("tail1").Comb(0, .6f, -1); s.Ball(V(0, 7.6f, -9.1f), V(1.3f, 1.4f, 1.2f), fur).On("tail1").Comb(0, .9f, -1);

        // --- Feet ---
        s.Use("paws", melt: .5f, fine: .13f);
        s.Loft([V(4.2f, 2, -5.1f), V(4.15f, 1.5f, -2.3f), V(4.1f, 1.15f, 1)], [.95f, 1.15f, 1.35f], [1.3f, 1.2f, 1], sock).On("leg3L").Ends(.8f).Pair(); s.Paw(V(4.1f, 0, 2.2f), 1.5f, 1.7f, 2.2f, 4, sock, "leg3L", .75f, nail);
        s.Loft([V(2.75f, 16.75f, 4.9f), V(2.5f, 16.5f, 6.2f), V(2.35f, 15.9f, 7.2f)], [.68f, .85f, .75f], [.68f, .75f, .58f], sock).On("arm3L").Ends(.7f).Pair(); for (int i = 0; i < 4; i++) { float q = (i - 1.5f) * .46f; s.Loft([V(2.35f + q * .8f, 15.95f, 7), V(2.3f + q, 15.35f, 7.75f), V(2.28f + q * 1.05f, 14.75f, 7.85f)], [.3f, .33f, .22f], null, sock).Blend(.1f).On("arm3L").Pair(); s.Horn([V(2.28f + q * 1.05f, 14.7f, 7.95f), V(2.28f + q * 1.08f, 14.25f, 8.05f)], .13f, nail).On("arm3L").Pair(); }

        // --- Head: long and fine, high cheekbones, eyes that see behind ---
        s.Use("head", melt: 1, fine: .15f, keep: 1.6f);
        s.Loft([V(0, 31.3f, -.6f), V(0, 32.1f, .8f), V(0, 32.2f, 2.9f), V(0, 31.5f, 5.1f), V(0, 30.7f, 6.9f), V(0, 30.3f, 7.9f)], [1.9f, 2.75f, 2.7f, 1.95f, 1.4f, .95f], [2, 2.7f, 2.6f, 2.05f, 1.5f, 1], coat).On("head"); s.Ball(V(1.6f, 30.7f, 2.2f), V(1.5f, 1.9f, 2.2f), coat).On("head").Comb(.3f, -.5f, -1).Pair();
        s.Ball(V(.55f, 29.95f, 7.5f), V(.72f, .66f, .85f), coat).On("head").Blend(.22f).Comb(.5f, -.2f, -1).Pair(); s.Loft([V(0, 30, 4.9f), V(0, 29.35f, 6.4f), V(0, 29.2f, 7.4f)], [1.2f, .75f, .42f], [.8f, .5f, .34f], coat).On("head").Blend(.25f);
        s.Loft([V(1.2f, 33.5f, 5), V(2.1f, 33.7f, 4), V(2.6f, 33.1f, 2.3f)], [.25f, .38f, .25f], [.22f, .32f, .22f], coat).On("head").Blend(.8f).Pair();
        s.Loft([V(.08f, 29.7f, 8.3f), V(.65f, 29.38f, 7.95f), V(1.25f, 29.5f, 6.8f)], [.08f, .08f, .05f], null, line).Carve(.08f).Pair(); s.Loft([V(0, 30.4f, 8.55f), V(0, 29.65f, 8.4f)], [.08f, .09f], [.2f, .2f], line).Carve(.12f);
        s.Ball(V(0, 30.72f, 8.4f), V(.5f, .34f, .34f), nose).On("head").Blend(.1f); s.Ball(V(.24f, 30.6f, 8.68f), V(.13f, .09f, .2f), new Coat(Stuff.Skin, 0x181115)).Carve(.04f).Pair();
        s.Ball(V(2.2f, 32.4f, 4), V(1.15f, 1, 1.3f), new Coat(Stuff.Skin, 0x8FA2B6)).Paint(.8f, .45f).Pair(); s.Loft([V(1.75f, 31.9f, 5.2f), V(1.2f, 31.2f, 6.7f)], [.3f, .15f], null, new Coat(Stuff.Skin, 0x6A7C92)).Paint(.7f, .55f).Pair(); s.Ball(V(0, 30.3f, 7.9f), V(1.2f, .8f, 1), new Coat(Stuff.Skin, 0xCDBFB8)).Paint(.8f, .5f);
        s.Eye(V(2.02f, 32.4f, 4), .84f, V(.86f, .04f, .5f), 0x4F9AB8, Pupil.Round, 1, upper: 36, lower: 30, tilt: 8, joint: "head", glow: .12f, pit: 0x38343E);
        Sides(k => { for (int i = 0; i < 4; i++) { var a = V(k * .9f, 30.05f - .17f * i, 7.6f - .2f * (i % 2)); s.Whisker([a, a + V(k * 1.5f, .25f - .2f * i, .3f), a + V(k * 3.2f, 0 - .6f * i, -.2f)], .032f, new Coat(Stuff.Horn, 0xC6CBCC)); } });

        // --- Paint: a slate saddle down the back, a cream belly ---
        Painter shade = (ref Spot p) => { float c = Cloud(p.P, .22f), back = Smooth(.15f, .9f, -p.N.Z * .8f + p.N.Y * .3f) * Smooth(5, 9, p.P.Y); p.C = Mix(p.C, 0xA4B4C6, back * (.12f + .5f * c)); float belly = Smooth(.35f, .85f, p.N.Z) * Smooth(3.4f, 1.2f, MathF.Abs(p.P.X)) * Smooth(25, 21, p.P.Y); p.C = Mix(p.C, 0xD6CDB9, belly * .9f); p.C *= .93f + .14f * c; p.C = Mix(p.C, 0xCFC8B8, .5f * Smooth(6, 2.5f, p.P.Y)); };
        s.Use("trunk").Tint(shade); s.Use("head").Tint((ref Spot p) => { p.C *= .95f + .1f * Cloud(p.P, .4f); p.C = Mix(p.C, 0xA4B4C6, .4f * Smooth(.3f, 1, p.N.Y) * Smooth(4, 0, p.P.Z)); }); s.Use("paws").Tint((ref Spot p) => { p.C *= .86f + .24f * Cloud(p.P, .6f); p.C = Mix(p.C, 0x7E766C, .4f * Smooth(1.2f, .1f, p.P.Y)); });
        s.Use("trunk").Grow(24, p => p.P.Y < 7.5f && p.P.Z < -3 && MathF.Abs(p.P.X) < 3 || p.P.Y > 8 && p.P.Y < 15 && p.N.Z > .6f && MathF.Abs(p.P.X) < 2.5f ? .7f : 0, (p, c) => s.Lock(p.P - p.N * .15f, p.P + p.Flow * (1.8f + c) + p.N * .3f, .45f, fur, p.N, .3f, 3).Like("trunk"));

        // --- Ears: two long leaves, each bending at its middle ---
        s.Alone(s.Loft([V(1.2f, 33.2f, .8f), V(1.5f, 34.4f, .45f), V(1.8f, 36, .1f)], [.55f, .42f, .16f], null, stem)).On("earL").Pair(); s.Use("head"); s.Loft([V(1.2f, 33.4f, .9f), V(1.45f, 34.5f, .55f)], [1.15f, .55f], null, coat).On("head", "earL").Blend(1.6f).Comb(.1f, 1, -.1f).Pair();
        s.Spoon(V(1.55f, 33.9f, .55f), V(4.9f, 51.9f, -3.9f), 2.75f, leaf, V(-.4f, .12f, .9f), -1.1f, .8f, .56f, .8f, 14, 6).On("earL", "tipL").Tint((ref Spot p) => { float q = MathF.Abs(p.V * 2 - 1), rib = MathF.Abs(MathF.IEEERemainder(p.V * 9, 1)); p.C = Mix(p.C, 0x94BC88, .6f * Smooth(.18f, .02f, q)); p.C *= .88f + .26f * Smooth(.1f, .4f, rib); p.C = Mix(p.C, 0x1E4435, .5f * Smooth(.7f, 1, q)); p.C = Mix(p.C, 0xA9B46E, .5f * Smooth(.82f, 1, p.U)); p.C = Mix(p.C, 0xC9D6CC, .55f * Smooth(.12f, 0, p.U)); }).Pair();

        // --- The collar: two rows of woolly bracts, lying over each other like shingles ---
        Painter wool = (ref Spot p) => { float q = MathF.Abs(p.V * 2 - 1); p.C *= .84f + .24f * Smooth(0, .8f, p.U); p.C = Mix(p.C, 0x8F927C, .55f * Smooth(.3f, 0, p.U)); p.C = Mix(p.C, 0xF1EEDF, .35f * Smooth(.55f, 1, q)); p.C *= .93f + .12f * Noise(p.P * 1.6f); };
        foreach (var (row, n, y, len0, out_, drop) in new[] { (0, 13, 24.9f, 7.6f, .74f, .66f), (1, 12, 26.1f, 6.9f, .88f, .36f), (2, 11, 27.3f, 5.2f, .93f, -.06f), (3, 9, 27.9f, 3.6f, .86f, -.22f) }) for (int i = 0; i < n; i++) { float a = (i + .5f * row + .25f) / n * MathF.Tau, c = Noise(V(i * 3.7f, row * 5, 1)); var o = V(MathF.Sin(a), 0, MathF.Cos(a)); float back = Smooth(.1f, -1, o.Z), len = len0 * (1 - .42f * back) * (.84f + .32f * c); var at = V(0, y, .8f) + o * (2.3f - row * .35f); s.Spoon(at, at + o * len * out_ - Vector3.UnitY * len * (drop + .25f * back * row), 1.95f - .18f * row, felt, o * .6f + V(0, .9f, 0), .9f + .3f * c, .75f, .58f, .72f, 7, 4).On("neck1").Light(row * .05f - .05f).Tint(wool); }

        // --- The flower ---
        var c0 = V(0, 24.3f, 7.2f); var f = Vector3.Normalize(V(0, .22f, 1)); var fx = Vector3.UnitX; var fy = Vector3.Cross(f, fx);
        for (int ring = 0; ring < 2; ring++) for (int i = 0; i < 7; i++) { float a = (i + ring * .5f) / 7 * MathF.Tau + .25f, len = ring == 0 ? 5.2f : 3.5f; len *= .88f + .24f * Noise(V(i * 5.3f, ring * 9, 4)); var o = fx * MathF.Sin(a) + fy * MathF.Cos(a); s.Spoon(c0 + f * (ring * .45f) + o * .3f, c0 + f * (ring * .8f - .5f) + o * len, ring == 0 ? 1.4f : 1.1f, felt, f, .5f, .8f, .5f, .8f, 6, 4).On("bloom").Light(.03f + ring * .05f).Tint(wool); }
        s.Use("florets", melt: .12f, fine: .13f); for (int i = 0; i < 7; i++) { float a = i * MathF.Tau / 6; var o = i == 6 ? default : fx * MathF.Sin(a) + fy * MathF.Cos(a); s.Ball(c0 + f * (i == 6 ? 1.35f : 1.05f) + o * .98f, i == 6 ? .68f : .56f, gold).On("bloom"); } s.Tint((ref Spot p) => { var d = p.P - c0; p.C = Mix(p.C, 0xEBC35A, .6f * Smooth(.5f, 1, p.N.Z)); p.C *= .82f + .36f * Noise(p.P * 4.5f); }); s.Relief(.12f, p => Noise(p * 4.2f) * .14f);
    }
}
