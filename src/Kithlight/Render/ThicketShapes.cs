using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One corner of a plant: a spot on the line in the middle of a leaf, and W, the way from there to the leaf's edge. U: across the leaf from -1 to 1, along it from 0 to 1, and which stuff it is made of (whole number) with which leaf it belongs to (behind the point).
/// D says how this corner becomes part of the next, coarser level: how far the spot moves, and how many times as wide the leaf gets. 0 means that the leaf isn't there any more. N.w: level + 4 x layer.</summary>
[StructLayout(LayoutKind.Sequential)] struct Leaf { public Vector3 P; public uint N, C; public Half S, T, Stuff, Pad, WX, WY, WZ, W0, DX, DY, DZ, DW; }
/// <summary>Where one plant's triangles lie in the shared buffers.</summary>
struct Piece { public int Base, First, Count; }
/// <summary>A number for each of the four levels of detail.</summary>
readonly struct By(float a, float b, float c, float d) { public float this[int level] => level <= 0 ? a : level == 1 ? b : level == 2 ? c : d; public static By All(float v) => new(v, v, v, v); }

/// <summary>
/// The plants themselves, grown by code. Eight kinds, each with what covers the ground (layer 0), a sward (1) and the plant that gives it its name (2), each at four levels of detail. All levels of a plant follow the same lines, so one turns into the next without anybody noticing.
/// Heights are for a plant of size 1: half a yalm to .7 for the sward and up to 1.1 for the tall ones. Stuff: 0 leaf, 1 stem, head or bulb, 2 crystal, 3 rimy leaf, 4 wood, 5 leaflet.
/// </summary>
sealed class ThicketShapes
{
    public const int Kinds = 8, Layers = 3, Levels = 4; public readonly List<Leaf> V = new(); public readonly List<ushort> I = new(); public readonly Piece[] Pieces = new Piece[Kinds * Layers * Levels]; /// <summary>The colour of each kind's sward from far away.</summary>
    public readonly Vector3[] Means = new Vector3[Kinds]; int start; Random rnd = new(1); float own; int lod, lay;
    public static int At(int kind, int layer, int level) => (kind * Layers + layer) * Levels + level;
    public ThicketShapes()
    {
        for (int k = 0; k < Kinds; k++) for (int l = 0; l < Layers; l++) for (int d = 0; d < Levels; d++)
                {
                    start = V.Count; int first = I.Count; rnd = new Random(k * 7 + l + 3); lod = d; lay = l; Grow((ThicketKind)k, l); Pieces[At(k, l, d)] = new() { Base = start, First = first, Count = I.Count - first };
                    if (l == 1 && d == 0) { Vector3 sum = default; float all = 0; for (int i = start; i < V.Count; i++) { uint c = V[i].C; sum += new Vector3(c & 255, c >> 8 & 255, c >> 16 & 255) / 255 * (.25f + (float)V[i].T); all += .25f + (float)V[i].T; } Means[k] = sum / MathF.Max(1, all); }
                }
    }

    // --- Tools ---
    static Vector3 Rgb(float r, float g, float b) => new(r, g, b);
    float R(float a, float b) => a + (b - a) * rnd.NextSingle();
    /// <summary>Things that sway as one: a stalk and all that hangs on it.</summary>
    void Next() => own = .02f + .9f * rnd.NextSingle();
    static uint Packed(Vector4 c) { static uint B(float v) => (uint)(Math.Clamp(v, 0, 1) * 255 + .5f); return B(c.X) | B(c.Y) << 8 | B(c.Z) << 16 | B(c.W) << 24; }
    uint Way(Vector3 n) { n = n.LengthSquared() > 1e-9f ? Vector3.Normalize(n) : Vector3.UnitY; static uint B(float v) => (uint)(byte)(sbyte)MathF.Round(Math.Clamp(v, -1, 1) * 127); return B(n.X) | B(n.Y) << 8 | B(n.Z) << 16 | (uint)((lod + 4 * lay) * 8) << 24; }
    int Put(Vector3 p, Vector3 w, Vector3 n, Vector3 c, float glow, float s, float t, int stuff, Vector3 move = default, float grow = 1) { V.Add(new Leaf { P = p, N = Way(n), C = Packed(new(c, glow)), S = (Half)s, T = (Half)t, Stuff = (Half)(stuff + own), WX = (Half)w.X, WY = (Half)w.Y, WZ = (Half)w.Z, DX = (Half)move.X, DY = (Half)move.Y, DZ = (Half)move.Z, DW = (Half)grow }); return V.Count - 1 - start; }
    void Tri(int a, int b, int c) { I.Add((ushort)a); I.Add((ushort)b); I.Add((ushort)c); }
    static Vector3 Mix(Vector3 a, Vector3 b, Vector3 c, float t) => t < .5f ? Vector3.Lerp(a, b, t * 2) : Vector3.Lerp(b, c, t * 2 - 1);
    int Then => Math.Min(3, lod + 1);

