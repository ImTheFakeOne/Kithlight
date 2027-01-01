using System.Collections.Concurrent; using System.Diagnostics; using System.Numerics;
namespace Kithlight.Core;

/// <summary>
/// FFXIV's own ground as MeadowTiles and MeadowBroads, read from the player's own files on a thread of its own, one square at a time: first the tiles round the player, then everything else, the nearest first. Once anybody has asked for a wide square, all of the zone's are made, asked for or not.
/// Asking costs a look into a table and nothing else. Anything odd in a file means no meadow there; the reason stands in Trouble. The memory it works with is kept from zone to zone (MeadowDesk), so that it hardly ever makes .NET collect.
/// </summary>
public sealed class MeadowMap(IGameFiles files, int most = MeadowMap.Most) : IMeadowSource, IDisposable
{
    /// <summary>At most this many tiles are kept, 11 KB each, and this many wide squares. Those nobody has asked for the longest go first.</summary>
    public const int Most = 700, MostBroad = 1200;
    /// <summary>Tiles up to so many yalms from the player come before any wide square.</summary>
    const int Close = 128;
    sealed class Kept<T> { public T? Square; public long Asked; }
    /// <summary>Squares of one size: those that are made, and those somebody waits for.</summary>
    sealed class Pile<T> where T : class
    {
        public readonly ConcurrentDictionary<(int X, int Z), Kept<T>> Made = new(); public readonly ConcurrentDictionary<(int X, int Z), long> Wanted = new(); public volatile int Count;
        public void Put((int, int) k, T? t, int most) { if (Made.TryAdd(k, new() { Square = t, Asked = Wanted.GetValueOrDefault(k) })) Count++; Wanted.TryRemove(k, out _); if (Count > most) Thin(Math.Max(1, most / 10)); }
        void Thin(int n) { var old = new List<(long Asked, (int, int) K)>(Count); foreach (var (k, v) in Made) old.Add((v.Asked, k)); old.Sort(static (a, b) => a.Asked.CompareTo(b.Asked)); for (int i = 0; i < n && i < old.Count; i++) if (Made.TryRemove(old[i].K, out _)) Count--; }
    }
    /// <summary>All that belongs to one stay in a zone. A change of zone puts a new one in its place, and whatever the worker still does for the old one falls away with it.</summary>
    sealed class Stay(uint territory) { public readonly uint Territory = territory; public readonly Pile<MeadowTile> Tiles = new(); public readonly Pile<MeadowBroad> Broads = new(); public volatile bool Gone, Opened, All; public volatile MeadowLand? Land; /* the worker's own: wide squares still to be made */ public readonly HashSet<(int X, int Z)> Rest = new(); public bool Listed; }
    readonly AutoResetEvent ring = new(false); volatile Stay stay = new(0); volatile Thread? worker; volatile bool over; long clock, sumX, sumZ; int asks; volatile string? trouble; readonly MeadowDesk desk = new();
    /// <summary>Where the player is, if somebody says so. Otherwise it is taken to be the middle of what is asked for.</summary>
    public Vector3? Near { get => near; set { near = value; } } Vector3? near; (int X, int Z) middle;
    /// <summary>The last thing that went wrong, for the log. A zone without ground is not trouble.</summary>
    public string? Trouble => trouble;
    /// <summary>Nothing left to do for what was asked so far.</summary>
    public bool Idle { get { var s = stay; return s.Territory == 0 || s.Opened && s.Tiles.Wanted.IsEmpty && s.Broads.Wanted.IsEmpty && (!s.All || s.Listed && s.Rest.Count == 0); } } public int Count => stay.Tiles.Count; public int BroadCount => stay.Broads.Count;
    /// <summary>How long opening the zone, the last tile and the last wide square took, in milliseconds.</summary>
    public double OpenTook { get; private set; } public double TileTook { get; private set; } public double BroadTook { get; private set; }
    public MeadowLand? Land => stay.Land;

