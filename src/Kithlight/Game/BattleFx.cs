using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Render;
namespace Kithlight.Game;

/// <summary>What a mote is drawn as. Ground lies flat, Bolt and Shaft reach from P to To, the rest face the viewer.</summary>
public enum Shape : byte { Glow, Flame, Drop, Leaf, Shard, Rock, Ring, Ground, Crescent, Bolt, Streak, Star, Bubble, Smoke, Shaft, Slash, Fold, /*a soft round light, as from a lantern*/ Light }
public struct Mote
{
    public Shape S; public Vector3 P, V, From, To, Anchor; public float Life, Max, Size, End, Rot, Spin, Grav, Drag, Curl, Orbit, Wait, Alpha; public uint C, D; /// <summary>Homing glides from From to To whatever else happens. Held stays drawn behind its anchor when it is further away.</summary>
    public bool Homing, Held;
}
/// <summary>Little drawn shapes with colour and character: tongues of flame, leaves, shards, rings. Runs on the time it is given, and never holds more than its limit.</summary>
public sealed class Motes(Stage stage, IGameHost host, int limit)
{
    readonly List<Mote> all = new(limit); readonly MeshFrame f = new() { Pos = new Vector2[9000], Color = new uint[9000], Indices = new ushort[24000] }; readonly Random rng = new(11); float px; Vector3 cam; public int Count => all.Count; public int Peak;
    public float R() => rng.NextSingle() * 2 - 1; public float U() => rng.NextSingle();
    /// <summary>A random way outwards; `up` lifts it.</summary>
    public Vector3 Out(float up = .3f) { float a = U() * MathF.Tau; return Vector3.Normalize(new(MathF.Cos(a), R() * .5f + up, MathF.Sin(a))); }
    /// <summary>A hold point that keeps something drawn behind whoever stands at p.</summary>
    public Vector3 Behind(Vector3 p) => Vector3.Lerp(p, host.View.CameraPos, .2f);
    public void Clear() => all.Clear();
    public void Add(in Mote m) { if (all.Count >= limit) return; all.Add(m); Peak = Math.Max(Peak, all.Count); }
    public void Add(Shape s, Vector3 p, Vector3 v, float size, float life, uint c, uint d, float grav = 0, float drag = 1.5f, float end = .35f, float rot = 0, float spin = 0, float wait = 0, Vector3? hold = null, float orbit = 0, float alpha = 1)
        => Add(new Mote { S = s, P = p, V = v, Size = size, Life = life, Max = life, C = c, D = d, Grav = grav, Drag = drag, End = end, Rot = rot, Spin = spin, Wait = wait, Anchor = hold ?? default, Held = hold is not null, Orbit = orbit, Alpha = alpha });
    public void Send(Shape s, Vector3 from, Vector3 to, float curl, float size, float life, uint c, uint d, float wait = 0, float end = .5f, float spin = 0) => Add(new Mote { S = s, P = from, From = from, To = to, Curl = curl, Size = size, Life = life, Max = life, C = c, D = d, Wait = wait, End = end, Spin = spin, Rot = U() * 6, Homing = true, Alpha = 1 });
    public void Reach(Shape s, Vector3 from, Vector3 to, float size, float life, uint c, uint d, float wait = 0, float alpha = 1) => Add(new Mote { S = s, P = from, To = to, Size = size, Life = life, Max = life, C = c, D = d, Wait = wait, End = 1, Rot = U() * 99, Alpha = alpha });
    public void Tick(float dt)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var m = all[i]; if (m.Wait > 0) { m.Wait -= dt; if (m.Wait > 0) { all[i] = m; continue; } } else m.Life -= dt; if (m.Life <= 0) { all[i] = all[^1]; all.RemoveAt(all.Count - 1); continue; } m.Rot += m.Spin * dt;
            if (m.Homing) { float t = 1 - m.Life / m.Max, e = t * t * (3 - 2 * t); var d = m.To - m.From; var side = new Vector3(d.Z, 0, -d.X); if (side.LengthSquared() < 1e-4f) side = Vector3.UnitX; side = Vector3.Normalize(side); float s = MathF.Sin(t * MathF.PI) * m.Curl; var q = Vector3.Lerp(m.From, m.To, e) + side * s * MathF.Cos(t * 5) + new Vector3(0, s * MathF.Sin(t * 5 + 1), 0); if (dt > 0) m.V = (q - m.P) / dt; m.P = q; }
            else if (m.S is not (Shape.Bolt or Shape.Shaft)) { m.V.Y -= m.Grav * dt; m.V *= MathF.Max(0, 1 - dt * m.Drag); m.P += m.V * dt; if (m.Orbit != 0) { var o = m.P - m.Anchor; var (s, c) = MathF.SinCos(m.Orbit * dt); m.P = m.Anchor + new Vector3(o.X * c + o.Z * s, o.Y, o.Z * c - o.X * s); } }
            all[i] = m;
        }
    }

    // --- Drawing ---
    /// <summary>The camera is read once a pass: asking for it at every point costs more than the drawing.</summary>
    RenderView view; bool Project(Vector3 w, out Vector2 s) { var c = Vector4.Transform(new Vector4(w, 1), view.ViewProj); s = default; if (c.W < .1f) return false; s = view.Origin + new Vector2(.5f * (c.X / c.W + 1), .5f * (1 - c.Y / c.W)) * view.Size; return true; }
    public void Begin() { world = stage.Filling; if (world is not null) { cam = stage.Eye; return; } f.VertexCount = f.IndexCount = 0; f.Min = new(float.MaxValue); f.Max = new(float.MinValue); var v = view = host.View; px = .5f * v.Size.Y * new Vector3(v.ViewProj.M12, v.ViewProj.M22, v.ViewProj.M32).Length(); cam = v.CameraPos; }
    public void Draw(bool front) { for (int i = 0; i < all.Count; i++) { var m = all[i]; if (m.Wait > 0) continue; bool back = m.S is Shape.Ground or Shape.Shaft || m.Held && Vector3.DistanceSquared(m.P, cam) > Vector3.DistanceSquared(m.Anchor with { Y = m.P.Y }, cam); if (back == front) continue; near = front; Paint(m); } near = front; }
    public void End(ImDrawListPtr dl) { if (world is not null) world = null; else if (f.IndexCount > 0) Stage.Emit(dl, f, host.ChatRect); }
    int Dot(Vector2 p, uint c) { int n = f.VertexCount++; f.Pos[n] = p; f.Color[n] = c; f.Min = Vector2.Min(f.Min, p); f.Max = Vector2.Max(f.Max, p); return n; }
    void Tri(int a, int b, int c) { f.Indices[f.IndexCount++] = (ushort)a; f.Indices[f.IndexCount++] = (ushort)b; f.Indices[f.IndexCount++] = (ushort)c; }
    void Fan(Vector2 o, Vector2 x, Vector2 y, ReadOnlySpan<Vector2> rim, uint mid, uint edge) { int h = Dot(o, mid), b = f.VertexCount; foreach (var q in rim) Dot(o + x * q.X + y * q.Y, edge); for (int i = 0; i < rim.Length; i++) Tri(h, b + i, b + (i + 1) % rim.Length); }
    void Soft(Vector2 o, float r, uint c, float a, int n = 14) { int h = Dot(o, Ui.C(c, a)), b = f.VertexCount; for (int i = 0; i < n; i++) { float t = i * MathF.Tau / n; Dot(o + new Vector2(MathF.Cos(t), MathF.Sin(t)) * r, Ui.C(c, 0)); } for (int i = 0; i < n; i++) Tri(h, b + i, b + (i + 1) % n); }
    void Band(Vector2 a, Vector2 b, float wa, float wb, uint ca, uint cb) { var d = b - a; float l = d.Length(); if (l < .01f) return; var n = new Vector2(-d.Y, d.X) / l; int i = Dot(a + n * wa, ca); Dot(a - n * wa, ca); Dot(b + n * wb, cb); Dot(b - n * wb, cb); Tri(i, i + 1, i + 2); Tri(i + 1, i + 3, i + 2); }
    static readonly Vector2[] flame = [new(0, -1.5f), new(.34f, -.62f), new(.62f, .05f), new(.46f, .62f), new(0, .85f), new(-.46f, .62f), new(-.62f, .05f), new(-.22f, -.6f)], drop = [new(1.0f, 0), new(.62f, .5f), new(0, .56f), new(-1.7f, 0), new(0, -.56f), new(.62f, -.5f)], leaf = [new(1.35f, 0), new(.45f, .46f), new(-.5f, .4f), new(-1.1f, 0), new(-.5f, -.4f), new(.45f, -.46f)], shard = [new(1.6f, 0), new(-.1f, .42f), new(-.95f, 0), new(-.1f, -.42f)], rock = [new(.95f, .1f), new(.35f, .85f), new(-.6f, .75f), new(-1, -.1f), new(-.35f, -.85f), new(.55f, -.7f)], star = [new(1.6f, 0), new(.26f, .26f), new(0, 1.6f), new(-.26f, .26f), new(-1.6f, 0), new(-.26f, -.26f), new(0, -1.6f), new(.26f, -.26f)], slash = [new(1, 0), new(0, .075f), new(-1, 0), new(0, -.075f)], fold = [new(.8f, .8f), new(-.8f, .8f), new(-.8f, -.8f), new(.8f, -.8f)];
    /// <summary>Draws one shape at once, for things that are placed afresh every frame.</summary>
    public void Paint(in Mote m)
    {
        if (world is not null) { Into(world, m); return; } if (f.VertexCount > 8800 || !Project(m.P, out var p)) return; float w = Vector4.Transform(new Vector4(m.P, 1), view.ViewProj).W, t = 1 - m.Life / m.Max; if (w < .3f) return; bool ring = m.S is Shape.Ring or Shape.Ground; float grow = ring ? .2f + .8f * (1 - (1 - t) * (1 - t)) : MathF.Min(1, .35f + t * 9) * (1 + (m.End - 1) * t);
        float r = MathF.Min(m.Size * grow * px / w, 420), a = m.Alpha * Math.Clamp((1 - t) * (ring ? 1.3f : 2.4f), 0, 1); if (r < .6f || a < .01f) return; float ang = m.Rot; if (m.S is Shape.Drop or Shape.Streak || m.S == Shape.Shard && m.Spin == 0 && m.V != default) { if (Project(m.P + m.V * .03f, out var q) && Vector2.DistanceSquared(p, q) > .01f) ang = MathF.Atan2(q.Y - p.Y, q.X - p.X); }
        var (sn, cs) = MathF.SinCos(ang); Vector2 x = new Vector2(cs, sn) * r, y = new Vector2(-sn, cs) * r; uint ink = Ui.Mix(m.C, 0x140E1E, .72f), line = Ui.C(ink, a * .62f);
        switch (m.S)
        {
            case Shape.Glow: Soft(p, r * 2, m.C, a * .55f); Soft(p, r * .9f, m.D, a, 10); break; case Shape.Smoke or Shape.Light: Soft(p, r * 1.6f, m.C, a * .75f); break;
            case Shape.Flame: { float lick = MathF.Sin(m.Rot * 5 + t * 16) * .22f; x = new Vector2(1, 0) * r; y = new Vector2(-lick, 1) * r; Fan(p, x * 1.22f, y * 1.16f, flame, line, line); Fan(p, x, y, flame, Ui.C(m.C, a), Ui.C(m.C, a)); Fan(p + y * .22f, x * .56f, y * .6f, flame, Ui.C(m.D, a), Ui.C(m.D, a)); break; }
            case Shape.Drop: Fan(p, x * 1.2f, y * 1.28f, drop, line, line); Fan(p, x, y, drop, Ui.C(m.D, a), Ui.C(m.C, a)); break;
            case Shape.Leaf: { y *= .35f + .65f * MathF.Abs(MathF.Cos(m.Rot * .7f)); Fan(p, x * 1.16f, y * 1.34f, leaf, line, line); Fan(p, x, y, leaf, Ui.C(m.C, a), Ui.C(m.C, a)); int i = Dot(p + x * 1.35f, Ui.C(m.D, a)); Dot(p + x * .45f + y * .46f, Ui.C(m.D, a)); Dot(p - x * .5f + y * .4f, Ui.C(m.D, a)); Dot(p - x * 1.1f, Ui.C(m.D, a)); Tri(i, i + 1, i + 2); Tri(i, i + 2, i + 3); break; }
            case Shape.Shard: { Fan(p, x * 1.16f, y * 1.36f, shard, line, line); Fan(p, x, y, shard, Ui.C(m.C, a), Ui.C(m.C, a)); int i = Dot(p + x * 1.6f, Ui.C(m.D, a)); Dot(p - x * .1f + y * .42f, Ui.C(m.D, a)); Dot(p - x * .95f, Ui.C(m.D, a)); Tri(i, i + 1, i + 2); break; }
            case Shape.Rock: { Fan(p, x * 1.2f, y * 1.2f, rock, line, line); Fan(p, x, y, rock, Ui.C(m.C, a), Ui.C(m.D, a)); int i = Dot(p, Ui.C(Ui.Mix(m.C, 0xFFFFFF, .25f), a)); Dot(p + new Vector2(-.7f, -.5f) * r, Ui.C(m.C, a)); Dot(p + new Vector2(.35f, -.75f) * r, Ui.C(m.C, a)); Tri(i, i + 1, i + 2); break; }
            case Shape.Star: Soft(p, r * 1.5f, m.C, a * .4f, 10); Fan(p, x * .8f, y * .8f, star, Ui.C(m.D, a), Ui.C(m.C, a)); break; case Shape.Slash: { float k = MathF.Min(1, t * 5); Fan(p, x * k * 1.05f, y * 2.6f, slash, Ui.C(m.C, a), Ui.C(m.C, a * .15f)); Fan(p, x * k, y, slash, Ui.C(m.D, a), Ui.C(m.D, a * .8f)); break; }
            case Shape.Fold: { x *= MathF.Cos(m.Rot * 1.7f); Fan(p, x * 1.2f, y * 1.2f, fold, line, line); Fan(p, x, y, fold, Ui.C(m.C, a), Ui.C(m.D, a)); break; }
            case Shape.Streak: { float len = Math.Clamp(m.V.Length() * .09f * px / w, r * 4, r * 16); var d = new Vector2(cs, sn); Band(p, p + d * r * 1.8f, r * .9f, 0, Ui.C(m.C, a * .6f), Ui.C(m.C, a * .6f)); Band(p, p + d * r * 1.2f, r * .42f, 0, Ui.C(m.D, a), Ui.C(m.D, a)); Band(p, p - d * len, r * .9f, 0, Ui.C(m.C, a * .6f), Ui.C(m.C, 0)); Band(p, p - d * len * .8f, r * .42f, 0, Ui.C(m.D, a), Ui.C(m.D, 0)); break; }
            case Shape.Bubble: Soft(p, r * 1.1f, m.D, a * .6f, 12); Arc(p, r, .24f * r, 0, MathF.Tau, m.C, a, 14, false); Soft(p + new Vector2(-.35f, -.35f) * r, r * .35f, 0xFFFFFF, a, 6); break;
            case Shape.Ring: Arc(p, r, r * (.16f * (1 - t) + .03f), 0, MathF.Tau, m.C, a, 32, false); if (m.D != m.C) Arc(p, r * .93f, r * .035f, 0, MathF.Tau, m.D, a, 32, false); break;
            case Shape.Crescent: Arc(p, r * 1.1f, r * .24f, ang - 1.15f, 2.3f, m.C, a * .75f, 12, true); Arc(p, r * 1.12f, r * .10f, ang - 1.0f, 2.0f, m.D, a, 12, true); break;
            case Shape.Ground: { const int N = 28; float R1 = m.Size * grow, th = R1 * (.22f * (1 - t) + .05f); int b = f.VertexCount; for (int i = 0; i <= N; i++) { float q = i * MathF.Tau / N; var (s1, c1) = MathF.SinCos(q); for (int k = 0; k < 3; k++) { if (!Project(m.P + new Vector3(c1, 0, s1) * (R1 - th * k), out var z)) { f.VertexCount = b; return; } Dot(z, Ui.C(k == 1 ? Ui.Mix(m.C, m.D, .4f) : m.C, k == 1 ? a : 0)); } } for (int i = 0; i < N; i++) for (int k = 0; k < 2; k++) { int o = b + i * 3 + k; Tri(o, o + 1, o + 3); Tri(o + 1, o + 4, o + 3); } break; }
            case Shape.Shaft: { if (!Project(m.To, out var q)) return; float k = MathF.Min(1, t * 6); q = Vector2.Lerp(q, p, 1 - k); int i = Dot(p - new Vector2(r, 0), Ui.C(m.C, 0)); Dot(p, Ui.C(m.D, a * .8f)); Dot(p + new Vector2(r, 0), Ui.C(m.C, 0)); Dot(q - new Vector2(r * .7f, 0), Ui.C(m.C, 0)); Dot(q, Ui.C(m.C, a * .2f)); Dot(q + new Vector2(r * .7f, 0), Ui.C(m.C, 0)); for (int k2 = 0; k2 < 2; k2++) { Tri(i + k2, i + k2 + 1, i + k2 + 3); Tri(i + k2 + 1, i + k2 + 4, i + k2 + 3); } Soft(p, r * 1.2f, m.C, a * .5f); break; }
            case Shape.Bolt: { if (!Project(m.To, out var q)) return; const int N = 7; uint h = (uint)(m.Rot * 977) + (uint)(m.Life * 24) * 7919; var d = q - p; float l = d.Length(); if (l < 2) return; var n = new Vector2(-d.Y, d.X) / l; var was = p; for (int i = 1; i <= N; i++) { h = h * 1664525 + 1013904223; float j = i == N ? 0 : ((h >> 12 & 1023) / 511.5f - 1) * MathF.Min(l * .11f, r * 7); var now = Vector2.Lerp(p, q, i / (float)N) + n * j; Band(was, now, r * 1.9f, r * 1.9f, Ui.C(m.C, a * .45f), Ui.C(m.C, a * .45f)); Band(was, now, r * .7f, r * .7f, Ui.C(m.D, a), Ui.C(m.D, a)); was = now; } break; }
        }
    }
    // --- Drawing into the world ---
    WorldFrame? world; bool near; const float Up = MathF.PI / 2;
    /// <summary>How brightly a colour glows. Dark ones are laid over the picture instead of being added to it.</summary>
    static bool Glows(uint c) => (c >> 16 & 255) * .3f + (c >> 8 & 255) * .59f + (c & 255) * .11f > 92;
    /// <summary>One shape as motes and rings of the real renderer: long and curved ones are strings of soft dots. Sizes are in yalms here, and nothing is sorted: depth does that.</summary>
    void Into(WorldFrame w, in Mote m)
    {
        float t = 1 - m.Life / m.Max; bool ring = m.S is Shape.Ring or Shape.Ground; float grow = ring ? .2f + .8f * (1 - (1 - t) * (1 - t)) : MathF.Min(1, .35f + t * 9) * (1 + (m.End - 1) * t), r = m.Size * grow, a = m.Alpha * Math.Clamp((1 - t) * (ring ? 1.3f : 2.4f), 0, 1); if (a < .01f || r < .002f) return;
        Vector3 c = MeshBuilder.Rgb(m.C), d = MeshBuilder.Rgb(m.D), p = m.P, X = stage.AcrossScreen, Y = stage.UpScreen; if (m.S == Shape.Ground) { float th = r * (.22f * (1 - t) + .05f); w.Rings.Add(new RingDraw { Centre = p - new Vector3(0, .05f, 0), Inner = MathF.Max(0, r - th * 2), Outer = r, Alpha = a, Colour = Vector3.Lerp(c, d, .4f) }); return; }
        if (near && m.S is not (Shape.Bolt or Shape.Shaft)) stage.InFront(ref p, ref r); bool lit = Glows(m.C), hot = Glows(m.D); float ang = m.Rot; if (m.S is Shape.Drop or Shape.Streak || m.S == Shape.Shard && m.Spin == 0 && m.V != default) { float vx = Vector3.Dot(m.V, X), vy = -Vector3.Dot(m.V, Y); if (vx * vx + vy * vy > 1e-6f) ang = MathF.Atan2(vy, vx); }
        // Along and across the way it points, as seen on screen. Angles turn the way they do on a page: clockwise, with down as plus.
        Vector3 On(float q) => X * MathF.Cos(q) - Y * MathF.Sin(q); void Dot(Vector3 at, float size, float alpha, Vector3 col, bool glow) => Stage.Mote(w, at, size, 0, alpha, col, 0, glow); void Draw(int shape, Vector3 at, float size, float alpha, Vector3 col, float turn = 0, bool glow = false) => Stage.Mote(w, at, size, turn, alpha, col, shape, glow);
        switch (m.S)
        {
            case Shape.Glow: Dot(p, r * 2.2f, a * .6f, c, lit); Dot(p, r * 1.15f, a, d, false); break; case Shape.Light: Dot(p, r * 1.9f, a * .8f, c, true); break; case Shape.Smoke: Draw(4, p, r * 1.6f, a * .8f, c, m.Rot + m.Size * 40); break;
            case Shape.Flame: { float lick = MathF.Sin(m.Rot * 5 + t * 16) * .22f; Dot(p, r * 1.9f, a * .4f, c, true); Draw(2, p + Y * r * .25f, r * 1.55f, a, c, lick); Draw(2, p, r * .95f, a, d, lick); break; }
            case Shape.Drop: Draw(2, p, r * 1.7f, a, c, ang + Up); Dot(p + On(ang) * r * .4f, r * .8f, a * .9f, d, false); break;
            case Shape.Leaf: { float open = .55f + .45f * MathF.Abs(MathF.Cos(m.Rot * .7f)); Draw(2, p, r * 1.5f * open, a, c, ang + Up); Draw(2, p + On(ang + Up) * r * .16f, r * 1.05f * open, a, d, ang + Up); break; }
            case Shape.Shard: Solid(w, m, p, r, a); if (t < .6f) Draw(1, p, r * .8f, a * .7f, d, m.Rot, true); break; case Shape.Rock or Shape.Fold: Solid(w, m, p, r, a); break;
            case Shape.Star: Dot(p, r * 1.7f, a * .45f, c, lit); Draw(1, p, r * 1.4f, a, c, ang); Draw(1, p, r * .95f, a, d, ang); break;
            case Shape.Slash: { float k = MathF.Min(1, t * 5), l = r * k; var along = On(ang); for (int i = 0; i < 9; i++) { float q = i / 4f - 1; Dot(p + along * l * q * .85f, r * .17f * (1.15f - MathF.Abs(q)), a * .6f, c, lit); } for (int i = 0; i < 29; i++) { float q = i / 14f - 1; Dot(p + along * l * q, r * (.055f + .045f * (1 - q * q)), a * MathF.Sqrt(1.05f - q * q), d, false); } break; }
            case Shape.Streak: { float len = Math.Clamp(m.V.Length() * .09f, r * 4, r * 16); var back = m.V.LengthSquared() > 1e-6f ? -Vector3.Normalize(m.V) : On(ang + MathF.PI); const int N = 9; for (int i = 0; i < N; i++) { float q = i / (float)N; Dot(p + back * len * q, r * (1.35f - .8f * q), a * (1 - q) * .6f, c, lit); Dot(p + back * len * q * .8f, r * (.8f - .55f * q), a * (1 - q), d, false); } break; }
            case Shape.Bubble: Dot(p, r * 1.05f, a * .45f, d, false); Draw(3, p, r * 1.05f, a, c); Dot(p + (Y - X) * r * .35f, r * .34f, a, Vector3.One, false); break;
            case Shape.Ring: Draw(3, p, r, a, c); Draw(3, p, r * .97f, a * .8f, c); if (m.D != m.C) Draw(3, p, r * .92f, a * .7f, d); break;
            case Shape.Crescent: for (int i = 0; i < 21; i++) { float q = i / 20f, e = MathF.Sin(q * MathF.PI); if (i % 2 == 0) Dot(p + On(ang - 1.15f + 2.3f * q) * r, r * (.13f + .13f * e), a * .5f * e, c, lit); Dot(p + On(ang - 1.05f + 2.1f * q) * r * 1.05f, r * (.07f + .05f * e), a * MathF.Sqrt(e), d, false); } break;
            case Shape.Shaft: { float k = MathF.Min(1, t * 6); var up = (m.To - p) * k; const int N = 12; for (int i = 0; i < N; i++) { float q = i / (float)N; Dot(p + up * q, r * 1.5f * (1 - .3f * q), a * .34f * (1 - q * .8f), c, lit); Dot(p + up * q, r * .7f * (1 - .3f * q), a * .42f * (1 - q * .8f), d, true); } break; }
            case Shape.Bolt:
            {
                var go = m.To - p; float l = go.Length(); if (l < .02f) return; var n = Vector3.Cross(go / l, p - cam); n = n.LengthSquared() > 1e-6f ? Vector3.Normalize(n) : Y; uint h = (uint)(m.Rot * 977) + (uint)(m.Life * 24) * 7919; var was = p; int fine = Math.Clamp((int)(l / 7 / (r * .8f)), 3, 9); if (near) { float none = 1; stage.InFront(ref was, ref none); }
                for (int i = 1; i <= 7; i++) { h = h * 1664525 + 1013904223; float j = i == 7 ? 0 : ((h >> 12 & 1023) / 511.5f - 1) * MathF.Min(l * .11f, r * 7); var now = p + go * (i / 7f) + n * j; if (near) { float none = 1; stage.InFront(ref now, ref none); } for (int k = 0; k < fine; k++) { var q = Vector3.Lerp(was, now, k / (float)fine); if (k % 2 == 0) Dot(q, r * 2.6f, a * .4f, c, lit); Dot(q, r * 1.05f, a, d, false); } was = now; } break;
            }
        }
    }
    /// <summary>Rocks, ice and folded paper are real things: small models, lit by the zone's own light.</summary>
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(Shape, uint, uint), KithMesh> pieces = new();
    public static bool IsPiece(KithMesh m) => pieces.Values.Contains(m);
    static KithMesh Piece(Shape s, uint c, uint d)
    {
        if (pieces.TryGetValue((s, c, d), out var m)) return m; if (pieces.Count > 90) foreach (var (k, old) in pieces) if (k.Item1 == s) return old; var b = new MeshBuilder();
        if (s == Shape.Rock) b.Crystal(new(0, -.62f, 0), new(0, .62f, 0), .72f, c, d, 0, 5, .55f, .85f); else if (s == Shape.Shard) b.Crystal(new(0, -.95f, 0), new(0, 1.5f, 0), .36f, c, d, .45f, 4, .38f); else b.Sheet(new(0, 0, .22f), [new(.8f, .8f, 0), new(-.8f, .8f, 0), new(-.8f, -.8f, 0), new(.8f, -.8f, 0)], d, c, .25f, true); return pieces[(s, c, d)] = b.Build(s == Shape.Rock ? 1.24f : s == Shape.Shard ? 2.45f : 1.6f);
    }
    void Solid(WorldFrame w, in Mote m, Vector3 p, float r, float a)
    {
        var mesh = Piece(m.S, m.C, m.D); Matrix4x4 turn; if (m.S == Shape.Shard && m.V.LengthSquared() > .01f && m.Spin == 0) { var y = Vector3.Normalize(m.V); var x = Vector3.Normalize(Vector3.Cross(y, MathF.Abs(y.Y) > .9f ? Vector3.UnitX : Vector3.UnitY)); var z = Vector3.Cross(x, y); turn = new(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1); } else turn = Matrix4x4.CreateFromYawPitchRoll(m.Rot * 1.3f, m.S == Shape.Shard ? .2f : m.Rot, m.Rot * .7f);
        // Each stands about its own middle; they were built with their feet at zero.
        w.Rent(1, out int at)[0] = Matrix4x4.CreateTranslation(0, -mesh.Height / 2, 0) * Matrix4x4.CreateScale(r) * turn * Matrix4x4.CreateTranslation(p); w.Kith.Add(new KithDraw { Mesh = mesh, PartsAt = at, Centre = p, Radius = r * 1.7f, Alpha = a, Time = 0, FlashColor = Vector3.One });
    }
    void Arc(Vector2 o, float r, float w, float a0, float span, uint c, float a, int n, bool taper) { int b = f.VertexCount; uint q = Ui.C(c, a); for (int i = 0; i <= n; i++) { float k = i / (float)n, t = a0 + span * k, h = taper ? w * MathF.Sin(k * MathF.PI) : w; var d = new Vector2(MathF.Cos(t), MathF.Sin(t)); Dot(o + d * r, q); Dot(o + d * (r - h), q); } for (int i = 0; i < n; i++) { int e = b + i * 2; Tri(e, e + 1, e + 2); Tri(e + 1, e + 3, e + 2); } }
}

