using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One corner of a meadow plant. P: on the line in the middle of a leaf, for a plant one yalm high. W: from there to the leaf's edge, times how many blades wide. RX, RZ: where on the ground the leaf stands, in yalms from the plant's middle.
/// S: across the leaf, -1 to 1. T: along it, 0 to 1. Mat: what it is made of (whole number) and which leaf it is (behind the point). D and T2: the same corner as part of the next, coarser level, so that one turns into the other unseen; DW is how many times as wide it gets, 0 when the leaf goes.</summary>
[StructLayout(LayoutKind.Sequential)] struct MeadowLeaf { public Vector3 P; public uint N, C; public Half S, T, Mat, Kind, WX, WY, WZ, Level, DX, DY, DZ, DW, RX, RZ, T2, Shape; }

/// <summary>
/// The meadow's plants, grown by code: for each MeadowKind a tuft of grass at four levels of detail, a herb, a flower and a stalk in seed of its own at two, and one broad clump for the distance. All our own design.
/// Mat: 0 living blade, 1 dead blade, 2 petal (its own colour), 3 herb's leaf (the kind's green, shaded by C), 4 stalk, 5 grains (straw, shaded by C).
/// </summary>
sealed class MeadowShapes
{
    /// <summary>Shapes 1 to 7 are the grass of each kind, 8 onwards herbs, 16 onwards flowers, 24 onwards grass in seed, 32 onwards the broad clumps far off.</summary>
    public const int Shapes = 40, Levels = 4, Herb = 8, Flower = 16, InSeed = 24, Wide = 32; /// <summary>How high a flower is made, in yalms.</summary>
    public const float FlowerTall = .72f; public readonly List<MeadowLeaf> V = new(); public readonly List<ushort> I = new(); public readonly Piece[] Pieces = new Piece[Shapes * Levels];
    Random rnd = new(1); int lod, shape, kind, start; float own; static readonly int[] left = [0, 12, 7, 5];
    public static int At(int shape, int level) => shape * Levels + level;
    /// <summary>How many levels of detail a shape has.</summary>
    public static int Of(int shape) => shape < Herb ? 4 : shape >= Wide ? 1 : 2;
    public MeadowShapes()
    {
        for (shape = 1; shape < Shapes; shape++) for (lod = 0; lod < Of(shape); lod++)
            {
                kind = shape & 7; if (kind == 0) continue; rnd = new Random(shape * 31 + 5); start = V.Count; int first = I.Count; if (shape < Herb) Tuft(); else if (shape < Flower) Grow((MeadowKind)kind); else if (shape >= Wide) Broad(); else if (shape >= InSeed) Seeded((MeadowKind)kind); else if (MeadowStyle.Of[kind].Flower > 0) Bloom((MeadowKind)kind);
                Pieces[At(shape, lod)] = new() { Base = start, First = first, Count = I.Count - first };
            }
    }
    float R(float a, float b) => a + (b - a) * rnd.NextSingle();
    static uint B(float v) => (uint)(Math.Clamp(v, 0, 1) * 255 + .5f); static uint Sn(float v) => (byte)(sbyte)MathF.Round(Math.Clamp(v, -1, 1) * 127);
    void Next() => own = .02f + .9f * rnd.NextSingle();
    int Put(Vector3 p, Vector3 w, Vector3 n, Vector3 c, float s, float t, int mat, Vector2 root, Vector3 move, float grow, float t2)
    {
        n = n.LengthSquared() > 1e-9f ? Vector3.Normalize(n) : Vector3.UnitY; V.Add(new MeadowLeaf { P = p, N = Sn(n.X) | Sn(n.Y) << 8 | Sn(n.Z) << 16, C = B(c.X) | B(c.Y) << 8 | B(c.Z) << 16 | 255u << 24, S = (Half)s, T = (Half)t, Mat = (Half)(mat + own), Kind = (Half)kind, WX = (Half)w.X, WY = (Half)w.Y, WZ = (Half)w.Z, Level = (Half)lod, DX = (Half)move.X, DY = (Half)move.Y, DZ = (Half)move.Z, DW = (Half)grow, RX = (Half)root.X, RZ = (Half)root.Y, T2 = (Half)t2, Shape = (Half)shape }); return V.Count - 1 - start;
    }
    void Tri(int a, int b, int c) { I.Add((ushort)a); I.Add((ushort)b); I.Add((ushort)c); }

