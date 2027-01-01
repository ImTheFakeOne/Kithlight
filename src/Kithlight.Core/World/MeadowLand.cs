using System.Numerics;
namespace Kithlight.Core;

/// <summary>
/// One zone as the meadow sees it: reads FFXIV's files and makes tiles from them. One thread at a time. Keeps the last few plates and squares, because neighbours need them again.
/// Every step depends only on the files and the place, never on the order of asking, so all players get the same, and tiles meet without a seam.
/// </summary>
public sealed class MeadowLand
{
    /// <summary>A texture of the ground: how it looks, and what its name says. Plants: how many of FFXIV's stand on it where we looked. Due: how many would, if they made no difference between it and the ground beside it.</summary>
    public sealed class Paint { public required string Path { get; init; } public required GroundWord Word { get; init; } public Vector3 Colour; public bool Seen; public float Plants, Due, Trod, Green, Firm; }
    /// <summary>A texture as one material uses it. The same earth can be a meadow in one and a path in the next, so this is what is learnt about. Grass: how far grass belongs on it, 0 to 1.</summary>
    public sealed class Use
    {
        public required int Paint { get; init; } public required string Material { get; init; } public float Grass, Plants, Due; public bool Known;
        /// <summary>No plants told anything about it, and its name neither: the sound underfoot decides, point by point.</summary>
        public bool Weak;
        /// <summary>The same as Grass for the texture in all its materials, which counts where nobody planted.</summary>
        public float Elsewhere;
        /// <summary>How much of it has a sound underfoot where we looked, and how much of that is grass, or hard.</summary>
        public float Trod, Green, Firm;
    }
    readonly record struct Coat(int First, int Second, int FirstUse, int SecondUse, Vector3 Shade, Vector3 SecondShade, bool Water);
    /// <summary>The ground at one point of a plate. Up: how much it faces upwards. Mix: how much of the second texture shows. Next: another layer at the same point, or -1.</summary>
    struct Spot { public float Y, Up, Mix; public Vector3 Shade; public int Coat, Next; }
    sealed class Plate { public required int[] First; public required Spot[] Spots; public long Used; }
    /// <summary>A sheet of water: triangles in the world, three corners each.</summary>
    sealed class Water { public required Vector3[] Corners; public Vector3 Low, High; }
    sealed class Square { public required GrassPoint[] Plants; public long Used; }

    // Yalms. What one point of ground can depend on reaches Margin far; a tile looks that far over its own edge.
    const int Margin = 24, Wide = MeadowTile.Side + 2 * Margin, All = Wide * Wide, Nearby = 14; const float Grown = 4.5f, Layer = 2, Enough = 40; public const int MostPlates = 12, MostSquares = 140, Samples = 24;
    readonly IGameFiles files; readonly Func<bool> stop; readonly GrassZone? grass; readonly Dictionary<(int, int), List<int>> byTile = new(); readonly Dictionary<(int X, int Z), int> plateAt = new(); readonly int size; readonly Dictionary<(int, int), Plate?> plates = new(); readonly Dictionary<int, Square> squares = new(); long clock;
    readonly Dictionary<string, int> coats = new(StringComparer.Ordinal); readonly List<Coat> coatList = new(); readonly Dictionary<string, int> paints = new(StringComparer.Ordinal); readonly List<Paint> paintList = new(); readonly Dictionary<(string, int), int> uses = new(); readonly List<Use> useList = new(); readonly bool forest; readonly List<Water> water = new(); readonly MeadowThings? things;
    public string Zone { get; } public IReadOnlyList<Paint> Paints => paintList; public IReadOnlyList<Use> Uses => useList; public GrassZone? Grass => grass; public int Plates => plateAt.Count; public int Things => things?.Count ?? 0;

