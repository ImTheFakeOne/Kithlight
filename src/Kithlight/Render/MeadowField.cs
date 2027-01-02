using System.Diagnostics; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics; using Kithlight.Core;
namespace Kithlight.Render;

/// <summary>Plants that are drawn in one call: a shape at a level of detail, and which places of the list they take.</summary>
struct MeadowCall { public int Piece, At, N; }
/// <summary>Where a plant stands in its square and its rank (0 to 4095), for choosing close by, where it pays to look at every one.</summary>
struct MeadowPlace { public ushort X, Z, Rank; public Half Y; }
/// <summary>Something that changes the meadow round itself: a thicket, where it grows wild and tall (Wild, 0 to 1), lower by Part among the kind's own plants; a thing that needs room, where it ends (Thin); or a battle, where it lies low. Relative to the eye.</summary>
struct MeadowSpot { public Vector3 At; public float R, EdgeA, EdgeB, Thin, Wild, Part, Height, Reach; public Vector3 From; /* not uneven, as a thicket is */ public bool Round; }

/// <summary>How far and how fine. Far: where the last tuft stands. Horizon: how far broad clumps go on behind that, 0 for none. Fine: 1 as on normal. Spread: a clump for every 16 square yalms as long as a yalm covers so many pixels, fewer behind. Thins: how fast tufts get fewer with distance. Most: triangles it aims not to take, whichever way one looks. For a moment, until `ease` has followed, there may be some more.</summary>
public readonly record struct MeadowReach(float Far, float Horizon, float Fine, float Spread, float Thins, int Most);

/// <summary>
/// Keeps the squares of the meadow that are in sight and works out what to draw of them. Knows nothing of Direct3D: whoever owns it puts finished squares onto the card (Put) and draws the Calls.
/// Every square as far as tufts go has a place for its Base plants, closer ones another for their Fine plants, and those right round the eye a third for the Thick of it. Behind that lie the wide squares. All places of a set are of one size, so the memory is always the same.
/// </summary>
sealed unsafe class MeadowField : IDisposable
{
    const int Around = 32, Grid = Around * Around, Buckets = MeadowShapes.Shapes * MeadowShapes.Levels, Sets = MeadowGarden.Sets, OfBase = MeadowGarden.OfBase, OfFine = MeadowGarden.OfFine, OfThick = MeadowGarden.OfThick, OfWide = MeadowGarden.OfWide;
    /// <summary>How many squares have room on the card, for each set.</summary>
    public const int BaseSlots = 656, FineSlots = 144, ThickSlots = 18, WideSlots = 560, Slots = BaseSlots + FineSlots + ThickSlots + WideSlots;
    public const int Plants = BaseSlots * MeadowGarden.Base + FineSlots * MeadowGarden.Fine + ThickSlots * MeadowGarden.Thick + WideSlots * MeadowGarden.Wide;
    static int SlotsOf(int set) => set switch { OfBase => BaseSlots, OfFine => FineSlots, OfThick => ThickSlots, _ => WideSlots };
    /// <summary>The number of the first slot of a set, and of its first plant.</summary>
    public static int FirstSlot(int set) { int n = 0; for (int i = 0; i < set; i++) n += SlotsOf(i); return n; } public static int First(int set) { int n = 0; for (int i = 0; i < set; i++) n += SlotsOf(i) * MeadowGarden.Room(i); return n; }
    static readonly int[] firsts = [First(0), First(1), First(2), First(3)], firstSlots = [FirstSlot(0), FirstSlot(1), FirstSlot(2), FirstSlot(3)];
    /// <summary>For each Detail. The horizon is as far as FFXIV itself draws land.</summary>
    public static readonly MeadowReach[] Details = [new(260, 1500, .60f, 7, 1.45f, 250_000), new(400, 1500, 1, 3, 1.22f, 4_500_000), new(400, 1500, 1.4f, 2.3f, 1.22f, 7_500_000)];
    /// <summary>One set of a square's plants.</summary>
    sealed class Part { public int Slot; public bool Done; public double Born; public float Grown; public MeadowPlace* Places; public MeadowRun[] Runs = []; public MeadowCell[] Cells = []; public void Clear() { Slot = -1; Done = false; Born = double.MaxValue; Grown = 0; Places = null; Runs = []; Cells = []; } }
    sealed class Patch { public int X, Z; public bool Wide, Bare, Inside; public float Low, Span, Near; public readonly Part[] Of = new Part[Sets]; public Vector3 Mid; public float R; public float Size => Wide ? MeadowBroad.Size : MeadowTile.Size; public Patch() { for (int i = 0; i < Sets; i++) (Of[i] = new()).Clear(); } }
    readonly Patch?[] grid = new Patch?[Grid * 2]; /* the squares, then the wide ones */ readonly Patch?[] sorted = new Patch?[Grid * 2]; readonly float[] far = new float[Grid * 2]; int inSight; readonly Stack<int>[] free = new Stack<int>[Sets]; readonly MeadowGarden?[] hands = new MeadowGarden?[Math.Clamp(Environment.ProcessorCount / 3, 2, 6)]; uint land = uint.MaxValue; IMeadowSource? from; MeadowPlace* places; /* for every plant, outside of .NET's own memory, whose collections would hold up the game */ bool gone; float ease = 1, clock = float.NaN; double now; MeadowReach how;
    (int At, int N)[] spans = new (int, int)[65536]; int spanned; readonly int[] last = new int[Buckets], first = new int[Buckets], counts = new int[Buckets]; int[] chain = new int[65536]; readonly Piece[] pieces; readonly int[] triangles = new int[Buckets];

