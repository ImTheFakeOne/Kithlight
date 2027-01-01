using System.Numerics;
namespace Kithlight.Sculpting;

/// <summary>Takes triangles away where they are missed least: edges are folded up in the order of how far that moves the surface.</summary>
static class Simplify
{
    struct Quad { public double A, B, C, D, E, F, G, H, I, J; public void Plane(Vector3 n, float d, double w) { A += w * n.X * n.X; B += w * n.X * n.Y; C += w * n.X * n.Z; D += w * n.X * d; E += w * n.Y * n.Y; F += w * n.Y * n.Z; G += w * n.Y * d; H += w * n.Z * n.Z; I += w * n.Z * d; J += w * d * d; } public static Quad operator +(Quad p, Quad q) => new() { A = p.A + q.A, B = p.B + q.B, C = p.C + q.C, D = p.D + q.D, E = p.E + q.E, F = p.F + q.F, G = p.G + q.G, H = p.H + q.H, I = p.I + q.I, J = p.J + q.J }; public readonly double At(Vector3 v) { double x = v.X, y = v.Y, z = v.Z; return A * x * x + 2 * B * x * y + 2 * C * x * z + 2 * D * x + E * y * y + 2 * F * y * z + 2 * G * y + H * z * z + 2 * I * z + J; } }
    public static (Vector3[], int[], int[], int[], float[]) Run(Vector3[] P, int[] I, int[] tag, int[] from, float[] keep, ref Vector4[] paint, int want, float size)
    {
        int nv = P.Length, nt = I.Length / 3; var p = (Vector3[])P.Clone(); var ix = (int[])I.Clone(); var q = new Quad[nv]; var k = (float[])keep.Clone(); var col = (Vector4[])paint.Clone(); float worth = size * size * 1.8e-4f; /* losing all of a colour is as bad as moving the surface by this much */ var at = new List<int>[nv]; for (int i = 0; i < nv; i++) at[i] = new(7); var normal = new Vector3[nt];
        for (int t = 0; t < nt; t++) { int a = ix[t * 3], b = ix[t * 3 + 1], c = ix[t * 3 + 2]; var n = Vector3.Cross(p[b] - p[a], p[c] - p[a]); float area = n.Length(); n = area > 1e-20f ? n / area : default; normal[t] = n; float d = -Vector3.Dot(n, p[a]); double w = area; for (int j = 0; j < 3; j++) { q[ix[t * 3 + j]].Plane(n, d, w); at[ix[t * 3 + j]].Add(t); } }
        // An open edge (the rim of a leaf) is held by a plane standing on it.
        var edges = new Dictionary<(int, int), int>(); for (int t = 0; t < nt; t++) for (int j = 0; j < 3; j++) { int a = ix[t * 3 + j], b = ix[t * 3 + (j + 1) % 3]; var e = a < b ? (a, b) : (b, a); edges[e] = edges.TryGetValue(e, out _) ? -1 : t; } var open = new bool[nv];
        foreach (var (e, t) in edges) if (t >= 0) { var d = p[e.Item2] - p[e.Item1]; var n = Vector3.Cross(d, normal[t]); float l = n.Length(); if (l < 1e-12f) continue; n /= l; double w = d.LengthSquared() * 3; q[e.Item1].Plane(n, -Vector3.Dot(n, p[e.Item1]), w); q[e.Item2].Plane(n, -Vector3.Dot(n, p[e.Item1]), w); open[e.Item1] = open[e.Item2] = true; }
        var heap = new PriorityQueue<(int A, int B, int Va, int Vb, Vector3 To), double>(); var ver = new int[nv]; var dead = new bool[nt]; int left = nt;
        void Push(int a, int b)
        {
            var s = q[a] + q[b]; Vector3 m = (p[a] + p[b]) / 2, best = m; double err = s.At(m); double ea = s.At(p[a]), eb = s.At(p[b]); if (open[a] && !open[b]) { best = p[a]; err = ea; } else if (open[b] && !open[a]) { best = p[b]; err = eb; } else
            {   // The place where all planes agree best, unless they don't say.
                double det = s.A * (s.E * s.H - s.F * s.F) - s.B * (s.B * s.H - s.F * s.C) + s.C * (s.B * s.F - s.E * s.C); if (Math.Abs(det) > 1e-9 * (s.A + s.E + s.H) * (s.A + s.E + s.H) * (s.A + s.E + s.H)) { var x = new Vector3((float)(-(s.D * (s.E * s.H - s.F * s.F) - s.B * (s.G * s.H - s.F * s.I) + s.C * (s.G * s.F - s.E * s.I)) / det), (float)(-(s.A * (s.G * s.H - s.I * s.F) - s.D * (s.B * s.H - s.F * s.C) + s.C * (s.B * s.I - s.G * s.C)) / det), (float)(-(s.A * (s.E * s.I - s.F * s.G) - s.B * (s.B * s.I - s.G * s.C) + s.D * (s.B * s.F - s.E * s.C)) / det)); if (Vector3.DistanceSquared(x, m) < Vector3.DistanceSquared(p[a], p[b]) * 1.5f) { best = x; err = s.At(x); } }
                if (ea < err) { err = ea; best = p[a]; } if (eb < err) { err = eb; best = p[b]; }
            }
            float len = Vector3.DistanceSquared(p[a], p[b]); heap.Enqueue((a, b, ver[a], ver[b], best), (Math.Max(err, 0) + Vector4.DistanceSquared(col[a], col[b]) * len * worth + len * len * 2e-4 + len * size * size * 1e-9) * Math.Max(k[a], k[b]));
        }
        foreach (var e in edges.Keys) Push(e.Item1, e.Item2); edges.Clear(); var ring = new HashSet<int>(); var ra = new HashSet<int>();
        bool Flips(int v, int other, Vector3 to) { foreach (int t in at[v]) { if (dead[t]) continue; int a = ix[t * 3], b = ix[t * 3 + 1], c = ix[t * 3 + 2]; if (a == other || b == other || c == other) continue; Vector3 A = a == v ? to : p[a], B = b == v ? to : p[b], C = c == v ? to : p[c]; var n = Vector3.Cross(B - A, C - A); var was = Vector3.Cross(p[b] - p[a], p[c] - p[a]); float l = n.Length(), w = was.Length(); if (l < 1e-12f) return w > 1e-9f; if (Vector3.Dot(n, was) < .25f * l * w) return true; float longest = MathF.Max((B - A).LengthSquared(), MathF.Max((C - B).LengthSquared(), (A - C).LengthSquared())); if (l < longest * .025f && l / longest < .5f * w / MathF.Max(MathF.Max((p[b] - p[a]).LengthSquared(), MathF.Max((p[c] - p[b]).LengthSquared(), (p[a] - p[c]).LengthSquared())), 1e-20f)) return true; } return false; }
        while (left > want && heap.TryDequeue(out var e, out _))
        {
            if (ver[e.A] != e.Va || ver[e.B] != e.Vb || ver[e.A] < 0 || ver[e.B] < 0) continue; int shared = 0; foreach (int t in at[e.A]) if (!dead[t] && (ix[t * 3] == e.B || ix[t * 3 + 1] == e.B || ix[t * 3 + 2] == e.B)) shared++; if (shared == 0) continue;
            // Two sides of a thin bridge must not grow together.
            ra.Clear(); foreach (int t in at[e.A]) if (!dead[t]) for (int j = 0; j < 3; j++) ra.Add(ix[t * 3 + j]); int both = 0; ring.Clear(); foreach (int t in at[e.B]) if (!dead[t]) for (int j = 0; j < 3; j++) { int v = ix[t * 3 + j]; if (v != e.A && v != e.B && ra.Contains(v) && ring.Add(v)) both++; } if (both != shared) continue; if (Flips(e.A, e.B, e.To) || Flips(e.B, e.A, e.To)) continue;
            if (Vector3.DistanceSquared(p[e.B], e.To) < Vector3.DistanceSquared(p[e.A], e.To)) { from[e.A] = from[e.B]; col[e.A] = col[e.B]; } p[e.A] = e.To; q[e.A] += q[e.B]; k[e.A] = MathF.Max(k[e.A], k[e.B]); open[e.A] |= open[e.B]; ver[e.A]++; ver[e.B] = -1;
            foreach (int t in at[e.B]) { if (dead[t]) continue; bool has = false; for (int j = 0; j < 3; j++) has |= ix[t * 3 + j] == e.A; if (has) { dead[t] = true; left--; continue; } for (int j = 0; j < 3; j++) if (ix[t * 3 + j] == e.B) ix[t * 3 + j] = e.A; at[e.A].Add(t); } at[e.B].Clear(); at[e.A].RemoveAll(t => dead[t]); ring.Clear(); foreach (int t in at[e.A]) for (int j = 0; j < 3; j++) if (ix[t * 3 + j] != e.A) ring.Add(ix[t * 3 + j]); foreach (int v in ring) Push(e.A, v);
        }
        var to = new int[nv]; Array.Fill(to, -1); var oP = new List<Vector3>(); var oI = new List<int>(); var oT = new List<int>(); var oF = new List<int>(); var oK = new List<float>(); var oC = new List<Vector4>(); for (int t = 0; t < nt; t++) if (!dead[t]) for (int j = 0; j < 3; j++) { int v = ix[t * 3 + j]; if (to[v] < 0) { to[v] = oP.Count; oP.Add(p[v]); oT.Add(tag[v]); oF.Add(from[v]); oK.Add(k[v]); oC.Add(col[v]); } oI.Add(to[v]); } paint = [.. oC]; return ([.. oP], [.. oI], [.. oT], [.. oF], [.. oK]);
    }
}
