using System.Numerics;
namespace Kithlight.Render;

/// <summary>
/// Finds out, from a few spots of some pictures, what nobody has written down about FFXIV's frame. Knows nothing of Direct3D, so tests can feed it.
///  - When the scene is lit. The n-th time the scene's main picture (Lit) is let go after the G-buffer, does it already hold what the finished picture shows? Then log(finished / lit) is about the same everywhere:
///    that is the exposure. Before the light is in, it is all over the place. The first time it is nearly as even as it ever gets is our moment: the see-through things come after it.
///  - How movement is written. Standing ground moves as the two cameras say. The movement FFXIV wrote there has to be that times a number (sign and unit) plus another number, or we leave it alone.
/// </summary>
public sealed class SceneLaw
{
    public const int Spots = 144, Most = 16; const int Enough = 4;
    struct Place { public int N; public float Spread, Shine; } readonly Place[] places = new Place[Most]; readonly float[] a = new float[Spots], b = new float[Spots];
    /// <summary>After how many passes on the lit picture ours is drawn. -1 while that isn't known.</summary>
    public int Moment { get; private set; } = -1; /// <summary>By hand, for finding out. -1: what was measured counts.</summary>
    public int Forced = -1; public int Use => Forced >= 0 ? Forced : Moment;
    /// <summary>What the lit picture has to be multiplied by to be as bright, in linear light, as the finished one.</summary>
    public float Exposure { get; private set; } = 1; /// <summary>The next pass worth asking about, among this many. Once ours is drawn after one of them, none after that is: by then ours is in the picture and in the movement, and the light has to be followed.</summary>
    public int Next(int passes) { int use = Use, n = use >= 0 ? use + 1 : Math.Clamp(passes, 1, Most), best = 0; for (int i = 1; i < n; i++) if (places[i].N < places[best].N) best = i; return use < 0 || Forced < 0 && places[best].N < Enough * 2 ? best : use; }
    /// <summary>That pass doesn't come any more (another zone, other settings): find it once more. What is known of light and movement stays until something better is.</summary>
    public void Lost() { Array.Clear(places); Moment = -1; }
    public int Asked { get { int n = 0; foreach (var p in places) n += p.N; return n; } }

    static float Linear(float c) => c <= .04045f ? c / 12.92f : MathF.Pow((c + .055f) / 1.055f, 2.4f); static float Grey(Vector4 c) => c.X * .2126f + c.Y * .7152f + c.Z * .0722f;
    /// <summary>The lit picture as it was after pass n, and the finished one, both at the same spots.</summary>
    public void Light(int n, ReadOnlySpan<Vector4> lit, ReadOnlySpan<Vector4> shown, int passes)
    {
        if ((uint)n >= Most) return; int k = 0; for (int i = 0; i < Math.Min(lit.Length, Math.Min(shown.Length, Spots)); i++) { float x = Grey(lit[i]), y = Linear(Math.Clamp(Grey(shown[i]), 0, 1)); if (y is > .004f and < .75f && float.IsFinite(x) && x > 1e-7f) a[k++] = MathF.Log(y / x); else if (y is > .004f and < .75f) a[k++] = 12; /* black where the finished picture is not */ }
        if (k < Spots / 4) return; var s = a.AsSpan(0, k); s.Sort(); float mid = s[k / 2]; for (int i = 0; i < k; i++) b[i] = MathF.Abs(a[i] - mid); var t = b.AsSpan(0, k); t.Sort(); float spread = t[k * 3 / 4]; /* three quarters of the spots, so that a wall of glass or a sky doesn't decide */ ref var p = ref places[n]; float part = 1f / Math.Min(++p.N, 12); p.Spread += (spread - p.Spread) * part;
        p.Shine += (mid - p.Shine) * (n == Use ? MathF.Max(part, .12f) : part); Choose(passes); if (Use >= 0 && places[Use].N > 0) Exposure = MathF.Exp(Math.Clamp(places[Use].Shine, -14, 14));
    }
    float chosen; /* how uneven it was when it was chosen */
    void Choose(int passes)
    {
        // The others aren't asked any more once it is known, so what stands there is of another view and no measure for this one. It stays, until it is no good by itself: then all are asked anew.
        if (Moment >= 0) { if (places[Moment].Spread > MathF.Min(.9f, chosen * 2 + .3f)) Lost(); return; }
        int n = Math.Clamp(passes, 1, Most); float least = float.MaxValue; for (int i = 0; i < n; i++) { if (places[i].N < Enough) return; least = MathF.Min(least, places[i].Spread); } if (least > .9f) { Moment = -1; return; } // nothing there looks like the finished picture
        for (int i = 0; i < n; i++) if (places[i].Spread <= least * 1.35f + .04f) { Moment = i; chosen = places[i].Spread; return; }
    }

