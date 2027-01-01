using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

/// <summary>What you see while walking and battling.</summary>
public sealed partial class Hud(KithGame g)
{
    readonly Ui ui = new(g.Host); public Ui Ui => ui; float open, battle, cmd, goalEnd, hush;
    /// <summary>The story on screen.</summary>
    public readonly Journal Log = new(g);
    /// <summary>FFXIV's chat box, empty where there is none, and how far the corner panels stand from the sides so that they leave it alone.</summary>
    Box chat; float left, side, high = 26;
    static bool Meet(Box a, Box b) => a.X < b.Max.X && b.X < a.Max.X && a.Y < b.Max.Y && b.Y < a.Max.Y;
    void MindTheChat()
    {
        var c = g.Host.ChatRect; chat = c.Z > c.X && c.W > c.Y ? new(c.X, c.Y, c.Z - c.X, c.W - c.Y) : default; left = side = ui.Edge; high = 26; if (chat.W <= 0) return; ui.Keep(chat); float s = ui.S, from = (chat.X - ui.Origin.X) / s, to = (chat.Max.X - ui.Origin.X) / s;
        if (Meet(ui.At(left, 26, 330, 96 + g.Save.Team.Count * 47 + 80), chat) && to + 342 < ui.Wide * .45f) left = to + 12; if (!Meet(ui.At(ui.Wide - side - 330, 26, 330, 380), chat)) return; float below = (chat.Max.Y - ui.Origin.Y) / s + 12; if (below < ui.Tall * .58f) high = below; else if (from - 342 > ui.Wide * .55f) side = ui.Wide - from + 12;
    }
    static float Fade(float age, float inT, float hold, float outT) => age < inT ? age / inT : age < inT + hold ? 1 : MathF.Max(0, 1 - (age - inT - hold) / outT);
    public void Draw()
    {
        ui.Begin(g.Cfg.UiScale); try { Paint(); } finally { ui.End(); }
    }
    void Paint()
    {
        float Toward(float v, float to, float rate) { v += (to - v) * MathF.Min(1, g.Dt * rate); return MathF.Abs(to - v) < .01f ? to : v; }
        float Up(float v, bool on) => Math.Clamp(v + (on ? 1 : -1) * g.Dt / Theme.FadeIn, 0, 1);
        MindTheChat(); Log.Look(ui); bool end = Log.Holds(g.Talk); hush = Toward(hush, end ? 1 : 0, 7); open = Up(open, g.Satchel.Open); battle = Toward(battle, g.Battle is not null ? 1 : 0, 8); cmd = Up(cmd, g.Battle is { Choosing: true }); bool learning = g.Battle is null && g.Talk is null && g.Learning.Count > 0; float road = (1 - open) * (1 - hush) * Math.Clamp((g.Intro - 4) * 2, 0, 1), calm = road * (1 - battle) * (learning ? 0 : 1); goalEnd = high;
        // Under an open satchel nothing else listens to the mouse.
        ui.Live = !g.Satchel.Open; ui.Layer = Ui.World; if (g.Battle is null) Plates(learning ? 0 : (1 - open) * (1 - hush)); g.Stage.DrawFloats(ui); ui.Layer = Ui.Road;
        if (g.Save.Started && calm > .02f) { Team(calm); Compass(calm); } if (g.Battle is { } b) { DuelClock(b); DrawBattle(b); } else { Goal(calm); if (end) { } else if (g.Talk is not null) Talk(g.Talk); else if (learning) Learn(); else Prompt(road); }
        ui.Layer = Ui.Bag; ui.Live = g.Satchel.Open; g.Satchel.Draw(ui, open); ui.Live = true; ui.Layer = Ui.Note; Toasts(); Banner((1 - open) * (1 - battle) * (1 - hush)); if (open < .02f && hush < .02f) Log.AreaBanner(ui, chat, left, side); ui.Layer = Ui.Ask; Invite(); ui.Layer = Ui.Cover; if (end) Log.Ending(ui, chat); Title();
    }
    void Title()
    {
        float a = Fade(g.Intro, .8f, 2.6f, .9f); if (a <= 0) return; var c = ui.Origin + ui.Screen / 2; ui.Rect(new Box(ui.Origin.X, ui.Origin.Y, ui.Screen.X, ui.Screen.Y), Theme.Curtain, a * .82f); float s = ui.S, glow = .85f + .15f * MathF.Sin(g.Intro * 5);
        for (int i = 6; i > 0; i--) ui.D.AddCircleFilled(c - new Vector2(0, 118 * s), i * 24 * s * glow, Ui.C(Theme.Flame, a * .05f), 40); ui.D.AddCircleFilled(c - new Vector2(0, 118 * s), 20 * s, Ui.C(Theme.Pale, a), 24); ui.D.AddTriangleFilled(c + new Vector2(-15 * s, -128 * s), c + new Vector2(15 * s, -128 * s), c + new Vector2(3 * s, -168 * s * glow), Ui.C(Theme.Pale, a)); ui.D.AddCircle(c - new Vector2(0, 124 * s), 58 * s, Ui.C(Ui.Gold, a * .8f), 6, 3 * s);
        ui.Text("Kithlight", c + new Vector2(0, -44 * s), 92, Ui.Cream, a, .5f); ui.TextFit("Every small light is looking for someone to follow", c + new Vector2(0, 66 * s), 24, ui.Wide - 80, Ui.Gold, a, .5f);
    }
    /// <summary>The name of a place or a piece of news, on a dark band that is as wide as its words.</summary>
    void Banner(float vis)
    {
        float a = Fade(g.BannerAge, .4f, 2.6f, .7f) * vis; if (a <= .01f || g.Intro < 4 || g.Banner == "" || Log.Covers(g.Banner)) return; float s = ui.S, room = MathF.Min(860, ui.Wide - left - side - 744); var c = ui.Origin + new Vector2(ui.Screen.X / 2 + (left - side) / 2 * s, MathF.Min(ui.Screen.Y * .17f, 190 * s)); float half = MathF.Min(room * s, MathF.Max(ui.Measure(g.Banner, 48).X, ui.Measure(g.BannerSub, 22).X)) / 2 + 10 * s; var b = new Box(c.X - half, c.Y, half * 2, 98 * s); if (Meet(b, chat)) { b = b with { Y = chat.Max.Y + 14 * s }; c.Y = b.Y; } Journal.Haze(ui, b, 200, a * .16f); ui.Mark(b, "banner", a);
        Journal.Bold(ui, g.Banner, c, 48, room, Ui.Cream, a, .5f); ui.Line(c.X - 210 * s, c.X + 210 * s, c.Y + 63 * s, Ui.Gold, a * .9f, 1.4f); Journal.Bold(ui, g.BannerSub, c + new Vector2(0, 74 * s), 22, room, Ui.Gold, a, .5f);
    }
    /// <summary>In battle, news stops above the message line, and the plates keep to the left of it.</summary>
    float NewsLow() { float s = MathF.Min(ui.S, MathF.Min(ui.Screen.X / 1180, ui.Screen.Y / 700)); return ui.Tall - (PanelH + StripH + 40) * s / ui.S; }
    Box NewsBox() { if (g.Toasts.Count == 0 || g.Satchel.Open) return default; float s = ui.S, all = 0; foreach (var n in g.Toasts) all += ui.Wrap(n.Text, 17, 316 * s).Count * 22 + 24; return ui.At(ui.Wide - side - 354, high - 6, 360, MathF.Min(NewsLow() - high + 6, all + 6)); }
    /// <summary>News, newest last. Older lines give way when there isn't room for all of them.</summary>
    void Toasts()
    {
        if (g.Toasts.Count == 0) return; bool bag = g.Satchel.Open; float s = ui.S, w = bag ? 620 : 350, top = bag ? 12 : g.Battle is not null ? high : goalEnd, limit = bag ? 110 : g.Talk is not null ? ui.Tall - 300 : g.Battle is not null ? NewsLow() : g.Learning.Count > 0 ? ui.Tall - LearnTall - 44 : ui.Tall - 40; if (!bag && chat.W > 0 && chat.Y > ui.Origin.Y + top * s && chat.Max.X > ui.Origin.X + (ui.Wide - side - w) * s) limit = MathF.Min(limit, (chat.Y - ui.Origin.Y) / s - 10); int first = g.Toasts.Count; float used = 0;
        while (first > 0) { float h = High(g.Toasts[first - 1].Text); if (used > 0 && top + used + h > limit) break; used += h; first--; } float High(string t) => ui.Wrap(t, 17, (w - 34) * s).Count * 22 + 24;
        // No room left under a tall tracker on a small screen: beside it, then.
        float aside = 0; if (!bag && top + used - 8 > ui.Tall - 12) { top = goalEnd - used; aside = 352; }
        for (int i = first; i < g.Toasts.Count; i++) { var t = g.Toasts[i]; float a = Fade(t.Age, Theme.FadeIn, 4.08f, .7f), slide = 0, h = High(t.Text) - 8, tw = ui.Wrap(t.Text, 17, (w - 34) * s).Max(l => ui.Measure(l, 17).X) / s + 34; var b = ui.At(bag ? (ui.Wide - tw) / 2 : ui.Wide - side - aside - tw + slide, top, tw, h); ui.Mark(b, "toast", a); ui.Tip(b, a); ui.Rect(new Box(b.X + 6 * s, b.Y + 9 * s, 2 * s, b.H - 18 * s), t.Col, a * .8f, 1); ui.Para(t.Text, new(b.X + 18 * s, b.Y + 8 * s), 17, (w - 34) * s, t.Col, a, 3, 0, 22 / 17f); top += h + 8; }
    }