    /// <summary>A line that grows out of the ground and bends over: angles are from upright, `late` puts the bend towards the end.</summary>
    readonly struct Path(Vector3 root, float yaw, float lean, float curve, float len, float late = 1)
    {
        public float Length => len; /// <summary>How far the lowest end is pushed into the soil, so that no cut end ever stands on uneven ground. Nothing for what grows from another plant.</summary>
        public float Sink => root.Y < 0 ? .11f : 0;
        public Vector3 Out => new(MathF.Cos(yaw), 0, MathF.Sin(yaw)); public Vector3 Side => new(-MathF.Sin(yaw), 0, MathF.Cos(yaw));
        public Vector3 Along(float t) { float a = lean + curve * MathF.Pow(t, late); return Vector3.UnitY * MathF.Cos(a) + Out * MathF.Sin(a); }
        public Vector3 Face(float t) { float a = lean + curve * MathF.Pow(t, late); return Vector3.UnitY * MathF.Sin(a) - Out * MathF.Cos(a); }
        public Vector3 Place(float t) { var p = root; const int n = 10; float dt = t / n; for (int i = 0; i < n; i++) p += Along((i + .5f) * dt) * (len * dt); return p; }
        /// <summary>The same place on a line that is broken into n straight pieces.</summary>
        public Vector3 Broken(float t, int n, out int j, out float f) { f = t * n; j = Math.Min((int)f, n - 1); f -= j; return Vector3.Lerp(Place(j / (float)n), Place((j + 1) / (float)n), f); }
    }
    static float Wide(int shape, float t, int segs) => segs == 1 ? 1 - t : shape switch { 0 => t <= 0 ? .55f : 1 - t * t * .70f - t * .30f, 1 => MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * (.12f + .88f * t))), .8f), 2 => MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * (.06f + .94f * t))), .62f), 3 => MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(.05f + .95f * t, 1.6f))), .7f), _ => t >= 1 ? 0 : 1 };
    /// <summary>A leaf along a path. shape 0: grass, widest at the root. 1: lance. 2: broad. 3: petal, widest past the middle. 4: a stalk. wide: how many times its width it has at each level, 0 where it is left out.</summary>
    void Blade(in Path p, float width, int shape, By segs, By wide, Vector3 a, Vector3 b, Vector3 c, float glow = 0, float glowRoot = 0, int stuff = 0, float up = .6f)
    {
        float now = wide[lod] * width * .5f, then = wide[Then] * width * .5f; if (now <= 0) return; int n = (int)segs[lod], m = then > 0 ? (int)segs[Then] : n, l = -1, r = -1; for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n, half = now * Wide(shape, t, n); var at = p.Place(t); var next = p.Broken(t, m, out int j, out float f); if (i == 0) at.Y -= p.Sink; if (j == 0) next.Y -= p.Sink * (1 - f); var move = next - at; float half2 = then * float.Lerp(Wide(shape, j / (float)m, m), Wide(shape, (j + 1) / (float)m, m), f); var face = p.Face(t); if (face.Y < 0) face = -face; face = Vector3.Normalize(face + Vector3.UnitY * up); var col = Mix(a, b, c, t); float g = float.Lerp(glowRoot, glow, t * t);
            if (i == n) { int tip = Put(at, default, face, col, g, 0, 1, stuff, move); Tri(l, r, tip); break; } var w = p.Side * half; float grow = half > 1e-5f ? half2 / half : 1; int l2 = Put(at, -w, face - p.Side * .5f, col, g, -1, t, stuff, move, grow), r2 = Put(at, w, face + p.Side * .5f, col, g, 1, t, stuff, move, grow); if (l >= 0) { Tri(l, r, l2); Tri(r, r2, l2); } l = l2; r = r2;
        }
    }
    static void Around(Vector3 axis, out Vector3 u, out Vector3 v) { u = Vector3.Normalize(Vector3.Cross(axis, MathF.Abs(axis.Y) < .9f ? Vector3.UnitY : Vector3.UnitX)); v = Vector3.Cross(axis, u); }
    /// <summary>A round thing turned about an axis: seed heads, bells, cones. Rings hold radius, how far along, and how much of the second colour. Coarser levels keep the widest ring and the ends; the coarsest is a flat lozenge.</summary>
    void Turned(Vector3 at, Vector3 axis, ReadOnlySpan<Vector3> rings, By sides, By wide, Vector3 a, Vector3 b, float glowA, float glowB, int stuff = 1, float ribs = 0)
    {
        float now = wide[lod], then = wide[Then]; if (now <= 0) return; axis = Vector3.Normalize(axis); Around(axis, out var u, out var v); int most = 0; for (int i = 1; i < rings.Length; i++) if (rings[i].X > rings[most].X) most = i; var all = rings.ToArray(); Vector3[] Kept(int level) => level == 0 || level == 1 && all.Length > 5 ? level == 0 ? all : [all[0], all[1], all[most], all[^2], all[^1]] : most > 0 && most < all.Length - 1 ? [all[0], all[most], all[^1]] : [all[0], all[^1]]; var few = Kept(Then);
        if (lod == 3)
        {
            var side = Vector3.Normalize(Vector3.Cross(axis, Vector3.UnitX) + Vector3.Cross(axis, Vector3.UnitZ) * .3f); float r = rings[most].X * now; var mid = at + axis * rings[most].Y; var n = Vector3.UnitY; Vector3 ca = Vector3.Lerp(a, b, rings[0].Z), cb = Vector3.Lerp(a, b, rings[most].Z), cc = Vector3.Lerp(a, b, rings[^1].Z); bool open = most == rings.Length - 1;
            int t0 = Put(at + axis * rings[0].Y, default, n, ca, glowA, 0, 0, stuff), l = Put(mid, -side * r, n, cb, glowB, -1, .5f, stuff), q = Put(mid, side * r, n, cb, glowB, 1, .5f, stuff); Tri(t0, l, q); if (!open) { int t1 = Put(at + axis * rings[^1].Y, default, n, cc, glowB, 0, 1, stuff); Tri(l, t1, q); } return;
        }
        float Radius(float y) { for (int i = 1; i < few.Length; i++) if (y <= few[i].Y || i == few.Length - 1) return float.Lerp(few[i - 1].X, few[i].X, Math.Clamp((y - few[i - 1].Y) / MathF.Max(1e-5f, few[i].Y - few[i - 1].Y), 0, 1)); return 0; }
        var use = Kept(lod); int count = (int)sides[lod], was = -1; for (int i = 0; i < use.Length; i++)
        {
            var q = use[i]; var before = use[Math.Max(0, i - 1)]; var after = use[Math.Min(use.Length - 1, i + 1)]; float dr = after.X - before.X, dh = after.Y - before.Y; int first = V.Count - start;
            for (int k = 0; k < count; k++) { float t = k * MathF.Tau / count; var d = u * MathF.Cos(t) + v * MathF.Sin(t); float rib = k % 2 == 0 || lod > 0 ? 1 : 1 - ribs, rad = q.X * rib * now; Put(at + axis * q.Y, d * rad, d * dh - axis * dr, Vector3.Lerp(a, b, q.Z) * (ribs > 0 && k % 2 == 1 && lod == 0 ? .78f : 1), float.Lerp(glowA, glowB, q.Z), k % 2 == 0 ? 0 : 1, i / (float)(use.Length - 1), stuff, default, then <= 0 ? 0 : rad > 1e-4f ? MathF.Min(3, Radius(q.Y) * then / rad) : 1); }
            if (was >= 0) for (int k = 0; k < count; k++) { int j = (k + 1) % count; Tri(was + k, was + j, first + k); Tri(was + j, first + j, first + k); } was = first;
        }
    }
    /// <summary>A crystal with flat faces and a slanted point.</summary>
    void Crystal(Vector3 at, Vector3 way, float len, float r, By sides, By wide, Vector3 a, Vector3 b, float glow)
    {
        way = Vector3.Normalize(way); Around(way, out var u, out var v); float turn = R(0, 3), shoulder = R(.60f, .82f), slant = R(-.12f, .12f), tu = R(-.5f, .5f), tv = R(-.5f, .5f), now = wide[lod], then = wide[Then]; if (now <= 0) return; r *= now; float grow = then / now; var tip = u * (r * tu) + v * (r * tv); var mid = Vector3.Lerp(a, b, .45f); int n = (int)sides[lod];
        for (int k = 0; k < n; k++)
        {
            Vector3 D(int i) { float q = turn + i * MathF.Tau / n; return u * MathF.Cos(q) + v * MathF.Sin(q); } float S(int i) => len * (shoulder + slant * MathF.Cos(turn + i * MathF.Tau / n)); Vector3 d0 = D(k), d1 = D(k + 1), e0 = at + way * S(k), e1 = at + way * S(k + 1), top = at + way * len; var m = Vector3.Normalize(d0 + d1); float face = .82f + .30f * (k * 2 % 5) / 4;
            int i0 = Put(at, d0 * r * .78f, m, a * face, 0, -1, 0, 2, default, grow), i1 = Put(at, d1 * r * .78f, m, a * face, 0, 1, 0, 2, default, grow), i2 = Put(e0, d0 * r, m, mid * face, glow * .4f, -1, .7f, 2, default, grow), i3 = Put(e1, d1 * r, m, mid * face, glow * .4f, 1, .7f, 2, default, grow); Tri(i0, i1, i2); Tri(i1, i3, i2);
            var o = Vector3.Cross(e1 + d1 * r - e0 - d0 * r, top + tip - e0 - d0 * r); if (Vector3.Dot(o, m + way) < 0) o = -o; i0 = Put(e0, d0 * r, o, mid * face * 1.1f, glow * .4f, -1, .7f, 2, default, grow); i1 = Put(e1, d1 * r, o, mid * face * 1.1f, glow * .4f, 1, .7f, 2, default, grow); i2 = Put(top, tip, o, b, glow, 0, 1, 2, default, grow); Tri(i0, i1, i2);
        }
    }
    /// <summary>A fern's leaf: a rib with leaflets left and right. From some way off a single broad leaf.</summary>
    void Frond(in Path p, float reach, int pairs, By wide, Vector3 a, Vector3 b, Vector3 c, float glow)
    {
        if (wide[lod] <= 0) return; if (lod == 3) { Blade(p, reach * 1.45f, 1, By.All(1), wide, a, Vector3.Lerp(a, b, .7f), Vector3.Lerp(b, c, .35f), glow * .4f); return; } if (lod == 2) pairs = pairs > 5 ? 5 : 3; Blade(p, .012f, 0, new(4, 2, 1, 1), new(1, 1.5f, 3, 1), a, Vector3.Lerp(a, b, .5f), b, glow * .3f); float gap = .90f / pairs, then = wide[Then] / wide[lod];
        for (int j = 0; j < pairs; j++)
        {
            float t = .11f + gap * (j + .3f), l = reach * MathF.Pow(MathF.Max(.02f, MathF.Sin(MathF.PI * (.20f + t * .78f))), .8f) * R(.9f, 1.06f); var at = p.Place(t); var n = p.Face(t); if (n.Y < 0) n = -n; var fwd = p.Along(t); float w = gap * p.Length * .52f; var root = Mix(a, b, c, t * .55f); var end = Mix(a, b, c, MathF.Min(1, t * t * .55f + .28f)); float shine = glow * t * t;
            foreach (int side in stackalloc[] { -1, 1 })
            {
                var tip = p.Side * (l * side) + fwd * (l * .50f) - n * (l * .16f); var m = n * .8f + p.Side * (.22f * side) + Vector3.UnitY * .5f; var way = Vector3.Normalize(tip); var to = Vector3.Normalize(fwd - way * Vector3.Dot(fwd, way)); Vector3 O(float u, float s) => tip * u + to * (s * w) + n * (.014f * MathF.Sin(u * MathF.PI)); int x = lod == 0 ? Put(at, default, m, root * .8f, 0, 0, 0, 5) : 0;
                if (lod == 0) { int l1 = Put(at, O(.28f, -.9f), m - to * .5f, Vector3.Lerp(root, end, .3f), 0, -1, .3f, 5), r1 = Put(at, O(.28f, .9f), m + to * .5f, Vector3.Lerp(root, end, .3f), 0, 1, .3f, 5), l2 = Put(at, O(.72f, -.55f), m - to * .5f, Vector3.Lerp(root, end, .8f), shine * .3f, -1, .7f, 5), r2 = Put(at, O(.72f, .55f), m + to * .5f, Vector3.Lerp(root, end, .8f), shine * .3f, 1, .7f, 5), z = Put(at, tip, m, end, shine, 0, 1, 5); Tri(x, l1, r1); Tri(l1, r1, l2); Tri(r1, r2, l2); Tri(l2, r2, z); }
                else { int h = Put(at, O(.14f, -1.25f), m - to * .5f, Vector3.Lerp(root, end, .2f), 0, -1, .2f, 5, default, then), r = Put(at, O(.14f, 1.25f), m + to * .5f, Vector3.Lerp(root, end, .2f), 0, 1, .2f, 5, default, then), z = Put(at, tip, m, end, shine, 0, 1, 5, default, then); Tri(h, r, z); }
            }
        }
    }
    /// <summary>A tuft of blades, the base of every sward. The later ones are left out first; those that stay get wider by as much. Some are dead: short, pale and bent.</summary>
    void Tuft(int n, By left, float len0, float len1, float lean0, float lean1, float curve, float width, int shape, Vector3 a, Vector3 b, Vector3 c, Vector3 straw, float dead = .16f, float spread = .10f, int stuff = 0, float glow = 0, float more = 1)
    {
        float turn = R(0, 6); for (int i = 0; i < n; i++)
        {
            Next(); float yaw = turn + i * 2.4f + R(-.4f, .4f), off = MathF.Sqrt(R(0, 1)) * spread, len = float.Lerp(len0, len1, MathF.Pow(R(0, 1), .8f)), lean = R(lean0, lean1), bend = curve * R(.4f, 1.5f), w = width * R(.75f, 1.25f), tone = R(.84f, 1.14f), late = R(1, 1.9f), turned = R(-.7f, .7f); bool dry = R(0, 1) < dead && i > 2; if (dry) { len *= R(.6f, .95f); bend *= 1.5f; } float W(int l) => i < left[l] ? MathF.Pow(n / left[l], .86f) * more : 0;
            Blade(new(new(MathF.Cos(yaw) * off, -.04f, MathF.Sin(yaw) * off), yaw + turned, lean, bend, len, late), w, shape, new(i % 3 == 2 ? 2 : 3, 2, 1, 1), new(W(0), W(1), W(2), W(3)), dry ? Vector3.Lerp(a, straw, .35f) : a, (dry ? straw * .8f : b) * tone, (dry ? straw : c) * tone, dry ? 0 : glow, 0, stuff);
        }
    }
    /// <summary>What covers the ground between the stems: small broad leaves lying low, and last year's blades.</summary>
    void Cover(Vector3 a, Vector3 b, Vector3 straw, float size = 1, float round = 1)
    {
        float turn = R(0, 6); for (int i = 0; i < 9; i++) { Next(); float yaw = turn + i * 2.4f, off = R(.0f, .17f); Blade(new(new(MathF.Cos(yaw) * off, -.015f, MathF.Sin(yaw) * off), yaw + R(-.8f, .8f), R(.40f, 1.05f), R(.3f, .9f), R(.08f, .18f) * size), R(.022f, .038f) * size * round, 2, new(2, 2, 1, 1), i < 5 ? new(1, 1.5f, 2.2f, 0) : new(1, 0, 0, 0), Vector3.Lerp(a, b, .6f), b * R(1.0f, 1.45f), Vector3.Lerp(b * 1.7f, straw, R(0, .35f)), up: 1); }
        for (int i = 0; i < 6; i++) { Next(); float yaw = R(0, 6), off = R(0, .2f); Blade(new(new(MathF.Cos(yaw) * off, .01f, MathF.Sin(yaw) * off), R(0, 6), R(1.0f, 1.45f), R(-.1f, .3f), R(.16f, .32f)), .010f, 0, new(2, 1, 1, 1), i < 3 ? new(1, 1.9f, 3, 0) : new(1, 0, 0, 0), straw * .6f, straw * .85f, straw * R(.8f, 1.1f), up: 1); }
    }
    /// <summary>Small ears left and right along the end of a stalk: seeds, silk, awns.</summary>
    void Ears(in Path p, float from, int n, float len, float width, float open, Vector3 a, Vector3 b, float glow = 0, float droop = .5f, By? wide = null, float taper = .5f, int segs = 2)
    {
        var w = wide ?? new By(1, 1.2f, 0, 0); for (int k = 0; k < n; k++) { float t = from + (1 - from) * k / n, y = k * 2.4f + R(-.3f, .3f), l = len * (1 - taper * k / n) * R(.8f, 1.15f); Blade(new(p.Place(t), y, open * R(.7f, 1.3f), droop, l), width, 1, new(segs, segs, 1, 1), new(w[0], k % 2 == 0 ? w[1] * 1.3f : 0, k % 3 == 0 ? w[2] : 0, 0), a, Vector3.Lerp(a, b, .6f), b, glow); }
    }

    // --- The eight kinds ---
    static readonly By Some = new(15, 9, 6, 4);
    void Grow(ThicketKind kind, int layer)
    {
        switch (kind)
        {
            case ThicketKind.LanternGrass: // a summer meadow, with paper lanterns on arching stalks
            {
                Vector3 a = Rgb(.090f, .105f, .045f), b = Rgb(.255f, .295f, .115f), c = Rgb(.455f, .475f, .215f), straw = Rgb(.54f, .48f, .30f); if (layer == 0) { Cover(Rgb(.075f, .09f, .04f), Rgb(.185f, .215f, .09f), straw); break; }
                if (layer == 1) { Tuft(15, Some, .34f, .80f, .03f, .42f, .75f, .0135f, 0, a, b, c, straw); Next(); var stalk = new Path(new(.02f, -.04f, .01f), R(0, 6), .08f, .55f, .92f, 2.2f); Blade(stalk, .006f, 4, new(4, 2, 1, 1), new(1, 1.6f, 2.5f, 0), b, straw * .8f, straw); Ears(stalk, .72f, 7, .060f, .010f, .45f, straw * .75f, straw * 1.15f); break; }
                Tuft(8, new(8, 5, 3, 2), .55f, .96f, .03f, .25f, .6f, .014f, 0, a, b, c, straw); float turn = R(0, 6);
                for (int i = 0; i < 3; i++)
                {
                    Next(); var p = new Path(new(R(-.06f, .06f), -.04f, R(-.06f, .06f)), turn + i * 2.1f + R(-.5f, .5f), R(.02f, .14f), R(1.9f, 2.5f), R(.86f, 1.22f), 3.4f); float size = R(.60f, .90f); By who = i == 2 ? new(1, 1, 0, 0) : By.All(1); Blade(p, .010f, 4, new(8, 5, 3, 2), i == 2 ? new(1, 1.4f, 0, 0) : new(1, 1.4f, 2.2f, 3.2f), a, Rgb(.24f, .27f, .12f), Rgb(.40f, .33f, .17f)); var tip = p.Place(.985f); var down = Vector3.Normalize(new Vector3(0, -1, 0) + p.Out * .15f);
                    // The lantern: thin paper over ribs, darkest at the top, with a small point below.
                    Span<Vector3> body = [new(.008f, 0, 0), new(.030f, .016f, .25f), new(.045f, .050f, .7f), new(.043f, .082f, 1), new(.026f, .118f, .8f), new(.003f, .150f, .3f)]; for (int k = 0; k < body.Length; k++) { body[k].X *= size; body[k].Y *= size; } Turned(tip, down, body, new(8, 5, 3, 2), new(who[0], who[1], who[2] * 1.15f, who[3] * 1.5f), Rgb(.33f, .22f, .12f), Rgb(.66f, .50f, .30f), .35f, 1, 1, .18f);
                    if (i < 2) Ears(new Path(tip - down * .01f, turn, .2f, 0, .02f), 0, 3, .05f, .012f, 1.5f, Rgb(.20f, .20f, .09f), Rgb(.36f, .32f, .15f), 0, .9f, new(1, 0, 0, 0), 0);
                } break;
            }
            case ThicketKind.Reeds: // silver grass by the water: tall canes and hanging silk
            {
                Vector3 a = Rgb(.120f, .130f, .075f), b = Rgb(.300f, .320f, .185f), c = Rgb(.510f, .490f, .330f), straw = Rgb(.66f, .58f, .41f); if (layer == 0) { Cover(Rgb(.07f, .10f, .06f), Rgb(.17f, .23f, .13f), straw, 1.05f, .8f); break; }
                if (layer == 1) { Tuft(13, new(13, 8, 6, 4), .48f, 1.06f, .02f, .26f, .55f, .0155f, 0, a, b, c, straw, .2f); break; }
                float turn = R(0, 6); for (int i = 0; i < 4; i++)
                {
                    Next(); float yaw = turn + i * 1.7f + R(-.3f, .3f), off = R(.03f, .14f); var p = new Path(new(MathF.Cos(yaw) * off, -.04f, MathF.Sin(yaw) * off), yaw, R(.01f, .10f), R(.35f, .75f), R(.98f, 1.32f), 3); By far = i == 3 ? new(1, 1.4f, 0, 0) : new(1, 1.4f, 2.4f, 3.4f); Blade(p, .0105f, 4, new(6, 4, 2, 2), far, a, b, Rgb(.50f, .46f, .32f)); if (lod < 2) for (int k = 0; k < 2; k++) { float t = .28f + k * .24f; Turned(p.Place(t), p.Along(t), [new(.005f, -.012f, 0), new(.0085f, 0, 1), new(.005f, .012f, 0)], new(4, 3, 3, 3), new(1, 1.2f, 0, 0), Rgb(.20f, .27f, .20f), Rgb(.40f, .62f, .54f), 0, .75f); }
                    for (int k = 0; k < 2; k++) Blade(new(p.Place(R(.15f, .5f)), R(0, 6), .45f, 1.1f, R(.34f, .52f)), .015f, 1, new(4, 2, 1, 1), new(1, 1.4f, 0, 0), b, b, c);
                    // The plume: long silk that hangs to one side, rosy where it leaves the stalk.
                    Vector3 pa = Rgb(.43f, .34f, .28f), pb = Rgb(.61f, .52f, .42f), pc = Rgb(.74f, .67f, .55f); int n = 16; for (int k = 0; k < n; k++) { float h = k / (float)n, t = .74f + .25f * h; By w = new(1, k % 2 == 0 ? 2 : 0, k % 5 == 0 ? 4.8f : 0, k == 0 ? 9.5f : 0); Blade(new(p.Place(t), yaw + MathF.Sin(k * 2.4f) * 1.5f, .22f + .15f * h, .95f - .2f * h, R(.17f, .26f) * (1 - .35f * h)), .0105f, 1, new(k % 2 == 0 ? 3 : 2, 2, 2, 1), i == 3 ? new(w[0], w[1], 0, 0) : w, pa, pb, pc, .04f); }
                } break;
            }
            case ThicketKind.GlowFern: // a deep wood's floor: dark green fans, with a little light in the youngest
            {
                Vector3 a = Rgb(.075f, .095f, .045f), b = Rgb(.235f, .325f, .135f), c = Rgb(.430f, .510f, .240f), straw = Rgb(.40f, .30f, .17f); if (layer == 0) { Cover(Rgb(.065f, .085f, .045f), Rgb(.170f, .215f, .105f), straw, 1.15f, 1.15f); break; }
                if (layer == 1) { float t0 = R(0, 6); for (int i = 0; i < 4; i++) { Next(); Frond(new(new(0, -.03f, 0), t0 + i * 1.257f + R(-.35f, .35f), R(.35f, .85f), R(.5f, 1.0f), R(.30f, .52f), 1.3f), R(.080f, .105f), 5, i < 3 ? new(1, 1, 1.15f, 1.9f) : new(1, 1, i == 3 ? 1.15f : 0, 0), a, b * .9f, Vector3.Lerp(b, c, .6f), .10f); } Tuft(4, new(4, 2, 1, 1), .28f, .50f, .1f, .5f, .6f, .010f, 0, a, b, c, straw, .4f); break; }
                float turn = R(0, 6); for (int i = 0; i < 7; i++) { Next(); var p = new Path(new(0, -.03f, 0), turn + i * .898f + R(-.25f, .25f), R(.12f, .42f), R(.95f, 1.45f), R(.72f, 1.08f), 1.7f); Frond(p, R(.120f, .150f), 8, i == 6 ? new(1, 1, 0, 0) : i < 4 ? new(1, 1, 1.1f, 1.9f) : new(1, 1, 1.1f, 0), a, b, c, .38f); }
                for (int i = 0; i < 2; i++)
                {   // Young ones, still rolled up, with a light in the middle
                    Next(); float yaw = R(0, 6), h = R(.44f, .70f); var p = new Path(new(R(-.05f, .05f), -.04f, R(-.05f, .05f)), yaw, .05f, 5.6f, h, 5); Blade(p, .016f, 4, new(12, 7, 2, 1), new(1, 1.3f, 0, 0), a, Rgb(.16f, .20f, .09f), Rgb(.30f, .36f, .18f), .35f); float r = .017f; Turned(p.Place(.95f) - Vector3.UnitY * r, Vector3.UnitY, [new(.003f, 0, 0), new(r, r * .9f, .6f), new(r * .8f, r * 1.5f, 1), new(.003f, r * 2, 1)], new(6, 4, 3, 3), new(1, 1.2f, 1.6f, 0), Rgb(.22f, .42f, .28f), Rgb(.46f, .70f, .52f), .9f, 1);
                } break;
            }
            case ThicketKind.EmberBrush: // dry heath: dark twigs, russet leaves, a live coal at each tip
            {
                Vector3 a = Rgb(.085f, .060f, .040f), b = Rgb(.285f, .165f, .085f), c = Rgb(.500f, .325f, .165f), straw = Rgb(.56f, .43f, .26f), wood = Rgb(.105f, .075f, .060f); if (layer == 0) { Cover(Rgb(.07f, .06f, .035f), Rgb(.20f, .14f, .075f), straw, .95f); break; }
                if (layer == 1) { Tuft(14, new(14, 8, 6, 4), .26f, .62f, .05f, .48f, .55f, .0125f, 0, a, b, c, straw, .22f); break; }
                float turn = R(0, 6); for (int i = 0; i < 6; i++)
                {
                    Next(); var p = new Path(new(0, -.04f, 0), turn + i * 1.05f + R(-.25f, .25f), i == 0 ? .06f : R(.28f, .80f), R(-.5f, -.1f), R(.46f, .80f), 1.2f); By far = i < 5 ? new(1, 1.3f, 2, 0) : new(1, 1.3f, 0, 0); Blade(p, .013f, 4, new(4, 2, 1, 1), far, wood, wood * 1.25f, Rgb(.25f, .12f, .08f), 0, 0, 4); int n = 10; if (lod == 3 && i < 4) Blade(p, .14f, 1, By.All(1), By.All(1), Rgb(.17f, .10f, .07f), Rgb(.32f, .17f, .10f), Rgb(.46f, .25f, .14f), .25f);
                    for (int k = 0; k < n; k++) { float t = .26f + .70f * k / n, y = k * 2.4f + i, l = R(.075f, .125f) * (1 - .25f * t), red = R(0, 1); var leaf = Vector3.Lerp(Rgb(.285f, .135f, .085f), Rgb(.380f, .240f, .120f), red); Blade(new(p.Place(t), y, .75f - .2f * t, -.3f, l), .030f, 1, new(2, 1, 1, 1), new(1, k % 2 == 0 ? 2.1f : 0, k % 4 == 0 && i < 5 ? 4.6f : 0, 0), leaf * .55f, leaf, leaf * 1.45f, .10f * t); }
                    // A bud at each end, slim and closed, with the fire just showing at its point
                    foreach (int k in stackalloc[] { 0, 1, 2 }) { var at = p.Place(k == 0 ? .99f : .90f - k * .10f); var way = Vector3.Normalize(p.Along(1) + p.Side * (k == 0 ? 0 : k == 1 ? .8f : -.8f)); float s = k == 0 ? 1 : .7f; Turned(at, way, [new(.004f * s, 0, 0), new(.0130f * s, .026f * s, .4f), new(.001f, .078f * s, 1)], k == 0 ? new(4, 3, 3, 2) : new(3, 3, 3, 2), k == 0 ? new(1, 1.15f, 1.7f, i < 4 ? 3 : 0) : new(1, k == 1 ? 1.2f : 0, 0, 0), Rgb(.27f, .09f, .055f), Rgb(.78f, .40f, .17f), .05f, 1); }
                } break;
            }
            case ThicketKind.FrostBloom: // high pasture after a clear night: pale leaves edged with rime, white stars
            {
                Vector3 a = Rgb(.150f, .175f, .130f), b = Rgb(.340f, .385f, .305f), c = Rgb(.570f, .610f, .540f), straw = Rgb(.60f, .57f, .48f); if (layer == 0) { Cover(Rgb(.165f, .195f, .165f), Rgb(.345f, .390f, .345f), straw, 1, 1.1f); break; }
                if (layer == 1) { Tuft(14, new(14, 8, 6, 4), .48f, .84f, .05f, .36f, .6f, .0165f, 0, a, b, c, straw, .15f, .11f, 3); break; }
                Tuft(6, new(6, 4, 2, 1), .26f, .44f, .2f, .6f, .5f, .026f, 1, a, b, c, straw, .1f, .05f, 3); float turn = R(0, 6); for (int i = 0; i < 4; i++)
                {
                    Next(); var p = new Path(new(R(-.05f, .05f), -.04f, R(-.05f, .05f)), turn + i * 1.7f, R(.05f, .30f), R(.1f, .45f), R(.56f, .86f)); float size = R(.60f, .95f), roll = R(0, 6), cup = R(.95f, 1.25f); By far = i == 3 ? new(1, 1.2f, 0, 0) : new(1, 1.2f, 2, 3); Blade(p, .0075f, 4, new(3, 2, 1, 1), far, a, Rgb(.26f, .33f, .29f), Rgb(.42f, .48f, .44f));
                    // The bloom: two rounds of narrow petals with a cold light in the heart.
                    var top = p.Place(1); for (int k = 0; k < 8; k++) Blade(new(top, roll + k * MathF.Tau / 8 + R(-.1f, .1f), cup, -.30f, .098f * size * R(.9f, 1.1f)), .037f * size, 3, new(3, 2, 2, 1), i == 3 ? new(1, 1.05f, 0, 0) : new(1, 1.05f, k % 2 == 0 ? 2.1f : 0, k % 4 == 0 ? 4.4f : 0), Rgb(.44f, .53f, .62f), Rgb(.72f, .78f, .83f), Rgb(.88f, .90f, .91f), .03f, .30f, 3, .9f);
                    for (int k = 0; k < 5; k++) Blade(new(top + Vector3.UnitY * .006f, roll + .4f + k * MathF.Tau / 5, .55f, -.25f, .048f * size), .020f * size, 3, new(2, 1, 1, 1), new(1, 1.2f, 0, 0), Rgb(.52f, .62f, .70f), Rgb(.80f, .85f, .88f), Rgb(.92f, .94f, .94f), .05f, .4f, 3, .8f); Turned(top, Vector3.UnitY, [new(.008f, .002f, .3f), new(.011f, .012f, 1), new(.002f, .022f, 1)], new(4, 3, 3, 2), new(1, 1, 0, 0), Rgb(.50f, .62f, .55f), Rgb(.82f, .86f, .70f), .7f, 1);
                } break;
            }
            case ThicketKind.CrystalScrub: // stony ground: grey wiry grass round slim smoky crystals
            {
                Vector3 a = Rgb(.105f, .090f, .085f), b = Rgb(.300f, .265f, .250f), c = Rgb(.540f, .490f, .450f), straw = Rgb(.60f, .53f, .44f); if (layer == 0) { Cover(Rgb(.09f, .085f, .075f), Rgb(.215f, .20f, .175f), straw, .85f); break; }
                if (layer == 1) { Tuft(14, new(14, 8, 6, 4), .41f, .80f, .05f, .46f, .40f, .0136f, 0, a, b, c, straw, .25f); break; }
                float turn = R(0, 6); Vector3 va = Rgb(.150f, .120f, .180f), vb = Rgb(.450f, .390f, .520f), wa = Rgb(.120f, .155f, .195f), wb = Rgb(.420f, .520f, .580f);
                for (int i = 0; i < 8; i++) { Next(); own = .5f; float yaw = turn + i * 2.4f, lean = i == 0 ? .10f : R(.20f, .85f), len = i == 0 ? .74f : i < 4 ? R(.34f, .58f) : R(.12f, .26f), r = len * R(.046f, .066f) + .008f; bool blue = i % 4 == 2; var d = new Vector3(MathF.Cos(yaw) * MathF.Sin(lean), MathF.Cos(lean), MathF.Sin(yaw) * MathF.Sin(lean)); Crystal(new Vector3(MathF.Cos(yaw), 0, MathF.Sin(yaw)) * (i == 0 ? 0 : R(.03f, .10f)) - new Vector3(0, .05f, 0), d, len + .05f, r, new(6, 5, 3, 3), i < 3 ? new(1, 1.05f, 1.25f, 1.9f) : i < 5 ? new(1, 1.05f, 1.25f, 0) : new(1, 0, 0, 0), blue ? wa : va, blue ? wb : vb, .55f); }
                for (int i = 0; i < 5; i++)
                {   // Wiry twigs with a few small dry leaves and a splinter at the end
                    Next(); var p = new Path(new(0, -.04f, 0), turn + 1 + i * 1.3f, R(.25f, .8f), R(-.5f, .3f), R(.40f, .68f)); By far = i < 3 ? new(1, 1.5f, 2.6f, 0) : new(1, 1.5f, 0, 0); Blade(p, .0085f, 4, new(4, 2, 1, 1), far, a, b * .75f, b, 0, 0, 4); Ears(p, .30f, 9, .050f, .014f, .8f, b * .65f, c * .85f, 0, .2f, new(1, 2, 0, 0), .3f); Crystal(p.Place(.98f), p.Along(1), .065f, .0095f, new(4, 3, 3, 3), i < 3 ? new(1, 1.1f, 1.8f, 0) : new(1, 1.1f, 0, 0), va, vb, .8f);
                } break;
            }
            case ThicketKind.MistBells: // a damp glade of bluebells
            {
                Vector3 a = Rgb(.060f, .080f, .040f), b = Rgb(.165f, .220f, .100f), c = Rgb(.370f, .440f, .215f), straw = Rgb(.48f, .44f, .27f); if (layer == 0) { Cover(Rgb(.055f, .08f, .04f), Rgb(.150f, .205f, .090f), straw, 1.1f, 1.2f); break; }
                if (layer == 1) { Tuft(12, new(12, 8, 6, 4), .38f, .74f, .06f, .50f, 1.0f, .0190f, 0, a, b, c, straw, .1f); break; }
                Tuft(5, new(5, 3, 2, 1), .34f, .56f, .15f, .5f, 1.1f, .027f, 0, a, b, c, straw, 0, .05f); float turn = R(0, 6); for (int i = 0; i < 3; i++)
                {
                    Next(); var p = new Path(new(R(-.05f, .05f), -.04f, R(-.05f, .05f)), turn + i * 2.2f, R(.0f, .14f), R(1.5f, 2.1f), R(.70f, 1.00f), 2.8f); By far = i == 2 ? new(1, 1.4f, 0, 0) : new(1, 1.4f, 2.2f, 3); Blade(p, .0105f, 4, new(7, 4, 3, 2), far, a, Rgb(.16f, .20f, .13f), Rgb(.25f, .23f, .28f)); int n = 6;
                    for (int k = 0; k < n; k++)
                    {
                        float t = .50f + .49f * (k + .3f) / n, s = (1 - .45f * k / n) * R(.9f, 1.1f); var at = p.Place(t) + p.Side * ((k % 2 == 0 ? 1 : -1) * .012f) + p.Out * .010f; var way = Vector3.Normalize(new Vector3(0, -1, 0) + p.Out * .45f + p.Side * ((k % 2 == 0 ? 1 : -1) * .30f)); Vector3 ba = Rgb(.205f, .180f, .330f), bb = Rgb(.480f, .450f, .630f);
                        Span<Vector3> bell = [new(.004f, 0, 0), new(.0135f, .010f, .25f), new(.0165f, .038f, .65f), new(.0265f, .052f, 1)]; for (int j = 0; j < bell.Length; j++) { bell[j].X *= s * 1.15f; bell[j].Y *= s * 1.15f; } Turned(at, way, bell, new(5, 3, 3, 2), new(1, 1.1f, i < 2 && k % 2 == 0 ? 1.9f : 0, i < 2 && k % 4 == 0 ? 3.6f : 0), ba, bb, .10f, .55f, 1, .22f);
                    }
                } break;
            }
            default: // Sea holly: dunes, silver leaves, steel blue thistles
            {
                Vector3 a = Rgb(.150f, .165f, .130f), b = Rgb(.360f, .370f, .270f), c = Rgb(.570f, .545f, .400f), straw = Rgb(.62f, .55f, .40f); if (layer == 0) { Cover(Rgb(.16f, .18f, .14f), Rgb(.33f, .37f, .30f), straw, 1.1f); break; }
                if (layer == 1) { Tuft(13, new(13, 8, 6, 4), .46f, .82f, .04f, .36f, .45f, .0150f, 0, a, b, c, straw, .22f); break; }
                float turn = R(0, 6); for (int i = 0; i < 6; i++) { Next(); Blade(new(new(0, -.03f, 0), turn + i * 1.05f, R(.5f, .9f), R(.1f, .5f), R(.22f, .36f)), .055f, 1, new(3, 2, 1, 1), i < 3 ? new(1, 1.1f, 1.8f, 2.4f) : new(1, 1.1f, 0, 0), Rgb(.17f, .21f, .19f), Rgb(.34f, .40f, .37f), Rgb(.56f, .62f, .58f)); }
                for (int i = 0; i < 4; i++)
                {
                    Next(); var p = new Path(new(0, -.04f, 0), turn + i * 1.65f, i == 0 ? .05f : R(.15f, .45f), R(-.25f, .1f), i == 0 ? .78f : R(.46f, .70f)); By far = i == 3 ? new(1, 1.3f, 0, 0) : new(1, 1.3f, 2, 2.8f); Blade(p, .0105f, 4, new(3, 2, 1, 1), far, a, Rgb(.27f, .31f, .33f), Rgb(.28f, .33f, .46f)); var top = p.Place(1); var way = p.Along(1); float s = i == 0 ? 1.1f : R(.78f, 1); Vector3 ra = Rgb(.155f, .205f, .300f), rb = Rgb(.290f, .380f, .520f), rc = Rgb(.560f, .640f, .720f);
                    // A ruff of narrow spikes, long and short by turns, under a thistle's head.
                    int n = 14; for (int k = 0; k < n; k++) Blade(new(top, k * MathF.Tau / n + i, k % 2 == 0 ? 1.30f : 1.0f, -.40f, (k % 2 == 0 ? .125f : .085f) * s), .0155f * s, 1, new(2, 1, 1, 1), new(1, k % 2 == 0 ? 2.1f : 0, k % 3 == 0 && i < 3 ? 4.0f : 0, k % 5 == 0 && i < 3 ? 6 : 0), ra, rb, rc, .05f, 0, 0, .5f);
                    Turned(top - way * .006f, way, [new(.013f * s, 0, 0), new(.025f * s, .014f * s, .25f), new(.026f * s, .036f * s, .6f), new(.016f * s, .060f * s, .9f), new(.002f, .072f * s, 1)], new(6, 4, 3, 2), i == 3 ? new(1, 1.05f, 0, 0) : new(1, 1.05f, 1.3f, 1.9f), Rgb(.150f, .175f, .300f), Rgb(.400f, .470f, .700f), 0, .45f, 1, .26f);
                } break;
            }
        }
    }
}