    // --- Movement ---
    Vector4 fit; int held, tries, seen; readonly double[] sn = new double[2], so = new double[2], snn = new double[2], sno = new double[2]; /* how the offset goes with the nudge, over many pictures */ bool sure; /// <summary>How movement is written: what it is from -1 to 1 across the screen (then minus now), times XY, plus ZW. Null while it isn't known, and then none of ours is written.</summary>
    public Vector4? Motion => held >= 3 && sure ? fit : null; /// <summary>Whether the nudge is in it.</summary>
    public bool Nudged { get; private set; } public string Said { get; private set; } = "not measured yet";
    /// <summary>What is written at some spots, and what standing ground has there: x, y, how far it is, 1 if it can be known. nudges: how the nudge has changed (then minus now). It is in no expected value.</summary>
    public void Move(ReadOnlySpan<Vector4> written, ReadOnlySpan<Vector4> expected, Vector2 nudges)
    {
        if (held >= 3 && sure && tries++ % 16 != 0) return; var (fx, ex, nx) = Line(written, expected, 0); var (fy, ey, ny) = Line(written, expected, 1); if (nx < 40 || ny < 24) return; // it hardly turns
        bool none = MathF.Abs(fx) < 1e-5f && MathF.Abs(fy) < 1e-5f; if (none || ex > .06f || ey > .10f) { if (--held <= 0) Again(); Said = none ? "standing ground is written as still" : $"it doesn't follow the camera (off by {ex:P0} and {ey:P0})"; return; }
        bool same = held > 0 && MathF.Abs(fx - fit.X) < .05f * MathF.Abs(fit.X) && MathF.Abs(fy - fit.Y) < .08f * MathF.Abs(fit.Y); if (!same) { if (held > 3) { held -= 2; return; } Again(); } float part = 1f / Math.Min(held + 1, 24); fit.X = same ? float.Lerp(fit.X, fx, part) : fx; fit.Y = same ? float.Lerp(fit.Y, fy, part) : fy; held = Math.Min(held + 1, 100); if (held < 7) return; // first the slope, or its error looks like an offset
        // With the nudge in it, all of it is off by as much as that has changed. One picture can't tell a part of a pixel, many can.
        seen++; double top = 0, low = 0; for (int i = 0; i < 2; i++) { float k = i == 0 ? fit.X : fit.Y; double n = (i == 0 ? nudges.X : nudges.Y) * k, o = Rest(written, expected, i, k); sn[i] += n; so[i] += o; double dn = n - sn[i] / seen, d0 = o - so[i] / seen, was = seen / (seen - 1.0 + 1e-9); if (seen > 1) { snn[i] += dn * dn * was / (k * k); sno[i] += dn * d0 * was / (k * k); } low += snn[i]; top += sno[i]; } double share = low < 1e-12 ? 0 : top / low; if (seen < 6) return;
        if (!sure && (low < 1e-9 || Math.Abs(share - .5) > .3)) { sure = true; Nudged = share > .5; fit.Z = Clean((float)((so[0] - (Nudged ? sn[0] : 0)) / seen), fit.X); fit.W = Clean((float)((so[1] - (Nudged ? sn[1] : 0)) / seen), fit.Y); } Said = $"times {fit.X:0.####}, {fit.Y:0.####} plus {fit.Z:0.#####}, {fit.W:0.#####}, the nudge {(sure ? Nudged ? "in" : "not in" : "perhaps in")} it ({share:0.00}), {held} looks agree";
    }
    static float Clean(float v, float k) => MathF.Abs(v) < 6e-4f * MathF.Abs(k) ? 0 : v; // less than a pixel is no offset but what this can't tell
    void Again() { held = seen = 0; Array.Clear(sn); Array.Clear(so); Array.Clear(snn); Array.Clear(sno); sure = Nudged = false; fit = default; }
    /// <summary>What is left of most spots when the movement is taken out.</summary>
    float Rest(ReadOnlySpan<Vector4> v, ReadOnlySpan<Vector4> e, int axis, float k) { int n = 0; for (int i = 0; i < Math.Min(v.Length, e.Length) && n < Spots; i++) { float x = axis == 0 ? e[i].X : e[i].Y, y = axis == 0 ? v[i].X : v[i].Y; if (e[i].W > .5f && e[i].Z < 5000 && float.IsFinite(x + y) && MathF.Abs(x) < .5f) a[n++] = y - k * x; } if (n == 0) return 0; var s = a.AsSpan(0, n); s.Sort(); float sum = 0; int from = n * 3 / 8, to = Math.Max(from + 1, n * 5 / 8); for (int i = from; i < to; i++) sum += s[i]; return sum / (to - from); }
    /// <summary>The line through most spots (people move by themselves and lie beside it): slope, how far off three quarters of the spots are at most, as a part of the movement, and how many moved enough to tell.</summary>
    (float K, float Off, int N) Line(ReadOnlySpan<Vector4> v, ReadOnlySpan<Vector4> e, int axis)
    {
        static float Get(in Vector4 q, int i) => i == 0 ? q.X : q.Y; int n = 0; float lo = float.MaxValue, hi = float.MinValue; for (int i = 0; i < Math.Min(v.Length, e.Length) && n < Spots; i++) { float x = Get(e[i], axis), y = Get(v[i], axis); if (e[i].W < .5f || e[i].Z > 5000 || !float.IsFinite(x + y) || MathF.Abs(x) > .5f) continue; a[n] = x; b[n++] = y; lo = MathF.Min(lo, x); hi = MathF.Max(hi, x); }
        if (n < 30 || MathF.Max(MathF.Abs(lo), MathF.Abs(hi)) < .0015f) return (0, 1, 0); Span<bool> keep = stackalloc bool[Spots]; keep.Fill(true); float k = 0, c = 0; Span<float> off = stackalloc float[Spots]; for (int round = 0; round < 6; round++)
        {
            double sx = 0, sy = 0, sxx = 0, sxy = 0; int m = 0; for (int i = 0; i < n; i++) if (keep[i]) { sx += a[i]; sy += b[i]; sxx += (double)a[i] * a[i]; sxy += (double)a[i] * b[i]; m++; } double d = m * sxx - sx * sx; double spread = d / ((double)m * m); if (spread < 1e-9 || spread < 1e-4 * sxx / m) { k = (float)(sxy / sxx); c = 0; } /* all moves alike: only through nothing */ else { k = (float)((m * sxy - sx * sy) / d); c = (float)((sy - k * sx) / m); }
            for (int i = 0; i < n; i++) off[i] = MathF.Abs(b[i] - k * a[i] - c); Span<float> sorted = stackalloc float[n]; off[..n].CopyTo(sorted); sorted.Sort(); float cut = MathF.Max(sorted[n * 3 / 4], 1e-9f) * 1.5f; for (int i = 0; i < n; i++) keep[i] = off[i] <= cut; if (round == 5) { float big = MathF.Max(MathF.Abs(lo), MathF.Abs(hi)) * MathF.Abs(k); return (k, big < 1e-9f ? sorted[n * 3 / 4] > 1e-6f ? 1 : 0 : sorted[n * 3 / 4] / big, n); }
        }
        return (k, 1, n);
    }
    public void Forget() { Array.Clear(places); Moment = -1; Again(); tries = 0; Exposure = 1; Said = "not measured yet"; }
    public override string ToString() { string o = ""; for (int i = 0; i < Most && places[i].N > 0; i++) o += $"{(i == 0 ? "" : ", ")}{places[i].Spread:0.00}"; return $"lit after pass {(Use < 0 ? "?" : Use + 1)}{(Forced >= 0 ? " (by hand)" : "")} (unevenness of each: {(o == "" ? "none yet" : o)}), exposure {Exposure:0.###}, movement {Said}"; }
}

