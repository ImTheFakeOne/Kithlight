using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One corner of a plant. U: across the leaf from -1 to 1, along it from 0 to 1, and which stuff it is made of (whole number) with which leaf it belongs to (behind the point).</summary>
[StructLayout(LayoutKind.Sequential)] struct Leaf { public Vector3 P; public uint N, C; public Half S, T, Stuff, Pad; }
/// <summary>Where one plant's triangles lie in the shared buffers.</summary>
struct Piece { public int Base, First, Count; }

/// <summary>
/// The plants themselves, grown by code: eight kinds, each with a low filler (layer 0) and the plant that gives the kind its look (layer 1), each at three levels of detail.
/// Heights are for a plant of size 1: about half a yalm for fillers and up to 1.1 for the tall ones. Stuff: 0 leaf, 1 stem or bulb, 2 crystal, 3 rime, 4 wood.
/// </summary>
sealed class ThicketShapes
{
    public const int Kinds = 8, Layers = 2, Levels = 3; public readonly List<Leaf> V = new(); public readonly List<ushort> I = new(); public readonly Piece[] Pieces = new Piece[Kinds * Layers * Levels]; int start; Random rnd = new(1); float own; int lod;
    public static int At(int kind, int layer, int level) => (kind * Layers + layer) * Levels + level;
    public ThicketShapes() { for (int k = 0; k < Kinds; k++) for (int l = 0; l < Layers; l++) for (int d = 0; d < Levels; d++) { start = V.Count; int first = I.Count; rnd = new Random(k * 7 + l + 3); lod = d; Grow((ThicketKind)k, l); Pieces[At(k, l, d)] = new() { Base = start, First = first, Count = I.Count - first }; } }

    // --- Tools ---
    static Vector3 Rgb(float r, float g, float b) => new(r, g, b);
    float R(float a, float b) => a + (b - a) * rnd.NextSingle();
    /// <summary>Things that sway as one: a stalk and all that hangs on it.</summary>
    void Next() => own = .02f + .9f * rnd.NextSingle();
    static uint Packed(Vector4 c) { static uint B(float v) => (uint)(Math.Clamp(v, 0, 1) * 255 + .5f); return B(c.X) | B(c.Y) << 8 | B(c.Z) << 16 | B(c.W) << 24; }
    static uint Way(Vector3 n) { n = n.LengthSquared() > 1e-9f ? Vector3.Normalize(n) : Vector3.UnitY; static uint B(float v) => (uint)(byte)(sbyte)MathF.Round(Math.Clamp(v, -1, 1) * 127); return B(n.X) | B(n.Y) << 8 | B(n.Z) << 16; }
    int Put(Vector3 p, Vector3 n, Vector3 c, float glow, float s, float t, int stuff) { V.Add(new Leaf { P = p, N = Way(n), C = Packed(new(c, glow)), S = (Half)s, T = (Half)t, Stuff = (Half)(stuff + own) }); return V.Count - 1 - start; }
    void Tri(int a, int b, int c) { I.Add((ushort)a); I.Add((ushort)b); I.Add((ushort)c); }
    static Vector3 Mix(Vector3 a, Vector3 b, Vector3 c, float t) => t < .5f ? Vector3.Lerp(a, b, t * 2) : Vector3.Lerp(b, c, t * 2 - 1);

