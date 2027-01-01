using System.Numerics; using System.Runtime.InteropServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>One plant of a thicket: where, and everything that makes it different from its neighbour. Rank (0 to 1) says who stays longest when there have to be fewer. Dry runs from -1, lush, to 1, straw. Lit: how much light falls on it at night from what glows close by. Lean is the way its whole clump hangs. Slot: the thicket's place on the card, a half more where the ground below is partly guessed, and a quarter more for a plant that only stands in for the meadow. Tint: the colour the meadow has at this spot, and how sure that is.</summary>
[StructLayout(LayoutKind.Sequential)] struct ThicketStand { public Vector3 At; public Half Yaw, Size, Rank, Seed, Rim, TiltX, TiltZ, Slot, Dry, Lit, LeanX, LeanZ; public uint Tint; }
/// <summary>Plants that are drawn together, a ball round all of them, and how far their roots lie from the middle of the roots, which is High below Mid.</summary>
struct ThicketTile { public const float High = 1.0f; public Vector3 Mid; public float R, Roots; public int At, N, Layer; }

/// <summary>
/// Plants one thicket: thousands of places, heights and leanings from nothing but its Seed and Ground. Takes some milliseconds, so it runs on a worker, and touches neither Direct3D nor the game. Used again and again.
/// Layer 0 covers the ground, 1 is the sward, 2 the plant that gives the kind its name. They stand in clumps and thin out towards an uneven rim (Thicket.Growth), the named plants in drifts (Thicket.Drift).
/// The body of a thicket is the meadow's own grass, which MeadowShaders grows tall there. Layers 3 and 4 are a sward and a cover that stand in for it: they are only drawn where there is no meadow, because it is switched off or ends before.
/// Where the land is known from FFXIV's files (Land) nothing stands on bare ground, by the same rule as in MeadowGarden.
/// </summary>
sealed class ThicketGarden
{
    public enum Is { Idle, Busy, Done } volatile int state; public Is State { get => (Is)state; set => state = (int)value; }
    public string? Fault; public Thicket Shape = null!; public float[] Ground = []; public MeadowPatch? Land; public int Side; public Vector3 Mid; public float Low, High; public ThicketStand[] Stands = new ThicketStand[4096]; public int Count; public ThicketTile[] Tiles = [], Wide = [];
    /// <summary>From afar only this share of the plants is drawn, out of a list for the whole thicket at once.</summary>
    public const float WideShare = .40f; const float TileSize = 3.5f; /// <summary>How far it may reach over its Radius where the ground there is known.</summary>
    public const float Over = 1.5f;
    /// <summary>Plants to a square yalm in each layer, by kind, at the highest detail: Own in the middle of a drift, and Kin is the share of the sward there that belongs to the kind and not to the meadow.</summary>
    static readonly (float Cover, float Sward, float Own, float Kin)[] fill = [(11, 24, 15.0f, .09f), (10, 20, 12.5f, .28f), (11, 11, 10.5f, .80f), (11, 21, 12.0f, .24f), (12, 30, 12.5f, .16f), (12, 28, 11.0f, .15f), (11, 17, 13.5f, .23f), (11, 27, 12.5f, .20f)];
    ThicketStand[] raw = new ThicketStand[4096]; ulong[] place = new ulong[4096]; int[] index = new int[4096]; int[] head = [], next = new int[1024]; Vector2[] lamps = new Vector2[1024];

    public void Set(in ThicketDraw t) { Shape = t.Shape; Ground = t.Ground; Land = t.Land; Side = t.Side; Fault = null; State = Is.Busy; }
    public void Run() { try { Plant(); } catch (Exception e) { Fault = e.Message; Count = 0; } State = Is.Done; }

