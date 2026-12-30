using Dalamud.Game.Command; using Dalamud.Plugin; using Dalamud.Plugin.Services; using Kithlight.Game;
namespace Kithlight;

public sealed class Plugin : IDalamudPlugin
{
    readonly DalamudHost host; readonly KithGame game; readonly Settings cfg; int trouble; bool triedAuto;
    public Plugin(IDalamudPluginInterface pi)
    {
        pi.Create<Svc>(); string dir = pi.ConfigDirectory.FullName, settings = Path.Combine(dir, "settings.json"); cfg = Settings.Load(settings, pi.AssemblyLocation.Directory is { } d ? Path.Combine(d.FullName, "world.json") : null); host = new DalamudHost(cfg, () => cfg.Save(settings)); game = new KithGame(host, cfg, dir);
        foreach (var c in new[] { "/kith", "/kithlight" }) Svc.Commands.AddHandler(c, new CommandInfo((_, _) => Toggle()) { HelpMessage = "Turn Kithlight on or off", ShowInHelp = c == "/kith" });
        Svc.Framework.Update += Tick; pi.UiBuilder.Draw += Draw; pi.UiBuilder.OpenMainUi += Toggle; pi.UiBuilder.OpenConfigUi += Config;
    }
    void Toggle() { trouble = 0; if (!game.Active && !Svc.Client.IsLoggedIn) { Svc.Log.Information("Log in to a character first."); return; } host.Refresh(true); game.Toggle(); Explain(); }
    void Explain() { if (!game.Active && game.Trouble != "") Svc.Chat.PrintError("Kithlight: " + game.Trouble); }
    void Config() { if (!game.Active) Toggle(); if (game.Active && game.Save.Started) game.Satchel.Show(Page.Settings); }
    void Tick(IFramework f)
    {
        try { host.Refresh(game.Active); if (cfg.StartWithGame && !triedAuto && host.Ready && !host.Suspended) { triedAuto = true; if (!game.Active) { game.Enter(); Explain(); } } if (!Svc.Client.IsLoggedIn) triedAuto = false; game.Update((float)f.UpdateDelta.TotalSeconds); }
        catch (Exception e) { Fault(e); }
    }
    void Draw() { try { game.Draw(); } catch (Exception e) { Fault(e); } }
    /// <summary>If something keeps going wrong, hand FFXIV back rather than get in the way.</summary>
    void Fault(Exception e) { Svc.Log.Error(e, "Kithlight had a problem"); if (++trouble < 5) return; trouble = 0; try { game.Leave(); } catch (Exception x) { Svc.Log.Error(x, "Leaving failed"); } host.ShowNativeHud(true); Svc.Chat.PrintError("Kithlight ran into a problem and switched itself off. Your progress is saved. /xllog has the details."); }
    public void Dispose()
    {
        var pi = Svc.Pi; Svc.Framework.Update -= Tick; pi.UiBuilder.Draw -= Draw; pi.UiBuilder.OpenMainUi -= Toggle; pi.UiBuilder.OpenConfigUi -= Config; foreach (var c in new[] { "/kith", "/kithlight" }) Svc.Commands.RemoveHandler(c); game.Dispose(); host.Dispose();
    }
}
