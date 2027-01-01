using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A small storm-coloured badger of a thing that lives inside a tumbleweed, and takes it along.</summary>
public static class Tussle
{
    [Kith(40)] public static void Make(Sculpt s)
    {
        var fur = new Coat(Stuff.ShortFur, 0x3D4F70, 0x232D4A, Hair: .55f); var face = new Coat(Stuff.ShortFur, 0x445878, 0x28334F, Hair: .26f); var root = new Coat(Stuff.Moss, 0x38261C, 0x1E1412); var briar = new Coat(Stuff.Bark, 0x6E5235, 0x443022); var pale = new Coat(Stuff.Bark, 0x9C7E52, 0x5E452C); var husk = new Coat(Stuff.Leaf, 0x86683E, 0x574027); var green = new Coat(Stuff.Leaf, 0x66783A, 0x42522A); var nose = new Coat(Stuff.WetSkin, 0x15151E); var pit = new Coat(Stuff.Skin, 0x10121E); var claw = new Coat(Stuff.Horn, 0xC2A878, 0x6E5A42); var spark = new Coat(Stuff.Ember, 0x9FDDFF, Glow: 1);

        s.Joint("chest", "root", 0, 9.4f, 3, Anim.Chest).Joint("neck1", "chest", 0, 10.2f, 4.6f, Anim.Neck).Joint("head", "neck1", 0, 10.9f, 6.4f, Anim.Skull).Joint("jaw", "head", 0, 9.3f, 7.2f, Anim.Jaw, .4f).Joint("earL", "head", 3.1f, 13.6f, 5.6f, Anim.Ear);
        s.Joint("fore1L", "chest", 3.4f, 7.4f, 3.2f, Anim.Hip).Joint("fore2L", "fore1L", 4.5f, 4.2f, 3, Anim.Knee).Joint("fore3L", "fore2L", 4.5f, 1.6f, 4.2f, Anim.Foot); s.Joint("hind1L", "root", 3.4f, 7.2f, -3.6f, Anim.Hip).Joint("hind2L", "hind1L", 4.6f, 4.4f, -2.6f, Anim.Knee).Joint("hind3L", "hind2L", 4.5f, 1.6f, -4.6f, Anim.Foot);
        s.Joint("looseL", "root", 6, 14, -5, Anim.Hang, .6f).Joint("top", "root", 0, 19, -2, Anim.Hang, .5f);

        // --- The animal: low, broad, strong in the shoulder ---
        s.Use("trunk", melt: 1.5f); s.Loft([V(0, 8.2f, -5.4f), V(0, 9, -1.5f), V(0, 9.4f, 2.4f), V(0, 10.1f, 5)], [3.4f, 4.8f, 4.9f, 3.8f], [3.4f, 4.4f, 4.5f, 3.7f], fur).On("root", "chest"); s.Loft([V(0, 9.8f, 3.6f), V(0, 10.7f, 6.4f)], [4.1f, 3.6f], [4.1f, 3.5f], fur).On("neck1", "head");
        s.Loft([V(2.8f, 8.4f, 3), V(4, 6.4f, 3), V(4.5f, 4.2f, 3)], [2, 2.1f, 1.7f], [2.5f, 2.4f, 1.8f], fur, V(0, 0, 1)).On("fore1L").Pair(); s.Loft([V(4.5f, 4.3f, 3), V(4.6f, 2.8f, 3.6f), V(4.5f, 1.5f, 4.2f)], [1.75f, 1.6f, 1.45f], null, fur, V(0, 0, 1)).On("fore2L").Pair();
        s.Loft([V(2.8f, 7.6f, -4), V(4, 6.2f, -3.4f), V(4.6f, 4.4f, -2.8f)], [2.2f, 2.4f, 1.8f], [3, 2.9f, 2.1f], fur, V(0, 0, 1)).On("hind1L").Pair(); s.Loft([V(4.6f, 4.4f, -2.9f), V(4.6f, 3, -3.8f), V(4.5f, 1.5f, -4.6f)], [1.8f, 1.6f, 1.4f], null, fur, V(0, 0, 1)).On("hind2L").Pair();
        s.Use("paws", melt: .5f, fine: .1f); foreach (var (z, j) in new[] { (4.9f, "fore3L"), (-4.2f, "hind3L") }) { s.Loft([V(4.5f, 2.3f, z - .7f), V(4.55f, 1.2f, z - .5f)], [1.45f, 1.5f], null, face, V(0, 0, 1)).On(j).Pair(); s.Paw(V(4.6f, 0, z), 1.95f, 1.75f, 2.2f, 4, face, j, 1.05f, claw, .14f); }

        // --- Head: short and wide, a dark mask with a pale blaze, small ears in dry sheaths ---
        s.Use("head", melt: .9f, fine: .11f, keep: 1.8f);
        s.Loft([V(0, 11.1f, 4), V(0, 11.5f, 6), V(0, 11.2f, 8.2f), V(0, 10.25f, 10.1f), V(0, 9.85f, 11.5f)], [3.6f, 4.1f, 3.4f, 2.05f, 1.5f], [3, 3.05f, 2.65f, 1.85f, 1.3f], face).On("head"); s.Ball(V(2.7f, 10.1f, 7.1f), V(1.7f, 1.8f, 2.1f), face).On("head").Comb(.4f, -.3f, -1).Pair(); s.Ball(V(.72f, 9.3f, 10.9f), V(1, .8f, 1.15f), face).On("head").Blend(.3f).Comb(.6f, -.2f, -1).Pair();
        s.Loft([V(.8f, 12.6f, 9.5f), V(2.3f, 13.1f, 8.6f), V(3.8f, 12.9f, 6.9f)], [.5f, .85f, .5f], [.45f, .7f, .45f], face).On("head").Blend(.8f).Pair(); s.Ball(V(0, 10.45f, 11.95f), V(.95f, .65f, .55f), nose).On("head").Blend(.12f); s.Ball(V(.46f, 10.35f, 12.4f), V(.22f, .17f, .35f), pit).Carve(.06f).Pair(); s.Loft([V(0, 9.9f, 12.2f), V(0, 9.1f, 12)], [.09f, .09f], null, pit).Carve(.12f);
        s.Loft([V(1.15f, 11.9f, 10), V(2.5f, 11.5f, 8.9f), V(3.9f, 11.3f, 7)], [.7f, 1.25f, .8f], [.7f, 1.15f, .8f], pit).Paint(.9f, .9f).Pair(); s.Loft([V(0, 11.9f, 11), V(0, 13.2f, 9.2f), V(0, 14.5f, 6.6f), V(0, 14.2f, 4)], [.3f, .55f, .8f, .6f], [1, 1, 1, 1], new Coat(Stuff.Skin, 0x93A8C4)).Paint(.8f, .75f); s.Ball(V(1.9f, 8.9f, 9.2f), V(1.2f, .7f, 1.8f), new Coat(Stuff.Skin, 0x93A8C4)).Paint(.8f, .5f).Pair();
        s.Eye(V(2.2f, 11.68f, 8.85f), .8f, V(.62f, .12f, .78f), 0xE0A424, Pupil.Round, .88f, upper: 27, lower: 24, tilt: 9, joint: "head", glow: .35f, pit: 0x0C0D16);
        s.Use("jaw", melt: .5f, fine: .11f); s.Loft([V(0, 9.3f, 6.6f), V(0, 8.6f, 8.8f), V(0, 8.55f, 11)], [2.1f, 1.55f, .9f], [1.1f, .75f, .5f], face).On("jaw"); s.Tint((ref Spot p) => p.C = Mix(p.C, 0x93A8C4, .45f * Smooth(8, 10, p.P.Z)));
        s.Spoon(V(2.6f, 12.9f, 6.9f), V(5.7f, 17.6f, 6.3f), 1.35f, new Coat(Stuff.Skin, 0x35466C), V(.15f, .25f, 1), -.25f, 1, .42f, .8f).On("earL").Tint((ref Spot p) => p.C = Mix(p.C, 0x6C80A4, .6f * Smooth(.5f, 1, MathF.Abs(p.V * 2 - 1)))).Pair(); s.Spoon(V(2.7f, 12.6f, 6.6f), V(4.6f, 18.6f, 5.6f), 1.35f, husk, V(.1f, .1f, 1), -.5f, 1.1f, .4f, .85f).On("earL").Tint(Dry).Pair();

        // --- A dry mane where the animal ends and the weed begins ---
        for (int i = 0; i < 19; i++) { float a = (i + .5f) / 19 * MathF.Tau, c = Noise(V(i * 3.1f, 2, 7)); var o = V(MathF.Sin(a), MathF.Cos(a), 0); if (MathF.Cos(a) > .55f && i % 2 == 0) continue; var at = V(0, 10.9f, 5.6f - .5f * (i % 2)) + o * 3.2f; s.Spoon(at, at + o * (3.8f + 2.4f * c) + V(0, 0, 1.6f - 2.4f * c), .75f + .25f * c, i % 7 == 3 ? green : husk, V(0, 0, 1) + o * .2f, .5f, 1, .42f, .8f, 5, 2).On("neck1").Light((c - .5f) * .4f).Tint(Dry); }

        // --- The weed: a matted heart, and stems wound round it every way the wind blew ---
        s.Use("heart", melt: 1); s.Ball(V(0, 11, -1.6f), V(6.9f, 6.9f, 6.3f), root).On("root").Comb(0, 1, 0); s.Relief(.9f, p => { var c = Cells(p * .42f); return .8f * (1 - Smooth(0, .4f, c.Edge)) + (Noise(p * 1.1f) - .5f) * .5f; }); s.Tint((ref Spot p) => { var c = Cells(p.P * .42f); p.C *= .55f + .7f * c.Piece; p.C = Mix(p.C, 0x6E4E2C, .5f * Smooth(.3f, .6f, c.Edge) * c.Piece); });
        var q = new Random(40); var mid = V(0, 11.1f, -1.5f); var win = Vector3.Normalize(V(0, .05f, 1)); int k = 0;
        for (int i = 0; i < 27; i++)
        {
            float big = i < 9 ? 1 : i < 18 ? .68f : .42f, turn = 2.6f + q.NextSingle() * 2.2f; var at = Round(q, mid, V(8.6f, 8.5f, 8) * (i < 9 ? .97f : 1.02f + .06f * q.NextSingle()), win, .74f, turn); for (int j = 0; j < at.Length; j++) at[j].Y = MathF.Max(at[j].Y, 1.7f); var c = i % 5 == 2 ? pale : briar; if (i % 11 == 6) c = new Coat(Stuff.Bark, 0x6F7A3C, 0x434C26);
            s.Alone(s.Loft(at, [.16f * big, .58f * big, .66f * big, .60f * big, .5f * big, .14f * big], null, c)).On("root").Light((q.NextSingle() - .5f) * .25f).Ends(.5f);
            for (int j = 1; j < at.Length - 1; j++) { if (q.NextSingle() > .62f) continue; var o = Vector3.Normalize(at[j] - mid); var along = Vector3.Normalize(at[j + 1] - at[j - 1]); var b = Vector3.Lerp(at[j], at[j + 1], q.NextSingle() * .5f); float len = (1.0f + q.NextSingle() * .9f) * (.6f + .4f * big); s.Whisker([b, b + o * len * .55f + along * len * .12f, b + o * len + along * len * .6f], .30f * (.5f + .5f * big), c, .04f).On("root").Light(.08f); k++; }
        }
        // Ends that have come loose, leaves that still hold on
        for (int i = 0; i < 15; i++) { var d = Vector3.Normalize(V(q.NextSingle() * 2 - 1, q.NextSingle() * 1.5f - .45f, q.NextSingle() * 1.7f - 1.25f)); if (Vector3.Dot(d, win) > .45f) continue; var b = mid + d * 8.2f; var sw = Vector3.Normalize(Vector3.Cross(d, V(q.NextSingle() - .5f, 1, q.NextSingle() - .5f))); s.Whisker([b - sw * 1.4f, b + d * .9f, b + d * 2 + sw * 1.1f, b + d * (2.5f + 1.3f * q.NextSingle()) + sw * 2.6f], .2f, briar, .15f).On(d.X > .2f ? "looseL" : d.X < -.2f ? "looseR" : "top"); }
        for (int i = 0; i < 13; i++) { var d = Vector3.Normalize(V(q.NextSingle() * 2 - 1, q.NextSingle() * 1.4f - .5f, q.NextSingle() * 1.6f - 1.1f)); if (Vector3.Dot(d, win) > .5f) continue; var b = mid + d * 8.5f; var sw = Vector3.Normalize(Vector3.Cross(d, V(q.NextSingle() - .5f, q.NextSingle() - .5f, 1))); s.Spoon(b, b + d * 1.3f + sw * (2.2f + q.NextSingle() * 1.2f), .62f, i % 3 == 0 ? husk : green, d, .4f, .8f, .45f, .9f, 5, 2).On("root").Tint(Dry); }
        s.Spoon(V(.3f, 19.2f, -2.4f), V(-.4f, 23.1f, -3.2f), 1.05f, green, V(.3f, .1f, 1), .4f, .8f, .45f, .9f, 6, 4).On("top").Tint(Dry); s.Spoon(V(.2f, 19.2f, -2.6f), V(2.4f, 21.6f, -4), .8f, green, V(-.3f, .5f, 1), .4f, .8f, .45f, .9f, 6, 4).On("top").Light(-.1f).Tint(Dry);

        // --- What the wind rubbed out of it ---
        foreach (var (a, b, c, d) in new[] { (V(6.4f, 15.2f, 2.2f), V(7.6f, 16, 1.2f), V(7.4f, 17.3f, 1.6f), V(8.9f, 18.4f, .4f)), (V(-7.6f, 13.2f, -4), V(-8.9f, 13.2f, -4.8f), V(-8.9f, 14.7f, -4.9f), V(-10.3f, 15.3f, -6)), (V(-3, 18, .8f), V(-3.9f, 19, .9f), V(-3.5f, 20, .3f), V(-4.8f, 21.4f, .5f)), (V(7.9f, 8, -3.6f), V(9.2f, 7.9f, -4), V(9.2f, 6.7f, -4.6f), V(10.6f, 6.2f, -4.6f)) }) { s.Bolt([a, b, c, d], u => .24f * (1 - u * .9f), spark, 1, Vector3.Normalize(V(.2f, .3f, 1))).On("root"); s.Bolt([b, b + (d - c) * .5f + V(0, -.5f, 0), b + (d - c) * .9f], u => .13f * (1 - u * .9f), spark, 1, Vector3.Normalize(V(.2f, .3f, 1))).On("root"); }

        s.Use("trunk").Tint((ref Spot p) => { float c = Cloud(p.P, .45f); p.C *= .84f + .32f * c; p.C = Mix(p.C, 0x5E759C, .4f * Smooth(.3f, 1, p.N.Y)); }); s.Use("paws").Tint((ref Spot p) => { p.C *= .8f + .35f * Cloud(p.P, .7f); p.C = Mix(p.C, 0x3A3A44, .55f * Smooth(1.3f, 0, p.P.Y)); });
        s.Use("head").Tint((ref Spot p) => p.C *= .88f + .24f * Cloud(p.P, .6f)).Grow(16, p => p.P.Z < 7.4f && p.P.Z > 5 && p.P.Y < 12.5f ? 1 : 0, (p, c) => s.Lock(p.P - p.N * .1f, p.P + p.Flow * (1.2f + c * .6f) + p.N * .5f, .32f, face, p.N, .25f, 3).Like("head"));
    }
    static void Dry(ref Spot p) { float q = MathF.Abs(p.V * 2 - 1); p.C *= .80f + .3f * Noise(p.P * 1.1f); p.C = Mix(p.C, 0xD0AC6C, .45f * Smooth(.3f, 0, q)); p.C = Mix(p.C, 0x5A3C22, .5f * Smooth(.3f, 0, p.U)); p.C = Mix(p.C, 0x6B4526, .55f * Smooth(.75f, 1, p.U)); }
}
