using System.Numerics;
namespace Kithlight.Core;

/// <summary>A body one can't walk through, or stands on, as FFXIV's collision files hold it: three corners for each triangle, and for each triangle what it sounds like to step on.</summary>
public sealed class Solid
{
    public required Vector3[] Corners { get; init; } public required byte[] Step { get; init; } public Vector3 Low { get; init; } public Vector3 High { get; init; }
    const int MostTriangles = 200_000;
    /// <summary>A .pcb file: boxes within boxes, each with some triangles.</summary>
    public static Solid? Read(byte[]? file)
    {
        var b = new GameBytes(file); long told = b.U32(12); if (b.Bad || told > MostTriangles || b.U32(4) != 1) return null; var corners = new List<Vector3>(); var step = new List<byte>(); var todo = new Stack<long>(); var seen = new HashSet<long>(); todo.Push(16); var at = new Vector3[256];
        while (todo.TryPop(out long o))
        {
            if (!seen.Add(o) || seen.Count > 50000 || !b.Has(o, 48)) return null; long left = b.U32(o + 8), right = b.U32(o + 12); var low = new Vector3(b.F32(o + 16), b.F32(o + 20), b.F32(o + 24)); var size = new Vector3(b.F32(o + 28), b.F32(o + 32), b.F32(o + 36)) - low; int packed = b.U16(o + 40), triangles = b.U16(o + 42), plain = b.U16(o + 44); long p = o + 48; if (left != 0) todo.Push(o + left); if (right != 0) todo.Push(o + right);
            if (packed + plain > 256 || !b.Has(p, plain * 12L + packed * 6L + triangles * 12L) || step.Count + triangles > MostTriangles) return null; int n = 0;
            for (int i = 0; i < plain; i++, p += 12) at[n++] = new(b.F32(p), b.F32(p + 4), b.F32(p + 8)); for (int i = 0; i < packed; i++, p += 6) at[n++] = low + size * new Vector3(b.U16(p), b.U16(p + 2), b.U16(p + 4)) / 65535;
            for (int i = 0; i < triangles; i++, p += 12) { int x = b.U8(p), y = b.U8(p + 1), z = b.U8(p + 2); if (x >= n || y >= n || z >= n) return null; corners.Add(at[x]); corners.Add(at[y]); corners.Add(at[z]); step.Add(b.U8(p + 4)); }
        }
        return b.Bad || step.Count == 0 ? null : Of([.. corners], [.. step]);
    }
    public static Solid Of(Vector3[] corners, byte[] step) { var low = corners[0]; var high = low; foreach (var c in corners) { low = Vector3.Min(low, c); high = Vector3.Max(high, c); } return new() { Corners = corners, Step = step, Low = low, High = high }; }
    /// <summary>A box, for things whose collision is just that.</summary>
    public static Solid Box(Vector3 a, Vector3 b)
    {
        var p = new Vector3[8]; for (int i = 0; i < 8; i++) p[i] = new((i & 1) == 0 ? a.X : b.X, (i & 2) == 0 ? a.Y : b.Y, (i & 4) == 0 ? a.Z : b.Z); int[] ix = [2, 6, 3, 3, 6, 7, 0, 1, 4, 1, 5, 4]; return Of([.. ix.Select(i => p[i])], new byte[4]);
    }
    /// <summary>collision/list.pcb: the pieces of the zone's own collision, trNNNN.pcb, and where each lies.</summary>
    public static List<(int Number, Vector3 Low, Vector3 High)> List(byte[]? file)
    {
        var b = new GameBytes(file); long n = b.U32(0); var l = new List<(int, Vector3, Vector3)>(); if (n > 20000 || !b.Has(32, n * 32)) return l;
        for (long i = 0, o = 32; i < n; i++, o += 32) l.Add(((int)b.U32(o), new(b.F32(o + 4), b.F32(o + 8), b.F32(o + 12)), new(b.F32(o + 16), b.F32(o + 20), b.F32(o + 24)))); return b.Bad ? [] : l;
    }
}

/// <summary>
/// What stands on the ground of a zone: floors, stairs, bridges, houses, rocks, fences. Knows where each thing lies from the start, and reads its shape when a tile needs it.
/// Two sources: the zone's own collision, which holds the ground itself and much that was built into it, and the placed models with collision of their own.
/// </summary>
public sealed class MeadowThings
{
    /// <summary>Solid: a file, or a model for a box round it. Ground: the zone's own collision, where the ground is part of it.</summary>
    readonly record struct Thing(string Path, bool Box, bool Ground, Matrix4x4 Place, Vector3 Low, Vector3 High);
    sealed class Kept { public Solid? Solid; public long Used; }
    readonly IGameFiles files; readonly List<Thing> things = new(); readonly Dictionary<(int, int), List<int>> byTile = new(); readonly Dictionary<string, Kept> shapes = new(StringComparer.Ordinal); long clock, weight; public int Count => things.Count;
    /// <summary>The places of water, for MeadowLand.</summary>
    public List<PlacedModels.Part> Water { get; } = new();
    const int MostThings = 60000, MostWeight = 250_000; const float Low = .03f, LowInGround = .25f, LowIfSoft = .6f, High = 2.5f;

