using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>Something of ours standing in the FFXIV world.</summary>
public sealed class Actor
{
    public int Model; public Vector3 Pos, Home; public float Yaw, Speed, Scale = 1, Alpha = 1, Seed, Fade = 1; public bool Prismatic, Elder; public float Attack = -1, Hurt, Faint, Flash; public Vector3 FlashColor = Vector3.One; public bool Fainting, Hidden;
    public readonly MeshFrame Frame = new(); public float Sight = 1, SightTarget = 1; public double NextSight, NextGround; public float GroundY; public Vector3 Top => Pos + new Vector3(0, (KithModels.Get(Model).Height + KithModels.Get(Model).Hover) * Scale, 0); public Vector3 Mid => Vector3.Lerp(Pos, Top, .55f);
    public float Radius => KithModels.Get(Model).Height * Scale * .45f;
    public void Face(Vector3 p, float dt, float rate = 7) { var d = p - Pos; if (d.X * d.X + d.Z * d.Z < .01f) return; Yaw += Wrap(MathF.Atan2(d.X, d.Z) - Yaw) * MathF.Min(1, dt * rate); }
    public static float Wrap(float a) { a %= MathF.Tau; return a > MathF.PI ? a - MathF.Tau : a < -MathF.PI ? a + MathF.Tau : a; }
}
struct Spark { public Vector3 P, V; public float Life, Max, Size, Gravity; public uint Col; public int Kind; }
struct Floating { public Vector3 P; public string Text; public float Life; public uint Col; public float Size; }

/// <summary>Draws actors, shadows, sparks and floating numbers into the game view, and keeps feet on the real ground.</summary>
public sealed class Stage(IGameHost host)
{
    readonly List<Spark> sparks = new(); readonly List<Floating> floats = new(); readonly List<Actor> order = new(); public double Time; Random rng = new(3);

    public bool Project(Vector3 w, out Vector2 s)
    {
        var v = host.View; var c = Vector4.Transform(new Vector4(w, 1), v.ViewProj); s = default; if (c.W < .1f) return false; s = v.Origin + new Vector2(.5f * (c.X / c.W + 1), .5f * (1 - c.Y / c.W)) * v.Size; return true;
    }
    /// <summary>Moves an actor over the terrain; the ground is only looked up a few times a second.</summary>
    public void Move(Actor a, Vector3 to, float speed, float dt)
    {
        var d = to - a.Pos; d.Y = 0; float len = d.Length(); float step = MathF.Min(len, speed * dt); a.Speed += ((len > .05f ? step / MathF.Max(dt, .001f) : 0) - a.Speed) * MathF.Min(1, dt * 10); if (len > .001f) { a.Pos += d / len * step; if (len > .1f) a.Face(to, dt, 9); }
        Settle(a, dt);
    }
    public void Settle(Actor a, float dt)
    {
        if (Time >= a.NextGround) { a.NextGround = Time + (a.Speed > .2f ? .07 : .6); if (host.Ground(a.Pos + new Vector3(0, 1.6f, 0), 6, out var g)) a.GroundY = g.Y; else a.GroundY = a.Pos.Y; }
        a.Pos.Y += (a.GroundY - a.Pos.Y) * MathF.Min(1, dt * 14);
    }
    public bool Place(Actor a, float x, float z, float nearY) { foreach (var up in new[] { 3f, 12f, 30f }) if (host.Ground(new Vector3(x, nearY + up, z), up + 25, out var g) && MathF.Abs(g.Y - nearY) < 22) { a.Pos = a.Home = g; a.GroundY = g.Y; return true; } return false; }

