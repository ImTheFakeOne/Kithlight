using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

public readonly record struct Box(float X, float Y, float W, float H)
{
    public Vector2 Min => new(X, Y); public Vector2 Max => new(X + W, Y + H); public Vector2 Mid => new(X + W / 2, Y + H / 2); public bool Has(Vector2 p) => p.X >= X && p.Y >= Y && p.X < X + W && p.Y < Y + H; public Box In(float p) => new(X + p, Y + p, W - 2 * p, H - 2 * p);
}
/// <summary>What was drawn in a frame, for the interface tests. Nothing is noted unless a test asks for it.</summary>
public sealed class UiTrace { public readonly List<(string Kind, string Name, Box B, int Layer, float Size, float Alpha)> Items = new(); }

/// <summary>Kithlight's own look: ink panels, cream lettering and lantern gold, painted straight onto the game view.</summary>
public sealed class Ui(IGameHost host)
{
    public const uint Ink = 0x141829, Ink2 = 0x222842, Cream = 0xF6ECD4, Dim = 0xC4BCAA, Gold = 0xFFC65A, Red = 0xF07A66, Green = 0x93D667, Blue = 0x7CC0EE, Violet = 0xBBA2F2;
    /// <summary>Layers, lowest first. A mouse press belongs only to the highest one under the pointer.</summary>
    public const int World = 0, Road = 1, Bag = 2, Note = 3, Ask = 4, Cover = 5;
    public ImDrawListPtr D; public float S = 1; public Vector2 Screen, Origin, Mouse; public bool Click, MouseFree, Live = true; public int Layer = Road; public UiTrace? Trace;
    readonly List<(Box B, int Layer)> hot = new(), hotNext = new(); int under = -1; public bool Busy => under >= 0;
    public static uint C(uint rgb, float a = 1) => (uint)(Math.Clamp(a, 0, 1) * 255) << 24 | (rgb & 255) << 16 | (rgb & 0xFF00) | rgb >> 16 & 255;
    public static uint Mix(uint a, uint b, float t) { t = Math.Clamp(t, 0, 1); uint r = 0; for (int i = 0; i < 24; i += 8) r |= (uint)((a >> i & 255) * (1 - t) + (b >> i & 255) * t) << i; return r; }

