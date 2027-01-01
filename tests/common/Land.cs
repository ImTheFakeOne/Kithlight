using System.Numerics; using Kithlight.Core;
/// <summary>A made-up piece of country for the meadow: hills, a road, a pond, bare rock, trees with shade below them, a wall, somebody standing about. What the game would have drawn before us, traced on the processor, and the squares a meadow is planted from. Nothing of it comes out of the game.</summary>
sealed class Land(MeadowKind? only = null, float hour = 12) : IMeadowSource
{
    /// <summary>The time of day: 12 is noon, 19 dusk, 0 night.</summary>
    public readonly float Hour = hour; public bool Night => Hour is < 5 or > 21; public bool Dusk => !Night && Hour > 17;
    public Vector3 Sun => Vector3.Normalize(Night ? new(-.35f, .9f, .25f) : Dusk ? new(-.86f, .30f, -.42f) : new(-.55f, .9f, .45f)); public Vector3 SunC => Night ? new(.46f, .52f, .74f) : Dusk ? new(1, .72f, .48f) : new(1, .95f, .86f); public Vector3 Amb => Night ? new(.40f, .43f, .58f) : Dusk ? new(.50f, .47f, .58f) : new(.60f, .62f, .70f);
    public Vector3 FogC => Night ? new(.10f, .13f, .24f) : Dusk ? new(.62f, .50f, .48f) : new(.66f, .74f, .80f); public float FogFrom = 45, FogTo = 420, FogMost = .55f;
    /// <summary>The air the picture really has, if that is not what we are told: thicker and thicker all the way, so much of it at 1000 yalms.</summary>
    public float? Haze; /// <summary>Lamps: where, how bright at a yalm. Nobody tells us of them, they are only to be seen in the picture.</summary>
    public readonly List<(Vector3 At, Vector3 Light)> Lamps = []; /// <summary>The land further than 250 yalms from the eye is drawn from points so many yalms apart, as games do. 0: as it is.</summary>
    public float Coarse; /// <summary>How far the picture goes.</summary>
    public float Most = 900;
    /// <summary>How the picture differs from what we think the light is: the zone's own exposure.</summary>
    public Vector3 Exposure = new(.92f, .96f, .90f);

    /// <summary>A land without grass: sand as far as one can see.</summary>
    public bool Sand;

