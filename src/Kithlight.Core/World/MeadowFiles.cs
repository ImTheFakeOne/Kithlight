using System.Numerics;
namespace Kithlight.Core;

// Readers for what FFXIV's own files say about the ground. Worked out by looking at the bytes; docs/MEADOW.md tells what each field is and how it was proven.
// All of them take a file as it comes off a stranger's disk: null means "nothing here to go by", never an exception.

/// <summary>A square of FFXIV's own grass, 32 yalms wide, as the zone's list names it. There are three files for each, and all three together are its plants.</summary>
public readonly record struct GrassCell(byte X, byte Y, byte Z, Vector3 Centre)
{
    public string Path(string zone, char part) => $"{zone}/grass/{X:000}_{Y:000}_{Z:000}_{part}.ggd";
    public const string Parts = "hml"; public const float Reach = 16.5f;
}

/// <summary>grass/grass_zone_data.gzd: which squares there are, and which plants.</summary>
public sealed class GrassZone
{
    public required GrassCell[] Cells { get; init; } public required string[] Models { get; init; }
    public static GrassZone? Read(byte[]? file)
    {
        var b = new GameBytes(file); if (!b.Is(0, "dzg\0")) return null; int models = b.U8(15); long n = b.U16(8) + b.U16(10) + b.U16(12), at = 0x7C + 256L * models; if (!b.Has(at, n * 20)) return null;
        var names = new string[models]; for (int i = 0; i < models; i++) names[i] = b.Text(0x7C + 256L * i, 0x7C + 256L * (i + 1));
        var seen = new HashSet<int>(); var cells = new List<GrassCell>();
        for (long i = 0; i < n; i++, at += 20) { var c = new Vector3(b.F32(at), b.F32(at + 4), b.F32(at + 8)); byte z = b.U8(at + 17), y = b.U8(at + 18), x = b.U8(at + 19); if (Math.Abs(c.X) < 20000 && Math.Abs(c.Y) < 20000 && Math.Abs(c.Z) < 20000 && seen.Add(x << 16 | y << 8 | z)) cells.Add(new(x, y, z, c)); }
        return b.Bad ? null : new() { Cells = [.. cells], Models = names };
    }
}

/// <summary>One plant out of a .ggd square. Root: where it touches the ground. Its own point lies a tenth of its height deeper.</summary>
public readonly record struct GrassPoint(Vector3 Root, Quaternion Turn, float Height, float Width, byte Plant);

public static class GrassSquare
{
    public const int MostPlants = 60000;
    /// <summary>Adds the plants of one file to the list. False if the file is not what it should be; then nothing is added.</summary>
    public static bool Read(byte[]? file, List<GrassPoint> into)
    {
        var b = new GameBytes(file); if (!b.Is(0, " dgg")) return false; int parts = b.U8(8); if (parts > 8) return false; var c = new Vector3(b.F32(0x44), b.F32(0x48), b.F32(0x4C)); int was = into.Count;
        for (int p = 0; p < parts; p++)
        {
            long o = b.U32(12 + 4 * p); if (o == 0) continue; if (!b.Is(o, "dgs\0")) { into.RemoveRange(was, into.Count - was); return false; }
            long at = o + 100; for (int kind = 0; kind < 36; kind++)
            {
                int n = b.U16(o + 28 + 2 * kind); if (n == 0) continue; if (!b.Has(at, 26L * n) || into.Count - was + n > MostPlants) { into.RemoveRange(was, into.Count - was); return false; }
                for (int i = 0; i < n; i++, at += 26)
                {
                    var q = new Quaternion(b.F16(at + 6), b.F16(at + 8), b.F16(at + 10), b.F16(at + 12)); float l = q.Length(), h = b.F16(at + 14), w = b.F16(at + 16); var place = new Vector3(b.F16(at), b.F16(at + 2), b.F16(at + 4));
                    if (l is < .5f or > 2 || h is <= 0 or > 50 || w is <= 0 or > 50 || Math.Abs(place.X) > 64 || Math.Abs(place.Z) > 64 || Math.Abs(place.Y) > 64) continue; q = Quaternion.Normalize(q);
                    // Grass is sunk by a tenth of its height along its own stem. Models (3 and up) stand on the ground as they are.
                    if (kind < 3) place += Vector3.Transform(new Vector3(0, h * .1f, 0), q); into.Add(new(c + place, q, h, w, (byte)kind));
                }
            }
        }
        if (!b.Bad) return true; into.RemoveRange(was, into.Count - was); return false;
    }
}

