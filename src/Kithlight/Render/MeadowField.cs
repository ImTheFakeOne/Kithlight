using System.Diagnostics; using System.Numerics; using System.Runtime.CompilerServices; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>Plants that are drawn in one call: a shape at a level of detail, and which places of the list they take.</summary>
struct MeadowCall { public int Piece, At, N; }
/// <summary>Where a plant stands in its square and its rank (0 to 4095), for choosing close by, where it pays to look at every one.</summary>
struct MeadowPlace { public ushort X, Z, Rank; public Half Y; }
/// <summary>Something that changes the meadow round itself: a thicket, where it grows wild and tall (Wild, 0 to 1), lower by Part among the kind's own plants; a thing that needs room, where it ends (Thin); or a battle, where it lies low. Relative to the eye.</summary>
struct MeadowSpot { public Vector3 At; public float R, EdgeA, EdgeB, Thin, Wild, Part, Height, Reach; public Vector3 From; /* not uneven, as a thicket is */ public bool Round; }

/// <summary>
/// Keeps the squares of the meadow that are in sight and works out what to draw of them. Knows nothing of Direct3D: whoever owns it puts finished squares onto the card (Put) and draws the Calls.
/// Every square in sight has a place for its Base plants, the closest ones another for their Fine plants. All places are of one size, so the memory is always the same.
/// </summary>
sealed class MeadowField
{
    public const int BaseSlots = 288, FineSlots = 64, Slots = BaseSlots + FineSlots, FirstFine = BaseSlots * MeadowGarden.Base, Plants = FirstFine + FineSlots * MeadowGarden.Fine; const int Around = 32, Buckets = MeadowShapes.Shapes * MeadowShapes.Levels;
    /// <summary>For each Detail: from how far it is seen, how fine it is, and the most triangles it may ever take.</summary>
    public static readonly (float Far, float Fine, int Most)[] Details = [(92, .62f, 150_000), (240, 1.7f, 2_400_000), (240, 2.5f, 4_500_000)];
    sealed class Patch
    {
        public int X, Z, Slot, Close = -1; public bool Bare; public float Low, Span, Up, Full, Near; public MeadowPlace[] Places = [], ClosePlaces = []; public MeadowRun[] Runs = [], CloseRuns = []; public MeadowCell[] Cells = [], CloseCells = []; public Vector3 Mid; public float R;
    }
    readonly Patch?[] grid = new Patch?[Around * Around]; readonly Patch?[] sorted = new Patch?[Around * Around]; readonly float[] far = new float[Around * Around]; int inSight; readonly Stack<int> freeBase = new(), freeFine = new(); readonly MeadowGarden?[] hands = new MeadowGarden?[Math.Clamp(Environment.ProcessorCount / 3, 2, 6)]; uint land = uint.MaxValue; IMeadowSource? from; readonly MeadowPlace[]?[] places = new MeadowPlace[]?[Slots]; float ease = 1, clock = float.NaN; (float Far, float Fine, int Most) how;
    (int At, int N)[] spans = new (int, int)[32768]; int spanned; readonly int[] last = new int[Buckets], first = new int[Buckets], counts = new int[Buckets]; int[] chain = new int[32768]; readonly Piece[] pieces;

    /// <summary>At most so many plants go onto the card in one frame: 256 KB.</summary>
    public const int Slice = 16384;
    /// <summary>What to draw this frame, the grass first.</summary>
    public readonly MeadowCall[] Calls = new MeadowCall[Buckets]; public int CallCount { get; private set; } public int Total { get; private set; } public long Triangles { get; private set; }
    public int Kept { get; private set; } public int KeptClose { get; private set; } public int Waiting { get; private set; } public int Shown => inSight; public float Ease => ease; public float Far => how.Far; public float Fine => how.Fine * ease;
    /// <summary>Puts a finished square on the card: its plants, and the first place they take.</summary>
    /// <summary>What the detail allows, as far as the player wants it, and never further than there is room for squares.</summary>
    static (float Far, float Fine, int Most) How(int detail) { var h = Details[Math.Clamp(detail, 0, 2)]; return h with { Far = MathF.Min(Details[2].Far, h.Far * Lavish.MeadowReach) }; }
    public delegate void Put(ReadOnlySpan<MeadowStand> plants, int at);

