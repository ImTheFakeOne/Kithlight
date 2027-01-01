using System.Numerics; using Kithlight.Core.Models;
namespace Kithlight.Sculpting;

/// <summary>A finished level before it is packed: as many corners as it likes.</summary>
public sealed class RawLevel { public SkinVertex[] V = []; public int[] I = []; }
/// <summary>Draft: one level, coarse, in a second or so. Fine: all three, as they ship.</summary>
public enum Care { Draft, Fine }
public sealed class Built { public RawLevel[] Levels = []; public Part[] Parts = []; public string[] Names = []; public Vector4[] Balls = []; public float Height, Hover, Face; public string Notes = ""; }

public sealed partial class Sculpt
{
    sealed class Mesh { public readonly List<Vector3> P = new(); public readonly List<int> I = new(), /*skin number, or -1 - piece*/ Tag = new(), /*corner of its piece*/ From = new(); }
    float size = 1, cell = .1f; bool draft; readonly Dictionary<string, int> jointNo = new();

    // --- The field of one skin ---
    static float Field(Skin k, Vector3 p)
    {
        float d = 1e6f; foreach (var s in k.Shapes)
        {   // Whatever is too far off to matter is not asked.
            if (s.Use == Role.Brush) continue; float far = Vector3.Distance(p, s.Mid) - s.Big; if (s.Use == Role.Matter) { if (far * .7f > d + s.Melt && d < 1e5f) continue; d = Shape.Smin(d, s.D(p), s.Melt); } else { if (far * .7f > s.Melt - d) continue; d = Shape.Smax(d, -s.D(p), s.Melt); }
        }
        if (k.Relief is { } r && MathF.Abs(d) < k.ReliefMost * 3 + .5f) d += r(p); return d;
    }
    static Vector3 Slope(Skin k, Vector3 p, float e) { var g = new Vector3(Field(k, p + new Vector3(e, 0, 0)) - Field(k, p - new Vector3(e, 0, 0)), Field(k, p + new Vector3(0, e, 0)) - Field(k, p - new Vector3(0, e, 0)), Field(k, p + new Vector3(0, 0, e)) - Field(k, p - new Vector3(0, 0, e))); return g / (2 * e); }
    (Vector3 Lo, Vector3 Hi) Box(Skin k) { var lo = new Vector3(1e9f); var hi = -lo; foreach (var s in k.Shapes) if (s.Use == Role.Matter) { var r = new Vector3(s.Big + s.Melt * .3f + k.ReliefMost); lo = Vector3.Min(lo, s.Mid - r); hi = Vector3.Max(hi, s.Mid + r); } return (lo, hi); }
    float CellOf(Skin k) => (k.Cell > 0 ? k.Cell : cell) * (draft ? 1.6f : 1);

