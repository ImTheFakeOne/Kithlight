using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>A lantern being thrown to a wild kith, from the hand to the moment it stays or breaks free. The battle calls these in order as events play, and waits as long as each says.</summary>
public sealed class LanternShow
{
    enum Act { None, Fly, Open, Gather, Hang, Sway, Burst, Stay }
    const float Fly = .6f, Open = .32f, Gather = .68f, Big = 1.75f; readonly Stage stage; readonly IGameHost host; readonly Motes fx;
    Act act; float t, clock, length = 1, lean; int sent; int sway; bool bright, rang; Vector3 hand, hook; Actor? kith; string key = "paper"; uint c, d;
    /// <summary>The lantern itself while it is in the world, to be drawn with everyone else.</summary>
    public Actor? Prop { get; private set; } public int Alive => fx.Count; public int Peak => fx.Peak;
    public LanternShow(Stage stage, IGameHost host) { this.stage = stage; this.host = host; fx = new(stage, host, 120); stage.Painters[1] = Draw; }

    /// <summary>Each returns how many seconds to wait before the next event.</summary>
    public float Throw(string lantern, Vector3 hand, Actor to, bool bright)
    {
        Clear(); key = lantern; kith = to; this.hand = hand; this.bright = bright; c = Lanterns.Get(key).Colour; d = Ui.Mix(c, 0xFFFFFF, .7f); act = Begin(Act.Fly);
        var back = hand - to.Pos; back.Y = 0; back = back.LengthSquared() > .01f ? Vector3.Normalize(back) : Vector3.UnitZ; var side = new Vector3(back.Z, 0, -back.X); hook = to.Pos + back * (to.Radius * .7f + .2f) + side * (to.Radius + .4f); hook.Y = to.GroundY + Math.Clamp((to.Top.Y - to.GroundY) * .95f, 1.15f, 1.9f);
        Prop = new Actor { Model = KithModels.LanternModel(key), Pos = hand, Yaw = MathF.Atan2(back.X, back.Z), Stretch = .2f, GroundY = to.GroundY, Grounded = true, Fade = 1, Seed = 1, Dim = .5f }; if (bright) host.Play(Sfx.LanternBright); else host.Play(Sfx.LanternThrow); sent = 0; return Fly + Open + Gather + .15f;
    }
    Act Begin(Act a) { t = 0; rang = false; return a; }
    float Tall => KithModels.Get(KithModels.LanternModel(key)).Height;
    /// <summary>Hangs the lantern from a point, leaning about its handle.</summary>
    void Hang(Vector3 at, float scale, float stretch, float tilt, float dim) { if (Prop is not { } p) return; p.Scale = scale; p.Stretch = stretch; p.Tilt = tilt; p.Dim = dim; float h = Tall * scale * stretch; p.Pos = at - Vector3.Transform(new Vector3(0, h, 0), Matrix4x4.CreateRotationZ(tilt) * Matrix4x4.CreateRotationY(p.Yaw)); }
    Vector3 Heart => Prop is { } p ? Vector3.Lerp(p.Pos, hook, .45f) : hook;
    static float Smooth(float x) { x = Math.Clamp(x, 0, 1); return x * x * (3 - 2 * x); } static float Spring(float x) => 1 - MathF.Exp(-6 * x) * MathF.Cos(x * 10);
    /// <summary>Whatever was still under way is taken as done.</summary>
    void Arrive() { if (kith is { } a && act is Act.Fly or Act.Open or Act.Gather) { kith!.Hidden = true; kith.Fade = 0; } }