    public void Burst(Vector3 p, uint col, int n, float speed, float size = .06f, float life = .7f, int kind = 0, float gravity = 3)
    { for (int i = 0; i < n && sparks.Count < 500; i++) { float a = rng.NextSingle() * MathF.Tau, u = rng.NextSingle() * 2 - 1, r = MathF.Sqrt(1 - u * u); sparks.Add(new Spark { P = p, V = new Vector3(r * MathF.Cos(a), u * .6f + .5f, r * MathF.Sin(a)) * speed * (.4f + rng.NextSingle() * .8f), Life = life * (.6f + rng.NextSingle() * .6f), Max = life, Size = size * (.6f + rng.NextSingle() * .8f), Col = col, Kind = kind, Gravity = gravity }); } }
    public void Trail(Vector3 p, uint col, float size, float life = .35f) { if (sparks.Count < 500) sparks.Add(new Spark { P = p + new Vector3(rng.NextSingle() - .5f, rng.NextSingle() - .5f, rng.NextSingle() - .5f) * .1f, Life = life, Max = life, Size = size, Col = col }); }
    public void Float(Vector3 p, string t, uint col, float size = 30) => floats.Add(new Floating { P = p, Text = t, Life = 1.3f, Col = col, Size = size });
    public void Clear() { sparks.Clear(); floats.Clear(); }

    RenderStyle Light()
    {
        // Follow Eorzea's sun so kith belong to the scene they stand in.
        float h = host.EorzeaHour, day = Math.Clamp(MathF.Sin((h - 5.5f) / 13f * MathF.PI) * 1.6f, 0, 1); if (h is < 5.5f or > 18.5f) day = 0; float dusk = MathF.Max(0, 1 - MathF.Abs(h - 18f) / 1.8f) + MathF.Max(0, 1 - MathF.Abs(h - 6f) / 1.5f); float ang = (h - 12) / 12 * MathF.PI;
        return new RenderStyle { LightDir = new Vector3(-MathF.Sin(ang) * .8f, .9f, .45f), LightColor = Vector3.Lerp(new(.46f, .52f, .74f), new(1f, .95f, .86f), day) + new Vector3(.16f, .02f, -.08f) * MathF.Min(1, dusk), Ambient = Vector3.Lerp(new(.40f, .43f, .58f), new(.60f, .62f, .70f), day), Alpha = 1 };
    }
    static float Ease(float t) => t * t * (3 - 2 * t);
    KithPose Pose(Actor a) => new() { Time = (float)(Time % 3600), WalkSpeed = a.Speed, Attack = a.Attack < 0 ? 0 : a.Attack, Hurt = a.Hurt, Faint = Ease(a.Faint), Seed = a.Seed };

    public void Tick(IEnumerable<Actor> actors, float dt)
    {
        Time += dt;
        foreach (var a in actors)
        {
            if (a.Attack >= 0) { a.Attack += dt * 2.6f; if (a.Attack >= 1) a.Attack = -1; } a.Hurt = MathF.Max(0, a.Hurt - dt * 3.2f); a.Flash = MathF.Max(0, a.Flash - dt * 4); a.Faint = Math.Clamp(a.Faint + (a.Fainting ? dt * 1.8f : -dt * 3), 0, 1);
            if (Time >= a.NextSight) { a.NextSight = Time + .12 + a.Seed % .05; var cam = host.View.CameraPos; int seen = 0; if (!host.Blocked(cam, a.Mid)) seen += 2; if (!host.Blocked(cam, a.Top - new Vector3(0, .1f, 0))) seen++; if (!host.Blocked(cam, a.Pos + new Vector3(0, .25f, 0))) seen++; a.SightTarget = seen / 4f; }
            a.Sight += (a.SightTarget - a.Sight) * MathF.Min(1, dt * 9); a.Fade += ((a.Hidden ? 0 : 1) - a.Fade) * MathF.Min(1, dt * 6);
        }
        for (int i = sparks.Count - 1; i >= 0; i--) { var s = sparks[i]; s.Life -= dt; if (s.Life <= 0) { sparks[i] = sparks[^1]; sparks.RemoveAt(sparks.Count - 1); continue; } s.V.Y -= s.Gravity * dt; s.V *= 1 - dt * 1.5f; s.P += s.V * dt; sparks[i] = s; }
        for (int i = floats.Count - 1; i >= 0; i--) { var f = floats[i]; f.Life -= dt; f.P.Y += dt * .7f; if (f.Life <= 0) floats.RemoveAt(i); else floats[i] = f; }
    }

