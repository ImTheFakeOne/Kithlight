using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

public readonly record struct Box(float X, float Y, float W, float H)
{
    public Vector2 Min => new(X, Y); public Vector2 Max => new(X + W, Y + H); public Vector2 Mid => new(X + W / 2, Y + H / 2); public bool Has(Vector2 p) => p.X >= X && p.Y >= Y && p.X < X + W && p.Y < Y + H; public Box In(float p) => new(X + p, Y + p, W - 2 * p, H - 2 * p);
}
/// <summary>Kithlight's own look: ink panels, cream lettering and lantern gold, painted straight onto the game view.</summary>
public sealed class Ui(IGameHost host)
{
    public const uint Ink = 0x141829, Ink2 = 0x222842, Cream = 0xF6ECD4, Dim = 0xB4AB98, Gold = 0xFFC65A, Red = 0xE8604C, Green = 0x86C95A, Blue = 0x6FB7E8, Violet = 0xA98BE8;
    public ImDrawListPtr D; public float S = 1; public Vector2 Screen, Origin, Mouse; public bool Click, MouseFree; readonly List<Box> hot = new(), hotNext = new(); public bool Busy { get; private set; }
    public static uint C(uint rgb, float a = 1) => (uint)(Math.Clamp(a, 0, 1) * 255) << 24 | (rgb & 255) << 16 | (rgb & 0xFF00) | rgb >> 16 & 255;
    public static uint Mix(uint a, uint b, float t) { t = Math.Clamp(t, 0, 1); uint r = 0; for (int i = 0; i < 24; i += 8) r |= (uint)((a >> i & 255) * (1 - t) + (b >> i & 255) * t) << i; return r; }

