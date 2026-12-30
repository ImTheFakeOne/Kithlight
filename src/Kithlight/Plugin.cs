using Dalamud.Game.Command; using Dalamud.Plugin; using Dalamud.Plugin.Services; using Kithlight.Game;
namespace Kithlight;

public sealed class Plugin : IDalamudPlugin
{
    readonly DalamudHost host; readonly KithGame game; readonly Settings cfg; int trouble; bool triedAuto;
    public Plugin(IDalamudPluginInterface pi)
    {
        pi.Create<Svc>(); string dir = pi.ConfigDirectory.FullName, settings = Path.Combine(dir, "settings.json"); cfg = Settings.Load(settings, pi.AssemblyLocation.Directory is { } d ? Path.Combine(d.FullName, "world.json") : null); host = new DalamudHost(cfg, () => cfg.Save(settings)); try { game = new KithGame(host, cfg, dir); } catch { host.Dispose(); throw; }
        foreach (var c in new[] { "/kith", "/kithlight" }) Svc.Commands.AddHandler(c, new CommandInfo((_, a) => Command(a)) { HelpMessage = "Turn Kithlight on or off. \"/kith render\" tells how kith are being drawn, for bug reports", ShowInHelp = c == "/kith" });
        Svc.Framework.Update += Tick; pi.UiBuilder.Draw += Draw; pi.UiBuilder.OpenMainUi += Toggle; pi.UiBuilder.OpenConfigUi += Config;
    }
    /// <summary>"render" tells how kith are drawn. "render frame" also logs one whole frame. "render camera 0", "1", "2" or "auto" picks the camera by hand.</summary>
    void Command(string args)
    {
        var a = args.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries); if (a.Length == 0) { Toggle(); return; } if (a[0] != "render") { Svc.Chat.Print("Kithlight: /kith turns it on or off, /kith render tells how kith are drawn."); return; }
        if (a.Length > 1 && a[1] == "frame") { host.Layer.TapeFrame(); Svc.Chat.Print("Kithlight: one frame will be written to /xllog."); return; } if (a.Length > 2 && a[1] == "camera") host.Layer.ForceCamera(int.TryParse(a[2], out int n) ? n : -1);
        foreach (var line in host.Layer.Report()) { Svc.Chat.Print("Kithlight: " + line); Svc.Log.Information(line); }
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
        var pi = Svc.Pi; Svc.Framework.Update -= Tick; pi.UiBuilder.Draw -= Draw; pi.UiBuilder.OpenMainUi -= Toggle; pi.UiBuilder.OpenConfigUi -= Config; foreach (var c in new[] { "/kith", "/kithlight" }) Svc.Commands.RemoveHandler(c); try { game.Dispose(); } finally { host.Dispose(); } // The host holds the hook, so it goes whatever happens.
    }
}
