using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>The story as you see it: the tracker in the corner, the name of an area as you walk into it, the end of a chapter, and the journal in the satchel.
/// It only reads Tale and Wilds. Its mark is a small lantern, everywhere, so that nobody takes it for one of FFXIV's own quest marks.</summary>
public sealed class Journal(KithGame g)
{
    public const uint Amber = 0xF0B942, Sky = 0x9BD3F0; Ui ui = null!;
    public static string Title(int chapter) => chapter <= 0 ? "Prologue" : $"Chapter {chapter}";
    static string Until(int chapter) => chapter <= 0 ? "the prologue" : $"chapter {chapter}";
    static float Ease(float t) { t = Math.Clamp(t, 0, 1); return t * t * (3 - 2 * t); }
    static string First(string s) => s.Split('\n')[0].Trim();
    static string Way(Travel t) => t switch { Travel.Mount => "Riding", Travel.Teleport => "Teleporting", Travel.Fly => "Flying", _ => "" };
    static string WayWord(Travel t) => t switch { Travel.Mount => "You can ride again", Travel.Teleport => "You can teleport to places you have been", Travel.Fly => "The sky is open, and you can fly", _ => "" };
    static readonly Travel[] ways = [Travel.Mount, Travel.Teleport, Travel.Fly];

    // --- The lantern mark ---
    /// <summary>A little hanging lantern, 2r tall. Lit has a flame in it; a dark one is only an outline.</summary>
    public static void Lamp(Ui ui, Vector2 c, float r, uint col, float a, bool lit = true, float glow = 0)
    {
        if (a <= .01f) return; r *= ui.S; var d = ui.D; float w = r * .62f, line = MathF.Max(1.2f, r * .15f);
        if (glow > 0) for (int i = 3; i > 0; i--) d.AddCircleFilled(c, r * (.95f + i * .27f), Ui.C(col, a * glow * .13f), 28);
        d.AddCircle(c + new Vector2(0, -r * .86f), r * .24f, Ui.C(Ui.Ink, a * .8f), 12, line * 2.2f); Body(w + line * .9f, r + line * .9f); d.PathFillConvex(Ui.C(Ui.Ink, a * .92f));
        d.AddCircle(c + new Vector2(0, -r * .86f), r * .24f, Ui.C(col, a), 12, line); Body(w, r); d.PathStroke(Ui.C(col, a), ImDrawFlags.Closed, line); if (!lit) return;
        var f = c + new Vector2(0, r * .22f); d.AddTriangleFilled(f + new Vector2(-r * .27f, -r * .03f), f + new Vector2(0, -r * .62f), f + new Vector2(r * .27f, -r * .03f), Ui.C(col, a)); d.AddCircleFilled(f + new Vector2(0, r * .07f), r * .29f, Ui.C(col, a), 14); d.AddCircleFilled(f + new Vector2(0, r * .13f), r * .14f, Ui.C(0xFFF4D0, a), 10);
        void Body(float x, float y) { d.PathLineTo(c + new Vector2(-x * .5f, -y * .62f)); d.PathLineTo(c + new Vector2(x * .5f, -y * .62f)); d.PathLineTo(c + new Vector2(x, -y * .22f)); d.PathLineTo(c + new Vector2(x * .74f, y * .74f)); d.PathLineTo(c + new Vector2(-x * .74f, y * .74f)); d.PathLineTo(c + new Vector2(-x, -y * .22f)); }
    }
    void Flame(Vector2 c, float r, uint col, float a, bool lit)
    {
        r *= ui.S; if (!lit) { ui.D.AddCircle(c + new Vector2(0, r * .2f), r * .55f, Ui.C(col, a * .7f), 14, 1.4f * ui.S); return; }
        ui.D.AddCircleFilled(c + new Vector2(0, r * .25f), r * .68f, Ui.C(col, a), 14); ui.D.AddTriangleFilled(c + new Vector2(-r * .63f, r * .1f), c + new Vector2(0, -r * 1.1f), c + new Vector2(r * .63f, r * .1f), Ui.C(col, a));
    }
    void Tick(Vector2 c, float r, uint col, float a) { r *= ui.S; float t = r * .34f; ui.D.AddLine(c + new Vector2(-r * .8f, 0), c + new Vector2(-r * .2f, r * .6f), Ui.C(col, a), t); ui.D.AddLine(c + new Vector2(-r * .2f, r * .6f), c + new Vector2(r * .85f, -r * .6f), Ui.C(col, a), t); }
    /// <summary>A breath of dusk behind loose words: an oval that fades evenly from the middle out, so that it has no edge anywhere.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)] public static void Haze(Ui ui, Box b, float soft, float a, uint col = 0x10172C)
    {
        const int rings = 14, turns = 56; if (a <= .01f) return; soft *= ui.S; var d = ui.D; var uv = ImGui.GetFontTexUvWhitePixel(); var c = b.Mid + new Vector2(.37f, .41f); var r = new Vector2(b.W / 2 + soft, b.H / 2 + soft * .5f); d.PushTextureID(ImGui.GetFontTexIdWhitePixel()); d.PrimReserve((rings * 2 - 1) * turns * 3, rings * turns + 1); uint at = d.VtxCurrentIdx; d.PrimWriteVtx(c, uv, Ui.C(col, a));
        for (int k = 1; k <= rings; k++) { float q = k / (float)rings; uint shade = Ui.C(col, a * (.5f + .5f * MathF.Cos(MathF.PI * MathF.Pow(q, 1.5f)))); for (int i = 0; i < turns; i++) { float t = (i + .5f) * MathF.Tau / turns; d.PrimWriteVtx(c + new Vector2(MathF.Cos(t), MathF.Sin(t)) * r * q, uv, shade); } }
        void Tri(uint x, uint y, uint z) { d.PrimWriteIdx((ushort)x); d.PrimWriteIdx((ushort)y); d.PrimWriteIdx((ushort)z); } uint V(int k, int i) => at + 1 + (uint)((k - 1) * turns + i % turns);
        for (int i = 0; i < turns; i++) { Tri(at, V(1, i), V(1, i + 1)); for (int k = 1; k < rings; k++) { Tri(V(k, i), V(k + 1, i), V(k + 1, i + 1)); Tri(V(k, i), V(k + 1, i + 1), V(k, i + 1)); } } d.PopTextureID();
    }
    /// <summary>Words with a soft dark edge of their own, for the open sky.</summary>
    public static void Bold(Ui ui, string t, Vector2 p, float size, float room, uint col, float a, float align)
    {
        var note = ui.Trace; ui.Trace = null; float o = MathF.Max(1.6f, size * ui.S * .05f); for (int ring = 2; ring > 0; ring--) for (int i = 0; i < 8; i++) { float k = (i + ring * .5f) * MathF.PI / 4; ui.TextFit(t, p + new Vector2(MathF.Cos(k), MathF.Sin(k)) * o * (ring == 1 ? 1 : 2.1f), size, room, 0x0C1222, a * a * (ring == 1 ? .34f : .13f), align); }
        ui.Trace = note; ui.TextFit(t, p, size, room, col, a, align);
    }

