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
