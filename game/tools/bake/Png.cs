using System.Buffers.Binary; using System.IO.Compression;
namespace Bake;
/// <summary>A picture made of palette numbers. 0 is see-through.</summary>
sealed class Pix(int w, int h)
{
    public readonly int W = w, H = h; public readonly int[] P = new int[w * h];
    public int this[int x, int y] { get => x < 0 || y < 0 || x >= W || y >= H ? 0 : P[y * W + x]; set { if (x >= 0 && y >= 0 && x < W && y < H) P[y * W + x] = value; } }
    public Pix Cut(int x, int y, int w, int h) { var o = new Pix(w, h); for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) o.P[j * w + i] = this[x + i, y + j]; return o; }
    public (int X0, int Y0, int X1, int Y1) Ink() { int a = W, b = H, c = -1, d = -1; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (P[y * W + x] != 0) { a = Math.Min(a, x); b = Math.Min(b, y); c = Math.Max(c, x); d = Math.Max(d, y); } return (a, b, c, d); }
    public void Blit(Pix s, int x, int y) { for (int j = 0; j < s.H; j++) for (int i = 0; i < s.W; i++) if (s.P[j * s.W + i] != 0) this[x + i, y + j] = s.P[j * s.W + i]; }
    public void Save(string file)
    {
        var used = P.Distinct().Where(i => i != 0).Order().ToList(); var map = used.Select((c, i) => (c, i)).ToDictionary(t => t.c, t => t.i + 1); map[0] = 0; int n = used.Count + 1, bits = n <= 4 ? 2 : n <= 16 ? 4 : 8, line = (W * bits + 7) / 8;
        if (n > 256) throw new Exception("Too many colours in " + file);
        var raw = new byte[(line + 1) * H]; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) raw[y * (line + 1) + 1 + x * bits / 8] |= (byte)(map[P[y * W + x]] << 8 - bits - x * bits % 8);
        using var o = File.Create(file); o.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]); var head = new byte[13]; BinaryPrimitives.WriteInt32BigEndian(head, W); BinaryPrimitives.WriteInt32BigEndian(head.AsSpan(4), H); head[8] = (byte)bits; head[9] = 3; Chunk(o, "IHDR", head);
        var pl = new byte[n * 3]; for (int i = 0; i < used.Count; i++) { uint c = Pal.Rgb[used[i]]; pl[i * 3 + 3] = (byte)(c >> 16); pl[i * 3 + 4] = (byte)(c >> 8); pl[i * 3 + 5] = (byte)c; } Chunk(o, "PLTE", pl); Chunk(o, "tRNS", [0]);
        using var z = new MemoryStream(); using (var d = new ZLibStream(z, CompressionLevel.SmallestSize, true)) d.Write(raw); Chunk(o, "IDAT", z.ToArray()); Chunk(o, "IEND", []);
    }
    static readonly uint[] crc = Enumerable.Range(0, 256).Select(i => { uint c = (uint)i; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ c >> 1 : c >> 1; return c; }).ToArray();
    static void Chunk(Stream o, string type, byte[] data) { var b = new byte[4]; BinaryPrimitives.WriteInt32BigEndian(b, data.Length); o.Write(b); var t = type.Select(c => (byte)c).ToArray(); o.Write(t); o.Write(data); uint c = 0xFFFFFFFF; foreach (var x in t.Concat(data)) c = crc[(c ^ x) & 255] ^ c >> 8; BinaryPrimitives.WriteUInt32BigEndian(b, ~c); o.Write(b); }
}