/// <summary>bgplate/terrain.tera: which plates of ground there are, and where.</summary>
public static class TerrainPlates
{
    /// <summary>Plate number by place. A plate covers Size yalms from (X * Size, Z * Size) on.</summary>
    public static (float Size, Dictionary<(int X, int Z), int> Plates)? Read(byte[]? file)
    {
        var b = new GameBytes(file); long n = b.U32(4); uint size = b.U32(8); if (n is 0 or > 20000 || size is < 8 or > 4096 || !b.Has(52, n * 4)) return null;
        var d = new Dictionary<(int, int), int>(); for (int i = 0; i < n; i++) d.TryAdd((b.I16(52 + 4 * i), b.I16(54 + 4 * i)), i); return b.Bad ? null : (size, d);
    }
    public static string Path(string zone, int plate) => $"{zone}/bgplate/{plate:0000}.mdl";
}

/// <summary>A piece of ground with one material. Places are relative to the plate's middle.</summary>
public sealed class GroundMesh
{
    public required string Material { get; init; } public required Vector3[] At { get; init; } public required ushort[] Index { get; init; }
    /// <summary>A multiplier for the texture in X, Y, Z (.5 is none), and in W how much of the second texture shows. Null: no colours, so first texture only.</summary>
    public Vector4[]? Colour { get; init; }
}

/// <summary>The finest level of a model: places, triangles, colours and the names of its materials. Enough for ground, nothing more.</summary>
public static class GroundModel
{
    const int MostCorners = 400000;
    public static List<GroundMesh>? Read(byte[]? file)
    {
        var b = new GameBytes(file); int decls = b.U16(12); long vertices = b.U32(16), indices = b.U32(28), at = 0x44; if (decls == 0 || !b.Has(at, decls * 136L)) return null; long decl = at; at += decls * 136L;
        long textSize = b.U32(at + 4), text = at + 8; if (!b.Has(text, textSize)) return null; at = text + textSize; if (!b.Has(at, 56)) return null;
        int meshes = b.U16(at + 4), attributes = b.U16(at + 6), parts = b.U16(at + 8), materials = b.U16(at + 10), elements = b.U16(at + 24), shadows = b.U8(at + 26), shadowParts = b.U16(at + 38); at += 56 + 32L * elements;
        int first = b.U16(at), count = b.U16(at + 2); at += 180; long mesh = at; at += 36L * meshes + 4L * attributes + 20L * shadows + 16L * parts + 12L * shadowParts; if (b.Bad || !b.Has(at, 4L * materials) || first + count > meshes || meshes > decls) return null;
        var list = new List<GroundMesh>(); int corners = 0;
        for (int m = first; m < first + count; m++)
        {
            long o = mesh + 36L * m; int n = b.U16(o), mat = b.U16(o + 8); long tri = b.U32(o + 4), start = b.U32(o + 16); corners += n; if (n == 0 || tri < 3 || mat >= materials) continue; if (tri % 3 != 0 || tri > MostCorners * 6 || corners > MostCorners || !b.Has(indices + 2 * start, 2 * tri)) return null;
            long place = -1, colour = -1; int placeStep = 0, colourStep = 0, placeType = 0;
            for (int e = 0; e < 17; e++)
            {
                long d = decl + 136L * m + 8 * e; int stream = b.U8(d), off = b.U8(d + 1), type = b.U8(d + 2), use = b.U8(d + 3), index = b.U8(d + 4); if (stream == 255) break; if (stream > 2) continue; long from = vertices + b.U32(o + 20 + 4 * stream) + off; int step = b.U8(o + 32 + stream);
                if (use == 0 && index == 0 && type is 2 or 3 or 14) (place, placeStep, placeType) = (from, step, type); else if (use == 7 && index == 0 && type is 5 or 8) (colour, colourStep) = (from, step);
            }
            int wide = placeType == 14 ? 8 : 12; if (place < 0 || !b.Has(place, (long)(n - 1) * placeStep + wide)) return null; if (colour >= 0 && !b.Has(colour, (long)(n - 1) * colourStep + 4)) colour = -1;
            var p = new Vector3[n]; for (int i = 0; i < n; i++) { long v = place + (long)i * placeStep; p[i] = placeType == 14 ? new(b.F16(v), b.F16(v + 2), b.F16(v + 4)) : new(b.F32(v), b.F32(v + 4), b.F32(v + 8)); }
            Vector4[]? c = null; if (colour >= 0) { c = new Vector4[n]; for (int i = 0; i < n; i++) { long v = colour + (long)i * colourStep; c[i] = new Vector4(b.U8(v), b.U8(v + 1), b.U8(v + 2), b.U8(v + 3)) / 255; } }
            var ix = new ushort[tri]; for (long i = 0; i < tri; i++) if ((ix[i] = b.U16(indices + 2 * (start + i))) >= n) return null;
            long name = b.U32(at + 4L * mat); list.Add(new() { Material = name < textSize ? b.Text(text + name, text + textSize) : "", At = p, Index = ix, Colour = c });
        }
        return b.Bad ? null : list;
    }
}