    public MeadowThings(IGameFiles files, string zone, Func<bool> stop)
    {
        this.files = files; foreach (var (n, low, high) in Solid.List(files.File(zone + "/collision/list.pcb"))) Add(new($"{zone}/collision/tr{n:0000}.pcb", false, true, Matrix4x4.Identity, low, high));
        var groups = new Dictionary<string, List<PlacedModels.Part>>(StringComparer.Ordinal); Take(PlacedModels.Read(files.File(zone + "/level/bg.lgb")), Matrix4x4.Identity, 0);
        void Take(List<PlacedModels.Part> parts, Matrix4x4 within, int depth)
        {
            foreach (var p in parts)
            {
                if (things.Count >= MostThings || stop()) return; var place = p.Place * within;
                if (p.Group != "") { if (depth >= 3) continue; if (!groups.TryGetValue(p.Group, out var inside)) { if (groups.Count > 1500) continue; groups[p.Group] = inside = PlacedModels.Read(files.File(p.Group)); } Take(inside, place, depth + 1); continue; }
                if (MeadowWords.Of(p.Model) == GroundWord.Water) { Water.Add(p with { Place = place }); continue; }
                bool box = p.Solid == ""; if (box && !p.Box) continue; var path = box ? p.Model : p.Solid; if (Shape(path, box) is not { } s) continue; Vector3 low = new(float.MaxValue), high = new(float.MinValue);
                for (int i = 0; i < 8; i++) { var c = Vector3.Transform(new Vector3((i & 1) == 0 ? s.Low.X : s.High.X, (i & 2) == 0 ? s.Low.Y : s.High.Y, (i & 4) == 0 ? s.Low.Z : s.High.Z), place); low = Vector3.Min(low, c); high = Vector3.Max(high, c); } Add(new(path, box, false, place, low, high));
            }
        }
    }
    void Add(Thing t)
    {
        if (!(t.Low.X > -20000 && t.Low.Z > -20000 && t.High.X < 20000 && t.High.Z < 20000) || t.High.X < t.Low.X || t.High.Z < t.Low.Z || t.High.X - t.Low.X > 4096 || t.High.Z - t.Low.Z > 4096) return; int n = things.Count; things.Add(t);
        for (int x = (int)MathF.Floor((t.Low.X - 1) / 32); x <= (int)MathF.Floor((t.High.X + 1) / 32); x++) for (int z = (int)MathF.Floor((t.Low.Z - 1) / 32); z <= (int)MathF.Floor((t.High.Z + 1) / 32); z++) { if (!byTile.TryGetValue((x, z), out var l)) byTile[(x, z)] = l = new(); l.Add(n); }
    }
    Solid? Shape(string path, bool box)
    {
        if (shapes.TryGetValue(path, out var k)) { k.Used = ++clock; return k.Solid; } Solid? s = null; var file = files.File(path);
        if (!box) s = Solid.Read(file); else if (GroundModel.Read(file) is { Count: > 0 } m) { var low = new Vector3(float.MaxValue); var high = new Vector3(float.MinValue); foreach (var g in m) foreach (var v in g.At) { low = Vector3.Min(low, v); high = Vector3.Max(high, v); } s = Solid.Box(low, high); }
        weight += s?.Step.Length ?? 0; shapes[path] = new() { Solid = s, Used = ++clock }; if (weight > MostWeight) foreach (var (q, o) in shapes.OrderBy(o => o.Value.Used).Take(shapes.Count / 4).ToArray()) if (q != path) { weight -= o.Solid?.Step.Length ?? 0; shapes.Remove(q); } return s;
    }

    // ---- looking down

