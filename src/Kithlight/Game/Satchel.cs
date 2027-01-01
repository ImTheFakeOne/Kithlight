using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public enum Page { Team, Journal, Den, Book, Keepers, Shop, Settings, Trade, Roads, Help }
/// <summary>The full-screen satchel: team, den, field book, roads, other Keepers, shop, how battles work and settings.</summary>
public sealed class Satchel(KithGame g)
{
    public bool Open; public Page Page; public int Greeting; int pick, denPage, bookPage, movePage, offerPage, bookPick = 1, slot = -1, order; bool naming, focus; string name = "", port = "", hostPort = ""; double leaving = -9; Ui ui = null!; float A, ox, oy;
    public void Show(Page p) { if (!Open) g.Host.Play(Sfx.Open); Open = true; Page = p; Settle(); pick = Math.Clamp(pick, 0, Math.Max(0, g.Save.Team.Count - 1)); if (p == Page.Keepers) { port = g.Cfg.Port.ToString(); hostPort = g.Cfg.HostPort.ToString(); } }
    public void Close() { if (Page == Page.Trade) { if (g.Trade is not null) g.Net.CancelTrade(); Page = Page.Team; } Open = false; Settle(); Greeting = 0; g.Host.Play(Sfx.Click); }
    /// <summary>One step back: out of naming or choosing a move first, and only then out of the satchel.</summary>
    public void Back() { if (Open && Page == Page.Team && (naming || slot >= 0)) { Settle(); g.Host.Play(Sfx.Click); } else if (Open) Close(); }
    void Settle() { naming = false; slot = -1; movePage = 0; drag = -1; leaving = -9; }

    Box R(float x, float y, float w, float h) => ui.At(ox + x, oy + y, w, h);
    Vector2 P(float x, float y) => R(x, y, 0, 0).Min;
    static readonly (Page P, string T)[] Nav = [(Page.Team, "Team"), (Page.Journal, "Journal"), (Page.Den, "Den"), (Page.Book, "Field book"), (Page.Roads, "Where to go"), (Page.Shop, "Items and shop"), (Page.Keepers, "Other Keepers"), (Page.Help, "How battles work"), (Page.Settings, "Settings")];
    public void Draw(Ui u, float a)
    {
        ui = u; A = a; if (a < .02f) return; float was = ui.Fit(1530, 890); try { Paint(); } finally { ui.S = was; }
    }
    void Paint()
    {
        var full = new Box(ui.Origin.X, ui.Origin.Y, ui.Screen.X, ui.Screen.Y); if (Open) ui.Solid(full, "curtain"); ui.Rect(full, Theme.Curtain, A * Theme.Veil); ox = (ui.Wide - 1500) / 2; oy = (ui.Tall - 856) / 2;
        ui.Text("Satchel", P(0, -14), 42, Ui.Cream, A); ui.Text($"{g.Save.SigilCount} of 8 sigils", P(2, 38), 16, Ui.Gold, A);
        ui.TextFit($"Kith can reach level {g.Save.LevelCap}", P(2, 59), 16, 214, Ui.Cream, A);
        ui.TextFit(g.Hud.Log.Why, P(2, 79), 14, 214, Ui.Dim, A);
        if (Page == Page.Trade && g.Trade is not null) { Trading(); return; } if (Page == Page.Trade) Page = Page.Team;
        for (int i = 0; i < Nav.Length; i++) if (ui.Button(R(0, 104 + i * 56, 216, 48), Nav[i].T, true, Ui.Gold, 19, Page == Nav[i].P, "", Where(Nav[i].P), A)) { Show(Nav[i].P); return; }
        if (ui.Button(R(0, 746, 216, 48), "Close", true, Ui.Green, 19, false, "Tab", "", A)) { Close(); return; } bool sure = g.Clock - leaving < 4; if (ui.Button(R(0, 808, 216, 48), sure ? "Press again to leave" : "Leave Kithlight", true, Ui.Red, 17, sure, "", "", A)) { if (sure) { leaving = -9; g.Leave(); return; } leaving = g.Clock; }
        ui.Panel(R(240, 0, 1260, 856), A, "page"); switch (Page) { case Page.Team: Team(); break; case Page.Journal: g.Hud.Log.Draw(ui, A, ox, oy); break; case Page.Den: Den(); break; case Page.Book: Book(); break; case Page.Roads: Map(); break; case Page.Keepers: Keepers(); break; case Page.Shop: Store(); break; case Page.Help: Battles(); break; case Page.Settings: Options(); HowMany(); HowFine(); HowGreen(); break; }
    }
    /// <summary>For pages that do more in a city: whether that is so right here.</summary>
    string Where(Page p) => p is not (Page.Den or Page.Shop) ? "" : g.Wilds.Hub ? "Open here" : "Open in cities";
    void Title(string t, string more = "") { Head(); ui.Text(t, P(264, 12), 26, Ui.Gold, A); if (more != "") ui.TextFit(more, P(264, 60), 17, 1100, Ui.Cream, A); }
    void Head() => ui.TitleBar(R(240, 0, 1260, 856), A);

    // --- Cards ---
    /// <summary>A kith on a card, all of which can be clicked. Resting kith show their elements in place of Vigor.</summary>
    bool Card(Kith k, Box b, bool sel, int id, string label, float size = 18, bool resting = false)
    {
        float s = ui.S; ui.Solid(b, label); bool h = ui.Hover(b); ui.Tile(b, A, h, sel, k.Prismatic ? Theme.NameRare : 0, .14f); var pic = new Box(b.X + 6 * s, b.Y + 6 * s, b.H - 12 * s, b.H - 12 * s); ui.Portrait(pic, k.Species, k.Prismatic, id, A, false, h || sel);
        float x = pic.Max.X + 8 * s, mw = (b.Max.X - x) / s - 12, y = b.Mid.Y - 40 * s; ui.TextFit(KithFactory.DisplayName(k), new(x, y), size, mw, k.Hp <= 0 && !resting ? Ui.Red : Ui.Cream, A); ui.Text($"Lv. {k.Level}", new(x, y + 24 * s), 15, Ui.Gold, A); var sp = GameData.GetSpecies(k.Species);
        if (g.Hud.Log.Full(k)) { float lx = x + ui.Measure($"Lv. {k.Level}", 15).X; Journal.Lamp(ui, new(lx + 15 * s, y + 33 * s), 8, Ui.Gold, A); if (!resting && (k.Status == Status.None || k.Hp <= 0)) ui.TextFit("Waiting for your light", new(lx + 27 * s, y + 25 * s), 14, (b.Max.X - lx) / s - 39, Ui.Dim, A); }
        if (resting) { ui.Element(sp.Primary, new(x + 9 * s, y + 59 * s), 9, A); if (sp.Secondary != Element.None) ui.Element(sp.Secondary, new(x + 31 * s, y + 59 * s), 9, A); float ex = sp.Secondary == Element.None ? 25 : 47; ui.TextFit(k.Nickname == "" ? Ui.Elements(sp).Replace(" and ", " / ") : sp.Name, new(x + ex * s, y + 50 * s), 15, mw - ex, Ui.Dim, A); }
        else { int max = KithFactory.MaxHp(k); string st = k.Hp <= 0 ? "Worn out" : $"{k.Hp} / {max}"; if (k.Status != Status.None && k.Hp > 0) ui.Chip(Ui.StatusName(k.Status), new(b.Max.X - 12 * s - ui.ChipWide(Ui.StatusName(k.Status)), y + 23 * s), Ui.StatusColor(k.Status), A); ui.Bar(new Box(x, y + 46 * s, mw * s, 8 * s), k.Hp / (float)max, Ui.HpColor(k.Hp / (float)max), A); ui.Text(st, new(x, y + 59 * s), 15, k.Hp <= 0 ? Ui.Red : Ui.Cream, A); }
        return ui.Press(b);
    }
    void Pager(ref int page, int pages, float x, float y, float w = 352)
    {
        page = Math.Clamp(page, 0, Math.Max(0, pages - 1)); if (pages <= 1) return; if (ui.Button(R(x, y, 116, 40), "Previous", page > 0, Ui.Gold, 17, false, "", "", A)) page--; ui.Text($"{page + 1} of {pages}", P(x + w / 2, y + 10), 17, Ui.Cream, A, .5f); if (ui.Button(R(x + w - 116, y, 116, 40), "Next", page < pages - 1, Ui.Gold, 17, false, "", "", A)) page++; if (Open && ui.Live) { float wheel = ImGui.GetIO().MouseWheel; if (wheel < 0 && page < pages - 1) page++; else if (wheel > 0 && page > 0) page--; }
    }

