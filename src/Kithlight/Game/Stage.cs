using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Render;
namespace Kithlight.Game;

/// <summary>Something of ours standing in the FFXIV world.</summary>
public sealed class Actor
{
    public int Model; public Vector3 Pos, Home; public float Yaw, Speed, Scale = 1, Alpha = 1, Seed, Fade = 1; public bool Prismatic, Elder; public float Attack = -1, Hurt, Faint, Flash; public Vector3 FlashColor = Vector3.One; public bool Fainting, Hidden;
    /// <summary>For lanterns: leaning to one side in radians, height against its natural height, and how low its light burns (1 nearly out, below 0 brighter).</summary>
    public float Tilt, Stretch = 1, Dim;
    public readonly MeshFrame Frame = new(); public float Sight = 1, SightTarget = 1; public double NextGround; public float GroundY; /// <summary>How far a rush at somebody has carried it from where it stands.</summary>
    /// <summary>An Elder is twice the size of its kind, but never so tall that its crown leaves the screen in battle.</summary>
    public static float Grand(int model) => Math.Clamp(Loftiest / KithModels.Get(model).Tall, 1.25f, 2.1f); const float Loftiest = 3.7f;
    public Vector3 Lean; public Vector3 Top => Pos + Lean + new Vector3(0, KithModels.Get(Model).Tall * Scale, 0); public Vector3 Mid => Vector3.Lerp(Pos + Lean, Top, .55f);
    public float Radius => KithModels.Get(Model).Height * Scale * .45f; /// <summary>How quickly it fades in and out.</summary>
    public float FadeRate = 6; /// <summary>Distance-true walk cycle, in radians. The renderer's own clock-based cycle jumps whenever the speed changes.</summary>
    public float Stride; /// <summary>Where tail and wings are in their own cycles, and the part of a hit that shows: it takes a moment to arrive.</summary>
    internal float Swish, Flap, Reel, Want; internal bool Begun; /// <summary>How long after it began an attack has to land, in seconds. 0 leaves it to itself.</summary>
    public float Strikes; /// <summary>Its joints, if its model has any, and what they should show besides walking.</summary>
    public Motion? Body; public bool Asleep, Grazing, Flying; public bool InAir => Air; public bool Turning => MathF.Abs(Spin) > .3f;
    // Movement: speed over the ground, turning speed, rising or falling speed
    internal Vector2 Vel; internal float Spin, VY; internal bool Air, Grounded, Turned, Moved; internal int Gait; public float Pace;
    // The stretch of ground being walked: height here, height at the end of it, how much of it is behind us
    internal float FromY, ToY, Span, Gone, Blind; internal Vector2 Along; internal float Edge; internal bool OffPath;
    // What the camera could see of it last time, as a grid of places on its body, and the place to ask about next
    internal int Cells = Stage.AllCells, Next; internal bool Settled; internal double LookedAt = -99; internal Vector3 LookedFrom, LookedPos; internal float[]? CellVis;
    // Words over its head: when somebody last wanted some, whether they may show, and how strongly they do
    internal double Worded = -99; internal bool Worth; internal float Word;
    // How the ground leans here (rise for each yalm along x and z), and how far out of the ground it has come
    internal Vector2 Slope, SlopeTo; internal double NextSlope; internal float Grow = 1;
    // Its last pose for the real renderer, and how it sorts
    internal Matrix4x4[] Posed = []; internal int PosedOn = -9; internal KithMesh? PosedMesh; internal float Far, Key, Shown;
    /// <summary>Turns towards a point the way a body does: easing in, easing out, never snapping.</summary>
    public void Face(Vector3 p, float dt, float rate = 7) { var d = p - Pos; if (d.X * d.X + d.Z * d.Z < .01f) return; Turn(MathF.Atan2(d.X, d.Z), dt, rate); }
    public void Turn(float to, float dt, float rate = 7) { if (dt <= 0) return; Turned = true; Want = Wrap(to - Yaw); /* the bigger, the slower: real feet have to keep up */ if (Body is not null) rate = MathF.Min(rate, 6 / (.5f + Radius * 1.6f)); float want = Math.Clamp(Wrap(to - Yaw) * rate, -rate * 1.3f, rate * 1.3f); Spin += (want - Spin) * MathF.Min(1, dt * rate * 4); Yaw = Wrap(Yaw + Math.Clamp(Spin * dt, -MathF.PI, MathF.PI)); }
    public static float Wrap(float a) { a %= MathF.Tau; return a > MathF.PI ? a - MathF.Tau : a < -MathF.PI ? a + MathF.Tau : a; }
}
/// <summary>Where somebody has walked lately. Following it means taking the same stairs, doors and bridges they did.</summary>
public sealed class Trail
{
    readonly List<(Vector3 P, float S)> crumbs = new(); Vector3 now; public float End { get; private set; } public float Start => crumbs.Count > 0 ? crumbs[0].S : End; public const float Kept = 44;
    public void Clear() { crumbs.Clear(); End = 0; }
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }
    /// <summary>Notes where the leader is. False when they moved further than feet can carry anyone, so the old trail means nothing.</summary>
    public bool Lay(Vector3 p)
    {
        if (crumbs.Count == 0) { crumbs.Add((p, End)); now = p; return true; } bool walked = Flat(p, now) < 9 && MathF.Abs(p.Y - now.Y) < 12; if (!walked) { crumbs.Clear(); crumbs.Add((p, End)); now = p; return false; }
        now = p; var (q, s) = crumbs[^1]; End = s + Flat(p, q); if (End - s >= .4f) { crumbs.Add((p, End)); if (End - crumbs[0].S > Kept + 8) crumbs.RemoveAll(c => c.S < End - Kept); } return true;
    }
    public Vector3 At(float s)
    {
        if (crumbs.Count == 0) return now; if (s >= crumbs[^1].S) { float l = End - crumbs[^1].S; return l < .01f ? now : Vector3.Lerp(crumbs[^1].P, now, Math.Clamp((s - crumbs[^1].S) / l, 0, 1)); } if (s <= crumbs[0].S) return crumbs[0].P;
        int lo = 0, hi = crumbs.Count - 1; while (hi - lo > 1) { int m = (lo + hi) / 2; if (crumbs[m].S <= s) lo = m; else hi = m; } return Vector3.Lerp(crumbs[lo].P, crumbs[hi].P, (s - crumbs[lo].S) / MathF.Max(.001f, crumbs[hi].S - crumbs[lo].S));
    }
}
/// <summary>Keeps one kith at somebody's heels.</summary>
public sealed class Follower
{
    public readonly Trail Trail = new(); public bool Going, Lost = true; internal float S, Lead, Open = 1, OpenTo = 1, Side = 1, Probe, Closed, InWay, Stuck, Wait = 2, Yaw, Step; internal Vector3 Last, Goal; internal bool Stepping, Known, WatchLead = true; internal double NextCut;
    /// <summary>Starts following from wherever the kith already stands.</summary>
    public void Join(Vector3 lead) { Reset(); Trail.Lay(lead); Lost = false; S = Trail.End; }
    public void Reset() { Trail.Clear(); Lost = true; Going = Stepping = Known = false; Stuck = InWay = 0; }
}
/// <summary>Where a battle stands: Place is [side][slot], Mid the middle of each side's row, Axis the way from your side to theirs.</summary>
public sealed class Field { public readonly Vector3[][] Place = [new Vector3[2], new Vector3[2]]; public readonly Vector3[] Mid = new Vector3[2]; public Vector3 Axis = Vector3.UnitZ; public float Trouble; }
struct Spark { public Vector3 P, V; public float Life, Max, Size, Gravity; public uint Col; public int Kind; }
struct Floating { public Actor? Over; public Vector3 P; public string Text; public float Life; public uint Col; public float Size; }

/// <summary>Draws actors, shadows, sparks and floating numbers into the game view, and keeps feet on the real ground.</summary>
public sealed partial class Stage(IGameHost host)
{
    readonly List<Spark> sparks = new(); readonly List<Floating> floats = new(); readonly List<Actor> order = new(); readonly MeshFrame shade = new(); public double Time; RenderView view; Random rng = new(3);

