using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public enum BattleKind { Wild, Rival, Elder, Duel }
/// <summary>What the player is choosing. Aim comes after a move, item or lantern that can go to more than one place.</summary>
public enum BattleMenu { Moves, Team, Items, Lanterns, Aim }
/// <summary>One of the four places on the field: who stands there, and what the screen shows of them right now.</summary>
public sealed class Spot
{
    public Actor A = new() { Fade = 0, Hidden = true }; public FighterView V = new(); /// <summary>Somebody able to fight stands here.</summary>
    public bool On; public Vector3 Place; /// <summary>Bars as shown, 0 to 1. Ghost lags behind Hp.</summary>
    public float Hp = 1, Ghost = 1, Stamina = 1; public string TraitName = ""; public float TraitAge = 9; /// <summary>How long ago it last acted, for the highlight.</summary>
    public float ActAge = 9; /// <summary>How long ago something last happened to it because of somebody else's move.</summary>
    public float HitAge = 9; public float HpNow => V.Hp / (float)Math.Max(1, V.MaxHp); public float StaminaNow => V.Stamina / (float)Math.Max(1, V.MaxStamina);
    // Who it is turned to while acting, a rush at somebody and back, and how long it has been lying down
    internal Actor? Toward; internal float Lands = .2f, Lying; internal Vector3 Leap; /// <summary>Seconds into a rush at somebody, or -1.</summary>
    public float Dash { get; internal set; } = -1;
}
/// <summary>A battle being acted out in the world. The rules engine (or the server, in duels) decides what happens; this shows it, and collects what you choose.</summary>
public sealed class Battle
{
    /// <summary>How much faster everything goes while hurrying.</summary>
    public const float Haste = 4;
    public BattleKind Kind; public BattleEngine? Engine; /// <summary>[side][slot], side 0 is yours.</summary>
    public readonly Spot[][] Spots = [[new(), new()], [new(), new()]];
    public Queue<BattleEvent> Queue = new(); public string Line = ""; public float LineAge, Wait, Shake, Outro = -1; public bool Paid, Warned, Finished; public int Result = -1;
    public WildSpawn? Wild; public Sight? Rival; public ElderInfo? Elder; public string FoeName = ""; public Vector3 Centre; public List<Kith> Foes = new(); public HashSet<int> Fought = new(), Down = new();
    /// <summary>The ground it is fought on: rows, middles and the way across. KeeperPlace is where a rival stands and watches.</summary>
    public Field Field = new(); /// <summary>In a duel, the team as the server knows it. Its moves can differ from those in your save.</summary>
    public List<Kith>? Sent; public IReadOnlyList<Kith> Mine => Sent ?? g.Save.Team; /// <summary>Kith from this battle that are already in your save, and what to announce about them once it is over.</summary>
    public readonly List<Kith> Kept = new(); public readonly List<(string, string)> News = new(); public Vector3? KeeperPlace;
    // --- Choosing ---
    public bool Choosing, MustSwap; /// <summary>Which of your two is being told what to do.</summary>
    public int Slot; public BattleMenu Menu; /// <summary>What you have chosen so far, one for each spot.</summary>
    public readonly BattleAction?[] Plan = new BattleAction?[2]; /// <summary>A move, item or lantern waiting for you to say who it goes to.</summary>
    public BattleAction? Pending; /// <summary>Your last choice has gone out, and the other Keeper is still thinking.</summary>
    public bool Waiting;
    readonly KithGame g; readonly bool[] alone = new bool[2]; readonly float[] sized = new float[2]; readonly Dictionary<int, (int Hp, int Max)> health = new(); readonly List<(float In, BattleEvent E)> soon = new(); string used = ""; /// <summary>Where it began: that is where a quest counts it, even if you leave before the last words.</summary>
    public readonly uint Land; public Battle(KithGame game) { g = game; Land = game.Host.Territory; }