/// <summary>What moves and conditions look and sound like in the world. Every element has its own shapes and its own way of travelling; size and number say how strong the move is.</summary>
public sealed class BattleFx
{
    sealed class Shot { public Element E; public Actor From = null!, To = null!; public Vector3 A, B; public float T, Wait, Dur, W, Seed; public int N, Sent; public uint C, D; public uint? Two; public bool Dash, Gentle; }
    readonly Stage stage; readonly IGameHost host; readonly Motes fx; readonly List<Shot> shots = new(); readonly Dictionary<(Actor, Status), float> next = new(); readonly Dictionary<(Actor, Status), int> turn = new(); float clock; Actor? striker; float weight;
    /// <summary>Tells who fights beside someone, so a team-up can be seen coming from both. Without it the second light gathers out of the air.</summary>
    public Func<Actor, Actor?>? PartnerOf; public int Alive => fx.Count; public int Peak { get => fx.Peak; set => fx.Peak = value; }
    public BattleFx(Stage stage, IGameHost host) { this.stage = stage; this.host = host; fx = new(stage, host, 120); stage.Painters[0] = Draw; }

    /// <summary>Main and second colour, chosen so no two elements share both a hue and a shape.</summary>
    static (uint C, uint D) Tint(Element e) => e switch { Element.Fire => (0xF2682A, 0xFFE07A), Element.Water => (0x2E8FD6, 0xBDEBFF), Element.Plant => (0x5FA03A, 0xB9E06A), Element.Wind => (0x6FD8C0, 0xF0FFFA), Element.Earth => (0xA8743F, 0x6B4526), Element.Ice => (0x8CCBF5, 0xFFFFFF), Element.Shadow => (0x5A3AA8, 0xB08CFF), Element.Light => (0xFFD25A, 0xFFFBE0), Element.Storm => (0x5C8CFF, 0xFFF79A), Element.Metal => (0x8E9BAE, 0xF4F8FF), Element.Venom => (0xA046B8, 0xBFEA4A), Element.Mind => (0xF0689E, 0xFFD6E6), _ => (0xD9CDB4, 0xFFFDF4) };
    static Shape Form(Element e) => e switch { Element.Fire => Shape.Flame, Element.Water => Shape.Drop, Element.Plant => Shape.Leaf, Element.Wind => Shape.Crescent, Element.Earth => Shape.Rock, Element.Ice => Shape.Shard, Element.Shadow => Shape.Smoke, Element.Light => Shape.Star, Element.Storm => Shape.Streak, Element.Metal => Shape.Shard, Element.Venom => Shape.Bubble, Element.Mind => Shape.Ring, _ => Shape.Streak };
    /// <summary>0 for a nudge, 1 for the heaviest moves.</summary>
    static float Weight(Move m) => Math.Clamp((m.Power - 40) / 100f + m.Hold * .15f, 0, 1);
    static Vector3 Feet(Actor a) => new(a.Pos.X, a.GroundY + .06f, a.Pos.Z);