    // --- Names over heads ---
    readonly List<WildOne> named = new(); readonly List<Vector2> taken = new(); static Vector3 here; static readonly Comparison<WildOne> nearer = (a, b) => Vector3.DistanceSquared(a.A.Pos, here).CompareTo(Vector3.DistanceSquared(b.A.Pos, here));
    /// <summary>Wild kith close enough to have a name over them, nearest first. Where two names would lie on each other, the nearer one stays and the other fades until there is room again.</summary>
    void MakeRoom()
    {
        named.Clear(); taken.Clear(); here = g.Host.PlayerPos; foreach (var w in g.Wild) if (Vector3.DistanceSquared(w.A.Pos, here) <= 19 * 19) named.Add(w); else w.Named = 1; named.Sort(nearer);
        foreach (var w in named)
        {
            bool room = taken.Count < 6; /* six names are plenty */ if (room && !w.A.Hidden && g.Stage.Words(w.A) > .05f && g.Stage.Project(w.A.Top + new Vector3(0, .22f, 0), out var p)) { float more = w.Named < .5f ? 1.12f : .94f, wide = 118 * more * ui.S, tall = 44 * more * ui.S; foreach (var q in taken) if (MathF.Abs(q.X - p.X) < wide && MathF.Abs(q.Y - p.Y) < tall) { room = false; break; } if (room) taken.Add(p); }
            w.Named += ((room ? 1 : 0) - w.Named) * MathF.Min(1, g.Dt * 8);
        }
    }
    void Plates(float vis)
    {
        if (vis < .05f || g.Talk is not null) return; void Plate(Actor a, string level, string name, string sub, uint col, Element e1, Element e2, float reach, float clear = 1, uint lamp = 0)
        {
            float d = Vector3.Distance(a.Pos, g.Host.PlayerPos), al = Math.Clamp((reach - d) / 5, 0, 1) * a.Fade * vis * clear; if (al < .05f || (al *= g.Stage.Words(a)) < .05f || !g.Stage.Project(a.Top + new Vector3(0, .22f, 0), out var p)) return; Tag(p, level, name, sub, col, e1, e2, al, lamp);
        }
        int lead = Roads.TeamLevel(g.Save); MakeRoom(); foreach (var w in named) { var k = w.Spawn.Kith; var sp = GameData.GetSpecies(k.Species); bool known = g.Save.Seen.Contains(k.Species); Plate(w.A, $"Lv. {k.Level}", (k.Prismatic ? "Prismatic " : "") + (known ? sp.Name : "???"), "", k.Prismatic ? Theme.NameRare : k.Level > lead + 5 ? Theme.NameFar : k.Level > lead + 2 ? Theme.NameStrong : Theme.NameWild, known ? sp.Primary : Element.None, known ? sp.Secondary : Element.None, 19, w.Named); }
        foreach (var s in g.Sights) if (s.S.Kind == SightKind.Rival && !s.A.Hidden) { Plate(s.A, $"Lv. {s.S.Team.Max(k => k.Level)}", s.S.Name, $"Rival, {s.S.Team.Count} kith", Theme.NameRival, Element.None, Element.None, 24, 1, s.Hailed ? Ui.Red : 0); } if (g.Elder is { } e && !e.A.Hidden) { var es = GameData.GetSpecies(e.E.Species); Plate(e.A, $"Lv. {e.E.Level}", e.E.Name, "Elder", Theme.NameElder, es.Primary, es.Secondary, 60, 1, g.Tale.Next?.Do.Kind == StepKind.Elder ? Ui.Gold : 0); }
        foreach (var f in g.Tale.People) if (!f.A.Hidden) Plate(f.A, "", f.P.Name, f.Offers ? "Has something to ask" : f.Next ? "Waiting for you" : "", Theme.NameFolk, Element.None, Element.None, 30, 1, f.Next ? Ui.Gold : f.Offers ? Ui.Cream : 0);
        if (g.Tale.Mark is { } go) Goal(go, vis);
        foreach (var f in g.Fellows.Values) if (f.P is { } p && g.Stage.Project(f.Body.Pos + new Vector3(0, 2.25f, 0), out var q)) Tag(q, "", p.Name, p.Busy ? "Keeper, busy" : "Keeper", Theme.NameKeeper, Element.None, Element.None, Math.Clamp((30 - Vector3.Distance(f.Body.Pos, g.Host.PlayerPos)) / 6, 0, 1) * vis * (f.A.Hidden ? 1 : g.Stage.Words(f.A)));
        foreach (var s in g.Starters) { var sp = GameData.GetSpecies(s.K.Species); Plate(s.A, "", sp.Name, sp.Primary.ToString(), Theme.NameWild, sp.Primary, Element.None, 30); }
    }
    /// <summary>Where the story goes next, as far as you can see: a lantern over the place, with the way still to walk. Somebody close by has a plate of their own instead.</summary>
    void Goal(TaleMark m, float vis)
    {
        var to = m.Pos - g.Host.PlayerPos; to.Y = 0; float d = to.Length(), from = !m.Person ? 5 : g.Elder is { } e && e.E.Name == m.Name ? 55 : 25, a = vis * Math.Clamp((d - from) / 5, 0, 1); if (a < .05f || !g.Stage.Project(m.Pos + new Vector3(0, m.Person ? 2.6f : 3.2f, 0), out var p)) return; string far = Journal.Far(d); if (d < 90 && m.Name != "") Tag(p, "", m.Name, far, Ui.Gold, Element.None, Element.None, a, Ui.Gold); else Tag(p, "", far, "", Ui.Gold, Element.None, Element.None, a, Ui.Gold);
    }
    /// <summary>A name over a head or a place. lamp: the colour of the story's lantern above it, or 0 for none.</summary>
    void Tag(Vector2 p, string level, string name, string sub, uint col, Element e1, Element e2, float a, uint lamp = 0)
    {
        if (a < .05f || p.X < ui.Origin.X || p.X > ui.Origin.X + ui.Screen.X || p.Y < ui.Origin.Y - 20 * ui.S || p.Y > ui.Origin.Y + ui.Screen.Y) return; float s = ui.S, ex = e1 == Element.None ? 0 : e2 == Element.None ? 23 * s : 42 * s, lx = level == "" ? 0 : ui.Measure(level, 15).X + 7 * s, line = lx + ex + ui.Measure(name, 18).X, w = MathF.Max(line, ui.Measure(sub, 15).X) + 12 * s, h = sub == "" ? 24 : 42; p.X = Math.Clamp(p.X, ui.Origin.X + w / 2 + 6 * s, ui.Origin.X + ui.Screen.X - w / 2 - 6 * s); p.Y = MathF.Max(p.Y, ui.Origin.Y + (lamp != 0 ? 104 : 56) * s);
        var b = new Box(p.X - w / 2, p.Y - (h + 2) * s, w, h * s); if (ui.Covered(lamp != 0 ? new Box(b.X, b.Y - 44 * s, b.W, b.H + 44 * s) : b)) return; float x = p.X - line / 2; if (level != "") ui.Text(level, new(x, b.Y + 4 * s), 15, Ui.Mix(col, Ui.Cream, .4f), a); x += lx; if (e1 != Element.None) ui.Element(e1, new(x + 9 * s, b.Y + 12 * s), 8.5f, a); if (e2 != Element.None) ui.Element(e2, new(x + 28 * s, b.Y + 12 * s), 8.5f, a); ui.Text(name, new(x + ex, b.Y + 2 * s), 18, col, a); ui.Text(sub, new(p.X, b.Y + 23 * s), 15, Ui.Mix(col, Ui.Cream, .5f), a * .92f, .5f);
        if (lamp != 0) Journal.Lamp(ui, new(p.X, b.Y - 24 * s), 17, lamp, a, true, .8f + .2f * MathF.Sin((float)g.Clock * 2.2f));
    }