    public Actor Ally => Spots[0][0].A; public Actor Foe => Spots[1][0].A; public Spot At(int side, int slot) => Spots[side][slot]; public IEnumerable<Spot> All => Spots.SelectMany(s => s);
    /// <summary>The spot a target number means, seen from your side: 0 and 1 yours, 2 and 3 theirs.</summary>
    public Spot Target(int t) => Spots[t / 2 % 2][t % 2];
    /// <summary>Whether this spot of yours is empty and somebody has to step in.</summary>
    public bool Vacant(int slot) => Engine?.NeedsSwap(0, slot) ?? !Spots[0][slot].On && Bench().Any(i => Plan[1 - slot]?.Index != i || Spots[0][1 - slot].On);
    /// <summary>Whether this spot of yours has something to choose. One that can only catch its breath has not, unless you might want to leave.</summary>
    public bool Wants(int slot) => MustSwap ? Vacant(slot) : Spots[0][slot].On && !(Winded(slot) && (Kind != BattleKind.Wild || Spots[0][1 - slot].On && !Winded(1 - slot)));
    bool Winded(int slot) => Spots[0][slot] is { On: true, V.Spent: true } s && (s.V.Conditions.Any(c => c.Status == Status.Rooted) || !Bench().Any()) && !g.CanHelp(this, slot);
    /// <summary>Team places that could step in now.</summary>
    public IEnumerable<int> Bench() { for (int i = 0; i < Mine.Count && i < (Engine?.TeamSize(0) ?? 6); i++) if (HpOf(i).Hp > 0 && !Spots[0].Any(s => s.On && s.V.TeamIndex == i)) yield return i; }
    public (int Hp, int Max) HpOf(int i) { if (Engine is not null) return i < Engine.TeamSize(0) ? Engine.MemberHp(0, i) : i < g.Save.Team.Count ? (g.Save.Team[i].Hp, KithFactory.MaxHp(g.Save.Team[i])) : (0, 1); if (i < 0 || i >= Mine.Count) return (0, 1); if (health.TryGetValue(i, out var h)) return Down.Contains(i) ? (0, h.Max) : h; var k = KithFactory.Clone(Mine[i]); k.Level = 50; int m = KithFactory.MaxHp(k); return (Down.Contains(i) ? 0 : m, m); }
    public Kith? KithAt(int slot) => Spots[0][slot].V is { Species: > 0 } v && v.TeamIndex < Mine.Count ? Mine[v.TeamIndex] : null;
    /// <summary>Spots a move could go to, as target numbers.</summary>
    public List<int> Aims(int slot, Move m) { var l = new List<int>(); foreach (int t in new[] { 2, 3 }) if (Target(t).On && m.Aim is Aim.Foe or Aim.Any or Aim.BothFoes or Aim.AllOthers or Aim.Everyone) l.Add(t); if (Spots[0][1 - slot].On && m.Aim is Aim.Any or Aim.Ally or Aim.OwnSide or Aim.AllOthers or Aim.Everyone) l.Add(1 - slot); if (m.Aim is Aim.Self or Aim.OwnSide or Aim.Everyone) l.Add(slot); return l; }

    public static void Dress(Actor a, FighterView v) { float grew = a.Model == v.Species && a.Scale is > .85f and < 1.15f ? a.Scale : 1; /* a wild one keeps its own size */ a.Model = v.Species; a.Prismatic = v.Prismatic; a.Elder = v.Elder; a.Scale = v.Elder ? Actor.Grand(v.Species) : grew; a.Fainting = false; a.Faint = 0; }
    public void Push(IEnumerable<BattleEvent> ev) { foreach (var e in ev) Queue.Enqueue(e); Choosing = Waiting = false; Menu = BattleMenu.Moves; Pending = null; }
    /// <summary>Asks what to do next, or gets on with it when there is nothing to decide.</summary>
    public void Ask(bool swap)
    {
        MustSwap = swap; Plan[0] = Plan[1] = null; Pending = null; Menu = swap ? BattleMenu.Team : BattleMenu.Moves; Waiting = false;
        if (swap) { var bench = Bench().ToList(); if (bench.Count <= Spots[0].Count(s => !s.On)) { int n = 0; for (int i = 0; i < 2; i++) if (n < bench.Count && Vacant(i)) Plan[i] = new() { Type = ActionType.Swap, Index = bench[n++] }; g.Submit(this); return; } }
        else for (int side = 0; side < 2; side++) alone[side] = Spots[side].Count(s => s.On) == 1;
        if (!Wants(0) && !Wants(1)) { g.Submit(this); return; } Choosing = true; Slot = Wants(0) ? 0 : 1;
    }

