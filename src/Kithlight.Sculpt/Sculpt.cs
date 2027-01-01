using System.Numerics; using Kithlight.Core.Models;
namespace Kithlight.Sculpting;

/// <summary>One place on a skin, for painters: change what you like.</summary>
public struct Spot { public Vector3 P, N, C, Flow; public float Glow, Gloss, Hair, /*on the nearest shape: along it, and round it with .5 on the ridge*/ U, V; public Stuff Stuff; internal int J0, J1, J2, J3; internal Vector4 W; }
public delegate void Painter(ref Spot s);
public enum Pupil { Round, Slit, Bar, None }

/// <summary>
/// A kith in the making. Units are free: the finished body is scaled to the height of its species. Feet at y = 0, facing +z, its left is +x. docs/SCULPT.md explains it all.
/// </summary>
public sealed partial class Sculpt
{
    internal sealed class Skin { public string Name = ""; public float Melt = .6f, Cell, Keep = 1; public readonly List<Shape> Shapes = new(); public Func<Vector3, float>? Relief; public float ReliefMost; public readonly List<Painter> Painters = new(); }
    internal sealed class Limb { public string Name = "", Parent = ""; public Vector3 At, Axis; public Anim Anim; public float Amp = 1, Phase; }
    internal readonly List<Skin> Skins = new(); internal readonly List<Limb> Limbs = new() { new() { Name = "root" } }; internal readonly List<Piece> Pieces = new(); internal readonly List<Action> Later = new(); Skin skin; int alone;
    /// <summary>How high it floats above the ground, in sculpt units. 0 stands on it.</summary>
    public float Hover; /// <summary>How high the face is, for the portrait of somebody tall. 0 shows all of them.</summary>
    public float Face; /// <summary>How many triangles the near, middle and far bodies may have.</summary>
    public int Near = 12000, Middle = 4000, Far = 1000; /// <summary>How much edges are worn lighter and hollows darkened. 0 not at all.</summary>
    public float Wear = 1;
    public Sculpt() { skin = new Skin { Name = "body" }; Skins.Add(skin); }
    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    // --- Joints ---
    /// <summary>A joint. Names ending in L get a twin ending in R on the other side. Movements are the animator's: docs/SCULPT.md lists them.</summary>
    public Sculpt Joint(string name, string parent, float x, float y, float z, Anim anim, float amp = 1, float phase = 0, Vector3 axis = default)
    {
        if (!Limbs.Exists(l => l.Name == parent)) throw new InvalidOperationException($"{name} hangs on {parent}, which isn't there yet"); Limbs.Add(new() { Name = name, Parent = parent, At = V(x, y, z), Anim = anim, Amp = amp, Phase = phase, Axis = axis });
        if (name.EndsWith('L')) Limbs.Add(new() { Name = Shape.Other(name), Parent = Shape.Other(parent), At = V(-x, y, z), Anim = anim, Amp = amp, Phase = phase, Axis = new(axis.X, -axis.Y, -axis.Z) }); return this;
    }
    /// <summary>A chain of joints called name1, name2...: tails, necks, tentacles.</summary>
    public Sculpt Chain(string name, string parent, Anim anim, IReadOnlyList<Vector3> at, float amp = 1, float phase = 0) { bool l = name.EndsWith('L'); var b = l ? name[..^1] : name; for (int i = 0; i < at.Count; i++) { var n = b + (i + 1) + (l ? "L" : ""); Joint(n, i == 0 ? parent : b + i + (l ? "L" : ""), at[i].X, at[i].Y, at[i].Z, anim, amp, phase); } return this; }

    // --- Skins: each is one unbroken surface. Two skins only cut into one another, with a crisp edge ---
    /// <summary>What is added next belongs to this skin. melt: how softly its shapes flow together. fine: the size of its smallest detail, 0 lets the size of the kith decide. keep: over 1 keeps more triangles here (faces, paws), under 1 fewer.</summary>
    public Sculpt Use(string name, float? melt = null, float? fine = null, float? keep = null) { skin = Skins.Find(s => s.Name == name)!; if (skin is null) Skins.Add(skin = new Skin { Name = name }); skin.Melt = melt ?? skin.Melt; skin.Cell = fine ?? skin.Cell; skin.Keep = keep ?? skin.Keep; return this; }
    /// <summary>Pushes the surface of the present skin in (over 0) or out (under 0) by what `depth` says for a place: bark, cracks, folds. most: the most it ever moves.</summary>
    public Sculpt Relief(float most, Func<Vector3, float> depth) { skin.Relief = depth; skin.ReliefMost = most; return this; }
    /// <summary>Paints the present skin with any rule you can write down. Runs after all brushes.</summary>
    public Sculpt Tint(Painter paint) { skin.Painters.Add(paint); return this; }

