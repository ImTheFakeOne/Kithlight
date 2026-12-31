using System.Numerics;
namespace Bake;
/// <summary>The brush for double detail. Light is gathered finely, smoothed over each form, and only then laid down in eight flat tones, so that shade runs in long clean bands. Lines, lit edges and in-between pixels on curves come last.</summary>
static class Brush
{
    const int K = 4; public static readonly float[] Yaw = [0, 38, 80, 140, 180]; static readonly Vector3 Sun = Vector3.Normalize(new(-.60f, .74f, .48f)), Bounce = Vector3.Normalize(new(.75f, -.35f, .40f)); const float Up = .985f, Lean = .25f;
    public delegate void Finish(Pix p, int face, Func<Vector3, string, (int X, int Y)> at, Func<int, int, bool> onHead);
    public static Pix Draw(Figure g, Matrix4x4[] pose, int face, int w, int h, int fx, int fy, Finish? finish = null, float zoom = 1, float yaw = float.NaN)
    {
        int W = w * K, H = h * K, n = g.P.Count; var turn = Matrix4x4.CreateRotationY((float.IsNaN(yaw) ? Yaw[face] : yaw) * MathF.PI / 180); var eye = Vector3.Normalize(new(0, Lean, Up)); int headBone = g.Bones.IndexOf("head"), hairBone = g.Bones.IndexOf("hair");
        Vector2 Flat(Vector3 q) => new((fx + q.X * zoom) * K, (fy - (q.Y * Up - q.Z * Lean) * zoom) * K); var hc = Flat(Vector3.Transform(Vector3.Transform(g.Skull, pose[headBone]), turn)); var snap = new Vector2(MathF.Round(hc.X / K) * K - hc.X, MathF.Round(hc.Y / K) * K - hc.Y);
        var world = new Vector3[n]; var nor = new Vector3[n]; var scr = new Vector3[n]; for (int i = 0; i < n; i++) { world[i] = Vector3.Transform(g.At(i, pose), turn); nor[i] = Vector3.TransformNormal(g.NormalAt(i, pose), turn); var f = Flat(world[i]); if (g.A[i] == headBone || g.A[i] == hairBone) f += snap; scr[i] = new(f, Vector3.Dot(world[i], eye) + g.Lift[i]); }
        // What the sun sees
        var sx = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, Sun)); var sy = Vector3.Cross(Sun, sx); const int M = 420; var sm = new float[M * M]; Array.Fill(sm, -1e9f); Vector3 Sol(Vector3 p) => new(Vector3.Dot(p, sx) * 2 + M / 2, Vector3.Dot(p, sy) * 2 + M / 2 - 60, Vector3.Dot(p, Sun)); var sol = new Vector3[n]; for (int i = 0; i < n; i++) sol[i] = Sol(world[i]);
        for (int t = 0; t < g.Tri.Count; t += 3) Fill(sol[g.Tri[t]], sol[g.Tri[t + 1]], sol[g.Tri[t + 2]], M, M, (o, z, u, v, s) => { if (z > sm[o]) sm[o] = z; });
        var zb = new float[W * H]; Array.Fill(zb, -1e9f); var cb = new int[W * H]; Array.Fill(cb, -1); var mb = new int[W * H]; var lb = new float[W * H]; var sb = new float[W * H]; var hit = new (int A, int B, int C, float U, float V, float S)[W * H];
        for (int t = 0; t < g.Tri.Count; t += 3) { int a = g.Tri[t], b = g.Tri[t + 1], c = g.Tri[t + 2]; Fill(scr[a], scr[b], scr[c], W, H, (o, z, u, v, s) => { if (z <= zb[o]) return; zb[o] = z; cb[o] = g.Comp[a]; hit[o] = (a, b, c, u, v, s); }); }
        for (int o = 0; o < zb.Length; o++)
        {
            if (cb[o] < 0) continue; var (a, b, c, u, v, s) = hit[o]; mb[o] = u >= v && u >= s ? g.Mat[a] : v >= s ? g.Mat[b] : g.Mat[c]; var ply = g.Plies[mb[o]]; var N = Vector3.Normalize(nor[a] * u + nor[b] * v + nor[c] * s); bool inside = Vector3.Dot(N, eye) < 0; if (inside) N = -N; var p = sol[a] * u + sol[b] * v + sol[c] * s; float shade = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int X = (int)(p.X + i * 1.3f), Y = (int)(p.Y + j * 1.3f); if (X >= 0 && Y >= 0 && X < M && Y < M && sm[Y * M + X] > p.Z + 2.6f) shade += 1 / 9f; }
            float lam = MathF.Max(0, (Vector3.Dot(N, Sun) + ply.Wrap) / (1 + ply.Wrap)), sky = N.Y * .5f + .5f, spec = MathF.Max(0, Vector3.Dot(N, Vector3.Normalize(Sun + eye))) * (1 - shade); float L = .29f * (.35f + .65f * sky) + lam * (.74f - .57f * shade) + .16f * Math.Clamp((Vector3.Dot(N, Bounce) - .70f) / .30f, 0, 1); if (ply.Metal) { L = .10f + .62f * L + .38f * MathF.Pow(MathF.Max(0, spec), 9) + .22f * MathF.Max(0, S5(N, eye)); } if (inside) L *= .58f; if (ply.Glow) L = .45f + .6f * MathF.Pow(MathF.Max(0, Vector3.Dot(N, eye)), 2.2f); lb[o] = L; sb[o] = spec;
        }
        int cells = w * h; var comp = new int[cells]; Array.Fill(comp, -1); var mat = new int[cells]; var L1 = new float[cells]; var sp = new float[cells]; var dep = new float[cells]; Span<int> key = stackalloc int[16]; Span<int> cnt = stackalloc int[16];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int k = 0, full = 0; for (int j = 0; j < K; j++) for (int i = 0; i < K; i++) { int o = (y * K + j) * W + x * K + i; if (cb[o] < 0) continue; full++; int q = cb[o] * 64 + mb[o], r = 0; while (r < k && key[r] != q) r++; if (r == k) { key[r] = q; cnt[r] = 0; k++; } cnt[r] += g.Plies[mb[o]].Glow ? 3 : 2; }
            if (full < 7) continue; int best = 0; for (int r = 1; r < k; r++) if (cnt[r] > cnt[best]) best = r; int e = y * w + x; comp[e] = key[best] / 64; mat[e] = key[best] % 64; float l = 0, s = 0, d = 0; int m = 0; for (int j = 0; j < K; j++) for (int i = 0; i < K; i++) { int o = (y * K + j) * W + x * K + i; if (cb[o] < 0 || cb[o] * 64 + mb[o] != key[best]) continue; l += lb[o]; s += sb[o]; d += zb[o]; m++; } L1[e] = l / m; sp[e] = s / m; dep[e] = d / m - g.Lift[hit[(y * K + 1) * W + x * K + 1].A] * 0;
        }
        // Calm: light is evened out along each form before it is cut into tones
        for (int pass = 0; pass < 3; pass++) { var o = (float[])L1.Clone(); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int e = y * w + x; if (comp[e] < 0 || g.Plies[mat[e]].Soft <= pass) continue; float a = 0, b = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int X = x + i, Y = y + j; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int q = Y * w + X; if (comp[q] != comp[e] || MathF.Abs(dep[q] - dep[e]) > 2.4f) continue; float k = (i == 0 ? 2 : 1) * (j == 0 ? 2 : 1); a += o[q] * k; b += k; } L1[e] = a / b; } }
        var tone = new int[cells]; for (int e = 0; e < cells; e++) if (comp[e] >= 0) { var p = g.Plies[mat[e]]; float q = (L1[e] - p.Low) / (p.High - p.Low); int t = Math.Clamp(1 + (int)MathF.Floor(q * 7.2f), 1, p.Shine > 0 ? 7 : 8); if (p.Shine > 0 && sp[e] > p.Shine) t = Math.Min(8, t + (sp[e] > p.Shine + (1 - p.Shine) * .55f ? 2 : 1)); tone[e] = t; }
        for (int i = 0; i < 2; i++) Gather(tone, comp, mat, w, h, 4);
        int C(int x, int y) => x < 0 || y < 0 || x >= w || y >= h ? -1 : comp[y * w + x]; float D(int x, int y) => C(x, y) < 0 ? -1e9f : dep[y * w + x]; var fin = (int[])tone.Clone(); var line = new bool[cells];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int e = y * w + x; if (comp[e] < 0 || g.Plies[mat[e]].Glow) continue; float gap = 0; bool lit = false; foreach (var (dx, dy) in Four) { int c = C(x + dx, y + dy); if (c == comp[e]) continue; float z = D(x + dx, y + dy); if (c >= 0) gap = MathF.Max(gap, z - dep[e]); if (dx + dy < 0 && (c < 0 || z < dep[e] - 1.6f)) lit = true; }
            if (gap > 6) { fin[e] = 1; line[e] = true; } else if (gap > 2.2f) { fin[e] = Math.Max(1, tone[e] - 3); line[e] = true; } else if (gap > .8f) { fin[e] = Math.Max(1, tone[e] - 1); } else if (lit && L1[e] > .36f) fin[e] = Math.Min(8, tone[e] + 1);
        }
        // In-between pixels where a line turns a corner, and along the edge of the figure
        var soft = (int[])fin.Clone(); bool Ln(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && line[y * w + x]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int e = y * w + x; if (comp[e] < 0 || line[e] || g.Plies[mat[e]].Glow) continue; bool cx = Ln(x - 1, y) || Ln(x + 1, y), cy = Ln(x, y - 1) || Ln(x, y + 1); bool ox = C(x - 1, y) < 0 || C(x + 1, y) < 0, oy = C(x, y - 1) < 0 || C(x, y + 1) < 0; if (cx && cy) soft[e] = Math.Max(1, fin[e] - 1); else if (ox && oy) soft[e] = Math.Max(1, fin[e] - 2);
        }
        var pix = new Pix(w, h); for (int e = 0; e < cells; e++) if (comp[e] >= 0) pix.P[e] = g.Plies[mat[e]].Tone[soft[e]];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { if (comp[y * w + x] >= 0) continue; int from = -1; float near = -1e8f; bool lit = false; foreach (var (dx, dy) in Four) { int X = x + dx, Y = y + dy; if (C(X, Y) < 0 || D(X, Y) <= near) continue; near = D(X, Y); from = Y * w + X; lit = dx + dy > 0 && tone[from] >= 5; } if (from >= 0) pix.P[y * w + x] = g.Plies[mat[from]].Tone[lit ? 1 : 0]; }
        finish?.Invoke(pix, face, (p, b) => { var q = Vector3.Transform(Vector3.Transform(p, pose[g.Bones.IndexOf(b)]), turn); var f = Flat(q) + snap; return ((int)MathF.Floor(f.X / K), (int)MathF.Floor(f.Y / K)); }, (x, y) => { int c = C(x, y); return c >= 0; }); return pix;
    }
    static float S5(Vector3 n, Vector3 e) { float f = 1 - MathF.Abs(Vector3.Dot(n, e)); return f * f * f * MathF.Max(0, -n.X * .7f + n.Y * .5f); }
    static readonly (int, int)[] Four = [(0, -1), (-1, 0), (1, 0), (0, 1)];
    static void Fill(Vector3 A, Vector3 B, Vector3 C, int W, int H, Action<int, float, float, float, float> put)
    {
        float d = (B.X - A.X) * (C.Y - A.Y) - (B.Y - A.Y) * (C.X - A.X); if (MathF.Abs(d) < 1e-6f || float.IsNaN(d)) return; int x0 = Math.Max(0, (int)MathF.Floor(MathF.Min(A.X, MathF.Min(B.X, C.X)))), x1 = Math.Min(W - 1, (int)MathF.Ceiling(MathF.Max(A.X, MathF.Max(B.X, C.X)))), y0 = Math.Max(0, (int)MathF.Floor(MathF.Min(A.Y, MathF.Min(B.Y, C.Y)))), y1 = Math.Min(H - 1, (int)MathF.Ceiling(MathF.Max(A.Y, MathF.Max(B.Y, C.Y))));
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float X = x + .5f, Y = y + .5f, u = ((C.X - B.X) * (Y - B.Y) - (C.Y - B.Y) * (X - B.X)) / d, v = ((A.X - C.X) * (Y - C.Y) - (A.Y - C.Y) * (X - C.X)) / d, s = 1 - u - v; if (u < -1e-4f || v < -1e-4f || s < -1e-4f) continue; put(y * W + x, A.Z * u + B.Z * v + C.Z * s, u, v, s); }
    }
    /// <summary>Patches smaller than `least` pixels join what surrounds them on the same form.</summary>
    static void Gather(int[] t, int[] comp, int[] mat, int w, int h, int least)
    {
        var mark = new bool[t.Length]; var st = new Stack<int>(); var l = new List<int>(); for (int s = 0; s < t.Length; s++)
        {
            if (comp[s] < 0 || mark[s]) continue; l.Clear(); st.Push(s); mark[s] = true; while (st.Count > 0) { int e = st.Pop(); l.Add(e); int x = e % w, y = e / w; foreach (var (dx, dy) in Four) { int X = x + dx, Y = y + dy; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int q = Y * w + X; if (!mark[q] && comp[q] == comp[e] && mat[q] == mat[e] && t[q] == t[e]) { mark[q] = true; st.Push(q); } } }
            if (l.Count >= least) continue; int sum = 0, num = 0; foreach (int e in l) foreach (var (dx, dy) in Four) { int X = e % w + dx, Y = e / w + dy; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int q = Y * w + X; if (comp[q] == comp[e] && mat[q] == mat[e] && t[q] != t[e]) { sum += t[q]; num++; } } if (num > 0) foreach (int e in l) t[e] = (int)MathF.Round(sum / (float)num);
        }
    }
}