    /// <summary>Reads the zone's lists, and looks at some of its plates to learn which earth carries grass here. Null if the zone has no ground of its own. Stop: asked between files, true to give up.</summary>
    public static MeadowLand? Open(IGameFiles files, string zone, Func<bool> stop) { var l = new MeadowLand(files, zone, stop); if (l.plateAt.Count == 0) return null; l.Learn(); return l; }
    MeadowLand(IGameFiles files, string zone, Func<bool> stop)
    {
        this.files = files; this.stop = stop; Zone = zone; forest = zone.Contains("/fst_", StringComparison.OrdinalIgnoreCase); if (TerrainPlates.Read(files.File(zone + "/bgplate/terrain.tera")) is not { } t || t.Size is < 32 or > 512 || t.Size % 32 != 0) return; size = (int)t.Size; foreach (var (k, v) in t.Plates) plateAt[k] = v;
        things = new(files, zone, stop); water = Waters(); grass = GrassZone.Read(files.File(zone + "/grass/grass_zone_data.gzd")); if (grass is null) return;
        for (int i = 0; i < grass.Cells.Length; i++) { var c = grass.Cells[i].Centre; for (int x = Tile(c.X - GrassCell.Reach); x <= Tile(c.X + GrassCell.Reach); x++) for (int z = Tile(c.Z - GrassCell.Reach); z <= Tile(c.Z + GrassCell.Reach); z++) { if (!byTile.TryGetValue((x, z), out var l)) byTile[(x, z)] = l = new(); l.Add(i); } }
    }
    static int Tile(float v) => (int)MathF.Floor(v / MeadowTile.Size);
    static int Down(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
    /// <summary>Is there any ground for this square?</summary>
    public bool Has(int x, int z) => size > 0 && plateAt.ContainsKey((Down(x, size / 32), Down(z, size / 32)));

    // ---- what the ground is made of

    int PaintOf(string path) { if (!paints.TryGetValue(path, out int i)) { paints[path] = i = paintList.Count; paintList.Add(new() { Path = path, Word = MeadowWords.Of(path) }); } return i; }
    /// <summary>FFXIV cuts a material up: name.mtrl blends two textures, name_bgs0 and name_bgs1 are the places where only one of them shows. Together they are one piece of work.</summary>
    int UseOf(string material, int paint) { int cut = material.LastIndexOf('/') + 1, end = material.LastIndexOf("_bgs", StringComparison.Ordinal); if (end < cut) end = material.LastIndexOf('.'); if (end < cut) end = material.Length; var k = (material[cut..end], paint); if (!uses.TryGetValue(k, out int i)) { uses[k] = i = useList.Count; useList.Add(new() { Paint = paint, Material = k.Item1 }); } return i; }
    /// <summary>The colour is only read once somebody wants to see it: textures are large.</summary>
    Paint Seen(int i) { var p = paintList[i]; if (p.Seen) return p; p.Seen = true; p.Colour = GroundColour.Read(files.File(p.Path)) ?? new(-1); return p; }
    /// <summary>
    /// How far grass belongs on it, in the zone as a whole. FFXIV's own plants decide where there were enough to tell: does it carry its share of them, or do they stop where it begins? Then it is a path, even if it is called grass.
    /// Where there were none, the same texture in other materials counts, and in the end its name and whether it is green.
    /// </summary>
    Use Judged(int i)
    {
        var u = useList[i]; if (u.Known) return u; u.Known = true; var p = paintList[u.Paint]; float most = Most(p.Word); if (most == 0) return u;
        float name = p.Word switch { GroundWord.Grass => 1, GroundWord.Moss or GroundWord.Leaves => .35f, GroundWord.Ground or GroundWord.Unknown or GroundWord.Soil => .12f, _ => 0 };
        if (p.Word is GroundWord.Ground or GroundWord.Unknown or GroundWord.Moss or GroundWord.Soil && p.Due < Enough && Seen(u.Paint).Colour is var c && c.Y > c.X * .97f && c.Y > c.Z * 1.25f) name = .85f;
        // FFXIV's own footsteps know better than a name that says little, as in the first zones, where nearly all ground is just "grnd".
        bool dumb = p.Word is GroundWord.Ground or GroundWord.Unknown or GroundWord.Moss or GroundWord.Leaves; var (trod, green, firm) = u.Trod > 60 ? (u.Trod, u.Green, u.Firm) : (p.Trod, p.Green, p.Firm);
        if (trod > 60) { if (firm > .6f * trod) name = 0; else if (dumb && green > .6f * trod) name = .85f; } u.Weak = dumb && p.Due < Enough;
        u.Elsewhere = Told(p.Plants, p.Due, name); u.Grass = Told(u.Plants, u.Due, u.Elsewhere); return u;
        float Told(float plants, float due, float otherwise) => due < Enough ? otherwise : otherwise + (Share(plants / due) * most - otherwise) * Math.Clamp(due / 200, .5f, 1);
    }
    /// <summary>In the zones we looked at a texture carries either three quarters of its due and more, or less than a third: a few strays on a path.</summary>
    static float Share(float s) => Smooth(.35f, .7f, s);
    /// <summary>More than this never belongs on it, whatever stands there.</summary>
    static float Most(GroundWord w) => w switch { GroundWord.Hard or GroundWord.Water => 0, GroundWord.Sand => .5f, GroundWord.Snow => .6f, _ => 1 };
    static float Smooth(float a, float b, float v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
    int CoatOf(string path)
    {
        if (coats.TryGetValue(path, out int i)) return i; var m = path == "" ? null : GroundMaterial.Read(files.File(path)); i = -1;
        if (m is not null) { i = coatList.Count; int a = PaintOf(m.First), b = m.Second is null ? -1 : PaintOf(m.Second); coatList.Add(new(a, b, UseOf(path, a), b < 0 ? -1 : UseOf(path, b), m.Shade, m.SecondShade, m.Shader.Contains("water", StringComparison.OrdinalIgnoreCase) || m.Shader.Contains("river", StringComparison.OrdinalIgnoreCase))); } coats[path] = i; return i;
    }

    /// <summary>Lakes, rivers and the sea, as far as they are models of their own with water in the name.</summary>
    List<Water> Waters()
    {
        var all = new List<Water>(); var shapes = new Dictionary<string, List<GroundMesh>?>(); long corners = 0;
        foreach (var p in things!.Water.Take(600))
        {
            if (stop()) break; if (!shapes.TryGetValue(p.Model, out var shape)) { if (shapes.Count >= 60) continue; shapes[p.Model] = shape = GroundModel.Read(files.File(p.Model)); } if (shape is null) continue;
            foreach (var m in shape) { if ((corners += m.Index.Length) > 600_000) return all; var at = m.At.Select(v => Vector3.Transform(v, p.Place)).ToArray(); if (at.Any(Far)) continue; all.Add(new() { Corners = [.. m.Index.Select(i => at[i])], Low = at.Aggregate(Vector3.Min), High = at.Aggregate(Vector3.Max) }); }
        }
        return all;
    }

    // ---- plates and squares

    Plate? PlateAt(int px, int pz)
    {
        if (!plateAt.TryGetValue((px, pz), out int number)) return null; if (plates.TryGetValue((px, pz), out var had)) { if (had is not null) had.Used = ++clock; return had; }
        if (plates.Count >= MostPlates) { var oldest = plates.MinBy(p => p.Value?.Used ?? 0).Key; plates.Remove(oldest); }
        var made = Flatten(GroundModel.Read(files.File(TerrainPlates.Path(Zone, number)))); if (made is not null) made.Used = ++clock; return plates[(px, pz)] = made;
    }
    // Kept from one tile to the next, so that making one leaves little rubbish behind: collecting it would hold up the game.
    readonly List<Spot> spotsNow = new(24000); readonly List<GrassPoint> plantsNow = new(), squareNow = new();
    /// <summary>Looks straight down on a plate at every whole yalm, and notes each piece of ground that faces up there.</summary>
    Plate? Flatten(List<GroundMesh>? meshes)
    {
        if (meshes is null) return null; int side = size + 1; var first = new int[side * side]; Array.Fill(first, -1); var spots = spotsNow; spots.Clear(); float half = size / 2f; long work = 0;
        foreach (var m in meshes)
        {
            int coat = CoatOf(m.Material);
            for (int i = 0; i + 2 < m.Index.Length; i += 3)
            {
                int ia = m.Index[i], ib = m.Index[i + 1], ic = m.Index[i + 2]; var a = m.At[ia]; var b = m.At[ib]; var c = m.At[ic]; if (Far(a) || Far(b) || Far(c)) continue;
                var n = Vector3.Cross(b - a, c - a); float l = n.Length(); if (l < 1e-9f || n.Y / l < .05f) continue; float up = n.Y / l, d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z); if (MathF.Abs(d) < 1e-9f) continue;
                int x0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.X, MathF.Min(b.X, c.X)) + half - .001f)), x1 = Math.Min(size, (int)MathF.Floor(MathF.Max(a.X, MathF.Max(b.X, c.X)) + half + .001f)), z0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) + half - .001f)), z1 = Math.Min(size, (int)MathF.Floor(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) + half + .001f));
                if (x1 < x0 || z1 < z0) continue; work += (long)(x1 - x0 + 1) * (z1 - z0 + 1); if (work > 6_000_000 || spots.Count > 400_000) return null;
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++)
                    {
                        float px = x - half, pz = z - half, u = ((b.Z - c.Z) * (px - c.X) + (c.X - b.X) * (pz - c.Z)) / d, v = ((c.Z - a.Z) * (px - c.X) + (a.X - c.X) * (pz - c.Z)) / d, w = 1 - u - v; if (u < -.001f || v < -.001f || w < -.001f) continue;
                        var s = new Spot { Y = u * a.Y + v * b.Y + w * c.Y, Up = up, Shade = Vector3.One, Coat = coat }; if (m.Colour is { } k) { var q = u * k[ia] + v * k[ib] + w * k[ic]; s.Mix = Math.Clamp(q.W, 0, 1); s.Shade = Shade(new(q.X, q.Y, q.Z)); }
                        int at = z * side + x; s.Next = first[at]; first[at] = spots.Count; spots.Add(s);
                    }
            }
        }
        return spots.Count == 0 ? null : new() { First = first, Spots = [.. spots] };
    }
    /// <summary>Half is "as the texture is". Grey is left alone: some whole materials carry a darker grey next to pieces without any colour and would show a hard step if it meant darkness.</summary>
    static Vector3 Shade(Vector3 c) => MathF.Max(c.X, MathF.Max(c.Y, c.Z)) - MathF.Min(c.X, MathF.Min(c.Y, c.Z)) < .04f ? Vector3.One : Vector3.Clamp(c * 2, new(.4f), new(1.6f));
    static bool Far(Vector3 v) => Math.Abs(v.X) > 20000 || Math.Abs(v.Y) > 20000 || Math.Abs(v.Z) > 20000;
    GrassPoint[] PlantsOf(int cell)
    {
        if (squares.TryGetValue(cell, out var s)) { s.Used = ++clock; return s.Plants; } if (squares.Count >= MostSquares) squares.Remove(squares.MinBy(q => q.Value.Used).Key);
        var l = squareNow; l.Clear(); foreach (char part in GrassCell.Parts) GrassSquare.Read(files.File(grass!.Cells[cell].Path(Zone, part)), l); squares[cell] = s = new() { Plants = [.. l], Used = ++clock }; return s.Plants;
    }

    /// <summary>Looks at some plates, always the same ones, spread over those with plants on them. In every eighth of a plate it compares how many plants each texture carries with how many would be due to it.</summary>
    void Learn()
    {
        if (grass is null) return; var by = new SortedDictionary<(int, int), List<int>>(); for (int i = 0; i < grass.Cells.Length; i++) { var c = grass.Cells[i].Centre; var k = (Down((int)MathF.Floor(c.X), size), Down((int)MathF.Floor(c.Z), size)); if (!plateAt.ContainsKey(k)) continue; if (!by.TryGetValue(k, out var l)) by[k] = l = new(); l.Add(i); }
        var order = by.ToArray(); int take = Math.Min(Samples, order.Length), side = size + 1; var height = new float[side * side]; var count = new int[side * side]; var level = new float[side * side]; var chosen = new int[side * side]; var steps = new byte[side * side]; const int block = 16; int blocks = size / block; var here = new Dictionary<int, (float Area, float Plants)>();
        for (int t = 0; t < take; t++)
        {
            if (stop()) return; var ((px, pz), cells) = order[t * order.Length / take]; if (PlateAt(px, pz) is not { } plate) continue; Array.Fill(height, float.NaN); Array.Clear(count);
            foreach (int c in cells)
            {
                if (stop()) return; foreach (var g in PlantsOf(c)) { int x = (int)MathF.Round(g.Root.X) - px * size, z = (int)MathF.Round(g.Root.Z) - pz * size; if (x < 0 || z < 0 || x > size || z > size) continue; height[z * side + x] = g.Root.Y; count[z * side + x]++; }
            }
            for (int i = 0; i < chosen.Length; i++)
            {
                int s = plate.First[i], n = count[i]; if (s >= 0) for (int o = plate.Spots[s].Next; o >= 0; o = plate.Spots[o].Next) if (n > 0 ? MathF.Abs(plate.Spots[o].Y - height[i]) < MathF.Abs(plate.Spots[s].Y - height[i]) : plate.Spots[o].Y > plate.Spots[s].Y) s = o; chosen[i] = s; level[i] = s < 0 ? float.NaN : plate.Spots[s].Y;
            }
            things!.Steps(px * size, pz * size, side, level, steps);
            for (int bz = 0; bz < blocks; bz++) for (int bx = 0; bx < blocks; bx++)
                {
                    // Ground with plants in sight only; where there are none at all, nothing can be learnt.
                    here.Clear(); float area = 0, plants = 0; for (int z = bz * block; z < bz * block + block; z++) for (int x = bx * block; x < bx * block + block; x++)
                        {
                            int i = z * side + x, s = chosen[i]; if (s < 0) continue; int n = count[i];
                            ref var p = ref plate.Spots[s]; if (p.Coat < 0 || p.Up < .8f) continue; var c = coatList[p.Coat]; float mix = c.Second < 0 ? 0 : p.Mix; area++; plants += n; Note(c.FirstUse, 1 - mix, n, steps[i]); if (c.SecondUse >= 0) Note(c.SecondUse, mix, n, steps[i]);
                        }
                    if (plants < 8 || area < 32) continue; foreach (var (use, v) in here) { float due = v.Area * plants / area; var u = useList[use]; u.Plants += v.Plants; u.Due += due; paintList[u.Paint].Plants += v.Plants; paintList[u.Paint].Due += due; }
                }
        }
        void Note(int use, float w, int n, byte step) { if (w < .05f) return; if (step != 0) { var u = useList[use]; var p = paintList[u.Paint]; u.Trod += w; p.Trod += w; if ((step & 15) == 2) { u.Green += w; p.Green += w; } else if (MeadowThings.Hard(step)) { u.Firm += w; p.Firm += w; } } var v = here.GetValueOrDefault(use); here[use] = (v.Area + w, v.Plants + w * n); }
    }

    // ---- tiles

    /// <summary>A layer of ground under one point of the window. Held: how much of the plants near by stand on it. Close: square of the distance to the nearest of them.</summary>
    struct Floor { public Spot Spot; public float Held, Close; public int Next; }
    readonly int[] firstFloor = new int[All]; Floor[] floors = new Floor[All * 2]; int floorCount;
    readonly float[] y = new float[All], up = new float[All], close = new float[All], thick = new float[All], mix = new float[All], fit = new float[All], path = new float[All], roots = new float[All], tended = new float[All], hard = new float[All], sand = new float[All], snow = new float[All], earth = new float[All], cover = new float[All], blur = new float[All], wet = new float[All], land = new float[All]; readonly int[] coat = new int[All]; readonly byte[] steps = new byte[All]; readonly Vector3[] tint = new Vector3[All], around = new Vector3[All];
    readonly float[] around1 = new float[All], around2 = new float[All], here1 = new float[All], here2 = new float[All]; readonly float[] free = new float[MeadowTile.Side * MeadowTile.Side]; readonly double[] sums = new double[(Wide + 1) * (Wide + 1)];

    /// <summary>Makes a tile. Null if there is no ground there, or if it was told to stop.</summary>
    public MeadowTile? Make(int tx, int tz)
    {
        if (!Has(tx, tz)) return null; int ox = tx * 32 - Margin, oz = tz * 32 - Margin; var plants = plantsNow; plants.Clear(); var seen = new SortedSet<int>(); float mid = (Wide - 1) / 2f, far = mid + Grown + GrassCell.Reach;
        for (int x = tx - 3; x <= tx + 3; x++) for (int z = tz - 3; z <= tz + 3; z++) if (byTile.TryGetValue((x, z), out var l)) foreach (int c in l) { var m = grass!.Cells[c].Centre; if (MathF.Abs(m.X - ox - mid) < far + 16 && MathF.Abs(m.Z - oz - mid) < far + 16) seen.Add(c); }
        // Inside FFXIV's own squares of grass its artists decided about every spot; some yalms outside them nobody did.
        Array.Clear(tended); foreach (int c in seen) { var m = grass!.Cells[c].Centre; for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++) tended[z * Wide + x] = MathF.Max(tended[z * Wide + x], Math.Clamp(2.2f - MathF.Max(MathF.Abs(ox + x - m.X), MathF.Abs(oz + z - m.Z)) / 16, 0, 1)); }
        foreach (int c in seen) { if (stop()) return null; plants.AddRange(PlantsOf(c)); }
        if (!Layers(ox, oz)) return null; foreach (var g in plants) Hold(g, ox, oz); Choose(); things!.Steps(ox, oz, Wide, y, steps); Array.Clear(roots); foreach (var g in plants) { int x = (int)MathF.Round(g.Root.X) - ox, z = (int)MathF.Round(g.Root.Z) - oz; if (x >= 0 && z >= 0 && x < Wide && z < Wide && MathF.Abs(y[z * Wide + x] - g.Root.Y) < Layer) roots[z * Wide + x]++; } Flood(ox, oz); Cover();
        Lands(); Soften(cover); Soften(sand, 3); Soften(snow); Colours(); const int side = MeadowTile.Side; var tile = new MeadowTile { X = tx, Z = tz, Ground = new float[side * side], Cover = new byte[side * side], Wild = new byte[side * side], Tint = new uint[side * side], Kind = new MeadowKind[side * side], Plants = Own(plants, tx, tz, ox, oz), Low = Lowest(out float high), High = high }; bool any = false; things!.Free(tx, tz, y, Wide, Margin, free);
        for (int z = 0; z < side; z++) for (int x = 0; x < side; x++)
            {
                int i = (z + Margin) * Wide + x + Margin, o = z * side + x; tile.Ground[o] = y[i]; if (float.IsNaN(y[i])) continue; any = true; tile.Tint[o] = tint[i].X < 0 ? 0 : GroundColour.Pack(tint[i]);
                // Edges are soft for about a yalm, but never climb a steep slope, run into water or spread over a road.
                float c = cover[i] * Smooth(.72f, .8f, up[i]) * (1 - wet[i]) * (1 - path[i]) * free[o]; tile.Cover[o] = c < .06f ? (byte)0 : (byte)(c * 255 + .5f); tile.Wild[o] = land[i] * free[o] is var l && l < .06f ? (byte)0 : (byte)(l * 255 + .5f); if (tile.Cover[o] > 0) tile.Kind[o] = KindOf(around[i], sand[i], snow[i], earth[i]);
            }
        return any ? tile : null;
    }
    /// <summary>All ground under the window. A point on the line between two plates belongs to the one after it, and to the one before only if that has nothing there.</summary>
    bool Layers(int ox, int oz)
    {
        floorCount = 0; for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++)
            {
                int wx = ox + x, wz = oz + z, px = Down(wx, size), pz = Down(wz, size), i = z * Wide + x; firstFloor[i] = -1; bool lx = wx == px * size, lz = wz == pz * size; int ax = wx - px * size, az = wz - pz * size;
                if (In(px, pz, ax, az, i) || lx && In(px - 1, pz, size, az, i) || lz && In(px, pz - 1, ax, size, i) || lx && lz && In(px - 1, pz - 1, size, size, i)) continue;
            }
        return floorCount > 0;
    }
    bool In(int px, int pz, int x, int z, int into)
    {
        if (PlateAt(px, pz) is not { } p) return false; int s = p.First[z * (size + 1) + x]; if (s < 0) return false;
        for (int n = 0; s >= 0 && n < 16; n++) { if (floorCount == floors.Length) Array.Resize(ref floors, floors.Length * 2); floors[floorCount] = new() { Spot = p.Spots[s], Close = float.MaxValue, Next = firstFloor[into] }; firstFloor[into] = floorCount++; s = p.Spots[s].Next; } return true;
    }
    const float Whole = 3 / (MathF.PI * Grown * Grown);
    /// <summary>Lays a plant's weight on the ground round it, on the layer it stands on. All weights together make one plant.</summary>
    void Hold(in GrassPoint g, int ox, int oz)
    {
        float gx = g.Root.X - ox, gz = g.Root.Z - oz; int z1 = Math.Min(Wide - 1, (int)MathF.Floor(gz + Grown)), x0 = Math.Max(0, (int)MathF.Ceiling(gx - Grown)), x1 = Math.Min(Wide - 1, (int)MathF.Floor(gx + Grown));
        for (int z = Math.Max(0, (int)MathF.Ceiling(gz - Grown)); z <= z1; z++) for (int x = x0; x <= x1; x++)
            {
                float d = (x - gx) * (x - gx) + (z - gz) * (z - gz); if (d >= Grown * Grown) continue;
                for (int f = firstFloor[z * Wide + x]; f >= 0; f = floors[f].Next) { ref var o = ref floors[f]; if (MathF.Abs(o.Spot.Y - g.Root.Y) >= Layer) continue; float k = 1 - d / (Grown * Grown); o.Held += k * k * Whole; if (d < o.Close) o.Close = d; }
            }
    }
    /// <summary>Of several layers the one that holds most of FFXIV's plants, the topmost if there are none. Water lying over it makes it wet.</summary>
    void Choose()
    {
        for (int i = 0; i < All; i++)
        {
            y[i] = float.NaN; up[i] = mix[i] = hard[i] = sand[i] = snow[i] = earth[i] = thick[i] = wet[i] = 0; close[i] = float.MaxValue; coat[i] = -1; tint[i] = new(-1); int best = -1; float top = float.MinValue, held = -1;
            for (int f = firstFloor[i]; f >= 0; f = floors[f].Next) if (!Watery(floors[f].Spot)) top = MathF.Max(top, floors[f].Spot.Y);
            for (int f = firstFloor[i]; f >= 0; f = floors[f].Next) { ref var o = ref floors[f]; if (Watery(o.Spot)) continue; float h = o.Spot.Y == top ? o.Held * 1.5f + .001f : o.Held; if (h > held) (held, best) = (h, f); }
            if (best < 0) continue; var s = floors[best].Spot; for (int f = firstFloor[i]; f >= 0; f = floors[f].Next) if (Watery(floors[f].Spot) && floors[f].Spot.Y > s.Y - .05f) wet[i] = 1;
            y[i] = s.Y; up[i] = s.Up; thick[i] = floors[best].Held; close[i] = floors[best].Close; if (s.Coat < 0) { hard[i] = 1; continue; }
            coat[i] = s.Coat; var c = coatList[s.Coat]; mix[i] = c.Second < 0 ? 0 : s.Mix; var col = Vector3.Zero; float known = 0; Add(i, c.First, 1 - mix[i], c.Shade, ref col, ref known); if (c.Second >= 0) Add(i, c.Second, mix[i], c.SecondShade, ref col, ref known); if (known > .01f) tint[i] = Vector3.Clamp(col / known * s.Shade, Vector3.Zero, Vector3.One);
        }
    }
    void Add(int i, int paint, float w, Vector3 shade, ref Vector3 colour, ref float known)
    {
        if (w < .004f) return; var p = Seen(paint); if (p.Colour.X >= 0) { colour += w * p.Colour * shade; known += w; }
        switch (p.Word) { case GroundWord.Hard or GroundWord.Water: hard[i] += w; break; case GroundWord.Sand: sand[i] += w; break; case GroundWord.Snow: snow[i] += w; break; case GroundWord.Leaves or GroundWord.Soil: earth[i] += w; break; }
    }
    bool Watery(in Spot s) => s.Coat >= 0 && coatList[s.Coat].Water;
    /// <summary>Finds what lies under sheets of water.</summary>
    void Flood(int ox, int oz)
    {
        foreach (var w in water)
        {
            if (w.Low.X > ox + Wide || w.High.X < ox || w.Low.Z > oz + Wide || w.High.Z < oz) continue; long work = 0;
            for (int t = 0; t + 2 < w.Corners.Length; t += 3)
            {
                var a = w.Corners[t]; var b = w.Corners[t + 1]; var c = w.Corners[t + 2]; float d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z); if (MathF.Abs(d) < 1e-6f) continue; var n = Vector3.Cross(b - a, c - a); if (MathF.Abs(n.Y) < .3f * n.Length()) continue;
                int x0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.X, MathF.Min(b.X, c.X)) - ox)), x1 = Math.Min(Wide - 1, (int)MathF.Floor(MathF.Max(a.X, MathF.Max(b.X, c.X)) - ox)), z0 = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) - oz)), z1 = Math.Min(Wide - 1, (int)MathF.Floor(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) - oz)); if (x1 < x0 || z1 < z0) continue; if ((work += (x1 - x0 + 1) * (z1 - z0 + 1)) > 2_000_000) break;
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { float px = ox + x, pz = oz + z, u = ((b.Z - c.Z) * (px - c.X) + (c.X - b.X) * (pz - c.Z)) / d, v = ((c.Z - a.Z) * (px - c.X) + (a.X - c.X) * (pz - c.Z)) / d, q = 1 - u - v; if (u >= -.001f && v >= -.001f && q >= -.001f && u * a.Y + v * b.Y + q * c.Y > y[z * Wide + x] - .05f) wet[z * Wide + x] = 1; }
            }
        }
    }
    /// <summary>
    /// How thick the meadow stands. Where FFXIV's artists planted, they also showed what stays bare: a texture that holds far fewer plants than the ground around it is a path there, whatever its name.
    /// Out of reach of their plants, the texture's standing in the whole zone counts.
    /// </summary>
    void Cover()
    {
        Array.Clear(fit); Array.Clear(path); var used = new SortedSet<int>(); for (int i = 0; i < All; i++) if (coat[i] >= 0) { var c = coatList[coat[i]]; used.Add(c.First); if (c.Second >= 0) used.Add(c.Second); }
        float Part(int i, int paint) { if (coat[i] < 0) return 0; var c = coatList[coat[i]]; return (c.First == paint ? 1 - mix[i] : 0) + (c.Second == paint ? mix[i] : 0); }
        bool Counts(int i) => up[i] > .8f && coat[i] >= 0; Box(around1, i => Counts(i) ? 1 : 0); Box(around2, i => Counts(i) ? roots[i] : 0);
        foreach (int paint in used)
        {
            float most = Most(paintList[paint].Word); Box(here1, i => Counts(i) ? Part(i, paint) : 0); Box(here2, i => Counts(i) ? roots[i] * Part(i, paint) : 0);
            for (int i = 0; i < All; i++)
            {
                float w = Part(i, paint); if (w < .004f) continue; var c = coatList[coat[i]]; var use = Judged(c.First == paint ? c.FirstUse : c.SecondUse); float zone = use.Elsewhere + (use.Grass - use.Elsewhere) * tended[i]; if (use.Weak && (steps[i] & 15) == 2) zone = MathF.Max(zone, .85f); float  due = around1[i] < 1 ? 0 : here1[i] * around2[i] / around1[i], all = around1[i] < 1 ? 0 : around2[i] / around1[i], sure = Math.Clamp((all - .03f) / .1f, 0, 1) * Math.Clamp(due / 6, 0, 1), share = due < .1f ? 0 : here2[i] / due, good = MathF.Max(Smooth(.7f, .95f, share) * use.Grass, Smooth(.15f, .4f, share) * Beside(thick[i], all)) * most, belongs = zone + (good - zone) * sure;
                fit[i] += w * belongs; path[i] += w * (1 - belongs);
            }
        }
        for (int i = 0; i < All; i++)
        {
            path[i] = Smooth(.5f, .85f, path[i]); if (float.IsNaN(y[i]) || wet[i] > 0) { cover[i] = 0; if (wet[i] > 0) sand[i] = MathF.Max(sand[i], .7f); continue; }
            // A plant that stands right here counts on any ground.
            float t = thick[i], own = Math.Clamp(t * 4, 0, 1) * (.5f + .5f * Math.Clamp(t / 1.5f, 0, 1)), bare = Math.Clamp(MathF.Max(hard[i] + .6f * sand[i], path[i]), 0, 1), stays = close[i] < .5f ? .5f : 0; if (close[i] < .5f) path[i] *= .4f;
            cover[i] = Math.Clamp(MathF.Max(own * (1 - bare * (1 - stays)), fit[i] * (.68f + .32f * own)), 0, 1) * Smooth(.75f, .86f, up[i]);
        }
        // Patches too small to be meant, among bare ground and with no more than a stray plant: gone. Looks three yalms to each side, no further, so that neighbours agree.
        Box(here1, i => cover[i] > .2f ? 1 : 0, 3); Box(here2, i => roots[i], 3); for (int i = 0; i < All; i++) if (here1[i] < 17 && here2[i] < 4) cover[i] = 0;
    }
    /// <summary>Land of its own accord, with or without grass: nothing hard, wet or steep, and a soft yalm round all that is.</summary>
    void Lands()
    {
        for (int i = 0; i < All; i++) land[i] = float.IsNaN(y[i]) || coat[i] < 0 || wet[i] > 0 || (steps[i] & 15) is 4 or 5 or 7 or 10 ? 0 : (1 - Smooth(.2f, .5f, hard[i])) * Smooth(.75f, .86f, up[i]); Soften(land); for (int i = 0; i < All; i++) land[i] = Smooth(.5f, .95f, land[i]);
    }
    /// <summary>Some paths are overgrown along their edges. On such ground only the spots count where FFXIV's plants stand about as close as they do around it; a stray one is not enough.</summary>
    static float Beside(float here, float all) => Smooth(.25f, .6f, here / MathF.Max(all, .3f));
    /// <summary>For each point the sum over a square, so many yalms to each side.</summary>
    void Box(float[] into, Func<int, float> v, int reach = Nearby)
    {
        for (int z = 0; z < Wide; z++) { double row = 0; for (int x = 0; x < Wide; x++) { row += v(z * Wide + x); sums[(z + 1) * (Wide + 1) + x + 1] = sums[z * (Wide + 1) + x + 1] + row; } }
        for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++) { int x0 = Math.Max(0, x - reach), x1 = Math.Min(Wide, x + reach + 1), z0 = Math.Max(0, z - reach) * (Wide + 1), z1 = Math.Min(Wide, z + reach + 1) * (Wide + 1); into[z * Wide + x] = (float)(sums[z1 + x1] - sums[z0 + x1] - sums[z1 + x0] + sums[z0 + x0]); }
    }
    /// <summary>The colour of the grassy ground round each point, for its kind. Bare spots hardly count, so a path doesn't change what grows beside it.</summary>
    void Colours()
    {
        const int reach = 9; float W(int i) => tint[i].X < 0 ? 0 : fit[i] + .02f; Box(around1, W, reach); Box(around2, i => tint[i].X < 0 ? 0 : W(i) * tint[i].X, reach); Box(here1, i => tint[i].X < 0 ? 0 : W(i) * tint[i].Y, reach); Box(here2, i => tint[i].X < 0 ? 0 : W(i) * tint[i].Z, reach);
        for (int i = 0; i < All; i++) around[i] = around1[i] < .001f ? new(-1) : new Vector3(around2[i], here1[i], here2[i]) / around1[i];
    }
    float Lowest(out float high) { float low = float.MaxValue; high = float.MinValue; for (int z = Margin; z < Margin + MeadowTile.Side; z++) for (int x = Margin; x < Margin + MeadowTile.Side; x++) { float v = y[z * Wide + x]; if (v < low) low = v; if (v > high) high = v; } if (low > high) low = high = 0; return low; }
    void Soften(float[] v, int times = 1)
    {
        for (int n = 0; n < times; n++)
        {
            for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++) { int i = z * Wide + x; float A(int o) => v[z * Wide + Math.Clamp(x + o, 0, Wide - 1)]; blur[i] = (6 * v[i] + 4 * (A(-1) + A(1)) + A(-2) + A(2)) / 16; }
            for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++) { int i = z * Wide + x; float A(int o) => blur[Math.Clamp(z + o, 0, Wide - 1) * Wide + x]; v[i] = (6 * blur[i] + 4 * (A(-1) + A(1)) + A(-2) + A(2)) / 16; }
        }
    }
    /// <summary>What grows here, by the colour of the ground round it as it shows on screen, and by sand, snow and earth in it.</summary>
    MeadowKind KindOf(Vector3 light, float sand, float snow, float earth)
    {
        if (snow > .35f) return MeadowKind.Snow; if (sand > .2f) return MeadowKind.Shore; if (light.X < 0) return forest ? MeadowKind.Forest : MeadowKind.Lush; float r = GroundColour.Screen(light.X), g = GroundColour.Screen(light.Y), b = GroundColour.Screen(light.Z), bright = (r + g + b) / 3, most = MathF.Max(r, MathF.Max(g, b)), least = MathF.Min(r, MathF.Min(g, b)), strong = most < .01f ? 0 : (most - least) / most;
        if (bright > .7f && strong < .15f) return MeadowKind.Snow; if (b > g * 1.08f && strong > .12f || b > r * 1.25f && g > r * 1.2f) return MeadowKind.Strange; if (forest || bright < .165f || bright < .21f && r > g * 1.02f || earth > .6f && r > g * 1.3f) return MeadowKind.Forest; if (g >= r * .95f) return MeadowKind.Lush; return strong < .4f && bright < .32f ? MeadowKind.Moor : MeadowKind.Dry;
    }
    MeadowPlant[] Own(List<GrassPoint> plants, int tx, int tz, int ox, int oz)
    {
        float x0 = tx * MeadowTile.Size, z0 = tz * MeadowTile.Size; var l = new List<MeadowPlant>();
        foreach (var g in plants) { float x = g.Root.X - x0, z = g.Root.Z - z0; if (x < 0 || z < 0 || x >= MeadowTile.Size || z >= MeadowTile.Size) continue; var c = tint[(int)MathF.Round(g.Root.Z - oz) * Wide + (int)MathF.Round(g.Root.X - ox)]; l.Add(new(g.Root, g.Turn, new(g.Width, g.Height), g.Plant, c.X < 0 ? 0 : GroundColour.Pack(c))); }
        return [.. l];
    }
}
