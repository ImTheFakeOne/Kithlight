using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>The battle screen: a plate by every fighter, whose turn it is to be told and what the first was told, and everything needed to decide.</summary>
public sealed partial class Hud
{
    const float PlateW = 310, StripH = 50, PanelH = 300, Gap = 14; static readonly uint Mine = 0x9BD3F0, Sta = 0x5FA8E8, Plain = 0xC4BCAA;
    float BarW => Math.Clamp(ui.Wide - 24, 1156, 1480);
    // What the pointer is on, noted while the panel is drawn and shown on the plates a frame later.
    string about = "", wasAbout = ""; int overMove = -1, overAim = -1, wasMove = -1, wasAim = -1; readonly MoveNow[] notes = [new(), new(), new(), new()];

    // --- What would happen: the rules engine knows exactly; in a duel only the server does, so what can be seen is worked out here ---
    static bool Has(FighterView v, Status s) { foreach (var c in v.Conditions) if (c.Status == s) return true; return false; }
    static int Cost(Battle b, int slot, int i, Move m) { if (b.Engine is { } e) return e.Cost(0, slot, i); var v = b.At(0, slot).V; return Math.Max(1, (int)MathF.Ceiling(m.Stamina * (Has(v, Status.Weary) ? BattleEngine.WearyCost : Has(v, Status.Eager) ? BattleEngine.EagerCost : 1))); }
    static int Strain(Battle b, int slot, int i, Move m) { var v = b.At(0, slot).V; return b.Engine is { } e ? e.Strain(0, slot, i) : Math.Max(0, Cost(b, slot, i, m) - v.Stamina) * BattleEngine.StrainPerPoint(v.Level); }
    static float Suits(Battle b, int slot, int i, Move m, int target)
    {
        if (b.Engine is { } e) return e.Suits(0, slot, i, target); var d = b.Target(target).V; if (Has(d, Status.Unmoored)) return 1; var foe = GameData.GetSpecies(d.Species); if (foe.Trait == "emberheart" && m.Element == Element.Fire) return 0; float x = GameData.Multiplier(m.Element, foe); return GameData.GetSpecies(b.At(0, slot).V.Species).Trait == "threshold" ? MathF.Max(1, x) : x;
    }
    static bool Joins(Battle b, int slot, int i, Move m)
    {
        if (b.Engine is { } e) return e.TeamsUp(0, slot, i); var p = b.At(0, 1 - slot); if (m.TeamUp is not { } t || !p.On || Has(p.V, Status.Alone) || Has(b.At(0, slot).V, Status.Alone)) return false; var sp = GameData.GetSpecies(p.V.Species); return sp.Primary == t.With || sp.Secondary == t.With;
    }
    /// <summary>The move whose results the plates should show: the one being aimed, or the one under the pointer.</summary>
    (int Index, Move M)? Showing(Battle b) { if (!b.Choosing || b.MustSwap || b.KithAt(b.Slot) is not { } k) return null; int i = b is { Menu: BattleMenu.Aim, Pending: { Type: ActionType.Move } p } ? p.Index : b.Menu == BattleMenu.Moves ? wasMove : -1; return i >= 0 && i < k.Moves.Count ? (i, GameData.GetMove(k.Moves[i])) : null; }
    /// <summary>What the shown move would do to somebody, in Vigor and in words. Null when it doesn't reach them.</summary>
    (int Loss, string Words, uint Col)? Bite(Battle b, int target)
    {
        if (Showing(b) is not { } w || !b.Target(target).On || !b.Aims(b.Slot, w.M).Contains(target) || w.M.Power <= 0) return null; var v = b.Target(target).V; float suit = Suits(b, b.Slot, w.Index, w.M, target); if (suit <= .01f) return (0, "No effect", Ui.Red); if (Has(v, Status.Veiled)) return (0, "Veiled: no effect", Ui.Red);
        var (vt, vc, _) = Ui.Verdict(suit); if (b.Engine is not { } e) return (0, vt, vc); int n = Math.Min(v.Hp, e.Forecast(0, b.Slot, w.Index, target)); return n >= v.Hp ? (n, "Wears it out!", Ui.Gold) : (n, target < 2 ? $"Loses {n}" : $"Loses {Math.Max(1, n * 100 / Math.Max(1, v.MaxHp))}%", Ui.Cream);
    }
    static (string Word, uint Col) Odds(float c) => c >= .995f ? ("Certain", Ui.Gold) : c >= .75f ? ("Very likely", Ui.Green) : c >= .5f ? ("Likely", Ui.Green) : c >= .3f ? ("Fair chance", 0xF0B942) : c >= .12f ? ("Unlikely", 0xF0B942) : ("Slim", Ui.Red);
    static string Percent(float c) => c >= .995f ? "100%" : c < .01f ? "under 1%" : $"{MathF.Round(c * 100):0}%";
    /// <summary>Why no lantern can be thrown at this foe, or nothing if one can.</summary>
    string NoLantern(Battle b, FighterView? v = null) => b.Kind == BattleKind.Elder ? "Elders belong to their land" : b.Kind != BattleKind.Wild ? "Only for wild kith" : g.Carried.Count == 0 ? "None left. Shops sell them" : v is not null && v.Level > g.Save.LevelCap + 4 ? "Too strong for you yet" : "";
    /// <summary>Stamina a rest gives by the end of the turn, counting what everyone gets anyway.</summary>
    static int RestGives(FighterView v) { int now = Math.Min(v.MaxStamina, v.Stamina + (int)MathF.Ceiling(v.MaxStamina * .15f)); return Math.Min(v.MaxStamina, now + (int)MathF.Ceiling(v.MaxStamina * .05f) + 1) - v.Stamina; }

