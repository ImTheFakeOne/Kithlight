using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

public enum Nature { Calm, Curious, Shy, Bold }
/// <summary>Flinch: looking for somewhere to run to. Ready: feeling whether the air above is clear, before taking off.</summary>
public enum Doing { Idle, Stroll, Look, Approach, Retreat, Chase, Graze, Chat, Sleep, Flinch, Ready, Fly }
public sealed class WildOne
{
    public required WildSpawn Spawn; public required Actor A; /* The other of a pair, never far away */ public Actor? Pal; public Nature Nature; public Doing Doing; public bool Bold => Nature == Nature.Bold; public bool Chasing => Doing == Doing.Chase; public float Think, Since, Cool, Yaw, Lost; public int Shied; public double NextEye; public Vector3 Goal; public string Key => Spawn.Id; /// <summary>How clearly its name shows: it gives way to the name of somebody nearer.</summary>
    internal float Named = 1;
    /// <summary>Too high up to walk up to.</summary>
    public bool Aloft => A.Lean.Y > .6f;
    // Standing still near it for this long, when a scare reaches it, time not yet spent, which way it is trying, who it is talking to
    internal float Linger, Scared, Hop, /* how far off it was placed, if what lies over it was open then */ Afar; internal bool Amiss; internal int Try, Mark; internal double Old = -1; internal WildOne? Mate; internal bool Hurry, Drowsy;
    // Flying: the middle and size of its circle, how high, where on it, how far still to go, and the ground below at six points
    internal Vector3 Hub; internal float Ring, High, Ang, Left; internal int Way; internal float[]? Below;
}

