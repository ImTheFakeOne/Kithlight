using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

public readonly record struct Box(float X, float Y, float W, float H)
{
    public Vector2 Min => new(X, Y); public Vector2 Max => new(X + W, Y + H); public Vector2 Mid => new(X + W / 2, Y + H / 2); public bool Has(Vector2 p) => p.X >= X && p.Y >= Y && p.X < X + W && p.Y < Y + H; public Box In(float p) => new(X + p, Y + p, W - 2 * p, H - 2 * p);
}
/// <summary>What was drawn in a frame, for the interface tests. Nothing is noted unless a test asks for it.</summary>
public sealed class UiTrace { public readonly List<(string Kind, string Name, Box B, int Layer, float Size, float Alpha)> Items = new(); }

/// <summary>What is true of a move this turn. Wait: turns until it is ready. Cost: stamina it takes now, below 0 for the usual. Strain: Vigor it would cost to overexert. Lit: its partner joins in. Foes: how hard it strikes each of them.</summary>
public sealed class MoveNow { public int Wait, Cost = -1, Strain; public bool Fatal, Lit; public readonly List<(int Species, bool Prismatic, int Id, float Mult)> Foes = new(2); }

/// <summary>Draws the pieces that every screen is made of, straight onto the game view. How they look is in Theme.</summary>
public sealed class Ui(IGameHost host)
{
    public const uint Ink = Theme.Ink, Ink2 = Theme.Ink2, Cream = Theme.Cream, Dim = Theme.Dim, Gold = Theme.Gold, Red = Theme.Red, Green = Theme.Green, Blue = Theme.Blue, Violet = Theme.Violet, Amber = Theme.Amber;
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
        var v = host.View; Origin = v.Origin; Screen = v.Size; S = ScaleFor(Screen, userScale); Mouse = ImGui.GetMousePos(); under = -1; foreach (var h in hot) if (h.B.Has(Mouse)) under = Math.Max(under, h.Layer); Layer = Road; Live = true; frame++; FreshFonts();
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

    /// <summary>How far something has come up since it first showed: 0 to 1, in Theme.FadeIn seconds. Call it every frame that the thing is there.</summary>
    public float Came(string what) { float age = came.TryGetValue(what, out var c) && c.Frame >= frame - 1 ? c.Age + (c.Frame == frame ? 0 : ImGui.GetIO().DeltaTime) : 0; came[what] = (age, frame); return Ease(age / Theme.FadeIn); }
    readonly Dictionary<string, (float Age, int Frame)> came = new(); int frame; public static float Ease(float t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }

    // --- Lettering ---
    // FFXIV's own fonts come from the player's game, so nobody knows their measure before they are there. Each is weighed when it arrives and then set so that it stands on the same line, no taller and no wider than the lettering these screens were laid out with.
    const float CapIs = .626f, FootIs = .797f, WordsAre = 21.134f, FiguresAre = 11.767f; const string Words = "Every small light is looking for someone to follow", Figures = "0123456789 / 0123456789";
    sealed class Cast { public nint Font; public float Size, Fit = 1, Lift; }
    const int Old = 4; static readonly int[] oldSizes = [20, 32, 54]; static int Face(float px) => px > 36 ? 2 : px > 22 ? 1 : 0;
    readonly Cast[][] casts = [.. Theme.Cuts.Select(c => c.Select(_ => new Cast()).ToArray()), [new(), new(), new()]];
    IDisposable Push(int face, int cut) => face == Old ? host.Font(oldSizes[cut]) : host.Font((Letter)face, Theme.Cuts[face][cut]);
    static int CutFor(int face, float px) => face == Old ? Face(px) : Theme.Cut((Letter)face, px);
    // Measuring is remembered, because most words on screen are the same from one frame to the next.
    readonly Dictionary<(string, float, Letter), (Vector2 Size, int Face)> sizes = new(); readonly Dictionary<(string, float, float), List<string>> wraps = new();
    unsafe void FreshFonts()
    {
        bool same = true; for (int f = 0; f < casts.Length; f++) for (int i = 0; i < casts[f].Length; i++) using (Push(f, i)) { var font = ImGui.GetFont(); var c = casts[f][i]; if ((nint)font.Handle == c.Font && ImGui.GetFontSize() == c.Size) continue; same = false; c.Font = (nint)font.Handle; c.Size = ImGui.GetFontSize(); Weigh(font, c, f == (int)Letter.Number); } if (!same || sizes.Count > 3000) sizes.Clear(); if (!same || wraps.Count > 600) wraps.Clear();
    }
    static unsafe void Weigh(ImFontPtr font, Cast c, bool figures)
    {
        c.Fit = 1; c.Lift = 0; if (c.Size <= 0) return; var h = font.FindGlyphNoFallback('H'); if (h is null || h->Y1 <= h->Y0) return; float cap = (h->Y1 - h->Y0) / c.Size, wide = ImGui.CalcTextSize(figures ? Figures : Words).X / c.Size / (figures ? FiguresAre : WordsAre); if (wide <= 0) return;
        float fit = Math.Clamp(MathF.Min(1 / wide, CapIs * 1.08f / cap), .5f, 1.4f); if (MathF.Abs(fit - 1) > .035f) c.Fit = fit; float lift = FootIs - h->Y1 / c.Size * c.Fit; if (MathF.Abs(lift) > .03f) c.Lift = lift;
    }
    /// <summary>For the one place where ImGui writes by itself: how much a font is made smaller to fit.</summary>
    public float FitOf(Letter l, float px) => casts[(int)l][Theme.Cut(l, px)].Fit;
    /// <summary>What kind of lettering some words are set in, unless they are told otherwise.</summary>
    public static Letter Kind(string t, float size) => size >= Theme.GrandFrom ? Letter.Grand : Figure(t) ? Letter.Number : size >= Theme.TitleFrom ? Letter.Title : Letter.Text;
    /// <summary>Levels, counts and shares: nothing but figures and the signs between them.</summary>
    static bool Figure(string t) { int i = t.StartsWith("Lv. ") ? 4 : 0; bool any = false; for (; i < t.Length; i++) { char c = t[i]; if (c is >= '0' and <= '9') any = true; else if (c is not (' ' or '/' or '%' or '+' or '-' or '.' or ',' or 'x')) return false; } return any; }
    /// <summary>The font for some words and how large they come out. Where a font lacks even one of their letters, as the narrow title fonts do for accents and other scripts, all of them are set in the next plainer one.</summary>
    unsafe (Vector2 Size, int Face) Set(string t, float px, Letter l)
    {
        if (sizes.TryGetValue((t, px, l), out var v)) return v; int face = (int)l; while (true)
        {
            int cut = CutFor(face, px); using (Push(face, cut)) { var f = ImGui.GetFont(); bool all = true; if (face != Old) foreach (char c in t) if (c > ' ' && f.FindGlyphNoFallback(c) is null) { all = false; break; } if (all) { var c = casts[face][cut]; return sizes[(t, px, l)] = (new(ImGui.CalcTextSize(t).X * px * c.Fit / ImGui.GetFontSize(), px), face); } } face = face == (int)Letter.Text ? Old : (int)Letter.Text;
        }
    }
    /// <summary>Size in pixels of a line of text.</summary>
    public Vector2 Measure(string t, float size, Letter? l = null) => Set(t, size * S, l ?? Kind(t, size)).Size;
    /// <summary>While set, words are drawn without shadow or weight: for building up an edge out of copies.</summary>
    public bool Bare;
    /// <summary>align: 0 left, .5 centre, 1 right. Words over the open world get a soft dark edge all round, words on a panel a soft shadow beneath.</summary>
    public void Text(string t, Vector2 p, float size, uint col = Cream, float a = 1, float align = 0, bool shadow = true, Letter? l = null, bool? strong = null)
    {
        if (Bare) { shadow = false; strong = false; } strong ??= l is null && size >= Theme.StrongFrom; if (a <= .01f || t.Length == 0) return; float px = size * S; var (m, face) = Set(t, px, l ?? Kind(t, size)); p.X -= m.X * align; if (Layer == World) { if (p.X + m.X < Origin.X || p.X > Origin.X + Screen.X || p.Y + m.Y < Origin.Y || p.Y > Origin.Y + Screen.Y) return; p = Vector2.Clamp(p, Origin + new Vector2(4), Vector2.Max(Origin + new Vector2(4), Origin + Screen - m - new Vector2(4))); } Trace?.Items.Add(("text", t, new Box(p.X, p.Y, m.X, m.Y), Layer, size, a));
        int cut = CutFor(face, px); var c = casts[face][cut]; p = new(MathF.Round(p.X), MathF.Round(p.Y + c.Lift * px)); float o = MathF.Max(1, px * .055f); px *= c.Fit; using (Push(face, cut))
        {
            var f = ImGui.GetFont(); void Under(float x, float y, float k) => D.AddText(f, px, p + new Vector2(x, y) * o, C(Theme.Shade, a * a * k), t);
            if (shadow && Layer == World) { for (int i = 0; i < 8; i++) { var (sn, cs) = MathF.SinCos(i * MathF.PI / 4); Under(cs, sn, .5f); Under(cs * 2.2f, sn * 2.2f + .4f, .16f); } } else if (shadow) Under(.3f, 1, .5f); D.AddText(f, px, p, C(col, a), t); if (strong == true && face == (int)Letter.Text) D.AddText(f, px, p + new Vector2(px * Theme.Weight, 0), C(col, a * .8f), t);
        }
    }
    /// <summary>Text that must not be wider than maxW units: it shrinks a little, and is then cut short.</summary>
    public float TextFit(string t, Vector2 p, float size, float maxW, uint col = Cream, float a = 1, float align = 0)
    {
        var l = Kind(t, size); bool strong = size >= Theme.StrongFrom; float w = Measure(t, size, l).X / S; if (w > maxW) { float least = MathF.Min(size, MathF.Max(14, size * .8f)), was = size; size = MathF.Max(least, size * maxW / w * .995f); p.Y += (was - size) * S * .5f; t = Cut(t, size, maxW, l); } Text(t, p, size, col, a, align, true, l, strong); return size;
    }
    string Cut(string t, float size, float maxW, Letter? l = null) { if (Measure(t, size, l).X <= maxW * S) return t; int lo = 0, hi = t.Length; while (lo < hi) { int m = (lo + hi + 1) / 2; if (Measure(t[..m].TrimEnd() + "...", size, l).X <= maxW * S) lo = m; else hi = m - 1; } return t[..lo].TrimEnd() + "..."; }
    /// <summary>Breaks text into lines no wider than w pixels.</summary>
    public List<string> Wrap(string t, float size, float w)
    {
        if (wraps.TryGetValue((t, size * S, w), out var l)) return l; l = new(); string cur = ""; foreach (var word in t.Split(' ')) { var n = cur == "" ? word : cur + " " + word; if (Measure(n, size).X > w && cur != "") { l.Add(cur); cur = word; } else cur = n; if (Measure(cur, size).X > w) cur = Cut(cur, size, w / S); } if (cur != "") l.Add(cur); return wraps[(t, size * S, w)] = l;
    }
    /// <summary>A paragraph w pixels wide. Returns where the next line would start.</summary>
    public float Para(string t, Vector2 p, float size, float w, uint col = Cream, float a = 1, int most = 99, float align = 0, float gap = 1.28f) { var l = Wrap(t, size, w); int n = Math.Min(most, l.Count); for (int i = 0; i < n; i++) { Text(i == n - 1 && n < l.Count ? Cut(l[i] + " " + l[i + 1], size, w / S) : l[i], p, size, col, a, align, true, null, false); p.Y += size * S * gap; } return p.Y; }