    /// <summary>Drawn with the scene, once behind everyone (false) and once in front (true). Place 0 belongs to BattleFx, 1 to LanternShow, 2 to Wilds, 3 to Tale. While Filling is set they add to that instead of painting, and depth decides what is in front.</summary>
    public readonly Action<ImDrawListPtr, bool>?[] Painters = new Action<ImDrawListPtr, bool>?[4];
    public bool Project(Vector3 w, out Vector2 s) => Project(host.View, w, out s);
    static bool Project(in RenderView v, Vector3 w, out Vector2 s)
    {
        var c = Vector4.Transform(new Vector4(w, 1), v.ViewProj); s = default; if (c.W < .1f) return false; s = v.Origin + new Vector2(.5f * (c.X / c.W + 1), .5f * (1 - c.Y / c.W)) * v.Size; return true;
    }
    // --- Rays: looking things up in the game's collision is what costs, so everything goes through here and is counted ---
    /// <summary>Rays Kithlight tries to stay under each second. Feet come first; whatever is left goes on checking what the camera can see.</summary>
    public const float RaysPerSecond = 50; public long Rays { get; private set; } float credit = 20, spare;
    public bool Ground(Vector3 from, float down, out Vector3 p) { Rays++; credit--; if (host.Ground(from, down, out p) && float.IsFinite(p.X + p.Y + p.Z)) return true; p = from; return false; }
    public bool Clear(Vector3 a, Vector3 b) { Rays++; credit--; return !host.Blocked(a, b); }
    /// <summary>The floor at a spot, looking from just above a height we already trust, so roofs and lower floors are never mistaken for it.</summary>
    public bool Floor(float x, float z, float near, out float y, float down = 6) { bool ok = Ground(new Vector3(x, near + 1.3f, z), 1.3f + down, out var g); y = ok ? g.Y : near; return ok; }

    // --- Who is standing where, so nobody walks through anybody ---
    readonly List<(Actor? A, Vector2 P, float Y, float R)> crowd = new(); static Vector2 Flat(Vector3 v) => new(v.X, v.Z);
    public void Gather(IEnumerable<Actor> actors, Vector3 you) { crowd.Clear(); crowd.Add((null, Flat(you), you.Y, .4f)); foreach (var a in actors) if (!a.Hidden && !KithModels.IsThing(a.Model)) crowd.Add((a, Flat(a.Pos), a.Pos.Y, a.Radius)); }
    /// <summary>Is this spot taken by somebody else? If so, `away` points out of it.</summary>
    public bool Crowded(Actor a, Vector3 at, float room, out Vector3 away)
    {
        away = default; float r = a.Radius; bool any = false; foreach (var (o, p, y, q) in crowd) { if (o == a || MathF.Abs(y - at.Y) > 2.5f) continue; var d = Flat(at) - p; float l = d.Length(), need = r + q + room; if (l >= need) continue; any = true; d = l > .01f ? d / l : new(MathF.Sin(a.Seed * 9), MathF.Cos(a.Seed * 9)); away += new Vector3(d.X, 0, d.Y) * (need - l); } return any;
    }
    Vector2 Around(Actor a, Vector2 dir, float len)
    {
        float r = a.Radius, push = 0; Vector2 side = new(dir.Y, -dir.X), p = Flat(a.Pos), sep = default, goal = p + dir * len;
        foreach (var (o, q, y, or) in crowd)
        {
            if (o == a || MathF.Abs(y - a.Pos.Y) > 2.5f) continue; var d = q - p; float reach = r + or + .2f, l = d.Length(); if (l > reach + 1.8f) continue; if (l < reach * .95f && l > .01f) sep -= d / l * (1 - l / reach) * 2.2f;
            if (Vector2.Distance(goal, q) < reach * .9f) continue; float along = Vector2.Dot(d, dir), off = Vector2.Dot(d, side); if (along <= 0 || along > MathF.Min(reach + 1.6f, len + or) || MathF.Abs(off) >= reach) continue; push += (off > .02f ? -1 : 1) * (1.15f - MathF.Abs(off) / reach) * (1.25f - along / (reach + 1.6f)) * 1.5f;
        }
        var v = dir + side * Math.Clamp(push, -2.2f, 2.2f) + sep; return v.LengthSquared() < .01f ? default : Vector2.Normalize(v);
    }