    /// <summary>A line that grows out of the ground and bends over: angles are from upright, `late` puts the bend towards the end.</summary>
    readonly struct Path(Vector3 root, float yaw, float lean, float curve, float len, float late = 1)
    {
        public float Length => len;
        public Vector3 Out => new(MathF.Cos(yaw), 0, MathF.Sin(yaw)); public Vector3 Side => new(-MathF.Sin(yaw), 0, MathF.Cos(yaw));
        public Vector3 Along(float t) { float a = lean + curve * MathF.Pow(t, late); return Vector3.UnitY * MathF.Cos(a) + Out * MathF.Sin(a); }
        public Vector3 Face(float t) { float a = lean + curve * MathF.Pow(t, late); return Vector3.UnitY * MathF.Sin(a) - Out * MathF.Cos(a); }
        public Vector3 Place(float t) { var p = root; const int n = 10; float dt = t / n; for (int i = 0; i < n; i++) p += Along((i + .5f) * dt) * (len * dt); return p; }
    }
    /// <summary>A leaf along a path. shape 0: grass, widest at the root. 1: lance. 2: broad. 3: petal, widest past the middle.</summary>
    void Blade(in Path p, float width, int shape, int segs, Vector3 a, Vector3 b, Vector3 c, float glow = 0, float glowRoot = 0, int stuff = 0, float up = .45f, float from = 0)
    {
        static float W(int shape, float t) => shape switch { 0 => 1 - t * t * .75f - t * .25f, 1 => MathF.Pow(MathF.Sin(MathF.PI * (.10f + .90f * t)), .8f), 2 => MathF.Pow(MathF.Sin(MathF.PI * (.06f + .94f * t)), .62f), _ => MathF.Pow(MathF.Sin(MathF.PI * MathF.Pow(.05f + .95f * t, 1.6f)), .7f) };
        int l = -1, r = -1; for (int i = 0; i <= segs; i++)
        {
            float t = from + (1 - from) * i / segs; var at = p.Place(t); var n = p.Face(t); if (n.Y < 0) n = -n; n = Vector3.Normalize(n + Vector3.UnitY * up); var col = Mix(a, b, c, t); float g = float.Lerp(glowRoot, glow, t * t); if (i == segs) { int tip = Put(at, n, col, g, 0, 1, stuff); Tri(l, r, tip); break; }
            var w = p.Side * (width * .5f * W(shape, t)); int l2 = Put(at - w, n - p.Side * .55f, col, g, -1, t, stuff), r2 = Put(at + w, n + p.Side * .55f, col, g, 1, t, stuff); if (l >= 0) { Tri(l, r, l2); Tri(r, r2, l2); } l = l2; r = r2;
        }
    }
    /// <summary>A round stem along a path, three-sided.</summary>
    void Stem(in Path p, float r0, float r1, int segs, Vector3 a, Vector3 b, Vector3 c, int stuff = 4, float glow = 0)
    {
        int was = -1; for (int i = 0; i <= segs; i++) { float t = i / (float)segs, r = float.Lerp(r0, r1, t); var at = p.Place(t); Vector3 u = p.Face(t), s = p.Side; int now = V.Count - start; for (int k = 0; k < 3; k++) { float q = k * MathF.Tau / 3 + .5f; var d = u * MathF.Cos(q) + s * MathF.Sin(q); Put(at + d * r, d, Mix(a, b, c, t), glow, k - 1, t, stuff); } if (was >= 0) for (int k = 0; k < 3; k++) { int j = (k + 1) % 3; Tri(was + k, was + j, now + k); Tri(was + j, now + j, now + k); } was = now; }
    }
    static void Around(Vector3 axis, out Vector3 u, out Vector3 v) { u = Vector3.Normalize(Vector3.Cross(axis, MathF.Abs(axis.Y) < .9f ? Vector3.UnitY : Vector3.UnitX)); v = Vector3.Cross(axis, u); }
    /// <summary>A round thing turned about an axis: seed heads, bells, cones. Rings hold radius, how far along, and how much of the second colour.</summary>
    void Turned(Vector3 at, Vector3 axis, ReadOnlySpan<Vector3> rings, int sides, Vector3 a, Vector3 b, float glowA, float glowB, int stuff, float ribs = 0)
    {
        axis = Vector3.Normalize(axis); Around(axis, out var u, out var v); int was = -1; for (int i = 0; i < rings.Length; i++)
        {
            var q = rings[i]; var before = rings[Math.Max(0, i - 1)]; var after = rings[Math.Min(rings.Length - 1, i + 1)]; float dr = after.X - before.X, dh = after.Y - before.Y; int now = V.Count - start;
            for (int k = 0; k < sides; k++) { float t = k * MathF.Tau / sides; var d = u * MathF.Cos(t) + v * MathF.Sin(t); float rib = k % 2 == 0 ? 1 : 1 - ribs; Put(at + axis * q.Y + d * (q.X * rib), d * dh - axis * dr, Vector3.Lerp(a, b, q.Z) * (ribs > 0 && k % 2 == 1 ? .78f : 1), float.Lerp(glowA, glowB, q.Z), k % 2 == 0 ? 0 : 1, i / (float)(rings.Length - 1), stuff); }
            if (was >= 0) for (int k = 0; k < sides; k++) { int j = (k + 1) % sides; Tri(was + k, was + j, now + k); Tri(was + j, now + j, now + k); } was = now;
        }
    }
    /// <summary>A crystal with flat faces and a slanted point.</summary>
    void Crystal(Vector3 at, Vector3 way, float len, float r, int sides, Vector3 a, Vector3 b, float glow)
    {
        way = Vector3.Normalize(way); Around(way, out var u, out var v); float turn = R(0, 3), shoulder = R(.62f, .80f), slant = R(-.10f, .10f); var tip = at + way * len + u * (r * R(-.4f, .4f)) + v * (r * R(-.4f, .4f)); var mid = Vector3.Lerp(a, b, .55f);
        for (int k = 0; k < sides; k++)
        {
            Vector3 D(int i) { float q = turn + i * MathF.Tau / sides; return u * MathF.Cos(q) + v * MathF.Sin(q); } Vector3 d0 = D(k), d1 = D(k + 1), p0 = at + d0 * r * .72f, p1 = at + d1 * r * .72f, s0 = at + d0 * r + way * len * (shoulder + slant * MathF.Cos(turn + k * MathF.Tau / sides)), s1 = at + d1 * r + way * len * (shoulder + slant * MathF.Cos(turn + (k + 1) * MathF.Tau / sides)); var n = Vector3.Normalize(d0 + d1); float face = .86f + .26f * (k * 2 % 5) / 4;
            int i0 = Put(p0, n, a * face, 0, -1, 0, 2), i1 = Put(p1, n, a * face, 0, 1, 0, 2), i2 = Put(s0, n, mid * face, glow * .5f, -1, .7f, 2), i3 = Put(s1, n, mid * face, glow * .5f, 1, .7f, 2); Tri(i0, i1, i2); Tri(i1, i3, i2);
            var m = Vector3.Cross(s1 - s0, tip - s0); if (Vector3.Dot(m, n + way) < 0) m = -m; i0 = Put(s0, m, mid * face * 1.1f, glow * .5f, -1, .7f, 2); i1 = Put(s1, m, mid * face * 1.1f, glow * .5f, 1, .7f, 2); i2 = Put(tip, m, b, glow, 0, 1, 2); Tri(i0, i1, i2);
        }
    }
    /// <summary>A fern's leaf: a rib with leaflets left and right.</summary>
    void Frond(in Path p, float reach, int pairs, Vector3 a, Vector3 b, Vector3 c, float glow)
    {
        Blade(p, .018f, 0, Many(4, 2, 1), a, Vector3.Lerp(a, b, .6f), b, glow * .5f); float gap = .88f / pairs;
        for (int j = 0; j < pairs; j++)
        {
            float t = .13f + gap * (j + .3f), l = reach * MathF.Pow(MathF.Sin(MathF.PI * (.16f + t * .82f)), .8f); var at = p.Place(t); var n = p.Face(t); if (n.Y < 0) n = -n; var fwd = p.Along(t); float wide = MathF.Min(.040f, gap * p.Length * .62f) * Many(108, 142, 170) / 100f; var root = Mix(a, b, c, t * .62f); var end = Mix(a, b, c, MathF.Min(1, t * t * .62f + .36f));
            foreach (int side in stackalloc[] { -1, 1 }) { var tip = at + p.Side * (l * side) + fwd * (l * .42f) - n * (l * .10f); var m = n + p.Side * (.25f * side) + Vector3.UnitY * .3f;
                // A rounded little leaf that lies half over the next one. It bulges, so light slides over it.
                var way = Vector3.Normalize(tip - at); var to = Vector3.Normalize(fwd - way * Vector3.Dot(fwd, way)); Vector3 At(float u, float s) => Vector3.Lerp(at, tip, u) + to * (s * wide) + n * (.012f * MathF.Sin(u * MathF.PI)); Vector3 Tone(float u) => Vector3.Lerp(root, end, u); int x = Put(at, m, root, 0, 0, 0, 0);
                if (lod == 0) { int l1 = Put(At(.30f, -.85f), m - to * .8f, Tone(.3f), 0, -1, .3f, 0), r1 = Put(At(.30f, .85f), m + to * .8f, Tone(.3f), 0, 1, .3f, 0), l2 = Put(At(.74f, -.72f), m - to * .8f, Tone(.8f), glow * t * t * .5f, -1, .7f, 0), r2 = Put(At(.74f, .72f), m + to * .8f, Tone(.8f), glow * t * t * .5f, 1, .7f, 0), z = Put(tip, m, end, glow * t * t, 0, 1, 0); Tri(x, l1, r1); Tri(l1, r1, l2); Tri(r1, r2, l2); Tri(l2, r2, z); }
                else { int h = Put(At(.45f, -1), m - to * .8f, Tone(.5f), 0, -1, .5f, 0), r = Put(At(.45f, 1), m + to * .8f, Tone(.5f), 0, 1, .5f, 0), z = Put(tip, m, end, glow * t * t, 0, 1, 0); Tri(x, h, r); Tri(h, r, z); }
            }
        }
    }