    // --- Every frame ---
    public void Tick(float dt)
    {
        float real = dt; if (g.Hurry) dt *= Haste; LineAge += dt; Shake = MathF.Max(0, Shake - dt * 3);
        for (int side = 0; side < 2; side++) for (int i = 0; i < 2; i++)
        {
            var s = Spots[side][i]; s.TraitAge += dt; s.ActAge += dt; s.HitAge += dt; s.Hp += Math.Clamp(s.HpNow - s.Hp, -dt * 1.9f, dt * 1.9f); s.Ghost += (s.HpNow - s.Ghost) * MathF.Min(1, dt * 2.5f); s.Stamina += Math.Clamp(s.StaminaNow - s.Stamina, -dt * 2, dt * 2); if (s.V.Species == 0) continue;
            // The worn out lie still a moment, then fade and leave the spot free. An Elder stays, to have the last word.
            if (s.A.Fainting && !s.A.Elder && (s.Lying += dt) > 1) s.A.Hidden = true; Rush(s, dt); Take(side, i, s, MathF.Min(.1f, real * (g.Hurry ? 2 : 1))); if (s.On && !s.A.Hidden) foreach (var c in s.V.Conditions) g.Fx.Linger(c.Status, s.A, dt);
        }
        Mark(); for (int i = soon.Count - 1; i >= 0; i--) { var (t, e) = soon[i]; if ((t -= dt) > 0) { soon[i] = (t, e); continue; } soon.RemoveAt(i); Hit(e); }
        if ((Wait -= dt) > 0) return; while (Queue.Count > 0) { Play(Queue.Dequeue()); if (Wait > 0) return; } if (Result >= 0) { Finished = true; return; }
        if (Engine is null || Engine.Over || Choosing) return; if (Engine.NeedsSwap(1) && !Engine.NeedsSwap(0)) Push(Engine.Resolve(null, Engine.ChooseAi(1))); else Ask(Engine.NeedsSwap(0));
    }
    /// <summary>Light on the ground: under whoever is acting and whoever it reaches, and while you choose, under the kith you are choosing for and those you could aim at.</summary>
    void Mark()
    {
        var r = g.Stage.Rings; r.Clear(); if (Choosing) { if (MustSwap) return; var me = Spots[0][Slot]; if (me.On) r.Add((me.A, Theme.MarkTurn, .8f)); if (Menu == BattleMenu.Aim) foreach (int t in g.AimSpots(this)) if (Target(t).A != me.A) r.Add((Target(t).A, t < 2 ? Theme.MarkFriend : Theme.MarkFoe, .75f)); return; }
        foreach (var s in All) if (s.V.Species > 0 && !s.A.Hidden) { if (s.ActAge < 1.1f) r.Add((s.A, 0xFFD36A, .85f * MathF.Min(1, (1.1f - s.ActAge) * 4))); else if (s.HitAge < .8f) r.Add((s.A, 0xFF7A5C, .7f * MathF.Min(1, (.8f - s.HitAge) * 4))); }
    }
    /// <summary>A rush at somebody: there by the time the blow lands, then back to its place.</summary>
    static void Rush(Spot s, float dt)
    {
        if (s.Dash < 0) { s.A.Lean = default; return; } s.Dash += dt; float t = s.Dash / s.Lands, back = (s.Dash - s.Lands - .07f) / .34f; if (back >= 1) { s.Dash = -1; s.A.Lean = default; return; } float f = back > 0 ? 1 - back * back * (3 - 2 * back) : MathF.Min(1, t) is var q ? q * q * (1.6f - .6f * q) : 0; s.A.Lean = s.Leap * f + new Vector3(0, MathF.Sin(MathF.PI * f) * .22f, 0);
    }
    /// <summary>Walks a fighter to its place, then keeps it facing across. Nobody shuffles about once they have fallen.</summary>
    void Take(int side, int slot, Spot s, float dt)
    {
        var a = s.A; if (a.Fainting || a.Hidden) { g.Stage.Settle(a, dt); return; } var goal = s.Place; var you = g.Host.PlayerPos; static Vector3 Level(Vector3 v) => v with { Y = 0 };
        // Left alone, it comes to the middle. Yours stops short of standing right in front of you.
        if (alone[side]) { var to = Level(Field.Mid[side] - s.Place); float l = to.Length(), go = side == 1 ? l : l - Body.Of(a.Model, a.Scale).Side - .55f; if (go > .1f) goal += to / l * go; } var off = Level(goal - you); float need = a.Radius + .45f; if (off.Length() < need) goal = you + (off.LengthSquared() < .01f ? side == 0 ? Field.Axis : -Field.Axis : Vector3.Normalize(off)) * need;
        // If you are in the way it goes round you, wide enough not to brush past.
        var path = Level(goal - a.Pos); bool there = path.Length() < .3f; if (!there) { var to = Level(you - a.Pos); float t = Math.Clamp(Vector3.Dot(to, path) / path.LengthSquared(), 0, 1); var miss = path * t - to; if (miss.Length() < a.Radius + .5f && (t > 0 || to.Length() < need)) { var aside = Vector3.Normalize(new Vector3(path.Z, 0, -path.X)); goal = you + aside * (Vector3.Dot(miss, aside) < 0 ? -1 : 1) * (a.Radius + .9f); } }
        g.Stage.Move(a, there && a.Speed < .5f ? a.Pos : goal, 5.5f, dt); if (!there) return; bool busy = s.Toward is { } && s.ActAge < 1; a.Face(busy ? s.Toward!.Pos : a.Pos + Field.Axis * (side == 0 ? 5 : -5), dt, busy ? 12 : 6);
    }
    /// <summary>Now that it is known who fights, finds everybody a place that suits their real bodies, and remembers the widest, so that a wider kith stepping in can be given more room.</summary>
    public void Measured(float own, float foe)
    {
        // A duel begins before the other Keeper's kith have been named.
        static Body[] Bodies(IEnumerable<Kith> l) => l.Take(2).Select(k => Body.Of(k.Species, k.Elder ? Actor.Grand(k.Species) : 1)).ToArray(); bool duel = Kind == BattleKind.Duel; (sized[0], sized[1]) = g.Stage.Fit(Field, duel ? null : Bodies(Mine.Where(k => k.Hp > 0)), duel ? null : Bodies(Foes));
    }
    void MakeRoom(int side, Spot s, float wide)
    {
        float more = MathF.Min(2, wide - sized[side]); if (more < .12f) return; var o = s.Place - Field.Mid[side]; o.Y = 0; var q = s.Place + (o.LengthSquared() < .01f ? default : Vector3.Normalize(o) * more) + Field.Axis * (side == 0 ? -more : more); var up = new Vector3(0, .8f, 0);
        if (g.Stage.Floor(q.X, q.Z, s.Place.Y + .6f, out var y, 2) && MathF.Abs(y - s.Place.Y) < 1.2f && g.Stage.Clear(s.Place + up, new Vector3(q.X, y, q.Z) + up)) s.Place = new(q.X, y, q.Z);
    }

