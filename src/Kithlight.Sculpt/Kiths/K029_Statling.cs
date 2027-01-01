using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt; using static Kithlight.Sculpting.HandB;
namespace Kithlight.Sculpting;

/// <summary>Statling and Thunderquill: a badger-faced porcupine that gathers charge in its quills.</summary>
public static class Statling
{
    sealed record Coats(Coat Fur, Coat Leg, Coat Face, Coat Pad, Coat Nose, Coat Pit, Coat Claw, Coat Quill, Coat Spark, Coat Skin);
    static Coats Of(float hair) => new(new(Stuff.ShortFur, 0x3E4858, 0x2C323F, Hair: hair), new(Stuff.ShortFur, 0x262C38, 0x20252F, Hair: hair), new(Stuff.ShortFur, 0x55637A, 0x6C7480, Hair: hair * .5f), new(Stuff.Skin, 0x3B3535), new(Stuff.WetSkin, 0x2A2022, Gloss: .1f), new(Stuff.Skin, 0x14131A), new(Stuff.Horn, 0xB09A6C, 0x7D6C4E, Gloss: .15f), new(Stuff.Horn, 0x2A3140, null, Gloss: .2f), new(Stuff.Ember, 0xA6E4FF, Glow: 1), new(Stuff.Skin, 0x5B5057));