    public void Begin(float userScale)
    {
        var v = host.View; Origin = v.Origin; Screen = v.Size; S = MathF.Max(.6f, Screen.Y / 1080f) * userScale; Mouse = ImGui.GetMousePos(); Busy = hot.Any(h => h.Has(Mouse));
        ImGui.SetNextWindowPos(Origin); ImGui.SetNextWindowSize(Screen); ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero); ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        var f = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoBringToFrontOnFocus | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoDocking; if (!Busy) f |= ImGuiWindowFlags.NoInputs;
        ImGui.Begin("##kithlight", f); D = ImGui.GetWindowDrawList(); MouseFree = !Busy || ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows | ImGuiHoveredFlags.AllowWhenBlockedByActiveItem); Click = Busy && MouseFree && ImGui.IsMouseClicked(ImGuiMouseButton.Left);
    }
    public void End() { ImGui.End(); ImGui.PopStyleVar(2); hot.Clear(); hot.AddRange(hotNext); hotNext.Clear(); }
    /// <summary>Marks an area that takes the mouse instead of the game.</summary>
    public void Solid(Box b) => hotNext.Add(b);
    public bool Hover(Box b) => Busy && MouseFree && b.Has(Mouse);
    public Box At(float x, float y, float w, float h) => new(Origin.X + x * S, Origin.Y + y * S, w * S, h * S);
    public float Wide => Screen.X / S; public float Tall => Screen.Y / S;

    static int Face(float px) => px > 40 ? 54 : px > 24 ? 32 : 20;
    public Vector2 Measure(string t, float size) { using (host.Font(Face(size * S))) { var f = ImGui.GetFont(); return ImGui.CalcTextSize(t) * (size * S / ImGui.GetFontSize()); } }
    /// <summary>align: 0 left, .5 centre, 1 right.</summary>
    public void Text(string t, Vector2 p, float size, uint col = Cream, float a = 1, float align = 0, bool shadow = true, float wrap = 0)
    {
        if (a <= .01f || t.Length == 0) return;
        using (host.Font(Face(size * S)))
        {
            var f = ImGui.GetFont(); float px = size * S; if (align > 0) p.X -= ImGui.CalcTextSize(t).X * (px / ImGui.GetFontSize()) * align; p = new(MathF.Round(p.X), MathF.Round(p.Y));
            if (shadow) { float o = MathF.Max(1, px * .06f); D.AddText(f, px, p + new Vector2(o, o), C(0x05060C, a * .75f), t, wrap); } D.AddText(f, px, p, C(col, a), t, wrap);
        }
    }
    public float TextFit(string t, Vector2 p, float size, float maxW, uint col = Cream, float a = 1, float align = 0) { float w = Measure(t, size).X; if (w > maxW) size *= maxW / w; Text(t, p, size, col, a, align); return size; }
    public List<string> Wrap(string t, float size, float w) { var l = new List<string>(); string cur = ""; foreach (var word in t.Split(' ')) { var n = cur == "" ? word : cur + " " + word; if (Measure(n, size).X > w && cur != "") { l.Add(cur); cur = word; } else cur = n; } if (cur != "") l.Add(cur); return l; }
    public float Para(string t, Vector2 p, float size, float w, uint col = Cream, float a = 1) { foreach (var l in Wrap(t, size, w)) { Text(l, p, size, col, a); p.Y += size * S * 1.3f; } return p.Y; }

    public void Rect(Box b, uint col, float a = 1, float round = 0) => D.AddRectFilled(b.Min, b.Max, C(col, a), round * S);
    public void Frame(Box b, uint col, float a = 1, float round = 0, float t = 1.5f) => D.AddRect(b.Min, b.Max, C(col, a), round * S, ImDrawFlags.None, t * S);
    public void Panel(Box b, float a = 1, uint edge = Gold, float round = 14) { Rect(new Box(b.X + 3 * S, b.Y + 5 * S, b.W, b.H), 0, a * .28f, round); Rect(b, Ink, a * .90f, round); Frame(b.In(4 * S), edge, a * .35f, round - 4, 1.2f); }
    public void Bar(Box b, float v, uint col, float a = 1, float ghost = 0) { v = Math.Clamp(v, 0, 1); float r = b.H / 2 / S; Rect(b, 0x05060C, a * .7f, r); if (ghost > v) Rect(new Box(b.X, b.Y, MathF.Max(b.H, b.W * ghost), b.H), Cream, a * .7f, r); if (v > 0) { var f = new Box(b.X, b.Y, MathF.Max(b.H, b.W * v), b.H); Rect(f, col, a, r); D.AddRectFilled(f.Min + new Vector2(b.H * .3f, b.H * .14f), new Vector2(f.Max.X - b.H * .3f, f.Y + b.H * .38f), C(0xFFFFFF, a * .28f), b.H * .2f); } }
    public static uint HpColor(float v) => v > .5f ? Green : v > .22f ? 0xF0B942 : Red;
    public void Key(string k, Vector2 p, float a = 1) { var w = MathF.Max(24 * S, Measure(k, 15).X + 14 * S); var b = new Box(p.X, p.Y, w, 24 * S); Rect(b, Cream, a, 6); Text(k, new(b.Mid.X, b.Y + 4 * S), 15, Ink, a, .5f, false); }
    public bool Button(Box b, string label, bool on = true, uint col = Gold, float size = 18, bool sel = false)
    {
        Solid(b); bool h = on && Hover(b); Rect(b, sel ? Mix(Ink2, col, .35f) : h ? Mix(Ink2, col, .28f) : Ink2, on ? .95f : .6f, 9); Frame(b, col, on ? h || sel ? .9f : .35f : .12f, 9); float ts = MathF.Min(size, size * (b.W - 14 * S) / MathF.Max(1, Measure(label, size).X)); Text(label, new(b.Mid.X, b.Mid.Y - ts * S * .58f), ts, on ? Cream : Dim, on ? 1 : .55f, .5f);
        if (h && Click) { host.Play(Sfx.Click); return true; } return false;
    }
    public void Element(Element e, Vector2 c, float r, float a = 1)
    {
        uint col = KithModels.ElementColor(e), dk = KithModels.ElementDark(e); r *= S; D.AddCircleFilled(c, r, C(dk, a), 24); D.AddCircle(c, r, C(col, a), 24, 1.6f * S); uint m = C(Mix(col, 0xFFFFFF, .35f), a); void T(float ax, float ay, float bx, float by, float cx, float cy) => D.AddTriangleFilled(c + new Vector2(ax, ay) * r, c + new Vector2(bx, by) * r, c + new Vector2(cx, cy) * r, m); void O(float x, float y, float q) => D.AddCircleFilled(c + new Vector2(x, y) * r, q * r, m, 14); void L(float ax, float ay, float bx, float by) => D.AddLine(c + new Vector2(ax, ay) * r, c + new Vector2(bx, by) * r, m, r * .15f);
        switch (e)
        {
            case Core.Element.Fire: O(0, .18f, .36f); T(-.34f, .10f, .34f, .10f, .06f, -.68f); break; case Core.Element.Water: L(-.55f, -.1f, -.2f, -.32f); L(-.2f, -.32f, .15f, -.1f); L(.15f, -.1f, .5f, -.32f); L(-.5f, .32f, -.15f, .1f); L(-.15f, .1f, .2f, .32f); L(.2f, .32f, .55f, .1f); break;
            case Core.Element.Plant: T(-.45f, .1f, .45f, -.5f, .2f, .35f); T(-.45f, .1f, .45f, -.5f, -.25f, -.32f); L(-.5f, .5f, .1f, -.1f); break; case Core.Element.Wind: L(-.55f, -.25f, .4f, -.25f); L(.4f, -.25f, .25f, -.5f); L(-.4f, .05f, .55f, .05f); L(-.55f, .35f, .25f, .35f); L(.25f, .35f, .1f, .6f); break;
            case Core.Element.Earth: T(-.55f, .42f, .1f, .42f, -.2f, -.5f); T(-.1f, .42f, .58f, .42f, .28f, -.15f); break; case Core.Element.Ice: for (int i = 0; i < 3; i++) { var d = new Vector2(MathF.Cos(i * 1.047f), MathF.Sin(i * 1.047f)) * .58f; L(-d.X, -d.Y, d.X, d.Y); } break;
            case Core.Element.Shadow: O(-.05f, 0, .52f); D.AddCircleFilled(c + new Vector2(.2f, -.12f) * r, .44f * r, C(dk, a), 16); break; case Core.Element.Light: O(0, 0, .28f); for (int i = 0; i < 8; i++) { var d = new Vector2(MathF.Cos(i * .785f), MathF.Sin(i * .785f)); L(d.X * .42f, d.Y * .42f, d.X * .66f, d.Y * .66f); } break;
            case Core.Element.Storm: T(.12f, -.66f, -.38f, .12f, .06f, .06f); T(-.12f, .66f, .38f, -.12f, -.06f, -.06f); break; case Core.Element.Metal: for (int i = 0; i < 6; i++) { var d0 = new Vector2(MathF.Cos(i * 1.047f), MathF.Sin(i * 1.047f)) * .55f; var d1 = new Vector2(MathF.Cos((i + 1) * 1.047f), MathF.Sin((i + 1) * 1.047f)) * .55f; L(d0.X, d0.Y, d1.X, d1.Y); } O(0, 0, .2f); break;
            case Core.Element.Venom: O(0, .16f, .34f); O(-.32f, -.28f, .17f); O(.22f, -.42f, .13f); break; case Core.Element.Mind: for (int i = 0; i < 14; i++) { float a0 = i * .62f, a1 = a0 + .62f, r0 = .06f + i * .04f, r1 = r0 + .04f; L(MathF.Cos(a0) * r0, MathF.Sin(a0) * r0, MathF.Cos(a1) * r1, MathF.Sin(a1) * r1); } break;
            default: O(0, 0, .3f); break;
        }
    }
    public static string StatusName(Status s) => s switch { Status.Scorched => "SCORCHED", Status.Blighted => "BLIGHTED", Status.Slowed => "SLOWED", Status.Chilled => "CHILLED", Status.Dazed => "DAZED", _ => "" };
    public static uint StatusColor(Status s) => s switch { Status.Scorched => 0xE8743C, Status.Blighted => 0x8FA83E, Status.Slowed => 0x4F8FC8, Status.Chilled => 0x9BD3F0, _ => 0xA98BE8 };
}
