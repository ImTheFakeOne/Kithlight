using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Render;
namespace Kithlight.Game;

/// <summary>The country itself, as only Keepers see it: thickets on the real ground, who hides in them, the area you are in, and what the aetheryte beside you offers.
/// Where thickets stand comes from Thickets and is the same for everybody. Who jumps out comes from your own steps, and is yours alone.</summary>
public sealed class Wilds
{
    /// <summary>Rays thickets may use in one frame, on top of those of wild kith.</summary>
    public const int RaysPerFrame = 6;
    /// <summary>The ground is looked at from this far off, so that it is known before anybody can see it. A site is only given up for want of ground from nearer than Sure: further off, FFXIV may not have loaded it yet.
    /// What was settled from further than Near may have missed a wall that wasn't there yet: it is shown, and asked once more from the same points when you come near. What counts for everybody is what the ground says from near by.</summary>
    const float Ahead = ThicketPainter.SeenMost + 14, Near = 112, Sure = 60; const float Beat = .95f;
    readonly KithGame g; readonly Stage stage; readonly Random luck; IGameHost Host => g.Host; double Clock => g.Clock;
    public Wilds(KithGame g, int? seed = null) { this.g = g; stage = g.Stage; luck = seed is { } s ? new Random(s + 5) : new Random(); steps = new(luck.NextDouble); stage.Painters[2] = Paint; }
    static float Flat(Vector3 a, float x, float z) => MathF.Sqrt((a.X - x) * (a.X - x) + (a.Z - z) * (a.Z - z));

    // --- What others may want to know ---
    /// <summary>The area you are in, or null in a city or a land without any.</summary>
    public Area? Here { get; private set; }
    /// <summary>You have come into another area. True the first time ever.</summary>
    public event Action<Area, bool>? Entered;
    /// <summary>You have stepped into a thicket: its id.</summary>
    public event Action<string>? SteppedIn;
    /// <summary>The thicket you stand in.</summary>
    public Thicket? Inside { get; private set; }
    /// <summary>Somebody is about to jump out.</summary>
    public bool Stirring => coming is not null;
    /// <summary>By the aetheryte of a city: rest, shop and den. Any other aetheryte is a checkpoint, for resting only.</summary>
    public bool Hub => g.Resting && Host.City; public bool Checkpoint => g.Resting && !Host.City;
    /// <summary>What players read for an area, in the language FFXIV runs in where it is known.</summary>
    public string NameOf(Area a) { foreach (var p in Host.Places) if (p.Name != "" && Journey.Plain(p.Key) == Journey.Plain(a.Key)) return p.Name; return a.Key; }
    /// <summary>Thickets standing near you.</summary>
    public IEnumerable<Thicket> Standing => patches.Values.Where(p => p.State == Is.Standing).Select(p => p.T);
    /// <summary>For tests: sites decided so far, and why some were turned down (no floor, steep or uneven, broken or walled, water, and by the files: not enough ground that grows anything).</summary>
    public int Decided { get; private set; } public readonly int[] Refused = new int[5]; public int Rays { get; private set; } public int WorstRays { get; private set; }

    // --- The ground under them ---
    enum Is { Unknown, Standing, No }
    readonly record struct Blade(Vector3 At, float Tall, float Phase, int Tone, int Cell);
    sealed class Patch { public required ThicketSite Site; /* where it really stands, which may be some yalms from where it was laid out */ public required Thicket T; /* the land below it out of FFXIV's files, where they tell */ public MeadowPatch? Land; public Is State; public float[] Ground = []; public int Side; public float Show, Stir, Floor; public Vector3 At; public double Next; public int Misses, Waits; public float WaitedFrom; public bool Far, Again; public Blade[]? Blades; public readonly bool[] Seen = new bool[5]; public readonly double[] Looked = [-9, -9, -9, -9, -9]; }
    readonly Dictionary<string, Patch> patches = new(); readonly List<ThicketSite> around = new(); readonly List<Patch> near = new(); double nextLook; float side(Patch p) => p.T.Radius * 2 / (p.Side - 1);
    public void Clear() { patches.Clear(); near.Clear(); low.Clear(); job = null; Here = null; Inside = null; coming = null; nextLook = 0; nextArea = 0; steps.Rest(); known = false; }
    Patch Of(ThicketSite s) { if (!patches.TryGetValue(s.Thicket.Id, out var p)) patches[s.Thicket.Id] = p = new Patch { Site = s, T = s.Thicket, Side = s.Thicket.Radius < 8 ? 9 : 11 }; return p; }
    void LookRound()
    {
        var you = Host.PlayerPos; Thickets.Near(g.Zone!.Territory, you.X, you.Z, Ahead, around); near.Clear(); foreach (var s in around) near.Add(Of(s)); near.Sort((a, b) => Flat(you, a.T.X, a.T.Z).CompareTo(Flat(you, b.T.X, b.T.Z)));
    }

