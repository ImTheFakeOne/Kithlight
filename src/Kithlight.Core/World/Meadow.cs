using System.Numerics;
namespace Kithlight.Core;

/// <summary>What grows by itself on a piece of ground. None: nothing may stand there.</summary>
public enum MeadowKind : byte { None, Lush, Dry, Moor, Forest, Shore, Snow, Strange }

/// <summary>A plant FFXIV's own artists put down: where its root stands, how it is turned and how large. Plant counts through the zone's list, 0 to 2 are the plain grasses.</summary>
public readonly record struct MeadowPlant(Vector3 At, Quaternion Turn, Vector2 Size, byte Plant, uint Tint);

/// <summary>
/// A square of the world, 32 yalms wide, as the meadow needs it. Made on a worker, never changed afterwards, the same for everybody.
/// The grids have Side x Side points, row by row along z, the first at the square's low corner, the last on the next square's first, so that neighbours meet without a seam.
/// </summary>
public sealed class MeadowTile
{
    public const float Size = 32; public const int Side = 33;
    public required int X { get; init; } public required int Z { get; init; }
    public float Low { get; init; } public float High { get; init; }
    /// <summary>Height of the ground. NaN: unknown.</summary>
    public required float[] Ground { get; init; }
    /// <summary>How thick the meadow stands, 0 (road, rock, floor, water, sand) to 255.</summary>
    public required byte[] Cover { get; init; }
    /// <summary>The ground's own colour there, sRGB as 0xAABBGGRR, for the foot of the plants. 0: unknown.</summary>
    public required uint[] Tint { get; init; }
    public required MeadowKind[] Kind { get; init; }
    /// <summary>How far this is land of its own accord, 0 to 255, whether a meadow grows there or not: sand, earth, snow. 0 on roads of stone, floors, rock, water, steep slopes and under things. For thickets in lands without grass. Null: nobody has looked.</summary>
    public byte[]? Wild { get; init; }
    public MeadowPlant[] Plants { get; init; } = [];
}

/// <summary>A wide square for what lies far off, 128 yalms across with a point every 4: the same as a MeadowTile, only coarser, so that a whole zone fits into memory. Cover there is the share of the ground round the point that carries meadow.</summary>
public sealed class MeadowBroad
{
    public const float Size = 128, Gap = 4; public const int Side = 33;
    public required int X { get; init; } public required int Z { get; init; }
    public float Low { get; init; } public float High { get; init; }
    public required float[] Ground { get; init; } public required byte[] Cover { get; init; } public required uint[] Tint { get; init; } public required MeadowKind[] Kind { get; init; }
}

/// <summary>Where the meadow comes from: in FFXIV the player's own game files, in tests something made up.</summary>
public interface IMeadowSource
{
    /// <summary>The zone it knows now. Changing it drops everything of the one before.</summary>
    uint Territory { get; set; }
    /// <summary>A square, or null while it is being made or where there is none. Never waits: asking is what starts the work.</summary>
    MeadowTile? Tile(int x, int z);
    /// <summary>False once it is certain that nothing will come for this square.</summary>
    bool Coming(int x, int z);
    /// <summary>Whether there is ground in this zone's files at all. Null while nobody knows yet.</summary>
    bool? Known => Territory != 0;
    /// <summary>A wide square, or null while it is being made or where there is none. Like Tile: asking starts the work, nobody waits.</summary>
    MeadowBroad? Broad(int x, int z) => null;
    bool BroadComing(int x, int z) => false;
}

