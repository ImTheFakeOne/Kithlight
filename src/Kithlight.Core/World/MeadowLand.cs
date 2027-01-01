using System.Numerics; using System.Runtime.CompilerServices;
namespace Kithlight.Core;

/// <summary>The ground at one point of a plate. Shade: three multipliers, 128 is one, and in the last byte how much of the second texture shows. Up: how much it faces upwards, 255 is all. Next: another layer at the same point, or -1.</summary>
struct GroundSpot { public float Y; public int Next; public uint Shade; public short Coat; public byte Up; }

/// <summary>
/// One zone as the meadow sees it: reads FFXIV's files and makes squares from them. One thread at a time. Keeps the last few plates and squares, because neighbours need them again; its large memory belongs to a MeadowDesk.
/// Every step depends only on the files and the place, never on the order of asking, so all players get the same, and squares meet without a seam.
/// This part knows the zone; what is made of it is in MeadowLook.cs.
/// </summary>
public sealed partial class MeadowLand
{
    /// <summary>A texture of the ground: how it looks, and what its name says. Plants: how many of FFXIV's stand on it where we looked. Due: how many would, if they made no difference between it and the ground beside it.</summary>
    public sealed class Paint { public required string Path { get; init; } public required GroundWord Word { get; init; } public Vector3 Colour; public bool Seen; public float Plants, Due, Trod, Green, Firm; }
    /// <summary>A texture as one material uses it. The same earth can be a meadow in one and a path in the next, so this is what is learnt about. Grass: how far grass belongs on it, 0 to 1.</summary>
    public sealed class Use
    {
        public required int Paint { get; init; } public required string Material { get; init; } public float Grass, Plants, Due; public bool Known;
        /// <summary>No plants told anything about it, and its name neither: the sound underfoot decides, point by point.</summary>
        public bool Weak;
        /// <summary>Earth nobody told anything about. It isn't known to be a path: something grows on it where there is grass near by, and nothing in the middle of a desert.</summary>
        public bool Open;
        /// <summary>The same as Grass for the texture in all its materials, which counts where nobody planted.</summary>
        public float Elsewhere;
        /// <summary>How much of it has a sound underfoot where we looked, and how much of that is grass, or hard.</summary>
        public float Trod, Green, Firm;
    }
    readonly record struct Coat(int First, int Second, int FirstUse, int SecondUse, Vector3 Shade, Vector3 SecondShade, bool Water, bool Lawn = false);
    /// <summary>First: for every whole yalm the first of its spots, or -1. The spots lie in pieces of one size, so that what one plate gives back fits the next. All of it is borrowed.</summary>
    sealed class Plate { public required int[] First; public readonly List<GroundSpot[]> Spots = new(8); public long Used; public const int Piece = 4096; public ref GroundSpot this[int i] => ref Spots[i >> 12][i & Piece - 1]; }
    /// <summary>A sheet of water: triangles in the world, three corners each, in the desk's list.</summary>
    readonly record struct Water(int From, int Count, Vector3 Low, Vector3 High);
    sealed class Square { public required GrassBin[] Bins; public int Count; public long Used; }

    const float Layer = 2, Enough = 40; public const int MostPlates = 12, MostSquares = 140, Samples = 24;
    readonly IGameFiles files; readonly MeadowDesk desk; readonly Func<bool> stop; readonly GrassZone? grass; readonly Dictionary<(int X, int Z), int> plateAt = new(); readonly int size; readonly Dictionary<(int, int), Plate?> plates = new(); readonly Dictionary<int, Square> squares = new(); long clock; readonly bool plantsToo;
    readonly Dictionary<string, int> coats = new(StringComparer.Ordinal), lawnCoats = new(StringComparer.Ordinal); readonly List<Coat> coatList = new(); readonly Dictionary<string, int> paints = new(StringComparer.Ordinal); readonly List<Paint> paintList = new(); readonly Dictionary<(string, int), int> uses = new(); readonly List<Use> useList = new(); readonly bool forest; readonly List<Water> water = new(); readonly MeadowThings? things;
    public string Zone { get; } public IReadOnlyList<Paint> Paints => paintList; public IReadOnlyList<Use> Uses => useList; public GrassZone? Grass => grass; public int Plates => plateAt.Count; public int Things => things?.Count ?? 0;