    /// <summary>A net thrown over the field: one corner in every small cube the surface passes through.</summary>
    void Nets(Skin k, int tag, Mesh m)
    {
        float c = CellOf(k); var (lo, hi) = Box(k); lo -= new Vector3(c * 2); hi += new Vector3(c * 2); var dim = (hi - lo) / (c * 8); int bx = (int)dim.X + 1, by = (int)dim.Y + 1, bz = (int)dim.Z + 1; if ((long)bx * by * bz > 400_000) throw new InvalidOperationException($"{k.Name}: its detail is too fine for its size"); long nx = bx * 8 + 1, ny = by * 8 + 1;
        var found = new List<(long At, Vector3 P, int Mask)>[bx * by * bz]; float ball = c * 8 * .8661f;
        Parallel.For(0, found.Length, () => new float[729], (b, _, g) =>
        {
            int x0 = b % bx * 8, y0 = b / bx % by * 8, z0 = b / (bx * by) * 8; var mid = lo + new Vector3(x0 + 4, y0 + 4, z0 + 4) * c; if (MathF.Abs(Field(k, mid)) > ball * 1.5f + k.ReliefMost) return g; bool pos = false, neg = false;
            for (int z = 0, i = 0; z < 9; z++) for (int y = 0; y < 9; y++) for (int x = 0; x < 9; x++, i++) { float d = Field(k, lo + new Vector3(x0 + x, y0 + y, z0 + z) * c); g[i] = d; if (d < 0) neg = true; else pos = true; } if (!pos || !neg) return g; var list = new List<(long, Vector3, int)>();
            for (int z = 0; z < 8; z++) for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++)
            {
                int i = z * 81 + y * 9 + x, mask = 0; for (int q = 0; q < 8; q++) if (g[i + (q & 1) + (q >> 1 & 1) * 9 + (q >> 2) * 81] < 0) mask |= 1 << q; if (mask is 0 or 255) continue; var sum = Vector3.Zero; int n = 0;
                for (int q = 0; q < 8; q++) for (int a = 1; a < 8; a <<= 1) { if ((q & a) != 0) continue; int r = q | a; if ((mask >> q & 1) == (mask >> r & 1)) continue; float u = g[i + (q & 1) + (q >> 1 & 1) * 9 + (q >> 2) * 81], v = g[i + (r & 1) + (r >> 1 & 1) * 9 + (r >> 2) * 81]; var A = new Vector3(q & 1, q >> 1 & 1, q >> 2); var B = new Vector3(r & 1, r >> 1 & 1, r >> 2); sum += Vector3.Lerp(A, B, u / (u - v)); n++; }
                list.Add(((z0 + z) * ny * nx + (y0 + y) * nx + x0 + x, lo + (new Vector3(x0 + x, y0 + y, z0 + z) + sum / n) * c, mask));
            }
            found[b] = list; return g;
        }, _ => { });
        var at = new Dictionary<long, int>(); var all = new List<(long At, Vector3 P, int Mask)>(); foreach (var l in found) if (l is not null) foreach (var v in l) { at[v.At] = m.P.Count + all.Count; all.Add(v); } var pts = new Vector3[all.Count];
        Parallel.For(0, pts.Length, i => { var p = all[i].P; for (int q = 0; q < 2; q++) { var g = Slope(k, p, c * .35f); float l = g.Length(); if (l < .05f) break; float s = Math.Clamp(Field(k, p) / l, -c * .7f, c * .7f); p -= g / l * s; } pts[i] = Vector3.Distance(p, all[i].P) < c * 1.2f ? p : all[i].P; });
        foreach (var p in pts) { m.P.Add(p); m.Tag.Add(tag); m.From.Add(-1); } long[] step = [1, nx, nx * ny];
        foreach (var v in all) for (int a = 0; a < 3; a++)
        {
            bool s0 = (v.Mask & 1) != 0, s1 = (v.Mask >> (1 << a) & 1) != 0; if (s0 == s1) continue; long e = step[(a + 1) % 3], f = step[(a + 2) % 3]; if (!at.TryGetValue(v.At, out int p) || !at.TryGetValue(v.At - e, out int q) || !at.TryGetValue(v.At - e - f, out int r) || !at.TryGetValue(v.At - f, out int t)) continue;
            if (!s0) (q, t) = (t, q); bool other = Vector3.DistanceSquared(m.P[p], m.P[r]) > Vector3.DistanceSquared(m.P[q], m.P[t]); m.I.AddRange(other ? [p, q, t, q, r, t] : [p, q, r, p, r, t]);
        }
    }
    /// <summary>A form that is alone in its skin is laid out straight from its curve, which keeps its point sharp.</summary>
    void Straight(Skin k, Shape s, int tag, Mesh m)
    {
        int n = s.S.Length, b = m.P.Count; float r = s.W.Max(); int round = Math.Clamp((int)(r * MathF.Tau / (CellOf(k) * 2.2f)), 6, 28); var c0 = s.S[0] - s.T[0] * s.Cap * MathF.Min(s.W[0], s.H[0]); var c1 = s.S[^1] + s.T[^1] * s.Cap * MathF.Min(s.W[^1], s.H[^1]); void Put(Vector3 p) { m.P.Add(p); m.Tag.Add(tag); m.From.Add(-1); } float e = 2 / s.Sq; static float Pw(float x, float e) => MathF.Sign(x) * MathF.Pow(MathF.Abs(x), e);
        for (int i = 0; i < n; i++) for (int j = 0; j < round; j++) { float a = (j / (float)round * 2 - .5f) * MathF.PI; Put(s.S[i] + s.X[i] * (s.W[i] * Pw(MathF.Cos(a), e)) + s.Y[i] * (s.H[i] * Pw(MathF.Sin(a), e))); } Put(c0); Put(c1); int z = b + n * round;
        for (int i = 0; i < n - 1; i++) for (int j = 0; j < round; j++) { int p = b + i * round + j, q = b + i * round + (j + 1) % round; m.I.AddRange([p, q, p + round, q, q + round, p + round]); } for (int j = 0; j < round; j++) { int q = (j + 1) % round; m.I.AddRange([z, b + q, b + j, z + 1, b + (n - 1) * round + j, b + (n - 1) * round + q]); }
    }

    // --- What a place on a skin looks like ---
    /// <summary>bare: as it was before anything was cut out of it.</summary>
    Spot Look(Skin k, Vector3 p, Vector3 n, bool bare = false)
    {
        var o = new Spot { P = p, N = n, Stuff = Stuff.Skin }; float near = 1e9f, c = CellOf(k); int m = k.Shapes.Count; Span<float> d = m <= 256 ? stackalloc float[m] : new float[m]; for (int i = 0; i < m; i++) { var s = k.Shapes[i]; d[i] = s.Use == Role.Brush ? 1e9f : Vector3.Distance(p, s.Mid) - s.Big > size * .15f + s.Soft ? 1e6f : s.D(p); if (s.Use == Role.Matter) near = MathF.Min(near, d[i]); }
        float sum = 0, most = 0, gloss = 0, hair = 0, glow = 0; Vector3 col = default, flow = default; Span<float> jw = stackalloc float[Limbs.Count];
        for (int i = 0; i < m; i++)
        {
            var s = k.Shapes[i]; if (s.Use != Role.Matter || d[i] > near + size * .2f) continue; float x = d[i] - near, w = MathF.Max(0, 1 - x / MathF.Max(c * .6f, s.Melt * .7f)); w *= w; bool bends = s.J.Length > 0; float r = s.Kind == Kind.Loft ? s.W.Average() : MathF.Min(s.R.X, MathF.Min(s.R.Y, s.R.Z)), b = bends ? MathF.Max(0, 1 - x / MathF.Max(c, s.BendBy ?? MathF.Max(s.Melt * .8f, r * .45f))) : 0; b *= b * (3 - 2 * b); if (w <= 0 && b <= 0) continue; var (u, v, along) = s.At(p);
            if (b > 0) Share(s, u, b, jw); if (w <= 0) continue; var q = s.ColourBy is { } cb ? MeshBuilder.Rgb(cb) : s.Coat.C; if (s.TipC is { } tc) q = Vector3.Lerp(q, tc, Smooth(s.TipFrom, s.TipTo, u)); if (s.Coat.U is { } under) q = Vector3.Lerp(q, under, 1 - Smooth(-.62f, .12f, n.Y)); q *= 1 + s.Bias * 1.3f;
            col += q * w; sum += w; gloss += w * (s.GlossBy ?? s.Coat.Gloss); hair += w * (s.HairBy ?? s.Coat.Hair); glow += w * (s.GlowBy ?? s.Coat.Glow); var f = s.CombTo ?? (Vector3.Dot(along, new(0, -.35f, -1)) < 0 ? -along : along) + new Vector3(0, -.25f, -.05f); flow += f * w; if (w >= most) { most = w; o.Stuff = s.StuffBy ?? s.Coat.Stuff; o.U = u; o.V = v; }
        }
        sum = MathF.Max(sum, 1e-6f); o.C = col / sum; o.Gloss = gloss / sum; o.Hair = hair / sum; o.Glow = glow / sum; o.Flow = flow;
        for (int i = 0; i < m; i++)
        {
            var s = k.Shapes[i]; if (s.Use == Role.Matter || bare && s.Use == Role.Carve || d[i] > 1e5f && s.Use == Role.Carve) continue; if (s.Use == Role.Brush && Vector3.Distance(p, s.Mid) - s.Big > s.Soft) continue;
            float w = s.Use == Role.Carve ? 1 - Smooth(c * .15f, c * .8f + s.Melt * .5f, d[i]) : (1 - Smooth(-s.Soft * .5f, s.Soft * .5f, s.D(p))) * s.Strength; if (w <= 0) continue; var q = s.ColourBy is { } cb ? MeshBuilder.Rgb(cb) : s.Coat.C; if (s.TipC is { } tc) q = Vector3.Lerp(q, tc, Smooth(s.TipFrom, s.TipTo, s.At(p).U)); q *= 1 + s.Bias * 1.3f; o.C = Vector3.Lerp(o.C, q, w); o.Glow += ((s.GlowBy ?? s.Coat.Glow) - o.Glow) * w;
            if (s.Use == Role.Carve || s.StuffBy is not null) { o.Gloss += ((s.GlossBy ?? s.Coat.Gloss) - o.Gloss) * w; o.Hair += ((s.HairBy ?? s.Coat.Hair) - o.Hair) * w; if (w > .5f) o.Stuff = s.StuffBy ?? s.Coat.Stuff; }
        }
        Best(jw, ref o); foreach (var t in k.Painters) t(ref o); return o;
    }
    void Share(Shape s, float u, float b, Span<float> jw)
    {
        if (s.J.Length == 1) { jw[s.J[0]] += b; return; } Share(s.J, s.JU, u, b, jw);
    }
    static void Share(int[] j, float[] ju, float u, float b, Span<float> jw)
    {   // Between two pivots the nearer joint holds more, and right at a pivot both hold half.
        int n = j.Length; Span<float> w = stackalloc float[n]; w.Fill(1); for (int i = 1; i < n; i++) { float gap = MathF.Min(i > 1 ? ju[i] - ju[i - 1] : 1, i < n - 1 ? ju[i + 1] - ju[i] : 1); float q = Smooth(ju[i] - MathF.Max(gap, .05f) * .45f, ju[i] + MathF.Max(gap, .05f) * .45f, u); for (int a = 0; a < i; a++) w[a] *= 1 - q; w[i] *= q; } float sum = 0; foreach (var x in w) sum += x; for (int i = 0; i < n; i++) jw[j[i]] += b * w[i] / MathF.Max(sum, 1e-6f);
    }
    static void Best(Span<float> jw, ref Spot o)
    {
        Span<int> j = stackalloc int[4]; var w = Vector4.Zero; for (int q = 0; q < 4; q++) { int b = -1; for (int i = 0; i < jw.Length; i++) if (jw[i] > 0 && (b < 0 || jw[i] > jw[b])) b = i; if (b < 0) break; j[q] = b; w[q] = jw[b]; jw[b] = 0; } float s = w.X + w.Y + w.Z + w.W; if (s <= 0) { w = new(1, 0, 0, 0); s = 1; } w /= s; for (int q = 1; q < 4; q++) if (w[q] < .02f) w[q] = 0; w /= w.X + w.Y + w.Z + w.W; o.J0 = j[0]; o.J1 = j[1]; o.J2 = j[2]; o.J3 = j[3]; o.W = w;
    }

    // --- How open each place is to the sky ---
    float[] vol = []; Vector3 volLo; float volStep; int vx, vy, vz;
    void Volume(Mesh m)
    {
        var lo = new Vector3(1e9f); var hi = -lo; foreach (var p in m.P) { lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); } volStep = MathF.Max(hi.X - lo.X, MathF.Max(hi.Y - lo.Y, hi.Z - lo.Z)) / (draft ? 54 : 84); volLo = lo - new Vector3(volStep * 3); var n = (hi - lo) / volStep; vx = (int)n.X + 8; vy = (int)n.Y + 8; vz = (int)n.Z + 8; vol = new float[vx * vy * vz]; var boxes = Skins.Select(Box).ToArray();
        Parallel.For(0, vz, z => { for (int y = 0; y < vy; y++) for (int x = 0; x < vx; x++) { var p = volLo + new Vector3(x, y, z) * volStep; float d = 1e3f; for (int i = 0; i < Skins.Count; i++) { var k = Skins[i]; if (k.Shapes.Count == 0) continue; var (a, b) = boxes[i]; float far = Vector3.Max(Vector3.Max(a - p, p - b), default).Length(); if (far * .9f > d || far > size * .2f) { d = MathF.Min(d, far + volStep); continue; } d = MathF.Min(d, Field(k, p)); } vol[(z * vy + y) * vx + x] = d; } });
        for (int t = 0; t < m.I.Count; t += 3) { if (m.Tag[m.I[t]] >= 0) continue; Vector3 a = m.P[m.I[t]], b = m.P[m.I[t + 1]], c = m.P[m.I[t + 2]]; var l = (Vector3.Min(a, Vector3.Min(b, c)) - volLo) / volStep; var h = (Vector3.Max(a, Vector3.Max(b, c)) - volLo) / volStep; for (int z = Math.Max(0, (int)l.Z - 1); z <= Math.Min(vz - 1, (int)h.Z + 2); z++) for (int y = Math.Max(0, (int)l.Y - 1); y <= Math.Min(vy - 1, (int)h.Y + 2); y++) for (int x = Math.Max(0, (int)l.X - 1); x <= Math.Min(vx - 1, (int)h.X + 2); x++) { var p = volLo + new Vector3(x, y, z) * volStep; float d = ToTriangle(p, a, b, c) - volStep * .2f; ref var v = ref vol[(z * vy + y) * vx + x]; if (d < v) v = d; } }
    }
    static float ToTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a; var n = Vector3.Cross(ab, ac); float nn = n.LengthSquared(); if (nn > 1e-12f) { float w = Vector3.Dot(Vector3.Cross(ab, ap), n) / nn, v = Vector3.Dot(Vector3.Cross(ap, ac), n) / nn; if (v >= 0 && w >= 0 && v + w <= 1) return MathF.Abs(Vector3.Dot(ap, n)) / MathF.Sqrt(nn); }
        float E(Vector3 s, Vector3 e) { var d = e - s; float t = Math.Clamp(Vector3.Dot(p - s, d) / MathF.Max(d.LengthSquared(), 1e-12f), 0, 1); return Vector3.Distance(p, s + d * t); } return MathF.Min(E(a, b), MathF.Min(E(b, c), E(c, a)));
    }
    float Vol(Vector3 p) { var q = (p - volLo) / volStep; int x = (int)q.X, y = (int)q.Y, z = (int)q.Z; if (q.X < 0 || q.Y < 0 || q.Z < 0 || x >= vx - 1 || y >= vy - 1 || z >= vz - 1) return size; float fx = q.X - x, fy = q.Y - y, fz = q.Z - z; int i = (z * vy + y) * vx + x, r = vx, s = vx * vy; float L(int o) => vol[i + o] + (vol[i + o + 1] - vol[i + o]) * fx; float a = L(0) + (L(r) - L(0)) * fy, b = L(s) + (L(s + r) - L(s)) * fy; return a + (b - a) * fz; }
    static readonly Vector3[] rays = Enumerable.Range(0, 22).Select(i => { float y = 1 - (i + .5f) / 22 * .92f, a = i * 2.39996f, r = MathF.Sqrt(1 - y * y); return new Vector3(MathF.Cos(a) * r, y, MathF.Sin(a) * r); }).ToArray();
    float Open(Vector3 p, Vector3 n)
    {
        var x = Square(n, Vector3.UnitX); var z = Vector3.Cross(x, n); var o = p + n * volStep * .6f; float sum = 0, all = 0; foreach (var r in rays) { var d = x * r.X + n * r.Y + z * r.Z; float see = 1; for (float t = size * .02f; t < size * .42f; t *= 1.7f) { var q = o + d * t; see = MathF.Min(see, Math.Clamp(Vol(q) / (t * .42f) + .25f, 0, 1)); if (Hover <= 0 && q.Y < floor) { see = MathF.Min(see, .55f); break; } } sum += see * r.Y; all += r.Y; } return .14f + .86f * Math.Clamp(sum / all * 1.06f, 0, 1); /* light creeps in everywhere */
    }
    float floor;

    // --- All of it ---
    public Built Build(float height, Care care)
    {
        draft = care == Care.Draft; var clock = System.Diagnostics.Stopwatch.StartNew(); var notes = new System.Text.StringBuilder(); jointNo.Clear(); for (int i = 0; i < Limbs.Count; i++) jointNo[Limbs[i].Name] = i; int No(string j, string who) => jointNo.TryGetValue(j, out int n) ? n : throw new InvalidOperationException($"{who} hangs on {j}, and there is no such joint");
        Skins.RemoveAll(k => !k.Shapes.Exists(s => s.Use == Role.Matter)); foreach (var k in Skins) { var l = k.Shapes.ToArray(); k.Shapes.Clear(); foreach (var s in l) { k.Shapes.Add(s); if (s.Twin) { s.Twin = false; if (k.Name.Contains('#')) Twins.Add((k, s.Mirror())); else k.Shapes.Add(s.Mirror()); } } } foreach (var (k, s) in Twins) { var q = new Skin { Name = k.Name + "'", Melt = k.Melt, Cell = k.Cell, Keep = k.Keep }; s.Skin = q.Name; q.Shapes.Add(s); Skins.Add(q); } Twins.Clear();
        var lo = new Vector3(1e9f); var hi = -lo; foreach (var k in Skins) foreach (var s in k.Shapes) { s.Ready(); s.Melt = s.MeltBy ?? k.Melt; if (s.Use == Role.Matter) { lo = Vector3.Min(lo, s.Mid - new Vector3(s.Big)); hi = Vector3.Max(hi, s.Mid + new Vector3(s.Big)); } s.J = Array.ConvertAll(s.Joints, j => No(j, $"A shape of {k.Name}")); if (s.J.Length > 1) { s.JU = Array.ConvertAll(s.J, j => s.At(Limbs[j].At).U); if (s.JU[^1] < s.JU[0]) { Array.Reverse(s.JU); Array.Reverse(s.J); } } }
        size = hi.Y - MathF.Min(lo.Y, 0); cell = MathF.Max(hi.X - lo.X, MathF.Max(hi.Y - lo.Y, hi.Z - lo.Z)) / 190; var m = new Mesh();
        for (int i = 0; i < Skins.Count; i++) { var k = Skins[i]; var matter = k.Shapes.Where(s => s.Use != Role.Brush).ToList(); if (matter.Count == 1 && matter[0] is { Kind: Kind.Loft, Thick: 0 } && k.Relief is null) Straight(k, matter[0], i, m); else Nets(k, i, m); } notes.Append($"{m.I.Count / 3} triangles from {Skins.Count} skins {clock.ElapsedMilliseconds} ms");
        foreach (var (k, count, where, make, seed) in growth) Sow(k, count, where, make, seed, m); growth.Clear(); int first = m.P.Count; var pieces = Pieces.ToArray(); Pieces.Clear(); foreach (var p in pieces) { Pieces.Add(p); if (p.Twin) { p.Twin = false; Pieces.Add(p.Mirror()); } }
        Hide(m); for (int i = 0; i < Pieces.Count; i++) { var p = Pieces[i]; int b = m.P.Count; for (int j = 0; j < p.P.Length; j++) { m.P.Add(p.P[j]); m.Tag.Add(-1 - i); m.From.Add(j); } foreach (int j in p.I) m.I.Add(b + j); }
        lo = new(1e9f); hi = -lo; foreach (int i in m.I) { lo = Vector3.Min(lo, m.P[i]); hi = Vector3.Max(hi, m.P[i]); } floor = lo.Y; Volume(m); notes.Append($", with {Pieces.Count} pieces {m.I.Count / 3}, sky {clock.ElapsedMilliseconds} ms");
        // The same rule as MeshBuilder.Build, so that nobody changes size.
        float scale = height / (hi.Y - MathF.Min(lo.Y, 0)), dy = Hover > 0 ? 0 : -lo.Y; var b0 = new Built { Height = height, Hover = Hover * scale, Face = Face > 0 ? (Face + dy) * scale : 0, Names = Limbs.Select(l => l.Name).ToArray(), Parts = Limbs.Select(l => new Part { Parent = l.Name == "root" ? -1 : jointNo[l.Parent], Pivot = (l.At + new Vector3(0, dy, 0)) * scale, Anim = l.Anim, Amp = l.Amp, Phase = l.Phase, Axis = l.Axis }).ToArray() };
        int[] want = draft ? [30000] : [Near, Middle, Far]; var levels = new List<RawLevel>(); var P = m.P.ToArray(); var I = m.I.ToArray(); var tag = m.Tag.ToArray(); var from = m.From.ToArray(); var keep = new float[P.Length]; for (int i = 0; i < keep.Length; i++) { float q = tag[i] >= 0 ? Skins[tag[i]].Keep : Pieces[-1 - tag[i]].Keep; keep[i] = q * q; }
        var paint = draft ? new Vector4[P.Length] : Painted(P, I, tag, from); Vector3[] nearP = P; int[] nearI = I; /* Tries with ever less freedom, until the outline is that of the near level. */ void Careful(bool far) { (Vector3[], int[], int[], int[], float[])? best = null; Vector4[] bestC = paint; float least = 1e9f; float off = far ? .012f : .006f; for (int go = 0; go < 6; go++, off *= .7f) { var c = paint; var r = Simplify.Run(P, I, tag, from, keep, ref c, far ? Far : Middle, size, off, far ? .04f : .010f); var (differ, gone) = Outline.Of(nearP, nearI, r.Item1, r.Item2, far ? 54 : 230); float over = MathF.Max(differ / (far ? .14f : .07f), gone / (far ? .010f : .0025f)); int many = r.Item2.Length / 3; if (over < least && (best is null || many < (far ? 3000 : 8000))) { least = over; best = r; bestC = c; } if (over <= 1 || many >= (far ? 3000 : 8000)) break; } (P, I, tag, from, keep) = best!.Value; paint = bestC; }
        foreach (int w in want) { if (I.Length / 3 > w) { if (w == Near || draft) { (P, I, tag, from, keep) = Simplify.Run(P, I, tag, from, keep, ref paint, w, size); nearP = P; nearI = I; } else Careful(w == Far); } levels.Add(Dress(P, I, tag, from, scale, dy)); notes.Append($", {I.Length / 3} at {clock.ElapsedMilliseconds} ms"); }
        b0.Levels = [.. levels]; b0.Balls = new Vector4[Limbs.Count]; var bl = new Vector3[Limbs.Count]; var bh = new Vector3[Limbs.Count]; Array.Fill(bl, new(1e9f)); Array.Fill(bh, new(-1e9f)); foreach (ref var v in levels[0].V.AsSpan()) for (int q = 0; q < 32; q += 8) if ((v.W >> q & 255) > 8) { int j = (int)(v.J >> q & 255); bl[j] = Vector3.Min(bl[j], v.P); bh[j] = Vector3.Max(bh[j], v.P); } for (int i = 0; i < bl.Length; i++) if (bh[i].X >= bl[i].X) b0.Balls[i] = new((bl[i] + bh[i]) / 2, Vector3.Distance(bl[i], bh[i]) / 2 + .002f);
        b0.Notes = notes.ToString(); return b0;
    }
    readonly List<(Skin, Shape)> Twins = new();

    /// <summary>What lies deep inside another skin is never seen, and goes.</summary>
    void Hide(Mesh m)
    {
        var boxes = Skins.Select(Box).ToArray(); var gone = new bool[m.P.Count]; float deep = size * .02f; Parallel.For(0, gone.Length, i => { var p = m.P[i]; int me = m.Tag[i]; for (int k = 0; k < Skins.Count; k++) { if (k == me || Skins[k].Shapes.Exists(s => s.Use == Role.Matter && s.Thick > 0)) continue; var (a, b) = boxes[k]; if (p.X < a.X || p.Y < a.Y || p.Z < a.Z || p.X > b.X || p.Y > b.Y || p.Z > b.Z) continue; float d = Field(Skins[k], p); if (d < -deep * (Same(Skins[k], Skins[me]) ? 1 : 2.4f)) { gone[i] = true; return; } } });
        int n = 0; for (int t = 0; t < m.I.Count; t += 3) { if (gone[m.I[t]] && gone[m.I[t + 1]] && gone[m.I[t + 2]]) continue; m.I[n] = m.I[t]; m.I[n + 1] = m.I[t + 1]; m.I[n + 2] = m.I[t + 2]; n += 3; } m.I.RemoveRange(n, m.I.Count - n);
        static bool Same(Skin a, Skin b) => a.Shapes.SelectMany(s => s.J).Intersect(b.Shapes.SelectMany(s => s.J)).Any();
    }
    void Sow(Skin k, int count, Func<Spot, float> where, Action<Spot, float> make, int seed, Mesh m)
    {
        var rnd = new Random(seed); int me = Skins.IndexOf(k); if (me < 0) return; var tris = new List<int>(); var sum = new List<float>(); float all = 0; for (int t = 0; t < m.I.Count; t += 3) if (m.Tag[m.I[t]] == me) { var n = Vector3.Cross(m.P[m.I[t + 1]] - m.P[m.I[t]], m.P[m.I[t + 2]] - m.P[m.I[t]]); all += n.Length(); tris.Add(t); sum.Add(all); } if (tris.Count == 0) return;
        // Evenly spread: of several tries the place furthest from everybody so far is taken.
        var taken = new List<Vector3>(); for (int i = 0; i < count; i++)
        {
            Spot best = default; float far = -1, chance = 0; for (int tries = 0; tries < 14; tries++)
            {
                int a = sum.BinarySearch(rnd.NextSingle() * all); if (a < 0) a = ~a; int t = tris[Math.Min(a, tris.Count - 1)]; float u = rnd.NextSingle(), v = rnd.NextSingle(); if (u + v > 1) { u = 1 - u; v = 1 - v; } var p = m.P[m.I[t]] * (1 - u - v) + m.P[m.I[t + 1]] * u + m.P[m.I[t + 2]] * v; var g = Slope(k, p, CellOf(k)); if (g.LengthSquared() < 1e-9f) continue; var s = Finish(Look(k, p, Vector3.Normalize(g))); float w = where(s); if (w <= 0 || rnd.NextSingle() > w) continue; float d = 1e9f; foreach (var q in taken) d = MathF.Min(d, Vector3.DistanceSquared(q, p)); if (d > far) { far = d; best = s; chance = rnd.NextSingle(); }
            }
            if (far < 0) continue; taken.Add(best.P); GrowAt(best, make, chance);
        }
    }
    static Spot Finish(Spot s) { s.Flow = Square(s.N, s.Flow.LengthSquared() < 1e-9f ? -Vector3.UnitY : s.Flow); return s; }

    /// <summary>The colour of every corner before any is taken away, so that painted edges are kept where the form alone would not miss them.</summary>
    Vector4[] Painted(Vector3[] P, int[] I, int[] tag, int[] from)
    {
        var n = new Vector3[P.Length]; var used = new bool[P.Length]; for (int t = 0; t < I.Length; t += 3) { var c = Vector3.Cross(P[I[t + 1]] - P[I[t]], P[I[t + 2]] - P[I[t]]); for (int q = 0; q < 3; q++) { n[I[t + q]] += c; used[I[t + q]] = true; } } var o = new Vector4[P.Length];
        Parallel.For(0, P.Length, i => { if (!used[i]) return; var m = n[i].LengthSquared() > 1e-16f ? Vector3.Normalize(n[i]) : Vector3.UnitY; Spot s; if (tag[i] >= 0) s = Look(Skins[tag[i]], P[i], m); else { var q = Pieces[-1 - tag[i]]; int j = from[i]; if (q.Pupil >= 0) return; s = new Spot { P = P[i], N = q.N[j], U = q.U[j], V = q.V[j], Stuff = q.Coat.Stuff, Glow = q.Coat.Glow, C = q.Coat.C, Flow = q.Along[j] }; if (q.TipC is { } tc) s.C = Vector3.Lerp(s.C, tc, Smooth(q.TipFrom, q.TipTo, s.U)); q.Painter?.Invoke(ref s); } o[i] = new(s.C, s.Glow); }); return o;
    }
    RawLevel Dress(Vector3[] P, int[] I, int[] tag, int[] from, float scale, float dy)
    {
        var used = new bool[P.Length]; foreach (int i in I) used[i] = true; var spots = new Spot[P.Length]; var open = new float[P.Length]; var roots = new Spot[Pieces.Count];
        Parallel.For(0, Pieces.Count, i => { var q = Pieces[i]; if (q.Root is { } r) { roots[i] = r; return; } float best = 1e9f; var p = q.P[0]; Skin? on = q.Wear is { } w ? Skins.Find(k => k.Name == w) : null; if (on is null) foreach (var k in Skins) { float d = MathF.Abs(Field(k, p)); if (d < best) { best = d; on = k; } } if (on is not null) { var g = Slope(on, p, CellOf(on)); roots[i] = Look(on, p, g.LengthSquared() > 1e-9f ? Vector3.Normalize(g) : Vector3.UnitY); } });
        Parallel.For(0, P.Length, i =>
        {
            if (!used[i]) return; var p = P[i]; if (tag[i] >= 0)
            {
                var k = Skins[tag[i]]; float c = CellOf(k); var g = Slope(k, p, c * .6f); float l = g.Length(); var n = l > .02f ? g / l : Vector3.UnitY; if (l > .2f) { float d = Field(k, p) / l; if (MathF.Abs(d) < c * 1.5f) P[i] = p -= n * d; } var z = Finish(Look(k, p, n)); open[i] = Open(p, n);
                // Edges are worn a little lighter and hollows gather dirt, as on everything that lives outdoors.
                float e = size * .011f, mean = 0; for (int q = 0; q < 6; q++) { var d = new Vector3(q / 2 == 0 ? e : 0, q / 2 == 1 ? e : 0, q / 2 == 2 ? e : 0) * (q % 2 == 0 ? 1 : -1); mean += Field(k, p + d); } float bulge = (mean / 6 - Field(k, p)) / e; if (z.Stuff != Stuff.Ember) { z.C *= 1 + Math.Clamp(bulge * 1.5f - .06f, -.42f, .26f) * Wear; z.Gloss += Math.Clamp(bulge * 1.4f - .05f, -.35f, .30f) * Wear; } spots[i] = z;
            }
            else
            {
                int z = -1 - tag[i]; var q = Pieces[z]; int j = from[i]; var n = q.N[j]; var s = new Spot { P = p, N = n, U = q.U[j], V = q.V[j], Stuff = q.Coat.Stuff, Gloss = q.Coat.Gloss, Hair = q.Coat.Hair, Glow = q.Coat.Glow, C = q.Coat.C }; if (q.Wear is { } w && Skins.Find(k => k.Name == w) is { } on) { var t = Look(on, p, n, true); s.C = t.C; s.Stuff = t.Stuff; s.Gloss = t.Gloss; s.Hair = t.Hair * .4f; }
                if (q.TipC is { } tc) s.C = Vector3.Lerp(s.C, tc, Smooth(q.TipFrom, q.TipTo, s.U)); s.C *= 1 + q.Bias * 1.3f; s.Flow = q.Along[j]; q.Painter?.Invoke(ref s); s = Finish(s); (s.J0, s.J1, s.J2, s.J3, s.W) = (roots[z].J0, roots[z].J1, roots[z].J2, roots[z].J3, roots[z].W);
                if (q.Joints.Length > 0) { var js = Array.ConvertAll(q.Joints, x => jointNo.TryGetValue(x, out int v) ? v : throw new InvalidOperationException($"A piece hangs on {x}, and there is no such joint")); Span<float> jw = stackalloc float[Limbs.Count]; if (js.Length == 1) jw[js[0]] = 1; else { var ju = Array.ConvertAll(js, x => { int b = 0; for (int a = 1; a < q.P.Length; a++) if (Vector3.DistanceSquared(q.P[a], Limbs[x].At) < Vector3.DistanceSquared(q.P[b], Limbs[x].At)) b = a; return q.U[b]; }); Share(js, ju, s.U, 1, jw); } Best(jw, ref s); }
                spots[i] = s; open[i] = q.Pupil >= 0 ? MathF.Max(.45f, Open(p, n)) : MathF.Max(Open(p, n), Open(p, -n)); if (q.Pupil >= 0) { s.Gloss = q.EyeX![j]; s.Hair = q.EyeY![j]; spots[i] = s; }
            }
        });
        // A corner where two stuffs meet, or where flat faces do, is written once for each.
        var made = new Dictionary<(int, int), int>(); var o = new List<SkinVertex>(); var ix = new List<int>(I.Length); Span<int> tri = stackalloc int[3];
        for (int t = 0; t < I.Length; t += 3)
        {
            var a = spots[I[t]].Stuff; var b = a; for (int q = 1; q < 3; q++) { var s = spots[I[t + q]].Stuff; if (s != a) b = s; } if (b < a) (a, b) = (b, a); bool flat = tag[I[t]] < 0 && Pieces[-1 - tag[I[t]]].Flat; int eye = tag[I[t]] < 0 ? Pieces[-1 - tag[I[t]]].Pupil : -1; var fn = flat ? Vector3.Normalize(Vector3.Cross(P[I[t + 1]] - P[I[t]], P[I[t + 2]] - P[I[t]])) : default; if (float.IsNaN(fn.X)) continue; if (!flat && Vector3.Dot(Vector3.Cross(P[I[t + 1]] - P[I[t]], P[I[t + 2]] - P[I[t]]), spots[I[t]].N + spots[I[t + 1]].N + spots[I[t + 2]].N) < 0) (I[t + 1], I[t + 2]) = (I[t + 2], I[t + 1]);
            for (int q = 0; q < 3; q++)
            {
                int i = I[t + q]; var key = (i, flat ? 1_000_000 + t : (int)a << 8 | (int)b); if (!made.TryGetValue(key, out int at))
                {
                    ref var s = ref spots[i]; var n = flat ? Vector3.Dot(fn, s.N) < 0 ? -fn : fn : s.N; at = made[key] = o.Count; uint mix = eye >= 0 ? (uint)(Pieces[-1 - tag[i]].Iris * 255) : s.Stuff == b && a != b ? 255u : 0;
                    o.Add(new SkinVertex { P = (P[i] + new Vector3(0, dy, 0)) * scale, N = new Short4(n, eye >= 0 ? s.Gloss : Math.Clamp(s.Gloss, -1, 1)), T = KithSkin.PackS(s.Flow, eye >= 0 ? s.Hair : MathF.Sqrt(MathF.Max(0, s.Hair * scale * 4))), C = KithSkin.Pack(new(s.C, s.Glow)), M = (uint)a | (tag[i] < 0 && eye < 0 ? 128u : 0) /*thin: seen from behind too*/ | (uint)(eye >= 0 ? eye : (int)b) << 8 | mix << 16 | (uint)(open[i] * 255) << 24, J = (uint)s.J0 | (uint)s.J1 << 8 | (uint)s.J2 << 16 | (uint)s.J3 << 24, W = Weights(s.W) });
                }
                tri[q] = at;
            }
            ix.Add(tri[0]); ix.Add(tri[1]); ix.Add(tri[2]);
        }
        return new RawLevel { V = [.. o], I = [.. ix] };
    }
    /// <summary>In 255 parts that always add up.</summary>
    static uint Weights(Vector4 w) { int a = (int)MathF.Round(w.X * 255), b = (int)MathF.Round(w.Y * 255), c = (int)MathF.Round(w.Z * 255), d = (int)MathF.Round(w.W * 255); a += 255 - a - b - c - d; return (uint)a | (uint)b << 8 | (uint)c << 16 | (uint)d << 24; }

    /// <summary>Packs it the way it ships.</summary>
    public static KithMesh Ship(Built b)
    {
        var levels = b.Levels.Select(l =>
        {   // Triangles near one another go together, and corners are numbered as they come up: good for the card and for the file.
            var ix = Order(l.I, l.V.Length); var to = new int[l.V.Length]; Array.Fill(to, -1); var v = new List<SkinVertex>(); var i = new ushort[ix.Length]; for (int k = 0; k < ix.Length; k++) { if (to[ix[k]] < 0) { to[ix[k]] = v.Count; v.Add(l.V[ix[k]]); } if (to[ix[k]] > 65535) throw new InvalidOperationException("Too many corners for one level"); i[k] = (ushort)to[ix[k]]; } return new SkinLevel { V = [.. v], I = i };
        }).ToArray(); return KithSkin.Of(levels, b.Balls, b.Parts, b.Names, b.Height, b.Hover, b.Face);
    }
    static int[] Order(int[] I, int n)
    {
        var start = new int[n + 1]; foreach (int i in I) start[i + 1]++; for (int i = 0; i < n; i++) start[i + 1] += start[i]; var fill = (int[])start.Clone(); var of = new int[I.Length]; for (int k = 0; k < I.Length; k++) of[fill[I[k]]++] = k / 3; var done = new bool[I.Length / 3]; var o = new List<int>(I.Length); var q = new Queue<int>(); for (int s = 0; s < done.Length; s++) { if (done[s]) continue; done[s] = true; q.Enqueue(s); while (q.Count > 0) { int t = q.Dequeue(); for (int c = 0; c < 3; c++) o.Add(I[t * 3 + c]); for (int c = 0; c < 3; c++) { int v = I[t * 3 + c]; for (int e = start[v]; e < start[v + 1]; e++) if (!done[of[e]]) { done[of[e]] = true; q.Enqueue(of[e]); } } } } return [.. o];
    }
}