    // --- Plates ---
    readonly Vector2[] plateAt = new Vector2[4]; readonly int[] plateWas = [-1, -1, -1, -1]; readonly bool[] plateUp = new bool[4]; readonly Box[] spotFor = new Box[4], body = new Box[4]; readonly List<(Box B, float Weight)> people = new(); readonly Vector2[] heart = new Vector2[4];
    static string StepText(int i, int n) => $"{(Stat)i} {(n > 0 ? "+" : "")}{n}";
    /// <summary>Conditions and changes under a plate's bars. Returns how many rows they take, and draws them when asked to.</summary>
    int Notes(FighterView v, Box? at, int most, float a)
    {
        float s = ui.S, left = 0, room = (PlateW - 26) * s; int row = 0; bool any = false; void Put(string t, uint c, Func<string> tell) { float w = ui.ChipWide(t); if (any && left + w > room) { row++; left = 0; } any = true; if (at is { } r && row < most) { var chip = new Box(r.X + 13 * s + left, r.Y + (81 + row * 24) * s, w, 20 * s); if (g.Battle is { Choosing: true }) { ui.Solid(chip, "about " + t); if (ui.Hover(chip)) about = tell(); } ui.Chip(t, chip.Min, c, a); } left += w + 5 * s; }
        foreach (var c in v.Conditions) Put($"{Ui.StatusName(c.Status)} {c.Turns}", Ui.StatusColor(c.Status), () => $"{c.Status}: {Ui.StatusWord(c.Status)}"); for (int i = 0; i < v.Steps.Length; i++) if (v.Steps[i] is not 0 and var n) { var st = (Stat)i; Put(StepText(i, n), n > 0 ? Ui.Green : Ui.Red, () => $"{st} is {BattleEngine.Step(n) * 100:0}% of usual. {Ui.StatWord(st)}"); } return any ? Math.Min(row + 1, most) : 0;
    }
    float PlateTall(Spot p, int most) { int n = Notes(p.V, null, most, 0); return 80 + (n > 0 ? n * 24 + 4 : 0) + (p.TraitAge < 1.5f ? 32 : 0); }
    /// <summary>Finds each plate a place close to its kith that covers no other plate, no news and as few kith as possible, and stays put while it can.</summary>
    void PlacePlates(Battle b, Box line, Box news)
    {
        float s = ui.S, w = PlateW * s, x0 = ui.Origin.X + 12 * s, x1 = ui.Origin.X + ui.Screen.X - 12 * s, top = ui.Origin.Y + (b.Kind == BattleKind.Duel ? 72 : 20) * s, low = line.Y - 10 * s, gap = 8 * s; int most = low - top > 390 * s ? 3 : 2; bool lost = false;
        for (int i = 0; i < 4; i++)
        {
            var p = b.At(i / 2, i % 2); if (!p.On || p.V.Species == 0) { body[i] = default; continue; } var a = p.A; bool seen = g.Stage.Project(a.Mid, out var m); if (!seen) m = ui.Origin + new Vector2(ui.Screen.X * (i % 2 == 0 ? .35f : .65f), ui.Screen.Y * (i < 2 ? .7f : .3f));
            // What was really drawn, horns and wings and all. Before it has been drawn, a guess from its height.
            Box now = seen && a.Fade > .2f && g.Stage.Extent(a, out var fl, out var fh) && m.X > fl.X - 40 * s && m.X < fh.X + 40 * s && m.Y > fl.Y - 40 * s && m.Y < fh.Y + 40 * s ? new(fl.X, fl.Y, fh.X - fl.X, fh.Y - fl.Y) : Standing(a.Pos, a.Top, m); float ease = body[i].W > 0 && Vector2.Distance(body[i].Mid, now.Mid) < 260 * s ? MathF.Min(1, g.Dt * 7) : 1; Vector2 lo = Vector2.Lerp(body[i].Min, now.Min, ease), hi = Vector2.Lerp(body[i].Max, now.Max, ease); body[i] = new Box(lo.X, lo.Y, hi.X - lo.X, hi.Y - lo.Y); heart[i] = new(Math.Clamp(m.X, lo.X, hi.X), Math.Clamp(m.Y, lo.Y, hi.Y));
        }
        Box Standing(Vector3 feet, Vector3 head, Vector2 mid) { if (!g.Stage.Project(head, out var t) || !g.Stage.Project(feet, out var u)) return new Box(mid.X - 45 * s, mid.Y - 45 * s, 90 * s, 90 * s); float tall = Math.Clamp(MathF.Abs(u.Y - t.Y), 30 * s, 420 * s); return new Box(t.X - tall * .45f, MathF.Min(t.Y, u.Y), tall * .9f, tall); }
        // Nor should a plate sit on you, or on the Keeper across from you, if there is room elsewhere.
        people.Clear(); void Person(Vector3 at) { if (g.Stage.Project(at + new Vector3(0, .9f, 0), out var m)) { var q = Standing(at, at + new Vector3(0, 1.85f, 0), m); people.Add((new Box(q.X + q.W * .25f, q.Y, q.W * .5f, q.H), 260)); people.Add((new Box(q.X + q.W * .3f, q.Y - q.H * .04f, q.W * .4f, q.H * .24f), 700)); } } Person(g.Host.PlayerPos); if (b.Rival is not null) foreach (var r in g.Sights) if (r.S == b.Rival && !r.A.Hidden) Person(r.A.Pos); if (b.Kind == BattleKind.Duel) foreach (var f in g.Fellows.Values) if (f.P?.Name == b.FoeName) Person(f.Body.Pos);
        foreach (int i in stackalloc[] { 0, 1, 2, 3 })
        {
            var p = b.At(i / 2, i % 2); if (!p.On || p.V.Species == 0) { spotFor[i] = default; plateUp[i] = false; continue; } float h = PlateTall(p, most) * s; var o = body[i]; var mid = o.Mid; float best = float.MaxValue; int pick = -1; Box found = default;
            for (int c = 0; c < Near + 30; c++)
            {
                Vector2 q = c switch { 0 => new(mid.X - w / 2, o.Y - h - 12 * s), 1 => new(o.Max.X + 12 * s, mid.Y - h / 2), 2 => new(o.X - 12 * s - w, mid.Y - h / 2), 3 => new(mid.X - 40 * s, o.Y - h - 12 * s), 4 => new(mid.X - w + 40 * s, o.Y - h - 12 * s), 5 => new(mid.X - w / 2, o.Max.Y + 10 * s), 6 => new(mid.X - w + 40 * s, o.Max.Y + 10 * s), 7 => new(mid.X - 40 * s, o.Max.Y + 10 * s), 8 => new(o.Max.X + 12 * s, o.Max.Y - h), 9 => new(o.X - 12 * s - w, o.Max.Y - h), 10 => new(o.Max.X + 12 * s, o.Y), 11 => new(o.X - 12 * s - w, o.Y),
                    // Touching its own, for where somebody else stands right beside them
                    12 => new(mid.X - w / 2, o.Y - h - 2 * s), 13 => new(mid.X - 40 * s, o.Y - h - 2 * s), 14 => new(mid.X - w + 40 * s, o.Y - h - 2 * s), 15 => new(mid.X - w / 2, o.Max.Y + 2 * s), 16 => new(mid.X - w + 40 * s, o.Max.Y + 2 * s), 17 => new(mid.X - 40 * s, o.Max.Y + 2 * s), _ => new(x0 + (x1 - x0 - w) * ((c - Near) % 6) / 5f, top + (low - top - h) * ((c - Near) / 6) / 4f) };
                q = new(Math.Clamp(q.X, x0, MathF.Max(x0, x1 - w)), Math.Clamp(q.Y, top, MathF.Max(top, low - h))); var r = new Box(q.X, q.Y, w, h); bool free = news.W <= 0 || !Meet(r, news, 4 * s); foreach (int j in stackalloc[] { 0, 1, 2, 3 }) { if (j == i) break; if (spotFor[j].W > 0 && Meet(r, spotFor[j], gap)) free = false; } if (!free) continue;
                float cost = Vector2.Distance(r.Mid, mid) / s + (c is > 11 and < Near ? 12 : c * .5f) - (plateWas[i] == c ? 45 : 0); for (int j = 0; j < 4; j++) if (body[j].W > 0) cost += Shared(r, body[j]) / MathF.Max(1, MathF.Min(w * h, body[j].W * body[j].H)) * 720; foreach (var (q2, heavy) in people) cost += Shared(r, q2) / MathF.Max(1, MathF.Min(w * h, q2.W * q2.H)) * heavy;
                // Yours go below or beside, theirs above or beside, and every plate is nearer to its own kith than to anybody else's.
                cost += i < 2 ? MathF.Max(0, o.Mid.Y - r.Mid.Y) / s * 5 : MathF.Max(0, r.Mid.Y - o.Mid.Y) / s * 1.5f; float own = Apart(r, o) / s; for (int j = 0; j < 4; j++) if (j != i && body[j].W > 0) { float closer = own - Apart(r, body[j]) / s; cost += MathF.Max(0, closer + 8) * (j / 2 == i / 2 ? 1.5f : 3); /* above all, never that of somebody across */ if (closer > 2 && j / 2 != i / 2) cost += 150; } if (cost < best) { best = cost; pick = c; found = r; }
            }
            if (pick < 0) { lost = true; continue; }
            // Its kith breathes and looks about; the plate doesn't sway along with that
            var held = spotFor[i]; bool still = plateUp[i] && plateWas[i] == pick && held.W == w && held.H == h && Vector2.Distance(held.Min, found.Min) < 9 * s && held.X >= x0 - 1 && held.Max.X <= x1 + 1 && held.Y >= top - 1 && held.Max.Y <= low + 1 && (news.W <= 0 || !Meet(held, news, 4 * s)); foreach (int j in stackalloc[] { 0, 1, 2, 3 }) { if (j == i) break; if (spotFor[j].W > 0 && Meet(held, spotFor[j], gap * .5f)) still = false; }
            if (!still) spotFor[i] = found; plateWas[i] = pick;
        }
        // Too tight for that: two above, two below.
        if (lost && news.W > 0) x1 = MathF.Max(x0 + 2 * w + 8 * s, news.X - 8 * s); if (lost) for (int i = 0; i < 4; i++) if (b.At(i / 2, i % 2) is { On: true, V.Species: > 0 } p) { float h = PlateTall(p, 2) * s, c = (x0 + x1) / 2; spotFor[i] = new Box(i % 2 == 0 ? c - w - 4 * s : c + 4 * s, i < 2 ? low - h : top, w, h); }
        // Glide there, unless that would cross another plate on the way.
        float go = MathF.Min(1, g.Dt * 11); bool clash = false; for (int i = 0; i < 4; i++) if (spotFor[i].W > 0) { plateAt[i] = plateUp[i] ? Vector2.Lerp(plateAt[i], spotFor[i].Min, go) : spotFor[i].Min; plateUp[i] = true; if (plateAt[i].Y + spotFor[i].H > low + 1 || plateAt[i].X + w > x1 + 1 || plateAt[i].Y < top - 1 || news.W > 0 && Meet(new(plateAt[i].X, plateAt[i].Y, w, spotFor[i].H), news, 1)) clash = true; }
        for (int i = 0; i < 4; i++) for (int j = i + 1; j < 4; j++) if (spotFor[i].W > 0 && spotFor[j].W > 0 && Meet(new(plateAt[i].X, plateAt[i].Y, w, spotFor[i].H), new(plateAt[j].X, plateAt[j].Y, w, spotFor[j].H), 2)) clash = true; if (clash) for (int i = 0; i < 4; i++) plateAt[i] = spotFor[i].Min;
    }
    const int Near = 18; static float Apart(Box a, Box b) => new Vector2(MathF.Max(0, MathF.Max(a.X - b.Max.X, b.X - a.Max.X)), MathF.Max(0, MathF.Max(a.Y - b.Max.Y, b.Y - a.Max.Y))).Length();
    static bool Meet(Box a, Box b, float gap) => a.X < b.Max.X + gap && b.X < a.Max.X + gap && a.Y < b.Max.Y + gap && b.Y < a.Max.Y + gap;
    static float Shared(Box a, Box b) => MathF.Max(0, MathF.Min(a.Max.X, b.Max.X) - MathF.Max(a.X, b.X)) * MathF.Max(0, MathF.Min(a.Max.Y, b.Max.Y) - MathF.Max(a.Y, b.Y));
    /// <summary>A line from a plate to its kith, so nobody has to wonder whose it is.</summary>
    void Tie(int i, uint col, float a, float t)
    {
        var r = new Box(plateAt[i].X, plateAt[i].Y, spotFor[i].W, spotFor[i].H); float s = ui.S; Vector2 to = heart[i], from = new(Math.Clamp(to.X, r.X + 16 * s, r.Max.X - 16 * s), Math.Clamp(to.Y, r.Y + 12 * s, r.Max.Y - 12 * s)); if (from.X > r.X + 17 * s && from.X < r.Max.X - 17 * s) from.Y = to.Y > r.Mid.Y ? r.Max.Y : r.Y; else from.X = to.X > r.Mid.X ? r.Max.X : r.X;
        var d = to - from; float l = d.Length(); if (l < 26 * s || r.Has(to)) return; ui.D.AddLine(from, to, Ui.C(0x05060C, a * .5f), (t + 2) * s); ui.D.AddLine(from, to, Ui.C(col, a), t * s); ui.D.AddCircleFilled(to, (t + 2.5f) * s, Ui.C(col, a), 12);
    }
    /// <summary>The arrow over the head of whoever is waiting for an order.</summary>
    void Pointer(Box o) { float s = ui.S; if (o.W <= 0 || o.Y < ui.Origin.Y) return; var tip = new Vector2(o.Mid.X, o.Y - (7 + 4 * MathF.Sin((float)g.Clock * 5)) * s); void One(float z, float up, uint c) => ui.D.AddTriangleFilled(tip + new Vector2(-z, -up) * s, tip + new Vector2(z, -up) * s, tip + new Vector2(0, (z - 15) * .8f) * s, Ui.C(c, battle)); One(19, 21, 0x05060C); One(15, 18.5f, Ui.Gold); }
    /// <summary>A wild kith in a lantern's light. Its plate steps aside, so nothing covers the moment.</summary>
    bool Lit(Battle b, int i) => i > 1 && g.Lamp.Holds(b.At(1, i - 2).A);
    void Plate(Battle b, int i, int most, List<int>? aims)
    {
        if (spotFor[i].W <= 0 || Lit(b, i)) return; int side = i / 2, slot = i % 2, target = side == 0 ? slot : 2 + slot; var p = b.At(side, slot); var v = p.V; float s = ui.S, w = PlateW * s, al = battle; var r = new Box(plateAt[i].X, plateAt[i].Y, w, spotFor[i].H); bool turn = side == 0 && b.Choosing && b.Slot == slot; int key = aims?.IndexOf(target) ?? -1; bool lit = false;
        if (key >= 0) { ui.Solid(r, $"target {key + 1}"); if (ui.Hover(r)) overAim = target; lit = wasAim == target; }
        uint edge = side == 0 ? Mine : v.Elder ? Ui.Gold : Ui.Red; float beat = .72f + .28f * MathF.Sin((float)g.Clock * 5); ui.Panel(r, al, edge, 12, $"plate {side}{slot}"); ui.Rect(new Box(r.X + 3 * s, r.Y + 12 * s, 4 * s, r.H - 24 * s), edge, al, 2); if (lit) ui.Rect(r, Ui.Gold, al * .16f, 12); if (turn) ui.Frame(r, Ui.Gold, al * beat, 12, 4); else if (key >= 0) ui.Frame(r, lit ? Ui.Gold : Ui.Cream, al * (lit ? 1 : .55f), 12, lit ? 4 : 2); else if (p.ActAge < .7f) ui.Frame(r, Ui.Cream, al * (1 - p.ActAge / .7f), 12, 3);
        var sp = GameData.GetSpecies(v.Species); float nx = 13; if (key >= 0) nx += ui.Key($"{key + 1}", new(r.X + nx * s, r.Y + 8 * s), al) / s + 6; ui.Element(sp.Primary, new(r.X + (nx + 10) * s, r.Y + 20 * s), 10.5f, al); nx += 26; if (sp.Secondary != Element.None) { ui.Element(sp.Secondary, new(r.X + (nx + 9) * s, r.Y + 20 * s), 10.5f, al); nx += 24; }
        float lv = ui.Measure($"Lv. {v.Level}", 16).X / s; bool friend = side == 1 && b.Kind == BattleKind.Wild && g.Save.Befriended.Contains(v.Species); if (friend) Flame(new(r.Max.X - (lv + 26) * s, r.Y + 23 * s), 7, al); ui.TextFit(v.Name, new(r.X + nx * s, r.Y + 9 * s), 19, PlateW - nx - lv - (friend ? 44 : 22), v.Prismatic ? 0xFFE9A8 : Ui.Cream, al); ui.Text($"Lv. {v.Level}", new(r.Max.X - 13 * s, r.Y + 11 * s), 16, Ui.Gold, al, 1);
        // Bars, and what the move being weighed up would take from them
        var bite = Bite(b, target); if (b.Menu == BattleMenu.Aim && wasAim >= 0 && !lit) bite = null; int cost = 0, strain = 0; if (turn && Showing(b) is { } mine) { cost = Math.Min(v.Stamina, Cost(b, slot, mine.Index, mine.M)); strain = Math.Min(v.Hp, Strain(b, slot, mine.Index, mine.M)); } int loss = Math.Min(v.Hp, (bite?.Loss ?? 0) + strain); float hb = loss / (float)Math.Max(1, v.MaxHp), sb = cost / (float)Math.Max(1, v.MaxStamina);
        if (side == 0) { float bw = w - 118 * s; ui.Bar(new Box(r.X + 13 * s, r.Y + 37 * s, bw, 14 * s), p.Hp, Ui.HpColor(p.Hp), al, p.Ghost, hb); string hp = $"{MathF.Ceiling(p.Hp * v.MaxHp):0} / {v.MaxHp}"; ui.Text(loss > 0 ? $"{hp.Split(' ')[0]} - {loss}" : hp, new(r.Max.X - 13 * s, r.Y + 35 * s), 16, loss > 0 ? Ui.Red : Ui.Cream, al, 1); ui.Bar(new Box(r.X + 13 * s, r.Y + 60 * s, bw, 9 * s), p.Stamina, Sta, al, 0, sb); ui.Text($"{MathF.Round(p.Stamina * v.MaxStamina):0} / {v.MaxStamina}", new(r.Max.X - 13 * s, r.Y + 55 * s), 15, Sta, al, 1); }
        else { ui.Bar(new Box(r.X + 13 * s, r.Y + 37 * s, w - 26 * s, 14 * s), p.Hp, Ui.HpColor(p.Hp), al, p.Ghost, hb); ui.Bar(new Box(r.X + 13 * s, r.Y + 60 * s, 118 * s, 9 * s), p.Stamina, Sta, al); var (t, c) = bite is { } q ? (q.Words, q.Col) : (Ui.Elements(sp).Replace(" and ", " / "), Ui.Dim); ui.TextFit(t, new(r.Max.X - 13 * s, r.Y + 55 * s), 15, 158, c, al, 1); }
        int rows = Notes(v, r, most, al); if (p.TraitAge < 1.5f) { float ta = al * Fade(p.TraitAge, .12f, 1, .35f); var tb = new Box(r.X + 8 * s, r.Y + (80 + (rows > 0 ? rows * 24 + 4 : 0)) * s, w - 16 * s, 25 * s); ui.Rect(tb, Ui.Mix(Ui.Ink, Ui.Gold, .3f), ta, 7); ui.TextFit(p.TraitName, new(tb.Mid.X, tb.Y + 3 * s), 17, PlateW - 40, Ui.Gold, ta, .5f); }
        if (key >= 0 && ui.Press(r)) g.Choose(key);
    }