    // --- Team ---
    void Team()
    {
        if (g.Save.Team.Count == 0) { Title("Team", "Nobody is travelling with you yet."); return; } for (int i = 0; i < g.Save.Team.Count; i++) if (Card(g.Save.Team[i], R(264, 24 + i * 136, 380, 126), i == pick, 20 + i, $"team {i + 1}", 20)) { pick = i; Settle(); g.Host.Play(Sfx.Click); } pick = Math.Min(pick, g.Save.Team.Count - 1); Detail(g.Save.Team[pick]);
    }
    static readonly Stat[] StatOrder = [Stat.Vigor, Stat.Stamina, Stat.Might, Stat.Ward, Stat.Spirit, Stat.Poise, Stat.Swift];
    /// <summary>What a kith was born with in one stat, 0 to 31, in a word.</summary>
    static (string, uint) Gift(int t) => t >= 31 ? ("Perfect", Ui.Gold) : t >= 24 ? ("Superb", Ui.Green) : t >= 16 ? ("Good", Ui.Green) : t >= 8 ? ("Fair", Ui.Cream) : ("Modest", Ui.Dim);
    void Slope(Vector2 c, bool up) { float r = 5 * ui.S, d = up ? -1 : 1; Vector2 tip = c + new Vector2(0, r * d), l = c + new Vector2(-r, -r * .7f * d), q = c + new Vector2(r, -r * .7f * d); if (up) ui.D.AddTriangleFilled(tip, q, l, Ui.C(Ui.Green, A)); else ui.D.AddTriangleFilled(tip, l, q, Ui.C(Ui.Red, A)); }
    void Detail(Kith k)
    {
        float s = ui.S; var sp = GameData.GetSpecies(k.Species); var pic = R(668, 24, 380, 250); ui.Well(pic, A); g.Stage.Portrait(ui.D, pic, k.Species, (float)g.Clock * .5f, k.Prismatic, 40, A); ui.Element(sp.Primary, new(pic.X + 24 * s, pic.Y + 24 * s), 14, A); if (sp.Secondary != Element.None) ui.Element(sp.Secondary, new(pic.X + 56 * s, pic.Y + 24 * s), 14, A); ui.Text(Ui.Elements(sp), new(pic.X + (sp.Secondary == Element.None ? 46 : 78) * s, pic.Y + 14 * s), 16, Ui.Cream, A); var (tn, tt) = GameData.GetTrait(sp); ui.Text(tn, P(668, 284), 18, Ui.Gold, A); ui.Para(tt, P(668, 308), 15, 380 * s, Ui.Cream, A, 3);
        if (naming) { bool done = Input("##name", R(1072, 26, 200, 40), ref name, 16, false, focus); focus = false; if (ui.Button(R(1280, 26, 92, 40), "Save", true, Ui.Green, 17, false, "", "", A) || done) { k.Nickname = KithFactory.CleanName(name); naming = false; g.Touch(); } else if (ui.Button(R(1380, 26, 96, 40), "Cancel", true, Ui.Red, 17, false, "", "", A)) naming = false; } else ui.TextFit(KithFactory.DisplayName(k), P(1072, 24), 32, 404, k.Prismatic ? Theme.NameRare : Ui.Cream, A);
        ui.TextFit($"{(k.Prismatic ? "Prismatic " : "")}{sp.Name}, level {k.Level}", P(1072, 70), 18, 404, Ui.Gold, A); var (up, down) = GameData.TemperamentStats(k.Temperament); ui.TextFit($"{GameData.Temperaments[Math.Clamp(k.Temperament, 0, 19)]} at heart", P(1072, 96), 15, 200, Ui.Cream, A); ui.Text("Talent", P(1318, 97), 14, Ui.Dim, A); ui.Text("Training", P(1476, 97), 14, Ui.Dim, A, 1);
        string told = ""; for (int i = 0; i < StatOrder.Length; i++)
        {
            var st = StatOrder[i]; int v = KithFactory.GetStat(k, st), gift = k.Talents.ElementAtOrDefault((int)st), work = k.Training.ElementAtOrDefault((int)st); float y = 119 + i * 24; ui.Row(R(1066, y - 2, 416, 24), i, A); if (ui.Hover(R(1068, y - 2, 408, 24))) told = $"{st}: {Ui.StatWord(st)}"; uint c = st == up ? Ui.Green : st == down ? Ui.Red : Ui.Cream; ui.Text(st.ToString(), P(1072, y), 16, c, A); if (st == up || st == down) Slope(P(1141, y + 9), st == up); ui.Bar(R(1152, y + 6, 104, 9), v / (float)(st == Stat.Vigor ? 60 + k.Level * 3 : 40 + k.Level * 5 / 2), st == Stat.Stamina ? Theme.Stamina : KithModels.ElementColor(sp.Primary), A); ui.Text($"{v}", P(1306, y), 16, Ui.Cream, A, 1);
            var (word, wc) = Gift(gift); ui.TextFit(word, P(1318, y), 15, 78, wc, A); ui.Text(work > 0 ? $"{work}" : "-", P(1476, y), 15, work >= 252 ? Ui.Gold : work > 0 ? Ui.Blue : Ui.Dim, A, 1);
        }
        int a0 = KithFactory.XpForLevel(k.Species, k.Level), a1 = KithFactory.XpForLevel(k.Species, k.Level + 1); bool full = k.Level >= g.Save.LevelCap; ui.TextFit(told != "" ? told : !full ? $"{a1 - k.Xp:N0} xp to level {k.Level + 1}" : k.Level >= BattleRules.MaxLevel ? "Fully grown" : Journal.Waiting, P(1072, 297), 16, 404, full && told == "" ? Ui.Gold : Ui.Cream, A); ui.Bar(R(1072, 324, 404, 8), full ? 1 : (k.Xp - a0) / (float)(a1 - a0), full ? Ui.Gold : Theme.Experience, A);
        if (g.Hud.Log.Why is { Length: > 0 } why) ui.TextFit($"Your light reaches level {g.Save.LevelCap} {why}", P(1072, 340), 15, 404, Ui.Dim, A);
        var can = KithFactory.KnowableMoves(k).Where(m => !k.Moves.Contains(m)).ToList(); if (slot >= 0) { Teach(k, can); return; } ui.Text(can.Count > 0 ? "Moves. Click one to change it." : "Moves", P(668, 364), 18, Ui.Gold, A);
        for (int i = 0; i < 4; i++) { var b = R(668 + i % 2 * 410, 390 + i / 2 * 152, 398, 144); bool empty = i >= k.Moves.Count; if (can.Count > 0) ui.Solid(b, $"change move {i + 1}"); bool h = can.Count > 0 && ui.Hover(b); if (empty) { ui.Well(b, A * (h ? 1 : .6f)); ui.Text(can.Count > 0 ? "Teach a move" : "No move yet", new(b.Mid.X, b.Mid.Y - 10 * s), 17, Ui.Dim, A, .5f); } else ui.MoveCard(b, GameData.GetMove(k.Moves[i]), "", A, true, h, true); if (can.Count > 0 && ui.Press(b)) { slot = Math.Min(i, k.Moves.Count); movePage = 0; g.Host.Play(Sfx.Click); } }
        string next = ""; foreach (var (lv, key) in sp.Learnset) if (lv > k.Level && !k.Moves.Contains(key)) { next = $"Learns {GameData.GetMove(key).Name} at level {lv}."; break; } if (sp.EvolvesTo != 0) next += $" Grows into a new form at level {Math.Max(k.Level + 1, sp.EvolveLevel)}."; ui.TextFit(next.Trim(), P(668, 696), 16, 808, Ui.Blue, A); ui.Para(sp.Lore, P(668, 720), 16, 808 * s, Ui.Cream, A * .9f, 2, 0, 1.2f);
        bool lit = k.Lantern != "" && Lanterns.Is(k.Lantern); string met = $"Met in {(k.BondedAt == "" ? "an unknown place" : k.BondedAt)}{(k.BondedBy == "" ? "" : $" by {k.BondedBy}")}{(lit ? $", with {("AEIOU".Contains(Lanterns.Get(k.Lantern).Name[0]) ? "an" : "a")} {Lanterns.Get(k.Lantern).Name}" : "")}"; if (lit) ui.Portrait(R(664, 757, 28, 28), KithModels.LanternModel(k.Lantern), false, 41, A); ui.TextFit(met, P(lit ? 696 : 668, 763), 15, lit ? 780 : 808, Ui.Dim, A);
        if (ui.Button(R(668, 794, 262, 44), pick == 0 ? "Walking with you" : "Walk with me", pick > 0, Ui.Gold, 18, false, "", "", A)) { g.SetCompanion(pick); pick = 0; } if (ui.Button(R(941, 794, 262, 44), "Rename", !naming, Ui.Blue, 18, false, "", "", A)) { naming = focus = true; name = k.Nickname; }
        if (ui.Button(R(1214, 794, 262, 44), g.Wilds.Hub ? "Send to the den" : "Den: in any city", g.Wilds.Hub && g.Save.Team.Count > 1 && g.Save.Team.Where((_, i) => i != pick).Any(q => q.Hp > 0), Ui.Violet, 18, false, "", "", A)) { g.Save.Team.RemoveAt(pick); KithFactory.Heal(k); g.Save.Den.Add(k); pick = 0; g.RefreshCompanion(); }
    }
    void Teach(Kith k, List<string> can)
    {
        string old = slot < k.Moves.Count ? GameData.GetMove(k.Moves[slot]).Name : ""; ui.TextFit(old == "" ? "Which move should it learn?" : $"What should take the place of {old}?", P(668, 366), 18, 808, Ui.Gold, A); int pages = (can.Count + 3) / 4; movePage = Math.Clamp(movePage, 0, Math.Max(0, pages - 1));
        for (int i = 0; i < 4 && movePage * 4 + i < can.Count; i++) { string key = can[movePage * 4 + i]; var b = R(668 + i % 2 * 410, 396 + i / 2 * 160, 398, 152); ui.Solid(b, $"teach {i + 1}"); ui.MoveCard(b, GameData.GetMove(key), "", A, true, ui.Hover(b), true); if (ui.Press(b)) { if (slot < k.Moves.Count) { k.Spent.Remove(k.Moves[slot]); k.Moves[slot] = key; } else k.Moves.Add(key); Settle(); g.Touch(); g.Host.Play(Sfx.LevelUp); return; } }
        Pager(ref movePage, pages, 668, 730); if (ui.Button(R(1214, 730, 262, 40), old == "" ? "Not now" : $"Keep {old}", true, Ui.Red, 17, false, "", "", A)) Settle();
    }

