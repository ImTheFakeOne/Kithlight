using System.Numerics; using Kithlight.Core.Models; using Kithlight.Render;
namespace Kithlight.Game;

/// <summary>How far a standing kith reaches from the spot it stands on: to each side, ahead and behind, and from its underside to its top. Height alone says little: a ray is four times as wide as it is tall.</summary>
public readonly record struct Body(float Side, float Front, float Back, float Low, float High)
{
    /// <summary>Somebody about whom only a radius is known.</summary>
    public Body(float r) : this(r, r, r, 0, r / .45f) { }
    public float Mid => (Low + High) / 2; static readonly System.Collections.Concurrent.ConcurrentDictionary<KithMesh, Body> known = new(); [ThreadStatic] static Matrix4x4[]? posed;
    /// <summary>Measured once from the model at rest, and kept.</summary>
    public static Body Of(KithMesh m)
    {
        if (known.TryGetValue(m, out var b)) return b; var all = new Body(0, -9999, -9999, 9999, -9999); var wide = new float[m.V.Length]; var rest = posed ??= new Matrix4x4[256];
        // Whoever stays in the air beats their wings all the while: then it is the widest of a whole beat that counts
        int looks = m.Skin is not null && m.Hover > 0 ? 8 : 1; for (int k = 0; k < looks; k++)
        {
            KithRenderer.Pose(m, new KithPose { Seed = k * .61f }, Matrix4x4.Identity, rest); Vector3 lo = new(9999), hi = new(-9999); int n = 0; foreach (ref readonly var v in m.V.AsSpan()) { var p = Vector3.Transform(v.P, rest[v.Part]); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); wide[n++] = MathF.Abs(p.X); }
            /* the last tips of antlers and feelers hide nobody */ Array.Sort(wide); all = new(MathF.Max(all.Side, m.Skin is null ? MathF.Max(-lo.X, hi.X) : wide[(int)(n * .97f)]), MathF.Max(all.Front, hi.Z), MathF.Max(all.Back, -lo.Z), MathF.Min(all.Low, lo.Y), MathF.Max(all.High, hi.Y));
        }
        return known[m] = all;
    }
    public static Body Of(int model, float scale = 1) { var b = Of(KithModels.Get(model)); return new(b.Side * scale, b.Front * scale, b.Back * scale, b.Low * scale, b.High * scale); }
}
/// <summary>The half of Stage that puts everything of ours into the world: how kith stand on the ground, and the frame handed to the real renderer.</summary>
public sealed partial class Stage
{
    /// <summary>Nothing of ours is drawn further from the camera than this. It fades out over the last stretch.</summary>
    public const float Farthest = 150;
    /// <summary>The frame being filled, while the real renderer works. Null means paint with ImGui instead.</summary>
    public WorldFrame? Filling { get; private set; }
    static readonly Comparison<Actor> byKey = (a, b) => a.Key.CompareTo(b.Key); readonly List<Actor> solid = new(); int drawn;
    internal Vector3 AcrossScreen, UpScreen, Eye;

