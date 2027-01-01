using System.Numerics; using System.Runtime.CompilerServices;
namespace Kithlight.Core;

/// <summary>A body one can't walk through, or stands on, as FFXIV's collision files hold it: three corners for each triangle, and for each triangle what it sounds like to step on. The arrays are borrowed and longer than what is in them.</summary>
sealed class Solid
{
    public required Vector3[] Corners { get; init; } public required byte[] Step { get; init; } public required int Count { get; init; } public Vector3 Low { get; init; } public Vector3 High { get; init; }
    /// <summary>It has a good piece of flat grass on it, going by the steps.</summary>
    public bool Green { get; init; }
}

/// <summary>Reads .pcb files: boxes within boxes, each with some triangles.</summary>
sealed class SolidReader
{
    const int MostTriangles = 200_000; readonly Heap<Vector3> corners = new(4096); readonly Heap<byte> steps = new(2048); readonly Stack<long> todo = new(); readonly HashSet<long> seen = new(); readonly Vector3[] at = new Vector3[256];
    public Solid? Read(GameBytes b, MeadowDesk desk)
    {
        corners.Clear(); steps.Clear(); todo.Clear(); seen.Clear(); long told = b.U32(12); if (b.Bad || told > MostTriangles || b.U32(4) != 1) return null; todo.Push(16);
        while (todo.TryPop(out long o))
        {
            if (!seen.Add(o) || seen.Count > 50000 || !b.Has(o, 48)) return null; long left = b.U32(o + 8), right = b.U32(o + 12); var low = new Vector3(b.F32(o + 16), b.F32(o + 20), b.F32(o + 24)); var size = new Vector3(b.F32(o + 28), b.F32(o + 32), b.F32(o + 36)) - low; int packed = b.U16(o + 40), triangles = b.U16(o + 42), plain = b.U16(o + 44); long p = o + 48; if (left != 0) todo.Push(o + left); if (right != 0) todo.Push(o + right);
            if (packed + plain > 256 || !b.Has(p, plain * 12L + packed * 6L + triangles * 12L) || steps.Count + triangles > MostTriangles) return null; int n = 0;
            for (int i = 0; i < plain; i++, p += 12) at[n++] = new(b.F32(p), b.F32(p + 4), b.F32(p + 8)); for (int i = 0; i < packed; i++, p += 6) at[n++] = low + size * new Vector3(b.U16(p), b.U16(p + 2), b.U16(p + 4)) / 65535;
            for (int i = 0; i < triangles; i++, p += 12) { int x = b.U8(p), y = b.U8(p + 1), z = b.U8(p + 2); if (x >= n || y >= n || z >= n) return null; corners.Add(at[x]); corners.Add(at[y]); corners.Add(at[z]); steps.Add(b.U8(p + 4)); }
        }
        return b.Bad || steps.Count == 0 ? null : Of(corners.Span, steps.Span, desk);
    }
    static Solid Of(ReadOnlySpan<Vector3> corners, ReadOnlySpan<byte> step, MeadowDesk desk)
    {
        var c = desk.Corners.Take(corners.Length); corners.CopyTo(c); var s = desk.Bytes.Take(step.Length); step.CopyTo(s); var low = c[0]; var high = low; foreach (var v in corners) { low = Vector3.Min(low, v); high = Vector3.Max(high, v); }
        float green = 0; for (int i = 0; i < step.Length; i++) if ((step[i] & 15) == 2) { var n = Vector3.Cross(c[3 * i + 1] - c[3 * i], c[3 * i + 2] - c[3 * i]); if (MathF.Abs(n.Y) > .8f * n.Length()) green += MathF.Abs(n.Y) / 2; } return new() { Corners = c, Step = s, Count = step.Length, Low = low, High = high, Green = green > 6 };
    }
    /// <summary>A box, for things whose collision is just that.</summary>
    public static Solid Box(Vector3 a, Vector3 b, MeadowDesk desk)
    {
        Span<Vector3> p = stackalloc Vector3[8], q = stackalloc Vector3[12]; for (int i = 0; i < 8; i++) p[i] = new((i & 1) == 0 ? a.X : b.X, (i & 2) == 0 ? a.Y : b.Y, (i & 4) == 0 ? a.Z : b.Z); ReadOnlySpan<byte> ix = [2, 6, 3, 3, 6, 7, 0, 1, 4, 1, 5, 4]; for (int i = 0; i < 12; i++) q[i] = p[ix[i]]; return Of(q, stackalloc byte[4], desk);
    }
    /// <summary>collision/list.pcb: the pieces of the zone's own collision, trNNNN.pcb, and where each lies.</summary>
    public static List<(int Number, Vector3 Low, Vector3 High)> List(GameBytes b)
    {
        long n = b.U32(0); var l = new List<(int, Vector3, Vector3)>(); if (n > 20000 || !b.Has(32, n * 32)) return l;
        for (long i = 0, o = 32; i < n; i++, o += 32) l.Add(((int)b.U32(o), new(b.F32(o + 4), b.F32(o + 8), b.F32(o + 12)), new(b.F32(o + 16), b.F32(o + 20), b.F32(o + 24)))); return b.Bad ? [] : l;
    }
}