    // --- Corner panels ---
    void Team(float a)
    {
        float s = ui.S, x = left, y = 26; for (int i = 0; i < g.Save.Team.Count; i++)
        {
            var k = g.Save.Team[i]; int max = KithFactory.MaxHp(k); float hp = k.Hp / (float)max; bool lead = i == 0; float h = lead ? 96 : 42, w = lead ? 330 : 250; var b = ui.At(x, y, w, h); y += h + (lead ? 8 : 5); ui.Panel(b, a * (lead ? 1 : .92f), "team");
            if (lead) { var pic = new Box(b.X + 8 * s, b.Y + 8 * s, 80 * s, 80 * s); ui.Well(pic, a); g.Stage.Portrait(ui.D, pic, k.Species, .55f, k.Prismatic, 0, a); ui.TextFit(KithFactory.DisplayName(k), new(b.X + 98 * s, b.Y + 9 * s), 21, 152, Ui.Cream, a); bool full = Log.Full(k); ui.Text($"Lv. {k.Level}", new(b.Max.X - 14 * s, b.Y + 12 * s), 17, Ui.Gold, a, 1); ui.Bar(new Box(b.X + 98 * s, b.Y + 41 * s, 218 * s, 11 * s), hp, Ui.HpColor(hp), a); int x0 = KithFactory.XpForLevel(k.Species, k.Level), x1 = KithFactory.XpForLevel(k.Species, k.Level + 1); ui.Bar(new Box(b.X + 98 * s, b.Y + 57 * s, 218 * s, 5 * s), k.Level >= g.Save.LevelCap ? 1 : (k.Xp - x0) / (float)(x1 - x0), Theme.Experience, a * (full ? .8f : 1)); if (full && k.Status == Status.None && k.Hp > 0) { string wait = "Waiting for your light"; Journal.Lamp(ui, new(b.Max.X - 14 * s - ui.Measure(wait, 14).X - 13 * s, b.Y + 77 * s), 8, Ui.Gold, a); ui.Text(wait, new(b.Max.X - 14 * s, b.Y + 69 * s), 14, Ui.Dim, a, 1); } ui.Text(k.Hp > 0 ? $"{k.Hp} / {max}" : "Worn out", new(b.X + 98 * s, b.Y + 68 * s), 15, k.Hp > 0 ? Ui.Cream : Ui.Red, a); if (k.Status != Status.None) ui.Chip(Ui.StatusName(k.Status), new(b.Max.X - 14 * s - ui.ChipWide(Ui.StatusName(k.Status)), b.Y + 67 * s), Ui.StatusColor(k.Status), a); }
            else { bool ill = k.Status != Status.None && k.Hp > 0; ui.TextFit(KithFactory.DisplayName(k), new(b.X + 12 * s, b.Y + 6 * s), 16, ill ? 156 : 172, k.Hp > 0 ? Ui.Cream : Ui.Red, a); if (ill) ui.D.AddCircleFilled(new(b.X + 180 * s, b.Y + 16 * s), 5 * s, Ui.C(Ui.StatusColor(k.Status), a), 12); ui.Text($"Lv. {k.Level}", new(b.Max.X - 12 * s, b.Y + 7 * s), 15, Ui.Gold, a, 1); ui.Bar(new Box(b.X + 12 * s, b.Y + 29 * s, b.W - 24 * s, 6 * s), hp, Ui.HpColor(hp), a); }
        }
        if (a > .5f) { ui.Keep(ui.At(x, 26, 330, 104)); ui.Keep(ui.At(x, 26, 258, y + 56)); }
        // Lanterns, glimmer and the way into the satchel
        var c = ui.At(x, y + 3, 250, 34); ui.Mark(c, "purse", a); ui.Backing(c, a); Flame(new(c.X + 20 * s, c.Mid.Y + 3 * s), 8, a); ui.Text($"{g.Carried.Sum(l => g.Save.Items[l.Key])}", new(c.X + 36 * s, c.Y + 7 * s), 17, g.Carried.Count == 0 ? Ui.Red : Ui.Cream, a); Gem(new(c.X + 122 * s, c.Mid.Y), 8, a); ui.TextFit($"{g.Save.Glimmer:N0}", new(c.X + 138 * s, c.Y + 7 * s), 17, 104, Ui.Cream, a);
        if (g.Talk is null) { var t = ui.At(x, y + 43, 150, 36); ui.Solid(t, "Satchel"); bool h = ui.Hover(t); ui.Mark(t, "satchel key", a); ui.Backing(t, a); if (h) ui.Lit(t, a, Ui.Gold, Theme.Round); float kw = ui.Key("Tab", new(t.X + 7 * s, t.Y + 6 * s), a); ui.Text("Satchel", new(t.X + kw + 17 * s, t.Y + 8 * s), 17, Ui.Cream, a); if (ui.Press(t)) g.Satchel.Show(Page.Team); }
    }
    void Flame(Vector2 p, float r, float a) { r *= ui.S; ui.D.AddCircleFilled(p, r * .75f, Ui.C(Theme.Flame, a), 14); ui.D.AddTriangleFilled(p + new Vector2(-r * .7f, -r * .2f), p + new Vector2(r * .7f, -r * .2f), p + new Vector2(0, -r * 1.7f), Ui.C(Theme.Flame, a)); ui.D.AddCircleFilled(p + new Vector2(0, r * .15f), r * .4f, Ui.C(Theme.FlameHeart, a), 12); }
    void Gem(Vector2 p, float r, float a) { r *= ui.S; ui.D.AddTriangleFilled(p + new Vector2(0, -r * 1.2f), p + new Vector2(r * .8f, 0), p + new Vector2(-r * .8f, 0), Ui.C(Theme.Gem, a)); ui.D.AddTriangleFilled(p + new Vector2(-r * .8f, 0), p + new Vector2(r * .8f, 0), p + new Vector2(0, r * 1.2f), Ui.C(Theme.GemLow, a)); }
    static readonly (string, Vector3)[] Winds = [("N", new(0, 0, -1)), ("E", new(1, 0, 0)), ("S", new(0, 0, 1)), ("W", new(-1, 0, 0))];
    void Compass(float a)
    {
        float s = ui.S, r = 88 * s, range = 46; float right0 = ui.Origin.X + (ui.Wide - side) * s; var c = new Vector2(right0 - r, ui.Origin.Y + high * s + r); ui.Mark(new Box(c.X - r, c.Y - r, r * 2, r * 2), "compass", a); var disc = new Box(c.X - r, c.Y - r, r * 2, r * 2); ui.Soft(disc with { Y = disc.Y + 3 * s }, 88, -3, 13, Theme.Night, a * .42f); ui.Grad(disc, Theme.PanelTop, Theme.PanelLow, a * .86f, 88); ui.Soft(disc, 88, 0, -20, Theme.Night, a * .4f); ui.D.AddCircle(c, r - 1 * s, Ui.C(Theme.Rule, a * .55f), 64, 1.3f * s); ui.D.AddCircle(c, r * .5f, Ui.C(Theme.Edge, a * .1f), 40, 1 * s);
        var cam = g.Host.View.CameraPos; var p = g.Host.PlayerPos; var f = new Vector2(p.X - cam.X, p.Z - cam.Z); f = f.LengthSquared() < .01f ? new(0, -1) : Vector2.Normalize(f); var right = new Vector2(-f.Y, f.X); Vector2 M(Vector3 w, out bool edge) { var d = new Vector2(w.X - p.X, w.Z - p.Z) / range; edge = d.Length() > .9f; if (edge) d = Vector2.Normalize(d) * .9f; return c + new Vector2(Vector2.Dot(d, right), -Vector2.Dot(d, f)) * (r - 8 * s); }
        foreach (var (l, w) in Winds) { var q = M(p + w * 999, out _); ui.D.AddCircleFilled(q, 10 * s, Ui.C(Theme.PanelLow, a), 18); ui.Text(l, q - new Vector2(0, 8 * s), 15, l == "N" ? Ui.Gold : Ui.Dim, a, .5f, false); }
        void Dot(Vector3 w, uint col, float q, bool keep = false) { var m = M(w, out bool e); if (e && !keep) return; ui.D.AddCircleFilled(m, (q + 1.5f) * s, Ui.C(Theme.Night, a * .8f), 12); ui.D.AddCircleFilled(m, q * s, Ui.C(col, a), 12); } if (g.Host.Aetheryte is { } ae) { var m = M(ae, out _); ui.D.AddTriangleFilled(m + new Vector2(0, -8 * s), m + new Vector2(5 * s, 0), m + new Vector2(-5 * s, 0), Ui.C(Theme.Crystal, a)); ui.D.AddTriangleFilled(m + new Vector2(-5 * s, 0), m + new Vector2(5 * s, 0), m + new Vector2(0, 8 * s), Ui.C(Theme.CrystalLow, a)); }
        foreach (var w in g.Wild) Dot(w.A.Pos, w.A.Prismatic ? 0xFFFFFF : Theme.Of(GameData.GetSpecies(w.Spawn.Kith.Species).Primary), w.A.Prismatic ? 5.5f : 4); foreach (var t in g.Sights) Dot(t.A.Pos, t.S.Kind == SightKind.Rival ? Ui.Red : Theme.Gem, t.S.Kind == SightKind.Rival ? 5 : 2.6f); foreach (var o in g.Fellows.Values) Dot(o.Body.Pos, Theme.Mine, 4.5f); if (g.Elder is { } el) Dot(el.A.Pos, Ui.Gold, 7, true);
        foreach (var q in g.Tale.People) if (q.Offers && !q.A.Hidden) { var m = M(q.A.Pos, out bool e); if (!e) Journal.Lamp(ui, m, 8, Ui.Cream, a); }
        if (g.Tale.Mark is { } mark) { var m = M(mark.Pos, out bool e); if (e) { var o = Vector2.Normalize(m - c); var n = new Vector2(-o.Y, o.X); m -= o * 5 * s; ui.D.AddTriangleFilled(m + o * 21 * s, m + o * 12 * s + n * 7 * s, m + o * 12 * s - n * 7 * s, Ui.C(Ui.Gold, a)); } Journal.Lamp(ui, m, 10, Ui.Gold, a, true, .8f); }
        ui.D.AddTriangleFilled(c + new Vector2(0, -8 * s), c + new Vector2(6 * s, 6 * s), c + new Vector2(-6 * s, 6 * s), Ui.C(Ui.Cream, a)); goalEnd = high + 176 + 8; float place = Log.Place(ui, right0, c.X, ui.Origin.Y + goalEnd * s, a); if (place > 0) goalEnd += place + 6;
        if (g.Net.State != NetState.Offline) { string net = g.Net.State == NetState.Online ? $"{g.Net.PlayerCount} Keeper{(g.Net.PlayerCount == 1 ? "" : "s")} online" : "Finding other Keepers..."; float nw = ui.Measure(net, 15).X + 38 * s; var nb = new Box(MathF.Min(c.X - nw / 2, right0 - nw), ui.Origin.Y + goalEnd * s, nw, 26 * s); ui.Mark(nb, "online", a); ui.Backing(nb, a); ui.D.AddCircleFilled(new(nb.X + 14 * s, nb.Mid.Y), 4 * s, Ui.C(g.Net.State == NetState.Online ? Ui.Green : Ui.Dim, a), 10); ui.Text(net, new(nb.X + 26 * s, nb.Y + 5 * s), 15, Ui.Cream, a); goalEnd += 32; }
        goalEnd += 4; if (a > .5f) ui.Keep(ui.At(ui.Wide - side - 176, high, 176, goalEnd - high));
    }
    /// <summary>What to do next.</summary>
    void Goal(float a) { if (g.Talk is not null || a < .02f) return; float h = Log.Tracker(ui, ui.Wide - side - 330, goalEnd, 330, a, chat); if (h > 0) goalEnd += h + 10; }
    void Prompt(float a)
    {
        if (g.Satchel.Open || g.Invitation is not null || g.Prompt == "") return; a *= ui.Came("prompt " + g.Prompt); float s = ui.S; string t = g.PromptWho == "" ? g.Prompt : $"{g.Prompt}: {g.PromptWho}", sub = ""; foreach (var st in g.Starters) if (g.Prompt == $"Choose {GameData.GetSpecies(st.K.Species).Name}") { var sp = GameData.GetSpecies(st.K.Species); sub = $"{Ui.Elements(sp)}. {sp.Lore}"; }
        float w = MathF.Min(ui.Measure(t, 22).X + 84 * s, (ui.Wide - 60) * s), top = ui.Tall * .80f - 25; if (chat.W > 0 && Meet(new Box(ui.Origin.X + (ui.Screen.X - w) / 2, ui.Origin.Y + (top - 40) * s, w, 90 * s), chat)) top = MathF.Max(ui.Tall * .55f, (chat.Y - ui.Origin.Y) / s - 62); if (sub != "") { float sw = 560 * s; int n = ui.Wrap(sub, 17, sw - 36 * s).Count; var q = new Box(ui.Origin.X + (ui.Screen.X - sw) / 2, ui.Origin.Y + (top - 28 - n * 22) * s, sw, (20 + n * 22) * s); ui.Mark(q, "about", a); ui.Tip(q, a); ui.Para(sub, new(q.Mid.X, q.Y + 10 * s), 17, sw - 36 * s, Ui.Cream, a, 9, .5f, 22 / 17f); }
        var b = new Box(ui.Origin.X + (ui.Screen.X - w) / 2, ui.Origin.Y + top * s, w, 50 * s); ui.Solid(b, "prompt"); ui.Keep(b); ui.Panel(b, a, "prompt"); if (ui.Hover(b)) ui.Lit(b, a, Ui.Gold, Theme.Round); ui.Key("F", new(b.X + 18 * s, b.Y + 13 * s), a); ui.TextFit(t, new(b.X + 56 * s, b.Y + 11 * s), 22, w / s - 78, Ui.Cream, a); if (g.Resting && g.PromptWho == "" && g.Prompt.StartsWith("Rest")) Offers(b, a); if (ui.Press(b)) g.ClickPrompt();
    }
    static readonly string[] hub = ["Rest", "Shop", "Den"];
    /// <summary>What this aetheryte is good for, over its prompt: everything in a city, and a rest anywhere else.</summary>
    void Offers(Box under, float a)
    {
        float s = ui.S; bool city = g.Wilds.Hub; if (!city && Log.Remembered) return; string[] l = city ? hub : ["This place will remember you"]; float w = 18 * s; foreach (var x in l) w += 26 * s + ui.Measure(x, 16).X + 14 * s; var b = new Box(under.Mid.X - w / 2, under.Y - 38 * s, w, 30 * s); ui.Mark(b, "offers", a); ui.Backing(b, a); ui.Keep(b); float px = b.X + 14 * s;
        foreach (var x in l) { Journal.Lamp(ui, new(px + 9 * s, b.Mid.Y + 1 * s), 9, Ui.Gold, a); ui.Text(x, new(px + 25 * s, b.Y + 6 * s), 16, Ui.Cream, a); px += 26 * s + ui.Measure(x, 16).X + 14 * s; }
    }
    void Talk(Dialogue t)
    {
        float s = ui.S, w = MathF.Min(980, ui.Wide - 60), bx = (ui.Wide - w) / 2, by = ui.Tall - 240; var b = ui.At(bx, by, w, 200); if (chat.W > 0 && Meet(ui.At(bx, by - 24, w, 224), chat)) { bool low = chat.Mid.X < ui.Origin.X + ui.Screen.X / 2; float l = low ? (chat.Max.X - ui.Origin.X) / s + 14 : 30, r = low ? ui.Wide - 30 : (chat.X - ui.Origin.X) / s - 14; if (r - l > 640) { w = MathF.Min(w, r - l); b = ui.At(Math.Clamp((ui.Wide - w) / 2, l, r - w), by, w, 200); } }
        // A calm wide box: who speaks on the slim bar above, and under it nothing but the words.
        float al = ui.Came("talk"); ui.Solid(b, "talk"); ui.Panel(b, al, "talk"); ui.TitleBar(b, al, 46); int model = t.Who?.Model ?? KithModels.Guide; var pic = new Box(b.X + 18 * s, b.Y - 24 * s, 176 * s, 206 * s); ui.Soft(pic with { Y = pic.Y + 3 * s }, Theme.Round, -3, 12, Theme.Night, al * .4f); ui.Well(pic, al, Theme.Round); ui.Line(pic.X + 3 * s, pic.Max.X - 3 * s, pic.Y, Theme.Edge, al * .5f); g.Stage.Portrait(ui.D, pic.In(3 * s), model, .32f, false, 1, al);
        float x = b.X + 216 * s; ui.TextFit(t.Speaker, new(x, b.Y + 11 * s), 23, MathF.Min(600, w - 240), Ui.Gold, al); string full = t.Pages[t.Page]; int n = Math.Min(full.Length, (int)(t.Age * 55)); float y = b.Y + 60 * s; int used = 0; var lines = ui.Wrap(full, 20, b.Max.X - x - 28 * s); float step = MathF.Min(28, 104f / Math.Max(1, lines.Count));
        foreach (var l in lines) { if (used >= n) break; ui.Text(l[..Math.Min(l.Length, n - used)], new(x, y), MathF.Min(20, step), Ui.Cream, al, 0, true, Letter.Text); used += l.Length + 1; y += step * s; }
        string go = n < full.Length ? "Show all" : t.Page + 1 < t.Pages.Count ? "Continue" : "Close"; ui.Key("F", new(b.Max.X - 44 * s, b.Max.Y - 34 * s), al); ui.Text(go, new(b.Max.X - 54 * s, b.Max.Y - 31 * s), 16, Ui.Dim, al, 1); if (ui.Press(b)) g.NextPage();
    }
    void Invite()
    {
        if (g.Invitation is not { } i) return; float s = ui.S, a = ui.Came("invitation"); bool high = g.Satchel.Open || g.Battle is not null; var b = ui.At(ui.Wide / 2 - 270, high ? ui.Tall * .4f : ui.Tall * .66f, 540, 132); ui.Solid(b, "invitation"); ui.Panel(b, a, "invitation", Theme.Mine); ui.TextFit(i.From.Name, new(b.Mid.X, b.Y + 14 * s), 22, 500, Ui.Cream, a, .5f); ui.Text(i.Kind == InviteKind.Duel ? "challenges you to a friendly duel" : "would like to trade kith with you", new(b.Mid.X, b.Y + 42 * s), 17, Ui.Dim, a, .5f); if (ui.Button(new Box(b.X + 24 * s, b.Y + 76 * s, 240 * s, 42 * s), "Accept", true, Ui.Green, 18, false, "1", "", a)) g.AnswerInvite(true); else if (ui.Button(new Box(b.X + 276 * s, b.Y + 76 * s, 240 * s, 42 * s), "Not now", true, Ui.Red, 18, false, "2", "", a)) g.AnswerInvite(false);
    }