    // --- Den ---
    static readonly string[] Orders = ["Newest first", "Highest level", "By name", "By kind"]; readonly List<int> sorted = new(); (int, int, Guid) sortKey;
    void Den()
    {
        var den = g.Save.Den; bool open = g.Wilds.Hub; Title($"Den, {den.Count} kith", den.Count > 0 && !open ? "Your den opens by the aetheryte of any city. You can look in from here." : den.Count == 0 ? "The den is quiet. When your team is full, new friends wait here." : g.Save.Team.Count < BattleRules.MaxTeam ? "Click a kith to bring it along." : "Your team is full. Send someone here from the Team page to make room."); if (den.Count == 0) return;
        if (ui.Button(R(1256, 9, 220, 36), Orders[order], true, Ui.Gold, 17, false, "", "", A)) order = (order + 1) % Orders.Length; ui.Text("Order", P(1244, 17), 17, Ui.Cream, A, 1); var key = (den.Count, order, den[^1].Id); if (key != sortKey || sorted.Count != den.Count) { sortKey = key; sorted.Clear(); var all = Enumerable.Range(0, den.Count); sorted.AddRange(order switch { 1 => all.OrderByDescending(i => den[i].Level), 2 => all.OrderBy(i => KithFactory.DisplayName(den[i]), StringComparer.OrdinalIgnoreCase), 3 => all.OrderBy(i => den[i].Species).ThenByDescending(i => den[i].Level), _ => all.Reverse() }); }
        const int N = 24; int pages = (den.Count + N - 1) / N; denPage = Math.Clamp(denPage, 0, pages - 1); for (int i = 0; i < N && denPage * N + i < den.Count; i++) { int j = sorted[denPage * N + i]; var k = den[j]; if (Card(k, R(264 + i % 4 * 306, 90 + i / 4 * 114, 294, 106), false, 60 + i, $"den {i + 1}", 17, true)) { if (!open) g.Toast("You can fetch it in any city, by the aetheryte."); else if (g.Save.Team.Count < BattleRules.MaxTeam) { g.Save.Team.Add(k); den.RemoveAt(j); g.Touch(); g.Host.Play(Sfx.Bond); } else g.Toast("Your team is full. Send someone to the den first."); return; } } Pager(ref denPage, pages, 694, 790);
    }

    // --- Field book ---
    void Book()
    {
        int total = GameData.AllSpecies.Count; Title("Field book", $"{g.Save.Befriended.Count} befriended and {g.Save.Seen.Count} seen, of {total}"); float s = ui.S; int pages = (total + 11) / 12; bookPage = Math.Clamp(bookPage, 0, pages - 1); bookPick = Math.Clamp(bookPick, 1, total);
        for (int i = 0; i < 12; i++) { int no = bookPage * 12 + i + 1; if (no > total) break; var b = R(264 + i % 4 * 180, 90 + i / 4 * 230, 170, 220); bool seen = g.Save.Seen.Contains(no), have = g.Save.Befriended.Contains(no); ui.Solid(b, $"species {no}"); bool h = ui.Hover(b); if (have || h || bookPick == no) ui.Tile(b, A, h, bookPick == no); else ui.Well(b, A * .8f); ui.Portrait(new Box(b.X, b.Y + 14 * s, b.W, 150 * s), no, false, 90 + i, A, !seen, h); ui.TextFit(seen ? GameData.GetSpecies(no).Name : "???", new(b.Mid.X, b.Y + 170 * s), 17, 150, have ? Ui.Cream : Ui.Dim, A, .5f); ui.Text(have ? "Befriended" : seen ? "Seen" : "Not met", new(b.Mid.X, b.Y + 193 * s), 14, have ? Ui.Gold : Ui.Dim, A, .5f); ui.Text($"{no:00}", new(b.X + 10 * s, b.Y + 8 * s), 15, Ui.Dim, A); if (ui.Press(b)) { bookPick = no; g.Host.Play(Sfx.Click); } } Pager(ref bookPage, pages, 444, 790);
        var sp = GameData.GetSpecies(bookPick); bool know = g.Save.Seen.Contains(bookPick), own = g.Save.Befriended.Contains(bookPick); var pic = R(1004, 64, 472, 260); ui.Well(pic, A); g.Stage.Portrait(ui.D, pic, bookPick, (float)g.Clock * .5f, false, 110, A, !know); ui.TextFit(know ? sp.Name : "Not yet met", P(1004, 334), 30, 472, Ui.Cream, A); if (!know) { ui.Para("Somewhere out there, on some road, at some hour.", P(1004, 380), 18, 472 * s, Ui.Dim, A); return; }
        ui.Element(sp.Primary, P(1016, 390), 12, A); if (sp.Secondary != Element.None) ui.Element(sp.Secondary, P(1044, 390), 12, A); ui.Text($"{Ui.Elements(sp)}, {sp.Rarity.ToString().ToLowerInvariant()}", P(sp.Secondary == Element.None ? 1036 : 1064, 380), 17, Ui.Gold, A); float y = 412; if (own) y = (ui.Para(sp.Lore, P(1004, y), 17, 472 * s, Ui.Cream, A, 4) - ui.Origin.Y) / s - oy + 8; if (sp.EvolvesTo != 0) { ui.Text($"Grows into a new form at level {sp.EvolveLevel}", P(1004, y), 16, Ui.Blue, A); y += 26; }
        void Fact(string t, string v, uint c) { ui.Text(t, P(1004, y), 16, Ui.Dim, A); ui.TextFit(v, P(1104, y), 16, 372, c, A); y += 25; } var (ease, ec) = Ease(sp.CatchRate); Fact("Winning over", ease, ec); Fact("Growing up", sp.Growth switch { Growth.Fast => "Fast all the way", Growth.Steady => "Steady", Growth.Late => "Quick when young, slower later", _ => "Slow, and worth it" }, Ui.Cream); y += 4;
        void Foes(string t, Func<float, bool> f) { ui.Text(t, P(1004, y), 16, Ui.Dim, A); int n = 0; for (int e = 1; e <= 12; e++) if (f(GameData.Multiplier((Element)e, sp))) { float x = 1104 + n % 3 * 124; ui.Element((Element)e, P(x + 10, y + 10), 10, A); ui.Text($"{(Element)e}", P(x + 26, y), 16, Ui.Cream, A); if (++n % 3 == 0) y += 26; } if (n == 0) ui.Text("Nothing", P(1104, y), 16, Ui.Cream, A); if (n % 3 != 0 || n == 0) y += 26; y += 4; } Foes("Weak to", m => m > 1.1f); Foes("Resists", m => m < .9f);
        if (sp.Rarity == Rarity.Mythic) { ui.TextFit($"Walks only at night, where kith reach level {Spawner.MythicFrom} or more", P(1004, y), 16, 472, Ui.Cream, A); return; }
        var home = Homes(sp); if (home.Count == 0) { ui.Text("Nobody has written down where it lives", P(1004, y), 16, Ui.Dim, A); return; } ui.Text("Where it lives", P(1004, y), 16, Ui.Dim, A); ui.Text("Day", P(1420, y), 15, Ui.Dim, A, 1); ui.Text("Night", P(1476, y), 15, Ui.Dim, A, 1);
        // Lowest level first, since that is where you can go soonest; the best odds of all get a flame.
        int best = 0; foreach (var o in home) best = Math.Max(best, Math.Max(o.Day, o.Night)); int fits = Math.Max(1, (int)((840 - y - 24) / 24)); if (home.Count > fits) fits--; int shown = Math.Min(fits, home.Count), top = home.FindIndex(o => Math.Max(o.Day, o.Night) == best);
        for (int i = 0; i < shown; i++) { int at = i == shown - 1 && top >= shown ? top : i; var (z, day, night) = home[at]; y += 24; ui.Row(R(1000, y - 2, 480, 24), i, A); bool most = Math.Max(day, night) == best; string lv = $"Lv. {z.MinLevel}-{z.MaxLevel}"; ui.Text(lv, P(1370, y), 15, Ui.Gold, A, 1); if (most) Lamp(P(1011, y + 10), Ui.Gold, false); ui.TextFit(z.Name, P(1024, y), 16, 346 - ui.Measure(lv, 15).X / s - 10, most ? Ui.Gold : Ui.Cream, A); Share(P(1420, y), day); Share(P(1476, y), night); }
        if (home.Count > shown) ui.Text($"and {home.Count - shown} more. A flame marks the best odds.", P(1024, y + 24), 15, Ui.Dim, A);
    }
    /// <summary>How common something is among ordinary kith, as a percentage in a colour that says it at a glance. The rare find comes and goes by itself, so it has no share.</summary>
    void Share(Vector2 at, int percent) => ui.Text(percent == 0 ? "-" : percent < 4 ? "rare" : $"{percent}%", at, 15, percent >= 20 ? Ui.Green : percent >= 8 ? Ui.Cream : percent > 0 ? Ui.Amber : Ui.Dim, A, 1);
    static int ShareOf(ZoneInfo z, int species, bool night) { int n = 0; foreach (var e in Spawner.Table(z, night)) if (e.Species == species) n += e.Percent; return n; }
    /// <summary>How hard a species is to win over with a lantern, in words.</summary>
    static (string, uint) Ease(int rate) => rate >= 200 ? ("Very easy", Ui.Green) : rate >= 140 ? ("Easy", Ui.Green) : rate >= 90 ? ("Takes a few tries", Ui.Cream) : rate >= 60 ? ("Tricky", Ui.Amber) : rate >= 20 ? ("Hard", Ui.Amber) : ("Hardly ever stays", Ui.Red);
    (int No, List<(ZoneInfo Z, int Day, int Night)> L) homes = (0, new());
    List<(ZoneInfo Z, int Day, int Night)> Homes(Species sp) { if (homes.No != sp.No) homes = (sp.No, Zones.WhereFound(sp).Where(z => z.Name != "").OrderBy(z => z.MinLevel).ThenBy(z => z.MaxLevel).Select(z => (z, ShareOf(z, sp.No, false), ShareOf(z, sp.No, true))).ToList()); return homes.L; }

