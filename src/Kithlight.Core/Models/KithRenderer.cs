using System.Numerics;
namespace Kithlight.Core.Models;

public struct KithPose { public float Time, WalkSpeed, Attack, Hurt, Faint, Seed; }
public struct RenderView { public Matrix4x4 ViewProj; public Vector3 CameraPos; public Vector2 Origin, Size; }
public struct RenderStyle { public Vector3 LightDir, LightColor, Ambient; public float Alpha, Flash; public Vector3 FlashColor; public bool Prismatic, Elder, HasMask; public Vector3 MaskFoot; public float MaskRadius, MaskHeight; }
public sealed class MeshFrame { public Vector2[] Pos = []; public uint[] Color = []; public int VertexCount; public ushort[] Indices = []; public int IndexCount; public Vector2 Min, Max; public bool Visible; internal Vector3[] W = [], N = []; internal float[] Depth = [], Key = []; internal int[] Order = []; internal Matrix4x4[] M = []; }

/// <summary>Poses a model, lights it and turns it into sorted 2D triangles.</summary>
public static class KithRenderer
{
    static Matrix4x4 About(Vector3 p, Matrix4x4 r) => Matrix4x4.CreateTranslation(-p) * r * Matrix4x4.CreateTranslation(p);
    static float S(float x) => MathF.Sin(x);
    public static bool Build(KithMesh m, in KithPose p, in Matrix4x4 world, in RenderView v, in RenderStyle s, MeshFrame o)
    {
        int n = m.V.Length; o.Visible = false; o.VertexCount = o.IndexCount = 0;
        if (o.W.Length < n) { o.W = new Vector3[n]; o.N = new Vector3[n]; o.Depth = new float[n]; o.Pos = new Vector2[n * 2]; o.Color = new uint[n * 2]; }
        int tris = m.I.Length / 3; if (o.Key.Length < tris) { o.Key = new float[tris]; o.Order = new int[tris]; o.Indices = new ushort[m.I.Length * 2]; }
        if (o.M.Length < m.Parts.Length) o.M = new Matrix4x4[m.Parts.Length];
        float t = p.Time + p.Seed * 7.3f, walk = Math.Clamp(p.WalkSpeed / 4f, 0, 1), stride = t * (5 + 6 * walk), h = m.Height;
        // Whole body: hover, hop, lunge, recoil, topple
        float bob = m.Hover > 0 ? S(t * 1.7f) * .04f * h + .02f * h : MathF.Abs(S(stride)) * .035f * h * walk, lunge = S(p.Attack * MathF.PI);
        var root = Matrix4x4.CreateScale(1 + .012f * S(t * 2.2f), 1 - .012f * S(t * 2.2f) + p.Hurt * -.10f, 1 + .012f * S(t * 2.2f)) * Matrix4x4.CreateRotationX(lunge * .22f - p.Hurt * .20f) * Matrix4x4.CreateRotationZ(p.Faint * 1.35f + p.Hurt * S(t * 55) * .06f)
            * Matrix4x4.CreateTranslation(0, bob * (1 - p.Faint) + p.Faint * .10f * h - (m.Hover > 0 ? p.Faint * m.Hover : 0), lunge * .75f * MathF.Max(h, .8f) - p.Hurt * .15f * h);
        for (int i = 0; i < m.Parts.Length; i++)
        {
            var a = m.Parts[i]; float w = a.Amp, ph = a.Phase; var r = a.Anim switch
            {
                Anim.Leg => Matrix4x4.CreateRotationX(S(stride + ph) * .55f * walk * w),
                Anim.Head => Matrix4x4.CreateRotationX(S(t * 1.3f + ph) * .05f * w - lunge * .15f) * Matrix4x4.CreateRotationY(S(t * .7f + ph) * .16f * w),
                Anim.Tail => Matrix4x4.CreateRotationY(S(t * (2.2f + 3 * walk) + ph) * .28f * w) * Matrix4x4.CreateRotationX(S(t * 1.6f + ph) * .08f * w),
                Anim.WingL => Matrix4x4.CreateRotationZ(-(S(t * (3 + 7 * MathF.Max(walk, lunge)) + ph) * .38f + .1f) * w), Anim.WingR => Matrix4x4.CreateRotationZ((S(t * (3 + 7 * MathF.Max(walk, lunge)) + ph) * .38f + .1f) * w),
                Anim.Orbit => Matrix4x4.CreateRotationY(t * w + ph), Anim.Wave => Matrix4x4.CreateRotationY(S(t * 2.4f - ph) * .16f * w) * Matrix4x4.CreateRotationX(S(t * 1.9f - ph) * .07f * w),
                Anim.Hover => Matrix4x4.CreateTranslation(0, S(t * 1.8f + ph) * .035f * h * w, 0), Anim.Body => Matrix4x4.CreateRotationX(S(t * 1.5f + ph) * .025f * w), _ => Matrix4x4.Identity,
            };
            var local = About(a.Pivot, r); o.M[i] = i == 0 ? root * world : local * o.M[Math.Max(0, a.Parent)];
        }
        // Lighting and projection
        var L = Vector3.Normalize(s.LightDir); float scale = 1; int inFront = 0; Vector2 mn = new(float.MaxValue), mx = new(float.MinValue); byte alpha = (byte)(Math.Clamp(s.Alpha, 0, 1) * 255);
        float dist = Vector3.Distance(v.CameraPos, world.Translation + new Vector3(0, h * .5f, 0)), outline = Math.Clamp(dist * .0021f, .004f, .03f) * scale;
        for (int i = 0; i < n; i++)
        {
            ref var x = ref m.V[i]; var W = Vector3.Transform(x.P, o.M[x.Part]); var N = Vector3.Normalize(Vector3.TransformNormal(x.N, o.M[x.Part])); o.W[i] = W; o.N[i] = N;
            var c = Vector4.Transform(new Vector4(W, 1), v.ViewProj); o.Depth[i] = c.W; if (c.W > .05f) { inFront++; var q = Screen(c, v); o.Pos[i + n] = q; mn = Vector2.Min(mn, q); mx = Vector2.Max(mx, q); }
            var c2 = Vector4.Transform(new Vector4(W + N * outline, 1), v.ViewProj); if (c2.W > .05f) o.Pos[i] = Screen(c2, v);
            var toCam = Vector3.Normalize(v.CameraPos - W); float d = Vector3.Dot(N, L), lit = Smooth(-.12f, .30f, d), rim = MathF.Pow(1 - MathF.Max(0, Vector3.Dot(N, toCam)), 3) * .30f * (0.4f + .6f * lit); var b = x.C;
            if (s.Prismatic) b = Shift(b); if (s.Elder) { float g = Vector3.Dot(b, new(.3f, .59f, .11f)); b = Vector3.Lerp(b, new Vector3(1.05f, .86f, .48f) * (g * .8f + .22f), .38f); }
            float sky = .82f + .18f * N.Y; var col = b * (s.Ambient * sky + s.LightColor * lit * .62f) + s.LightColor * rim * .55f; float glow = x.Glow; col = Vector3.Lerp(col, b * 1.12f, glow); if (glow > 0) col += b * glow * .08f * S(t * 3 + x.P.Y * 5);
            if (s.Elder) col += new Vector3(1, .8f, .4f) * rim * .6f; col = Vector3.Lerp(col, s.FlashColor == default ? Vector3.One : s.FlashColor, s.Flash); o.Color[i + n] = Pack(col, alpha); var e = b * .20f * (s.Ambient + s.LightColor * .4f); o.Color[i] = Pack(Vector3.Lerp(e, s.FlashColor == default ? Vector3.One : s.FlashColor, s.Flash), alpha);
        }
        if (inFront == 0 || mx.X < v.Origin.X || mx.Y < v.Origin.Y || mn.X > v.Origin.X + v.Size.X || mn.Y > v.Origin.Y + v.Size.Y) return false;
        // Outline: the slightly swollen back faces, drawn first
        int k = 0, kept = 0; var I = m.I;
        for (int f = 0; f < tris; f++)
        {
            int a = I[f * 3], b = I[f * 3 + 1], c = I[f * 3 + 2]; if (o.Depth[a] <= .06f || o.Depth[b] <= .06f || o.Depth[c] <= .06f) continue; bool masked = s.HasMask && Masked((o.W[a] + o.W[b] + o.W[c]) / 3, v.CameraPos, s); if (masked) continue;
            if (Area(o.Pos[a], o.Pos[b], o.Pos[c]) < 0) { o.Indices[k++] = (ushort)a; o.Indices[k++] = (ushort)b; o.Indices[k++] = (ushort)c; }
            if (Area(o.Pos[a + n], o.Pos[b + n], o.Pos[c + n]) > 0) { o.Key[kept] = m.V[a].Bias * 3 - (o.Depth[a] + o.Depth[b] + o.Depth[c]); o.Order[kept++] = f; }
        }
        Array.Sort(o.Key, o.Order, 0, kept);
        for (int j = 0; j < kept; j++) { int f = o.Order[j] * 3; o.Indices[k++] = (ushort)(I[f] + n); o.Indices[k++] = (ushort)(I[f + 1] + n); o.Indices[k++] = (ushort)(I[f + 2] + n); }
        o.VertexCount = n * 2; o.IndexCount = k; o.Min = mn - new Vector2(4); o.Max = mx + new Vector2(4); return o.Visible = k > 0;
    }
    static Vector2 Screen(Vector4 c, in RenderView v) => v.Origin + new Vector2(.5f * (c.X / c.W + 1), .5f * (1 - c.Y / c.W)) * v.Size;
    /// <summary>Positive when the face points at the viewer.</summary>
    static float Area(Vector2 a, Vector2 b, Vector2 c) => -((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X));
    static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    static uint Pack(Vector3 c, byte a) { c = Vector3.Clamp(c, Vector3.Zero, Vector3.One) * 255; return (uint)a << 24 | (uint)c.Z << 16 | (uint)c.Y << 8 | (uint)c.X; }
    static Vector3 Shift(Vector3 c) { float g = Vector3.Dot(c, new(.3f, .5f, .2f)); var q = new Vector3(c.Y * .35f + c.Z * .75f, c.X * .55f + c.Z * .45f, c.X * .75f + c.Y * .45f); return Vector3.Clamp(Vector3.Lerp(new(g), q, 1.35f) + new Vector3(.03f), Vector3.Zero, Vector3.One); }
    /// <summary>True when the player's body stands between the camera and this point.</summary>
    static bool Masked(Vector3 w, Vector3 cam, in RenderStyle s)
    {
        Vector2 c = new(cam.X, cam.Z), d = new Vector2(w.X, w.Z) - c, f = new Vector2(s.MaskFoot.X, s.MaskFoot.Z) - c; float l = d.LengthSquared(); if (l < 1e-4f) return false; float t = Vector2.Dot(f, d) / l; if (t <= 0 || t >= 1) return false;
        if ((f - d * t).LengthSquared() > s.MaskRadius * s.MaskRadius) return false; float y = cam.Y + (w.Y - cam.Y) * t; return y > s.MaskFoot.Y && y < s.MaskFoot.Y + s.MaskHeight;
    }
}
