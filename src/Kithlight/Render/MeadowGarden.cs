using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One plant on the card, 16 bytes. X: place in its square (two 16 bit numbers). Y: height in its square (16), how tall (8, of the kind's High; for herbs and flowers of twice the size they are made in), turn (8). Z: the ground's colour (24), how dry (8). W: the ground's slope (8, 8), rank (12: who stays longest when there have to be fewer), room to the edge of the meadow (4).</summary>
[StructLayout(LayoutKind.Sequential)] struct MeadowStand { public uint X, Y, Z, W; }
/// <summary>Plants of one shape that stand in one small piece of a square, those who stay longest first. Up: how many of them have a rank in the first sixteenth of their set, in the first two and so on.</summary>
unsafe struct MeadowRun { public int At; public byte Shape; public ushort N; public fixed ushort Up[16]; public readonly int Most(int step) => step >= 15 ? N : step < 0 ? 0 : Up[step]; }
/// <summary>A piece of a square that is drawn or left out as a whole.</summary>
struct MeadowCell { public Vector3 Mid; public float R; public int At, N; }

/// <summary>
/// Plants one square of the meadow. Everything comes from the square's Cover, Tint, Kind and Ground and from the place in the world: no clock and no dice, so it is the same for everybody, and neighbours meet without a seam.
/// Plants stand on a grid of a quarter yalm, each somewhere in its own cell. Rank says who is left from afar: of every 4 x 4 cells the same number, of every 4 x 4 of those as well, so that what is left is always evenly spread.
/// A square is planted in sets, each kept only as far as it is needed. Base: those with a rank below BaseShare, two in every square yalm. Fine: the rest of that grid, up to rank 1. Thick: a second grid between the first, ranks 1 to 2, for the ground right round the eye.
/// Wide is another thing: a square of 128 yalms out of a MeadowBroad, with one broad clump for every 4 x 4 yalms, for all that lies beyond the last tuft.
/// Runs on a worker and touches neither Direct3D nor the game. Used again and again.
/// </summary>
sealed class MeadowGarden : IThreadPoolWorkItem
{
    public const int Across = 128, WideAcross = 32, Sets = 4; public const float BaseShare = 1 / 8f, Gap = MeadowTile.Size / Across;
    public const int OfBase = 0, OfFine = 1, OfThick = 2, OfWide = 3; /// <summary>The most plants a square can have of each set.</summary>
    public const int Base = Across * Across / 8, Fine = Across * Across - Base, Thick = Across * Across, Wide = WideAcross * WideAcross;
    public static int Room(int set) => set switch { OfBase => Base, OfFine => Fine, OfThick => Thick, _ => Wide };
    /// <summary>Pieces to a side: 8 yalms wide for the base, 4 for the fine plants, 2 for the thick, 64 far off.</summary>
    static int Pieces(int set) => set switch { OfBase => 4, OfFine => 8, OfThick => 16, _ => 2 };
    public enum Is { Idle, Busy, Done } volatile int state; public Is State { get => (Is)state; set => state = (int)value; }
    public (uint, IMeadowSource?) Land; public string? Fault; public MeadowTile? Tile; public MeadowBroad? Broad; public int X, Z, Set; public int Count; public readonly MeadowStand[] Stands = new MeadowStand[Thick]; public MeadowRun[] Runs = []; public MeadowCell[] Cells = []; /// <summary>The same plants as Stands, as the field needs them. Whoever takes this array gives another back, or none, and then a new one is made here on the worker.</summary>
    public MeadowPlace[]? Places { get => lent[Set]; set => lent[Set] = value; } readonly MeadowPlace[]?[] lent = new MeadowPlace[]?[Sets];
    readonly MeadowStand[] raw = new MeadowStand[Thick]; readonly float[] tops = new float[Thick]; readonly uint[] keys = new uint[Thick]; readonly int[] index = new int[Thick];

    /// <summary>round: the square and its eight neighbours, row by row, null where there is none. Without it the land is taken to go on as it is along the rim.</summary>
    public void Take(MeadowTile t, int set, ReadOnlySpan<MeadowTile?> round = default) { Array.Clear(beside); round.CopyTo(beside); Tile = t; Broad = null; X = t.X; Z = t.Z; Set = set; Fault = null; State = Is.Busy; } public void Take(MeadowBroad b) { Broad = b; Tile = null; X = b.X; Z = b.Z; Set = OfWide; Fault = null; State = Is.Busy; }
    void IThreadPoolWorkItem.Execute() => Run();
    public void Run() { try { Places ??= new MeadowPlace[Room(Set)]; Count = 0; Runs = []; Cells = []; if (Set == OfWide) PlantWide(); else Plant(); } catch (Exception e) { Fault = e.Message; Count = 0; } State = Is.Done; }
    /// <summary>Whether a square makes sense.</summary>
    public static bool Sound(MeadowTile t) { const int n = MeadowTile.Side * MeadowTile.Side; return t.Ground is { Length: >= n } && t.Cover is { Length: >= n } && t.Tint is { Length: >= n } && t.Kind is { Length: >= n } && float.IsFinite(t.Low + t.High) && t.High >= t.Low && t.High - t.Low < 4000; }
    public static bool Sound(MeadowBroad t) { const int n = MeadowBroad.Side * MeadowBroad.Side; return t.Ground is { Length: >= n } && t.Cover is { Length: >= n } && t.Tint is { Length: >= n } && t.Kind is { Length: >= n } && float.IsFinite(t.Low + t.High) && t.High >= t.Low && t.High - t.Low < 4000; }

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

    /// <summary>How high and thick the meadow stands round a place, 0 to 1, and how dry: lumps of 5 to 14 yalms inside slow swells of 40 to 90. The far clumps ask the same, so that a dry slope stays one from everywhere.</summary>
    static void Lie(float wx, float wz, out float patch, out float broad) { float bend = Lump(wx / 23, wz / 23, 11) * 9; broad = Lump((wx + bend) / 47, (wz - bend) / 47, 8) * .7f + Lump(wx / 91, wz / 91, 12) * .3f; patch = Lump((wx + bend) / 13, (wz - bend) / 13, 6) * .55f + Lump(wx / 5.1f, wz / 5.1f, 7) * .25f + broad * .20f; }
    static Vector3 Mixed4(uint a, uint b, uint c, uint d, float fx, float fz, Vector3 none) { float all = 0; Vector3 t = default; void Add(uint q, float w) { if (q == 0) return; t += new Vector3(q & 255, q >> 8 & 255, q >> 16 & 255) * w; all += w; } Add(a, (1 - fx) * (1 - fz)); Add(b, fx * (1 - fz)); Add(c, (1 - fx) * fz); Add(d, fx * fz); return all > .01f ? t / (all * 255) : none; }

    readonly MeadowTile?[] beside = new MeadowTile?[9]; const int Rim = 3, Wider = MeadowTile.Side + Rim * 2; readonly byte[] covers = new byte[Wider * Wider]; readonly float[] deep = new float[MeadowTile.Side * MeadowTile.Side];
    /// <summary>For each point of the grid how far inside the meadow it lies: 0 on the edge of a road, 1 about three yalms from it. It is the share of ground that carries grass in a ring of three yalms, so a small bare spot hardly counts. Neighbours see each other's ground, and agree.</summary>
    void Edges(MeadowTile t)
    {
        const int S = MeadowTile.Side; for (int z = 0; z < Wider; z++) for (int x = 0; x < Wider; x++)
            {
                int a = x - Rim, b = z - Rim, tx = a < 0 ? -1 : a >= S ? 1 : 0, tz = b < 0 ? -1 : b >= S ? 1 : 0; var q = tx == 0 && tz == 0 ? t : beside[(tz + 1) * 3 + tx + 1]; if (q is null || !Sound(q)) { q = t; a = Math.Clamp(a, 0, S - 1); b = Math.Clamp(b, 0, S - 1); } else { a -= tx * (S - 1); b -= tz * (S - 1); } covers[z * Wider + x] = q.Cover[b * S + a];
            }
        for (int z = 0; z < S; z++) for (int x = 0; x < S; x++) { int sum = 0, n = 0; for (int j = -Rim; j <= Rim; j++) for (int i = -Rim; i <= Rim; i++) if (i * i + j * j < 11) { sum += Math.Min(200, (int)covers[(z + Rim + j) * Wider + x + Rim + i]); n++; } deep[z * S + x] = Smooth(.52f, .95f, sum / (200f * n)); }
    }
    void Plant()
    {
        var t = Tile!; if (!Sound(t)) return; bool any = false; foreach (var c in t.Cover) any |= c > 0; if (!any) return; Edges(t);
        const int S = MeadowTile.Side; int ox = t.X * Across, oz = t.Z * Across, n = 0, cells = Pieces(Set); bool thick = Set == OfThick; uint own = thick ? 100u : 0; float span = MathF.Max(.01f, t.High - t.Low + .02f), low = t.Low - .01f; var ground = t.Ground; var cover = t.Cover; var tints = t.Tint;
        for (int z = 0; z < Across; z++) for (int x = 0; x < Across; x++)
            {
                int gx = ox + x, gz = oz + z, order = Order(gx, gz, 70 + own); if (!thick && order < 2 != (Set == OfBase)) continue; uint h = Mixed(gx, gz, 1 + own), h2 = Mixed(gx, gz, 2 + own); float lx = (x + .02f + .96f * (h & 0xFFF) / 4096f) * Gap, lz = (z + .02f + .96f * (h >> 12 & 0xFFF) / 4096f) * Gap, wx = t.X * MeadowTile.Size + lx, wz = t.Z * MeadowTile.Size + lz;
                int cx = Math.Min((int)lx, S - 2), cz = Math.Min((int)lz, S - 2), i = cz * S + cx; float fx = lx - cx, fz = lz - cz; int near = (fz > .5f ? i + S : i) + (fx > .5f ? 1 : 0); if (cover[near] == 0) continue;
                float c = ((cover[i] * (1 - fx) + cover[i + 1] * fx) * (1 - fz) + (cover[i + S] * (1 - fx) + cover[i + S + 1] * fx) * fz) / 255; float g0 = ground[i], g1 = ground[i + 1], g2 = ground[i + S], g3 = ground[i + S + 1], y = (g0 * (1 - fx) + g1 * fx) * (1 - fz) + (g2 * (1 - fx) + g3 * fx) * fz; if (!float.IsFinite(y)) continue;
                // The edge of a meadow is torn, and its last plants are low.
                float torn = Lump(wx * .9f, wz * .9f, 5), into = c + (torn - .5f) * .34f * (1 - c); if (into < .10f) continue; float room = Smooth(.08f, .85f, into); if (Part(h2, 0) > .30f + .85f * Smooth(.08f, .55f, into)) continue;
                int at = (Part(h2, 8) + lz > cz + .5f + .5f ? i + S : i) + (Part(h2, 16) + lx > cx + .5f + .5f ? 1 : 0); var kind = t.Kind[at]; if (kind == MeadowKind.None) kind = t.Kind[near]; if (kind == MeadowKind.None || (int)kind > 7) continue; ref var look = ref MeadowStyle.Of[(int)kind];
                float sx = ((g1 - g0) * (1 - fz) + (g3 - g2) * fz), sz = ((g2 - g0) * (1 - fx) + (g3 - g1) * fx), steep = MathF.Sqrt(sx * sx + sz * sz); if (steep > .95f + .40f * Part(h2, 4)) continue; // nothing on a cliff, and no comb along its rim
                // Thicker and thinner, higher and lower. What is missing in a thin place is missing at every distance alike.
                Lie(wx, wz, out float patch, out float broad); float many = look.Tufts / 32 * float.Lerp(.86f, 1.18f, Smooth(.25f, .6f, patch)); if (Part(h2, 24) > many) continue;
                // Whose clump it belongs to: the nearest of a few middles strewn about. A clump has a height, a colour and a way to hang of its own.
                const float Wide = 1.15f; int ix = (int)MathF.Floor(wx / Wide), iz = (int)MathF.Floor(wz / Wide); float by = 99; uint who = 0; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { uint q = Mixed(ix + a, iz + b, 9); float mx = (ix + a + (q & 1023) / 1023f) * Wide - wx, mz = (iz + b + (q >> 10 & 1023) / 1023f) * Wide - wz, d = mx * mx + mz * mz; if (d < by) { by = d; who = q; } }
                float clump = (who >> 20 & 255) / 255f, turn = (Mixed((int)who, 9, 2) & 1023) / 1023f, size = Part(h, 24), rank = (order + (Order(gx >> 2, gz >> 2, 71 + own) + (Order(gx >> 4, gz >> 4, 72 + own) + Part(Mixed(gx, gz, 73 + own), 0)) / 16) / 16) / 16;
                // A clump is highest in its middle and falls off to its rim. Every seventh plant rises above the rest.
                float tall = .02f + .16f * size + .34f * clump + .62f * Smooth(.24f, .74f, patch) + (size > .86f ? .18f : 0), high = float.Lerp(look.Low, look.High, Math.Clamp(tall, 0, 1)) * (.34f + .66f * room) * (.25f + .75f * ((deep[i] * (1 - fx) + deep[i + 1] * fx) * (1 - fz) + (deep[i + S] * (1 - fx) + deep[i + S + 1] * fx) * fz)) * (1 - .65f * Smooth(.45f, 1.1f, steep)) * (1.06f - .30f * Smooth(.20f, .80f, MathF.Sqrt(by))) / look.High; int shape = (int)kind; bool longer = false;
                if (!thick && room > .55f)
                {   // Flowers in drifts, as if the wind had sown them: long patches, thick in the middle. Herbs in small groups, seed heads over whole stretches. Few as they are, they stay longer than the grass.
                    float luck = Part(Mixed(gx, gz, 3), 4), real = high * look.High, u = wx * .78f + wz * .62f, v = wz * .78f - wx * .62f, drift = Lump(u / 9.5f + 3 * Lump(u / 31, v / 31, 61), v / 4.2f, 60 + (uint)kind) * .62f + Lump(u / 2.3f, v / 1.9f, 62) * .16f + Lump(u / 44, v / 44, 63 + (uint)kind) * .34f, deep;
                    if (look.Flower > 0 && (deep = Smooth(.66f, .86f, drift)) > 0 && luck < look.Flower / 16 * deep * 1.5f) { shape += MeadowShapes.Flower; high = Math.Clamp(real / MeadowShapes.FlowerTall * (1.02f + .22f * size), .45f, 1.95f) * .5f; longer = true; }
                    else if (In(wx, wz, 7.5f, 1.6f, .74f, 40 + (uint)kind, out deep) && luck > 1 - look.Herb / 16 * 5 * deep) { shape += MeadowShapes.Herb; high = Math.Clamp(real / .40f, .9f, 1.95f) * (.42f + .08f * size); longer = true; }
                    else if (luck is > .40f and < .80f && (luck - .40f) * 16 < look.Seeds * 1.6f * Smooth(.42f, .70f, Lump(wx / 7.3f, wz / 7.3f, 50 + (uint)kind) * .5f + Lump(wx / 29, wz / 29, 51) * .5f) ) { shape += MeadowShapes.InSeed; high = MathF.Min(1, high * (1.02f + .20f * size) / 1.4f); longer = true; }
                }
                var tint = Mixed4(tints[i], tints[i + 1], tints[i + S], tints[i + S + 1], fx, fz, look.Own);
                float yaw = (turn + (Part(Mixed(gx, gz, 4 + own), 0) - .5f) * .50f + 2) % 1, dry = Math.Clamp(.5f + (clump - .5f) * .60f + (broad - .5f) * 1.1f + (patch - .5f) * .3f, 0, 1);
                raw[n] = new() { X = (uint)(lx * 2047.9f) | (uint)(lz * 2047.9f) << 16, Y = (uint)Math.Clamp((y - low) / span * 65535 + .5f, 0, 65535) | (uint)(Math.Clamp(high, 0, 1) * 255) << 16 | (uint)(yaw * 255.9f) << 24, Z = Packed(tint) | (uint)(dry * 255) << 24, W = Sn(sx * .5f) | Sn(sz * .5f) << 8 | (uint)((longer ? rank * (Set == OfFine ? .5f : 1) : rank) * 4095.9f) << 16 | (uint)(room * 15.9f) << 28 };
                int cell = (int)(lz / MeadowTile.Size * cells) * cells + (int)(lx / MeadowTile.Size * cells); tops[n] = y; keys[n] = (uint)cell << 18 | (uint)shape << 12 | raw[n].W >> 16 & 0xFFF; n++;
            }
        Sort(n, t.Low, 2048, .75f + .9f);
    }
    /// <summary>A wide square: one clump to every four yalms, standing on the ground between its points.</summary>
    void PlantWide()
    {
        var t = Broad!; if (!Sound(t)) return; const int S = MeadowBroad.Side; int ox = t.X * WideAcross, oz = t.Z * WideAcross, n = 0, cells = Pieces(Set); float span = MathF.Max(.01f, t.High - t.Low + .02f), low = t.Low - .01f; var ground = t.Ground; var tints = t.Tint;
        for (int z = 0; z < WideAcross; z++) for (int x = 0; x < WideAcross; x++)
            {
                int gx = ox + x, gz = oz + z, i = z * S + x; uint h = Mixed(gx, gz, 31), h2 = Mixed(gx, gz, 32); float fx = .05f + .9f * (h & 0xFFF) / 4096f, fz = .05f + .9f * (h >> 12 & 0xFFF) / 4096f, lx = (x + fx) * MeadowBroad.Gap, lz = (z + fz) * MeadowBroad.Gap, wx = t.X * MeadowBroad.Size + lx, wz = t.Z * MeadowBroad.Size + lz; int near = (fz > .5f ? i + S : i) + (fx > .5f ? 1 : 0);
                float c = ((t.Cover[i] * (1 - fx) + t.Cover[i + 1] * fx) * (1 - fz) + (t.Cover[i + S] * (1 - fx) + t.Cover[i + S + 1] * fx) * fz) / 255; if (c < .30f || t.Cover[near] < 50 || c < .30f + .45f * Part(h2, 0)) continue; float g0 = ground[i], g1 = ground[i + 1], g2 = ground[i + S], g3 = ground[i + S + 1], y = (g0 * (1 - fx) + g1 * fx) * (1 - fz) + (g2 * (1 - fx) + g3 * fx) * fz; if (!float.IsFinite(y)) continue;
                var kind = t.Kind[near]; if (kind == MeadowKind.None || (int)kind > 7) continue; ref var look = ref MeadowStyle.Of[(int)kind]; float sx = ((g1 - g0) * (1 - fz) + (g3 - g2) * fz) / MeadowBroad.Gap, sz = ((g2 - g0) * (1 - fx) + (g3 - g1) * fx) / MeadowBroad.Gap, steep = MathF.Sqrt(sx * sx + sz * sz); if (steep > 1.05f) continue;
                Lie(wx, wz, out float patch, out float broad); float size = Part(h, 24), room = Smooth(.25f, .9f, c), rank = Rank(gx, gz), tall = .30f + .25f * size + .55f * Smooth(.24f, .74f, patch), high = float.Lerp(look.Low, look.High, Math.Clamp(tall, 0, 1)) * (.55f + .45f * room) * (1 - .5f * Smooth(.5f, 1.05f, steep)) / look.High, dry = Math.Clamp(.5f + (size - .5f) * .3f + (broad - .5f) * 1.1f + (patch - .5f) * .3f, 0, 1);
                raw[n] = new() { X = (uint)(lx * 511.9f) | (uint)(lz * 511.9f) << 16, Y = (uint)Math.Clamp((y - low) / span * 65535 + .5f, 0, 65535) | (uint)(Math.Clamp(high, 0, 1) * 255) << 16 | (uint)(Part(h2, 8) * 255.9f) << 24, Z = Packed(Mixed4(tints[i], tints[i + 1], tints[i + S], tints[i + S + 1], fx, fz, look.Own)) | (uint)(dry * 255) << 24, W = Sn(sx * .5f) | Sn(sz * .5f) << 8 | (uint)(rank * 4095.9f) << 16 | (uint)(room * 15.9f) << 28 };
                int cell = z * cells / WideAcross * cells + x * cells / WideAcross; tops[n] = y; keys[n] = (uint)cell << 18 | (uint)(MeadowShapes.Wide + (int)kind) << 12 | raw[n].W >> 16 & 0xFFF; n++;
            }
        Sort(n, t.Low, 512, 6);
    }
    /// <summary>Puts what stands in raw in order: piece by piece, shape by shape, whoever stays longest first. unit: how many steps of X make a yalm. more: how far a plant reaches out of its place.</summary>
    unsafe void Sort(int n, float middle, float unit, float more)
    {
        if (n == 0) return; var places = Places!; for (int i = 0; i < n; i++) index[i] = i; Array.Sort(keys, index, 0, n); int runs = 0, pieces = 0; for (int i = 0; i < n; i++) { if (i == 0 || keys[i] >> 12 != keys[i - 1] >> 12) runs++; if (i == 0 || keys[i] >> 18 != keys[i - 1] >> 18) pieces++; }
        Runs = new MeadowRun[runs]; Cells = new MeadowCell[pieces]; runs = pieces = 0; for (int i = 0; i < n;)
        {
            uint cell = keys[i] >> 18; int first = runs; Vector3 lo = new(1e9f), hi = new(-1e9f); while (i < n && keys[i] >> 18 == cell)
            {
                uint key = keys[i] >> 12; int from = i; var run = new MeadowRun { At = from, Shape = (byte)(key & 63) }; for (; i < n && keys[i] >> 12 == key; i++)
                {
                    ref var q = ref raw[index[i]]; Stands[i] = q; places[i] = new() { X = (ushort)q.X, Z = (ushort)(q.X >> 16), Rank = (ushort)(q.W >> 16 & 4095), Y = (Half)(tops[index[i]] - middle) }; var p = new Vector3((q.X & 0xFFFF) / unit, tops[index[i]], (q.X >> 16) / unit); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); for (int e = Step((keys[i] & 0xFFF) / 4096f, Set); e < 15; e++) run.Up[e]++;
                }
                run.N = (ushort)(i - from); Runs[runs++] = run;
            }
            Cells[pieces++] = new() { Mid = (lo + hi) / 2 + new Vector3(0, .5f, 0), R = Vector3.Distance(lo, hi) / 2 + more, At = first, N = runs - first };
        }
        Count = n;
    }
    /// <summary>In which sixteenth of its set a rank lies. The base holds ranks up to BaseShare.</summary>
    public static int Step(float rank, int set) => Math.Clamp((int)(set == OfBase ? rank / BaseShare * 16 : rank * 16), 0, 15);
    /// <summary>Whether a place lies in one of the groups strewn about, `gap` apart, and how deep.</summary>
    static bool In(float x, float z, float gap, float r, float chance, uint seed, out float deep)
    {
        int ix = (int)MathF.Floor(x / gap), iz = (int)MathF.Floor(z / gap); deep = 0; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { uint q = Mixed(ix + a, iz + b, seed); if (Part(q, 24) > chance) continue; float dx = (ix + a + .2f + .6f * Part(q, 0)) * gap - x, dz = (iz + b + .2f + .6f * Part(q, 8)) * gap - z, w = r * (.6f + .7f * Part(q, 16)), d = 1 - (dx * dx + dz * dz) / (w * w); if (d > deep) deep = d; } deep = MathF.Min(1, deep * 1.6f); return deep > 0;
    }
}
