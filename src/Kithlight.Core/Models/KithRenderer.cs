using System.Numerics;
namespace Kithlight.Core.Models;

/// <summary>What a body is doing. Stride, Swish and Flap are where its legs, tail and wings are in their cycles: whoever moves it adds to them every frame, because an angle made of a clock times a changing speed jumps. Left at 0 they come from the clock, which is right for a still picture or one that never changes pace.</summary>
public struct KithPose { public float Time, WalkSpeed, Attack, Hurt, Faint, Seed, Stride, Swish, Flap; /// <summary>The feet, springs and moods of a body with joints. Without one it is posed as a picture.</summary>
    public Motion? Body; }
public struct RenderView { public Matrix4x4 ViewProj; public Vector3 CameraPos; public Vector2 Origin, Size; }
public struct RenderStyle { public Vector3 LightDir, LightColor, Ambient; public float Alpha, Flash, /*glowing parts: 1 is nearly out, below 0 is brighter*/ Dim; public Vector3 FlashColor; public bool Prismatic, Elder; /// <summary>Limbs of nearby characters. Whatever stands behind them is left undrawn, so people appear in front.</summary>
    public IReadOnlyList<Limb>? Bodies; }
/// <summary>A rounded piece of somebody's body, in world space.</summary>
public readonly record struct Limb(Vector3 A, Vector3 B, float Ra, float Rb);
struct FlatLimb { public Vector2 A, B; public float Ra, Rb, Da, Db; }
public sealed class MeshFrame { public Vector2[] Pos = []; public uint[] Color = []; public int VertexCount; public ushort[] Indices = []; public int IndexCount; public Vector2 Min, Max; public bool Visible; internal Vector3[] W = [], N = []; internal float[] Depth = [], Key = []; internal int[] Order = []; internal Matrix4x4[] M = []; internal float[] Vis = []; internal FlatLimb[] Limbs = new FlatLimb[64]; internal int LimbCount; internal byte Alpha; internal int Rim; }