    public MeadowField(Piece[] pieces) { this.pieces = pieces; for (int i = BaseSlots; i-- > 0;) freeBase.Push(i); for (int i = FineSlots; i-- > 0;) freeFine.Push(i); how = Details[1]; }
    /// <summary>A yalm covers fewer pixels on a smaller screen, and there the grass can be finer for what it costs: measured against 1440 lines.</summary>
    static float Small(float scale) => Math.Clamp(MathF.Pow(1751 / MathF.Max(scale, 1), .6f), 1, 1.5f);
    // Squares come and go all the time somebody walks: their notes are used again.
    readonly Stack<Patch> pool = new(); Patch New(int x, int z) { var p = pool.TryPop(out var o) ? o : new Patch(); p.X = x; p.Z = z; p.Slot = p.Close = -1; p.Bare = false; p.Up = p.Full = p.Near = 0; p.Runs = p.CloseRuns = []; p.Cells = p.CloseCells = []; p.Places = p.ClosePlaces = []; return p; }
    static int At(int x, int z) => (z & Around - 1) * Around + (x & Around - 1);
    void Drop(int i) { if (grid[i] is not { } p) return; if (p.Close >= 0) { freeFine.Push(p.Close); KeptClose--; } if (p.Slot >= 0) freeBase.Push(p.Slot); grid[i] = null; Kept--; pool.Push(p); }
    public void Clear() { for (int i = 0; i < grid.Length; i++) Drop(i); inSight = CallCount = Total = 0; Triangles = 0; }

    // --- The same numbers stand in MeadowShaders, under the same names: change both ---
    public const float Dense = 125, Thins = 1.22f;
    /// <summary>The share of plants left where a yalm covers this many pixels.</summary>
    public static float Keep(float px) => MathF.Min(1.3f, MathF.Pow(px / Dense, Thins));
    /// <summary>The level of detail there, and behind the point how far it has turned into the next.</summary>
    public static float Level(float px) => Math.Clamp(MathF.Log2(470 / px) * .74f, 0, 3.99f);
    static float Start(int level) => 470 * MathF.Pow(2, -(level - .10f) / .74f);
    /// <summary>Herbs and flowers are gone where a yalm covers fewer pixels than this.</summary>
    public const float Specks = 19, Shrink = 1.10f;

