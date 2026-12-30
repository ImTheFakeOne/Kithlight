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
    public float ActAge = 9; public float HpNow => V.Hp / (float)Math.Max(1, V.MaxHp); public float StaminaNow => V.Stamina / (float)Math.Max(1, V.MaxStamina);
}
/// <summary>A battle being acted out in the world. The rules engine (or the server, in duels) decides what happens; this shows it, and collects what you choose.</summary>
public sealed class Battle
{
    public BattleKind Kind; public BattleEngine? Engine; /// <summary>[side][slot], side 0 is yours.</summary>
    public readonly Spot[][] Spots = [[new(), new()], [new(), new()]];
    public Queue<BattleEvent> Queue = new(); public string Line = ""; public float LineAge, Wait, Shake, Outro = -1; public bool Paid, Warned, Finished; public int Result = -1;
    public WildSpawn? Wild; public Sight? Rival; public ElderInfo? Elder; public string FoeName = ""; public Vector3 Centre; public List<Kith> Foes = new(); public HashSet<int> Fought = new(), Down = new();
    // --- Choosing ---
    public bool Choosing, MustSwap; /// <summary>Which of your two is being told what to do.</summary>
    public int Slot; public BattleMenu Menu; /// <summary>What you have chosen so far, one for each spot.</summary>
    public readonly BattleAction?[] Plan = new BattleAction?[2]; /// <summary>A move, item or lantern waiting for you to say who it goes to.</summary>
    public BattleAction? Pending;
    BattleEvent? shot; float shotT; readonly KithGame g; public Battle(KithGame game) => g = game;

    public Actor Ally => Spots[0][0].A; public Actor Foe => Spots[1][0].A; public Spot At(int side, int slot) => Spots[side][slot]; public IEnumerable<Spot> All => Spots.SelectMany(s => s);
    /// <summary>The spot a target number means, seen from your side: 0 and 1 yours, 2 and 3 theirs.</summary>
    public Spot Target(int t) => Spots[t / 2 % 2][t % 2];
    /// <summary>Whether this spot of yours has something to choose.</summary>
    public bool Wants(int slot) => MustSwap ? Engine?.NeedsSwap(0, slot) ?? !Spots[0][slot].On && Bench().Any(i => Plan[1 - slot]?.Index != i) : Spots[0][slot].On;
    /// <summary>Team places that could step in now.</summary>
    public IEnumerable<int> Bench() { for (int i = 0; i < g.Save.Team.Count && i < 6; i++) if (HpOf(i).Hp > 0 && !Spots[0].Any(s => s.On && s.V.TeamIndex == i)) yield return i; }
    public (int Hp, int Max) HpOf(int i) { if (Engine is not null) return i < Engine.TeamSize(0) ? Engine.MemberHp(0, i) : (0, 1); if (Spots[0].FirstOrDefault(s => s.V.TeamIndex == i && s.V.Species > 0) is { } s) return (s.V.Hp, s.V.MaxHp); var k = KithFactory.Clone(g.Save.Team[i]); k.Level = 50; int m = KithFactory.MaxHp(k); return (Down.Contains(i) ? 0 : m, m); }
    public Kith? KithAt(int slot) => Spots[0][slot].V is { Species: > 0 } v && v.TeamIndex < g.Save.Team.Count ? g.Save.Team[v.TeamIndex] : null;
    /// <summary>Spots a move could go to, as target numbers.</summary>
    public List<int> Aims(int slot, Move m) { var l = new List<int>(); foreach (int t in new[] { 2, 3 }) if (Target(t).On && m.Aim is Aim.Foe or Aim.Any or Aim.BothFoes or Aim.AllOthers or Aim.Everyone) l.Add(t); if (Spots[0][1 - slot].On && m.Aim is Aim.Any or Aim.Ally or Aim.OwnSide or Aim.AllOthers or Aim.Everyone) l.Add(1 - slot); if (m.Aim is Aim.Self or Aim.OwnSide or Aim.Everyone) l.Add(slot); return l; }

    public static void Dress(Actor a, FighterView v) { a.Model = v.Species; a.Prismatic = v.Prismatic; a.Elder = v.Elder; a.Scale = v.Elder ? 2.1f : 1; a.Fainting = false; a.Faint = 0; }
    public void Push(IEnumerable<BattleEvent> ev) { foreach (var e in ev) Queue.Enqueue(e); Choosing = false; Menu = BattleMenu.Moves; Pending = null; }
    public void Ask(bool swap) { MustSwap = swap; Plan[0] = Plan[1] = null; Pending = null; Choosing = true; Slot = Wants(0) ? 0 : 1; Menu = swap ? BattleMenu.Team : BattleMenu.Moves; }