/// <summary>Everyone living wild around you: who is there, where they can stand, and what they do all day.
/// Who and where comes from Spawner and is the same for every player. What they get up to is only for the one watching, and costs nothing to anybody else.</summary>
public sealed class WildLife(KithGame g)
{
    /// <summary>Rays wild kith may use in one frame, and in the first moments somewhere new, when there is a whole land to fill.</summary>
    public const int RaysPerFrame = 8, RaysOnArrival = 24;
    /// <summary>They come into being out here and go again a little further off; Stage has faded them away by then. Nearer than Unseen, only where you aren't looking.</summary>
    public const float Far = 145, Beyond = 154, Unseen = 25; const float Ringside = 11;
    readonly Stage stage = g.Stage; readonly Random whim = new(12); readonly List<WildOne> wild = g.Wild;
    IGameHost Host => g.Host; Vector3 You => g.Host.PlayerPos; double Clock => g.Clock;
    /// <summary>For tests: as many as the setting says, even with the old painter.</summary>
    public bool Unlimited; bool Real => Unlimited || Host.World is { Working: true };
    /// <summary>How many may be shown. This never changes who is out there, only how many of them you see: the rare ones close by, then the nearest.</summary>
    public int Most => Math.Min(Math.Min(g.Cfg.WildKith switch { 0 => 28, 2 => 144, _ => 80 }, g.Cfg.Detail == 0 ? 48 : 144), Real ? 144 : 14 /* the old painter draws 16 at most, yours among them */); float Reach => Real ? Far : 60; /// <summary>The old painter is at work, and shows fewer than the setting asks for.</summary>
    public bool Held => !Real && g.Cfg.WildKith > 0;
    /// <summary>Rays used in the last frame, and the most in any.</summary>
    public int Rays { get; private set; } public int WorstRays { get; private set; }
    long since; int limit; bool Can(int n) => stage.Rays - since + n <= limit;
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }

    // --- Who is around ---
    sealed class Den { public long Slot = long.MinValue, Special = long.MinValue; public bool Night; public int Mark; public readonly List<WildSpawn> Kith = new(), Rare = new(); }
    readonly Dictionary<(long, long), Den> dens = new(); readonly List<(long, long)> empty = new(); readonly List<(WildSpawn S, float Rank)> near = new(); readonly List<WildSpawn> queue = new(); readonly Dictionary<string, double> later = new(); int mark, turn; double nextLook, arrived = -99; bool fresh = true; Vector3 stood;
    static readonly Comparison<(WildSpawn S, float Rank)> nearest = (a, b) => a.Rank.CompareTo(b.Rank); bool Arriving => Clock < arrived + 5;
    public void Clear() { dens.Clear(); near.Clear(); queue.Clear(); later.Clear(); site = null; fresh = true; nextLook = 0; }
    /// <summary>False when there is still land to hear about.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)] // see KithRenderer.Build
    bool LookRound()
    {
        var zone = g.Zone!; var p = You; bool night = Host.EorzeaHour is < 6 or >= 18; long now = g.Unix; float reach = Reach; mark++; int room = Arriving ? 50 : 12; near.Clear(); queue.Clear(); long x0 = Spawner.NestOf(p.X - reach - 7), x1 = Spawner.NestOf(p.X + reach + 7), z0 = Spawner.NestOf(p.Z - reach - 7), z1 = Spawner.NestOf(p.Z + reach + 7);
        for (long cx = x0; cx <= x1; cx++) for (long cz = z0; cz <= z1; cz++)
            {
                long slot = Spawner.SlotOf(zone.Territory, cx, cz, now), special = Spawner.SlotOf(zone.Territory, cx, cz, now, true); if (!dens.TryGetValue((cx, cz), out var den)) dens[(cx, cz)] = den = new(); den.Mark = mark;
                if ((den.Slot != slot || den.Special != special || den.Night != night) && room-- > 0)
                {
                    if (den.Slot != slot || den.Night != night) { den.Kith.Clear(); Spawner.Nestful(zone, Host.Instance, cx, cz, slot, night, den.Kith); } if (den.Special != special || den.Night != night) { den.Rare.Clear(); Spawner.Special(zone, Host.Instance, cx, cz, special, night, den.Rare); } den.Slot = slot; den.Special = special; den.Night = night;
                }
                if (den.Kith.Count > 0 && den.Kith[0].Tier <= g.Cfg.WildKith) foreach (var s in den.Kith) Consider(s, reach); foreach (var s in den.Rare) Consider(s, MathF.Min(reach, Spawner.SpecialFrom));
            }
        empty.Clear(); foreach (var (k, den) in dens) if (den.Mark < mark - 20) empty.Add(k); foreach (var k in empty) dens.Remove(k); near.Sort(nearest);
        int bodies = 0, shown = 0, most = Most; foreach (var w in wild) shown += w.Pal is null ? 1 : 2; foreach (var (s, _) in near) { bodies += s.Partner is null ? 1 : 2; if (bodies > most) break; if (Find(s.Id) is { } w) w.Mark = mark; else if (shown < most + 1) queue.Add(s); }
        // Those whose time is up, or who are too many, leave a couple at a time, and rather while you look elsewhere.
        int leave = 5; for (int i = wild.Count - 1; i >= 0; i--)
        {
            var w = wild[i]; if (g.Battle?.Wild == w.Spawn) continue; float d = Flat(w.A.Pos, p); bool go = d > reach + 9 || g.Gone.Contains(w.Key) || w.Amiss && (d > 40 || !InView(w.A.Pos)); if (!go && w.Mark == mark) { w.Old = -1; continue; } if (!go) { if (w.Old < 0) w.Old = Clock; bool cut = w.Spawn.Tier > g.Cfg.WildKith; /* you asked for fewer */ /* somebody special you may be on your way to */ bool wait = w.Spawn.Notable && Clock - w.Old < 60; go = cut && leave > 3 && !w.Aloft && w.Doing != Doing.Chase || !wait && leave > (d > 45 ? 0 : 3) && d > 20 && !w.Aloft && (d > 45 || Clock - w.Old > 25 || !InView(w.A.Pos)); if (go) leave--; }
            if (go) { wild.RemoveAt(i); g.Retire(w.A); w.A.FadeRate = 1.6f; if (w.Pal is { } pal) g.Retire(pal); }
        }
        if (later.Count > 600) later.Clear(); return room >= 0;
    }
    void Consider(WildSpawn s, float from)
    {
        if (g.Gone.Contains(s.Id) || AtRest(s.X, s.Z, 19)) return; var p = You; float d = MathF.Sqrt((s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z)); var w = Find(s.Id); if (w is not null) d = MathF.Min(d, Flat(w.A.Pos, p)); if (d > (w is null ? from : from + 9)) return; near.Add((s, d - (s.Notable ? 1000 : 0) - (w is null ? 0 : 6)));
    }
    WildOne? Find(string id) { foreach (var w in wild) if (w.Spawn.Id == id) return w; return null; }
    bool InView(Vector3 p) { var v = Host.View; return stage.Project(p + new Vector3(0, .6f, 0), out var s) && s.X > v.Origin.X - 60 && s.X < v.Origin.X + v.Size.X + 60 && s.Y > v.Origin.Y - 60 && s.Y < v.Origin.Y + v.Size.Y + 60; }
    bool MayAppear(Vector3 at) { float d = Flat(at, You); return d >= 8 && (d >= Unseen || Arriving || !InView(at)); }
    /// <summary>Nobody walks into the ring of a battle.</summary>
    bool InRing(Vector3 p, float more = 2) => g.Battle is { } b && Flat(p, b.Centre) < Ringside + more;
    /// <summary>The aetheryte is for people: resting, trading, Elders.</summary>
    bool AtRest(float x, float z, float r) => Host.Aetheryte is { } ae && (ae.X - x) * (ae.X - x) + (ae.Z - z) * (ae.Z - z) < r * r;
    bool Trodden(Vector3 p, float r) { var l = Host.Others; for (int i = 0; i < l.Count; i++) if (Flat(l[i].Pos, p) < r && MathF.Abs(l[i].Pos.Y - p.Y) < 3) return true; return false; }

    // --- Finding room for them ---
    // One newcomer at a time, a few rays each frame: the floor, the sky, the room around it, the lie of the land, and whether you could walk there from ground we already trust.
    WildSpawn? site; Vector2 place; Actor body = null!; Actor? pal; int step, part, bad, good; Vector3 spot, from; float walkY; bool raised, open; readonly float[] round = new float[4];
    void Settlers()
    {
        for (int guard = 0; guard < 60; guard++)
        {
            if (site is null)
            {
                if (queue.Count == 0) return; var s = queue[0]; queue.RemoveAt(0); if (later.TryGetValue(s.Id, out var when) && when > Clock || Find(s.Id) is not null || g.Gone.Contains(s.Id)) continue; var there = new Vector3(s.X, You.Y, s.Z); /* a special kith whose place was taken stands a little to one side */ if (s.Notable && later.ContainsKey(s.Id)) { float aside = (float)(Clock * 2 % MathF.Tau); there += new Vector3(MathF.Sin(aside), 0, MathF.Cos(aside)) * 3.5f; } if (!MayAppear(there)) { later[s.Id] = Clock + 1; continue; } if (InRing(there, 4)) continue;
                site = s; place = new(there.X, there.Z); step = part = bad = good = 0; raised = open = false; pal = null; body = Newborn(s.Kith, s.Size); body.Yaw = s.Facing; from = You; float best = Flat(from, there); foreach (var w in wild) if (!w.A.InAir && !w.A.Hidden && w.Doing != Doing.Fly && Flat(w.A.Pos, there) is var d && d < best) { best = d; from = w.A.Pos; }
            }
            if (!Can(3)) return; switch (Feel(site)) { case 1: Arrive(site); site = null; break; case -2: Unready++; site = null; break; case -1: Refused[step]++; later[site.Id] = Clock + (site.Notable ? 3 : 20); site = null; break; }
        }
    }
    Actor Newborn(Kith k, float size) { var a = g.NewActor(k); a.Scale = size; a.FadeRate = 1.8f; return a; }
    static bool Moored(Actor a, Vector3 p) => a.Grounded && a.Pos == p;
    /// <summary>For tests: how many sites were turned down at each step.</summary>
    public readonly int[] Refused = new int[7]; public int Unready;
    /// <summary>One more look at the site, three rays at most: 1 for a good one, -1 for a bad one, -2 where there is no land yet, 0 to go on.</summary>
    int Feel(WildSpawn s)
    {
        float r = body.Radius, x = place.X, z = place.Y; switch (step)
        {
            // Far off, the land may not be loaded yet. One long look tells, and then it waits its turn again: it is never given up, and never costs more than that.
            case 0 when part == 0 && Flat(new(x, 0, z), You) > 55 && !stage.Ground(new Vector3(x, from.Y + 30, z), 55, out _): later[s.Id] = Clock + 4; return -2;
            case 0: float up = part == 0 ? 3 : part == 1 ? 12 : 30; if (stage.Ground(new Vector3(x, from.Y + up, z), up + 25, out var floor) && MathF.Abs(floor.Y - from.Y) < 22) { spot = floor; return Next(); } return ++part > 2 ? -1 : 0;
            case 1:
                // Nothing overhead, or somewhere we can see into from outside: never under the land itself. If it was, perhaps on top of it.
                if (!stage.Ground(spot + new Vector3(0, 45, 0), 46, out var top) || top.Y - spot.Y < .6f) { open = true; return Next(); } if (Flat(spot, from) < 50 && stage.Clear(spot + new Vector3(0, 1, 0), from + new Vector3(0, 1.3f, 0))) return Next(); if (top.Y - from.Y > 18) return -1; spot = top; raised = true; return Next();
            case 2:
                if (part == 0 && (stage.Crowded(body, spot, .4f, out _) || Trodden(spot, 1.5f + r) || Meets(s, spot, r))) return -1;
                { float d = MathF.Max(1, r + .5f), t = part * MathF.PI / 2 + .4f, sx = MathF.Sin(t), sz = MathF.Cos(t); if (!stage.Floor(spot.X + sx * d, spot.Z + sz * d, spot.Y, out var y, 3)) bad++; round[part] = y; if (MathF.Abs(y - spot.Y) > d * .85f + .2f) bad++;
                    // One side may have a wall, but not so near that it stands in it. Very short looks never hit anything, hence the length.
                    else if (!stage.Clear(spot + new Vector3(0, .7f, 0), new Vector3(spot.X + sx * (d + .35f), y + .7f, spot.Z + sz * (d + .35f)))) { bad++; float touch = MathF.Max(.7f, r + .55f); if (!stage.Clear(spot + new Vector3(0, .7f, 0), spot + new Vector3(sx * touch, .7f, sz * touch))) return -1; } } if (bad > 1 || /* too steep to stand about on */ part > 1 && MathF.Abs(round[part] - round[part - 2]) > 1.6f * MathF.Max(1, r + .5f)) return -1; return ++part > 3 ? Next() : 0;
            case 3:
                { float t = part * MathF.Tau / 6 + .2f; if (stage.Ground(new Vector3(spot.X + MathF.Sin(t) * 6.5f, spot.Y + 5, spot.Z + MathF.Cos(t) * 6.5f), 10, out var g6) && MathF.Abs(g6.Y - spot.Y) < 4.2f) good++; } if (++part < 6) return 0; if (good < (raised || Flat(spot, You) > 45 ? 4 : 3)) return -1; if (MathF.Abs(spot.Y - from.Y) < .8f && !raised) step++; else walkY = from.Y; return Next();
            case 4:
                // Like walking it: no step too steep, and where the ground rises or falls fast, nothing solid between and about half of it done half way. A wall you would have to climb is no way up, however low.
                { float dist = Flat(from, spot); int n = Math.Clamp((int)MathF.Ceiling(dist / 2.5f), 2, 16); float seg = dist / n; var o = Vector3.Lerp(from, spot, part / (float)n); var q = Vector3.Lerp(from, spot, ++part / (float)n); if (!stage.Ground(new Vector3(q.X, walkY + seg * .8f + 1, q.Z), seg * 1.7f + 2, out var gr) || MathF.Abs(gr.Y - walkY) > seg * .9f + .3f) return -1; float up4 = MathF.Abs(gr.Y - walkY); if (up4 > .7f && (!stage.Clear(new(o.X, walkY + .5f, o.Z), new(q.X, gr.Y + .5f, q.Z)) || !stage.Ground(new Vector3((o.X + q.X) / 2, MathF.Max(walkY, gr.Y) + .6f, (o.Z + q.Z) / 2), up4 + 1.5f, out var half) || MathF.Abs(half.Y - (walkY + gr.Y) / 2) > up4 * .3f + .15f)) return -1; walkY = gr.Y; if (part < n) return 0; return MathF.Abs(walkY - spot.Y) < 1.2f ? Next() : -1; }
            default: if (s.Partner is not { } two || part > 3) return 1; if (!Moored(body, spot)) { stage.Warp(body, spot); body.Home = spot; } pal ??= Newborn(two, s.Size * .97f); return TryPal(pal, body, part++) ? 1 : 0;
        }
        int Next() { step++; part = 0; return 0; }
    }
    /// <summary>Would it stand in somebody who is about to appear, or is walking there?</summary>
    bool Meets(WildSpawn s, Vector3 at, float r) { foreach (var w in wild) if (Flat(w.A.Pos, at) < w.A.Radius + r + .3f || Flat(w.Goal, at) < w.A.Radius + r + .2f || w.Pal is { } q && Flat(q.Pos, at) < q.Radius + r + .3f) return true; return false; }
    void Arrive(WildSpawn s)
    {
        if (!MayAppear(spot) || InRing(spot, 4) || Meets(s, spot, body.Radius)) { later[s.Id] = Clock + 2; return; } var a = body; if (!Moored(a, spot)) stage.Warp(a, spot); a.Home = spot; a.Yaw = s.Facing; a.NextGround = stage.Time + 4 + a.Seed % 4; if (pal is { Home: var at } && at == default) pal = null;
        var habit = Habits.Of(s.Kith.Species); var w = new WildOne { Spawn = s, A = a, Pal = pal, Goal = spot, Yaw = a.Yaw, Think = whim.NextSingle() * 6, Mark = mark, Nature = NatureOf(s, g.Save.Team.Count > 0 ? g.Save.Team[0].Level : 5) }; wild.Add(w); if (open && !raised) w.Afar = Flat(spot, You);
        // Night creatures sleep the day away, and the others the night, though never all of them.
        bool night = Host.EorzeaHour is < 6 or >= 18; int drowsy = habit.Rhythm == 0 ? night ? 35 : 6 : habit.Rhythm == 1 == night ? 3 : 65; if ((int)((ulong)Rng.Hash(s.Band, s.Place, 7) % 100) < drowsy && !w.Bold) { w.Drowsy = true; w.Doing = Doing.Sleep; a.Stretch = .8f; }
    }
    /// <summary>Tries one place beside its partner. Three rays.</summary>
    bool TryPal(Actor a, Actor by, int n)
    {
        float t = by.Yaw + n switch { 0 => 1.6f, 1 => -1.6f, 2 => 2.6f, _ => -2.6f }, d = by.Radius + a.Radius + .7f; stage.Warp(a, by.Pos); var q = by.Pos + new Vector3(MathF.Sin(t) * d, 0, MathF.Cos(t) * d); if (stage.Crowded(a, q, .2f, out _) || Meets2(a, by, q) || !stage.Stroll(a, q, out var at)) return false; stage.Warp(a, at); a.Yaw = by.Yaw; a.Home = at; return true;
    }
    bool Meets2(Actor a, Actor by, Vector3 q) { foreach (var w in wild) if (w.A != by && w.A != a && Flat(w.A.Pos, q) < w.A.Radius + a.Radius + .3f || w.Pal is { } o && o != a && o != by && Flat(o.Pos, q) < o.Radius + a.Radius + .3f) return true; return false; }
    /// <summary>The second of a pair took no part in a battle. It stays in the world, on its own from now on.</summary>
    public void StayBehind(WildOne met, Kith k)
    {
        var a = met.Pal; if (a is null) { a = Newborn(k, 1); a.Home = default; for (int i = 0; i < 4 && a.Home == default; i++) TryPal(a, met.A, i); if (a.Home == default) stage.Warp(a, met.A.Pos); } met.Pal = null; a.Hidden = false; a.Home = a.Pos; KithFactory.Heal(k); var s = new WildSpawn { Id = met.Spawn.Id + "+", X = a.Pos.X, Z = a.Pos.Z, Facing = a.Yaw, Kith = k, Band = met.Spawn.Band, Place = met.Spawn.Place, Size = a.Scale };
        wild.Add(new WildOne { Spawn = s, A = a, Goal = a.Pos, Yaw = a.Yaw, Think = 2, Cool = 12, Nature = NatureOf(s, g.Save.Team[0].Level) });
    }
    /// <summary>After any battle there is peace for a while: nobody else runs at you.</summary>
    public void AfterBattle() => nextCharge = Math.Max(nextCharge, Clock + 30);
    /// <summary>How a wild kith behaves around people: what its kind is like, then its own temperament, then how it measures up to yours. In a group only the head is ever bold.</summary>
    public static Nature NatureOf(WildSpawn s, int lead)
    {
        var k = s.Kith; var up = GameData.TemperamentStats(k.Temperament).Up; var kind = Habits.Of(k.Species).Manner; bool small = k.Level <= lead - 6; int bold = (kind == Manner.Bold ? 3 : kind == Manner.Calm ? 1 : 0) + (up == Stat.Might ? 2 : up is Stat.Ward or Stat.Spirit ? -1 : 0) - (small ? 3 : 0) - (s.Place > 0 ? 3 : 0), shy = (kind == Manner.Shy ? 3 : 0) + (up == Stat.Ward ? 2 : up == Stat.Swift ? 1 : 0) + (small ? 1 : 0) + (s.Notable ? 1 : 0) - (kind == Manner.Bold ? 1 : 0);
        /* there are more of them about than there used to be, so fewer want a fight: stopping somewhere is no riskier than it was */ if (bold >= 3 && (ulong)Rng.Hash(s.Band, s.Place, 8) % 100 >= 45) bold = 0;
        return bold >= 3 ? Nature.Bold : shy >= 3 ? Nature.Shy : kind == Manner.Curious || up == Stat.Spirit ? Nature.Curious : Nature.Calm;
    }

    // --- What they do ---
    double nextCharge, nextAlert; int strolling, coming, flying; bool charging, peace;
    void Do(WildOne w, Doing d) { w.Doing = d; w.Since = 0; w.Lost = 0; if (d == Doing.Idle) { w.Yaw = w.A.Yaw; w.Think = 2 + whim.NextSingle() * 6; } }
    public void Tick(float dt)
    {
        since = stage.Rays; if (Flat(You, stood) > 40) { arrived = Clock; nextLook = 0; } stood = You; limit = Arriving ? RaysOnArrival : RaysPerFrame; bool lives = g.Zone is not null && g.Save.Started;
        if (lives) { if (fresh) { fresh = false; arrived = Clock; limit = RaysOnArrival; } if (Clock >= nextLook) { nextLook = Clock + (LookRound() ? .4 : .04); } }
        strolling = coming = flying = 0; charging = false; foreach (var w in wild) { if (w.Doing == Doing.Stroll) strolling++; else if (w.Doing == Doing.Approach) coming++; else if (w.Doing is Doing.Fly or Doing.Ready) flying++; else if (w.Doing == Doing.Chase) charging = true; }
        peace = !g.Free || g.Invitation is not null || Clock < g.IdleUntil || Host.Mounted; var battle = g.Battle;
        // Whoever is near goes first; the rest take turns at the head of the line, so that nobody is always the one without rays.
        for (int i = 0; i < wild.Count; i++) if (Flat(wild[i].A.Pos, You) < 20) { Live(wild[i], dt); if (g.Battle != battle) { Count(); return; } }
        if (wild.Count > 0) turn = (turn + 1) % wild.Count; for (int n = 0; n < wild.Count; n++) { var w = wild[(turn + n) % wild.Count]; if (Flat(w.A.Pos, You) >= 20) Live(w, dt); }
        if (lives) Settlers(); Count();
    }
    void Count() { Rays = (int)(stage.Rays - since); WorstRays = Math.Max(WorstRays, Rays); }
    /// <summary>Walks a step. Nobody ever stops in mid-stride for want of rays: then it goes on over ground it knows. False when the way is no good.</summary>
    bool Walk(WildOne w, Actor a, Vector3 to, float speed, float dt)
    {
        if (Host.Others.Count > 0 && a.Vel != default) { var v = a.Vel / MathF.Max(.01f, a.Vel.Length()); if (Trodden(a.Pos + new Vector3(v.X, 0, v.Y) * (a.Radius + .5f), .6f)) { Stand(a, dt); return false; } } return stage.Move(a, to, speed, dt, false, look: Can(3));
    }
    void Stand(Actor a, float dt) => stage.Settle(a, dt, Can(3));
    void Live(WildOne w, float dt)
    {
        var a = w.A; var you = You; var battle = g.Battle; float d = Flat(a.Pos, you), near = d - a.Radius;
        if (battle?.Wild == w.Spawn) { if (battle.Spots[1][0].A != w.Pal && battle.Spots[1][1].A != w.Pal) Beside(w, dt); else if (w.Pal is { } p) Ease(p, 1, dt); Ease(a, 1, dt); a.Asleep = a.Grazing = a.Flying = false; return; }
        a.Hidden = InRing(a.Pos, 0) || w.Doing == Doing.Fly && InRing(w.Hub, w.Ring + 2); Beside(w, dt);
        if (a.Hidden) { if (w.Doing == Doing.Fly) { if (a.Fade < .05f) Down(w); else { Circle(w, dt); return; } } if (w.Doing is not (Doing.Idle or Doing.Sleep)) Do(w, Doing.Idle); Stand(a, dt); return; }
        bool level = MathF.Abs(a.Pos.Y - you.Y) < 4; w.Since += dt; // Rocks and houses may have been loaded after it was placed from far away. One look, once: if there is something over it now, it goes, and its place is sought anew.
        if (w.Afar > 70 && d < 62 && Can(1)) { w.Afar = 0; w.Amiss = !a.InAir && a.Lean.Y < .1f && stage.Ground(a.Pos + new Vector3(0, 30, 0), 30.5f, out var over) && over.Y > a.Pos.Y + .6f; } w.Cool -= dt; if (near > 12) w.Linger = 0; else if (g.Pace < 1.2f) w.Linger += dt;
        if (w.Scared > 0 && (w.Scared -= dt) <= 0 && w.Doing is Doing.Idle or Doing.Stroll or Doing.Graze or Doing.Chat or Doing.Sleep or Doing.Look && !w.Bold && !peace) { w.Try = 0; w.Hurry = true; w.Shied = 1; Do(w, Doing.Flinch); }
        // Noticing you takes a clear line of sight, and only once it has finished with the last surprise. Sleepers need waking.
        bool awake = w.Doing is Doing.Idle or Doing.Stroll or Doing.Graze or Doing.Chat; if ((awake && near < 9 && w.Cool <= 0 || w.Doing == Doing.Sleep && (near < 2 || near < 5 && g.Pace > 4)) && !peace && level && a.Fade > .6f && Clock >= w.NextEye && Can(1))
        {
            w.NextEye = Clock + .6; if (stage.Clear(a.Mid, you + new Vector3(0, 1.3f, 0))) { bool ready = w.Bold && g.Cfg.BoldKith && Clock >= nextCharge && Clock >= nextAlert && w.Doing != Doing.Sleep; Do(w, Doing.Look); if (ready) { nextAlert = Clock + 4; Host.Play(Sfx.Alert); stage.Float(a.Top, "!", Ui.Gold, 46, a); } }
        }
        if (peace && w.Doing is Doing.Look or Doing.Approach or Doing.Retreat or Doing.Chase or Doing.Flinch) { Do(w, Doing.Idle); w.Cool = MathF.Max(w.Cool, 2); }
        switch (w.Doing)
        {
            case Doing.Look:
                a.Face(you, dt, 5); Stand(a, dt); if (w.Since < .85f) break; if (near > 12) { Do(w, Doing.Idle); break; }
                // Somebody running past is only watched. Stop beside a bold one, and it may come at you: one at a time, and not soon again.
                if (w.Bold && g.Cfg.BoldKith && level && w.Linger > .25f && !charging && Clock >= nextCharge) { Do(w, Doing.Chase); charging = true; } else if (w.Nature == Nature.Curious && near > 2.6f && coming < 2) { Do(w, Doing.Approach); coming++; } else if (w.Nature == Nature.Shy && w.Shied < 2 && near < 7 && (g.Pace > 2 || near < 2.5f)) { w.Try = 0; w.Hurry = g.Pace > 4; Do(w, Doing.Flinch); } else if (w.Since > (near < 5 ? 9 : 4.5f)) { Do(w, Doing.Idle); w.Cool = 5 + whim.NextSingle() * 6; w.Shied = 0; }
                break;
            case Doing.Flinch:
                a.Face(you, dt, 5); if (!Can(3)) { Stand(a, dt); break; } if (Backstep(w, you, w.Try++)) { w.Shied++; Do(w, Doing.Retreat); Startle(w); } else if (w.Try > 3) { w.Shied = 9; Do(w, Doing.Look); w.Since = .85f; } Stand(a, dt); break;
            case Doing.Approach:
                a.Face(you, dt, 4); if (near > 2.3f && w.Since < 7) { if (!Walk(w, a, you, 1.7f + a.Radius * .4f, dt) || Walled(w, you)) w.Since = 7; } else { Stand(a, dt); if (w.Since > 11) { Do(w, Doing.Idle); w.Cool = 14; } } if (near > 13) { Do(w, Doing.Idle); w.Cool = 6; } break;
            case Doing.Retreat:
                if (w.Since > 2.8f || Flat(a.Pos, w.Goal) < .3f || !Walk(w, a, w.Goal, w.Hurry ? 3.8f : 3.1f, dt)) Do(w, Doing.Look); break;
            case Doing.Chase:
                // A fair chase: slower than your run, never over a cliff or through a wall, and it tires.
                if (!g.Cfg.BoldKith || near > 13 || !level || w.Since > 8 || Flat(a.Pos, a.Home) > 22 || !Walk(w, a, you, 4.1f, dt) || Walled(w, you)) { Do(w, Doing.Idle); w.Cool = 14; w.Think = 2.5f; nextCharge = Clock + 5; break; } if (near < 1.4f) g.StartWild(w); break;
            case Doing.Stroll:
                if (w.Since > .6f && stage.Crowded(a, a.Pos, 0, out var off) && off.X * (w.Goal.X - a.Pos.X) + off.Z * (w.Goal.Z - a.Pos.Z) < 0) { Do(w, Doing.Idle); w.Goal = a.Pos; w.Think = .4f; Stand(a, dt); break; }
                if (w.Since > 9 || Flat(a.Pos, w.Goal) < .25f || InRing(w.Goal) || !Walk(w, a, w.Goal, 1 + MathF.Min(.8f, a.Radius * .5f), dt)) Do(w, Doing.Idle); break;
            case Doing.Graze: Stand(a, dt); if (w.Since > w.Think || Watching(a, dt)) Do(w, Doing.Idle); break;
            case Doing.Chat:
                if (w.Mate is not { } m || m.A.Hidden || w.Since > w.Think || Flat(m.A.Pos, a.Pos) > 6 || m.Doing == Doing.Fly) { w.Mate = null; Do(w, Doing.Idle); break; } a.Face(m.A.Pos, dt, 3); Stand(a, dt); { float t = w.Since * 5 + a.Seed; /* a few hops, and then a few without */ if (MathF.Sin(t) <= 0) w.Hop = MathF.Sin(t * .23f) > 0 ? .09f : 0; a.Lean = new(0, MathF.Max(0, MathF.Sin(t)) * w.Hop, 0); } break;
            case Doing.Sleep: if (Stirred(w)) { Do(w, Doing.Idle); break; } Stand(a, dt); if (d < 14 && (w.Think -= dt) <= 0) { w.Think = 2.6f + whim.NextSingle(); stage.Float(a.Top, "z", 0xCFE0FF, 20, a); } break;
            case Doing.Ready: Stand(a, dt); if (Can(2)) Probe(w); break;
            case Doing.Fly: Circle(w, dt); break;
            default:
                if (!Watching(a, dt)) { if (near < 5 && level && !Host.Mounted) a.Face(you, dt, 3); else a.Turn(w.Yaw, dt, 2.2f); } Stand(a, dt); if ((w.Think -= dt) <= 0) Choose(w, d); break;
        }
        if (w.Doing != Doing.Chat) { w.Hop = 0; if (w.Doing != Doing.Fly && a.Lean != default) a.Lean = new(0, MathF.Max(0, a.Lean.Y - dt * .8f), 0); }
        // A body with joints lies down and lowers its head to graze; the older ones only sink and nod.
        a.Asleep = w.Doing == Doing.Sleep; a.Grazing = w.Doing == Doing.Graze; a.Flying = w.Doing == Doing.Fly && a.Lean.Y > .12f; if (a.Body is not null) Ease(a, 1, dt); else Ease(a, w.Doing switch { Doing.Sleep => .8f + MathF.Sin((float)(stage.Time % KithRenderer.Hour) * breath + a.Seed) * .018f, Doing.Graze => 1 - .15f * MathF.Pow(MathF.Max(0, MathF.Sin(w.Since * 2.3f + a.Seed)), 2), _ => 1 }, dt);
    }
    static readonly float breath = KithRenderer.Beat(1.7f);
    static void Ease(Actor a, float to, float dt) => a.Stretch += (to - a.Stretch) * MathF.Min(1, dt * 7);
    /// <summary>A battle close by is worth stopping for.</summary>
    bool Watching(Actor a, float dt) { if (g.Battle is not { } b || Flat(a.Pos, b.Centre) > 20) return false; a.Face(b.Centre, dt, 3); return true; }
    bool Stirred(WildOne w) => g.Battle is { } b && Flat(w.A.Pos, b.Centre) < 18;
    /// <summary>The first of its group that is still about, or itself.</summary>
    WildOne Head(WildOne w) { var h = w; if (w.Spawn.Of > 1) foreach (var o in wild) if (o.Spawn.Band == w.Spawn.Band && o.Spawn.Place < h.Spawn.Place) h = o; return h; }
    void Startle(WildOne by) { if (!by.Hurry) return; foreach (var o in wild) if (o != by && o.Spawn.Band == by.Spawn.Band && by.Spawn.Of > 1 && o.Scared <= 0 && o.Doing is not (Doing.Retreat or Doing.Flinch or Doing.Fly or Doing.Ready) && o.Shied == 0 && Flat(o.A.Pos, by.A.Pos) < 12) o.Scared = .1f + whim.NextSingle() * .5f; }
    /// <summary>What next? Mostly nothing much: a look round, a bite, a word with a friend. Now and then a few steps, or a turn in the air.</summary>
    void Choose(WildOne w, float d)
    {
        var a = w.A; if (!Can(3)) { w.Think = .1f; return; } if (g.Battle is { } b && Flat(a.Pos, b.Centre) < 20) { w.Think = 2; return; }
        if (stage.Crowded(a, a.Pos, .25f, out var away)) { w.Goal = a.Pos + Vector3.Normalize(away + new Vector3(.001f, 0, 0)) * (1.2f + a.Radius); if (!InRing(w.Goal) && stage.Stroll(a, w.Goal, out w.Goal)) Do(w, Doing.Stroll); else { w.Goal = a.Pos; w.Think = 1; } return; }
        // Far from you nobody would notice more than a glance; close by, only a few wander at once.
        var head = Head(w); var habit = Habits.Of(w.Spawn.Kith.Species); float roll = whim.NextSingle(), leash = 1.8f + w.Spawn.Of * .45f + a.Radius + head.A.Radius; bool astray = head != w && head.Doing != Doing.Fly && Flat(a.Pos, head.A.Pos) > leash + 1.5f; if (d > 60 && !astray) roll *= .6f;
        if (!astray)
        {
            if (roll < .05f && w.Drowsy && w.Cool <= 0 && d > 7) { Do(w, Doing.Sleep); return; }
            if (roll < .22f) { w.Yaw = a.Yaw + (whim.NextSingle() - .5f) * 2.6f; w.Think = 2 + whim.NextSingle() * 4; return; }
            if (roll < .36f) { Do(w, Doing.Graze); w.Think = 3 + whim.NextSingle() * 5; return; }
            if (roll < .46f) { foreach (var o in wild) if (o != w && o.Spawn.Band == w.Spawn.Band && w.Spawn.Of > 1 && o.Doing is Doing.Idle or Doing.Graze && Flat(o.A.Pos, a.Pos) < 5) { float t = 2.5f + whim.NextSingle() * 3; Do(w, Doing.Chat); w.Mate = o; w.Think = t; Do(o, Doing.Chat); o.Mate = w; o.Think = t; return; } }
            else if (roll < .60f && habit.Flies && flying < 4 && d > 7 && w.Pal is null) { TakeOff(w); return; }
        }
        if (strolling >= 1 + Math.Min(64, wild.Count) / 4) { w.Think = .8f + whim.NextSingle() * 2; return; } var mid = head == w ? a.Home : head.A.Pos; float ang = whim.NextSingle() * MathF.Tau, r = head == w ? 1 + whim.NextSingle() * 4 : a.Radius + head.A.Radius + .8f + whim.NextSingle() * MathF.Max(.5f, leash - a.Radius - head.A.Radius - .8f); var to = mid + new Vector3(MathF.Cos(ang) * r, 0, MathF.Sin(ang) * r); var gap = to - a.Pos; gap.Y = 0; float len = gap.Length(); if (len > 6) to = a.Pos + gap * (6 / len);
        if (len > .8f && !InRing(to) && !AtRest(to.X, to.Z, 15) && !Trodden(to, a.Radius + 1) && !stage.Crowded(a, to, .7f, out _) && !Wanted(w, to) && stage.Stroll(a, to, out w.Goal)) { Do(w, Doing.Stroll); strolling++; } else { w.Goal = a.Pos; w.Think = (1 + whim.NextSingle() * 1.5f) * (d > 45 ? 2 : 1); }
    }
    bool Wanted(WildOne w, Vector3 to) { foreach (var o in wild) if (o != w && Flat(o.Goal, to) < o.A.Radius + w.A.Radius + .7f) return true; return false; }
    /// <summary>The second of a pair keeps near the first and looks where it looks.</summary>
    void Beside(WildOne w, float dt)
    {
        if (w.Pal is not { } a) return; var o = w.A; a.Hidden = o.Hidden || g.Battle?.Wild == w.Spawn; a.Asleep = w.Doing == Doing.Sleep; Ease(a, a.Asleep && a.Body is null ? .82f : 1, dt); if (a.Hidden) { Stand(a, dt); return; } float gap = a.Radius + o.Radius + .7f, d = Flat(a.Pos, o.Pos); bool go = d > gap + (a.Speed > .3f ? .25f : 1.3f);
        if (go) { var to = o.Pos + (a.Pos - o.Pos) * (gap / d); if (Walk(w, a, to, MathF.Max(1.3f, o.Speed * 1.15f), dt)) return; } else a.Turn(o.Yaw, dt, 2); Stand(a, dt); if (d > 16) { a.Hidden = true; if (a.Fade < .05f && Can(3)) { TryPal(a, o, w.Try++ & 3); a.Hidden = false; } }
    }
    /// <summary>Has something solid come between them for a while?</summary>
    bool Walled(WildOne w, Vector3 you) { if (Clock >= w.NextEye && Can(1)) { w.NextEye = Clock + .4; w.Lost = stage.Clear(w.A.Mid, you + new Vector3(0, 1, 0)) ? 0 : w.Lost + 1; } return w.Lost >= 2; }
    bool Backstep(WildOne w, Vector3 you, int n)
    {
        var a = w.A; var back = a.Pos - you; back.Y = 0; back = back.LengthSquared() < .01f ? new(0, 0, 1) : Vector3.Normalize(back); float turn = n switch { 0 => .25f, 1 => -.45f, 2 => 1f, _ => -1.2f } * (w.Spawn.Place % 2 == 0 ? 1 : -1); var to = a.Pos + Vector3.Transform(back, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)) * (w.Hurry ? 5.5f : 3.6f);
        return Flat(to, a.Home) < 13 && !InRing(to) && !Trodden(to, a.Radius + 1) && !stage.Crowded(a, to, .4f, out _) && !Wanted(w, to) && stage.Stroll(a, to, out w.Goal);
    }

    // --- In the air ---
    void TakeOff(WildOne w)
    {
        var a = w.A; float t = whim.NextSingle() * MathF.Tau; w.Ring = 2.6f + whim.NextSingle() * 2.2f; w.High = 2.6f + whim.NextSingle() * 2.2f; w.Way = whim.Next(2) * 2 - 1; w.Hub = a.Pos + new Vector3(MathF.Sin(t), 0, MathF.Cos(t)) * w.Ring; w.Ang = t + MathF.PI; w.Goal = a.Pos; w.Left = MathF.Tau * (2 + whim.Next(3)); if (InRing(w.Hub, w.Ring + 6)) { w.Think = 2; return; } w.Below ??= new float[6]; w.Try = 0; flying++; Do(w, Doing.Ready);
    }
    Vector3 On(WildOne w, float ang, float y) => new(w.Hub.X + MathF.Sin(ang) * w.Ring, y, w.Hub.Z + MathF.Cos(ang) * w.Ring);
    /// <summary>Feels one sixth of the circle: ground below, and nothing in the way at that height. Two rays.</summary>
    void Probe(WildOne w)
    {
        var a = w.A; int i = w.Try++; float y = a.GroundY + w.High + a.Radius * 2, step = MathF.Tau / 6; if (i == 6) { if (!stage.Clear(a.Mid, On(w, w.Ang, y))) { Do(w, Doing.Idle); return; } Do(w, Doing.Fly); return; }
        var p = On(w, w.Ang + i * step, y); if (!stage.Ground(p, y - a.GroundY + 3, out var g0) || g0.Y > a.GroundY + 1.6f || !stage.Clear(p, On(w, w.Ang + (i + 1) * step, y))) { Do(w, Doing.Idle); return; } w.Below![i] = i == 0 ? a.GroundY : g0.Y;
    }
    void Circle(WildOne w, float dt)
    {
        var a = w.A; float gone = MathF.Min(1, w.Since / 1.7f), last = MathF.Min(1, w.Left * w.Ring / 4.5f), h = MathF.Min(gone, last); h = h * h * (3 - 2 * h) * w.High; float v = 3.6f * MathF.Min(1, .35f + w.Since) * Math.Clamp(last * 1.2f, .3f, 1), go = v / w.Ring * dt; w.Since += a.Hidden ? dt : 0; /* somebody stands where it took off: once more round */ if (w.Left * w.Ring >= 4.5f && (w.Left - go) * w.Ring < 4.5f && w.Shied < 20 && stage.Crowded(a, w.Goal, .15f, out _)) { w.Shied += 10; w.Left += MathF.Tau; } w.Left -= go; w.Ang += go * w.Way; if (w.Left <= 0) { Down(w); return; }
        float from = Actor.Wrap(w.Ang - Start(w)); if (from < 0) from += MathF.Tau; from /= MathF.Tau / 6; int i = (int)from % 6; float y = w.Below![i] + (w.Below[(i + 1) % 6] - w.Below[i]) * (from - (int)from); a.Pos = On(w, w.Ang, y); a.GroundY = y; a.Lean = new(0, h, 0); a.Turn(w.Ang + w.Way * MathF.PI / 2, dt, 6); a.Speed += (v - a.Speed) * MathF.Min(1, dt * 6); a.Moved = true; a.NextGround = stage.Time + 1.5;
    }
    static float Start(WildOne w) => MathF.Atan2(w.Goal.X - w.Hub.X, w.Goal.Z - w.Hub.Z);
    void Down(WildOne w) { w.Shied = 0; w.A.Lean = default; w.Goal = w.A.Pos; Do(w, Doing.Idle); }
}