    // FFXIV's own files come first: they know paving, roads, rock, lamps and water, and they are the same for everybody, from any distance. Rays are only for lands they say nothing of.
    /// <summary>The sites the files have settled, and those left to rays. For tests and the log.</summary>
    public int ByFiles { get; private set; }
    /// <summary>Settles a site by the files. False if somebody has to look for themselves.</summary>
    bool Read(Patch p)
    {
        if (Host.Meadow is not { } from || g.Zone is not { } zone) return false; if (from.Territory != zone.Territory) from.Territory = zone.Territory; switch (Thickets.Settle(from, p.Site, out var at, out bool barren))
        {
            case Thickets.Ground.Silent: return false; case Thickets.Ground.Wait: p.Next = Clock + .3; return true; case Thickets.Ground.No: ByFiles++; Refused[4]++; Settle(p, Is.No); return true;
        }
        p.T = at; p.Land = MeadowPatch.Under(from, at, barren); p.Ground = p.Land.Heights(at, out p.Side); int mid = p.Side * p.Side / 2; for (int i = 0; i <= mid; i++) if (float.IsFinite(p.Floor = p.Ground[mid - i]) || float.IsFinite(p.Floor = p.Ground[mid + i])) break; ByFiles++; Settle(p, Is.Standing); p.Far = false; return true;
    }