    // --- Walking ---
    /// <summary>Walks an actor towards a spot: gathers pace, turns into it, goes around others and eases to a stop. Without `bold` it refuses drops, cliffs and holes, and returns false on meeting one. `hint` is a height known to be right for the way ahead, `low` the lowest the path goes soon after.</summary>
    /// <remarks>Without `look` there are no rays to spare this frame. It goes on all the same: over the stretch it knows, and a little beyond it as the land lay so far.</remarks>
    public bool Move(Actor a, Vector3 to, float speed, float dt, bool bold = true, float? hint = null, float low = float.MaxValue, bool look = true)
    {
        if (dt <= 0) return true; a.Moved = true; if (!a.Grounded) Land(a); var want = Flat(to) - Flat(a.Pos); float len = want.Length(), accel = 7 + speed * 3, v = len < .07f || speed <= 0 ? 0 : MathF.Min(speed, MathF.Sqrt(accel * 1.2f * len)); var dir = len > .001f ? want / len : default;
        if (v > 0) { dir = Around(a, dir, len); if (dir == default) v = 0; else if (len > .15f) { float off = MathF.Abs(Actor.Wrap(MathF.Atan2(dir.X, dir.Y) - a.Yaw)); a.Turn(MathF.Atan2(dir.X, dir.Y), dt, 9); v *= Math.Clamp(1.25f - off * .62f, .08f, 1); } }
        var dv = dir * v - a.Vel; float most = (v <= 0 ? 14 + a.Vel.Length() * 2 : accel) * dt; a.Vel += dv.Length() > most ? dv / dv.Length() * most : dv; float now = a.Vel.Length(); if (now < .02f) { a.Vel = default; now = 0; } if (v > 0 && now * dt > len) { a.Vel *= len / (now * dt); now = len / dt; }
        /* pushed well off the way that was looked at */ bool aside = !bold && len > .3f && Vector2.Dot(a.Vel, want) < .9f * now * len; bool ok = true; if (now > 0) { ok = Step(a, a.Vel * dt, now, bold, hint, low, look, aside); if (!ok) { a.Vel = default; now = 0; } } else if (look) Recheck(a);
        a.Speed += (now - a.Speed) * MathF.Min(1, dt * 16); if (a.Speed < .02f) a.Speed = 0; Rise(a, dt); return ok;
    }
    /// <summary>Standing still: finishes the last step and keeps feet on the floor.</summary>
    public void Settle(Actor a, float dt, bool look = true) => Move(a, a.Pos, 0, dt, look: look);
    /// <summary>Puts an actor somewhere outright.</summary>
    public void Warp(Actor a, Vector3 p) { a.Pos = p; a.GroundY = p.Y; a.Grounded = true; a.NextGround = 0; a.Vel = default; a.Spin = a.VY = a.Speed = a.Span = a.Gone = a.Blind = 0; a.Air = false; a.LookedAt = -99; a.NextSlope = 0; a.Slope = a.SlopeTo = default; a.PosedOn = -9; }
    void Land(Actor a) { if (!Floor(a.Pos.X, a.Pos.Z, a.Pos.Y, out a.GroundY)) a.GroundY = a.Pos.Y; a.Pos.Y = a.GroundY; a.Grounded = true; a.NextGround = Time + 5 + a.Seed % 3; }
    // Ground that is stood on hardly ever changes; look again now and then in case the zone was still loading.
    void Recheck(Actor a) { if (a.Span > 0) { a.Span = 0; a.NextSlope = Time + .1; } if (Time >= a.NextSlope && !a.Air) Lean(a); if (Time < a.NextGround || a.Air) return; a.NextGround = Time + 7 + a.Seed % 3; if (Floor(a.Pos.X, a.Pos.Z, a.GroundY, out var y)) a.GroundY = y; }
    /// <summary>Feels which way the ground leans under somebody who has come to a stop, so that they stand on it and not through it. Two looks, and only for those near enough to tell.</summary>
    void Lean(Actor a)
    {
        if (a.Model >= KithModels.Lantern) { a.NextSlope = double.MaxValue; return; } if (credit < 3 || Vector3.DistanceSquared(a.Pos, view.CameraPos) > 40 * 40) { a.NextSlope = Time + .5; return; } a.NextSlope = Time + 45 + a.Seed; float r = Math.Clamp(a.Radius, .3f, 1);
        a.SlopeTo = new(Floor(a.Pos.X + r, a.Pos.Z, a.GroundY, out var x, 2) && MathF.Abs(x - a.GroundY) < r * 1.1f ? (x - a.GroundY) / r : 0, Floor(a.Pos.X, a.Pos.Z + r, a.GroundY, out var z, 2) && MathF.Abs(z - a.GroundY) < r * 1.1f ? (z - a.GroundY) / r : 0);
    }
    /// <summary>Feels for the floor a stride ahead and glides along the line between, instead of asking about every spot.</summary>
    bool Step(Actor a, Vector2 step, float speed, bool bold, float? hint, float low, bool look, bool aside)
    {
        float go = step.Length(); var dir = step / go;
        if (a.Span <= 0 || a.Gone + go > a.Span || Vector2.Dot(dir, a.Along) < .85f)
        {
            if (!look && a.Blind < .8f) { a.Blind += go; a.Span = 0; a.Pos.X += step.X; a.Pos.Z += step.Y; a.GroundY += Vector2.Dot(a.SlopeTo, step); return true; } a.Blind = 0;
            float span = Math.Clamp(.6f + speed * .09f, .6f, 1.5f) * (1 + Math.Clamp((Vector2.Distance(Flat(a.Pos), Flat(view.CameraPos)) - 14) / 30, 0, 1)), x = a.Pos.X + dir.X * span, z = a.Pos.Z + dir.Y * span, near = a.GroundY; if (hint is { } h0) near = Math.Clamp(near, h0 - 1.6f, h0 + .4f);
            bool found = Floor(x, z, near, out var y); if (hint is { } h && (!found || y < MathF.Min(h, low) - 1.7f)) { y = h; found = true; a.OffPath = true; } float dy = y - a.GroundY, most = span * 1.05f + .3f; bool sheer = !found || MathF.Abs(dy) > most; if (sheer && !bold || aside && !Clear(a.Pos + new Vector3(0, .65f, 0), new Vector3(x + dir.X * (a.Radius + .35f), y + .65f, z + dir.Y * (a.Radius + .35f)))) { a.Span = 0; return false; }
            a.FromY = a.GroundY; a.ToY = found ? y : a.GroundY; a.Span = span; a.Gone = 0; a.Along = dir; a.Edge = !sheer ? 0 : Floor(a.Pos.X + dir.X * span * .5f, a.Pos.Z + dir.Y * span * .5f, a.GroundY, out var half) && MathF.Abs(half - a.GroundY) < .6f ? .8f : .3f; a.NextGround = Time + 1.5;
            // The way it walks is known now; across it, whatever was known before still counts for something
            var across = new Vector2(-dir.Y, dir.X); a.SlopeTo = sheer || !found ? default : dir * ((a.ToY - a.FromY) / span) + across * (Vector2.Dot(a.SlopeTo, across) * .6f);
        }
        a.Gone += go; a.Pos.X += step.X; a.Pos.Z += step.Y; float t = Math.Clamp(a.Gone / a.Span, 0, 1); a.GroundY = a.Edge > 0 ? t < a.Edge ? a.FromY : a.ToY : a.FromY + (a.ToY - a.FromY) * t; return true;
    }
    static void Rise(Actor a, float dt)
    {
        float d = a.GroundY - a.Pos.Y; if (!a.Air) { if (d > .5f) { a.Air = true; a.VY = MathF.Sqrt(44 * (d + .3f)); } else if (d < -.5f) { a.Air = true; a.VY = 1.5f; } else { /* fast enough for the steepest ground it walks on, slow enough that a stair is climbed and not jumped */ float most = (2.5f + 2.2f * a.Vel.Length()) * dt; a.Pos.Y += Math.Clamp(d, -most, most); return; } }
        a.VY = MathF.Max(-30, a.VY - 22 * dt); a.Pos.Y += a.VY * dt; if (a.VY <= 0 && a.Pos.Y <= a.GroundY) { a.Pos.Y = a.GroundY; a.VY = 0; a.Air = false; }
    }
    /// <summary>Drops an actor onto the ground at a spot, taking the floor nearest a known height.</summary>
    public bool Place(Actor a, float x, float z, float nearY) { foreach (var up in new[] { 3f, 12f, 30f }) if (Ground(new Vector3(x, nearY + up, z), up + 25, out var g) && MathF.Abs(g.Y - nearY) < 22) { Warp(a, g); a.Home = g; a.NextGround = Time + 4 + a.Seed % 4; return true; } return false; }
    /// <summary>Room to stand and leave again: level enough, and not inside a wall or out on a ledge.</summary>
    public bool Roomy(Vector3 p, float radius)
    {
        int bad = 0; float d = MathF.Max(1, radius + .5f); for (int i = 0; i < 4 && bad < 2; i++) { float a = i * MathF.PI / 2 + .4f, x = MathF.Sin(a), z = MathF.Cos(a); if (!Floor(p.X + x * d, p.Z + z * d, p.Y, out var y, 3) || MathF.Abs(y - p.Y) > d * .85f + .2f || !Clear(p + new Vector3(0, .7f, 0), new Vector3(p.X + x * (d + .35f), y + .7f, p.Z + z * (d + .35f)))) bad++; } return bad < 2;
    }
    /// <summary>Roughly, could you walk from one spot to the other? Only asks when their heights differ enough to matter.</summary>
    public bool Reachable(Vector3 from, Vector3 to)
    {
        float dist = Vector2.Distance(Flat(from), Flat(to)); if (MathF.Abs(from.Y - to.Y) < 2) return true; if (MathF.Abs(from.Y - to.Y) > dist * .8f + 1.5f) return false; int n = Math.Clamp((int)MathF.Ceiling(dist / 2.5f), 2, 12); float seg = dist / n, y = from.Y;
        for (int i = 1; i <= n; i++) { var q = Vector3.Lerp(from, to, i / (float)n); if (!Ground(new Vector3(q.X, y + seg * .8f + 1, q.Z), seg * 1.7f + 2, out var g) || MathF.Abs(g.Y - y) > seg * .9f + .3f) return false; y = g.Y; } return MathF.Abs(y - to.Y) < 2;
    }
    /// <summary>A spot somebody small can stroll to from where they are: floor at the end, nothing solid between, room for their sides.</summary>
    public bool Stroll(Actor a, Vector3 to, out Vector3 spot)
    {
        spot = to; var d = Flat(to) - Flat(a.Pos); float len = d.Length(); if (len < .2f) return false; d /= len; if (!Floor(to.X, to.Z, a.GroundY + 1, out var y, 5) || MathF.Abs(y - a.GroundY) > len * .6f + .3f) return false; spot = new(to.X, y, to.Z); float r = a.Radius + .35f; var up = new Vector3(0, .65f, 0); var side = new Vector3(d.Y, 0, -d.X) * (r + .2f);
        return Clear(a.Pos + up, spot + up + new Vector3(d.X, 0, d.Y) * r) && Clear(spot + up - side, spot + up + side * 1.3f);
    }

