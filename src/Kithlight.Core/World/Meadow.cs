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
    /// <summary>A wide square, or null while it is being made or where there is none. Like Tile: asking starts the work, nobody waits.</summary>
    MeadowBroad? Broad(int x, int z) => null;
    bool BroadComing(int x, int z) => false;
}

public static class MeadowAsk
{
    /// <summary>
    /// What a finished square says about one spot: how thick the meadow stands (0 bare, 1 full), the height of the ground (NaN: none there) and what grows. False as long as the square isn't made, and then asking has ordered it; Coming tells whether it ever will be.
    /// Costs two looks into a table and never allocates. The square already knows of paving, steps, lamps, walls and water. Kind is None exactly where cover is 0.
    /// </summary>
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
}