    public float Flicker(int n) { Arrive(); act = Begin(Act.Sway); sway = Math.Clamp(n, 1, 3); sent = 0; length = bright ? 1.25f : .72f + sway * .14f; host.Play(sway == 1 ? Sfx.Flicker1 : sway == 2 ? Sfx.Flicker2 : Sfx.Flicker3); return length + .14f + sway * .09f; }
    public float BreakFree()
    {
        Arrive(); act = Begin(Act.Burst); host.Play(Sfx.BreakFree); var at = Heart; if (kith is { } a)
        {
            a.Hidden = false; a.Fade = 0; for (int i = 0; i < 26; i++) { var to = a.Pos + new Vector3(fx.R() * a.Radius * .9f, (.1f + .85f * fx.U()) * (a.Top.Y - a.Pos.Y), fx.R() * a.Radius * .9f); fx.Send(i % 4 == 0 ? Shape.Star : Shape.Glow, at, to, .7f * fx.R(), .07f + .04f * fx.U(), .34f + .16f * fx.U(), c, d, fx.U() * .08f, .7f, 3); }
        }
        fx.Add(Shape.Star, at, default, .75f, .26f, c, 0xFFFFFF, end: 1.4f, spin: 2); if (Prop is { } q) fx.Add(Shape.Ground, new(at.X, q.GroundY + .06f, at.Z), default, 1.7f, .45f, c, d); for (int i = 0; i < 12; i++) { var o = fx.Out(.25f); fx.Add(Shape.Streak, at, o * 5.5f, .04f, .34f, c, 0xFFFFFF, drag: 3.5f); }
        for (int i = 0; i < 10; i++) fx.Add(Shape.Fold, at, fx.Out(.7f) * (1.5f + fx.U()), .06f + .05f * fx.U(), 1, c, Ui.Mix(c, 0x5A3018, .45f), 4.5f, 1.4f, .9f, fx.U() * 6, 6 * fx.R()); for (int i = 0; i < 4; i++) fx.Add(Shape.Smoke, at, fx.Out(.8f) * .5f, .14f, .7f, 0x6A6070, 0, -.5f, end: 2, alpha: .5f); return 1;
    }
    public float Stay()
    {
        Arrive(); act = Begin(Act.Stay); host.Play(Sfx.Stay); kith = null; var at = Heart; fx.Add(Shape.Glow, at, default, .5f, .9f, 0xFFB84A, 0xFFF3C8, end: 1.6f, alpha: .8f, hold: fx.Behind(at)); var foot = new Vector3(at.X, Prop?.GroundY + .06f ?? at.Y, at.Z); for (int i = 0; i < 3; i++) fx.Add(Shape.Ground, foot, default, 1.3f + i * .8f, .75f, i == 1 ? c : 0xFFD27A, 0xFFF6DC, wait: .05f + i * .2f); fx.Add(Shape.Star, at, default, .7f, .7f, 0xFFD27A, 0xFFFFFF, end: 1.7f, spin: .5f, hold: fx.Behind(at)); fx.Reach(Shape.Shaft, foot, foot + new Vector3(0, 3.2f, 0), .3f, .9f, 0xFFD27A, 0xFFF6DC, .05f, .7f);
        for (int i = 0; i < 22; i++) { float a = i * 2.4f; var o = new Vector3(MathF.Cos(a), 0, MathF.Sin(a)); fx.Add(i % 3 == 0 ? Shape.Glow : Shape.Star, at + o * .2f, o * (1.1f + fx.U()) + new Vector3(0, 1.3f + fx.U(), 0), .06f + .05f * fx.U(), .9f + .4f * fx.U(), i % 2 == 0 ? 0xFFD27A : c, 0xFFFBEA, 1.2f, 1.6f, .4f, 0, 1.5f, .06f + fx.U() * .2f); } return 1.9f;
    }
    /// <summary>Lets out a mote each time `t` passes another of `n` even steps of `over` seconds.</summary>
    bool Due(float over, int n) { if (sent >= n || t < over * (sent + .5f) / n) return false; sent++; return true; }

