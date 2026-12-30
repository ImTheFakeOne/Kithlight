using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

/// <summary>What you see while walking and battling.</summary>
public sealed class Hud(KithGame g)
{
    readonly Ui ui = new(g.Host); public Ui Ui => ui; float open, battle, cmd, goalEnd; Box ownPlate;
    static float Fade(float age, float inT, float hold, float outT) => age < inT ? age / inT : age < inT + hold ? 1 : MathF.Max(0, 1 - (age - inT - hold) / outT);
    public void Draw()
    {
        ui.Begin(g.Cfg.UiScale); try { Paint(); } finally { ui.End(); }
    }
    void Paint()
    {
        float Toward(float v, float to, float rate) { v += (to - v) * MathF.Min(1, g.Dt * rate); return MathF.Abs(to - v) < .01f ? to : v; }
        open = Toward(open, g.Satchel.Open ? 1 : 0, 14); battle = Toward(battle, g.Battle is not null ? 1 : 0, 8); cmd = Toward(cmd, g.Battle is { Choosing: true } ? 1 : 0, 12); bool learning = g.Battle is null && g.Talk is null && g.Learning.Count > 0; float road = (1 - open) * Math.Clamp((g.Intro - 4) * 2, 0, 1), calm = road * (1 - battle) * (learning ? 0 : 1); goalEnd = 26;
        // Under an open satchel nothing else listens to the mouse.
        ui.Live = !g.Satchel.Open; ui.Layer = Ui.World; if (g.Battle is null) Plates(learning ? 0 : 1 - open); g.Stage.DrawFloats(ui); ui.Layer = Ui.Road;
        if (g.Save.Started && calm > .02f) { Team(calm); Compass(calm); } if (g.Battle is { } b) { DuelClock(b); DrawBattle(b); } else { Goal(calm); if (g.Talk is not null) Talk(g.Talk); else if (learning) Learn(); else Prompt(road); }
        ui.Layer = Ui.Bag; ui.Live = g.Satchel.Open; g.Satchel.Draw(ui, open); ui.Live = true; ui.Layer = Ui.Note; Toasts(); Banner((1 - open) * (1 - battle)); ui.Layer = Ui.Ask; Invite(); ui.Layer = Ui.Cover; Title();
    }
    void Title()
    {
        float a = Fade(g.Intro, .8f, 2.6f, .9f); if (a <= 0) return; var c = ui.Origin + ui.Screen / 2; ui.Rect(new Box(ui.Origin.X, ui.Origin.Y, ui.Screen.X, ui.Screen.Y), 0x0A0D18, a * .82f); float s = ui.S, glow = .85f + .15f * MathF.Sin(g.Intro * 5);
        for (int i = 6; i > 0; i--) ui.D.AddCircleFilled(c - new Vector2(0, 118 * s), i * 24 * s * glow, Ui.C(0xFFB84D, a * .05f), 40); ui.D.AddCircleFilled(c - new Vector2(0, 118 * s), 20 * s, Ui.C(0xFFE2A0, a), 24); ui.D.AddTriangleFilled(c + new Vector2(-15 * s, -128 * s), c + new Vector2(15 * s, -128 * s), c + new Vector2(3 * s, -168 * s * glow), Ui.C(0xFFE2A0, a)); ui.D.AddCircle(c - new Vector2(0, 124 * s), 58 * s, Ui.C(Ui.Gold, a * .8f), 6, 3 * s);
        ui.Text("Kithlight", c + new Vector2(0, -44 * s), 92, Ui.Cream, a, .5f); ui.TextFit("Every small light is looking for someone to follow", c + new Vector2(0, 66 * s), 24, ui.Wide - 80, Ui.Gold, a, .5f);
    }
    /// <summary>The name of a place or a piece of news, on a dark band that is as wide as its words.</summary>
    void Banner(float vis)
    {
        float a = Fade(g.BannerAge, .4f, 2.6f, .7f) * vis; if (a <= .01f || g.Intro < 4 || g.Banner == "") return; float s = ui.S, room = MathF.Min(860, ui.Wide - 2 * (ui.Edge + 372)); var c = ui.Origin + new Vector2(ui.Screen.X / 2, MathF.Min(ui.Screen.Y * .17f, 190 * s)); float half = MathF.Min(room * s, MathF.Max(ui.Measure(g.Banner, 48).X, ui.Measure(g.BannerSub, 22).X)) / 2 + 24 * s, soft = 130 * s; uint m = Ui.C(0x0A0D18, a * .74f), z = Ui.C(0x0A0D18, 0);
        float top = c.Y - 16 * s, end = c.Y + 112 * s; ui.D.AddRectFilledMultiColor(new(c.X - half - soft, top), new(c.X - half, end), z, m, m, z); ui.D.AddRectFilled(new(c.X - half, top), new(c.X + half, end), m); ui.D.AddRectFilledMultiColor(new(c.X + half, top), new(c.X + half + soft, end), m, z, z, m); ui.Mark(new Box(c.X - half, top, half * 2, end - top), "banner", a);
        ui.TextFit(g.Banner, c, 48, room, Ui.Cream, a, .5f); ui.D.AddLine(c + new Vector2(-130 * s * a, 64 * s), c + new Vector2(130 * s * a, 64 * s), Ui.C(Ui.Gold, a), 2 * s); ui.TextFit(g.BannerSub, c + new Vector2(0, 74 * s), 22, room, Ui.Gold, a, .5f);
    }
    /// <summary>News, newest last. Older lines give way when there isn't room for all of them.</summary>
    void Toasts()
    {
        if (g.Toasts.Count == 0) return; bool bag = g.Satchel.Open; float s = ui.S, w = bag ? 620 : 350, top = bag ? 12 : g.Battle is not null ? 26 : goalEnd, limit = bag ? 110 : g.Talk is not null ? ui.Tall - 300 : g.Battle is not null ? ui.Tall - 334 : g.Learning.Count > 0 ? ui.Tall - LearnTall - 44 : ui.Tall - 40; int first = g.Toasts.Count; float used = 0;
        while (first > 0) { float h = High(g.Toasts[first - 1].Text); if (used > 0 && top + used + h > limit) break; used += h; first--; } float High(string t) => ui.Wrap(t, 17, (w - 34) * s).Count * 22 + 24;
        for (int i = first; i < g.Toasts.Count; i++) { var t = g.Toasts[i]; float a = Fade(t.Age, .2f, 4, .7f), slide = bag ? 0 : (1 - MathF.Min(1, t.Age * 6)) * 20, h = High(t.Text) - 8, tw = ui.Wrap(t.Text, 17, (w - 34) * s).Max(l => ui.Measure(l, 17).X) / s + 34; var b = ui.At(bag ? (ui.Wide - tw) / 2 : ui.Wide - ui.Edge - tw + slide, top, tw, h); ui.Mark(b, "toast", a); ui.Rect(b, Ui.Ink, a * .94f, 9); ui.Rect(new Box(b.X + 2 * s, b.Y + 7 * s, 3 * s, b.H - 14 * s), t.Col, a, 1.5f); ui.Para(t.Text, new(b.X + 18 * s, b.Y + 8 * s), 17, (w - 34) * s, t.Col, a, 3, 0, 22 / 17f); top += h + 8; }
    }

