using System.Numerics;
namespace Kithlight.Core;

/// <summary>
/// One zone as the meadow sees it: reads FFXIV's files and makes tiles from them. One thread at a time. Keeps the last few plates and squares, because neighbours need them again.
/// Every step depends only on the files and the place, never on the order of asking, so all players get the same, and tiles meet without a seam.
/// </summary>
public sealed class MeadowLand
{
    /// <summary>A texture of the ground: how it looks, and how far grass belongs on it, 0 to 1.</summary>
    public sealed class Paint { public required string Path { get; init; } public required GroundWord Word { get; init; } public Vector3 Colour; public bool Seen; public float Grass; public float Area, Overgrown; }
    readonly record struct Coat(int First, int Second, Vector3 Shade, Vector3 SecondShade, bool Water);
    /// <summary>The ground at one point of a plate. Up: how much it faces upwards. Mix: how much of the second texture shows. Next: another layer at the same point, or -1.</summary>
    struct Spot { public float Y, Up, Mix; public Vector3 Shade; public int Coat, Next; }
    sealed class Plate { public required int[] First; public required Spot[] Spots; public long Used; }
    sealed class Square { public required GrassPoint[] Plants; public long Used; }

    // Yalms. What one point of ground can depend on reaches Margin far; a tile looks that far over its own edge.
    const int Margin = 10, Wide = MeadowTile.Side + 2 * Margin, All = Wide * Wide; const float Grown = 4.5f, Layer = 2; public const int MostPlates = 12, MostSquares = 90, Samples = 16;
    readonly IGameFiles files; readonly Func<bool> stop; readonly GrassZone? grass; readonly Dictionary<(int, int), List<int>> byTile = new(); readonly Dictionary<(int X, int Z), int> plateAt = new(); readonly int size; readonly Dictionary<(int, int), Plate?> plates = new(); readonly Dictionary<int, Square> squares = new(); long clock;
    readonly Dictionary<string, int> coats = new(StringComparer.Ordinal); readonly List<Coat> coatList = new(); readonly Dictionary<string, int> paints = new(StringComparer.Ordinal); readonly List<Paint> paintList = new(); readonly bool forest;
    public string Zone { get; } public IReadOnlyList<Paint> Paints => paintList; public GrassZone? Grass => grass; public int Plates => plateAt.Count;