    // --- Where to go ---
    static readonly string[] Lands = ["A Realm Reborn", "Heavensward", "Stormblood", "Shadowbringers", "Endwalker", "Dawntrail"];
    static readonly List<ZoneInfo>[] ByLand = Enumerable.Range(0, 6).Select(l => Zones.All.Where(z => z.Name != "" && Math.Clamp(z.MinLevel / 10 - 4, 0, 5) == l).OrderBy(z => z.MinLevel).ThenBy(z => z.MaxLevel).ToList()).ToArray();
    void Map()
    {
        int lv = Roads.TeamLevel(g.Save); Title("Where to go", $"Levels follow FFXIV's own zones. Your team fights at about level {lv}, so the green roads suit it best. Click one to see who lives there."); float s = ui.S, w = 294, rows = ByLand[0].Count + .7f; for (int c = 1; c < 6; c += 2) rows = MathF.Max(rows, ByLand[c].Count + ByLand[Math.Min(5, c + 1)].Count + 1.7f); float row = MathF.Min(42, 722f / rows); ZoneInfo? point = null;
        for (int l = 0; l < 6; l++)
        {
            int col = l switch { 0 => 0, 1 or 2 => 1, 3 or 4 => 2, _ => 3 }; float x = 264 + col * 306, y = 114; if (l is 2 or 4) y += (ByLand[l - 1].Count + 1) * row; ui.Text(Lands[l], P(x, y + 2), 17, Ui.Gold, A); y += row * .7f;
            int line = 0; foreach (var z in ByLand[l])
            {
                int fit = Roads.Fit(z, lv); bool here = z.Territory == g.Host.Territory; uint c = fit == 0 ? Ui.Green : fit == 1 ? Ui.Amber : fit < 0 ? Ui.Cream : Ui.Dim; var b = R(x, y, w, row - 4); ui.Solid(b, $"road {z.Territory}"); bool over = ui.Hover(b), sel = roadPick == z.Territory; if (over) point = z; if (ui.Press(b)) { roadPick = z.Territory; g.Host.Play(Sfx.Click); } if (over || sel || here) ui.Tile(b, A, over || here && !sel, sel, fit == 0 ? Ui.Green : 0); else if (fit == 0) ui.Grad(b, Ui.Mix(Theme.TileTop, Ui.Green, .2f), Ui.Mix(Theme.TileLow, Ui.Green, .14f), A * .8f, Theme.RoundSmall); else ui.Row(b, line, A); line++; float al = A * (fit == 2 ? .8f : 1), ty = b.Mid.Y - 9 * s; string range = $"{z.MinLevel}-{z.MaxLevel}"; float rw = ui.Measure(range, 16).X; ui.Text(range, new(b.Max.X - 10 * s, ty), 16, c, al, 1); var el = Zones.ElderIn(z.Territory); float room = w - 26 - rw / s; if (el is not null) { bool won = g.Save.HasSigil(el.Index); Lamp(new(b.X + 15 * s, b.Mid.Y), won ? Ui.Dim : Ui.Gold, won); } ui.TextFit(z.Name, new(b.X + (el is null ? 10 : 28) * s, ty), 16, room - (el is null ? 0 : 18), c, al); y += row;
            }
        }
        // What the colours mean, in one line
        float kx = 264; void Row(uint c, string t, bool lamp = false) { var q = P(kx, 86); if (lamp) Lamp(q + new Vector2(8, 9) * s, c, false); else ui.Rect(new Box(q.X, q.Y + 3 * s, 12 * s, 12 * s), c, A, Theme.RoundTiny); ui.Text(t, q + new Vector2(18 * s, 0), 15, Ui.Cream, A); kx += 18 + ui.Measure(t, 15).X / s + 24; } Row(Ui.Green, "Good for your team now"); Row(Ui.Amber, "A little strong"); Row(Ui.Dim, "Far too strong yet"); Row(Ui.Cream, "Easy, but good for new friends"); Row(Ui.Gold, "An Elder waits here", true);
        // Who lives on the road you point at, or where you are, or the best one now
        if (roadPick == 0) roadPick = (g.Zone is { Name.Length: > 0 } now ? now : Roads.Best(lv))?.Territory ?? 0; var show = point ?? Zones.All.FirstOrDefault(z => z.Territory == roadPick); float top = 114 + (ByLand[5].Count + 1.05f) * row; var k = R(1182, top, 294, 838 - top); if (show is null) return; if (folk.Zone != show.Territory) folk = (show.Territory, Spawner.Table(show, false).Concat(Spawner.Table(show, true)).GroupBy(e => e.Species).Select(q => (q.Key, ShareOf(show, q.Key, false), ShareOf(show, q.Key, true))).OrderByDescending(q => q.Item2 + q.Item3).ToList());
        ui.Well(k, A); float ky = k.Y + 9 * s, inner = k.W - 24 * s; ui.TextFit(show.Name, new(k.X + 12 * s, ky), 17, 270, Ui.Gold, A); ky += 22 * s; ui.Text($"Level {show.MinLevel}-{show.MaxLevel}", new(k.X + 12 * s, ky), 15, Ui.Cream, A); ui.Text("Day", new(k.Max.X - 66 * s, ky), 15, Ui.Dim, A, 1); ui.Text("Night", new(k.Max.X - 12 * s, ky), 15, Ui.Dim, A, 1); ky += 21 * s;
        ElderInfo? next = null; foreach (var e in Zones.Elders) if (!g.Save.HasSigil(e.Index)) { next = e; break; } float foot = next is null ? 0 : 66 * s, step = MathF.Min(24 * s, (k.Max.Y - foot - 6 * s - ky) / Math.Max(1, folk.L.Count)), size = MathF.Min(15, step / s * .86f); int fits = size >= 14 ? folk.L.Count : (int)((k.Max.Y - foot - 6 * s - ky) / (17 * s)); if (size < 14) { size = 14; step = 17 * s; }
        for (int i = 0; i < folk.L.Count && i < fits; i++) { var (no, day, night) = folk.L[i]; ui.Row(new Box(k.X + 6 * s, ky - 1 * s, k.W - 12 * s, step), i, A); bool met = g.Save.Seen.Contains(no); var q = GameData.GetSpecies(no); if (met) ui.Element(q.Primary, new(k.X + 20 * s, ky + size * .6f * s), 7, A); ui.TextFit(met ? q.Name : "???", new(k.X + 34 * s, ky), size, 150, g.Save.Befriended.Contains(no) ? Ui.Gold : met ? Ui.Cream : Ui.Dim, A); Share(new(k.Max.X - 66 * s, ky), day); Share(new(k.Max.X - 12 * s, ky), night); ky += step; }
        if (next is null) return; ky = k.Max.Y - foot; ui.Line(k.X + 12 * s, k.X + 12 * s + inner, ky, Theme.Rule, A * .5f); ui.TextFit($"Next Elder: {next.Name}, level {next.Level}", new(k.X + 12 * s, ky + 7 * s), 15, 270, Ui.Gold, A); ui.TextFit($"In {next.ZoneName}", new(k.X + 12 * s, ky + 27 * s), 15, 270, Ui.Cream, A); var prize = Shop.SigilPrize(new SaveData { Sigils = g.Save.Sigils | 1 << next.Index }, next.Level); ui.TextFit($"Gives {prize.Count} {Lanterns.Get(prize.Lantern).Name}{(prize.Count > 1 ? "s" : "")}, {prize.Glimmer} glimmer", new(k.X + 12 * s, ky + 46 * s), 14, 270, Ui.Dim, A);
    }
    uint roadPick; (uint Zone, List<(int No, int Day, int Night)> L) folk = (0, new());
    void Lamp(Vector2 c, uint col, bool spent) { float r = 6 * ui.S; if (spent) ui.D.AddCircle(c, r * .8f, Ui.C(col, A), 14, 1.5f * ui.S); else { ui.D.AddCircleFilled(c + new Vector2(0, r * .3f), r * .75f, Ui.C(col, A), 14); ui.D.AddTriangleFilled(c + new Vector2(-r * .7f, r * .1f), c + new Vector2(0, -r * 1.2f), c + new Vector2(r * .7f, r * .1f), Ui.C(col, A)); } }

