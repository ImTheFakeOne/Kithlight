using System.Collections.Concurrent; using System.Numerics;
namespace Kithlight.Core;

/// <summary>
/// FFXIV's own ground as MeadowTiles, read from the player's own files on a thread of its own, one tile at a time, the nearest first.
/// Asking costs a look into a table and nothing else. Anything odd in a file means no meadow there; the reason stands in Trouble.
/// </summary>
public sealed class MeadowMap(IGameFiles files, int most = MeadowMap.Most) : IMeadowSource, IDisposable
{
    /// <summary>At most this many tiles are kept. Those nobody has asked for the longest go first.</summary>
    public const int Most = 700;
    sealed class Kept { public MeadowTile? Tile; public long Asked; }
    /// <summary>All that belongs to one stay in a zone. A change of zone puts a new one in its place, and whatever the worker still does for the old one falls away with it.</summary>
    sealed class Stay(uint territory) { public readonly uint Territory = territory; public readonly ConcurrentDictionary<(int X, int Z), Kept> Tiles = new(); public readonly ConcurrentDictionary<(int X, int Z), long> Wanted = new(); public volatile bool Gone, Opened; public volatile MeadowLand? Land; }
    readonly AutoResetEvent ring = new(false); volatile Stay stay = new(0); Thread? worker; volatile bool over; long clock, sumX, sumZ; int asks; volatile string? trouble;
    /// <summary>Where the player is, if somebody says so. Otherwise it is taken to be the middle of what is asked for.</summary>
    public Vector3? Near { get => near; set { near = value; } } Vector3? near; (int X, int Z) middle;
    /// <summary>The last thing that went wrong, for the log. A zone without ground is not trouble.</summary>
    public string? Trouble => trouble;
    /// <summary>Nothing left to do for what was asked so far.</summary>
    public bool Idle { get { var s = stay; return s.Territory == 0 || s.Opened && s.Wanted.IsEmpty; } } public int Count => stay.Tiles.Count;
    /// <summary>How long opening the zone and the last tile took, in milliseconds.</summary>
    public double OpenTook { get; private set; } public double TileTook { get; private set; }
    public MeadowLand? Land => stay.Land;

    public uint Territory { get => stay.Territory; set { var was = stay; if (was.Territory == value) return; stay = new(value); was.Gone = true; if (value != 0) Wake(); } }
    public MeadowTile? Tile(int x, int z)
    {
        var s = stay; if (s.Territory == 0 || over) return null; long now = ++clock; sumX += x; sumZ += z; if (++asks >= 64) { middle = ((int)(sumX / asks), (int)(sumZ / asks)); sumX = sumZ = 0; asks = 0; }
        if (near is { } n) middle = ((int)MathF.Floor(n.X / 32), (int)MathF.Floor(n.Z / 32)); if (s.Tiles.TryGetValue((x, z), out var k)) { k.Asked = now; return k.Tile; } if (s.Opened && (s.Land is not { } l || !l.Has(x, z))) return null;
        if (s.Wanted.TryAdd((x, z), now)) Wake(); else if (s.Wanted.TryGetValue((x, z), out long was)) s.Wanted.TryUpdate((x, z), now, was); /* rung for every new one, and never put back in silence: the worker may be done with it just now */ return null;
    }
    public bool Coming(int x, int z) { var s = stay; if (s.Territory == 0 || over) return false; if (s.Tiles.TryGetValue((x, z), out var k)) return k.Tile is not null; return !s.Opened || s.Land is { } l && l.Has(x, z); }
    public bool? Known { get { var s = stay; return s.Territory == 0 || over ? false : !s.Opened ? null : s.Land is not null; } }
    void Wake() { if (over) return; if (worker is null) { worker = new(Work) { IsBackground = true, Name = "Kithlight meadow", Priority = ThreadPriority.BelowNormal }; worker.Start(); } ring.Set(); }

    void Work()
    {
        while (!over)
        {
            var s = stay; bool busy = false;
            try { busy = Step(s); } catch (Exception e) { trouble = e.GetType().Name + ": " + e.Message; if (!s.Opened) s.Opened = true; busy = !s.Wanted.IsEmpty; }
            if (!busy && !over && ReferenceEquals(s, stay)) ring.WaitOne();
        }
    }
    bool Step(Stay s)
    {
        if (s.Territory == 0 || s.Gone) return false;
        if (!s.Opened) { long t = System.Diagnostics.Stopwatch.GetTimestamp(); try { if (files.Zone(s.Territory) is { Length: > 0 } root) s.Land = MeadowLand.Open(files, root, () => s.Gone || over); } finally { s.Opened = true; OpenTook = System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds; } return true; }
        if (s.Wanted.IsEmpty) return false; var land = s.Land; var (mx, mz) = middle; (int X, int Z) best = default; long least = long.MaxValue, newest = 0; foreach (var (k, at) in s.Wanted) newest = Math.Max(newest, at);
        foreach (var (k, at) in s.Wanted)
        {
            // What was asked for long ago and not since is behind the player.
            if (land is null || !land.Has(k.X, k.Z) || newest - at > 20000) { s.Wanted.TryRemove(k, out _); continue; } long dx = k.X - mx, dz = k.Z - mz, d = dx * dx + dz * dz; if (d < least || d == least && (k.X, k.Z).CompareTo(best) < 0) (least, best) = (d, k);
        }
        if (least == long.MaxValue) return !s.Wanted.IsEmpty; /* one may have been asked for just now */ if (s.Tiles.ContainsKey(best)) { s.Wanted.TryRemove(best, out _); return true; } MeadowTile? tile = null; long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
        try { tile = land!.Make(best.X, best.Z); } finally { if (!s.Gone) { s.Tiles[best] = new() { Tile = tile, Asked = s.Wanted.GetValueOrDefault(best) }; s.Wanted.TryRemove(best, out _); } TileTook = System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds; }
        if (s.Tiles.Count > most) foreach (var (k, _) in s.Tiles.OrderBy(q => q.Value.Asked).Take(Math.Max(1, most / 10)).ToArray()) s.Tiles.TryRemove(k, out _); return true;
    }
    public void Dispose() { if (over) return; over = true; stay.Gone = true; ring.Set(); worker?.Join(3000); }
}
