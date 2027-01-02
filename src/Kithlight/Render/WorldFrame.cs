using System.Numerics; using Kithlight.Core.Models;
namespace Kithlight.Render;

/// <summary>One kith (or lantern, or person of ours) to draw. Its part matrices start at PartsAt in WorldFrame.Parts, one for each of Mesh.Parts, already in world space.</summary>
public struct KithDraw { public KithMesh Mesh; public int PartsAt; public Vector3 Centre; public float Radius, Alpha, Flash, Dim, Time, Seed; public Vector3 FlashColor; public bool Prismatic, Elder; }
/// <summary>A soft dark patch, laid onto whatever ground or steps are below.</summary>
public struct ShadowDraw { public Vector3 Centre; public float Radius, Height, Alpha; }
/// <summary>A flat ring laid onto the ground. Inner and outer in yalms.</summary>
public struct RingDraw { public Vector3 Centre; public float Inner, Outer, Alpha; public Vector3 Colour; }
/// <summary>A small picture facing the camera: a spark, petal, bubble. Shape picks which. Additive ones glow.</summary>
public struct MoteDraw { public Vector3 Pos; public float Size, Turn, Alpha; public Vector3 Colour; public int Shape; public bool Additive; }
/// <summary>A thicket to draw. Ground holds Side x Side heights over the square from (X - Radius, Z - Radius) to (X + Radius, Z + Radius), row by row along X, NaN where nothing can grow. The array never changes once it has been handed over, so the renderer may keep what it makes of it. Stir (0 to 1) shakes the growth round At: somebody unseen is moving in there.
/// Alpha is for coming up out of the ground and going again: with less of it there are fewer plants. Height (1 as usual) presses a whole field low, with every plant still there and hanging away from From: somebody battles in it and has to be seen.
/// Land: the same ground out of FFXIV's files, with how thick the meadow stands on it and in which colour. Where it is given nothing grows on bare ground, and the meadow's own grass is the body of the thicket.</summary>
public struct ThicketDraw { public Kithlight.Core.Thicket Shape; public float[] Ground; public Kithlight.Core.MeadowPatch? Land; public int Side; public float Alpha, Stir, Height = 1; public Vector3 At, From; public ThicketDraw() { Shape = null!; Ground = null!; } }
/// <summary>The zone's light and air right now.</summary>
public struct SceneLight { public Vector3 SunDir, SunColour, Ambient, FogColour; public float FogStart, FogEnd, FogMost; }

/// <summary>Everything of ours in the world for one frame. Filled by the game thread, then only read. Never holds anything of Direct3D's.</summary>
public sealed class WorldFrame
{
    public Matrix4x4 ViewProj; public Vector3 Eye; public float Time; /// <summary>Where the player stands, round whom the camera turns. The meadow's detail goes by the distance from there, so that turning changes nothing. Null: by the distance from the eye.</summary>
    public Vector3? Hub; public SceneLight Light;
    public readonly List<KithDraw> Kith = new(); public readonly List<ShadowDraw> Shadows = new(); public readonly List<RingDraw> Rings = new(); public readonly List<MoteDraw> Motes = new(); public readonly List<ThicketDraw> Thickets = new();
    /// <summary>Everybody whose legs push the growth aside: where, and how wide (W).</summary>
    public readonly List<Vector4> Walkers = new();
    /// <summary>Round spots where the meadow leaves room for something FFXIV's server has put there, an aetheryte for one: where, and how wide (W). The nearest first.</summary>
    public readonly List<Vector4> Bare = new();
    public Matrix4x4[] Parts = new Matrix4x4[4096]; public int PartCount;
    public bool Empty => Kith.Count + Shadows.Count + Rings.Count + Motes.Count + Thickets.Count == 0;
    /// <summary>Room for the matrices of one mesh. Fill it before asking for more.</summary>
    public Span<Matrix4x4> Rent(int n, out int at) { if (PartCount + n > Parts.Length) Array.Resize(ref Parts, Math.Max(Parts.Length * 2, PartCount + n)); at = PartCount; PartCount += n; return Parts.AsSpan(at, n); }
    public void Clear() { Kith.Clear(); Shadows.Clear(); Rings.Clear(); Motes.Clear(); Thickets.Clear(); Walkers.Clear(); Bare.Clear(); PartCount = 0; }
}

/// <summary>How much detail is drawn: 0 low, 1 normal, 2 high. Kept apart from the painters, so that the game can set it without Direct3D being there.</summary>
public static class Lavish
{
    public static int Level = 1; /// <summary>How far the meadow goes: 0 near by only, 1 to the horizon, 2 to the horizon and thicker on the way there. MeadowField.How says what that means.</summary>
    public static int MeadowFar = 1;
}

/// <summary>Where a finished WorldFrame goes.</summary>
public interface IWorldLayer
{
    /// <summary>False: use the old painter this frame.</summary>
    bool Working { get; }
    /// <summary>An empty frame to fill. Not the one being drawn.</summary>
    WorldFrame Begin();
    /// <summary>The frame is complete, and may be drawn from any thread from now on.</summary>
    void Submit(WorldFrame f);
}