    static float Rnd(ref uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (s >> 8) / 16777216f; }
    static uint Mixed(int x, int z, uint seed) { uint h = (uint)x * 374761393u + (uint)z * 668265263u + seed * 2246822519u; h = (h ^ h >> 15) * 2654435761u; h = (h ^ h >> 13) * 1274126177u; return h ^ h >> 16; }
    static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    static float Lump(float x, float z, uint seed) { int i = (int)MathF.Floor(x), j = (int)MathF.Floor(z); x -= i; z -= j; x = x * x * (3 - 2 * x); z = z * z * (3 - 2 * z); float G(int a, int b) => (Mixed(a, b, seed) & 0xFFFF) / 65535f; return float.Lerp(float.Lerp(G(i, j), G(i + 1, j), x), float.Lerp(G(i, j + 1), G(i + 1, j + 1), x), z); }
    /// <summary>The ground at a place, from those of the four heights around it that are known. Sure: how much of it they make up. NaN where they are too few.</summary>
    static float Height(float[] g, int side, float u, float v, out float sure)
    {
        u = Math.Clamp(u, 0, 1) * (side - 1); v = Math.Clamp(v, 0, 1) * (side - 1); int x = Math.Min((int)u, side - 2), z = Math.Min((int)v, side - 2), i = z * side + x; float fx = u - x, fz = v - z, sum = 0, all = 0; void Add(float h, float w) { if (float.IsFinite(h)) { sum += h * w; all += w; } }
        Add(g[i], (1 - fx) * (1 - fz)); Add(g[i + 1], fx * (1 - fz)); Add(g[i + side], (1 - fx) * fz); Add(g[i + side + 1], fx * fz); sure = all; return all < .28f ? float.NaN : sum / all;
    }