    // --- Other Keepers ---
    /// <summary>A box to type in. True when Enter is pressed.</summary>
    bool Input(string id, Box b, ref string v, int max, bool secret = false, bool grab = false)
    {
        ui.Solid(b, id); ui.Well(b, A, Theme.RoundSmall); if (ui.Hover(b)) ui.Lit(b, A * .6f); ImGui.SetCursorScreenPos(new(b.X + 8 * ui.S, b.Y + 6 * ui.S)); using (g.Host.Font(Letter.Text, 17 * ui.S)) { ImGui.SetWindowFontScale(MathF.Max(.5f, 19 * ui.S * ui.FitOf(Letter.Text, 17 * ui.S) / ImGui.GetFontSize())); ImGui.SetNextItemWidth(b.W - 16 * ui.S); ImGui.PushStyleColor(ImGuiCol.FrameBg, 0u); ImGui.PushStyleColor(ImGuiCol.Text, Ui.C(Ui.Cream, A)); if (grab) ImGui.SetKeyboardFocusHere(); ImGui.InputText(id, ref v, max, secret ? ImGuiInputTextFlags.Password : ImGuiInputTextFlags.None); bool done = ImGui.IsItemDeactivated() && (ImGui.IsKeyPressed(ImGuiKey.Enter) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter)); ImGui.PopStyleColor(2); ImGui.SetWindowFontScale(1); return done; }
    }
    void Keepers()
    {
        Head(); var n = g.Net; float s = ui.S; ui.TextFit(n.State switch { NetState.Online => $"In the shared world with {Math.Max(0, n.PlayerCount - 1)} other Keeper{(n.PlayerCount == 2 ? "" : "s")}", NetState.Connecting => "Looking for the shared world...", _ => "You are travelling alone" }, P(264, 12), 26, 700, n.State == NetState.Online ? Ui.Green : Ui.Gold, A); if (n.State == NetState.Offline && n.LastError != "") ui.TextFit(n.LastError, P(264, 62), 17, 700, Ui.Red, A); ui.Text("Keepers in this zone", P(264, 92), 18, Ui.Cream, A); int i = 0;
        foreach (var p in n.Nearby.Values.OrderByDescending(p => p.Id == Greeting).ThenBy(p => p.Name).Take(7))
        {
            float y = 122 + i * 94; var b = R(264, y, 704, 86); ui.Tile(b, A, false, false, p.Id == Greeting ? Theme.Mine : 0); if (p.CompanionSpecies > 0) ui.Portrait(new Box(b.X + 5 * s, b.Y + 5 * s, 76 * s, 76 * s), p.CompanionSpecies, p.CompanionPrismatic, 130 + i, A); ui.TextFit(p.Name, P(354, y + 9), 20, 358, Ui.Cream, A); ui.TextFit($"{p.HomeWorld}{(p.Busy ? ", busy just now" : "")}", P(354, y + 35), 15, 358, p.Busy ? Ui.Amber : Ui.Dim, A); if (p.CompanionSpecies > 0) ui.TextFit($"With {(p.CompanionName == "" ? GameData.GetSpecies(p.CompanionSpecies).Name : p.CompanionName)}, Lv. {p.CompanionLevel}", P(354, y + 56), 15, 358, Ui.Cream, A);
            if (ui.Button(R(728, y + 20, 108, 46), "Duel", !p.Busy && g.Save.Team.Count > 0, Ui.Red, 18, false, "", "", A)) { n.Invite(p.Id, InviteKind.Duel); Open = false; } if (ui.Button(R(846, y + 20, 108, 46), "Trade", !p.Busy, Ui.Blue, 18, false, "", "", A)) { n.Invite(p.Id, InviteKind.Trade); Open = false; } i++;
        }
        if (n.Nearby.Count > 7) ui.Text($"and {n.Nearby.Count - 7} more. Walk up to someone and press F to greet them.", P(264, 790), 16, Ui.Dim, A); if (i == 0) ui.Para(n.State == NetState.Online ? "Nobody else in this zone just now. Anyone who has Kithlight switched on and joins the same world will appear here, and beside you in the field." : "Join a shared world to meet other players who have Kithlight switched on. You'll see their companions beside them in FFXIV, and you can duel and trade.", P(264, 128), 18, 680 * s, Ui.Cream, A);
        ui.Tile(R(992, 66, 484, 378), A); ui.Text("Join a world", P(1012, 72), 20, Ui.Gold, A); var c = g.Cfg; ui.Text("Address", P(1012, 98), 16, Ui.Cream, A); var host = c.Host; Input("##host", R(1012, 120, 316, 38), ref host, 128); c.Host = host; ui.Text("Port", P(1342, 98), 16, Ui.Cream, A); Input("##port", R(1342, 120, 112, 38), ref port, 5); if (int.TryParse(port, out int pv) && pv is > 0 and < 65536) c.Port = pv; ui.Text("Password, if it has one", P(1012, 164), 16, Ui.Cream, A); var pw = c.Password; Input("##pw", R(1012, 186, 442, 38), ref pw, 64, true); c.Password = pw; Tick(R(1012, 232, 442, 36), "Join by itself when Kithlight starts", c.AutoJoin, v => c.AutoJoin = v);
        bool off = n.State == NetState.Offline; if (ui.Button(R(1012, 276, 442, 46), off ? "Join" : n.State == NetState.Connecting ? "Stop looking" : "Leave the shared world", !off || c.Host.Trim() != "", off ? Ui.Green : Ui.Red, 18, false, "", "", A)) { if (off) { g.SaveSettings(); g.Join(c.Host, c.Port, c.Password); } else { c.AutoJoin = false; g.StopHosting(); n.Disconnect(); g.SaveSettings(); } } ui.Para("The host sees your character name, home world and zone, the kith walking with you, and any you duel or trade with. Never your position or account.", P(1012, 336), 15, 442 * s, Ui.Dim, A, 4);
        ui.Tile(R(992, 460, 484, 372), A); ui.Text("Host a world", P(1012, 474), 22, Ui.Gold, A); ui.Text("Port", P(1012, 510), 16, Ui.Cream, A); Input("##hport", R(1012, 534, 130, 40), ref hostPort, 5); if (int.TryParse(hostPort, out int hv) && hv is > 0 and < 65536) c.HostPort = hv; ui.Text("Password", P(1156, 510), 16, Ui.Cream, A); var hp = c.HostPassword; Input("##hpw", R(1156, 534, 298, 40), ref hp, 64, true); c.HostPassword = hp;
        if (ui.Button(R(1012, 594, 442, 46), g.Hosting is null ? "Open my world" : "Close my world", true, g.Hosting is null ? Ui.Green : Ui.Red, 18, false, "", "", A)) { if (g.Hosting is null) { g.SaveSettings(); g.StartHosting(); } else { g.StopHosting(); n.Disconnect(); } } ui.Para("Runs while you play. Friends outside your home need your address, and this port forwarded on your router.", P(1012, 656), 15, 442 * s, Ui.Dim, A, 5);
    }

    // --- Items, shop and sigils ---
    /// <summary>Buy 1, 10, or as many as there is room and glimmer for. Returns how many were asked for.</summary>
    int Buying(Box b, string name, int price, int have)
    {
        float s = ui.S, w = (b.W - 12 * s) / 3; int room = Shop.MaxStack - have, most = Math.Min(room, g.Save.Glimmer / Math.Max(1, price)), got = 0; if (room <= 0) { ui.Text("You can't carry more", new(b.Mid.X, b.Y + 7 * s), 15, Ui.Dim, A, .5f); return 0; }
        for (int i = 0; i < 3; i++) { int n = i == 0 ? 1 : i == 1 ? 10 : Math.Max(1, most); var q = new Box(b.X + i * (w + 6 * s), b.Y, w, b.H); ui.D.PushClipRect(q.Min, q.Max, true); if (ui.Button(q, i == 2 ? $"Max {most}" : $"Buy {n}", most >= n, Ui.Gold, 15, false, "", "", A)) got = n; ui.D.PopClipRect(); ui.Trace?.Items.Add(("note", $"buy {name} {i}", q, ui.Layer, 0, A)); } return got;
    }
    void Store()
    {
        bool at = g.Wilds.Hub; float s = ui.S; Title(at ? "Shop" : "What you carry", at ? g.Save.Team.Any(k => k.Hp < KithFactory.MaxHp(k) || k.Status != Status.None) ? "Your team could use a rest first. Close this and rest at the aetheryte. It is free." : "Throw a lantern to invite a wild kith along. Each one can be thrown once." : "Glimmer comes from battles, rivals and the bright shards lying in the fields.");
        string purse = $"{g.Save.Glimmer:N0} glimmer"; float gw = ui.Measure(purse, 22).X; var gem = new Vector2(P(1476, 0).X - gw - 18 * s, P(0, 27).Y); ui.Text(purse, P(1476, 15), 22, Ui.Gold, A, 1); foreach (float d in new[] { -1f, 1f }) if (d < 0) ui.D.AddTriangleFilled(gem + new Vector2(0, -11 * s), gem + new Vector2(8 * s, 0), gem + new Vector2(-8 * s, 0), Ui.C(Theme.NameRare, A)); else ui.D.AddTriangleFilled(gem + new Vector2(-8 * s, 0), gem + new Vector2(8 * s, 0), gem + new Vector2(0, 11 * s), Ui.C(Theme.GemLow, A));
        var shelf = at ? Lanterns.All : g.Carried; if (!at) Cities((shelf.Count + 2) / 3);
        for (int i = 0; i < shelf.Count; i++)
        {
            var l = shelf[i]; int have = g.Save.Items.GetValueOrDefault(l.Key); bool sold = Shop.Sells(g.Save, l), shut = l.Price > 0 && !sold; var b = R(264 + i % 3 * 408, 88 + i / 3 * 138, 396, 130); float ma = A * (shut && have == 0 ? .62f : 1); ui.Tile(b, A, false, false, have > 0 ? Theme.Calm(l.Colour, .3f) : 0, .1f); var pic = new Box(b.X + 8 * s, b.Y + 14 * s, 92 * s, 100 * s); ui.D.AddCircleFilled(pic.Mid, 42 * s, Ui.C(l.Colour, ma * .16f), 28); ui.Portrait(pic, KithModels.LanternModel(l.Key), false, 150 + KithModels.LanternModel(l.Key) - KithModels.Lantern, ma);
            float x = b.X + 108 * s, w = b.Max.X - x - 12 * s; string count = $"You have {have}"; ui.TextFit(l.Name, new(x, b.Y + 9 * s), 18, w / s - ui.Measure(count, 15).X / s - 10, Ui.Cream, ma); ui.Text(count, new(b.Max.X - 12 * s, b.Y + 11 * s), 15, have > 0 ? Ui.Gold : Ui.Dim, ma, 1); ui.Para(l.Description, new(x, b.Y + 35 * s), 14, w, Ui.Dim, ma, 2, 0, 1.18f); string price = l.Price <= 0 ? "Shops never sell it" : $"{l.Price} glimmer each"; if (at) ui.TextFit(price, new(x, b.Y + 70 * s), 15, w / s, l.Price <= 0 ? Ui.Dim : g.Save.Glimmer < l.Price ? Ui.Red : Ui.Gold, ma);
            var row = new Box(x, b.Max.Y - 38 * s, w, 30 * s); if (!at) { } else if (shut) ui.TextFit($"Sold once you have {l.Sigils} sigil{(l.Sigils == 1 ? "" : "s")}. You have {g.Save.SigilCount}.", new(x, row.Y + 7 * s), 15, w / s, Ui.Amber, A); else if (l.Price <= 0) { } else if (Buying(row, l.Key, l.Price, have) is > 0 and var n && Shop.Buy(g.Save, l, n)) { g.Host.Play(Sfx.Pickup); g.Touch(); }
        }
        for (int i = 0; i < Shop.Items.Count; i++)
        {
            var it = Shop.Items[i]; int have = g.Save.Items.GetValueOrDefault(it.Key); float cols = MathF.Max(3, Shop.Items.Count), cw = (1212 - (cols - 1) * 12) / cols; var b = R(264 + i * (cw + 12), 504, cw, 130); ui.Tile(b, A); ui.Portrait(new Box(b.X + 8 * s, b.Y + 18 * s, 92 * s, 92 * s), Hud.ItemModel(it.Key), false, 170 + i, A); float x = b.X + 108 * s, w = b.Max.X - x - 12 * s; string count = $"You have {have}"; ui.TextFit(it.Name, new(x, b.Y + 9 * s), 18, w / s - ui.Measure(count, 15).X / s - 10, Ui.Cream, A); ui.Text(count, new(b.Max.X - 12 * s, b.Y + 11 * s), 15, have > 0 ? Ui.Gold : Ui.Dim, A, 1); ui.Para(it.Description, new(x, b.Y + 35 * s), 14, w, Ui.Dim, A, at ? 2 : 3, 0, 1.18f); var row = new Box(x, b.Max.Y - 38 * s, w, 30 * s);
            if (at) { ui.TextFit($"{it.Price} glimmer{(it.Amount > 1 ? $" for {it.Amount}" : " each")}", new(x, b.Y + 70 * s), 15, w / s, g.Save.Glimmer < it.Price ? Ui.Red : Ui.Gold, A); int n = Buying(row, it.Key, it.Price, have); bool any = false; while (n-- > 0 && Shop.Buy(g.Save, it)) any = true; if (any) { g.Host.Play(Sfx.Pickup); g.Touch(); } }
            else if (it.Key == "tonic") ui.TextFit("Used in battle", new(x, row.Y + 7 * s), 15, w / s, Ui.Dim, A);
            else if (have > 0) { var k = Usable(it.Key); if (ui.Button(row, k is null ? "Nobody needs it now" : $"Use on {KithFactory.DisplayName(k)}", k is not null, Ui.Green, 15, false, "", "", A) && k is not null) { g.Save.Items[it.Key]--; if (it.Key == "starbell") k.Hp = KithFactory.MaxHp(k) / 2; else k.Hp = Math.Min(KithFactory.MaxHp(k), k.Hp + KithFactory.MaxHp(k) / 2); g.Toast($"{KithFactory.DisplayName(k)} feels better.", Ui.Green); g.Host.Play(Sfx.Rest); g.Touch(); } } else ui.TextFit("None left", new(x, row.Y + 7 * s), 15, w / s, Ui.Dim, A);
        }
        ui.Text("Sigils", P(264, 646), 20, Ui.Gold, A); ui.TextFit("Each one puts better lanterns in the shops. The story lets your kith grow.", P(344, 650), 15, 1130, Ui.Dim, A); bool next = true; foreach (var e in Zones.Elders) { bool won = g.Save.HasSigil(e.Index), now = !won && next; if (now) next = false; var c = P(338 + e.Index * 152, 710); ui.Element(GameData.GetSpecies(e.Species).Primary, c, 25, won ? A : A * .30f); if (now) ui.Soft(new Box(c.X - 27 * s, c.Y - 27 * s, 54 * s, 54 * s), 27, 0, 12, Ui.Gold, A * .55f); ui.TextFit(e.SigilName, c + new Vector2(0, 37 * s), 16, 146, won ? Ui.Gold : now ? Ui.Cream : Ui.Dim, A, .5f); ui.Text(won ? "Won" : $"Level {e.Level}", c + new Vector2(0, 59 * s), 15, won ? Ui.Green : now ? Ui.Cream : Ui.Dim, A, .5f); ui.Para(e.ZoneName, c + new Vector2(0, 81 * s), 14, 146 * s, Ui.Dim, A, 2, .5f, 1.2f); }
    }
    /// <summary>Away from a city, the rest of the shelf says where the shop is, and shows nothing you can't have here.</summary>
    void Cities(int rows)
    {
        if (rows >= 3) return; float s = ui.S; var b = R(264, 88 + rows * 138, 1212, (3 - rows) * 138 - 8); ui.Well(b, A * .7f); float y = b.Mid.Y - 47 * s; ui.TextFit(g.Resting ? "A checkpoint: rest here as often as you like" : "The shop and your den are in the cities", new(b.Mid.X, y), 21, 1160, Ui.Cream, A, .5f);
        ui.TextFit("By the aetheryte in Gridania, Limsa Lominsa or Ul'dah you can rest, buy lanterns and visit your den.", new(b.Mid.X, y + 36 * s), 17, 1160, Ui.Dim, A, .5f); ui.TextFit("Any other aetheryte is a checkpoint. Your team can rest there, and it remembers you.", new(b.Mid.X, y + 62 * s), 17, 1160, Ui.Dim, A, .5f);
    }
    Kith? Usable(string key) => key switch { "salve" => g.Save.Team.Where(k => k.Hp > 0 && k.Hp < KithFactory.MaxHp(k)).OrderBy(k => k.Hp / (float)KithFactory.MaxHp(k)).FirstOrDefault(), "tonic" => null, _ => g.Save.Team.FirstOrDefault(k => k.Hp <= 0) };

    // --- How battles work ---
    static readonly (string T, string[] Lines)[] Lessons =
    [
        ("Two at a time", ["Two kith a side. Tell both of yours what to do, then everyone acts, swiftest first.", "Swaps, items, lanterns and rests come before most moves.", "No lucky hits and no unlucky misses: what the screen shows is what happens."]),
        ("Stamina and resting", ["Moves cost stamina, the blue bar. A little comes back every turn, on the bench too, and resting gives much more.", "Short on it? The move still works, but what's missing comes out of Vigor, and your kith must rest next turn."]),
        ("Hold", ["Strong moves need time. Hold 2 means a wait of two turns after stepping in, and again after each use.", "The card counts down for you. Swapping out starts the wait again."]),
        ("Choosing a target", ["2x and 4x strike a weak spot, and 0.5x barely gets through. Each move shows this for both foes.", "Point at a move or a foe to see how much Vigor it would take. In duels you see only the strength. Wearing one foe out early is often better than hurting two."]),
        ("Lanterns", ["Throw one to invite a wild kith along. It is used up, and so is that kith's turn.", "Tire the kith out first. Little Vigor and bad conditions raise your chance a lot.", "Each kind has its moment, so read them in the shop."]),
        ("Now and then, a team-up", ["A few moves hit about half as hard again beside a kith of a certain element. The card lights up when that is so.", "It's a small bonus when it happens, and nothing to build every turn around."]),
    ];
    int lesson;
    void Battles()
    {
        float s = ui.S; if (ui.Button(R(264, 788, 320, 46), lesson == 0 ? "Next: conditions and stats" : "Back to the basics", true, Ui.Gold, 18, false, "", "", A)) lesson = 1 - lesson; if (ui.Button(R(1214, 788, 262, 46), "Got it", true, Ui.Green, 18, false, "", "", A)) { Close(); return; } if (lesson == 1) { Glossary(); return; } Title("How battles work", "Kith hide in thickets, the strange growth in the fields. Walk through one, and somebody may jump out at you."); for (int i = 0; i < Lessons.Length; i++)
        {
            var b = R(264 + i % 3 * 408, 92 + i / 3 * 338, 396, 328); ui.Tile(b, A); var top = new Box(b.X + 16 * s, b.Y + 46 * s, b.W - 32 * s, 62 * s); ui.Text(Lessons[i].T, new(b.X + 16 * s, b.Y + 12 * s), 20, Ui.Gold, A); ui.Well(top, A); Sketch(i, top); float y = top.Max.Y + 12 * s; foreach (var l in Lessons[i].Lines) { ui.D.AddCircleFilled(new(b.X + 21 * s, y + 9 * s), 3 * s, Ui.C(Ui.Gold, A), 10); y = ui.Para(l, new(b.X + 34 * s, y), 16.5f, b.W - 50 * s, Ui.Cream, A, 6, 0, 1.2f) + 7 * s; }
        }
    }
    static readonly Status[] Bad = [Status.Scorched, Status.Blighted, Status.Chilled, Status.Frozen, Status.Dazed, Status.Weary, Status.Rooted, Status.Fading, Status.Alone, Status.Unmoored], Kind = [Status.Mending, Status.Veiled, Status.Sheltered, Status.Eager];
    /// <summary>Every condition and stat, a line each.</summary>
    void Glossary()
    {
        float s = ui.S; Title("Conditions and stats", "In battle, point at a mark on a plate and it will tell you the same."); ui.Well(R(264, 92, 700, 684), A); ui.Well(R(976, 92, 500, 684), A); float y = 104; int line = 0;
        void Head(string t, float x) { ui.Text(t, P(x, y), 20, Ui.Gold, A); y += 32; } void Row(Status c) { ui.Row(R(270, y - 6, 688, 32), line++, A); ui.Chip(Ui.StatusName(c), P(280, y), Ui.StatusColor(c), A); ui.TextFit(Ui.StatusWord(c), P(386, y - 1), 16.5f, 564, Ui.Cream, A); y += 33; }
        Head("Conditions that hurt", 280); foreach (var c in Bad) Row(c); y += 8; Head("Conditions that help", 280); foreach (var c in Kind) Row(c); ui.Para($"A kith can carry {(BattleRules.MaxConditions == 2 ? "two" : $"{BattleRules.MaxConditions}")} at once, and one more pushes out the oldest. The number beside each is the turns it has left. All of them end with the battle.", P(280, y + 6), 15, 668 * s, Ui.Dim, A, 3, 0, 1.25f);
        y = 104; Head("Stats", 992); line = 0; foreach (var st in StatOrder) { ui.Row(R(982, y - 6, 488, 32), line++, A); ui.Text(st.ToString(), P(992, y), 16.5f, st == Stat.Stamina ? Ui.Blue : Ui.Gold, A); ui.TextFit(Ui.StatWord(st), P(1078, y), 16.5f, 386, Ui.Cream, A); y += 34; }
        y += 14; Head("Steps", 992); foreach (var l in new[] { "Some moves push a stat up or down in steps, shown as marks such as Might +2.", $"Each step is a quarter, up to {BattleRules.MaxStep} either way. Four steps up doubles a stat, and four down halves it.", "They stay with a kith when it swaps out, and end with the battle." }) y = (ui.Para(l, P(992, y), 16.5f, 468 * s, Ui.Cream, A, 4, 0, 1.25f) - ui.Origin.Y) / s - oy + 8;
        ui.Chip("Might +2", P(992, y + 4), Ui.Green, A); ui.Text($"{BattleEngine.Step(2) * 100:0}% of usual", P(1078, y + 3), 16, Ui.Dim, A); ui.Chip("Swift -4", P(1226, y + 4), Ui.Red, A); ui.Text($"{BattleEngine.Step(-4) * 100:0}% of usual", P(1312, y + 3), 16, Ui.Dim, A);
    }
    /// <summary>A small picture for each lesson, made of the same pieces the battle screen uses.</summary>
    void Sketch(int i, Box b)
    {
        float s = ui.S, x = b.X + 14 * s, w = b.W - 28 * s, m = b.Mid.Y; float t = (float)(g.Clock % 4) / 4; void Icon(int model, float px, int id, float r = 27) => ui.Portrait(new Box(px - r * s, m - r * s, 2 * r * s, 2 * r * s), model, false, id, A);
        switch (i)
        {
            case 0: Icon(1, x + 40 * s, 390); Icon(4, x + 100 * s, 391); ui.Text("and", new(b.Mid.X, m - 9 * s), 15, Ui.Dim, A, .5f); Icon(10, b.Max.X - 114 * s, 392); Icon(16, b.Max.X - 54 * s, 393); break;
            case 1: ui.Bar(new Box(x, m - 14 * s, w - 96 * s, 11 * s), .45f + .2f * MathF.Min(1, t * 1.6f), Theme.Stamina, A); ui.Text("Rest", new(b.Max.X - 14 * s, m - 19 * s), 16, Theme.Mine, A, 1); ui.Bar(new Box(x, m + 10 * s, w - 96 * s, 11 * s), .45f + .06f * MathF.Min(1, t * 1.6f), Theme.Stamina, A); ui.Text("Each turn", new(b.Max.X - 14 * s, m + 5 * s), 16, Ui.Dim, A, 1); break;
            case 2: for (int k = 0; k < 3; k++) { var c = new Box(x + k * (w + 8 * s) / 3, m - 16 * s, (w - 16 * s) / 3, 32 * s); ui.Tile(c, A, false, false, k == 2 ? Ui.Green : Ui.Amber); ui.Text(k == 0 ? "2 turns" : k == 1 ? "1 turn" : "Ready", new(c.Mid.X, c.Y + 8 * s), 15, k == 2 ? Ui.Green : Ui.Amber, A, .5f); } break;
            case 3: ui.Element(Element.Water, new(x + 14 * s, m), 14, A); ui.Text("on", new(x + 46 * s, m - 9 * s), 15, Ui.Dim, A, .5f); ui.Element(Element.Fire, new(x + 78 * s, m), 14, A); ui.Text("2x", new(x + 102 * s, m - 11 * s), 20, Ui.Green, A); ui.Bar(new Box(b.Max.X - 194 * s, m - 7 * s, 180 * s, 14 * s), .85f, Ui.Green, A, 0, .4f); break;
            case 5: { var c = new Box(b.Mid.X - 75 * s, m - 15 * s, 150 * s, 30 * s); ui.Rect(c, Ui.Gold, A * .2f, Theme.RoundSmall); ui.Element(Element.Storm, new(c.X + 17 * s, m), 10, A); ui.TextFit("Storm joins in", new(c.X + 33 * s, m - 8 * s), 15, 152, Ui.Gold, A); break; }
            default: for (int k = 0; k < 6; k++) Icon(KithModels.LanternModel(Lanterns.All[k].Key), x + (28 + k * 60) * s, 394 + k, 25); break;
        }
    }

    // --- Settings ---
    void Tick(Box b, string t, bool v, Action<bool> set) { ui.Solid(b, t); float s = ui.S; bool h = ui.Hover(b); var c = new Box(b.X, b.Y + 5 * s, 26 * s, 26 * s); ui.Well(c, A, Theme.RoundSmall); ui.D.AddRect(c.Min, c.Max, Ui.C(Theme.Rule, A * (h ? .9f : .5f)), Theme.RoundSmall * s, ImDrawFlags.None, MathF.Max(1, s)); if (h) ui.Lit(c, A * .6f); if (v) { ui.D.AddLine(c.Min + new Vector2(6, 13) * s, c.Min + new Vector2(11, 19) * s, Ui.C(Theme.Pale, A), 2.8f * s); ui.D.AddLine(c.Min + new Vector2(11, 19) * s, c.Min + new Vector2(20, 7) * s, Ui.C(Theme.Pale, A), 2.8f * s); } ui.TextFit(t, new(b.X + 38 * s, b.Y + 7 * s), 18, b.W / s - 40, h ? Ui.Gold : Ui.Cream, A); if (ui.Press(b)) { set(!v); g.Host.Play(Sfx.Click); g.SaveSettings(); } }
    int drag = -1; float held;
    /// <summary>A slider. With `late`, the new value only takes effect when you let go, so the slider doesn't move under your hand.</summary>
    void Slide(int id, float x, float y, string t, float v, float lo, float hi, Action<float> set, bool late = false)
    {
        float s = ui.S; ui.Text(t, P(x, y), 18, Ui.Cream, A); var bar = R(x + 220, y + 4, 480, 14); var grip = new Box(bar.X - 14 * s, bar.Y - 11 * s, bar.W + 28 * s, bar.H + 22 * s); ui.Solid(grip, t); if (ui.Press(grip)) { drag = id; held = v; } bool on = drag == id; if (on) { v = held = MathF.Round(Math.Clamp(lo + (ui.Mouse.X - bar.X) / bar.W * (hi - lo), lo, hi) * 100) / 100; if (!late) set(v); if (!ImGui.IsMouseDown(ImGuiMouseButton.Left)) { set(v); drag = -1; g.SaveSettings(); g.Host.Play(Sfx.Click); } }
        float f = (v - lo) / (hi - lo); ui.Bar(bar, f, Ui.Gold, A); Knob(new(bar.X + bar.W * f, bar.Mid.Y), 9.5f * s, on || ui.Hover(grip)); ui.Text($"{v * 100:0}%", P(x + 780, y), 18, Ui.Gold, A, 1); if (on && late) ui.Text("Let go to apply", P(x + 800, y), 16, Ui.Dim, A);
    }
    void Knob(Vector2 c, float r, bool lit) { var b = new Box(c.X - r, c.Y - r, 2 * r, 2 * r); ui.Soft(b with { Y = b.Y + 1.5f * ui.S }, 20, -2, 5, Theme.Night, A * .6f); ui.Grad(b, Theme.Cream, Theme.KeyTop, A, 20); if (lit) ui.Lit(b, A, Ui.Gold, 20); }
    static readonly (string K, string T)[] Keys = [("F", "Approach, talk and continue"), ("Tab", "Open or close the satchel"), ("Esc", "Go back"), ("1 to 4", "Choose a move"), ("5", "Rest"), ("6", "Lanterns"), ("7", "Swap kith"), ("8", "Items"), ("9", "Go back, or leave a battle")];
    void Options()
    {
        var c = g.Cfg; Title("Settings"); Slide(1, 264, 80, "Sound effects", c.SfxVolume, 0, 1, v => c.SfxVolume = v); Slide(2, 264, 130, "Music", c.MusicVolume, 0, 1, v => c.MusicVolume = v); Slide(3, 264, 180, "Interface size", Math.Clamp(c.UiScale, .8f, 1.3f), .8f, 1.3f, v => c.UiScale = v, true); Tick(R(264, 236, 530, 36), "Mute FFXIV's own music while playing", c.MuteGameMusic, v => c.MuteGameMusic = v); Tick(R(264, 276, 530, 36), "Hide FFXIV's hotbars and other interface while playing", c.HideHud, v => c.HideHud = v); Tick(R(264, 316, 530, 36), "Bold wild kith may run up and start a battle", c.BoldKith, v => c.BoldKith = v); Tick(R(264, 356, 530, 36), "Start Kithlight by itself when I log in", c.StartWithGame, v => c.StartWithGame = v); Tick(R(264, 396, 900, 36), "Kith in the world: walls and people hide them", c.InWorld, v => c.InWorld = v); Tick(R(1180, 396, 288, 36), "Travel on foot", c.OnFoot, v => c.OnFoot = v); double card = g.Host.CardTook; if (g.Host.Drawing != "") ui.TextFit(g.Host.Drawing + (card > 0 ? $". Graphics card: {card:0.0} ms" : ""), P(302, 431), 15, 740, Ui.Dim, A);
        ui.Text("Keys", P(264, 464), 22, Ui.Gold, A); for (int i = 0; i < Keys.Length; i++) { var p = P(264 + i / 3 * 404, 502 + i % 3 * 38); ui.Key(Keys[i].K, p, A); ui.TextFit(Keys[i].T, p + new Vector2(74 * ui.S, 3 * ui.S), 17, 320, Ui.Cream, A); } ui.Para("Walk and jump exactly as you do in FFXIV. If real combat, a duty or a cutscene begins, Kithlight steps aside and FFXIV's interface comes back.", P(264, 622), 17, 1200 * ui.S, Ui.Cream, A); ui.Text("Your travels so far", P(264, 700), 22, Ui.Gold, A); ui.TextFit($"{g.Save.BattlesWon:N0} battles won, {g.Save.RivalsBeaten:N0} rivals beaten, {g.Save.DuelsWon:N0} duels won", P(264, 736), 17, 1200, Ui.Cream, A);
    }

    static readonly string[] fine = ["Low", "Normal", "High"];
    /// <summary>How finely kith and the growth of thickets are drawn. Low also shows fewer kith at once.</summary>
    void HowFine() { ui.Text("Detail", P(1090, 458), 18, Ui.Cream, A); for (int i = 0; i < 3; i++) if (ui.Button(R(1180 + i * 98, 450, 92, 38), fine[i], true, Ui.Gold, 17, g.Cfg.Detail == i, "", "", A) && g.Cfg.Detail != i) { g.Cfg.Detail = i; g.SaveSettings(); g.Host.Play(Sfx.Click); } }
    static readonly string[] green = ["Off", "Short", "Normal", "Far"];
    /// <summary>Whether grass grows over FFXIV's own land, and how far it is seen.</summary>
    void HowGreen()
    {
        ui.Text("Meadow", P(830, 236), 18, Ui.Cream, A); int now = g.Cfg.Meadow ? g.Cfg.MeadowFar + 1 : 0; for (int i = 0; i < 4; i++) if (ui.Button(R(830 + i * 78, 266, 72, 38), green[i], true, Ui.Gold, 16, now == i, "", "", A) && now != i) { g.Cfg.Meadow = i > 0; if (i > 0) g.Cfg.MeadowFar = i - 1; g.SaveSettings(); g.Host.Play(Sfx.Click); }
        ui.Para(!g.Cfg.InWorld ? "Needs kith in the world, below." : "Grass over the land, as far as you can see. Far is thicker on the way there. Try short if the game slows down.", P(830, 314), 15, 306 * ui.S, !g.Cfg.InWorld && g.Cfg.Meadow ? Ui.Amber : Ui.Dim, A, 4);
    }
    static readonly string[] many = ["Few", "Normal", "Many"];
    /// <summary>How many wild kith are shown at once. Who is out there stays the same for everybody.</summary>
    void HowMany()
    {
        ui.Text("How many wild kith", P(1180, 236), 18, Ui.Cream, A); for (int i = 0; i < 3; i++) if (ui.Button(R(1180 + i * 98, 266, 92, 38), many[i], true, Ui.Gold, 17, g.Cfg.WildKith == i, "", "", A) && g.Cfg.WildKith != i) { g.Cfg.WildKith = i; g.SaveSettings(); g.Host.Play(Sfx.Click); }
        ui.Para(g.Life.Held ? "Drawn the simple way right now, so 14 at most." : "Who lives there stays the same for everybody. Try fewer if the game slows down.", P(1180, 314), 15, 288 * ui.S, g.Life.Held ? Ui.Amber : Ui.Dim, A, 4);
    }

    // --- Trading ---
    void Side(TradeState t, float x, string who, Kith? k, bool ready, int id)
    {
        float s = ui.S; var b = R(x, 148, 446, 446); ui.Well(b, A); if (ready) ui.Lit(b, A * .8f, Ui.Green); ui.Text(who, new(b.X + 16 * s, b.Y + 12 * s), 18, Ui.Cream, A); ui.Text(ready ? "Ready" : "Deciding", new(b.Max.X - 16 * s, b.Y + 13 * s), 17, ready ? Ui.Green : Ui.Dim, A, 1); if (k is null) { ui.Text("Nothing yet", new(b.Mid.X, b.Mid.Y - 10 * s), 20, Ui.Dim, A, .5f); return; }
        var sp = GameData.GetSpecies(k.Species); g.Stage.Portrait(ui.D, new Box(b.X + 40 * s, b.Y + 40 * s, 366 * s, 158 * s), k.Species, (float)g.Clock * .5f, k.Prismatic, id, A); ui.TextFit($"{(k.Prismatic ? "Prismatic " : "")}{KithFactory.DisplayName(k)}", new(b.Mid.X, b.Y + 202 * s), 23, 416, k.Prismatic ? Theme.NameRare : Ui.Cream, A, .5f); ui.TextFit($"{sp.Name}, level {k.Level}, {Ui.Elements(sp)}", new(b.Mid.X, b.Y + 233 * s), 17, 416, Ui.Gold, A, .5f); int gift = k.Talents.Sum(); ui.TextFit($"{GameData.TemperamentText(k.Temperament)}, {(gift >= 155 ? "remarkable" : gift >= 118 ? "good" : gift >= 80 ? "fair" : "modest")} natural talent", new(b.Mid.X, b.Y + 257 * s), 15, 416, Ui.Cream, A, .5f);
        for (int i = 0; i < k.Moves.Count && i < 4; i++) ui.MoveCard(new Box(b.X + (12 + i % 2 * 213) * s, b.Y + (284 + i / 2 * 79) * s, 209 * s, 75 * s), GameData.GetMove(k.Moves[i]), "", A);
    }
    readonly List<Kith> offers = new();
    void Trading()
    {
        var t = g.Trade!; float s = ui.S; ui.Panel(R(0, 96, 1500, 760), A, "trade", Theme.Mine); ui.TitleBar(R(0, 96, 1500, 760), A, 46); ui.TextFit($"Trading with {t.With.Name}", P(24, 104), 26, 900, Ui.Gold, A); Side(t, 556, "You give", t.Mine, t.IReady, 170); Side(t, 1030, "You receive", t.Theirs, t.TheyReady, 171); ui.Text("Choose a kith to offer", P(24, 150), 18, Ui.Cream, A); offers.Clear(); offers.AddRange(g.Save.Team); offers.AddRange(g.Save.Den); const int N = 10; int pages = Math.Max(1, (offers.Count + N - 1) / N); offerPage = Math.Clamp(offerPage, 0, pages - 1);
        for (int i = 0; i < N && offerPage * N + i < offers.Count; i++) { var k = offers[offerPage * N + i]; if (Card(k, R(24 + i % 2 * 258, 180 + i / 2 * 114, 250, 106), t.Mine?.Id == k.Id, 180 + i, $"offer {i + 1}", 17, true)) { g.Net.OfferTrade(k); g.Host.Play(Sfx.Click); } } Pager(ref offerPage, pages, 102, 790);
        bool both = t.Mine is not null && t.Theirs is not null; if (ui.Button(R(556, 612, 446, 56), !both ? "Waiting for both offers" : t.IReady ? "Wait, let me think" : "I'm happy with this trade", both, Ui.Green, 20, t.IReady, "", "", A)) g.Net.ConfirmTrade(!t.IReady); if (ui.Button(R(1030, 612, 446, 56), "End the trade", true, Ui.Red, 20, false, "Tab", "", A)) g.Net.CancelTrade(); ui.Para("The swap happens only when both of you are ready. If either side changes the offer, both have to agree again.", P(556, 690), 17, 900 * s, Ui.Cream, A);
    }
}
