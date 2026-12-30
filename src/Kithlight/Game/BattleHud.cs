using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models;
namespace Kithlight.Game;

/// <summary>The battle screen: four plates, a line of text, and what to do next.</summary>
public sealed partial class Hud
{
    void Plate(Battle b, int side, int slot, Box line)
    {
        var p = b.At(side, slot); var v = p.V; if (v.Species == 0 || !p.On) return; float s = ui.S, w = 300 * s, al = battle, h = (v.Conditions.Count > 0 || v.Steps.Any(n => n != 0) ? 108 : 80) * s; Box r;
        if (side == 0) r = new Box(slot == 0 ? line.X : line.Max.X - w, line.Y - 10 * s - h, w, h); else { float mid = ui.Origin.X + ui.Screen.X / 2; r = new Box(mid + (slot == 0 ? -w - 12 * s : 12 * s), ui.Origin.Y + 70 * s, w, h); }
        var sp = GameData.GetSpecies(v.Species); ui.Panel(r, al, side == 0 ? Ui.Gold : Ui.Red, 12, $"plate {side}{slot}"); if (side == 0 && b.Choosing && b.Slot == slot) ui.Frame(r, Ui.Gold, al, 12, 3); ui.Element(sp.Primary, new(r.X + 21 * s, r.Y + 21 * s), 11, al); float nx = 38; if (sp.Secondary != Element.None) { ui.Element(sp.Secondary, new(r.X + 46 * s, r.Y + 21 * s), 11, al); nx = 63; }
        ui.TextFit(v.Name, new(r.X + nx * s, r.Y + 9 * s), 20, 300 - nx - 72, v.Prismatic ? 0xFFE9A8 : Ui.Cream, al); ui.Text($"Lv. {v.Level}", new(r.Max.X - 14 * s, r.Y + 12 * s), 17, Ui.Gold, al, 1); ui.Bar(new Box(r.X + 13 * s, r.Y + 36 * s, w - 26 * s, 13 * s), p.Hp, Ui.HpColor(p.Hp), al, p.Ghost); ui.Bar(new Box(r.X + 13 * s, r.Y + 54 * s, w - 26 * s, 8 * s), p.Stamina, 0x5FA8E8, al);
        float cx = r.X + 13 * s, cy = r.Y + 74 * s; foreach (var c in v.Conditions) cx += ui.Chip($"{Ui.StatusName(c.Status)} {c.Turns}", new(cx, cy), Ui.StatusColor(c.Status), al) + 5 * s;
    }
    void DrawBattle(Battle b)
    {
        float was = ui.Fit(BarW + 24, 700), s = ui.S, al = battle, w = BarW, x = (ui.Wide - w) / 2, y = ui.Tall - BarH - 24; var line = ui.At(x, y - 54, w, 44); for (int side = 0; side < 2; side++) for (int i = 0; i < 2; i++) Plate(b, side, i, line); ui.Mark(line, "message", al); ui.Rect(line, Ui.Ink, al * .92f, 12);
        string who = b.At(0, b.Slot).V.Name, msg = !b.Choosing ? b.Line : b.MustSwap ? "Who steps in next?" : b.Menu switch { BattleMenu.Team => $"Who takes over from {who}?", BattleMenu.Items => "Use which item?", BattleMenu.Lanterns => "Which lantern?", BattleMenu.Aim => "Who is it for?", _ => $"What will {who} do?" }; ui.TextFit(msg, new(line.Mid.X, line.Y + 9 * s), 21, w - 40, Ui.Cream, al, .5f);
        if (cmd > .03f && b.Choosing) { float on = al * cmd; var p = ui.At(x, y, w, BarH); ui.Solid(p, "commands"); ui.Panel(p, on, Ui.Gold, 16, "commands"); foreach (var (i, text, can) in Lines(b)) { var c = new Box(p.X + (16 + i % 3 * 370) * s, p.Y + (14 + i / 3 * 76) * s, 360 * s, 68 * s); if (ui.Button(c, text, can, Ui.Gold, 17, false, $"{i + 1}", "", on)) { g.Choose(i); break; } } } ui.S = was;
    }
    IEnumerable<(int, string, bool)> Lines(Battle b)
    {
        int slot = b.Slot; if (b.Menu == BattleMenu.Moves)
        {
            var k = b.KithAt(slot); for (int i = 0; i < 4 && k is not null && i < k.Moves.Count; i++) { var m = GameData.GetMove(k.Moves[i]); int hold = b.At(0, slot).V.Holds?.ElementAtOrDefault(i) ?? 0; yield return (i, $"{m.Name}, {m.Stamina} stamina{(hold > 0 ? $", in {hold}" : "")}", hold == 0 && !b.At(0, slot).V.Spent); }
            yield return (4, "Rest", true); yield return (5, "Lanterns", b.Kind == BattleKind.Wild && g.Carried.Count > 0); yield return (6, "Swap kith", b.Bench().Any()); yield return (7, "Items", b.Kind != BattleKind.Duel); yield return (8, slot == 1 && b.Plan[0] is not null ? "Back" : b.Kind == BattleKind.Duel ? "Give up" : "Leave", true); yield break;
        }
        if (b.Menu == BattleMenu.Team) { var can = b.Bench().ToHashSet(); for (int i = 0; i < g.Save.Team.Count && i < 6; i++) { var (hp, max) = b.HpOf(i); yield return (i, $"{KithFactory.DisplayName(g.Save.Team[i])}, {hp} of {max}", can.Contains(i)); } }
        else if (b.Menu == BattleMenu.Items) for (int i = 0; i < KithGame.Items.Length; i++) yield return (i, $"{Shop.Items.First(q => q.Key == KithGame.Items[i]).Name} x{g.Save.Items.GetValueOrDefault(KithGame.Items[i])}", g.Save.Items.GetValueOrDefault(KithGame.Items[i]) > 0);
        else if (b.Menu == BattleMenu.Lanterns) for (int i = 0; i < g.Carried.Count && i < 8; i++) yield return (i, $"{g.Carried[i].Name} x{g.Save.Items[g.Carried[i].Key]}", true); else { var at = g.AimSpots(b); for (int i = 0; i < at.Count; i++) yield return (i, b.Target(at[i]).V.Name, true); } if (!b.MustSwap) yield return (8, "Back", true);
    }
}