    // What the last battle asked for, until Fit is told who is coming
    (Vector3 You, Vector3 Ahead, float[][] Size, Vector3? FoeAt, IReadOnlyList<(Vector3 P, float R)> Avoid, float Ui) asked;
    /// <summary>Finds the places for the bodies that will really stand there, wings and tails and all, and puts them into that field. Null where nobody has been named yet: then it could be the widest kith of that size. Returns the width of each side's widest.</summary>
    public (float Own, float Foe) Fit(Field f, Body[]? own, Body[]? foe)
    {
        Body[] Guess(float[] r) => Array.ConvertAll(r, q => { var w = new Body(q); for (int i = 1; i <= GameData.AllSpecies.Count; i++) if (MathF.Abs(KithModels.Get(i).Height * .45f - q) < .001f && Body.Of(i) is var b && b.Side > w.Side) w = b; return w; });
        Body[][] who = [own is { Length: > 0 } ? own : Guess(asked.Size[0]), foe is { Length: > 0 } ? foe : Guess(asked.Size[1])]; var n = Find(asked.You, asked.Ahead, asked.Size, asked.FoeAt, asked.Avoid, asked.Ui, who); for (int i = 0; i < 4; i++) f.Place[i / 2][i % 2] = n.Place[i / 2][i % 2]; n.Mid.CopyTo(f.Mid, 0); f.Axis = n.Axis; f.Trouble = n.Trouble; return (who[0].Max(b => b.Side), who[1].Max(b => b.Side));
    }
    /// <summary>Asks for the ground of a new battle. Nothing is looked at yet: the field is empty until Fit says whose bodies it is for, so that the rays are spent once.</summary>
    public Field Arrange(Vector3 you, Vector3 ahead, float[][] size, Vector3? foeAt, IReadOnlyList<(Vector3 P, float R)> avoid, float ui = 1) { asked = (you, ahead, size, foeAt, avoid, ui); return new Field(); }
    /// <summary>Finds places for up to four fighters around you on the real ground: two rows facing each other ahead of you, closer together where it is tight, or in single file where there is only a path.
    /// `size` holds the radii of each side's fighters, one or two of them. `foeAt` pins the middle of the far row, for somebody who won't move. `avoid` are others to keep out of, `ui` the size of the interface, whose panel covers the bottom of the screen.</summary>
    Field Find(Vector3 you, Vector3 ahead, float[][] size, Vector3? foeAt, IReadOnlyList<(Vector3 P, float R)> avoid, float ui, Body[][] who)
    {
        Body Who(int i) => who[i / 2][i % 2 == 0 ? 0 : ^1]; ahead.Y = 0; ahead = ahead.LengthSquared() < .01f ? new(0, 0, 1) : Vector3.Normalize(ahead); float a = size[0].Max(), b = size[1].Max(); bool twoOwn = size[0].Length > 1, twoFoe = size[1].Length > 1; Field? best = null; Vector3 up = new(0, .8f, 0), eye = you + new Vector3(0, 1.4f, 0); Body own0 = Who(0), own1 = Who(1), foe0 = Who(2), foe1 = Who(3);
        // The ways to try: towards them, straight away from the camera so that you hide nobody, then further and further round. On a steep slope, also along it.
        var cam = host.View.CameraPos; var look = you - cam; look.Y = 0; float behind = look.Length(); static float Angle(Vector3 v) => MathF.Atan2(v.X, v.Z); float lens = behind > .8f ? Actor.Wrap(Angle(look) - Angle(ahead)) : 0; var ways = new List<float> { 0, lens }; foreach (float t in new[] { .2f, -.2f, .4f, -.4f }) ways.Add(lens + t); foreach (float t in new[] { .35f, .8f, 1.3f, 1.9f, 2.5f }) { ways.Add(t); ways.Add(-t); } ways.Add(MathF.PI);
        float Slope(float x, float z) => Floor(you.X + x, you.Z + z, you.Y + 1.2f, out var y, 5) ? y - you.Y : 0; var tilt = new Vector3(Slope(1, 0) - Slope(-1, 0), 0, Slope(0, 1) - Slope(0, -1)) / 2; if (tilt.Length() > .6f) { float along = Angle(new(tilt.Z, 0, -tilt.X)) - Angle(ahead); ways.Insert(0, along); ways.Insert(0, along + MathF.PI); }
        // How much of somebody standing there you would cover, as the camera sees it: 0 for nothing, 1 for all.
        float Covered(Vector3 q, Body w) { float r = w.Side; if (behind <= .8f) return 0; var dir = look / behind; var d = q - cam; float deep = d.X * dir.X + d.Z * dir.Z; if (deep <= behind) return 0; float k = behind / deep, off = (d.X * dir.Z - d.Z * dir.X) * k, half = r * k; if (cam.Y + (q.Y + w.Mid - cam.Y) * k > you.Y + 1.8f) return 0; return Math.Clamp((MathF.Min(off + half, .36f) - MathF.Max(off - half, -.36f)) / (2 * half), 0, 1); }
        // How much is lost under the battle panel or past the edges of the screen, from 0 to 1.
        var shot = host.View; float scale = MathF.Min(shot.Size.Y / 1080 * ui, MathF.Min(shot.Size.X / 1180, shot.Size.Y / 700)), panel = shot.Origin.Y + shot.Size.Y - 366 * scale;
        float Under(Vector3 q, Body w) { if (behind <= .8f) return 0; if (!Project(shot, q, out var feet) || !Project(shot, q + new Vector3(0, w.High, 0), out var top)) return 1; float x = feet.X - shot.Origin.X; if (x < 0 || x > shot.Size.X) return 1; float half = MathF.Abs(feet.Y - top.Y) / w.High * w.Side; float floor = MathF.Abs(x - shot.Size.X / 2) - half * .7f < 740 * scale ? panel : shot.Origin.Y + shot.Size.Y; return Math.Clamp((feet.Y - floor) / MathF.Max(1, feet.Y - top.Y), 0, 1); }
        float Unseen(Vector3 q, Body w) { float c = Covered(q, w), u = Under(q, w); return (c > .2f ? 1.5f + c : c * .5f) + (u > .12f ? 2.4f + u * 2 : u * .5f); }
        // How much of each fighter the others hide, judging them by the oval each fills on screen, thickest in the middle, and whoever is in front by a slightly squarer one. More than a little is worse than turning the whole field, but never as bad as having no floor.
        Span<(Vector2 C, Vector2 R, float Deep)> seen = stackalloc (Vector2, Vector2, float)[4]; Span<bool> here = [true, twoOwn, true, twoFoe];
        static float Shared(in (Vector2 C, Vector2 R, float Deep) o, in (Vector2 C, Vector2 R, float Deep) by) { float hid = 0, all = 0; for (int i = -3; i <= 3; i++) for (int j = -3; j <= 3; j++) { var p = new Vector2(i, j) / 3; if (p.LengthSquared() > 1.05f) continue; float thick = 1.25f - p.LengthSquared(); all += thick; var d = (o.C + p * o.R - by.C) / (by.R * 1.16f); d *= d; if (d.LengthSquared() < 1) hid += thick; } return hid / all; }
        float Hidden(Span<Vector3> at, Vector3 f, Span<(Vector2 C, Vector2 R, float Deep)> seen, Span<bool> here)
        {
            if (behind <= .8f) return 0; for (int i = 0; i < 4; i++) if (here[i])
            {
                // Everyone faces across. Seen from an angle, length counts as width, and from above it counts as height too.
                var w = Who(i); var to = i < 2 ? f : -f; var c = at[i] + to * ((w.Front - w.Back) / 2) + new Vector3(0, w.Mid, 0); var see = c - cam; float deep = see.Length(); see /= deep; float along = (w.Front + w.Back) / 2, turn = see.X * to.Z - see.Z * to.X, flat = MathF.Sqrt(see.X * see.X + see.Z * see.Z), px = 0; if (!Project(shot, c, out var m) || !Project(shot, c + new Vector3(0, 1, 0), out var one)) return 9; px = (m.Y - one.Y) / MathF.Max(.3f, flat);
                float across = MathF.Sqrt(w.Side * w.Side * MathF.Max(0, 1 - turn * turn) + along * along * turn * turn), up = (w.High - w.Low) / 2 * flat; float lying = MathF.Sqrt(MathF.Max(0, 1 - turn * turn) * along * along + w.Side * w.Side * turn * turn) * MathF.Abs(see.Y); seen[i] = (m, new Vector2(across, MathF.Sqrt(up * up + lying * lying)) * px, deep);
            }
            float bad = 0; for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) if (i != j && here[i] && here[j] && seen[j].Deep < seen[i].Deep) { float c = Shared(seen[i], seen[j]); bad += c > .14f ? 1.3f + c * 2 : c * .4f; } return MathF.Min(bad, 4) + bad * .05f;
        }
        bool Edge(Vector3 q) => Floor(q.X, q.Z, q.Y + .6f, out var y, 3) && MathF.Abs(y - q.Y) < 1.6f;
        // Open, open but further from you, close together, and in file.
        for (int shape = 0; shape < 4; shape++)
        {
            // Sideways and forward from you, for each of the four. Alone, yours stands a step to the side so that you don't hide it.
            float room = shape < 2 ? 2.3f : 1.7f, side = shape < 2 ? .75f : .5f, z0 = shape switch { 0 => 1.2f, 1 => 2.8f, _ => .8f } + a, z1 = z0 + MathF.Max(own0.Front, own1.Front) + MathF.Max(foe0.Front, foe1.Front) + room;
            // Where wide or tall ones would hide those across from them, the rows slide apart sideways: yours to one side and theirs to the other, or a pair of yours round a pair of theirs.
            Vector2[] Rows(float slide)
            {
                if (shape == 3) { float Long(int i, bool front) => MathF.Max(front ? Who(i).Front : Who(i).Back, size[i / 2][i % 2 == 0 ? 0 : ^1]); float back = .5f + Long(1, false), first = twoOwn ? back + Long(1, true) + Long(0, false) + .2f : .5f + Long(0, false), f = first + Long(0, true) + Long(2, true) + room; return [new(0, first), new(0, back), new(0, f), new(0, f + Long(2, false) + Long(3, true) + .2f)]; }
                float gap = twoOwn ? side + (.3f - side) * slide : side, theirs = twoFoe ? foe0.Side + foe1.Side + gap : foe0.Side, open = twoOwn ? side + slide * theirs * .75f : side, c = twoOwn ? 0 : own0.Side + side; c += (twoOwn ? 0 : -theirs - .5f - c) * slide; return [new(twoOwn ? -own0.Side - open : own0.Side + side, z0), new(own1.Side + open, z0), new(c - (twoFoe ? foe0.Side + gap : 0), z1), new(c + foe1.Side + gap, z1)];
            }
            foreach (float turn in ways) for (int slid = 0; slid < (shape == 3 ? 1 : 4); slid++)
            {
                var at = Rows(slid / 3f); var mid = (Own: twoOwn ? (at[0] + at[1]) / 2 : at[0], Foe: twoFoe ? (at[2] + at[3]) / 2 : at[2]);
                var f = Vector3.Transform(ahead, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)); var right = new Vector3(-f.Z, 0, f.X); var o = foeAt is { } pin ? pin - f * mid.Foe.Y - right * mid.Foe.X : you; Vector3 On(Vector2 q) => o + right * q.X + f * q.Y; var field = new Field { Axis = f }; float bad = shape * .1f + slid * .12f, lo = 99999, hi = -99999; int lost = 0;
                float guess = 0; for (int i = 0; i < 4; i++) if (!(i == 1 && !twoOwn || i == 3 && !twoFoe)) guess += Unseen(On(at[i]) with { Y = you.Y }, Who(i)); Span<Vector3> stand = [On(at[0]) with { Y = you.Y }, On(at[1]) with { Y = you.Y }, On(at[2]) with { Y = you.Y }, On(at[3]) with { Y = you.Y }]; guess += Hidden(stand, f, seen, here); bad += guess; if (best is not null && bad >= best.Trouble) continue;
                for (int i = 0; i < 4; i++)
                {
                    if (i == 1 && !twoOwn || i == 3 && !twoFoe) continue; var q = On(at[i]); float near = foeAt is { } fp && i > 1 ? fp.Y : you.Y, r = size[i / 2][i % 2 == 0 ? 0 : ^1]; bool floor = Floor(q.X, q.Z, near + .9f, out var y, 3.8f) && MathF.Abs(y - near) < 2.4f; if (!floor) { bad += 30; lost++; y = near; if (best is not null && bad >= best.Trouble) break; } q.Y = y; field.Place[i / 2][i % 2] = q; lo = MathF.Min(lo, y); hi = MathF.Max(hi, y);
                    if (Vector2.Distance(Flat(q), Flat(you)) < r + .4f) bad += 5; foreach (var (p, w) in avoid) if (MathF.Abs(p.Y - y) < 2.5f && Vector2.Distance(Flat(q), Flat(p)) < r + w + .1f) bad += 4;
                }
                // Now that the real floor is known, look again.
                if (lost == 0) { for (int i = 0; i < 4; i++) if (!(i == 1 && !twoOwn || i == 3 && !twoFoe)) { stand[i] = field.Place[i / 2][i % 2]; bad += Unseen(stand[i], Who(i)); } bad += Hidden(stand, f, seen, here) - guess; }
                if (best is not null && bad >= best.Trouble) continue; if (!twoOwn) field.Place[0][1] = On(at[1]) with { Y = field.Place[0][0].Y }; if (!twoFoe) field.Place[1][1] = On(at[3]) with { Y = field.Place[1][0].Y }; if (hi - lo > 1.7f) bad += 3; for (int s = 0; s < 2; s++) field.Mid[s] = On(s == 0 ? mid.Own : mid.Foe) with { Y = (field.Place[s][0].Y + field.Place[s][(s == 0 ? twoOwn : twoFoe) ? 1 : 0].Y) / 2 };
                // From the middle, everyone's place has to be in the open with room behind them, and you have to be able to see it.
                var c = (field.Mid[0] + field.Mid[1]) / 2; if (!Floor(c.X, c.Z, c.Y + .5f, out var cy, 3) || MathF.Abs(cy - c.Y) > .8f) bad += 3; c.Y = MathF.Max(c.Y, cy);
                for (int i = 0; i < 4 && lost == 0 && (best is null || bad < best.Trouble); i++) { if (i == 1 && !twoOwn || i == 3 && !twoFoe) continue; var q = field.Place[i / 2][i % 2]; var d = q - c; if (!Clear(c + up, q + Vector3.Normalize(d) * (size[i / 2][i % 2 == 0 ? 0 : ^1] + .7f) + up)) bad += 5; if (!Clear(eye, q + up)) bad += 2; if (best is not null && bad >= best.Trouble) break;
                    // Nobody is put with their toes over an edge: there has to be floor a step further out, and to either side.
                    var on = Vector3.Normalize(d with { Y = 0 } + f * .001f) * (MathF.Min(1, size[i / 2][i % 2 == 0 ? 0 : ^1]) + .3f); if (!Edge(q + on) || !Edge(q + new Vector3(on.Z, 0, -on.X)) || !Edge(q - new Vector3(on.Z, 0, -on.X))) bad += 4; } if (lost == 0 && !Clear(eye, c + up)) bad += 2;
                if (slid > 0 && !twoOwn) { var line = field.Mid[1] - field.Mid[0]; line.Y = 0; if (line.LengthSquared() > .01f) field.Axis = Vector3.Normalize(line); } field.Trouble = bad; if (best is null || bad < best.Trouble) best = field; if (bad < 1) return best;
            }
        }
        // Nowhere is good. Whoever has no floor takes the nearest there is around you, steep or not, clear of everyone placed before.
        var taken = new List<(Vector3 P, float R)> { (you, .4f) }; for (int i = 0; i < 4; i++)
        {
            float r = size[i / 2][i % 2 == 0 ? 0 : ^1]; if (i == 1 && !twoOwn || i == 3 && !twoFoe) continue; var want = best!.Place[i / 2][i % 2]; bool Free(Vector3 q) => taken.All(t => Vector2.Distance(Flat(q), Flat(t.P)) > r + t.R + .15f); float dist = MathF.Max(r + 1, Vector2.Distance(Flat(want), Flat(you))), from = MathF.Atan2(want.X - you.X, want.Z - you.Z); Vector3? spot = null, bare = null;
            if (Free(want) && Floor(want.X, want.Z, want.Y + .5f, out var wy, 2)) spot = want with { Y = wy };
            for (int ring = 0; ring < 4 && spot is null; ring++) for (int n = 0; n < 16 && spot is null; n++) { float t = from + (n + 1) / 2 * (n % 2 == 0 ? -1 : 1) * MathF.PI / 8, d = MathF.Max(r + .6f, dist * (1 - ring * .2f)) + (ring == 3 ? dist : 0); var q = you + new Vector3(MathF.Sin(t) * d, 0, MathF.Cos(t) * d); if (!Free(q)) continue; bare ??= q; if (Floor(q.X, q.Z, you.Y + d * 1.8f, out var y, d * 3.6f)) spot = q with { Y = y }; }
            var at = spot ?? bare ?? want; best.Place[i / 2][i % 2] = at; taken.Add((at, r));
        }
        for (int s = 0; s < 2; s++) best!.Mid[s] = (s == 0 ? twoOwn : twoFoe) ? (best.Place[s][0] + best.Place[s][1]) / 2 : best.Place[s][0]; return best!;
    }
    /// <summary>Light on the ground under somebody, renewed every frame by whoever wants it there.</summary>
    public readonly List<(Actor A, uint Col, float Alpha)> Rings = new();
    void Ring(ImDrawListPtr dl, Actor a, uint col, float alpha)
    {
        const int N = 40; var c = a.Pos + a.Lean; c.Y = a.GroundY + .04f; float r = a.Radius * 1.05f + .22f; if (!Project(c, out var m)) return; Span<Vector2> p = stackalloc Vector2[N], q = stackalloc Vector2[N], inner = stackalloc Vector2[N], outer = stackalloc Vector2[N]; Span<bool> cut = stackalloc bool[N]; float px = Vector2.Distance(m, Project(c + new Vector3(0, 1, 0), out var top) ? top : m), far = Vector3.DistanceSquared(c, view.CameraPos);
        for (int i = 0; i < N; i++) { float t = i * MathF.Tau / N; var d = new Vector3(MathF.Sin(t), 0, MathF.Cos(t)); if (!Project(c + d * r, out p[i]) || !Project(c + d * (r + .025f), out q[i]) || !Project(c + d * (r - .09f), out inner[i]) || !Project(c + d * (r + .115f), out outer[i])) return; }
        // People stand in front of the light on the ground, not under it
        foreach (var l in host.Bodies) { if (Vector3.DistanceSquared(l.A, c) > 36 || Vector3.DistanceSquared(l.A with { Y = c.Y }, view.CameraPos) > far + r * r * 4 || !Project(l.A, out var u) || !Project(l.B, out var w)) continue; var e = w - u; float w2 = MathF.Max(1, e.LengthSquared()), thick = px * MathF.Max(l.Ra, l.Rb) * 1.15f; for (int i = 0; i < N; i++) { float t = Math.Clamp(Vector2.Dot(q[i] - u, e) / w2, 0, 1); if (Vector2.DistanceSquared(q[i], u + e * t) < thick * thick && Vector3.DistanceSquared(l.A with { Y = c.Y }, view.CameraPos) < Vector3.DistanceSquared(c + new Vector3(MathF.Sin(i * MathF.Tau / N), 0, MathF.Cos(i * MathF.Tau / N)) * r, view.CameraPos) + .1f) cut[i] = true; } }
        // A thin line in the middle that melts away to both sides.
        uint line = Ui.C(col, alpha * a.Fade * .7f), none = Ui.C(col, 0); var uv = ImGui.GetFontTexUvWhitePixel(); void Band(Vector2 a0, Vector2 a1, Vector2 b0, Vector2 b1, uint ca, uint cb) { dl.PrimReserve(6, 4); uint at = dl.VtxCurrentIdx; dl.PrimWriteVtx(a0, uv, ca); dl.PrimWriteVtx(a1, uv, ca); dl.PrimWriteVtx(b0, uv, cb); dl.PrimWriteVtx(b1, uv, cb); dl.PrimWriteIdx((ushort)at); dl.PrimWriteIdx((ushort)(at + 1)); dl.PrimWriteIdx((ushort)(at + 3)); dl.PrimWriteIdx((ushort)at); dl.PrimWriteIdx((ushort)(at + 3)); dl.PrimWriteIdx((ushort)(at + 2)); }
        for (int i = 0; i < N; i++) { int j = (i + 1) % N; if (cut[i] || cut[j]) continue; Band(inner[i], inner[j], p[i], p[j], none, line); Band(p[i], p[j], q[i], q[j], line, line); Band(q[i], q[j], outer[i], outer[j], line, none); }
    }

    public void Burst(Vector3 p, uint col, int n, float speed, float size = .06f, float life = .7f, int kind = 0, float gravity = 3)
    { for (int i = 0; i < n && sparks.Count < 500; i++) { float a = rng.NextSingle() * MathF.Tau, u = rng.NextSingle() * 2 - 1, r = MathF.Sqrt(1 - u * u); sparks.Add(new Spark { P = p, V = new Vector3(r * MathF.Cos(a), u * .6f + .5f, r * MathF.Sin(a)) * speed * (.4f + rng.NextSingle() * .8f), Life = life * (.6f + rng.NextSingle() * .6f), Max = life, Size = size * (.6f + rng.NextSingle() * .8f), Col = col, Kind = kind, Gravity = gravity }); } }
    public void Trail(Vector3 p, uint col, float size, float life = .35f) { if (sparks.Count < 500) sparks.Add(new Spark { P = p + new Vector3(rng.NextSingle() - .5f, rng.NextSingle() - .5f, rng.NextSingle() - .5f) * .1f, Life = life, Max = life, Size = size, Col = col }); }
    /// <summary>Words that rise and fade. With `over`, they are hidden whenever that kith is.</summary>
    public void Float(Vector3 p, string t, uint col, float size = 30, Actor? over = null) => floats.Add(new Floating { P = p, Text = t, Life = 1.3f, Col = col, Size = size, Over = over });
    public void Clear() { sparks.Clear(); floats.Clear(); Rings.Clear(); }

    /// <summary>The zone's light, for the old painter.</summary>
    RenderStyle Light() { var l = host.Light; return new RenderStyle { LightDir = l.SunDir, LightColor = l.SunColour, Ambient = l.Ambient, Alpha = 1 }; }
    static float Ease(float t) => t * t * (3 - 2 * t);
    KithPose Pose(Actor a) => new() { Time = (float)(Time % 3600), WalkSpeed = a.Pace, Stride = a.Stride + .001f, Swish = a.Swish + .001f, Flap = a.Flap + .001f, Attack = a.Attack < 0 ? 0 : a.Attack, Hurt = a.Reel, Faint = Ease(a.Faint), Seed = a.Seed, Body = a.Body };

    /// <summary>The list as it is, or a copy of anything else, so that nothing is allocated in play.</summary>
    List<Actor> Listed(IEnumerable<Actor> l) { if (l is List<Actor> done) return done; guests.Clear(); guests.AddRange(l); return guests; } readonly List<Actor> guests = new();
    public void Tick(IEnumerable<Actor> everyone, float dt)
    {
        Time += dt; step = dt; view = host.View; var actors = Listed(everyone); bool now = host.World is { Working: true }; if (now != layered) { layered = now; foreach (var a in actors) a.LookedAt = -99; }
        foreach (var a in actors)
        {
            if (a.Attack >= 0) { /* up to the blow in just the time it has, and home again at its own pace */ a.Attack += a.Attack < Joints.Lands ? MathF.Min(dt * (a.Strikes > 0 ? Joints.Lands / a.Strikes  : 1.6f), MathF.Max(1e-3f, Joints.Lands - a.Attack)) : dt * 1.9f; if (a.Attack >= 1) a.Attack = -1; } a.Hurt = MathF.Max(0, a.Hurt - dt * 3.2f); a.Flash = MathF.Max(0, a.Flash - dt * 4); a.Faint = Math.Clamp(a.Faint + (a.Fainting ? dt * 1.8f : -dt * 1.5f), 0, 1);
            if (!a.Moved && (a.Vel != default || a.Air)) Settle(a, dt); a.Moved = false; // changed its mind this frame: still finish the step
            // Turning on the spot takes little steps too. Three gaits, with some slack between them, keep the legs from flickering.
            if (!a.Turned) a.Spin = a.Want = 0; a.Turned = false; float pace = a.Air ? 0 : MathF.Max(a.Speed, MathF.Min(1.2f, MathF.Abs(a.Spin) * .35f)); a.Gait = pace > 2.7f || a.Gait == 2 && pace > 2.1f ? 2 : pace > .4f || a.Gait > 0 && pace > .2f ? 1 : 0; a.Pace += (pace - a.Pace) * MathF.Min(1, dt * 12); a.Stride = (a.Stride + pace * dt * 2.6f / MathF.Sqrt(MathF.Max(.35f, a.Radius * 2.2f))) % (MathF.Tau * 100);
            if (!a.Begun) { a.Begun = true; a.Swish = a.Seed * 16; a.Flap = a.Seed * 22; } float walk = Math.Clamp(a.Pace / 4, 0, 1), lunge = a.Attack > 0 ? MathF.Sin(a.Attack * MathF.PI) : 0; a.Swish = (a.Swish + KithRenderer.SwishRate(walk) * dt) % MathF.Tau; a.Flap = (a.Flap + KithRenderer.FlapRate(walk, lunge) * dt) % MathF.Tau; a.Reel = MathF.Min(a.Hurt, a.Reel + dt * 18);
            var mesh = KithModels.Get(a.Model); if (Rig.Of_(mesh) is { Jointed: true } rig) { a.Body ??= new(); a.Body.Wear(mesh); a.Body.Step(rig, new Doings { At = a.Pos + a.Lean, Yaw = a.Yaw, Scale = a.Scale, Ground = a.GroundY, Slope = a.Slope, Want = a.Want, Flying = (a.Flying || mesh.Hover > 0) && !a.Fainting, Asleep = a.Asleep, Grazing = a.Grazing, Attack = MathF.Max(0, a.Attack), Hurt = a.Reel, Faint = Ease(a.Faint) }, dt, a.Seed); }
            a.Sight += (a.SightTarget - a.Sight) * MathF.Min(1, dt * 9); a.Fade += ((a.Hidden ? 0 : 1) - a.Fade) * MathF.Min(1, dt * a.FadeRate);
            a.Worth = a.LookedAt >= 0 && (a.SightTarget >= .5f || a.Worth && a.SightTarget > 0); a.Word += ((a.Worth ? 1 : 0) - a.Word) * MathF.Min(1, dt * 9); a.Slope += ((a.Air ? default : a.SlopeTo) - a.Slope) * MathF.Min(1, dt * 7);
            if (a.Fade < .04f && !a.Fainting) a.Grow = 0; else if (a.Grow < 1) { if (a.Grow == 0 && !a.Hidden) Sprout(a); a.Grow = MathF.Min(1, a.Grow + dt * 2.4f); }
        }
        Watch(actors, dt);
        for (int i = sparks.Count - 1; i >= 0; i--) { var s = sparks[i]; s.Life -= dt; if (s.Life <= 0) { sparks[i] = sparks[^1]; sparks.RemoveAt(sparks.Count - 1); continue; } s.V.Y -= s.Gravity * dt; s.V *= 1 - dt * 1.5f; s.P += s.V * dt; sparks[i] = s; }
        for (int i = floats.Count - 1; i >= 0; i--) { var f = floats[i]; f.Life -= dt; f.P.Y += dt * .7f; if (f.Life <= 0) floats.RemoveAt(i); else floats[i] = f; }
    }

    // --- What scenery hides ---
    // A body is asked about at up to fifteen places, five across and three up, numbered from its lower left. The first three asked are its middle, top and feet.
    internal const int AllCells = 0x7FFF; const int Middle = 7, Head = 12, Feet = 2, Few = 1 << Middle | 1 << Head | 1 << Feet, Main = Few | 1 << 5 | 1 << 9; static readonly int[] asking = [Middle, Head, Feet, 5, 9, 6, 8, 11, 13, 1, 3, 10, 14, 0, 4]; bool layered; float step;
    Vector3 Cell(Actor a, int i) { var side = a.Pos + a.Lean - view.CameraPos; side = new(-side.Z, 0, side.X); float l = side.Length(); side = l < .01f ? default : side / l; var top = a.Top; float y = a.Pos.Y + a.Lean.Y; return new Vector3(top.X, y + (top.Y - y) * (.12f + i / 5 * .38f), top.Z) + side * ((i % 5 - 2) * .5f * a.Radius); }
    /// <summary>How strongly words over somebody's head should show: not at all while scenery hides them. Asking is what makes Stage look; nobody else costs a ray while the real renderer works.</summary>
    public float Words(Actor a) { a.Worded = Time; return a.Word; }

    /// <summary>Checks whether scenery hides anyone, one ray at a time, starting with whoever most needs it: newcomers, then those on screen, near, or moving.
    /// While the real renderer works this only decides about words. The old painter also asks about more places on anybody who is partly hidden, and leaves those undrawn.</summary>
    void Watch(List<Actor> actors, float dt)
    {
        credit = Math.Clamp(credit + RaysPerSecond * dt, -10, 12); spare = MathF.Min(2, spare + 8 * dt); var cam = view.CameraPos; int main = layered ? Few : Main, first = layered ? 3 : 5;
        for (int n = 0; n < 4; n++)
        {
            Actor? pick = null; float best = .12f; bool fresh = false;
            foreach (var a in actors)
            {
                if (a.Hidden && a.Fade < .05f || layered && Time - a.Worded > .5) continue; float d = Vector3.Distance(a.Pos, cam); if (d > 90) continue; if (a.LookedAt < 0) { pick = a; fresh = true; break; } float since = (float)(Time - a.LookedAt); if (since < .1f) continue;
                bool still = Vector3.DistanceSquared(cam, a.LookedFrom) + Vector3.DistanceSquared(a.Pos, a.LookedPos) < .02f, mixed = (a.Cells & main) is var c && c != 0 && c != main; bool shown = Project(view, a.Mid, out var s) && s.X > view.Origin.X - 80 && s.Y > view.Origin.Y - 80 && s.X < view.Origin.X + view.Size.X + 80 && s.Y < view.Origin.Y + view.Size.Y + 80;
                float need = since * (shown ? 1 : .12f) * (still && a.Settled ? .06f : 1) * (d < 16 ? 1.3f : d > 45 ? .5f : 1) * (mixed ? 2.5f : 1); if (need > best) { best = need; pick = a; }
            }
            if (pick is not { } p || !fresh && credit < 1 && spare < 1) return; if (!fresh && credit < 1) spare--; if (Vector3.DistanceSquared(cam, p.LookedFrom) + Vector3.DistanceSquared(p.Pos, p.LookedPos) >= .02f && p.Settled) { p.Settled = false; p.Next = 0; } p.LookedFrom = cam; p.LookedPos = p.Pos;
            if (fresh) { p.Cells = Clear(cam, Cell(p, Middle)) ? AllCells : 0; p.Sight = p.Word = p.Cells == 0 ? 0 : 1; p.Next = 1; p.Settled = false; if (p.CellVis is { } old) Array.Fill(old, p.Sight); }
            else
            {
                int i = asking[p.Next % 15], bit = 1 << i, was = p.Cells; p.Cells = Clear(cam, Cell(p, i)) ? was | bit : was & ~bit; int known = p.Cells & main; bool same = known == 0 || known == main;
                // Where nobody has looked yet, a place is only taken as seen if both what is beside it and what is level with it are.
                if (same) p.Cells = known == 0 ? 0 : AllCells; else if (p.Next < first && p.Cells != was) for (int k = 0; k < 15; k++) if ((main >> k & 1) == 0) { int up = k / 5 * 5 + 2, side = k % 5 < 2 ? 5 : k % 5 > 2 ? 9 : up; bool seen = (p.Cells >> up & 1) != 0 && (layered || (p.Cells >> side & 1) != 0); p.Cells = seen ? p.Cells | 1 << k : p.Cells & ~(1 << k); }
                if (++p.Next >= (same || layered ? first : 15)) { p.Next = 0; p.Settled = true; }
            }
            p.LookedAt = Time; p.SightTarget = ((p.Cells >> Middle & 1) * 2 + (p.Cells >> Head & 1) + (p.Cells >> Feet & 1)) / 4f;
        }
    }

    /// <summary>How many corners the last Draw painted with ImGui. None, while the real renderer works.</summary>
    public int Inked { get; private set; } const int MostPainted = 16;
    /// <summary>Only the land, without anybody of ours: FFXIV has the player fight, talk or work, and the meadow must not blink out for that.</summary>
    public void DrawLand(float dt, List<Vector4> walkers) { if (host.World is not { Working: true } layer) return; Time += dt; var v = view = host.View; var f = layer.Begin(); f.ViewProj = v.ViewProj; f.Eye = v.CameraPos; f.Hub = host.PlayerPos; f.Time = (float)(Time % 3600); f.Light = host.Light; f.Walkers.AddRange(walkers); f.Bare.AddRange(host.Obstacles); layer.Submit(f); }
    public void Draw(IEnumerable<Actor> everyone)
    {
        var actors = Listed(everyone); var v = view = host.View; order.Clear(); foreach (var a in actors) if (a.Alpha * a.Fade > .02f) { a.Far = Vector3.Distance(a.Pos, v.CameraPos); if (a.Far >= Farthest) continue; a.Shown = a.Alpha * a.Fade * Math.Clamp((Farthest - a.Far) / 20, 0, 1); order.Add(a); }
        Inked = 0; if (host.World is { Working: true } layer) { Fill(layer, v); return; }
        // The old way: painted over the finished picture, furthest first, with whatever scenery hides left out by guesswork.
        var dl = ImGui.GetBackgroundDrawList(); int before = dl.VtxBuffer.Size; dl.PushTextureID(ImGui.GetFontTexIdWhitePixel()); var style = Light(); var bodies = host.Bodies; foreach (var a in order) a.Key = a.Far; order.Sort(byKey);
        // Every kith costs this way of drawing dearly, so in a crowd only the nearest are shown, the last of them fading.
        if (order.Count > MostPainted) { float edge = order[MostPainted].Far; order.RemoveRange(MostPainted, order.Count - MostPainted); foreach (var a in order) a.Shown *= Math.Clamp((edge - a.Far) / 5, 0, 1); } order.Reverse();
        foreach (var p in Painters) p?.Invoke(dl, false); foreach (var (who, col, al) in Rings) Ring(dl, who, col, al * who.Sight);
        foreach (var a in order)
        {
            if (a.LookedAt < 0 && a.Model < KithModels.Lantern) continue; bool part = Uncover(a, out bool none); if (none) continue; var m = KithModels.Get(a.Model); float alpha = a.Shown;
            if (KithRenderer.BuildShadow(new Vector3(a.Pos.X + a.Lean.X, a.GroundY + .03f, a.Pos.Z + a.Lean.Z), m.Height * a.Scale * .44f * (1 - a.Faint * .3f) * Grown(a), alpha * .42f, v, bodies, shade)) { if (part) Cover(a, shade, v); Emit(dl, shade, host.ChatRect); } var st = style; st.Alpha = alpha; st.Prismatic = a.Prismatic; st.Elder = a.Elder; st.Flash = a.Flash; st.FlashColor = a.FlashColor; st.Dim = a.Dim; st.Bodies = bodies;
            if (KithRenderer.Build(m, Pose(a), Standing(a, m), v, st, a.Frame)) { if (part) Cover(a, a.Frame, v); Emit(dl, a.Frame, host.ChatRect); } Shimmer(a);
        }
        foreach (var s in sparks)
        {
            if (!Project(v, s.P, out var p) || !Project(v, s.P + new Vector3(0, s.Size, 0), out var q)) continue; float r = MathF.Min(40, Vector2.Distance(p, q)), al = Math.Clamp(s.Life / s.Max * 1.6f, 0, 1); if (r < .5f) continue;
            if (s.Kind == 1) { uint c = Ui.C(s.Col, al); dl.AddTriangleFilled(p + new Vector2(-r * .25f, 0), p + new Vector2(0, -r * 1.3f), p + new Vector2(r * .25f, 0), c); dl.AddTriangleFilled(p + new Vector2(-r * .25f, 0), p + new Vector2(r * .25f, 0), p + new Vector2(0, r * 1.3f), c); dl.AddTriangleFilled(p + new Vector2(0, -r * .25f), p + new Vector2(r * 1.3f, 0), p + new Vector2(0, r * .25f), c); dl.AddTriangleFilled(p + new Vector2(0, -r * .25f), p + new Vector2(0, r * .25f), p + new Vector2(-r * 1.3f, 0), c); }
            else if (s.Kind == 4) dl.AddCircleFilled(p, r, Ui.C(s.Col, al * .16f), 10);
            else { dl.AddCircleFilled(p, r * 1.9f, Ui.C(s.Col, al * .22f), 10); dl.AddCircleFilled(p, r, Ui.C(s.Col, al), 10); }
        }
        foreach (var p in Painters) p?.Invoke(dl, true);
        dl.PopTextureID(); Inked = dl.VtxBuffer.Size - before;
    }
    /// <summary>Hands a finished frame to ImGui, leaving `hole` (the chat window) clear.</summary>
    public static void Emit(ImDrawListPtr dl, MeshFrame f, Vector4 hole = default)
    {
        if (hole.Z > hole.X && f.Max.X > hole.X && f.Min.X < hole.Z && f.Max.Y > hole.Y && f.Min.Y < hole.W)
        {
            foreach (var (a, b) in new[] { (f.Min, new Vector2(f.Max.X, hole.Y)), (new Vector2(f.Min.X, hole.W), f.Max), (new Vector2(f.Min.X, hole.Y), new Vector2(hole.X, hole.W)), (new Vector2(hole.Z, hole.Y), new Vector2(f.Max.X, hole.W)) }) if (b.X > a.X && b.Y > a.Y) { dl.PushClipRect(a, b, true); Raw(dl, f); dl.PopClipRect(); }
        }
        else Raw(dl, f);
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)] static void Raw(ImDrawListPtr dl, MeshFrame f)
    {
        dl.PushTextureID(ImGui.GetFontTexIdWhitePixel()); var uv = ImGui.GetFontTexUvWhitePixel(); dl.PrimReserve(f.IndexCount, f.VertexCount); uint b = dl.VtxCurrentIdx; for (int i = 0; i < f.IndexCount; i++) dl.PrimWriteIdx((ushort)(b + f.Indices[i])); for (int i = 0; i < f.VertexCount; i++) dl.PrimWriteVtx(f.Pos[i], uv, f.Color[i]); dl.PopTextureID();
    }
    public void DrawFloats(Ui ui) { foreach (var f in floats) if ((f.Over is null || Words(f.Over) > .5f) && Project(f.P, out var p)) { float t = 1.3f - f.Life, pop = t < .12f ? .6f + t / .12f * .7f : MathF.Max(1, 1.3f - (t - .12f) * 2); ui.Text(f.Text, p - new Vector2(0, f.Size * ui.S * pop * .5f), f.Size * pop, f.Col, Math.Clamp(f.Life * 2.4f, 0, 1), .5f); } }

    readonly Dictionary<int, MeshFrame> portraits = new();
    /// <summary>A living portrait inside the interface.</summary>
    public void Portrait(ImDrawListPtr dl, Box b, int model, float yaw, bool prismatic, int slot, float alpha = 1, bool silhouette = false, float walk = 0)
    {
        if (!portraits.TryGetValue(slot, out var f)) portraits[slot] = f = new(); var m = KithModels.Get(model); var (cam, aim) = KithModels.Sitting(m); var v = new RenderView { CameraPos = cam, Origin = b.Min, Size = b.Max - b.Min, ViewProj = Matrix4x4.CreateLookAt(cam, aim, Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.60f, b.W / b.H, .05f, 100) };
        var st = new RenderStyle { LightDir = new(.5f, 1, .8f), LightColor = new(1.02f, .96f, .88f), Ambient = new(.60f, .60f, .70f), Alpha = alpha, Prismatic = prismatic, Flash = silhouette ? 1 : 0, FlashColor = new(.10f, .12f, .20f) }; if (!KithRenderer.Build(m, new KithPose { Time = (float)(Time % 3600), Seed = slot % 7, WalkSpeed = walk }, Matrix4x4.CreateRotationY(yaw), v, st, f)) return; dl.PushClipRect(b.Min, b.Max, true); Raw(dl, f); dl.PopClipRect();
    }
}
