using System.Numerics;
namespace Kithlight.Core.Models;

public enum Anim { None, Body, Leg, Head, Tail, WingL, WingR, Orbit, Wave, Hover, /*people: hanging things, a fixed turn, and one habit each*/ Swing, Turn, Tap, Lookout, Reach, Tug, Nod,
    /*bodies with real joints, see "Joints" in docs/LOOK.md*/ Spine, Chest, Neck, Skull, Jaw, Lid, Ear, Feeler, Hip, Knee, Foot, Toe, Arm, Elbow, Hand, WingA, WingB, WingC, Case, Link, Hang, Coil, Fin }
public struct Part { public int Parent; public Vector3 Pivot; public Anim Anim; public float Amp, Phase; /// <summary>What a lid, jaw or wing case turns about. Left at zero it is the line from side to side.</summary>
    public Vector3 Axis; }
public struct Vtx { public Vector3 P, N, C; public float Glow, Bias; public int Part; }
public sealed class KithMesh { public required Vtx[] V; public required ushort[] I; public required Part[] Parts; public float Height; public float Hover; /// <summary>From the ground to its top. What was sculpted in the air has that in its height already.</summary>
    public float Tall => Skin is null ? Height + Hover : Height; /// <summary>How high the face is, for a portrait of somebody tall. 0 shows all of them.</summary>
    public float Face; /// <summary>A thing that never moves, not even to breathe.</summary>
    public bool Still; /// <summary>The same body in one piece, sculpted and bending at its joints. Null for models made of stiff parts.</summary>
    public KithSkin? Skin; /// <summary>What each part is called, where it has a name.</summary>
    public string[] Names = []; }