    /// <summary>The badger's head. o: the middle of the skull, k: how large.</summary>
    static void Head(Sculpt s, Vector3 o, float k, Coats c, float hair, bool old)
    {
        Vector3 H(float x, float y, float z) => o + V(x, y, z) * k; float[] W(params float[] w) => Array.ConvertAll(w, x => x * k);
        s.Use("head", melt: .9f * k, fine: .14f * k, keep: 1.7f); s.Ball(H(0, 0, 0), V(3.3f, 3.05f, 3.6f) * k, c.Face).On("head"); s.Loft([H(0, .1f, 1), H(0, -.35f, 4), H(0, -1.3f, 6.6f), H(0, -1.6f, 8)], W(2.9f, 2.05f, 1.35f, 1), W(2.75f, 2.05f, 1.35f, .95f), c.Face).On("head"); s.Ball(H(2.1f, -1, 1.4f), V(1.5f, 1.7f, 2.5f) * k, c.Face).On("head").Pair();
        s.Loft([H(0, -1.9f, 1), H(0, -2.5f, 4), H(0, -2.75f, 6.7f)], W(1.9f, 1.25f, .75f), W(1.1f, .8f, .5f), c.Face).On("jaw").Blend(.4f * k); s.Loft([H(.5f, 1.6f, 4.1f), H(1.75f, 1.7f, 3.5f), H(2.8f, 1, 2)], W(.4f, .62f, .4f), W(.3f, .46f, .3f), c.Face).Blend(.6f * k).On("head").Pair();
        s.Loft([H(0, -2.3f, 7.9f), H(.75f, -2.2f, 6.9f), H(1.45f, -1.75f, 4)], W(.1f, .13f, .05f), null, c.Pit).Carve(.12f * k).Pair(); s.Loft([H(0, -1.05f, 8), H(0, -1.15f, 8.7f), H(0, -1.75f, 8.75f)], W(.75f, .85f, .35f), W(.4f, .6f, .4f), c.Nose).On("head").Blend(.2f * k); s.Loft([H(.42f, -1.2f, 9.3f), H(.62f, -1.1f, 8.9f), H(.95f, -.9f, 8.3f)], W(.2f, .2f, .06f), null, c.Pit).Carve(.08f * k).Pair();
        Ear(s, [H(2.35f, 2, -.9f), H(2.95f, 3, -1.1f), H(3.25f, 3.7f, -1.2f)], W(1.05f, 1.05f, .6f), .3f * k, c.Face, c.Skin, V(.5f, .05f, 1), "earL");
        s.Tint((ref Spot p) =>
        {
            if (p.Stuff != Stuff.ShortFur) return; var q = (p.P - o) / k; q.X = MathF.Abs(q.X); Life(ref p, .5f / k, 0x3F4A5D, .5f); p.Hair *= Smooth(8, 1, q.Z) * .6f + .4f;
            float mid = Mix(1.55f, .55f, Smooth(0, 7.5f, q.Z)), stripe = Smooth(mid, mid + .35f, q.X) * Smooth(-4, -2, q.Z); To(ref p, 0xB9BBB4, stripe * .95f); To(ref p, 0x414E63, (1 - Smooth(mid - .4f, mid + .1f, q.X)) * .7f);                                  // the white blaze either side of a dark crown
            float line = (q.Y - (.75f - .30f * (q.Z - 3.1f))) / .85f; To(ref p, 0x1D222D, .96f * (1 - Smooth(.55f, 1.15f, MathF.Abs(line))) * Smooth(1.1f, 1.7f, q.X) * Smooth(-3.6f, -1.8f, q.Z) * Smooth(7.2f, 5.2f, q.Z)); To(ref p, 0x252B38, Smooth(-1.9f, -2.6f, q.Y) * Smooth(6.5f, 4, q.Z) * .8f);
            To(ref p, 0xC6C6BD, Smooth(3.1f, 3.5f, q.Y) * Smooth(1.8f, 2.2f, q.X) * .9f); To(ref p, 0x8C8A84, .7f * Spotted(q, V(0, -1.3f, 7.8f), V(1.6f, 1, 1), .6f));
        });
        s.Eye(H(1.72f, .72f, 3.45f), .70f * k, V(.70f, .05f, .68f), 0x2C6A88, Pupil.Round, .92f, old ? 23 : 30, old ? 24 : 27, 6, "head", .25f, 0x12141C);
        foreach (var (x, y, z) in new[] { (1.1f, -1.7f, 6.9f), (1.15f, -2, 6.5f), (1.2f, -1.5f, 6.3f) }) s.Whisker([H(x, y, z), H(x + 1.9f, y + .1f, z - .4f), H(x + 3.3f, y - .6f, z - 1.5f)], .035f * k, c.Quill).On("head").Pair();
        foreach (var (a, b, w) in new[] { (H(2.7f, -.8f, -.6f), H(3.9f, -2.9f, -2.4f), .8f), (H(2.4f, -1.9f, -.2f), H(3.2f, -4, -1.6f), .8f), (H(1.4f, -2.5f, .4f), H(1.9f, -4.6f, -.8f), .8f), (H(2.9f, .5f, -1), H(4.1f, -1.1f, -3), .8f) }) s.Lock(a, b, w * k, c.Face, V(.7f, 0, .5f), .25f * k).On("head").Like("head").Pair();
    }
    static readonly Painter Banded = (ref Spot p) => { To(ref p, 0x566079, .55f * Smooth(.12f, .3f, p.U) * Smooth(.52f, .36f, p.U)); To(ref p, 0xCDB98A, Smooth(.60f, .74f, p.U)); To(ref p, 0x7C6A4C, .7f * Smooth(.92f, 1, p.U)); };
    /// <summary>A thread of lightning from tip to tip.</summary>
    static void Arc(Sculpt s, Vector3[] through, float r, Coat spark, string joint)
    {
        var at = new List<Vector3>(); for (int i = 0; i + 1 < through.Length; i++) for (int j = 0; j < 4; j++) { float u = j / 4f; var p = Vector3.Lerp(through[i], through[i + 1], u); float jag = j == 0 ? 0 : 1; int n = i * 4 + j; at.Add(p + V((Noise(V(n * 1.7f, 0, 0)) - .5f) * 2.6f, (Noise(V(0, n * 1.7f, 5)) - .1f) * 1.9f, (Noise(V(3, 0, n * 1.7f)) - .5f) * 2.6f) * jag * r * 7); } at.Add(through[^1]);
        for (int i = 0; i + 1 < at.Count; i++) s.Whisker([at[i], at[i + 1]], r, spark, .8f).On(joint);
    }
    static void Quills(Sculpt s, Coats c, int count, float front, float back, float low, Func<Vector3, float> len, float r, int seed) => s.Grow(count, p => p.P.Z < front && p.P.Z > back && p.P.Y > low + Smooth(front - 4, front, p.P.Z) * 2 && p.N.Y > -.05f ? .25f + .75f * Smooth(-.05f, .5f, p.N.Y) : 0, (p, chance) =>
    {
        float l = len(p.P) * (.72f + .5f * chance), up = Smooth(0, 1, p.N.Y); var d = Vector3.Normalize(p.N * (.42f + .22f * chance) + V(p.P.X * .035f, .10f + .18f * up, -1)); var root = p.P - p.N * r * 1.5f; s.Whisker([root, root + d * l * .5f + p.N * l * .07f, root + d * l], r * (.8f + .4f * chance), c.Quill, .10f).Tint(Banded);
    }, seed);