/// <summary>One thing on the ground. Path: its collision file, or its model for a box round it. Ground: the zone's own collision, where the ground is part of it. Lawn: the model, if it is a bed or a terrace with grass on it.</summary>
readonly record struct Thing(string Path, bool Box, bool Ground, string? Lawn, Matrix4x4 Place, Vector3 Low, Vector3 High);

/// <summary>Called for every point of a net that lies under a triangle, with the triangle's height there.</summary>
interface IUnder { void At(int i, float y); }
/// <summary>The same for lawns: first it is told whose model comes next.</summary>
interface ILawn : IUnder { void Model(string path); }

/// <summary>
/// What stands on the ground of a zone: floors, stairs, bridges, houses, rocks, fences. Knows where each thing lies from the start, and reads its shape when a tile needs it.
/// Two sources: the zone's own collision, which holds the ground itself and much that was built into it, and the placed models with collision of their own.
/// </summary>
sealed class MeadowThings
{
    sealed class Kept { public Solid? Solid; public long Used; }
    readonly IGameFiles files; readonly MeadowDesk desk; readonly Dictionary<(int, int), int> byTile = new(); readonly Dictionary<string, Kept> shapes = new(StringComparer.Ordinal); readonly HashSet<(int, int)> lawns = new(); long clock, weight; public int Count => desk.Things.Count;
    /// <summary>The places of water, for MeadowLand.</summary>
    public List<PlacedModels.Part> Water { get; } = new();
    const int MostThings = 60000, MostWeight = 100_000; const float Low = .03f, LowInGround = .25f, LowIfSoft = .6f, High = 2.5f;