/// <summary>Follows the scene's passes, to say which picture is the lit one and how often it was let go since the G-buffer. Told of every change of targets, like FrameWatch.</summary>
public sealed class SceneWatch
{
    readonly Dictionary<nint, int> seen = new(); nint bound, lastC, lastZ; int lastN = -1; bool counts; int passes, last; /// <summary>The picture the scene is lit in: of those bound alone with the scene's depth, the one most often. 0 while not known.</summary>
    public nint Lit { get; private set; } /// <summary>How many passes on it the last frame had.</summary>
    public int Passes => last; /// <summary>The motion picture was bound after our moment, so what we write there is painted over.</summary>
    public bool MotionLater { get; private set; } bool motionAfter;
    /// <summary>Before new targets are set. Says which pass on the lit picture ends now, counted from 0, or -1.</summary>
    public int Leave(int n, nint colour, nint depth) => bound != 0 && bound == Lit && counts && !Same(n, colour, depth) ? passes : -1;
    bool Same(int n, nint colour, nint depth) => n == lastN && colour == lastC && depth == lastZ;
    /// <summary>n targets and their views (setting the same once more is no new pass), the first one's texture, whether the scene's depth is with them, and whether it is as large as that.</summary>
    public void Bind(int n, nint colour, nint depth, nint texture, bool onScene, bool large, bool motion, bool drawn)
    {
        if (Same(n, colour, depth)) return; lastN = n; lastC = colour; lastZ = depth; if (bound != 0) { if (bound == Lit && counts) passes++; bound = 0; } if (motion && drawn) motionAfter = true; if (!onScene) return; if (n >= 4) { counts = true; passes = 0; seen.Clear(); return; } if (n != 1 || !large || !counts) return; bound = texture; seen[texture] = seen.GetValueOrDefault(texture) + 1;
    }
    public void End() { if (bound != 0 && bound == Lit && counts) passes++; if (seen.Count > 0) { nint best = 0; int most = 0; foreach (var (t, n) in seen) if (n > most) { most = n; best = t; } Lit = best; last = passes; } MotionLater = motionAfter; motionAfter = false; seen.Clear(); bound = 0; passes = 0; counts = false; lastN = -1; }
    public void Forget() { lastN = -1; seen.Clear(); Lit = bound = 0; passes = last = 0; counts = MotionLater = motionAfter = false; }
}