    // --- Battle ---
    /// <summary>How long is left in a duel, and what it is waiting for.</summary>
    void DuelClock(Battle b)
    {
        if (b.Kind != BattleKind.Duel || b.Result >= 0) return; var n = g.Net; string t = n.Reconnecting ? "Connection lost. Finding the way back..." : n.Clock is not { } c ? "" : c.FoeAway ? $"{c.Text} {c.SecondsLeft}" : c.YourMove ? b.Choosing ? $"{(c.FoeChosen ? $"{b.FoeName} is ready. " : "")}{c.SecondsLeft} seconds to choose" : "" : $"Waiting for {b.FoeName}, {c.SecondsLeft}"; if (t == "") return;
        float w = ui.Measure(t, 18).X / ui.S + 36; var r = ui.At(ui.Wide / 2 - w / 2, 26, w, 36); ui.Backing(r, battle); ui.Text(t, new(r.Mid.X, r.Y + 9 * ui.S), 18, n.Reconnecting || n.Clock is { FoeAway: true } or { YourMove: true, SecondsLeft: <= 10 } ? Ui.Red : Ui.Cream, battle, .5f);
    }
    /// <summary>A kith has grown enough to learn something new.</summary>
    const float LearnTall = 506;
    void Learn()
    {
        float was = ui.Fit(1080, LearnTall + 290), s = ui.S, a = ui.Came("learning"); var (k, key) = g.Learning[0]; var m = GameData.GetMove(key); var sp = GameData.GetSpecies(k.Species); var b = ui.At(ui.Wide / 2 - 520, ui.Tall - LearnTall - 34, 1040, LearnTall); ui.Solid(b, "learning"); ui.Panel(b, a, "learning"); ui.TitleBar(b, a, 50); var pic = new Box(b.X + 22 * s, b.Y + 62 * s, 210 * s, 152 * s); ui.Well(pic, a); g.Stage.Portrait(ui.D, pic, k.Species, .5f, k.Prismatic, 2, a);
        ui.TextFit($"{KithFactory.DisplayName(k)} can learn {m.Name}!", new(b.X + 254 * s, b.Y + 11 * s), 26, 764, Ui.Gold, a); var c = new Box(b.X + 254 * s, b.Y + 56 * s, 764 * s, 122 * s); ui.MoveCard(c, m, "", a, true, false, true); ui.TextFit("It can only hold four moves. Which one should it forget?", new(b.X + 254 * s, b.Y + 190 * s), 19, 764, Ui.Cream, a);
        for (int i = 0; i < k.Moves.Count && i < 4; i++) { c = new Box(b.X + (22 + i * 251) * s, b.Y + 226 * s, 243 * s, 196 * s); ui.Solid(c, $"forget {i + 1}"); ui.MoveCard(c, GameData.GetMove(k.Moves[i]), $"{i + 1}", a, true, ui.Hover(c)); if (ui.Press(c)) { g.Host.Play(Sfx.Click); g.Learn(i); ui.S = was; return; } } if (ui.Button(new Box(b.X + 22 * s, b.Y + 440 * s, 996 * s, 44 * s), $"Keep these four. {m.Name} can still be taught later, from the satchel.", true, Theme.Dim, 17, false, "5", "", a)) g.Learn(4); ui.S = was;
    }
}