    /// <summary>At most so many plants go onto the card in one frame: 256 KB.</summary>
    public const int Slice = 16384;
    /// <summary>What to draw this frame, the grass first.</summary>
    public readonly MeadowCall[] Calls = new MeadowCall[Buckets]; public int CallCount { get; private set; } public int Total { get; private set; } public long Triangles { get; private set; }
    public int Kept { get; private set; } public int KeptClose => FineSlots - free[OfFine].Count; public int KeptThick => ThickSlots - free[OfThick].Count; public int KeptWide => WideSlots - free[OfWide].Count; public int Waiting { get; private set; } public int Shown => inSight; public float Ease => ease; public float Far => how.Far; public float Fine => how.Fine * ease;
    /// <summary>What the shader has to know of it.</summary>
    public MeadowReach Reach => how with { Fine = Fine };
    /// <summary>What the detail allows, as the player wants it: near by only, to the horizon, or to the horizon and thicker on the way there.</summary>
    static MeadowReach How(int detail) { var h = Details[Math.Clamp(detail, 0, 2)]; return Lavish.MeadowFar switch { 0 => h with { Far = detail == 0 ? 90 : 150, Horizon = 0 }, 2 => h with { Thins = 1.05f, Spread = h.Spread * .7f }, _ => h }; }
    /// <summary>Puts a finished square on the card: its plants, and the first place they take.</summary>
    public delegate void Put(ReadOnlySpan<MeadowStand> plants, int at);

    public MeadowField(Piece[] pieces) { this.pieces = pieces; for (int i = 0; i < Buckets; i++) triangles[i] = pieces[i].Count / 3; for (int k = 0; k < Sets; k++) { free[k] = new(SlotsOf(k)); for (int i = SlotsOf(k); i-- > 0;) free[k].Push(i); } how = Details[1]; }
    /// <summary>A yalm covers fewer pixels on a smaller screen, and there the grass can be finer for what it costs: measured against 1440 lines.</summary>
    static float Small(float scale) => Math.Clamp(MathF.Pow(1751 / MathF.Max(scale, 1), .6f), 1, 1.5f);
    // Squares come and go all the time somebody walks: their notes are used again.
    readonly Stack<Patch> pool = new(); Patch New(int x, int z, bool wide) { var p = pool.TryPop(out var o) ? o : new Patch(); p.X = x; p.Z = z; p.Wide = wide; p.Bare = false; p.R = 0; p.Mid = default; foreach (var q in p.Of) q.Clear(); return p; }
    static int At(int x, int z, bool wide) => (wide ? Grid : 0) + (z & Around - 1) * Around + (x & Around - 1);
    void Lose(Patch p, int set) { var q = p.Of[set]; if (q.Slot >= 0) free[set].Push(q.Slot); q.Clear(); }
    void Drop(int i) { if (grid[i] is not { } p) return; for (int k = 0; k < Sets; k++) Lose(p, k); grid[i] = null; Kept--; pool.Push(p); }
    public void Clear() { for (int i = 0; i < grid.Length; i++) Drop(i); inSight = CallCount = Total = 0; Triangles = 0; hurry = 20; weighing = 0; }

    // --- The same numbers stand in MeadowShaders, under the same names: change both ---
    public const float Dense = 88, Finest = 560;
    /// <summary>The share of plants left where a yalm covers this many pixels, 1 for the grid of Base and Fine, up to 2 with the Thick between them.</summary>
    float Keep(float px) => MathF.Min(3.6f, MathF.Pow(px / Dense, how.Thins)); float WideKeep(float px) { px /= how.Spread; return MathF.Min(1.35f, px * px); }
    /// <summary>The level of detail there, and behind the point how far it has turned into the next.</summary>
    public static float Level(float px) => Math.Clamp(MathF.Log2(Finest / px) * .74f, 0, 3.99f);
    static readonly float[] starts = [0, Start(1), Start(2), Start(3)]; static float Start(int level) => Finest * MathF.Pow(2, -(level - .10f) / .74f);
    /// <summary>Herbs, flowers and seed heads are gone where a yalm covers fewer pixels than this.</summary>
    public const float Specks = 15, Shrink = 1.22f;