    public MeadowThings(IGameFiles files, string zone, MeadowDesk desk, Func<bool> stop)
    {
        this.files = files; this.desk = desk; desk.Things.Clear(); desk.Links.Clear(); files.File(zone + "/collision/list.pcb", desk.File); foreach (var (n, low, high) in SolidReader.List(desk.File)) Add(new($"{zone}/collision/tr{n:0000}.pcb", false, true, null, Matrix4x4.Identity, low, high));
        var groups = new Dictionary<string, (int From, int To)>(StringComparer.Ordinal); var parts = desk.Parts; parts.Clear(); var (from, to) = Read(zone + "/level/bg.lgb"); Take(from, to, Matrix4x4.Identity, 0); parts.Clear();
        (int, int) Read(string path) { int at = parts.Count; if (files.File(path, desk.File)) PlacedModels.Read(desk.File, parts); return (at, parts.Count); }
        void Take(int from, int to, Matrix4x4 within, int depth)
        {
            for (int n = from; n < to; n++)
            {
                if (desk.Things.Count >= MostThings || stop()) return; var p = parts[n]; var place = p.Place * within;
                if (p.Group != "") { if (depth >= 3) continue; if (!groups.TryGetValue(p.Group, out var inside)) { if (groups.Count > 1500 || parts.Count > 600_000) continue; groups[p.Group] = inside = Read(p.Group); } Take(inside.From, inside.To, place, depth + 1); continue; }
                if (MeadowWords.Of(p.Model) == GroundWord.Water) { Water.Add(p with { Place = place }); continue; }
                bool box = p.Solid == ""; if (box && !p.Box) continue; var path = box ? p.Model : p.Solid; if (Shape(path, box) is not { } s) continue; Vector3 low = new(float.MaxValue), high = new(float.MinValue);
                for (int i = 0; i < 8; i++) { var c = Vector3.Transform(new Vector3((i & 1) == 0 ? s.Low.X : s.High.X, (i & 2) == 0 ? s.Low.Y : s.High.Y, (i & 4) == 0 ? s.Low.Z : s.High.Z), place); low = Vector3.Min(low, c); high = Vector3.Max(high, c); } Add(new(path, box, false, s.Green && !MeadowWords.Plant(p.Model) ? p.Model : null, place, low, high));
            }
        }
    }
    static int Tile(float v) => (int)MathF.Floor(v / 32);
    void Add(in Thing t)
    {
        if (!(t.Low.X > -20000 && t.Low.Z > -20000 && t.High.X < 20000 && t.High.Z < 20000) || t.High.X < t.Low.X || t.High.Z < t.Low.Z || t.High.X - t.Low.X > 4096 || t.High.Z - t.Low.Z > 4096) return; int n = desk.Things.Count; desk.Things.Add(t);
        for (int x = Tile(t.Low.X - 1); x <= Tile(t.High.X + 1); x++) for (int z = Tile(t.Low.Z - 1); z <= Tile(t.High.Z + 1); z++) { ref int head = ref System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(byTile, (x, z), out bool had); desk.Links.Add((n, had ? head : -1)); head = desk.Links.Count - 1; if (t.Lawn is not null) lawns.Add((x, z)); }
    }
    /// <summary>A bed or a terrace with grass may reach into this square.</summary>
    public bool Lawn(int tx, int tz) => lawns.Contains((tx, tz)); public IEnumerable<(int X, int Z)> LawnTiles => lawns;
    Solid? Shape(string path, bool box)
    {
        if (shapes.TryGetValue(path, out var k)) { k.Used = ++clock; return k.Solid; } Solid? s = null; var b = desk.File;
        if (files.File(path, b)) if (!box) s = desk.Solids.Read(b, desk); else if (desk.Shape.Read(b) && desk.Shape.At.Count > 0) { var low = new Vector3(float.MaxValue); var high = new Vector3(float.MinValue); foreach (var v in desk.Shape.At.Span) { low = Vector3.Min(low, v); high = Vector3.Max(high, v); } s = SolidReader.Box(low, high, desk); }
        weight += s?.Count ?? 0; shapes[path] = new() { Solid = s, Used = ++clock }; if (weight > MostWeight) Thin(path); return s;
    }
    /// <summary>Gives up the quarter of the shapes that has not been needed for the longest.</summary>
    void Thin(string but) { var old = new List<(long Used, string Path)>(shapes.Count); foreach (var (p, k) in shapes) if (p != but) old.Add((k.Used, p)); old.Sort(static (a, b) => a.Used.CompareTo(b.Used)); for (int i = 0; i < old.Count / 4 || weight > MostWeight * 2 && i < old.Count; i++) Drop(old[i].Path); }
    void Drop(string path) { if (!shapes.Remove(path, out var k) || k.Solid is not { } s) return; weight -= s.Count; desk.Corners.Back(s.Corners); desk.Bytes.Back(s.Step); }
    /// <summary>Gives everything back to the desk.</summary>
    public void Close() { foreach (var k in shapes.Values) if (k.Solid is { } s) { desk.Corners.Back(s.Corners); desk.Bytes.Back(s.Step); } shapes.Clear(); }

    // ---- looking down