    /// <summary>Calls back for every point of a fine net under a triangle: net points lie 1/per yalm apart, and are counted through the whole world so that neighbours ask at the same places.</summary>
    static void Under(Vector3 a, Vector3 b, Vector3 c, int per, int x0, int z0, int side, Action<int, float> f, ref long work)
    {
        var n = Vector3.Cross(b - a, c - a); if (MathF.Abs(n.Y) < .05f * n.Length()) return; float d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z); if (MathF.Abs(d) < 1e-9f) return;
        int i0 = Math.Max(x0, (int)MathF.Ceiling(MathF.Min(a.X, MathF.Min(b.X, c.X)) * per)), i1 = Math.Min(x0 + side - 1, (int)MathF.Floor(MathF.Max(a.X, MathF.Max(b.X, c.X)) * per)), k0 = Math.Max(z0, (int)MathF.Ceiling(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) * per)), k1 = Math.Min(z0 + side - 1, (int)MathF.Floor(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) * per)); if (i1 < i0 || k1 < k0) return; work += (long)(i1 - i0 + 1) * (k1 - k0 + 1);
        for (int k = k0; k <= k1; k++) for (int i = i0; i <= i1; i++) { float x = (float)i / per, z = (float)k / per, u = ((b.Z - c.Z) * (x - c.X) + (c.X - b.X) * (z - c.Z)) / d, v = ((c.Z - a.Z) * (x - c.X) + (a.X - c.X) * (z - c.Z)) / d, w = 1 - u - v; if (u >= -.0005f && v >= -.0005f && w >= -.0005f) f((k - z0) * side + i - x0, u * a.Y + v * b.Y + w * c.Y); }
    }
    /// <summary>Steps on stone, wood, tiles, sand and the like. 1 is earth and 2 grass; nearly all of FFXIV's plants stand on those. What is neither here nor there is left open.</summary>
    public static bool Hard(byte step) => (step & 15) is 4 or 5 or 7 or 9 or 10;

    const int Per = 3, Fine = (MeadowTile.Side - 1) * Per + 3; readonly float[] floor = new float[Fine * Fine]; readonly bool[] under = new bool[Fine * Fine];
    /// <summary>
    /// How much of the ground round each point of a tile is free, 0 to 1. Not free is what lies between the ground and 2.5 yalms over it: higher up is a bridge or a treetop, and grass goes on below.
    /// Also not free is ground that sounds hard underfoot. Ground: height over the window, which reaches margin points beyond the tile.
    /// </summary>
    public void Free(int tx, int tz, float[] ground, int wide, int margin, float[] free)
    {
        Array.Fill(free, 1); if (!byTile.TryGetValue((tx, tz), out var l)) return; Array.Clear(under); const int side = MeadowTile.Side; int x0 = tx * 32 * Per - 1, z0 = tz * 32 * Per - 1;
        for (int k = 0; k < Fine; k++) for (int i = 0; i < Fine; i++)
            {
                // The height between four whole yalms; where one is missing, that of the nearest.
                int gx = (i + Per - 1) / Per - 1 + margin, gz = (k + Per - 1) / Per - 1 + margin, at = gz * wide + gx; float fx = (i + Per - 1) % Per / (float)Per, fz = (k + Per - 1) % Per / (float)Per, a = ground[at], b = ground[at + 1], c = ground[at + wide], d = ground[at + wide + 1], m = (a * (1 - fx) + b * fx) * (1 - fz) + (c * (1 - fx) + d * fx) * fz; floor[k * Fine + i] = float.IsNaN(m) ? ground[at + (fx > .5f ? 1 : 0) + (fz > .5f ? wide : 0)] : m;
            }
        long work = 0; foreach (int n in l)
        {
            var t = things[n]; if (Shape(t.Path, t.Box) is not { } s) continue; bool own = t.Ground, hard = false; float low = Low;
            void Look(int i, float y) { float h = y - floor[i]; if (h > low && h < High || hard && MathF.Abs(h) <= LowInGround) under[i] = true; }
            for (int i = 0; i < s.Step.Length && work < 4_000_000; i++) { var a = s.Corners[3 * i]; var b = s.Corners[3 * i + 1]; var c = s.Corners[3 * i + 2]; if (!own) { a = Vector3.Transform(a, t.Place); b = Vector3.Transform(b, t.Place); c = Vector3.Transform(c, t.Place); } if (own) { int step = s.Step[i] & 15; hard = Hard((byte)step); low = step is 1 or 2 ? LowIfSoft : LowInGround; } Under(a, b, c, Per, x0, z0, Fine, Look, ref work); }
        }
        for (int z = 0; z < side; z++) for (int x = 0; x < side; x++)
            {
                int o = (z * Per + 1) * Fine + x * Per + 1, n = 0; for (int k = -1; k < 2; k++) for (int i = -1; i < 2; i++) if (under[o + k * Fine + i]) n++; free[z * side + x] = under[o] ? 0 : Math.Clamp(1 - n / 5f, 0, 1);
            }
    }
    /// <summary>What the ground of a plate sounds like underfoot, at every whole yalm: 0 where nothing is known.</summary>
    public void Steps(int x0, int z0, int side, float[] ground, byte[] into)
    {
        Array.Clear(into); var seen = new SortedSet<int>(); for (int x = (int)MathF.Floor(x0 / 32f); x <= (x0 + side - 1) / 32; x++) for (int z = (int)MathF.Floor(z0 / 32f); z <= (z0 + side - 1) / 32; z++) if (byTile.TryGetValue((x, z), out var l)) foreach (int n in l) if (things[n].Ground) seen.Add(n); long work = 0;
        foreach (int n in seen) { if (Shape(things[n].Path, false) is not { } s) continue; byte step = 0; void Look(int i, float y) { if (MathF.Abs(y - ground[i]) < LowInGround) into[i] = step; } for (int i = 0; i < s.Step.Length && work < 4_000_000; i++) { step = s.Step[i]; Under(s.Corners[3 * i], s.Corners[3 * i + 1], s.Corners[3 * i + 2], 1, x0, z0, side, Look, ref work); } }
    }
}
