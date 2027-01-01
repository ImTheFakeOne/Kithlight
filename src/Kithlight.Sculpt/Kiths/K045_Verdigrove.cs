using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>An old tortoise of root and moss whose shell is a garden cage. The garden has long since come out between the bars.</summary>
public static class Verdigrove
{
    static readonly uint[] Greens = [0x3E6B30, 0x547F36, 0x2F5530, 0x6C9340, 0x48742F];
    [Kith(45)] public static void Make(Sculpt s)
    {
        var patina = new Coat(Stuff.Clay, 0x4E8A7A, 0x2E5C54); var copper = new Coat(Stuff.Metal, 0xA8643C, 0x6A3A26, Gloss: .1f); var moss = new Coat(Stuff.Moss, 0x1F3A22, 0x12241A); var wood = new Coat(Stuff.Bark, 0x7C6144, 0x4A3728); var horn = new Coat(Stuff.Horn, 0xA08C6C, 0x5E4C3A); var green = new Coat(Stuff.Moss, 0x5E7A30, 0x3C5526); var leaf = new Coat(Stuff.Leaf, 0x4C7C34, 0x2E5A2C, Gloss: .1f); var vine = new Coat(Stuff.Leaf, 0x55692E, 0x3A4A26); var rose = new Coat(Stuff.Petal, 0xCE5A78, 0xA03A58); var pit = new Coat(Stuff.Skin, 0x10140E);

        s.Joint("chest", "root", 0, 18, 5, Anim.Chest, .5f).Joint("neck1", "chest", 0, 19.8f, 8, Anim.Neck).Joint("head", "neck1", 0, 21.4f, 13, Anim.Skull).Joint("jaw", "head", 0, 20.6f, 15, Anim.Jaw, .35f).Joint("gate", "root", 6, 21, 10.9f, Anim.Jaw, .5f, 0, V(0, 1, 0)).Joint("beard", "jaw", 0, 19, 18, Anim.Hang, .6f);
        foreach (var (n, k) in new[] { ("fore", 1f), ("hind", -1f) }) s.Joint(n + "1L", "root", 6, 13.5f, 5.6f * k, Anim.Hip).Joint(n + "2L", n + "1L", 9.9f, 7.4f, 7.6f * k, Anim.Knee).Joint(n + "3L", n + "2L", 8.7f, 2.8f, 7.5f * k, Anim.Foot);

        // --- Basin, bars and hoops: copper that has gone green, and is brown again where things rub ---
        s.Use("basin", melt: .6f); s.Loft([V(0, 9.2f, 0), V(0, 10, 0), V(0, 12.4f, 0), V(0, 14.8f, 0), V(0, 16.4f, 0)], [4.6f, 7.6f, 10.3f, 11.2f, 11.6f], null, patina, V(0, 0, 1)).Ends(.2f).On("root"); foreach (float y in new[] { 11.6f, 13.9f }) s.Ring(V(0, y, 0), Vector3.UnitY, y < 12 ? 9.7f : 11, .25f, .25f, patina).Blend(.3f).On("root");
        s.Use("lip", melt: .3f); s.Ring(V(0, 16.5f, 0), Vector3.UnitY, 11.9f, .95f, .8f, copper).On("root"); s.Ring(V(0, 17.2f, 0), Vector3.UnitY, 11.7f, .4f, .4f, copper).On("root"); s.Ring(V(0, 28, 0), Vector3.UnitY, 11.75f, .55f, .55f, copper).On("root"); s.Ring(V(0, 34.3f, 0), Vector3.UnitY, 7.9f, .48f, .48f, copper).On("root");
        float[] ys = [16.5f, 19.5f, 22.7f, 26, 29, 32, 34.6f, 37, 38.8f, 39.8f], rs = [11.6f, 12.1f, 12.25f, 12, 11.2f, 9.6f, 7.5f, 4.9f, 2.7f, 1.6f]; Vector3 Bar(float a, int i) => V(MathF.Sin(a) * rs[i], ys[i], MathF.Cos(a) * rs[i]); float Rad(float y) { int i = 0; while (i < 8 && ys[i + 1] < y) i++; return Lerp(rs[i], rs[i + 1], Math.Clamp((y - ys[i]) / (ys[i + 1] - ys[i]), 0, 1)); }
        for (int i = 0; i < 12; i++) { float a = i * MathF.Tau / 12; int from = i == 0 ? 4 : 0; s.Alone(s.Loft(Enumerable.Range(from, 10 - from).Select(k => Bar(a, k)).ToArray(), [.46f, .44f, .36f], null, patina)).On("root").Light(-.06f + .12f * Noise(V(i * 3, 1, 1))); if (i % 2 == 1) foreach (float k in new[] { 1f, -1 }) s.Whisker([Bar(a, 2), Bar(a + k * .10f, 2) + V(0, 1.2f, 0), Bar(a + k * .22f, 3) + V(0, -.2f, 0), Bar(a + k * .20f, 3) + V(0, 1.2f, 0), Bar(a + k * .09f, 3) + V(0, .8f, 0)], .22f, patina, .5f).On("root"); }
        s.Use("arch", melt: .2f); s.Loft([V(-5.8f, 16.6f, 10.6f), V(-6, 21, 11), V(-4.6f, 25.8f, 11.5f), V(0, 28.3f, 11.9f), V(4.6f, 25.8f, 11.5f), V(6, 21, 11), V(5.8f, 16.6f, 10.6f)], [.72f, .72f], null, patina).On("root"); s.Use("finial", melt: .25f); s.Loft([V(0, 38.6f, 0), V(0, 39.8f, 0), V(0, 40.8f, 0), V(0, 41.6f, 0), V(0, 42.7f, 0), V(0, 44.2f, 0), V(0, 46.6f, 0)], [2.6f, 2.3f, 1.1f, 1.15f, 1.75f, 1.1f, .1f], null, copper, V(0, 0, 1)).On("root");
        // the gate, hanging open
        var fan = Vector3.Normalize(V(.66f, 0, .75f)); var hinge = V(6.2f, 0, 11.1f); Vector3 Q(float u, float y) => hinge + fan * (u * 9.6f) + V(0, y, 0); s.Use("gate", melt: .2f); s.Loft([Q(0, 17.2f), Q(0, 21), Q(.06f, 24.6f), Q(.4f, 27.4f), Q(.8f, 26), Q(1, 22), Q(1, 17.2f)], [.5f, .5f], null, copper).On("gate"); s.Loft([Q(0, 17.3f), Q(1, 17.3f)], [.48f, .48f], null, copper).On("gate"); s.Loft([Q(0, 21.8f), Q(1, 21.8f)], [.36f, .36f], null, copper).On("gate"); foreach (var (u, y) in new[] { (.27f, 26.6f), (.52f, 27.2f), (.78f, 26.1f) }) s.Alone(s.Loft([Q(u, 17.3f), Q(u, y)], [.3f, .3f], null, patina)).On("gate");

        // --- The garden: a clipped dark heart, and everything it has put out since ---
        s.Use("garden", melt: 1.5f, keep: .6f); s.Loft([V(0, 15.5f, 0), V(0, 19, 0), V(0, 24, 0), V(0, 29, 0), V(0, 33.5f, 0), V(0, 37, 0), V(0, 38.6f, 0)], [9.6f, 10.5f, 10.6f, 9.7f, 7.2f, 3.8f, 1.6f], null, moss, V(0, 0, 1)).On("root"); s.Loft([V(0, 20.8f, 6), V(0, 21.6f, 15)], [5, 5.2f], [5.2f, 5.6f], moss).Carve(.8f); s.Relief(1, p => { var c = Cells(p * .34f); return .9f * (1 - Smooth(0, .45f, c.Edge)); });
        Painter green1 = (ref Spot p) => { float q = MathF.Abs(p.V * 2 - 1); p.C *= .74f + .36f * Noise(p.P * .5f); p.C = Mix(p.C, 0x9DB85E, .4f * Smooth(.25f, 0, q)); p.C = Mix(p.C, 0x26401F, .45f * Smooth(.3f, 0, p.U)); };
        s.Grow(230, p => p.P.Y > 16.8f && !(p.P.Z > 6 && MathF.Abs(p.P.X) < 5 && p.P.Y < 27) ? 1 : 0, (p, c) => { var d = Vector3.Normalize(p.N * (.45f + .5f * c) + V(0, .5f - c, 0) + Vector3.Cross(p.N, Vector3.UnitY) * (c * 2.6f % 1.4f - .7f)); s.Leaf(p.P - p.N * .2f, p.P + d * (2.1f + 1.3f * c), .72f + .35f * c, leaf with { Colour = Greens[(int)(c * 49) % 5] }, p.N + V(0, .3f, 0), .25f, 3).Tint(green1); }, 45);
        for (int i = 0; i < 11; i++) { float a = i * MathF.Tau / 11, c = Noise(V(i * 3.3f, 4, 4)); var o = V(MathF.Sin(a), 0, MathF.Cos(a)); s.Spoon(V(0, 39.4f, 0) + o * 1.2f, V(0, 38.6f - 1.8f * c, 0) + o * (5.4f + 1.5f * c), 1.15f, leaf with { Colour = Greens[(i * 3) % 5] }, V(0, 1, 0), 1.2f, .7f, .5f, .8f, 5, 2).On("root").Tint(green1); }

        // --- Vines over the bars, with leaves and roses ---
        var q = new Random(45); for (int i = 0; i < 7; i++)
        {
            float a = .75f + i * .82f, y = 37 - q.NextSingle() * 2; var pts = new List<Vector3>(); for (int k = 0; k < 8; k++) { float r = Rad(MathF.Max(y, 16.5f)) + .45f; if (y < 16.5f) r += .5f - (16.5f - y) * .22f; pts.Add(V(MathF.Sin(a) * r, y, MathF.Cos(a) * r)); a += (q.NextSingle() - .45f) * .42f; y -= 2.9f + q.NextSingle() * 1.1f; } s.Alone(s.Loft(pts, [.42f, .36f, .28f, .12f], null, vine)).On("root").Ends(.6f);
            Row(pts, 15, (k, u, at, al) => { var o = Vector3.Normalize(V(at.X, 0, at.Z)); var sd = Vector3.Normalize(Vector3.Cross(al, o)) * (k % 2 == 0 ? 1 : -1); float c = Noise(V(k * 2.2f, i * 5, 3)); if (k % 5 == 2 && u < .9f) { Rose(s, at + o * .35f, Vector3.Normalize(o + V(0, .25f, 0) + sd * .2f), 1.15f + .5f * c, rose, k); } else s.Leaf(at, at + sd * (1.7f + .8f * c) + o * (.7f + .5f * c) - V(0, .3f, 0), .78f + .25f * c, leaf with { Colour = Greens[(k + i) % 5 == 2 ? 3 : (k + i) % 5] }, o + V(0, .5f, 0), .3f, 3).On("root").Tint(green1); });
        }

        // --- Legs: old root, mossy where the rain falls, in copper anklets ---
        s.Use("legs", melt: 1.3f); foreach (var (n, k) in new[] { ("fore", 1f), ("hind", -1f) })
        {
            s.Loft([V(5, 13.8f, 4.9f * k), V(8, 11.4f, 6.6f * k), V(9.9f, 7.4f, 7.6f * k)], [3.9f, 3.9f, 2.85f], null, wood).On(n + "1L").Pair(); s.Loft([V(9.9f, 7.7f, 7.6f * k), V(9.4f, 5, 7.6f * k), V(8.7f, 2.6f, 7.5f * k)], [2.9f, 2.6f, 2.55f], null, wood).On(n + "2L").Blend(.9f).Pair(); s.Loft([V(8.7f, 3, 7.5f * k), V(8.7f, 1.2f, 7.8f * k)], [2.5f, 2.9f], null, wood).On(n + "3L").Ends(.4f).Pair();
            for (int i = 0; i < 4; i++) { float a = (-.95f + i * .62f) + .25f; var o = V(MathF.Sin(a), 0, MathF.Cos(a)); var b = V(8.7f, 1.3f, 7.8f * k); s.Loft([b + o * 1.4f, b + o * 3.1f - V(0, .1f, 0), b + o * 4.3f - V(0, .75f, 0)], [1.05f, .95f, .6f], [1.1f, .9f, .5f], wood).Blend(.3f).On(n + "3L").Pair(); s.Horn([b + o * 3.9f - V(0, .5f, 0), b + o * 5 - V(0, .6f, 0), b + o * 5.7f - V(0, 1.15f, 0)], .55f, horn).On(n + "3L").Pair(); }
            for (int i = 0; i < 3; i++) { float a = i * 2.1f + .4f; s.Loft([V(6 + MathF.Sin(a) * 3, 13.4f, (5.4f + MathF.Cos(a) * 3) * k), V(9 + MathF.Sin(a + .5f) * 3.3f, 9.4f, (7 + MathF.Cos(a + .5f) * 3.2f) * k), V(9.2f + MathF.Sin(a + 1) * 2.5f, 4.4f, (7.5f + MathF.Cos(a + 1) * 2.4f) * k)], [.7f, .75f, .4f], null, wood).On(n + "1L", n + "2L").Blend(.7f).Pair(); } // roots wound round
        }
        s.Relief(.6f, p => { float r = Noise(V(p.X * 1.25f, p.Y * .2f, p.Z * 1.25f)), f = Noise(V(p.X * .5f, p.Y * .12f, p.Z * .5f)); return .55f * (1 - Smooth(0, .16f, MathF.Abs(r - .5f))) + .35f * (1 - Smooth(0, .12f, MathF.Abs(f - .5f))); }); s.Tint(Rooted);
        s.Use("anklets", melt: .2f); foreach (var (n, k) in new[] { ("fore", 1f), ("hind", -1f) }) s.Ring(V(8.75f, 2.9f, 7.55f * k), V(-.15f, 1, 0), 2.95f, .6f, .6f, copper).On(n + "3L").Blend(0).Pair();
        foreach (var (n, k) in new[] { ("fore", 1f), ("hind", -1f) }) for (int i = 0; i < 4; i++) { var b = V(10.6f + i * .5f, 11.6f - 2 * i, (7.4f + (i % 2) * 1.6f) * k); s.Leaf(b, b + V(1.7f, .8f, (.6f - i * .4f) * k), .7f, leaf with { Colour = Greens[i] }, V(.3f, 1, 0), .25f, 3).On(n + (i < 2 ? "1L" : "2L")).Tint(green1).Pair(); }

        // --- Neck and head ---
        s.Use("head", melt: 1.1f, fine: .24f, keep: 1.6f); s.Loft([V(0, 18.6f, 3), V(0, 19.9f, 8), V(0, 21, 12), V(0, 21.3f, 15)], [4, 3.5f, 3, 3], [4, 3.5f, 3.1f, 3], wood).On("chest", "neck1", "head"); for (int i = 0; i < 4; i++) s.Ring(V(0, 20 + .34f * i, 8.6f + 1.3f * i), V(0, .26f, 1), 3.35f - .1f * i, .3f, .32f, wood).On("neck1").Blend(.5f);
        s.Loft([V(0, 21.9f, 12.8f), V(0, 22.9f, 15.2f), V(0, 22.9f, 17.8f), V(0, 22.1f, 20.4f), V(0, 21.3f, 22.2f), V(0, 20.6f, 23)], [2.9f, 3.75f, 3.5f, 2.55f, 1.6f, .6f], [2.7f, 2.9f, 2.6f, 2, 1.35f, .7f], wood, sq: 2.2f).On("head"); s.Loft([V(1.6f, 21.4f, 17.5f), V(2.3f, 21.1f, 15.8f)], [1.1f, 1.3f], null, wood).On("head").Pair();
        s.Loft([V(1.1f, 24.2f, 19.5f), V(2.8f, 24.7f, 18.4f), V(3.8f, 24.4f, 16)], [.45f, .95f, .7f], [.35f, .7f, .5f], wood).On("head").Blend(1.1f).Pair(); s.Loft([V(0, 24.9f, 18.6f), V(0, 25.4f, 16), V(0, 24.5f, 13)], [1.5f, 2.4f, 1.6f], [.7f, .9f, .8f], green).On("head").Blend(.9f);
        s.Relief(.3f, p => { float r = Noise(V(p.X * 1.5f, p.Y * 1.5f, p.Z * .3f)); return .26f * (1 - Smooth(0, .15f, MathF.Abs(r - .5f))) * Smooth(24.6f, 23.8f, p.Y); }); s.Tint(Rooted);
        s.Ball(V(.7f, 22.3f, 21.5f), V(.3f, .24f, .45f), pit).Carve(.15f).Pair(); s.Ball(V(3, 23.2f, 18.4f), V(1.3f, 1.2f, 1.5f), pit).Paint(.9f, .7f).Pair();
        s.Eye(V(2.55f, 23.2f, 18.35f), 1.05f, V(.74f, .02f, .67f), 0xD9962E, Pupil.Round, .88f, upper: 27, lower: 26, tilt: 2, joint: "head", glow: .35f, pit: 0x14160E);
        s.Use("beak", melt: .3f, fine: .2f); s.Loft([V(0, 21.5f, 19.6f), V(0, 21.1f, 21.8f), V(0, 20.3f, 23.2f), V(0, 19.3f, 23.5f)], [2.4f, 1.75f, .9f, .15f], [.9f, .9f, .7f, .2f], horn).On("head"); s.Tint((ref Spot p) => p.C *= .78f + .4f * Cloud(p.P, .5f));
        s.Use("jaw", melt: .8f, fine: .24f); s.Loft([V(0, 20.4f, 14), V(0, 19.9f, 17), V(0, 19.9f, 20), V(0, 20, 21.8f)], [2.7f, 2.85f, 2.1f, 1], [1.3f, 1.05f, .8f, .5f], wood).On("jaw"); s.Tint(Rooted);
        for (int i = 0; i < 13; i++) { float x = (i - 6) * .42f, c = Noise(V(i * 2.9f, 1, 5)); var b = V(x, 19.3f, 16.4f + (i % 3) * 1.4f - .12f * x * x); s.Lock(b, b + V(x * .3f, -2.8f - 2.6f * c, -.5f), .6f, green, V(x * .4f, 0, 1), .35f, 3).On("beard").Light(.1f * (c - .5f)); }
        // Antlers that were branches
        s.Use("antlers", melt: .3f, fine: .2f); s.Loft([V(2, 24, 13.9f), V(4.2f, 25.4f, 13), V(6, 27.6f, 13.2f), V(5.9f, 30, 14), V(4.7f, 31.4f, 15)], [1.05f, .85f, .68f, .5f, .2f], null, wood).On("head").Pair(); s.Loft([V(5.2f, 26.5f, 13.1f), V(7.2f, 27, 12.3f), V(8.3f, 28.6f, 12)], [.5f, .38f, .14f], null, wood).On("head").Pair(); s.Loft([V(6, 28.6f, 13.6f), V(7.2f, 30, 14.4f), V(7.3f, 31.4f, 15)], [.42f, .3f, .12f], null, wood).On("head").Pair(); s.Tint(Rooted);
        foreach (var (b, e) in new[] { (V(8.1f, 28.4f, 12), V(9.6f, 29.6f, 11.6f)), (V(7.3f, 31.2f, 14.9f), V(8.2f, 32.8f, 15.6f)), (V(4.8f, 31.2f, 14.9f), V(4, 33, 15.8f)), (V(6.4f, 27, 12.8f), V(7.8f, 25.8f, 13.6f)) }) s.Leaf(b, e, .62f, leaf with { Colour = Greens[3] }, V(.2f, .5f, 1), .25f, 3).On("head").Tint(green1).Pair();

        foreach (var k in new[] { "basin", "arch" }) s.Use(k).Tint((ref Spot p) => { float c = Cloud(p.P, .35f), run = Noise(V(p.P.X * .7f, p.P.Y * .12f, p.P.Z * .7f)); p.C *= .78f + .36f * c; p.C = Mix(p.C, 0x7DB49F, .35f * Smooth(.55f, .8f, run)); if (Smooth(.60f, .66f, Noise(p.P * .55f) * .6f + run * .4f) > .5f) { p.Stuff = Stuff.Metal; p.C = Rgb(0x8A5434) * (.8f + .4f * c); } });
        s.KeepEyes(); foreach (var k in new[] { "lip", "gate", "finial", "anklets" }) s.Use(k).Tint((ref Spot p) => { float c = Cloud(p.P, .4f); p.C *= .74f + .44f * c; float g = Smooth(.56f, .68f, Noise(p.P * .6f + V(5, 5, 5))); p.C = Mix(p.C, 0x4E8A7A, .8f * g); p.Gloss -= .8f * g; });
    }
    /// <summary>Bark: pale ridges, dark furrows, and moss wherever rain lies.</summary>
    static void Rooted(ref Spot p) { if (p.Stuff != Stuff.Bark) return; bool head = p.P.Z > 11.5f && p.P.Y > 17; float r = head ? Noise(new(p.P.X * 1.5f, p.P.Y * 1.5f, p.P.Z * .3f)) : Noise(new(p.P.X * 1.25f, p.P.Y * .2f, p.P.Z * 1.25f)), c = Cloud(p.P, .4f); p.C *= .78f + .4f * c; p.C = Mix(p.C, 0x2C2018, .6f * Smooth(.14f, .0f, MathF.Abs(r - .5f))); if (Smooth(.25f, .6f, p.N.Y * .55f + c * .6f + (p.P.Y > 24 ? .05f : 0)) > .62f) { p.Stuff = Stuff.Moss; p.C = Rgb(0x5A762E) * (.7f + .5f * Noise(p.P * .8f)); } }
    static void Rose(Sculpt s, Vector3 at, Vector3 up, float r, Coat coat, int seed)
    {
        var x = Vector3.Normalize(Vector3.Cross(up, MathF.Abs(up.Y) < .9f ? Vector3.UnitY : Vector3.UnitX)); var y = Vector3.Cross(up, x);
        for (int ring = 0; ring < 2; ring++) { int n = ring == 0 ? 5 : 3; for (int i = 0; i < n; i++) { float a = (i + ring * .5f) / n * MathF.Tau + seed; var o = x * MathF.Cos(a) + y * MathF.Sin(a); float l = ring == 0 ? 1 : .62f; s.Spoon(at, at + o * r * l + up * r * (ring == 0 ? .35f : .75f), r * (ring == 0 ? .72f : .5f), coat, up - o * .5f, -.22f * r, .8f, .66f, .45f, 2, 2).On("root").Light(ring * -.12f + .1f * Noise(V(i, seed, 1))).Tint((ref Spot p) => p.C = Mix(p.C, 0xF0B4BC, .5f * Smooth(.55f, 1, p.U))); } }
        s.Alone(s.Ball(at + up * r * .4f, V(.26f, .26f, .26f) * r, new Coat(Stuff.Fungus, 0xD9A640))).On("root");
    }
}
