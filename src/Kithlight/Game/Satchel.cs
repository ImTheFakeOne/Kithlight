using System.Numerics; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public enum Page { Team, Den, Book, Keepers, Shop, Settings, Trade, Roads }
/// <summary>The full-screen satchel: team, den, field book, roads, other Keepers, shop and settings.</summary>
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
    static readonly (Page P, string T)[] Nav = [(Page.Team, "Team"), (Page.Den, "Den"), (Page.Book, "Field book"), (Page.Roads, "Where to go"), (Page.Shop, "Items and shop"), (Page.Keepers, "Other Keepers"), (Page.Settings, "Settings")];
    public void Draw(Ui u, float a)
    {
        ui = u; A = a; if (a < .02f) return; float was = ui.Fit(1530, 890); try { Paint(); } finally { ui.S = was; }
    }
    void Paint()
    {
        var full = new Box(ui.Origin.X, ui.Origin.Y, ui.Screen.X, ui.Screen.Y); if (Open) ui.Solid(full, "curtain"); ui.Rect(full, 0x0A0D18, A * .84f); ox = (ui.Wide - 1500) / 2; oy = (ui.Tall - 856) / 2 + (1 - A) * 30;
        ui.Text("Satchel", P(0, -6), 42, Ui.Cream, A); ui.Text($"{g.Save.SigilCount} of 8 sigils", P(2, 46), 16, Ui.Gold, A); ui.Text($"Kith can reach level {g.Save.LevelCap}", P(2, 68), 16, Ui.Dim, A);
        if (Page == Page.Trade && g.Trade is not null) { Trading(); return; } if (Page == Page.Trade) Page = Page.Team;
        for (int i = 0; i < Nav.Length; i++) if (ui.Button(R(0, 104 + i * 56, 216, 48), Nav[i].T, true, Ui.Gold, 19, Page == Nav[i].P, "", "", A)) { Show(Nav[i].P); return; }
        if (ui.Button(R(0, 746, 216, 48), "Close", true, Ui.Green, 19, false, "Tab", "", A)) { Close(); return; } bool sure = g.Clock - leaving < 4; if (ui.Button(R(0, 808, 216, 48), sure ? "Press again to leave" : "Leave Kithlight", true, Ui.Red, 17, sure, "", "", A)) { if (sure) { leaving = -9; g.Leave(); return; } leaving = g.Clock; }
        ui.Panel(R(240, 0, 1260, 856), A, Ui.Gold, 14, "page"); switch (Page) { case Page.Team: Team(); break; case Page.Den: Den(); break; case Page.Book: Book(); break; case Page.Roads: Map(); break; case Page.Keepers: Keepers(); break; case Page.Shop: Store(); break; case Page.Settings: Options(); break; }
    }
    void Title(string t, string more = "") { ui.Text(t, P(264, 20), 26, Ui.Gold, A); if (more != "") ui.TextFit(more, P(264, 56), 17, 1100, Ui.Cream, A); }

    // --- Cards ---
    /// <summary>A kith on a card, all of which can be clicked. Resting kith show their elements in place of Vigor.</summary>
    bool Card(Kith k, Box b, bool sel, int id, string label, float size = 18, bool resting = false)
    {
        float s = ui.S; ui.Solid(b, label); bool h = ui.Hover(b); ui.Rect(b, sel ? Ui.Mix(Ui.Ink2, Ui.Gold, .26f) : h ? Ui.Mix(Ui.Ink2, Ui.Gold, .14f) : Ui.Ink2, A * .95f, 12); ui.Frame(b, k.Prismatic ? 0xFFE9A8 : Ui.Gold, A * (sel ? .95f : h ? .7f : .28f), 12); var pic = new Box(b.X + 6 * s, b.Y + 6 * s, b.H - 12 * s, b.H - 12 * s); ui.Portrait(pic, k.Species, k.Prismatic, id, A, false, h || sel);
        float x = pic.Max.X + 8 * s, mw = (b.Max.X - x) / s - 12, y = b.Mid.Y - 40 * s; ui.TextFit(KithFactory.DisplayName(k), new(x, y), size, mw, k.Hp <= 0 && !resting ? Ui.Red : Ui.Cream, A); ui.Text($"Lv. {k.Level}", new(x, y + 24 * s), 15, Ui.Gold, A); var sp = GameData.GetSpecies(k.Species);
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
    static readonly string[] StatNames = Enum.GetNames<Stat>();
    void Detail(Kith k)
    {
        float s = ui.S; var sp = GameData.GetSpecies(k.Species); var pic = R(668, 24, 380, 250); ui.Rect(pic, Ui.Ink2, A * .9f, 14); g.Stage.Portrait(ui.D, pic, k.Species, (float)g.Clock * .5f, k.Prismatic, 40, A); ui.Element(sp.Primary, new(pic.X + 24 * s, pic.Y + 24 * s), 14, A); if (sp.Secondary != Element.None) ui.Element(sp.Secondary, new(pic.X + 56 * s, pic.Y + 24 * s), 14, A); ui.Text(Ui.Elements(sp), new(pic.X + (sp.Secondary == Element.None ? 46 : 78) * s, pic.Y + 14 * s), 16, Ui.Cream, A); var (tn, tt) = GameData.GetTrait(sp); ui.Text(tn, P(668, 284), 18, Ui.Gold, A); ui.Para(tt, P(668, 308), 15, 380 * s, Ui.Cream, A, 3);
        if (naming) { bool done = Input("##name", R(1072, 26, 200, 40), ref name, 16, false, focus); focus = false; if (ui.Button(R(1280, 26, 92, 40), "Save", true, Ui.Green, 17, false, "", "", A) || done) { k.Nickname = KithFactory.CleanName(name); naming = false; g.Touch(); } else if (ui.Button(R(1380, 26, 96, 40), "Cancel", true, Ui.Red, 17, false, "", "", A)) naming = false; } else ui.TextFit(KithFactory.DisplayName(k), P(1072, 24), 32, 404, k.Prismatic ? 0xFFE9A8 : Ui.Cream, A);
        ui.TextFit($"{(k.Prismatic ? "Prismatic " : "")}{sp.Name}, level {k.Level}", P(1072, 70), 18, 404, Ui.Gold, A); ui.Text(GameData.TemperamentText(k.Temperament), P(1072, 95), 16, Ui.Cream, A); ui.Text("+ natural talent", P(1476, 95), 15, Ui.Green, A, 1);
        for (int i = 0; i < 5; i++) { int v = KithFactory.GetStat(k, (Stat)i); float y = 128 + i * 32; ui.Text(StatNames[i], P(1072, y), 17, Ui.Cream, A); ui.Bar(R(1142, y + 7, 226, 9), v / (float)Math.Max(60, 60 + k.Level * 5 / 2), KithModels.ElementColor(sp.Primary), A); ui.Text($"{v}", P(1416, y), 17, Ui.Cream, A, 1); ui.Text(new string('+', k.Talents[i] / 4), P(1424, y), 16, Ui.Green, A); }
        int a0 = KithFactory.XpForLevel(k.Level), a1 = KithFactory.XpForLevel(k.Level + 1); bool full = k.Level >= g.Save.LevelCap; ui.TextFit(!full ? $"{a1 - k.Xp:N0} xp to level {k.Level + 1}" : k.Level >= BattleRules.MaxLevel ? "Fully grown" : "At the limit until your next sigil", P(1072, 298), 16, 404, Ui.Cream, A); ui.Bar(R(1072, 324, 404, 8), full ? 1 : (k.Xp - a0) / (float)(a1 - a0), 0x7FB9E8, A);
        var can = KithFactory.KnowableMoves(k).Where(m => !k.Moves.Contains(m)).ToList(); if (slot >= 0) { Teach(k, can); return; } ui.Text(can.Count > 0 ? "Moves. Click one to change it." : "Moves", P(668, 366), 18, Ui.Gold, A);
        for (int i = 0; i < 4; i++) { var b = R(668 + i % 2 * 410, 396 + i / 2 * 106, 398, 98); bool empty = i >= k.Moves.Count; if (can.Count > 0) ui.Solid(b, $"change move {i + 1}"); bool h = can.Count > 0 && ui.Hover(b); if (empty) { ui.Rect(b, Ui.Ink2, A * (h ? .8f : .4f), 10); ui.Text(can.Count > 0 ? "Teach a move" : "No move yet", new(b.Mid.X, b.Mid.Y - 10 * s), 17, Ui.Dim, A, .5f); } else ui.MoveCard(b, GameData.GetMove(k.Moves[i]), "", KithFactory.UsesLeft(k, k.Moves[i]), -1, A, true, h, true); if (can.Count > 0 && ui.Press(b)) { slot = Math.Min(i, k.Moves.Count); movePage = 0; g.Host.Play(Sfx.Click); } }
        string next = ""; foreach (var (lv, key) in sp.Learnset) if (lv > k.Level && !k.Moves.Contains(key)) { next = $"Learns {GameData.GetMove(key).Name} at level {lv}."; break; } if (sp.EvolvesTo != 0) next += $" Grows into a new form at level {Math.Max(k.Level + 1, sp.EvolveLevel)}."; ui.TextFit(next.Trim(), P(668, 618), 17, 808, Ui.Blue, A); ui.Para(sp.Lore, P(668, 652), 17, 808 * s, Ui.Cream, A * .9f, 3); ui.TextFit($"Met at {(k.BondedAt == "" ? "an unknown place" : k.BondedAt)}{(k.BondedBy == "" ? "" : $" by {k.BondedBy}")}", P(668, 734), 15, 808, Ui.Dim, A);
        if (ui.Button(R(668, 786, 262, 46), pick == 0 ? "Walking with you" : "Walk with me", pick > 0, Ui.Gold, 18, false, "", "", A)) { g.SetCompanion(pick); pick = 0; } if (ui.Button(R(941, 786, 262, 46), "Rename", !naming, Ui.Blue, 18, false, "", "", A)) { naming = focus = true; name = k.Nickname; }
        if (ui.Button(R(1214, 786, 262, 46), "Send to the den", g.Save.Team.Count > 1 && g.Save.Team.Where((_, i) => i != pick).Any(q => q.Hp > 0), Ui.Violet, 18, false, "", "", A)) { g.Save.Team.RemoveAt(pick); KithFactory.Heal(k); g.Save.Den.Add(k); pick = 0; g.RefreshCompanion(); }
    }
    void Teach(Kith k, List<string> can)
    {
        string old = slot < k.Moves.Count ? GameData.GetMove(k.Moves[slot]).Name : ""; ui.TextFit(old == "" ? "Which move should it learn?" : $"What should take the place of {old}?", P(668, 366), 18, 808, Ui.Gold, A); int pages = (can.Count + 5) / 6; movePage = Math.Clamp(movePage, 0, Math.Max(0, pages - 1));
        for (int i = 0; i < 6 && movePage * 6 + i < can.Count; i++) { string key = can[movePage * 6 + i]; var b = R(668 + i % 2 * 410, 396 + i / 2 * 106, 398, 98); ui.Solid(b, $"teach {i + 1}"); ui.MoveCard(b, GameData.GetMove(key), "", -1, -1, A, true, ui.Hover(b), true); if (ui.Press(b)) { if (slot < k.Moves.Count) { k.Spent.Remove(k.Moves[slot]); k.Moves[slot] = key; } else k.Moves.Add(key); Settle(); g.Touch(); g.Host.Play(Sfx.LevelUp); return; } }
        Pager(ref movePage, pages, 668, 730); if (ui.Button(R(1214, 730, 262, 40), old == "" ? "Not now" : $"Keep {old}", true, Ui.Red, 17, false, "", "", A)) Settle();
    }

    // --- Den ---
    static readonly string[] Orders = ["Newest first", "Highest level", "By name", "By kind"]; readonly List<int> sorted = new(); (int, int, Guid) sortKey;
    void Den()
    {
        var den = g.Save.Den; Title($"Den, {den.Count} kith", den.Count == 0 ? "The den is quiet. When your team is full, new friends wait here." : g.Save.Team.Count < BattleRules.MaxTeam ? "Click a kith to bring it along." : "Your team is full. Send someone here from the Team page to make room."); if (den.Count == 0) return;
        if (ui.Button(R(1256, 24, 220, 40), Orders[order], true, Ui.Gold, 17, false, "", "", A)) order = (order + 1) % Orders.Length; ui.Text("Order", P(1244, 34), 17, Ui.Cream, A, 1); var key = (den.Count, order, den[^1].Id); if (key != sortKey || sorted.Count != den.Count) { sortKey = key; sorted.Clear(); var all = Enumerable.Range(0, den.Count); sorted.AddRange(order switch { 1 => all.OrderByDescending(i => den[i].Level), 2 => all.OrderBy(i => KithFactory.DisplayName(den[i]), StringComparer.OrdinalIgnoreCase), 3 => all.OrderBy(i => den[i].Species).ThenByDescending(i => den[i].Level), _ => all.Reverse() }); }
        const int N = 24; int pages = (den.Count + N - 1) / N; denPage = Math.Clamp(denPage, 0, pages - 1); for (int i = 0; i < N && denPage * N + i < den.Count; i++) { int j = sorted[denPage * N + i]; var k = den[j]; if (Card(k, R(264 + i % 4 * 306, 90 + i / 4 * 114, 294, 106), false, 60 + i, $"den {i + 1}", 17, true)) { if (g.Save.Team.Count < BattleRules.MaxTeam) { g.Save.Team.Add(k); den.RemoveAt(j); g.Touch(); g.Host.Play(Sfx.Bond); } else g.Toast("Your team is full. Send someone to the den first."); return; } } Pager(ref denPage, pages, 694, 790);
    }

    // --- Field book ---
    void Book()
    {
        int total = GameData.AllSpecies.Count; Title("Field book", $"{g.Save.Befriended.Count} befriended and {g.Save.Seen.Count} seen, of {total}"); float s = ui.S; int pages = (total + 11) / 12; bookPage = Math.Clamp(bookPage, 0, pages - 1); bookPick = Math.Clamp(bookPick, 1, total);
        for (int i = 0; i < 12; i++) { int no = bookPage * 12 + i + 1; if (no > total) break; var b = R(264 + i % 4 * 180, 90 + i / 4 * 230, 170, 220); bool seen = g.Save.Seen.Contains(no), have = g.Save.Befriended.Contains(no); ui.Solid(b, $"species {no}"); bool h = ui.Hover(b); ui.Rect(b, bookPick == no ? Ui.Mix(Ui.Ink2, Ui.Gold, .24f) : h ? Ui.Mix(Ui.Ink2, Ui.Gold, .12f) : Ui.Ink2, A * .95f, 12); ui.Frame(b, have ? Ui.Gold : Ui.Dim, A * (bookPick == no ? .95f : have ? .6f : .2f), 12); ui.Portrait(new Box(b.X, b.Y + 14 * s, b.W, 150 * s), no, false, 90 + i, A, !seen, h); ui.TextFit(seen ? GameData.GetSpecies(no).Name : "???", new(b.Mid.X, b.Y + 170 * s), 17, 150, have ? Ui.Cream : Ui.Dim, A, .5f); ui.Text(have ? "Befriended" : seen ? "Seen" : "Not met", new(b.Mid.X, b.Y + 193 * s), 14, have ? Ui.Gold : Ui.Dim, A, .5f); ui.Text($"{no:00}", new(b.X + 10 * s, b.Y + 8 * s), 15, Ui.Dim, A); if (ui.Press(b)) { bookPick = no; g.Host.Play(Sfx.Click); } } Pager(ref bookPage, pages, 444, 790);
        var sp = GameData.GetSpecies(bookPick); bool know = g.Save.Seen.Contains(bookPick), own = g.Save.Befriended.Contains(bookPick); var pic = R(1004, 24, 472, 300); ui.Rect(pic, Ui.Ink2, A * .9f, 14); g.Stage.Portrait(ui.D, pic, bookPick, (float)g.Clock * .5f, false, 110, A, !know); ui.TextFit(know ? sp.Name : "Not yet met", P(1004, 334), 30, 472, Ui.Cream, A); if (!know) { ui.Para("Somewhere out there, on some road, at some hour.", P(1004, 380), 18, 472 * s, Ui.Dim, A); return; }
        ui.Element(sp.Primary, P(1016, 390), 12, A); if (sp.Secondary != Element.None) ui.Element(sp.Secondary, P(1044, 390), 12, A); ui.Text($"{Ui.Elements(sp)}, {sp.Rarity.ToString().ToLowerInvariant()}", P(sp.Secondary == Element.None ? 1036 : 1064, 380), 17, Ui.Gold, A); float y = 412; if (own) y = (ui.Para(sp.Lore, P(1004, y), 17, 472 * s, Ui.Cream, A, 4) - ui.Origin.Y) / s - oy + 8; if (sp.EvolvesTo != 0) { ui.Text($"Grows into a new form at level {sp.EvolveLevel}", P(1004, y), 16, Ui.Blue, A); y += 30; }
        void Foes(string t, Func<float, bool> f) { ui.Text(t, P(1004, y), 16, Ui.Dim, A); int n = 0; for (int e = 1; e <= 12; e++) if (f(GameData.Multiplier((Element)e, sp))) { float x = 1104 + n % 3 * 124; ui.Element((Element)e, P(x + 10, y + 10), 10, A); ui.Text($"{(Element)e}", P(x + 26, y), 16, Ui.Cream, A); if (++n % 3 == 0) y += 26; } if (n == 0) ui.Text("Nothing", P(1104, y), 16, Ui.Cream, A); if (n % 3 != 0 || n == 0) y += 26; y += 6; } Foes("Weak to", m => m > 1.1f); Foes("Resists", m => m < .9f);
        if (sp.Rarity == Rarity.Mythic) { ui.Text("Walks only at night, in the far lands", P(1004, y), 16, Ui.Cream, A); return; } ui.Text("Its line is often found in", P(1004, y), 16, Ui.Dim, A); foreach (var z in Homes(sp)) { y += 25; if (y > 822) break; ui.TextFit(z.Name, P(1004, y), 16, 370, Ui.Cream, A); ui.Text($"Lv. {z.MinLevel}-{z.MaxLevel}", P(1476, y), 16, Ui.Gold, A, 1); }
    }
    (int, List<ZoneInfo>) homes = (0, new());
    List<ZoneInfo> Homes(Species sp) { if (homes.Item1 != sp.No) homes = (sp.No, Zones.WhereFound(sp).Where(z => z.Name != "").Take(5).ToList()); return homes.Item2; }

    // --- Where to go ---
    static readonly string[] Lands = ["A Realm Reborn", "Heavensward", "Stormblood", "Shadowbringers", "Endwalker", "Dawntrail"];
    static readonly List<ZoneInfo>[] ByLand = Enumerable.Range(0, 6).Select(l => Zones.All.Where(z => z.Name != "" && Math.Clamp(z.MinLevel / 10 - 4, 0, 5) == l).OrderBy(z => z.MinLevel).ThenBy(z => z.MaxLevel).ToList()).ToArray();
    void Map()
    {
        int lv = Roads.TeamLevel(g.Save); Title("Where to go", $"Levels follow FFXIV's own zones. Your team fights at about level {lv}, so the green roads suit it best."); float s = ui.S, w = 294, rows = ByLand[0].Count + .7f; for (int c = 1; c < 6; c += 2) rows = MathF.Max(rows, ByLand[c].Count + ByLand[Math.Min(5, c + 1)].Count + 1.7f); float row = MathF.Min(42, 742f / rows);
        for (int l = 0; l < 6; l++)
        {
            int col = l switch { 0 => 0, 1 or 2 => 1, 3 or 4 => 2, _ => 3 }; float x = 264 + col * 306, y = 92; if (l is 2 or 4) y += (ByLand[l - 1].Count + 1) * row; ui.Text(Lands[l], P(x, y + 2), 17, Ui.Gold, A); y += row * .7f;
            foreach (var z in ByLand[l])
            {
                int fit = Roads.Fit(z, lv); bool here = z.Territory == g.Host.Territory; uint c = fit == 0 ? Ui.Green : fit == 1 ? 0xF0B942 : fit < 0 ? Ui.Cream : Ui.Dim; var b = R(x, y, w, row - 4); ui.Rect(b, fit == 0 ? Ui.Mix(Ui.Ink2, Ui.Green, .20f) : Ui.Ink2, A * (fit == 2 ? .5f : .95f), 7); if (here) ui.Frame(b, Ui.Gold, A, 7, 2); float al = A * (fit == 2 ? .8f : 1), ty = b.Mid.Y - 9 * s; string range = $"{z.MinLevel}-{z.MaxLevel}"; float rw = ui.Measure(range, 16).X; ui.Text(range, new(b.Max.X - 10 * s, ty), 16, c, al, 1); var el = Zones.ElderIn(z.Territory); float room = w - 26 - rw / s; if (el is not null) { bool won = g.Save.HasSigil(el.Index); Lamp(new(b.X + 15 * s, b.Mid.Y), won ? Ui.Dim : Ui.Gold, won); } ui.TextFit(z.Name, new(b.X + (el is null ? 10 : 28) * s, ty), 16, room - (el is null ? 0 : 18), c, al); y += row;
            }
        }
        // What the colours mean, and the best next steps
        var k = R(1182, 92 + (ByLand[5].Count + 1.2f) * row, 294, 0); float ky = k.Y; void Row(uint c, string t, bool lamp = false) { if (lamp) Lamp(new(k.X + 9 * s, ky + 9 * s), c, false); else ui.Rect(new Box(k.X + 3 * s, ky + 3 * s, 12 * s, 12 * s), c, A, 3); ui.TextFit(t, new(k.X + 26 * s, ky), 15, 268, Ui.Cream, A); ky += 25 * s; } Row(Ui.Green, "Good for your team now"); Row(0xF0B942, "A little strong for it"); Row(Ui.Dim, "Far too strong yet"); Row(Ui.Cream, "Easy, but good for new friends"); Row(Ui.Gold, "An Elder waits here", true);
        ky += 12 * s; if (Roads.Best(lv) is { } best) { ui.Text("Best road now", new(k.X, ky), 15, Ui.Dim, A); ky = ui.Para($"{best.Name}, level {best.MinLevel}-{best.MaxLevel}", new(k.X, ky + 21 * s), 17, 294 * s, Ui.Green, A) + 10 * s; } ElderInfo? next = null; foreach (var e in Zones.Elders) if (!g.Save.HasSigil(e.Index)) { next = e; break; } if (next is null) return; ui.Text("Next Elder", new(k.X, ky), 15, Ui.Dim, A); ky = ui.Para($"{next.Name}, level {next.Level}", new(k.X, ky + 21 * s), 17, 294 * s, Ui.Gold, A); ui.Para($"By the aetheryte in {next.ZoneName}", new(k.X, ky), 15, 294 * s, Ui.Cream, A);
    }
    void Lamp(Vector2 c, uint col, bool spent) { float r = 6 * ui.S; if (spent) ui.D.AddCircle(c, r * .8f, Ui.C(col, A), 14, 1.5f * ui.S); else { ui.D.AddCircleFilled(c + new Vector2(0, r * .3f), r * .75f, Ui.C(col, A), 14); ui.D.AddTriangleFilled(c + new Vector2(-r * .7f, r * .1f), c + new Vector2(0, -r * 1.2f), c + new Vector2(r * .7f, r * .1f), Ui.C(col, A)); } }

    // --- Other Keepers ---
    /// <summary>A box to type in. True when Enter is pressed.</summary>
    bool Input(string id, Box b, ref string v, int max, bool secret = false, bool grab = false)
    {
        ui.Solid(b, id); ui.Rect(b, 0x0A0D18, A, 8); ui.Frame(b, Ui.Gold, A * (ui.Hover(b) ? .9f : .5f), 8); ImGui.SetCursorScreenPos(new(b.X + 8 * ui.S, b.Y + 6 * ui.S)); using (g.Host.Font(20)) { ImGui.SetWindowFontScale(MathF.Max(.5f, 19 * ui.S / ImGui.GetFontSize())); ImGui.SetNextItemWidth(b.W - 16 * ui.S); ImGui.PushStyleColor(ImGuiCol.FrameBg, 0u); ImGui.PushStyleColor(ImGuiCol.Text, Ui.C(Ui.Cream, A)); if (grab) ImGui.SetKeyboardFocusHere(); ImGui.InputText(id, ref v, max, secret ? ImGuiInputTextFlags.Password : ImGuiInputTextFlags.None); bool done = ImGui.IsItemDeactivated() && (ImGui.IsKeyPressed(ImGuiKey.Enter) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter)); ImGui.PopStyleColor(2); ImGui.SetWindowFontScale(1); return done; }
    }
    void Keepers()
    {
        var n = g.Net; float s = ui.S; ui.TextFit(n.State switch { NetState.Online => $"In the shared world with {Math.Max(0, n.PlayerCount - 1)} other Keeper{(n.PlayerCount == 2 ? "" : "s")}", NetState.Connecting => "Looking for the shared world...", _ => "You are travelling alone" }, P(264, 20), 26, 700, n.State == NetState.Online ? Ui.Green : Ui.Gold, A); if (n.State == NetState.Offline && n.LastError != "") ui.TextFit(n.LastError, P(264, 56), 17, 700, Ui.Red, A); ui.Text("Keepers in this zone", P(264, 92), 18, Ui.Cream, A); int i = 0;
        foreach (var p in n.Nearby.Values.OrderByDescending(p => p.Id == Greeting).ThenBy(p => p.Name).Take(7))
        {
            float y = 122 + i * 94; var b = R(264, y, 704, 86); ui.Rect(b, p.Id == Greeting ? Ui.Mix(Ui.Ink2, 0x9BD3F0, .22f) : Ui.Ink2, A * .95f, 12); if (p.CompanionSpecies > 0) ui.Portrait(new Box(b.X + 5 * s, b.Y + 5 * s, 76 * s, 76 * s), p.CompanionSpecies, p.CompanionPrismatic, 130 + i, A); ui.TextFit(p.Name, P(354, y + 9), 20, 358, Ui.Cream, A); ui.TextFit($"{p.HomeWorld}{(p.Busy ? ", busy just now" : "")}", P(354, y + 35), 15, 358, p.Busy ? 0xF0B942 : Ui.Dim, A); if (p.CompanionSpecies > 0) ui.TextFit($"With {(p.CompanionName == "" ? GameData.GetSpecies(p.CompanionSpecies).Name : p.CompanionName)}, Lv. {p.CompanionLevel}", P(354, y + 56), 15, 358, Ui.Cream, A);
            if (ui.Button(R(728, y + 20, 108, 46), "Duel", !p.Busy && g.Save.Team.Count > 0, Ui.Red, 18, false, "", "", A)) { n.Invite(p.Id, InviteKind.Duel); Open = false; } if (ui.Button(R(846, y + 20, 108, 46), "Trade", !p.Busy, Ui.Blue, 18, false, "", "", A)) { n.Invite(p.Id, InviteKind.Trade); Open = false; } i++;
        }
        if (n.Nearby.Count > 7) ui.Text($"and {n.Nearby.Count - 7} more. Walk up to someone and press F to greet them.", P(264, 790), 16, Ui.Dim, A); if (i == 0) ui.Para(n.State == NetState.Online ? "Nobody else in this zone just now. Anyone who has Kithlight switched on and joins the same world will appear here, and beside you in the field." : "Join a shared world to meet other players who have Kithlight switched on. You'll see their companions beside them in FFXIV, and you can duel and trade.", P(264, 128), 18, 680 * s, Ui.Cream, A);
        ui.Rect(R(992, 24, 484, 420), Ui.Ink2, A * .7f, 14); ui.Text("Join a world", P(1012, 38), 22, Ui.Gold, A); var c = g.Cfg; ui.Text("Address", P(1012, 74), 16, Ui.Cream, A); var host = c.Host; Input("##host", R(1012, 98, 316, 40), ref host, 128); c.Host = host; ui.Text("Port", P(1342, 74), 16, Ui.Cream, A); Input("##port", R(1342, 98, 112, 40), ref port, 5); if (int.TryParse(port, out int pv) && pv is > 0 and < 65536) c.Port = pv; ui.Text("Password, if it has one", P(1012, 148), 16, Ui.Cream, A); var pw = c.Password; Input("##pw", R(1012, 172, 442, 40), ref pw, 64, true); c.Password = pw; Tick(R(1012, 226, 442, 36), "Join by itself when Kithlight starts", c.AutoJoin, v => c.AutoJoin = v);
        bool off = n.State == NetState.Offline; if (ui.Button(R(1012, 276, 442, 46), off ? "Join" : n.State == NetState.Connecting ? "Stop looking" : "Leave the shared world", !off || c.Host.Trim() != "", off ? Ui.Green : Ui.Red, 18, false, "", "", A)) { if (off) { g.SaveSettings(); g.Join(c.Host, c.Port, c.Password); } else { c.AutoJoin = false; g.StopHosting(); n.Disconnect(); g.SaveSettings(); } } ui.Para("The host sees your character name, home world and zone. Never your position or account.", P(1012, 336), 15, 442 * s, Ui.Dim, A, 4);
        ui.Rect(R(992, 460, 484, 372), Ui.Ink2, A * .7f, 14); ui.Text("Host a world", P(1012, 474), 22, Ui.Gold, A); ui.Text("Port", P(1012, 510), 16, Ui.Cream, A); Input("##hport", R(1012, 534, 130, 40), ref hostPort, 5); if (int.TryParse(hostPort, out int hv) && hv is > 0 and < 65536) c.HostPort = hv; ui.Text("Password", P(1156, 510), 16, Ui.Cream, A); var hp = c.HostPassword; Input("##hpw", R(1156, 534, 298, 40), ref hp, 64, true); c.HostPassword = hp;
        if (ui.Button(R(1012, 594, 442, 46), g.Hosting is null ? "Open my world" : "Close my world", true, g.Hosting is null ? Ui.Green : Ui.Red, 18, false, "", "", A)) { if (g.Hosting is null) { g.SaveSettings(); g.StartHosting(); } else { g.StopHosting(); n.Disconnect(); } } ui.Para("Runs while you play. Friends outside your home need your address, and this port forwarded on your router.", P(1012, 656), 15, 442 * s, Ui.Dim, A, 5);
    }

    // --- Items, shop and sigils ---
    void Store()
    {
        bool at = g.Resting; float s = ui.S; Title(at ? "At the aetheryte" : "What you carry", at ? g.Save.Team.Any(k => k.Hp < KithFactory.MaxHp(k) || k.Status != Status.None) ? "Your team could use a rest. Close this and rest at the aetheryte. It is free." : "Your team is rested. Resting is free, as often as you like." : "Shops open at any aetheryte. Glimmer comes from battles, rivals and the bright shards lying in the fields."); ui.Text($"{g.Save.Glimmer:N0} glimmer", P(1476, 22), 22, Ui.Cream, A, 1); int i = 0; float step = MathF.Min(116, 510f / Shop.Items.Count), h = step - 10;
        foreach (var it in Shop.Items)
        {
            var b = R(264, 92 + i * step, 1212, h); bool oil = it.Key == "oil"; int have = oil ? g.Save.Oil : g.Save.Items.GetValueOrDefault(it.Key); ui.Rect(b, Ui.Ink2, A * .95f, 12); ui.Portrait(new Box(b.X + 10 * s, b.Y + 4 * s, (h - 8) * s, (h - 8) * s), KithModels.Pickup + it.Key switch { "oil" => 0, "salve" => 2, "tonic" => 3, _ => 4 }, false, 150 + i, A); ui.Text(it.Name, new(b.X + 126 * s, b.Mid.Y - 32 * s), 23, Ui.Cream, A); ui.TextFit(it.Description, new(b.X + 126 * s, b.Mid.Y + 4 * s), 17, 600, Ui.Dim, A); ui.Text(oil ? $"You have {have} of {Shop.MaxOil}" : $"You have {have}", new(b.X + 916 * s, b.Mid.Y - 11 * s), 18, Ui.Gold, A, 1); var act = new Box(b.X + 940 * s, b.Mid.Y - 25 * s, 252 * s, 50 * s);
            if (at) { bool full = oil && have >= Shop.MaxOil || have >= Shop.MaxStack; if (ui.Button(act, full ? "You can't carry more" : $"Buy {it.Amount} for {it.Price}", g.Save.Glimmer >= it.Price && !full, Ui.Gold, 18, false, "", "", A) && Shop.Buy(g.Save, it)) { g.Host.Play(Sfx.Pickup); g.Touch(); } }
            else if (!oil && have > 0) { var k = Usable(it.Key); if (ui.Button(act, k is null ? "Nobody needs it now" : $"Use on {KithFactory.DisplayName(k)}", k is not null, Ui.Green, 17, false, "", "", A) && k is not null) { g.Save.Items[it.Key]--; if (it.Key == "tonic") { k.Status = Status.None; foreach (var m in k.Spent.Keys.ToList()) k.Spent[m] = Math.Max(0, k.Spent[m] - 5); } else k.Hp = Math.Min(KithFactory.MaxHp(k), k.Hp + KithFactory.MaxHp(k) / 2); g.Toast($"{KithFactory.DisplayName(k)} feels better.", Ui.Green); g.Host.Play(Sfx.Rest); g.Touch(); } } i++;
        }
        ui.Text("Sigils", P(264, 620), 22, Ui.Gold, A); ui.Text("Each one lets your kith grow further, and lets stronger wild kith trust you.", P(350, 625), 16, Ui.Dim, A); bool next = true; foreach (var e in Zones.Elders) { bool won = g.Save.HasSigil(e.Index), now = !won && next; if (now) next = false; var c = P(338 + e.Index * 152, 694); ui.Element(GameData.GetSpecies(e.Species).Primary, c, 28, won ? A : A * .30f); if (now) ui.D.AddCircle(c, 34 * s, Ui.C(Ui.Gold, A), 32, 2 * s); ui.TextFit(e.SigilName, c + new Vector2(0, 40 * s), 16, 146, won ? Ui.Gold : now ? Ui.Cream : Ui.Dim, A, .5f); ui.Text(won ? "Won" : $"Level {e.Level}", c + new Vector2(0, 62 * s), 15, won ? Ui.Green : now ? Ui.Cream : Ui.Dim, A, .5f); ui.Para(e.ZoneName, c + new Vector2(0, 84 * s), 14, 146 * s, Ui.Dim, A, 2, .5f, 1.2f); }
    }
    Kith? Usable(string key) => key switch { "salve" => g.Save.Team.Where(k => k.Hp > 0 && k.Hp < KithFactory.MaxHp(k)).OrderBy(k => k.Hp / (float)KithFactory.MaxHp(k)).FirstOrDefault(), "tonic" => g.Save.Team.FirstOrDefault(k => k.Hp > 0 && k.Status != Status.None) ?? g.Save.Team.FirstOrDefault(k => k.Hp > 0 && k.Spent.Values.Any(v => v > 0)), _ => g.Save.Team.FirstOrDefault(k => k.Hp <= 0) };

    // --- Settings ---
    void Tick(Box b, string t, bool v, Action<bool> set) { ui.Solid(b, t); float s = ui.S; bool h = ui.Hover(b); var c = new Box(b.X, b.Y + 5 * s, 26 * s, 26 * s); ui.Rect(c, 0x0A0D18, A, 7); ui.Frame(c, Ui.Gold, A * (h ? .95f : .5f), 7); if (v) { ui.D.AddLine(c.Min + new Vector2(6, 13) * s, c.Min + new Vector2(11, 19) * s, Ui.C(Ui.Gold, A), 3.4f * s); ui.D.AddLine(c.Min + new Vector2(11, 19) * s, c.Min + new Vector2(20, 7) * s, Ui.C(Ui.Gold, A), 3.4f * s); } ui.TextFit(t, new(b.X + 38 * s, b.Y + 7 * s), 18, b.W / s - 40, h ? Ui.Gold : Ui.Cream, A); if (ui.Press(b)) { set(!v); g.Host.Play(Sfx.Click); g.SaveSettings(); } }
    int drag = -1; float held;
    /// <summary>A slider. With `late`, the new value only takes effect when you let go, so the slider doesn't move under your hand.</summary>
    void Slide(int id, float x, float y, string t, float v, float lo, float hi, Action<float> set, bool late = false)
    {
        float s = ui.S; ui.Text(t, P(x, y), 18, Ui.Cream, A); var bar = R(x + 220, y + 4, 480, 14); var grip = new Box(bar.X - 14 * s, bar.Y - 11 * s, bar.W + 28 * s, bar.H + 22 * s); ui.Solid(grip, t); if (ui.Press(grip)) { drag = id; held = v; } bool on = drag == id; if (on) { v = held = MathF.Round(Math.Clamp(lo + (ui.Mouse.X - bar.X) / bar.W * (hi - lo), lo, hi) * 100) / 100; if (!late) set(v); if (!ImGui.IsMouseDown(ImGuiMouseButton.Left)) { set(v); drag = -1; g.SaveSettings(); g.Host.Play(Sfx.Click); } }
        float f = (v - lo) / (hi - lo); ui.Bar(bar, f, Ui.Gold, A); ui.D.AddCircleFilled(new(bar.X + bar.W * f, bar.Mid.Y), (on || ui.Hover(grip) ? 13 : 11) * s, Ui.C(Ui.Cream, A), 24); ui.Text($"{v * 100:0}%", P(x + 780, y), 18, Ui.Gold, A, 1); if (on && late) ui.Text("Let go to apply", P(x + 800, y), 16, Ui.Dim, A);
    }
    static readonly (string K, string T)[] Keys = [("F", "Approach, talk and continue"), ("Tab", "Open or close the satchel"), ("Esc", "Go back"), ("1 to 4", "Choose a move"), ("5", "Guard"), ("6", "Kindle your lantern"), ("7", "Swap kith"), ("8", "Items"), ("9", "Leave a battle, or go back")];
    void Options()
    {
        var c = g.Cfg; Title("Settings"); Slide(1, 264, 80, "Sound effects", c.SfxVolume, 0, 1, v => c.SfxVolume = v); Slide(2, 264, 130, "Music", c.MusicVolume, 0, 1, v => c.MusicVolume = v); Slide(3, 264, 180, "Interface size", Math.Clamp(c.UiScale, .8f, 1.3f), .8f, 1.3f, v => c.UiScale = v, true); Tick(R(264, 236, 900, 36), "Mute FFXIV's own music while playing", c.MuteGameMusic, v => c.MuteGameMusic = v); Tick(R(264, 282, 900, 36), "Hide FFXIV's hotbars and other interface while playing", c.HideHud, v => c.HideHud = v); Tick(R(264, 328, 900, 36), "Bold wild kith may run up and start a battle", c.BoldKith, v => c.BoldKith = v); Tick(R(264, 374, 900, 36), "Start Kithlight by itself when I log in", c.StartWithGame, v => c.StartWithGame = v);
        ui.Text("Keys", P(264, 442), 22, Ui.Gold, A); for (int i = 0; i < Keys.Length; i++) { var p = P(264 + i / 3 * 404, 482 + i % 3 * 40); ui.Key(Keys[i].K, p, A); ui.TextFit(Keys[i].T, p + new Vector2(74 * ui.S, 3 * ui.S), 17, 320, Ui.Cream, A); } ui.Para("Walk, jump, ride and teleport exactly as you do in FFXIV. If real combat, a duty or a cutscene begins, Kithlight steps aside and FFXIV's interface comes back.", P(264, 622), 17, 1200 * ui.S, Ui.Cream, A); ui.Text("Your travels so far", P(264, 700), 22, Ui.Gold, A); ui.TextFit($"{g.Save.BattlesWon:N0} battles won, {g.Save.RivalsBeaten:N0} rivals beaten, {g.Save.DuelsWon:N0} duels won", P(264, 736), 17, 1200, Ui.Cream, A);
    }

    // --- Trading ---
    void Side(TradeState t, float x, string who, Kith? k, bool ready, int id)
    {
        float s = ui.S; var b = R(x, 148, 446, 446); ui.Rect(b, Ui.Ink2, A, 14); ui.Frame(b, ready ? Ui.Green : Ui.Dim, A * .8f, 14, ready ? 3 : 1); ui.Text(who, new(b.X + 16 * s, b.Y + 12 * s), 18, Ui.Cream, A); ui.Text(ready ? "Ready" : "Deciding", new(b.Max.X - 16 * s, b.Y + 13 * s), 17, ready ? Ui.Green : Ui.Dim, A, 1); if (k is null) { ui.Text("Nothing yet", new(b.Mid.X, b.Mid.Y - 10 * s), 20, Ui.Dim, A, .5f); return; }
        var sp = GameData.GetSpecies(k.Species); g.Stage.Portrait(ui.D, new Box(b.X + 40 * s, b.Y + 40 * s, 366 * s, 214 * s), k.Species, (float)g.Clock * .5f, k.Prismatic, id, A); ui.TextFit($"{(k.Prismatic ? "Prismatic " : "")}{KithFactory.DisplayName(k)}", new(b.Mid.X, b.Y + 260 * s), 23, 416, k.Prismatic ? 0xFFE9A8 : Ui.Cream, A, .5f); ui.TextFit($"{sp.Name}, level {k.Level}, {Ui.Elements(sp)}", new(b.Mid.X, b.Y + 292 * s), 17, 416, Ui.Gold, A, .5f); int gift = k.Talents.Sum(); ui.TextFit($"{GameData.TemperamentText(k.Temperament)}, {(gift >= 55 ? "remarkable" : gift >= 40 ? "good" : gift >= 25 ? "fair" : "modest")} natural talent", new(b.Mid.X, b.Y + 317 * s), 15, 416, Ui.Cream, A, .5f);
        for (int i = 0; i < k.Moves.Count && i < 4; i++) { var m = GameData.GetMove(k.Moves[i]); var q = new Vector2(b.X + (20 + i % 2 * 208) * s, b.Y + (352 + i / 2 * 42) * s); ui.Rect(new Box(q.X, q.Y, 200 * s, 36 * s), Ui.Mix(Ui.Ink, KithModels.ElementColor(m.Element), .2f), A, 8); ui.Element(m.Element, q + new Vector2(18, 18) * s, 10, A); ui.TextFit(m.Name, q + new Vector2(36, 9) * s, 16, 158, Ui.Cream, A); }
    }
    readonly List<Kith> offers = new();
    void Trading()
    {
        var t = g.Trade!; float s = ui.S; ui.Panel(R(0, 96, 1500, 760), A, 0x9BD3F0, 14, "trade"); ui.TextFit($"Trading with {t.With.Name}", P(24, 108), 25, 900, Ui.Gold, A); Side(t, 556, "You give", t.Mine, t.IReady, 170); Side(t, 1030, "You receive", t.Theirs, t.TheyReady, 171); ui.Text("Choose a kith to offer", P(24, 150), 18, Ui.Cream, A); offers.Clear(); offers.AddRange(g.Save.Team); offers.AddRange(g.Save.Den); const int N = 10; int pages = Math.Max(1, (offers.Count + N - 1) / N); offerPage = Math.Clamp(offerPage, 0, pages - 1);
        for (int i = 0; i < N && offerPage * N + i < offers.Count; i++) { var k = offers[offerPage * N + i]; if (Card(k, R(24 + i % 2 * 258, 180 + i / 2 * 114, 250, 106), t.Mine?.Id == k.Id, 180 + i, $"offer {i + 1}", 17, true)) { g.Net.OfferTrade(k); g.Host.Play(Sfx.Click); } } Pager(ref offerPage, pages, 102, 790);
        bool both = t.Mine is not null && t.Theirs is not null; if (ui.Button(R(556, 612, 446, 56), !both ? "Waiting for both offers" : t.IReady ? "Wait, let me think" : "I'm happy with this trade", both, Ui.Green, 20, t.IReady, "", "", A)) g.Net.ConfirmTrade(!t.IReady); if (ui.Button(R(1030, 612, 446, 56), "End the trade", true, Ui.Red, 20, false, "Tab", "", A)) g.Net.CancelTrade(); ui.Para("The swap happens only when both of you are ready. If either side changes the offer, both have to agree again.", P(556, 690), 17, 900 * s, Ui.Cream, A);
    }
}