    public void Tick(float dt)
    {
        if (g.Hurry) dt *= 2.4f; LineAge += dt; Shake = MathF.Max(0, Shake - dt * 3);
        foreach (var s in All) { s.TraitAge += dt; s.ActAge += dt; s.Hp += Math.Clamp(s.HpNow - s.Hp, -dt * 1.9f, dt * 1.9f); s.Ghost += (s.HpNow - s.Ghost) * MathF.Min(1, dt * 2.5f); s.Stamina += Math.Clamp(s.StaminaNow - s.Stamina, -dt * 2, dt * 2); }
        for (int side = 0; side < 2; side++) for (int i = 0; i < 2; i++) if (Spots[side][i] is { V.Species: > 0 } s) Take(s.A, s.Place, Centre + (Centre - s.Place), dt);
        if (shot is not null)
        {
            shotT += dt * 3.2f; var m = GameData.GetMove(shot.MoveKey); var from = At(shot.Side, shot.Slot).A; var to = shot.TargetSide >= 0 ? At(shot.TargetSide, shot.TargetSlot).A : from; uint c = KithModels.ElementColor(m.Element);
            if (m.Kind == MoveKind.Mystic) { float t = Math.Clamp(shotT / .95f, 0, 1); var p = Vector3.Lerp(from.Mid, to.Mid, t) + new Vector3(0, MathF.Sin(t * MathF.PI) * .5f, 0); for (int i = 0; i < 2; i++) g.Stage.Trail(p, c, m.Power >= 90 ? .16f : .09f); }
            if (m.Kind == MoveKind.Support) g.Stage.Trail(from.Pos + new Vector3(MathF.Cos(shotT * 14) * from.Radius * 1.3f, shotT * 1.2f, MathF.Sin(shotT * 14) * from.Radius * 1.3f), c, .07f, .6f); if (shotT >= 1) shot = null;
        }
        if ((Wait -= dt) > 0) return; if (Queue.Count > 0) { Play(Queue.Dequeue()); return; } if (Result >= 0 && !Finished) { Finished = true; return; }
        if (Engine is not null && !Engine.Over && !Choosing) { if (Engine.NeedsSwap(1) && !Engine.NeedsSwap(0)) { Push(Engine.Resolve(null, Engine.ChooseAi(1))); return; } Ask(Engine.NeedsSwap(0)); }
    }
    /// <summary>Walks a fighter to its place, then keeps it facing across. Nobody shuffles about once they have fallen.</summary>
    void Take(Actor a, Vector3 spot, Vector3 look, float dt) { if (a.Fainting || a.Hidden) { g.Stage.Settle(a, dt); return; } var d = spot - a.Pos; d.Y = 0; bool there = d.Length() < .3f; g.Stage.Move(a, there && a.Speed < .5f ? a.Pos : spot, 5.5f, dt); if (there) a.Face(look, dt, 6); }
    void Say(string t) { if (t.Length > 0) { Line = t; LineAge = 0; } }
    void Play(BattleEvent e)
    {
        var s = At(e.Side, e.Slot); var a = s.A; var h = g.Host; Say(e.Text); if (e.View is not null && e.Kind is not EventKind.Switch) s.V = e.View; float x = 0;
        switch (e.Kind)
        {
            case EventKind.Use: { var m = GameData.GetMove(e.MoveKey); a.Attack = 0; s.ActAge = 0; shot = e; shotT = 0; h.Play(m.Kind == MoveKind.Physical ? Sfx.Step : Sfx.Cast); x = m.Kind == MoveKind.Support ? .6f : m.Kind == MoveKind.Mystic ? .32f : .2f; if (e.Side == 0) Fought.Add(s.V.TeamIndex); break; }
            case EventKind.Damage: { a.Hurt = 1; a.Flash = .8f; a.FlashColor = Vector3.One; bool big = e.Multiplier > 1.1f, small = e.Multiplier < .9f; uint c = e.MoveKey == "" ? 0xE8A05C : KithModels.ElementColor(GameData.GetMove(e.MoveKey).Element); g.Stage.Burst(a.Mid, c, big ? 26 : 13, big ? 3.4f : 2.2f, big ? .09f : .06f); g.Stage.Float(a.Mid + new Vector3(0, a.Radius * .4f, 0), e.Value.ToString(), big ? 0xFFD24Au : small ? 0xC9C2B4u : Ui.Cream, big ? 46 : small ? 26 : 34); h.Play(big ? Sfx.WeakSpot : small ? Sfx.Soft : Sfx.Hit); Shake = big ? 1 : .4f; x = e.Text == "" ? .5f : .75f; break; }
            case EventKind.Overexert: a.Hurt = 1; g.Stage.Float(a.Mid, e.Value.ToString(), Ui.Red, 34); h.Play(Sfx.Soft); x = .8f; break;
            case EventKind.Heal: if (e.Value > 0) { g.Stage.Float(a.Top, "+" + e.Value, Ui.Green); g.Stage.Burst(a.Mid, Ui.Green, 12, 1.2f, .06f, 1, 1, -1); h.Play(Sfx.Rest); } x = e.Text == "" ? .3f : .7f; break;
            case EventKind.Rest or EventKind.StaminaChange: if (e.Value != 0) g.Stage.Burst(a.Mid, 0x9BD3F0, 10, 1.1f, .06f, .9f, 1, -1); s.ActAge = 0; h.Play(Sfx.Guard); x = .6f; break;
            case EventKind.Blocked: g.Stage.Float(a.Top, "no effect", Ui.Dim, 26); x = .7f; break; case EventKind.TeamUp: a.Flash = .6f; a.FlashColor = new(1, .9f, .5f); g.Stage.Burst(a.Mid, 0xFFE08A, 18, 1.8f, .07f, .8f, 1, 0); h.Play(Sfx.Kindle); x = .6f; break;
            case EventKind.Status: a.Flash = .5f; a.FlashColor = new(.8f, .6f, 1); g.Stage.Burst(a.Mid, Ui.StatusColor(e.Status), 14, 1.5f); x = .7f; break; case EventKind.StatusEnd: x = e.Text == "" ? 0 : .5f; break;
            case EventKind.StatChange: g.Stage.Burst(a.Mid, e.Value > 0 ? 0xFFC65Au : 0x7F8FC8u, 14, 1.3f, .06f, .9f, 1, e.Value > 0 ? -2 : 3); h.Play(e.Value > 0 ? Sfx.Guard : Sfx.Soft); x = .55f; break;
            case EventKind.Trait: if (GameData.Traits.TryGetValue(e.MoveKey, out var tr)) { s.TraitName = tr.Name; s.TraitAge = 0; } a.Flash = .35f; a.FlashColor = new(1, .9f, .6f); h.Play(Sfx.Soft); x = .7f; break;
            case EventKind.Faint: a.Fainting = true; s.On = false; if (e.Side == 0) Down.Add(s.V.TeamIndex); h.Play(Sfx.Faint); x = .9f; if (e.Side == 1 && Kind != BattleKind.Duel) g.Seen(s.V.Species); break;
            case EventKind.Switch: if (e.View is not null) { bool walkOn = !s.On && a.Model == e.View.Species && !a.Hidden && a.Fade > .3f; s.V = e.View; s.On = true; s.Ghost = s.Hp = s.HpNow; s.Stamina = s.StaminaNow; if (e.Side == 1) g.Seen(e.View.Species, e.View.Prismatic); if (!walkOn) { if (a.Pos == default || Vector3.Distance(a.Pos, s.Place) > 14 || a.Hidden) g.Stage.Warp(a, s.Place); a.Fade = 0; g.Stage.Burst(a.Mid, 0xFFD98A, 22, 2.2f, .07f, .8f, 1, 0); h.Play(Sfx.Kindle); } Dress(a, e.View); a.Hidden = false; } x = e.Text == "" ? .25f : .8f; break;
            case EventKind.Throw: h.Play(Sfx.Kindle); for (int i = 0; i < 14; i++) g.Stage.Trail(Vector3.Lerp(h.PlayerPos + new Vector3(0, 1.2f, 0), a.Mid, i / 13f), Lanterns.Get(e.MoveKey).Colour, .07f, .5f + i * .03f); a.Hidden = true; x = 1f; break;
            case EventKind.Flicker: h.Play(Sfx.Click); g.Stage.Burst(a.Mid, Lanterns.Get(e.MoveKey).Colour, 8, .8f, .07f, .7f, 1, -1); x = .9f; break;
            case EventKind.BreakFree: h.Play(Sfx.Soft); a.Hidden = false; a.Fade = .2f; g.Stage.Burst(a.Mid, Lanterns.Get(e.MoveKey).Colour, 24, 2.6f); x = .9f; break;
            case EventKind.Bonded: h.Play(Sfx.Bond); s.On = false; a.Hidden = true; g.Stage.Burst(a.Mid, 0xFFE08A, 60, 3, .09f, 1.6f, 1, 0); x = 1.9f; break; case EventKind.Text: x = 1; break; case EventKind.End: Result = e.Result; x = e.Text == "" ? .2f : .9f; break;
        }
        Wait = x;
    }
}