/// <summary>Poses a model, lights it and turns it into sorted 2D triangles.</summary>
public static class KithRenderer
{
    const int Extra = 9000;
    static Matrix4x4 About(Vector3 p, Matrix4x4 r) => Matrix4x4.CreateTranslation(-p) * r * Matrix4x4.CreateTranslation(p);
    static float S(float x) => MathF.Sin(x);
    /// <summary>The clock starts again after this long, so everything that swings by it has to fit in a whole number of times.</summary>
    public const float Hour = 3600;
    /// <summary>The nearest speed, in radians a second, that comes round exactly when the clock does.</summary>
    public static float Beat(float speed) => MathF.Round(speed * (Hour / MathF.Tau)) * (MathF.Tau / Hour);
    static readonly float B07 = Beat(.7f), B13 = Beat(1.3f), B15 = Beat(1.5f), B16 = Beat(1.6f), B17 = Beat(1.7f), B18 = Beat(1.8f), B19 = Beat(1.9f), B22 = Beat(2.2f), B24 = Beat(2.4f), B27 = Beat(2.7f), B70 = Beat(7), B110 = Beat(11);
    /// <summary>How fast a tail swings and wings beat, in radians a second, for somebody walking and lunging this much (0 to 1).</summary>
    public static float SwishRate(float walk) => 2.2f + 3 * walk; public static float FlapRate(float walk, float lunge) => 3 + 7 * MathF.Max(walk, lunge);
    /// <summary>Where every part of a posed model is, in world space. Shared by the painter and the real renderer, so both move alike.</summary>
    public static void Pose(KithMesh m, in KithPose p, in Matrix4x4 world, Span<Matrix4x4> into)
    {
        if (m.Still) { into[..m.Parts.Length].Fill(world); return; } if (Rig.Of_(m) is { Jointed: true } rig) { Joints.Pose(rig, m, p, world, into); return; }
        float t = p.Time + p.Seed * 7.3f, walk = Math.Clamp(p.WalkSpeed / 4f, 0, 1), stride = p.Stride != 0 ? p.Stride : t * (5 + 6 * walk), h = m.Height, swish = p.Swish != 0 ? p.Swish : t * SwishRate(walk);
        // Whole body: hover, hop, lunge, recoil, topple
        float bob = m.Hover > 0 ? S(t * B17) * .04f * h + .02f * h : MathF.Abs(S(stride)) * .035f * h * walk, lunge = S(p.Attack * MathF.PI), breath = .012f * S(t * B22), flap = .38f * S(p.Flap != 0 ? p.Flap : t * FlapRate(walk, lunge));
        var root = Matrix4x4.CreateScale(1 + breath, 1 - breath + p.Hurt * -.10f, 1 + breath) * Matrix4x4.CreateRotationX(lunge * .22f - p.Hurt * .20f) * Matrix4x4.CreateRotationZ(p.Faint * 1.35f + p.Hurt * S((1 - p.Hurt) * 17) * .06f)
            * Matrix4x4.CreateTranslation(0, bob * (1 - p.Faint) + p.Faint * .10f * h - (m.Hover > 0 ? p.Faint * m.Hover : 0), lunge * .75f * MathF.Max(h, .8f) - p.Hurt * .15f * h);
        for (int i = 0; i < m.Parts.Length; i++)
        {
            ref readonly var a = ref m.Parts[i]; var r = Turn(a, p, t, walk, lunge, stride, swish, flap, h);
            var local = About(a.Pivot, r); into[i] = i == 0 ? root * world : local * into[Math.Max(0, a.Parent)];
        }
    }
    /// <summary>One part of the older kind, on a body with joints: how it is turned, and how far it is moved.</summary>
    internal static Quaternion Old(in Part a, in KithPose p, float t, float walk, float h, float lunge, out Vector3 by) { var m = Turn(a, p, t, walk, lunge, p.Stride != 0 ? p.Stride : t * (5 + 6 * walk), p.Swish != 0 ? p.Swish : t * SwishRate(walk), S(p.Flap != 0 ? p.Flap : t * FlapRate(walk, lunge)) * .38f, h); by = m.Translation; m.Translation = default; return Quaternion.CreateFromRotationMatrix(m); }
    static Matrix4x4 Turn(in Part a, in KithPose p, float t, float walk, float lunge, float stride, float swish, float flap, float h)
    {
        float w = a.Amp, ph = a.Phase; return a.Anim switch
        {
            Anim.Leg => Matrix4x4.CreateRotationX(S(stride + ph) * .55f * walk * w),
            Anim.Head => Matrix4x4.CreateRotationX(S(t * B13 + ph) * .05f * w - lunge * .15f) * Matrix4x4.CreateRotationY(S(t * B07 + ph) * .16f * w),
            Anim.Tail => Matrix4x4.CreateRotationY(S(swish + ph) * .28f * w) * Matrix4x4.CreateRotationX(S(t * B16 + ph) * .08f * w),
            Anim.WingL => Matrix4x4.CreateRotationZ(-((ph == 0 ? flap : Flap(p, t, walk, lunge, ph)) + .1f) * w), Anim.WingR => Matrix4x4.CreateRotationZ(((ph == 0 ? flap : Flap(p, t, walk, lunge, ph)) + .1f) * w),
            Anim.Orbit => Matrix4x4.CreateRotationY(t * Beat(w) + ph), Anim.Wave => Matrix4x4.CreateRotationY(S(t * B24 - ph) * .16f * w) * Matrix4x4.CreateRotationX(S(t * B19 - ph) * .07f * w),
            Anim.Hover => Matrix4x4.CreateTranslation(0, S(t * B18 + ph) * .035f * h * w, 0), Anim.Body => Matrix4x4.CreateRotationX(S(t * B15 + ph) * .025f * w), 
            Anim.Swing => Matrix4x4.CreateRotationX(S(t * B27 + ph) * (.13f + .2f * walk) * w) * Matrix4x4.CreateRotationZ(S(t * B19 + ph) * .08f * w), Anim.Turn => Matrix4x4.CreateRotationY(w),
            // Habits: now and then, and never while walking
            Anim.Tap => Matrix4x4.CreateRotationX(-MathF.Max(0, S(t * B110)) * .34f * w * Habit(t, 7.2f, .4f, .2f, 2.6f, .2f) * (1 - walk)),
            Anim.Lookout => Matrix4x4.CreateRotationX(-.10f * w * Habit(t, 7.2f, 3.2f, .35f, 1.7f, .5f) * (1 - walk)) * Matrix4x4.CreateRotationY(.95f * w * Habit(t, 7.2f, 3.2f, .35f, 1.7f, .5f) * (1 - walk)),
            Anim.Reach => Matrix4x4.CreateRotationX(-w * Habit(t, 12, 2, 1.9f, 1.3f, 1.1f) * (1 - walk)),
            Anim.Tug => Matrix4x4.CreateRotationX(-w * Habit(t, 10, 1.5f, .5f, 1.5f, .6f) * (1 - .14f * MathF.Max(0, S(t * B70))) * (1 - walk)) * Matrix4x4.CreateRotationY(ph * Habit(t, 10, 1.5f, .5f, 1.5f, .6f) * (1 - walk)),
            Anim.Nod => Matrix4x4.CreateRotationX(w * Habit(t, 8, 1.5f, .45f, .35f, .7f) * (1 - walk)), _ => Matrix4x4.Identity,
        };
    }
    static float Flap(in KithPose p, float t, float walk, float lunge, float ph) => S((p.Flap != 0 ? p.Flap : t * FlapRate(walk, lunge)) + ph) * .38f;
    /// <summary>0 most of the time, and 1 for a while once every period. Hour has to be a multiple of it: it starts at `from`, rises, holds and falls.</summary>
    static float Habit(float t, float period, float from, float rise, float hold, float fall)
    {
        t = t % period - from; return Smooth(0, rise, t) * (1 - Smooth(rise + hold, rise + hold + fall, t));
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)] /* A long loop compiled in a hurry is compiled again while it runs, on the game's thread: 15 to 40 ms. So it is done thoroughly the first time, by Rehearsal. */
    public static bool Build(KithMesh m, in KithPose p, in Matrix4x4 world, in RenderView v, in RenderStyle s, MeshFrame o)
    {
        // A sculpted body bends here as it does on the graphics card: with its middle level when it is large, as in a portrait, and its last one otherwise.
        SkinVertex[]? skin = null; var I = m.I; if (m.Skin is { Levels: { Length: > 1 } lv }) { float cot = new Vector3(v.ViewProj.M12, v.ViewProj.M22, v.ViewProj.M32).Length(), tall = m.Height * world.M22 * cot * v.Size.Y * .5f / MathF.Max(.1f, Vector3.Distance(v.CameraPos, world.Translation)); var l = lv[tall > 170 ? Math.Min(1, lv.Length - 1) : lv.Length - 1]; skin = l.V; I = l.I; }
        int n = skin?.Length ?? m.V.Length; o.Visible = false; o.VertexCount = o.IndexCount = 0;
        if (o.W.Length < n) { o.W = new Vector3[n]; o.N = new Vector3[n]; o.Depth = new float[n * 2 + Extra]; o.Pos = new Vector2[n * 2 + Extra]; o.Color = new uint[n * 2 + Extra]; o.Vis = new float[n * 2 + Extra]; }
        int tris = I.Length / 3; if (o.Key.Length < tris) { o.Key = new float[tris]; o.Order = new int[tris]; o.Indices = new ushort[I.Length * 2 + Extra * 6]; }
        if (o.M.Length < m.Parts.Length) o.M = new Matrix4x4[m.Parts.Length];
        Pose(m, p, world, o.M); float t = p.Time + p.Seed * 7.3f, h = m.Height;
        // Lighting and projection
        var L = Vector3.Normalize(s.LightDir); float scale = 1; int inFront = 0; Vector2 mn = new(float.MaxValue), mx = new(float.MinValue); byte alpha = (byte)(Math.Clamp(s.Alpha, 0, 1) * 255);
        float dist = Vector3.Distance(v.CameraPos, world.Translation + new Vector3(0, h * .5f, 0)), outline = Math.Clamp(dist * .0021f, .004f, .03f) * scale;
        for (int i = 0; i < n; i++)
        {
            Vector3 W, N, paint; float shine, high; if (skin is null) { ref var x = ref m.V[i]; W = Vector3.Transform(x.P, o.M[x.Part]); N = Vector3.Normalize(Vector3.TransformNormal(x.N, o.M[x.Part])); paint = x.C; shine = x.Glow; high = x.P.Y; }
            else { ref var q = ref skin[i]; KithSkin.Bend(q, o.M, out W, out N); var k4 = KithSkin.Unpack(q.C); float open = (q.M >> 24) / 255f; paint = new Vector3(k4.X, k4.Y, k4.Z) * (.45f + .55f * open); shine = k4.W; high = q.P.Y; if ((q.M & 128) != 0 && Vector3.Dot(N, v.CameraPos - W) < 0) N = -N; if ((q.M & 127) == (uint)Stuff.Eye) Eyeball(q, ref paint, ref shine); }
            o.W[i] = W; o.N[i] = N;
            var c = Vector4.Transform(new Vector4(W, 1), v.ViewProj); o.Depth[i] = c.W; if (c.W > .05f) { inFront++; var q = Screen(c, v); o.Pos[i + n] = q; mn = Vector2.Min(mn, q); mx = Vector2.Max(mx, q); }
            if (skin is null) { var c2 = Vector4.Transform(new Vector4(W + N * outline, 1), v.ViewProj); if (c2.W > .05f) o.Pos[i] = Screen(c2, v); } else o.Pos[i] = o.Pos[i + n];
            var toCam = Vector3.Normalize(v.CameraPos - W); float d = Vector3.Dot(N, L), lit = Smooth(-.12f, .30f, d), edge = 1 - MathF.Max(0, Vector3.Dot(N, toCam)), rim = edge * edge * edge * .30f * (0.4f + .6f * lit); var b = paint;
            if (s.Prismatic) b = Shift(b); if (s.Elder) { float g = Vector3.Dot(b, new(.3f, .59f, .11f)); b = Vector3.Lerp(b, new Vector3(1.05f, .86f, .48f) * (g * .8f + .22f), .38f); }
            float sky = .82f + .18f * N.Y; var col = b * (s.Ambient * sky + s.LightColor * lit * .62f) + s.LightColor * rim * .55f; float glow = shine; if (s.Dim != 0) b *= 1 - s.Dim * .62f * glow; col = Vector3.Lerp(col, b * 1.12f, glow); if (glow > 0) col += b * glow * .08f * S(t * 3 + high * 5);
            if (s.Elder) col += new Vector3(1, .8f, .4f) * rim * .6f; col = Vector3.Lerp(col, s.FlashColor == default ? Vector3.One : s.FlashColor, s.Flash); o.Color[i + n] = Pack(col, alpha); var e = b * .20f * (s.Ambient + s.LightColor * .4f); o.Color[i] = Pack(Vector3.Lerp(e, s.FlashColor == default ? Vector3.One : s.FlashColor, s.Flash), alpha);
        }
        if (inFront == 0 || mx.X < v.Origin.X || mx.Y < v.Origin.Y || mn.X > v.Origin.X + v.Size.X || mn.Y > v.Origin.Y + v.Size.Y) return false;
        // Who is standing in front of this creature?
        o.LimbCount = 0; o.Alpha = alpha; float far = 0; for (int i = 0; i < n; i++) { far = MathF.Max(far, o.Depth[i]); o.Depth[i + n] = o.Depth[i]; }
        if (s.Bodies is not null) for (int i = 0; i < s.Bodies.Count && o.LimbCount < o.Limbs.Length; i++) if (Flatten(s.Bodies[i], v, out var fl) && MathF.Min(fl.Da, fl.Db) < far && MathF.Max(fl.A.X + fl.Ra, fl.B.X + fl.Rb) > mn.X - 6 && MathF.Min(fl.A.X - fl.Ra, fl.B.X - fl.Rb) < mx.X + 6 && MathF.Max(fl.A.Y + fl.Ra, fl.B.Y + fl.Rb) > mn.Y - 6 && MathF.Min(fl.A.Y - fl.Ra, fl.B.Y - fl.Rb) < mx.Y + 6) o.Limbs[o.LimbCount++] = fl;
        bool mask = o.LimbCount > 0; o.VertexCount = n * 2; if (mask) for (int i = 0; i < n * 2; i++) { float vis = o.Vis[i] = o.Depth[i] > .06f ? Seen(o, o.Pos[i], o.Depth[i]) : 1; if (vis < 1) o.Color[i] = o.Color[i] & 0xFFFFFF | (uint)(alpha * vis) << 24; }
        // Outline: the slightly swollen back faces, drawn first
        int k = 0, kept = 0;
        for (int f = 0; f < tris; f++)
        {
            int a = I[f * 3], b = I[f * 3 + 1], c = I[f * 3 + 2]; if (o.Depth[a] <= .06f || o.Depth[b] <= .06f || o.Depth[c] <= .06f) continue;
            if (skin is null && Area(o.Pos[a], o.Pos[b], o.Pos[c]) < 0) Put(o, ref k, a, b, c, mask, 0);
            if (Area(o.Pos[a + n], o.Pos[b + n], o.Pos[c + n]) > 0 || skin is not null && (skin[a].M & 128) != 0) { o.Key[kept] = (skin is null ? m.V[a].Bias * 3 : 0) - (o.Depth[a] + o.Depth[b] + o.Depth[c]); o.Order[kept++] = f; }
        }
        Array.Sort(o.Key, o.Order, 0, kept);
        for (int j = 0; j < kept; j++) { int f = o.Order[j] * 3; Put(o, ref k, I[f] + n, I[f + 1] + n, I[f + 2] + n, mask, 0); }
        o.IndexCount = k; o.Min = mn - new Vector2(4); o.Max = mx + new Vector2(4); return o.Visible = k > 0;
    }
    /// <summary>An eye without the shader that draws it: its pupil and iris, corner by corner.</summary>
    static void Eyeball(in SkinVertex q, ref Vector3 paint, ref float shine)
    {
        float x = q.N.A, y = KithSkin.UnpackS(q.T).W, big = (q.M >> 16 & 255) / 255f, r = MathF.Sqrt(x * x + y * y), at = (q.M >> 8 & 255) switch { 1 => MathF.Abs(x) * 2.4f + MathF.Abs(y) * .35f, 2 => MathF.Abs(y) * 2.4f + MathF.Abs(x) * .35f, 3 => 9, _ => r * 1.25f }; var c = KithSkin.Unpack(q.C); paint = new Vector3(c.X, c.Y, c.Z); if (r > big) { paint = new(.12f, .09f, .09f); shine = 0; } else if (at < big * .55f) { paint = new(.05f, .04f, .05f); shine = 0; }
    }
    /// <summary>A soft round shadow on the ground, also hidden behind whoever stands in front of it.</summary>
    public static bool BuildShadow(Vector3 centre, float radius, float alpha, in RenderView v, IReadOnlyList<Limb>? bodies, MeshFrame o)
    {
        const int N = 18; o.Visible = false; o.VertexCount = o.IndexCount = 0; if (o.Pos.Length < 3000) { o.Pos = new Vector2[3000]; o.Color = new uint[3000]; o.Vis = new float[3000]; o.Depth = new float[3000]; o.Indices = new ushort[18000]; }
        o.LimbCount = 0; o.Alpha = (byte)(Math.Clamp(alpha, 0, 1) * 255); Vector2 mn = new(float.MaxValue), mx = new(float.MinValue); float far = 0;
        for (int i = 0; i <= N * 2; i++) { float a = i * MathF.Tau / N, q = i == 0 ? 0 : i <= N ? radius * .62f : radius; var c = Vector4.Transform(new Vector4(centre.X + MathF.Cos(a) * q, centre.Y, centre.Z + MathF.Sin(a) * q, 1), v.ViewProj); if (c.W < .1f) return false; o.Pos[i] = Screen(c, v); o.Depth[i] = c.W; far = MathF.Max(far, c.W); mn = Vector2.Min(mn, o.Pos[i]); mx = Vector2.Max(mx, o.Pos[i]); }
        if (bodies is not null) for (int i = 0; i < bodies.Count && o.LimbCount < o.Limbs.Length; i++) if (Flatten(bodies[i], v, out var fl) && MathF.Min(fl.Da, fl.Db) < far && MathF.Max(fl.A.X + fl.Ra, fl.B.X + fl.Rb) > mn.X && MathF.Min(fl.A.X - fl.Ra, fl.B.X - fl.Rb) < mx.X && MathF.Max(fl.A.Y + fl.Ra, fl.B.Y + fl.Rb) > mn.Y && MathF.Min(fl.A.Y - fl.Ra, fl.B.Y - fl.Rb) < mx.Y) o.Limbs[o.LimbCount++] = fl;
        for (int i = 0; i <= N * 2; i++) { o.Vis[i] = Seen(o, o.Pos[i], o.Depth[i]); o.Color[i] = (uint)(o.Alpha * o.Vis[i]) << 24; } int k = 0; bool mask = o.LimbCount > 0; o.VertexCount = N * 2 + 1;
        for (int i = 0; i < N; i++) { int a = 1 + i, b = 1 + (i + 1) % N; Put(o, ref k, 0, a, b, mask, 0); } for (int i = N * 2 + 1 - N; i <= N * 2; i++) o.Color[i] = 0; o.Rim = N + 1; for (int i = 0; i < N; i++) { int a = 1 + i, b = 1 + (i + 1) % N; Put(o, ref k, a, a + N, b, mask, 0); Put(o, ref k, b, a + N, b + N, mask, 0); } o.Rim = 0;
        o.IndexCount = k; o.Min = mn; o.Max = mx; return o.Visible = k > 0;
    }
    static bool Flatten(in Limb l, in RenderView v, out FlatLimb f)
    {
        f = default; var a = Vector4.Transform(new Vector4(l.A, 1), v.ViewProj); var b = Vector4.Transform(new Vector4(l.B, 1), v.ViewProj); if (a.W < .1f || b.W < .1f) return false; f.A = Screen(a, v); f.B = Screen(b, v); f.Da = a.W; f.Db = b.W;
        var side = Vector3.Cross(l.A - v.CameraPos, Vector3.UnitY); if (side.LengthSquared() < 1e-6f) side = Vector3.UnitX; side = Vector3.Normalize(side); float R(Vector3 p, float r, Vector2 c, in RenderView w) { var q = Vector4.Transform(new Vector4(p + side * r, 1), w.ViewProj); return Vector2.Distance(Screen(q, w), c); } f.Ra = R(l.A, l.Ra, f.A, v); f.Rb = R(l.B, l.Rb, f.B, v); return true;
    }
    /// <summary>1 when a point is in plain view, 0 when a limb covers it, with a thin soft edge between.</summary>
    static float Seen(MeshFrame o, Vector2 p, float depth)
    {
        float vis = 1; for (int i = 0; i < o.LimbCount; i++)
        {
            ref var l = ref o.Limbs[i]; var d = l.B - l.A; float q = d.LengthSquared(), t = q < 1e-3f ? 0 : Math.Clamp(Vector2.Dot(p - l.A, d) / q, 0, 1); if (depth < l.Da + (l.Db - l.Da) * t) continue; float gap = Vector2.Distance(p, l.A + d * t) - (l.Ra + (l.Rb - l.Ra) * t); vis = MathF.Min(vis, Math.Clamp(gap / 2.5f + .5f, 0, 1)); if (vis <= 0) return 0;
        }
        return vis;
    }
    /// <summary>Adds a triangle, cutting it finer where somebody's outline crosses it.</summary>
    static void Put(MeshFrame o, ref int k, int a, int b, int c, bool mask, int level)
    {
        if (k + 3 > o.Indices.Length) return; if (mask)
        {
            Vector2 pa = o.Pos[a], pb = o.Pos[b], pc = o.Pos[c], ab = (pa + pb) / 2, bc = (pb + pc) / 2, ca = (pc + pa) / 2; float dab = (o.Depth[a] + o.Depth[b]) / 2, dbc = (o.Depth[b] + o.Depth[c]) / 2, dca = (o.Depth[c] + o.Depth[a]) / 2, va = o.Vis[a], vb = o.Vis[b], vc = o.Vis[c], x = Seen(o, ab, dab), y = Seen(o, bc, dbc), z = Seen(o, ca, dca); float lo = MathF.Min(MathF.Min(MathF.Min(va, vb), MathF.Min(vc, x)), MathF.Min(y, z)), hi = MathF.Max(MathF.Max(MathF.Max(va, vb), MathF.Max(vc, x)), MathF.Max(y, z)); if (hi <= 0) return;
            float size = MathF.Max(Vector2.DistanceSquared(pa, pb), MathF.Max(Vector2.DistanceSquared(pb, pc), Vector2.DistanceSquared(pc, pa)));
            if (lo < 1 && size > 9 && level < 6 && o.VertexCount + 3 < o.Pos.Length)
            {
                int Mid(int i, int j, Vector2 p, float d, float vis) { int n = o.VertexCount++; o.Pos[n] = p; o.Depth[n] = d; o.Vis[n] = vis; uint p0 = o.Color[i], p1 = o.Color[j]; o.Color[n] = ((p0 & 0xFEFEFE) >> 1) + ((p1 & 0xFEFEFE) >> 1) | (o.Rim > 0 ? (uint)(((p0 >> 24) + (p1 >> 24)) / 2 * vis) : (uint)(o.Alpha * vis)) << 24; return n; }
                int m0 = Mid(a, b, ab, dab, x), m1 = Mid(b, c, bc, dbc, y), m2 = Mid(c, a, ca, dca, z); Put(o, ref k, a, m0, m2, true, level + 1); Put(o, ref k, m0, b, m1, true, level + 1); Put(o, ref k, m2, m1, c, true, level + 1); Put(o, ref k, m0, m1, m2, true, level + 1); return;
            }
        }
        o.Indices[k++] = (ushort)a; o.Indices[k++] = (ushort)b; o.Indices[k++] = (ushort)c;
    }
    static Vector2 Screen(Vector4 c, in RenderView v) => v.Origin + new Vector2(.5f * (c.X / c.W + 1), .5f * (1 - c.Y / c.W)) * v.Size;
    /// <summary>Positive when the face points at the viewer.</summary>
    static float Area(Vector2 a, Vector2 b, Vector2 c) => -((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X));
    static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    static uint Pack(Vector3 c, byte a) { c = Vector3.Clamp(c, Vector3.Zero, Vector3.One) * 255; return (uint)a << 24 | (uint)c.Z << 16 | (uint)c.Y << 8 | (uint)c.X; }
    static Vector3 Shift(Vector3 c) { float g = Vector3.Dot(c, new(.3f, .5f, .2f)); var q = new Vector3(c.Y * .35f + c.Z * .75f, c.X * .55f + c.Z * .45f, c.X * .75f + c.Y * .45f); return Vector3.Clamp(Vector3.Lerp(new(g), q, 1.35f) + new Vector3(.03f), Vector3.Zero, Vector3.One); }
}