    // --- What has happened since the last frame ---
    bool heard; Area? due; bool first; float dueFor; Area? shown; bool big; float age = 99, quiet; readonly Dictionary<string, double> told = new(); SaveData? of; readonly HashSet<int> had = new(); JournalChapter? ended; Dialogue? moment; float since; readonly HashSet<string> covers = new(); double coversTo;
    /// <summary>Called once a frame, before anything is drawn.</summary>
    public void Look(Ui u)
    {
        ui = u; if (!heard) { heard = true; g.Wilds.Entered += Enter; if (g.Wilds.Here is { } now) Enter(now, false); } age += g.Dt; dueFor += g.Dt;
        if (of != g.Save || !g.Save.Started) { if (of != g.Save) { told.Clear(); due = null; if (g.Wilds.Here is { } now) Enter(now, false); } of = g.Save; ended = null; moment = null; Copy(); }
        else if (g.Save.Journey.Chapters.Count != had.Count) { int last = -99; foreach (int n in g.Save.Journey.Chapters) if (!had.Contains(n)) last = Math.Max(last, n); Copy(); if (g.Tale.Journal.FirstOrDefault(c => c.Number == last) is { } c) Finish(c); }
        void Copy() { had.Clear(); had.UnionWith(g.Save.Journey.Chapters); } bool calm = g.Free && g.Trade is null && g.Invitation is null && g.Intro > 5; quiet = calm ? quiet + g.Dt : 0;
        if (moment is not null && g.Talk != moment) { moment = null; if (since < 3 && !closed) quiet = 0; else ended = null; } if (ended is not null && moment is null && quiet > .5f) { since = 0; closed = false; g.Talk = moment = new Dialogue { Pages = [new string(' ', 120)], Done = () => closed = true }; g.Prompt = ""; g.Host.Play(Sfx.Kindle); }
        Follow();
    }
    bool closed; void Enter(Area a, bool isNew) { if (!isNew && told.TryGetValue(a.Id, out var t) && g.Clock - t < 240) return; if (due == a && first) return; due = a; first = isNew; dueFor = 0; }