    // One site at a time, a few rays each frame, always from the same points: the middle from high above, then outwards, each spot from what its neighbour nearer the middle has shown to be floor.
    // Nothing here may depend on where you are, or two Keepers would see different thickets.
    Patch? job; int step, layer, fault; float top, mid; float[] heights = []; static readonly System.Collections.Concurrent.ConcurrentDictionary<int, (int I, int From, float D)[]> orders = new();
    static (int I, int From, float D)[] Order(int side)
    {
        if (orders.TryGetValue(side, out var o)) return o; int c = side / 2; float D(int i) { float x = i % side - c, z = i / side - c; return MathF.Sqrt(x * x + z * z); }
        return orders[side] = Enumerable.Range(0, side * side).Where(i => D(i) > 0 && D(i) <= c + 1.3f).OrderBy(D).ThenBy(i => i).Select(i => { int x = i % side, z = i / side; int best = c * side + c; float by = 99; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int nx = x + dx, nz = z + dz; if (nx < 0 || nz < 0 || nx >= side || nz >= side) continue; int n = nz * side + nx; float off = D(n) + .1f * (Math.Abs(dx) + Math.Abs(dz)); if (n != i && D(n) < D(i) - .01f && off < by) { by = off; best = n; } } return (i, best, D(i) / c); }).ToArray();
    }
    Patch? Next()
    {
        var you = Host.PlayerPos; foreach (var p in near) { if (p is { Far: true, State: Is.Standing } && p.Next <= Clock && Flat(you, p.T.X, p.T.Z) < Near) { p.Again = true; return p; } if (First(p) is { } first) return first; } return null;
    }
    /// <summary>What has to be decided before this one can be, all the way down: a spare may only be judged once every better place near it has been. Otherwise it would matter which way you came from.</summary>
    Patch? First(Patch p)
    {
        if (p.State != Is.Unknown) return null; float d = Flat(Host.PlayerPos, p.T.X, p.T.Z); if (p.Next > Clock && !(p.Waits > 1 && d < p.WaitedFrom - 25)) return null; bool wait = false; Patch? before = null;
        foreach (var b in p.Site.Before) { var q = Of(b); if (q.State == Is.Standing) { Settle(p, Is.No); return null; } if (q.State == Is.Unknown) { wait = true; before ??= First(q); } }
        return wait ? before : p;
    }
    /// <summary>For /kith thickets and the log: how many stand, why others don't, and the nearest few with how far above or below you they are.</summary>
    public IEnumerable<string> Report()
    {
        var you = Host.PlayerPos; int up = patches.Values.Count(p => p.State == Is.Standing); yield return $"Zone {g.Zone?.Territory ?? 0}, area {(Here is { } h ? $"{NameOf(h)} ({h.Key})" : "none")}. Thickets looked at {Decided}: {up} stand, refused {Refused[0]} for no floor, {Refused[1]} steep, {Refused[2]} broken or walled, {Refused[3]} water or level floor, {Refused[4]} too little grass. {ByFiles} settled by the files.";
        foreach (var p in patches.Values.Where(p => p.State == Is.Standing).OrderBy(p => Flat(you, p.T.X, p.T.Z)).Take(5)) { var t = p.T; yield return $"{t.Id} {t.Kind}: {Flat(you, t.X, t.Z):0} yalms away at {t.X:0}, {t.Z:0}, floor {p.Floor:0.0}, {p.Floor - you.Y:+0.0;-0.0;0} from your feet."; }
    }
    double tellAt; int told = -1;
    /// <summary>One line for the log when a good few more have been looked at.</summary>
    public string? News() { if (g.Zone is null || Clock < tellAt || Decided == told || Decided < told + 12 && told >= 0) return null; tellAt = Clock + 60; told = Decided; return "Thickets. " + Report().First(); }
    void Settle(Patch p, Is to)
    {
        bool again = p.Again, turned = again && p.State != to; p.Again = false; p.Far = to == Is.Standing && Flat(Host.PlayerPos, p.T.X, p.T.Z) > Near; p.State = to; if (!again) Decided++; if (turned) Undo(p);
    }
    /// <summary>A better place turned out not to do after all. Whoever gave way to it has to be asked again.</summary>
    void Undo(Patch p) { foreach (var q in patches.Values) if (q != p && q.State != Is.Unknown && Array.Exists(q.Site.Before, b => b.Thicket.Id == p.T.Id)) { bool stood = q.State == Is.Standing; q.State = Is.Unknown; q.Far = q.Again = false; q.Next = 0; q.Misses = 0; Decided--; if (stood) Undo(q); } }
    void Feel()
    {
        int read = 0; long since = stage.Rays; bool Can(int n) => stage.Rays - since + n <= RaysPerFrame;
        while (Can(2))
        {
            if (job is null) { job = Next(); if (job is null) break; if (!job.Again && Read(job)) { job = null; if (++read == 3) break; continue; } step = -1; layer = 0; top = 1300; } var p = job; var t = p.T; int n = p.Side; float gap = side(p);
            if (step < 0)
            {
                if (!stage.Ground(new Vector3(t.X, top, t.Z), top + 1300, out var floor)) { Refuse(p, layer == 0 ? 0 : fault); continue; } mid = floor.Y; if (Host.Wet(floor)) { Refuse(p, 3); continue; } heights = new float[n * n]; Array.Fill(heights, float.NaN); heights[n / 2 * n + n / 2] = mid; step = 0; continue;
            }
            var order = Order(n); if (step < order.Length)
            {
                var (i, from, d) = order[step++]; if (float.IsNaN(heights[from])) continue; float y = heights[from]; Vector3 At(int k, float h) => new(t.X - t.Radius + k % n * gap, h, t.Z - t.Radius + k / n * gap);
                if (stage.Ground(At(i, y + 3), 3 + gap * 1.6f + .5f, out var f) && MathF.Abs(f.Y - y) < gap * .8f + .15f && stage.Clear(At(from, y + 1), At(i, f.Y + 1))) heights[i] = f.Y; /* a rough rim is only left bare; a hole in the middle is no place for it */ else if (d < .35f) Deeper(p, 2); continue;
            }
            Judge(p); if (p.State == Is.Standing) break;
        }
        Rays = (int)(stage.Rays - since);
    }
    /// <summary>This floor is too broken up. Perhaps it was a roof, a bridge or a treetop: there may be another below. Never after water, or thickets would grow at the bottom of lakes.</summary>
    void Deeper(Patch p, int why) { if (layer == 0) fault = why; if (++layer < 3) { top = mid - 3; step = -1; } else Refuse(p, fault); }
    void Refuse(Patch p, int why)
    {
        job = null; float d = Flat(Host.PlayerPos, p.T.X, p.T.Z); if (d > Sure || why == 0 && ++p.Misses < 3) { p.Next = Clock + (d > Sure ? Math.Min(30, 2 << Math.Min(4, p.Waits++)) : 2); p.WaitedFrom = d; p.Again = false; /* land that isn't there yet is asked less and less often, until you come closer */ return; } Refused[why]++; Settle(p, Is.No);
    }
    void Judge(Patch p)
    {
        // The plane that fits best, and how far the ground strays from it
        var t = p.T; int n = p.Side, c = n / 2; float gap = side(p); int all = 0, good = 0; double sy = 0, sxy = 0, szy = 0, sxx = 0, szz = 0, sxz = 0, sx = 0, sz = 0; float lo = float.MaxValue, hi = float.MinValue; for (int i = 0; i < n * n; i++) { float x = (i % n - c) * gap, z = (i / n - c) * gap; if (x * x + z * z > t.Radius * t.Radius) continue; all++; float y = heights[i]; if (float.IsNaN(y)) continue; good++; y -= mid; lo = MathF.Min(lo, y); hi = MathF.Max(hi, y); sx += x; sz += z; sy += y; sxx += x * x; szz += z * z; sxz += x * z; sxy += x * y; szy += z * y; }
        if (good < all * .72f) { Deeper(p, 2); return; } sxx -= sx * sx / good; szz -= sz * sz / good; sxz -= sx * sz / good; sxy -= sx * sy / good; szy -= sz * sy / good; double det = Math.Max(1e-6, sxx * szz - sxz * sxz), ax = (sxy * szz - szy * sxz) / det, az = (szy * sxx - sxy * sxz) / det, a0 = (sy - ax * sx - az * sz) / good, off = 0;
        for (int i = 0; i < n * n; i++) { float x = (i % n - c) * gap, z = (i / n - c) * gap; if (x * x + z * z > t.Radius * t.Radius || float.IsNaN(heights[i])) continue; double e = heights[i] - mid - (a0 + ax * x + az * z); off += e * e; }
        if (Math.Sqrt(ax * ax + az * az) > .42 || Math.Sqrt(off / good) > .6) { Refuse(p, 1); return; }
        // Nothing that grows is level to the last hair: that is the top of water, or a floor somebody laid.
        if (hi - lo < .012f || Wet(t, gap, n)) { Refuse(p, 3); return; } if (!(p.Again && Alike(p.Ground, heights))) p.Ground = heights; /* the same ground keeps its plants */ p.Floor = mid; Settle(p, Is.Standing); job = null;
    }
    static bool Alike(float[] a, float[] b) { if (a.Length != b.Length) return false; for (int i = 0; i < a.Length; i++) if (float.IsNaN(a[i]) != float.IsNaN(b[i]) || MathF.Abs(a[i] - b[i]) > .01f) return false; return true; }
    bool Wet(Thicket t, float gap, int n) { int c = n / 2, half = c / 2 + 1; foreach (var (x, z) in new[] { (half, 0), (-half, 0), (0, half), (0, -half) }) { float y = heights[(c + z) * n + c + x]; if (!float.IsNaN(y) && Host.Wet(new(t.X + x * gap, y, t.Z + z * gap))) return true; } return false; }
    /// <summary>Height of the ground at a spot in a thicket, or NaN where nothing grows.</summary>
    static float Height(Patch p, float x, float z)
    {
        var t = p.T; float gap = t.Radius * 2 / (p.Side - 1), u = (x - t.X + t.Radius) / gap, v = (z - t.Z + t.Radius) / gap; if (u < 0 || v < 0 || u > p.Side - 1 || v > p.Side - 1) return float.NaN; int i = Math.Min(p.Side - 2, (int)u), j = Math.Min(p.Side - 2, (int)v); u -= i; v -= j; float A(int a, int b) => p.Ground[(j + b) * p.Side + i + a]; return (A(0, 0) * (1 - u) + A(1, 0) * u) * (1 - v) + (A(0, 1) * (1 - u) + A(1, 1) * u) * v;
    }

    // --- Steps, and who they wake ---
    readonly Footsteps steps; Vector3 last; bool known, fought; string was = ""; (float Wait, WildSpawn Who, Patch In, Vector3 At)? coming;
    /// <summary>Nobody jumps out at somebody who can't or shouldn't battle right now.</summary>
    bool Ready => g.Free && g.Trade is null && g.Invitation is null && !Host.Mounted && g.Save.Started && Clock >= g.IdleUntil && g.Save.Team.Exists(k => k.Hp > 0);
    void Walk(float dt)
    {
        var you = Host.PlayerPos; var by = you - last; by.Y = 0; float go = known ? by.Length() : 0; if (known && go < .4f) go = 0; /* trembling on the spot isn't walking: it only counts once you are a step away */ else { if (go > 1 && go > 14 * dt + .4f) go = 0; /* carried off, not walked */ last = you; known = true; }
        if (g.Battle is not null) { fought = true; coming = null; return; } if (fought) { fought = false; steps.Rest(); }
        Patch? here = null; if (!Host.Mounted) foreach (var p in near) if (p.State == Is.Standing && p.T.Holds(you.X, you.Z) && Height(p, you.X, you.Z) is var y && MathF.Abs(y - you.Y) < 2.5f) { here = p; break; } Inside = here?.T; string id = Inside?.Id ?? ""; if (id != was) { was = id; if (id != "" && g.Save.Started) SteppedIn?.Invoke(id); }
        if (coming is { } c)
        {
            if (!Ready || Flat(you, c.In.T.X, c.In.T.Z) > c.In.T.Radius + 5) { coming = null; return; } c.In.Stir = 1; c.In.At = c.At; coming = c with { Wait = c.Wait - dt }; if (c.Wait - dt <= 0) { coming = null; Pounce(c.Who, c.At); } return;
        }
        if (!Ready) return; if (!steps.Step(go, here is not null) || here is null) return;
        // A sway ahead of you, a rustle, and a moment to take it in
        float yaw = go > .001f ? MathF.Atan2(by.X, by.Z) : Host.PlayerRot; Vector3 at = you; foreach (float turn in new[] { .35f, -.35f, .9f, -.9f, 1.7f, -1.7f, 2.6f, -2.6f }) { var q = you + new Vector3(MathF.Sin(yaw + turn), 0, MathF.Cos(yaw + turn)) * 3.4f; if (here.T.Holds(q.X, q.Z) && Height(here, q.X, q.Z) is var h && !float.IsNaN(h)) { at = q with { Y = h }; break; } }
        bool night = Host.EorzeaHour is < 6 or >= 18; coming = (Beat, Spawner.Meet(g.Zone!, here.T, night, luck.NextInt64()), here, at); here.At = at; here.Stir = 1; Host.Play(Sfx.Step); stage.Burst(at + new Vector3(0, .5f, 0), Tones(here.T.Kind).Tip, 9, 1.3f, .05f, .8f, 2, 2.4f);
    }
    void Pounce(WildSpawn who, Vector3 at)
    {
        if (at == Host.PlayerPos) at += new Vector3(MathF.Sin(Host.PlayerRot), 0, MathF.Cos(Host.PlayerRot)); who.X = at.X; who.Z = at.Z; var a = g.NewActor(who.Kith); a.Scale = who.Size; a.FadeRate = 7; stage.Warp(a, at); a.Home = at; var to = Host.PlayerPos - at; a.Yaw = who.Facing = MathF.Atan2(to.X, to.Z);
        var w = new WildOne { Spawn = who, A = a, Goal = at, Yaw = a.Yaw, Think = 3, Cool = 12, Nature = WildLife.NatureOf(who, g.Save.Team.Count > 0 ? g.Save.Team[0].Level : 5) }; if (w.Nature == Nature.Bold) w.Nature = Nature.Calm; g.Wild.Add(w); g.StartWild(w); if (g.Battle is null) { g.Wild.Remove(w); g.Retire(a); }
    }

    // --- Every frame ---
    double nextArea;
    public void Tick(float dt)
    {
        Rays = 0; if (Clock >= nextArea) { nextArea = Clock + .4; Locate(); } if (g.Zone is null) { Inside = null; known = false; return; }
        if (Clock >= nextLook) { nextLook = Clock + .5; LookRound(); } Feel(); WorstRays = Math.Max(WorstRays, Rays); Walk(dt); if (Host.World is not { Working: true }) Peek();
        var you = Host.PlayerPos; foreach (var p in near) { if (p.State != Is.Standing) { p.Show = MathF.Max(0, p.Show - dt * .9f); continue; } p.Show = MathF.Min(1, p.Show + dt * .9f); if (p.Stir > 0 && coming?.In != p) p.Stir = MathF.Max(0, p.Stir - dt * 1.6f); }
        // Now and then something small moves in there, for no reason but its own.
        if (coming is null && whim.NextDouble() < dt / 14 && near.Count > 0 && near[whim.Next(Math.Min(3, near.Count))] is { State: Is.Standing, Stir: 0 } q && Flat(you, q.T.X, q.T.Z) < 45) { float t = whim.NextSingle() * MathF.Tau, r = q.T.Radius * .5f; float x = q.T.X + MathF.Sin(t) * r, z = q.T.Z + MathF.Cos(t) * r, y = Height(q, x, z); if (!float.IsNaN(y)) { q.At = new(x, y, z); q.Stir = .4f; } }
    }
    readonly Random whim = new(21);
    void Locate()
    {
        if (g.Zone is not { } z || !g.Save.Started) { Here = null; return; } var you = Host.PlayerPos; var a = Areas.At(z.Territory, you.X, you.Z); if (a is null || a == Here) return; if (Here is { } old && Flat(you, a.X, a.Z) + 8 > Flat(you, old.X, old.Z)) return; Here = a; bool first = g.Save.Journey.Areas.Add(a.Id); if (first) g.Touch(); Entered?.Invoke(a, first);
    }

    // --- Aetherytes ---
    /// <summary>Notes where you have just rested, and says so the first time.</summary>
    public void Remember()
    {
        var you = Host.PlayerPos; string key = "", name = ""; float by = 60; foreach (var p in Host.Places) if (p.Aetheryte && Flat(you, p.X, p.Z) is var d && d < by) { by = d; key = p.Key; name = p.Name; } if (key == "") foreach (var a in Areas.In(Host.Territory)) if (a.Aetheryte && Flat(you, a.X, a.Z) is var d && d < by) { by = d; key = name = a.Key; } if (key == "") key = name = Host.ZoneName; if (key == "" || !g.Save.Journey.Checkpoints.Add($"{Host.Territory}:{key}")) return; g.Touch(); if (Checkpoint && g.Save.Journey.Checkpoints.Count == 1) g.Announce(name == "" ? key : name, "Checkpoint. You can always rest at an aetheryte.");
    }

    // --- Seeing them ---
    /// <summary>Somebody battles in there: the growth lies low, so that it hides nobody.</summary>
    const float Lowest = .3f, LieTime = 1; readonly Dictionary<Patch, (float Down, Vector3 From)> low = new();
    /// <summary>How far it has lain down by now, 0 to 1, gently at both ends, and what it leans away from. Down and up again take a second each.</summary>
    (float Down, Vector3 From) Lie(Patch p, bool on)
    {
        var (now, from) = low.GetValueOrDefault(p); if (on) { var t = p.T; bool lie = false; if (g.Battle is { } b && Flat(b.Centre, t.X, t.Z) < t.Radius + 9) { lie = true; from = b.Centre; } now = Math.Clamp(now + (lie ? 1 : -1) * g.Dt / LieTime, 0, 1); if (now <= 0) low.Remove(p); else low[p] = (now, from); } return (now * now * (3 - 2 * now), from);
    }
    void Paint(ImDrawListPtr dl, bool front)
    {
        if (g.Zone is null || !g.Active) return; if (stage.Filling is { } f) { if (!front) Fill(f); return; } Ink(dl, front);
    }
    void Fill(WorldFrame f)
    {
        var eye = Host.View.CameraPos; int from = f.Thickets.Count; foreach (var p in near) { if (p.Show <= 0 || p.Ground.Length == 0) continue; var t = p.T; /* how they sink into the distance is for ThicketPainter to say */ float alpha = Vector3.Distance(eye, new(t.X, p.Floor, t.Z)) > ThicketPainter.SeenMost + t.Radius ? 0 : p.Show; var (down, from0) = Lie(p, true); if (alpha > .01f) f.Thickets.Add(new ThicketDraw { Height = 1 - (1 - Lowest) * down, From = from0, Shape = t, Land = p.Land, Ground = p.Ground, Side = p.Side, Alpha = alpha, Stir = p.Stir, At = p.At }); } if (f.Thickets.Count == from && !g.Greens.Standing) return;
        foreach (var w in Walkers(g.Greens.Standing)) f.Walkers.Add(w); if (g.Greens.Standing) f.Bare.AddRange(Host.Obstacles);
    }
    readonly List<Vector4> walkers = new();
    /// <summary>Everybody whose legs push the growth aside: you, whoever walks with you, other people and their kith, wild kith. Only those near a thicket.</summary>
    internal List<Vector4> Everybody() => Walkers(true);
    /// <param name="open">In the meadow too, which is everywhere: then all who are near you count.</param>
    List<Vector4> Walkers(bool open = false)
    {
        walkers.Clear(); void Add(Vector3 p, float wide) { if (walkers.Count >= 48) return; if (open && Vector3.DistanceSquared(p, Host.PlayerPos) < 30 * 30) { walkers.Add(new(p, wide)); return; } foreach (var q in near) if (q.State == Is.Standing && Flat(p, q.T.X, q.T.Z) < q.T.Radius + wide + .5f && MathF.Abs(p.Y - q.Floor) < 8) { walkers.Add(new(p, wide)); return; } } void One(Actor? a) { /* growth closes slowly over whoever fades or takes off, and never snaps back */ if (a is { Fade: > .05f } && a.Lean.Y < .5f) Add(a.Pos, (a.Radius + .15f) * MathF.Min(1, a.Fade * 1.2f) * (1 - 2 * MathF.Max(0, a.Lean.Y))); }
        Add(Host.PlayerPos, .45f); One(g.Companion); if (g.Battle is { } b) foreach (var s in b.All) if (s.On) One(s.A); foreach (var o in Host.Others) Add(o.Pos, .45f); foreach (var o in g.Fellows.Values) One(o.A); foreach (var w in g.Wild) { One(w.A); One(w.Pal); } if (open) foreach (var o in Host.Standers) Add(new(o.X, o.Y, o.Z), o.W); return walkers;
    }

    // --- The old painter: a handful of blades each, simple but plain to see ---
    static (uint Root, uint Tip, uint Light) Tones(ThicketKind k) => k switch
    {
        ThicketKind.Reeds => (0x2F5F58, 0x86C7A8, 0xE8D9A0), ThicketKind.GlowFern => (0x1F4A50, 0x5FD0B0, 0xB8FFE0), ThicketKind.EmberBrush => (0x5A2E2A, 0xE08A4A, 0xFFD27A), ThicketKind.FrostBloom => (0x4A6A8C, 0xBFE4F5, 0xFFFFFF),
        ThicketKind.CrystalScrub => (0x4A4470, 0xA99AE8, 0xE6DCFF), ThicketKind.MistBells => (0x3A3560, 0x8E86C8, 0xD8C8FF), ThicketKind.SeaHolly => (0x2A5570, 0x6FA8C8, 0xC8E8F5), _ => (0x4A6A3A, 0xC8C86A, 0xFFE08A),
    };
    static readonly Vector2[] spots = [new(0, 0), new(.6f, 0), new(-.6f, 0), new(0, .6f), new(0, -.6f)]; int peek;
    static Blade[] Sow(Patch p)
    {
        var t = p.T; var r = new Rng(t.Seed); var l = new List<Blade>(); int want = 20 + (int)(t.Radius * 9); for (int i = 0; i < want * 3 && l.Count < want; i++)
        {
            float x = t.X + (r.Float() * 2 - 1) * t.Radius, z = t.Z + (r.Float() * 2 - 1) * t.Radius, tall = .75f + r.Float() * .6f, ph = r.Float() * 6.28f; int tone = r.Int(5); if (!t.Holds(x, z)) continue; float y = Height(p, x, z); if (float.IsNaN(y)) continue; int cell = 0; float by = 9; for (int k = 0; k < 5; k++) { float d = (new Vector2(x - t.X, z - t.Z) / t.Radius - spots[k]).LengthSquared(); if (d < by) (by, cell) = (d, k); } l.Add(new(new(x, y, z), tall, ph, tone, cell));
        }
        return l.ToArray();
    }
    /// <summary>One look a frame: can the camera see this part of a thicket? The painted picture has no depth of its own.</summary>
    void Peek()
    {
        if (Rays >= RaysPerFrame) return; var eye = Host.View.CameraPos; Patch? pick = null; int cell = 0; double oldest = Clock - .6; foreach (var p in near) { if (p.State != Is.Standing || Flat(eye, p.T.X, p.T.Z) > 48) continue; for (int k = 0; k < 5; k++) if (p.Looked[k] < oldest) { oldest = p.Looked[k]; pick = p; cell = k; } } if (pick is null) return; var t = pick.T; pick.Looked[cell] = Clock; float x = t.X + spots[cell].X * t.Radius, z = t.Z + spots[cell].Y * t.Radius, y = Height(pick, x, z); pick.Seen[cell] = !float.IsNaN(y) && stage.Clear(eye, new(x, y + .7f, z)); Rays++; peek++;
    }
    /// <summary>Speeds that come round exactly when the clock starts again after an hour.</summary>
    static readonly float B13 = Kithlight.Core.Models.KithRenderer.Beat(1.3f), B11 = Kithlight.Core.Models.KithRenderer.Beat(1.1f), B19 = Kithlight.Core.Models.KithRenderer.Beat(19), B17 = Kithlight.Core.Models.KithRenderer.Beat(17);
    readonly List<(Vector2 Lo, Vector2 Hi, float Far)> people = new();
    void Ink(ImDrawListPtr dl, bool front)
    {
        var v = Host.View; var eye = v.CameraPos; float time = (float)(stage.Time % 3600), mine = Vector3.Distance(eye, Host.PlayerPos); people.Clear(); if (!front) { void Person(Vector3 q) { if (stage.Project(q, out var a) && stage.Project(q + new Vector3(0, 1.8f, 0), out var b)) { float w = MathF.Abs(a.Y - b.Y) * .2f; people.Add((new(b.X - w, b.Y), new(b.X + w, a.Y + w * .4f), Vector3.Distance(q, eye))); } } Person(Host.PlayerPos); foreach (var o in Host.Others) if (Vector3.DistanceSquared(o.Pos, eye) < 900) Person(o.Pos); }
        var hole = Host.ChatRect; var by = Walkers(); int drawn = 0; foreach (var p in near)
        {
            if (p.State != Is.Standing || drawn >= 5) continue; var t = p.T; float far = Vector3.Distance(eye, new(t.X, p.Floor, t.Z)); if (far > 46) continue; drawn++; float alpha = p.Show * Math.Clamp((46 - far) / 8, 0, 1) * (1 - .8f * Lie(p, !front).Down); /* nothing hides anything in the painted picture, so there it fades */ var (root, tip, light) = Tones(t.Kind); p.Blades ??= Sow(p);
            foreach (ref readonly var b in p.Blades.AsSpan())
            {
                float d = Vector3.Distance(b.At, eye); if (!p.Seen[b.Cell] || (d < mine - .4f) != front || d < 1.2f) continue; var lean = new Vector3(MathF.Sin(time * B13 + b.Phase + b.At.X * .3f), 0, MathF.Cos(time * B11 + b.Phase)) * .09f; float bow = 1; if (p.Stir > 0) { float s = MathF.Max(0, 1 - Vector3.Distance(b.At, p.At) / 3.2f) * p.Stir; lean += new Vector3(MathF.Sin(time * B19 + b.Phase), 0, MathF.Cos(time * B17 + b.Phase)) * (.42f * s); }
                foreach (var w in by) { var off = new Vector2(b.At.X - w.X, b.At.Z - w.Z); float l = off.Length(), reach = w.W + .45f; if (l < reach && l > .01f) { float k = 1 - l / reach; lean += new Vector3(off.X, 0, off.Y) / l * (.8f * k); bow -= .45f * k; } }
                var head = b.At + lean * b.Tall + new Vector3(0, b.Tall * MathF.Max(.3f, bow), 0); if (!stage.Project(b.At, out var a0) || !stage.Project(head, out var a1)) continue; float wide = MathF.Min(16, MathF.Abs(a0.Y - a1.Y) * .085f + .6f); if (a1.X < hole.Z && a1.X > hole.X && a1.Y < hole.W && a0.Y > hole.Y) continue; bool behind = false; foreach (var (lo, hi, at) in people) behind |= d > at && a1.X > lo.X && a0.X < hi.X && a1.Y < hi.Y && a0.Y > lo.Y; if (behind) continue;
                dl.AddTriangleFilled(a0 - new Vector2(wide, 0), a1, a0 + new Vector2(wide, 0), Ui.C(Ui.Mix(root, tip, .25f + b.Tone * .14f), alpha * .92f)); if (b.Tone == 0) { dl.AddCircleFilled(a1, wide * 1.9f, Ui.C(light, alpha * .25f), 8); dl.AddCircleFilled(a1, wide * .95f, Ui.C(light, alpha), 8); }
            }
        }
    }
}