    // --- Standing on the ground ---
    static float Grown(Actor a) => .25f + .75f * Ease(a.Grow);
    /// <summary>Where a whole body stands: scaled, leaning a little with the slope, and lowered just enough that the downhill feet touch.</summary>
    static Matrix4x4 Standing(Actor a, KithMesh m)
    {
        float up = Grown(a); var w = Matrix4x4.CreateScale(a.Scale * up, a.Scale * a.Stretch * up, a.Scale * up) * Matrix4x4.CreateRotationZ(a.Tilt) * Matrix4x4.CreateRotationY(a.Yaw); var at = a.Pos + a.Lean; float s = a.Slope.Length() * Math.Clamp(1 - a.Lean.Y, 0, 1);
        if (s > .01f && a.Model < KithModels.Lantern)
        {
            // Four feet follow the ground, two feet mostly stand upright, and whatever floats hardly cares.
            float full = MathF.Atan(s), lean = MathF.Min(full * (KithModels.IsPerson(a.Model) ? .15f : m.Hover > 0 ? .3f : .8f), .42f); if (m.Hover <= 0) at.Y -= (MathF.Tan(full) - MathF.Tan(lean)) * a.Radius * .35f;
            w *= Matrix4x4.CreateFromAxisAngle(Vector3.Normalize(new(-a.Slope.Y, 0, a.Slope.X)), lean);
        }
        return w * Matrix4x4.CreateTranslation(at);
    }
    /// <summary>A little dust and a few blades where somebody comes up out of the grass.</summary>
    void Sprout(Actor a)
    {
        if (KithModels.IsThing(a.Model) || Vector3.DistanceSquared(a.Pos, view.CameraPos) > 45 * 45) return; var foot = new Vector3(a.Pos.X, a.GroundY + .08f, a.Pos.Z); if (!a.Grounded) foot.Y = a.Pos.Y + .08f; float r = a.Radius;
        for (int i = 0; i < 7 && sparks.Count < 500; i++) { float t = i * 2.4f + a.Seed, k = .5f + rng.NextSingle() * .5f; var o = new Vector3(MathF.Cos(t), 0, MathF.Sin(t)); sparks.Add(new Spark { P = foot + o * r * .7f, V = o * (.5f + r * .5f) * k + new Vector3(0, i % 2 == 0 ? .35f : 1.5f * k, 0), Life = .5f + .4f * k, Max = .9f, Size = i % 2 == 0 ? .16f + r * .22f : .05f, Col = i % 2 == 0 ? 0xCFC4AEu : 0x8DAA5Au, Kind = i % 2 == 0 ? 4 : 2, Gravity = i % 2 == 0 ? .1f : 3.2f }); }
    }
    /// <summary>The slow glitter of prismatic kith and Elders.</summary>
    void Shimmer(Actor a)
    {
        if (!a.Prismatic && !a.Elder || a.Far > 45 || a.Shown < .3f) return; if (a.Prismatic && rng.Next(14) == 0) Burst(a.Mid + new Vector3(rng.NextSingle() - .5f, rng.NextSingle() - .3f, rng.NextSingle() - .5f) * a.Radius * 2, 0xFFF3B0, 1, .2f, .05f, .8f, 1, 0); if (a.Elder && rng.Next(9) == 0) Burst(a.Pos + new Vector3((rng.NextSingle() - .5f) * a.Radius * 3, .2f, (rng.NextSingle() - .5f) * a.Radius * 3), 0xFFD27A, 1, .5f, .05f, 1.6f, 0, -1);
    }

    // --- The old painter: leaving out what scenery hides ---
    /// <summary>Eases each looked-at place in or out. True when only part of the body shows.</summary>
    bool Uncover(Actor a, out bool none)
    {
        none = false; if (a.Model >= KithModels.Lantern) return false; if (a.CellVis is null && a.Cells == AllCells) return false; var v = a.CellVis; if (v is null) { a.CellVis = v = new float[15]; for (int i = 0; i < 15; i++) v[i] = a.Cells >> i & 1; }
        float lo = 1, hi = 0, go = MathF.Min(1, step * 14); for (int i = 0; i < 15; i++) { float to = a.Cells >> i & 1; v[i] = MathF.Abs(to - v[i]) < .02f ? to : v[i] + (to - v[i]) * go; lo = MathF.Min(lo, v[i]); hi = MathF.Max(hi, v[i]); }
        none = hi < .1f; return lo < .99f;
    }
    /// <summary>Clears the corners of a painted body near places the camera cannot see. Between a seen and an unseen place it errs towards leaving out: a missing ear looks better than one through a wall.</summary>
    void Cover(Actor a, MeshFrame f, in RenderView v)
    {
        var c = a.CellVis!; var low = a.Pos + a.Lean; var side = low - v.CameraPos; side = new(-side.Z, 0, side.X); if (side.LengthSquared() < 1e-4f) return; side = Vector3.Normalize(side) * a.Radius; if (!Project(v, low, out var o) || !Project(v, low + side, out var x) || !Project(v, a.Top, out var y)) return;
        x -= o; y -= o; float det = x.X * y.Y - x.Y * y.X; if (MathF.Abs(det) < 1) return; for (int i = 0; i < f.VertexCount; i++)
        {
            var p = f.Pos[i] - o; float across = Math.Clamp((p.X * y.Y - p.Y * y.X) / det * 2 + 2, 0, 4), up = Math.Clamp(((x.X * p.Y - x.Y * p.X) / det - .12f) / .38f, 0, 2); int ix = Math.Min(3, (int)across), iy = Math.Min(1, (int)up), k = iy * 5 + ix; across -= ix; up -= iy;
            float vis = (c[k] * (1 - across) + c[k + 1] * across) * (1 - up) + (c[k + 5] * (1 - across) + c[k + 6] * across) * up; vis = Ease(Math.Clamp((vis - .58f) / .3f, 0, 1)); if (vis < 1) f.Color[i] = f.Color[i] & 0xFFFFFF | (uint)((f.Color[i] >> 24) * vis) << 24;
        }
    }

