using System.Numerics; using Kithlight.Core.Models;
namespace Kithlight.Sculpting;

/// <summary>What a shape is covered with. Make them with Sculpt.Coat.</summary>
public sealed record Coat(Stuff Stuff, uint Colour, uint? Under = null, float Gloss = 0, float Hair = 0, float Glow = 0)
{
    internal Vector3 C => MeshBuilder.Rgb(Colour); internal Vector3? U => Under is { } u ? MeshBuilder.Rgb(u) : null;
}
enum Kind { Ball, Box, Loft }
enum Role { Matter, Carve, Brush }

/// <summary>One rounded form. By itself it is matter; Carve and Paint turn it into a knife or a brush. Everything here returns the shape, so calls can be strung together.</summary>
public sealed class Shape
{
    internal Kind Kind; internal Role Use; internal string Skin = ""; internal Coat Coat = null!; internal Vector3 C, R; internal Quaternion Q = Quaternion.Identity; internal float Round;
    internal Vector3[] S = [], T = [], X = [], Y = []; internal float[] W = [], H = [], Slope = []; internal float Cap = .6f, Sq = 2, From, To = 1, Thick;
    internal string[] Joints = []; internal float? MeltBy, BendBy; internal float Melt, Soft = 1, Strength = 1, Bias; internal Vector3? TipC, CombTo; internal float TipFrom = .4f, TipTo = 1; internal uint? ColourBy; internal Stuff? StuffBy; internal float? GlowBy, GlossBy, HairBy; internal bool Twin;
    internal Vector3 Mid; internal float Big; internal int[] J = []; internal float[] JU = [];

    /// <summary>The joint it hangs on. With several, the form is shared out along its length, each joint taking over where its own pivot lies.</summary>
    public Shape On(params string[] joints) { Joints = joints; return this; }
    /// <summary>How softly it flows into what its skin already has, in sculpt units. 0 leaves a sharp crease.</summary>
    public Shape Blend(float soft) { MeltBy = soft; return this; }
    /// <summary>How far round its joint the surface gives way when it bends.</summary>
    public Shape Bend(float soft) { BendBy = soft; return this; }
    /// <summary>Takes this form away from what its skin has so far, with an edge as round as `soft`. Its coat covers the cut. Shapes added later are not cut.</summary>
    public Shape Carve(float soft = .3f) { Use = Role.Carve; MeltBy = soft; return this; }
    /// <summary>Only colours what lies inside it: with its coat's colour and glow, and with its stuff too when asked.</summary>
    public Shape Paint(float soft = .5f, float strength = 1, bool stuff = false) { Use = Role.Brush; Soft = MathF.Max(soft, .001f); Strength = strength; if (stuff) { StuffBy = Coat.Stuff; GlossBy = Coat.Gloss; HairBy = Coat.Hair; } return this; }
    public Shape Colour(uint c) { ColourBy = c; return this; }
    /// <summary>Towards this colour along its length, from `from` to `to` (0 to 1).</summary>
    public Shape Tip(uint c, float from = .4f, float to = 1) { TipC = MeshBuilder.Rgb(c); TipFrom = from; TipTo = to; return this; }
    /// <summary>A little lighter (over 0) or darker (under 0).</summary>
    public Shape Light(float by) { Bias = by; return this; }
    /// <summary>Which way hair, feathers or scales lie here. Without it: along the shape, towards the tail and the ground.</summary>
    public Shape Comb(float x, float y, float z) { CombTo = Vector3.Normalize(new(x, y, z)); return this; }
    public Shape Glow(float g) { GlowBy = g; return this; }
    public Shape Gloss(float g) { GlossBy = g; return this; }
    public Shape Hair(float length) { HairBy = length; return this; }
    /// <summary>How round its two ends are: 0 flat, 1 a full half ball.</summary>
    public Shape Ends(float cap) { Cap = MathF.Max(.02f, cap); return this; }
    /// <summary>Makes its mirror image too. Joints ending in L or R change sides.</summary>
    public Shape Pair() { Twin = true; return this; }