    // --- The eight kinds ---
    int Many(int near, int mid, int far) => lod == 0 ? near : lod == 1 ? mid : far;
    /// <summary>A tuft of plain blades, the base of most fillers.</summary>
    void Tuft(int n, float len0, float len1, float lean0, float lean1, float curve, float width, int shape, Vector3 a, Vector3 b, Vector3 c, float glow = 0, int stuff = 0, float spread = .09f)
    {
        float turn = R(0, 6); int keep = Many(n, n * 3 / 4, (n + 1) / 2); float wide = Many(100, 138, 185) / 100f; for (int i = 0; i < n; i++) { Next(); float yaw = turn + i * 2.4f + R(-.3f, .3f), off = R(.01f, spread), l = R(len0, len1), le = R(lean0, lean1), cu = curve * R(.7f, 1.3f), w = width * R(.8f, 1.2f), tone = R(.88f, 1.1f); if (i >= keep) continue; Blade(new(new(MathF.Cos(yaw) * off, -.05f, MathF.Sin(yaw) * off), yaw + R(-.5f, .5f), le, cu, l), w * wide, shape, Many(4, 2, 1), a, b * tone, c * tone, glow, 0, stuff); }
    }
    void Grow(ThicketKind kind, int layer)
    {
        switch (kind)
        {
            case ThicketKind.LanternGrass:
            {
                Vector3 a = Rgb(.10f, .24f, .17f), b = Rgb(.30f, .52f, .25f), c = Rgb(.80f, .78f, .36f); if (layer == 0) { Tuft(9, .50f, .82f, .08f, .42f, .75f, .034f, 0, a, b, c); break; }
                Tuft(4, .75f, .98f, .04f, .22f, .55f, .032f, 0, a, b, c); float turn = R(0, 6);
                for (int i = 0; i < 3; i++)
                {
                    Next(); var p = new Path(new(R(-.06f, .06f), -.05f, R(-.06f, .06f)), turn + i * 2.1f + R(-.4f, .4f), R(.03f, .14f), R(2.0f, 2.5f), R(1.02f, 1.24f), 3.2f); float size = R(.85f, 1.15f); if (lod == 2 && i == 2) continue; Blade(p, Many(15, 20, 26) / 1000f, 0, Many(6, 4, 3), a, Rgb(.30f, .40f, .20f), Rgb(.52f, .42f, .20f), 0, 0, 0, .2f); var tip = p.Place(.97f); var down = Vector3.Normalize(new Vector3(0, -1, 0) + p.Out * .12f);
                    // The lantern: a small dark cap, a ribbed glowing body, and a point below.
                    ReadOnlySpan<Vector3> body = lod == 0 ? [new(.012f, 0, 0), new(.046f, .030f, .35f), new(.058f, .075f, 1), new(.045f, .125f, .8f), new(.004f, .175f, .25f)] : lod == 1 ? [new(.02f, 0, .05f), new(.054f, .042f, .7f), new(.052f, .105f, 1), new(.004f, .172f, .3f)] : [new(.006f, 0, .4f), new(.07f, .08f, 1), new(.004f, .18f, .6f)];
                    var s = new Vector3[body.Length]; for (int k = 0; k < s.Length; k++) s[k] = new(body[k].X * size, body[k].Y * size, body[k].Z); Turned(tip, down, s, Many(8, 5, 3), Rgb(.86f, .40f, .10f), Rgb(1, .80f, .40f), .55f, 1, 1, lod == 0 ? .10f : 0);
                    if (lod == 0) { Turned(tip - down * .012f, down, [new(.006f, 0, 0), new(.034f, .018f, .4f), new(.040f, .034f, 1)], 6, Rgb(.20f, .22f, .10f), Rgb(.36f, .32f, .14f), 0, 0, 4); }
                } break;
            }
            case ThicketKind.Reeds:
            {
                Vector3 a = Rgb(.20f, .30f, .27f), b = Rgb(.44f, .59f, .49f), c = Rgb(.78f, .83f, .64f); if (layer == 0) { Tuft(9, .52f, .94f, .03f, .20f, .28f, .030f, 0, a, b, c); break; }
                float turn = R(0, 6); for (int i = 0; i < 4; i++)
                {
                    Next(); float yaw = turn + i * 1.7f + R(-.3f, .3f), off = R(.03f, .13f), len = R(.92f, 1.14f); var p = new Path(new(MathF.Cos(yaw) * off, -.05f, MathF.Sin(yaw) * off), yaw, R(.01f, .10f), R(.05f, .16f), len, 1.5f); float leaf = R(.3f, .5f), ly = R(0, 6); if (lod == 2 && i == 3) continue;
                    if (lod == 2) Blade(p, .034f, 0, 1, a, b, b); else Stem(p, .013f, .008f, Many(3, 2, 1), a, b, Rgb(.62f, .66f, .50f), 1);
                    if (lod < 2) for (int k = 0; k < Many(3, 2, 0); k++) { float t = .30f + k * .24f; Turned(p.Place(t), p.Along(t), lod == 0 ? [new(.010f, -.018f, 0), new(.021f, 0, 1), new(.010f, .018f, 0)] : [new(.012f, -.016f, .4f), new(.022f, .01f, 1)], Many(5, 3, 3), Rgb(.20f, .42f, .40f), Rgb(.55f, .95f, .88f), .1f, .75f, 1); }
                    if (lod == 0) Blade(new(p.Place(leaf), ly, .55f, .7f, .30f), .020f, 1, 3, b, b, c);
                    // The plume: a long tail of pale silk, leaning a little with the wind, rose at the root.
                    var top = p.Place(.86f); Vector3 pa = Rgb(.60f, .42f, .46f), pb = Rgb(.88f, .74f, .70f), pc = Rgb(1, .95f, .86f); int n = Many(10, 5, 2); for (int k = 0; k < n; k++) { float y = yaw + k * 2.4f, h = k / (float)n; Blade(new(top + new Vector3(0, h * .17f, 0), y, .10f + .20f * (1 - h), k == n - 1 ? .5f : .22f, .21f - h * .05f), Many(24, 40, 78) / 1000f, 1, Many(3, 2, 2), pa, pb, pc, .10f); }
                } break;
            }
            case ThicketKind.GlowFern:
            {
                Vector3 a = Rgb(.03f, .13f, .20f), b = Rgb(.05f, .34f, .36f), c = Rgb(.44f, .95f, .76f); float turn = R(0, 6); if (layer == 0) { for (int i = 0; i < 5; i++) { Next(); var p = new Path(new(0, -.03f, 0), turn + i * 1.257f + R(-.3f, .3f), R(.45f, .8f), R(.5f, .9f), R(.36f, .52f)); Frond(p, .105f, Many(5, 3, 3), a, b * .9f, Rgb(.16f, .56f, .50f), .2f); } break; }
                for (int i = 0; i < 6; i++) { Next(); var p = new Path(new(0, -.04f, 0), turn + i * 1.047f + R(-.2f, .2f), R(.14f, .40f), R(.95f, 1.35f), R(.90f, 1.16f), 1.7f); if (lod == 2 && i % 2 == 1) continue; Frond(p, Many(150, 160, 190) / 1000f, Many(9, 6, 5), a, b, c, .9f); }
                for (int i = 0; i < 2 && lod < 2; i++)
                {   // Young ones, still rolled up, with a light in the middle
                    Next(); float yaw = R(0, 6), h = R(.50f, .74f); var p = new Path(new(R(-.05f, .05f), -.04f, R(-.05f, .05f)), yaw, .05f, 5.6f, h, 5); Blade(p, .026f, 0, Many(9, 6, 0), a, b, Rgb(.25f, .80f, .70f), .6f, 0, 0, .2f); float r = .030f; Turned(p.Place(.93f) - Vector3.UnitY * r, Vector3.UnitY, lod == 0 ? [new(.003f, 0, 0), new(r, r * .9f, .6f), new(r * .8f, r * 1.5f, 1), new(.003f, r * 2, 1)] : [new(.003f, 0, .4f), new(r, r, 1), new(.003f, r * 2, 1)], Many(6, 4, 0), Rgb(.25f, .90f, .75f), Rgb(.80f, 1, .92f), .9f, 1, 1);
                } break;
            }
            case ThicketKind.EmberBrush:
            {
                Vector3 a = Rgb(.16f, .05f, .06f), b = Rgb(.62f, .13f, .07f), c = Rgb(1, .60f, .16f), wood = Rgb(.13f, .08f, .08f); if (layer == 0) { Tuft(9, .34f, .62f, .08f, .50f, .45f, .036f, 1, Rgb(.22f, .07f, .07f), Rgb(.50f, .14f, .09f), Rgb(.88f, .42f, .16f), .15f); break; }
                float turn = R(0, 6); for (int i = 0; i < 6; i++)
                {
                    Next(); var p = new Path(new(0, -.05f, 0), turn + i * 1.05f + R(-.2f, .2f), i == 0 ? .05f : R(.32f, .72f), R(-.45f, -.2f), R(.58f, .84f)); if (lod == 2) { Blade(p, .13f, 1, 2, Rgb(.24f, .07f, .07f), b, c, .6f); continue; } Stem(p, .014f, .006f, Many(3, 1, 1), wood, wood * 1.3f, Rgb(.30f, .10f, .07f));
                    int n = Many(9, 5, 0); for (int k = 0; k < n; k++) { float t = .32f + .62f * k / n, y = k * 2.4f + i; float l = .22f - .07f * t; Blade(new(p.Place(t), y, .55f - .2f * t, -.35f, l), Many(42, 66, 0) / 1000f, 1, Many(3, 2, 1), Vector3.Lerp(a, b, t * .6f), Vector3.Lerp(b, c, t * .35f), Vector3.Lerp(b, c, .35f + t * .65f), .25f + .6f * t); }
                    // Tongues at the end of each branch, brightest of all
                    for (int k = 0; k < 3; k++) Blade(new(p.Place(.97f), k * 2.1f + i, .22f, -.25f, k == 0 ? .22f : .15f), .046f, 1, Many(3, 2, 1), b, Rgb(1, .42f, .10f), Rgb(1, .88f, .48f), 1, .3f);
                } break;
            }
            case ThicketKind.FrostBloom:
            {
                Vector3 a = Rgb(.22f, .40f, .50f), b = Rgb(.50f, .72f, .80f), c = Rgb(.92f, .98f, 1); if (layer == 0) { Tuft(8, .36f, .60f, .15f, .65f, .55f, .062f, 1, a, b, c, 0, 3); break; }
                Tuft(4, .40f, .58f, .1f, .35f, .4f, .046f, 1, a, b, c, 0, 3); float turn = R(0, 6); for (int i = 0; i < 3; i++)
                {
                    Next(); var p = new Path(new(R(-.04f, .04f), -.05f, R(-.04f, .04f)), turn + i * 2.1f, R(.08f, .28f), R(.1f, .35f), R(.58f, .84f)); float size = R(.85f, 1.15f), roll = R(0, 6); if (lod == 2) Blade(p, .022f, 0, 1, a, b, b); else Stem(p, .009f, .007f, Many(2, 1, 1), a, Rgb(.36f, .55f, .66f), b, 1);
                    // The bloom: a wide star of six ice petals, a small one inside turned halfway, and a cold light in the heart.
                    var top = p.Place(1); int n = Many(6, 6, 4); for (int k = 0; k < n; k++) Blade(new(top, roll + k * MathF.Tau / n, lod == 2 ? .85f : 1.18f, -.38f, Many(175, 180, 210) / 1000f * size), Many(82, 90, 160) / 1000f * size, 3, Many(3, 2, 2), lod == 2 ? Rgb(.62f, .80f, 1) : Rgb(.30f, .54f, .92f), lod == 2 ? Rgb(.82f, .92f, 1) : Rgb(.62f, .80f, .97f), Rgb(.92f, .97f, 1), .10f, .45f, 3, .8f); if (lod == 0) for (int k = 0; k < 6; k++) Blade(new(top + Vector3.UnitY * .012f, roll + (k + .5f) * MathF.Tau / 6, .72f, -.35f, .095f * size), .046f * size, 3, 2, Rgb(.40f, .68f, 1), Rgb(.76f, .90f, 1), Rgb(1, 1, 1), .25f, .6f, 3, .6f);
                    if (lod < 2) Turned(top, Vector3.UnitY, [new(.020f, .004f, .3f), new(.022f, .028f, 1), new(.003f, .042f, 1)], Many(6, 4, 0), Rgb(.45f, .80f, 1), Rgb(.85f, 1, 1), .9f, 1, 1);
                } break;
            }
            case ThicketKind.CrystalScrub:
            {
                Vector3 a = Rgb(.24f, .18f, .30f), b = Rgb(.50f, .42f, .58f), c = Rgb(.84f, .78f, .90f); if (layer == 0) { Tuft(12, .42f, .74f, .10f, .62f, .30f, .044f, 1, a, b, c); break; }
                float turn = R(0, 6); Vector3 va = Rgb(.34f, .16f, .66f), vb = Rgb(.90f, .74f, 1), wa = Rgb(.12f, .46f, .66f), wb = Rgb(.74f, .98f, 1);
                for (int i = 0; i < 6; i++) { Next(); float yaw = turn + i * 2.4f, lean = i == 0 ? .08f : R(.22f, .72f), len = i == 0 ? .74f : R(.30f, .56f), r = len * R(.090f, .115f) + .012f; bool blue = i % 3 == 2; var d = new Vector3(MathF.Cos(yaw) * MathF.Sin(lean), MathF.Cos(lean), MathF.Sin(yaw) * MathF.Sin(lean)); if (lod == 2 && i > 3) { R(0, 1); continue; } Crystal(new Vector3(MathF.Cos(yaw), 0, MathF.Sin(yaw)) * (i == 0 ? 0 : .06f) - new Vector3(0, .05f, 0), d, len + .05f, r, Many(6, 5, 3), blue ? wa : va, blue ? wb : vb, .55f); }
                if (lod < 2) for (int i = 0; i < Many(5, 3, 0); i++)
                {   // Wiry twigs with a small shard at each end
                    Next(); var p = new Path(new(0, -.04f, 0), turn + 1 + i * 1.3f, R(.35f, .8f), R(-.5f, .2f), R(.50f, .78f)); Stem(p, .010f, .005f, Many(2, 1, 0), a, b * .8f, b); bool blue = i % 2 == 0; Crystal(p.Place(.97f), p.Along(1), .13f, .026f, 4, blue ? wa : va, blue ? wb : vb, .75f); if (lod == 0) { Crystal(p.Place(.62f), p.Along(.6f) + p.Side * .9f, .08f, .017f, 3, va, vb, .6f); for (int k = 0; k < 3; k++) Blade(new(p.Place(.3f + k * .2f), k * 2.4f + i, .8f, .2f, .09f), .022f, 1, 1, b, b, c); }
                } break;
            }
            case ThicketKind.MistBells:
            {
                Vector3 a = Rgb(.08f, .23f, .20f), b = Rgb(.22f, .49f, .38f), c = Rgb(.60f, .80f, .60f); if (layer == 0) { Tuft(6, .40f, .62f, .25f, .62f, .95f, .115f, 2, a, b, c, 0, 0, .06f); break; }
                Tuft(3, .50f, .70f, .15f, .4f, .8f, .10f, 2, a, b, c, 0, 0, .05f); float turn = R(0, 6); for (int i = 0; i < 2; i++)
                {
                    Next(); var p = new Path(new(R(-.05f, .05f), -.05f, R(-.05f, .05f)), turn + i * 2.7f, R(.0f, .10f), R(1.7f, 2.1f), R(1.18f, 1.34f), 2.4f); if (lod == 2) Blade(p, .026f, 0, 3, a, b, b); else Stem(p, .012f, .005f, Many(6, 3, 0), a, b, Rgb(.42f, .56f, .52f), 1); int n = Many(5, 4, 3);
                    for (int k = 0; k < n; k++)
                    {
                        float t = .52f + .46f * (k + .3f) / n, s = 1.35f - .55f * k / n; var at = p.Place(t) + p.Side * ((k % 2 == 0 ? 1 : -1) * .035f); var way = Vector3.Normalize(new Vector3(0, -1, 0) + p.Out * .22f + p.Side * ((k % 2 == 0 ? 1 : -1) * .30f)); Vector3 ba = Rgb(.44f, .42f, .88f), bb = Rgb(.95f, .93f, 1);
                        ReadOnlySpan<Vector3> bell = lod == 0 ? [new(.010f, 0, 0), new(.034f, .022f, .25f), new(.041f, .062f, .6f), new(.050f, .092f, .85f), new(.074f, .112f, 1)] : lod == 1 ? [new(.012f, 0, 0), new(.040f, .040f, .5f), new(.070f, .11f, 1)] : [new(.012f, 0, .1f), new(.085f, .12f, 1)]; var q = new Vector3[bell.Length]; for (int j = 0; j < q.Length; j++) q[j] = new(bell[j].X * s, bell[j].Y * s, bell[j].Z);
                        Turned(at, way, q, Many(8, 5, 4), ba, bb, .12f, .42f, 1, lod == 0 ? .14f : 0); if (lod == 0) Turned(at + way * (.075f * s), way, [new(.005f, 0, .5f), new(.014f, .040f, 1), new(.002f, .058f, 1)], 4, Rgb(1, .85f, .45f), Rgb(1, .97f, .75f), 1, 1, 1);
                    }
                } break;
            }
            default: // Sea holly
            {
                Vector3 a = Rgb(.22f, .33f, .37f), b = Rgb(.47f, .63f, .62f), c = Rgb(.86f, .94f, .90f); if (layer == 0) { Tuft(6, .34f, .54f, .25f, .7f, .4f, .084f, 1, a, b, c); Tuft(5, .46f, .68f, .05f, .3f, .4f, .022f, 0, a, Rgb(.58f, .62f, .48f), Rgb(.86f, .83f, .64f)); break; }
                float turn = R(0, 6); for (int i = 0; i < 4; i++)
                {
                    Next(); var p = new Path(new(0, -.05f, 0), turn + i * 1.65f, i == 0 ? .04f : R(.18f, .42f), R(-.25f, .05f), i == 0 ? .84f : R(.52f, .76f)); if (lod == 2) Blade(p, .024f, 0, 1, a, Rgb(.26f, .30f, .52f), Rgb(.34f, .38f, .66f)); else Stem(p, .012f, .008f, Many(2, 1, 1), a, Rgb(.26f, .30f, .52f), Rgb(.38f, .40f, .72f), 1); var top = p.Place(1); var way = p.Along(1); float s = i == 0 ? 1.15f : R(.85f, 1.05f); Vector3 ra = Rgb(.18f, .30f, .62f), rb = Rgb(.40f, .60f, .90f), rc = Rgb(.88f, .96f, 1);
                    // A ruff of blue spikes, long and short by turns, under a thistle's head.
                    int n = Many(12, 7, 5); for (int k = 0; k < n; k++) Blade(new(top, k * MathF.Tau / n + i, k % 2 == 0 ? 1.28f : .95f, -.42f, (k % 2 == 0 ? .185f : .135f) * s), Many(38, 58, 90) / 1000f * s, 1, Many(3, 2, 1), ra, rb, rc, .16f, 0, 0, .5f);
                    Turned(top - way * .01f, way, lod == 0 ? [new(.020f, 0, 0), new(.040f, .022f, .3f), new(.042f, .055f, .6f), new(.026f, .092f, .9f), new(.004f, .112f, 1)] : [new(.034f, 0, 0), new(.044f, .05f, .5f), new(.004f, .115f, 1)], Many(8, 5, 3), Rgb(.16f, .18f, .52f), Rgb(.62f, .66f, 1), 0, .45f, 1, lod == 0 ? .22f : 0);
                    if (lod == 0 && i < 3) for (int k = 0; k < 3; k++) Blade(new(p.Place(.5f), k * 2.1f + i, .9f, -.2f, .13f), .034f, 1, 2, b, Rgb(.34f, .50f, .70f), c);
                } break;
            }
        }
    }
}
