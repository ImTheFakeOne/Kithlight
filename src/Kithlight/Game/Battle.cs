using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public enum BattleKind { Wild, Rival, Elder, Duel }
/// <summary>A battle being acted out in the world. The rules engine (or the server, in duels) decides what happens; this shows it.</summary>
public sealed class Battle
{
    public BattleKind Kind; public BattleEngine? Engine; public Actor Ally = null!, Foe = null!; public FighterView You = new(), Them = new(); public Queue<BattleEvent> Queue = new(); public string Line = ""; public float LineAge, Wait, Shake, GhostYou = 1, GhostThem = 1, Outro = -1, HpYou = 1, HpThem = 1; public bool Paid, Warned; public string TraitName = ""; public float TraitAge = 9; public int TraitSide; public bool Choosing, MustSwap, Finished, EndNoted; public int Result = -1;
    public WildSpawn? Wild; public Sight? Rival; public ElderInfo? Elder; public string FoeName = ""; public Vector3 Centre, AllySpot, FoeSpot; public List<Kith> Foes = new(); public int Menu; public float Out; public HashSet<int> Fought = new(), Down = new(); BattleEvent? shot; float shotT;
    readonly KithGame g; public Battle(KithGame game) => g = game;
    public Actor Of(int side) => side == 0 ? Ally : Foe; public FighterView ViewOf(int side) => side == 0 ? You : Them;

    public static void Dress(Actor a, FighterView v) { a.Model = v.Species; a.Prismatic = v.Prismatic; a.Elder = v.Elder; a.Scale = v.Elder ? 2.1f : 1; a.Fainting = false; a.Faint = 0; }
    public void Push(IEnumerable<BattleEvent> ev) { foreach (var e in ev) Queue.Enqueue(e); Choosing = false; Menu = 0; }