    // --- Shapes ---
    Shape Add(Shape s, Coat coat) { s.Coat = coat; s.Skin = skin.Name; skin.Shapes.Add(s); return s; }
    public Shape Ball(Vector3 at, Vector3 r, Coat coat, Vector3 turn = default) => Add(new Shape { Kind = Kind.Ball, C = at, R = Vector3.Max(r, new(.01f)), Q = Turn(turn) }, coat);
    public Shape Ball(Vector3 at, float r, Coat coat) => Ball(at, new Vector3(r), coat);
    /// <summary>A box with rounded edges; half sizes.</summary>
    public Shape Box(Vector3 at, Vector3 half, float round, Coat coat, Vector3 turn = default) => Add(new Shape { Kind = Kind.Box, C = at, R = half, Round = MathF.Min(round, MathF.Min(half.X, MathF.Min(half.Y, half.Z))), Q = Turn(turn) }, coat);
    /// <summary>A rounded limb between two points, with its own radius at each end.</summary>
    public Shape Bone(Vector3 a, Vector3 b, float ra, float rb, Coat coat) => Loft([a, b], [ra, rb], null, coat).Ends(1);
    /// <summary>The work horse: ovals along a curve. w and h are half widths and half heights, spread evenly along the points. up: where `height` points. sq: 2 is round, more is boxy. Trunks, necks, limbs, heads.</summary>
    public Shape Loft(IReadOnlyList<Vector3> at, IReadOnlyList<float> w, IReadOnlyList<float>? h, Coat coat, Vector3? up = null, float sq = 2)
    {
        int n = Math.Clamp((Math.Max(at.Count, Math.Max(w.Count, h?.Count ?? 0)) - 1) * 6, 8, 30); var s = new Shape { Kind = Kind.Loft, Sq = sq }; (s.S, s.T, s.X, s.Y) = Shape.Frames(at, n, up ?? Vector3.UnitY); s.W = Array.ConvertAll(Shape.Spline(w, n), x => MathF.Max(x, .02f)); s.H = h is null ? s.W : Array.ConvertAll(Shape.Spline(h, n), x => MathF.Max(x, .02f)); return Add(s, coat);
    }
    /// <summary>Only part of the way round: shells, armour, petals, wing covers, with a real thickness. from and to: 0 and 1 are underneath, .5 is the ridge.</summary>
    public Shape Plate(IReadOnlyList<Vector3> at, IReadOnlyList<float> w, IReadOnlyList<float>? h, Coat coat, float from, float to, float thick, Vector3? up = null, float sq = 2) { var s = Loft(at, w, h, coat, up, sq); s.From = from; s.To = to; s.Thick = thick; return s; }
    /// <summary>A cone along a curve that ends in a point, in a skin of its own so that it stays sharp: horns, claws, thorns, teeth.</summary>
    public Shape Horn(IReadOnlyList<Vector3> at, float r, Coat coat, float tip = .1f) => Alone(Loft(at, Enumerable.Range(0, at.Count).Select(i => r * (1 + (tip - 1) * i / (at.Count - 1))).ToArray(), null, coat));
    /// <summary>Takes a shape out of its skin and gives it one of its own.</summary>
    public Shape Alone(Shape s) { var from = Skins.Find(k => k.Name == s.Skin)!; from.Shapes.Remove(s); var k = new Skin { Name = s.Skin + "#" + ++alone, Melt = from.Melt, Cell = from.Cell, Keep = from.Keep }; Skins.Add(k); k.Shapes.Add(s); s.Skin = k.Name; return s; }
    static Quaternion Turn(Vector3 deg) => Quaternion.CreateFromYawPitchRoll(deg.Y * MathF.PI / 180, deg.X * MathF.PI / 180, deg.Z * MathF.PI / 180);
    public static void Sides(Action<float> f) { f(1); f(-1); }

    // --- Soft patterns for Relief and Tint ---
    public static float Smooth(float a, float b, float x) { x = Math.Clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
    static float Hash(int x, int y, int z) { uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2147483647u; h = (h ^ h >> 13) * 1274126177u; return ((h ^ h >> 16) & 0xFFFFFF) / (float)0xFFFFFF; }
    /// <summary>Soft noise, 0 to 1. One bump to a unit.</summary>
    public static float Noise(Vector3 p) { int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z); var f = p - new Vector3(x, y, z); f = f * f * (new Vector3(3) - 2 * f); float L(float a, float b, float t) => a + (b - a) * t; return L(L(L(Hash(x, y, z), Hash(x + 1, y, z), f.X), L(Hash(x, y + 1, z), Hash(x + 1, y + 1, z), f.X), f.Y), L(L(Hash(x, y, z + 1), Hash(x + 1, y, z + 1), f.X), L(Hash(x, y + 1, z + 1), Hash(x + 1, y + 1, z + 1), f.X), f.Y), f.Z); }
    /// <summary>Broken stone: how far a place is from the nearest crack (0 on it), and which piece it lies in (0 to 1). One piece to a unit.</summary>
    public static (float Edge, float Piece) Cells(Vector3 p)
    {
        int x = (int)MathF.Floor(p.X), y = (int)MathF.Floor(p.Y), z = (int)MathF.Floor(p.Z); float a = 9, b = 9, id = 0; for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) for (int k = -1; k <= 1; k++) { int X = x + i, Y = y + j, Z = z + k; float d = Vector3.Distance(p, new Vector3(X + Hash(X, Y, Z), Y + Hash(X + 57, Y, Z), Z + Hash(X, Y + 91, Z))); if (d < a) { b = a; a = d; id = Hash(X, Y, Z + 31); } else if (d < b) b = d; } return (b - a, id);
    }
    public static Vector3 Rgb(uint c) => MeshBuilder.Rgb(c);
}
