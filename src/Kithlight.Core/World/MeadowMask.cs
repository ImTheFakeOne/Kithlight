using System.Collections.Concurrent; using System.Numerics;
namespace Kithlight.Core;

/// <summary>Where nothing may stand in one square, because something lies there that the files don't tell of. Open has MeadowTile.Side x Side points, as Cover has: 255 free, 0 bare. Never changed: when more is known there is a new one.</summary>
public sealed class MeadowBare { public required int X { get; init; } public required int Z { get; init; } public required byte[] Open { get; init; } }
/// <summary>
/// What only the live game knows. For whoever plants: cover at a point is the smaller of MeadowTile.Cover and Open.
/// Remember which one a square was planted with. When Of gives another (compare by reference), plant that square again. May be asked from any thread, and costs a look into a table.
/// </summary>
public interface IMeadowMask
{
    /// <summary>Null: nothing in the way, or not looked at yet.</summary>
    MeadowBare? Of(int x, int z);
}
/// <summary>A ray straight down, as far as `down`. False: it met nothing.</summary>
public delegate bool LookDown(Vector3 from, float down, out Vector3 hit);

/// <summary>
/// The files know terrain and what was built on it. What the server puts there, event stalls and the like, only a ray can find. So close round the player the ground is asked, every other yalm, a few rays a frame, each square once.
/// Squares pass out masked already, so a painter that knows nothing of masks is right wherever the look came before the planting.
/// </summary>
public sealed class MeadowGround(IMeadowSource from) : IMeadowSource, IMeadowMask
{
    /// <summary>Only squares this near are asked. A ray starts Above the terrain, and what lies higher than Over on it is in the way.</summary>
    public const float Reach = 20, Above = 3, Over = .35f; const int S = MeadowTile.Side, Most = 300;
    readonly ConcurrentDictionary<(int X, int Z), MeadowTile> seen = new(); readonly ConcurrentDictionary<(int X, int Z), MeadowBare> bare = new(); readonly ConcurrentDictionary<(int X, int Z), (MeadowTile Of, MeadowBare By, MeadowTile Made)> masked = new();
    readonly Dictionary<(int X, int Z), double> again = new(); uint land; MeadowTile? job; int at, met, asked; byte[] open = []; bool way;
    /// <summary>For the log and tests.</summary>
    public int Looked => again.Values.Count(v => v == double.MaxValue); public int Found => bare.Count; public long Rays { get; private set; }
    public uint Territory { get => from.Territory; set { from.Territory = value; if (land == value) return; land = value; seen.Clear(); bare.Clear(); masked.Clear(); again.Clear(); job = null; } }
    public bool Coming(int x, int z) => from.Coming(x, z); public MeadowBare? Of(int x, int z) => bare.GetValueOrDefault((x, z));
    public MeadowTile? Tile(int x, int z)
    {
        if (from.Tile(x, z) is not { } t) return null; seen[(x, z)] = t; if (Of(x, z) is not { } b) return t; if (masked.TryGetValue((x, z), out var m) && m.Of == t && m.By == b) return m.Made; var cover = new byte[t.Cover.Length]; for (int i = 0; i < cover.Length; i++) cover[i] = Math.Min(t.Cover[i], b.Open[i]);
        int On(float v, int k) => Math.Clamp((int)MathF.Round(v - k * MeadowTile.Size), 0, S - 1); var made = new MeadowTile { X = t.X, Z = t.Z, Low = t.Low, High = t.High, Ground = t.Ground, Cover = cover, Tint = t.Tint, Kind = t.Kind, Plants = Array.FindAll(t.Plants, p => b.Open[On(p.At.Z, z) * S + On(p.At.X, x)] > 0) }; masked[(x, z)] = (t, b, made); return made;
    }
    static float Gap(float a, int k) { float lo = k * MeadowTile.Size; return a < lo ? lo - a : MathF.Max(0, a - lo - MeadowTile.Size); }
    static float Far(Vector3 you, (int X, int Z) k) { float dx = Gap(you.X, k.X), dz = Gap(you.Z, k.Z); return MathF.Sqrt(dx * dx + dz * dz); }
    /// <summary>Goes on looking, with at most `rays` rays. The game's thread, once a frame.</summary>
    public void Look(Vector3 you, double clock, int rays, LookDown down)
    {
        while (rays > 0)
        {
            if (job is null)
            {
                if (seen.Count > Most) foreach (var (k, _) in seen) if (Far(you, k) > 300) { seen.TryRemove(k, out _); masked.TryRemove(k, out _); bare.TryRemove(k, out _); again.Remove(k); } float by = Reach; foreach (var (k, q) in seen) if (again.GetValueOrDefault(k) <= clock && Far(you, k) is var d && d < by) (by, job) = (d, q);
                if (job is null) return; at = met = asked = 0; way = false; open = new byte[S * S]; Array.Fill(open, (byte)255);
            }
            var t = job; while (at < S * S && !(t.Cover[at] > 0 && float.IsFinite(t.Ground[at]))) Step(); if (at >= S * S) { Finish(t, clock); job = null; continue; }
            float y = t.Ground[at]; int x = at % S, z = at / S; Step(); rays--; Rays++; asked++; if (!down(new(t.X * MeadowTile.Size + x, y + Above, t.Z * MeadowTile.Size + z), Above + 1.5f, out var hit)) continue; met++; if (hit.Y - y <= Over) continue;
            way = true; for (int b = Math.Max(0, z - 1); b <= Math.Min(S - 1, z + 1); b++) for (int a = Math.Max(0, x - 1); a <= Math.Min(S - 1, x + 1); a++) open[b * S + a] = 0;
        }
    }
    void Step() => at += at % S == S - 1 ? S + 1 : 2;
    void Finish(MeadowTile t, double clock)
    {
        // Mostly nothing met: FFXIV hasn't loaded this place yet.
        var k = (t.X, t.Z); if (met < asked / 2) { again[k] = clock + 5; return; } again[k] = double.MaxValue; if (way) bare[k] = new() { X = t.X, Z = t.Z, Open = open };
    }
}