    // For choosing plant by plant: by distance, in eighths of a yalm up to 64, the highest rank that still shows and which levels a plant may have there. Made anew when the scale changes.
    const int Steps = 512; const float PerYalm = 8; readonly ushort[] ranks = new ushort[Steps]; readonly byte[] froms = new byte[Steps], tos = new byte[Steps], smallFrom = new byte[Steps], smallTo = new byte[Steps]; float madeFor = -1;
    void Table(float s)
    {
        if (s == madeFor) return; madeFor = s; for (int i = 0; i < Steps; i++)
        {   // The near end of the step says who shows, both ends say which levels: rather one too many, the shader knows exactly.
            float near = s / MathF.Max(.1f, i / PerYalm), far = s / ((i + 1) / PerYalm), l0 = Level(near), l1 = Level(far); ranks[i] = (ushort)MathF.Min(65535, Keep(near) * Shrink * 4095); froms[i] = (byte)MathF.Max(0, l0 - .10f); tos[i] = (byte)MathF.Min(3, l1 + .10f); bool gone = near < Specks; smallFrom[i] = (byte)(gone ? 9 : l0 < 1.6f ? 0 : 1); smallTo[i] = (byte)(l1 < 1.4f ? 0 : 1);
        }
    }
    static float Gap(float a, float lo) => a < lo ? lo - a : a > lo + MeadowTile.Size ? a - lo - MeadowTile.Size : 0;
    /// <summary>Looks after the squares: lets go of those far behind, takes finished ones in, and has the nearest missing ones planted. Never waits. `late`: when to stop taking in, as a Stopwatch says it.</summary>
    void Tend(IMeadowSource source, Vector3 eye, float scale, Put put, long late)
    {
        if (!ReferenceEquals(source, from) || source.Territory != land) { Clear(); from = source; land = source.Territory; foreach (var h in hands) if (h is { State: MeadowGarden.Is.Busy }) h.Fault = "old"; }
        // Fine plants are needed as far as more than the base is left, and a little further, so that they are there in time.
        float close = MathF.Min(how.Far, scale * how.Fine / (Dense * MathF.Pow(MeadowGarden.BaseShare, 1 / Thins)) + 6); for (int i = 0; i < grid.Length; i++) if (grid[i] is { } p) { float dx = Gap(eye.X, p.X * MeadowTile.Size), dz = Gap(eye.Z, p.Z * MeadowTile.Size), d = MathF.Sqrt(dx * dx + dz * dz); p.Near = d; if (d > how.Far + 40) Drop(i); else if (p.Close >= 0 && d > close + 24) { freeFine.Push(p.Close); p.Close = -1; p.CloseRuns = []; p.Full = 0; KeptClose--; } }
        int put0 = 0, begin = ++served; for (int k = 0; k < hands.Length; k++)
        {   // Another one is served first every frame, or whoever is always ready again would keep the others waiting for ever.
            var h = hands[(begin + k) % hands.Length]; if (h is not { State: MeadowGarden.Is.Done }) continue; if (put0 > 0 && (Stopwatch.GetTimestamp() > late || put0 + h.Count > Slice)) break; /* the rest next frame */ if (h.Fault is { } why && why != "old") { h.State = MeadowGarden.Is.Idle; throw new InvalidOperationException(why); }
            if (h.Fault is null && h.Land == (land, from)) { put0 += Math.Max(1, h.Count); Take(h, put); } h.Fault = null; h.State = MeadowGarden.Is.Idle;
        }
        Waiting = 0; int reach = (int)MathF.Ceiling(how.Far / MeadowTile.Size) + 1, ex = (int)MathF.Floor(eye.X / MeadowTile.Size), ez = (int)MathF.Floor(eye.Z / MeadowTile.Size); Span<(float D, int X, int Z, bool Close)> want = stackalloc (float, int, int, bool)[hands.Length]; int wanted = 0, idle = 0, coming = 0; foreach (var h in hands) if (h is null or { State: MeadowGarden.Is.Idle }) idle++; else if (h.Close) coming++; /* fine ones on their way have a place waiting for them */ float last = freeFine.Count > coming ? float.MaxValue : (Furthest()?.Near ?? 0) - 20;
        for (int z = ez - reach; z <= ez + reach; z++) for (int x = ex - reach; x <= ex + reach; x++)
            {
                float dx = Gap(eye.X, x * MeadowTile.Size), dz = Gap(eye.Z, z * MeadowTile.Size), d = MathF.Sqrt(dx * dx + dz * dz); if (d > how.Far + 10) continue; var p = grid[At(x, z)]; if (p != null && (p.X != x || p.Z != z)) { Drop(At(x, z)); p = null; } if (p != null && (p.Bare || p.Close >= 0 || d > close)) continue; bool fine = p != null, busy = false; foreach (var h in hands) busy |= h is { State: not MeadowGarden.Is.Idle } && h.Tile.X == x && h.Tile.Z == z; if (busy) { Waiting++; continue; } if (fine && d >= last) continue; Waiting++; if (idle == 0) continue; float order = d + (fine ? 12 : 0); int at = wanted; if (at == idle) { if (order >= want[at - 1].D) continue; at--; } else wanted++; while (at > 0 && want[at - 1].D > order) { want[at] = want[at - 1]; at--; } want[at] = (order, x, z, fine);
            }
        for (int i = 0; i < wanted; i++)
        {
            var (_, x, z, fine) = want[i]; if (source.Tile(x, z) is not { } t) { if (!source.Coming(x, z)) { Waiting--; var p = grid[At(x, z)]; if (p is null) { (grid[At(x, z)] = New(x, z)).Bare = true; Kept++; } else p.Bare = p.Slot < 0 || (p.Full = 0) == 0; } continue; }
            if (fine) { if (freeFine.Count <= coming && !Spare(grid[At(x, z)]!.Near)) continue; coming++; }
            for (int k = 0; k < hands.Length; k++) { var h = hands[k] ??= new(); if (h.State != MeadowGarden.Is.Idle) continue; h.Set(t, fine); h.Land = (land, source); ThreadPool.UnsafeQueueUserWorkItem(h, false); break; }
        }
    }
    int served; /// <summary>The square furthest away that has fine plants.</summary>
    Patch? Furthest() { Patch? worst = null; foreach (var p in grid) if (p is { Close: >= 0 } && (worst == null || p.Near > worst.Near)) worst = p; return worst; }
    /// <summary>Takes the fine plants from the square furthest away that has some, if that is a good deal further than `d`.</summary>
    bool Spare(float d) { var worst = Furthest(); if (worst == null || worst.Near <= d + 20) return false; freeFine.Push(worst.Close); worst.Close = -1; worst.CloseRuns = []; worst.Full = 0; KeptClose--; return true; }
    void Take(MeadowGarden g, Put put)
    {
        var t = g.Tile; int i = At(t.X, t.Z); var p = grid[i]; if (g.Close)
        {
            if (p is null || p.X != t.X || p.Z != t.Z || p.Close >= 0) return; if (g.Count == 0) { p.Bare = true; return; } if (!freeFine.TryPop(out int near)) return; try { put(g.Stands.AsSpan(0, g.Count), FirstFine + near * MeadowGarden.Fine); } catch { freeFine.Push(near); throw; } p.Close = near; p.ClosePlaces = Swap(g, BaseSlots + near); p.CloseRuns = g.Runs; p.CloseCells = g.Cells; p.Full = 0; KeptClose++; return;
        }
        if (p != null) { if (p.X == t.X && p.Z == t.Z) return; Drop(i); } int slot = -1; if (g.Count > 0 && !freeBase.TryPop(out slot)) return; p = New(t.X, t.Z); p.Low = t.Low - .01f; p.Span = MathF.Max(.01f, t.High - t.Low + .02f); p.Bare = g.Count == 0; if (!p.Bare)
        {
            try { put(g.Stands.AsSpan(0, g.Count), slot * MeadowGarden.Base); } catch { freeBase.Push(slot); throw; } p.Slot = slot; p.Runs = g.Runs; p.Cells = g.Cells; Vector3 lo = new(1e9f), hi = -lo; foreach (ref var c in g.Cells.AsSpan()) { lo = Vector3.Min(lo, c.Mid - new Vector3(c.R)); hi = Vector3.Max(hi, c.Mid + new Vector3(c.R)); } p.Mid = (lo + hi) / 2; p.R = MathF.Min(Vector3.Distance(lo, hi) / 2, 24 + (hi.Y - lo.Y) / 2); p.Places = Swap(g, slot);
        }
        grid[i] = p; Kept++;
    }
    /// <summary>Takes the places a garden has written, and gives it the array this slot had before, so that nothing is copied or thrown away.</summary>
    MeadowPlace[] Swap(MeadowGarden g, int slot) { var o = g.Places!; g.Places = places[slot]; return places[slot] = o; }
    /// <summary>Plants everything in reach right away, for when there is time to spare.</summary>
    public void Ready(IMeadowSource source, Vector3 eye, float scale, int detail, Put put) { how = How(detail); how.Fine *= Small(scale); long end = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 20; while (true) { Tend(source, eye, scale, put, long.MaxValue); if (Waiting == 0 || Stopwatch.GetTimestamp() > end) break; Thread.Sleep(0); } foreach (var p in grid) if (p != null) p.Up = p.Full = 1; }

