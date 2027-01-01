using System.Numerics; using Kithlight.Core.Models;
namespace Kithlight.Sculpting;

/// <summary>Something thin, made of ordinary triangles and seen from both sides: a leaf, a lock of hair, a feather, a wing. Calls can be strung together.</summary>
public sealed class Piece
{
    internal Vector3[] P = [], N = [], Along = []; internal float[] U = [], V = []; internal int[] I = []; internal Coat Coat = null!; internal string[] Joints = []; internal Vector3? TipC; internal float TipFrom = .3f, TipTo = 1, Bias, Keep = 1, Shade = 1; internal bool Twin, Flat; internal string? Wear; internal float[]? EyeX, EyeY; internal int Pupil = -1; internal float Iris, Thin = 1; internal Spot? Root; internal Painter? Painter;
    public Piece On(params string[] joints) { Joints = joints; return this; }
    public Piece Tip(uint c, float from = .3f, float to = 1) { TipC = MeshBuilder.Rgb(c); TipFrom = from; TipTo = to; return this; }
    public Piece Light(float by) { Bias = by; return this; }
    public Piece Pair() { Twin = true; return this; }
    /// <summary>Takes colour and stuff from a skin where it touches it.</summary>
    public Piece Like(string skin) { Wear = skin; return this; }
    public Piece Tint(Painter p) { Painter = p; return this; }
    internal Piece Mirror()
    {
        var m = (Piece)MemberwiseClone(); m.Twin = false; static Vector3 F(Vector3 v) => new(-v.X, v.Y, v.Z); m.P = Array.ConvertAll(P, F); m.N = Array.ConvertAll(N, F); m.Along = Array.ConvertAll(Along, F); m.I = (int[])I.Clone(); for (int i = 0; i < I.Length; i += 3) (m.I[i + 1], m.I[i + 2]) = (m.I[i + 2], m.I[i + 1]); m.Joints = Array.ConvertAll(Joints, Shape.Other); if (EyeX is { } e) m.EyeX = Array.ConvertAll(e, x => -x); return m;
    }
}