    /// <summary>While this kith is in the light, its plate steps aside so the lantern can be seen.</summary>
    public bool Holds(Actor a) => Prop is not null && kith == a;
    public void Tick(float dt)
    {
        clock += dt; fx.Tick(dt); if (act == Act.None || Prop is not { } p) return; t += dt; float calm = MathF.Sin(clock * 2.1f) * .05f; var at = Heart;
        switch (act)
        {
            case Act.Fly:
            {
                float k = MathF.Min(1, t / Fly); Vector3 On(float x) => Vector3.Lerp(hand, hook, x) + new Vector3(0, MathF.Sin(x * MathF.PI) * (.75f + Vector3.Distance(hand, hook) * .09f), 0); p.Scale = 1.15f + .3f * k; p.Stretch = .24f; p.Dim = bright ? -.4f : .2f; p.Pos = On(k); p.Tilt = t * 13; while (Due(Fly, bright ? 34 : 18))
                {
                    float x = (sent - .5f) / (bright ? 34 : 18); var q = On(x); if (!bright) fx.Add(sent % 4 == 0 ? Shape.Star : Shape.Glow, q, fx.Out() * .2f, .055f, .4f, c, d); else { float r = x * 24; var o = new Vector3(MathF.Cos(r) * .7f, MathF.Sin(r), MathF.Sin(r) * .4f) * .24f * (sent % 2 == 0 ? 1 : -1); fx.Add(sent % 3 == 0 ? Shape.Star : Shape.Glow, q + o, o, .085f, .65f, sent % 2 == 0 ? 0xFFD24A : c, 0xFFFFFF, spin: 2); }
                }
                if (t >= Fly) { act = Begin(Act.Open); sent = 0; host.Play(Sfx.LanternOpen); fx.Add(Shape.Star, hook - new Vector3(0, .3f, 0), default, .45f, .3f, c, 0xFFFFFF, end: 1.5f, rot: .4f, hold: fx.Behind(hook)); if (bright) { fx.Add(Shape.Star, hook - new Vector3(0, .3f, 0), default, 1.2f, .5f, 0xFFD24A, 0xFFFFFF, end: 1.3f, spin: .8f); var g = new Vector3(hook.X, p.GroundY + .05f, hook.Z); fx.Reach(Shape.Shaft, g, g + new Vector3(0, 5, 0), .55f, 1.3f, 0xFFD24A, 0xFFFFFF); fx.Add(Shape.Ground, g, default, 2, .7f, 0xFFD24A, 0xFFFFFF); } }
                break;
            }
            case Act.Open: { float k = Spring(MathF.Min(1, t / Open) * 1.1f); Hang(hook, Big * (.8f + .2f * k), .24f + .76f * k, (1 - Smooth(t / Open)) * .5f, .3f - .6f * Smooth(t / Open)); if (t >= Open) { act = Begin(Act.Gather); sent = 0; if (kith is { } a) a.Hidden = true; } break; }
            case Act.Gather:
            {
                float k = t / Gather; Hang(hook, Big * (1 + .06f * MathF.Sin(k * MathF.PI)), 1, calm, -.35f * MathF.Sin(k * MathF.PI)); if (kith is { } a)
                {
                    // The kith brightens all over, then comes apart into light from the feet up
                    a.Hidden = true; a.Fade = 1 - Smooth((k - .22f) / .5f); a.Flash = Smooth(k / .25f) * .92f; a.FlashColor = MeshBuilder.Rgb(Ui.Mix(d, 0xFFFFFF, .3f)); float h = a.Top.Y - a.Pos.Y; while (Due(Gather * .62f, 40)) { float y = sent / 40f; var from = a.Pos + new Vector3(fx.R() * a.Radius * .95f, h * Math.Clamp(y + fx.R() * .15f, .02f, 1), fx.R() * a.Radius * .95f); fx.Send(sent % 5 == 0 ? Shape.Star : Shape.Glow, from, at, .55f * fx.R(), .06f + .05f * fx.U(), .34f + .14f * fx.U(), sent % 4 == 0 ? 0xFFF1C2 : c, 0xFFFFFF, 0, .45f, 3); }
                }
                if (k >= 1) { act = Begin(Act.Hang); if (kith is { } b) { b.Flash = 0; b.Fade = 0; } fx.Add(Shape.Glow, at, default, .3f, .35f, c, 0xFFFFFF, end: 1.5f); }
                break;
            }
            case Act.Hang: if (kith is { } gone) gone.Fade = 0; lean += (calm - lean) * MathF.Min(1, dt * 8); Hang(hook, Big, 1, lean, .05f + .06f * MathF.Sin(clock * 9)); break;
            case Act.Sway:
            {
                // Pulls hard to one side, swings back less far each time, and the flame sinks lowest in the middle
                if (kith is { } g2) g2.Fade = 0; float k = MathF.Min(1, t / length), far = .36f + sway * .17f, dir = sway % 2 == 0 ? -1 : 1, low = bright ? .55f : .42f + .17f * sway; lean = dir * far * MathF.Sin(k * MathF.PI * (2 + sway)) * MathF.Pow(1 - k, .8f) + calm * k; float shiver = sway > 1 ? MathF.Sin(clock * 47) * .018f * (sway - 1) * MathF.Sin(k * MathF.PI) : 0;
                Hang(hook + new Vector3(0, -.03f * sway * MathF.Sin(k * MathF.PI), 0), Big * (1 + .05f * sway * MathF.Max(0, MathF.Sin(k * MathF.PI * 3)) * (1 - k)), 1 + .06f * sway * MathF.Sin(k * MathF.PI * 4) * (1 - k), lean + shiver, low * MathF.Sin(MathF.Pow(k, .7f) * MathF.PI) + .06f); int n = bright ? 16 : 3 + sway * 3; while (Due(length * .7f, n)) { var o = fx.Out(.5f); fx.Add(bright || sent % 3 == 0 ? Shape.Star : Shape.Glow, at + o * .16f, o * (.7f + .2f * sway), .05f + (bright ? .03f : 0), .5f, bright ? 0xFFD24A : c, bright ? 0xFFFFFF : d, 1.2f); }
                if (!rang) { rang = true; foreach (var q in new[] { 0f, MathF.PI }) fx.Add(Shape.Crescent, at, default, .42f + .10f * sway, .34f, bright ? 0xFFD24A : c, d, rot: q, wait: q > 0 ? .10f : 0, end: 1.25f); } break;
            }
            case Act.Burst: { float k = t / .14f; if (k < 1) Hang(hook, Big * (1 + .35f * k), 1 + .1f * k, lean, -.6f); else p.Alpha = 0; if (kith is { } a) { a.Fade = Smooth((t - .16f) / .3f); a.Flash = MathF.Max(0, 1 - MathF.Max(0, t - .3f) / .35f); a.FlashColor = MeshBuilder.Rgb(Ui.Mix(d, 0xFFFFFF, .3f)); } if (t >= .75f) { if (kith is { } b) { b.Fade = 1; b.Flash = 0; } kith = null; Prop = null; act = Act.None; } break; }
            case Act.Stay:
            {
                // Flares warm, folds itself flat, then drifts home to the hand that threw it
                float fold = Smooth((t - .95f) / .3f), home = Smooth((t - 1.25f) / .55f); if (t < 1.25f) Hang(hook, Big * (1 + .14f * MathF.Exp(-t * 3) * MathF.Cos(t * 9)), 1 - .8f * fold, MathF.Sin(t * 5) * .07f * MathF.Exp(-t * 2), -.75f * MathF.Exp(-t * 1.6f) - .1f); else { var to = host.PlayerPos + new Vector3(0, 1.1f, 0); p.Pos = Vector3.Lerp(hook - new Vector3(0, .15f, 0), to, home) + new Vector3(0, MathF.Sin(home * MathF.PI) * .5f, 0); p.Tilt = home * MathF.Tau; p.Scale = Big + (.8f - Big) * home; p.Stretch = .2f; if (!rang) { rang = true; sent = 0; } while (sent < 10 && home > sent / 10f) { sent++; fx.Add(sent % 2 == 0 ? Shape.Star : Shape.Glow, p.Pos, fx.Out() * .15f, .05f, .4f, 0xFFD27A, 0xFFFBEA); } if (home >= 1) { fx.Add(Shape.Star, to, default, .22f, .3f, 0xFFD27A, 0xFFFFFF); Prop = null; act = Act.None; } } break;
            }
        }
    }
    void Draw(ImDrawListPtr dl, bool front)
    {
        if (fx.Count == 0 && Prop is null) return; fx.Begin(); fx.Draw(front);
        if (Prop is { Alpha: > 0 } p) { float glow = Math.Clamp(1 - p.Dim, .12f, 1.9f), size = p.Scale * (act == Act.Fly ? .16f : .26f) * (bright ? 1.5f : 1); var o = act == Act.Fly ? p.Pos : Heart; Mote M(Vector3 at, float s, float a, uint q) => new() { S = Shape.Light, P = at, Size = s, Life = .9f, Max = 1, End = 1, C = q, D = q, Alpha = a }; if (!front) { fx.Paint(M(o, size * (1.2f + .35f * glow), .55f * MathF.Min(1, glow), bright ? 0xFFD24A : c)); } else fx.Paint(M(o, size * .75f, .16f * glow, d)); if (bright && front && act is Act.Fly or Act.Open) fx.Paint(new Mote { S = Shape.Star, P = o, Size = .42f + .06f * MathF.Sin(clock * 30), Life = .9f, Max = 1, End = 1, C = 0xFFD24A, D = 0xFFFFFF, Rot = clock * 2, Alpha = .85f }); }
        fx.End(dl);
    }
    /// <summary>Clears everything at once, when a battle ends early.</summary>
    public void Clear() { if (kith is { } a && act != Act.None) { a.Hidden = false; a.Flash = 0; } kith = null; Prop = null; act = Act.None; fx.Clear(); }
}
