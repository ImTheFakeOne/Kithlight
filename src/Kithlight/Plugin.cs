using Dalamud.Game.Command; using Dalamud.Plugin; using Dalamud.Plugin.Services; using Kithlight.Game;
namespace Kithlight;

public sealed class Plugin : IDalamudPlugin
{
    readonly DalamudHost host; readonly KithGame game; readonly Settings cfg; readonly Steady clock = new(); int trouble; bool triedAuto;
    public Plugin(IDalamudPluginInterface pi)
    {
        pi.Create<Svc>(); string dir = pi.ConfigDirectory.FullName, settings = Path.Combine(dir, "settings.json"); cfg = Settings.Load(settings, pi.AssemblyLocation.Directory is { } d ? Path.Combine(d.FullName, "world.json") : null); host = new DalamudHost(cfg, () => cfg.Save(settings)); try { game = new KithGame(host, cfg, dir); } catch { host.Dispose(); throw; }
        foreach (var c in new[] { "/kith", "/kithlight" }) Svc.Commands.AddHandler(c, new CommandInfo((_, a) => Command(a)) { HelpMessage = "Turn Kithlight on or off. \"/kith render\" tells how kith are being drawn, for bug reports", ShowInHelp = c == "/kith" });
        Svc.Framework.Update += Tick; pi.UiBuilder.Draw += Draw; pi.UiBuilder.OpenMainUi += Toggle; pi.UiBuilder.OpenConfigUi += Config;
    }
    /// <summary>"render" tells how kith are drawn. "render scene" draws inside the scene, before the upscaler ("render scene 2": after its second pass on the lit picture), "render inside" on the finished picture again. "render frame" logs one whole frame, taken while the camera turns. "render camera 0", "1", "2" or "3" picks a camera by hand, "auto" goes back to the picture's own. "render inside", "top", "simple" or "auto" sets the way of drawing until the plugin is loaded again. "travel" tells what is open, what was refused last and whether each travel hook listens. "thickets" tells which stand near you, and why others don't.</summary>
    void Command(string args)
    {
        var a = args.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries); if (a.Length == 0) { Toggle(); return; } if (a[0] is "travel" or "thickets") { foreach (var line in a[0] == "travel" ? host.TravelReport() : game.Wilds.Report()) { Svc.Chat.Print("Kithlight: " + line); Svc.Log.Information(line); } return; } if (a[0] != "render") { Svc.Chat.Print("Kithlight: /kith turns it on or off, /kith render tells how kith are drawn."); return; }
        if (a.Length > 1 && a[1] == "frame") { host.Layer.TapeFrame(); Svc.Chat.Print("Kithlight: turn the camera slowly for some seconds. One frame is written to /xllog while you do, or after ten seconds."); return; } if (a.Length > 2 && a[1] == "camera") host.Layer.ForceCamera(int.TryParse(a[2], out int n) ? n : -1);
        if (a.Length > 1 && a[1] == "scene") { host.Layer.Inside(true, a.Length > 2 && int.TryParse(a[2], out int k) ? k - 1 : -1); Svc.Chat.Print("Kithlight: ours is drawn inside FFXIV's scene as soon as it is known where, in some seconds, until the plugin is loaded again. /kith render inside goes back to drawing on the finished picture, /kith render tells what became of it."); return; }
        if (a.Length > 1 && a[1] is ("inside" or "auto" or "top" or "simple")) host.Layer.Inside(false, -1);
        if (a.Length > 1 && Array.IndexOf(["auto", "inside", "top", "simple"], a[1]) is >= 0 and var way) { host.Layer.Force(way); Svc.Chat.Print($"Kithlight: {(way == 0 ? "it picks the way of drawing by itself again" : $"kith are drawn the \"{a[1]}\" way until the plugin is loaded again. /kith render auto ends that")}. Wait some seconds, then /kith render tells what became of it."); return; }
        foreach (var line in host.Layer.Report()) { Svc.Chat.Print("Kithlight: " + line); Svc.Log.Information(line); }
    }
    void Toggle() { trouble = 0; if (!game.Active && !Svc.Client.IsLoggedIn) { Svc.Log.Information("Log in to a character first."); return; } host.Refresh(true); if (game.Active || game.Waking) game.Toggle(); else game.Enter(Explain); }
    void Explain() { if (!game.Active && game.Trouble != "") Svc.Chat.PrintError("Kithlight: " + game.Trouble); }
    void Config() { void Show() { if (game.Active && game.Save.Started) game.Satchel.Show(Page.Settings); } if (game.Active) { Show(); return; } if (game.Waking) return; trouble = 0; if (!Svc.Client.IsLoggedIn) { Toggle(); return; } host.Refresh(true); game.Enter(() => { Explain(); Show(); }); }
    void Tick(IFramework f)
    {
        float dt = clock.Next(); long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); try { host.Refresh(game.Active); if (cfg.StartWithGame && !triedAuto && host.Ready && !host.Suspended) { triedAuto = true; if (!game.Active) game.Enter(Explain); } if (!Svc.Client.IsLoggedIn) triedAuto = false; game.Update(dt); while (Kithlight.Core.Models.KithModels.Troubles.TryDequeue(out var odd)) Svc.Log.Warning(odd); if (game.Active && game.Wilds.News() is { } news) Svc.Log.Information(news); if (game.Greens.Soon) _ = host.CardTook; if (game.Greens.News() is { } green) { Svc.Log.Information($"{green} Our tick {tickMean:F2} ms, {tickWorst:F1} at worst."); tickWorst = 0; } if (host.MapTrouble() is { } odd2) Svc.Log.Warning($"The ground of the meadow: {odd2}"); }
        catch (Exception e) { Fault(e); }
        double took = System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds; tickMean += (took - tickMean) * .02; tickWorst = Math.Max(tickWorst, took);
    }
    double tickMean, tickWorst;
    void Draw() { try { game.Draw(); } catch (Exception e) { Fault(e); } }
    /// <summary>If something keeps going wrong, hand FFXIV back rather than get in the way.</summary>
    void Fault(Exception e) { Svc.Log.Error(e, "Kithlight had a problem"); if (++trouble < 5) return; trouble = 0; try { game.Leave(); } catch (Exception x) { Svc.Log.Error(x, "Leaving failed"); } host.ShowNativeHud(true); Svc.Chat.PrintError("Kithlight ran into a problem and switched itself off. " + (game.Kept ? "Your progress is saved." : "The last moments could not be saved.") + " /xllog has the details."); }
    public void Dispose()
    {
        var pi = Svc.Pi; Svc.Framework.Update -= Tick; pi.UiBuilder.Draw -= Draw; pi.UiBuilder.OpenMainUi -= Toggle; pi.UiBuilder.OpenConfigUi -= Config; foreach (var c in new[] { "/kith", "/kithlight" }) Svc.Commands.RemoveHandler(c); try { game.Dispose(); } finally { host.Dispose(); } // The host holds the hook, so it goes whatever happens.
    }
}