    public void Draw(IEnumerable<Actor> actors)
    {
        var dl = ImGui.GetBackgroundDrawList(); dl.PushTextureID(ImGui.GetFontTexIdWhitePixel()); var v = host.View; var style = Light(); order.Clear(); foreach (var a in actors) if (a.Alpha * a.Fade * a.Sight > .02f && Vector3.DistanceSquared(a.Pos, v.CameraPos) < 90 * 90) order.Add(a); order.Sort((p, q) => Vector3.DistanceSquared(q.Pos, v.CameraPos).CompareTo(Vector3.DistanceSquared(p.Pos, v.CameraPos)));
        foreach (var a in order)
        {
            float dist = Vector3.Distance(a.Pos, v.CameraPos), alpha = a.Alpha * a.Fade * Ease(Math.Clamp(a.Sight * 1.25f, 0, 1)) * Math.Clamp((90 - dist) / 15, 0, 1); var m = KithModels.Get(a.Model);
            Shadow(dl, a, m.Height * a.Scale * .42f, alpha); var st = style; st.Alpha = alpha; st.Prismatic = a.Prismatic; st.Elder = a.Elder; st.Flash = a.Flash; st.FlashColor = a.FlashColor; if (!host.Mounted) { st.HasMask = true; st.MaskFoot = host.PlayerPos; st.MaskRadius = .27f; st.MaskHeight = host.PlayerHeight; }
            if (KithRenderer.Build(m, Pose(a), Matrix4x4.CreateScale(a.Scale) * Matrix4x4.CreateRotationY(a.Yaw) * Matrix4x4.CreateTranslation(a.Pos), v, st, a.Frame)) Emit(dl, a.Frame, host.ChatRect);
            if (a.Prismatic && rng.Next(14) == 0) Burst(a.Mid + new Vector3(rng.NextSingle() - .5f, rng.NextSingle() - .3f, rng.NextSingle() - .5f) * a.Radius * 2, 0xFFF3B0, 1, .2f, .05f, .8f, 1, 0); if (a.Elder && rng.Next(9) == 0) Burst(a.Pos + new Vector3((rng.NextSingle() - .5f) * a.Radius * 3, .2f, (rng.NextSingle() - .5f) * a.Radius * 3), 0xFFD27A, 1, .5f, .05f, 1.6f, 0, -1);
        }
        foreach (var s in sparks)
        {
            if (!Project(s.P, out var p) || !Project(s.P + new Vector3(0, s.Size, 0), out var q)) continue; float r = MathF.Min(40, Vector2.Distance(p, q)), al = Math.Clamp(s.Life / s.Max * 1.6f, 0, 1); if (r < .5f) continue;
            if (s.Kind == 1) { uint c = Ui.C(s.Col, al); dl.AddTriangleFilled(p + new Vector2(-r * .25f, 0), p + new Vector2(0, -r * 1.3f), p + new Vector2(r * .25f, 0), c); dl.AddTriangleFilled(p + new Vector2(-r * .25f, 0), p + new Vector2(r * .25f, 0), p + new Vector2(0, r * 1.3f), c); dl.AddTriangleFilled(p + new Vector2(0, -r * .25f), p + new Vector2(r * 1.3f, 0), p + new Vector2(0, r * .25f), c); dl.AddTriangleFilled(p + new Vector2(0, -r * .25f), p + new Vector2(0, r * .25f), p + new Vector2(-r * 1.3f, 0), c); }
            else { dl.AddCircleFilled(p, r * 1.9f, Ui.C(s.Col, al * .22f), 10); dl.AddCircleFilled(p, r, Ui.C(s.Col, al), 10); }
        }
        dl.PopTextureID();
    }
    void Shadow(ImDrawListPtr dl, Actor a, float r, float alpha)
    {
        const int N = 14; Span<Vector2> p = stackalloc Vector2[N]; float y = a.GroundY + .03f; for (int ring = 0; ring < 2; ring++) { float q = r * (ring == 0 ? 1 : .68f) * (1 - a.Faint * .3f); for (int i = 0; i < N; i++) if (!Project(new Vector3(a.Pos.X + MathF.Cos(i * MathF.Tau / N) * q, y, a.Pos.Z + MathF.Sin(i * MathF.Tau / N) * q), out p[i])) return; dl.AddConvexPolyFilled(ref p[0], N, Ui.C(0, alpha * .20f)); }
    }
    /// <summary>Hands a finished frame to ImGui, leaving `hole` (the chat window) clear.</summary>
    public static void Emit(ImDrawListPtr dl, MeshFrame f, Vector4 hole = default)
    {
        if (hole.Z > hole.X && f.Max.X > hole.X && f.Min.X < hole.Z && f.Max.Y > hole.Y && f.Min.Y < hole.W)
        {
            foreach (var (a, b) in new[] { (f.Min, new Vector2(f.Max.X, hole.Y)), (new Vector2(f.Min.X, hole.W), f.Max), (new Vector2(f.Min.X, hole.Y), new Vector2(hole.X, hole.W)), (new Vector2(hole.Z, hole.Y), new Vector2(f.Max.X, hole.W)) }) if (b.X > a.X && b.Y > a.Y) { dl.PushClipRect(a, b, true); Raw(dl, f); dl.PopClipRect(); }
        }
        else Raw(dl, f);
    }
    static void Raw(ImDrawListPtr dl, MeshFrame f)
    {
        dl.PushTextureID(ImGui.GetFontTexIdWhitePixel()); var uv = ImGui.GetFontTexUvWhitePixel(); dl.PrimReserve(f.IndexCount, f.VertexCount); uint b = dl.VtxCurrentIdx; for (int i = 0; i < f.IndexCount; i++) dl.PrimWriteIdx((ushort)(b + f.Indices[i])); for (int i = 0; i < f.VertexCount; i++) dl.PrimWriteVtx(f.Pos[i], uv, f.Color[i]); dl.PopTextureID();
    }
    public void DrawFloats(Ui ui) { foreach (var f in floats) if (Project(f.P, out var p)) { float t = 1.3f - f.Life, pop = t < .12f ? .6f + t / .12f * .7f : MathF.Max(1, 1.3f - (t - .12f) * 2); ui.Text(f.Text, p - new Vector2(0, f.Size * ui.S * pop * .5f), f.Size * pop, f.Col, Math.Clamp(f.Life * 2.4f, 0, 1), .5f); } }

