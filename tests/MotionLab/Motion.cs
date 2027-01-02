using System.Numerics; using Kithlight.Core; using Kithlight.Render;
/// <summary>One picture of a film: the scene as the game drew it, ours on top, and how far everything is.</summary>
sealed class Frame { public View V; public Vector3[] Scene = [], Px = []; public float[] Z = [], Ours = [], Cover = []; /* Ours: 1/distance, 0 where nothing of ours is */ public bool Grass(int i) => Ours[i] > 0 && Cover[i] > .6f; public float Near(int i) => Grass(i) ? 1 / Ours[i] : Z[i]; }
/// <summary>Sharp films: a piece of the real picture, pixel for pixel, 860x360 out of 3440x1440. And what one frame has to do with the next.</summary>
static class Motion
{
    public const int W = 860, H = 360; const float Full = 1440 / 2 / .41081f; public static float Grey(Vector3 c) => c.X * .30f + c.Y * .59f + c.Z * .11f;
    public static readonly float[] Nx = [0, -.25f, .25f, -.375f, .125f, -.125f, .375f, -.4375f], Ny = [-.1667f, .1667f, -.3889f, -.0556f, .2778f, -.2778f, .0556f, .3889f]; // Halton 2, 3
    /// <summary>nudged: the scene's depth wobbles with the upscaler's nudge, as DLAA leaves it, and ours is tested against that. apart: the camera ours is drawn with instead of the scene's. jitter: ours is nudged along, as if it were drawn inside the scene.</summary>
    public static List<Frame> Shoot(Land land, Func<float, Vector2, View> cam, int n, float dt, Action<Rig>? how = null, bool nudged = false, Func<float, View>? apart = null, bool jitter = false, bool wind = true, Vector4[]? small = null, Func<float, Vector2>? who = null, View? whole = null)
    {
        var rig = new Rig { Ease = 1, AtOnce = true }; how?.Invoke(rig); var o = new List<Frame>(); for (int i = -6; i < n; i++)
        {
            float t = Math.Max(0, i) * dt; var nudge = new Vector2(Nx[(i + 8) % 8], Ny[(i + 8) % 8]); var v = cam(t, jitter ? nudge : default); var (px, z) = Scenes.Of(land, v); var deep = nudged && !jitter ? Scenes.Of(land, cam(t, nudge)).Z : z; rig.Wind = wind ? null : 9; if (who != null) { var at = who(t); rig.Hub = new(at.X, Land.Height(at.X, at.Y), at.Y); } rig.Step(land, v, px, deep, Full, 9 + i * dt, i < 0 ? .1f : dt, null, small, whole ?? v); if (i == -6) rig.AtOnce = false; if (i < 0) continue;
            var f = new Frame { V = v, Scene = px, Z = z, Ours = new float[px.Length], Cover = new float[px.Length] }; f.Px = rig.Draw(px, f.Ours, apart?.Invoke(t), f.Cover); o.Add(f);
        }
        return o;
    }
    public static Vector3 At(Vector3[] p, float x, float y)
    {   // Catmull-Rom, as good temporal filters read their last picture, so that reading it doesn't blur it
        x -= .5f; y -= .5f; int i = (int)MathF.Floor(x), j = (int)MathF.Floor(y); float u = x - i, v = y - j; Span<float> a = stackalloc float[4], b = stackalloc float[4]; Cubic(u, a); Cubic(v, b); var s = Vector3.Zero; for (int m = 0; m < 4; m++) for (int k = 0; k < 4; k++) s += p[Math.Clamp(j - 1 + m, 0, H - 1) * W + Math.Clamp(i - 1 + k, 0, W - 1)] * (a[k] * b[m]); return s;
        static void Cubic(float t, Span<float> w) { w[0] = t * (-.5f + t * (1 - .5f * t)); w[1] = 1 + t * t * (-2.5f + 1.5f * t); w[2] = t * (.5f + t * (2 - 1.5f * t)); w[3] = t * t * (-.5f + .5f * t); }
    }
    static float Nearest(float[] p, float x, float y) => p[Math.Clamp((int)y, 0, H - 1) * W + Math.Clamp((int)x, 0, W - 1)];
    /// <summary>What DLAA does, roughly: every picture is stirred into the ones before it, which follow the movement. ground: ours has no movement of its own, and the ground's is taken for it.</summary>
    public static List<Vector3[]> Settle(List<Frame> film, float rate = .12f, bool bare = false)
    {
        var o = new List<Vector3[]>(); Vector3[]? was = null; for (int i = 0; i < film.Count; i++)
        {
            var f = film[i]; var now = bare ? f.Scene : f.Px; var to = new Vector3[now.Length]; if (was == null) now.CopyTo(to, 0); else { var w0 = was; var b = film[i - 1]; Parallel.For(0, H, y => { for (int x = 0; x < W; x++)
                {
                    int k = y * W + x; float z = bare ? f.Z[k] : f.Near(k); if (float.IsInfinity(z)) z = 5000; var p = b.V.Seen(f.V.Point(x, y, z)); /* both nudges are in the cameras; the settled picture has none */ var q = new Vector2(p.X - b.V.Nudge.X, p.Y - b.V.Nudge.Y) + new Vector2(0); q += default(Vector2); if (q.X < 1 || q.Y < 1 || q.X > W - 1 || q.Y > H - 1) { to[k] = now[k]; continue; }
                    Vector3 m = default, m2 = default; for (int j = -1; j <= 1; j++) for (int l = -1; l <= 1; l++) { var c = now[Math.Clamp(y + j, 0, H - 1) * W + Math.Clamp(x + l, 0, W - 1)]; m += c; m2 += c * c; } m /= 9; var d = Vector3.SquareRoot(Vector3.Max(default, m2 / 9 - m * m)) * 1.5f; to[k] = Vector3.Lerp(Vector3.Clamp(At(w0, q.X, q.Y), m - d, m + d), now[k], rate);
                } }); } o.Add(to); was = to;
        }
        return o;
    }
    /// <summary>How much a place changes from one picture to the next when the eye follows it, in 255ths: root of the mean square over what is at that distance. Where something else was in front before doesn't count.</summary>
    public static float Shimmer(List<Frame> film, Func<int, Vector3[]> pic, bool bare = false, int from = 1, Func<Frame, int, bool>? only = null)
    {
        double sum = 0; long n = 0; for (int i = from; i < film.Count; i++)
        {
            var f = film[i]; var b = film[i - 1]; var p0 = pic(i - 1); var p1 = pic(i); object o = new(); Parallel.For(4, H - 4, () => (0.0, 0L), (y, _, s) => { for (int x = 4; x < W - 4; x++) { int k = y * W + x; if (only != null ? !only(f, k) : !f.Grass(k)) continue; float z = bare ? f.Z[k] : f.Near(k); if (!(z < 4000)) continue; var q = b.V.Seen(f.V.Point(x, y, z)); if (q.X < 3 || q.Y < 3 || q.X > W - 3 || q.Y > H - 3) continue; int k0 = (int)q.Y * W + (int)q.X; float z0 = bare ? b.Z[k0] : b.Near(k0); if (MathF.Abs(z0 - q.Z) > .05f * q.Z + .15f) continue; float d = Grey(p1[k]) - Grey(At(p0, q.X, q.Y)); s.Item1 += d * d; s.Item2++; } return s; }, s => { lock (o) { sum += s.Item1; n += s.Item2; } });
        }
        return n == 0 ? 0 : (float)Math.Sqrt(sum / n) * 255;
    }
    public static (Vector3 Eye, Vector3 To) Look(string where, float yaw, Vector2 who)
    {   // near: round one's own feet; middle: 25 to 50 yalms; far: 90 yalms and on
        var to = new Vector3(who.X, Land.Height(who.X, who.Y) + 1.4f, who.Y); float pitch = .35f; var eye = to + new Vector3(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch)) * 8; eye.Y = MathF.Max(eye.Y, Land.Height(eye.X, eye.Z) + .8f); if (where == "near") return (eye, to); float d = where == "middle" ? 32 : 110; var at = eye - new Vector3(MathF.Sin(yaw), 0, MathF.Cos(yaw)) * d; at.Y = Land.Height(at.X, at.Z) + .4f; return (eye, at);
    }
    /// <summary>Where a generator of frames would put each pixel of the picture between a and c, when it knows how far everything is (depth) and how the camera moved. ground: for ours it only has what lies behind.</summary>
    public static Vector3[] Between(Frame a, Frame c, Frame mid, bool ground, Vector3[] pa, Vector3[] pc)
    {
        var o = new Vector3[W * H]; Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { int k = y * W + x; float z = ground ? mid.Z[k] : mid.Near(k); if (!(z < 5000)) z = 5000; var at = mid.V.Point(x, y, z); var p = a.V.Seen(at); var q = c.V.Seen(at); bool ip = p.X > 0 && p.Y > 0 && p.X < W && p.Y < H, iq = q.X > 0 && q.Y > 0 && q.X < W && q.Y < H; float za = ip ? ground ? Nearest(a.Z, p.X, p.Y) : a.Near((int)p.Y * W + (int)p.X) : 0, zc = iq ? ground ? Nearest(c.Z, q.X, q.Y) : c.Near((int)q.Y * W + (int)q.X) : 0; bool sa = ip && MathF.Abs(za - p.Z) < .1f * p.Z + .2f || ip && p.Z > 4000, sc = iq && MathF.Abs(zc - q.Z) < .1f * q.Z + .2f || iq && q.Z > 4000; o[k] = sa == sc ? (At(pa, p.X, p.Y) + At(pc, q.X, q.Y)) / 2 : sa ? At(pa, p.X, p.Y) : At(pc, q.X, q.Y); } }); return o;
    }
    /// <summary>The same from the pictures alone, as a driver does it that knows nothing of the game: each little block is looked for in the next picture, coarse to fine.</summary>
    public static Vector3[] Guess(Vector3[] pa, Vector3[] pc, out Vector2[] flow)
    {
        const int Levels = 5, B = 8; var A = Pyramid(pa); var C = Pyramid(pc); Vector2[]? was = null; int bw = 0, bh = 0; for (int l = Levels - 1; l >= 0; l--)
        {
            int w = W >> l, h = H >> l, nw = (w + B - 1) / B, nh = (h + B - 1) / B; var now = new Vector2[nw * nh]; var a = A[l]; var c = C[l]; var w0 = was; int obw = bw, obh = bh, r = l == Levels - 1 ? 8 : 2; Parallel.For(0, nh, by => { for (int bx = 0; bx < nw; bx++)
                {   // From the middle between the two, half the way to each side. Candidates: what the coarser picture said here and round here.
                    float best = float.MaxValue; Vector2 m = default; Span<Vector2> from = stackalloc Vector2[6]; int n = 0; from[n++] = default; if (w0 != null) for (int j = 0; j < 5; j++) from[n++] = w0[Math.Clamp(by / 2 + (j == 3 ? 1 : j == 4 ? -1 : 0), 0, obh - 1) * obw + Math.Clamp(bx / 2 + (j == 1 ? 1 : j == 2 ? -1 : 0), 0, obw - 1)] * 2; Vector2 c0 = default; for (int j = 0; j < n; j++) { float e = Cost(from[j]); if (e < best) { best = e; c0 = from[j]; } } m = c0; for (int dy = -r; dy <= r; dy++) for (int dx = -r; dx <= r; dx++) { var q = c0 + new Vector2(dx, dy); float e = Cost(q) + .002f * (MathF.Abs(dx) + MathF.Abs(dy)); if (e < best) { best = e; m = q; } } now[by * nw + bx] = m;
                    float Cost(Vector2 q) { float s = 0; int hx = (int)MathF.Round(q.X / 2), hy = (int)MathF.Round(q.Y / 2), gx = (int)MathF.Round(q.X) - hx, gy = (int)MathF.Round(q.Y) - hy; for (int y = by * B - 2; y < by * B + B + 2; y++) for (int x = bx * B - 2; x < bx * B + B + 2; x++) s += MathF.Abs(a[Math.Clamp(y - hy, 0, h - 1) * w + Math.Clamp(x - hx, 0, w - 1)] - c[Math.Clamp(y + gy, 0, h - 1) * w + Math.Clamp(x + gx, 0, w - 1)]); return s; }
                } }); was = now; bw = nw; bh = nh;
        }
        var o = new Vector3[W * H]; var f = new Vector2[W * H]; int fw = bw, fh = bh; Parallel.For(0, H, y => { for (int x = 0; x < W; x++) { float u = (x + .5f) / B - .5f, v = (y + .5f) / B - .5f; int i = (int)MathF.Floor(u), j = (int)MathF.Floor(v); u -= i; v -= j; Vector2 G(int a, int b) => was![Math.Clamp(b, 0, fh - 1) * fw + Math.Clamp(a, 0, fw - 1)]; var m = Vector2.Lerp(Vector2.Lerp(G(i, j), G(i + 1, j), u), Vector2.Lerp(G(i, j + 1), G(i + 1, j + 1), u), v); f[y * W + x] = m; o[y * W + x] = (At(pa, x + .5f - m.X / 2, y + .5f - m.Y / 2) + At(pc, x + .5f + m.X / 2, y + .5f + m.Y / 2)) / 2; } }); flow = f; return o;
        static float[][] Pyramid(Vector3[] p) { var o = new float[Levels][]; o[0] = Array.ConvertAll(p, Grey); for (int l = 1; l < Levels; l++) { int w = W >> l, h = H >> l, w1 = W >> l - 1; var b = o[l - 1]; var t = new float[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t[y * w + x] = (b[y * 2 * w1 + x * 2] + b[y * 2 * w1 + x * 2 + 1] + b[(y * 2 + 1) * w1 + x * 2] + b[(y * 2 + 1) * w1 + x * 2 + 1]) / 4; o[l] = t; } return o; }
    }
    /// <summary>How wrong a picture is, in 255ths, where ours is, and how much of it is more than 24 off.</summary>
    public static (float Off, float Bad) Wrong(Vector3[] got, Vector3[] want, Func<int, bool> where) { double s = 0; int n = 0, bad = 0; for (int y = 8; y < H - 8; y++) for (int x = 8; x < W - 8; x++) { int k = y * W + x; if (!where(k)) continue; float d = (Grey(got[k]) - Grey(want[k])) * 255; s += d * d; n++; if (MathF.Abs(d) > 24) bad++; } return n == 0 ? default : ((float)Math.Sqrt(s / n), bad / (float)n); }
}