/// <summary>What a material is made of: its one or two colour textures, and what each is multiplied with.</summary>
public sealed class GroundMaterial
{
    public string Shader { get; private init; } = ""; public string First { get; private init; } = ""; public string? Second { get; private init; } public Vector3 Shade { get; private init; } = Vector3.One; public Vector3 SecondShade { get; private init; } = Vector3.One;
    const uint FirstColour = 0x1E6FEF9C, SecondColour = 0x6968DF0A, FirstShade = 0x2C2A34DD, OtherShade = 0x3F8AC211;
    public static GroundMaterial? Read(byte[]? file)
    {
        var b = new GameBytes(file); int set = b.U16(6), texts = b.U16(8), shader = b.U16(10), textures = b.U8(12), names = textures + b.U8(13) + b.U8(14), more = b.U8(15); long text = 16 + 4L * names, end = text + texts, at = end + more + set; if (b.Bad || textures == 0 || !b.Has(at, 12)) return null;
        string Name(int i) => i < textures ? b.Text(text + b.U16(16 + 4L * i), end) : ""; int keys = b.U16(at + 2), constants = b.U16(at + 4), samplers = b.U16(at + 6); at += 12 + 8L * keys; long con = at, sam = at + 8L * constants, val = sam + 12L * samplers; string one = "", two = ""; Vector3 a = Vector3.One, c = Vector3.One;
        for (int i = 0; i < samplers; i++) { uint id = b.U32(sam + 12L * i); if (id == FirstColour) one = Name(b.U8(sam + 12L * i + 8)); else if (id == SecondColour) two = Name(b.U8(sam + 12L * i + 8)); }
        for (int i = 0; i < constants; i++) { uint id = b.U32(con + 8L * i); if (id is not (FirstShade or OtherShade) || b.U16(con + 8L * i + 6) < 12) continue; long o = val + b.U16(con + 8L * i + 4); var v = Vector3.Clamp(new(b.F32(o), b.F32(o + 4), b.F32(o + 8)), Vector3.Zero, new(4)); if (id == FirstShade) a = v; else c = v; }
        if (b.Bad) return null; for (int i = 0; one == "" && i < textures; i++) if (Name(i).EndsWith("_d.tex", StringComparison.OrdinalIgnoreCase)) one = Name(i); if (one == "") return null;
        return new() { Shader = b.Text(text + shader, end), First = one, Second = two == "" || two.Contains("/dummy", StringComparison.OrdinalIgnoreCase) ? null : two, Shade = a, SecondShade = c };
    }
}