    /// <summary>How long after the last Cast what was thrown leaves its caster.</summary>
    public float Leaves { get; private set; }
    /// <summary>Starts a move. Returns how many seconds until it lands.</summary>
    public float Cast(Move m, Actor from, IReadOnlyList<Actor> to, bool teamedUp)
    {
        Leaves = (teamedUp ? .1f : 0) + (m.Kind == MoveKind.Support ? .2f : .06f + .12f * Weight(m));         float w = weight = Weight(m), wait = 0; striker = from; var (c, d) = Tint(m.Element); uint? two = null; host.Play(m.Kind == MoveKind.Physical ? Sfx.Step : Sfx.Cast);
        if (teamedUp)
        {
            wait = .1f; var (c2, d2) = Tint(m.TeamUp?.With ?? m.Element); two = c2; var pal = PartnerOf?.Invoke(from); if (pal is { Hidden: false } p) { p.Flash = .55f; p.FlashColor = MeshBuilder.Rgb(d2); fx.Add(Shape.Ground, Feet(p), default, p.Radius * 2 + .4f, .5f, c2, d2); for (int i = 0; i < 9; i++) fx.Send(i % 3 == 0 ? Shape.Star : Shape.Glow, p.Mid, from.Mid, .55f * (i % 2 * 2 - 1), .06f + .02f * w, .30f, c2, d2, i * .018f, .8f); }
            else for (int i = 0; i < 9; i++) { var o = fx.Out(); fx.Send(Shape.Glow, from.Mid + o * (from.Radius + .9f), from.Mid, .4f, .06f, .28f, c2, d2, i * .018f, .8f); } from.Flash = .4f; from.FlashColor = MeshBuilder.Rgb(c2); fx.Add(Shape.Ground, Feet(from), default, from.Radius * 2 + .6f, .5f, c2, d2, wait: .08f);
        }
        int far = to.Count(t => t != from); float share = far > 1 ? .75f : 1;
        if (m.Kind == MoveKind.Support)
        {
            float time = .48f + .14f * w; foreach (var t in to) { bool foe = Vector3.DistanceSquared(t.Pos, from.Pos) > 9; if (t != from) Launch(m.Element, from, t, wait, .34f, 0, (int)(8 * share), two, false, true); Rise(m.Element, t, t == from ? wait : wait + .22f, foe && t != from, to.Count > 2 ? .6f : 1); } if (to.Count == 0) Rise(m.Element, from, wait, false, 1); return MathF.Min(.7f, wait + time);
        }
        if (m.Kind == MoveKind.Physical)
        {
            float time = .26f + .12f * w; for (int i = 0; i < 4 + (int)(4 * w); i++) { var o = fx.Out(.15f); fx.Add(Shape.Smoke, Feet(from) + o * from.Radius * .6f, o * 1.2f, .09f + .05f * w, .4f, 0xCFC4AE, 0xCFC4AE, -.4f, end: 1.8f, alpha: .5f); } for (int i = 0; i < 4; i++) { float a = i * MathF.Tau / 4 + .4f; var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); var s = Form(m.Element); fx.Add(s is Shape.Smoke or Shape.Streak ? m.Element == Element.Storm ? Shape.Star : Shape.Glow : s, Feet(from) + o * (from.Radius + .1f), o * .5f + new Vector3(0, 1.5f, 0), s is Shape.Crescent or Shape.Ring ? .2f : .11f, .36f, c, d, 2, rot: a, spin: s is Shape.Leaf or Shape.Rock ? 7 : 0, hold: from.Pos); }
            foreach (var t in to) if (t != from) Launch(m.Element, from, t, wait, time, w, (int)((9 + 6 * w) * share), two, true, false); return wait + time;
        }
        float wind = .06f + .12f * w, fly = .26f + .12f * w; for (int i = 0; i < 5 + (int)(8 * w); i++) { var o = fx.Out(); fx.Send(Form(m.Element) is Shape.Smoke ? Shape.Glow : Form(m.Element), from.Mid + o * (from.Radius + .55f + .5f * w), from.Mid, .3f, .05f + .04f * w, wind + .1f, c, d, fx.U() * wind * .5f, .6f); }
        fx.Add(Shape.Glow, from.Mid, default, .16f + .30f * w, wind + .14f, c, d, end: 1.5f); foreach (var t in to) if (t != from) Launch(m.Element, from, t, wait + wind, fly, w, (int)((12 + 9 * w) * share), two, false, false); return wait + wind + fly;
    }
    void Launch(Element e, Actor from, Actor to, float wait, float dur, float w, int n, uint? two, bool dash, bool gentle) { var (c, d) = Tint(e); shots.Add(new Shot { E = e, From = from, To = to, A = from.Mid, B = to.Mid, Wait = wait, Dur = dur, W = w, N = Math.Max(5, n), C = c, D = d, Two = two, Dash = dash, Gentle = gentle, Seed = fx.U() * 6 }); }
    /// <summary>Where a shot is, by the way its element travels.</summary>
    static Vector3 Path(Shot s, float t)
    {
        var p = Vector3.Lerp(s.A, s.B, t); var d = s.B - s.A; var side = new Vector3(d.Z, 0, -d.X); side = side.LengthSquared() > 1e-4f ? Vector3.Normalize(side) : Vector3.UnitX; float hump = MathF.Sin(t * MathF.PI); if (s.Dash) return p + new Vector3(0, -.12f * hump, 0); if (s.Gentle) return p + new Vector3(0, hump * .8f, 0) + side * hump * .35f;
        return s.E switch
        {
            Element.Fire => p + new Vector3(0, hump * .55f, 0), Element.Water => p + side * MathF.Sin(t * 9.4f) * .28f + new Vector3(0, hump * .25f, 0), Element.Wind => p + side * hump * .25f, Element.Earth => new(p.X, s.From.GroundY + (s.To.GroundY - s.From.GroundY) * t + .15f, p.Z), Element.Shadow => p + side * hump * .85f - new Vector3(0, hump * .25f, 0), Element.Light => p + new Vector3(0, hump * 1.5f, 0),
            Element.Metal => p + side * hump * .5f, Element.Venom => p + new Vector3(0, hump * 1.15f, 0), Element.Plant => p + new Vector3(0, hump * .35f, 0), _ => p,
        };
    }
    void Trail(Shot s, int i, float t)
    {
        var p = Path(s, t); var go = Vector3.Normalize(s.B - s.A + new Vector3(1e-4f)); var side = Vector3.Normalize(Vector3.Cross(go, Vector3.UnitY)); float w = s.W, z = 1 + w * .9f; uint c = s.C, d = s.D;
        if (s.Two is { } two && i % 2 == 0) { float q = t * 13; var o = side * MathF.Cos(q) + Vector3.UnitY * MathF.Sin(q); fx.Add(Shape.Glow, p + o * (.24f + .12f * w), o * .4f, .07f * z, .34f, two, Ui.Mix(two, 0xFFFFFF, .6f)); }
        if (s.Dash) { var o = side * (i % 3 - 1) * (.16f + .16f * w) + new Vector3(0, fx.R() * .22f, 0); if (i % 2 == 0) { fx.Add(Shape.Streak, p + o, go * (7 + 4 * w), .055f * z, .26f, c, d, drag: 5); return; } var f = Form(s.E); if (f == Shape.Streak && s.E == Element.Storm) fx.Reach(Shape.Bolt, p - go * .3f, p + go * .4f + fx.Out() * .25f, .022f * z, .16f, c, d); else fx.Add(f, p + o, go * 1.5f + fx.Out(.4f) * .5f, .12f * z, .34f, c, d, f == Shape.Rock ? 5 : 0, rot: fx.U() * 6, spin: f is Shape.Leaf or Shape.Rock ? 9 : 0); return; }
        if (s.Gentle) { fx.Add(Form(s.E) is Shape.Smoke ? Shape.Glow : Form(s.E), p, fx.Out() * .25f, .07f, .4f, c, d, rot: fx.U() * 6, spin: 4); return; }
        switch (s.E)
        {
            case Element.Fire: fx.Add(Shape.Flame, p + fx.Out() * .08f, go * 1.2f + new Vector3(0, .9f, 0), (.13f + .03f * fx.R()) * z, .36f, c, d, rot: fx.U() * 6); if (i % 3 == 0) fx.Add(Shape.Smoke, p, new(0, .6f, 0), .15f * z, .45f, 0x4A3A3A, 0, end: 1.6f, alpha: .5f); break;
            case Element.Water: fx.Add(Shape.Drop, p + fx.Out() * .07f, go * 3 + fx.Out(.2f) * .6f, (.09f + .03f * fx.U()) * z, .36f, c, d, 4); if (i % 4 == 0) fx.Add(Shape.Bubble, p, fx.Out() * .3f, .08f * z, .4f, d, d); break;
            case Element.Plant: for (int k = 0; k < 2; k++) { if (k == 1 && i % 2 == 1) break; float q = t * 14 + k * MathF.PI; var o = side * MathF.Cos(q) + Vector3.UnitY * MathF.Sin(q); fx.Add(Shape.Leaf, p + o * (.20f + .14f * w), go * 1.4f + o * .5f, .10f * z, .42f, c, d, 1, rot: fx.U() * 6, spin: 8); } break;
            case Element.Wind: if (i % 2 == 0) fx.Add(Shape.Crescent, p + new Vector3(0, fx.R() * .16f, 0), go * 4, (.24f + .06f * fx.R()) * z, .24f, c, d, end: 1.3f, rot: Heading(go, p) + fx.R() * .35f); else fx.Add(Shape.Streak, p + side * fx.R() * .3f + new Vector3(0, fx.R() * .3f, 0), go * 9, .022f * z, .22f, c, d); break;
            case Element.Earth: fx.Add(Shape.Rock, p + side * fx.R() * .22f, new Vector3(fx.R() * .4f, 2.3f + 1.5f * w + fx.U(), fx.R() * .4f) + go * .6f, (.10f + .06f * fx.U()) * z, .48f, c, d, 9, .4f, .8f, fx.U() * 6, 6 * fx.R()); if (i % 2 == 0) fx.Add(Shape.Smoke, p, new(0, .4f, 0), .22f * z, .5f, 0xC2A27A, 0, end: 1.7f, alpha: .55f); break;
            case Element.Ice: fx.Add(i % 3 == 2 ? Shape.Star : Shape.Shard, p + side * (i % 3 - 1) * .17f + new Vector3(0, fx.R() * .12f, 0), go * (i % 3 == 2 ? .4f : 5), (i % 3 == 2 ? .07f : .13f) * z, .28f, c, d, drag: 3); break;
            case Element.Shadow: fx.Add(Shape.Smoke, p + fx.Out() * .1f, fx.Out(.1f) * .35f, .18f * z, .42f, i % 3 == 0 ? 0x7A52D8u : 0x1C1038u, 0, end: 1.4f, alpha: .95f); if (i % 3 == 0) fx.Add(Shape.Crescent, p, go, .16f * z, .3f, c, d, rot: fx.U() * 6, spin: 9); break;
            case Element.Light: fx.Add(Shape.Star, p + fx.Out() * .1f, fx.Out() * .3f, (.09f + .05f * fx.U()) * z, .42f, c, d, spin: 1); break;
            case Element.Storm: if (t < .35f) { if (i % 2 == 0) fx.Reach(Shape.Bolt, s.A + fx.Out() * .45f, s.A + fx.Out() * .3f, .02f * z, .12f, c, d); } else if (i % 3 == 0) fx.Reach(Shape.Bolt, s.A, s.B + fx.Out() * .18f, .035f * z, .17f, c, d); break;
            case Element.Metal: { int k = i % 2 * 2 - 1; var q = Vector3.Lerp(s.A, s.B, t) + side * MathF.Sin(t * MathF.PI) * .55f * k; fx.Add(Shape.Streak, q, go * 7, .08f * z, .3f, c, d, drag: 4); if (i % 3 == 0) fx.Add(Shape.Star, q, default, .10f * z, .25f, 0xFFB65A, d); break; }
            case Element.Venom: fx.Add(Shape.Bubble, p + fx.Out() * .12f, new Vector3(fx.R(), -.2f, fx.R()) * .5f, (.08f + .07f * fx.U()) * z, .45f, i % 3 == 0 ? d : c, d, 3); break;
            case Element.Mind: if (i % 2 == 0) fx.Add(Shape.Ring, p, go * .5f, (.26f + .12f * w) * (1 + .3f * MathF.Sin(t * 12)), .42f, c, d); else fx.Add(Shape.Glow, p, default, .06f * z, .3f, c, d); break;
            default: fx.Add(Shape.Streak, p + fx.Out() * .12f, go * 5, .05f * z, .26f, c, d, drag: 4); if (i % 4 == 0) fx.Add(Shape.Ring, p, go, .16f * z, .28f, d, d); break;
        }
    }
    float Heading(Vector3 go, Vector3 at) => stage.Project(at, out var a) && stage.Project(at + go * .2f, out var b) ? MathF.Atan2(b.Y - a.Y, b.X - a.X) : 0;
    /// <summary>The front of a shot, drawn afresh each frame.</summary>
    void Head(Shot s, float t)
    {
        if (s.Dash || s.Gentle || s.E is Element.Storm or Element.Earth or Element.Plant) return; var p = Path(s, t); float z = 1 + s.W * 1.1f, turn = clock * 9; Mote M(Shape k, float size, uint c, uint d, float rot = 0, float a = 1) => new() { S = k, P = p, V = Path(s, MathF.Min(1, t + .02f)) - Path(s, MathF.Max(0, t - .02f)), Size = size * z, Life = .5f, Max = 1, End = 1, C = c, D = d, Rot = rot, Alpha = a };
        switch (s.E) { case Element.Fire: fx.Paint(M(Shape.Glow, .26f, s.C, s.D)); fx.Paint(M(Shape.Flame, .22f, s.C, s.D, turn * .2f)); break; case Element.Water: fx.Paint(M(Shape.Drop, .20f, s.C, s.D)); break; case Element.Wind: fx.Paint(M(Shape.Crescent, .36f, s.C, s.D, Heading(s.B - s.A, p))); break; case Element.Ice: fx.Paint(M(Shape.Glow, .2f, s.C, s.D, 0, .7f)); fx.Paint(M(Shape.Shard, .24f, s.C, s.D)); break; case Element.Shadow: fx.Paint(M(Shape.Glow, .30f, s.C, 0x120A26)); fx.Paint(M(Shape.Glow, .16f, 0x120A26, 0x120A26)); break; case Element.Light: fx.Paint(M(Shape.Glow, .24f, s.C, s.D)); fx.Paint(M(Shape.Star, .26f, s.C, s.D, turn * .3f)); break; case Element.Metal: fx.Paint(M(Shape.Glow, .08f, s.C, s.D)); break; case Element.Venom: fx.Paint(M(Shape.Bubble, .22f, s.C, s.D)); fx.Paint(M(Shape.Glow, .09f, s.D, s.D)); break; case Element.Mind: fx.Paint(M(Shape.Ring, .30f, s.C, s.D)); fx.Paint(M(Shape.Glow, .12f, s.C, s.D)); break; default: fx.Paint(M(Shape.Glow, .16f, s.C, s.D)); break; }
    }
    /// <summary>A support move: a ring of its element on the ground, and its shapes climbing round whoever it helps, or sinking onto whoever it hinders.</summary>
    void Rise(Element e, Actor on, float wait, bool down, float share)
    {
        var (c, d) = Tint(e); float r = on.Radius + .3f, h = on.Top.Y - on.Pos.Y; int n = (int)(14 * share); var s = Form(e); if (s is Shape.Smoke) s = Shape.Glow; if (s is Shape.Streak) s = e == Element.Storm ? Shape.Star : Shape.Glow; var foot = Feet(on); fx.Add(Shape.Ground, foot, default, r * 1.9f, .7f, c, d, wait: wait); if (e is Element.Light) fx.Reach(Shape.Shaft, foot, foot + new Vector3(0, h + 1.2f, 0), .3f, .6f, c, d, wait);
        for (int i = 0; i < n; i++) { float a = i * MathF.Tau * 2 / n, k = i / (float)n; var p = on.Pos + new Vector3(MathF.Cos(a) * r, down ? h + .3f - k * .2f : .05f + k * .15f, MathF.Sin(a) * r); fx.Add(s, p, new Vector3(0, (down ? -1 : 1) * (h * .9f + .5f), 0), s switch { Shape.Ring => .2f, Shape.Crescent => .3f, _ => .15f } * (down ? .85f : 1), .62f, c, d, 0, .8f, .75f, fx.U() * 6, s is Shape.Leaf or Shape.Rock ? 5 : 0, wait + k * .22f, on.Pos, down ? -2.6f : 3.4f); }
    }

    /// <summary>A hit lands. Move is null for hurt that comes from a condition, recoil or a trait.</summary>
    public void Land(Move? m, Actor on, int damage, float multiplier)
    {
        bool big = multiplier > 1.1f, small = multiplier < .9f; host.Play(big ? Sfx.WeakSpot : small ? Sfx.Soft : Sfx.Hit); var p = on.Mid; float r = on.Radius;
        if (m is null) { for (int i = 0; i < 7; i++) { var o = fx.Out(); fx.Add(Shape.Streak, p + o * r * .5f, o * 2.2f, .03f, .3f, 0xC8503A, 0xFFB08A); } fx.Add(Shape.Glow, p, default, .16f, .25f, 0xE8703C, 0xFFD0A0, end: 1.5f); return; }
        float w = weight = Weight(m); var (c, d) = Tint(m.Element); if (small) { c = Ui.Mix(c, 0x8C8A90, .45f); d = Ui.Mix(d, 0xB8B4B4, .5f); } var away = striker is { } k && k != on ? p - k.Mid : Vector3.UnitZ; away.Y = 0; away = away.LengthSquared() > .01f ? Vector3.Normalize(away) : Vector3.UnitZ; var face = p - away * r * .8f;
        float z = (1 + .8f * w) * (big ? 1.3f : small ? .7f : 1); int n = (int)((10 + 9 * w) * (big ? 1.35f : small ? .45f : 1)); if (shots.Count > 0 && fx.Count > 60) n = n * 2 / 3;
        if (m.Kind == MoveKind.Physical) { int cuts = small ? 1 : 1 + (int)(w * 2.4f); for (int i = 0; i < cuts; i++) fx.Add(Shape.Slash, p + new Vector3(0, (i - (cuts - 1) / 2f) * .22f * z, 0), default, .75f * z, .30f, c, 0xFFFFFF, rot: -.62f + i * .12f, wait: i * .05f, end: 1); }
        else fx.Add(Shape.Glow, p, default, .17f * z, .22f, c, d, end: 1.6f, alpha: .75f);
        Burst(m.Element, on, p, away, n, z, c, d);
        if (big)
        {
            // A weak spot: a white-gold starburst bigger than the kith, whatever the element
            var back = fx.Behind(p); fx.Add(Shape.Star, p, default, .85f + .35f * w, .36f, 0xFFC23A, 0xFFF3B0, end: 1.4f, rot: .785f, spin: .5f, hold: back); fx.Add(Shape.Star, p, default, 1.15f + .45f * w, .32f, 0xFFD24A, 0xFFFFFF, end: 1.1f, hold: back); fx.Add(Shape.Ground, Feet(on), default, r * 2 + .9f + .5f * w, .42f, 0xFFD24A, 0xFFFFFF);
            for (int i = 0; i < 8; i++) { float a = i * MathF.Tau / 8 + .2f; var o = new Vector3(MathF.Cos(a) * away.Z, MathF.Sin(a), -MathF.Cos(a) * away.X); fx.Add(Shape.Streak, p + o * r * .8f, o * (6 + 3 * w), .045f, .32f, 0xFFC23A, 0xFFFFFF, drag: 4); } if (multiplier > 3) { fx.Add(Shape.Ground, Feet(on), default, r * 2 + 2.2f, .55f, c, 0xFFFFFF, wait: .08f); fx.Add(Shape.Star, p, default, .9f, .3f, c, 0xFFFFFF, end: 1.7f, rot: .39f, wait: .1f, hold: back); }
        }
        else if (small) { float a = Heading(-away, p); fx.Add(Shape.Crescent, face, -away * .5f, r * .6f + .28f, .42f, 0x8F8C98, 0xE6E3EA, rot: a, end: 1.15f); for (int i = 0; i < 4; i++) fx.Add(Shape.Streak, face, -away * 2.4f + fx.Out(.5f) * 1.4f, .022f, .3f, 0x9A97A2, 0xE6E3EA, 6); }
        if (w > .45f && !small) fx.Add(Shape.Ground, Feet(on), default, r * 2 + .9f * w, .5f, c, d);
    }
    void Burst(Element e, Actor on, Vector3 p, Vector3 away, int n, float z, uint c, uint d)
    {
        float r = on.Radius; var foot = Feet(on); float Ang(int i) => i * 2.4f;
        switch (e)
        {
            case Element.Fire: for (int i = 0; i < n; i++) { float a = Ang(i), q = r * (.5f + .7f * fx.U()); bool ember = i % 3 == 2; fx.Add(ember ? Shape.Star : Shape.Flame, foot + new Vector3(MathF.Cos(a) * q, .1f + fx.U() * r, MathF.Sin(a) * q), new Vector3(MathF.Cos(a) * .7f, ember ? 2.6f : 1.7f, MathF.Sin(a) * .7f) * (.7f + z * .3f), (ember ? .06f : .17f + .07f * fx.U()) * z, .5f + .15f * fx.U(), ember ? 0xFFB03Au : c, d, -.8f, rot: fx.U() * 6, wait: i % 3 * .03f, hold: on.Pos); } break;
            case Element.Water: fx.Add(Shape.Ground, foot, default, r + .9f * z, .5f, c, d); for (int i = 0; i < n; i++) { float a = Ang(i); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); fx.Add(i % 5 == 4 ? Shape.Bubble : Shape.Drop, p + o * r * .4f, o * (1.6f + fx.U()) + new Vector3(0, 2.6f + 1.6f * fx.U(), 0), (.09f + .05f * fx.U()) * z, .6f, c, d, 9, .5f, .7f); } break;
            case Element.Plant: for (int i = 0; i < n; i++) { var o = fx.Out(.4f); fx.Add(Shape.Leaf, p + o * r * .4f, o * (2.2f + 1.2f * fx.U()), (.12f + .05f * fx.U()) * z, .7f, i % 4 == 0 ? 0xE0568Eu : c, i % 4 == 0 ? 0xFFC0D8u : d, 1.6f, 2.4f, .7f, fx.U() * 6, 7 * fx.R()); } fx.Add(Shape.Ground, foot, default, r + .6f * z, .5f, c, d); break;
            case Element.Wind: for (int i = 0; i < n; i++) { float a = Ang(i), y = fx.U(); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); if (i % 2 == 0) fx.Add(Shape.Crescent, on.Pos + o * (r * .7f) + new Vector3(0, y * r * 2.2f, 0), new(0, .5f, 0), (.22f + .1f * fx.U()) * z, .45f, c, d, end: 1.2f, rot: a, spin: 11, wait: i * .012f, hold: on.Pos, orbit: 8); else fx.Add(Shape.Streak, p + o * r * .5f, new(o.Z * 4 + o.X * 2, 1, -o.X * 4 + o.Z * 2), .026f * z, .35f, c, d); } break;
            case Element.Earth: for (int i = 0; i < n; i++) { float a = Ang(i); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); if (i % 3 == 2) fx.Add(Shape.Smoke, foot + o * r, o * .9f + new Vector3(0, .5f, 0), .3f * z, .6f, 0xC2A27A, 0, end: 1.7f, alpha: .55f); else fx.Add(Shape.Rock, foot + o * r * .6f + new Vector3(0, .1f, 0), o * (1 + fx.U()) + new Vector3(0, 3.4f + 2 * fx.U(), 0), (.12f + .10f * fx.U()) * z, .7f, c, d, 11, .3f, .85f, fx.U() * 6, 7 * fx.R()); } break;
            case Element.Ice: for (int i = 0; i < n; i++) { float a = Ang(i); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); if (i % 2 == 0) fx.Add(Shape.Shard, foot + o * (r * .9f + .1f) + new Vector3(0, .12f, 0), o * .25f + new Vector3(0, .5f, 0), (.20f + .10f * fx.U()) * z, .6f, c, d, drag: 4, end: .8f, wait: i * .008f, hold: on.Pos); else fx.Add(i % 4 == 1 ? Shape.Star : Shape.Shard, p, fx.Out(.3f) * 3.4f, .09f * z, .45f, c, d, 3); } break;
            case Element.Shadow: for (int i = 0; i < n; i++) { var o = fx.Out(.1f); var at = p + o * (r + .7f * z); if (i % 2 == 0) fx.Send(Shape.Smoke, at, p, .4f, .19f * z, .42f, i % 4 == 0 ? 0x6A44CCu : 0x1A0E34u, 0, fx.U() * .08f, .9f); else fx.Send(Shape.Crescent, at, p, .3f, .15f * z, .4f, c, d, fx.U() * .08f, .4f, 8); } fx.Add(Shape.Ground, foot, default, r * 2 + .7f * z, .4f, 0x2A1754, d, wait: .26f); fx.Add(Shape.Glow, p, default, .24f * z, .5f, 0x2A1754, 0x120A26, end: .3f); break;
            case Element.Light: fx.Reach(Shape.Shaft, foot, foot + new Vector3(0, 4.2f, 0), .42f * z, .5f, c, d); for (int i = 0; i < n; i++) { float a = Ang(i); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); if (i % 5 == 0) fx.Reach(Shape.Shaft, foot + o * (r + .35f), foot + o * (r + .35f) + new Vector3(0, 1.6f + fx.U(), 0), .12f * z, .45f, c, d, .05f); else fx.Add(Shape.Star, p + o * r * .7f, o * 1.6f + new Vector3(0, 1.5f, 0), (.08f + .07f * fx.U()) * z, .6f, c, d, -.6f, spin: 1.5f); } fx.Add(Shape.Ground, foot, default, r + .8f * z, .5f, c, d); break;
            case Element.Storm: fx.Reach(Shape.Bolt, p + new Vector3(fx.R() * .6f, 3.6f, fx.R() * .6f), foot, .055f * z, .24f, c, d); for (int i = 0; i < n; i++) { if (i % 3 == 0) { var o = fx.Out(.1f); fx.Reach(Shape.Bolt, p + o * r * .4f, p + o * (r + .75f * z), .024f * z, .24f, c, d, fx.U() * .1f); } else fx.Add(Shape.Streak, p, fx.Out(.35f) * 5, .03f * z, .32f, c, d, 5); } break;
            case Element.Metal: for (int i = 0; i < 2; i++) fx.Add(Shape.Slash, p, default, .85f * z, .3f, c, d, rot: i == 0 ? .75f : -.75f, wait: i * .06f, end: 1); for (int i = 0; i < n; i++) if (i % 3 == 0) fx.Add(Shape.Shard, p, fx.Out(.4f) * 3.6f, .12f * z, .5f, c, d, 7, .6f, .8f, fx.U() * 6, 12); else fx.Add(Shape.Streak, p, fx.Out(.35f) * (3.5f + 2 * fx.U()), .026f, .42f, 0xFF9A3A, 0xFFF0C0, 9); break;
            case Element.Venom: for (int i = 0; i < n; i++) { float a = Ang(i); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); if (i % 4 == 3) fx.Add(Shape.Smoke, foot + o * r * .7f, new(0, .5f, 0), .32f * z, .7f, 0x5A2470, 0, end: 1.5f, alpha: .7f); else if (i % 2 == 0) fx.Add(Shape.Drop, p, o * 2 + new Vector3(0, 1.8f + fx.U(), 0), .10f * z, .55f, d, 0xEEFFB0, 9); else fx.Add(Shape.Bubble, p + o * r * .8f - new Vector3(0, .2f, 0), new(0, .9f + fx.U() * .6f, 0), (.09f + .09f * fx.U()) * z, .7f, c, d, -.2f, wait: fx.U() * .15f, end: 1.2f); } break;
            case Element.Mind: for (int i = 0; i < 3; i++) fx.Add(Shape.Ring, p, default, (r + .35f + i * .28f) * (.7f + .3f * z), .42f, i % 2 == 0 ? c : 0xB070F0, d, wait: i * .08f); for (int i = 0; i < n; i++) { float a = Ang(i); var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); fx.Add(i % 3 == 0 ? Shape.Ring : Shape.Glow, p + o * (r + .25f) + new Vector3(0, fx.R() * r, 0), default, i % 3 == 0 ? .12f : .055f * z, .5f, c, d, wait: i * .01f, hold: p, orbit: 5); } break;
            default: for (int i = 0; i < n; i++) { var o = fx.Out(.25f); if (i % 3 == 0) fx.Add(Shape.Smoke, p + o * r * .6f, o, .2f * z, .4f, 0xE0D6C0, 0, end: 1.6f, alpha: .6f); else fx.Add(Shape.Streak, p + o * r * .4f, o * 5.5f, .065f * z, .32f, c, d, drag: 4); } fx.Add(Shape.Star, p, default, .42f * z, .26f, 0xE8DCC0, 0xFFFFFF, end: 1.4f, rot: .5f, hold: fx.Behind(p)); break;
        }
    }

    enum Way { Up, Down, Round, Foot, Crown }
    /// <summary>How each condition shows: its shape, colours, the way it moves, and seconds between motes while it lasts.</summary>
    static (Shape S, uint C, uint D, Way Way, float Every) Look(Status s) => s switch
    {
        Status.Scorched => (Shape.Flame, 0xF2682A, 0xFFE07A, Way.Up, .5f), Status.Blighted => (Shape.Bubble, 0x5E6B10, 0xE6F070, Way.Up, .5f), Status.Chilled => (Shape.Star, 0x9BD3F0, 0xFFFFFF, Way.Down, .5f), Status.Slowed => (Shape.Drop, 0x9BB8D0, 0xE0EEF8, Way.Down, .5f), Status.Frozen => (Shape.Shard, 0x6FC0F5, 0xFFFFFF, Way.Foot, .5f),
        Status.Dazed => (Shape.Bubble, 0xA98BE8, 0xE6DAFF, Way.Crown, .5f), Status.Weary => (Shape.Drop, 0xB59A78, 0xEFE0C4, Way.Down, .5f), Status.Rooted => (Shape.Leaf, 0x4E7A34, 0x9CC860, Way.Foot, .5f), Status.Fading => (Shape.Smoke, 0x7A1E3A, 0, Way.Up, .5f), Status.Alone => (Shape.Ring, 0x4B4660, 0xF4F2FF, Way.Foot, .75f),
        Status.Mending => (Shape.Leaf, 0x6CC870, 0xE4FFD0, Way.Up, .5f), Status.Veiled => (Shape.Crescent, 0xC4BCAA, 0xFFFFFF, Way.Round, .5f), Status.Sheltered => (Shape.Shard, 0xF2CF63, 0xFFF8DC, Way.Round, .5f), Status.Eager => (Shape.Streak, 0xF5D02A, 0xFFFFE0, Way.Up, .5f), Status.Unmoored => (Shape.Fold, 0xBBA2F2, 0x8FE3EA, Way.Round, .5f), _ => (Shape.Glow, 0xA98BE8, 0xFFFFFF, Way.Up, .5f),
    };
    void Sign(Status s, Actor on, int i, int of, float size, float life, float at = 0)
    {
        var (k, c, d, way, _) = Look(s); float r = on.Radius, h = on.Top.Y - on.Pos.Y, a = of > 1 ? i * MathF.Tau / of : at; var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); float spin = k is Shape.Leaf or Shape.Fold ? 4 : 0, wait = of > 1 ? i % 4 * .05f : 0; if (k == Shape.Smoke) size *= 1.3f; if (k == Shape.Streak) size *= .55f; if (k is Shape.Crescent or Shape.Ring) size *= 1.7f;
        switch (way)
        {
            case Way.Up: fx.Add(k, on.Pos + o * (r * .85f) + new Vector3(0, h * (.15f + .4f * fx.U()), 0), new(0, (k == Shape.Streak ? 1.5f : .75f) * (of > 1 ? 1 : .8f), 0), size, life, c, d, drag: k == Shape.Streak ? .4f : 1.5f, end: of > 1 ? .4f : .9f, rot: fx.U() * 6, spin: spin, wait: wait, hold: on.Pos); break; case Way.Down: fx.Add(k, on.Pos + o * (r * .85f) + new Vector3(0, h + .15f, 0), new(0, -.7f, 0), size, life, c, d, .3f, .6f, .9f, 0, k == Shape.Star ? 2 : 0, wait, on.Pos); break;
            case Way.Round: fx.Add(k, on.Pos + o * (r + .25f) + new Vector3(0, h * (.25f + .5f * fx.U()), 0), new(0, .12f, 0), size, life, c, d, 0, 0, .9f, a, k == Shape.Shard ? 1.2f : 3, wait, on.Pos, 2.6f); break; case Way.Crown: fx.Add(k, on.Pos + o * (r * .6f) + new Vector3(0, h + .1f, 0), new(0, .22f, 0), size, life, c, d, 0, .3f, 1.3f, 0, 0, wait, on.Pos, 1.6f); break;
            default: if (k == Shape.Ring) fx.Add(Shape.Ground, Feet(on), default, r * (of > 1 ? 1.7f : 2.2f) + i % 3 * .15f, life, c, d, wait: wait * 2); else fx.Add(k, Feet(on) + o * (r + .1f) + new Vector3(0, .12f, 0), new Vector3(0, .35f, 0) + o * .08f, size * 1.4f, life, c, d, 0, 2, .95f, -1.3f + fx.R() * .4f, 0, wait, on.Pos); break;
        }
    }
    /// <summary>A condition begins or ends.</summary>
    public void Condition(Status s, Actor on, bool gone)
    {
        var (_, c, d, _, _) = Look(s); if (gone) { next.Remove((on, s)); turn.Remove((on, s)); for (int i = 0; i < 4; i++) { var o = fx.Out(.5f); fx.Add(Shape.Glow, on.Mid + o * on.Radius * .7f, o * .7f, .05f, .4f, c, d); } return; }
        int n = s == Status.Alone ? 3 : 11; for (int i = 0; i < n; i++) Sign(s, on, i, n, .11f, s == Status.Frozen ? .95f : .7f); fx.Add(Shape.Ground, Feet(on), default, on.Radius * 2 + .3f, .5f, c, d); next[(on, s)] = clock + 1;
    }
    /// <summary>Called every frame for each fighter with a condition, for something small and lasting around it.</summary>
    public void Linger(Status s, Actor on, float dt)
    {
        if (s == Status.None || on.Hidden || on.Fainting || fx.Count > 80) return; if (next.TryGetValue((on, s), out var at) && clock < at) return; if (at == 0) { next[(on, s)] = clock + fx.U() * .4f; return; } 
        // Two or three at a time, taking turns on the left and right of the side you can see, sized to the body they belong to
        next[(on, s)] = clock + Look(s).Every; int n = turn[(on, s)] = turn.GetValueOrDefault((on, s)) + 1; var see = host.View.CameraPos - on.Pos; float q = MathF.Atan2(see.Z, see.X) + (n % 2 == 0 ? 1 : -1) * (.55f + n * .37f % .8f); Sign(s, on, 0, 1, .14f * Math.Clamp(on.Radius / .38f, .8f, 1.9f), 1.35f, q);
    }
    public void Tick(float dt)
    {
        clock += dt; for (int i = shots.Count - 1; i >= 0; i--) { var s = shots[i]; if (s.Wait > 0) { s.Wait -= dt; continue; } s.T += dt / s.Dur; s.B = s.To.Mid; while (s.Sent < s.N && (s.Sent + .5f) / s.N <= s.T) { Trail(s, s.Sent, (s.Sent + .5f) / s.N); s.Sent++; } if (s.T >= 1) shots.RemoveAt(i); } fx.Tick(dt);
    }
    void Draw(ImDrawListPtr dl, bool front) { if (fx.Count == 0 && shots.Count == 0) return; fx.Begin(); fx.Draw(front); if (front) foreach (var s in shots) if (s.Wait <= 0) Head(s, MathF.Min(1, s.T)); fx.End(dl); }
    public void Clear() { shots.Clear(); next.Clear(); turn.Clear(); fx.Clear(); striker = null; }
}