    // --- Coming into an area ---
    /// <summary>In words, whether the kith of an area are stronger than your light reaches. Nothing if they aren't.</summary>
    string Beyond(Area a) => a.MinLevel > g.Save.LevelCap ? "Stronger than your light reaches yet" : a.MaxLevel > g.Save.LevelCap ? "Some are stronger than your light reaches" : "";
    /// <summary>The name of an area: large the first time, one small line after that, and never over a battle, a talk or other news.</summary>
    public void AreaBanner(Ui u, Box chat, float left, float right)
    {
        ui = u; bool clear = g.Free && g.Invitation is null && g.Intro > 5 && g.BannerAge > 3.6f; if (due is not null && !clear && !first && dueFor > 12) due = null;
        if (due is { } next && clear && (age > 6 || shown is null || !big && age > 1)) { if (next == g.Wilds.Here) { shown = next; big = first; age = 0; told[next.Id] = g.Clock; } due = null; } if (shown is not { } a) return;
        if (!clear && age < Hold) age = Hold; float v = Ease(age / In) * Ease(1 - (age - Hold) / Out); if (v <= .01f) { if (age > Hold) shown = null; return; }
        float s = ui.S, mid = ui.Origin.X + ui.Screen.X / 2 + (left - right) / 2 * s, top = ui.Origin.Y + MathF.Min(ui.Screen.Y * .13f, 146 * s), room = MathF.Min(900, ui.Wide - left - right - 784); string name = First(g.Wilds.NameOf(a)), more = big && a.MinLevel > g.Save.LevelCap + 4 && Story.Lines("ahead", 0) is { Length: > 0 } said ? said[0] : Beyond(a), lv = a.MinLevel == a.MaxLevel ? $"level {a.MinLevel}" : $"level {a.MinLevel} to {a.MaxLevel}";
        if (!big)
        {
            string band = $"Lv. {a.MinLevel}-{a.MaxLevel}"; float lw = ui.Measure(band, 17).X / s, nw = MathF.Min(room - lw - 40, ui.Measure(name, 25).X / s), w = nw + lw + 40; var line = Clear(new Box(mid - w / 2 * s, top, w * s, 34 * s), chat); if (line.Y > ui.Origin.Y + ui.Screen.Y * .3f) { shown = null; return; } Haze(ui, line, 130, v * .2f); ui.Mark(line, "area", v);
            float x = line.X; Lamp(ui, new(x + 9 * s, line.Mid.Y), 10, more == "" ? Ui.Gold : Amber, v); Bold(ui, name, new(x + 26 * s, line.Y + 3 * s), 25, nw, Ui.Cream, v, 0); Bold(ui, band, new(line.Max.X, line.Y + 9 * s), 17, 200, more == "" ? Ui.Gold : Amber, v, 1); return;
        }
        float half = MathF.Max(170, MathF.Min(room, ui.Measure(name, 54).X / s) / 2), rise = (1 - Ease(age / In)) * 8 * s; float tw = MathF.Min(room, 620); var tail = more == "" ? [] : ui.Wrap(more, 18, tw * s); foreach (var l in tail) half = MathF.Max(half, ui.Measure(l, 18).X / s / 2); var b = Clear(new Box(mid - half * s, top, half * 2 * s, (122 + tail.Count * 25) * s), chat); if (b.Y > ui.Origin.Y + ui.Screen.Y * .3f) { shown = null; return; } Haze(ui, b, 230, v * .22f); ui.Mark(b, "area", v);
        Bold(ui, name, new(mid, b.Y + rise), 54, room, Ui.Cream, v, .5f); float ry = b.Y + 78 * s, reach = (half - 6) * s * Ease(age / 1.6f); uint g0 = Ui.C(Ui.Gold, v * .9f), g1 = Ui.C(Ui.Gold, 0); float gap = 17 * s, thick = 1.6f * s;
        if (reach > gap) { ui.D.AddRectFilledMultiColor(new(mid - reach, ry - thick / 2), new(mid - gap, ry + thick / 2), g1, g0, g0, g1); ui.D.AddRectFilledMultiColor(new(mid + gap, ry - thick / 2), new(mid + reach, ry + thick / 2), g0, g1, g1, g0); } Lamp(ui, new(mid, ry + 1 * s), 11, Ui.Gold, v, true, .8f);
        Bold(ui, $"Wild kith, {lv}", new(mid, b.Y + 96 * s), 20, room, Ui.Gold, v, .5f); for (int i = 0; i < tail.Count; i++) Bold(ui, tail[i], new(mid, b.Y + (124 + i * 25) * s), 18, tw, Amber, v * Ease((age - 1) / .8f), .5f);
    }
    float In => big ? .9f : .4f; float Hold => big ? 4.6f : 2.8f; float Out => big ? 1.3f : .8f; static bool Meet(Box a, Box b) => a.X < b.Max.X && b.X < a.Max.X && a.Y < b.Max.Y && b.Y < a.Max.Y;
    static Box Clear(Box b, Box chat) => chat.W > 0 && Meet(b, chat) ? b with { Y = chat.Max.Y + 14 } : b;
    /// <summary>What stands under the little map: where you are, and how strong its kith are. Returns how much room it took.</summary>
    public float Place(Ui u, float right, float mid, float top, float a)
    {
        ui = u; float s = ui.S; string zone = g.Zone is { Name.Length: > 0 } z ? z.Name : First(g.Host.ZoneName), name, sub; uint col = Ui.Dim; if (g.Wilds.Here is { } at) { name = First(g.Wilds.NameOf(at)); sub = $"{zone}, Lv. {at.MinLevel}-{at.MaxLevel}"; if (Beyond(at) != "") col = Amber; } else if (g.Zone is { } f) { name = zone; sub = $"Lv. {f.MinLevel}-{f.MaxLevel}"; if (f.MinLevel > g.Save.LevelCap) col = Amber; } else { name = zone; sub = g.Host.City ? "City" : ""; } if (name == "") return 0;
        float w = MathF.Min(300, MathF.Max(ui.Measure(name, 17).X, ui.Measure(sub, 14).X) / s + 24), h = sub == "" ? 28 : 46, x = MathF.Min(mid - w / 2 * s, right - w * s); var b = new Box(x, top, w * s, h * s); ui.Mark(b, "place", a); ui.Backing(b, a); ui.TextFit(name, new(b.Mid.X, b.Y + 5 * s), 17, w - 20, Ui.Cream, a, .5f); if (sub != "") ui.TextFit(sub, new(b.Mid.X, b.Y + 26 * s), 14, w - 20, col, a, .5f); return h;
    }

