using System.Numerics;
/// <summary>A little corner of a zone, traced on the processor: what the game would have drawn before us, and the truth to check against. Everything stands around Home, far from the middle of the world.</summary>
sealed class Scene(Vector3 home, bool night = false)
{
    public readonly Vector3 Home = home, Sun = Vector3.Normalize(night ? new Vector3(-.3f, .9f, .2f) : new Vector3(-.55f, .9f, .45f)); public readonly bool Night = night;
    /// <summary>The haze: where it starts, how long it takes, how much there is at the most.</summary>
    public Vector3 Air = new(18, 70, .8f);
    public record struct Hit(float T, Vector3 N, int What);
    // Ground, a slope to the right, steps to the left, a wall with an end to it, a pillar, somebody.
    static readonly (Vector3 A, Vector3 B, int What)[] boxes = [(new(-9, 0, -4), new(-3.2f, .22f, 3), 2), (new(-9, 0, -4), new(-3.8f, .44f, 3), 2), (new(-9, 0, -4), new(-4.4f, .66f, 3), 2), (new(-9, 0, -4), new(-5, .88f, 3), 2), (new(-1.2f, 0, -4.4f), new(3.2f, 2.6f, -4), 3), (new(4.6f, 0, -1.3f), new(5.1f, 3.2f, -.8f), 4)];
    static readonly (Vector3 A, Vector3 B, float R, int What)[] pills = [(new(1.1f, .32f, 1.6f), new(1.1f, 1.15f, 1.6f), .24f, 5), (new(1.1f, 1.52f, 1.6f), new(1.1f, 1.54f, 1.6f), .16f, 6)];
    static readonly Vector3 slopeN = Vector3.Normalize(new(-.32f, 1, 0)), slopeP = new(5.6f, 0, 0);
    public static float Floor(float x, float z) { float y = MathF.Max(0, (x - 5.6f) * .32f); foreach (var (a, b, w) in boxes) if (w == 2 && x > a.X && x < b.X && z > a.Z && z < b.Z) y = MathF.Max(y, b.Y); return y; }
    public static Hit Trace(Vector3 o, Vector3 d)
    {
        var h = new Hit(float.PositiveInfinity, default, 0); void Take(float t, Vector3 n, int w) { if (t > 1e-3f && t < h.T) h = new(t, n, w); }
        if (d.Y < 0) Take(-o.Y / d.Y, Vector3.UnitY, 1); { float q = Vector3.Dot(d, slopeN); if (q < 0) { float t = Vector3.Dot(slopeP - o, slopeN) / q; if ((o + d * t).X < 30) Take(t, slopeN, 1); } }
        foreach (var (a, b, w) in boxes) { var t0 = (a - o) / d; var t1 = (b - o) / d; var lo = Vector3.Min(t0, t1); var hi = Vector3.Max(t0, t1); float s = MathF.Max(lo.X, MathF.Max(lo.Y, lo.Z)), e = MathF.Min(hi.X, MathF.Min(hi.Y, hi.Z)); if (s < e) Take(s, s == lo.X ? new(-MathF.Sign(d.X), 0, 0) : s == lo.Y ? new(0, -MathF.Sign(d.Y), 0) : new(0, 0, -MathF.Sign(d.Z)), w); }
        foreach (var (a, b, r, w) in pills) { var ab = b - a; float l = ab.Length(); var u = ab / l; var oa = o - a; var dp = d - u * Vector3.Dot(d, u); var op = oa - u * Vector3.Dot(oa, u); float A = dp.LengthSquared(), B = Vector3.Dot(op, dp), C = op.LengthSquared() - r * r, D = B * B - A * C; if (D >= 0) { float t = (-B - MathF.Sqrt(D)) / A, y = Vector3.Dot(oa + d * t, u); if (y >= 0 && y <= l) Take(t, Vector3.Normalize(op + dp * t), w); } foreach (var c in new[] { a, b }) { var oc = o - c; float dd = d.LengthSquared(), bb = Vector3.Dot(oc, d), q = bb * bb - dd * (oc.LengthSquared() - r * r); if (q >= 0) { float t = (-bb - MathF.Sqrt(q)) / dd; Take(t, Vector3.Normalize(oc + d * t), w); } } }
        return h;
    }
    static float Noise(Vector2 p) { static float H(float x, float y) { float s = MathF.Sin(x * 127.1f + y * 311.7f) * 43758.547f; return s - MathF.Floor(s); } var i = new Vector2(MathF.Floor(p.X), MathF.Floor(p.Y)); var f = p - i; f = f * f * (new Vector2(3) - 2 * f); return float.Lerp(float.Lerp(H(i.X, i.Y), H(i.X + 1, i.Y), f.X), float.Lerp(H(i.X, i.Y + 1), H(i.X + 1, i.Y + 1), f.X), f.Y); }
    public Vector3 FogC => Night ? new(.10f, .13f, .24f) : new(.66f, .74f, .80f);
    public Vector3 Shade(Vector3 o, Vector3 d, Hit h)
    {
        float up = Vector3.Normalize(d).Y; var sky = Night ? Vector3.Lerp(new(.12f, .15f, .27f), new(.03f, .04f, .10f), MathF.Max(0, up) * 1.5f) : Vector3.Lerp(new(.70f, .78f, .83f), new(.36f, .55f, .76f), MathF.Max(0, up) * 1.8f); if (h.What == 0) return sky;
        var p = o + d * h.T; float n1 = Noise(new(p.X * 3, p.Z * 3)), n2 = Noise(new(p.X * 11 + 3, p.Z * 11)), n3 = Noise(new((p.X + p.Z) * 9, p.Y * 9)); Vector3 b = h.What switch { 1 => Vector3.Lerp(new(.30f, .38f, .20f), new(.46f, .44f, .28f), n1 * .7f + n2 * .3f), 2 or 4 => new Vector3(.52f, .49f, .44f) * (.85f + .2f * n3 + .1f * n2), 3 => new Vector3(.50f, .43f, .37f) * (((int)MathF.Floor(p.Y / .3f) % 2 * .25f + p.X / .6f) % 1 is > .95f or < 0 || p.Y / .3f % 1 > .9f ? .62f : .85f + .25f * n3), 5 => new(.30f, .22f, .38f), _ => new(.72f, .54f, .44f) };
        float lit = MathF.Max(0, Vector3.Dot(h.N, Sun)); if (lit > 0 && Trace(p + h.N * .004f, Sun).What != 0) lit = 0; var c = Night ? b * (new Vector3(.24f, .28f, .44f) * (.75f + .25f * h.N.Y) + new Vector3(.30f, .34f, .50f) * lit) : b * (new Vector3(.46f, .50f, .60f) * (.75f + .25f * h.N.Y) + new Vector3(.98f, .90f, .74f) * lit * .85f); float dist = h.T * d.Length(); return Vector3.Lerp(c, FogC, Math.Clamp((dist - Air.X) / Air.Y, 0, 1) * Air.Z);
    }
}
/// <summary>A camera like the game's: far away is 0, near is 1.</summary>
readonly struct Cam
{
    public readonly Matrix4x4 VP; public readonly Vector3 Eye; readonly Vector3 f, r, u; readonly float tx, ty; public const float Near = .1f, Far = 10000;
    public Cam(Vector3 eye, Vector3 at, int w, int h, float fov = .78f, bool reversed = true)
    {
        Eye = eye; f = Vector3.Normalize(at - eye); r = Vector3.Normalize(Vector3.Cross(f, Vector3.UnitY)); u = Vector3.Cross(r, f); ty = MathF.Tan(fov / 2); tx = ty * w / h; float a = reversed ? -Near / (Far - Near) : Far / (Far - Near), b = reversed ? Near * Far / (Far - Near) : -Near * Far / (Far - Near);
        VP = Matrix4x4.CreateLookAt(eye, at, Vector3.UnitY) * new Matrix4x4(1 / tx, 0, 0, 0, 0, 1 / ty, 0, 0, 0, 0, -a, -1, 0, 0, b, 0);
    }
    /// <summary>A ray whose length counts straight ahead, so a hit's T is its depth.</summary>
    public Vector3 Ray(float x, float y) => f + r * ((x * 2 - 1) * tx) + u * ((1 - y * 2) * ty);
    public float Z(float w, bool reversed = true) => float.IsInfinity(w) ? reversed ? 0 : 1 : reversed ? Near / (Far - Near) * (Far / w - 1) : Far / (Far - Near) * (1 - Near / w);
}
