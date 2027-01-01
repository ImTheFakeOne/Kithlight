namespace Kithlight.Render;

/// <summary>A small cube of noise that repeats, with all its smaller sizes. Every surface of a kith takes its fine detail from it, at the place it had at rest, so the detail stays put when the body moves, and the smaller sizes keep it calm far away.</summary>
public static class SkinGrain
{
    public const int Side = 64, Levels = 7;
    /// <summary>Red: soft bumps, 8 across. Green: fine bumps, 32 across. Blue: distance to the middle of a cell, 16 across. Alpha: distance to the crack between cells, 8 across. One array for each size, four bytes a place.</summary>
    public static byte[][] Make()
    {
        static float H(int x, int y, int z, int n, int s) { x = (x % n + n) % n; y = (y % n + n) % n; z = (z % n + n) % n; uint h = (uint)(x * 374761393) + (uint)(y * 668265263) + (uint)(z * 1274126177) + (uint)(s * 982451653); h = (h ^ h >> 13) * 1274126177u; h ^= h >> 16; return (h & 0xFFFF) / 65535f; }
        static float Bumps(float x, float y, float z, int n, int s) { int a = (int)MathF.Floor(x), b = (int)MathF.Floor(y), c = (int)MathF.Floor(z); float u = x - a, v = y - b, w = z - c; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w); float L(float p, float q, float t) => p + (q - p) * t; float R(int i, int j) => L(H(a, b + i, c + j, n, s), H(a + 1, b + i, c + j, n, s), u); return L(L(R(0, 0), R(1, 0), v), L(R(0, 1), R(1, 1), v), w); }
        static (float, float) Cells(float x, float y, float z, int n, int s) { int a = (int)MathF.Floor(x), b = (int)MathF.Floor(y), c = (int)MathF.Floor(z); float f = 9, g = 9; for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) for (int k = -1; k < 2; k++) { int p = a + i, q = b + j, r = c + k; float dx = p + .15f + .7f * H(p, q, r, n, s) - x, dy = q + .15f + .7f * H(p, q, r, n, s + 1) - y, dz = r + .15f + .7f * H(p, q, r, n, s + 2) - z, d = MathF.Sqrt(dx * dx + dy * dy + dz * dz); if (d < f) { g = f; f = d; } else if (d < g) g = d; } return (f, g - f); }
        var o = new byte[Levels][]; var t = o[0] = new byte[Side * Side * Side * 4]; Parallel.For(0, Side, new ParallelOptions { MaxDegreeOfParallelism = 2 }, z => { for (int y = 0; y < Side; y++) for (int x = 0; x < Side; x++) { int i = (z * Side * Side + y * Side + x) * 4; float X = (x + .5f) / Side, Y = (y + .5f) / Side, Z = (z + .5f) / Side; static byte B(float f) => (byte)Math.Clamp(f * 255 + .5f, 0, 255); t[i] = B(Bumps(X * 8, Y * 8, Z * 8, 8, 1) * .7f + Bumps(X * 16, Y * 16, Z * 16, 16, 2) * .3f); t[i + 1] = B(Bumps(X * 32, Y * 32, Z * 32, 32, 3)); t[i + 2] = B(Cells(X * 16, Y * 16, Z * 16, 16, 4).Item1); t[i + 3] = B(Cells(X * 8, Y * 8, Z * 8, 8, 8).Item2 * 1.4f); } });
        for (int l = 1, n = Side / 2; l < Levels; l++, n /= 2) { var a = o[l - 1]; var b = o[l] = new byte[n * n * n * 4]; int m = n * 2; for (int z = 0; z < n; z++) for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) for (int c = 0; c < 4; c++) { int sum = 4; for (int k = 0; k < 8; k++) sum += a[(((z * 2 + (k >> 2)) * m + y * 2 + (k >> 1 & 1)) * m + x * 2 + (k & 1)) * 4 + c]; b[((z * n + y) * n + x) * 4 + c] = (byte)(sum / 8); } } return o;
    }
}