/// <summary>Which roads suit a team, in FFXIV's own order of zones.</summary>
public static class Roads
{
    /// <summary>The level your team really fights at: the middle of its three strongest.</summary>
    public static int TeamLevel(SaveData s) { int a = 0, b = 0, c = 0, n = s.Team.Count; foreach (var k in s.Team) if (k.Level > a) (a, b, c) = (k.Level, a, b); else if (k.Level > b) (b, c) = (k.Level, b); else if (k.Level > c) c = k.Level; return n == 0 ? 5 : n == 1 ? a : n == 2 ? (a + b + 1) / 2 : b; }
    /// <summary>-1 too easy, 0 just right, 1 a stretch, 2 far too strong.</summary>
    public static int Fit(ZoneInfo z, int level) => z.MaxLevel < level - 1 ? -1 : z.MinLevel > level + 5 ? 2 : z.MinLevel > level + 1 ? 1 : 0;
    public static ZoneInfo? Best(int level, uint not = 0) { ZoneInfo? best = null; float by = 999; foreach (var z in Zones.All) { if (z.Territory == not || z.Name == "" || z.MinLevel > level + 1) continue; float d = MathF.Abs((z.MinLevel + z.MaxLevel) / 2f - level - 1); if (d < by) (best, by) = (z, d); } return best; }
    static (uint Zone, int Level, bool Field) key; static (string, string) said = ("", "");
    /// <summary>One line about where you are, and one about where to go if somewhere else is better.</summary>
    public static (string Here, string Next) Advice(SaveData s, ZoneInfo? here)
    {
        int lv = TeamLevel(s); var k = (here?.Territory ?? 0, lv, here is not null); if (k == key && said.Item1 != "") return said; key = k; var to = Best(lv, here?.Territory ?? 0); string go = to is null ? "" : $"Try {to.Name}, Lv. {to.MinLevel}-{to.MaxLevel}"; if (here is null) return said = ($"No wild kith here. Your team is about Lv. {lv}.", go);
        string range = $"Lv. {here.MinLevel}-{here.MaxLevel}"; return said = Fit(here, lv) switch { -1 => ($"Kith here are {range}, easy for your team now.", go), 0 => ($"Kith here are {range}, a good match for your team.", ""), 1 => ($"Kith here are {range}, a little strong for your team.", go), _ => ($"Kith here are {range}, far too strong for your team.", go) };
    }
}