    // --- Names over heads ---
    void Plates(float vis)
    {
        if (vis < .05f || g.Talk is not null) return; void Plate(Actor a, string name, string sub, uint col, Element e1, Element e2, float reach)
        {
            float d = Vector3.Distance(a.Pos, g.Host.PlayerPos), al = Math.Clamp((reach - d) / 5, 0, 1) * a.Fade * a.Sight * vis; if (al < .05f || !g.Stage.Project(a.Top + new Vector3(0, .22f, 0), out var p)) return; Tag(p, name, sub, col, e1, e2, al);
        }
        int lead = Roads.TeamLevel(g.Save); foreach (var w in g.Wild) { var k = w.Spawn.Kith; var sp = GameData.GetSpecies(k.Species); bool known = g.Save.Seen.Contains(k.Species); Plate(w.A, (k.Prismatic ? "Prismatic " : "") + (known ? sp.Name : "???"), $"Lv. {k.Level}", k.Prismatic ? 0xFFE9A8 : k.Level > lead + 5 ? Ui.Red : k.Level > lead + 2 ? 0xF0B942 : Ui.Cream, known ? sp.Primary : Element.None, known ? sp.Secondary : Element.None, 19); }
        foreach (var s in g.Sights) if (s.S.Kind == SightKind.Rival && !s.A.Hidden) { Plate(s.A, s.S.Name, $"Rival, {s.S.Team.Count} kith, Lv. {s.S.Team.Max(k => k.Level)}", Ui.Mix(KithModels.ElementColor(s.S.Element), 0xFFFFFF, .35f), Element.None, Element.None, 24); if (s.Hailed && g.Stage.Project(s.A.Top + new Vector3(0, .75f, 0), out var p)) ui.Text("!", p - new Vector2(0, 56 * ui.S), 44, Ui.Gold, vis, .5f); } if (g.Elder is { } e && !e.A.Hidden) { var es = GameData.GetSpecies(e.E.Species); Plate(e.A, e.E.Name, $"Elder, Lv. {e.E.Level}", Ui.Gold, es.Primary, es.Secondary, 60); }
        foreach (var f in g.Fellows.Values) if (f.P is { } p && g.Stage.Project(f.Body.Pos + new Vector3(0, 2.25f, 0), out var q)) Tag(q, p.Name, p.Busy ? "Keeper, busy" : "Keeper", 0xBFE2F6, Element.None, Element.None, Math.Clamp((30 - Vector3.Distance(f.Body.Pos, g.Host.PlayerPos)) / 6, 0, 1) * vis);
        foreach (var s in g.Starters) { var sp = GameData.GetSpecies(s.K.Species); Plate(s.A, sp.Name, sp.Primary.ToString(), Ui.Cream, sp.Primary, Element.None, 30); }
    }
    void Tag(Vector2 p, string name, string sub, uint col, Element e1, Element e2, float a)
    {
        if (a < .05f || p.X < ui.Origin.X || p.X > ui.Origin.X + ui.Screen.X || p.Y < ui.Origin.Y - 20 * ui.S || p.Y > ui.Origin.Y + ui.Screen.Y) return; float s = ui.S, ex = e1 == Element.None ? 0 : e2 == Element.None ? 26 * s : 50 * s, w = MathF.Max(ui.Measure(name, 18).X + ex, ui.Measure(sub, 15).X) + 20 * s; p.X = Math.Clamp(p.X, ui.Origin.X + w / 2 + 6 * s, ui.Origin.X + ui.Screen.X - w / 2 - 6 * s); p.Y = MathF.Max(p.Y, ui.Origin.Y + 56 * s);
        var b = new Box(p.X - w / 2, p.Y - 48 * s, w, 46 * s); if (ui.Covered(b)) return; ui.Backing(b, a * .8f); float x = p.X - (ui.Measure(name, 18).X + ex) / 2; if (e1 != Element.None) ui.Element(e1, new(x + 10 * s, b.Y + 14 * s), 10, a); if (e2 != Element.None) ui.Element(e2, new(x + 34 * s, b.Y + 14 * s), 10, a); ui.Text(name, new(x + ex, b.Y + 4 * s), 18, col, a); ui.Text(sub, new(p.X, b.Y + 25 * s), 15, Ui.Cream, a * .85f, .5f);
    }