    readonly Dictionary<int, MeshFrame> portraits = new();
    /// <summary>A living portrait inside the interface.</summary>
    public void Portrait(ImDrawListPtr dl, Box b, int model, float yaw, bool prismatic, int slot, float alpha = 1, bool silhouette = false, float walk = 0)
    {
        if (!portraits.TryGetValue(slot, out var f)) portraits[slot] = f = new(); var m = KithModels.Get(model); float h = m.Height + m.Hover; var cam = new Vector3(0, h * .72f, h * 2.6f); var v = new RenderView { CameraPos = cam, Origin = b.Min, Size = b.Max - b.Min, ViewProj = Matrix4x4.CreateLookAt(cam, new Vector3(0, h * .47f, 0), Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.60f, b.W / b.H, .05f, 100) };
        var st = new RenderStyle { LightDir = new(.5f, 1, .8f), LightColor = new(1.02f, .96f, .88f), Ambient = new(.60f, .60f, .70f), Alpha = alpha, Prismatic = prismatic, Flash = silhouette ? 1 : 0, FlashColor = new(.10f, .12f, .20f) }; if (!KithRenderer.Build(m, new KithPose { Time = (float)(Time % 3600), Seed = slot % 7, WalkSpeed = walk }, Matrix4x4.CreateRotationY(yaw), v, st, f)) return; dl.PushClipRect(b.Min, b.Max, true); Raw(dl, f); dl.PopClipRect();
    }
}