    /// <summary>Everything is laid out for a view 1080 units tall. Small windows shrink a little less than that, so words stay readable.</summary>
    public static float ScaleFor(Vector2 screen, float user) { float t = screen.Y / 1080f; if (t < 1) t = MathF.Pow(MathF.Max(t, .3f), .6f); return MathF.Max(.75f, MathF.Min(t, screen.X / 1400f) * Math.Clamp(user, .8f, 1.3f)); }
    public void Begin(float userScale)
    {
        var v = host.View; Origin = v.Origin; Screen = v.Size; S = ScaleFor(Screen, userScale); Mouse = ImGui.GetMousePos(); under = -1; foreach (var h in hot) if (h.B.Has(Mouse)) under = Math.Max(under, h.Layer); Layer = Road; Live = true; FreshFonts();
        ImGui.SetNextWindowPos(Origin); ImGui.SetNextWindowSize(Screen); ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero); ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        var f = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoBringToFrontOnFocus | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoDocking; if (!Busy) f |= ImGuiWindowFlags.NoInputs;
        ImGui.Begin("##kithlight", f); D = ImGui.GetWindowDrawList(); MouseFree = !Busy || ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows | ImGuiHoveredFlags.AllowWhenBlockedByActiveItem); Click = Busy && MouseFree && ImGui.IsMouseClicked(ImGuiMouseButton.Left);
    }
    public void End() { ImGui.End(); ImGui.PopStyleVar(2); hot.Clear(); hot.AddRange(hotNext); hotNext.Clear(); kept.Clear(); kept.AddRange(keptNext); keptNext.Clear(); }
    /// <summary>Marks an area that takes the mouse instead of the game.</summary>
    public void Solid(Box b, string name = "") { hotNext.Add((b, Layer)); Trace?.Items.Add(("hot", name, b, Layer, 0, 1)); }
    public bool Hover(Box b) => Live && MouseFree && under == Layer && b.Has(Mouse);
    /// <summary>True once when the area is clicked. The click is then used up, so nothing beneath it reacts too.</summary>
    public bool Press(Box b) { if (!Click || !Hover(b)) return false; Click = false; return true; }
    public Box At(float x, float y, float w, float h) => new(Origin.X + x * S, Origin.Y + y * S, w * S, h * S);
    public float Wide => Screen.X / S; public float Tall => Screen.Y / S;
    /// <summary>How far corner panels stand from the sides. On very wide screens they come in towards the middle.</summary>
    public float Edge => MathF.Max(26, (Wide - 2180) / 2);
    /// <summary>Shrinks everything until this many units fit on screen. Returns the old scale, to be put back afterwards.</summary>
    public float Fit(float w, float h) { float was = S; S = MathF.Min(S, MathF.Min(Screen.X / w, Screen.Y / h)); return was; }

    /// <summary>Corner panels drawn this frame, which names over heads keep clear of in the next.</summary>
    readonly List<Box> kept = new(), keptNext = new(); public void Keep(Box b) => keptNext.Add(b);
    public bool Covered(Box b) { foreach (var k in kept) if (b.X < k.Max.X && k.X < b.Max.X && b.Y < k.Max.Y && k.Y < b.Max.Y) return true; return false; }

    // Measuring is remembered, because most words on screen are the same from one frame to the next.
    readonly Dictionary<(string, float), Vector2> sizes = new(); readonly Dictionary<(string, float, float), List<string>> wraps = new(); readonly (nint, float)[] fonts = new (nint, float)[3];
    static int Face(float px) => px > 36 ? 54 : px > 22 ? 32 : 20;
    unsafe void FreshFonts() { bool same = true; for (int i = 0; i < 3; i++) using (host.Font(i == 0 ? 20 : i == 1 ? 32 : 54)) { var now = ((nint)ImGui.GetFont().Handle, ImGui.GetFontSize()); if (now != fonts[i]) { fonts[i] = now; same = false; } } if (!same || sizes.Count > 3000) sizes.Clear(); if (!same || wraps.Count > 600) wraps.Clear(); }
    /// <summary>Size in pixels of a line of text.</summary>
    public Vector2 Measure(string t, float size) { float px = size * S; if (sizes.TryGetValue((t, px), out var v)) return v; using (host.Font(Face(px))) v = ImGui.CalcTextSize(t) * (px / ImGui.GetFontSize()); return sizes[(t, px)] = v; }
    /// <summary>align: 0 left, .5 centre, 1 right.</summary>
    public void Text(string t, Vector2 p, float size, uint col = Cream, float a = 1, float align = 0, bool shadow = true)
    {
        if (a <= .01f || t.Length == 0) return; float px = size * S; if (align > 0 || Layer == World || Trace is not null) { var m = Measure(t, size); p.X -= m.X * align; if (Layer == World) { if (p.X + m.X < Origin.X || p.X > Origin.X + Screen.X || p.Y + m.Y < Origin.Y || p.Y > Origin.Y + Screen.Y) return; p = Vector2.Clamp(p, Origin + new Vector2(4), Vector2.Max(Origin + new Vector2(4), Origin + Screen - m - new Vector2(4))); } Trace?.Items.Add(("text", t, new Box(p.X, p.Y, m.X, m.Y), Layer, size, a)); }
        p = new(MathF.Round(p.X), MathF.Round(p.Y)); using (host.Font(Face(px))) { var f = ImGui.GetFont(); if (shadow) { float o = MathF.Max(1, px * .06f); D.AddText(f, px, p + new Vector2(o, o), C(0x05060C, a * .75f), t); } D.AddText(f, px, p, C(col, a), t); }
    }
    /// <summary>Text that must not be wider than maxW units: it shrinks a little, and is then cut short.</summary>
    public float TextFit(string t, Vector2 p, float size, float maxW, uint col = Cream, float a = 1, float align = 0)
    {
        float w = Measure(t, size).X / S; if (w > maxW) { float least = MathF.Min(size, MathF.Max(14, size * .8f)), was = size; size = MathF.Max(least, size * maxW / w * .995f); p.Y += (was - size) * S * .5f; t = Cut(t, size, maxW); } Text(t, p, size, col, a, align); return size;
    }
    string Cut(string t, float size, float maxW) { if (Measure(t, size).X <= maxW * S) return t; int lo = 0, hi = t.Length; while (lo < hi) { int m = (lo + hi + 1) / 2; if (Measure(t[..m].TrimEnd() + "...", size).X <= maxW * S) lo = m; else hi = m - 1; } return t[..lo].TrimEnd() + "..."; }
    /// <summary>Breaks text into lines no wider than w pixels.</summary>
    public List<string> Wrap(string t, float size, float w)
    {
        if (wraps.TryGetValue((t, size * S, w), out var l)) return l; l = new(); string cur = ""; foreach (var word in t.Split(' ')) { var n = cur == "" ? word : cur + " " + word; if (Measure(n, size).X > w && cur != "") { l.Add(cur); cur = word; } else cur = n; if (Measure(cur, size).X > w) cur = Cut(cur, size, w / S); } if (cur != "") l.Add(cur); return wraps[(t, size * S, w)] = l;
    }
    /// <summary>A paragraph w pixels wide. Returns where the next line would start.</summary>
    public float Para(string t, Vector2 p, float size, float w, uint col = Cream, float a = 1, int most = 99, float align = 0, float gap = 1.28f) { var l = Wrap(t, size, w); int n = Math.Min(most, l.Count); for (int i = 0; i < n; i++) { Text(i == n - 1 && n < l.Count ? Cut(l[i] + " " + l[i + 1], size, w / S) : l[i], p, size, col, a, align); p.Y += size * S * gap; } return p.Y; }

    public void Rect(Box b, uint col, float a = 1, float round = 0) => D.AddRectFilled(b.Min, b.Max, C(col, a), round * S);
    public void Frame(Box b, uint col, float a = 1, float round = 0, float t = 1.5f) => D.AddRect(b.Min, b.Max, C(col, a), round * S, ImDrawFlags.None, t * S);
    /// <summary>Notes a solid area for the tests, so that two of them never cover each other by accident.</summary>
    public void Mark(Box b, string name, float a = 1) => Trace?.Items.Add(("panel", name, b, Layer, 0, a));
    public void Panel(Box b, float a = 1, uint edge = Gold, float round = 14, string name = "panel") { if (a <= .01f) return; Mark(b, name, a); Rect(new Box(b.X + 3 * S, b.Y + 5 * S, b.W, b.H), 0, a * .28f, round); Rect(b, Ink, a * .92f, round); Frame(b.In(MathF.Min(4, round / 2) * S), edge, a * .38f, MathF.Max(2, round - 4), 1.2f); }
    public void Bar(Box b, float v, uint col, float a = 1, float ghost = 0) { v = Math.Clamp(v, 0, 1); float r = b.H / 2 / S; Rect(b, 0x05060C, a * .8f, r); if (ghost > v) Rect(new Box(b.X, b.Y, MathF.Max(b.H, b.W * ghost), b.H), Cream, a * .7f, r); if (v > 0) { var f = new Box(b.X, b.Y, MathF.Max(b.H, b.W * v), b.H); Rect(f, col, a, r); D.AddRectFilled(f.Min + new Vector2(b.H * .3f, b.H * .14f), new Vector2(f.Max.X - b.H * .3f, f.Y + b.H * .38f), C(0xFFFFFF, a * .28f), b.H * .2f); } }
    public static uint HpColor(float v) => v > .5f ? Green : v > .22f ? 0xF0B942 : Red;
    public float KeyWide(string k) => MathF.Max(24 * S, Measure(k, 15).X + 14 * S);
    /// <summary>A keyboard key. Returns its width in pixels.</summary>
    public float Key(string k, Vector2 p, float a = 1) { var w = KeyWide(k); var b = new Box(p.X, p.Y, w, 24 * S); Rect(b, 0x05060C, a * .6f, 6); Rect(new Box(b.X, b.Y, b.W, b.H - 2 * S), Cream, a, 6); Text(k, new(b.Mid.X, b.Y + 3 * S), 15, Ink, a, .5f, false); return w; }
    /// <summary>The small dark plate that keeps loose words readable over sky and snow.</summary>
    public void Backing(Box b, float a) => Rect(b, Ink, MathF.Min(a, 1) * .86f, MathF.Min(10, b.H / S / 2));
    public bool Button(Box b, string label, bool on = true, uint col = Gold, float size = 18, bool sel = false, string key = "", string sub = "", float a = 1)
    {
        Solid(b, label); bool h = on && Hover(b); Rect(b, sel ? Mix(Ink2, col, .35f) : h ? Mix(Ink2, col, .28f) : Ink2, a * (on ? .96f : .7f), 9); Frame(b, col, a * (on ? h || sel ? .95f : .42f : .15f), 9); float ma = a * (on ? 1 : .6f), kw = key == "" ? 0 : KeyWide(key) + 9 * S, room = (b.W - 20 * S - kw) / S, lw = MathF.Min(room, Measure(label, size).X / S) * S, x = b.Mid.X - (lw + kw) / 2, y = sub == "" ? b.Mid.Y : b.Y + b.H * .34f;
        if (sub != "") lw = MathF.Min(lw, room * S); if (kw > 0) Key(key, new(x, y - 12 * S), ma); TextFit(label, new(x + kw, y - size * S * .54f), size, room, on ? Cream : Dim, ma); if (sub != "") Para(sub, new(b.Mid.X, b.Y + b.H * .34f + 15 * S), 14, b.W - 16 * S, Dim, ma, 2, .5f, 1.12f);
        if (on && Press(b)) { host.Play(Sfx.Click); return true; } return false;
    }
    /// <summary>The words that say how well a move suits the foe.</summary>
    public static (string Text, uint Col, int Arrow) Verdict(float mult) => mult <= .01f ? ("No effect", Red, -1) : mult > 1.1f ? ("Strong", Green, 1) : mult < .9f ? ("Weak", Red, -1) : ("Normal", Dim, 0);
    /// <summary>Everything needed to choose a move, on one card. uses below 0 shows only how many it has in all; mult below 0 leaves out how well it suits the foe.</summary>
    public void MoveCard(Box c, Move m, string key = "", int uses = -1, float mult = -1, float a = 1, bool on = true, bool hover = false, bool wide = false)
    {
        uint col = KithModels.ElementColor(m.Element), tint = Mix(col, 0xFFFFFF, .45f); float s = S, x = c.X + 14 * s, r = c.Max.X - 13 * s, ma = on ? a : a * .5f; bool aid = m.Kind == MoveKind.Support;
        Rect(c, Mix(Ink2, col, hover ? .40f : .17f), a, 10); Rect(new Box(c.X, c.Y + 12 * s, 4 * s, c.H - 24 * s), col, ma); Frame(c, col, a * (hover ? 1 : on ? .5f : .2f), 10, hover ? 2.2f : 1.5f);
        float la = uses > 0 ? a : ma; string kind = $"{(m.Element == Core.Element.None ? "Plain" : m.Element)}, {(aid ? "support" : m.Kind == MoveKind.Physical ? "physical" : "mystic")}", left = uses > 0 ? uses == 1 ? "Ready next turn" : $"Ready in {uses} turns" : $"{m.Stamina} stamina", sure = m.Hold > 0 ? $"hold {m.Hold}" : ""; uint few = uses > 0 ? 0xF0B942u : Dim; float kw = key == "" ? 0 : Key(key, new(x, c.Y + 11 * s), ma) + 9 * s;
        if (wide)
        {
            Element(m.Element, new(x + kw + 11 * s, c.Y + 22 * s), 12, ma); TextFit(m.Name, new(x + kw + 30 * s, c.Y + 11 * s), 19, (c.W - kw) / s - 160, Cream, ma); Text(aid ? "Support" : $"Power {m.Power}", new(r, c.Y + 12 * s), 17, aid ? Violet : Gold, ma, 1); Text(kind, new(x, c.Y + 38 * s), 15, tint, ma); Text(sure == "" ? left : $"{left}, {sure}", new(r, c.Y + 38 * s), 15, few, la, 1);
            if (c.H > 70 * s) Para(m.Description, new(x, c.Y + 59 * s), 15, r - x, Cream, ma * .9f, 2, 0, 1.12f); return;
        }
        TextFit(m.Name, new(x + kw, c.Y + 12 * s), 18, (r - x - kw) / s, Cream, ma); Element(m.Element, new(x + 9 * s, c.Y + 53 * s), 10, ma); TextFit(kind, new(x + 25 * s, c.Y + 45 * s), 15, (r - x) / s - 25, tint, ma);
        if (aid) Text("No damage", new(x, c.Y + 69 * s), 16, Violet, ma); else { Text($"Power {m.Power}", new(x, c.Y + 69 * s), 16, Cream, ma); if (mult >= 0) { var (vt, vc, dir) = Verdict(mult); Text(vt, new(r, c.Y + 69 * s), 16, vc, ma, 1); if (dir != 0) Arrow(new(r - Measure(vt, 16).X - 11 * s, c.Y + 78 * s), 6, dir > 0, vc, ma); } }
        Para(m.Description, new(x, c.Y + 94 * s), 14, r - x, Cream, ma * .9f, 3, 0, 1.18f); Text(left, new(x, c.Max.Y - 25 * s), 14, few, la); if (sure != "") Text(sure, new(r, c.Max.Y - 25 * s), 14, 0xF0B942, ma, 1);
    }
    void Arrow(Vector2 c, float r, bool up, uint col, float a) { r *= S; float d = up ? -1 : 1; Vector2 tip = c + new Vector2(0, r * d), l = c + new Vector2(-r, -r * .7f * d), q = c + new Vector2(r, -r * .7f * d); if (up) D.AddTriangleFilled(tip, q, l, C(col, a)); else D.AddTriangleFilled(tip, l, q, C(col, a)); }
    public float ChipWide(string t) => Measure(t, 14).X + 14 * S;
    /// <summary>A small coloured label with dark writing. Returns its width in pixels.</summary>
    public float Chip(string t, Vector2 p, uint col, float a = 1) { float w = ChipWide(t); Mark(new Box(p.X, p.Y, w, 20 * S), "chip " + t, a); Rect(new Box(p.X, p.Y, w, 20 * S), col, a, 6); Text(t, new(p.X + 7 * S, p.Y + 2 * S), 14, Ink, a, 0, false); return w; }
    // --- Small portraits ---
    sealed class Shot { public readonly MeshFrame Frame = new(); public (int, bool, bool, float, float) Key; public float Time; }
    readonly Dictionary<int, Shot> shots = new();
    /// <summary>A portrait for lists. It is modelled once and then reused, so a page of dozens costs next to nothing; only the one with `move` set breathes.</summary>
    public void Portrait(Box b, int model, bool prismatic, int slot, float a = 1, bool silhouette = false, bool move = false)
    {
        if (a <= .02f) return; if (!shots.TryGetValue(slot, out var c)) shots[slot] = c = new(); var key = (model, prismatic, silhouette, b.W, b.H); if (move) c.Time += ImGui.GetIO().DeltaTime;
        if (move || key != c.Key)
        {
            c.Key = key; var m = KithModels.Get(model); float h = m.Height + m.Hover; var cam = new Vector3(0, h * .72f, h * 2.6f); var v = new RenderView { CameraPos = cam, Origin = default, Size = b.Max - b.Min, ViewProj = Matrix4x4.CreateLookAt(cam, new Vector3(0, h * .47f, 0), Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.60f, b.W / b.H, .05f, 100) };
            var st = new RenderStyle { LightDir = new(.5f, 1, .8f), LightColor = new(1.02f, .96f, .88f), Ambient = new(.60f, .60f, .70f), Alpha = 1, Prismatic = prismatic, Flash = silhouette ? 1 : 0, FlashColor = new(.10f, .12f, .20f) }; if (!KithRenderer.Build(m, new KithPose { Time = c.Time, Seed = slot % 7 }, Matrix4x4.CreateRotationY(.55f), v, st, c.Frame)) { c.Key = default; return; }
        }
        D.PushClipRect(b.Min, b.Max, true); Emit(D, c.Frame, b.Min, a); D.PopClipRect();
    }
    /// <summary>Copies a finished frame straight into ImGui's buffers, moved and faded on the way.</summary>
    public static unsafe void Emit(ImDrawListPtr dl, MeshFrame f, Vector2 by = default, float a = 1)
    {
        if (f.IndexCount == 0) return; dl.PushTextureID(ImGui.GetFontTexIdWhitePixel()); var uv = ImGui.GetFontTexUvWhitePixel(); dl.PrimReserve(f.IndexCount, f.VertexCount); var h = dl.Handle; uint first = h->VtxCurrentIdx; ushort* ix = h->IdxWritePtr; ImDrawVert* vx = h->VtxWritePtr; for (int i = 0; i < f.IndexCount; i++) ix[i] = (ushort)(first + f.Indices[i]); uint fade = (uint)(Math.Clamp(a, 0, 1) * 256);
        for (int i = 0; i < f.VertexCount; i++) { uint c = f.Color[i]; vx[i].Pos = f.Pos[i] + by; vx[i].Uv = uv; vx[i].Col = c & 0xFFFFFF | (c >> 24) * fade >> 8 << 24; } h->IdxWritePtr = ix + f.IndexCount; h->VtxWritePtr = vx + f.VertexCount; h->VtxCurrentIdx = first + (uint)f.VertexCount; dl.PopTextureID();
    }
    /// <summary>A plain line of element names, such as "Fire and Shadow".</summary>
    public static string Elements(Species s) => s.Secondary == Core.Element.None ? $"{s.Primary}" : $"{s.Primary} and {s.Secondary}";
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
    public static string StatusName(Status s) => s == Status.None ? "" : s.ToString();
    public static uint StatusColor(Status s) => s switch { Status.Scorched => 0xE8743C, Status.Blighted => 0x8FA83E, Status.Chilled => 0x9BD3F0, Status.Frozen => 0x5FB8F0, Status.Weary => 0xB59A78, Status.Rooted => 0x7DB04A, Status.Fading => 0xD0506A, Status.Mending => 0x8CD08A, Status.Eager => 0xF5E04A, Status.Veiled => 0xC4BCAA, Status.Sheltered => 0xF2CF63, _ => 0xA98BE8 };
}