    // --- Corner panels ---
    void Team(float a)
    {
        float s = ui.S, x = ui.Edge, y = 26; for (int i = 0; i < g.Save.Team.Count; i++)
        {
            var k = g.Save.Team[i]; int max = KithFactory.MaxHp(k); float hp = k.Hp / (float)max; bool lead = i == 0; float h = lead ? 96 : 42, w = lead ? 330 : 250; var b = ui.At(x, y, w, h); y += h + (lead ? 8 : 5); ui.Panel(b, a * (lead ? 1 : .92f), Ui.Gold, lead ? 14 : 10, "team");
            if (lead) { var pic = new Box(b.X + 8 * s, b.Y + 8 * s, 80 * s, 80 * s); ui.Rect(pic, Ui.Ink2, a, 10); g.Stage.Portrait(ui.D, pic, k.Species, .55f, k.Prismatic, 0, a); ui.TextFit(KithFactory.DisplayName(k), new(b.X + 98 * s, b.Y + 9 * s), 21, 152, Ui.Cream, a); ui.Text($"Lv. {k.Level}", new(b.Max.X - 14 * s, b.Y + 12 * s), 17, Ui.Gold, a, 1); ui.Bar(new Box(b.X + 98 * s, b.Y + 41 * s, 218 * s, 11 * s), hp, Ui.HpColor(hp), a); int x0 = KithFactory.XpForLevel(k.Level), x1 = KithFactory.XpForLevel(k.Level + 1); ui.Bar(new Box(b.X + 98 * s, b.Y + 57 * s, 218 * s, 5 * s), k.Level >= g.Save.LevelCap ? 1 : (k.Xp - x0) / (float)(x1 - x0), 0x7FB9E8, a); ui.Text(k.Hp > 0 ? $"{k.Hp} / {max}" : "Worn out", new(b.X + 98 * s, b.Y + 68 * s), 15, k.Hp > 0 ? Ui.Cream : Ui.Red, a); if (k.Status != Status.None) ui.Chip(Ui.StatusName(k.Status), new(b.Max.X - 14 * s - ui.ChipWide(Ui.StatusName(k.Status)), b.Y + 67 * s), Ui.StatusColor(k.Status), a); }
            else { bool ill = k.Status != Status.None && k.Hp > 0; ui.TextFit(KithFactory.DisplayName(k), new(b.X + 12 * s, b.Y + 6 * s), 16, ill ? 156 : 172, k.Hp > 0 ? Ui.Cream : Ui.Red, a); if (ill) ui.D.AddCircleFilled(new(b.X + 180 * s, b.Y + 16 * s), 5 * s, Ui.C(Ui.StatusColor(k.Status), a), 12); ui.Text($"Lv. {k.Level}", new(b.Max.X - 12 * s, b.Y + 7 * s), 15, Ui.Gold, a, 1); ui.Bar(new Box(b.X + 12 * s, b.Y + 29 * s, b.W - 24 * s, 6 * s), hp, Ui.HpColor(hp), a); }
        }
        if (a > .5f) { ui.Keep(ui.At(x, 26, 330, 104)); ui.Keep(ui.At(x, 26, 258, y + 56)); }
        // Lantern oil, glimmer and the way into the satchel
        var c = ui.At(x, y + 3, 250, 34); ui.Mark(c, "purse", a); ui.Backing(c, a); Flame(new(c.X + 20 * s, c.Mid.Y + 3 * s), 8, a); ui.Text($"{g.Save.Oil} / {Shop.MaxOil}", new(c.X + 36 * s, c.Y + 7 * s), 17, g.Save.Oil == 0 ? Ui.Red : Ui.Cream, a); Gem(new(c.X + 122 * s, c.Mid.Y), 8, a); ui.TextFit($"{g.Save.Glimmer:N0}", new(c.X + 138 * s, c.Y + 7 * s), 17, 104, Ui.Cream, a);
        if (g.Talk is null) { var t = ui.At(x, y + 43, 150, 36); ui.Solid(t, "Satchel"); bool h = ui.Hover(t); ui.Mark(t, "satchel key", a); ui.Backing(t, a); if (h) ui.Frame(t, Ui.Gold, a, 10); float kw = ui.Key("Tab", new(t.X + 7 * s, t.Y + 6 * s), a); ui.Text("Satchel", new(t.X + kw + 17 * s, t.Y + 8 * s), 17, Ui.Cream, a); if (ui.Press(t)) g.Satchel.Show(Page.Team); }
    }
    void Flame(Vector2 p, float r, float a) { r *= ui.S; ui.D.AddCircleFilled(p, r * .75f, Ui.C(0xFF9A3D, a), 14); ui.D.AddTriangleFilled(p + new Vector2(-r * .7f, -r * .2f), p + new Vector2(r * .7f, -r * .2f), p + new Vector2(0, -r * 1.7f), Ui.C(0xFF9A3D, a)); ui.D.AddCircleFilled(p + new Vector2(0, r * .15f), r * .4f, Ui.C(0xFFE9A8, a), 12); }
    void Gem(Vector2 p, float r, float a) { r *= ui.S; ui.D.AddTriangleFilled(p + new Vector2(0, -r * 1.2f), p + new Vector2(r * .8f, 0), p + new Vector2(-r * .8f, 0), Ui.C(0xFFE9A8, a)); ui.D.AddTriangleFilled(p + new Vector2(-r * .8f, 0), p + new Vector2(r * .8f, 0), p + new Vector2(0, r * 1.2f), Ui.C(0xE0A83C, a)); }
    static readonly (string, Vector3)[] Winds = [("N", new(0, 0, -1)), ("E", new(1, 0, 0)), ("S", new(0, 0, 1)), ("W", new(-1, 0, 0))];
    void Compass(float a)
    {
        float s = ui.S, r = 88 * s, range = 46; var c = new Vector2(ui.Origin.X + (ui.Wide - ui.Edge) * s - r, ui.Origin.Y + 26 * s + r); ui.Mark(new Box(c.X - r, c.Y - r, r * 2, r * 2), "compass", a); ui.D.AddCircleFilled(c + new Vector2(2, 5) * s, r, Ui.C(0, a * .28f), 48); ui.D.AddCircleFilled(c, r, Ui.C(Ui.Ink, a * .88f), 48); ui.D.AddCircle(c, r - 4 * s, Ui.C(Ui.Gold, a * .55f), 48, 1.6f * s); ui.D.AddCircle(c, r * .5f, Ui.C(Ui.Gold, a * .16f), 36, 1 * s);
        var cam = g.Host.View.CameraPos; var p = g.Host.PlayerPos; var f = new Vector2(p.X - cam.X, p.Z - cam.Z); f = f.LengthSquared() < .01f ? new(0, -1) : Vector2.Normalize(f); var right = new Vector2(-f.Y, f.X); Vector2 M(Vector3 w, out bool edge) { var d = new Vector2(w.X - p.X, w.Z - p.Z) / range; edge = d.Length() > .9f; if (edge) d = Vector2.Normalize(d) * .9f; return c + new Vector2(Vector2.Dot(d, right), -Vector2.Dot(d, f)) * (r - 8 * s); }
        foreach (var (l, w) in Winds) { var q = M(p + w * 999, out _); ui.D.AddCircleFilled(q, 10 * s, Ui.C(Ui.Ink, a), 14); ui.Text(l, q - new Vector2(0, 8 * s), 15, l == "N" ? Ui.Gold : Ui.Cream, a, .5f, false); }
        void Dot(Vector3 w, uint col, float q, bool keep = false) { var m = M(w, out bool e); if (e && !keep) return; ui.D.AddCircleFilled(m, (q + 1.5f) * s, Ui.C(0x05060C, a * .8f), 12); ui.D.AddCircleFilled(m, q * s, Ui.C(col, a), 12); } if (g.Host.Aetheryte is { } ae) { var m = M(ae, out _); ui.D.AddTriangleFilled(m + new Vector2(0, -8 * s), m + new Vector2(5 * s, 0), m + new Vector2(-5 * s, 0), Ui.C(0x9BD3F0, a)); ui.D.AddTriangleFilled(m + new Vector2(-5 * s, 0), m + new Vector2(5 * s, 0), m + new Vector2(0, 8 * s), Ui.C(0x5FA8D8, a)); }
        foreach (var w in g.Wild) Dot(w.A.Pos, w.Spawn.Kith.Prismatic ? 0xFFFFFF : KithModels.ElementColor(GameData.GetSpecies(w.Spawn.Kith.Species).Primary), w.Spawn.Kith.Prismatic ? 5.5f : 4); foreach (var t in g.Sights) Dot(t.A.Pos, t.S.Kind == SightKind.Rival ? Ui.Red : 0xFFE9A8, t.S.Kind == SightKind.Rival ? 5 : 2.6f); foreach (var o in g.Fellows.Values) Dot(o.Body.Pos, 0x9BD3F0, 4.5f); if (g.Elder is { } el) Dot(el.A.Pos, Ui.Gold, 7, true);
        ui.D.AddTriangleFilled(c + new Vector2(0, -8 * s), c + new Vector2(6 * s, 6 * s), c + new Vector2(-6 * s, 6 * s), Ui.C(Ui.Cream, a)); goalEnd = 26 + 176 + 10;
        string net = g.Net.State switch { NetState.Online => $"{g.Net.PlayerCount} Keeper{(g.Net.PlayerCount == 1 ? "" : "s")} online", NetState.Connecting => "Finding other Keepers...", _ => "Travelling alone" }; float nw = ui.Measure(net, 15).X + 38 * s; var nb = new Box(MathF.Min(c.X - nw / 2, ui.Origin.X + (ui.Wide - ui.Edge) * s - nw), ui.Origin.Y + goalEnd * s, nw, 26 * s); ui.Mark(nb, "online", a); ui.Backing(nb, a); ui.D.AddCircleFilled(new(nb.X + 14 * s, nb.Mid.Y), 4 * s, Ui.C(g.Net.State == NetState.Online ? Ui.Green : Ui.Dim, a), 10); ui.Text(net, new(nb.X + 26 * s, nb.Y + 5 * s), 15, Ui.Cream, a); goalEnd += 36; if (a > .5f) ui.Keep(ui.At(ui.Wide - ui.Edge - 176, 26, 176, goalEnd - 26));
    }
    /// <summary>What to do next, and which road suits your team.</summary>
    void Goal(float a)
    {
        var (t, d) = g.Goal(); if (t == "" || a < .02f || g.Talk is not null) return; float s = ui.S, w = 330, inner = (w - 32) * s; string road = "", more = ""; if (g.Save.Started && g.Save.Team.Any(k => k.Hp > 0)) (road, more) = Roads.Advice(g.Save, g.Zone);
        float h = 20 + 25 * ui.Wrap(t, 18, inner).Count + 20 * ui.Wrap(d, 15, inner).Count + (road == "" ? 0 : 14 + 20 * ui.Wrap(road, 15, inner).Count + (more == "" ? 0 : 20 * ui.Wrap(more, 15, inner).Count)); var b = ui.At(ui.Wide - ui.Edge - w, goalEnd, w, h); goalEnd += h + 10; if (a > .5f) ui.Keep(b); ui.Panel(b, a * .95f, Ui.Gold, 12, "goal"); float x = b.X + 16 * s, y = ui.Para(t, new(x, b.Y + 9 * s), 18, inner, Ui.Gold, a, 9, 0, 25 / 18f); y = ui.Para(d, new(x, y), 15, inner, Ui.Cream, a, 9, 0, 20 / 15f); if (road == "") return;
        ui.Rect(new Box(x, y + 5 * s, inner, 1 * s), Ui.Gold, a * .35f); y = ui.Para(road, new(x, y + 12 * s), 15, inner, Ui.Dim, a, 9, 0, 20 / 15f); if (more != "") ui.Para(more, new(x, y), 15, inner, Ui.Green, a, 9, 0, 20 / 15f);
    }
    void Prompt(float a)
    {
        if (g.Satchel.Open || g.Invitation is not null || g.Prompt == "") return; float s = ui.S; string t = g.PromptWho == "" ? g.Prompt : $"{g.Prompt}: {g.PromptWho}", sub = ""; foreach (var st in g.Starters) if (g.Prompt == $"Choose {GameData.GetSpecies(st.K.Species).Name}") { var sp = GameData.GetSpecies(st.K.Species); sub = $"{Ui.Elements(sp)}. {sp.Lore}"; }
        float w = MathF.Min(ui.Measure(t, 22).X + 84 * s, (ui.Wide - 60) * s), top = ui.Tall * .80f - 25; if (sub != "") { float sw = 560 * s; int n = ui.Wrap(sub, 17, sw - 36 * s).Count; var q = new Box(ui.Origin.X + (ui.Screen.X - sw) / 2, ui.Origin.Y + (top - 28 - n * 22) * s, sw, (20 + n * 22) * s); ui.Panel(q, a, Ui.Gold, 12, "about"); ui.Para(sub, new(q.Mid.X, q.Y + 10 * s), 17, sw - 36 * s, Ui.Cream, a, 9, .5f, 22 / 17f); }
        var b = new Box(ui.Origin.X + (ui.Screen.X - w) / 2, ui.Origin.Y + top * s, w, 50 * s); ui.Solid(b, "prompt"); ui.Keep(b); ui.Panel(b, a, Ui.Gold, 25, "prompt"); if (ui.Hover(b)) ui.Frame(b, Ui.Gold, 1, 25); ui.Key("F", new(b.X + 18 * s, b.Y + 13 * s), a); ui.TextFit(t, new(b.X + 56 * s, b.Y + 11 * s), 22, w / s - 78, Ui.Cream, a); if (ui.Press(b)) g.ClickPrompt();
    }
    void Talk(Dialogue t)
    {
        float s = ui.S, w = MathF.Min(980, ui.Wide - 60); var b = ui.At((ui.Wide - w) / 2, ui.Tall - 240, w, 200); ui.Solid(b, "talk"); ui.Panel(b, 1, Ui.Gold, 18, "talk"); int model = t.Who?.Model ?? KithModels.Guide; var pic = new Box(b.X + 18 * s, b.Y - 24 * s, 176 * s, 206 * s); ui.Rect(pic, Ui.Ink2, 1, 14); ui.Frame(pic, Ui.Gold, .7f, 14, 2); g.Stage.Portrait(ui.D, pic.In(3 * s), model, .32f, false, 1); float x = b.X + 216 * s; ui.TextFit(t.Speaker, new(x, b.Y + 16 * s), 25, 600, Ui.Gold); string full = t.Pages[t.Page]; int n = Math.Min(full.Length, (int)(t.Age * 55)); float y = b.Y + 54 * s; int used = 0; var lines = ui.Wrap(full, 20, b.Max.X - x - 28 * s); float step = MathF.Min(28, 108f / Math.Max(1, lines.Count));
        foreach (var l in lines) { if (used >= n) break; ui.Text(l[..Math.Min(l.Length, n - used)], new(x, y), MathF.Min(20, step)); used += l.Length + 1; y += step * s; }
        string go = n < full.Length ? "Show all" : t.Page + 1 < t.Pages.Count ? "Continue" : "Close"; ui.Key("F", new(b.Max.X - 44 * s, b.Max.Y - 34 * s)); ui.Text(go, new(b.Max.X - 54 * s, b.Max.Y - 31 * s), 16, Ui.Dim, 1, 1); if (ui.Press(b)) g.NextPage();
    }
    void Invite()
    {
        if (g.Invitation is not { } i) return; float s = ui.S; bool high = g.Satchel.Open || g.Battle is not null; var b = ui.At(ui.Wide / 2 - 270, high ? ui.Tall * .4f : ui.Tall * .66f, 540, 132); ui.Solid(b, "invitation"); ui.Panel(b, 1, 0x9BD3F0, 14, "invitation"); ui.TextFit(i.From.Name, new(b.Mid.X, b.Y + 14 * s), 22, 500, Ui.Cream, 1, .5f); ui.Text(i.Kind == InviteKind.Duel ? "challenges you to a friendly duel" : "would like to trade kith with you", new(b.Mid.X, b.Y + 42 * s), 17, Ui.Dim, 1, .5f); if (ui.Button(new Box(b.X + 24 * s, b.Y + 76 * s, 240 * s, 42 * s), "Accept", true, Ui.Green, 18, false, "1")) g.AnswerInvite(true); else if (ui.Button(new Box(b.X + 276 * s, b.Y + 76 * s, 240 * s, 42 * s), "Not now", true, Ui.Red, 18, false, "2")) g.AnswerInvite(false);
    }