    internal Shape Mirror()
    {
        var m = (Shape)MemberwiseClone(); m.Twin = false; static Vector3 F(Vector3 v) => new(-v.X, v.Y, v.Z); m.C = F(C); m.Q = new Quaternion(Q.X, -Q.Y, -Q.Z, Q.W); m.S = Array.ConvertAll(S, F); m.T = Array.ConvertAll(T, F); m.X = Array.ConvertAll(X, v => -F(v)); m.Y = Array.ConvertAll(Y, F); if (Thick > 0) { m.From = 1 - To; m.To = 1 - From; }
        if (CombTo is { } c) m.CombTo = F(c); m.Joints = Array.ConvertAll(Joints, Other); return m;
    }
    internal static string Other(string j) => j.EndsWith('L') ? j[..^1] + "R" : j.EndsWith('R') ? j[..^1] + "L" : j;

    internal void Ready()
    {
        if (Kind != Kind.Loft) { Mid = C; Big = Kind == Kind.Ball ? MathF.Max(R.X, MathF.Max(R.Y, R.Z)) : R.Length(); return; }
        var lo = new Vector3(1e9f); var hi = -lo; float k = Sq > 2.1f ? 1.3f : 1.02f; for (int i = 0; i < S.Length; i++) { var r = new Vector3(MathF.Max(W[i], H[i]) * k); lo = Vector3.Min(lo, S[i] - r); hi = Vector3.Max(hi, S[i] + r); } Mid = (lo + hi) / 2; Big = 0; for (int i = 0; i < S.Length; i++) Big = MathF.Max(Big, Vector3.Distance(Mid, S[i]) + MathF.Max(W[i], H[i]) * k);
        Slope = new float[S.Length - 1]; for (int i = 0; i < Slope.Length; i++) { float l = MathF.Max(1e-5f, Vector3.Distance(S[i], S[i + 1])), q = (MathF.Abs(W[i + 1] - W[i]) + MathF.Abs(H[i + 1] - H[i])) / 2 / l; Slope[i] = 1 / MathF.Sqrt(1 + q * q); }
    }
    /// <summary>How far a place is from its surface, about; under 0 inside.</summary>
    internal float D(Vector3 p) => Kind switch { Kind.Ball => Ball(p), Kind.Box => Box(p), _ => Loft(p, out _, out _, out _) };
    float Ball(Vector3 p) { var v = Vector3.Transform(p - C, Quaternion.Conjugate(Q)); var a = v / R; float k = a.Length(); if (k < 1e-4f) return -MathF.Min(R.X, MathF.Min(R.Y, R.Z)); return (k - 1) * k / (a / R).Length(); }
    float Box(Vector3 p) { var v = Vector3.Abs(Vector3.Transform(p - C, Quaternion.Conjugate(Q))) - R + new Vector3(Round); return Vector3.Max(v, default).Length() + MathF.Min(0, MathF.Max(v.X, MathF.Max(v.Y, v.Z))) - Round; }
    float Loft(Vector3 p, out float u, out float around, out Vector3 along)
    {
        float best = 1e9f; int n = S.Length - 1, bi = 0; float bt = 0, bx = 0, by = 0;
        for (int i = 0; i < n; i++)
        {
            float da = Vector3.Dot(p - S[i], T[i]), db = Vector3.Dot(S[i + 1] - p, T[i + 1]), z = 0, t; if (da < 0) { if (i > 0) continue; z = -da; t = 0; } else if (db < 0) { if (i < n - 1) continue; z = -db; t = 1; } else t = da / MathF.Max(da + db, 1e-9f);
            var v = p - Vector3.Lerp(S[i], S[i + 1], t); float x = Vector3.Dot(v, Vector3.Lerp(X[i], X[i + 1], t)), y = Vector3.Dot(v, Vector3.Lerp(Y[i], Y[i + 1], t)), w = W[i] + (W[i + 1] - W[i]) * t, h = H[i] + (H[i + 1] - H[i]) * t, k, g, ax = MathF.Abs(x) / w, ay = MathF.Abs(y) / h;
            if (Sq is > 1.95f and < 2.05f) { k = MathF.Sqrt(ax * ax + ay * ay); g = k < 1e-4f ? 1 / MathF.Min(w, h) : MathF.Sqrt(ax * ax / (w * w) + ay * ay / (h * h)) / k; } else { float a1 = MathF.Pow(ax, Sq - 1), b1 = MathF.Pow(ay, Sq - 1); k = MathF.Pow(a1 * ax + b1 * ay, 1 / Sq); g = k < 1e-4f ? 1 / MathF.Min(w, h) : MathF.Pow(k, 1 - Sq) * MathF.Sqrt(a1 * a1 / (w * w) + b1 * b1 / (h * h)); }
            float d; if (Thick > 0)
            {
                d = (k - 1) / MathF.Max(g, 1e-5f) * Slope[i]; d = MathF.Abs(d + Thick / 2) - Thick / 2; if (To - From < .999f) { float ang = (MathF.Atan2(y / h, x / w) / MathF.PI + .5f) / 2; if (ang < 0) ang++; float cut = MathF.Min(ang - From, To - ang) * MathF.Tau * MathF.Sqrt(x * x + y * y); d = Smax(d, -cut, Thick * .8f); } if (z > 0) d = Smax(d, z, Thick * .8f);
            }
            else { if (z > 0) { float c = MathF.Max(.02f, Cap * MathF.Min(w, h)), az = z / c, k3 = MathF.Sqrt(k * k + az * az); g = MathF.Sqrt(k * g * k * g + az * az / (c * c)) / MathF.Max(k3, 1e-5f); k = k3; } d = (k - 1) / MathF.Max(g, 1e-5f) * Slope[i]; }
            if (d < best) { best = d; bi = i; bt = t; bx = x / w; by = y / h; }
        }
        u = (bi + bt) / n; around = (MathF.Atan2(by, bx) / MathF.PI + .5f) / 2; if (around < 0) around++; along = Vector3.Lerp(T[bi], T[bi + 1], bt); return best;
    }
    /// <summary>Where on the shape a place lies: u along it, v round it (.5 is the ridge), and the way it runs.</summary>
    internal (float U, float V, Vector3 Along) At(Vector3 p)
    {
        if (Kind == Kind.Loft) { Loft(p, out float u, out float v, out var a); return (u, v, a); } var q = Vector3.Transform(p - C, Quaternion.Conjugate(Q)) / R; float r = (MathF.Atan2(q.Y, q.X) / MathF.PI + .5f) / 2; return (q.Z * .5f + .5f, r < 0 ? r + 1 : r, Vector3.Transform(Vector3.UnitZ, Q));
    }
    internal static float Smin(float a, float b, float k) { if (k <= 1e-5f) return MathF.Min(a, b); float h = MathF.Max(k - MathF.Abs(a - b), 0) / k; return MathF.Min(a, b) - h * h * k * .25f; }
    internal static float Smax(float a, float b, float k) => -Smin(-a, -b, k);

