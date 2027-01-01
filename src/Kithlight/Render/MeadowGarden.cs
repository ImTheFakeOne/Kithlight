using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One plant on the card, 16 bytes. X: place in its square (two 16 bit numbers). Y: height in its square (16), how tall (8, of the kind's High; for herbs and flowers of twice the size they are made in), turn (8). Z: the ground's colour (24), how dry (8). W: the ground's slope (8, 8), rank (12: who stays longest when there have to be fewer), room to the edge of the meadow (4).</summary>
[StructLayout(LayoutKind.Sequential)] struct MeadowStand { public uint X, Y, Z, W; }
/// <summary>Plants of one shape that stand in one small piece of a square, those who stay longest first. Up: how many of them have a rank in the first eighth, in the first two and so on.</summary>
struct MeadowRun { public int At; public byte Shape, Cell; public ushort N; public ulong Up0, Up1; public readonly int Most(int eighth) => eighth >= 7 ? N : eighth < 0 ? 0 : (int)((eighth < 4 ? Up0 >> eighth * 16 : Up1 >> (eighth - 4) * 16) & 0xFFFF); }
/// <summary>A piece of a square that is drawn or left out as a whole.</summary>
struct MeadowCell { public Vector3 Mid; public float R; public int At, N; }

/// <summary>
/// Plants one square of the meadow. Everything comes from the square's Cover, Tint, Kind and Ground and from the place in the world: no clock and no dice, so it is the same for everybody, and neighbours meet without a seam.
/// Plants stand on a grid of a quarter yalm, each somewhere in its own cell. Rank says who is left from afar: of every 4 x 4 cells the same number, of every 4 x 4 of those as well, so that what is left is always evenly spread.
/// The Base are the plants with a rank below BaseShare: two in every square yalm, kept for every square in sight. The Fine are the rest, kept only for squares close by.
/// Runs on a worker and touches neither Direct3D nor the game. Used again and again.
/// </summary>
sealed class MeadowGarden : IThreadPoolWorkItem
{
    public const int Across = 128, Base = 2048, Fine = Across * Across - Base; public const float BaseShare = 1 / 8f, Gap = MeadowTile.Size / Across;
    /// <summary>Pieces to a side: 8 yalms wide for the base, 4 for the fine plants.</summary>
    public const int BaseCells = 4, FineCells = 8;
    public enum Is { Idle, Busy, Done } volatile int state; public Is State { get => (Is)state; set => state = (int)value; }
    public (uint, IMeadowSource?) Land; public string? Fault; public MeadowTile Tile = null!; public bool Close; public int Count; public readonly MeadowStand[] Stands = new MeadowStand[Fine]; public MeadowRun[] Runs = []; public MeadowCell[] Cells = []; /// <summary>The same plants as Stands, as the field needs them. Whoever takes this array gives another back, or none, and then a new one is made here on the worker.</summary>
    public MeadowPlace[]? Places { get => Close ? fine : few; set { if (Close) fine = value; else few = value; } } MeadowPlace[]? fine, few;
    readonly MeadowStand[] raw = new MeadowStand[Fine]; readonly float[] tops = new float[Fine]; readonly uint[] keys = new uint[Fine]; readonly int[] index = new int[Fine];

    public void Set(MeadowTile t, bool close) { Tile = t; Close = close; Fault = null; State = Is.Busy; }
    void IThreadPoolWorkItem.Execute() => Run();
    public void Run() { try { Places ??= new MeadowPlace[Close ? Fine : Base]; Plant(); } catch (Exception e) { Fault = e.Message; Count = 0; } State = Is.Done; }
    /// <summary>Whether a square makes sense.</summary>
    public static bool Sound(MeadowTile t) { const int n = MeadowTile.Side * MeadowTile.Side; return t.Ground is { Length: >= n } && t.Cover is { Length: >= n } && t.Tint is { Length: >= n } && t.Kind is { Length: >= n } && float.IsFinite(t.Low + t.High) && t.High >= t.Low && t.High - t.Low < 4000; }

    // --- Chance, always the same one ---
    public static uint Mixed(int x, int z, uint seed) { uint h = (uint)x * 374761393u + (uint)z * 668265263u + seed * 2246822519u; h = (h ^ h >> 15) * 2654435761u; h = (h ^ h >> 13) * 1274126177u; return h ^ h >> 16; }
    static float Part(uint h, int at) => (h >> at & 255) / 256f;
    static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    /// <summary>Soft lumps about one long, 0 to 1.</summary>
    static float Lump(float x, float z, uint seed) { int i = (int)MathF.Floor(x), j = (int)MathF.Floor(z); x -= i; z -= j; x = x * x * (3 - 2 * x); z = z * z * (3 - 2 * z); float G(int a, int b) => (Mixed(a, b, seed) & 0xFFFF) / 65535f; return float.Lerp(float.Lerp(G(i, j), G(i + 1, j), x), float.Lerp(G(i, j + 1), G(i + 1, j + 1), x), z); }
    /// <summary>The cells of a 4 x 4 block in an order of its own: 0 to 15.</summary>
    static int Order(int x, int z, uint seed) { uint h = Mixed(x >> 2, z >> 2, seed); int i = (z & 3) * 4 + (x & 3); i ^= (int)(h & 15); i = (i * ((int)(h >> 4 & 7) * 2 + 1) + (int)(h >> 8 & 15)) & 15; i ^= i >> 2; i = (i * ((int)(h >> 12 & 7) * 2 + 1) + (int)(h >> 16 & 15)) & 15; return i ^ (int)(h >> 20 & 15); }
    /// <summary>Who stays longest. 0 to 1, evenly, and evenly over the land as well.</summary>
    public static float Rank(int gx, int gz) { float deep = (Order(gx >> 2, gz >> 2, 71) + (Order(gx >> 4, gz >> 4, 72) + Part(Mixed(gx, gz, 73), 0)) / 16) / 16; return (Order(gx, gz, 70) + deep) / 16; }
    static uint Packed(Vector3 c) { static uint B(float v) => (uint)(Math.Clamp(v, 0, 1) * 255 + .5f); return B(c.X) | B(c.Y) << 8 | B(c.Z) << 16; }
    static uint Sn(float v) => (byte)(sbyte)MathF.Round(Math.Clamp(v, -1, 1) * 127);

    void Plant()
    {
        var t = Tile; var places = Places!; Count = 0; Runs = []; Cells = []; if (!Sound(t)) return; bool any = false; foreach (var c in t.Cover) any |= c > 0; if (!any) return;
        const int S = MeadowTile.Side; int ox = t.X * Across, oz = t.Z * Across, n = 0, cells = Close ? FineCells : BaseCells; float span = MathF.Max(.01f, t.High - t.Low + .02f), low = t.Low - .01f; var ground = t.Ground; var cover = t.Cover; var tints = t.Tint;
        for (int z = 0; z < Across; z++) for (int x = 0; x < Across; x++)
            {
                int gx = ox + x, gz = oz + z, order = Order(gx, gz, 70); if (order < 2 == Close) continue; uint h = Mixed(gx, gz, 1), h2 = Mixed(gx, gz, 2); float lx = (x + .04f + .92f * (h & 0xFFF) / 4096f) * Gap, lz = (z + .04f + .92f * (h >> 12 & 0xFFF) / 4096f) * Gap, wx = t.X * MeadowTile.Size + lx, wz = t.Z * MeadowTile.Size + lz;
                int cx = Math.Min((int)lx, S - 2), cz = Math.Min((int)lz, S - 2), i = cz * S + cx; float fx = lx - cx, fz = lz - cz; int near = (fz > .5f ? i + S : i) + (fx > .5f ? 1 : 0); if (cover[near] == 0) continue;
                float c = ((cover[i] * (1 - fx) + cover[i + 1] * fx) * (1 - fz) + (cover[i + S] * (1 - fx) + cover[i + S + 1] * fx) * fz) / 255; float g0 = ground[i], g1 = ground[i + 1], g2 = ground[i + S], g3 = ground[i + S + 1], y = (g0 * (1 - fx) + g1 * fx) * (1 - fz) + (g2 * (1 - fx) + g3 * fx) * fz; if (!float.IsFinite(y)) continue;
                // The edge of a meadow is torn, and its last plants are low.
                float torn = Lump(wx * .9f, wz * .9f, 5), into = c + (torn - .5f) * .34f * (1 - c); if (into < .10f) continue; float room = Smooth(.08f, .85f, into); if (Part(h2, 0) > .30f + .85f * Smooth(.08f, .55f, into)) continue;
                int at = (Part(h2, 8) + lz > cz + .5f + .5f ? i + S : i) + (Part(h2, 16) + lx > cx + .5f + .5f ? 1 : 0); var kind = t.Kind[at]; if (kind == MeadowKind.None) kind = t.Kind[near]; if (kind == MeadowKind.None || (int)kind > 7) continue; var look = MeadowStyle.Of[(int)kind];
                float sx = ((g1 - g0) * (1 - fz) + (g3 - g2) * fz), sz = ((g2 - g0) * (1 - fx) + (g3 - g1) * fx), steep = MathF.Sqrt(sx * sx + sz * sz); if (steep > .95f + .40f * Part(h2, 4)) continue; // nothing on a cliff, and no comb along its rim
                // Patches over 6 to 14 yalms: thicker and thinner, higher and lower. What is missing in a thin one is missing at every distance alike.
                float patch = Lump(wx / 11, wz / 11, 6) * .65f + Lump(wx / 5.3f, wz / 5.3f, 7) * .35f, broad = Lump(wx / 37, wz / 37, 8), many = look.Tufts / 16 * float.Lerp(.80f, 1.18f, Smooth(.25f, .6f, patch)); if (Part(h2, 24) > many) continue;
                // Whose clump it belongs to: the nearest of a few middles strewn about. A clump has a height, a colour and a way to hang of its own.
                const float Wide = 1.3f; int ix = (int)MathF.Floor(wx / Wide), iz = (int)MathF.Floor(wz / Wide); float by = 99; uint who = 0; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { uint q = Mixed(ix + a, iz + b, 9); float mx = (ix + a + (q & 1023) / 1023f) * Wide - wx, mz = (iz + b + (q >> 10 & 1023) / 1023f) * Wide - wz, d = mx * mx + mz * mz; if (d < by) { by = d; who = q; } }
                float clump = (who >> 20 & 255) / 255f, turn = (Mixed((int)who, 9, 2) & 1023) / 1023f, size = Part(h, 24), rank = (order + (Order(gx >> 2, gz >> 2, 71) + (Order(gx >> 4, gz >> 4, 72) + Part(Mixed(gx, gz, 73), 0)) / 16) / 16) / 16;
                // Most stand in the lower half of the kind's range, one in six near the top.
                // Towards a path it gets lower over two yalms, so that paths stay in sight between tall grass; not by more than half, or the small lawns of cities would be mown.
                int Bare(int ax, int az) => cover[Math.Clamp(cz + az, 0, S - 1) * S + Math.Clamp(cx + ax, 0, S - 1)]; float open = (Bare(-3, 0) + Bare(4, 0) + Bare(0, -3) + Bare(0, 4) + Bare(-2, -2) + Bare(3, -2) + Bare(-2, 3) + Bare(3, 3)) / 2040f, edge = .50f + .50f * Smooth(.50f, 1, open);
                float tall = .04f + .22f * size + .30f * clump + .62f * Smooth(.22f, .72f, patch) + (size > .84f ? .20f : 0), high = float.Lerp(look.Low, look.High, Math.Clamp(tall, 0, 1)) * (.40f + .60f * room) * edge * (1 - .65f * Smooth(.45f, 1.1f, steep)) * (1 - .22f * Smooth(.25f, .85f, MathF.Sqrt(by))) / look.High; int shape = (int)kind;
                // Herbs and flowers in small groups with nothing between them. Few as they are, they stay longer than the grass.
                if (room > .55f) { float luck = Part(Mixed(gx, gz, 3), 4); if (look.Flower > 0 && In(wx, wz, 8.5f, 1.35f, .74f, 20 + (uint)kind, out float deep) && luck < look.Flower / 16 * deep * 1.9f) { shape += MeadowShapes.Flower; high = Math.Clamp(high * look.High / .36f, .85f, 1.75f) * (.44f + .10f * size); } else if (In(wx, wz, 7.5f, 1.6f, .74f, 40 + (uint)kind, out deep) && luck > 1 - look.Herb / 16 * 5 * deep) { shape += MeadowShapes.Herb; high = Math.Clamp(high * look.High / .34f, .9f, 1.7f) * (.42f + .12f * size); } }
                float all = 0; Vector3 tint = default; void Add(uint q, float w) { if (q == 0) return; tint += new Vector3(q & 255, q >> 8 & 255, q >> 16 & 255) * w; all += w; } Add(tints[i], (1 - fx) * (1 - fz)); Add(tints[i + 1], fx * (1 - fz)); Add(tints[i + S], (1 - fx) * fz); Add(tints[i + S + 1], fx * fz); tint = all > .01f ? tint / (all * 255) : look.Own;
                float yaw = (turn + (Part(Mixed(gx, gz, 4), 0) - .5f) * .42f + 2) % 1, dry = Math.Clamp(.5f + (clump - .5f) * .55f + (broad - .5f) * .8f + (patch - .5f) * .3f, 0, 1);
                raw[n] = new() { X = (uint)(lx * 2047.9f) | (uint)(lz * 2047.9f) << 16, Y = (uint)Math.Clamp((y - low) / span * 65535 + .5f, 0, 65535) | (uint)(Math.Clamp(high, 0, 1) * 255) << 16 | (uint)(yaw * 255.9f) << 24, Z = Packed(tint) | (uint)(dry * 255) << 24, W = Sn(sx * .5f) | Sn(sz * .5f) << 8 | (uint)((shape >= MeadowShapes.Herb ? rank * (Close ? .5f : 1) : rank) * 4095.9f) << 16 | (uint)(room * 15.9f) << 28 };
                int cell = (int)(lz / MeadowTile.Size * cells) * cells + (int)(lx / MeadowTile.Size * cells); tops[n] = y; keys[n] = (uint)cell << 26 | (uint)shape << 20 | raw[n].W >> 16 & 0xFFF; n++;
            }
        if (n == 0) return; for (int i = 0; i < n; i++) index[i] = i; Array.Sort(keys, index, 0, n); int runs = 0, pieces = 0; for (int i = 0; i < n; i++) { if (i == 0 || keys[i] >> 20 != keys[i - 1] >> 20) runs++; if (i == 0 || keys[i] >> 26 != keys[i - 1] >> 26) pieces++; }
        Runs = new MeadowRun[runs]; Cells = new MeadowCell[pieces]; runs = pieces = 0; for (int i = 0; i < n;)
        {
            uint cell = keys[i] >> 26; int first = runs; Vector3 lo = new(1e9f), hi = new(-1e9f); while (i < n && keys[i] >> 26 == cell)
            {
                uint key = keys[i] >> 20; int from = i; var run = new MeadowRun { At = from, Shape = (byte)(key & 63), Cell = (byte)cell }; for (; i < n && keys[i] >> 20 == key; i++)
                {
                    ref var q = ref raw[index[i]]; Stands[i] = q; places[i] = new() { X = (ushort)q.X, Z = (ushort)(q.X >> 16), Rank = (ushort)(q.W >> 16 & 4095), Y = (Half)(tops[index[i]] - t.Low) }; var p = new Vector3((q.X & 0xFFFF) / 2048f, tops[index[i]], (q.X >> 16) / 2048f); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); int e = Eighth((keys[i] & 0xFFF) / 4096f, Close); for (; e < 7; e++) if (e < 4) run.Up0 += 1ul << e * 16; else run.Up1 += 1ul << (e - 4) * 16;
                }
                run.N = (ushort)(i - from); Runs[runs++] = run;
            }
            Cells[pieces++] = new() { Mid = (lo + hi) / 2 + new Vector3(0, .3f, 0), R = Vector3.Distance(lo, hi) / 2 + .75f, At = first, N = runs - first };
        }
        Count = n;
    }
    /// <summary>In which eighth of its set a rank lies. The base holds ranks up to BaseShare.</summary>
    public static int Eighth(float rank, bool close) => Math.Clamp((int)(close ? rank * 8 : rank / BaseShare * 8), 0, 7);
    /// <summary>Whether a place lies in one of the groups strewn about, `gap` apart, and how deep.</summary>
    static bool In(float x, float z, float gap, float r, float chance, uint seed, out float deep)
    {
        int ix = (int)MathF.Floor(x / gap), iz = (int)MathF.Floor(z / gap); deep = 0; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { uint q = Mixed(ix + a, iz + b, seed); if (Part(q, 24) > chance) continue; float dx = (ix + a + .2f + .6f * Part(q, 0)) * gap - x, dz = (iz + b + .2f + .6f * Part(q, 8)) * gap - z, w = r * (.6f + .7f * Part(q, 16)), d = 1 - (dx * dx + dz * dz) / (w * w); if (d > deep) deep = d; } deep = MathF.Min(1, deep * 1.6f); return deep > 0;
    }
}