    // --- Telling the story ---
    void Say(string t) { if (t.Length > 0) { Line = t; LineAge = 0; } }
    static bool Acts(EventKind k) => k is EventKind.Use or EventKind.Rest or EventKind.Switch or EventKind.Throw or EventKind.Overexert or EventKind.TurnEnd or EventKind.NeedSwap or EventKind.End;
    /// <summary>Takes out of the queue whatever happens to others at the same moment, such as one move landing on two. What happens to any one kith always stays in order.</summary>
    List<BattleEvent> Together(BattleEvent e)
    {
        var got = new List<BattleEvent>(); var met = new HashSet<(int, int)> { (e.Side, e.Slot) };
        foreach (var x in Queue) { if (Acts(x.Kind)) break; bool same = x.Kind == e.Kind && x.MoveKey == e.MoveKey && x.Status == e.Status && x.Stat == e.Stat && Math.Sign(x.Value) == Math.Sign(e.Value) && (e.Kind != EventKind.Damage || e.MoveKey != "" || e.Status != Status.None); if (met.Add((x.Side, x.Slot)) && same) got.Add(x); }
        if (got.Count > 0) Queue = new(Queue.Where(x => !got.Contains(x))); return got;
    }
    /// <summary>Everybody a move is about to reach, as they stand on the field.</summary>
    List<Actor> Reach(BattleEvent e, Move m)
    {
        var l = new List<Actor>(); if (e.TargetSide < 0) return l; void Add(int side, int slot) { if (slot is 0 or 1 && Spots[side][slot].On && !l.Contains(Spots[side][slot].A)) l.Add(Spots[side][slot].A); } Add(e.TargetSide, e.TargetSlot); if (BattleEngine.Picks(m)) return l;
        if (m.Aim is Aim.BothFoes or Aim.AllOthers or Aim.Everyone) { Add(1 - e.Side, 0); Add(1 - e.Side, 1); } if (m.Aim is Aim.AllOthers or Aim.OwnSide or Aim.Everyone) Add(e.Side, 1 - e.Slot); if (m.Aim is Aim.OwnSide or Aim.Everyone) Add(e.Side, e.Slot); return l;
    }
    void See(BattleEvent e) { if (e.View is null) return; At(e.Side, e.Slot).V = e.View; if (e.Side == 0) health[e.View.TeamIndex] = (e.View.Hp, e.View.MaxHp); }
    /// <summary>One blow, change or condition arriving at one kith.</summary>
    void Hit(BattleEvent e)
    {
        See(e); var s = At(e.Side, e.Slot); var a = s.A; var h = g.Host; if (s.ActAge > .05f && e.Kind != EventKind.Faint) s.HitAge = 0;
        switch (e.Kind)
        {
            case EventKind.Damage:
                {
                    bool big = e.Multiplier > 1.1f, small = e.Multiplier < .9f; a.Hurt = 1; a.Flash = .8f; a.FlashColor = Vector3.One; g.Fx.Land(e.MoveKey == "" ? null : GameData.GetMove(e.MoveKey), a, e.Value, e.Multiplier); if (e.Value > 0) g.Stage.Float(a.Mid + new Vector3(0, a.Radius * .4f, 0), e.Value.ToString(), big ? 0xFFD24Au : small ? 0xC9C2B4u : Ui.Cream, big ? 46 : small ? 26 : 34);
                    if (big || small) g.Stage.Float(a.Mid - new Vector3(0, a.Radius * .15f, 0), big ? "Weak spot!" : "Barely", big ? 0xFFD24Au : 0xC9C2B4u, 20); Shake = MathF.Max(Shake, big ? 1 : .4f); break;
                }
            case EventKind.Heal: if (e.Value > 0) { g.Stage.Float(a.Top, "+" + e.Value, Ui.Green); g.Stage.Burst(a.Mid, Ui.Green, 12, 1.2f, .06f, 1, 1, -1); h.Play(Sfx.Rest); } break;
            case EventKind.StaminaChange: if (e.Value != 0) { g.Stage.Burst(a.Mid, 0x9BD3F0, 10, 1.1f, .06f, .9f, 1, e.Value > 0 ? -1 : 2); g.Stage.Float(a.Top, $"{e.Value:+0;-0} stamina", 0x9BD3F0, 22); h.Play(e.Value > 0 ? Sfx.Guard : Sfx.Soft); } break;
            case EventKind.Blocked: g.Stage.Float(a.Top, e.Status == Status.Veiled ? "missed" : "can't act", Ui.Dim, 26); h.Play(Sfx.Soft); break;
            case EventKind.Status: a.Flash = .5f; a.FlashColor = new(.8f, .6f, 1); g.Fx.Condition(e.Status, a, false); break; case EventKind.StatusEnd: g.Fx.Condition(e.Status, a, true); break;
            case EventKind.StatChange: if (e.Value == 0) break; g.Stage.Burst(a.Mid, e.Value > 0 ? 0xFFC65Au : 0x7F8FC8u, 14, 1.3f, .06f, .9f, 1, e.Value > 0 ? -2 : 3); g.Stage.Float(a.Top, $"{e.Stat} {e.Value:+0;-0}", e.Value > 0 ? 0xFFC65Au : 0x9FB0E8u, 22); h.Play(e.Value > 0 ? Sfx.Guard : Sfx.Soft); break;
            case EventKind.Faint: a.Fainting = true; s.On = false; s.Lying = 0; if (e.Side == 0) Down.Add(s.V.TeamIndex); else if (Kind != BattleKind.Duel) g.Seen(s.V.Species); h.Play(Sfx.Faint); break;
        }
    }
    void Play(BattleEvent e)
    {
        foreach (var (_, late) in soon) Hit(late); soon.Clear(); var s = At(e.Side, e.Slot); var a = s.A; var h = g.Host; float x = 0;
        switch (e.Kind)
        {
            case EventKind.Use:
                {
                    See(e); var m = GameData.GetMove(e.MoveKey); used = e.Text; bool join = Queue.TryPeek(out var n) && n.Kind == EventKind.TeamUp; Actor? pal = null;
                    // The kith beside it joins in: both light up together, before the move goes off.
                    if (join) { Queue.Dequeue(); See(n!); var p = At(n!.Side, n.Slot); p.ActAge = 0; p.A.Attack = 0; pal = p.A; used += " " + n.Text; }
                    Say(used); a.Attack = 0; s.ActAge = 0; var to = Reach(e, m); s.Toward = to.FirstOrDefault(t => t != a); x = MathF.Max(.12f, g.Fx.Cast(m, a, to, join)); /* a rush arrives with the blow; anything thrown leaves with it */ a.Strikes = m.Kind == MoveKind.Physical ? x : Math.Clamp(g.Fx.Leaves, .14f, x); if (pal is not null) pal.Strikes = a.Strikes; if (e.Side == 0) Fought.Add(s.V.TeamIndex);
                    if (m.Kind == MoveKind.Physical && to.Where(t => t != a).ToList() is { Count: > 0 } far) { Vector3 mid = default; float r = 0; foreach (var t in far) { mid += t.Pos / far.Count; r = MathF.Max(r, t.Radius); } var d = mid - a.Pos; float len = MathF.Sqrt(d.X * d.X + d.Z * d.Z), go = MathF.Min(6, len - (far.Count > 1 ? a.Radius * .5f + .3f : a.Radius + r - .1f) - /* it throws itself the last bit */ (a.Body is null ? 0 : Joints.Reaches(KithModels.Get(a.Model).Height) * a.Scale * .6f)); if (go > .1f) { s.Leap = d * (go / len); s.Lands = x; s.Dash = 0; } } break;
                }
            case EventKind.Damage or EventKind.Heal or EventKind.StaminaChange or EventKind.Blocked or EventKind.Status or EventKind.StatusEnd or EventKind.StatChange or EventKind.Faint:
                {
                    var more = Together(e); Hit(e); float after = .09f; foreach (var q in more) { soon.Add((after, q)); after += .09f; } var told = more.Select(q => q.Text).Prepend(e.Text).Where(t => t != "").Distinct().ToList();
                    // Who used what stays on screen next to how well it went. When it went differently for two, the words over their heads say so.
                    if (e.Kind == EventKind.Damage && e.MoveKey != "") { if (told.Count == 1 && (more.Count == 0 || more.All(q => q.Text == e.Text))) Say(used + " " + told[0]); } else if (told.Count > 0) Say(string.Join(" ", told)); bool falls = Queue.TryPeek(out var n) && n.Kind == EventKind.Faint;
                    x = e.Kind switch { EventKind.Damage => falls ? .6f : told.Count > 0 ? 1.05f : .85f, EventKind.Faint => 1f, EventKind.StatusEnd => told.Count > 0 ? .55f : 0, EventKind.Heal => told.Count > 0 ? .7f : .35f, EventKind.Blocked => .75f, _ => .65f }; if (told.Count > 1) x += .3f; break;
                }
            case EventKind.Overexert: See(e); Say(e.Text); a.Hurt = 1; if (e.Value > 0) g.Stage.Float(a.Mid, e.Value.ToString(), Ui.Red, 34); h.Play(Sfx.Soft); x = .75f; break;
            case EventKind.Rest: See(e); Say(e.Text); s.ActAge = 0; s.Toward = null; if (e.Value > 0) g.Stage.Burst(a.Mid, 0x9BD3F0, 10, 1.1f, .06f, .9f, 1, -1); h.Play(Sfx.Guard); x = .65f; break;
            case EventKind.TeamUp: See(e); Say(e.Text); a.Flash = .6f; a.FlashColor = new(1, .9f, .5f); h.Play(Sfx.Kindle); x = .6f; break;
            case EventKind.Trait: See(e); Say(e.Text); if (GameData.Traits.TryGetValue(e.MoveKey, out var tr)) { s.TraitName = tr.Name; s.TraitAge = 0; } a.Flash = .35f; a.FlashColor = new(1, .9f, .6f); h.Play(Sfx.Soft); x = .7f; break;
            case EventKind.Switch: Say(e.Text); if (e.View is not null) StepIn(e, s); x = e.Text == "" ? .25f : .8f; break;
            case EventKind.Throw: See(e); Say(e.Text); s.HitAge = 0; { float r = h.PlayerRot; x = g.Lamp.Throw(e.MoveKey, h.PlayerPos + new Vector3(MathF.Sin(r) * .35f - MathF.Cos(r) * .25f, 1.3f, MathF.Cos(r) * .35f + MathF.Sin(r) * .25f), a, e.Critical); } break;
            case EventKind.Flicker: Say(e.Text); x = g.Lamp.Flicker(e.Value); break; case EventKind.BreakFree: See(e); Say(e.Text); x = g.Lamp.BreakFree(); break;
            case EventKind.Bonded: See(e); Say(e.Text); s.On = false; x = g.Lamp.Stay(); a.Hidden = true; g.Keep(this, 1); break;
            case EventKind.Text: Say(e.Text); x = 1; break; case EventKind.TurnEnd: See(e); break; case EventKind.End: See(e); Say(e.Text); Result = e.Result; x = e.Text == "" ? .2f : .9f; break;
        }
        Wait = x;
    }
    /// <summary>Somebody takes a spot: walking on if they were already here, or fading in as they step forward. Whoever stood there before fades away.</summary>
    void StepIn(BattleEvent e, Spot s)
    {
        var v = e.View!; var a = s.A; bool here = s.V.Species == 0 && !a.Hidden && a.Fade > .3f && a.Model == v.Species && a.Prismatic == v.Prismatic;
        if (!here) { if (s.V.Species > 0) g.Depart(a); s.A = a = new Actor { Model = v.Species, Prismatic = v.Prismatic, Seed = (v.TeamIndex * 3.7f + v.Species) % 10, Fade = 0 }; } Dress(a, v); a.Hidden = false; MakeRoom(e.Side, s, Body.Of(a.Model, a.Scale).Side);
        if (!here) { var from = s.Place + Field.Axis * (e.Side == 0 ? -.9f : .9f); if (!g.Stage.Floor(from.X, from.Z, s.Place.Y + .5f, out var y, 2) || MathF.Abs(y - s.Place.Y) > .8f || !g.Stage.Clear(s.Place + new Vector3(0, .7f, 0), new Vector3(from.X, y + .7f, from.Z)) || Vector2.Distance(new(from.X, from.Z), new(g.Host.PlayerPos.X, g.Host.PlayerPos.Z)) < a.Radius + .4f) from = s.Place; else from.Y = y; g.Stage.Warp(a, from); a.Yaw = MathF.Atan2(Field.Axis.X, Field.Axis.Z) + (e.Side == 0 ? 0 : MathF.PI); g.Stage.Burst(a.Mid, 0xFFD98A, 22, 2.2f, .07f, .8f, 1, 0); g.Host.Play(Sfx.Kindle); }
        See(e); s.On = true; s.Toward = null; s.Dash = -1; s.Lying = 0; s.ActAge = s.HitAge = 9; alone[e.Side] = false; s.Ghost = s.Hp = s.HpNow; s.Stamina = s.StaminaNow; if (e.Side == 1) g.Seen(v.Species, v.Prismatic);
    }
}