    /// <summary>Every point of a net under a triangle: net points lie 1/per yalm apart, and are counted through the whole world so that neighbours ask at the same places and get the same answers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Under<V>(Vector3 a, Vector3 b, Vector3 c, int per, int x0, int z0, int side, ref V into, ref long work) where V : struct, IUnder
    {
        float i0f = MathF.Ceiling(MathF.Min(a.X, MathF.Min(b.X, c.X)) * per), i1f = MathF.Floor(MathF.Max(a.X, MathF.Max(b.X, c.X)) * per), k0f = MathF.Ceiling(MathF.Min(a.Z, MathF.Min(b.Z, c.Z)) * per), k1f = MathF.Floor(MathF.Max(a.Z, MathF.Max(b.Z, c.Z)) * per); if (!(i1f >= x0 && i0f < x0 + side && k1f >= z0 && k0f < z0 + side && i0f <= i1f && k0f <= k1f)) return;
        var n = Vector3.Cross(b - a, c - a); if (MathF.Abs(n.Y) < .05f * n.Length()) return; float d = (b.Z - c.Z) * (a.X - c.X) + (c.X - b.X) * (a.Z - c.Z); if (MathF.Abs(d) < 1e-9f) return;
        int i0 = Math.Max(x0, (int)i0f), i1 = Math.Min(x0 + side - 1, (int)i1f), k0 = Math.Max(z0, (int)k0f), k1 = Math.Min(z0 + side - 1, (int)k1f); work += (long)(i1 - i0 + 1) * (k1 - k0 + 1); float ua = (b.Z - c.Z) / d, ub = (c.X - b.X) / d, va = (c.Z - a.Z) / d, vb = (a.X - c.X) / d;
        for (int k = k0; k <= k1; k++) { float z = (float)k / per - c.Z, uz = ub * z, vz = vb * z; int row = (k - z0) * side - x0; for (int i = i0; i <= i1; i++) { float x = (float)i / per - c.X, u = ua * x + uz, v = va * x + vz, w = 1 - u - v; if (u >= -.0005f && v >= -.0005f && w >= -.0005f) into.At(row + i, u * a.Y + v * b.Y + w * c.Y); } }
    }
    /// <summary>Steps on stone, wood, tiles, sand and the like. 1 is earth and 2 grass; nearly all of FFXIV's plants stand on those. What is neither here nor there is left open.</summary>
    public static bool Hard(byte step) => (step & 15) is 4 or 5 or 7 or 9 or 10;
    /// <summary>Which things lie in or near the square that begins at x0, z0 and is so many yalms wide, each once and always in the same order.</summary>
    List<int> Around(int x0, int z0, int side)
    {
        var l = desk.Near; l.Clear(); var links = desk.Links; for (int x = x0 >> 5; x <= x0 + side - 1 >> 5; x++) for (int z = z0 >> 5; z <= z0 + side - 1 >> 5; z++) if (byTile.TryGetValue((x, z), out int at)) for (; at >= 0; at = links[at].Next) l.Add(links[at].Thing);
        l.Sort(); int n = 0; for (int i = 0; i < l.Count; i++) if (n == 0 || l[i] != l[n - 1]) l[n++] = l[i]; l.RemoveRange(n, l.Count - n); return l;
    }