    /// <summary>A line with one soft bend: angles are from upright.</summary>
    readonly struct Bow(Vector3 from, float yaw, float lean, float bend, float len)
    {
        public Vector3 Out => new(MathF.Cos(yaw), 0, MathF.Sin(yaw)); public Vector3 Side => new(-MathF.Sin(yaw), 0, MathF.Cos(yaw)); float A(float t) => lean + bend * t * MathF.Sqrt(t);
        public Vector3 Face(float t) => Vector3.UnitY * MathF.Sin(A(t)) - Out * MathF.Cos(A(t)); public Vector3 Along(float t) => Vector3.UnitY * MathF.Cos(A(t)) + Out * MathF.Sin(A(t));
        public Vector3 Place(float t) { var p = from; const int n = 8; float dt = t / n; for (int i = 0; i < n; i++) p += Along((i + .5f) * dt) * (len * dt); return p; }
    }
    /// <summary>Where a leaf is broken into straight pieces at each level, and how wide it is there. Widest at a third of its length.</summary>
    static readonly (float T, float W)[][] knots = [[(0, .55f), (.28f, 1), (.55f, .84f), (.80f, .50f), (1, 0)], [(0, .78f), (.50f, .96f), (1, 0)], [(0, 1.18f), (1, 0)], [(0, 1.18f), (1, 0)]], broad = [[(0, .25f), (.45f, 1), (.78f, .72f), (1, 0)], [(0, .6f), (.55f, 1.05f), (1, 0)]], stick = [[(0, 1), (.5f, .9f), (1, .7f)], [(0, 1), (1, .8f)]];
    /// <summary>What a corner tells the light about how high up it is. A lone triangle has most of its area low down, so its foot counts as standing a little higher, or coarse blades would be darker than fine ones.</summary>
    static float Up(float t, int level) => level >= 2 ? .15f + .85f * t : t;
    void Blade(in Bow p, float now, float then, int mat, Vector3 c, Vector2 root, (float T, float W)[][]? of = null, float up = .5f, Vector3? end = null, float rootT = 0)
    {
        if (now <= 0) return; of ??= knots; var k = of[Math.Min(lod, of.Length - 1)]; int nl = Math.Min(Math.Min(lod + 1, Of(shape) - 1), of.Length - 1); var q = of[nl]; int l = -1, r = -1; for (int i = 0; i < k.Length; i++)
        {
            float t = k[i].T, half = k[i].W * now * .5f; int j = 0; while (j < q.Length - 2 && t > q[j + 1].T) j++; float f = Math.Clamp((t - q[j].T) / (q[j + 1].T - q[j].T), 0, 1); var at = p.Place(t); var next = Vector3.Lerp(p.Place(q[j].T), p.Place(q[j + 1].T), f); float half2 = float.Lerp(q[j].W, q[j + 1].W, f) * (then > 0 ? then : now) * .5f, t1 = Up(t, lod), t2 = float.Lerp(Up(q[j].T, nl), Up(q[j + 1].T, nl), f); if (rootT > 0) { t1 = rootT + (1 - rootT) * t1; t2 = rootT + (1 - rootT) * t2; }
            var face = p.Face(t); if (face.Y < 0) face = -face; face = Vector3.Normalize(face + Vector3.UnitY * up); var col = end is { } e ? Vector3.Lerp(c, e, t) : c; float grow = then <= 0 ? 0 : half > 1e-5f ? half2 / half : 1; if (half <= 1e-5f) { int tip = Put(at, default, face, col, 0, t1, mat, root, next - at, 1, t2); Tri(l, r, tip); break; }
            var w = p.Side * half; int l2 = Put(at, -w, face - p.Side * .5f, col, -1, t1, mat, root, next - at, grow, t2), r2 = Put(at, w, face + p.Side * .5f, col, 1, t1, mat, root, next - at, grow, t2); if (l >= 0) { Tri(l, r, l2); Tri(r, r2, l2); } l = l2; r = r2;
        }
    }
    /// <summary>A tuft: blades of all lengths, bent mostly one way (+x, which the plant's yaw turns to where its clump hangs). The later ones go first, and those that stay get broader by as much.</summary>
    void Tuft()
    {
        var look = MeadowStyle.Of[kind]; int n = look.Blades; float turn = R(0, 6); for (int i = 0; i < n; i++)
        {
            // Three layers: long blades that arch over the neighbours, the body of the tuft, and broad low leaves that close the ground. Each level of detail keeps some of every layer.
            Next(); int layer = (i % 5) switch { 0 => 2, 1 or 3 => 0, _ => 1 }; float yaw = (turn + i * 2.4f + R(-.4f, .4f)) % MathF.Tau, off = MathF.Sqrt((i + .5f) / n) * .185f, luck = R(0, 1), face = (yaw > MathF.PI ? yaw - MathF.Tau : yaw) * (layer == 0 ? .95f : .66f) + R(-.35f, .35f), len, lean, bend, w = R(.80f, 1.20f);
            (len, lean, bend) = layer switch { 2 => (R(1.20f, 1.56f), R(.02f, .20f), R(1.05f, 2.05f)), 0 => (R(.36f, .58f), R(.55f, 1.05f), R(.35f, .75f)), _ => (R(.74f, 1.20f), R(.04f, .40f), R(.60f, 1.60f)) }; if (layer == 0) { w *= 3.0f; off *= .8f; }
            bool dead = luck < look.Dead && layer == 1; if (dead) { len = R(.42f, .80f); lean += .25f; }
            float W(int l) { int m = l == 0 ? n : Math.Min(n, left[l]); return i < m ? w * MathF.Pow(n / (float)m, .92f) : 0; } Blade(new(new(0, 0, 0), face, lean, bend, len), W(lod), lod < 3 ? W(lod + 1) : W(3), dead ? 1 : 0, new(.5f), new(MathF.Cos(yaw) * off, MathF.Sin(yaw) * off));
        }
    }
    /// <summary>Grass that has come into seed: a stalk or two above everything else, each with a head of its kind's own make. As high as the grass it stands in, and .4 over that.</summary>
    void Seeded(MeadowKind k)
    {
        float t0 = R(0, 6); int n = k is MeadowKind.Shore or MeadowKind.Snow or MeadowKind.Strange ? 1 : 2; for (int i = 0; i < n; i++)
        {
            Next(); float y = (i == 0 ? 0 : 2.3f) + R(-.5f, .5f), len = i == 0 ? 1.0f : R(.76f, .88f); var p = new Bow(default, y, R(.03f, .10f), k == MeadowKind.Forest ? .85f : .42f, len); var root = new Vector2(R(-.06f, .06f), R(-.06f, .06f)); Blade(p, Thin(.42f), .42f * 1.7f, 4, new(.50f), root, stick, .5f, null, .3f);
            // The head: a long spike, a loose plume or a row of grains, always a few narrow kites along the end of the stalk.
            var (from, size, wide, rows) = k switch { MeadowKind.Dry => (.74f, .085f, 1.25f, 7), MeadowKind.Moor => (.80f, .050f, 1.1f, 5), MeadowKind.Forest => (.62f, .060f, .9f, 6), MeadowKind.Shore => (.80f, .075f, 1.9f, 5), MeadowKind.Snow => (.82f, .045f, 1.0f, 4), MeadowKind.Strange => (.78f, .070f, 1.5f, 4), _ => (.72f, .070f, 1.05f, 7) };
            if (lod == 1) { rows = (rows + 1) / 2; size *= 1.5f; wide *= 1.6f; } for (int j = 0; j < rows; j++)
            {
                float t = from + (1 - from) * (j + .3f) / rows, open = (1 - .65f * j / rows) * (k is MeadowKind.Lush or MeadowKind.Forest ? .75f : .32f); var at = p.Place(t); var along = p.Along(t); var side = Vector3.Normalize(p.Side * MathF.Cos(j * 2.4f) + Vector3.Cross(along, p.Side) * MathF.Sin(j * 2.4f)); var way = Vector3.Normalize(along + side * open); var across = Vector3.Normalize(Vector3.Cross(way, side + new Vector3(.01f, .02f, .03f)) + side * .3f); float l2 = size * (1.15f - .45f * j / rows); float tone = R(.40f, .52f);
                int a0 = Put(at, default, across + Vector3.UnitY, new(tone * .8f), 0, .80f, 5, root, default, 1, .80f), l = Put(at + way * l2 * .45f, -across * wide, -across + Vector3.UnitY, new(tone), -1, .92f, 5, root, default, 1, .92f), r = Put(at + way * l2 * .45f, across * wide, across + Vector3.UnitY, new(tone), 1, .92f, 5, root, default, 1, .92f), top = Put(at + way * l2, default, way + Vector3.UnitY, new(tone * 1.1f), 0, 1, 5, root, default, 1, 1); Tri(a0, l, r); Tri(l, top, r);
            }
        }
    }
    /// <summary>What a whole patch of meadow comes down to from very far: some broad tongues in a disc one wide, leaning every way. P and heights count in its height, W and R in its width. Each starts below the ground, so that none hangs where the land is drawn a little lower.</summary>
    void Broad()
    {
        for (int i = 0; i < 9; i++) { Next(); float a = i * 2.4f + R(-.3f, .3f), off = MathF.Sqrt((i + .5f) / 9) * .46f, turn = R(0, 6.28f), lean = R(.1f, .9f), high = i % 3 == 0 ? R(.95f, 1.15f) : R(.62f, .95f), wide = R(.15f, .23f); var side = new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)); var way = new Vector3(-side.Z, 0, side.X) * lean; var root = new Vector2(MathF.Cos(a) * off, MathF.Sin(a) * off); var nn = Vector3.UnitY * 1.5f - way; int l = Put(new(0, -.30f, 0), -side * wide, nn, new(.5f), -1, 0, 0, root, default, 1, 0), r = Put(new(0, -.30f, 0), side * wide, nn, new(.5f), 1, 0, 0, root, default, 1, 0), t = Put(way + Vector3.UnitY * high, default, nn, new(.5f), 0, 1, 0, root, default, 1, 1); Tri(l, r, t); }
    }
    /// <summary>A few blades round the foot of a herb or flower, so that it stands in the grass and not in a hole.</summary>
    void Few(int n, float high) { for (int i = 0; i < n; i++) { Next(); float yaw = i * 2.4f + R(-.4f, .4f), off = R(.03f, .13f); Blade(new(default, yaw, R(.1f, .5f), R(.3f, .8f), high * R(.6f, 1)), lod == 0 ? 1 : i < (n + 1) / 2 ? 1.8f : 0, lod == 0 && i < (n + 1) / 2 ? 1.8f : lod == 0 ? 0 : 1.8f, 0, new(.5f), new(MathF.Cos(yaw) * off, MathF.Sin(yaw) * off)); } }
    float Thin(float w) => lod == 0 ? w : w * 1.7f;
    void Stalk(in Bow p, float w, Vector2 root = default) => Blade(p, Thin(w), w * 1.7f, 4, new(.42f), root, stick);
    void Leaf(in Bow p, float w, float tone, Vector2 root = default, bool stays = true, float low = .35f) { if (lod == 1 && !stays) return; Blade(p, w * (lod == 0 ? 1 : 1.1f), stays ? w * 1.1f : 0, 3, new(tone), root, broad, 1, null, low); }
    /// <summary>A flat round head with its middle raised or sunk: n petals, each a small kite.</summary>
    void Petals(Vector3 at, int n, float r, float w, float rise, Vector3 heart, Vector3 petal, float turn, bool all = true)
    {
        int step = lod == 0 || all ? 1 : 2; for (int k = 0; k < n; k += step) { float a = turn + k * MathF.Tau / n; var d = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); var side = new Vector3(-d.Z, 0, d.X); float half = w * .5f * step * (lod == 0 ? 1 : 1.25f); var mid = at + d * (r * .62f) + Vector3.UnitY * (rise * .5f); var nrm = Vector3.UnitY - d * (rise / r * .8f); int a0 = Put(at, default, nrm, heart, 0, .9f, 2, default, default, 1, .9f), l = Put(mid, -side * half * 100, nrm, petal, -1, .95f, 2, default, default, 1, .95f), q = Put(mid, side * half * 100, nrm, petal, 1, .95f, 2, default, default, 1, .95f), t = Put(at + d * r + Vector3.UnitY * rise, default, nrm, petal * 1.04f, 0, 1, 2, default, default, 1, 1); Tri(a0, l, q); Tri(l, t, q); }
    }
    /// <summary>A small closed shape hanging or standing on a point: pods, cones.</summary>
    void Bud(Vector3 at, Vector3 way, float len, float w, Vector3 a, Vector3 b, int mat = 2)
    {
        way = Vector3.Normalize(way); var u = Vector3.Normalize(Vector3.Cross(way, new(.3f, .2f, 1))); var v = Vector3.Cross(way, u); foreach (var s in lod == 0 ? new[] { u, v } : [u]) { int a0 = Put(at, default, s, a, 0, .85f, mat, default, default, 1, .85f), l = Put(at + way * len * .62f, -s * w * 50, v, b, -1, .95f, mat, default, default, 1, .95f), r = Put(at + way * len * .62f, s * w * 50, v, b, 1, .95f, mat, default, default, 1, .95f), t = Put(at + way * len, default, way, b, 0, 1, mat, default, default, 1, 1); Tri(a0, l, r); Tri(l, t, r); }
    }
    // Heights below are real ones, in yalms: herbs and flowers keep their size. A petal's W is measured in hundredths of a yalm, a leaf's in blades.
    void Grow(MeadowKind k)
    {
        float t0 = R(0, 6); switch (k)
        {
            case MeadowKind.Lush: Few(4, .30f); for (int i = 0; i < 5; i++) { Next(); float y = t0 + i * 1.26f; var p = new Bow(default, y, R(.15f, .5f), .2f, R(.10f, .14f)); Stalk(p, .35f); var top = p.Place(1); for (int j = -1; j <= 1; j++) Leaf(new(top, y + j * 1.05f, 1.05f, .35f, j == 0 ? .085f : .068f), 2.5f, j == 0 ? .56f : .48f, default, i < 4); } break; // palmleaf
            case MeadowKind.Dry: Few(6, .34f); { var p = new Bow(default, t0, .08f, .3f, .55f); Next(); Stalk(p, .45f); for (int i = 0; i < 5; i++) Bud(p.Place(.52f + i * .11f), p.Along(.8f) * .6f + (i % 2 == 0 ? p.Side : -p.Side), .045f, .018f, new(.34f, .27f, .15f), new(.50f, .41f, .24f)); } break; // rattlestalk
            case MeadowKind.Moor: Few(3, .24f); for (int i = 0; i < 17; i++) { Next(); float y = i * 2.4f, q = MathF.Sqrt(i / 17f); Leaf(new(new(MathF.Cos(y) * q * .05f, .075f * (1 - q * q), MathF.Sin(y) * q * .05f), y, .5f + .7f * q, .3f, .055f), 1.7f, .44f + .14f * (1 - q), new(MathF.Cos(y) * q * .06f, MathF.Sin(y) * q * .06f), i < 9, .5f); } break; // cushionwort
            case MeadowKind.Forest: Few(4, .24f); for (int i = 0; i < 4; i++) { Next(); Leaf(new(new(0, .02f, 0), t0 + i * 1.57f + R(-.2f, .2f), 1.05f, .45f, R(.18f, .23f)), 4.2f, R(.46f, .56f)); } break; // ribleaf
            case MeadowKind.Shore: Few(4, .30f); for (int i = 0; i < 7; i++) { Next(); Leaf(new(default, t0 + i * .9f, R(.35f, .8f), .25f, R(.11f, .15f)), 2.6f, R(.50f, .62f), default, i < 5); } break; // saltpaddle
            case MeadowKind.Snow: Few(2, .16f); for (int i = 0; i < 11; i++) { Next(); Leaf(new(new(0, .01f, 0), i * 2.4f, .7f + .04f * i, .2f, .05f + .003f * i), 1.6f, .56f - .012f * i, default, i < 7); } break; // rimewort
            default: Few(4, .28f); for (int i = 0; i < 3; i++) // twistleaf: ribbons that turn once about themselves
                {
                    Next(); var p = new Bow(default, t0 + i * 2.1f, .12f, .35f, .30f); int n = lod == 0 ? 7 : 4, l = -1, r = -1; for (int j = 0; j <= n; j++) { float t = j / (float)n, a = t * MathF.Tau + i; var w = (p.Side * MathF.Cos(a) + p.Face(t) * MathF.Sin(a)) * (.9f * (1 - .75f * t)); var at = p.Place(t); var nn = p.Face(t) * MathF.Cos(a) - p.Side * MathF.Sin(a); var c = new Vector3(.50f + .10f * MathF.Cos(a)); int l2 = Put(at, -w, nn, c, -1, .25f + .75f * t, 3, default, default, 1, .25f + .75f * t), r2 = Put(at, w, nn, c, 1, .25f + .75f * t, 3, default, default, 1, .25f + .75f * t); if (l >= 0) { Tri(l, r, l2); Tri(r, r2, l2); } l = l2; r = r2; }
                } break;
        }
    }
    void Bloom(MeadowKind k)
    {
        var look = MeadowStyle.Of[kind]; Vector3 pc = look.Petal, hc = look.Heart; float t0 = R(0, 6); switch (k)
        {
            case MeadowKind.Lush: Few(4, .62f); for (int i = 0; i < 3; i++) { Next(); var p = new Bow(default, t0 + i * 2.2f, .10f + .05f * i, .28f, i == 0 ? .74f : i == 1 ? .62f : .68f); Stalk(p, .36f); Petals(p.Place(1), 5, .030f, .032f, .014f, hc, pc, t0 + i); } break; // creamcup
            case MeadowKind.Dry: Few(4, .60f); { Next(); var p = new Bow(default, t0, .08f, .40f, .75f); Stalk(p, .40f); var top = p.Place(1); for (int i = 0; i < (lod == 0 ? 12 : 5); i++) { float y = i * 2.4f; var d = new Vector3(MathF.Cos(y) * .6f, 1 - i * .05f, MathF.Sin(y) * .6f); Bud(top, d, .050f, lod == 0 ? .0065f : .016f, hc, pc); } } break; // duskthread
            case MeadowKind.Moor: Few(4, .58f); { Next(); var p = new Bow(default, t0, .05f, 1.0f, .80f); Stalk(p, .42f); for (int i = 0; i < 4; i++) Bud(p.Place(.64f + i * .115f), new Vector3(0, -1, 0) + p.Out * .5f, .050f, .028f, hc, pc); } break; // hookbell
            case MeadowKind.Forest: Few(4, .60f); for (int i = 0; i < 3; i++) { Next(); var p = new Bow(default, t0 + i * 2.2f, .12f, .25f, i == 0 ? .73f : .58f + .05f * i); Stalk(p, .34f); Petals(p.Place(1), 4, .032f, .019f, .007f, hc, pc, t0 - i); } break; // palestar
            case MeadowKind.Shore: Few(4, .60f); { Next(); var p = new Bow(default, t0, .07f, .22f, .74f); Stalk(p, .46f); var top = p.Place(1); int n = lod == 0 ? 14 : 5; for (int i = 0; i < n; i++) { float y = i * 2.4f, q = MathF.Sqrt((i + .3f) / n) * .042f; Bud(top + new Vector3(MathF.Cos(y) * q, .010f * (1 - i / (float)n), MathF.Sin(y) * q), new(MathF.Cos(y) * .3f, 1, MathF.Sin(y) * .3f), .018f, lod == 0 ? .016f : .028f, hc, pc); } } break; // foamhead
            default: Few(4, .60f); { Next(); var p = new Bow(default, t0, .10f, .42f, .76f); Stalk(p, .42f); Petals(p.Place(1), 6, .035f, .036f, .045f, hc, pc, t0); } break; // hollowcap
        }
    }
}