    // --- The real renderer ---
    /// <summary>Puts everything that stands in the world into the layer's next frame. Nothing is guessed about what hides what: the renderer tests every pixel.</summary>
    void Fill(IWorldLayer layer, in RenderView v)
    {
        var f = layer.Begin(); f.ViewProj = v.ViewProj; f.Eye = Eye = v.CameraPos; f.Hub = host.PlayerPos; f.Time = (float)(Time % 3600); f.Light = host.Light; var m = v.ViewProj; AcrossScreen = Vector3.Normalize(new(m.M11, m.M21, m.M31)); UpScreen = Vector3.Normalize(new(m.M12, m.M22, m.M32)); drawn++; Edges(m);
        // Whole ones nearest first, which spares the renderer work; then fading ones furthest first, so that they blend rightly.
        solid.Clear(); foreach (var a in order) { a.Shown *= Math.Clamp((a.Far - a.Radius * .8f) / .5f, 0, 1); a.Key = a.Shown > .995f ? a.Far : 1000 - a.Far; if (a.Far < 26 && !KithModels.IsThing(a.Model) || a.Model >= KithModels.Lantern) solid.Add(a); } order.Sort(byKey);
        foreach (var (who, col, al) in Rings) { float r = who.Radius * 1.05f + .22f; /* three bands, each wider and fainter, so that the light has no hard edge */ for (int i = 0; i < 3; i++) f.Rings.Add(new RingDraw { Centre = new(who.Pos.X + who.Lean.X, who.GroundY, who.Pos.Z + who.Lean.Z), Inner = r - i * .045f, Outer = r + .045f + i * .045f, Alpha = al * who.Fade * (i == 0 ? .5f : i == 1 ? .26f : .15f), Colour = MeshBuilder.Rgb(col) }); }
        foreach (var a in order) if (a.Shown > .01f) { Put(f, a); Shimmer(a); }
        Filling = f; try { Glitter(f); foreach (var p in Painters) p?.Invoke(default, false); foreach (var p in Painters) p?.Invoke(default, true); } finally { Filling = null; } // Left open after a failure, it would swallow every effect the old painter should draw.
        layer.Submit(f);
    }
    void Glitter(WorldFrame f)
    {
        foreach (var s in sparks)
        {
            float al = Math.Clamp(s.Life / s.Max * 1.6f, 0, 1), size = s.Size; var p = s.P; if (Vector3.DistanceSquared(p, Eye) > 60 * 60) continue; InFront(ref p, ref size); var c = MeshBuilder.Rgb(s.Col); float turn = s.Life * 3 + s.Size * 90;
            if (s.Kind == 1) { Mote(f, p, size * 1.7f, 0, al * .35f, c, 0, true); Mote(f, p, size * 1.4f, 0, al, c, 1, false); } else if (s.Kind == 2) Mote(f, p, size * 1.5f, turn, al, c, 2, false); else if (s.Kind == 4) Mote(f, p, size * (1.6f - .6f * al), turn * .3f, al * .3f, c, 4, false); else { Mote(f, p, size * 2.2f, 0, al * .3f, c, 0, true); Mote(f, p, size * 1.25f, 0, al, c, 0, false); }
        }
    }
    internal static void Mote(WorldFrame f, Vector3 p, float size, float turn, float alpha, Vector3 colour, int shape, bool glows) { if (alpha > .008f && size > .002f && f.Motes.Count < 4000) f.Motes.Add(new MoteDraw { Pos = p, Size = size, Turn = turn, Alpha = MathF.Min(1, alpha), Colour = colour, Shape = shape, Additive = glows }); }
    // The sides of the picture, as planes facing in, and whether a ball lies wholly outside one of them
    readonly Vector4[] edges = new Vector4[5];
    void Edges(in Matrix4x4 m) { var w = new Vector4(m.M14, m.M24, m.M34, m.M44); var x = new Vector4(m.M11, m.M21, m.M31, m.M41); var y = new Vector4(m.M12, m.M22, m.M32, m.M42); edges[0] = w; edges[1] = w + x; edges[2] = w - x; edges[3] = w + y; edges[4] = w - y; for (int i = 0; i < 5; i++) edges[i] /= MathF.Max(1e-6f, new Vector3(edges[i].X, edges[i].Y, edges[i].Z).Length()); }
    bool Outside(Vector3 p, float r) { var q = new Vector4(p, 1); foreach (var e in edges) if (Vector4.Dot(e, q) < -r) return true; return false; }
    void Put(WorldFrame f, Actor a)
    {
        var m = KithModels.Get(a.Model); int n = m.Parts.Length;
        // Everybody is posed in every frame, near or far. Only those nowhere near the picture are left out, and they cost nothing.
        var at = a.Pos + a.Lean; float tall = m.Height * a.Scale; if (a.Far > 12 && Outside(at + new Vector3(0, tall * .5f, 0), tall * 1.6f + 2)) return; if (a.Posed.Length < n) a.Posed = new Matrix4x4[n]; a.PosedMesh = m; a.PosedOn = drawn; KithRenderer.Pose(m, Pose(a), Standing(a, m), a.Posed);
        a.Posed.AsSpan(0, n).CopyTo(f.Rent(n, out int first));
        f.Kith.Add(new KithDraw { Mesh = m, PartsAt = first, Centre = Vector3.Transform(new Vector3(0, m.Tall - m.Height * .5f, 0), a.Posed[0]), Radius = tall * 1.1f, Alpha = a.Shown, Flash = a.Flash, FlashColor = a.FlashColor, Dim = a.Dim, Time = (float)(Time % 3600), Seed = a.Seed, Prismatic = a.Prismatic, Elder = a.Elder });
        float high = MathF.Max(0, at.Y - a.GroundY), dark = a.Shown * .46f * Math.Clamp(1 - high / 9, 0, 1) * Math.Clamp((125 - a.Far) / 30, 0, 1), wide = tall * .5f * (1 - a.Faint * .25f) * Grown(a) * (1 + high * .08f); if (dark > .01f) f.Shadows.Add(new ShadowDraw { Centre = new(at.X, a.GroundY, at.Z), Radius = wide, Height = wide * .9f + .25f, Alpha = dark });
    }
    /// <summary>Light that belongs on somebody's near side is moved out of their body, straight towards the camera and shrunk to match, so it looks the same size and is not swallowed.</summary>
    internal void InFront(ref Vector3 p, ref float size)
    {
        float most = 0; foreach (var a in solid)
        {
            var low = a.Pos + a.Lean; var top = a.Top; float wide = a.Radius * 1.3f + .06f, tall = (top.Y - low.Y) * .56f + .08f; var rad = new Vector3(1 / wide, 1 / tall, 1 / wide); var q = (p - (low + top) * .5f) * rad; float c = q.LengthSquared() - 1; if (c >= 0) continue;
            var d = (Eye - p) * rad; float aa = d.LengthSquared(), b = Vector3.Dot(q, d); if (aa < 1e-6f) continue; most = MathF.Max(most, (-b + MathF.Sqrt(b * b - aa * c)) / aa);
        }
        if (most <= 0) return; most = MathF.Min(most, .7f); p += (Eye - p) * most; size *= 1 - most;
    }

