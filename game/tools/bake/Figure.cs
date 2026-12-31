using System.Numerics;
namespace Bake;
/// <summary>A fine material: an outline, then eight tones from shade to light, mixed between a few chosen colours. `Wrap` lets light creep round the form, `Shine` is where a glint starts (0 for none).</summary>
sealed class Ply { public int[] Tone = []; public float Wrap = .22f, Low = .17f, High = .84f, Shine, Soft = 2; public bool Glow, Metal; }
/// <summary>A person sculpted for double detail: 96 pixels tall, smooth surfaces bound to bones. Sizes are finished pixels; x is the person's left, y up, z forward.</summary>
sealed class Figure
{
    public readonly List<Vector3> P = new(), N = new(); public readonly List<int> A = new(), B = new(), Mat = new(), Comp = new(), Tri = new(); public readonly List<float> W = new(), Lift = new(); public int Comps;
    public readonly List<string> Bones = new() { "root" }; public readonly List<int> Up = new() { -1 }; public readonly List<Vector3> Pivot = new() { default }; public readonly List<Ply> Plies = new(); public Dictionary<string, Vector3> Stand = new(); public Dictionary<int, Dictionary<string, Vector3>> ByFace = new();
    public Vector3 Eye, Mouth, Nose, Brow, Skull; public float Over; public Func<Vector3, (int A, int B, float W)> Bind = _ => (0, 0, 0);
    public int Ply(string anchors, Action<Ply>? set = null, int tones = 8)
    {
        var c = anchors.Split(' ').Select(h => Pal.Lab(Pal.MeshColor(Convert.ToUInt32(h, 16)))).ToArray(); var t = new int[tones + 1]; t[0] = Pal.Add(Convert.ToUInt32(anchors.Split(' ')[0], 16)); for (int i = 0; i < tones; i++) { float q = i / (tones - 1f) * (c.Length - 2); int k = Math.Min(c.Length - 3, (int)q); t[i + 1] = Pal.Add(Back(Vector3.Lerp(c[k + 1], c[k + 2], q - k))); }
        var p = new Ply { Tone = t }; set?.Invoke(p); Plies.Add(p); return Plies.Count - 1;
    }
    static uint Back(Vector3 o)
    {
        float l = MathF.Pow(o.X + .3963377774f * o.Y + .2158037573f * o.Z, 3), m = MathF.Pow(o.X - .1055613458f * o.Y - .0638541728f * o.Z, 3), s = MathF.Pow(o.X - .0894841775f * o.Y - 1.2914855480f * o.Z, 3); float G(float x) => Math.Clamp(x <= .0031308f ? 12.92f * x : 1.055f * MathF.Pow(x, 1 / 2.4f) - .055f, 0, 1);
        return Pal.Hex(new(G(4.0767416621f * l - 3.3077115913f * m + .2309699292f * s), G(-1.2684380046f * l + 2.6097574011f * m - .3413193965f * s), G(-.0041960863f * l - .7034186147f * m + 1.7076147010f * s)));
    }
    public int Bone(string name, string parent, float x, float y, float z) { Bones.Add(name); Up.Add(Bones.IndexOf(parent)); Pivot.Add(new(x, y, z)); return Bones.Count - 1; }
    public Figure On(string bone) { int b = Bones.IndexOf(bone); Bind = _ => (b, b, 0); return this; }
    /// <summary>Bound to a chain of bones from the top down, blending over `soft` pixels at each joint.</summary>
    public Figure Along(float soft, params string[] chain) { var ix = chain.Select(c => Bones.IndexOf(c)).ToArray(); Bind = p => { for (int i = 1; i < ix.Length; i++) { float t = (Pivot[ix[i]].Y + soft - p.Y) / (2 * soft); if (t < 0) return (ix[i - 1], ix[i - 1], 0); if (t < 1) return (ix[i - 1], ix[i], t * t * (3 - 2 * t)); } return (ix[^1], ix[^1], 0); }; return this; }
    /// <summary>Any smooth surface: a point for u and v from 0 to 1.</summary>
    public Figure Surf(int mat, Func<float, float, Vector3> f, int nu, int nv, Func<Vector3, float, float, int>? pick = null)
    {
        int b = P.Count; const float e = .004f; for (int i = 0; i <= nv; i++) for (int j = 0; j <= nu; j++)
        {
            float u = j / (float)nu, v = i / (float)nv; var p = f(u, v); var du = f(MathF.Min(1, u + e), v) - f(MathF.Max(0, u - e), v); var dv = f(u, MathF.Min(1, v + e)) - f(u, MathF.Max(0, v - e)); var n = Vector3.Cross(du, dv); if (n.LengthSquared() < 1e-10f) { float v2 = v < .5f ? v + .03f : v - .03f; n = Vector3.Cross(f(MathF.Min(1, u + .02f), v2) - f(MathF.Max(0, u - .02f), v2), f(u, MathF.Min(1, v2 + e)) - f(u, MathF.Max(0, v2 - e))); }
            var (x, y, w) = Bind(p); P.Add(p); N.Add(n.LengthSquared() > 1e-14f ? Vector3.Normalize(n) : Vector3.UnitY); A.Add(x); B.Add(y); W.Add(w); Mat.Add(pick?.Invoke(p, u, v) ?? mat); Comp.Add(Comps); Lift.Add(Over);
        }
        for (int i = 0; i < nv; i++) for (int j = 0; j < nu; j++) { int q = b + i * (nu + 1) + j, r = q + nu + 1; Tri.AddRange([q, q + 1, r, q + 1, r + 1, r]); } Comps++; return this;
    }
    static float Cat(float a, float b, float c, float d, float t) => .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
    public static float Along(float[] a, float v) { if (a.Length == 1) return a[0]; float q = Math.Clamp(v, 0, 1) * (a.Length - 1); int i = Math.Min(a.Length - 2, (int)q); return Cat(a[Math.Max(0, i - 1)], a[i], a[i + 1], a[Math.Min(a.Length - 1, i + 2)], q - i); }
    static Vector3 Along(Vector3[] a, float v) => new(Along(a.Select(p => p.X).ToArray(), v), Along(a.Select(p => p.Y).ToArray(), v), Along(a.Select(p => p.Z).ToArray(), v));
    /// <summary>A form along a line: at each point its half width a and half depth b. Ends are rounded off unless `open`.</summary>
    public Figure Loft(int mat, Vector3[] line, float[] a, float[]? b = null, float sq = 2, bool open = false, int around = 28, int along = 0, float twist = 0, Vector3? side = null)
    {
        b ??= a; float len = 0; for (int i = 1; i < line.Length; i++) len += Vector3.Distance(line[i], line[i - 1]); float ra = MathF.Max(a[0], b[0]), rz = MathF.Max(a[^1], b[^1]), c0 = open ? 0 : .10f, c1 = open ? 1 : .90f; Vector3 T0 = Vector3.Normalize(line[1] - line[0]), T1 = Vector3.Normalize(line[^1] - line[^2]); var refer = side ?? (MathF.Abs(Vector3.Normalize(line[^1] - line[0]).X) > .8f ? Vector3.UnitZ : Vector3.UnitX);
        Vector3 F(float u, float v)
        {
            float t = open ? v : Math.Clamp((v - c0) / (c1 - c0), 0, 1), k = 1; Vector3 off = default; if (!open && v < c0) { float q = 1 - v / c0; k = MathF.Sqrt(MathF.Max(0, 1 - q * q)); off = -T0 * q * ra * .75f; } else if (!open && v > c1) { float q = (v - c1) / (1 - c1); k = MathF.Sqrt(MathF.Max(0, 1 - q * q)); off = T1 * q * rz * .75f; }
            var c = Along(line, t); var d = Along(line, MathF.Min(1, t + .02f)) - Along(line, MathF.Max(0, t - .02f)); d = Vector3.Normalize(d); var x = refer - d * Vector3.Dot(refer, d); x = Vector3.Normalize(x); var z = Vector3.Cross(x, d); float an = u * MathF.Tau + twist * t, ca = MathF.Cos(an), sa = MathF.Sin(an); if (sq != 2) { ca = MathF.Sign(ca) * MathF.Pow(MathF.Abs(ca), 2 / sq); sa = MathF.Sign(sa) * MathF.Pow(MathF.Abs(sa), 2 / sq); }
            return c + off + (x * ca * Along(a, t) + z * sa * Along(b, t)) * k;
        }
        return Surf(mat, F, around, along > 0 ? along : Math.Max(10, (int)(len / 1.6f) + (open ? 0 : 8)));
    }
    public Figure Ball(int mat, Vector3 c, float x, float y, float z, Matrix4x4? turn = null) => Surf(mat, (u, v) => { float p = v * MathF.PI, t = u * MathF.Tau; var d = new Vector3(MathF.Sin(p) * MathF.Cos(t) * x, MathF.Cos(p) * y, MathF.Sin(p) * MathF.Sin(t) * z); return c + (turn is null ? d : Vector3.Transform(d, turn.Value)); }, 28, 16);
    /// <summary>Cloth or plate round the body: rings of (height, half width, half depth, middle), between two angles in degrees (0 is the front, 90 the left). `fold` adds to the radius for an angle and a depth.</summary>
    public Figure Wrap(int mat, float a0, float a1, (float Y, float X, float Z, float C)[] s, Func<float, float, float>? fold = null, float cx = 0, float sq = 2.2f, Func<float, float, float>? hem = null, Func<Vector3, float, float, int>? pick = null)
    {
        float[] Y = [.. s.Select(q => q.Y)], X = [.. s.Select(q => q.X)], Z = [.. s.Select(q => q.Z)], C = [.. s.Select(q => q.C)];
        return Surf(mat, (u, v) => { float an = a0 + (a1 - a0) * u, r = an * MathF.PI / 180, w = fold?.Invoke(an, v) ?? 0, sa = MathF.Sin(r), ca = MathF.Cos(r); sa = MathF.Sign(sa) * MathF.Pow(MathF.Abs(sa), 2 / sq); ca = MathF.Sign(ca) * MathF.Pow(MathF.Abs(ca), 2 / sq); return new(cx + sa * (Along(X, v) + w), Along(Y, v) + (hem?.Invoke(an, v) ?? 0), Along(C, v) + ca * (Along(Z, v) + w)); }, Math.Max(6, (int)(MathF.Abs(a1 - a0) / 5)), Math.Max(6, (s.Length - 1) * 7), pick);
    }
    public Figure Strap(int mat, float wide, float thick, params Vector3[] line) => Loft(mat, line, [thick], [wide], 3, false, 14, line.Length * 6);
    // --- Motion ---
    static float S(float x) => MathF.Sin(x);
    static Matrix4x4 Turn(Vector3 r) => Matrix4x4.CreateRotationZ(r.Z) * Matrix4x4.CreateRotationX(r.X) * Matrix4x4.CreateRotationY(r.Y);
    public Matrix4x4[] Pose(string anim, int i, int n, int face)
    {
        var a = new Dictionary<string, Vector3>(Stand); if (ByFace.TryGetValue(face, out var by)) foreach (var (k, v) in by) a[k] = v; void Add(string k, float x, float y = 0, float z = 0) => a[k] = a.GetValueOrDefault(k) + new Vector3(x, y, z); void Set(string k, float x, float y = 0, float z = 0) => a[k] = new(x, y, z); float breath = 0;
        if (anim == "idle") { float t = i * MathF.Tau / n; breath = .5f + .5f * S(t); Add("chest", .012f * S(t)); foreach (var (k, q) in new[] { ("skirtL", 1f), ("skirtR", -1f) }) Add(k, .022f * S(t - 1.1f), 0, q * .012f * S(t - 1.4f)); Add("lamp", 0, 0, .05f * S(t - .7f)); Add("armL", .015f * S(t - .4f)); }
        if (anim == "walk")
        {
            float t = (i / (float)n + .25f) * MathF.Tau; Set("pelvis", .04f, -.09f * S(t), .03f * MathF.Cos(t)); Set("chest", .045f, .19f * S(t), -.02f * MathF.Cos(t)); Set("head", -.05f, -.10f * S(t));
            foreach (var (k, p) in new[] { ("L", t), ("R", t + MathF.PI) }) { float f = S(p), v = MathF.Cos(p); Set("thigh" + k, -.40f * f - .16f * MathF.Max(0, v), 0, k == "L" ? .02f : -.02f); Set("shin" + k, .08f + .86f * MathF.Max(0, v * .85f + .08f) + .20f * MathF.Max(0, -f)); Set("foot" + k, f > .4f ? -.24f : f < -.4f ? .46f : .04f); Set("skirt" + k, -.20f * f + .07f - .05f * MathF.Max(0, v), 0, 0); }
            var r = a.GetValueOrDefault("armR"); Set("armL", .44f * S(t) + .02f, 0, .10f); Set("foreL", -.26f - .26f * MathF.Max(0, -S(t))); Set("armR", r.X - .16f * S(t), r.Y, r.Z); Set("lamp", .10f * S(t - .7f), 0, .05f * S(2 * t)); Add("hair", .05f + .03f * S(2 * t - .8f)); Set("back", .10f + .04f * S(2 * t));
        }
        var o = new Matrix4x4[Bones.Count]; for (int j = 0; j < o.Length; j++) { var piv = Pivot[j]; var local = Matrix4x4.CreateTranslation(-piv) * Turn(a.GetValueOrDefault(Bones[j])) * Matrix4x4.CreateTranslation(piv); if (Bones[j] == "lamp") { var at = Vector3.Transform(piv, o[Up[j]]); o[j] = Matrix4x4.CreateTranslation(-piv) * Turn(a.GetValueOrDefault("lamp")) * Matrix4x4.CreateTranslation(at); } else o[j] = j == 0 ? Matrix4x4.Identity : local * o[Up[j]]; }
        int chest = Bones.IndexOf("chest"); for (int j = 0; j < o.Length; j++) { int k = j; while (k > 0 && k != chest) k = Up[k]; if (k == chest) o[j] *= Matrix4x4.CreateTranslation(0, breath * .9f, 0); }
        float low = 99; int fl = Bones.IndexOf("footL"), fr = Bones.IndexOf("footR"); for (int v = 0; v < P.Count; v++) if (B[v] == fl || B[v] == fr) low = MathF.Min(low, At(v, o).Y); for (int j = 0; j < o.Length; j++) o[j] *= Matrix4x4.CreateTranslation(0, -MathF.Round(low), 0); return o;
    }
    public Vector3 At(int v, Matrix4x4[] m) { var p = Vector3.Transform(P[v], m[A[v]]); return W[v] == 0 ? p : Vector3.Lerp(p, Vector3.Transform(P[v], m[B[v]]), W[v]); }
    public Vector3 NormalAt(int v, Matrix4x4[] m) { var p = Vector3.TransformNormal(N[v], m[A[v]]); return Vector3.Normalize(W[v] == 0 ? p : Vector3.Lerp(p, Vector3.TransformNormal(N[v], m[B[v]]), W[v])); }
}