    // --- The ground ---
    public static float Road(float x) => 9 * MathF.Sin(x * .021f) + 5 * MathF.Sin(x * .053f + 1) - 14; const float RoadWide = 2.3f;
    public static float Height(float x, float z)
    {
        float y = 3.2f * MathF.Sin(x * .019f + .6f) * MathF.Cos(z * .023f) + 1.5f * MathF.Sin(x * .047f - z * .031f + 2) + .45f * MathF.Sin(x * .13f + z * .11f) + .12f * MathF.Sin(x * .41f - z * .37f), d2 = (x - 70) * (x - 70) + (z + 95) * (z + 95); y += 17 * MathF.Exp(-d2 / 1500); float e2 = (x + 95) * (x + 95) + (z + 130) * (z + 130); y += 11 * MathF.Exp(-e2 / 2600); float p2 = (x - 34) * (x - 34) + (z + 30) * (z + 30); y -= 3.4f * MathF.Exp(-p2 / 90); float out2 = x * x + z * z; return out2 < 300 * 300 ? y : y + Beyond(x, z, MathF.Sqrt(out2));
    }
    /// <summary>What lies behind the near country: wide slopes, then mountains that rise to 1500 yalms from the middle.</summary>
    static float Beyond(float x, float z, float r) { float ridge = 1 - MathF.Abs(Noise(x / 560 + 7.7f, z / 560 + 3.1f) * 2 - 1), lumps = Noise(x / 190 + 1.3f, z / 190) * .8f + Noise(x / 71, z / 71 + 4.4f) * .2f; return Soft(300, 620, r) * (22 * (lumps - .35f) + 26 * ridge * ridge) + Soft(650, 1350, r) * (130 * ridge * ridge + 70 * lumps); }
    public const float Water = -1.1f; public static readonly Vector2 Pond = new(34, -30);
    static float Hash(int x, int z) { uint h = (uint)x * 374761393u + (uint)z * 668265263u; h = (h ^ h >> 13) * 1274126177u; return ((h ^ h >> 16) & 0xFFFF) / 65535f; }
    public static float Noise(float x, float z) { int i = (int)MathF.Floor(x), j = (int)MathF.Floor(z); x -= i; z -= j; x = x * x * (3 - 2 * x); z = z * z * (3 - 2 * z); return float.Lerp(float.Lerp(Hash(i, j), Hash(i + 1, j), x), float.Lerp(Hash(i, j + 1), Hash(i + 1, j + 1), x), z); }
    static float Soft(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    /// <summary>1 on the road, 0 off it.</summary>
    static float OnRoad(float x, float z) => 1 - Soft(RoadWide - .5f, RoadWide + .5f, MathF.Abs(z - Road(x)) + (Noise(x * .8f, z * .8f) - .5f) * .8f);
    static float Steep(float x, float z) { float dx = Height(x + .5f, z) - Height(x - .5f, z), dz = Height(x, z + .5f) - Height(x, z - .5f); return MathF.Sqrt(dx * dx + dz * dz); }
    static float Rock(float x, float z) => Soft(.62f, .78f, Steep(x, z) + (Noise(x * .3f, z * .3f) - .5f) * .2f);
    static bool InPond(float x, float z) => Vector2.DistanceSquared(new(x, z), Pond) < 30 * 30 && Height(x, z) < Water + .15f;
    public MeadowKind KindAt(float x, float z) { if (only is { } k) return k; float n = Noise(x * .013f + 9.3f, z * .013f + 2.2f) + .35f * MathF.Exp(-(x * x + z * z) / 1800); return n < .30f ? MeadowKind.Dry : n < .72f ? MeadowKind.Lush : MeadowKind.Forest; }
    /// <summary>What a plain grassy ground of this kind looks like, as the picture on it is painted.</summary>
    static Vector3 Soil(MeadowKind k) => k switch { MeadowKind.Dry => new(.345f, .295f, .175f), MeadowKind.Moor => new(.265f, .235f, .165f), MeadowKind.Forest => new(.205f, .215f, .115f), MeadowKind.Shore => new(.355f, .335f, .235f), MeadowKind.Snow => new(.62f, .64f, .66f), MeadowKind.Strange => new(.265f, .225f, .335f), _ => new(.255f, .270f, .130f) };
    Vector3 Grassy(float x, float z) { var a = Soil(KindAt(x - 4, z)); var b = Soil(KindAt(x + 4, z)); var c = Soil(KindAt(x, z + 4)); return (a + b + c) / 3 * (.86f + .28f * Noise(x * .12f, z * .12f)); }
    /// <summary>Soft ground that could carry something, whether a meadow stands on it or not. The road is paved.</summary>
    public float WildAt(float x, float z) { if (InPond(x, z)) return 0; foreach (var b in walls) if (x > b.A.X - .4f && x < b.B.X + .4f && z > b.A.Z - .4f && z < b.B.Z + .4f) return 0; float c = 1 - MathF.Max(OnRoad(x, z), Rock(x, z)); return c < .08f ? 0 : c; }
    Vector3 Plain(float x, float z) { var c = Sand ? new Vector3(.50f, .42f, .29f) * (.90f + .2f * Noise(x * .12f, z * .12f)) : Grassy(x, z); c = Vector3.Lerp(c, new(.40f, .345f, .25f), OnRoad(x, z)); c = Vector3.Lerp(c, new(.37f, .355f, .33f), Rock(x, z)); return InPond(x, z) ? new(.20f, .19f, .14f) : c; }
    public float CoverAt(float x, float z) { if (Sand || InPond(x, z) || Height(x, z) < Water + .3f && Vector2.DistanceSquared(new(x, z), Pond) < 900) return 0; float c = 1 - MathF.Max(OnRoad(x, z), Rock(x, z)); foreach (var b in walls) if (x > b.A.X - .4f && x < b.B.X + .4f && z > b.A.Z - .4f && z < b.B.Z + .4f) return 0; c *= Soft(.10f, .22f, Noise(x * .07f + 3, z * .07f + 9)); return c < .08f ? 0 : c; }

    // --- What stands on it ---
    public static readonly (Vector3 A, Vector3 B)[] walls = [(new(-22, -3, -19), new(-13, 6, -18.2f)), (new(-22, -3, -27), new(-21.2f, 5, -19))];
    /// <summary>Trees: where, how high, how wide.</summary>
    public static readonly Vector4[] Trees = MakeTrees(); static Vector4[] MakeTrees() { var l = new List<Vector4> { new(-9, 0, -30, 9), new(15, 0, -43, 11), new(-27, 0, -46, 10), new(22, 0, -8, 9) }; for (int i = 0; i < 46; i++) { float x = Hash(i, 5) * 380 - 190, z = -Hash(i, 9) * 230 + 8; if (MathF.Abs(z - Road(x)) < 6 || Vector2.Distance(new(x, z), new(0, 0)) < 26 || Vector2.Distance(new(x, z), Pond) < 14) continue; l.Add(new(x, 0, z, 7 + 6 * Hash(i, 13))); } return [.. l]; }
    /// <summary>Somebody standing about, feet at the ground: x, z.</summary>
    public Vector2? Person = new(.9f, 1.4f);
    public readonly record struct Hit(float T, Vector3 N, int What);
    public Hit Trace(Vector3 o, Vector3 d, float most = 900)
    {
        float Height(float x, float z) { float y = Land.Height(x, z); if (Coarse <= 0) return y; float far = MathF.Sqrt((x - o.X) * (x - o.X) + (z - o.Z) * (z - o.Z)), on = Soft(230, 270, far); return on <= 0 ? y : y + (Rough(x, z) - y) * on; }
        var h = new Hit(float.PositiveInfinity, default, 0); void Take(float t, Vector3 n, int w) { if (t > 1e-3f && t < h.T) h = new(t, n, w); }
        void Ball(Vector3 c, Vector3 r, int w) { var q = (o - c) / r; var e = d / r; float A = e.LengthSquared(), B = Vector3.Dot(q, e), D = B * B - A * (q.LengthSquared() - 1); if (D < 0) return; float t = (-B - MathF.Sqrt(D)) / A; Take(t, Vector3.Normalize((q + e * t) / r), w); }
        void Pole(Vector3 c, float r, float high, int w) { float ox = o.X - c.X, oz = o.Z - c.Z, A = d.X * d.X + d.Z * d.Z, B = ox * d.X + oz * d.Z, D = B * B - A * (ox * ox + oz * oz - r * r); if (D < 0 || A < 1e-9f) return; float t = (-B - MathF.Sqrt(D)) / A, y = o.Y + d.Y * t; if (y > c.Y - 1 && y < c.Y + high) Take(t, Vector3.Normalize(new(ox + d.X * t, 0, oz + d.Z * t)), w); }
        foreach (var t in Trees) { float dx = t.X - o.X, dz = t.Z - o.Z, along = (dx * d.X + dz * d.Z) / MathF.Max(1e-9f, d.X * d.X + d.Z * d.Z); var near = new Vector2(dx - d.X * along, dz - d.Z * along); if (near.LengthSquared() > t.W * t.W * .25f) continue; var foot = new Vector3(t.X, Height(t.X, t.Z), t.Z); Pole(foot, .028f * t.W, t.W * .6f, 4); Ball(foot + new Vector3(0, t.W * .72f, 0), new Vector3(.36f, .30f, .36f) * t.W, 5); Ball(foot + new Vector3(t.W * .17f, t.W * .56f, t.W * .08f), new Vector3(.24f, .17f, .24f) * t.W, 5); Ball(foot + new Vector3(-t.W * .19f, t.W * .60f, -t.W * .05f), new Vector3(.23f, .18f, .23f) * t.W, 5); }
        foreach (var (a, b) in walls) { var t0 = (a - o) / d; var t1 = (b - o) / d; var lo = Vector3.Min(t0, t1); var hi = Vector3.Max(t0, t1); float s = MathF.Max(lo.X, MathF.Max(lo.Y, lo.Z)), e = MathF.Min(hi.X, MathF.Min(hi.Y, hi.Z)); if (s < e) Take(s, s == lo.X ? new(-MathF.Sign(d.X), 0, 0) : s == lo.Y ? new(0, -MathF.Sign(d.Y), 0) : new(0, 0, -MathF.Sign(d.Z)), 3); }
        if (Person is { } at) { float y = Height(at.X, at.Y); var c = new Vector3(at.X, y, at.Y); Pole(c + new Vector3(0, .0f, 0), .21f, 1.25f, 6); Ball(c + new Vector3(0, 1.25f, 0), new(.21f, .22f, .21f), 6); Ball(c + new Vector3(0, 1.58f, 0), new(.15f, .18f, .15f), 7); }
        float l = d.Length(), end = MathF.Min(most, h.T * l) / l, step = 0, t2 = .05f; if (o.Y + d.Y * .05f < Height(o.X, o.Z)) return h; for (int i = 0; i < 2500 && t2 < end; i++) { var p = o + d * t2; float up = p.Y - Height(p.X, p.Z); if (up < 0) { float a = t2 - step, b = t2; for (int k = 0; k < 14; k++) { float m = (a + b) / 2; var q = o + d * m; if (q.Y < Height(q.X, q.Z)) b = m; else a = m; } Take(b, Up(o.X + d.X * b, o.Z + d.Z * b), 1); break; } if (up > 30 && d.Y > 0 && most <= 900 || up > 300 && d.Y > 0) break; step = MathF.Max(.04f + t2 * .0015f, up * .45f) / l + t2 * .0012f; t2 += step; }
        return h;
    }
    float Rough(float x, float z) { float u = x / Coarse, v = z / Coarse; int i = (int)MathF.Floor(u), j = (int)MathF.Floor(v); u -= i; v -= j; float H(int a, int b) => Land.Height(a * Coarse, b * Coarse); return float.Lerp(float.Lerp(H(i, j), H(i + 1, j), u), float.Lerp(H(i, j + 1), H(i + 1, j + 1), u), v); }
    public static Vector3 Up(float x, float z) => Vector3.Normalize(new(Height(x - .2f, z) - Height(x + .2f, z), .4f, Height(x, z - .2f) - Height(x, z + .2f)));
    public Vector3 Sky(Vector3 d) { float up = MathF.Max(0, Vector3.Normalize(d).Y); return Night ? Vector3.Lerp(new(.12f, .15f, .27f), new(.03f, .04f, .10f), up * 1.5f) : Dusk ? Vector3.Lerp(new(.78f, .58f, .46f), new(.34f, .36f, .52f), up * 1.9f) : Vector3.Lerp(new(.70f, .78f, .83f), new(.36f, .55f, .76f), up * 1.8f); }
    /// <summary>How much sun a place gets: none below trees and behind walls.</summary>
    public float Open(Vector3 p) { var s = Sun; float lit = 1; foreach (var t in Trees) { var c = new Vector3(t.X, Height(t.X, t.Z) + t.W * .68f, t.Z) - p; float on = Vector3.Dot(c, s); if (on < 0) continue; float q = (c - s * on).Length() / (t.W * .36f); if (q < 1.15f) lit = MathF.Min(lit, .12f + .88f * Soft(.72f, 1.15f, q + .18f * (Noise(p.X * 1.7f, p.Z * 1.7f) - .5f))); } foreach (var (a, b) in walls) { var t0 = (a - p) / s; var t1 = (b - p) / s; var lo = Vector3.Min(t0, t1); var hi = Vector3.Max(t0, t1); float q = MathF.Max(lo.X, MathF.Max(lo.Y, lo.Z)), e = MathF.Min(hi.X, MathF.Min(hi.Y, hi.Z)); if (q < e && e > 0) lit = 0; } return lit; }
    public Vector3 Shade(Vector3 o, Vector3 d, in Hit h)
    {
        if (h.What == 0) return Sky(d); var p = o + d * h.T; float n1 = Noise(p.X * 2.3f, p.Z * 2.3f), n2 = Noise(p.X * 9, p.Z * 9), n3 = Noise((p.X + p.Z) * 6, p.Y * 6), far = h.T * d.Length(), fine = MathF.Min(1, 25 / far); Vector3 b;
        switch (h.What) { case 1: if (InPond(p.X, p.Z)) { b = new(.16f, .22f, .22f); break; } b = Plain(p.X, p.Z) * (1 + ((n1 - .5f) * .22f + (n2 - .5f) * .26f) * fine); break; case 3: b = new Vector3(.44f, .41f, .37f) * (p.Y / .5f % 1 is > .9f or < 0 && p.Y / .5f % 1 > -.1f ? .7f : .85f + .25f * n3); break; case 4: b = new(.27f, .22f, .17f); break; case 5: b = new Vector3(.22f, .28f, .12f) * (.75f + .5f * n3); break; case 6: b = new(.28f, .22f, .36f); break; default: b = new(.70f, .54f, .44f); break; }
        float lit = Math.Clamp(Vector3.Dot(h.N, Sun) * .6f + .4f, 0, 1); if (h.What is 1 or 3) lit *= Open(p); var c = b * (Amb * (.66f + .26f * h.N.Y) + SunC * .62f * lit) * (Night ? .62f : 1) * Exposure; foreach (var (at, light) in Lamps) { var v = at - p; float q = v.LengthSquared(); c += b * light * (Math.Clamp(Vector3.Dot(h.N, v) / MathF.Sqrt(q) * .7f + .3f, 0, 1) / (1 + q * .25f)); } if (Haze is { } z) return Vector3.Lerp(c, FogC, 1 - MathF.Exp(MathF.Log(1 - z) * far / 1000)); return Vector3.Lerp(c, FogC, Math.Clamp((far - FogFrom) / (FogTo - FogFrom), 0, 1) * FogMost);
    }

    /// <summary>Looks whether the meadow is really there. Of the ground that may be overgrown within 40 yalms: how much of it has something on it, how the barest patch of four by four yalms does, and the mean colour of what grows. Eye and rays as the picture was made; `but`: a round place (x, z, radius) that doesn't count. Rims don't count either: beside water and roads the grass is meant to be thin.</summary>
    public (float All, float Worst, Vector3 Mean, int Patches) Grown(Vector3 eye, Func<float, float, Vector3> ray, int w, int h, float[] z, Func<int, bool> changed, Func<int, Vector3> colour, Vector3 but = default)
    {
        int all = 0, on = 0; var sum = Vector3.Zero; var patch = new Dictionary<(int, int), (int On, int All)>(); for (int i = 0; i < z.Length; i += 3)
        {
            if (!(z[i] < 40)) continue; var p = eye + ray((i % w + .5f) / w, (i / w + .5f) / h) * z[i]; if (Vector3.Distance(p, eye) is > 40 or < 2.5f || MathF.Abs(p.Y - Height(p.X, p.Z)) > .04f || CoverAt(p.X, p.Z) < .97f || CoverAt(p.X + 1.3f, p.Z) < .9f || CoverAt(p.X - 1.3f, p.Z) < .9f || CoverAt(p.X, p.Z + 1.3f) < .9f || CoverAt(p.X, p.Z - 1.3f) < .9f || Vector2.Distance(new(p.X, p.Z), new(but.X, but.Y)) < but.Z) continue;
            bool c = changed(i); all++; if (c) { on++; sum += colour(i); } var k = ((int)MathF.Floor(p.X / 4), (int)MathF.Floor(p.Z / 4)); var q = patch.GetValueOrDefault(k); patch[k] = (q.On + (c ? 1 : 0), q.All + 1);
        }
        var big = patch.Values.Where(q => q.All > 150).ToList(); return (on / (float)Math.Max(1, all), big.Count == 0 ? 0 : big.Min(q => q.On / (float)q.All), sum / Math.Max(1, on), big.Count);
    }

    // --- The squares ---
    public uint Territory { get; set; } = 1; public Vector3 Home; public int Asked; readonly System.Collections.Concurrent.ConcurrentDictionary<(int, int), MeadowTile> made = new(); /// <summary>For tests: squares that will never come.</summary>
    public Func<int, int, bool>? Missing; public Action<MeadowTile>? Change;
    public bool Coming(int x, int z) => Missing?.Invoke(x, z) != true;
    public MeadowTile? Tile(int x, int z)
    {
        Asked++; if (Missing?.Invoke(x, z) == true) return null; return made.GetOrAdd((x, z), q =>
        {
            const int S = MeadowTile.Side; var g = new float[S * S]; var c = new byte[S * S]; var t = new uint[S * S]; var k = new MeadowKind[S * S]; var w = new byte[S * S]; float lo = 1e9f, hi = -1e9f; for (int j = 0; j < S; j++) for (int i = 0; i < S; i++) { float wx = q.Item1 * 32 + i - Home.X, wz = q.Item2 * 32 + j - Home.Z, y = Height(wx, wz) + Home.Y; int n = j * S + i; g[n] = y; lo = MathF.Min(lo, y); hi = MathF.Max(hi, y); c[n] = (byte)(CoverAt(wx, wz) * 255); w[n] = (byte)(WildAt(wx, wz) * 255); var b = Plain(wx, wz); t[n] = (uint)(b.X * 255 + .5f) | (uint)(b.Y * 255 + .5f) << 8 | (uint)(b.Z * 255 + .5f) << 16 | 255u << 24; k[n] = KindAt(wx, wz); }
            var tile = new MeadowTile { X = q.Item1, Z = q.Item2, Low = lo, High = hi, Ground = g, Cover = c, Tint = t, Kind = k, Wild = w }; Change?.Invoke(tile); return tile;
        });
    }
    /// <summary>The wide squares, for what lies far off. Off: as if nobody had made any.</summary>
    public bool Wide = true; readonly System.Collections.Concurrent.ConcurrentDictionary<(int, int), MeadowBroad> wide = new(); bool IMeadowSource.BroadComing(int x, int z) => Wide;
    MeadowBroad? IMeadowSource.Broad(int x, int z)
    {
        if (!Wide) return null; return wide.GetOrAdd((x, z), q =>
        {
            const int S = MeadowBroad.Side; var g = new float[S * S]; var c = new byte[S * S]; var t = new uint[S * S]; var k = new MeadowKind[S * S]; float lo = 1e9f, hi = -1e9f; for (int j = 0; j < S; j++) for (int i = 0; i < S; i++) { float wx = q.Item1 * 128f + i * 4 - Home.X, wz = q.Item2 * 128f + j * 4 - Home.Z, y = Height(wx, wz) + Home.Y; int n = j * S + i; g[n] = y; lo = MathF.Min(lo, y); hi = MathF.Max(hi, y); c[n] = (byte)((CoverAt(wx, wz) * 2 + CoverAt(wx + 1.5f, wz + .7f) + CoverAt(wx - .8f, wz - 1.4f)) / 4 * 255); var b = Plain(wx, wz); t[n] = (uint)(b.X * 255 + .5f) | (uint)(b.Y * 255 + .5f) << 8 | (uint)(b.Z * 255 + .5f) << 16 | 255u << 24; k[n] = KindAt(wx, wz); }
            return new MeadowBroad { X = q.Item1, Z = q.Item2, Low = lo, High = hi, Ground = g, Cover = c, Tint = t, Kind = k };
        });
    }
    public Kithlight.Render.SceneLight Light => new() { SunDir = Sun, SunColour = SunC, Ambient = Amb, FogColour = FogC, FogStart = FogFrom, FogEnd = FogTo, FogMost = FogMost };
}