    // --- Where a body is on screen, for the plates beside it ---
    static readonly System.Collections.Concurrent.ConcurrentDictionary<KithMesh, (Vector3 Lo, Vector3 Hi)[]> bounds = new();
    static (Vector3 Lo, Vector3 Hi)[] Bounds(KithMesh m)
    {
        if (bounds.TryGetValue(m, out var b)) return b; b = new (Vector3, Vector3)[m.Parts.Length]; Array.Fill(b, (new(9999), new(-9999))); foreach (var v in m.V) b[v.Part] = (Vector3.Min(b[v.Part].Lo, v.P), Vector3.Max(b[v.Part].Hi, v.P)); return bounds[m] = b;
    }
    /// <summary>The box on screen round somebody as last drawn, horns and wings and all. False when they were not drawn.</summary>
    public bool Extent(Actor a, out Vector2 min, out Vector2 max)
    {
        if (host.World is not { Working: true }) { min = a.Frame.Min; max = a.Frame.Max; return a.Frame.IndexCount > 0; }
        min = new(float.MaxValue); max = new(float.MinValue); if (a.PosedMesh is not { } m || drawn - a.PosedOn > 1) return false; var b = Bounds(m); for (int i = 0; i < b.Length; i++) { var (lo, hi) = b[i]; if (lo.X > hi.X) continue; for (int k = 0; k < 8; k++) if (Project(view, Vector3.Transform(new Vector3((k & 1) == 0 ? lo.X : hi.X, (k & 2) == 0 ? lo.Y : hi.Y, (k & 4) == 0 ? lo.Z : hi.Z), a.Posed[i]), out var s)) { min = Vector2.Min(min, s); max = Vector2.Max(max, s); } } return max.X > min.X;
    }
}