public sealed partial class Sculpt
{
    Piece Add(Piece p, Coat c) { p.Coat = c; p.Root = growing; Pieces.Add(p); return p; } Spot? growing;
    /// <summary>A net of points: f gives the place for u (0 to 1 along) and v (0 to 1 across). Wings, fins, cloth, ears.</summary>
    public Piece Sheet(Func<float, float, Vector3> f, int nu, int nv, Coat coat)
    {
        int n = (nu + 1) * (nv + 1); var p = new Piece { P = new Vector3[n], N = new Vector3[n], Along = new Vector3[n], U = new float[n], V = new float[n] }; var ix = new List<int>();
        for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++) { int k = i * (nv + 1) + j; float u = i / (float)nu, v = j / (float)nv; p.P[k] = f(u, v); p.U[k] = u; p.V[k] = v; if (i < nu && j < nv) { ix.AddRange([k, k + nv + 1, k + 1]); ix.AddRange([k + 1, k + nv + 1, k + nv + 2]); } }
        for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++) { int k = i * (nv + 1) + j; var du = p.P[Math.Min(i + 1, nu) * (nv + 1) + j] - p.P[Math.Max(i - 1, 0) * (nv + 1) + j]; var dv = p.P[i * (nv + 1) + Math.Min(j + 1, nv)] - p.P[i * (nv + 1) + Math.Max(j - 1, 0)]; var nn = Vector3.Cross(du, dv); p.N[k] = nn; p.Along[k] = du.LengthSquared() > 1e-12f ? Vector3.Normalize(du) : Vector3.UnitY; }
        // Where a sheet runs into a point its neighbours know better which way it faces.
        for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++) { int k = i * (nv + 1) + j; if (p.N[k].LengthSquared() < 1e-9f) p.N[k] = p.N[Math.Clamp(i == 0 ? 1 : i == nu ? nu - 1 : i, 0, nu) * (nv + 1) + Math.Clamp(j, nv > 1 ? 1 : 0, Math.Max(nv - 1, 0))]; p.N[k] = p.N[k].LengthSquared() > 1e-16f ? Vector3.Normalize(p.N[k]) : Vector3.UnitY; }
        p.I = [.. ix]; return Add(p, coat);
    }
    static Vector3 Square(Vector3 d, Vector3 o) { o -= d * Vector3.Dot(o, d); return o.LengthSquared() > 1e-8f ? Vector3.Normalize(o) : Vector3.Normalize(Vector3.Cross(d, MathF.Abs(d.Y) < .9f ? Vector3.UnitY : Vector3.UnitX)); }
    Piece Blade(Vector3 a, Vector3 b, Vector3 face, float sag, float cup, Func<float, float> width, int n, Coat coat, int across = 2)
    {
        var d = Vector3.Normalize(b - a); var o = Square(d, face); var s = Vector3.Cross(o, d); var mid = (a + b) / 2 + o * sag * 2; Vector3 On(float u) { float w = 1 - u; return a * w * w + mid * 2 * u * w + b * u * u; }
        return Sheet((u, v) => { float x = v * 2 - 1, w = width(u); return On(u) + s * x * w - o * cup * w * x * x; }, n, across, coat);
    }
    /// <summary>A pointed lock of hair from root to tip, arched towards `face` by `sag`, w its half width. Ruffs, manes, tail brushes, tufts where fur meets the sky.</summary>
    public Piece Lock(Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float sag = .5f, int n = 4) => Blade(root, tip, face, sag, .55f, u => w * MathF.Pow(MathF.Max(0, 1 - u), .75f) * (.72f + .9f * u * (1 - u)) + .002f, n, coat);
    /// <summary>A leaf with a folded midrib.</summary>
    public Piece Leaf(Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float sag = .3f, int n = 5) => Blade(root, tip, face, sag, -.35f, u => w * MathF.Pow(MathF.Max(0, MathF.Sin(MathF.PI * MathF.Pow(u, .75f))), .8f) * 1.02f + .002f, n, coat);
    /// <summary>A feather: long sides, round end.</summary>
    public Piece Feather(Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float sag = .2f, int n = 5) => Blade(root, tip, face, sag, .25f, u => w * MathF.Min(1, .30f + 2.2f * u) * MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow(u, 5))) + .002f, n, coat);
    /// <summary>A petal: narrow at the root, broad and round at the end.</summary>
    public Piece Petal(Vector3 root, Vector3 tip, float w, Coat coat, Vector3 face, float sag = -.2f) => Blade(root, tip, face, sag, -.3f, u => w * MathF.Sqrt(MathF.Max(0, u)) * MathF.Sqrt(MathF.Max(0, 1 - MathF.Pow(u, 6))) * 1.1f + .002f, 4, coat);
    /// <summary>A thread: whiskers, feelers, stems.</summary>
    public Piece Whisker(IReadOnlyList<Vector3> at, float r, Coat coat, float tip = .15f) { int n = Math.Max(3, (at.Count - 1) * 3); var (s, _, x, y) = Shape.Frames(at, n + 1, Vector3.UnitY); return Sheet((u, v) => { int i = (int)MathF.Round(u * n); float a = v * MathF.Tau; return s[i] + (x[i] * MathF.Cos(a) - y[i] * MathF.Sin(a)) * r * (1 + (tip - 1) * u); }, n, 3, coat); }
    /// <summary>A splinter with flat faces from root to tip, widest at `belly`. Ice, crystals, shards.</summary>
    public Piece Crystal(Vector3 a, Vector3 b, float w, Coat coat, int sides = 5, float belly = .3f, float flat = 1, Vector3? face = null)
    {
        var d = Vector3.Normalize(b - a); var x = Square(d, face ?? Vector3.UnitX); var y = Vector3.Cross(d, x); var m = Vector3.Lerp(a, b, belly); var p = new List<Vector3>(); var nn = new List<Vector3>(); var u = new List<float>(); var ix = new List<int>(); Vector3 C(int k) { float t = MathF.Tau * k / sides; return m + (x * MathF.Cos(t) * flat + y * MathF.Sin(t)) * w * (k % sides % 2 == 0 ? 1 : .82f); }
        for (int k = 0; k < sides; k++) foreach (var (e, eu) in new[] { (b, 1f), (a, 0f) }) { Vector3 q = C(k), r = C(k + 1), n = Vector3.Cross(r - q, e - q); bool turn = Vector3.Dot(n, (q + r) / 2 - m) < 0; if (turn) { n = -n; (q, r) = (r, q); } n = Vector3.Normalize(n); int z = p.Count; p.AddRange([q, r, e]); nn.AddRange([n, n, n]); u.AddRange([belly, belly, eu]); ix.AddRange([z, z + 1, z + 2]); }
        return Add(new Piece { P = [.. p], N = [.. nn], Along = Enumerable.Repeat(d, p.Count).ToArray(), U = [.. u], V = new float[p.Count], I = [.. ix], Flat = true }, coat);
    }
    /// <summary>Calls `make` n times along a curve: rows of feathers, spines, leaves. It gets the number, u from 0 to 1, the place and the way the curve runs.</summary>
    public static void Row(IReadOnlyList<Vector3> guide, int n, Action<int, float, Vector3, Vector3> make) { int m = Math.Max(n, 2); var (s, t, _, _) = Shape.Frames(guide, (m - 1) * 4 + 1, Vector3.UnitY); for (int i = 0; i < n; i++) { int k = n == 1 ? s.Length / 2 : i * 4; make(i, n == 1 ? .5f : i / (n - 1f), s[k], t[k]); } }
    /// <summary>Lets things grow all over the present skin where `where` says so (0 never, 1 thickly). `make` gets the place, which way it faces and how hair lies there, and a chance from 0 to 1; what it adds hangs on the same joints as the skin there.</summary>
    public Sculpt Grow(int count, Func<Spot, float> where, Action<Spot, float> make, int seed = 1) { var k = skin; growth.Add((k, count, where, make, seed)); return this; }
    internal readonly List<(Skin Skin, int Count, Func<Spot, float> Where, Action<Spot, float> Make, int Seed)> growth = new(); internal void GrowAt(Spot s, Action<Spot, float> make, float chance) { growing = s; try { make(s, chance); } finally { growing = null; } }

    /// <summary>
    /// A wet eye in its socket, with lids that can shut. It is cut into the present skin, so make the head first. r: how large the ball is. look: where it looks. open: how far the upper and lower lid stand apart from the middle, in degrees.
    /// iris: how much of the ball it covers, 0 to 1. white: colour round the iris. tilt: degrees by which the outer corner is raised. joint: what it hangs on. Names the lids lidU and lidD with L or R.
    /// </summary>
    public void Eye(Vector3 at, float r, Vector3 look, uint iris, Pupil pupil = Pupil.Round, float size = .62f, float upper = 34, float lower = 26, float tilt = 0, string joint = "head", float glow = .12f, uint pit = 0x1C1216, bool pair = true, Coat? lid = null, string? name = null)
    {
        look = Vector3.Normalize(look); var side = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, look)); float a = tilt * MathF.PI / 180 * (at.X >= 0 ? 1 : -1); var up = Vector3.Cross(look, side); (side, up) = (side * MathF.Cos(a) + up * MathF.Sin(a), up * MathF.Cos(a) - side * MathF.Sin(a)); string sfx = pair ? "L" : "", nm = name ?? "", home = skin.Name;
        var hole = Ball(at + look * r * .10f, new Vector3(r * 1.10f), new Coat(Stuff.Skin, pit)).Carve(r * .35f).On(joint); if (pair) hole.Pair(); string ju = nm + "lidU" + sfx, jd = nm + "lidD" + sfx; float hi = upper * MathF.PI / 180, lo = lower * MathF.PI / 180;
        Joint(ju, joint, at.X, at.Y, at.Z, Anim.Lid, hi + lo * .75f, 0, side); Joint(jd, joint, at.X, at.Y, at.Z, Anim.Lid, -lo * .25f, 0, side);
        // The ball: finest in front, where it is looked at.
        var ball = Sheet((u, v) => { float q = MathF.Pow(u, 1.15f) * 2.3f, t = v * MathF.Tau; return at + (look * MathF.Cos(q) + (side * MathF.Cos(t) - up * MathF.Sin(t)) * MathF.Sin(q)) * r; }, 9, 18, new Coat(Stuff.Eye, iris, null, 0, 0, glow)).On(joint); ball.Pupil = (int)pupil; ball.Iris = size; ball.Keep = 3; ball.EyeX = new float[ball.P.Length]; ball.EyeY = new float[ball.P.Length]; for (int i = 0; i < ball.P.Length; i++) { ball.N[i] = Vector3.Normalize(ball.P[i] - at); float f = Vector3.Dot(ball.N[i], look); ball.EyeX[i] = f < 0 ? MathF.Sign(Vector3.Dot(ball.N[i], side)) : Vector3.Dot(ball.N[i], side); ball.EyeY[i] = Vector3.Dot(ball.N[i], up); } if (pair) ball.Pair();
        foreach (float s in new[] { 1f, -1f })
        {   // A lid is the slice of a ball between two half circles that meet in the corners of the eye: turned about the line between the corners, it shuts.
            float edge = s > 0 ? hi : lo, back = s > 0 ? MathF.Min(3.0f, 1.8f + hi + lo * .75f) : 2.1f; /* long enough to cover the ball when it is shut */ var l = Sheet((u, v) => { float f = (v * 2 - 1) * 1.50f, q = u < .12f ? edge + .02f : edge + (back - edge) * (u - .12f) / .88f, big = r * (u < .01f ? .985f : u < .13f ? 1.075f : 1.11f - .02f * u); q *= s; return at + (side * MathF.Sin(f) + (look * MathF.Cos(q) + up * MathF.Sin(q)) * MathF.Cos(f)) * big; }, 8, 12, lid ?? new Coat(Stuff.Skin, pit)).On(s > 0 ? ju : jd); for (int i = 0; i < l.P.Length; i++) l.N[i] = Vector3.Normalize(l.P[i] - at); l.Keep = 2; if (lid is null) { l.Like(home); var rim = Rgb(pit); l.Tint((ref Spot q) => { float k = 1 - Smooth(.10f, .16f, q.U); q.C *= .80f + .12f * Smooth(.15f, .8f, q.U); q.C = Vector3.Lerp(q.C, rim, k * .9f); q.Hair = 0; q.Gloss = -.5f; q.Glow = 0; if (q.Stuff is Stuff.LongFur or Stuff.WetSkin) q.Stuff = Stuff.ShortFur; }); } if (pair) l.Pair();
        }
    }
}
public sealed partial class Sculpt
{
    /// <summary>A net from given points, row by row, `across` in a row. For drafts.</summary>
    public Piece Net(int across, float[] xyz, Coat coat) { int nv = across - 1, nu = xyz.Length / 3 / across - 1; return Sheet((u, v) => { int i = ((int)MathF.Round(u * nu) * across + (int)MathF.Round(v * nv)) * 3; return new(xyz[i], xyz[i + 1], xyz[i + 2]); }, nu, nv, coat); }
}
