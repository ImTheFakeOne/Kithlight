using System.Numerics;
namespace Bake;
/// <summary>Turns a posed model into drawn pixels: large samples first, then one decision per pixel about shape, colour, light and line.</summary>
static class Painter
{
    const int K = 8; // samples along each side of a pixel
    static readonly Vector3 Light = Vector3.Normalize(new(-.50f, .74f, .50f));
    /// <summary>How far a pose reaches from its foot, in pixels: left, right, up, down.</summary>
    public static (int L, int R, int U, int D) Reach(Rig g, Pose pose, float yaw, float px = 0)
    {
        var k = g.K; float s = px > 0 ? px : k.Px; var root = pose.Root * Matrix4x4.CreateRotationY(yaw * MathF.PI / 180); float l = 0, r = 0, u = 0, d = 0, sink = Sink(g, pose);
        for (int i = 0; i < g.P.Length; i++) { if (g.Gone[g.Comp[i]]) continue; int part = g.M.V[i].Part; var q = Vector3.Transform(Vector3.Transform(g.P[i], pose.M[part]), root); q.Y += sink; float x = q.X * s, y = pose.Dy[part] - (q.Y * k.Up - q.Z * k.Lean) * s; l = MathF.Max(l, -x); r = MathF.Max(r, x); u = MathF.Max(u, -y); d = MathF.Max(d, y); }
        return ((int)l + 2, (int)r + 2, (int)u + 3, (int)d + 2);
    }
    static float Sink(Rig g, Pose pose)
    {
        if (pose.Root == Matrix4x4.Identity) return 0; float lo = 9, lo0 = 9; for (int i = 0; i < g.P.Length; i++) { if (g.Gone[g.Comp[i]]) continue; var q = Vector3.Transform(g.P[i], pose.M[g.M.V[i].Part]); lo0 = MathF.Min(lo0, q.Y); lo = MathF.Min(lo, Vector3.Transform(q, pose.Root).Y); } return MathF.Abs(pose.Root.M12) > .6f ? -lo : lo0 > .05f ? 0 : -lo;
    }
    /// <summary>The model in a w by h picture, with its foot (the ground under its middle) between pixels fx-1 and fx, above row fy.</summary>
    public static Pix Draw(Rig g, Pose pose, float yaw, int w, int h, int fx, int fy, float zoom = 1, float px = 0, float up = -1, float leanBack = -1, bool portrait = false, Vector3 aim = default)
    {
        var k = g.K; float s = (px > 0 ? px : k.Px) * zoom, ky = up >= 0 ? up : k.Up, kz = leanBack >= 0 ? leanBack : k.Lean; int W = w * K, H = h * K; var m = g.M; int n = m.V.Length;
        var turn = Matrix4x4.CreateRotationY(yaw * MathF.PI / 180); var root = pose.Root * turn * pose.Spin;
        // Keep a fallen body on the ground
        float sink = Sink(g, pose);
        Vector3 View(Vector3 p, int part) { var q = Vector3.Transform(Vector3.Transform(p, pose.M[part]), root); q.Y += sink; q -= aim; return new((fx + pose.Dx[part]) * K + q.X * s * K, (fy + pose.Dy[part]) * K - (q.Y * ky - q.Z * kz) * s * K, q.Z * .82f + q.Y * .57f); }
        var P = new Vector3[n]; var N = new Vector3[n]; for (int i = 0; i < n; i++) { ref var v = ref m.V[i]; P[i] = View(g.P[i], v.Part); P[i].Z += v.Bias; N[i] = Vector3.TransformNormal(v.N, root); }
        var zb = new float[W * H]; Array.Fill(zb, -99f); var cb = new short[W * H]; Array.Fill(cb, (short)-1); var nb = new Vector3[W * H]; var tb = new float[W * H];
        for (int f = 0; f < m.I.Length; f += 3)
        {
            int a = m.I[f], b = m.I[f + 1], c = m.I[f + 2]; int comp = g.Comp[a]; if (g.Gone[comp]) continue; Vector3 A = P[a], B = P[b], C = P[c]; float area = (B.X - A.X) * (C.Y - A.Y) - (B.Y - A.Y) * (C.X - A.X); if (area >= -1e-4f) continue; // turned away
            int x0 = Math.Max(0, (int)MathF.Floor(MathF.Min(A.X, MathF.Min(B.X, C.X)))), x1 = Math.Min(W - 1, (int)MathF.Ceiling(MathF.Max(A.X, MathF.Max(B.X, C.X)))), y0 = Math.Max(0, (int)MathF.Floor(MathF.Min(A.Y, MathF.Min(B.Y, C.Y)))), y1 = Math.Min(H - 1, (int)MathF.Ceiling(MathF.Max(A.Y, MathF.Max(B.Y, C.Y))));
            float Tone(int i) { var (p, q, two) = g.Tint[comp]; if (!two) return 0; var d = q - p; return Math.Clamp(Vector3.Dot(m.V[i].C - p, d) / d.LengthSquared(), 0, 1); } float ta = Tone(a), tbb = Tone(b), tc = Tone(c);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                float X = x + .5f, Y = y + .5f, u = ((C.X - B.X) * (Y - B.Y) - (C.Y - B.Y) * (X - B.X)) / area, v = ((A.X - C.X) * (Y - C.Y) - (A.Y - C.Y) * (X - C.X)) / area, t = 1 - u - v; if (u < 0 || v < 0 || t < 0) continue;
                float z = A.Z * u + B.Z * v + C.Z * t; int o = y * W + x; if (z <= zb[o]) continue; zb[o] = z; cb[o] = (short)comp; nb[o] = N[a] * u + N[b] * v + N[c] * t; tb[o] = ta * u + tbb * v + tc * t;
            }
        }
        // One pixel, one shape
        int cells = w * h; var comp2 = new int[cells]; Array.Fill(comp2, -1); var dep = new float[cells]; var lit = new float[cells]; var tone = new float[cells]; Span<int> seen = stackalloc int[K * K]; Span<float> vote = stackalloc float[K * K];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int kinds = 0, full = 0; for (int j = 0; j < K; j++) for (int i = 0; i < K; i++) { int c = cb[(y * K + j) * W + x * K + i]; if (c < 0) continue; full++; int q = 0; while (q < kinds && seen[q] != c) q++; if (q == kinds) { seen[q] = c; vote[q] = 0; kinds++; } vote[q] += 1 + MathF.Min(1.0f, g.Bias[c] * 9) + (g.Glow[c] > .5f ? .35f : 0); }
            if (full < K * K * .46f) continue; int best = 0; for (int q = 1; q < kinds; q++) if (vote[q] > vote[best]) best = q; int cc = seen[best]; float d = 0, l = 0, t = 0; int num = 0; Vector3 nn = default;
            for (int j = 0; j < K; j++) for (int i = 0; i < K; i++) { int o = (y * K + j) * W + x * K + i; if (cb[o] != cc) continue; d += zb[o]; nn += nb[o]; t += tb[o]; num++; } int e = y * w + x; comp2[e] = cc; dep[e] = d / num - g.Bias[cc]; tone[e] = t / num; lit[e] = nn.LengthSquared() > 1e-6f ? Vector3.Dot(Vector3.Normalize(nn), Light) : 0;
        }
        if (portrait && g.Skull >= 0) for (int e = 0; e < cells; e++) if (comp2[e] == g.Skull) lit[e] = MathF.Min(.78f, lit[e] + .34f); // a face is mostly in the light
        // Light in flat steps, smoothed so that no step is a lone pixel
        var lev = new int[cells]; for (int e = 0; e < cells; e++) if (comp2[e] >= 0) lev[e] = g.Glow[comp2[e]] > .5f || g.Size[comp2[e]] < .058f && g.Bias[comp2[e]] > 0 ? 0 : lit[e] > .80f ? 1 : lit[e] > .16f ? 0 : lit[e] > -.42f ? -1 : -2;
        if (portrait) for (int e = 0; e < cells; e++) if (comp2[e] >= 0 && lit[e] > .955f && g.Glow[comp2[e]] <= .5f) lev[e] = 2;
        var two = new bool[cells]; for (int e = 0; e < cells; e++) two[e] = comp2[e] >= 0 && g.Tint[comp2[e]].Two && tone[e] > .5f;
        Smooth(lev, comp2, w, h); Smooth(lev, comp2, w, h);
        // Which ramp and step
        var ramp = new int[cells]; var step = new int[cells]; for (int e = 0; e < cells; e++) if (comp2[e] >= 0) { var t = g.Tint[comp2[e]]; var (r, st) = Pal.Place(two[e] ? t.B : t.A, k.Own); ramp[e] = r; int top = Pal.Ramps[r].Length - 1; step[e] = lev[e] > 0 && st < top - 1 ? Math.Min(top - 1, st + lev[e]) : st + lev[e]; }
        // Shade under whatever stands in front, and a line where one shape passes before another
        var cut = new int[cells]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int e = y * w + x; if (comp2[e] < 0) continue; bool glow = g.Glow[comp2[e]] > .5f; float gap = 0; bool above = false;
            foreach (var (dx, dy) in new[] { (0, -1), (-1, 0), (1, 0), (0, 1) }) { int X = x + dx, Y = y + dy; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int q = Y * w + X; if (comp2[q] < 0 || comp2[q] == comp2[e]) continue; float d = dep[q] - dep[e]; if (d > gap) { gap = d; above = dy < 0 || dx < 0; } }
            float line = k.Line * (24 / s) * (zoom > 1 ? 1 : 1); line = MathF.Max(line, k.Line * .5f); if (gap > line * 2.2f) cut[e] = glow ? 1 : 3; else if (gap > line) cut[e] = glow ? 0 : 2; else if (gap > line * .45f && above && !glow) cut[e] = 1;
        }
        var pix = new Pix(w, h); var hold = new bool[cells];
        for (int e = 0; e < cells; e++) if (comp2[e] >= 0) { var r = Pal.Ramps[ramp[e]]; int st = step[e] - (cut[e] == 3 ? 2 : cut[e]); pix.P[e] = r[Math.Clamp(st, cut[e] >= 2 ? 1 : 2, r.Length - 1)]; if (g.Glow[comp2[e]] > .5f) hold[e] = true; }
        Tidy(pix, comp2, hold);
        // Outline in the neighbour's own hue, a little lighter where the light falls
        var line2 = new Pix(w, h); for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            if (comp2[y * w + x] >= 0) continue; int from = -1; float near = -99; int side = 0; foreach (var (dx, dy) in new[] { (0, 1), (1, 0), (-1, 0), (0, -1) }) { int X = x + dx, Y = y + dy; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int q = Y * w + X; if (comp2[q] >= 0 && dep[q] > near) { near = dep[q]; from = q; side = dy == 1 || dx == 1 ? 1 : 0; } }
            if (from < 0) continue; var r = Pal.Ramps[ramp[from]]; bool glow = g.Glow[comp2[from]] > .5f; int st = glow ? Math.Max(1, step[from] - 3) : Math.Min(side == 1 && lit[from] > .3f ? 2 : 1, Math.Max(1, step[from] - 2)); line2[x, y] = r[Math.Clamp(st, 0, r.Length - 1)];
        }
        for (int e = 0; e < cells; e++) if (line2.P[e] != 0) pix.P[e] = line2.P[e];
        // Eyes, by hand rules
        var eyes = new List<(float X, float Y, float W, float H, float Turn, (int, int) Iris)>();
        foreach (var eye in g.Eyes.OrderBy(q => View(q.C, q.Part).Z))
        {
            var look = Vector3.TransformNormal(Vector3.TransformNormal(eye.Look, pose.M[eye.Part]), root); float facing = look.Z * .93f + look.Y * .37f; if (facing < .12f) continue; var c = View(eye.C, eye.Part); float r = eye.R * s; float front = c.Z + eye.R * 1.3f;
            int ok = 0, all = 0; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { if (i * i + j * j > 5) continue; all++; int X = (int)(c.X + i * r * K * .36f * MathF.Max(.4f, facing)), Y = (int)(c.Y + j * r * eye.Tall * K * .36f); if (X >= 0 && Y >= 0 && X < W && Y < H && zb[Y * W + X] < front) ok++; } if (ok < all * .5f) continue;
            eyes.Add((c.X / K, c.Y / K, 2 * r * MathF.Min(1, .38f + .68f * facing), 2 * r * eye.Tall * .92f, look.X, Pal.Place(eye.Iris, k.Own)));
        }
        // Two eyes never run together: there is always skin between them
        if (eyes.Count == 2 && MathF.Abs(eyes[0].Y - eyes[1].Y) < 4) { var (a, b) = eyes[0].X < eyes[1].X ? (eyes[0], eyes[1]) : (eyes[1], eyes[0]); float want = MathF.Round(MathF.Max(1, a.W)) / 2 + MathF.Round(MathF.Max(1, b.W)) / 2 + (a.W + b.W > 5 ? 2 : 1), have = b.X - a.X; if (have < want) { float q = (want - have) / 2; if (a.W + b.W > 7 && q > .6f) { a.W -= 1; b.W -= 1; q -= .5f; } a.X -= q; b.X += q; } eyes = [a, b]; }
        foreach (var e in eyes) Eye(pix, e.X, e.Y, e.W, e.H, e.Turn, e.Iris, pose.Shut, fx);
        // In a portrait the brows and the mouth carry the mood
        if (portrait && g.MouthPart >= 0)
        {
            var (br, bs) = Pal.Place(g.Brow ?? g.SkinColor, k.Own); int bc = Pal.Ramps[br][Math.Clamp(bs, 1, Pal.Ramps[br].Length - 1)]; string mood = k.Mood; if (Pal.Lab(g.Brow ?? default).X < .8f)
            foreach (var e in eyes) { bool left = e.X < eyes.Average(q => q.X); int bw = Math.Max(4, (int)MathF.Round(e.W)), x0 = (int)MathF.Round(e.X - bw / 2f), y0 = (int)MathF.Round(e.Y - e.H / 2) - (mood is "glad" ? 4 : 3); for (int i = 0; i < bw; i++) { float inner = left ? i / (bw - 1f) : 1 - i / (bw - 1f); int y = y0 + (int)MathF.Round(mood switch { "sad" => 1 - inner * 2.4f, "cross" => inner * 2.6f - .6f, "glad" => MathF.Abs(inner - .5f) * 2f - .4f, _ => MathF.Abs(inner - .45f) * 1.6f }); pix[x0 + i, y] = bc; } }
            var m0 = View(g.Mouth, g.MouthPart); var (r, st) = Pal.Place(g.SkinColor, k.Own); var skin = Pal.Ramps[r]; int dark = skin[Math.Max(1, st - 3)], mid = skin[Math.Max(1, st - 2)], X = (int)MathF.Round(m0.X / K), Y = (int)MathF.Round(m0.Y / K) - 1, red = Pal.Name["roof1"], tongue = Pal.Name["roof3"];
            void Dot(int x, int y, int c) { int q = pix[X + x, Y + y]; if (Array.IndexOf(skin, q) >= 2 || q == dark || q == red) pix[X + x, Y + y] = c; }
            if (mood == "glad") { for (int i = -3; i < 3; i++) Dot(i, 0, dark); for (int i = -2; i < 2; i++) Dot(i, 1, red); for (int i = -1; i < 1; i++) Dot(i, 2, tongue); Dot(-4, -1, mid); Dot(3, -1, mid); }
            else if (mood == "sad") { Dot(-1, 0, dark); Dot(0, 0, dark); Dot(-2, 1, dark); Dot(1, 1, dark); } else if (mood == "cross") { for (int i = -2; i < 2; i++) Dot(i, 0, dark); Dot(2, 1, dark); Dot(-3, 1, dark); } else { for (int i = -2; i < 2; i++) Dot(i, 0, dark); Dot(-3, -1, mid); Dot(2, -1, mid); }
        }
        // A mouth is one or two pixels of shaded skin
        if (g.MouthPart >= 0 && !portrait)
        {
            var o = Vector3.TransformNormal(Vector3.TransformNormal(Vector3.UnitZ, pose.M[g.MouthPart]), root); if (o.Z > .35f) { var c = View(g.Mouth, g.MouthPart); var (r, st) = Pal.Place(g.SkinColor, k.Own); int y = (int)MathF.Round(c.Y / K - .3f), wide = o.Z > .85f && px <= 30 ? 2 : 1, x = wide == 2 ? (int)MathF.Round(c.X / K) - 1 : (int)MathF.Floor(c.X / K); for (int i = 0; i < wide; i++) if (y >= 0 && y < h && x + i >= 0 && x + i < w && comp2[y * w + x + i] >= 0 && g.PartOf[comp2[y * w + x + i]] == g.MouthPart && pix[x + i, y] != Pal.Name["ink1"]) pix[x + i, y] = Pal.Ramps[r][Math.Max(1, st - 2)]; }
        }
        return pix;
    }
    static void Eye(Pix p, float cx, float cy, float ww, float hh, float turn, (int R, int S) iris, bool shut, int mid)
    {
        int w = Math.Max(1, (int)MathF.Round(ww)), h = Math.Max(2, (int)MathF.Round(hh)); if (ww > 1.35f && w < 2) w = 2; bool left = cx < mid; int x0 = left ? (int)MathF.Round(cx - w / 2f + .01f) : mid * 2 - (int)MathF.Round(mid * 2 - cx - w / 2f + .01f) - w, y0 = (int)MathF.Round(cy - h / 2f);
        int ink = Pal.Name["ink1"], white = Pal.Name["snow"], glint = Pal.Name["light"]; var r = Pal.Ramps[iris.R]; int col = r[Math.Clamp(iris.S, 3, r.Length - 2)], low = r[Math.Clamp(iris.S - 1, 2, r.Length - 1)];
        if (shut) { int y = y0 + h / 2; int len = Math.Max(2, w); int xs = x0 + w / 2 - len / 2; for (int i = 0; i < len; i++) p[xs + i, y] = ink; if (len >= 3) { p[xs, y - 1] = ink; if (len >= 5) p[xs + len - 1, y - 1] = ink; } return; }
        for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
        {
            if (w >= 4 && h >= 4 && (i == 0 || i == w - 1) && (j == 0 || j == h - 1)) continue; if (w >= 7) { float a = (i + .5f) / w * 2 - 1, b = (j + .5f) / h * 2 - 1; if (a * a + b * b > 1.12f) continue; }
            p[x0 + i, y0 + j] = ink;
        }
        if (h >= 7 && w >= 5) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { float a = ((i + .5f) / w * 2 - 1) / .70f, b = (((j + .5f) / h * 2 - 1) - .30f) / .56f; if (a * a + b * b < 1) p[x0 + i, y0 + j] = b > .25f ? col : low; } int g = Math.Max(1, w / 4); for (int j = 0; j < g + (h > 9 ? 1 : 0); j++) for (int i = 0; i < g; i++) p[x0 + 1 + (w > 6 ? 1 : 0) + i, y0 + 1 + (h > 8 ? 1 : 0) + j] = white; if (w >= 8) p[x0 + w - 3, y0 + h - 3] = glint; return; }
        if (h >= 3) { if (w >= 4) for (int i = 1; i < w - 1; i++) { p[x0 + i, y0 + h - 2] = i == 1 && w > 4 ? low : col; if (h >= 6) p[x0 + i, y0 + h - 3] = low; } else if (w == 3) { int side = turn > .3f ? 2 : turn < -.3f ? 0 : left ? 2 : 0; p[x0 + 1, y0 + h - 1] = col; p[x0 + side, y0 + h - 1] = low; if (h >= 4) p[x0 + 1, y0 + h - 2] = low; } else if (w == 2) { p[x0 + (turn > .3f ? 1 : turn < -.3f ? 0 : left ? 1 : 0), y0 + h - 1] = col; } }
        if (w >= 2) { p[x0 + (w >= 4 ? 1 : 0), y0 + (h >= 4 ? 1 : 0)] = white; if (w >= 5 && h >= 5) p[x0 + 1, y0 + 2] = p[x0 + 1, y0 + 2]; } else if (h >= 3) p[x0, y0] = white;
    }
    static void Smooth(int[] lev, int[] comp, int w, int h)
    {
        var o = (int[])lev.Clone(); Span<int> v = stackalloc int[6]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int e = y * w + x; if (comp[e] < 0) continue; v.Clear(); int all = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int X = x + i, Y = y + j; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int q = Y * w + X; if (comp[q] != comp[e]) continue; int t = i == 0 && j == 0 ? 2 : i == 0 || j == 0 ? 2 : 1; v[o[q] + 2] += t; all += t; } int b = o[e] + 2; for (int i = 0; i < 6; i++) if (v[i] > v[b]) b = i; lev[e] = b - 2; }
    }
    /// <summary>A pixel alone among others joins its neighbours, unless it glows.</summary>
    static void Tidy(Pix p, int[] comp, bool[] hold)
    {
        for (int pass = 0; pass < 2; pass++)
        {
            var o = (int[])p.P.Clone(); for (int y = 0; y < p.H; y++) for (int x = 0; x < p.W; x++)
            {
                int e = y * p.W + x; if (o[e] == 0 || hold[e]) continue; int same = 0, best = 0, num = 0; Span<int> c = stackalloc int[8]; int k = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { if (i == 0 && j == 0) continue; int X = x + i, Y = y + j; if (X < 0 || Y < 0 || X >= p.W || Y >= p.H) continue; int q = o[Y * p.W + X]; if (q == o[e]) { same++; } if (q != 0 && (i == 0 || j == 0)) { c[k++] = q; } }
                if (same > 0 || k == 0) continue; for (int i = 0; i < k; i++) { int m = 0; for (int j = 0; j < k; j++) if (c[j] == c[i]) m++; if (m > num) { num = m; best = c[i]; } } p.P[e] = best;
            }
        }
    }
}