/// <summary>Sculpts models out of simple rounded and faceted shapes. Feet at y=0, facing +Z, sizes in yalms.</summary>
public sealed class MeshBuilder
{
    readonly List<Vtx> v = new(); readonly List<ushort> ix = new(); readonly List<Part> parts = new() { new Part { Parent = -1 } }; int cur;
    public float Hover;
    /// <summary>Nudges the next shapes towards the viewer when sorting, so details sit on top of what they decorate.</summary>
    public float Bias; public float Cap = .7f;
    public static Vector3 V(float x, float y, float z) => new(x, y, z);
    public static Vector3 Rgb(uint h) => new((h >> 16 & 255) / 255f, (h >> 8 & 255) / 255f, (h & 255) / 255f);
    public static Quaternion Rot(float x, float y = 0, float z = 0) => Quaternion.CreateFromYawPitchRoll(y * MathF.PI / 180, x * MathF.PI / 180, z * MathF.PI / 180);
    /// <summary>Starts a new moving part; everything added next belongs to it.</summary>
    public int Part(int parent, Vector3 pivot, Anim a, float amp = 1, float phase = 0) { parts.Add(new Part { Parent = parent, Pivot = pivot, Anim = a, Amp = amp, Phase = phase }); return cur = parts.Count - 1; }
    public void Use(int part) => cur = part;
    int Add(Vector3 p, Vector3 n, Vector3 c, float g) { v.Add(new Vtx { P = p, N = n.LengthSquared() > 1e-9f ? Vector3.Normalize(n) : Vector3.UnitY, C = c, Glow = g, Bias = Bias, Part = cur }); return v.Count - 1; }
    void Tri(int a, int b, int c)
    {
        // Orient every face to match its normals, so shapes can never be inside out.
        var n = Vector3.Cross(v[b].P - v[a].P, v[c].P - v[a].P); if (n.LengthSquared() < 1e-14f) return;
        if (Vector3.Dot(n, v[a].N + v[b].N + v[c].N) < 0) (b, c) = (c, b); ix.Add((ushort)a); ix.Add((ushort)b); ix.Add((ushort)c);
    }
    public MeshBuilder Ball(Vector3 c, Vector3 r, uint top, uint? bottom = null, Quaternion? rot = null, float glow = 0, int seg = 10, int ring = 7)
    {
        var q = rot ?? Quaternion.Identity; var ct = Rgb(top); var cb = Rgb(bottom ?? top); int b = v.Count;
        for (int i = 0; i <= ring; i++) for (int j = 0; j < seg; j++)
        {
            float a = MathF.PI * i / ring, t = MathF.Tau * j / seg; var d = V(MathF.Sin(a) * MathF.Cos(t), MathF.Cos(a), MathF.Sin(a) * MathF.Sin(t));
            Add(c + Vector3.Transform(d * r, q), Vector3.Transform(d / r, q), Vector3.Lerp(cb, ct, Math.Clamp(d.Y * 1.6f + .5f, 0, 1)), glow);
        }
        for (int i = 0; i < ring; i++) for (int j = 0; j < seg; j++) { int p = b + i * seg + j, n = b + i * seg + (j + 1) % seg; Tri(p, n, p + seg); Tri(n, n + seg, p + seg); }
        return this;
    }
    public MeshBuilder Ball(Vector3 c, float r, uint top, uint? bottom = null, float glow = 0, int seg = 10, int ring = 7) => Ball(c, new Vector3(r), top, bottom, null, glow, seg, ring);
    /// <summary>Rounded limb between two points, with its own radius and colour at each end.</summary>
    public MeshBuilder Limb(Vector3 a, Vector3 z, float ra, float rz, uint ca, uint? cz = null, float glow = 0, int seg = 7)
    {
        var d = z - a; float len = d.Length(); if (len < 1e-5f) return this; d /= len; var u = Vector3.Normalize(Vector3.Cross(d, MathF.Abs(d.Y) > .9f ? Vector3.UnitX : Vector3.UnitY)); var w = Vector3.Cross(d, u);
        var c0 = Rgb(ca); var c1 = Rgb(cz ?? ca); int b = v.Count; float slope = (ra - rz) / len;
        for (int k = 0; k < 2; k++) for (int j = 0; j < seg; j++) { float t = MathF.Tau * j / seg; var n = u * MathF.Cos(t) + w * MathF.Sin(t); Add((k == 0 ? a : z) + n * (k == 0 ? ra : rz), n + d * slope, k == 0 ? c0 : c1, glow); }
        int ea = Add(a - d * ra * Cap, -d, c0, glow), ez = Add(z + d * rz * Cap, d, c1, glow);
        for (int j = 0; j < seg; j++) { int n = (j + 1) % seg; Tri(b + j, b + n, b + seg + j); Tri(b + n, b + seg + n, b + seg + j); Tri(b + n, b + j, ea); Tri(b + seg + j, b + seg + n, ez); }
        return this;
    }
    /// <summary>Limb through several points.</summary>
    public MeshBuilder Tube(ReadOnlySpan<Vector3> p, float r0, float r1, uint c0, uint c1, float glow = 0, int seg = 7)
    {
        int n = p.Length, b = v.Count; var ca = Rgb(c0); var cb = Rgb(c1); Vector3 u = default;
        for (int i = 0; i < n; i++)
        {
            var d = Vector3.Normalize(p[Math.Min(n - 1, i + 1)] - p[Math.Max(0, i - 1)]); u = i == 0 ? Vector3.Cross(d, MathF.Abs(d.Y) > .9f ? Vector3.UnitX : Vector3.UnitY) : u - d * Vector3.Dot(u, d); u = Vector3.Normalize(u); var w = Vector3.Cross(d, u);
            float t = i / (float)(n - 1), r = r0 + (r1 - r0) * t; for (int j = 0; j < seg; j++) { float a = MathF.Tau * j / seg; var nn = u * MathF.Cos(a) + w * MathF.Sin(a); Add(p[i] + nn * r, nn, Vector3.Lerp(ca, cb, t), glow); }
        }
        for (int i = 0; i < n - 1; i++) for (int j = 0; j < seg; j++) { int k = (j + 1) % seg, o = b + i * seg; Tri(o + j, o + k, o + seg + j); Tri(o + k, o + seg + k, o + seg + j); }
        var d0 = Vector3.Normalize(p[0] - p[1]); var d1 = Vector3.Normalize(p[n - 1] - p[n - 2]); int e0 = Add(p[0] + d0 * r0 * .7f, d0, ca, glow), e1 = Add(p[n - 1] + d1 * r1 * .7f, d1, cb, glow);
        for (int j = 0; j < seg; j++) { int k = (j + 1) % seg; Tri(b + j, b + k, e0); Tri(b + (n - 1) * seg + j, b + (n - 1) * seg + k, e1); }
        return this;
    }
    /// <summary>Faceted crystal from base to tip, widest near `belly` (0-1).</summary>
    public MeshBuilder Crystal(Vector3 a, Vector3 z, float w, uint c, uint? tip = null, float glow = 0, int sides = 5, float belly = .3f, float flat = 1)
    {
        var d = z - a; float len = d.Length(); d /= len; var u = Vector3.Normalize(Vector3.Cross(d, MathF.Abs(d.Y) > .9f ? Vector3.UnitX : Vector3.UnitY)); var s = Vector3.Cross(d, u); var m = a + d * len * belly; var c0 = Rgb(c); var c1 = Rgb(tip ?? c);
        for (int j = 0; j < sides; j++)
        {
            Vector3 P(int k) { float t = MathF.Tau * k / sides; return m + (u * MathF.Cos(t) + s * MathF.Sin(t) * flat) * w; }
            var p = P(j); var q = P(j + 1); var o = (p + q) * .5f - m;
            foreach (var (e, ec) in new[] { (z, c1), (a, c0) }) { var n = Vector3.Cross(q - p, e - p); if (Vector3.Dot(n, o) < 0) n = -n; Tri(Add(p, n, c0, glow), Add(q, n, c0, glow), Add(e, n, ec, glow)); }
        }
        return this;
    }
    /// <summary>Thin two-sided sheet: wings, leaves, fins. The outline is a fan around `hub`.</summary>
    public MeshBuilder Sheet(Vector3 hub, ReadOnlySpan<Vector3> rim, uint inner, uint outer, float glow = 0, bool closed = false)
    {
        for (int side = 0; side < 2; side++)
        {
            var n = Vector3.Normalize(Vector3.Cross(rim[1] - rim[0], hub - rim[0])); for (int i = 1; i < rim.Length - 1 && float.IsNaN(n.X); i++) n = Vector3.Normalize(Vector3.Cross(rim[i + 1] - rim[i], hub - rim[i]));
            if (side == 1) n = -n; int h = Add(hub + n * .004f, n, Rgb(inner), glow), b = v.Count; foreach (var r in rim) Add(r + n * .004f, n, Rgb(outer), glow);
            for (int i = 0; i < rim.Length - (closed ? 0 : 1); i++) { int p = b + i, q = b + (i + 1) % rim.Length; if (side == 0) { TriRaw(h, p, q, n); } else TriRaw(h, q, p, n); }
        }
        return this;
    }
    void TriRaw(int a, int b, int c, Vector3 n) { var g = Vector3.Cross(v[b].P - v[a].P, v[c].P - v[a].P); if (g.LengthSquared() < 1e-14f) return; if (Vector3.Dot(g, n) < 0) (b, c) = (c, b); ix.Add((ushort)a); ix.Add((ushort)b); ix.Add((ushort)c); }
    public MeshBuilder Leaf(Vector3 a, Vector3 z, Vector3 side, float w, uint c, uint tip, float glow = 0) { var d = z - a; return Sheet(a, [a + d * .3f - side * w, a + d * .68f - side * w * .8f, z, a + d * .68f + side * w * .8f, a + d * .3f + side * w], c, tip, glow); }
    public MeshBuilder Ring(Vector3 c, float R, float r, uint col, Quaternion? rot = null, float glow = 0, int seg = 20, int tube = 5)
    {
        var q = rot ?? Quaternion.Identity; var cc = Rgb(col); int b = v.Count;
        for (int i = 0; i < seg; i++) for (int j = 0; j < tube; j++) { float t = MathF.Tau * i / seg, a = MathF.Tau * j / tube; var o = V(MathF.Cos(t), 0, MathF.Sin(t)); var n = o * MathF.Cos(a) + Vector3.UnitY * MathF.Sin(a); Add(c + Vector3.Transform(o * R + n * r, q), Vector3.Transform(n, q), cc, glow); }
        for (int i = 0; i < seg; i++) for (int j = 0; j < tube; j++) { int k = (j + 1) % tube, n = (i + 1) % seg; Tri(b + i * tube + j, b + i * tube + k, b + n * tube + j); Tri(b + i * tube + k, b + n * tube + k, b + n * tube + j); }
        return this;
    }
    /// <summary>Glossy eye looking along `look`, with an iris and a highlight.</summary>
    public MeshBuilder Eye(Vector3 c, float r, Vector3 look, uint iris, float tall = 1.2f, float glow = .15f)
    {
        look = Vector3.Normalize(look); var q = Quaternion.CreateFromYawPitchRoll(MathF.Atan2(look.X, look.Z), -MathF.Asin(look.Y), 0); var up = Vector3.Transform(Vector3.UnitY, q); float was = Bias;
        Bias = was + r * .6f; Ball(c, V(r, r * tall, r * .45f), 0x17131F, null, q, 0, 9, 6); Bias = was + r * 1.4f; Ball(c + look * r * .22f - up * r * tall * .3f, V(r * .66f, r * tall * .55f, r * .32f), iris, null, q, glow, 8, 4);
        Bias = was + r * 2.2f; Ball(c + look * r * .42f + up * r * tall * .4f + Vector3.Transform(Vector3.UnitX, q) * r * .28f, r * .26f, 0xFFFFFF, null, 1, 6, 4); Bias = was; return this;
    }
    /// <summary>A folded shell turned around an upright axis, flat on every face. Give the outline from the bottom up; `pleat` pulls every other corner in.</summary>
    public MeshBuilder Lathe(ReadOnlySpan<(float Y, float R, uint C, float Glow)> p, int sides, float pleat = 0, float turn = 0, Vector3 at = default)
    {
        for (int i = 0; i < p.Length - 1; i++) for (int j = 0; j < sides; j++)
        {
            var (l, h) = (p[i], p[i + 1]); Vector3 P(float y, float r, int k) { float t = MathF.Tau * (k % sides) / sides + turn; r *= k % sides % 2 == 1 ? 1 - pleat : 1; return at + V(MathF.Sin(t) * r, y, MathF.Cos(t) * r); }
            Vector3 a = P(l.Y, l.R, j), b = P(l.Y, l.R, j + 1), c = P(h.Y, h.R, j + 1), d = P(h.Y, h.R, j); float m = MathF.Tau * (j + .5f) / sides + turn; var n = Vector3.Cross(c - a, d - b); if (Vector3.Dot(n, V(MathF.Sin(m) * (h.Y - l.Y), l.R - h.R, MathF.Cos(m) * (h.Y - l.Y))) < 0) n = -n;
            int q = Add(a, n, Rgb(l.C), l.Glow), w = Add(b, n, Rgb(l.C), l.Glow), e = Add(c, n, Rgb(h.C), h.Glow), f = Add(d, n, Rgb(h.C), h.Glow); Tri(q, w, e); Tri(q, e, f);
        }
        return this;
    }
    /// <summary>A curved piece of cloth seen from both sides: `f` gives the point for u and v from 0 to 1, coloured from c0 to c1 along v.</summary>
    public MeshBuilder Cloth(Func<float, float, Vector3> f, int nu, int nv, uint c0, uint c1)
    {
        for (int side = -1; side < 2; side += 2)
        {
            int b = v.Count; for (int i = 0; i <= nv; i++) for (int j = 0; j <= nu; j++) { float x = j / (float)nu, y = i / (float)nv; var n = Vector3.Normalize(Vector3.Cross(f(x + .02f, y) - f(x - .02f, y), f(x, y + .02f) - f(x, y - .02f))) * side; Add(f(x, y) + n * .004f, n, Vector3.Lerp(Rgb(c0), Rgb(c1), y), 0); }
            for (int i = 0; i < nv; i++) for (int j = 0; j < nu; j++) { int p = b + i * (nu + 1) + j, q = p + nu + 1; Tri(p, p + 1, q); Tri(p + 1, q + 1, q); }
        }
        return this;
    }
    /// <summary>The highest point so far. Build(Top) keeps a sculpt at the size it was made.</summary>
    public float Top => v.Max(x => x.P.Y);
    public static void Sides(Action<float> f) { f(-1); f(1); }
    public KithMesh Build(float height)
    {
        // Scale the finished sculpt to the species' height.
        float lo = float.MaxValue, hi = float.MinValue; foreach (var x in v) { lo = MathF.Min(lo, x.P.Y); hi = MathF.Max(hi, x.P.Y); } float s = height / (hi - Math.Min(lo, 0)); float dy = Hover > 0 ? 0 : -lo;
        var arr = v.ToArray(); for (int i = 0; i < arr.Length; i++) { arr[i].P = (arr[i].P + V(0, dy, 0)) * s; arr[i].Bias *= s; } var pa = parts.ToArray(); for (int i = 0; i < pa.Length; i++) pa[i].Pivot = (pa[i].Pivot + V(0, dy, 0)) * s;
        if (arr.Length > 60000) throw new InvalidOperationException("Model too detailed"); return new KithMesh { V = arr, I = ix.ToArray(), Parts = pa, Height = height, Hover = Hover * s };
    }
}