/// <summary>A few squares held on to: the ground under one thicket. Never changes, so any thread may ask it. Barren: a land without grass, where a thicket stands on sand and earth instead.</summary>
public sealed class MeadowPatch(MeadowTile[] tiles, bool barren) : IMeadowSource
{
    public bool Barren => barren; public uint Territory { get; set; } = 1; public MeadowTile? Tile(int x, int z) { foreach (var t in tiles) if (t.X == x && t.Z == z) return t; return null; } public bool Coming(int x, int z) => Tile(x, z) is not null;
    /// <summary>The squares below a thicket, as far as it can reach.</summary>
    public static MeadowPatch Under(IMeadowSource from, Thicket t, bool barren)
    {
        var l = new List<MeadowTile>(); const float S = MeadowTile.Size, More = 2; for (int z = (int)MathF.Floor((t.Z - t.Radius - More) / S); z <= (int)MathF.Floor((t.Z + t.Radius + More) / S); z++) for (int x = (int)MathF.Floor((t.X - t.Radius - More) / S); x <= (int)MathF.Floor((t.X + t.Radius + More) / S); x++) if (from.Tile(x, z) is { } q) l.Add(q); return new(l.ToArray(), barren);
    }
    /// <summary>The heights below it, as a ThicketDraw wants them: about one for every yalm, and NaN where nothing of it may stand.</summary>
    public float[] Heights(Thicket t, out int side)
    {
        int n = side = 2 * (int)MathF.Ceiling(t.Radius) + 1; var g = new float[n * n]; float gap = t.Radius * 2 / (n - 1); for (int i = 0; i < n * n; i++) g[i] = Look(t.X - t.Radius + i % n * gap, t.Z - t.Radius + i / n * gap, out _, out _, out float y, out _, out _) ? y : float.NaN; return g;
    }
    /// <summary>What a thicket needs to know of a spot. Grows: how good the ground is for it, 0 where nothing may stand, by the rule the meadow itself goes by. Cover: how much of that the meadow does itself. Tint: the ground's colour, 0 to 1, or less than 0.</summary>
    public bool Look(float x, float z, out float grows, out float cover, out float y, out MeadowKind kind, out Vector3 tint)
    {
        grows = 0; tint = new(-1); if (!this.Ask(x, z, out cover, out y, out kind) || float.IsNaN(y)) return false; const int S = MeadowTile.Side; int tx = (int)MathF.Floor(x / MeadowTile.Size), tz = (int)MathF.Floor(z / MeadowTile.Size); var t = Tile(tx, tz)!; float fx = Math.Clamp(x - tx * MeadowTile.Size, 0, MeadowTile.Size), fz = Math.Clamp(z - tz * MeadowTile.Size, 0, MeadowTile.Size); int i = Math.Min((int)fx, S - 2), k = Math.Min((int)fz, S - 2), at = k * S + i; fx -= i; fz -= k;
        int near = at + (fz > .5f ? S : 0) + (fx > .5f ? 1 : 0); bool soft = barren && t.Wild is { } w && w[near] > 0; if (t.Cover[near] == 0) cover = 0; if (cover <= 0 && !soft) return false; grows = soft ? MathF.Max(cover, this.Wild(x, z)) : cover;
        var c = t.Tint[near]; if (c != 0) tint = new Vector3(c & 255, c >> 8 & 255, c >> 16 & 255) / 255; return true;
    }
}

public static class MeadowAsk
{
    /// <summary>
    /// What a finished square says about one spot: how thick the meadow stands (0 bare, 1 full), the height of the ground (NaN: none there) and what grows. False as long as the square isn't made, and then asking has ordered it; Coming tells whether it ever will be.
    /// Costs two looks into a table and never allocates. The square already knows of paving, steps, lamps, walls and water. Kind is None exactly where cover is 0.
    /// </summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public static bool Ask(this IMeadowSource from, float x, float z, out float cover, out float ground, out MeadowKind kind)
    {
        cover = 0; ground = float.NaN; kind = MeadowKind.None; if (!(MathF.Abs(x) < 1e6f && MathF.Abs(z) < 1e6f)) return false; int tx = (int)MathF.Floor(x / MeadowTile.Size), tz = (int)MathF.Floor(z / MeadowTile.Size); if (from.Tile(tx, tz) is not { } t) return false;
        float fx = Math.Clamp(x - tx * MeadowTile.Size, 0, MeadowTile.Size), fz = Math.Clamp(z - tz * MeadowTile.Size, 0, MeadowTile.Size); int i = Math.Min((int)fx, MeadowTile.Side - 2), k = Math.Min((int)fz, MeadowTile.Side - 2); fx -= i; fz -= k; float known = 0, height = 0, best = 0;
        for (int n = 0; n < 4; n++)
        {
            int at = (k + (n >> 1)) * MeadowTile.Side + i + (n & 1); float w = ((n & 1) == 0 ? 1 - fx : fx) * (n < 2 ? 1 - fz : fz); if (w <= 0) continue; float y = t.Ground[at]; if (!float.IsNaN(y)) { known += w; height += w * y; } float c = w * t.Cover[at] / 255; cover += c; if (c > best) (best, kind) = (c, t.Kind[at]);
        }
        if (known > 0) ground = height / known; return true;
    }
    /// <summary>The same for land that carries no meadow: how far it is land all the same, 0 to 1.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public static float Wild(this IMeadowSource from, float x, float z)
    {
        if (!(MathF.Abs(x) < 1e6f && MathF.Abs(z) < 1e6f)) return 0; int tx = (int)MathF.Floor(x / MeadowTile.Size), tz = (int)MathF.Floor(z / MeadowTile.Size); if (from.Tile(tx, tz) is not { Wild: { } w }) return 0; float fx = Math.Clamp(x - tx * MeadowTile.Size, 0, MeadowTile.Size), fz = Math.Clamp(z - tz * MeadowTile.Size, 0, MeadowTile.Size); int i = Math.Min((int)fx, MeadowTile.Side - 2), k = Math.Min((int)fz, MeadowTile.Side - 2), at = k * MeadowTile.Side + i; fx -= i; fz -= k;
        return ((w[at] * (1 - fx) + w[at + 1] * fx) * (1 - fz) + (w[at + MeadowTile.Side] * (1 - fx) + w[at + MeadowTile.Side + 1] * fx) * fz) / 255;
    }
}