    // --- Surfaces. Light falls from above: brighter at the top, one thin light edge up there, a soft shadow beneath. ---
    public void Rect(Box b, uint col, float a = 1, float round = 0) => D.AddRectFilled(b.Min, b.Max, C(col, a), round * S);
    public void Frame(Box b, uint col, float a = 1, float round = Theme.Round, float t = 1.5f) => D.AddRect(b.Min, b.Max, C(col, a), round * S, ImDrawFlags.None, t * S);
    /// <summary>A filled area that goes from one colour at its top to another at its foot.</summary>
    public unsafe void Grad(Box b, uint top, uint low, float a = 1, float round = 0, float aLow = -1)
    {
        if (b.H <= 0 || b.W <= 0) return; if (aLow < 0) aLow = a; var h = D.Handle; int from = h->VtxBuffer.Size; D.AddRectFilled(b.Min, b.Max, 0xFFFFFFFF, round * S); var v = h->VtxBuffer.Data; for (int i = from; i < h->VtxBuffer.Size; i++) { float t = Math.Clamp((v[i].Pos.Y - b.Y) / b.H, 0, 1); v[i].Col = C(Mix(top, low, t), (a + (aLow - a) * t) * (v[i].Col >> 24) / 255f); }
    }
    /// <summary>A soft band along an area's outline, from one distance to another. Below 0 is inside. Its strength goes from a0 to a1. Filled, everything within is as strong as a0, all in one piece and without a seam.</summary>
    public unsafe void Soft(Box b, float round, float from, float to, uint col, float a0, float a1 = 0, bool filled = false)
    {
        const int per = 5, n = per * 4, rows = 4; if (MathF.Max(a0, a1) <= .004f || b.W < 2 || b.H < 2) return; float half = MathF.Min(b.W, b.H) / 2, r = MathF.Min(round * S, half); var uv = ImGui.GetFontTexUvWhitePixel(); D.PushTextureID(ImGui.GetFontTexIdWhitePixel()); D.PrimReserve((rows - 1) * n * 6 + (filled ? (n - 2) * 3 : 0), rows * n); uint at = D.VtxCurrentIdx;
        for (int k = 0; k < rows; k++)
        {
            float q = k / (rows - 1f), d = MathF.Max(-half, (from + (to - from) * q) * S), e = (1 - q) * (1 - q), rr = MathF.Max(0, r + d), inset = MathF.Max(r, -d); uint c = C(col, a1 + (a0 - a1) * e); for (int i = 0; i < n; i++) { int w = i / per; float t = (w + i % per / (per - 1f)) * MathF.PI / 2; var (sn, cs) = MathF.SinCos(t); D.PrimWriteVtx(new((w is 0 or 3 ? b.Max.X - inset : b.X + inset) + cs * rr, (w < 2 ? b.Max.Y - inset : b.Y + inset) + sn * rr), uv, c); }
        }
        for (int k = 0; k < rows - 1; k++) for (int i = 0; i < n; i++) { uint p = at + (uint)(k * n + i), q = at + (uint)(k * n + (i + 1) % n); D.PrimWriteIdx((ushort)p); D.PrimWriteIdx((ushort)(p + n)); D.PrimWriteIdx((ushort)(q + n)); D.PrimWriteIdx((ushort)p); D.PrimWriteIdx((ushort)(q + n)); D.PrimWriteIdx((ushort)q); } if (filled) for (int i = 1; i < n - 1; i++) { D.PrimWriteIdx((ushort)at); D.PrimWriteIdx((ushort)(at + i)); D.PrimWriteIdx((ushort)(at + i + 1)); } D.PopTextureID();
    }
    /// <summary>A level line that fades out towards both its ends.</summary>
    public void Line(float x0, float x1, float y, uint col, float a, float t = 1) { t = MathF.Max(1, t * S); y = MathF.Round(y); float w = (x1 - x0) * .22f; uint c = C(col, a), z = C(col, 0); D.AddRectFilledMultiColor(new(x0, y), new(x0 + w, y + t), z, c, c, z); D.AddRectFilled(new(x0 + w, y), new(x1 - w, y + t), c); D.AddRectFilledMultiColor(new(x1 - w, y), new(x1, y + t), c, z, z, c); }
    /// <summary>Notes a solid area for the tests, so that two of them never cover each other by accident.</summary>
    public void Mark(Box b, string name, float a = 1) => Trace?.Items.Add(("panel", name, b, Layer, 0, a));
    /// <summary>A window. `edge` tints the light on its top edge, to say whose it is.</summary>
    public void Panel(Box b, float a = 1, string name = "panel", uint edge = Theme.Edge)
    {
        if (a <= .01f) return; Mark(b, name, a); Soft(b with { Y = b.Y + 4 * S }, Theme.Round, -4, Theme.Drop, Theme.Night, a * .42f); Grad(b, Theme.PanelTop, Theme.PanelLow, a * Theme.Solid, Theme.Round); Soft(b, Theme.Round, 0, -Theme.Inner, Theme.Night, a * .30f); Line(b.X + Theme.Round * .5f * S, b.Max.X - Theme.Round * .5f * S, b.Y, edge, a * .62f);
    }
    /// <summary>The slim bar along the top of a window, for its title.</summary>
    public void TitleBar(Box window, float a = 1, float tall = Theme.TitleBar) { var b = new Box(window.X, window.Y + 1 * S, window.W, tall * S); D.PushClipRect(b.Min, b.Max, true); Grad(b with { H = b.H + Theme.Round * S }, Theme.BarTop, Theme.BarLow, a * .85f, Theme.Round, a * .35f); D.PopClipRect(); Line(b.X, b.Max.X, b.Max.Y, Theme.Night, a * .5f, 1); Line(b.X, b.Max.X, b.Max.Y + MathF.Max(1, S), Theme.Rule, a * .5f, 1); }
    /// <summary>A card, or a row that can be picked. Gold light says that it is pointed at or chosen; `tint` says what it is about.</summary>
    public void Tile(Box b, float a = 1, bool hover = false, bool sel = false, uint tint = 0, float by = .2f)
    {
        uint top = Theme.TileTop, low = Theme.TileLow; if (tint != 0) { top = Mix(top, tint, by); low = Mix(low, tint, by * .7f); } if (sel || hover) { float k = sel ? .22f : .1f; top = Mix(top, Gold, k); low = Mix(low, Gold, k * .6f); } Soft(b, Theme.RoundTile, -1, 4, Theme.Night, a * .34f); Grad(b, top, low, a * .96f, Theme.RoundTile); Line(b.X + 3 * S, b.Max.X - 3 * S, b.Y, sel || hover ? Theme.Pale : Theme.Edge, a * (sel ? .75f : hover ? .55f : .26f)); if (sel || hover) Lit(b, a * (sel ? 1 : .6f));
    }
    /// <summary>Soft light around and just inside an area.</summary>
    public void Lit(Box b, float a = 1, uint col = Gold, float round = Theme.RoundTile) { Soft(b, round, 0, Theme.Glow, col, a * .42f); Soft(b, round, 0, -Theme.Glow * .8f, col, a * .34f); D.AddRect(b.Min, b.Max, C(col, a * .6f), round * S, ImDrawFlags.None, MathF.Max(1, 1.1f * S)); }
    /// <summary>A hollow that something lies in: a portrait, a field to type in, a place with nothing in it yet.</summary>
    public void Well(Box b, float a = 1, float round = Theme.RoundTile) { Grad(b, Theme.WellTop, Theme.WellLow, a * .92f, round); Soft(b, round, 0, -Theme.Glow, Theme.Night, a * .5f); Line(b.X + 3 * S, b.Max.X - 3 * S, b.Max.Y - 1, Theme.Edge, a * .16f); }
    /// <summary>A quiet band behind every other row of a list.</summary>
    public void Row(Box b, int i, float a = 1) { if ((i & 1) == 0) Rect(b, Theme.Edge, a * .055f, Theme.RoundTiny); }
    /// <summary>Where something is explained: darker than a window, and plain.</summary>
    public void Tip(Box b, float a = 1) { Soft(b with { Y = b.Y + 2 * S }, Theme.RoundSmall, -2, Theme.Drop * .6f, Theme.Night, a * .4f); Grad(b, Theme.TipTop, Theme.TipLow, a * .96f, Theme.RoundSmall); Line(b.X + 2 * S, b.Max.X - 2 * S, b.Y, Theme.Edge, a * .4f); }
    /// <summary>A gauge from 0 to 1: a dark trough, and a fill that is bright in its upper half. Ghost trails behind a loss; bite is the part about to be lost, which blinks.</summary>
    public void Bar(Box b, float v, uint col, float a = 1, float ghost = 0, float bite = 0)
    {
        v = Math.Clamp(v, 0, 1); float t = MathF.Max(3, MathF.Round(b.H * Theme.Slim)); b = new(b.X, MathF.Round(b.Mid.Y - t / 2), b.W, t); float r = b.H / 2 / S; Box Part(float x) => new(b.X, b.Y, MathF.Max(b.H, b.W * x), b.H); var bed = b.In(-MathF.Max(1, 1.2f * S)); Rect(bed, Theme.Trough, a * .82f, bed.H / 2 / S); Line(bed.X + bed.H / 2, bed.Max.X - bed.H / 2, bed.Max.Y, Theme.Edge, a * .22f);
        void Fill(Box f, uint c, float al, float q) { Grad(f, Mix(c, 0xFFFFFF, .34f), Mix(c, 0x000000, .30f), al, q); D.AddRectFilled(f.Min + new Vector2(f.H * .22f, MathF.Max(1, f.H * .12f)), new(f.Max.X - f.H * .22f, f.Y + f.H * .5f), C(0xFFFFFF, al * .22f), f.H * .2f); }
        if (ghost > v) Rect(Part(ghost), Cream, a * .55f, r); if (v > 0) Fill(Part(v), col, a, r); if (bite > 0 && v > 0) { float from = MathF.Max(0, v - bite); Fill(new Box(b.X + b.W * from, b.Y, MathF.Max(3 * S, b.W * (v - from)), b.H), Mix(Red, Cream, .35f + .35f * MathF.Sin((float)ImGui.GetTime() * 5)), a, from <= 0 ? r : 0); }
    }
    public static uint HpColor(float v) => v > .5f ? Theme.Life : v > .22f ? Theme.LifeMid : Theme.LifeLow;
    public float KeyWide(string k) => MathF.Max(24 * S, Measure(k, 15, Letter.Text).X + 14 * S);
    /// <summary>A keyboard key. Returns its width in pixels.</summary>
    public float Key(string k, Vector2 p, float a = 1) { var w = KeyWide(k); var b = new Box(p.X, p.Y, w, 24 * S); Rect(b, Theme.Night, a * .75f, Theme.RoundSmall); var c = new Box(b.X + 1, b.Y + 1, b.W - 2, b.H - 2 - MathF.Max(1, 2 * S)); Grad(c, Theme.KeyTop, Theme.KeyLow, a, Theme.RoundTiny); Line(c.X + 2, c.Max.X - 2, c.Y, Theme.Edge, a * .7f); Text(k, new(b.Mid.X, b.Y + 2.5f * S), 15, Theme.Cream, a, .5f, true, Letter.Text); return w; }
    /// <summary>What keeps loose words readable over sky and snow: a shade without an edge.</summary>
    public void Backing(Box b, float a) => Soft(b, Theme.Round, -3, 8, Theme.TipLow, MathF.Min(a, 1) * Theme.Loose, 0, true);
    public bool Button(Box b, string label, bool on = true, uint col = Gold, float size = 18, bool sel = false, string key = "", string sub = "", float a = 1)
    {
        Solid(b, label); bool h = on && Hover(b); float s = S; uint top = Theme.BarTop, low = Theme.TileLow; if (h || sel) { top = Mix(top, Gold, sel ? .34f : .18f); low = Mix(low, Gold, sel ? .2f : .1f); }
        if (on) Soft(b with { Y = b.Y + 1 * s }, Theme.RoundTile, -1, 4, Theme.Night, a * .5f); Grad(b, on ? top : Theme.TileLow, on ? low : Theme.PanelLow, a * (on ? .98f : .7f), Theme.RoundTile); Line(b.X + 3 * s, b.Max.X - 3 * s, b.Y, h || sel ? Theme.Pale : Theme.Edge, a * (on ? h || sel ? .8f : .42f : .12f)); if (on) Line(b.X + 3 * s, b.Max.X - 3 * s, b.Max.Y - MathF.Max(1, 1.6f * s), col is Gold or Theme.Dim ? Theme.Night : col, a * (col is Gold or Theme.Dim ? .35f : .6f), 1.6f); if (h || sel) Lit(b, a * (sel ? .9f : .7f));
        float ma = a * (on ? 1 : .55f), kw = key == "" ? 0 : KeyWide(key) + 9 * S, room = (b.W - 20 * S - kw) / S, lw = MathF.Min(room, Measure(label, size).X / S) * S, x = b.Mid.X - (lw + kw) / 2, y = sub == "" ? b.Mid.Y : b.Y + b.H * .34f;
        if (sub != "") lw = MathF.Min(lw, room * S); if (kw > 0) Key(key, new(x, y - 12 * S), ma); TextFit(label, new(x + kw, y - size * S * .54f), size, room, on ? sel ? Theme.Pale : Cream : Dim, ma); if (sub != "") Para(sub, new(b.Mid.X, b.Y + b.H * .34f + 15 * S), 14, b.W - 16 * S, Dim, ma, 2, .5f, 1.12f);
        if (on && Press(b)) { host.Play(Sfx.Click); return true; } return false;
    }
    /// <summary>How hard an element strikes somebody: 2x, 0.5x and so on.</summary>
    public static (string Text, uint Col, int Arrow) Verdict(float mult) => (mult <= .01f ? "0x" : mult < .3f ? "0.25x" : mult < .9f ? "0.5x" : mult < 1.1f ? "1x" : mult < 3 ? "2x" : "4x", mult < .9f ? Red : mult > 1.1f ? Green : Dim, mult < .9f ? -1 : mult > 1.1f ? 1 : 0);
    /// <summary>When in the turn a move comes, or nothing for the usual.</summary>
    public static string PaceWord(Pace p) => p switch { Pace.First => "always first", Pace.VeryHigh => "very quick", Pace.High => "quick", Pace.Low => "slow", Pace.Last => "always last", _ => "" };
    public static string AimWord(Aim a) => a switch { Aim.Foe => "One foe", Aim.Any => "Anyone", Aim.Self => "Itself", Aim.Ally => "Its partner", Aim.BothFoes => "Both foes", Aim.AllOthers => "Everyone else", Aim.OwnSide => "Your side", _ => "Everyone" };
    static string HitsWord(Move m) => PaceWord(m.Pace) is { Length: > 0 } p ? $"{AimWord(m.Aim)}, {p}" : AimWord(m.Aim); static string KindWord(Move m) => $"{(m.Element == Core.Element.None ? "Plain" : m.Element)}, {(m.Kind == MoveKind.Support ? "support" : m.Kind == MoveKind.Physical ? "physical" : "mystic")}";
    /// <summary>Everything needed to choose a move, on one card. The shape of the box picks the layout: a small one, a wide one with every word about it, or the tall one used in battle, which `now` fills in with what is true this turn.</summary>
    public void MoveCard(Box c, Move m, string key = "", float a = 1, bool on = true, bool hover = false, bool wide = false, MoveNow? now = null)
    {
        uint col = Theme.Of(m.Element), tint = Mix(col, Cream, .5f); float s = S, x = c.X + 14 * s, r = c.Max.X - 13 * s, room = (r - x) / s, ma = on ? a : a * .55f; bool aid = m.Kind == MoveKind.Support;
        Tile(c, a * (on ? 1 : .8f), hover, false, col, on ? Theme.Breath : Theme.Breath * .5f); Grad(new Box(c.X + 3 * s, c.Y + 9 * s, 3 * s, c.H - 18 * s), Mix(col, 0xFFFFFF, .25f), col, ma, 1.5f);
        string cost = $"{(now is { Cost: >= 0 } n0 ? n0.Cost : m.Stamina)} stamina", hold = m.Hold > 0 ? $"hold {m.Hold}" : "", power = aid ? "Support" : $"Power {m.Power}"; uint pc = aid ? Violet : Gold; float kw = key == "" ? 0 : Key(key, new(x, c.Y + 10 * s), ma) + 9 * s;
        void Pair(string l, uint lc, string t, uint tc, float y, float size = 15, float al = 1) { float tw = t == "" ? 0 : Measure(t, size).X / s + 10; if (t != "") Text(t, new(r, c.Y + y * s), size, tc, ma, 1); TextFit(l, new(x, c.Y + y * s), size, room - tw, lc, ma * al); }
        void Friend(TeamUp t, float px, float py, float w, bool lit) { string words = lit ? $"{t.With} joins in, +{t.Power}" : $"+{t.Power} beside {t.With}"; if (lit) Rect(new Box(px - 5 * s, py - 3 * s, w * s + 6 * s, 23 * s), Gold, a * .2f, Theme.RoundSmall); Element(t.With, new(px + 9 * s, py + 8.5f * s), 9, lit ? a : ma * .75f); TextFit(words, new(px + 24 * s, py), 15, w - 26, lit ? Gold : Dim, lit ? a : ma); }
        if (wide && c.H >= 110 * s)
        {
            Element(m.Element, new(x + kw + 11 * s, c.Y + 21 * s), 11, ma); Text(power, new(r, c.Y + 12 * s), 17, pc, ma, 1); TextFit(m.Name, new(x + kw + 29 * s, c.Y + 10 * s), 19, room - kw / s - 39 - Measure(power, 17).X / s, Cream, ma); Pair(KindWord(m), tint, hold == "" ? cost : $"{cost}, {hold}", Theme.Mine, 35);
            string who = HitsWord(m); TextFit(who, new(x, c.Y + 56 * s), 15, room, Dim, ma); if (m.TeamUp is { } t) Friend(t, x + MathF.Max(Measure(who, 15).X + 18 * s, room * s * .5f), c.Y + 56 * s, 0 + room - MathF.Max(Measure(who, 15).X / s + 18, room * .5f), now?.Lit ?? false);
            float y = Para(m.Description, new(x, c.Y + 78 * s), 15, r - x, Cream, ma, 2, 0, 1.13f); if (m.TeamUp is { Text.Length: > 0 } u && y + 16 * s < c.Max.Y) Para($"With {u.With}: {u.Text}", new(x, y), 15, r - x, Mix(Gold, Cream, .4f), ma, (int)((c.Max.Y - y - 4 * s) / (17 * s)), 0, 1.13f); return;
        }
        if (c.H < 130 * s) { Element(m.Element, new(x + kw + 8 * s, c.Y + 19 * s), 9, ma); TextFit(m.Name, new(x + kw + 23 * s, c.Y + 9 * s), 17, room - kw / s - 23, Cream, ma); Pair(power, pc, cost, Theme.Mine, 32); if (c.H > 66 * s) Pair(HitsWord(m), Dim, hold, Amber, 52); return; }
        // The tall card. Whatever stops it, or costs extra, is said where the description would be. Lines stand as far apart as there is room for.
        bool tired = now is { Strain: > 0 }, held = now is { Wait: > 0 }; float end = c.Max.Y - (now?.Foes.Count > 0 && !aid ? 33 : 6) * s, needs = (m.TeamUp is null ? 104 : 126) + (held || tired ? 28 : 0) + Wrap(m.Description, 14, r - x).Count * 17, air = Math.Clamp(((end - c.Y) / s - needs) / 6, 0, 5); float At(float line, int n) => c.Y + (line + air * n) * s;
        TextFit(m.Name, new(x + kw, c.Y + 12 * s), 18, room - kw / s, Cream, ma); Element(m.Element, new(x + 9 * s, At(46, 1)), 10, ma); TextFit(KindWord(m), new(x + 25 * s, At(38, 1)), 15, room - 25, tint, ma); Pair(power, pc, cost, tired ? Mix(Red, 0xFFFFFF, .25f) : Theme.Mine, 60 + air * 2); Pair(HitsWord(m), Cream, hold, Amber, 81 + air * 3, 15, .85f); if (m.TeamUp is { } tu) Friend(tu, x, At(103, 4), room, now?.Lit ?? false);
        float ty = At(m.TeamUp is null ? 104 : 126, 5); bool locked = now is { Wait: > 0 };
        if (locked || tired) { uint nc = locked ? Amber : Mix(Red, 0xFFFFFF, .3f); string say = locked ? now!.Wait == 1 ? "Ready next turn" : $"Locked for {now.Wait} turns" : now!.Fatal ? $"-{now.Strain} Vigor wears it out!" : $"Overexerts: -{now.Strain} Vigor"; if (tired && !locked && !now.Fatal && Measure(say + ", then rests", 15).X < c.W - 30 * s) say += ", then rests"; var band = new Box(c.X + 8 * s, ty - 1 * s, c.W - 16 * s, 24 * s); Rect(band, Mix(Ink, locked ? Amber : Red, .26f), a * .9f, Theme.RoundTiny); TextFit(say, new(band.Mid.X, band.Y + 3 * s), 15, c.W / s - 26, nc, a, .5f); ty += 28 * s; }
        Para(m.Description, new(x, ty), 14, r - x, Cream, MathF.Max(ma, a * .82f), Math.Max(1, (int)((end - ty) / (16.5f * s))), 0, 1.18f);
        if (aid || now is null) return; float fx = x, each = (r - x) / Math.Max(1, now.Foes.Count);
        foreach (var f in now.Foes) { var pic = new Box(fx, c.Max.Y - 32 * s, 28 * s, 28 * s); Portrait(pic, f.Species, f.Prismatic, f.Id, ma); var (vt, vc, dir) = Verdict(f.Mult); float tx = pic.Max.X + 5 * s; if (dir != 0) { Arrow(new(tx + 5 * s, c.Max.Y - 17 * s), 6, dir > 0, vc, ma); tx += 15 * s; } Text(vt, new(tx, c.Max.Y - 27 * s), 17, vc, ma); fx += each; }
    }
    /// <summary>What a condition does, in one plain line.</summary>
    public static string StatusWord(Status s) => s switch
    {
        Status.Scorched => $"Loses a sixteenth of its Vigor each turn, and hits {(1 - BattleEngine.ScorchedPower) * 100:0}% softer.", Status.Blighted => "Loses an eighth of its Vigor each turn.", Status.Chilled => "Harmless alone, but a second chill freezes it.", Status.Dazed => "Can't use moves. Losing any Vigor wakes it.", Status.Frozen => "Can't use moves until it thaws.",
        Status.Weary => "Its moves cost half as much stamina again.", Status.Rooted => "Can't swap out.", Status.Fading => "Worn out when the count runs down. Stepping out only pauses it.", Status.Alone => "Gets no team-ups, and gives none.", Status.Mending => "Gains a tenth of its Vigor each turn.", Status.Veiled => "The next attack on it does nothing.", Status.Sheltered => "Can't be given a bad condition.",
        Status.Eager => "Its moves cost half the stamina.", Status.Unmoored => "Nothing is strong or weak against it.", _ => "",
    };
    public static string StatWord(Stat s) => s switch { Stat.Vigor => "Health. With none left, it is worn out.", Stat.Stamina => "What moves are paid with.", Stat.Might => "How hard its physical moves hit.", Stat.Ward => "Softens physical moves that hit it.", Stat.Spirit => "How hard its mystic moves hit.", Stat.Poise => "Softens mystic moves that hit it.", _ => "Who acts sooner in a turn." };
    void Arrow(Vector2 c, float r, bool up, uint col, float a) { r *= S; float d = up ? -1 : 1; Vector2 tip = c + new Vector2(0, r * d), l = c + new Vector2(-r, -r * .7f * d), q = c + new Vector2(r, -r * .7f * d); if (up) D.AddTriangleFilled(tip, q, l, C(col, a)); else D.AddTriangleFilled(tip, l, q, C(col, a)); }
    public float ChipWide(string t) => Measure(t, 14).X + 14 * S;
    /// <summary>A small coloured label with dark writing. Returns its width in pixels.</summary>
    public float Chip(string t, Vector2 p, uint col, float a = 1) { float w = ChipWide(t); Mark(new Box(p.X, p.Y, w, 20 * S), "chip " + t, a); Grad(new Box(p.X, p.Y, w, 20 * S), Mix(col, 0xFFFFFF, .16f), Mix(col, 0x000000, .12f), a * .95f, Theme.RoundSmall); Text(t, new(p.X + 7 * S, p.Y + 2 * S), 14, Ink, a, 0, false); return w; }
    // --- Small portraits ---
    sealed class Shot { public readonly MeshFrame Frame = new(); public (int, bool, bool, float, float) Key; public float Time; }
    readonly Dictionary<int, Shot> shots = new();
    /// <summary>A portrait for lists. It is modelled once and then reused, so a page of dozens costs next to nothing; only the one with `move` set breathes.</summary>
    public void Portrait(Box b, int model, bool prismatic, int slot, float a = 1, bool silhouette = false, bool move = false)
    {
        if (a <= .02f) return; if (!shots.TryGetValue(slot, out var c)) shots[slot] = c = new(); var key = (model, prismatic, silhouette, b.W, b.H); if (move) c.Time += ImGui.GetIO().DeltaTime;
        if (move || key != c.Key)
        {
            c.Key = key; var m = KithModels.Get(model); float h = m.Tall; var cam = new Vector3(0, h * .72f, h * 2.6f); var v = new RenderView { CameraPos = cam, Origin = default, Size = b.Max - b.Min, ViewProj = Matrix4x4.CreateLookAt(cam, new Vector3(0, h * .47f, 0), Vector3.UnitY) * Matrix4x4.CreatePerspectiveFieldOfView(.60f, b.W / b.H, .05f, 100) };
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
        uint col = Theme.Of(e), dk = Mix(Theme.DarkOf(e), Theme.Night, .25f); r *= S; D.AddCircleFilled(c + new Vector2(0, 1.2f * S), r * 1.06f, C(Theme.Night, a * .5f), 24); D.AddCircleFilled(c, r, C(dk, a), 24); D.AddCircle(c, r * .95f, C(Mix(col, Theme.Night, .25f), a), 24, 1.3f * S); uint m = C(Mix(col, 0xFFFFFF, .35f), a); void T(float ax, float ay, float bx, float by, float cx, float cy) => D.AddTriangleFilled(c + new Vector2(ax, ay) * r, c + new Vector2(bx, by) * r, c + new Vector2(cx, cy) * r, m); void O(float x, float y, float q) => D.AddCircleFilled(c + new Vector2(x, y) * r, q * r, m, 14); void L(float ax, float ay, float bx, float by) => D.AddLine(c + new Vector2(ax, ay) * r, c + new Vector2(bx, by) * r, m, r * .15f);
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
    public static uint StatusColor(Status s) => Theme.Of(s);
}
