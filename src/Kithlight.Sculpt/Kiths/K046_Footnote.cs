using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A jumping spider that carries the book it is reading open on its back, green ink to the elbows.</summary>
public static class Footnote
{
    [Kith(46)] public static void Make(Sculpt s)
    {
        var fur = new Coat(Stuff.ShortFur, 0x4A3468, 0x2A1D42, Hair: .42f); var face = new Coat(Stuff.ShortFur, 0x54397A, 0x2E2048, Hair: .24f); var shank = new Coat(Stuff.ShortFur, 0x3F2C5C, 0x281C40, Hair: .2f); var lime = new Coat(Stuff.ShortFur, 0x6F8836, 0x4C6228, Hair: .2f); var fang = new Coat(Stuff.Horn, 0x3A2A3C, Gloss: .3f); var ivory = new Coat(Stuff.Horn, 0xB9AC98); var board = new Coat(Stuff.Cloth, 0x7E2A48, 0x521A30); var gilt = new Coat(Stuff.Metal, 0xBD8E3E, 0x7A5626); var paper = new Coat(Stuff.Cloth, 0xD9C9A2, 0xB49E78); var pit = new Coat(Stuff.Skin, 0x120C1A);

        s.Joint("chest", "root", 0, 8.2f, 2, Anim.Chest).Joint("head", "chest", 0, 9.2f, 4.6f, Anim.Skull).Joint("back", "root", 0, 8.4f, -4, Anim.Link, .5f).Joint("book", "back", 0, 11.6f, -5, Anim.Link, .35f).Joint("ribbon", "book", .4f, 10.6f, -1.2f, Anim.Hang);
        s.Joint("palp1L", "head", 2.2f, 7.5f, 6.6f, Anim.Feeler, .5f).Joint("palp2L", "palp1L", 3, 7.5f, 8.6f, Anim.Feeler, .6f).Joint("jawL", "head", 1.3f, 7.6f, 7.2f, Anim.Jaw, .22f, 0, V(0, 1, 0));

        // --- Body: a broad square head-and-chest, a waist, a round behind ---
        s.Use("trunk", melt: 1); s.Loft([V(0, 7.4f, -3), V(0, 8.3f, -.6f), V(0, 9.2f, 2.4f), V(0, 9.5f, 5), V(0, 9.1f, 6.9f)], [1.9f, 3.7f, 4.5f, 4.35f, 3.5f], [1.6f, 2.9f, 3.5f, 3.4f, 2.6f], fur, sq: 2.3f).On("root", "chest", "head"); s.Loft([V(0, 7.6f, -2.8f), V(0, 8.3f, -5.2f), V(0, 8.5f, -8.3f), V(0, 7.8f, -11.3f), V(0, 7.3f, -12.8f)], [1.3f, 3.9f, 4.9f, 3.3f, .9f], [1.3f, 3.4f, 4.1f, 2.8f, .8f], fur).On("back").Blend(.8f); foreach (float k in new[] { -1f, 0, 1 }) s.Loft([V(k * .5f, 7.1f, -12.6f), V(k * .8f, 6.6f, -13.9f)], [.45f, .25f], null, shank).On("back").Blend(.3f);
        s.Tint((ref Spot p) => { float c = Cloud(p.P, .5f); p.C *= .82f + .34f * c; bool rear = p.P.Z < -3.4f; if (rear) { float chev = Smooth(.5f, .8f, MathF.Abs(MathF.IEEERemainder((p.P.Z + MathF.Abs(p.P.X) * .55f) * .36f, 1)) * 2); p.C = Mix(p.C, 0x8A74A6, .6f * chev * Smooth(3.6f, 1, MathF.Abs(p.P.X)) * Smooth(0, .5f, p.N.Y + .35f)); } else p.C = Mix(p.C, 0x8A74A6, .5f * Smooth(1, .3f, MathF.Abs(MathF.Abs(p.P.X) - 2.6f)) * Smooth(.2f, .8f, p.N.Y) * Smooth(5.5f, 3.5f, p.P.Z)); });

        // --- Face: two great lamps in front, small ones round the side, hairy brow ---
        s.Use("face", melt: .6f, fine: .1f, keep: 1.8f); s.Loft([V(0, 9.6f, 4.6f), V(0, 9.5f, 6.4f), V(0, 9, 7.6f)], [4.1f, 3.8f, 2.9f], [3, 2.7f, 2], face, sq: 2.5f).On("head"); s.Ball(V(1.75f, 9.9f, 7.1f), V(1.75f, 1.7f, 1.3f), face).On("head").Pair(); s.Loft([V(.3f, 11.5f, 7.6f), V(2, 11.8f, 7.7f), V(3.7f, 11.5f, 6.6f)], [.4f, .55f, .35f], [.35f, .5f, .35f], face).On("head").Blend(.5f).Light(.06f).Pair(); s.Ball(V(1.8f, 9.9f, 8.2f), V(2, 1.9f, 1.4f), pit).Paint(.9f, .75f).Pair(); s.Loft([V(0, 8, 7.9f), V(1.4f, 7.9f, 7.7f), V(2.6f, 8.2f, 6.9f)], [.35f, .35f, .2f], null, new Coat(Stuff.Skin, 0xA99BB8)).Paint(.6f, .6f).Pair();
        s.Eye(V(1.72f, 9.95f, 7.55f), 1.28f, V(.16f, .03f, .98f), 0x9CC62E, Pupil.Slit, .9f, upper: 38, lower: 34, tilt: 4, joint: "head", glow: .45f, pit: 0x120C1A); foreach (var (at, r, j) in new[] { (V(3.55f, 10.6f, 6.1f), .55f, 0), (V(3.95f, 11, 4.2f), .32f, 1), (V(3.6f, 11.5f, 2.4f), .5f, 2) }) s.Alone(s.Ball(at, V(r, r, r), new Coat(Stuff.Horn, 0x1B2410, Gloss: .9f))).On(j == 2 ? "chest" : "head").Pair();
        s.Grow(34, p => p.P.Y > 11 && p.P.Z > 5.4f ? 1 : p.P.Y < 8.6f && p.P.Z > 6.5f ? .8f : 0, (p, c) => s.Lock(p.P - p.N * .1f, p.P + p.N * (.6f + c * .5f) + V(0, p.P.Y > 10 ? .3f : -.5f, .35f), .17f, face, p.N, .15f, 2).Light(.1f * c));
        s.Use("jaws", melt: .4f, fine: .12f); s.Loft([V(1.25f, 8, 6.9f), V(1.45f, 6.6f, 7.5f), V(1.35f, 5.2f, 7.5f)], [1.25f, 1.25f, .85f], [1.15f, 1.15f, .8f], shank).On("jawL").Pair(); s.Horn([V(1.4f, 5.3f, 7.7f), V(1.4f, 4.2f, 8.1f), V(.85f, 3.3f, 7.5f)], .4f, ivory).On("jawL").Pair();
        s.Loft([V(2.4f, 7.5f, 6), V(3.3f, 7.9f, 8), V(3.1f, 6.9f, 9.5f)], [.75f, .8f, .7f], null, shank).On("palp1L", "palp2L").Pair(); s.Loft([V(3.1f, 7, 9.4f), V(2.9f, 5.6f, 9.9f), V(2.6f, 4.7f, 9.5f)], [.75f, .85f, .5f], null, lime).On("palp2L").Pair();

        // --- Legs: stout and furry, the first pair strongest, dipped in green ---
        foreach (var (i, hip, knee, foot, w) in new[] { (0, V(2.9f, 7.2f, 3.6f), V(5.7f, 11, 6.5f), V(7.8f, 1, 9.9f), 1.22f), (1, V(3.2f, 7, 1.4f), V(7.9f, 11, 2.2f), V(11.6f, 1, 3.3f), 1), (2, V(3.1f, 7, -.7f), V(8.9f, 9.5f, -3.5f), V(11.9f, 1, -4.9f), 1), (3, V(2.7f, 7, -2.2f), V(7, 8.9f, -8.4f), V(8.4f, 1, -13.8f), 1.15f) })
        {
            string a = $"l{i}aL", b = $"l{i}bL", c = $"l{i}cL"; s.Joint(a, "chest", hip.X, hip.Y, hip.Z, Anim.Hip).Joint(b, a, knee.X, knee.Y, knee.Z, Anim.Knee).Joint(c, b, foot.X, foot.Y, foot.Z, Anim.Foot); var d = foot - knee; var out_ = Vector3.Normalize(V(d.X, 0, d.Z)); var m = knee + d * .48f + out_ * .5f; s.Use("leg" + i, melt: .6f);
            s.Loft([hip, (hip + knee) / 2 + V(0, .6f, 0), knee], [1.15f * w, 1.3f * w, .98f * w], null, fur).On(a).Pair(); s.Loft([knee, Vector3.Lerp(knee, m, .5f) + out_ * .35f, m], [w, .98f * w, .8f * w], null, shank).On(b).Pair(); s.Loft([m, Vector3.Lerp(m, foot, .5f) + out_ * .2f, foot, foot + out_ * .3f - V(0, .7f, 0)], [.82f * w, .78f * w, .42f * w, .22f * w], null, lime).On(b, c).Blend(.15f).Pair();
            foreach (float k in new[] { -.25f, .25f }) s.Horn([foot - V(0, .5f, 0), foot + out_ * .7f + Vector3.Cross(out_, Vector3.UnitY) * k - V(0, .55f, 0), foot + out_ * .95f + Vector3.Cross(out_, Vector3.UnitY) * k * 1.4f - V(0, .95f, 0)], .14f, fang).On(c).Pair();
            s.Tint((ref Spot p) => { p.C *= .82f + .34f * Cloud(p.P, .6f); p.C = Mix(p.C, 0x8A74A6, .5f * Smooth(1.5f, .5f, Vector3.Distance(V(MathF.Abs(p.P.X), p.P.Y, p.P.Z), m))); }); s.Grow(9, p => p.P.Y > 9 ? 1 : 0, (p, q) => s.Lock(p.P - p.N * .1f, p.P + p.N * (.6f + .5f * q) + p.Flow * .8f, .17f, fur, p.N, .1f, 2));
        }

        // --- The book ---
        var mid = V(0, 13.8f, -8.5f); var up = Vector3.Normalize(V(0, .50f, -.87f)); var n = Vector3.Normalize(V(0, .87f, .50f)); const float half = 6.7f, wide = 8.3f; Vector3 B(float x, float y, float h) => mid + Vector3.UnitX * x + up * y + n * (h + MathF.Abs(x) * .10f);
        s.Use("boards", melt: .12f, fine: .14f); Sides(k => s.Loft([B(k * .5f, 0, -.3f), B(k * wide * .5f, 0, -.3f), B(k * wide, 0, -.3f)], [half, half], [.26f, .26f], board, n, 6).On("book").Ends(.5f)); s.Loft([B(0, -half, -.45f), B(0, 0, -.45f), B(0, half, -.45f)], [1.1f, 1.1f], [.38f, .38f], board, n).On("book").Ends(.1f); foreach (float y in new[] { -4.4f, -1.5f, 1.5f, 4.4f }) s.Loft([B(-1, y, -.75f), B(0, y, -.95f), B(1, y, -.75f)], [.28f, .28f], null, gilt).On("book"); s.Tint((ref Spot p) => { p.C *= .8f + .36f * Cloud(p.P, .5f); });
        Sides(k => { foreach (float y in new[] { -1f, 1 }) { s.Alone(s.Loft([B(k * (wide - 1.5f), y * (half - .75f), -.3f), B(k * (wide + .08f), y * (half - .75f), -.3f)], [.85f, .85f], [.34f, .34f], gilt, n, 6)).On("book").Ends(.2f); } });
        float Rise(float u) => 1.55f * (1 - MathF.Exp(-7 * u)) * (1 - .32f * u * u) + .05f; const float pw = 7.7f, ph = 6.2f;
        Sides(k =>
        {
            Vector3 P(float u, float v, float h) => B(k * (.12f + u * pw), (v * 2 - 1) * ph, h); void Aged(ref Spot p) { float e = MathF.Min(MathF.Min(p.V, 1 - p.V) * 2, 1 - p.U); p.C *= .9f + .14f * Noise(p.P * .7f); p.C = Mix(p.C, 0x9A7A4C, .5f * Smooth(.16f, 0, e)); p.C = Mix(p.C, 0x8A6C48, .5f * Smooth(.12f, 0, p.U)); }
            var page = s.Sheet((u, v) => P(u, v, Rise(u)), 10, 6, paper).On("book").Tint(Aged); page.Keep = 2; void Edge(ref Spot p) { p.C *= ((int)MathF.Round(p.U * 5) % 2 == 0 ? .68f : .95f); }
            s.Sheet((u, v) => P(1, v, Rise(1) * u), 5, 1, paper).On("book").Tint(Edge); s.Sheet((u, v) => P(v, 0, Rise(v) * u), 5, 8, paper).On("book").Tint(Edge); s.Sheet((u, v) => P(v, 1, Rise(v) * u), 5, 8, paper).On("book").Tint(Edge);
            s.Print((x, y) => { float u = k < 0 ? 1 - x : x; return P(Lerp(.08f, .97f, u), y, Rise(Lerp(.08f, .97f, u)) + .05f); }, k < 0 ? 3 : 8, k < 0 ? 2 : 1, "book", lines: 7);
            // a leaf that will not lie flat
            if (k > 0) { var loose = s.Sheet((u, v) => B(.1f + u * pw * .93f, (v * 2 - 1) * ph * .98f, Rise(u) + .12f + 1.7f * u * u * (.35f + .65f * v)), 7, 4, paper).On("book").Tint(Aged); s.Print((x, y) => B(.1f + Lerp(.08f, .97f, x) * pw * .93f, (y * 2 - 1) * ph * .98f, Rise(Lerp(.08f, .97f, x)) + .17f + 1.7f * Lerp(.08f, .97f, x) * Lerp(.08f, .97f, x) * (.35f + .65f * y)), 8, 1, "book", lines: 7); }
        });
        s.Sheet((u, v) => { float y = Lerp(.9f, -1.25f, u); var c = u < .78f ? B(.35f + .3f * MathF.Sin(u * 5), y * ph, 1.25f) : B(.35f + .3f * MathF.Sin(u * 5), -ph * 1.05f, 1.25f - (u - .78f) * 16); return c + V((v - .5f) * .62f, 0, 0); }, 12, 1, new Coat(Stuff.Cloth, 0x7E9C36)).On("book", "ribbon");
        s.KeepEyes();
    }
}