    public uint Territory { get => stay.Territory; set { var was = stay; if (was.Territory == value) return; stay = new(value); was.Gone = true; if (value != 0) Wake(); } }
    public MeadowTile? Tile(int x, int z)
    {
        var s = stay; if (s.Territory == 0 || over) return null; long now = ++clock; sumX += x; sumZ += z; int n = ++asks; if (n >= 64) { middle = ((int)(sumX / n * 32 + 16), (int)(sumZ / n * 32 + 16)); sumX = sumZ = 0; asks = 0; } /* FFXIV's drawing thread and its main thread may both be here: a count that somebody else has just set back must not be divided by */
        Here(); return Ask(s, s.Tiles, x, z, now, false);
    }
    public MeadowBroad? Broad(int x, int z) { var s = stay; if (s.Territory == 0 || over) return null; Here(); s.All = true; return Ask(s, s.Broads, x, z, ++clock, true); }
    void Here() { if (near is { } n && MathF.Abs(n.X) < 1e6f && MathF.Abs(n.Z) < 1e6f) middle = ((int)n.X, (int)n.Z); }
    T? Ask<T>(Stay s, Pile<T> p, int x, int z, long now, bool broad) where T : class
    {
        if (p.Made.TryGetValue((x, z), out var k)) { k.Asked = now; return k.Square; } if (s.Opened && !(s.Land is { } l && (broad ? l.HasBroad(x, z) : l.Has(x, z)))) return null;
        if (p.Wanted.TryAdd((x, z), now)) Wake(); else if (p.Wanted.TryGetValue((x, z), out long was)) p.Wanted.TryUpdate((x, z), now, was); /* rung for every new one, and never put back in silence: the worker may be done with it just now */ return null;
    }
    public bool Coming(int x, int z) { var s = stay; if (s.Territory == 0 || over) return false; if (s.Tiles.Made.TryGetValue((x, z), out var k)) return k.Square is not null; return !s.Opened || s.Land is { } l && l.Has(x, z); }
    public bool BroadComing(int x, int z) { var s = stay; if (s.Territory == 0 || over) return false; if (s.Broads.Made.TryGetValue((x, z), out var k)) return k.Square is not null; return !s.Opened || s.Land is { } l && l.HasBroad(x, z); }
    public bool? Known { get { var s = stay; return s.Territory == 0 || over ? false : !s.Opened ? null : s.Land is not null; } }
    void Wake() { if (over) return; if (worker is null) lock (ring) if (worker is null && !over) { var w = new Thread(Work) { IsBackground = true, Name = "Kithlight meadow", Priority = ThreadPriority.BelowNormal }; w.Start(); worker = w; } ring.Set(); /* only ever one worker: the desk belongs to it */ }

