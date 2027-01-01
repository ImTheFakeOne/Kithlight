using System.Numerics; using Kithlight.Core; using Kithlight.Render;
/// <summary>Squares out of a file that somebody made from a real zone, for looking at on one's own machine. Such files and pictures of them never go into the repository. Without one this does nothing.</summary>
sealed class Dump : IMeadowSource
{
    public readonly Dictionary<(int, int), MeadowTile> Tiles = new(); public uint Territory { get; set; } = 1; /// <summary>Where the file has no square, one is made up out of the wide ones, so that the meadow goes on.</summary>
    public MeadowTile? Tile(int x, int z)
    {
        if (Tiles.TryGetValue((x, z), out var t) || made.TryGetValue((x, z), out t)) return t; if (!Wide.ContainsKey(((int)MathF.Floor(x / 4f), (int)MathF.Floor(z / 4f)))) return null; const int S = MeadowTile.Side; var g = new float[S * S]; var c = new byte[S * S]; var t2 = new uint[S * S]; var k = new MeadowKind[S * S]; float lo = 1e9f, hi = -1e9f;
        for (int i = 0; i < S * S; i++) { float a = x * 32 + Math.Min(i % S, 31.99f), b = z * 32 + Math.Min(i / S, 31.99f); var (w, at, u, v) = At(a, b); if (w == null) return null; int near = at + (u > .5f ? 1 : 0) + (v > .5f ? 33 : 0); g[i] = float.Lerp(float.Lerp(w.Ground[at], w.Ground[at + 1], u), float.Lerp(w.Ground[at + 33], w.Ground[at + 34], u), v); c[i] = (byte)float.Lerp(float.Lerp(w.Cover[at], w.Cover[at + 1], u), float.Lerp(w.Cover[at + 33], w.Cover[at + 34], u), v); t2[i] = w.Tint[near]; k[i] = w.Kind[near]; if (float.IsFinite(g[i])) { lo = MathF.Min(lo, g[i]); hi = MathF.Max(hi, g[i]); } else c[i] = 0; } if (hi < lo) lo = hi = 0;
        return made[(x, z)] = new() { X = x, Z = z, Low = lo, High = hi, Ground = g, Cover = c, Tint = t2, Kind = k };
    }
    readonly Dictionary<(int, int), MeadowTile> made = new(); public bool Coming(int x, int z) => false;
    public readonly Dictionary<(int, int), MeadowBroad> Wide = new(); MeadowBroad? IMeadowSource.Broad(int x, int z) => Wide.GetValueOrDefault((x, z));
    /// <summary>wide: a second file with the wide squares of the same zone, or nothing.</summary>
    public Dump(string path, string? wide = null)
    {
        if (wide != null) { Read(wide); foreach (var (k, t) in Tiles) Wide[k] = new() { X = t.X, Z = t.Z, Low = t.Low, High = t.High, Ground = t.Ground, Cover = t.Cover, Tint = t.Tint, Kind = t.Kind }; Tiles.Clear(); } Read(path);
    }
    void Read(string path)
    {
        using var r = new BinaryReader(File.OpenRead(path)); if (new string(r.ReadChars(4)) != "KMT1") throw new Exception("not a file of squares"); int n = r.ReadInt32(), side = r.ReadInt32(), all = side * side; for (int i = 0; i < n; i++)
        {
            int x = r.ReadInt32(), z = r.ReadInt32(); float lo = r.ReadSingle(), hi = r.ReadSingle(); int plants = r.ReadInt32(); var g = new float[all]; for (int k = 0; k < all; k++) g[k] = r.ReadSingle(); var c = r.ReadBytes(all); var t = new uint[all]; for (int k = 0; k < all; k++) t[k] = r.ReadUInt32(); var kind = r.ReadBytes(all); r.ReadBytes(plants * 44);
            Tiles[(x, z)] = new() { X = x, Z = z, Low = lo, High = hi, Ground = g, Cover = c, Tint = t, Kind = Array.ConvertAll(kind, k => (MeadowKind)k) };
        }
    }
    (MeadowTile? T, int I, float U, float V) At(float x, float z) { int a = (int)MathF.Floor(x / 32), b = (int)MathF.Floor(z / 32); if (!Tiles.TryGetValue((a, b), out var t)) { a = (int)MathF.Floor(x / 128); b = (int)MathF.Floor(z / 128); if (!Wide.TryGetValue((a, b), out var w)) return (null, 0, 0, 0); x = (x - a * 128) / 4; z = (z - b * 128) / 4; int p = Math.Min(31, (int)x), q = Math.Min(31, (int)z); return (new MeadowTile { X = a, Z = b, Ground = w.Ground, Cover = w.Cover, Tint = w.Tint, Kind = w.Kind }, q * 33 + p, x - p, z - q); } x -= a * 32; z -= b * 32; int i = Math.Min(31, (int)x), j = Math.Min(31, (int)z); return (t, j * 33 + i, x - i, z - j); }
    public float Height(float x, float z) { var (t, i, u, v) = At(x, z); if (t == null) return -1e4f; var g = t.Ground; float h = float.Lerp(float.Lerp(g[i], g[i + 1], u), float.Lerp(g[i + 33], g[i + 34], u), v); return float.IsNaN(h) ? -1e4f : h; }
    Vector3 Tint(float x, float z) { var (t, i, u, v) = At(x, z); if (t == null) return default; Vector3 C(int k) { uint c = t.Tint[k]; return c == 0 ? new(.3f, .28f, .22f) : new Vector3(c & 255, c >> 8 & 255, c >> 16 & 255) / 255; } return Vector3.Lerp(Vector3.Lerp(C(i), C(i + 1), u), Vector3.Lerp(C(i + 33), C(i + 34), u), v); }
    public float Cover(float x, float z) { var (t, i, _, _) = At(x, z); return t == null ? 0 : t.Cover[i] / 255f; }
    /// <summary>The bare ground, lit by the made-up land's sun.</summary>
    public (Vector3[], float[]) Trace(Land land, Vector3 eye, Func<float, float, Vector3> ray, int w, int h)
    {
        var px = new Vector3[w * h]; var z = new float[w * h]; Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                var d = ray((x + .5f) / w, (y + .5f) / h); float l = d.Length(), t = .1f, was = 0, hit = float.PositiveInfinity; for (int i = 0; i < 2500 && t * l < 1600; i++) { var p = eye + d * t; float up = p.Y - Height(p.X, p.Z); if (up < 0) { float a = was, b = t; for (int k = 0; k < 14; k++) { float m = (a + b) / 2; var q = eye + d * m; if (q.Y < Height(q.X, q.Z)) b = m; else a = m; } hit = b; break; } was = t; t += Math.Clamp(up * .3f, .05f, 3) / l + t * .0008f; }
                z[y * w + x] = hit; if (float.IsInfinity(hit)) { px[y * w + x] = land.Sky(d); continue; } var at = eye + d * hit; const float e = .5f; float hx = Height(at.X + e, at.Z) - Height(at.X - e, at.Z), hz = Height(at.X, at.Z + e) - Height(at.X, at.Z - e); var n = Vector3.Normalize(MathF.Abs(hx) + MathF.Abs(hz) > 50 ? Vector3.UnitY : new(-hx, 1, -hz)); var c = Tint(at.X, at.Z) * (.86f + .28f * Land.Noise(at.X * 7, at.Z * 7)) * (land.Amb * (.66f + .26f * n.Y) + land.SunC * .62f * Math.Clamp(Vector3.Dot(n, land.Sun) * .6f + .4f, 0, 1));
                px[y * w + x] = Vector3.Lerp(c, land.FogC, Math.Clamp((hit * l - land.FogFrom) / (land.FogTo - land.FogFrom), 0, 1) * land.FogMost);
            }
        }); return (px, z);
    }
}