    /// <summary>
    /// Reads the zone's lists, and looks at some of its plates to learn which earth carries grass here. Null if the zone has no ground of its own. Stop: asked between files, true to give up.
    /// Desk: the memory to work with, taken over from the land before. Plants: also list FFXIV's own plants in every tile, for tools. Nothing in the game needs them, and they are large.
    /// </summary>
    public static MeadowLand? Open(IGameFiles files, string zone, Func<bool> stop, MeadowDesk? desk = null, bool plants = false) { var l = new MeadowLand(files, zone, stop, desk ?? new(), plants); if (l.plateAt.Count == 0) return null; l.Learn(); return l; }
    MeadowLand(IGameFiles files, string zone, Func<bool> stop, MeadowDesk desk, bool plants)
    {
        desk.Owner?.Close(); desk.Owner = this; this.files = files; this.desk = desk; this.stop = stop; plantsToo = plants; Zone = zone; forest = zone.Contains("/fst_", StringComparison.OrdinalIgnoreCase); files.File(zone + "/bgplate/terrain.tera", desk.File); if (TerrainPlates.Read(desk.File) is not { } t || t.Size is < 32 or > 512 || t.Size % 32 != 0) return; size = (int)t.Size; foreach (var (k, v) in t.Plates) plateAt[k] = v;
        things = new(files, zone, desk, stop); Waters(); files.File(zone + "/grass/grass_zone_data.gzd", desk.File); grass = GrassZone.Read(desk.File);
    }
    /// <summary>Gives all borrowed memory back. Called when another land takes the desk.</summary>
    void Close() { foreach (var p in plates.Values) Back(p); plates.Clear(); foreach (var s in squares.Values) desk.Plants.Back(s.Bins); squares.Clear(); things?.Close(); desk.Owner = null; }
    void Back(Plate? p) { if (p is null) return; desk.Ints.Back(p.First); foreach (var s in p.Spots) desk.Spots.Back(s); }
    static int Down(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
    /// <summary>Is there any ground for this square?</summary>
    public bool Has(int x, int z) => size > 0 && (plateAt.ContainsKey((Down(x, size / 32), Down(z, size / 32))) || things!.Lawn(x, z));
    /// <summary>The same for a wide square.</summary>
    public bool HasBroad(int x, int z)
    {
        if (size == 0) return false; const int wide = (int)MeadowBroad.Size; if (size >= wide && size % wide == 0) { if (plateAt.ContainsKey((Down(x, size / wide), Down(z, size / wide)))) return true; } else for (int i = Down(x * wide, size); i <= Down(x * wide + wide - 1, size); i++) for (int k = Down(z * wide, size); k <= Down(z * wide + wide - 1, size); k++) if (plateAt.ContainsKey((i, k))) return true;
        for (int i = 0; i < 4; i++) for (int k = 0; k < 4; k++) if (things!.Lawn(x * 4 + i, z * 4 + k)) return true; return false;
    }
    /// <summary>Every wide square there is, at most so many.</summary>
    public void Broads(int most, HashSet<(int X, int Z)> into)
    {
        into.Clear(); if (size == 0) return; const int wide = (int)MeadowBroad.Size; foreach (var (px, pz) in plateAt.Keys) for (int x = Down(px * size, wide); x <= Down(px * size + size - 1, wide); x++) for (int z = Down(pz * size, wide); z <= Down(pz * size + size - 1, wide); z++) if (into.Count < most) into.Add((x, z)); foreach (var (x, z) in things!.LawnTiles) if (into.Count < most) into.Add((Down(x, 4), Down(z, 4)));
    }
    /// <summary>How many plates would have to be read to make this wide square.</summary>
    public int Missing(int x, int z) { const int wide = (int)MeadowBroad.Size, m = MeadowSheet.Margin; int n = 0; for (int i = Down(x * wide - m, size); i <= Down(x * wide + wide + m, size); i++) for (int k = Down(z * wide - m, size); k <= Down(z * wide + wide + m, size); k++) if (plateAt.ContainsKey((i, k)) && !plates.ContainsKey((i, k))) n++; return n; }

    // ---- what the ground is made of

    int PaintOf(string path) { if (!paints.TryGetValue(path, out int i)) { paints[path] = i = paintList.Count; paintList.Add(new() { Path = path, Word = MeadowWords.Of(path) }); } return i; }
    /// <summary>FFXIV cuts a material up: name.mtrl blends two textures, name_bgs0 and name_bgs1 are the places where only one of them shows. Together they are one piece of work.</summary>
    int UseOf(string material, int paint) { int cut = material.LastIndexOf('/') + 1, end = material.LastIndexOf("_bgs", StringComparison.Ordinal); if (end < cut) end = material.LastIndexOf('.'); if (end < cut) end = material.Length; var k = (material[cut..end], paint); if (!uses.TryGetValue(k, out int i)) { uses[k] = i = useList.Count; useList.Add(new() { Paint = paint, Material = k.Item1 }); } return i; }
    /// <summary>The colour is only read once somebody wants to see it: textures are large.</summary>
    Paint Seen(int i) { var p = paintList[i]; if (p.Seen) return p; p.Seen = true; p.Colour = (files.Small(p.Path, desk.File) ? GroundColour.Read(desk.File) : null) ?? new(-1); return p; }
    /// <summary>
    /// How far grass belongs on it, in the zone as a whole. FFXIV's own plants decide where there were enough to tell: does it carry its share of them, or do they stop where it begins? Then it is a path, even if it is called grass.
    /// Where there were none, the same texture in other materials counts, and in the end its name and whether it is green.
    /// </summary>
    Use Judged(int i)
    {
        var u = useList[i]; if (u.Known) return u; u.Known = true; var p = paintList[u.Paint]; float most = Most(p.Word); if (most == 0) return u;
        bool earth = p.Word is GroundWord.Ground or GroundWord.Unknown or GroundWord.Soil; float name = p.Word switch { GroundWord.Grass => 1, GroundWord.Moss or GroundWord.Leaves => .57f, _ => earth ? .12f : 0 };
        if (p.Word is GroundWord.Ground or GroundWord.Unknown or GroundWord.Moss or GroundWord.Soil && p.Due < Enough && Seen(u.Paint).Colour is var c && c.Y > c.X * .97f && c.Y > c.Z * 1.25f) { name = .85f; earth = false; }
        // FFXIV's own footsteps know better than a name that says little, as in the first zones, where nearly all ground is just "grnd".
        bool dumb = p.Word is GroundWord.Ground or GroundWord.Unknown or GroundWord.Moss or GroundWord.Leaves; var (trod, green, firm) = u.Trod > 60 ? (u.Trod, u.Green, u.Firm) : (p.Trod, p.Green, p.Firm);
        if (trod > 60) { if (firm > .6f * trod) { name = 0; earth = false; } else if (dumb && green > .6f * trod) { name = .85f; earth = false; } } u.Weak = dumb && p.Due < Enough; u.Open = earth && p.Due < Enough && u.Due < Enough;
        u.Elsewhere = Told(p.Plants, p.Due, name); u.Grass = Told(u.Plants, u.Due, u.Elsewhere); return u;
        // What is called grass is only taken for a path when there is no doubt left. For the rest a few dozen missing plants are enough.
        float Told(float plants, float due, float otherwise) => due < Enough ? otherwise : otherwise + (Share(plants / due) * most - otherwise) * (p.Word == GroundWord.Grass ? Smooth(60, 200, due) : Math.Clamp(due / 200, .5f, 1));
    }
    /// <summary>In the zones we looked at a texture carries either three quarters of its due and more, or less than a third: a few strays on a path.</summary>
    static float Share(float s) => Smooth(.35f, .7f, s);
    /// <summary>More than this never belongs on it, whatever stands there.</summary>
    static float Most(GroundWord w) => w switch { GroundWord.Hard or GroundWord.Water => 0, GroundWord.Sand => .5f, GroundWord.Snow => .6f, _ => 1 };
    static float Smooth(float a, float b, float v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
    int CoatOf(string path)
    {
        if (coats.TryGetValue(path, out int i)) return i; var m = path != "" && coatList.Count < 30000 && files.File(path, desk.File) ? GroundMaterial.Read(desk.File) : null; i = -1;
        if (m is not null) { i = coatList.Count; int a = PaintOf(m.First), b = m.Second is null ? -1 : PaintOf(m.Second); coatList.Add(new(a, b, UseOf(path, a), b < 0 ? -1 : UseOf(path, b), m.Shade, m.SecondShade, m.Shader.Contains("water", StringComparison.OrdinalIgnoreCase) || m.Shader.Contains("river", StringComparison.OrdinalIgnoreCase))); } coats[path] = i; return i;
    }
    /// <summary>The grass on a bed or a terrace that is a model of its own. Its colour is that of the model's grass or earth, if it has any with such a name.</summary>
    int LawnCoat(string model)
    {
        if (lawnCoats.TryGetValue(model, out int i)) return i; string from = ""; if (files.File(model, desk.File) && desk.Shape.Read(desk.File)) { var names = new List<string>(); foreach (var g in desk.Shape.Meshes) if (!names.Contains(g.Material)) names.Add(g.Material); foreach (var n in names) if (files.File(n, desk.File) && GroundMaterial.Read(desk.File) is { } m && MeadowWords.Of(m.First) is GroundWord.Grass or GroundWord.Moss or GroundWord.Soil or GroundWord.Leaves) { from = m.First; break; } }
        if (coatList.Count >= 30000) return lawnCoats[model] = -1; i = coatList.Count; paintList.Add(new() { Path = from, Word = GroundWord.Grass, Seen = from == "", Colour = new(-1) }); useList.Add(new() { Paint = paintList.Count - 1, Material = model[(model.LastIndexOf('/') + 1)..], Known = true, Grass = 1, Elsewhere = 1 }); coatList.Add(new(paintList.Count - 1, -1, useList.Count - 1, -1, Vector3.One, Vector3.One, false, true)); return lawnCoats[model] = i;
    }

    /// <summary>Lakes, rivers and the sea, as far as they are models of their own with water in the name.</summary>
    void Waters()
    {
        var shapes = new Dictionary<string, (int From, int Count)>(); var all = desk.Water; all.Clear(); var own = new Heap<Vector3>(64); int looked = 0;
        foreach (var p in things!.Water)
        {
            if (stop() || ++looked > 600) break; if (!shapes.TryGetValue(p.Model, out var shape)) { if (shapes.Count >= 60) continue; shape = (own.Count, 0); if (files.File(p.Model, desk.File) && desk.Shape.Read(desk.File) && desk.Shape.Index.Count < 600_000) { var g = desk.Shape; foreach (var m in g.Meshes) for (int i = 0; i < m.Indices; i++) own.Add(g.At[m.Corner + g.Index[m.Index + i]]); shape.Count = own.Count - shape.From; } shapes[p.Model] = shape; }
            if (shape.Count == 0) continue; if (all.Count + shape.Count > 600_000) return; int from = all.Count; Vector3 low = new(float.MaxValue), high = new(float.MinValue); bool far = false; for (int i = 0; i < shape.Count; i++) { var v = Vector3.Transform(own[shape.From + i], p.Place); far |= Far(v); low = Vector3.Min(low, v); high = Vector3.Max(high, v); all.Add(v); } if (far) all.Count = from; else water.Add(new(from, shape.Count, low, high));
        }
    }

    // ---- plates and squares

    Plate? PlateAt(int px, int pz)
    {
        if (!plateAt.TryGetValue((px, pz), out int number)) return null; if (plates.TryGetValue((px, pz), out var had)) { if (had is not null) had.Used = ++clock; return had; }
        if (plates.Count >= MostPlates) { (int, int) oldest = default; long least = long.MaxValue; foreach (var (k, p) in plates) if ((p?.Used ?? 0) < least) (least, oldest) = (p?.Used ?? 0, k); plates.Remove(oldest, out var gone); Back(gone); }
        var made = files.File(TerrainPlates.Path(Zone, number), desk.File) && desk.Shape.Read(desk.File) ? Flatten(desk.Shape) : null; if (made is not null) made.Used = ++clock; return plates[(px, pz)] = made;
    }
    /// <summary>Looks straight down on a plate at every whole yalm, and notes each piece of ground that faces up there.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    Plate? Flatten(GroundShape shape)
    {
        int side = size + 1; var first = desk.Ints.Take(side * side); Array.Fill(first, -1, 0, side * side); var spots = desk.Flat; spots.Clear(); float half = size / 2f; long work = 0;
        foreach (var m in shape.Meshes)
        {
            int coat = CoatOf(m.Material); var at = shape.At.All.AsSpan(m.Corner, m.Corners); var index = shape.Index.All.AsSpan(m.Index, m.Indices); var colour = shape.Colour.All.AsSpan(m.Corner, m.Corners);
            for (int i = 0; i + 2 < index.Length; i += 3)
            {
                int ia = index[i], ib = index[i + 1], ic = index[i + 2]; var a = at[ia]; var b = at[ib]; var c = at[ic]; if (Far(a) || Far(b) || Far(c)) continue;
                int x0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.X, MathF.Min(b.X, c.X)) + half - .001f)), x1 = Math.Min(size, (int)MathF.Floor(MathF.Max(a.X, MathF.Max(b.X, c.X)) + half + .001f)), z0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) + half - .001f)), z1 = Math.Min(size, (int)MathF.Floor(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) + half + .001f)); if (x1 < x0 || z1 < z0) continue;
                var n = Vector3.Cross(b - a, c - a); float l = n.Length(); if (l < 1e-9f || n.Y / l < .05f) continue; float d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z); if (MathF.Abs(d) < 1e-9f) continue; byte up = (byte)(n.Y / l * 255 + .5f);
                work += (long)(x1 - x0 + 1) * (z1 - z0 + 1); if (work > 6_000_000 || spots.Count > 400_000) { desk.Ints.Back(first); return null; } uint ka = colour[ia], kb = colour[ib], kc = colour[ic]; bool same = ka == kb && kb == kc; uint shade = m.Coloured ? Shade(ka, kb, kc, 1, 0, 0) : Plain; float du = (b.Z - c.Z) / d, dv = (c.Z - a.Z) / d;
                for (int z = z0; z <= z1; z++)
                {
                    float pz = z - half, ru = (c.X - b.X) * (pz - c.Z) / d, rv = (a.X - c.X) * (pz - c.Z) / d; for (int x = x0; x <= x1; x++)
                    {
                        float px = x - half, u = du * (px - c.X) + ru, v = dv * (px - c.X) + rv, w = 1 - u - v; if (u < -.001f || v < -.001f || w < -.001f) continue; ref int head = ref first[z * side + x];
                        spots.Add(new() { Y = u * a.Y + v * b.Y + w * c.Y, Up = up, Shade = !m.Coloured || same ? shade : Shade(ka, kb, kc, u, v, w), Coat = (short)coat, Next = head }); head = spots.Count - 1;
                    }
                }
            }
        }
        if (spots.Count == 0) { desk.Ints.Back(first); return null; } var plate = new Plate { First = first }; for (int i = 0; i < spots.Count; i += Plate.Piece) { var own = desk.Spots.Take(Plate.Piece); spots.Span[i..Math.Min(spots.Count, i + Plate.Piece)].CopyTo(own); plate.Spots.Add(own); } return plate;
    }
    const uint Plain = 0x00808080;
    /// <summary>Mixes the colours of three corners. Half is "as the texture is". Grey is left alone: some whole materials carry a darker grey next to pieces without any colour and would show a hard step if it meant darkness.</summary>
    static uint Shade(uint a, uint b, uint c, float u, float v, float w)
    {
        static Vector4 V(uint k) => new(k & 255, k >> 8 & 255, k >> 16 & 255, k >> 24); var q = Vector4.Clamp(u * V(a) + v * V(b) + w * V(c), Vector4.Zero, new(255)); uint mix = (uint)(q.W + .5f) << 24; if (MathF.Max(q.X, MathF.Max(q.Y, q.Z)) - MathF.Min(q.X, MathF.Min(q.Y, q.Z)) < 10.2f) return Plain | mix;
        q = Vector4.Clamp(q * (256 / 255f), new(51.2f), new(204.8f)); return mix | (uint)(q.X + .5f) | (uint)(q.Y + .5f) << 8 | (uint)(q.Z + .5f) << 16;
    }
    static bool Far(Vector3 v) => !(MathF.Abs(v.X) <= 20000 && MathF.Abs(v.Y) <= 20000 && MathF.Abs(v.Z) <= 20000);
    List<GrassPoint> PointsOf(int cell) { var l = desk.Bins.Points; l.Clear(); foreach (char part in GrassCell.Parts) if (files.File(grass!.Cells[cell].Path(Zone, part), desk.File)) GrassSquare.Read(desk.File, l); return l; }
    Square PlantsOf(int cell)
    {
        if (squares.TryGetValue(cell, out var s)) { s.Used = ++clock; return s; } if (squares.Count >= MostSquares) { int oldest = 0; long least = long.MaxValue; foreach (var (k, q) in squares) if (q.Used < least) (least, oldest) = (q.Used, k); squares.Remove(oldest, out var gone); desk.Plants.Back(gone!.Bins); }
        PointsOf(cell); var bins = desk.Bins.Of(grass!.Cells[cell].Centre, desk.Plants, out int n); return squares[cell] = new() { Bins = bins, Count = n, Used = ++clock };
    }

    /// <summary>Looks at some plates, always the same ones, spread over those with plants on them. In every eighth of a plate it compares how many plants each texture carries with how many would be due to it.</summary>
    void Learn()
    {
        if (grass is null) return; var by = new SortedDictionary<(int, int), List<int>>(); for (int i = 0; i < grass.Cells.Length; i++) { var c = grass.Cells[i].Centre; var k = (Down((int)MathF.Floor(c.X), size), Down((int)MathF.Floor(c.Z), size)); if (!plateAt.ContainsKey(k)) continue; if (!by.TryGetValue(k, out var l)) by[k] = l = new(); l.Add(i); }
        var order = new ((int X, int Z) At, List<int> Cells)[by.Count]; int filled = 0; foreach (var (k, l) in by) order[filled++] = (k, l); int take = Math.Min(Samples, order.Length), side = size + 1; var w = desk.Learn; w.Size(side * side); var (height, count, level, chosen, steps) = (w.Height, w.Count, w.Level, w.Chosen, w.Steps); const int block = 16; int blocks = size / block; var here = new Dictionary<int, (float Area, float Plants)>();
        for (int t = 0; t < take; t++)
        {
            if (stop()) return; var ((px, pz), cells) = order[t * order.Length / take]; if (PlateAt(px, pz) is not { } plate) continue; Array.Fill(height, float.NaN); Array.Clear(count);
            foreach (int c in cells) { if (stop()) return; var q = PlantsOf(c); for (int i = 0; i < q.Count; i++) { ref var g = ref q.Bins[i]; int x = g.X - px * size, z = g.Z - pz * size; if (x < 0 || z < 0 || x > size || z > size) continue; height[z * side + x] = g.Y; count[z * side + x] += g.N; } }
            for (int i = 0; i < chosen.Length; i++)
            {
                int s = plate.First[i], n = count[i]; if (s >= 0) for (int o = plate[s].Next; o >= 0; o = plate[o].Next) if (n > 0 ? MathF.Abs(plate[o].Y - height[i]) < MathF.Abs(plate[s].Y - height[i]) : plate[o].Y > plate[s].Y) s = o; chosen[i] = s; level[i] = s < 0 ? float.NaN : plate[s].Y;
            }
            things!.Steps(px * size, pz * size, side, level, steps);
            for (int bz = 0; bz < blocks; bz++) for (int bx = 0; bx < blocks; bx++)
                {
                    // Ground with plants in sight only; where there are none at all, nothing can be learnt.
                    here.Clear(); float area = 0, plants = 0; for (int z = bz * block; z < bz * block + block; z++) for (int x = bx * block; x < bx * block + block; x++)
                        {
                            int i = z * side + x, s = chosen[i]; if (s < 0) continue; int n = count[i];
                            ref var p = ref plate[s]; if (p.Coat < 0 || p.Up < 204) continue; var c = coatList[p.Coat]; float mix = c.Second < 0 ? 0 : (p.Shade >> 24) / 255f; area++; plants += n; Note(c.FirstUse, 1 - mix, n, steps[i]); if (c.SecondUse >= 0) Note(c.SecondUse, mix, n, steps[i]);
                        }
                    if (plants < 8 || area < 32) continue; foreach (var (use, v) in here) { float due = v.Area * plants / area; var u = useList[use]; u.Plants += v.Plants; u.Due += due; paintList[u.Paint].Plants += v.Plants; paintList[u.Paint].Due += due; }
                }
        }
        void Note(int use, float w, int n, byte step) { if (w < .05f) return; if (step != 0) { var u = useList[use]; var p = paintList[u.Paint]; u.Trod += w; p.Trod += w; if ((step & 15) == 2) { u.Green += w; p.Green += w; } else if (MeadowThings.Hard(step)) { u.Firm += w; p.Firm += w; } } var v = here.GetValueOrDefault(use); here[use] = (v.Area + w, v.Plants + w * n); }
    }
}