    /// <summary>Reads the zone's lists, and looks at some of its plates to learn which earth carries grass here. Null if the zone has no ground of its own. Stop: asked between files, true to give up.</summary>
    public static MeadowLand? Open(IGameFiles files, string zone, Func<bool> stop) { var l = new MeadowLand(files, zone, stop); if (l.plateAt.Count == 0) return null; l.Learn(); return l; }
    MeadowLand(IGameFiles files, string zone, Func<bool> stop)
    {
        this.files = files; this.stop = stop; Zone = zone; forest = zone.Contains("/fst_", StringComparison.OrdinalIgnoreCase); if (TerrainPlates.Read(files.File(zone + "/bgplate/terrain.tera")) is not { } t || t.Size is < 32 or > 512 || t.Size % 32 != 0) return; size = (int)t.Size; foreach (var (k, v) in t.Plates) plateAt[k] = v;
        grass = GrassZone.Read(files.File(zone + "/grass/grass_zone_data.gzd")); if (grass is null) return;
        for (int i = 0; i < grass.Cells.Length; i++) { var c = grass.Cells[i].Centre; for (int x = Tile(c.X - GrassCell.Reach); x <= Tile(c.X + GrassCell.Reach); x++) for (int z = Tile(c.Z - GrassCell.Reach); z <= Tile(c.Z + GrassCell.Reach); z++) { if (!byTile.TryGetValue((x, z), out var l)) byTile[(x, z)] = l = new(); l.Add(i); } }
    }
    static int Tile(float v) => (int)MathF.Floor(v / MeadowTile.Size);
    static int Down(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
    /// <summary>Is there any ground for this square?</summary>
    public bool Has(int x, int z) => size > 0 && plateAt.ContainsKey((Down(x, size / 32), Down(z, size / 32)));

    // ---- what the ground is made of

    int PaintOf(string path) { if (paints.TryGetValue(path, out int i)) return i; var word = MeadowWords.Of(path); paints[path] = i = paintList.Count; paintList.Add(new() { Path = path, Word = word }); Judge(paintList[i]); return i; }
    /// <summary>The colour is only read once somebody wants to see it: textures are large.</summary>
    Paint Seen(int i) { var p = paintList[i]; if (p.Seen) return p; p.Seen = true; p.Colour = GroundColour.Read(files.File(p.Path)) ?? new(-1); return p; }
    /// <summary>How far grass belongs on it. Grass is grass. Stone, sand and snow are not. Of everything between, the zone's own plants decide: earth that they mostly cover is meadow, earth they only border is a road.</summary>
    static void Judge(Paint p)
    {
        float share = p.Area < 40 ? 0 : p.Overgrown / p.Area, shown = Smooth(.12f, .5f, share);
        p.Grass = p.Word switch { GroundWord.Grass => 1, GroundWord.Moss => MathF.Max(.35f, shown), GroundWord.Leaves => MathF.Max(.3f, shown), GroundWord.Ground or GroundWord.Unknown => MathF.Max(.15f, shown), GroundWord.Soil => MathF.Max(.1f, shown), GroundWord.Snow => .5f * shown, GroundWord.Sand => .4f * shown, _ => 0 };
    }
    static float Smooth(float a, float b, float v) { v = Math.Clamp((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
    int CoatOf(string path)
    {
        if (coats.TryGetValue(path, out int i)) return i; var m = path == "" ? null : GroundMaterial.Read(files.File(path)); i = -1;
        if (m is not null) { i = coatList.Count; coatList.Add(new(PaintOf(m.First), m.Second is null ? -1 : PaintOf(m.Second), m.Shade, m.SecondShade, m.Shader.Contains("water", StringComparison.OrdinalIgnoreCase) || m.Shader.Contains("river", StringComparison.OrdinalIgnoreCase))); } coats[path] = i; return i;
    }

    // ---- plates and squares

    Plate? PlateAt(int px, int pz)
    {
        if (!plateAt.TryGetValue((px, pz), out int number)) return null; if (plates.TryGetValue((px, pz), out var had)) { if (had is not null) had.Used = ++clock; return had; }
        if (plates.Count >= MostPlates) { var oldest = plates.MinBy(p => p.Value?.Used ?? 0).Key; plates.Remove(oldest); }
        var made = Flatten(GroundModel.Read(files.File(TerrainPlates.Path(Zone, number)))); if (made is not null) made.Used = ++clock; return plates[(px, pz)] = made;
    }
    /// <summary>Looks straight down on a plate at every whole yalm, and notes each piece of ground that faces up there.</summary>
    Plate? Flatten(List<GroundMesh>? meshes)
    {
        if (meshes is null) return null; int side = size + 1; var first = new int[side * side]; Array.Fill(first, -1); var spots = new List<Spot>(side * side + 4096); float half = size / 2f; long work = 0;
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
                        var s = new Spot { Y = u * a.Y + v * b.Y + w * c.Y, Up = up, Shade = Vector3.One, Coat = coat }; if (m.Colour is { } k) { var q = u * k[ia] + v * k[ib] + w * k[ic]; s.Mix = Math.Clamp(q.W, 0, 1); s.Shade = new Vector3(q.X, q.Y, q.Z) * 2; }
                        int at = z * side + x; s.Next = first[at]; first[at] = spots.Count; spots.Add(s);
                    }
            }
        }
        return spots.Count == 0 ? null : new() { First = first, Spots = [.. spots] };
    }
    static bool Far(Vector3 v) => Math.Abs(v.X) > 20000 || Math.Abs(v.Y) > 20000 || Math.Abs(v.Z) > 20000;
    GrassPoint[] PlantsOf(int cell)
    {
        if (squares.TryGetValue(cell, out var s)) { s.Used = ++clock; return s.Plants; } if (squares.Count >= MostSquares) squares.Remove(squares.MinBy(q => q.Value.Used).Key);
        var l = new List<GrassPoint>(); foreach (char part in GrassCell.Parts) GrassSquare.Read(files.File(grass!.Cells[cell].Path(Zone, part)), l); squares[cell] = s = new() { Plants = [.. l], Used = ++clock }; return s.Plants;
    }

    /// <summary>Looks at a few plates, always the same ones, spread over those with plants on them: how much of each texture is overgrown?</summary>
    void Learn()
    {
        if (grass is null) return; var by = new SortedDictionary<(int, int), List<int>>(); for (int i = 0; i < grass.Cells.Length; i++) { var c = grass.Cells[i].Centre; var k = (Down((int)MathF.Floor(c.X), size), Down((int)MathF.Floor(c.Z), size)); if (!plateAt.ContainsKey(k)) continue; if (!by.TryGetValue(k, out var l)) by[k] = l = new(); l.Add(i); }
        var order = by.ToArray(); int take = Math.Min(Samples, order.Length), side = size + 1; var near = new float[side * side];
        for (int t = 0; t < take && !stop(); t++)
        {
            var ((px, pz), cells) = order[t * order.Length / take]; if (PlateAt(px, pz) is not { } plate) continue; Array.Fill(near, float.NaN); var asked = new bool[side * side];
            foreach (int c in cells)
            {
                if (stop()) return; var m = grass.Cells[c].Centre; int cx = (int)MathF.Floor(m.X) - px * size, cz = (int)MathF.Floor(m.Z) - pz * size; for (int z = Math.Max(0, cz - 15); z < Math.Min(size, cz + 16); z++) for (int x = Math.Max(0, cx - 15); x < Math.Min(size, cx + 16); x++) asked[z * side + x] = true;
                foreach (var g in PlantsOf(c)) { float gx = g.Root.X - px * size, gz = g.Root.Z - pz * size; for (int z = Math.Max(0, (int)MathF.Ceiling(gz - 1.5f)); z <= Math.Min(size, (int)MathF.Floor(gz + 1.5f)); z++) for (int x = Math.Max(0, (int)MathF.Ceiling(gx - 1.5f)); x <= Math.Min(size, (int)MathF.Floor(gx + 1.5f)); x++) near[z * side + x] = g.Root.Y; }
            }
            for (int i = 0; i < near.Length; i++) for (int s = asked[i] ? plate.First[i] : -1; s >= 0; s = plate.Spots[s].Next)
                {
                    ref var p = ref plate.Spots[s]; if (p.Coat < 0 || p.Up < .8f) continue; var c = coatList[p.Coat]; bool over = MathF.Abs(p.Y - near[i]) < Layer; void Count(int paint, float w) { if (paint < 0 || w < .05f) return; paintList[paint].Area += w; if (over) paintList[paint].Overgrown += w; }
                    Count(c.First, c.Second < 0 ? 1 : 1 - p.Mix); Count(c.Second, p.Mix);
                }
        }
        foreach (var p in paintList) Judge(p);
    }

    // ---- tiles

    readonly float[] y = new float[All], up = new float[All], reach = new float[All], rootY = new float[All], thick = new float[All], fit = new float[All], hard = new float[All], sand = new float[All], snow = new float[All], earth = new float[All], cover = new float[All], blur = new float[All]; readonly Vector3[] tint = new Vector3[All];
    /// <summary>Makes a tile. Null if there is no ground there, or if it was told to stop.</summary>
    public MeadowTile? Make(int tx, int tz)
    {
        if (!Has(tx, tz)) return null; int ox = tx * 32 - Margin, oz = tz * 32 - Margin; Array.Fill(reach, float.MaxValue); Array.Clear(thick); var plants = new List<GrassPoint>(); var seen = new HashSet<int>();
        for (int x = tx - 1; x <= tx + 1; x++) for (int z = tz - 1; z <= tz + 1; z++) if (byTile.TryGetValue((x, z), out var l)) foreach (int c in l) { var m = grass!.Cells[c].Centre; if (MathF.Abs(m.X - (ox + Wide / 2)) < Wide / 2 + 1 + Grown + GrassCell.Reach && MathF.Abs(m.Z - (oz + Wide / 2)) < Wide / 2 + 1 + Grown + GrassCell.Reach) seen.Add(c); }
        foreach (int c in seen.Order()) { if (stop()) return null; plants.AddRange(PlantsOf(c)); }
        // The height of the nearest plant says which layer of ground is meant, where there are several.
        foreach (var g in plants) Round(g, ox, oz, (i, d) => { if (d < reach[i]) { reach[i] = d; rootY[i] = g.Root.Y; } });
        bool any = false; for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++)
            {
                int i = z * Wide + x; y[i] = float.NaN; up[i] = fit[i] = hard[i] = sand[i] = snow[i] = earth[i] = 0; tint[i] = new(-1); if (!Find(ox + x, oz + z, reach[i] < float.MaxValue ? rootY[i] : float.NaN, out var s)) continue; any = true; y[i] = s.Y; up[i] = s.Up; if (s.Coat < 0) { hard[i] = 1; continue; }
                var c = coatList[s.Coat]; if (c.Water) { y[i] = float.NaN; continue; } float mix = c.Second < 0 ? 0 : s.Mix; var col = Vector3.Zero; float known = 0;
                void Add(int paint, float w, Vector3 shade) { if (w < .004f) return; var p = Seen(paint); fit[i] += w * p.Grass; switch (p.Word) { case GroundWord.Hard or GroundWord.Water: hard[i] += w; break; case GroundWord.Sand: sand[i] += w; break; case GroundWord.Snow: snow[i] += w; break; case GroundWord.Leaves or GroundWord.Soil: earth[i] += w; break; } if (p.Colour.X >= 0) { col += w * p.Colour * shade; known += w; } }
                Add(c.First, 1 - mix, c.Shade); if (c.Second >= 0) Add(c.Second, mix, c.SecondShade); if (known > .01f) tint[i] = Vector3.Clamp(col / known * s.Shade, Vector3.Zero, Vector3.One);
            }
        if (!any) return null; const float whole = 3 / (MathF.PI * Grown * Grown);
        foreach (var g in plants) Round(g, ox, oz, (i, d) => { if (MathF.Abs(y[i] - g.Root.Y) < Layer) { float k = 1 - d / (Grown * Grown); thick[i] += k * k * whole; } });
        for (int i = 0; i < All; i++)
        {
            if (float.IsNaN(y[i])) { cover[i] = 0; continue; } float t = thick[i], own = Math.Clamp(t * 4, 0, 1) * (.5f + .5f * Math.Clamp(t / 1.5f, 0, 1)), bare = Math.Min(1, hard[i] + .6f * sand[i]), close = reach[i] < 1.5f ? .55f : .15f;
            cover[i] = Math.Clamp(MathF.Max(own * (1 - bare * (1 - close)), fit[i] * (.68f + .32f * own)), 0, 1) * Smooth(.75f, .86f, up[i]);
        }
        Soften(cover); Soften(sand, 3); Soften(snow); var tile = new MeadowTile { X = tx, Z = tz, Ground = new float[MeadowTile.Side * MeadowTile.Side], Cover = new byte[MeadowTile.Side * MeadowTile.Side], Tint = new uint[MeadowTile.Side * MeadowTile.Side], Kind = new MeadowKind[MeadowTile.Side * MeadowTile.Side], Plants = Own(plants, tx, tz, ox, oz), Low = Lowest(out float high), High = high };
        for (int z = 0; z < MeadowTile.Side; z++) for (int x = 0; x < MeadowTile.Side; x++)
            {
                int i = (z + Margin) * Wide + x + Margin, o = z * MeadowTile.Side + x; tile.Ground[o] = y[i]; if (float.IsNaN(y[i])) continue; tile.Tint[o] = tint[i].X < 0 ? 0 : GroundColour.Pack(tint[i]);
                // Edges are soft, but never climb a steep slope or spread far over a road.
                float c = cover[i] * Smooth(.72f, .8f, up[i]); if (fit[i] < .05f && reach[i] > 9) c *= .5f; tile.Cover[o] = c < .02f ? (byte)0 : (byte)(c * 255 + .5f); if (tile.Cover[o] > 0) tile.Kind[o] = KindOf(Around(i), sand[i], snow[i], earth[i]);
            }
        return tile;
    }
    float Lowest(out float high) { float low = float.MaxValue; high = float.MinValue; for (int z = Margin; z < Margin + MeadowTile.Side; z++) for (int x = Margin; x < Margin + MeadowTile.Side; x++) { float v = y[z * Wide + x]; if (v < low) low = v; if (v > high) high = v; } if (low > high) low = high = 0; return low; }
    /// <summary>Calls back for every point within Grown of the plant, with the square of the distance.</summary>
    static void Round(in GrassPoint g, int ox, int oz, Action<int, float> f)
    {
        float gx = g.Root.X - ox, gz = g.Root.Z - oz; if (gx < -Grown || gz < -Grown || gx > Wide - 1 + Grown || gz > Wide - 1 + Grown) return;
        for (int z = Math.Max(0, (int)MathF.Ceiling(gz - Grown)); z <= Math.Min(Wide - 1, (int)MathF.Floor(gz + Grown)); z++) for (int x = Math.Max(0, (int)MathF.Ceiling(gx - Grown)); x <= Math.Min(Wide - 1, (int)MathF.Floor(gx + Grown)); x++) { float d = (x - gx) * (x - gx) + (z - gz) * (z - gz); if (d < Grown * Grown) f(z * Wide + x, d); }
    }
    /// <summary>The ground at a whole yalm. Where several layers lie over each other: the one nearest to the wanted height, otherwise the topmost. A point on the line between two plates belongs to the one after it.</summary>
    bool Find(int x, int z, float want, out Spot best)
    {
        best = default; int px = Down(x, size), pz = Down(z, size); return In(px, pz, x - px * size, z - pz * size, want, ref best) || x == px * size && In(px - 1, pz, size, z - pz * size, want, ref best) || z == pz * size && In(px, pz - 1, x - px * size, size, want, ref best) || x == px * size && z == pz * size && In(px - 1, pz - 1, size, size, want, ref best);
    }
    bool In(int px, int pz, int x, int z, float want, ref Spot best)
    {
        if (PlateAt(px, pz) is not { } p) return false; int s = p.First[z * (size + 1) + x]; if (s < 0) return false; best = p.Spots[s];
        for (s = best.Next; s >= 0; s = p.Spots[s].Next) { float q = p.Spots[s].Y; if (float.IsNaN(want) ? q > best.Y : MathF.Abs(q - want) < MathF.Abs(best.Y - want)) best = p.Spots[s]; } return true;
    }
    void Soften(float[] v, int times = 1)
    {
        for (int n = 0; n < times; n++)
        {
            for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++) { int i = z * Wide + x; float A(int o) => v[z * Wide + Math.Clamp(x + o, 0, Wide - 1)]; blur[i] = (6 * v[i] + 4 * (A(-1) + A(1)) + A(-2) + A(2)) / 16; }
            for (int z = 0; z < Wide; z++) for (int x = 0; x < Wide; x++) { int i = z * Wide + x; float A(int o) => blur[Math.Clamp(z + o, 0, Wide - 1) * Wide + x]; v[i] = (6 * blur[i] + 4 * (A(-1) + A(1)) + A(-2) + A(2)) / 16; }
        }
    }
    Vector3 Around(int i) { var sum = Vector3.Zero; int n = 0; for (int z = -4; z <= 4; z += 2) for (int x = -4; x <= 4; x += 2) { var t = tint[i + z * Wide + x]; if (t.X >= 0) { sum += t; n++; } } return n == 0 ? new(-1) : sum / n; }
    /// <summary>What grows here, by the colour of the ground round it as it shows on screen, and by sand, snow and earth in it.</summary>
    MeadowKind KindOf(Vector3 light, float sand, float snow, float earth)
    {
        if (snow > .35f) return MeadowKind.Snow; if (sand > .2f) return MeadowKind.Shore; if (light.X < 0) return forest ? MeadowKind.Forest : MeadowKind.Lush; float r = GroundColour.Screen(light.X), g = GroundColour.Screen(light.Y), b = GroundColour.Screen(light.Z), bright = (r + g + b) / 3, most = MathF.Max(r, MathF.Max(g, b)), least = MathF.Min(r, MathF.Min(g, b)), strong = most < .01f ? 0 : (most - least) / most;
        if (bright > .7f && strong < .15f) return MeadowKind.Snow; if (b > g * 1.08f && strong > .12f || b > r * 1.25f && g > r * 1.2f) return MeadowKind.Strange; if (forest || bright < .165f || earth > .6f && r > g * 1.3f) return MeadowKind.Forest; if (g >= r * .95f) return MeadowKind.Lush; return strong < .4f && bright < .32f ? MeadowKind.Moor : MeadowKind.Dry;
    }
    MeadowPlant[] Own(List<GrassPoint> plants, int tx, int tz, int ox, int oz)
    {
        float x0 = tx * MeadowTile.Size, z0 = tz * MeadowTile.Size; var l = new List<MeadowPlant>();
        foreach (var g in plants) { float x = g.Root.X - x0, z = g.Root.Z - z0; if (x < 0 || z < 0 || x >= MeadowTile.Size || z >= MeadowTile.Size) continue; var c = tint[(int)MathF.Round(g.Root.Z - oz) * Wide + (int)MathF.Round(g.Root.X - ox)]; l.Add(new(g.Root, g.Turn, new(g.Width, g.Height), g.Plant, c.X < 0 ? 0 : GroundColour.Pack(c))); }
        return [.. l];
    }
}
