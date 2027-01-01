using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.HandsC; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A dragonfly of lead and silver with panes of old glass for wings, carrying a rose window on its tail.</summary>
public static class Orielight
{
    static readonly uint[] Glass = [0x2A58B0, 0x3F8FD0, 0x2F9A62, 0xE9A52E, 0xC8372F, 0x2A58B0, 0xE9A52E, 0x3F8FD0, 0x6CBF86];
    [Kith(39)] public static void Make(Sculpt s)
    {
        s.Hover = 11; s.Wear = 1.4f; var lead = new Coat(Stuff.Metal, 0x5A606C, 0x343842, Gloss: -.15f); var silver = new Coat(Stuff.Metal, 0x9298A0, 0x4E5662, Gloss: -.25f); var stone = new Coat(Stuff.Stone, 0x8C9094, 0x565C66); var came = new Coat(Stuff.Metal, 0x4A4E58, 0x363A44); var pit = new Coat(Stuff.Skin, 0x12141C); var lamp = new Coat(Stuff.Ember, 0xFFCE62, Glow: 1);

        s.Joint("chest", "root", 0, 21.5f, 0, Anim.Chest).Joint("head", "chest", 0, 25.3f, 2.8f, Anim.Skull).Joint("jawL", "head", 1.1f, 23.3f, 8, Anim.Jaw, .3f, 0, V(0, 1, 0)).Joint("hornL", "head", .9f, 28.1f, 6, Anim.Feeler).Joint("lampL", "hornL", 2.4f, 30.9f, 9, Anim.Feeler, .7f);
        s.Joint("wing1L", "chest", 2.6f, 24.2f, .2f, Anim.WingA, 1, .25f).Joint("wing2L", "chest", 2.6f, 20.4f, -2.2f, Anim.WingA, 1, .25f);
        s.Chain("tail", "root", Anim.Link, [V(0, 17.6f, -2.4f), V(0, 13.6f, -7.4f), V(0, 14.4f, -12.6f), V(0, 20, -14.9f), V(0, 26, -15)], .5f);
        for (int i = 0; i < 3; i++) { float y = 21.6f - 2 * i, z = 3.4f - 1.5f * i; s.Joint($"leg{i}aL", "chest", 1.6f, y, z, Anim.Hang, .35f).Joint($"leg{i}bL", $"leg{i}aL", 3.9f, y - 1.3f, z + .8f, Anim.Hang, .35f); }

        // --- Thorax: cast in plates, with a keel, screwed together ---
        s.Use("chest", melt: .7f); s.Loft([V(0, 16.6f, -2.9f), V(0, 19, -2), V(0, 22, -.2f), V(0, 24.6f, 1.8f), V(0, 25.5f, 3.2f)], [1.7f, 2.9f, 3.15f, 2.3f, 1.5f], [1.7f, 3.1f, 3.5f, 2.5f, 1.6f], lead, V(0, .4f, -1)).On("chest"); s.Ball(V(0, 23.4f, 2), V(2.3f, 2.4f, 2), lead).On("chest");
        foreach (var (y, z) in new[] { (24.1f, .2f), (20.4f, -2.2f) }) { s.Loft([V(1.4f, y - .2f, z), V(2.6f, y, z), V(3.5f, y + .2f, z)], [1.5f, 1.1f, .75f], null, silver).On("chest").Blend(.5f).Pair(); }
        s.Relief(.3f, p => { float a = p.Y - p.Z * .55f; float r = MathF.Abs(MathF.IEEERemainder(a * .52f, 1)) * 2; return .34f * Smooth(.45f, 1, r); }); s.Tint((ref Spot p) => { float a = p.P.Y - p.P.Z * .55f, r = MathF.Abs(MathF.IEEERemainder(a * .52f, 1)) * 2; p.C *= 1 - .5f * Smooth(.8f, .95f, r); float worn = Cloud(p.P, .5f); p.C *= .78f + .42f * worn; p.C = Mix(p.C, 0x6E7F7C, .35f * Smooth(.55f, .8f, Noise(p.P * .9f))); });
        s.Use("back", melt: .3f); s.Plate([V(0, 25, .6f), V(0, 23, -1.6f), V(0, 20.4f, -3.2f), V(0, 17.8f, -4.2f)], [2.3f, 3.5f, 3.4f, 2.4f], [2.4f, 3.7f, 3.5f, 2.5f], silver, .31f, .69f, .7f, V(0, .5f, -1)).On("chest"); s.Tint(Tarnish);

        // --- The tail: a clustered column that bends up to hold the window ---
        s.Use("tail", melt: .3f); s.Loft([V(0, 18.6f, -1.6f), V(0, 15, -4.6f), V(0, 12.9f, -8.6f), V(0, 14, -12.8f), V(0, 18.4f, -14.9f), V(0, 23, -15.1f), V(0, 26.6f, -14.4f)], [2.2f, 1.85f, 1.55f, 1.35f, 1.15f, 1, .95f], null, lead, V(1, 0, 0)).On("tail1", "tail2", "tail3", "tail4", "tail5");
        s.Relief(.3f, p => 0); s.Tint((ref Spot p) => { float r = MathF.Abs(MathF.IEEERemainder(p.U * 13, 1)) * 2; p.C *= (1 - .55f * Smooth(.72f, .95f, r)) * (.8f + .4f * Cloud(p.P, .5f)); p.C = Mix(p.C, 0x9AA2A6, .4f * Smooth(.3f, .05f, r)); });
        Vector3[] spine = [V(0, 16.6f, -3.2f), V(0, 13.5f, -6.6f), V(0, 13.1f, -10.6f), V(0, 15.9f, -14), V(0, 20.4f, -15.1f), V(0, 24.2f, -14.9f)]; string[] at5 = ["tail1", "tail2", "tail2", "tail3", "tail4", "tail5"]; for (int i = 0; i < spine.Length; i++) { var d = Vector3.Normalize((i < 5 ? spine[i + 1] : V(0, 27, -14.3f)) - (i > 0 ? spine[i - 1] : V(0, 18.6f, -1.6f))); float r = Lerp(2.2f, 1.25f, i / 5f); s.Alone(s.Loft([spine[i] - d * .32f, spine[i] + d * .32f], [r, r], null, silver, V(1, 0, 0))).On(at5[i]).Ends(.5f); var back = Vector3.Normalize(Vector3.Cross(d, Vector3.UnitX)); s.Horn([spine[i] - back * r * .8f, spine[i] - back * (r + .9f) + d * .35f, spine[i] - back * (r + 1.3f) + d * 1.3f], .42f, silver).On(at5[i]); }

        // --- The rose window ---
        var mid = V(0, 35.3f, -16); var n = Vector3.Normalize(V(0, .20f, 1)); var ex = Vector3.UnitX; var ey = Vector3.Cross(n, ex); const float R = 7.9f; Vector3 O(float a, float r, float lift = 0) => mid + (ex * MathF.Sin(a) + ey * MathF.Cos(a)) * r + n * lift;
        s.Use("ring", melt: .35f); s.Loft(Enumerable.Range(0, 31).Select(i => O(i * MathF.Tau / 30, R)).ToArray(), [.95f, .95f], [.8f, .8f], stone, n).On("tail5"); s.Loft(Enumerable.Range(0, 31).Select(i => O(i * MathF.Tau / 30 + .1f, R - .85f)).ToArray(), [.55f, .55f], [1.05f, 1.05f], stone, n).On("tail5").Blend(.3f).Light(.08f);
        for (int i = 0; i < 12; i++) { float a = (i + .5f) * MathF.Tau / 12; s.Loft([O(a, R + .5f), O(a, R + 1.15f), O(a, R + 1.5f)], [.62f, .5f, .2f], null, stone, n).Blend(.3f).On("tail5"); } s.Tint((ref Spot p) => { p.C *= .8f + .36f * Cloud(p.P, .6f); p.C = Mix(p.C, 0x6F7A62, .45f * Smooth(.55f, .8f, Noise(p.P * .7f)) * Smooth(-.2f, .6f, p.N.Y)); });
        s.Alone(s.Loft([V(0, 25.6f, -14.7f), V(0, 27, -14.3f)], [1.5f, 2.3f], [1.3f, 1.2f], stone, V(0, 0, 1))).On("tail5").Ends(.5f);
        uint[] outer = [0xE9A52E, 0x2A58B0, 0x3F8FD0, 0x2F9A62, 0x2A58B0, 0x3F8FD0]; for (int i = 0; i < 12; i++)
        {
            float a = i * MathF.Tau / 12; int k = i; s.Sheet((u, v) => { float q = v * 2 - 1, r = Lerp(3.3f, R - .6f, u), half = MathF.PI / 12; float round = u > .7f ? MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow((u - .7f) / .3f, 2) * .75f)) : 1; return O(a + q * half * round, r, .18f * (1 - q * q) * MathF.Sin(u * MathF.PI)); }, 4, 2, Pane(outer[i % 6])).On("tail5").Tint((ref Spot p) => Lit(ref p, k));
            s.Whisker([O(a + MathF.PI / 12, 1.5f), O(a + MathF.PI / 12, R - .7f)], .2f, came, 1).On("tail5"); int k2 = i + 20; s.Sheet((u, v) => O(a + (v * 2 - 1) * MathF.PI / 12, Lerp(1.35f, 3.3f, u), .12f), 1, 1, Pane(i % 2 == 0 ? 0xE9A52Eu : 0xF3C75Cu)).On("tail5").Tint((ref Spot p) => Lit(ref p, k2));
        }
        s.Alone(s.Loft(Enumerable.Range(0, 25).Select(i => O(i * MathF.Tau / 24, 3.3f)).ToArray(), [.22f, .22f], null, came, n)).On("tail5"); s.Alone(s.Loft(Enumerable.Range(0, 17).Select(i => O(i * MathF.Tau / 16, 1.4f)).ToArray(), [.2f, .2f], null, came, n)).On("tail5"); s.Ball(mid, V(.01f, .01f, .01f), came); s.Alone(s.Ball(mid, V(1.3f, 1.3f, .45f), Pane(0xC8372F) with { Glow = .5f }, V(-11, 0, 0))).On("tail5");

        // --- Wings ---
        Wing(s, V(2.8f, 24.2f, .2f), V(22, 31.6f, -.4f), V(-.12f, .84f, .52f), 4.3f, "wing1L", lead, came, 3); Wing(s, V(2.8f, 20.3f, -2.4f), V(18.6f, 15.2f, -7.2f), V(.06f, .84f, .54f), 3.8f, "wing2L", lead, came, 17);

        // --- Head ---
        s.Use("head", melt: .7f, fine: .15f, keep: 1.6f); s.Loft([V(0, 26, 2), V(0, 26.6f, 4), V(0, 26.1f, 6), V(0, 25, 7.7f), V(0, 24.3f, 8.6f)], [1.7f, 2.9f, 2.8f, 2.1f, 1.5f], [1.8f, 2.5f, 2.6f, 2, 1.3f], silver, sq: 2.25f).On("head"); s.Ball(V(2.35f, 26, 5.9f), V(1.35f, 1.9f, 2), silver).On("head").Pair();
        s.Ball(V(3, 25.9f, 6.9f), V(1.15f, 1.45f, 1.6f), pit).Carve(.3f).Pair(); s.Loft([V(.9f, 27.1f, 8.4f), V(2.4f, 27.9f, 7.9f), V(3.9f, 28.3f, 6), V(4.3f, 28.1f, 4.4f)], [.4f, .75f, .7f, .3f], [.35f, .5f, .45f, .25f], silver).On("head").Blend(.35f).Pair(); s.Loft([V(0, 28.9f, 2.6f), V(0, 29.3f, 5), V(0, 27.7f, 7.7f), V(0, 25.5f, 9)], [.35f, .55f, .5f, .35f], [.5f, .6f, .45f, .3f], silver).On("head").Blend(.3f).Light(.08f);
        s.Ball(V(3.4f, 26, 6.6f), V(1.7f, 1.6f, 2.2f), pit).Paint(.8f, .7f).Pair(); s.Tint(Tarnish); s.Relief(.15f, p => .12f * (1 - Smooth(.04f, .22f, MathF.Abs(p.Y - 24.7f + (p.Z - 7) * .35f))) * Smooth(4, 5, p.Z));
        s.Eye(V(2.5f, 25.95f, 6.75f), 1.35f, V(.72f, -.02f, .70f), 0xA9E4F2, Pupil.None, 1, upper: 40, lower: 40, tilt: 16, joint: "head", glow: .75f, pit: 0x12141C);
        s.Horn([V(1.2f, 23.9f, 7.6f), V(1.8f, 22.7f, 8.6f), V(.4f, 21.7f, 9.1f)], .6f, lead).On("jawL").Pair(); s.Horn([V(.5f, 23.3f, 8), V(.6f, 22.4f, 8.6f)], .3f, lead).On("jawL").Pair();
        s.Alone(s.Loft([V(.9f, 27.9f, 6), V(1.5f, 30.2f, 7.4f), V(2.5f, 31, 9.3f), V(4.3f, 31.5f, 12)], [.36f, .26f, .2f, .18f], null, lead)).On("hornL", "lampL").Pair(); s.Alone(s.Ball(V(4.45f, 31.75f, 12.3f), V(.72f, .95f, .72f), lamp)).On("lampL").Pair(); s.Alone(s.Loft([V(4.35f, 31, 12.1f), V(4.4f, 31.3f, 12.2f)], [.6f, .5f], null, silver, V(0, 0, 1))).On("lampL").Ends(.3f).Pair();

        // --- Legs folded under it like wrought iron ---
        for (int i = 0; i < 3; i++) { float y = 21.6f - 2 * i, z = 3.4f - 1.5f * i; s.Alone(s.Loft([V(1.4f, y, z - .4f), V(3, y - .2f, z + 1), V(4.1f, y - 1.4f, z + .9f)], [.5f, .42f, .34f], null, lead)).On($"leg{i}aL").Pair(); s.Horn([V(4.05f, y - 1.2f, z + .9f), V(4.2f, y - 3, z + .3f), V(3.5f, y - 4.9f, z - .5f), V(3.7f, y - 5.6f, z + .1f)], .36f, lead).On($"leg{i}bL").Pair(); for (int k = 0; k < 2; k++) s.Horn([V(4.1f, y - 2.1f - k * 1.2f, z + .5f - .4f * k), V(4.6f, y - 2.5f - k * 1.2f, z + 1.1f - .4f * k)], .15f, lead).On($"leg{i}bL").Pair(); }
    }
    static Coat Pane(uint c) => new(Stuff.Crystal, c, Gloss: .2f, Glow: .36f);
    static void Lit(ref Spot p, int seed) { var o = V(Noise(V(seed * 7.1f, 1, 1)) - .5f, Noise(V(seed * 3.7f, 9, 1)) - .5f, Noise(V(seed * 5.3f, 1, 7)) - .5f); p.N = Vector3.Normalize(p.N + o * .35f); p.C *= .72f + .5f * Noise(p.P * .55f + V(seed, 0, 0)); p.Glow *= .7f + .6f * Noise(V(seed * 1.9f, 4, 4)); }
    static void Tarnish(ref Spot p) { float c = Cloud(p.P, .55f); p.C *= .74f + .46f * c; p.C = Mix(p.C, 0x5C5148, .35f * Smooth(.5f, .8f, Noise(p.P * .8f + V(4, 4, 4)))); }

    /// <summary>A wing leaded like a church window: bricks of glass in three rows, a small rose, and a frame.</summary>
    static void Wing(Sculpt s, Vector3 root, Vector3 tip, Vector3 chord, float half, string joint, Coat lead, Coat came, int seed)
    {
        var ax = tip - root; var up = Vector3.Normalize(Vector3.Cross(ax, chord)); chord = Vector3.Normalize(chord - Vector3.Normalize(ax) * Vector3.Dot(chord, Vector3.Normalize(ax)));
        Vector3 W(float u, float v) { float w = half * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(u * .965f + .03f, .82f))), .62f), q = v * 2 - 1; return root + ax * u + chord * (q * w + half * .22f * MathF.Sin(u * 3.1f)) + up * (half * (.20f * MathF.Sin(u * 2.6f) - .10f * q * q)); }
        // frame
        s.Alone(s.Loft(Enumerable.Range(0, 31).Select(i => { float t = i / 30f * 2; return t <= 1 ? W(t, 1) : W(2 - t, 0); }).ToArray(), [.62f, .36f, .30f, .36f, .62f], null, lead, up)).On(joint).Pair(); s.Alone(s.Loft([W(-.02f, .5f), W(.06f, .5f), W(.12f, .5f)], [.75f, .9f, .3f], [.5f, .5f, .2f], lead, up)).On(joint).Pair();
        const int rows = 3; float Line(int r, float u) => r / (float)rows; int id = seed;
        for (int r = 1; r < rows; r++) { int rr = r; s.Whisker(Enumerable.Range(0, 5).Select(i => W(.05f + .9f * i / 4f, Line(rr, 0))).ToArray(), .17f, came, .8f).On(joint).Pair(); }
        for (int r = 0; r < rows; r++)
        {
            int n = 7 + (r == 1 ? 1 : 0); float prev = .03f; for (int c = 0; c < n; c++)
            {
                float next = c == n - 1 ? .985f : .03f + (c + 1 + (r % 2 == 0 ? 0 : -.5f) + .28f * (Noise(V(c * 3.3f, r * 5, seed)) - .5f)) / (n - (r == 1 ? .5f : 0)) * .955f, a = prev, b = next, v0 = Line(r, 0), v1 = Line(r + 1, 0); prev = next; id++; int k = id; uint col = Glass[(int)(Noise(V(k * 2.3f, seed * .7f, 2)) * 31 + k * 4) % Glass.Length];
                s.Sheet((u, v) => W(Lerp(a, b, u), Lerp(v0, v1, v)) + up * (.10f * MathF.Sin(u * MathF.PI) * MathF.Sin(v * MathF.PI)), 2, 2, Pane(col)).On(joint).Tint((ref Spot p) => Lit(ref p, k)).Pair(); if (c < n - 1) s.Whisker([W(b, v0), W(b, v1)], .15f, came, 1).On(joint).Pair();
            }
        }
        // the small rose, on both faces
        var m = W(.68f, .5f); var d = Vector3.Normalize(ax); var e = Vector3.Cross(up, d); foreach (float f in new[] { 1f, -1f }) { for (int i = 0; i < 8; i++) { float a = i * MathF.Tau / 8; int k = i + seed * 3; Vector3 Q(float t, float r) => m + (d * MathF.Cos(t) + e * MathF.Sin(t)) * r * half * .42f + up * f * .16f; s.Sheet((u, v) => Q(a + (v - .5f) * MathF.Tau / 8 * (u > .5f ? .8f : 1), Lerp(.34f, 1, u)), 1, 1, Pane(i % 2 == 0 ? 0xE9A52Eu : 0xF3C75Cu)).On(joint).Tint((ref Spot p) => Lit(ref p, k)).Pair(); } s.Alone(s.Ball(m + up * f * .12f, V(.36f, .36f, .36f) * half * .42f, Pane(0xC8372F) with { Glow = .55f })).On(joint).Pair(); }
        s.Alone(s.Loft(Enumerable.Range(0, 13).Select(i => m + (d * MathF.Cos(i * MathF.Tau / 12) + e * MathF.Sin(i * MathF.Tau / 12)) * half * .43f).ToArray(), [.2f, .2f], null, came, up)).On(joint).Pair();
    }
}
