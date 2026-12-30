using System.IO.Compression; using System.Numerics;
/// <summary>Tiny software canvas used to look at what the game draws.</summary>
public sealed class Raster(int w, int h)
{
    public readonly int W = w, H = h; public readonly Vector3[] Px = new Vector3[w * h];
    public void Fill(Func<int, int, Vector3> f) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) Px[y * W + x] = f(x, y); }
    public static Vector4 U(uint c) => new((c & 255) / 255f, (c >> 8 & 255) / 255f, (c >> 16 & 255) / 255f, (c >> 24) / 255f);
    public void Tri(Vector2 a, Vector2 b, Vector2 c, uint ca, uint cb, uint cc, Vector2 ua = default, Vector2 ub = default, Vector2 uc = default, Func<Vector2, Vector4>? tex = null, Vector4? clip = null)
    {
        float A = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X); if (MathF.Abs(A) < 1e-6f || !float.IsFinite(A)) return; var cl = clip ?? new Vector4(0, 0, W, H); Vector4 A0 = U(ca), B0 = U(cb), C0 = U(cc);
        int x0 = (int)MathF.Max(MathF.Max(0, cl.X), MathF.Floor(MathF.Min(a.X, MathF.Min(b.X, c.X)))), x1 = (int)MathF.Min(MathF.Min(W, cl.Z) - 1, MathF.Ceiling(MathF.Max(a.X, MathF.Max(b.X, c.X)))), y0 = (int)MathF.Max(MathF.Max(0, cl.Y), MathF.Floor(MathF.Min(a.Y, MathF.Min(b.Y, c.Y)))), y1 = (int)MathF.Min(MathF.Min(H, cl.W) - 1, MathF.Ceiling(MathF.Max(a.Y, MathF.Max(b.Y, c.Y))));
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            float px = x + .5f, py = y + .5f, w0 = ((b.X - px) * (c.Y - py) - (b.Y - py) * (c.X - px)) / A, w1 = ((c.X - px) * (a.Y - py) - (c.Y - py) * (a.X - px)) / A, w2 = 1 - w0 - w1; if (w0 < 0 || w1 < 0 || w2 < 0 || (w0 == 0 && w1 == 0)) continue;
            var col = A0 * w0 + B0 * w1 + C0 * w2; if (tex != null) col *= tex(ua * w0 + ub * w1 + uc * w2); ref var d = ref Px[y * W + x]; d = Vector3.Lerp(d, new(col.X, col.Y, col.Z), Math.Clamp(col.W, 0, 1));
        }
    }
    public void Save(string path, int down = 1)
    {
        int w = W / down, h = H / down; using var ms = new MemoryStream(); using (var z = new ZLibStream(ms, CompressionLevel.Fastest, true)) { var row = new byte[w * 3 + 1]; for (int y = 0; y < h; y++) { for (int x = 0; x < w; x++) { var s = Vector3.Zero; for (int j = 0; j < down; j++) for (int i = 0; i < down; i++) s += Px[(y * down + j) * W + x * down + i]; s = Vector3.Clamp(s / (down * down), Vector3.Zero, Vector3.One) * 255; row[1 + x * 3] = (byte)s.X; row[2 + x * 3] = (byte)s.Y; row[3 + x * 3] = (byte)s.Z; } z.Write(row); } }
        using var f = File.Create(path); f.Write([137, 80, 78, 71, 13, 10, 26, 10]); void Chunk(string t, byte[] d) { var b = new byte[d.Length + 4]; System.Text.Encoding.ASCII.GetBytes(t).CopyTo(b, 0); d.CopyTo(b, 4); f.Write(BE(d.Length)); f.Write(b); uint c = ~0u; foreach (var x in b) { c ^= x; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1; } f.Write(BE((int)~c)); }
        static byte[] BE(int v) => [(byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v]; Chunk("IHDR", [.. BE(w), .. BE(h), 8, 2, 0, 0, 0]); Chunk("IDAT", ms.ToArray()); Chunk("IEND", []);
    }
}