    // --- The screen ---
    void DrawBattle(Battle b)
    {
        var news = NewsBox(); float was = ui.Fit(1180, 700), s = ui.S, al = battle, w = BarW, x = (ui.Wide - w) / 2, y = ui.Tall - PanelH - 18; var line = ui.At(x, y - StripH - 8, w, StripH); wasMove = overMove; wasAim = overAim; overMove = overAim = -1; wasAbout = about; about = "";
        PlacePlates(b, line, news); var aims = b is { Choosing: true, Menu: BattleMenu.Aim } ? g.AimSpots(b) : null; int most = line.Y - ui.Origin.Y > (b.Kind == BattleKind.Duel ? 472 : 420) * s ? 3 : 2; for (int i = 0; i < 4; i++) if (spotFor[i].W > 0 && !Lit(b, i)) { bool turn = b.Choosing && i == b.Slot, lit = aims is not null && wasAim == i; Tie(i, turn || lit ? Ui.Gold : i < 2 ? Mine : Ui.Red, al * (turn || lit ? .95f : .5f), turn || lit ? 3 : 1.8f); if (turn) Pointer(body[i]); } foreach (int i in stackalloc[] { 2, 3, 0, 1 }) Plate(b, i, most, aims); if (g.Battle != b || b.Finished && !b.Paid) { ui.S = was; return; }
        Strip(b, line, al); if (cmd > .03f && b.Choosing)
        {
            float on = al * cmd; var p = ui.At(x, y, w, PanelH); ui.Solid(p, "commands"); ui.Panel(p, on, Ui.Gold, 16, "commands");
            switch (b.Menu) { case BattleMenu.Team: TeamMenu(b, p, on); break; case BattleMenu.Items: ItemMenu(b, p, on); break; case BattleMenu.Lanterns: LanternMenu(b, p, on); break; case BattleMenu.Aim: AimMenu(b, p, on, aims ?? []); break; default: MoveMenu(b, p, on); break; }
        }
        ui.S = was;
    }
    string NameOf(Battle b, int target) => b.Target(target).V.Name;
    /// <summary>An order that has been given, in a few words.</summary>
    string Told(Battle b, int slot, BattleAction a)
    {
        string To() => a.Target is >= 0 and < 4 ? NameOf(b, a.Target) : ""; switch (a.Type)
        {
            case ActionType.Move: { if (b.KithAt(slot) is not { } k || a.Index >= k.Moves.Count) return "Ready"; var m = GameData.GetMove(k.Moves[a.Index]); return m.Aim switch { Aim.Foe or Aim.Any => $"{m.Name} on {To()}", _ => m.Name }; }
            case ActionType.Swap: return a.Index < g.Save.Team.Count ? $"{KithFactory.DisplayName(g.Save.Team[a.Index])} steps in" : "Swap"; case ActionType.Lantern: return $"{Lanterns.Get(a.Item).Name} to {To()}"; case ActionType.Item: return a.Item == "starbell" ? "Rings the starbell" : $"{ItemOf(a.Item).Name} on {To()}"; case ActionType.Rest: return "Rests"; default: return "Leaves";
        }
    }
    static ShopItem ItemOf(string key) => Shop.Items.First(q => q.Key == key);
    /// <summary>What is being asked or happening, with both orders beside it while you choose.</summary>
    void Strip(Battle b, Box line, float al)
    {
        float s = ui.S; bool two = b.Choosing && (b.At(0, 0).On && b.At(0, 1).On || b.MustSwap && b.Wants(0) && b.Wants(1)); var said = line;
        if (two)
        {
            float tw = 336 * s; said = new Box(line.X + 2 * (tw + 8 * s), line.Y, line.W - 2 * (tw + 8 * s), line.H);
            for (int i = 0; i < 2; i++)
            {
                var c = new Box(line.X + i * (tw + 8 * s), line.Y, tw, line.H); bool now = b.Slot == i, done = b.Plan[i] is not null, back = i == 0 && b.Slot == 1 && done; if (back) ui.Solid(c, "change first order"); bool h = back && ui.Hover(c); var v = b.At(0, i).V; ui.Mark(c, $"order {i + 1}", al); ui.Rect(c, now ? Ui.Mix(Ui.Ink, Ui.Gold, .24f) : h ? Ui.Mix(Ui.Ink, Mine, .3f) : Ui.Ink, al * .94f, 11); ui.Frame(c, now ? Ui.Gold : done ? Mine : Ui.Dim, al * (now ? 1 : h ? .95f : .45f), 11, now ? 3 : 1.6f);
                bool who = b.At(0, i).On; if (who) ui.Portrait(new Box(c.X + 5 * s, c.Y + 3 * s, 44 * s, 44 * s), v.Species, v.Prismatic, 300 + i, al * (now || done ? 1 : .6f)); float hint = back ? ui.Measure("Change", 14).X / s + 42 : 0; ui.TextFit(who ? v.Name : $"Place {i + 1}", new(c.X + 54 * s, c.Y + 6 * s), 15, 270 - hint, now ? Ui.Gold : Ui.Dim, al); ui.TextFit(b.Plan[i] is { } a ? Told(b, i, a) : now ? "Your order?" : b.Wants(i) ? "Next" : "Has to rest", new(c.X + 54 * s, c.Y + 24 * s), 17, 272 - hint, now || done ? Ui.Cream : Ui.Dim, al);
                if (back) { if (b.Menu == BattleMenu.Moves || b.MustSwap) ui.Key("9", new(c.Max.X - (hint - 4) * s, c.Y + 13 * s), al); ui.Text("Change", new(c.Max.X - 9 * s, c.Y + 17 * s), 14, Ui.Dim, al, 1); if (ui.Press(c)) { for (int j = 0; j < 4 && b.Slot == 1 && b.Choosing; j++) g.Choose(8); } }
            }
        }
        ui.Mark(said, "message", al); ui.Rect(said, Ui.Ink, al * .94f, 11); string name = b.At(0, b.Slot).V.Name; float side = 0;
        if (b.Waiting && b.Kind == BattleKind.Duel && b.Result < 0) { if (g.Net.Clock?.FoeChosen != true && b.LineAge > .3f) { var q = new Box(said.Max.X - 178 * s, said.Y + 7 * s, 170 * s, said.H - 14 * s); side = 186; if (ui.Button(q, "Change my mind", true, Mine, 15, false, "Esc", "", al)) g.TakeBack(); } }
        else if (!b.Choosing) { if (b.LineAge > .5f) { string ht = b.Finished ? "Go on" : "Faster"; float hw = ui.Measure(ht, 15).X; side = hw / s + 60; ui.Text(ht, new(said.Max.X - 14 * s, said.Y + 16 * s), 15, Ui.Dim, al, 1); ui.Key("F", new(said.Max.X - 46 * s - hw, said.Y + 13 * s), al * .85f); } }
        else if (wasAbout == "" && b.Kind is BattleKind.Rival or BattleKind.Duel && b.Spots[1].FirstOrDefault(q => q.On) is { } f && f.V.TeamSize > 0) { string left = $"{f.V.TeamAlive} of {f.V.TeamSize} foes left"; side = ui.Measure(left, 14).X / s + 24; ui.Text(left, new(said.Max.X - 14 * s, said.Y + 17 * s), 14, Ui.Dim, al, 1); }
        string msg = !b.Choosing ? b.Line : b.MustSwap ? "Who steps in next?" : b.Menu switch { BattleMenu.Team => "Who takes over? It uses this turn.", BattleMenu.Items => "Which item? It uses this turn.", BattleMenu.Lanterns => "Which lantern?", BattleMenu.Aim => b.Pending?.Type == ActionType.Move ? "Who is it for?" : b.Pending?.Type == ActionType.Lantern ? "Thrown to whom?" : "Who needs it?", _ => $"What will {name} do?" };
        if (b.Choosing && wasAbout != "") { ui.Rect(said, Ui.Ink2, al, 11); ui.Para(wasAbout, new(said.Mid.X, said.Y + (ui.Wrap(wasAbout, 16, said.W - 24 * s).Count > 1 ? 7 : 16) * s), 16, said.W - 24 * s, Ui.Cream, al, 2, .5f, 1.15f); return; }
        float space = said.W / s - 28 - side; ui.TextFit(msg, new(said.X + (14 + space / 2) * s, said.Y + 13 * s), 20, space, Ui.Cream, al, .5f);
    }