/// <summary>The average colour of a texture, out of one of its smallest levels.</summary>
public static class GroundColour
{
    /// <summary>Linear light, 0 to 1. Null if the format is none we read.</summary>
    public static Vector3? Read(byte[]? file)
    {
        var b = new GameBytes(file); uint format = b.U32(4); int w = b.U16(8), h = b.U16(10), levels = Math.Min((int)b.U16(14), 13); int block = format switch { 0x3420 => 8, 0x3430 or 0x3431 => 16, 0x1450 or 0x1451 => 0, _ => -1 }; if (b.Bad || block < 0 || w == 0 || h == 0 || levels == 0) return null;
        int level = 0; while (level + 1 < levels && Math.Max(w >> level, h >> level) > 8) level++; w = Math.Max(1, w >> level); h = Math.Max(1, h >> level); long at = b.U32(28 + 4 * level); if (w > 256 || h > 256) return null; var sum = Vector3.Zero; int n = 0;
        if (block == 0) for (int i = 0; i < w * h; i++) { sum += Light(b.U8(at + 4L * i + 2), b.U8(at + 4L * i + 1), b.U8(at + 4L * i)); n++; }
        else for (int i = 0; i < (w + 3) / 4 * ((h + 3) / 4); i++)
            {
                long o = at + (long)i * block + block - 8; int a = b.U16(o), c = b.U16(o + 2); uint bits = b.U32(o + 4); var x = Wide(a); var y = Wide(c); bool four = a > c || block == 16;
                for (int t = 0; t < 16; t++) { var v = (bits >> 2 * t & 3) switch { 0 => x, 1 => y, 2 => four ? (2 * x + y) / 3 : (x + y) / 2, _ => four ? (x + 2 * y) / 3 : Vector3.Zero }; sum += Light(v.X, v.Y, v.Z); n++; }
            }
        return b.Bad || n == 0 ? null : sum / n;
    }
    static Vector3 Wide(int c) => new((c >> 11) * 255 / 31f, (c >> 5 & 63) * 255 / 63f, (c & 31) * 255 / 31f);
    static Vector3 Light(float r, float g, float b) => new(Linear(r / 255), Linear(g / 255), Linear(b / 255));
    public static float Linear(float s) => s <= .04045f ? s / 12.92f : MathF.Pow((s + .055f) / 1.055f, 2.4f);
    public static float Screen(float l) => l <= 0 ? 0 : l >= 1 ? 1 : l <= .0031308f ? l * 12.92f : 1.055f * MathF.Pow(l, 1 / 2.4f) - .055f;
    /// <summary>Linear light to sRGB, 0xAABBGGRR.</summary>
    public static uint Pack(Vector3 l) => 0xFF000000u | (uint)(Screen(l.X) * 255 + .5f) | (uint)(Screen(l.Y) * 255 + .5f) << 8 | (uint)(Screen(l.Z) * 255 + .5f) << 16;
}

/// <summary>level/bg.lgb: what has been placed in a zone, layer by layer. A shared group, an .sgb file, holds such layers as well.</summary>
public static class PlacedModels
{
    /// <summary>A plain model (with the collision file it has, or Box when its collision is a box round it), or a shared group of more parts.</summary>
    public readonly record struct Part(string Model, string Solid, bool Box, string Group, Matrix4x4 Place);
    public static List<Part> Read(byte[]? file)
    {
        var l = new List<Part>(); var b = new GameBytes(file); long group = b.Is(0, "LGB1") && b.Is(12, "LGP1") ? 0x14 : b.Is(0, "SGB1") && b.Is(12, "SCN1") ? 0x14 + b.U32(0x14) : -1; if (group < 0) return l; long list0 = group + b.U32(group + 8), layers = b.U32(group + 12); if (layers > 4000 || !b.Has(list0, 4 * layers)) return l; int looked = 0;
        for (long i = 0; i < layers; i++)
        {
            long layer = list0 + b.U32(list0 + 4 * i), list = layer + b.U32(layer + 8), n = b.U32(layer + 12); if (!b.Has(layer, 28) || !b.Has(list, 4 * n)) continue;
            for (long k = 0; k < n && ++looked < 300000; k++)
            {
                long o = list + b.U32(list + 4 * k); if (!b.Has(o, 64)) continue; uint type = b.U32(o); if (type is not (1 or 6)) continue; var name = b.Text(o + b.U32(o + 48), b.Length); if (name == "") continue; Vector3 at = V(o + 12), turn = V(o + 24), scale = V(o + 36);
                var place = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateRotationX(turn.X) * Matrix4x4.CreateRotationY(turn.Y) * Matrix4x4.CreateRotationZ(turn.Z) * Matrix4x4.CreateTranslation(at);
                if (type == 6) l.Add(new("", "", false, name, place)); else { uint way = b.U32(o + 56); l.Add(new(name, way == 1 ? b.Text(o + b.U32(o + 52), b.Length) : "", way == 2, "", place)); }
            }
        }
        return l; Vector3 V(long at) => new(b.F32(at), b.F32(at + 4), b.F32(at + 8));
    }
}