    void Work()
    {
        while (!over)
        {
            var s = stay; bool busy = false;
            try { busy = Step(s); } catch (Exception e) { trouble = e.GetType().Name + ": " + e.Message; if (!s.Opened) s.Opened = true; busy = true; Thread.Sleep(1); }
            if (!busy && !over && ReferenceEquals(s, stay)) ring.WaitOne();
        }
    }
    bool Step(Stay s)
    {
        if (s.Territory == 0 || s.Gone) return false;
        if (!s.Opened) { long t = Stopwatch.GetTimestamp(); try { if (files.Zone(s.Territory) is { Length: > 0 } root) s.Land = MeadowLand.Open(files, root, () => s.Gone || over, desk); } finally { s.Opened = true; OpenTook = Stopwatch.GetElapsedTime(t).TotalMilliseconds; } return true; }
        if (s.Land is not { } land) { if (s.Tiles.Wanted.IsEmpty && s.Broads.Wanted.IsEmpty) return false; s.Tiles.Wanted.Clear(); s.Broads.Wanted.Clear(); return true; }
        if (s.All && !s.Listed) { land.Broads(MostBroad * 3 / 4, s.Rest); s.Listed = true; }
        var (mx, mz) = middle; long t0 = Stopwatch.GetTimestamp(); bool tile = Nearest(s.Tiles.Wanted, MeadowTile.Size, mx, mz, land, out var a, out float da), broad = Left(s, land, mx, mz, out var b, out float db);
        // Close to the player tiles come first. Further out a wide square goes before the tiles in it, because it shows all of that land at once.
        if (tile && (da <= Close || !broad || da < db))
        {
            MeadowTile? made = null; if (s.Tiles.Made.ContainsKey(a)) { s.Tiles.Wanted.TryRemove(a, out _); return true; }
            try { made = land.Make(a.X, a.Z); } finally { if (!s.Gone) s.Tiles.Put(a, made, most); TileTook = Stopwatch.GetElapsedTime(t0).TotalMilliseconds; } return true;
        }
        if (broad)
        {
            MeadowBroad? made = null; try { made = land.MakeBroad(b.X, b.Z); } finally { if (!s.Gone) s.Broads.Put(b, made, MostBroad); s.Rest.Remove(b); BroadTook = Stopwatch.GetElapsedTime(t0).TotalMilliseconds; } return true;
        }
        return !s.Tiles.Wanted.IsEmpty || !s.Broads.Wanted.IsEmpty; /* one may have been asked for just now */
    }
    static float Gap(int at, int i, float size) => MathF.Max(0, MathF.Max(i * size - at, at - (i + 1) * size));
    /// <summary>The wanted square nearest to the player, by its nearest edge and then by its middle. What was asked for long ago and not since is behind the player.</summary>
    static bool Nearest(ConcurrentDictionary<(int X, int Z), long> wanted, float size, int mx, int mz, MeadowLand land, out (int X, int Z) best, out float least)
    {
        best = default; least = float.MaxValue; if (wanted.IsEmpty) return false; long newest = 0; float order = float.MaxValue; foreach (var (_, at) in wanted) newest = Math.Max(newest, at);
        foreach (var (k, at) in wanted) { if (newest - at > 20000 || !land.Has(k.X, k.Z)) { wanted.TryRemove(k, out _); continue; } float d = Order(k, size, mx, mz); if (d < order || d == order && k.CompareTo(best) < 0) (order, best, least) = (d, k, Away(k, size, mx, mz)); } return order < float.MaxValue;
    }
    static float Away((int X, int Z) k, float size, int mx, int mz) { float x = Gap(mx, k.X, size), z = Gap(mz, k.Z, size); return MathF.Sqrt(x * x + z * z); }
    static float Order((int X, int Z) k, float size, int mx, int mz) { float x = (k.X + .5f) * size - mx, z = (k.Z + .5f) * size - mz; return MathF.Sqrt(x * x + z * z); }
    /// <summary>Of the wide squares still to be made the nearest. One whose plates are in memory already is taken a little before its turn: that saves reading them again.</summary>
    static bool Left(Stay s, MeadowLand land, int mx, int mz, out (int X, int Z) best, out float least)
    {
        foreach (var (k, _) in s.Broads.Wanted) { if (land.HasBroad(k.X, k.Z) && !s.Broads.Made.ContainsKey(k)) s.Rest.Add(k); s.Broads.Wanted.TryRemove(k, out _); }
        best = default; float order = float.MaxValue; foreach (var k in s.Rest) { float d = Order(k, MeadowBroad.Size, mx, mz); if (d > order) continue; d += 30 * land.Missing(k.X, k.Z); if (d < order || d == order && k.CompareTo(best) < 0) (order, best) = (d, k); } least = Away(best, MeadowBroad.Size, mx, mz); return s.Rest.Count > 0;
    }
    public void Dispose() { lock (ring) { if (over) return; over = true; } stay.Gone = true; ring.Set(); if (worker?.Join(3000) ?? true) (files as IDisposable)?.Dispose(); }
}