    // --- Battle ---
    const float BarW = 1132, BarH = 250;
    /// <summary>How long is left in a duel, and what it is waiting for.</summary>
    void DuelClock(Battle b)
    {
        if (b.Kind != BattleKind.Duel || b.Result >= 0) return; var n = g.Net; string t = n.Reconnecting ? "Connection lost. Finding the way back..." : n.Clock is not { } c ? "" : c.FoeAway ? $"{c.Text} {c.SecondsLeft}" : c.YourMove ? b.Choosing ? $"{c.SecondsLeft} seconds to choose" : "" : $"Waiting for {b.FoeName}, {c.SecondsLeft}"; if (t == "") return;
        float w = ui.Measure(t, 18).X / ui.S + 36; var r = ui.At(ui.Wide / 2 - w / 2, 26, w, 36); ui.Rect(r, Ui.Ink, battle * .85f, 10); ui.Text(t, new(r.Mid.X, r.Y + 9 * ui.S), 18, n.Reconnecting || n.Clock is { FoeAway: true } or { YourMove: true, SecondsLeft: <= 10 } ? Ui.Red : Ui.Cream, battle, .5f);
    }
    void FighterPlate(Battle b, int side, Box line)
    {
        var v = b.ViewOf(side); var a = b.Of(side); float s = ui.S, w = 330 * s, al = battle; bool notes = v.Status != Status.None || v.Offence != 0 || v.Ward != 0 || v.Swift != 0; float h = (notes ? 112 : 84) * s; if (a.Fade < .1f && a.Hidden) return; Box r;
        // Yours sits above the message line. The foe's floats over its head, but never wanders off, or covers yours.
        if (side == 0) ownPlate = r = new Box(line.X, line.Y - 10 * s - h, w, h);
        else
        {
            if (!g.Stage.Project(a.Top + new Vector3(0, .25f, 0), out var p)) p = ui.Origin + new Vector2(ui.Screen.X * .5f, ui.Screen.Y * .3f); float mid = ui.Origin.X + ui.Screen.X / 2, reach = MathF.Min(ui.Screen.X / 2 - 16 * s, 820 * s) - w / 2; p.X = Math.Clamp(p.X, mid - reach, mid + reach); float low = line.Y - 12 * s, x = p.X - w / 2, news = 0; if (x < ownPlate.Max.X + 8 * s && x + w > ownPlate.X - 8 * s) low = ownPlate.Y - 52 * s;
            if (g.Toasts.Count > 0 && x + w > ui.Origin.X + (ui.Wide - ui.Edge - 360) * s) { float used = 0; for (int i = g.Toasts.Count - 1; i >= 0; i--) { float th = ui.Wrap(g.Toasts[i].Text, 17, 316 * s).Count * 22 + 24; if (used > 0 && 26 + used + th > ui.Tall - 334) break; used += th; } news = (used + 26) * s; if (ui.Origin.Y + news + 44 * s + h > low) { x = ui.Origin.X + (ui.Wide - ui.Edge - 366) * s - w; news = 0; if (x < ownPlate.Max.X + 8 * s) low = ownPlate.Y - 52 * s; } }
            float top = ui.Origin.Y + MathF.Max(60 * s, news + 44 * s); r = new Box(x, Math.Clamp(p.Y - h, top, MathF.Max(top, low - h)), w, h);
        }
        var sp = GameData.GetSpecies(v.Species); ui.Panel(r, al, side == 0 || v.Elder ? Ui.Gold : Ui.Red, 12, side == 0 ? "your kith" : "foe"); ui.Element(sp.Primary, new(r.X + 21 * s, r.Y + 21 * s), 11, al); float nx = 38; if (sp.Secondary != Element.None) { ui.Element(sp.Secondary, new(r.X + 46 * s, r.Y + 21 * s), 11, al); nx = 63; } ui.TextFit((v.Prismatic ? "Prismatic " : "") + v.Name, new(r.X + nx * s, r.Y + 9 * s), 20, 330 - nx - 72, v.Prismatic ? 0xFFE9A8 : Ui.Cream, al); ui.Text($"Lv. {v.Level}", new(r.Max.X - 14 * s, r.Y + 12 * s), 17, Ui.Gold, al, 1);
        float hp = side == 0 ? b.HpYou : b.HpThem, ry = r.Y + 57 * s; ui.Bar(new Box(r.X + 13 * s, r.Y + 38 * s, w - 26 * s, 13 * s), hp, Ui.HpColor(hp), al, side == 0 ? b.GhostYou : b.GhostThem); string right = side == 0 ? $"{MathF.Ceiling(b.HpYou * v.MaxHp):0} / {v.MaxHp}" : b.Kind is BattleKind.Duel or BattleKind.Rival ? $"{v.TeamAlive} of {v.TeamSize} left" : ""; bool wild = side == 1 && b.Kind == BattleKind.Wild;
        ui.TextFit(wild && g.Save.Befriended.Contains(v.Species) ? $"{Ui.Elements(sp).Replace(" and ", " / ")}, befriended" : Ui.Elements(sp), new(r.X + 14 * s, ry), 15, 194, Ui.Cream, al * .9f); if (wild) { ui.Bar(new Box(r.Max.X - 62 * s, ry + 5 * s, 48 * s, 9 * s), v.Trust / 100f, Ui.Gold, al); ui.Text("Trust", new(r.Max.X - 69 * s, ry), 15, Ui.Gold, al, 1); } else if (right != "") ui.Text(right, new(r.Max.X - 14 * s, ry), 15, Ui.Cream, al, 1);
        if (notes) { float cx = r.X + 13 * s, cy = r.Y + 82 * s; if (v.Status != Status.None) cx += ui.Chip(Ui.StatusName(v.Status), new(cx, cy), Ui.StatusColor(v.Status), al) + 5 * s; void Note(int n, string l) { if (n != 0) cx += ui.Chip($"{l} {(n > 0 ? "+" : "")}{n}", new(cx, cy), n > 0 ? Ui.Green : Ui.Red, al) + 5 * s; } Note(v.Offence, "Attack"); Note(v.Ward, "Ward"); Note(v.Swift, "Swift"); }
        if (b.TraitAge < 1.5f && b.TraitSide == side) { float ta = al * Fade(b.TraitAge, .12f, 1, .35f); var tb = new Box(r.X, r.Y - 40 * s, w, 36 * s); ui.Mark(tb, "trait", ta); ui.Rect(tb, Ui.Mix(Ui.Ink, Ui.Gold, .22f), ta * .96f, 9); ui.TextFit(b.TraitName, new(tb.Mid.X, tb.Y + 8 * s), 18, 300, Ui.Gold, ta, .5f); }
    }
    void DrawBattle(Battle b)
    {
        float was = ui.Fit(BarW + 24, 700), s = ui.S, al = battle, w = BarW, x = (ui.Wide - w) / 2, y = ui.Tall - BarH - 24; var line = ui.At(x, y - 54, w, 44); FighterPlate(b, 0, line); FighterPlate(b, 1, line); ui.Mark(line, "message", al); ui.Rect(line, Ui.Ink, al * .92f, 12); bool scuffle = b.Engine?.IsDesperate(0) == true;
        string msg = !b.Choosing ? b.Line : b.MustSwap ? $"{b.You.Name} is worn out. Who steps in next?" : b.Menu == 1 ? "Who takes over? Swapping uses your turn." : b.Menu == 2 ? "Use which item? It takes your turn." : scuffle ? "Every move is spent. Any of them will be a last Scuffle." : $"What will {b.You.Name} do?"; bool hint = !b.Choosing && b.LineAge > .5f; ui.TextFit(msg, new(line.Mid.X, line.Y + 9 * s), 21, w - (hint ? 240 : 40), Ui.Cream, al, .5f);
        if (hint) { string ht = b.Finished ? "Go on" : "Faster"; float hw = ui.Measure(ht, 15).X; ui.Text(ht, new(line.Max.X - 14 * s, line.Y + 13 * s), 15, Ui.Dim, al, 1); ui.Key("F", new(line.Max.X - 46 * s - hw, line.Y + 10 * s), al * .85f); }
        // The commands step away while the round plays out, so you can watch it.
        if (cmd > .03f) { float on = al * cmd; var p = ui.At(x, y + (1 - cmd) * 14, w, BarH); if (b.Choosing) ui.Solid(p, "commands"); ui.Panel(p, on, Ui.Gold, 16, "commands"); bool live = ui.Live; ui.Live &= b.Choosing; if (b.Menu == 1) TeamMenu(b, p, on); else if (b.Menu == 2) ItemMenu(b, p, on); else MainMenu(b, p, on, scuffle); ui.Live = live; } ui.S = was;
    }
    /// <summary>How well a move suits the foe, counting the traits that change it.</summary>
    static float Suits(Move m, Species own, Species foe) { float x = GameData.Multiplier(m.Element, foe); if (own.Trait == "threshold") x = MathF.Max(1, x); if (foe.Trait == "emberheart" && m.Element == Element.Fire) x = 0; return x; }
    void MainMenu(Battle b, Box p, float a, bool scuffle)
    {
        float s = ui.S; var foe = GameData.GetSpecies(b.Them.Species); var own = GameData.GetSpecies(b.You.Species); var moves = b.Engine is not null ? b.Engine.Active(0).Moves : g.Save.Team.Count > 0 ? g.Save.Team[Math.Clamp(b.You.TeamIndex, 0, g.Save.Team.Count - 1)].Moves : []; bool dry = scuffle || b.You.Uses is { Count: > 0 } all && all.All(u => u <= 0);
        for (int i = 0; i < 4; i++) { var c = new Box(p.X + (16 + i * 222) * s, p.Y + 16 * s, 212 * s, 170 * s); if (i >= moves.Count) { ui.Rect(c, Ui.Ink2, a * .35f, 10); ui.Text("No move yet", new(c.Mid.X, c.Mid.Y - 8 * s), 15, Ui.Dim, a * .7f, .5f); continue; } var m = GameData.GetMove(moves[i]); int uses = b.You.Uses is { } us && i < us.Count ? us[i] : m.Uses; bool can = uses > 0 || dry; ui.Solid(c, $"move {i + 1}"); ui.MoveCard(c, m, $"{i + 1}", uses, Suits(m, own, foe), a, can, can && ui.Hover(c)); if (ui.Press(c)) g.Choose(i); }
        bool wild = b.Kind == BattleKind.Wild; string light = b.Kind == BattleKind.Elder ? "Elders belong to their land" : !wild ? "Only for wild kith" : g.Save.Oil <= 0 ? "Out of lantern oil" : b.Them.Level > g.Save.LevelCap + 4 ? "Too strong to trust you yet" : b.Engine is null ? "" : $"About +{b.Engine.KindlePreview():0} trust, {g.Save.Oil} oil left";
        if (ui.Button(new Box(p.X + 906 * s, p.Y + 16 * s, 210 * s, 80 * s), "Guard", true, 0x9BD3F0, 18, false, "5", "Blocks most of this turn's damage", a)) g.Choose(4); if (ui.Button(new Box(p.X + 906 * s, p.Y + 106 * s, 210 * s, 80 * s), "Kindle", wild && g.Save.Oil > 0 && b.Them.Level <= g.Save.LevelCap + 4, Ui.Gold, 18, false, "6", light, a)) g.Choose(5);
        bool duel = b.Kind == BattleKind.Duel; string[] lab = ["Swap kith", duel ? "No items in a duel" : "Items", duel ? "Give up" : b.Kind == BattleKind.Rival ? "No leaving a rival battle" : "Leave the battle"]; for (int i = 0; i < 3; i++) if (ui.Button(new Box(p.X + (16 + i * 370) * s, p.Y + 196 * s, 360 * s, 40 * s), lab[i], (i != 1 || !duel) && (i != 2 || b.Kind != BattleKind.Rival), i == 2 ? Ui.Red : 0xC4BCAA, 17, false, $"{7 + i}", "", a)) g.Choose(6 + i);
    }
    Box Slot(Box p, int i, int n) { float s = ui.S, rows = n > 3 ? 2 : 1, h = rows > 1 ? 80 : 110; return new Box(p.X + (16 + i % 3 * 370) * s, p.Y + (16 + i / 3 * 88 + (rows > 1 ? 0 : 28)) * s, 360 * s, h * s); }
    void TeamMenu(Battle b, Box p, float a)
    {
        float s = ui.S; int n = g.Save.Team.Count; for (int i = 0; i < n && i < 6; i++)
        {
            var k = g.Save.Team[i]; var sp = GameData.GetSpecies(k.Species); int hp = k.Hp, max = KithFactory.MaxHp(k); if (b.Engine is not null) (hp, max) = b.Engine.MemberHp(0, i); else hp = b.Down.Contains(i) ? 0 : max; bool here = i == b.You.TeamIndex, can = hp > 0 && !here; var c = Slot(p, i, n); ui.Solid(c, $"kith {i + 1}"); bool h = can && ui.Hover(c); float ma = a * (can ? 1 : .6f); ui.Rect(c, h ? Ui.Mix(Ui.Ink2, Ui.Gold, .25f) : Ui.Ink2, a, 10); ui.Frame(c, Ui.Gold, a * (h ? .95f : can ? .4f : .15f), 10); float kw = ui.Key($"{i + 1}", new(c.X + 10 * s, c.Y + 10 * s), ma), x = c.X + kw + 20 * s, bar = c.Y + 38 * s;
            string lv = $"Lv. {(b.Kind == BattleKind.Duel ? 50 : k.Level)}"; ui.TextFit(KithFactory.DisplayName(k), new(x, c.Y + 11 * s), 18, (c.Max.X - x) / s - 84, Ui.Cream, ma); ui.Text(lv, new(c.Max.X - 12 * s, c.Y + 12 * s), 16, Ui.Gold, ma, 1); ui.Bar(new Box(c.X + 12 * s, bar, c.W - 24 * s, 8 * s), hp / (float)max, Ui.HpColor(hp / (float)max), ma); float ty = bar + 14 * s; ui.Element(sp.Primary, new(c.X + 21 * s, ty + 9 * s), 9, ma); if (sp.Secondary != Element.None) ui.Element(sp.Secondary, new(c.X + 42 * s, ty + 9 * s), 9, ma); float ex = c.X + (sp.Secondary == Element.None ? 36 : 57) * s; ui.TextFit(Ui.Elements(sp), new(ex, ty), 15, 150, Ui.Dim, ma);
            string state = here ? hp <= 0 ? "Worn out" : "Fighting now" : hp <= 0 ? "Worn out" : b.Engine is null ? "Ready" : $"{hp} / {max}"; ui.Text(state, new(c.Max.X - 12 * s, ty), 15, hp <= 0 ? Ui.Red : Ui.Cream, hp <= 0 ? a * .85f : ma, 1); if (k.Status != Status.None && hp > 0 && b.Engine is not null) ui.Chip(Ui.StatusName(k.Status), new(c.Max.X - 20 * s - ui.Measure(state, 15).X - ui.ChipWide(Ui.StatusName(k.Status)), ty - 1 * s), Ui.StatusColor(k.Status), ma); if (can && ui.Press(c)) g.Choose(i);
        }
        if (!b.MustSwap) Back(p, a); else ui.Text("Press a number, or click one", new(p.Mid.X, p.Max.Y - 42 * s), 16, Ui.Dim, a, .5f);
    }
    void ItemMenu(Battle b, Box p, float a)
    {
        float s = ui.S; int n = KithGame.Items.Length; for (int i = 0; i < n && i < 6; i++) { var it = Shop.Items.First(q => q.Key == KithGame.Items[i]); int have = g.Save.Items.GetValueOrDefault(it.Key); var why = ""; bool can = have > 0 && (b.Engine is null || b.Engine.IsLegal(0, new() { Type = ActionType.Item, Item = it.Key }, out why)); var c = Slot(p, i, n); ui.Solid(c, $"item {i + 1}"); bool h = can && ui.Hover(c); float ma = a * (can ? 1 : .6f); ui.Rect(c, h ? Ui.Mix(Ui.Ink2, Ui.Gold, .25f) : Ui.Ink2, a, 10); ui.Frame(c, Ui.Gold, a * (h ? .95f : can ? .4f : .15f), 10); float kw = ui.Key($"{i + 1}", new(c.X + 10 * s, c.Y + 11 * s), ma), x = c.X + kw + 20 * s; ui.TextFit(it.Name, new(x, c.Y + 12 * s), 18, 210, Ui.Cream, ma); ui.Text(have > 0 ? $"{have} left" : "None left", new(c.Max.X - 12 * s, c.Y + 13 * s), 16, have > 0 ? Ui.Gold : Ui.Red, ma, 1); ui.Para(have > 0 && !can ? why : it.Description, new(c.X + 13 * s, c.Y + 42 * s), 15, c.W - 26 * s, Ui.Cream, ma * .9f, c.H > 90 * s ? 3 : 2, 0, 1.18f); if (can && ui.Press(c)) g.Choose(i); } Back(p, a);
    }
    void Back(Box p, float a) { if (ui.Button(new Box(p.X + 16 * ui.S, p.Y + 196 * ui.S, 1100 * ui.S, 40 * ui.S), "Back", true, 0xC4BCAA, 17, false, "9", "", a)) g.Choose(8); }

