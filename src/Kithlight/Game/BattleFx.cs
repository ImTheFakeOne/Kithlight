using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>What moves and conditions look and sound like in the world.</summary>
public sealed class BattleFx(Stage stage, IGameHost host)
{
    /// <summary>Starts a move. Returns how many seconds until it lands.</summary>
    public float Cast(Move m, Actor from, IReadOnlyList<Actor> to, bool teamedUp) { host.Play(m.Kind == MoveKind.Physical ? Sfx.Step : Sfx.Cast); uint c = KithModels.ElementColor(m.Element); foreach (var t in to) if (m.Kind != MoveKind.Physical && t != from) for (int i = 0; i < 12; i++) stage.Trail(Vector3.Lerp(from.Mid, t.Mid, i / 11f), c, .09f, .2f + i * .03f); return m.Kind == MoveKind.Support ? .6f : m.Kind == MoveKind.Mystic ? .32f : .2f; }
    /// <summary>A hit lands. Move is null for hurt that comes from a condition, recoil or a trait.</summary>
    public void Land(Move? m, Actor on, int damage, float multiplier) { bool big = multiplier > 1.1f, small = multiplier < .9f; stage.Burst(on.Mid, m is null ? 0xE8A05C : KithModels.ElementColor(m.Element), big ? 26 : 13, big ? 3.4f : 2.2f, big ? .09f : .06f); host.Play(big ? Sfx.WeakSpot : small ? Sfx.Soft : Sfx.Hit); }
    /// <summary>A condition begins or ends.</summary>
    public void Condition(Status s, Actor on, bool gone) { if (!gone) stage.Burst(on.Mid, Ui.StatusColor(s), 14, 1.5f); }
    /// <summary>Called every frame for each fighter with a condition, for something small and lasting around it.</summary>
    public void Linger(Status s, Actor on, float dt) { }
    public void Tick(float dt) { }
    public void Clear() { }
}
