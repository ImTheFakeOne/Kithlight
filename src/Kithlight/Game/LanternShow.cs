using System.Numerics; using Kithlight.Core;
namespace Kithlight.Game;

/// <summary>A lantern being thrown to a wild kith, from the hand to the moment it stays or breaks free. The battle calls these in order as events play, and waits as long as each says.</summary>
public sealed class LanternShow(Stage stage, IGameHost host)
{
    /// <summary>The lantern itself while it is in the world, to be drawn with everyone else.</summary>
    public Actor? Prop { get; private set; } Actor? kith; string key = "paper";
    /// <summary>Each returns how many seconds to wait before the next event.</summary>
    public float Throw(string lantern, Vector3 hand, Actor to, bool bright) { key = lantern; kith = to; host.Play(Sfx.Kindle); for (int i = 0; i < 14; i++) stage.Trail(Vector3.Lerp(hand, to.Mid, i / 13f), Lanterns.Get(key).Colour, .07f, .5f + i * .03f); to.Hidden = true; return 1; }
    public float Flicker(int n) { host.Play(Sfx.Click); if (kith is { } a) stage.Burst(a.Mid, Lanterns.Get(key).Colour, 8, .8f, .07f, .7f, 1, -1); return .9f; }
    public float BreakFree() { host.Play(Sfx.Soft); if (kith is { } a) { a.Hidden = false; a.Fade = .2f; stage.Burst(a.Mid, Lanterns.Get(key).Colour, 24, 2.6f); } Prop = null; return .9f; }
    public float Stay() { host.Play(Sfx.Bond); if (kith is { } a) stage.Burst(a.Mid, 0xFFE08A, 60, 3, .09f, 1.6f, 1, 0); Prop = null; return 1.9f; }
    public void Tick(float dt) { }
    /// <summary>Clears everything at once, when a battle ends early.</summary>
    public void Clear() { Prop = null; if (kith is { } a) a.Hidden = false; kith = null; }
}