    // --- Choosing ---
    Box Foot(Box p, int i, int n) { float s = ui.S, w = (p.W / s - 2 * Gap - (n - 1) * 8) / n; return new Box(p.X + (Gap + i * (w + 8)) * s, p.Max.Y - 54 * s, w * s, 42 * s); }
    void Back(Box p, float a) { if (ui.Button(Foot(p, 0, 1), "Back", true, Plain, 17, false, "9", "", a)) g.Choose(8); }
    void MoveMenu(Battle b, Box p, float a)
    {
        if (b.KithAt(b.Slot) is not { } k) return; float s = ui.S, sideW = 206, cw = (p.W / s - 2 * Gap - sideW - 4 * 8) / 4, top = p.Y + Gap * s, ch = 222; int slot = b.Slot; var v = b.At(0, slot).V;
        for (int i = 0; i < 4; i++)
        {
            var c = new Box(p.X + (Gap + i * (cw + 8)) * s, top + (v.Spent ? 54 : 0) * s, cw * s, (v.Spent ? ch - 54 : ch) * s); if (i >= k.Moves.Count) { ui.Rect(c, Ui.Ink2, a * .35f, 10); ui.Text("No move yet", new(c.Mid.X, c.Mid.Y - 8 * s), 15, Ui.Dim, a * .7f, .5f); continue; }
            var m = GameData.GetMove(k.Moves[i]); var n = notes[i]; n.Wait = v.Holds?.ElementAtOrDefault(i) ?? 0; n.Cost = Cost(b, slot, i, m); n.Strain = Strain(b, slot, i, m); n.Fatal = n.Strain >= v.Hp; n.Lit = Joins(b, slot, i, m); n.Foes.Clear(); if (v.Spent) { n.Wait = n.Strain = 0; n.Fatal = false; } else foreach (int t in b.Aims(slot, m)) if (t > 1) { var f = b.Target(t).V; n.Foes.Add((f.Species, f.Prismatic, 302 + i * 2 + t, Suits(b, slot, i, m, t))); }
            bool can = n.Wait == 0 && !v.Spent; ui.Solid(c, $"move {i + 1}"); bool h = ui.Hover(c); if (h) overMove = i; ui.MoveCard(c, m, $"{i + 1}", a * (v.Spent ? .8f : 1), can, can && h, false, n); if (ui.Press(c)) { g.Choose(i); return; }
        }
        if (v.Spent) { var q = new Box(p.X + Gap * s, top, (4 * cw + 24) * s, 48 * s); ui.Rect(q, Ui.Mix(Ui.Ink, Ui.Red, .16f), a, 12); ui.Frame(q, Ui.Red, a * .8f, 12, 2); ui.TextFit($"{v.Name} overexerted itself, and has to rest this turn", new(q.Mid.X, q.Y + 5 * s), 18, q.W / s - 40, Ui.Cream, a, .5f); ui.TextFit($"Its moves come back once it has rested. It can still {(b.Kind == BattleKind.Duel ? "swap out" : b.Kind == BattleKind.Wild ? "swap out, use an item or throw a lantern" : "swap out or use an item")}.", new(q.Mid.X, q.Y + 27 * s), 14, q.W / s - 40, Ui.Dim, a, .5f); }
        float sx = p.Max.X - (Gap + sideW) * s; int gives = RestGives(v); string rest = v.Stamina >= v.MaxStamina ? "Stamina is already full" : $"+{gives} stamina, to {v.Stamina + gives} of {v.MaxStamina}"; if (GameData.GetSpecies(v.Species).Trait == "snailpace") rest += ", and some Vigor"; if (ui.Button(new Box(sx, top, sideW * s, 107 * s), "Rest", true, v.Spent ? Ui.Gold : Sta, 19, v.Spent, "5", rest, a)) { g.Choose(4); return; }
        string no = NoLantern(b); if (no == "" && b.Spots[1].Where(q => q.On).All(q => NoLantern(b, q.V) != "")) no = "Too strong for you yet. Earn another sigil"; if (ui.Button(new Box(sx, top + 115 * s, sideW * s, 107 * s), "Lanterns", no == "", Ui.Gold, 19, false, "6", no != "" ? no : $"{g.Carried.Sum(l => g.Save.Items[l.Key])} carried, best chance {Percent(BestOdds(b))}", a)) { g.Choose(5); return; }
        bool duel = b.Kind == BattleKind.Duel, rooted = Has(v, Status.Rooted), back = slot == 1 && b.Plan[0] is not null, bench = b.Bench().Any(); if (ui.Button(Foot(p, 0, 3), rooted ? "Rooted, can't swap out" : bench ? "Swap kith" : "Nobody left to swap in", !rooted && bench, Plain, 17, false, "7", "", a)) { g.Choose(6); return; }
        if (ui.Button(Foot(p, 1, 3), duel ? "No items in a duel" : "Items", !duel, Plain, 17, false, "8", "", a)) { g.Choose(7); return; } bool stay = !back && b.Kind is BattleKind.Rival or BattleKind.Elder && !back; if (ui.Button(Foot(p, 2, 3), back ? $"Back to {b.At(0, 0).V.Name}" : duel ? "Give up the duel" : stay ? "No leaving this battle" : "Leave the battle", !stay, back ? Mine : Ui.Red, 17, false, "9", "", a)) g.Choose(8);
    }
    float BestOdds(Battle b) { if (b.Engine is not { } e) return 0; float best = 0; foreach (var l in g.Carried) for (int t = 2; t < 4; t++) if (b.Target(t).On && NoLantern(b, b.Target(t).V) == "") best = MathF.Max(best, e.Chance(l.Key, t)); return best; }
    /// <summary>One choice in a list, with its key. Returns whether it was picked.</summary>
    bool Cell(Box c, string label, string key, bool can, float a, out bool hover, out float x) { float s = ui.S; ui.Solid(c, label); hover = can && ui.Hover(c); ui.Rect(c, hover ? Ui.Mix(Ui.Ink2, Ui.Gold, .25f) : Ui.Ink2, a, 10); ui.Frame(c, Ui.Gold, a * (hover ? .95f : can ? .42f : .15f), 10, hover ? 2.2f : 1.5f); x = c.X + 12 * s; if (key != "") x += ui.Key(key, new(x, c.Y + 9 * s), a * (can ? 1 : .6f)) + 8 * s; return can && ui.Press(c); }
    Box Grid(Box p, int i, int cols, int rows, float h = 226) { float s = ui.S, w = (p.W / s - 2 * Gap - (cols - 1) * 8) / cols, ch = (h - (rows - 1) * 7) / rows; return new Box(p.X + (Gap + i % cols * (w + 8)) * s, p.Y + (12 + i / cols * (ch + 7)) * s, w * s, ch * s); }
    void TeamMenu(Battle b, Box p, float a)
    {
        float s = ui.S; int n = Math.Min(6, g.Save.Team.Count); var bench = b.Bench().ToHashSet(); bool rooted = !b.MustSwap && Has(b.At(0, b.Slot).V, Status.Rooted); int took = b.Plan[1 - b.Slot] is { Type: ActionType.Swap } q ? q.Index : -1;
        for (int i = 0; i < n; i++)
        {
            var k = g.Save.Team[i]; var sp = GameData.GetSpecies(k.Species); var (hp, max) = b.HpOf(i); bool here = b.Spots[0].Any(z => z.On && z.V.TeamIndex == i), can = bench.Contains(i) && i != took && !rooted; string state = hp <= 0 ? "Worn out" : here ? "Already out here" : i == took ? "On its way in" : rooted ? "Can't swap while Rooted" : $"{hp} / {max}"; var c = Grid(p, i, 3, 2); float ma = a * (can ? 1 : .6f);
            if (Cell(c, $"kith {i + 1}", $"{i + 1}", can, a, out _, out float x)) { g.Choose(i); return; } var pic = new Box(c.X + 6 * s, c.Y + 34 * s, 62 * s, 62 * s); ui.Portrait(pic, k.Species, k.Prismatic, 330 + i, ma); string lv = $"Lv. {(b.Kind == BattleKind.Duel ? 50 : k.Level)}"; ui.TextFit(KithFactory.DisplayName(k), new(x, c.Y + 9 * s), 18, (c.Max.X - x - ui.Measure(lv, 16).X) / s - 22, Ui.Cream, ma); ui.Text(lv, new(c.Max.X - 12 * s, c.Y + 11 * s), 16, Ui.Gold, ma, 1);
            float bx = c.X + 76 * s, bw = c.Max.X - bx - 12 * s; ui.Bar(new Box(bx, c.Y + 38 * s, bw, 10 * s), hp / (float)Math.Max(1, max), Ui.HpColor(hp / (float)Math.Max(1, max)), ma); if (b.Engine is { } e && i < e.TeamSize(0)) { var (sn, sm) = e.MemberStamina(0, i); ui.Bar(new Box(bx, c.Y + 53 * s, bw, 6 * s), hp > 0 ? sn / (float)Math.Max(1, sm) : 0, Sta, ma); } float ty = c.Y + 72 * s, ex = bx; ui.Element(sp.Primary, new(ex + 9 * s, ty + 9 * s), 9, ma); ex += 24 * s; if (sp.Secondary != Element.None) { ui.Element(sp.Secondary, new(ex + 9 * s, ty + 9 * s), 9, ma); ex += 24 * s; }
            ui.TextFit(state, new(c.Max.X - 12 * s, ty), 15, (c.Max.X - ex) / s - 18, hp <= 0 ? Ui.Red : Ui.Cream, hp <= 0 ? a * .85f : ma, 1);
        }
        if (!b.MustSwap) Back(p, a); else if (b.Slot == 1 && b.Plan[0] is not null) { if (ui.Button(Foot(p, 0, 1), "Change the first one", true, Mine, 17, false, "9", "", a)) g.Choose(8); } else ui.Text("Press a number, or click one", new(p.Mid.X, p.Max.Y - 42 * s), 16, Ui.Dim, a, .5f);
    }
    /// <summary>What an item would do for one of your two, and whether it would do anything.</summary>
    (string Text, bool Good) Help(Battle b, string item, int slot)
    {
        var v = b.At(0, slot).V; if (item == "salve") return v.Hp >= v.MaxHp ? ("Vigor is full", false) : ($"Vigor {v.Hp} to {Math.Min(v.MaxHp, v.Hp + v.MaxHp / 2)}", true); var bad = v.Conditions.Where(c => BattleEngine.Harmful(c.Status)).Select(c => Ui.StatusName(c.Status)).ToList(); int sta = Math.Min(v.MaxStamina - v.Stamina, v.MaxStamina / 2); if (bad.Count == 0 && sta <= 0) return ("Doesn't need it", false); return (string.Join(", ", new[] { bad.Count > 0 ? "Clears " + string.Join(" and ", bad) : "", sta > 0 ? $"+{sta} stamina" : "" }.Where(t => t != "")), true);
    }
    void ItemMenu(Battle b, Box p, float a)
    {
        float s = ui.S; int n = KithGame.Items.Length; for (int i = 0; i < n; i++)
        {
            string key = KithGame.Items[i]; var it = ItemOf(key); int have = g.Save.Items.GetValueOrDefault(key), left = have - b.Plan.Count(q => q?.Type == ActionType.Item && q.Item == key); var c = Grid(p, i, n, 1); int down = -1; if (key == "starbell") for (int j = 0; j < g.Save.Team.Count && j < 6 && down < 0; j++) if (b.HpOf(j).Hp <= 0) down = j; bool any = key == "starbell" ? down >= 0 : Enumerable.Range(0, 2).Any(j => b.At(0, j).On && Help(b, key, j).Good), can = left > 0 && any; float ma = a * (can ? 1 : .6f);
            if (Cell(c, $"item {i + 1}", $"{i + 1}", can, a, out _, out float x)) { g.Choose(i); return; } ui.Portrait(new Box(c.X + 6 * s, c.Y + 38 * s, 70 * s, 70 * s), ItemModel(key), false, 340 + i, ma); string count = left > 0 ? $"{left} left" : "None left"; ui.TextFit(it.Name, new(x, c.Y + 9 * s), 19, (c.Max.X - x - ui.Measure(count, 16).X) / s - 22, Ui.Cream, ma); ui.Text(count, new(c.Max.X - 12 * s, c.Y + 11 * s), 16, left > 0 ? Ui.Gold : Ui.Red, ma, 1); ui.Para(it.Description, new(c.X + 84 * s, c.Y + 42 * s), 15, c.W - 96 * s, Ui.Dim, ma, 4, 0, 1.18f);
            ui.Rect(new Box(c.X + 12 * s, c.Y + 118 * s, c.W - 24 * s, 1 * s), Ui.Gold, a * .3f); float y = c.Y + 126 * s; if (key == "starbell") ui.Para(down < 0 ? "Nobody needs waking." : $"Wakes {KithFactory.DisplayName(g.Save.Team[down])} with {Math.Max(1, b.HpOf(down).Max / 2)} Vigor. It joins your bench.", new(c.X + 13 * s, y), 15, c.W - 26 * s, down < 0 ? Ui.Dim : Ui.Green, ma, 3, 0, 1.18f);
            else for (int j = 0; j < 2; j++) if (b.At(0, j).On) { var (t, good) = Help(b, key, j); ui.TextFit(b.At(0, j).V.Name, new(c.X + 13 * s, y), 15, c.W / s - 26, Ui.Cream, ma); ui.TextFit(t, new(c.X + 13 * s, y + 18 * s), 15, c.W / s - 26, good ? Ui.Green : Ui.Dim, ma); y += 41 * s; }
        }
        Back(p, a);
    }
    public static int ItemModel(string key) => KithModels.Pickup + key switch { "salve" => 2, "tonic" => 3, _ => 4 };
    void LanternMenu(Battle b, Box p, float a)
    {
        float s = ui.S; var all = g.Shown; bool more = g.Carried.Count > 8; int n = all.Count, rows = n > 6 || more ? 3 : 2; if (more) { var c = Grid(p, n, 3, rows); if (Cell(c, "more lanterns", "8", true, a, out _, out float mx)) { g.Choose(7); return; } ui.Text($"More lanterns, page {g.LanternPage + 1} of 2", new(mx, c.Y + 11 * s), 17, Ui.Cream, a); }
        for (int i = 0; i < n; i++)
        {
            var l = all[i]; int left = g.Save.Items[l.Key] - b.Plan.Count(q => q?.Type == ActionType.Lantern && q.Item == l.Key); bool can = left > 0; var c = Grid(p, i, 3, rows); float ma = a * (can ? 1 : .55f), ic = c.H / s - 8; if (ic > 74) ic = 74; bool pick = Cell(c, $"lantern {i + 1}", "", can, a, out _, out _); var pic = new Box(c.X + 6 * s, c.Mid.Y - ic / 2 * s, ic * s, ic * s); ui.D.AddCircleFilled(pic.Mid, ic * .42f * s, Ui.C(l.Colour, ma * .2f), 24); ui.Portrait(pic, KithModels.LanternModel(l.Key), false, 350 + i, ma);
            float x = pic.Max.X + 8 * s, y = c.Y + (rows == 3 ? 7 : 11) * s; x += ui.Key($"{i + 1}", new(x, y), ma) + 8 * s; string count = $"x{left}"; ui.TextFit(l.Name, new(x, y + 2 * s), 17, (c.Max.X - x - ui.Measure(count, 16).X) / s - 20, Ui.Cream, ma); ui.Text(count, new(c.Max.X - 12 * s, y + 3 * s), 16, can ? Ui.Gold : Ui.Red, ma, 1); if (rows == 2) ui.Para(l.Description, new(pic.Max.X + 8 * s, y + 28 * s), 14, c.Max.X - pic.Max.X - 20 * s, Ui.Dim, ma, 2, 0, 1.15f);
            float ox = pic.Max.X + 8 * s, oy = c.Max.Y - (rows == 3 ? 31 : 29) * s, wide = (c.Max.X - ox - 8 * s) / s; int foes = b.Spots[1].Count(q => q.On); for (int t = 2; t < 4; t++) if (b.Target(t).On) { OddsOf(b, l.Key, t, new(ox, oy), wide / foes, foes == 1 ? 0 : 352 + i * 2 + t + 10, ma); ox += wide / foes * s; }
            if (pick) { g.Choose(i); return; }
        }
        Back(p, a);
    }
    void OddsOf(Battle b, string key, int target, Vector2 at, float w, int face, float a)
    {
        var v = b.Target(target).V; string no = NoLantern(b, v); float s = ui.S; if (face > 0) { ui.Portrait(new Box(at.X - 3 * s, at.Y - 4 * s, 28 * s, 28 * s), v.Species, v.Prismatic, face, a); at.X += 27 * s; w -= 29; } if (no != "") { ui.TextFit("Too strong yet", at, 15, w, Ui.Red, a); return; } if (b.Engine is not { } e) return; float c = e.Chance(key, target); var (word, col) = Odds(c); string pc = Percent(c); float room = ui.Measure($"{word}, {pc}", 16).X / s; ui.TextFit(room <= w * 1.18f ? $"{word}, {pc}" : pc, at, 16, w, col, a);
    }
    void AimMenu(Battle b, Box p, float a, List<int> at)
    {
        float s = ui.S; if (b.Pending is not { } act) return; int n = Math.Max(2, at.Count); for (int i = 0; i < at.Count; i++)
        {
            int t = at[i]; var v = b.Target(t).V; var sp = GameData.GetSpecies(v.Species); var c = Grid(p, i, n, 1, 200); bool pick = Cell(c, $"aim {i + 1}", $"{i + 1}", true, a, out bool h, out float x); if (h) overAim = t; if (wasAim == t) ui.Frame(c, Ui.Gold, a, 10, 3); ui.Portrait(new Box(c.X + 8 * s, c.Y + 38 * s, 150 * s, 150 * s), v.Species, v.Prismatic, 380 + i, a, false, h); ui.TextFit(v.Name, new(x, c.Y + 10 * s), 20, (c.Max.X - x) / s - 90, Ui.Cream, a); ui.Text($"Lv. {v.Level}", new(c.Max.X - 13 * s, c.Y + 13 * s), 16, Ui.Gold, a, 1); float lx = c.X + 168 * s, y = c.Y + 44 * s, w = (c.Max.X - lx) / s - 14;
            ui.TextFit(t < 2 ? $"Yours, {Ui.Elements(sp)}" : Ui.Elements(sp), new(lx, y), 16, w, t < 2 ? Mine : Ui.Dim, a); ui.Bar(new Box(lx, y + 28 * s, w * s, 14 * s), b.Target(t).Hp, Ui.HpColor(b.Target(t).Hp), a, 0, (Bite(b, t)?.Loss ?? 0) / (float)Math.Max(1, v.MaxHp)); y += 56 * s;
            if (act.Type == ActionType.Lantern) { string no = NoLantern(b, v); float ch = b.Engine?.Chance(act.Item, t) ?? 0; var (word, col) = Odds(ch); ui.TextFit(no != "" ? no : $"{word}, {Percent(ch)}", new(lx, y), 23, w, no != "" ? Ui.Red : col, a); ui.Para(no != "" ? "Earn another sigil first." : $"With a {Lanterns.Get(act.Item).Name}. Less Vigor and bad conditions help.", new(lx, y + 32 * s), 15, w * s, Ui.Dim, a, 3, 0, 1.18f); }
            else if (act.Type == ActionType.Item) { var (text, good) = Help(b, act.Item, t); ui.Para(text, new(lx, y), 19, w * s, good ? Ui.Green : Ui.Dim, a, 3, 0, 1.2f); }
            else if (Showing(b) is { } m) { if (Bite(b, t) is { } bite) { ui.TextFit(bite.Words, new(lx, y), 23, w, bite.Col, a); float suit = Suits(b, b.Slot, m.Index, m.M, t); var (vt, vc, _) = Ui.Verdict(suit); ui.Para(suit > 1.1f ? $"{vt}, a weak spot" : suit is < .9f and > .01f ? $"{vt}, it resists {m.M.Element}" : suit <= .01f ? $"{m.M.Element} can't hurt it" : "Neither strong nor weak", new(lx, y + 32 * s), 16, w * s, vc, a, 2, 0, 1.18f); } else ui.Para(m.M.Description, new(lx, y), 16, w * s, Ui.Cream, a, 4, 0, 1.2f); }
            if (pick) { g.Choose(i); return; }
        }
        Back(p, a);
    }
}