    public void Tick(float dt)
    {
        if (g.Hurry) dt *= 2.4f; LineAge += dt; TraitAge += dt; HpYou += Math.Clamp(You.Hp / (float)Math.Max(1, You.MaxHp) - HpYou, -dt * 1.9f, dt * 1.9f); HpThem += Math.Clamp(Them.Hp / (float)Math.Max(1, Them.MaxHp) - HpThem, -dt * 1.9f, dt * 1.9f); Shake = MathF.Max(0, Shake - dt * 3); GhostYou += (You.Hp / (float)Math.Max(1, You.MaxHp) - GhostYou) * MathF.Min(1, dt * 2.5f); GhostThem += (Them.Hp / (float)Math.Max(1, Them.MaxHp) - GhostThem) * MathF.Min(1, dt * 2.5f);
        Take(Ally, AllySpot, Foe, dt); Take(Foe, FoeSpot, Ally, dt);
        if (shot is not null)
        {
            shotT += dt * 3.2f; var m = GameData.GetMove(shot.MoveKey); var from = Of(shot.Side).Mid; var to = Of(1 - shot.Side).Mid; uint c = KithModels.ElementColor(m.Element);
            if (m.Kind == MoveKind.Mystic) { float t = Math.Clamp(shotT / .95f, 0, 1); var p = Vector3.Lerp(from, to, t) + new Vector3(0, MathF.Sin(t * MathF.PI) * .5f, 0); for (int i = 0; i < 2; i++) g.Stage.Trail(p, c, m.Power >= 90 ? .16f : .09f); }
            if (m.Kind == MoveKind.Support) g.Stage.Trail(Of(shot.Side).Pos + new Vector3(MathF.Cos(shotT * 14) * Of(shot.Side).Radius * 1.3f, shotT * 1.2f, MathF.Sin(shotT * 14) * Of(shot.Side).Radius * 1.3f), c, .07f, .6f); if (shotT >= 1) shot = null;
        }
        if ((Wait -= dt) > 0) return;
        if (Queue.Count > 0) { Play(Queue.Dequeue()); return; }
        if (Result >= 0 && !Finished) { Finished = true; return; }
        if (Engine is not null && !Engine.Over && !Choosing)
        {
            if (Engine.NeedsSwap(1) && !Engine.NeedsSwap(0)) { Push(Engine.Resolve(null, Engine.ChooseAi(1))); return; } MustSwap = Engine.NeedsSwap(0); Choosing = true; Menu = MustSwap ? 1 : 0;
        }
    }
    /// <summary>Walks a fighter to its place, then keeps it facing the other. Nobody shuffles about once they have fallen.</summary>
    void Take(Actor a, Vector3 spot, Actor other, float dt) { if (a.Fainting) { g.Stage.Settle(a, dt); return; } var d = spot - a.Pos; d.Y = 0; bool there = d.Length() < .3f; g.Stage.Move(a, there && a.Speed < .5f ? a.Pos : spot, 5.5f, dt); if (there) a.Face(other.Pos, dt, 6); }
    void Say(string t) { if (t.Length > 0) { Line = t; LineAge = 0; } }
    void Play(BattleEvent e)
    {
        var a = Of(e.Side); var h = g.Host; Say(e.Text); if (e.View is not null && e.Kind is not EventKind.Switch) { if (e.Side == 0) You = e.View; else Them = e.View; } float x = 0;
        switch (e.Kind)
        {
            case EventKind.Use: { var m = GameData.GetMove(e.MoveKey); a.Attack = 0; shot = e; shotT = 0; h.Play(m.Kind == MoveKind.Physical ? Sfx.Step : Sfx.Cast); x = m.Kind == MoveKind.Support ? .6f : m.Kind == MoveKind.Mystic ? .32f : .2f; if (e.Side == 0) Fought.Add(You.TeamIndex); break; }
            case EventKind.Damage: { a.Hurt = 1; a.Flash = .8f; a.FlashColor = Vector3.One; bool big = e.Multiplier > 1.1f || e.Critical, small = e.Multiplier < .9f && !e.Critical; uint c = e.MoveKey == "" ? 0xE8A05C : KithModels.ElementColor(GameData.GetMove(e.MoveKey).Element); g.Stage.Burst(a.Mid, c, big ? 26 : 13, big ? 3.4f : 2.2f, big ? .09f : .06f); if (e.Critical) g.Stage.Burst(a.Mid, 0xFFFFFF, 14, 4, .10f, .5f, 1, 0); g.Stage.Float(a.Mid + new Vector3(0, a.Radius * .4f, 0), e.Value.ToString() + (e.Critical ? "!" : ""), big ? 0xFFD24Au : small ? 0xC9C2B4u : Ui.Cream, big ? 46 : small ? 26 : 34); h.Play(big ? Sfx.WeakSpot : small ? Sfx.Soft : Sfx.Hit); Shake = big ? 1 : .4f; x = e.Text == "" ? .52f : .8f; break; }
            case EventKind.Heal: if (e.Value > 0) { g.Stage.Float(a.Top, "+" + e.Value, Ui.Green); g.Stage.Burst(a.Mid, Ui.Green, 12, 1.2f, .06f, 1, 1, -1); h.Play(Sfx.Rest); } x = e.Text == "" ? .3f : .75f; break;
            case EventKind.Guard: a.Flash = .5f; a.FlashColor = new(.6f, .85f, 1); g.Stage.Burst(a.Mid, 0x9BD3F0, 10, 1.4f, .06f, .6f); h.Play(Sfx.Guard); x = .6f; break; case EventKind.Status: a.Flash = .5f; a.FlashColor = new(.8f, .6f, 1); g.Stage.Burst(a.Mid, Ui.StatusColor(e.View?.Status ?? Status.None), 14, 1.5f); x = .75f; break;
            case EventKind.StatChange: g.Stage.Burst(a.Mid, e.Value > 0 ? 0xFFC65Au : 0x7F8FC8u, 14, 1.3f, .06f, .9f, 1, e.Value > 0 ? -2 : 3); h.Play(e.Value > 0 ? Sfx.Guard : Sfx.Soft); x = .7f; break; case EventKind.Miss: g.Stage.Float(a.Top, "miss", Ui.Dim, 26); x = .7f; break;
            case EventKind.Trait: if (GameData.Traits.TryGetValue(e.MoveKey, out var tr)) { TraitName = tr.Name; TraitAge = 0; TraitSide = e.Side; } a.Flash = .35f; a.FlashColor = new(1, .9f, .6f); h.Play(Sfx.Soft); x = .75f; break;
            case EventKind.Faint: a.Fainting = true; if (e.Side == 0) Down.Add(You.TeamIndex); h.Play(Sfx.Faint); x = .95f; if (e.Side == 1 && Kind != BattleKind.Duel) g.Seen(Them.Species); break;
            case EventKind.Switch: if (e.View is not null) { if (e.Side == 0) { You = e.View; GhostYou = HpYou = You.Hp / (float)Math.Max(1, You.MaxHp); } else { Them = e.View; GhostThem = HpThem = Them.Hp / (float)Math.Max(1, Them.MaxHp); g.Seen(e.View.Species, e.View.Prismatic); } Dress(a, e.View); a.Hidden = false; if (!(Kind is BattleKind.Wild or BattleKind.Elder && e.Side == 1)) { a.Fade = 0; g.Stage.Burst(a.Mid, 0xFFD98A, 22, 2.2f, .07f, .8f, 1, 0); h.Play(Sfx.Kindle); } } x = LineAge < .01f && Queue.Count > 0 && Queue.Peek().Kind == EventKind.Switch ? .55f : .8f; break;
            case EventKind.Trust: h.Play(Sfx.Kindle); a.Flash = .5f; a.FlashColor = new(1, .85f, .45f); for (int i = 0; i < 14; i++) g.Stage.Trail(Vector3.Lerp(h.PlayerPos + new Vector3(0, 1.2f, 0), a.Mid, i / 13f), 0xFFC65A, .07f, .5f + i * .03f); g.Stage.Burst(a.Mid, 0xFFC65A, 16, 1.2f, .07f, 1.1f, 1, -1); g.Stage.Float(a.Top, $"+{e.Value} trust", Ui.Gold, 28); x = 1f; break;
            case EventKind.Bonded: h.Play(Sfx.Bond); g.Stage.Burst(a.Mid, 0xFFE08A, 60, 3, .09f, 1.6f, 1, 0); x = 1.9f; break; case EventKind.Text: x = 1; break; case EventKind.End: Result = e.Result; x = e.Text == "" ? .2f : .9f; break;
        }
        Wait = x;
    }
}