    // --- The tracker ---
    string step = ""; float stepAge = 99, name = 1; int done;
    void Follow() { stepAge += g.Dt; if (g.Tale.Next is not { } n) { step = ""; return; } string now = $"{n.Quest.Id}/{n.Step}"; if (now != step) { step = now; stepAge = 0; done = n.Done; } else if (n.Done != done) { done = n.Done; stepAge = MathF.Min(stepAge, 0); } name += ((stepAge < 16 || !g.Free ? 1 : 0) - name) * MathF.Min(1, g.Dt * 4); if (name < .02f) name = 0; }
    /// <summary>How far, in steps a person would say: every yalm close by, fives and tens further off.</summary>
    public static string Far(float d) => d < 8 ? "Here" : d < 30 ? $"{d:0} yalms" : d < 200 ? $"{MathF.Round(d / 5) * 5:0} yalms" : $"{MathF.Round(d / 10) * 10:0} yalms";
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }
    /// <summary>What to do now, how much of it is done, and where. Returns its height, or 0 when there is nothing to say.</summary>
    public float Tracker(Ui u, float x, float y, float w, float a, Box chat)
    {
        ui = u; if (a < .02f) return 0; var (t, d) = g.Goal(); if (t == "") return 0; float s = ui.S; var tale = g.Tale.Goal(); var n = tale is { } said && said.Title == t ? g.Tale.Next : null; string advice = "", go = "";
        if (n is not null) { t = n.Do.Tracker; if (n.Do.At is { Place: "" } to && to.Territory == g.Host.Territory && Journey.Person(n.Do) == "" && n.Do.Kind is not (StepKind.Reach or StepKind.Rest or StepKind.Elder) && !g.Tale.OtherWay) d = $"Anywhere in {(g.Zone is { Name.Length: > 0 } land ? land.Name : First(g.Host.ZoneName))}"; } else if (g.Save.Started && g.Tale.Next is null && g.Save.Team.Exists(k => k.Hp > 0)) (advice, go) = Roads.Advice(g.Save, g.Zone); int need = n is null || n.Do.Kind == StepKind.Bring ? 1 : n.Do.Count; var mark = n is null && !g.Tale.Tired ? null : g.Tale.Mark; string far = mark is { } m ? Far(Flat(m.Pos, g.Host.PlayerPos)) : ""; float right = x + w; w = Math.Clamp(ui.Measure(t, 18).X / s + 54, w, ui.Wide > 2100 ? 500 : 380); x = right - w; float inner = w - 52, fw = far == "" ? 0 : ui.Measure(far, 15).X / s + 12, aw = far is "" or "Here" ? 0 : 22;
        float top = n is null ? 0 : 19 * name; var lines = ui.Wrap(t, 18, inner * s); int cut = d.IndexOf('\n'); string place = cut < 0 ? "" : d[(cut + 1)..]; if (cut >= 0) d = d[..cut]; /* a place in another land has a line of its own */ int one = d == "" ? 0 : Math.Min(g.Tale.OtherWay ? 3 : 2, ui.Wrap(d, 15, (inner - fw - aw) * s).Count), its = place == "" ? 0 : Math.Min(2, ui.Wrap(place, 15, inner * s).Count), two = one + its; int adv = advice == "" ? 0 : ui.Wrap(advice, 15, inner * s).Count, more = go == "" ? 0 : ui.Wrap(go, 15, inner * s).Count; float h = 20 + top + lines.Count * 23 + (need > 1 ? 23 : 0) + two * 19 + (adv + more > 0 ? 8 + (adv + more) * 19 : 0); if (top > 0 && y + h > ui.Tall - 88) { h -= top; top = 0; } /* little room down here: leave some for the news */ var b = ui.At(x, y, w, h);
        if (chat.W > 0 && Meet(b, chat)) { float left = (chat.X - ui.Origin.X) / s - w - 12; if (left < ui.Wide * .55f) return 0; b = b with { X = ui.Origin.X + left * s }; }
        if (b.Max.Y > ui.Origin.Y + ui.Screen.Y - 12 * s) return 0;
        bool click = n is not null && g.Free && a > .5f; if (click) ui.Solid(b, "tracker"); bool h0 = click && ui.Hover(b); float flash = n is null ? 0 : Ease(1 - stepAge / 1.8f); if (a > .5f) ui.Keep(b); ui.Mark(b, "goal", a); ui.Backing(b, a); if (flash > 0 || h0) ui.Frame(b, Ui.Gold, a * MathF.Max(flash, h0 ? .8f : 0), 10);
        float lx = b.X + 38 * s, ty = b.Y + 9 * s; Lamp(ui, new(b.X + 20 * s, b.Y + (20 + top * .5f) * s), 11, n is null && g.Save.Started && g.Tale.Tired ? Ui.Red : Ui.Gold, a, true, .5f + flash);
        if (top > 2) { ui.TextFit(n!.Quest.Name, new(lx, ty), 15, inner, Ui.Gold, a * Math.Clamp(name * 2 - 1, 0, 1)); ty += top * s; } ty = ui.Para(t, new(lx, ty), 18, inner * s, Ui.Cream, a, 9, 0, 23 / 18f);
        if (need > 1)
        {
            string count = $"{n!.Done} of {need}"; float px = lx + 5 * s; if (need <= 8) { for (int i = 0; i < need; i++) { Flame(new(px, ty + 9 * s), 7, i < n.Done ? Ui.Gold : Ui.Dim, a, i < n.Done); px += 20 * s; } ui.Text(count, new(px + 2 * s, ty + 1 * s), 15, Ui.Gold, a); }
            else { float cw = ui.Measure(count, 15).X; ui.Bar(new Box(lx, ty + 6 * s, inner * s - cw - 14 * s, 7 * s), n.Done / (float)need, Ui.Gold, a); ui.Text(count, new(lx + inner * s, ty + 1 * s), 15, Ui.Gold, a, 1); } ty += 23 * s;
        }
        if (two > 0) { if (aw > 0) Arrow(new(lx + 7 * s, ty + 9 * s), mark!.Value.Pos, 7, a); ui.Para(d, new(lx + aw * s, ty), 15, (inner - fw - aw) * s, Ui.Dim, a, one, 0, 19 / 15f); if (its > 0) ui.Para(place, new(lx, ty + one * 19 * s), 15, inner * s, Ui.Dim, a, its, 0, 19 / 15f); if (far != "") ui.Text(far, new(b.Max.X - 14 * s, ty), 15, Ui.Gold, a, 1); ty += two * 19 * s; }
        if (adv + more > 0) { ty += 6 * s; ty = ui.Para(advice, new(lx, ty), 15, inner * s, Ui.Dim, a, 9, 0, 19 / 15f); if (go != "") ui.Para(go, new(lx, ty), 15, inner * s, Ui.Green, a, 9, 0, 19 / 15f); } if (h0 && ui.Press(b)) { pick = -99; quest = ""; g.Satchel.Show(Page.Journal); } return h;
    }
    /// <summary>Points to a place the way the camera sees it: up is straight ahead.</summary>
    void Arrow(Vector2 c, Vector3 to, float r, float a)
    {
        var p = g.Host.PlayerPos; var cam = g.Host.View.CameraPos; var f = new Vector2(p.X - cam.X, p.Z - cam.Z); f = f.LengthSquared() < .01f ? new(0, -1) : Vector2.Normalize(f); var d = new Vector2(to.X - p.X, to.Z - p.Z); if (d.LengthSquared() < .01f) return; d = Vector2.Normalize(d);
        var up = new Vector2(d.X * -f.Y + d.Y * f.X, -(d.X * f.X + d.Y * f.Y)); var side = new Vector2(-up.Y, up.X); r *= ui.S; ui.D.AddTriangleFilled(c + up * r, c - up * r * .75f + side * r * .72f, c - up * r * .3f, Ui.C(Ui.Gold, a)); ui.D.AddTriangleFilled(c + up * r, c - up * r * .3f, c - up * r * .75f - side * r * .72f, Ui.C(Ui.Mix(Ui.Gold, Ui.Ink, .25f), a));
    }

    // --- How far kith can grow, and why ---
    public bool Full(Kith k) => k.Level >= g.Save.LevelCap && k.Level < BattleRules.MaxLevel;
    /// <summary>Said of a kith that has filled your light. Nothing is wrong with it.</summary>
    public const string Waiting = "Waiting for your light to grow";
    /// <summary>What holds the limit where it is, or nothing once the story lets kith grow all the way.</summary>
    public string Why => Journey.LiftedBy(g.Save) is { } c ? $"until {Until(c.Number)} is finished" : "";

    // --- Aetherytes ---
    string at = ""; double nextAt; bool met;
    /// <summary>Whether you have rested by this aetheryte before.</summary>
    public bool Remembered
    {
        get
        {
            if (g.Clock < nextAt) return met; nextAt = g.Clock + .5; var you = g.Host.PlayerPos; at = ""; float by = 60; foreach (var p in g.Host.Places) if (p.Aetheryte && Flat(you, new(p.X, 0, p.Z)) is var d && d < by) { by = d; at = p.Key; }
            if (at == "") foreach (var a in Areas.In(g.Host.Territory)) if (a.Aetheryte && Flat(you, new(a.X, 0, a.Z)) is var d && d < by) { by = d; at = a.Key; } if (at == "") at = g.Host.ZoneName; return met = at == "" || g.Save.Journey.Checkpoints.Contains($"{g.Host.Territory}:{at}");
        }
    }

    // --- The end of a chapter ---
    void Finish(JournalChapter c)
    {
        ended = c; covers.Clear(); covers.Add($"{Title(c.Number)} finished"); foreach (var w in ways) if ((c.Opens & w) != 0) covers.Add(w switch { Travel.Mount => "You may ride again", Travel.Teleport => "You may teleport again", _ => "The sky is open to you" }); if (Next(c) is { } n) covers.Add(n.Name); coversTo = g.Clock + 90;
    }
    JournalChapter? Next(JournalChapter c) => g.Tale.Journal.FirstOrDefault(x => x.State == TaleState.Now && x.Number > c.Number);
    /// <summary>News that the end of the chapter tells already.</summary>
    public bool Covers(string banner) => g.Clock < coversTo && covers.Contains(banner);
    /// <summary>A talk that is really the end of a chapter.</summary>
    public bool Holds(Dialogue? t) => t is not null && t == moment;
    /// <summary>One calm picture: what is over, what it gave you, and what comes next. It goes by itself, or with a key.</summary>
    public void Ending(Ui u, Box chat)
    {
        ui = u; if (ended is not { } c || moment is not { } m) return; since += g.Dt; if (m.Age > 60 && since < 5) since = 5; if (since > 20) { m.Age = 99; g.NextPage(); return; }
        float was = ui.Fit(1060, 760), s = ui.S, a = Ease(since / .9f) * Ease((20 - since) / 1.2f); var o = ui.Origin; var full = ui.Screen; void Veil(float l, float t, float r, float b2, float k) { if (r > l && b2 > t) ui.D.AddRectFilled(new(l, t), new(r, b2), Ui.C(0x0A0D18, a * k)); }
        // The chat stays readable through it.
        if (chat.W > 0) { Veil(o.X, o.Y, o.X + full.X, chat.Y, .9f); Veil(o.X, chat.Max.Y, o.X + full.X, o.Y + full.Y, .9f); Veil(o.X, chat.Y, chat.X, chat.Max.Y, .9f); Veil(chat.Max.X, chat.Y, o.X + full.X, chat.Max.Y, .9f); Veil(chat.X, chat.Y, chat.Max.X, chat.Max.Y, .4f); } else Veil(o.X, o.Y, o.X + full.X, o.Y + full.Y, .9f);
        float mid = o.X + full.X / 2, top = o.Y + full.Y / 2 - 345 * s; var body = new Box(mid - 500 * s, top - 10 * s, 1000 * s, 710 * s); Haze(ui, new Box(mid - 520 * s, top + 40 * s, 1040 * s, 610 * s), 420, a * .93f, 0x0A0D18); ui.Solid(body, "chapter end"); ui.Mark(body, "chapter end", a); float V(float from) => Ease((since - from) / .9f) * a; Vector2 At(float y, float from) => new(mid, top + (y + (1 - Ease((since - from) / .9f)) * 9) * s);
        ui.Text($"{(c.Number <= 0 ? "The prologue" : Title(c.Number))} is finished", At(0, .3f), 22, Ui.Gold, V(.3f), .5f); ui.TextFit(c.Name, At(30, .5f), 64, 960, Ui.Cream, V(.5f), .5f);
        // What the Elder gave you, or your own lantern for the prologue
        var em = At(212, 1.1f); float v = V(1.1f), beat = .9f + .1f * MathF.Sin(since * 1.7f); uint tint = c.Elder is { } el ? KithModels.ElementColor(GameData.GetSpecies(el.Species).Primary) : Ui.Gold; for (int i = 7; i > 0; i--) ui.D.AddCircleFilled(em, (50 + i * 9) * s * beat, Ui.C(Ui.Mix(tint, Ui.Gold, .4f), v * .035f), 48);
        for (int i = 0; i < 12; i++) { float t = i * MathF.Tau / 12 + since * .05f, r0 = 76 * s, r1 = (i % 2 == 0 ? 91 : 84) * s; var dir = new Vector2(MathF.Cos(t), MathF.Sin(t)); ui.D.AddLine(em + dir * r0, em + dir * (r0 + (r1 - r0) * Ease((since - 1.4f) / 1.2f)), Ui.C(Ui.Gold, v * .55f), 2 * s); }
        ui.D.AddCircle(em, 66 * s, Ui.C(Ui.Gold, v * .9f), 6, 3 * s); if (c.Elder is { } e) ui.Element(GameData.GetSpecies(e.Species).Primary, em, 44, v); else Lamp(ui, em, 38, Ui.Gold, v, true, .6f);
        ui.TextFit(c.Elder is { } e1 ? e1.SigilName : "Your lantern is lit", At(306, 1.3f), 24, 900, Ui.Cream, V(1.3f), .5f); ui.TextFit(c.Elder is { } e2 ? $"{e2.Name} vouches for you" : "And it has somebody to shine for", At(336, 1.3f), 17, 900, Ui.Dim, V(1.3f), .5f);
        // The road: one more lamp is lit
        var all = g.Tale.Journal; float gap = MathF.Min(62, 860f / Math.Max(1, all.Count)), v2 = V(2.1f); for (int i = 0; i < all.Count; i++)
        {
            var q = new Vector2(mid + (i - (all.Count - 1) / 2f) * gap * s, top + 400 * s); bool lit = all[i].State == TaleState.Done, now = all[i].Number == c.Number; float kindle = now ? Ease((since - 2.7f) / .8f) : 0; if (i + 1 < all.Count) ui.D.AddLine(q + new Vector2(14 * s, 0), q + new Vector2((gap - 14) * s, 0), Ui.C(lit && !now ? Ui.Gold : Ui.Dim, v2 * (lit && !now ? .7f : .25f)), 1.6f * s);
            Lamp(ui, q, now ? 13 + 3 * kindle : 12, lit ? Ui.Gold : Ui.Dim, v2 * (lit ? 1 : .45f), lit && (!now || kindle > .1f), kindle * 1.3f);
        }
        // What has changed for you
        float y = 440; if (c.NextCap > c.LevelCap) ui.TextFit(c.NextCap >= BattleRules.MaxLevel ? "Your light reaches all the way. Kith can grow as far as they like" : $"Your light reaches further. Kith can now grow to level {c.NextCap}", At(y, 3), 23, 960, Ui.Cream, V(3), .5f); if (c.NextCap > c.LevelCap) y += 36; foreach (var w in ways) if ((c.Opens & w) != 0) { ui.TextFit(w == Travel.Teleport ? "The Wickway is lit. " + WayWord(w) : WayWord(w), At(y, 3.5f), 23, 960, Ui.Green, V(3.5f), .5f); y += 36; } y = MathF.Max(y, 516);
        float v3 = V(4.2f), wide = 190 * s * Ease((since - 4.2f) / 1.2f), ly = top + (y + 6) * s; uint c0 = Ui.C(Ui.Gold, v3 * .8f), c1 = Ui.C(Ui.Gold, 0); ui.D.AddRectFilledMultiColor(new(mid - wide, ly), new(mid, ly + 1.6f * s), c1, c0, c0, c1); ui.D.AddRectFilledMultiColor(new(mid, ly), new(mid + wide, ly + 1.6f * s), c0, c1, c1, c0);
        if (Next(c) is { } n) { ui.Text($"Next, {(n.Number <= 0 ? "the prologue" : $"chapter {n.Number}")}", At(y + 24, 4.2f), 17, Ui.Gold, v3, .5f); ui.TextFit(n.Name, At(y + 46, 4.4f), 36, 960, Ui.Cream, V(4.4f), .5f); } else ui.TextFit("That is the whole story, so far", At(y + 38, 4.4f), 28, 960, Ui.Cream, V(4.4f), .5f);
        float v4 = V(5), kw = ui.KeyWide("F"), lw = ui.Measure("Continue", 17).X, kx = mid - (kw + 10 * s + lw) / 2, ky = top + 664 * s; if (v4 > .01f) ui.Key("F", new(kx, ky), v4); ui.Text("Continue", new(kx + kw + 10 * s, ky + 2 * s), 17, Ui.Dim, v4); if (ui.Press(body)) g.NextPage(); ui.S = was;
    }

    // --- The journal, a page of the satchel ---
    int pick = -99; string quest = "";
    /// <summary>For the satchel: draws the page whose corner is at ox, oy.</summary>
    public void Draw(Ui u, float a, float ox, float oy)
    {
        ui = u; float s = ui.S; var all = g.Tale.Journal; Box R(float x, float y, float w, float h) => ui.At(ox + x, oy + y, w, h); Vector2 P(float x, float y) => R(x, y, 0, 0).Min; ui.Text("Journal", P(264, 20), 26, Ui.Gold, a); if (all.Count == 0) { ui.Text("Nothing is written here yet.", P(264, 60), 17, Ui.Cream, a); return; }
        var open = all.FirstOrDefault(c => c.Number == pick && c.State != TaleState.Ahead) ?? all.FirstOrDefault(c => c.State == TaleState.Now) ?? all[^1]; string limit = $"Your kith can grow to level {g.Save.LevelCap}{(Why == "" ? "" : ", " + Why)}"; ui.TextFit(limit, P(1476, 27), 17, 760, Ui.Cream, a, 1);
        // The road, a lamp for each chapter
        float each = 1212f / all.Count; for (int i = 0; i < all.Count; i++)
        {
            var c = all[i]; float cx = 264 + each * (i + .5f); var q = P(cx, 94); bool lit = c.State == TaleState.Done, now = c.State == TaleState.Now, ahead = c.State == TaleState.Ahead; if (i + 1 < all.Count) ui.D.AddLine(q + new Vector2(26 * s, 0), q + new Vector2((each - 26) * s, 0), Ui.C(lit ? Ui.Gold : Ui.Dim, a * (lit ? .75f : .22f)), 2 * s);
            if (!ahead) { var b = R(264 + each * i + 3, 66, each - 6, 118); ui.Solid(b, $"chapter {c.Number}"); bool h = ui.Hover(b); if (c == open || h) ui.Rect(b, Ui.Mix(Ui.Ink2, Ui.Gold, c == open ? .16f : .08f), a * .9f, 12); if (ui.Press(b)) { pick = c.Number; quest = ""; g.Host.Play(Sfx.Click); } }
            Lamp(ui, q, ahead ? 15 : 19, ahead ? Ui.Dim : Ui.Gold, a * (ahead ? .5f : 1), !ahead, now ? .7f + .3f * MathF.Sin((float)g.Clock * 2) : 0);
            if (!ahead) ui.Para(c.Name, P(cx, 126), 16, (each - 14) * s, c == open ? Ui.Gold : Ui.Cream, a, 2, .5f, 1.2f); else { ui.Text(Title(c.Number), P(cx, 126), 15, Ui.Dim, a * .8f, .5f); foreach (var w in ways) if ((c.Opens & w) != 0) ui.TextFit(Way(w), P(cx, 146), 15, each - 12, Sky, a, .5f); }
        }
        ui.Rect(R(264, 198, 1212, 1), Ui.Gold, a * .3f);
        // The chapter and its quests
        ui.Text(open.State == TaleState.Done ? $"{Title(open.Number)}, finished" : Title(open.Number), P(264, 212), 16, Ui.Gold, a); ui.TextFit(open.Name, P(264, 232), 30, 400, Ui.Cream, a); var mains = open.Quests.Where(x => !x.Side).ToList(); var sides = open.Quests.Where(x => x.Side).ToList(); var next = g.Tale.Next; string on = next is null ? "" : Journey.Id(next.Quest);
        var sel = open.Quests.FirstOrDefault(x => x.Id == quest) ?? open.Quests.FirstOrDefault(x => x.Id == on) ?? open.Quests.FirstOrDefault(x => x.State == TaleState.Now) ?? open.Quests.LastOrDefault(x => !x.Side); float rowH = MathF.Min(58, (838 - 284 - (open.More > 0 ? 34 : 0) - (sides.Count > 0 ? 44 : 0)) / MathF.Max(1, open.Quests.Count)), y = 284;
        void Row(JournalQuest x)
        {
            var b = R(264, y, 400, rowH - 8); y += rowH; ui.Solid(b, $"quest {x.Id}"); bool h = ui.Hover(b), over = x.State == TaleState.Done; ui.Rect(b, x == sel ? Ui.Mix(Ui.Ink2, Ui.Gold, .24f) : h ? Ui.Mix(Ui.Ink2, Ui.Gold, .12f) : Ui.Ink2, a * .95f, 10); if (x == sel || h) ui.Frame(b, Ui.Gold, a * (x == sel ? .9f : .5f), 10); var m = new Vector2(b.X + 24 * s, b.Mid.Y);
            if (over) Tick(m, 9, Ui.Green, a); else Lamp(ui, m, 12, x.Side ? Ui.Cream : Ui.Gold, a); string note = over ? "" : x.Id == on ? "Following" : ""; float nw = note == "" ? 0 : ui.Measure(note, 15).X / s + 14; ui.TextFit(x.Name, new(b.X + 48 * s, b.Mid.Y - 10 * s), 18, 336 - nw, over ? Ui.Dim : Ui.Cream, a); if (note != "") ui.Text(note, new(b.Max.X - 14 * s, b.Mid.Y - 8 * s), 15, Ui.Gold, a, 1); if (ui.Press(b)) { quest = x.Id; g.Host.Play(Sfx.Click); }
        }
        foreach (var x in mains) Row(x); if (open.More > 0) { ui.Text(open.More == 1 ? "One more to come" : $"{open.More} more to come", P(312, y + 2), 16, Ui.Dim, a); y += 34; } if (sides.Count > 0) { ui.Text("Side quests", P(264, y + 10), 18, Ui.Gold, a); y += 44; foreach (var x in sides) Row(x); }
        // The quest you picked
        var card = R(688, 214, 788, 440); ui.Rect(card, Ui.Ink2, a * .95f, 14); if (sel is null) ui.Text("Nothing is asked of you just now.", new(card.Mid.X, card.Mid.Y - 10 * s), 18, Ui.Dim, a, .5f); else Quest(sel, sel.Id == on, card);
        // What the chapter gives
        bool past = open.State == TaleState.Done; ui.Text(past ? "What it opened" : "When this chapter ends", P(688, 668), 18, Ui.Gold, a); var gifts = new List<(string Name, string Text, int Icon)>(); if (open.NextCap > open.LevelCap) gifts.Add(($"Kith to level {open.NextCap}", open.NextCap >= BattleRules.MaxLevel ? "Kith can grow all the way" : "Your light widens, and kith grow to fit it", 0)); if (gifts.Count == 0 && open.Elder is null) gifts.Add(("Your lantern is lit", "And it has somebody to shine for", 0)); if (open.Elder is { } e) gifts.Add((e.SigilName, $"{e.Name} vouches for you", 1)); foreach (var w in ways) if ((open.Opens & w) != 0) gifts.Add((Way(w), WayWord(w), 2));
        float gw = (788 - (gifts.Count - 1) * 12f) / gifts.Count; for (int i = 0; i < gifts.Count; i++)
        {
            var (name, text, icon) = gifts[i]; var b = R(688 + i * (gw + 12), 698, gw, 140); ui.Rect(b, Ui.Ink2, a * .95f, 12); ui.Frame(b, Ui.Gold, a * (past ? .5f : .2f), 12); var m = new Vector2(b.X + 34 * s, b.Y + 36 * s); if (icon == 0) Lamp(ui, m, 17, Ui.Gold, a, true, .6f); else if (icon == 1) ui.Element(GameData.GetSpecies(open.Elder!.Species).Primary, m, 17, a); else Road(m, 17, a);
            ui.TextFit(name, new(b.X + 64 * s, b.Y + 24 * s), 20, gw - 76, Ui.Cream, a); ui.Para(text, new(b.X + 18 * s, b.Y + 70 * s), 16, b.W - 34 * s, Ui.Dim, a, 3, 0, 1.25f);
        }
        void Quest(JournalQuest x, bool followed, Box c)
        {
            float px = c.X + 22 * s, room = c.W - 44 * s, py = c.Y + 16 * s; bool over = x.State == TaleState.Done; float chip = x.Side ? ui.ChipWide("Side quest") : 0; ui.TextFit(x.Name, new(px, py), 26, (room - chip) / s - 14, Ui.Gold, a); if (x.Side) ui.Chip("Side quest", new(c.Max.X - 22 * s - chip, py + 8 * s), Ui.Cream, a); py = ui.Para(x.Summary, new(px, py + 40 * s), 17, room, Ui.Cream, a, 2) + 14 * s;
            float foot = c.Max.Y - 62 * s, row = MathF.Min(34 * s, (foot - py - 24 * s) / MathF.Max(1, x.Steps.Count)); foreach (var t in x.Steps)
            {
                bool now = t.State != TaleState.Done; if (now) Lamp(ui, new(px + 11 * s, py + 12 * s), 11, Ui.Gold, a, true, .5f); else Tick(new(px + 11 * s, py + 11 * s), 7, Ui.Green, a); string count = now && t.Count > 1 ? $"{t.Done} of {t.Count}" : ""; float cw = count == "" ? 0 : ui.Measure(count, 17).X / s + 12;
                ui.TextFit(t.Text, new(px + 34 * s, py + 1 * s), 18, room / s - 34 - cw, now ? Ui.Cream : Ui.Dim, a); if (count != "") ui.Text(count, new(c.Max.X - 22 * s, py + 2 * s), 17, Ui.Gold, a, 1); py += row; if (now && t.Where != "") { ui.TextFit(t.Where, new(px + 34 * s, py - 8 * s), 15, room / s - 34, Ui.Dim, a); py += 16 * s; }
            }
            string gives = Gives(x); ui.TextFit(gives == "" ? "" : over ? $"You got {gives}" : $"You will get {gives}", new(px, foot + 21 * s), 16, room / s - (over ? 0 : 200), over ? Ui.Dim : Ui.Cream, a); if (over) return;
            if (followed && !x.Side) { ui.Text("You are following this", new(c.Max.X - 22 * s, foot + 21 * s), 16, Ui.Gold, a, 1); return; }
            if (ui.Button(new Box(c.Max.X - 202 * s, foot + 8 * s, 182 * s, 42 * s), followed ? "Stop following" : "Follow", true, Ui.Gold, 18, followed, "", "", a)) g.Tale.Follow(x.Id);
        }
    }
    static string Gives(JournalQuest q)
    {
        var l = new List<string>(); if (q.Glimmer > 0) l.Add($"{q.Glimmer} glimmer"); foreach (var (item, n) in q.Gifts) { string name = Lanterns.Is(item) ? Lanterns.Get(item).Name : Shop.Items.FirstOrDefault(i => i.Key == item)?.Name ?? item; l.Add($"{n} {name.ToLowerInvariant()}{(n == 1 ? "" : "s")}"); } return l.Count switch { 0 => "", 1 => l[0], _ => string.Join(", ", l.SkipLast(1)) + " and " + l[^1] };
    }
    /// <summary>A road running off to the horizon.</summary>
    void Road(Vector2 c, float r, float a) { r *= ui.S; ui.D.AddCircleFilled(c, r, Ui.C(0x1C3A4C, a), 28); ui.D.AddCircle(c, r, Ui.C(Sky, a), 28, 1.6f * ui.S); uint k = Ui.C(Sky, a); ui.D.AddLine(c + new Vector2(-.62f, .6f) * r, c + new Vector2(-.12f, -.4f) * r, k, r * .13f); ui.D.AddLine(c + new Vector2(.62f, .6f) * r, c + new Vector2(.12f, -.4f) * r, k, r * .13f); ui.D.AddLine(c + new Vector2(0, .62f) * r, c + new Vector2(0, .22f) * r, k, r * .12f); ui.D.AddLine(c + new Vector2(0, .02f) * r, c + new Vector2(0, -.22f) * r, k, r * .1f); }
}