    public const int Per = 3; public static int Net(int side) => (side - 1) * Per + 3;
    struct Covering(byte[] under, float[] floor) : IUnder { public float From = Low; public bool Hard; [MethodImpl(MethodImplOptions.AggressiveInlining)] public readonly void At(int i, float y) { float h = y - floor[i]; if (h > From && h < High || Hard && MathF.Abs(h) <= LowInGround) under[i] = 1; } }
    /// <summary>
    /// How much of the ground round each point is free, 0 to 1. Not free is what lies between the ground and 2.5 yalms over it: higher up is a bridge or a treetop, and grass goes on below.
    /// Also not free is ground that sounds hard underfoot. The points: side by side of them from x0, z0 on. Ground: height over a larger window, wide points across, in which the first point is number at. floor and under: room for Net(side) squared.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Free(int x0, int z0, int side, float[] ground, int wide, int at, float[] free, float[] floor, byte[] under)
    {
        Array.Fill(free, 1, 0, side * side); var near = Around(x0, z0, side); if (near.Count == 0) return; int net = Net(side), nx = x0 * Per - 1, nz = z0 * Per - 1; Array.Clear(under, 0, net * net);
        for (int k = 0; k < net; k++)
        {
            // The height between four whole yalms; where one is missing, that of the nearest. There are only three places between two yalms.
            int row = at + ((k + Per - 1) / Per - 1) * wide - 1; float fz = (k + Per - 1) % Per / (float)Per; int o = k * net; for (int i = 0, g = row + (Per - 1) / Per, part = Per - 1; i < net; i++) { float fx = part / (float)Per, a = ground[g], b = ground[g + 1], c = ground[g + wide], d = ground[g + wide + 1], m = (a * (1 - fx) + b * fx) * (1 - fz) + (c * (1 - fx) + d * fx) * fz; floor[o + i] = float.IsNaN(m) ? ground[g + (fx > .5f ? 1 : 0) + (fz > .5f ? wide : 0)] : m; if (++part == Per) { part = 0; g++; } }
        }
        long work = 0, most = 400L * net * net; var v = new Covering(under, floor); foreach (int n in near)
        {
            var t = desk.Things[n]; if (t.High.X < x0 - 1 || t.Low.X > x0 + side || t.High.Z < z0 - 1 || t.Low.Z > z0 + side || Shape(t.Path, t.Box) is not { } s) continue; v.Hard = false; v.From = Low; var corners = s.Corners;
            for (int i = 0; i < s.Count && work < most; i++) { var a = corners[3 * i]; var b = corners[3 * i + 1]; var c = corners[3 * i + 2]; if (!t.Ground) { a = Vector3.Transform(a, t.Place); b = Vector3.Transform(b, t.Place); c = Vector3.Transform(c, t.Place); } else { int step = s.Step[i] & 15; v.Hard = Hard((byte)step); v.From = step is 1 or 2 ? LowIfSoft : LowInGround; } Under(a, b, c, Per, nx, nz, net, ref v, ref work); }
        }
        for (int z = 0; z < side; z++) for (int x = 0; x < side; x++) { int o = (z * Per + 1) * net + x * Per + 1; if (under[o] != 0) { free[z * side + x] = 0; continue; } int n = under[o - 1] + under[o + 1]; for (int q = o - net - 1; q < o - net + 2; q++) n += under[q] + under[q + 2 * net]; if (n > 0) free[z * side + x] = Math.Clamp(1 - n / 5f, 0, 1); }
    }
    struct Stepping(float[] ground, byte[] into) : IUnder { public byte Step; [MethodImpl(MethodImplOptions.AggressiveInlining)] public readonly void At(int i, float y) { if (MathF.Abs(y - ground[i]) < LowInGround) into[i] = Step; } }
    /// <summary>What the ground sounds like underfoot, at every whole yalm: 0 where nothing is known.</summary>
    public void Steps(int x0, int z0, int side, float[] ground, byte[] into)
    {
        Array.Clear(into, 0, side * side); long work = 0, most = 600L * side * side; var v = new Stepping(ground, into); foreach (int n in Around(x0, z0, side)) { if (!desk.Things[n].Ground) continue; var t = desk.Things[n]; if (t.High.X < x0 || t.Low.X > x0 + side || t.High.Z < z0 || t.Low.Z > z0 + side || Shape(t.Path, false) is not { } s) continue; for (int i = 0; i < s.Count && work < most; i++) { v.Step = s.Step[i]; Under(s.Corners[3 * i], s.Corners[3 * i + 1], s.Corners[3 * i + 2], 1, x0, z0, side, ref v, ref work); } }
    }
    /// <summary>Every flat piece of a bed or terrace on which a step sounds like grass, point by point.</summary>
    public void Lawns<V>(int x0, int z0, int side, ref V into) where V : struct, ILawn
    {
        bool any = false; for (int x = x0 >> 5; x <= x0 + side - 1 >> 5; x++) for (int z = z0 >> 5; z <= z0 + side - 1 >> 5; z++) any |= lawns.Contains((x, z)); if (!any) return; long work = 0, most = 200L * side * side; var near = Around(x0, z0, side);
        for (int k = 0; k < near.Count; k++) { var t = desk.Things[near[k]]; if (t.Lawn is not { } from) continue; into.Model(from); if (Shape(t.Path, t.Box) is not { } s) continue; for (int i = 0; i < s.Count && work < most; i++) { if ((s.Step[i] & 15) != 2) continue; var a = Vector3.Transform(s.Corners[3 * i], t.Place); var b = Vector3.Transform(s.Corners[3 * i + 1], t.Place); var c = Vector3.Transform(s.Corners[3 * i + 2], t.Place); var n = Vector3.Cross(b - a, c - a); if (MathF.Abs(n.Y) < .8f * n.Length()) continue; Under(a, b, c, 1, x0, z0, side, ref into, ref work); } }
    }
}
