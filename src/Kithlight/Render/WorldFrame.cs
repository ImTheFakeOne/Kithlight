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
/// <summary>The zone's light and air right now.</summary>
public struct SceneLight { public Vector3 SunDir, SunColour, Ambient, FogColour; public float FogStart, FogEnd, FogMost; }

/// <summary>Everything of ours in the world for one frame. Filled by the game thread, then only read. Never holds anything of Direct3D's.</summary>
public sealed class WorldFrame
{
    public Matrix4x4 ViewProj; public Vector3 Eye; public float Time; public SceneLight Light;
    public readonly List<KithDraw> Kith = new(); public readonly List<ShadowDraw> Shadows = new(); public readonly List<RingDraw> Rings = new(); public readonly List<MoteDraw> Motes = new();
    public Matrix4x4[] Parts = new Matrix4x4[1024]; public int PartCount;
    public bool Empty => Kith.Count + Shadows.Count + Rings.Count + Motes.Count == 0;
    /// <summary>Room for the matrices of one mesh. Fill it before asking for more.</summary>
    public Span<Matrix4x4> Rent(int n, out int at) { if (PartCount + n > Parts.Length) Array.Resize(ref Parts, Math.Max(Parts.Length * 2, PartCount + n)); at = PartCount; PartCount += n; return Parts.AsSpan(at, n); }
    public void Clear() { Kith.Clear(); Shadows.Clear(); Rings.Clear(); Motes.Clear(); PartCount = 0; }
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
