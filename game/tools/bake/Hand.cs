using System.Numerics; using Kithlight.Core.Models;
namespace Bake;
/// <summary>The hand that draws people: large samples decide the shapes, then light, cast shadow, edges, lines and faces are put down pixel by pixel in a material's own few tones.</summary>
static class Hand
{
    const int K = 8; const float U = 24; public static readonly float[] Yaw = [0, 40, 82, 140, 180]; static readonly Vector3 L = Vector3.Normalize(new(-.62f, .66f, .42f)); const float Up = .98f, Lean = .27f;
    public static Pix Draw(HeroRig g, Matrix4x4[] pose, int face, int w, int h, int fx, int fy)
    {
        int W = w * K, H = h * K; var m = g.M; int n = m.V.Length; var turn = Matrix4x4.CreateRotationY(Yaw[face] * MathF.PI / 180); int head = g.At["head"];
        // The head stands on whole pixels, so that its drawn face never crawls
        Vector3 View(Vector3 p, int part) { var q = Vector3.Transform(Vector3.Transform(p, pose[part]), turn); return new(fx * K + q.X * U * K, fy * K - (q.Y * Up - q.Z * Lean) * U * K, (q.Z * .90f + q.Y * .43f) * U); }
        var hp = View(Body.P(0, g.B.HeadY, 0), head); var snap = new Vector2(MathF.Round(hp.X / K) * K - hp.X, MathF.Round(hp.Y / K) * K - hp.Y); int hx = (int)MathF.Round(hp.X / K), hy = (int)MathF.Round(hp.Y / K); var inHead = g.Names.Select((q, i) => i == head || q == "hair").ToArray();
        var P = new Vector3[n]; var N = new Vector3[n]; for (int i = 0; i < n; i++) { ref var v = ref m.V[i]; P[i] = View(v.P, v.Part); if (inHead[v.Part]) { P[i].X += snap.X; P[i].Y += snap.Y; } P[i].Z += v.Bias * U; N[i] = Vector3.TransformNormal(Vector3.TransformNormal(v.N, pose[v.Part]), turn); }
        var mat = new Mat[g.Comps]; var bias = new float[g.Comps]; var partOf = new int[g.Comps]; for (int i = 0; i < n; i++) partOf[g.Comp[i]] = m.V[i].Part; for (int i = 0; i < n; i++) { mat[g.Comp[i]] ??= Mats.All[Pal.Hex(m.V[i].C)]; bias[g.Comp[i]] = m.V[i].Bias * U; }
        var zb = new float[W * H]; Array.Fill(zb, -1e9f); var cb = new short[W * H]; Array.Fill(cb, (short)-1); var nb = new Vector3[W * H];
        for (int f = 0; f < m.I.Length; f += 3)
        {
            int a = m.I[f], b = m.I[f + 1], c = m.I[f + 2]; Vector3 A = P[a], B = P[b], C = P[c]; float area = (B.X - A.X) * (C.Y - A.Y) - (B.Y - A.Y) * (C.X - A.X); if (area >= -1e-4f) continue; int comp = g.Comp[a];
            int x0 = Math.Max(0, (int)MathF.Min(A.X, MathF.Min(B.X, C.X))), x1 = Math.Min(W - 1, (int)MathF.Ceiling(MathF.Max(A.X, MathF.Max(B.X, C.X)))), y0 = Math.Max(0, (int)MathF.Min(A.Y, MathF.Min(B.Y, C.Y))), y1 = Math.Min(H - 1, (int)MathF.Ceiling(MathF.Max(A.Y, MathF.Max(B.Y, C.Y))));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float X = x + .5f, Y = y + .5f, u = ((C.X - B.X) * (Y - B.Y) - (C.Y - B.Y) * (X - B.X)) / area, v = ((A.X - C.X) * (Y - C.Y) - (A.Y - C.Y) * (X - C.X)) / area, t = 1 - u - v; if (u < 0 || v < 0 || t < 0) continue; float z = A.Z * u + B.Z * v + C.Z * t; int o = y * W + x; if (z <= zb[o]) continue; zb[o] = z; cb[o] = (short)comp; nb[o] = N[a] * u + N[b] * v + N[c] * t; }
        }
        int cells = w * h; var comp2 = new int[cells]; Array.Fill(comp2, -1); var dep = new float[cells]; var nor = new Vector3[cells]; Span<int> seen = stackalloc int[64]; Span<float> vote = stackalloc float[64];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int kinds = 0, full = 0; for (int j = 0; j < K; j++) for (int i = 0; i < K; i++) { int c = cb[(y * K + j) * W + x * K + i]; if (c < 0) continue; full++; int q = 0; while (q < kinds && seen[q] != c) q++; if (q == kinds) { seen[q] = c; vote[q] = 0; kinds++; } vote[q] += 1 + MathF.Min(.7f, bias[c] * .8f); }
            if (full < K * K * .45f) continue; int best = 0; for (int q = 1; q < kinds; q++) if (vote[q] > vote[best]) best = q; int cc = seen[best], num = 0; float d = 0; Vector3 nn = default; for (int j = 0; j < K; j++) for (int i = 0; i < K; i++) { int o = (y * K + j) * W + x * K + i; if (cb[o] != cc) continue; d += zb[o]; nn += nb[o]; num++; } int e = y * w + x; comp2[e] = cc; dep[e] = d / num - bias[cc]; nor[e] = nn.LengthSquared() > 1e-6f ? Vector3.Normalize(nn) : Vector3.UnitZ;
        }
        // Light: strong and from one side, with real shadows thrown down and to the right
        var tone = new int[cells]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int e = y * w + x; if (comp2[e] < 0) continue; var kind = mat[comp2[e]].Kind; float d = Vector3.Dot(nor[e], L); bool shade = false; for (int i = 1; i <= 4 && !shade; i++) { int X = x - (i + 1) / 2, Y = y - i; if (X < 0 || Y < 0) break; int q = Y * w + X; if (comp2[q] >= 0 && comp2[q] != comp2[e] && dep[q] - dep[e] > 1.5f + i * .55f) shade = true; }
            int t; switch (kind)
            {
                case Stuff.Glow: t = nor[e].Z > .85f ? 5 : nor[e].Z > .55f ? 4 : 3; break;
                case Stuff.Metal: t = d > .90f ? 5 : d > .70f ? 4 : d > .42f ? 3 : d > .12f ? 2 : d > -.25f ? 1 : 2; if (shade && t > 1) t -= t > 4 ? 2 : 1; break;
                case Stuff.Skin: t = d > .74f ? 5 : d > .22f ? 4 : d > -.18f ? 3 : 2; if (shade) t = Math.Max(2, t - 2); break;
                case Stuff.Hair: t = d > .86f ? 5 : d > .60f ? 4 : d > .20f ? 3 : d > -.25f ? 2 : 1; if (shade) t = Math.Max(1, t - 1); break;
                default: t = d > .86f ? 5 : d > .62f ? 4 : d > .24f ? 3 : d > -.14f ? 2 : 1; if (kind == Stuff.Cloth && t == 5) t = 4; if (shade) t = Math.Max(1, t - (t > 3 ? 2 : 1)); break;
            }
            if (y > fy - 15 && t > 2 && kind is Stuff.Cloth or Stuff.Leather && y > fy - 9 && t > 3) t--; tone[e] = t;
        }
        Even(tone, comp2, w, h); Even(tone, comp2, w, h);
        bool In(int x, int y) => x >= 0 && y >= 0 && x < w && y < h; int At(int x, int y) => In(x, y) ? comp2[y * w + x] : -1; float Dep(int x, int y) => In(x, y) && comp2[y * w + x] >= 0 ? dep[y * w + x] : -99;
        // Edges that catch the light, then lines where one thing lies over another
        var out1 = (int[])tone.Clone(); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int e = y * w + x, c = comp2[e]; if (c < 0) continue; var k = mat[c].Kind; if (k == Stuff.Glow) continue; bool topEdge = At(x, y - 1) != c && dep[e] - Dep(x, y - 1) > 1.0f, leftEdge = At(x - 1, y) != c && dep[e] - Dep(x - 1, y) > 1.0f; if (topEdge && Vector3.Dot(nor[e], L) > .05f && k is not Stuff.Skin) out1[e] = Math.Min(5, tone[e] + 1); else if (leftEdge && tone[e] >= 3 && k is Stuff.Metal or Stuff.Leather && leftEdge) out1[e] = Math.Min(5, tone[e] + 1);
            float gap = 0; foreach (var (dx, dy) in new[] { (0, -1), (-1, 0), (1, 0), (0, 1) }) { int q = At(x + dx, y + dy); if (q < 0 || q == c) continue; gap = MathF.Max(gap, Dep(x + dx, y + dy) - dep[e]); if (mat[q] != mat[c] && dy == -1 && Dep(x + dx, y + dy) - dep[e] > -.2f) gap = MathF.Max(gap, 1.0f); }
            if (gap > 2.3f) out1[e] = 0; else if (gap > 1.25f) out1[e] = 1; else if (gap > .7f) out1[e] = Math.Max(1, Math.Min(out1[e], tone[e] - 1));
        }
        var pix = new Pix(w, h); for (int e = 0; e < cells; e++) if (comp2[e] >= 0) { var t = mat[comp2[e]]; int q = out1[e]; if (t.Kind == Stuff.Chain && q > 1) q = Math.Clamp(q + ((e % w + e / w) % 2 == 0 ? 0 : -1), 1, 5); pix.P[e] = t.Tone[q]; }
        Clean(pix, comp2);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { if (comp2[y * w + x] >= 0) continue; int from = -1; float near = -99; foreach (var (dx, dy) in new[] { (0, 1), (1, 0), (-1, 0), (0, -1) }) if (At(x + dx, y + dy) >= 0 && Dep(x + dx, y + dy) > near) { near = Dep(x + dx, y + dy); from = At(x + dx, y + dy); } if (from >= 0) pix.P[y * w + x] = mat[from].Tone[0]; }
        if (face < 3) Face(pix, g.B.Face[face], hx, hy, g, comp2, w, inHead, partOf);
        return pix;
    }
    /// <summary>A drawn face over the modelled head. Rows of letters around the head's middle: 0 to 5 are tones of skin, k ink, b brow (hair, dark), h and i hair light and mid, a dot leaves what is there.</summary>
    static void Face(Pix p, string art, int hx, int hy, HeroRig g, int[] comp, int w, bool[] head, int[] partOf)
    {
        if (art == "") return; var bar = art.IndexOf('|'); var at = art[..bar].Split(',').Select(int.Parse).ToArray(); var rows = art[(bar + 1)..].Trim('\n').Split('\n').Select(r => r.Trim()).ToArray(); var skin = Mats.All[FaceSkin[g]]; var hair = Mats.All[FaceHair[g]];
        for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) { char c = rows[y][x]; if (c == '.') continue; int X = hx + at[0] + x, Y = hy + at[1] + y; if (X < 0 || Y < 0 || X >= w || comp[Y * w + X] < 0 || !head[g.M.V.Length > 0 ? partOf[comp[Y * w + X]] : 0]) continue; p[X, Y] = c switch { 'k' => Mats.Ink, 'a' => hair.Tone[0], 'b' => hair.Tone[1], 'i' => hair.Tone[2], 'h' => hair.Tone[3], 'H' => hair.Tone[4], 'L' => hair.Tone[5], _ => skin.Tone[c - '0'] }; }
    }
    public static readonly Dictionary<HeroRig, uint> FaceSkin = new(), FaceHair = new();
    static void Even(int[] t, int[] comp, int w, int h)
    {
        var o = (int[])t.Clone(); Span<int> v = stackalloc int[6]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int e = y * w + x; if (comp[e] < 0) continue; v.Clear(); for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int X = x + i, Y = y + j; if (X < 0 || Y < 0 || X >= w || Y >= h || comp[Y * w + X] != comp[e]) continue; v[o[Y * w + X]] += i == 0 || j == 0 ? 2 : 1; } int b = o[e]; v[b]++; for (int i = 0; i < 6; i++) if (v[i] > v[b]) b = i; t[e] = b; }
    }
    /// <summary>Joins patches of one or two pixels to the neighbour they touch most, but only within the same thing.</summary>
    static void Clean(Pix p, int[] comp)
    {
        for (int pass = 0; pass < 2; pass++)
        {
            var mark = new int[p.P.Length]; var stack = new Stack<int>(); var cells = new List<int>(); int id = 0; for (int s = 0; s < mark.Length; s++)
            {
                if (p.P[s] == 0 || mark[s] != 0) continue; id++; cells.Clear(); stack.Push(s); mark[s] = id; while (stack.Count > 0) { int e = stack.Pop(); cells.Add(e); int x = e % p.W, y = e / p.W; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int X = x + i, Y = y + j; if (X < 0 || Y < 0 || X >= p.W || Y >= p.H) continue; int q = Y * p.W + X; if (mark[q] == 0 && p.P[q] == p.P[s]) { mark[q] = id; stack.Push(q); } } }
                if (cells.Count > 1) continue; var near = new Dictionary<int, int>(); foreach (int e in cells) foreach (int q in new[] { e - 1, e + 1, e - p.W, e + p.W }) if (q >= 0 && q < mark.Length && p.P[q] != 0 && comp[q] == comp[e] && p.P[q] != p.P[s]) near[p.P[q]] = near.GetValueOrDefault(p.P[q]) + 1; if (near.Count > 0) { int c = near.MaxBy(t => t.Value).Key; foreach (int e in cells) p.P[e] = c; }
            }
        }
    }
}
