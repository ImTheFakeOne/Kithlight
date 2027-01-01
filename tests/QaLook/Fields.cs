using System.Numerics; using System.Text.Json; using Dalamud.Bindings.ImGui; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game;
static unsafe partial class Play
{
    public static void Fields()
    {
        // Battles in the middle of a field, ended in every way there is. The growth has to lie down and get up again without a jump, and nothing may throw.
        Start(4); cfg.WildKith = 1; int bad = 0; foreach (string how in new[] { "flee", "zone", "logout", "leave", "suspend", "simple", "abandon and back" })
        {
            h.Ready = true; h.Suspended = false; layer.Working = true; if (!g.Active) g.Enter(); foreach (var k in g.Save.Team) KithFactory.Heal(k); h.Territory = 148; var t = Thickets.In(148).First(s => s.Rank == 0 && s.Thicket.Radius > 7).Thicket; h.PlayerPos = new(t.X, 0, t.Z); int err = 0; float jump = 0, least = 1; float[]? key = null; float was = 1; bool any = false; string said = "";
            void F() { try { Frame(1 / 60f); } catch (Exception e) { if (err++ == 0) said = e.GetType().Name + " " + e.StackTrace?.Split('\n')[0].Trim(); } float now = 1; bool on = false; if (g.Active && layer.Working && !h.Suspended && layer.Last is { } f) foreach (var x in f.Thickets) { if (!float.IsFinite(x.Height + x.From.X + x.From.Z + x.Alpha)) err++; if (x.Shape.Id == t.Id) { now = x.Height; on = true; key = x.Ground; } } if (on && any) jump = MathF.Max(jump, MathF.Abs(now - was)); if (on) { was = now; least = MathF.Min(least, now); } any = on; }
            for (int i = 0; i < 1500 && (key is null || g.Wild.Count == 0 || !g.Free); i++) { if (g.Talk is not null) h.Down.Add(GameKey.Interact); F(); } jump = 0; if (g.Battle is null) { if (g.Wild.Count > 0) typeof(KithGame).GetMethod("StartWild", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(g, [g.Wild.OrderBy(w => Vector3.Distance(w.A.Pos, h.PlayerPos)).First()]); } bool fought = g.Battle is not null;
            for (int i = 0; i < 240 && !(g.Battle is { Choosing: true } && i > 90); i++) F(); float low = least; switch (how) { case "flee": for (int i = 0; i < 2400 && g.Battle is not null; i++) { if (i % 20 == 0) h.Down.Add(GameKey.D9); F(); } break; case "zone": h.Territory = 134; break; case "logout": h.Ready = false; break; case "leave": g.Leave(); break; case "suspend": h.Suspended = true; break; case "simple": layer.Working = false; break; default: g.Leave(); g.Enter(); break; }
            for (int i = 0; i < 200; i++) F(); bool gone = g.Battle is null; string state = $"battle over {gone}"; if (how == "suspend") { h.Suspended = false; for (int i = 0; i < 2400 && g.Battle is not null; i++) { if (i % 20 == 0) h.Down.Add(GameKey.D9); F(); } gone = g.Battle is null; } if (how == "simple") { layer.Working = true; for (int i = 0; i < 2400 && g.Battle is not null; i++) { if (i % 20 == 0) h.Down.Add(GameKey.D9); F(); } gone = g.Battle is null; }
            h.Ready = true; if (!g.Active) g.Enter(); h.Territory = 148; h.PlayerPos = new(t.X, 0, t.Z); any = false; for (int i = 0; i < 700; i++) F(); bool ok = fought && gone && err == 0 && jump < .05f && low < .4f && (g.Battle is not null || was > .99f); if (!ok) bad++; Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {how}: fought {fought}, grass down to {low:0.00}, most in one frame {jump:0.000}, up again to {was:0.00}, {state} then {gone}, faults {err} {said}, team {g.Save.Team.Count}");
        }
        Console.WriteLine(bad == 0 ? "fields ALL PASS" : $"fields {bad} FAILED");
    }
    public static void Plates()
    {
        foreach (var s in GameData.AllSpecies) { var m = KithModels.Get(s.No); var b = Body.Of(m); float top = m.Tall, gap = top - b.High; if (m.Hover > 0 || MathF.Abs(gap) > .12f * m.Height) Console.WriteLine($"{s.No,3} {s.Name,-13} hover {m.Hover:0.00} label {top:0.00}, body up to {b.High:0.00}, gap {gap:0.00}{(MathF.Abs(gap) > .15f * m.Height + .05f ? "  <--" : "")}"); }
    }
    public static void Old(string file) { var d = SaveStore.Load(file); Console.WriteLine($"{Path.GetFileName(file)}: started {d.Started}, {d.Team.Count}+{d.Den.Count} kith ({string.Join(" ", d.Team.Concat(d.Den).Select(k => $"{k.Species}/{k.Level}/{k.Xp}"))}), glimmer {d.Glimmer}, sigils {d.SigilCount}, items {string.Join(",", d.Items.OrderBy(x => x.Key).Select(x => x.Key + x.Value))}"); }
}