    /// <summary>How many plants show where a yalm covers about so many pixels, and which levels of detail they have there, a little more than that to be safe: the shader knows exactly. Worked out beforehand, 32 steps to each doubling, because it is asked thousands of times a frame.</summary>
    struct Show { public float Keep, From, To; } const int Lowest = 0x3D800000 >> 18 /* a sixteenth of a pixel */, Steps = 16 * 32; readonly Show[] shows = new Show[Steps]; float madeThins;
    void Table(float thins) { if (thins == madeThins) return; madeThins = thins; for (int i = 0; i < Steps; i++) { float lo = BitConverter.Int32BitsToSingle(i + Lowest << 18), hi = BitConverter.Int32BitsToSingle(i + 1 + Lowest << 18); shows[i] = new() { Keep = Keep(hi), From = MathF.Max(0, Level(hi) - .10f), To = Level(lo) + .10f }; } }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] ref Show About(float px) => ref shows[Math.Clamp((BitConverter.SingleToInt32Bits(px) >> 18) - Lowest, 0, Steps - 1)];
    static float Gap(float a, float lo, float size) => a < lo ? lo - a : a > lo + size ? a - lo - size : 0;
    float Gap(int x, int z, float size) { float dx = Gap(hub.X, x * size, size), dz = Gap(hub.Z, z * size, size); return MathF.Max(0, MathF.Sqrt(dx * dx + dz * dz) - MathF.Max(0, closer)); }
    /// <summary>Whom the camera turns round, feet on the ground. Null: the eye itself.</summary>
    public Vector3? Hub; Vector3 hub, seen; float rise, closer, flat = 1; bool held, zooming;
    /// <summary>For the shader: the hub as seen from the eye and how much closer everything counts, and how much heights count.</summary>
    public Vector4 From => new(seen, closer); public float Flat => flat;
    /// <summary>
    /// Detail goes by the distance from a place that stays where it is when somebody turns the camera: over the head of whoever it turns round. Measured from the eye, half the grass would come and go in every turn, because the eye swings round them by twice its distance. How high it is and how much is added for a camera far behind (so that the land beyond is as fine as it is seen from there) follow slowly, so tilting and zooming is gentle as well.
    /// </summary>
    void Stand(Vector3 eye, float dt)
    {
        if (Hub is not { } h || !float.IsFinite(h.X + h.Y + h.Z) || Vector3.DistanceSquared(h, eye) > 30 * 30) { hub = eye; seen = default; closer = 0; flat = 1; held = false; return; }
        float up = MathF.Max(.5f, eye.Y - h.Y), near = Vector3.Distance(eye, h) * -.35f, go = held ? 1 - MathF.Exp(-dt * 1.6f) : 1; rise += (up - rise) * go; closer += (near - closer) * go; zooming = MathF.Abs(near - closer) > .1f; held = true; flat = .6f; hub = h + new Vector3(0, rise, 0); seen = hub - eye;
    }
    /// <summary>How far off something counts that is seen there from the eye. The shader has the same.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] float Away(Vector3 at) => MathF.Max(.1f, MathF.Min(at.Length(), Round(at)));
    /// <summary>The same without regard to the eye.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] float Round(Vector3 at) { at -= seen; at.Y *= flat; return MathF.Max(.1f, at.Length() - closer); }
    struct Want { public float D; public int X, Z, Set; } readonly Want[] want = new Want[8]; readonly int[] coming = new int[Sets]; readonly float[] needed = new float[Sets], spare = new float[Sets];
    /// <summary>Looks after the squares: lets go of those far behind, takes finished ones in, and has the nearest missing ones planted. Never waits. `late`: when to stop taking in, as a Stopwatch says it.</summary>
    void Tend(IMeadowSource source, Vector3 eye, float scale, Put put, long late)
    {
        if (!ReferenceEquals(source, from) || source.Territory != land) { Clear(); from = source; land = source.Territory; foreach (var h in hands) if (h is { State: MeadowGarden.Is.Busy }) h.Fault = "old"; }
        // A set is needed as far as more than the one before it is left, and a little further, so that it is there in time.
        spare[OfBase] = 28; spare[OfFine] = 20; spare[OfThick] = 14; spare[OfWide] = 100; needed[OfBase] = how.Far + 10; needed[OfFine] = MathF.Min(how.Far, scale * how.Fine / (Dense * MathF.Pow(MeadowGarden.BaseShare / Shrink, 1 / how.Thins))); needed[OfFine] += Early(OfFine); needed[OfThick] = MathF.Min(how.Far, scale * how.Fine / (Dense * MathF.Pow(1 / Shrink, 1 / how.Thins))); needed[OfThick] += Early(OfThick); needed[OfWide] = how.Horizon > 0 ? how.Horizon + 20 : -1e9f;
        for (int i = 0; i < grid.Length; i++) if (grid[i] is { } p) { float d = p.Near = Gap(p.X, p.Z, p.Size); int main = p.Wide ? OfWide : OfBase; if (d > needed[main] + spare[main]) { Drop(i); continue; } if (!p.Wide) for (int k = OfFine; k <= OfThick; k++) if (p.Of[k].Done && d > needed[k] + spare[k]) Lose(p, k); }
        int put0 = 0, begin = ++served; for (int k = 0; k < hands.Length; k++)
        {   // Another one is served first every frame, or whoever is always ready again would keep the others waiting for ever.
            var h = hands[(begin + k) % hands.Length]; if (h is not { State: MeadowGarden.Is.Done }) continue; if (put0 > 0 && (Stopwatch.GetTimestamp() > late || put0 + h.Count > Slice)) break; /* the rest next frame */ if (h.Fault is { } why && why != "old") { h.State = MeadowGarden.Is.Idle; throw new InvalidOperationException(why); }
            if (h.Fault is null && h.Land == (land, from)) { put0 += Math.Max(1, h.Count); Take(h, put); } h.Fault = null; h.State = MeadowGarden.Is.Idle;
        }
        Waiting = 0; int wanted = 0, idle = 0; Array.Clear(coming); foreach (var h in hands) if (h is null or { State: MeadowGarden.Is.Idle }) idle++; else coming[h.Set]++; /* they have a place waiting for them */
        Look(eye, false, idle, ref wanted); if (how.Horizon > 0) Look(eye, true, idle, ref wanted);
        for (int i = 0; i < wanted; i++)
        {
            var (x, z, set, wide) = (want[i].X, want[i].Z, want[i].Set, want[i].Set == OfWide); bool waits = false; var t = wide ? null : Beside(source, x, z, out waits); if (waits) continue; var b = wide ? source.Broad(x, z) : null; if (t is null && b is null) { if (!(wide ? source.BroadComing(x, z) : source.Coming(x, z))) { Waiting--; int at = At(x, z, wide); if (grid[at] is not { } p) { p = grid[at] = New(x, z, wide); Kept++; p.Bare = true; } p.Of[set].Done = true; } continue; }
            if (free[set].Count <= coming[set] && !Spare(set, Gap(x, z, wide ? MeadowBroad.Size : MeadowTile.Size))) continue; coming[set]++;
            for (int k = 0; k < hands.Length; k++) { var h = hands[k] ??= new(); if (h.State != MeadowGarden.Is.Idle) continue; if (t is null) h.Take(b!); else h.Take(t, set, nine); h.Land = (land, source); ThreadPool.UnsafeQueueUserWorkItem(h, false); break; }
        }
    }
    /// <summary>How many yalms before it is needed a set is planted: as many as there is room for, so that it stands there long before anybody riding comes to see it.</summary>
    float Early(int set) { float most = 24; while (most > 8) { float r = needed[set] + most + spare[set]; if (1 + 4 * r / MeadowTile.Size + MathF.PI * r * r / (MeadowTile.Size * MeadowTile.Size) < SlotsOf(set)) break; most -= 4; } return most; }
    readonly MeadowTile?[] nine = new MeadowTile?[9];
    /// <summary>A square and the eight round it, into nine: how high it grows along its rim hangs on what lies behind that. waits: one of the eight is still being made.</summary>
    MeadowTile? Beside(IMeadowSource source, int x, int z, out bool waits) { waits = false; var t = source.Tile(x, z); if (t is null) return null; for (int i = 0; i < 9; i++) { int a = x + i % 3 - 1, b = z + i / 3 - 1; if ((nine[i] = i == 4 ? t : source.Tile(a, b)) is null && source.Coming(a, b)) waits = true; } return t; }
    /// <summary>Goes over all the places in reach and remembers the nearest that lack something.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Look(Vector3 eye, bool wide, int idle, ref int wanted)
    {
        float size = wide ? MeadowBroad.Size : MeadowTile.Size, most = needed[wide ? OfWide : OfBase]; int reach = (int)MathF.Ceiling((most + MathF.Max(0, closer)) / size), ex = (int)MathF.Floor(hub.X / size), ez = (int)MathF.Floor(hub.Z / size); reach = Math.Min(reach, Around / 2 - 1); float lastFine = free[OfFine].Count > coming[OfFine] ? float.MaxValue : (Furthest(OfFine)?.Near ?? 0) - 20, lastThick = free[OfThick].Count > coming[OfThick] ? float.MaxValue : (Furthest(OfThick)?.Near ?? 0) - 20;
        for (int z = ez - reach; z <= ez + reach; z++) for (int x = ex - reach; x <= ex + reach; x++)
            {
                int i = At(x, z, wide); var p = grid[i]; if (p != null && p.X == x && p.Z == z && (wide || p.Bare || p.Near > needed[OfFine])) continue; float d = Gap(x, z, size); if (d > most) continue; if (p != null && (p.X != x || p.Z != z)) { Drop(i); p = null; }
                int set = wide ? OfWide : OfBase; if (p != null) { set = !p.Of[OfFine].Done && d <= needed[OfFine] && d < lastFine ? OfFine : !p.Of[OfThick].Done && d <= needed[OfThick] && d < lastThick ? OfThick : -1; if (set < 0) continue; }
                Waiting++; bool busy = false; foreach (var h in hands) busy |= h is { State: not MeadowGarden.Is.Idle } && h.X == x && h.Z == z && h.Set == OfWide == wide; if (busy || idle == 0) continue; float order = set switch { OfFine => d + 12, OfThick => d + 20, OfWide => 90 + d * .25f, _ => d }; int at = wanted; if (at == idle) { if (order >= want[at - 1].D) continue; at--; } else wanted++; while (at > 0 && want[at - 1].D > order) { want[at] = want[at - 1]; at--; } want[at] = new() { D = order, X = x, Z = z, Set = set };
            }
    }
    int served; /// <summary>The square furthest away that has plants of this set.</summary>
    Patch? Furthest(int set) { Patch? worst = null; foreach (var p in grid) if (p != null && p.Of[set].Slot >= 0 && (worst == null || p.Near > worst.Near)) worst = p; return worst; }
    /// <summary>Takes them from the square furthest away that has some, if that is a good deal further than `d`.</summary>
    bool Spare(int set, float d) { var worst = Furthest(set); if (worst == null || worst.Near <= d + 20) return false; if (set is OfBase or OfWide) Drop(At(worst.X, worst.Z, worst.Wide)); else Lose(worst, set); return true; }
    void Take(MeadowGarden g, Put put)
    {
        int set = g.Set; bool wide = set == OfWide, main = wide || set == OfBase; int i = At(g.X, g.Z, wide); var p = grid[i]; if (main) { if (p != null) { if (p.X == g.X && p.Z == g.Z) return; Drop(i); } } else if (p is null || p.X != g.X || p.Z != g.Z || p.Of[set].Done) return;
        int slot = -1; if (g.Count > 0 && !free[set].TryPop(out slot)) return; if (slot >= 0) try { put(g.Stands.AsSpan(0, g.Count), firsts[set] + slot * MeadowGarden.Room(set)); } catch { free[set].Push(slot); throw; }
        if (main) { var (lo1, hi1) = wide ? (g.Broad!.Low, g.Broad.High) : (g.Tile!.Low, g.Tile.High); p = grid[i] = New(g.X, g.Z, wide); Kept++; p.Low = lo1 - .01f; p.Span = MathF.Max(.01f, hi1 - lo1 + .02f); p.Bare = g.Count == 0; } var q = p!.Of[set]; q.Done = true; if (slot < 0) return; q.Slot = slot; q.Born = now; q.Runs = g.Runs; q.Cells = g.Cells; if (!wide) { if (places == null) places = (MeadowPlace*)NativeMemory.Alloc((nuint)First(OfWide), (nuint)sizeof(MeadowPlace)); q.Places = places + firsts[set] + slot * MeadowGarden.Room(set); g.Places.AsSpan(0, g.Count).CopyTo(new Span<MeadowPlace>(q.Places, g.Count)); }
        if (main) { Vector3 lo = new(1e9f), hi = -lo; foreach (ref var c in g.Cells.AsSpan()) { lo = Vector3.Min(lo, c.Mid - new Vector3(c.R)); hi = Vector3.Max(hi, c.Mid + new Vector3(c.R)); } p.Mid = (lo + hi) / 2; p.R = MathF.Min(Vector3.Distance(lo, hi) / 2, p.Size * .75f + (hi.Y - lo.Y) / 2); }
    }
    public void Dispose() { if (gone) return; gone = true; Clear(); NativeMemory.Free(places); places = null; GC.SuppressFinalize(this); } ~MeadowField() { if (!gone) NativeMemory.Free(places); }
    /// <summary>Plants everything in reach right away, for when there is time to spare.</summary>
    public void Ready(IMeadowSource source, Vector3 eye, float scale, int detail, Put put) { how = How(detail); how = how with { Fine = how.Fine * Small(scale) }; held = false; Stand(eye, 1); long end = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 90; while (true) { Tend(source, eye, scale, put, long.MaxValue); if (Waiting == 0 || Stopwatch.GetTimestamp() > end) break; Thread.Sleep(0); } foreach (var p in grid) if (p != null) foreach (var q in p.Of) q.Born = double.MinValue; anew = true; }

    /// <summary>Works out what to draw. Widens lo-hi by where it will show. scale: pixels a yalm covers at a distance of one.</summary>
    public void Fill(IMeadowSource source, in Lens L, Vector3 eye, float scale, float time, int detail, Put put, ref Vector2 lo, ref Vector2 hi)
    {
        int was = how.Most; how = How(detail); how = how with { Fine = how.Fine * Small(scale) }; if (was != how.Most) anew = true; float dt = time - clock; if (!(dt is > 0 and < .25f)) dt = dt is < 0 or > .25f ? .05f : dt == 0 ? 0 : 1; clock = time; now += dt; Stand(eye, dt); Tend(source, eye, scale, put, Stopwatch.GetTimestamp() + Stopwatch.Frequency / 4000); Table(how.Thins); inSight = 0;
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i] is not { Bare: false } p) continue; if (p.Near > (p.Wide ? how.Horizon : how.Far)) continue; var mid = Place(p, eye) + p.Mid; float d = mid.Length(); if (p.Wide && Away(mid) + p.R < how.Far * .62f) continue; int sees = L.Sees(mid, p.R); if (sees == 0) continue; Vector2 a = new(9), b = new(-9); L.Bound(mid, p.R, ref a, ref b); p.Inside = sees == 2; foreach (var q in p.Of) if (q.Slot >= 0) q.Grown = (float)Math.Clamp((now - q.Born) * 1.1, .02, 1); sorted[inSight] = p; far[inSight++] = d - p.R * .7f; lo = Vector2.Min(lo, a); hi = Vector2.Max(hi, b);
        }
        Array.Sort(far, sorted, 0, inSight); Judge(L, eye, scale, dt); Choose(L, eye, scale);
        Lay();
    }
    /// <summary>What the worst direction came to the last time.</summary>
    public float Weighed { get; private set; }
    // --- How fine: by where one stands, never by where one looks ---
    const int Sectors = 40, Share = 192; readonly float[] weights = new float[Sectors]; float close, aim = 1, weighed = 1, hurry = 20; int weighing; bool anew = true; Vector3 stood;
    /// <summary>
    /// `ease` coarsens everything together where there would be more to draw than the card should have. It hangs on the worst direction one could look in from here, so turning changes nothing at all. A few squares are weighed in every frame, and ease follows so slowly that nobody sees it. Only for a new land or a far jump it may hurry, and another detail counts at once. Until it has followed there is a little more to draw: better that than grass that jumps.
    /// </summary>
    void Judge(in Lens L, Vector3 eye, float scale, float dt)
    {
        if (!(Vector3.DistanceSquared(hub, stood) < 60 * 60)) hurry = 12; stood = hub; hurry = MathF.Max(0, hurry - dt); if (anew) { anew = false; aim = 1; for (int i = 0; i < 3; i++) { weighed = aim; weighing = 0; Weigh(L, eye, scale, grid.Length); } ease = aim; return; }
        Weigh(L, eye, scale, grid.Length / (hurry > 0 || zooming ? Share / 4 : Share) + 1); float go = aim - ease; if (go is > -.004f and < .03f && aim < 1) return; float fast = hurry > 0 ? .12f : .04f; ease += Math.Clamp(go, -MathF.Min(.002f, dt * fast), MathF.Min(.002f, dt * fast * .5f));
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Weigh(in Lens L, Vector3 eye, float scale, int n)
    {
        if (weighing == 0) { Array.Clear(weights); close = 0; weighed = aim; } for (int end = Math.Min(grid.Length, weighing + n); weighing < end; weighing++)
        {
            if (grid[weighing] is not { Bare: false } p || p.Near > (p.Wide ? how.Horizon : how.Far)) continue; var at = Place(p, eye); float most = Full(p); for (int k = 0; k < Sets; k++) if (p.Of[k].Slot >= 0) Weigh(at, scale * how.Fine * weighed, p.Of[k], k, most);
        }
        if (weighing < grid.Length) return; weighing = 0; float side = 1 / MathF.Max(.05f, L.Cx.Length()); int across = Math.Min(Sectors, (int)MathF.Ceiling(MathF.Atan(side) * 2 / MathF.Tau * Sectors) + 1); float worst = 0; for (int i = 0; i < Sectors; i++) { float sum = 0; for (int k = 0; k < across; k++) sum += weights[(i + k) % Sectors]; worst = MathF.Max(worst, sum); }
        worst += close; Weighed = worst; aim = worst <= 0 ? 1 : Math.Clamp(weighed * MathF.Pow(how.Most * (how.Most < 1_000_000 ? 1.02f : .94f) / worst, .8f), .2f, 1);
    }
    /// <summary>How many triangles each piece of a square comes to, were all of it in view, put down for the direction it lies in.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Weigh(Vector3 at, float scale, Part part, int set, float most)
    {
        float end = set == OfWide ? how.Horizon : how.Far; var runs = part.Runs; foreach (ref var c in part.Cells.AsSpan())
        {
            var mid = at + c.Mid; float sum = 0, d = Round(mid), d0 = MathF.Max(.1f, d - c.R), px = scale / d0; if (d0 > end || set == OfWide && d + c.R < how.Far * .62f) continue; ref var far = ref About(px); float keep = (set == OfWide ? WideKeep(px) : MathF.Min(far.Keep, most)) * Shrink; if (set == OfFine && keep <= MeadowGarden.BaseShare || set == OfThick && keep <= 1) continue; int e0 = Step(keep, set); float l0 = far.From, l1 = About(scale / (d + c.R)).To;
            for (int i = c.At; i < c.At + c.N; i++) { ref var r = ref runs[i]; int n = r.Most(e0); if (n == 0) continue; if (set == OfWide) { sum += n * (float)triangles[MeadowShapes.At(r.Shape, 0)]; continue; } bool small = r.Shape >= MeadowShapes.Herb; if (small && px < Specks) continue; int from = small ? l0 >= 1.6f ? 1 : 0 : (int)l0, to = small ? l1 < 1.5f ? 0 : 1 : Math.Min(3, (int)l1); float one = 0; for (int l = from; l <= to; l++) one += triangles[MeadowShapes.At(r.Shape, l)] * (float)(l == from || small ? n : r.Most(Math.Min(e0, Step(MathF.Min(Keep(starts[l]), most) * Shrink, set)))); sum += (d0 < 8 || from == 0) && to > from ? one / (to - from + 1) * 1.1f : one; /* close by, and where the finest level ends, every plant is drawn at one level only */ }
            mid -= seen; float flatly = MathF.Sqrt(mid.X * mid.X + mid.Z * mid.Z); /* a camera behind somebody sees all that is round them */ if (flatly < c.R * 1.2f - closer * 2) close += sum * (closer < -.5f ? .85f : .5f); else weights[(int)((MathF.Atan2(mid.Z, mid.X) / MathF.Tau + 1) * Sectors) % Sectors] += sum;
        }
    }
    static float Full(Patch p) => p.Wide ? 9 : MeadowGarden.BaseShare + (p.Of[OfFine].Done ? 1.2f : 0) + (p.Of[OfThick].Done ? 2.3f : 0);
    /// <summary>A square's low corner, seen from the eye.</summary>
    static Vector3 Place(Patch p, Vector3 eye) => new((float)(p.X * (double)p.Size - eye.X), -eye.Y, (float)(p.Z * (double)p.Size - eye.Z));
    /// <summary>The highest share that may show in a square while its sets are still growing.</summary>
    static float Most(Patch p) => p.Wide ? 9 : MeadowGarden.BaseShare + p.Of[OfFine].Grown * 1.2f + p.Of[OfThick].Grown * 2.3f;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    long Choose(in Lens L, Vector3 eye, float scale)
    {
        Array.Fill(last, -1); Array.Fill(first, -1); Array.Clear(counts); spanned = 0; Triangles = 0; float s = scale * how.Fine * ease; for (int i = 0; i < inSight; i++)
        {
            var p = sorted[i]!; var at = Place(p, eye); float most = Most(p); for (int k = 0; k < Sets; k++) { var q = p.Of[k]; if (q.Slot >= 0 && q.Grown > 0) Piece(L, at, s, q, p.Low, firsts[k] + q.Slot * MeadowGarden.Room(k), k, most, p.Inside); }
        }
        return Triangles;
    }
    static int Step(float keep, int set) => set == OfThick ? keep <= 1 ? -1 : MeadowGarden.Step(keep - 1, set) : MeadowGarden.Step(keep, set);
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Piece(in Lens L, Vector3 at, float scale, Part part, float middle, int slot, int set, float most, bool inside)
    {
        int top = (int)MathF.Min(65535, most * Shrink * 4095 + 1), less = set == OfThick ? 4095 : 0; const float Tall = 1.4f; /* half the height of the tallest, in a thicket, and some room */ float middleW = .6f * L.Cw.Y, edge = Tall * L.Lw, wideX = Tall * L.Cx.Length(), wideY = Tall * L.Cy.Length(), end = set == OfWide ? how.Horizon : how.Far; var runs = part.Runs; var where = part.Places; foreach (ref var c in part.Cells.AsSpan())
        {
            var mid = at + c.Mid; float d = Away(mid), d0 = MathF.Max(.1f, d - c.R), px = scale / d0; if (d0 > end) continue; ref var far = ref About(px); float keep = (set == OfWide ? WideKeep(px) : MathF.Min(far.Keep, most)) * Shrink; if (set == OfFine && keep <= MeadowGarden.BaseShare || set == OfThick && keep <= 1) continue; if (!inside && L.Sees(mid, c.R + .2f) == 0) continue;
            int e0 = Step(keep, set); if (set == OfWide) { if (d + c.R < how.Far * .62f) continue; for (int i = c.At; i < c.At + c.N; i++) { ref var r = ref runs[i]; int n = r.Most(e0); if (n > 0) Span(MeadowShapes.At(r.Shape, 0), slot + r.At, n); } continue; }
            float l0 = far.From, l1 = About(scale / (d + c.R)).To; float off = mid.Length(); bool each = off - c.R < 8 || l0 < 1 && l1 >= 1 /* some of them have the finest level, which costs four times the next: only those shall pay */, both = Round(mid) < off + 2 * c.R; /* whether the distance from the player can matter for any plant here */ for (int i = c.At; i < c.At + c.N; i++)
            {
                ref var r = ref runs[i]; bool small = r.Shape >= MeadowShapes.Herb; if (small && px < Specks) continue; int n = r.Most(e0); if (n == 0) continue; if (each)
                {   // Close by every plant is looked at by itself: only those in view, each at the one level of detail it has.
                    int shape0 = MeadowShapes.At(r.Shape, 0); for (int k = r.At; k < r.At + n; k++)
                    {
                        ref var q = ref where[k]; var v = at + new Vector3(q.X / 2048f, middle + (float)q.Y, q.Z / 2048f); float w = L.W(v) + middleW; if (w < -edge) continue; float sx = Vector3.Dot(v, L.Cx) + L.Tx, sy = Vector3.Dot(v, L.Cy) + L.Ty; w += .35f; if (MathF.Abs(sx) > w + wideX || sy > w + wideY || sy < -w - wideY * 1.6f) continue;
                        float away = scale / (both ? Away(v) : MathF.Max(.1f, v.Length())); ref var h = ref About(away); if (q.Rank + less >= MathF.Min(h.Keep * (Shrink * 4095), top) || small && away < Specks) continue; int from = small ? h.From < 1.6f ? 0 : 1 : (int)h.From, to = small ? h.To < 1.6f ? 0 : 1 : (int)MathF.Min(3, h.To); for (int j = from; j <= to; j++) Span(shape0 + j, slot + k, 1);
                    }
                    continue;
                }
                { int from = small ? l0 >= 1.6f ? 1 : 0 : (int)l0, to = small ? l1 < 1.5f ? 0 : 1 : Math.Min(3, (int)l1); for (int l = from; l <= to; l++) { int m = l == from || small ? n : r.Most(Math.Min(e0, Step(MathF.Min(Keep(starts[l]), most) * Shrink, set))); if (m == 0) break; Span(MeadowShapes.At(r.Shape, l), slot + r.At, m); } }
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void Span(int k, int at, int n)
    {
        int each = triangles[k]; if (each == 0) return; counts[k] += n; Triangles += each * (long)n; int was = last[k]; if (was >= 0 && spans[was].At + spans[was].N == at) { spans[was].N += n; return; }
        if (spanned == spans.Length) { Array.Resize(ref spans, spanned * 2); Array.Resize(ref chain, spanned * 2); } spans[spanned] = (at, n); chain[spanned] = -1; if (was >= 0) chain[was] = spanned; else first[k] = spanned; last[k] = spanned++;
    }
    void Lay() { int at = CallCount = 0; for (int k = 0; k < Buckets; k++) if (counts[k] > 0) { Calls[CallCount++] = new() { Piece = k, At = at, N = counts[k] }; at += counts[k]; } Total = at; }
    /// <summary>Writes the numbers of all the plants to draw, call after call, the nearest first. Total of them.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Write(uint* to)
    {
        var eight = Vector256.Create(0u, 1, 2, 3, 4, 5, 6, 7); var on = Vector256.Create(8u); for (int i = 0; i < CallCount; i++) for (int s = first[Calls[i].Piece]; s >= 0; s = chain[s]) { var (at, n) = spans[s]; uint v = (uint)at; int k = 0; if (n >= 16) { var q = Vector256.Create(v) + eight; for (; k <= n - 8; k += 8) { q.Store(to + k); q += on; } } for (; k < n; k++) to[k] = v + (uint)k; to += n; }
    }
    /// <summary>What the shader has to know of each place, three rows of four numbers each: where its square is, seen from the eye, and how high it reaches; where it is in the world, how far it has grown, how many of its plants may show; which of the spots count there (filled in by whoever knows them).</summary>
    public void Notes(Span<Vector4> to, Vector3 eye, ReadOnlySpan<MeadowSpot> spots, Span<Vector4> lists, int listsAt, out int listed)
    {
        listed = 0; for (int i = 0; i < inSight; i++)
        {
            var p = sorted[i]!; var at = Place(p, eye); float size = p.Size; int from = listed; for (int k = 0; k < spots.Length && listed < lists.Length; k++) { ref readonly var s = ref spots[k]; float dx = Gap(s.At.X, at.X, size), dz = Gap(s.At.Z, at.Z, size); if (dx * dx + dz * dz < s.Reach * s.Reach) lists[listed++] = new(k, 0, 0, 0); }
            var a = new Vector4(at.X, p.Low - eye.Y, at.Z, p.Span); var c = new Vector4(listsAt + from, listed - from, 0, 0); float wx = p.X * size % 4096, wz = p.Z * size % 4096, most = Most(p), up = Soft(p.Of[p.Wide ? OfWide : OfBase].Grown); for (int k = 0; k < Sets; k++) { var q = p.Of[k]; if (q.Slot < 0) continue; int n = (firstSlots[k] + q.Slot) * 3; to[n] = a; to[n + 1] = new(wx, wz, k is OfFine or OfThick ? up * Math.Min(1, q.Grown * 1.5f) : up, most); to[n + 2] = c; }
        }
        static float Soft(float x) => x * x * (3 - 2 * x);
    }
}