    [Kith(29)] public static void Make(Sculpt s)
    {
        var c = Of(.55f); var fur = c.Fur;
        s.Joint("spine", "root", 0, 9.6f, -3, Anim.Spine).Joint("chest", "spine", 0, 9.4f, 2.6f, Anim.Chest).Joint("neck", "chest", 0, 9.6f, 6.6f, Anim.Neck).Joint("head", "neck", 0, 10.2f, 9.2f, Anim.Skull).Joint("jaw", "head", 0, 8.6f, 10.4f, Anim.Jaw, .35f).Joint("earL", "head", 2.35f, 12, 9.1f, Anim.Ear, .6f);
        s.Joint("fore1L", "chest", 3.5f, 9, 4.6f, Anim.Hip).Joint("fore2L", "fore1L", 4.3f, 5.6f, 3.8f, Anim.Knee).Joint("fore3L", "fore2L", 4.1f, 1.9f, 5.2f, Anim.Foot).Joint("hind1L", "root", 3.7f, 8.8f, -6.4f, Anim.Hip).Joint("hind2L", "hind1L", 4.9f, 5.6f, -4.4f, Anim.Knee).Joint("hind3L", "hind2L", 4.6f, 1.9f, -7, Anim.Foot).Joint("tail1", "root", 0, 8.6f, -11, Anim.Link, .6f);
        s.Use("trunk", melt: 1.8f, fine: .22f); s.Loft([V(0, 8.2f, -12), V(0, 9.4f, -8.8f), V(0, 10.4f, -3), V(0, 9.9f, 2.6f), V(0, 9.7f, 6.4f), V(0, 10.1f, 9.4f)], [2, 4.8f, 5.9f, 5.2f, 3.9f, 3], [2, 4.6f, 5.7f, 5, 3.9f, 3], fur).On("root", "spine", "chest", "neck", "head"); s.Loft([V(0, 8.6f, -11), V(0, 8, -13.6f), V(0, 6.9f, -15.4f)], [1.7f, 1.2f, .4f], null, fur).On("tail1").Blend(1);
        s.Loft([V(3, 10, 4.2f), V(4, 7.2f, 4.6f), V(4.3f, 5.2f, 4), V(4.15f, 2.6f, 4.9f)], [2, 2.25f, 1.9f, 1.55f], [2.5f, 2.6f, 2.1f, 1.6f], fur, V(0, 0, 1)).On("fore1L", "fore2L", "fore3L").Pair(); s.Loft([V(3.2f, 9.4f, -6.8f), V(4.5f, 7, -5.4f), V(5, 5.2f, -4.8f), V(4.7f, 2.7f, -6.9f)], [2.2f, 2.5f, 2.1f, 1.5f], [3.3f, 3.6f, 2.5f, 1.7f], fur, V(0, 0, 1)).On("hind1L", "hind2L", "hind3L").Pair();
        s.Tint((ref Spot p) => { Life(ref p, .3f, 0x2A313E, .6f); To(ref p, 0x667184, .35f * Smooth(.5f, .8f, Noise(p.P * .5f)) * Smooth(0, .8f, MathF.Abs(p.N.X))); To(ref p, 0x232832, Smooth(4.5f, 2.4f, p.P.Y) * .8f); To(ref p, 0x252A35, .6f * Smooth(-.2f, -.8f, p.N.Y)); });
        Quills(s, c, 170, 7.4f, -11.5f, 9, p => Mix(4.4f, 9.6f, Smooth(7, -3, p.Z)) * Mix(.62f, 1, Smooth(9, 14, p.Y)), .33f, 3);
        s.Use("feet", melt: .5f, fine: .16f, keep: 1.2f); Paw(s, V(4.15f, 0, 5.3f), 1.75f, c.Pad, c.Claw, "fore3L", 4, .75f, .15f, .1f); s.Loft([V(4.15f, 2.9f, 4.9f), V(4.15f, 1.5f, 5.2f)], [1.35f, 1.35f], null, c.Leg, V(0, 0, 1)).On("fore3L").Pair(); Paw(s, V(4.7f, 0, -6.6f), 1.75f, c.Pad, c.Claw, "hind3L", 4, .6f, .15f, .12f); s.Loft([V(4.7f, 2.9f, -7), V(4.7f, 1.5f, -6.8f)], [1.3f, 1.35f], null, c.Leg, V(0, 0, 1)).On("hind3L").Pair(); s.Tint((ref Spot p) => { if (p.Stuff == Stuff.Skin) Life(ref p, .8f, 0x5A4F4C, .6f); });
        Head(s, V(0, 10.9f, 9.9f), 1, c, .5f, false);
        // a young one's topknot, and the stiff fan of its tail
        foreach (var (x, y, z, l) in new[] { (0f, 13.7f, 9.6f, 3.4f), (.9f, 13.5f, 9.4f, 3.1f), (1.7f, 13, 9.1f, 2.6f), (.5f, 13.9f, 8.2f, 3.8f), (1.4f, 13.4f, 7.8f, 3.6f) }) { var q = s.Whisker([V(x, y - .5f, z), V(x * 1.25f, y + l * .45f, z - l * .35f), V(x * 1.5f, y + l * .7f, z - l * .9f)], .27f, c.Quill, .1f).On("head").Tint(Banded); if (x > 0) q.Pair(); }
        foreach (float x in new[] { 0, .7f, 1.4f }) { var q = s.Whisker([V(x * .6f, 7.9f, -12.6f), V(x * 1.3f, 7.6f, -15.4f), V(x * 2, 6.6f, -17.8f)], .32f, c.Quill, .1f).On("tail1").Tint(Banded); if (x > 0) q.Pair(); }
        Arc(s, [V(-5.2f, 16.8f, -11.5f), V(-2.4f, 18.9f, -12.4f), V(.8f, 18.9f, -10.8f)], .11f, c.Spark, "spine");
    }
    [Kith(30)] public static void Grown(Sculpt s)
    {
        var c = Of(.7f); var fur = c.Fur;
        s.Joint("spine", "root", 0, 20.4f, -4, Anim.Spine).Joint("chest", "spine", 0, 20.6f, 4, Anim.Chest).Joint("neck", "chest", 0, 22.6f, 9, Anim.Neck).Joint("head", "neck", 0, 26, 13, Anim.Skull).Joint("jaw", "head", 0, 24.4f, 15.6f, Anim.Jaw, .35f).Joint("earL", "head", 3.2f, 28.8f, 13.4f, Anim.Ear, .6f);
        s.Joint("fore1L", "chest", 4.6f, 19.4f, 7, Anim.Hip).Joint("fore2L", "fore1L", 5.4f, 11.6f, 5.6f, Anim.Knee).Joint("fore3L", "fore2L", 5.5f, 3, 7.4f, Anim.Foot).Joint("hind1L", "root", 4.9f, 18.4f, -8.8f, Anim.Hip).Joint("hind2L", "hind1L", 6.4f, 11.4f, -5.4f, Anim.Knee).Joint("hind3L", "hind2L", 6.2f, 3, -9.6f, Anim.Foot).Joint("tail1", "root", 0, 18.6f, -15, Anim.Link, .6f);
        s.Use("trunk", melt: 2.4f, fine: .3f); s.Loft([V(0, 17.6f, -16.4f), V(0, 19.4f, -12), V(0, 20.8f, -4), V(0, 20.8f, 4), V(0, 21.6f, 9.4f)], [2.6f, 6.2f, 7, 6.8f, 5], [2.7f, 6, 6.6f, 7, 5.6f], fur).On("root", "spine", "chest"); s.Loft([V(0, 21.4f, 7.4f), V(0, 24.2f, 11), V(0, 26.6f, 14)], [5.2f, 4.4f, 3.7f], [6, 4.8f, 3.8f], fur, V(0, .7f, -.7f)).On("chest", "neck", "head"); s.Loft([V(0, 18.6f, -15), V(0, 17.6f, -18.4f), V(0, 16, -20.6f)], [2.2f, 1.6f, .5f], null, fur).On("tail1").Blend(1.2f);
        s.Loft([V(3.6f, 22, 6.4f), V(5, 16.6f, 7.2f), V(5.5f, 11.8f, 6), V(5.55f, 7.4f, 6.6f), V(5.5f, 3.6f, 7.2f)], [2.3f, 3, 2.3f, 1.85f, 1.9f], [3.6f, 3.9f, 2.8f, 2.1f, 2], fur, V(0, 0, 1)).On("fore1L", "fore2L", "fore3L").Pair(); s.Loft([V(3.8f, 20.6f, -9.8f), V(5.6f, 15.4f, -7.6f), V(6.5f, 11.2f, -6)], [2.6f, 3.4f, 2.4f], [4.6f, 4.9f, 3], fur, V(0, 0, 1)).On("hind1L").Pair(); s.Loft([V(6.5f, 11.4f, -6), V(6.35f, 7.4f, -8.6f), V(6.25f, 3.8f, -9.8f)], [2.3f, 1.8f, 1.8f], [2.9f, 2, 1.9f], fur, V(0, 0, 1)).On("hind2L", "hind3L").Blend(1.2f).Pair();
        s.Tint((ref Spot p) => { Life(ref p, .2f, 0x252B38, .6f); To(ref p, 0x667184, .35f * Smooth(.5f, .8f, Noise(p.P * .34f)) * Smooth(0, .8f, MathF.Abs(p.N.X))); To(ref p, 0x1E222C, Smooth(8, 3, p.P.Y) * .8f); To(ref p, 0x232833, .6f * Smooth(-.2f, -.8f, p.N.Y)); });
        Quills(s, c, 210, 9, -16, 20, p => Mix(8, 19, Smooth(9, -3, p.Z)) * Mix(.62f, 1, Smooth(20, 27, p.Y)), .46f, 5);
        s.Use("feet", melt: .7f, fine: .2f, keep: 1.2f); Paw(s, V(5.5f, 0, 7.6f), 2.3f, c.Pad, c.Claw, "fore3L", 4, .85f, .16f, .08f); s.Loft([V(5.5f, 3.9f, 7.1f), V(5.5f, 1.9f, 7.5f)], [1.75f, 1.8f], null, c.Leg, V(0, 0, 1)).On("fore3L").Pair(); Paw(s, V(6.25f, 0, -9.2f), 2.3f, c.Pad, c.Claw, "hind3L", 4, .7f, .16f, .1f); s.Loft([V(6.25f, 3.9f, -9.8f), V(6.25f, 1.9f, -9.5f)], [1.7f, 1.75f], null, c.Leg, V(0, 0, 1)).On("hind3L").Pair(); s.Tint((ref Spot p) => { if (p.Stuff == Stuff.Skin) Life(ref p, .6f, 0x5A4F4C, .6f); });
        Head(s, V(0, 27.2f, 14.6f), 1.32f, c, .6f, true);
        // the crest: spears that stand up between the ears, and a mane down the throat
        foreach (var (x, y, z, l) in new[] { (0f, 31, 14.6f, 11f), (1.1f, 30.8f, 14.2f, 10), (2.2f, 30.3f, 13.6f, 8.6f), (.6f, 31, 12.6f, 11.5f), (1.8f, 30.4f, 12, 10.4f), (3, 29.4f, 11.8f, 8) }) { var q = s.Whisker([V(x, y - .9f, z), V(x * 1.6f, y + l * .5f, z - l * .28f), V(x * 2.3f, y + l * .82f, z - l * .78f)], .46f, c.Quill, .08f).On("head").Tint(Banded); if (x > 0) q.Pair(); }
        foreach (float x in new[] { 0, 1.1f, 2.2f }) { var q = s.Whisker([V(x * .6f, 17.6f, -17), V(x * 1.3f, 17, -21), V(x * 2, 15.4f, -24.4f)], .46f, c.Quill, .1f).On("tail1").Tint(Banded); if (x > 0) q.Pair(); }
        foreach (var (x, y, z) in new[] { (0f, 23.6f, 16f), (1.6f, 23.4f, 15.4f), (3, 23.4f, 14), (.8f, 20.6f, 14.8f), (2.5f, 20.4f, 13.6f), (4.2f, 20.6f, 11.6f), (0, 18, 13.6f), (1.7f, 17.6f, 12.8f) }) { var q = s.Lock(V(x, y, z - 1.2f), V(x * 1.1f, y - 5, z - 1.4f), 1.2f, fur, V(x * .2f, .1f, 1), .7f).On(y > 22 ? "neck" : "chest"); if (x > 0) q.Pair(); }
        Arc(s, [V(-8, 33.6f, -19.5f), V(-3.4f, 37.4f, -20.6f), V(1.6f, 37.8f, -18.8f), V(6, 35.4f, -19.6f)], .17f, c.Spark, "spine"); Arc(s, [V(3.4f, 36.8f, 5.6f), V(0, 40, 6), V(-3, 37.2f, 5.4f)], .12f, c.Spark, "head");
    }
}