    /// <summary>Works out what to draw. Widens lo-hi by where it will show. scale: pixels a yalm covers at a distance of one.</summary>
    public void Fill(IMeadowSource source, in Lens L, Vector3 eye, float scale, float time, int detail, Put put, ref Vector2 lo, ref Vector2 hi)
    {
        how = How(detail); how.Fine *= Small(scale); Tend(source, eye, scale, put, Stopwatch.GetTimestamp() + Stopwatch.Frequency / 3000); float dt = time - clock; if (!(dt is > 0 and < .25f)) dt = dt is < 0 or > .25f ? .05f : dt == 0 ? 0 : 1; clock = time; inSight = 0;
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i] is not { Slot: >= 0 } p) continue; p.Up = MathF.Min(1, p.Up + dt * 1.1f); if (p.Close >= 0) p.Full = MathF.Min(1, p.Full + dt * 1.1f); if (p.Near > how.Far) continue; var mid = new Vector3((float)(p.X * (double)MeadowTile.Size - eye.X), -eye.Y, (float)(p.Z * (double)MeadowTile.Size - eye.Z)) + p.Mid; Vector2 a = new(9), b = new(-9); L.Bound(mid, p.R, ref a, ref b); if (!(b.X > -1 && b.Y > -1 && a.X < 1 && a.Y < 1)) continue; sorted[inSight] = p; far[inSight++] = mid.Length() - p.R * .7f; lo = Vector2.Min(lo, a); hi = Vector2.Max(hi, b);
        }
        Array.Sort(far, sorted, 0, inSight); for (int turn = 0; ; turn++)
        {
            long all = Choose(L, eye, scale); if (all <= how.Most || turn == 7) { if (turn == 0) ease = all < how.Most * .84f ? MathF.Min(1, ease + dt * .12f) : all > how.Most * .94f ? MathF.Max(.2f, ease - dt * .10f) : ease; break; } ease = MathF.Max(.2f, ease * MathF.Min(.96f, MathF.Pow(how.Most / (float)all, .9f)));
        }
        Lay();
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    long Choose(in Lens L, Vector3 eye, float scale)
    {
        Array.Fill(last, -1); Array.Fill(first, -1); Array.Clear(counts); spanned = 0; Triangles = 0; float s = scale * how.Fine * ease; Table(s); for (int i = 0; i < inSight; i++)
        {
            var p = sorted[i]!; var at = new Vector3((float)(p.X * (double)MeadowTile.Size - eye.X), -eye.Y, (float)(p.Z * (double)MeadowTile.Size - eye.Z)); Piece(L, at, s, p.Runs, p.Cells, p.Places, p.Low, p.Slot * MeadowGarden.Base, false, MeadowGarden.BaseShare + p.Full * 1.2f); if (p.Close >= 0 && p.Full > 0) Piece(L, at, s, p.CloseRuns, p.CloseCells, p.ClosePlaces, p.Low, FirstFine + p.Close * MeadowGarden.Fine, true, MeadowGarden.BaseShare + p.Full * 1.2f);
        }
        return Triangles;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Piece(in Lens L, Vector3 at, float scale, MeadowRun[] runs, MeadowCell[] cells, MeadowPlace[] where, float middle, int slot, bool close, float most)
    {
        int top = (int)MathF.Min(65535, most * Shrink * 4095 + 1); const float Tall = 1.25f; /* half the height of the tallest, in a thicket, and some room */ float middleW = .6f * L.Cw.Y, edge = Tall * L.Lw, wideX = Tall * L.Cx.Length(), wideY = Tall * L.Cy.Length(); foreach (ref var c in cells.AsSpan())
        {
            var mid = at + c.Mid; float d = mid.Length(), d0 = MathF.Max(.1f, d - c.R), px = scale / d0; if (d0 > how.Far) continue; float keep = MathF.Min(Keep(px), most) * Shrink; if (close && keep <= MeadowGarden.BaseShare) continue; Vector2 a = new(9), b = new(-9); L.Bound(mid, c.R + .8f, ref a, ref b); if (!(b.X > -1 && b.Y > -1 && a.X < 1 && a.Y < 1)) continue;
            float pxFar = scale / (d + c.R), l0 = MathF.Max(0, Level(px) - .10f), l1 = Level(pxFar) + .10f; int e0 = MeadowGarden.Eighth(keep, close); bool each = (int)l0 != (int)MathF.Min(3, l1) && l0 < 2.9f || d0 < 9; each &= d + c.R < Steps / PerYalm; for (int i = c.At; i < c.At + c.N; i++)
            {
                ref var r = ref runs[i]; bool small = r.Shape >= MeadowShapes.Herb; if (small && px < Specks) continue; int n = r.Most(e0); if (n == 0) continue; if (each)
                {   // Close by every plant is looked at by itself: only those in view, each at the one level of detail it has.
                    int shape0 = MeadowShapes.At(r.Shape, 0); for (int k = r.At; k < r.At + n; k++)
                    {
                        ref var q = ref where[k]; var v = at + new Vector3(q.X / 2048f, middle + (float)q.Y, q.Z / 2048f); float w = L.W(v) + middleW; if (w < -edge) continue; float sx = Vector3.Dot(v, L.Cx) + L.Tx, sy = Vector3.Dot(v, L.Cy) + L.Ty; w += .25f; if (MathF.Abs(sx) > w + wideX || sy > w + wideY || sy < -w - wideY * 1.6f) continue;
                        int step = Math.Min(Steps - 1, (int)(v.Length() * PerYalm)); if (q.Rank >= Math.Min(ranks[step], top)) continue; int from = small ? smallFrom[step] : froms[step], to = small ? smallTo[step] : tos[step]; for (int j = from; j <= to; j++) Span(shape0 + j, slot + k, 1);
                    }
                    continue;
                }
                { int from = small ? l0 >= 1.6f ? 1 : 0 : (int)l0, to = small ? l1 < 1.4f ? 0 : 1 : Math.Min(3, (int)l1); for (int l = from; l <= to; l++) { int m = l == from || small ? n : r.Most(Math.Min(e0, MeadowGarden.Eighth(MathF.Min(Keep(Start(l)), most) * Shrink, close))); if (m == 0) break; Span(MeadowShapes.At(r.Shape, l), slot + r.At, m); } }
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void Span(int k, int at, int n)
    {
        if (pieces[k].Count == 0) return; counts[k] += n; Triangles += pieces[k].Count / 3 * (long)n; int was = last[k]; if (was >= 0 && spans[was].At + spans[was].N == at) { spans[was].N += n; return; }
        if (spanned == spans.Length) { Array.Resize(ref spans, spanned * 2); Array.Resize(ref chain, spanned * 2); } spans[spanned] = (at, n); chain[spanned] = -1; if (was >= 0) chain[was] = spanned; else first[k] = spanned; last[k] = spanned++;
    }
    void Lay() { int at = CallCount = 0; for (int k = 0; k < Buckets; k++) if (counts[k] > 0) { Calls[CallCount++] = new() { Piece = k, At = at, N = counts[k] }; at += counts[k]; } Total = at; }
    /// <summary>Writes the numbers of all the plants to draw, call after call, the nearest first. Total of them.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public unsafe void Write(uint* to) { for (int i = 0; i < CallCount; i++) for (int s = first[Calls[i].Piece]; s >= 0; s = chain[s]) { var (at, n) = spans[s]; uint v = (uint)at; for (int k = 0; k < n; k++) *to++ = v++; } }
    /// <summary>What the shader has to know of each place, three rows of four numbers each: where its square is, seen from the eye, and how high it reaches; where it is in the world, how far it has grown, how many of its plants may show; which of the spots count there (filled in by whoever knows them).</summary>
    public void Notes(Span<Vector4> to, Vector3 eye, ReadOnlySpan<MeadowSpot> spots, Span<Vector4> lists, int listsAt, out int listed)
    {
        listed = 0; for (int i = 0; i < inSight; i++)
        {
            var p = sorted[i]!; float x = (float)(p.X * (double)MeadowTile.Size - eye.X), z = (float)(p.Z * (double)MeadowTile.Size - eye.Z); int from = listed; for (int k = 0; k < spots.Length && listed < lists.Length; k++) { ref readonly var s = ref spots[k]; float dx = Gap(s.At.X, x), dz = Gap(s.At.Z, z); if (dx * dx + dz * dz < s.Reach * s.Reach) lists[listed++] = new(k, 0, 0, 0); }
            var a = new Vector4(x, p.Low - eye.Y, z, p.Span); var c = new Vector4(listsAt + from, listed - from, 0, 0); float wx = p.X * MeadowTile.Size % 4096, wz = p.Z * MeadowTile.Size % 4096, up = p.Up * p.Up * (3 - 2 * p.Up), most = MeadowGarden.BaseShare + p.Full * 1.2f; to[p.Slot * 3] = a; to[p.Slot * 3 + 1] = new(wx, wz, up, most); to[p.Slot * 3 + 2] = c; if (p.Close >= 0) { int k = (BaseSlots + p.Close) * 3; to[k] = a; to[k + 1] = new(wx, wz, up * Math.Min(1, p.Full * 1.5f), most); to[k + 2] = c; }
        }
    }
}