    /// <summary>A kith has grown enough to learn something new.</summary>
    const float LearnTall = 452;
    void Learn()
    {
        float was = ui.Fit(1080, LearnTall + 60), s = ui.S; var (k, key) = g.Learning[0]; var m = GameData.GetMove(key); var sp = GameData.GetSpecies(k.Species); var b = ui.At(ui.Wide / 2 - 520, ui.Tall - LearnTall - 34, 1040, LearnTall); ui.Solid(b, "learning"); ui.Panel(b, 1, Ui.Gold, 18, "learning"); var pic = new Box(b.X + 22 * s, b.Y + 20 * s, 210 * s, 168 * s); ui.Rect(pic, Ui.Ink2, 1, 12); g.Stage.Portrait(ui.D, pic, k.Species, .5f, k.Prismatic, 2);
        ui.TextFit($"{KithFactory.DisplayName(k)} can learn {m.Name}!", new(b.X + 254 * s, b.Y + 16 * s), 26, 764, Ui.Gold); var c = new Box(b.X + 254 * s, b.Y + 56 * s, 764 * s, 88 * s); ui.MoveCard(c, m, "", -1, -1, 1, true, false, true); ui.TextFit("It can only hold four moves. Which one should it forget?", new(b.X + 254 * s, b.Y + 158 * s), 19, 764);
        for (int i = 0; i < k.Moves.Count && i < 4; i++) { c = new Box(b.X + (22 + i * 251) * s, b.Y + 202 * s, 243 * s, 170 * s); ui.Solid(c, $"forget {i + 1}"); ui.MoveCard(c, GameData.GetMove(k.Moves[i]), $"{i + 1}", -1, -1, 1, true, ui.Hover(c)); if (ui.Press(c)) { g.Host.Play(Sfx.Click); g.Learn(i); ui.S = was; return; } } if (ui.Button(new Box(b.X + 22 * s, b.Y + 388 * s, 996 * s, 44 * s), $"Keep these four. {m.Name} can still be taught later, from the satchel.", true, 0xC4BCAA, 17, false, "5")) g.Learn(4); ui.S = was;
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