    void Plant()
    {
        var shape = Shape; var g = Ground; int side = Side; float R = shape.Radius, E = Land != null ? R + Over : R; Low = float.MaxValue; High = float.MinValue; Count = 0; Tiles = Wide = []; for (int i = 0; i < side * side; i++) if (float.IsFinite(g[i])) { Low = MathF.Min(Low, g[i]); High = MathF.Max(High, g[i]); } if (Low > High) { Mid = default; return; }
        Mid = new(shape.X, (Low + High) / 2, shape.Z); int per = Math.Max(1, (int)MathF.Ceiling(2 * E / TileSize)), n = 0, lit = 0; float tile = 2 * E / per; uint key = shape.Seed * 2654435761u ^ 0x9E3779B9, s = key == 0 ? 1 : key; for (int i = 0; i < 4; i++) Rnd(ref s); var many = fill[(int)shape.Kind]; float Slope(float u, float v) => Height(g, side, u, v, out _);
        int cellsL = (int)(2 * E) + 3; if (head.Length < cellsL * cellsL) head = new int[cellsL * cellsL]; Array.Fill(head, -1);
        foreach (int layer in stackalloc[] { 2, 0, 1 })
        {
            float gap = 1 / MathF.Sqrt(layer == 0 ? many.Cover : layer == 1 ? many.Sward : many.Own); int cells = (int)MathF.Ceiling(2 * E / gap); for (int cz = 0; cz < cells; cz++) for (int cx = 0; cx < cells; cx++)
            {
                float x = -E + (cx + .5f + (cz & 1) * .5f - .25f + (Rnd(ref s) - .5f) * .95f) * gap, z = -E + (cz + .5f + (Rnd(ref s) - .5f) * .95f) * gap, luck = Rnd(ref s), size = Rnd(ref s), yaw = Rnd(ref s) * MathF.Tau, seed = Rnd(ref s), rank = Rnd(ref s), kin = Rnd(ref s); if (x <= -E || z <= -E || x >= E || z >= E) continue; float wild = shape.Growth(shape.X + x, shape.Z + z); if (wild <= .01f) continue;
                // The ground: what the files say, or else the heights the live game has felt.
                float u = (x / R + 1) / 2, v = (z / R + 1) / 2, y, sure = 1, grows = 1, cover = 0; var tint = new Vector3(-1); var on = MeadowKind.None; if (Land is { } land) { if (!land.Look(shape.X + x, shape.Z + z, out grows, out cover, out y, out on, out tint)) continue; } else y = Height(g, side, u, v, out sure); if (float.IsNaN(y) || layer == 2 && sure < .8f) continue;
                // Whose clump it belongs to: the nearest of a few middles strewn about. A clump has a height, a dryness and a way to hang of its own.
                const float Wide0 = 1.25f; int ix = (int)MathF.Floor(x / Wide0), iz = (int)MathF.Floor(z / Wide0); float by = 99, ox = 0, oz = 0; uint who = 0; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { uint h = Mixed(ix + a, iz + b, key); float mx = (ix + a + (h & 1023) / 1023f) * Wide0, mz = (iz + b + (h >> 10 & 1023) / 1023f) * Wide0, d = (mx - x) * (mx - x) + (mz - z) * (mz - z); if (d < by) { by = d; who = h; ox = x - mx; oz = z - mz; } }
                float tall = (who >> 20 & 255) / 255f, dry = (Mixed((int)who, 7, 1) & 255) / 255f, turn = (Mixed((int)who, 9, 2) & 1023) / 1023f * MathF.Tau, off = MathF.Sqrt(by), broad = Lump(x * .28f + 40, z * .28f + 40, key);
                // It thins out over the last yalms: fewer and lower plants, torn as the meadow's own edge is, and the same where the ground gets bare.
                float torn = Lump(x * .85f, z * .85f, key + 3), into = grows + (torn - .5f) * .34f * (1 - grows); if (into < .10f) continue; float room = Smooth(.08f, .85f, into), rim = wild * room, drift = shape.Drift(shape.X + x, shape.Z + z), stray = .05f * wild;
                float here = (layer == 2 ? MathF.Max(drift * Smooth(.18f, .85f, wild) * (.70f + .55f * tall), stray) : Smooth(0, .6f, wild + (torn - .5f) * .3f) * (.72f + .5f * broad)) * (.30f + .85f * Smooth(.08f, .55f, into)); if (luck > here) continue;
                // What belongs to the kind, and what only stands in for the meadow where that grows
                bool instead = layer < 2 && Land != null && cover > 0 && (layer == 0 || kin > many.Kin * drift * 1.6f) && Smooth(.08f, .5f, cover) > (who >> 12 & 255) / 256f;
                const float e = .02f; float hx = (Slope(u + e, v) - Slope(u - e, v)) / (4 * e * R), hz = (Slope(u, v + e) - Slope(u, v - e)) / (4 * e * R); if (Land is { } l2 && l2.Ask(shape.X + x + .5f, shape.Z + z, out _, out float ya, out _) && l2.Ask(shape.X + x - .5f, shape.Z + z, out _, out float yb, out _) && l2.Ask(shape.X + x, shape.Z + z + .5f, out _, out float yc, out _) && l2.Ask(shape.X + x, shape.Z + z - .5f, out _, out float yd, out _)) { hx = ya - yb; hz = yc - yd; } if (!float.IsFinite(hx)) hx = 0; if (!float.IsFinite(hz)) hz = 0; hx = Math.Clamp(hx, -1.2f, 1.2f); hz = Math.Clamp(hz, -1.2f, 1.2f);
                float high = (.74f + .40f * size) * (layer == 0 ? .8f + .4f * tall : (.78f + .34f * tall) * (1 - .13f * Smooth(.35f, .95f, off)) * (.90f + .20f * broad)) * (layer == 2 ? .66f + .34f * rim : .30f + .70f * rim) * (.42f + .58f * Smooth(.3f, 1, sure)), glow = 0;
                if (layer == 2) { if (lit == lamps.Length) { Array.Resize(ref lamps, lit * 2); Array.Resize(ref next, lit * 2); } int c = (int)(z + E + 1) * cellsL + (int)(x + E + 1); lamps[lit] = new(x, z); next[lit] = head[c]; head[c] = lit++; }
                else { int c0 = (int)(x + E + 1), c1 = (int)(z + E + 1); for (int a = Math.Max(0, c1 - 1); a <= Math.Min(cellsL - 1, c1 + 1); a++) for (int b = Math.Max(0, c0 - 1); b <= Math.Min(cellsL - 1, c0 + 1); b++) for (int k = head[a * cellsL + b]; k >= 0; k = next[k]) { float q = 1 - Vector2.DistanceSquared(lamps[k], new(x, z)) / .64f; if (q > 0) glow += q * q; } glow = glow / (glow + 1.1f) * 1.5f; }
                if (n == raw.Length) { Array.Resize(ref raw, n * 2); Array.Resize(ref place, n * 2); index = new int[n * 2]; } float hang = .10f + .20f * off; int tx = Math.Clamp((int)((x + E) / tile), 0, per - 1), tz = Math.Clamp((int)((z + E) / tile), 0, per - 1);
                raw[n] = new() { At = new(x, y - Mid.Y, z), Yaw = (Half)yaw, Size = (Half)high, Seed = (Half)seed, Rim = (Half)rim, TiltX = (Half)hx, TiltZ = (Half)hz, Dry = (Half)Math.Clamp((broad - .5f) * 1.5f + (dry - .5f) * .9f + (seed - .5f) * .5f + (1 - rim) * .3f, -1, 1), Lit = (Half)(layer == 2 ? .8f : glow), Slot = (Half)((sure < .999f ? .5f : 0) + (instead ? .25f : 0)), Tint = Hue(on, tint, dry, room), LeanX = (Half)(MathF.Cos(turn) * .11f + ox * hang), LeanZ = (Half)(MathF.Sin(turn) * .11f + oz * hang) }; place[n++] = (ulong)(((instead ? 4 - layer : layer) * per + tz) * per + tx) << 32 | (uint)(rank * 4e9f);
            }
        }
        if (n == 0) return; if (Stands.Length < n * 2) Stands = new ThicketStand[n * 2]; for (int i = 0; i < n; i++) index[i] = i; Array.Sort(place, index, 0, n); int made = 0; for (int i = 0; i < n; i++) if (i == 0 || place[i] >> 32 != place[i - 1] >> 32) made++; Tiles = new ThicketTile[made]; made = 0;
        for (int i = 0; i < n;) { int j = i; while (j < n && place[j] >> 32 == place[i] >> 32) j++; for (int k = i; k < j; k++) { Stands[k] = raw[index[k]]; Stands[k].Rank = (Half)((k - i + .5f) / (j - i)); } Tiles[made++] = Round(i, j, (int)((place[i] >> 32) / (ulong)(per * per))); i = j; }
        // Those who stay the longest once more, for the whole thicket together: from afar that takes two calls in place of a hundred.
        int all = n, m = 0; for (int i = 0; i < made; i++) if (Tiles[i].Layer is > 0 and < 4) for (int k = Tiles[i].At; k < Tiles[i].At + Tiles[i].N && (float)Stands[k].Rank < WideShare; k++) { place[m] = (ulong)Tiles[i].Layer << 32 | (uint)((float)Stands[k].Rank * 4e9f); index[m++] = k; }
        Array.Sort(place, index, 0, m); int groups = 0; for (int i = 0; i < m; i++) if (i == 0 || place[i] >> 32 != place[i - 1] >> 32) groups++; Wide = new ThicketTile[groups]; groups = 0; for (int i = 0; i < m;) { int j = i; while (j < m && place[j] >> 32 == place[i] >> 32) { Stands[all + j] = Stands[index[j]]; j++; } Wide[groups++] = Round(all + i, all + j, (int)(place[i] >> 32)); i = j; } Count = all + m;
    }
    /// <summary>The colour the meadow has here, half way up a blade, by the table of MeadowStyle.</summary>
    static uint Hue(MeadowKind kind, Vector3 tint, float dry, float room)
    {
        if (tint.X < 0) return 0; if (kind is MeadowKind.None) kind = MeadowKind.Dry; ref var l = ref MeadowStyle.Of[(int)kind & 7]; var c = Vector3.Lerp(tint, l.Own, l.Mix); float v = MathF.Max(MathF.Max(c.X, c.Y), MathF.Max(c.Z, .002f)); c *= Math.Clamp(v, MeadowStyle.Darkest, MeadowStyle.Palest) / v; float grey = Vector3.Dot(c, new(.30f, .59f, .11f)); c = Vector3.Lerp(new(grey), c, l.Sat) * (1 + MeadowStyle.ClumpTone * (dry * 2 - 1));
        static uint B(float v) => (uint)(Math.Clamp(v, 0, 1) * 255 + .5f); return B(c.X) | B(c.Y) << 8 | B(c.Z) << 16 | 255u << 24;
    }
    ThicketTile Round(int from, int to, int layer) { Vector3 lo = new(1e9f), hi = new(-1e9f); for (int k = from; k < to; k++) { lo = Vector3.Min(lo, Stands[k].At); hi = Vector3.Max(hi, Stands[k].At); } float roots = Vector3.Distance(lo, hi) / 2; hi.Y += 2 * ThicketTile.High; return new() { Roots = roots, Mid = (lo + hi) / 2, R = Vector3.Distance(lo, hi) / 2 + .8f, At = from, N = to - from, Layer = layer }; }
}