    /// <summary>A curve through points, evenly shared out between them.</summary>
    internal static Vector3[] Spline(IReadOnlyList<Vector3> p, int n)
    {
        int k = p.Count; var o = new Vector3[n]; if (k == 1) { Array.Fill(o, p[0]); return o; } Vector3 P(int i) => i < 0 ? 2 * p[0] - p[1] : i >= k ? 2 * p[k - 1] - p[k - 2] : p[i];
        for (int i = 0; i < n; i++) { float t = (k - 1) * i / (float)(n - 1); int j = Math.Min((int)t, k - 2); float f = t - j; if (k == 2) { o[i] = Vector3.Lerp(p[0], p[1], f); continue; } Vector3 a = P(j - 1), b = P(j), c = P(j + 1), d = P(j + 2); o[i] = .5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f); } return o;
    }
    internal static float[] Spline(IReadOnlyList<float> p, int n) => Array.ConvertAll(Spline(p.Select(x => new Vector3(x, 0, 0)).ToList(), n), v => v.X);
    internal static (Vector3[] S, Vector3[] T, Vector3[] X, Vector3[] Y) Frames(IReadOnlyList<Vector3> pts, int n, Vector3 up)
    {
        var s = Spline(pts, n); var t = new Vector3[n]; var x = new Vector3[n]; var y = new Vector3[n]; for (int i = 0; i < n; i++) { var d = s[Math.Min(n - 1, i + 1)] - s[Math.Max(0, i - 1)]; t[i] = d.LengthSquared() > 1e-12f ? Vector3.Normalize(d) : i > 0 ? t[i - 1] : Vector3.UnitZ; var q = Vector3.Cross(up, t[i]); x[i] = q.Length() < .05f ? i > 0 ? x[i - 1] : Vector3.UnitX : Vector3.Normalize(q); if (i > 0 && Vector3.Dot(x[i], x[i - 1]) < 0) x[i] = -x[i]; /* a curve that passes the upright must not turn inside out */ x[i] = Vector3.Normalize(x[i] - t[i] * Vector3.Dot(x[i], t[i])); y[i] = Vector3.Normalize(Vector3.Cross(t[i], x[i])); } return (s, t, x, y);
    }
}
