using Action = System.Action; using System.Numerics; using System.Runtime.InteropServices;
using Dalamud.Game.Addon.Lifecycle; using Dalamud.Game.ClientState.Conditions; using Dalamud.Game.ClientState.Keys; using Dalamud.Game.ClientState.Objects.Enums; using Dalamud.Game.ClientState.Objects.SubKinds; using Dalamud.Game.Config; using Dalamud.Interface.ManagedFontAtlas; using Dalamud.IoC; using Dalamud.Plugin; using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Control; using FFXIVClientStructs.FFXIV.Client.UI; using FFXIVClientStructs.FFXIV.Common.Component.BGCollision; using Lumina.Excel.Sheets; using Kithlight.Core.Models; using Kithlight.Game;

namespace Kithlight;

internal sealed class Svc
{
    [PluginService] public static IDalamudPluginInterface Pi { get; private set; } = null!; [PluginService] public static IClientState Client { get; private set; } = null!; [PluginService] public static IObjectTable Objects { get; private set; } = null!; [PluginService] public static ICondition Cond { get; private set; } = null!; [PluginService] public static IPlayerState Me { get; private set; } = null!;
    [PluginService] public static IKeyState Keys { get; private set; } = null!; [PluginService] public static IFramework Framework { get; private set; } = null!; [PluginService] public static ICommandManager Commands { get; private set; } = null!; [PluginService] public static IDataManager Data { get; private set; } = null!; [PluginService] public static IPluginLog Log { get; private set; } = null!; [PluginService] public static IGameConfig Config { get; private set; } = null!; [PluginService] public static IAddonLifecycle Addons { get; private set; } = null!; [PluginService] public static IChatGui Chat { get; private set; } = null!;
}

/// <summary>Reads the real FFXIV: your character, the camera, the ground and the interface. It never sends anything to the game's servers.</summary>
public sealed unsafe class DalamudHost : IGameHost, IDisposable
{
    readonly Mixer mixer; readonly Settings cfg; readonly Action saveCfg; readonly IFontAtlas atlas; readonly IFontHandle small, mid, big; readonly List<Passerby> others = new(); readonly HashSet<GameKey> pressed = new(); readonly bool[] was = new bool[16]; bool hudHidden, numbers, back, first = true; double scan; uint terr; bool isField; string zoneName = "", home = "", world = "";
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k); [DllImport("user32.dll")] static extern nint GetForegroundWindow();
    static readonly (GameKey K, VirtualKey V)[] Map = [(GameKey.Interact, VirtualKey.F), (GameKey.Satchel, VirtualKey.TAB), (GameKey.Back, VirtualKey.ESCAPE), (GameKey.D1, VirtualKey.KEY_1), (GameKey.D2, VirtualKey.KEY_2), (GameKey.D3, VirtualKey.KEY_3), (GameKey.D4, VirtualKey.KEY_4), (GameKey.D5, VirtualKey.KEY_5), (GameKey.D6, VirtualKey.KEY_6), (GameKey.D7, VirtualKey.KEY_7), (GameKey.D8, VirtualKey.KEY_8), (GameKey.D9, VirtualKey.KEY_9)];
    // FFXIV's own interface pieces that step aside. The chat log, cast bar and any window you open stay.
    static readonly string[] Hud = ["_ActionBar", "_ActionBar01", "_ActionBar02", "_ActionBar03", "_ActionBar04", "_ActionBar05", "_ActionBar06", "_ActionBar07", "_ActionBar08", "_ActionBar09", "_ActionBarEx", "_ActionCross", "_ActionDoubleCrossL", "_ActionDoubleCrossR", "_ParameterWidget", "_Exp", "_MainCross", "_MainCommand", "_Money", "_BagWidget", "_NaviMap", "_ToDoList", "ScenarioTree", "_DTR", "_PartyList", "_EnemyList", "_LimitBreak", "_Status", "_StatusCustom0", "_StatusCustom1", "_StatusCustom2", "_StatusCustom3", "_TargetInfo", "_TargetInfoMainTarget", "_TargetInfoBuffDebuff", "_TargetInfoCastBar", "_FocusTargetInfo", "NamePlate", "_AreaText", "_LocationTitle", "_LocationTitleShort"];

    public DalamudHost(Settings cfg, Action saveCfg)
    {
        this.cfg = cfg; this.saveCfg = saveCfg; mixer = new Mixer(m => Svc.Log.Warning(m)); atlas = Svc.Pi.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.Async, false, "Kithlight"); IFontHandle F(float px) => atlas.NewDelegateFontHandle(e => e.OnPreBuild(t => t.AddDalamudDefaultFont(px))); small = F(20); mid = F(32); big = F(54);
        Svc.Addons.RegisterListener(AddonEvent.PreDraw, Hud, OnHudDraw); if (cfg.MusicMutedByUs) MuteGame(false);
    }
    public void Dispose() { Svc.Addons.UnregisterListener(OnHudDraw); ShowNativeHud(true); MuteGame(false); mixer.Dispose(); small.Dispose(); mid.Dispose(); big.Dispose(); atlas.Dispose(); }

    public bool Ready => Svc.Client.IsLoggedIn && Svc.Objects.LocalPlayer is not null || Svc.Client.IsLoggedIn && Svc.Cond.Any(ConditionFlag.BetweenAreas, ConditionFlag.BetweenAreas51) && home != "";
    public string Name { get; private set; } = ""; public string HomeWorld => home; public string CurrentWorld => world; public uint Territory => Svc.Client.TerritoryType; public uint Instance => Svc.Client.Instance; public bool FieldZone => isField; public string ZoneName => zoneName;
    public Vector3 PlayerPos { get; private set; } public float PlayerRot { get; private set; } public float PlayerHeight { get; private set; } = 1.75f; public bool Mounted => Svc.Cond.Any(ConditionFlag.Mounted, ConditionFlag.RidingPillion, ConditionFlag.InFlight); public bool Typing { get; private set; } public float EorzeaHour { get; private set; } = 12; public Vector3? Aetheryte { get; private set; } public Vector4 ChatRect { get; private set; } public IReadOnlyList<Passerby> Others => others;
    public bool Suspended => Svc.Objects.LocalPlayer is null || Svc.Client.IsPvP || Svc.Client.IsGPosing || Svc.Cond.Any(ConditionFlag.InCombat, ConditionFlag.BoundByDuty, ConditionFlag.BoundByDuty56, ConditionFlag.BoundByDuty95, ConditionFlag.BetweenAreas, ConditionFlag.BetweenAreas51, ConditionFlag.OccupiedInCutSceneEvent, ConditionFlag.WatchingCutscene, ConditionFlag.WatchingCutscene78, ConditionFlag.Occupied, ConditionFlag.OccupiedInEvent, ConditionFlag.OccupiedInQuestEvent, ConditionFlag.Occupied33, ConditionFlag.Occupied38, ConditionFlag.Occupied39, ConditionFlag.OccupiedSummoningBell, ConditionFlag.Crafting, ConditionFlag.PreparingToCraft, ConditionFlag.Gathering, ConditionFlag.Unconscious, ConditionFlag.Diving);

    /// <summary>Called once per game tick, before Kithlight thinks.</summary>
    public void Refresh(bool active)
    {
        if (Svc.Objects.LocalPlayer is { } me) { PlayerPos = me.Position; PlayerRot = me.Rotation; Name = me.Name.TextValue; home = me.HomeWorld.ValueNullable?.Name.ExtractText() ?? ""; world = me.CurrentWorld.ValueNullable?.Name.ExtractText() ?? ""; }
        if (Svc.Client.TerritoryType != terr) { terr = Svc.Client.TerritoryType; var t = Svc.Data.GetExcelSheet<TerritoryType>().GetRowOrDefault(terr); isField = t?.TerritoryIntendedUse.RowId == 1; zoneName = t?.PlaceName.ValueNullable?.Name.ExtractText() ?? ""; Aetheryte = null; scan = 0; }
        if (!active) { pressed.Clear(); return; }
        var fw = FFXIVClientStructs.FFXIV.Client.System.Framework.Framework.Instance(); if (fw != null) EorzeaHour = fw->ClientTime.EorzeaTime / 3600f % 24; double now = Environment.TickCount64 / 1000.0;
        if (now > scan) { scan = now + .5; Vector3? best = null; foreach (var o in Svc.Objects) if (o.ObjectKind == ObjectKind.Aetheryte && (best is null || Vector3.DistanceSquared(o.Position, PlayerPos) < Vector3.DistanceSquared(best.Value, PlayerPos))) best = o.Position; Aetheryte = best; PlayerHeight = Svc.Me.Race.RowId switch { 2 => 2.0f, 3 => 1.0f, 4 => 1.65f, 5 => 2.15f, 6 => 1.8f, 7 => 2.05f, 8 => 1.95f, _ => 1.75f }; var c = RaptureAtkUnitManager.Instance()->GetAddonByName("ChatLog"); ChatRect = c != null && c->IsVisible ? new(c->X, c->Y, c->X + c->GetScaledWidth(true), c->Y + c->GetScaledHeight(true)) : default; }
        others.Clear(); foreach (var o in Svc.Objects.PlayerObjects) if (o is IPlayerCharacter p && p.Address != Svc.Objects.LocalPlayer?.Address) others.Add(new(p.Name.TextValue, p.HomeWorld.ValueNullable?.Name.ExtractText() ?? "", p.Position, p.Rotation)); ReadKeys();
    }
    void ReadKeys()
    {
        pressed.Clear(); var atk = RaptureAtkModule.Instance(); Typing = atk != null && atk->IsTextInputActive() || Dalamud.Bindings.ImGui.ImGui.GetIO().WantTextInput; bool front = GetForegroundWindow() == Svc.Pi.UiBuilder.WindowHandlePtr, mod = GetAsyncKeyState(0x11) < 0 || GetAsyncKeyState(0x12) < 0;
        for (int i = 0; i < Map.Length; i++) { var (k, v) = Map[i]; bool want = !Suspended && !Typing && !mod && (k is GameKey.Interact or GameKey.Satchel || k == GameKey.Back && back || k >= GameKey.D1 && numbers), down = front && GetAsyncKeyState((int)v) < 0; if (want) { if (down && !was[i] && !first) pressed.Add(k); if (Svc.Keys.IsVirtualKeyValid(v)) Svc.Keys[v] = false; } was[i] = down; } first = false;
    }
    public void WantKeys(bool n, bool b) { numbers = n; back = b; } public bool Pressed(GameKey k) => pressed.Remove(k);

    public RenderView View
    {
        get
        {
            var m = Control.Instance()->ViewProjectionMatrix; var d = FFXIVClientStructs.FFXIV.Client.Graphics.Kernel.Device.Instance(); var vp = Dalamud.Bindings.ImGui.ImGui.GetMainViewport();
            // The eye is the one point that projects to x = y = w = 0.
            Vector3 a = new(m.M11, m.M21, m.M31), b = new(m.M12, m.M22, m.M32), c = new(m.M14, m.M24, m.M34); float det = Vector3.Dot(a, Vector3.Cross(b, c)); var eye = MathF.Abs(det) < 1e-9f ? PlayerPos + new Vector3(0, 3, 6) : (Vector3.Cross(b, c) * -m.M41 + Vector3.Cross(c, a) * -m.M42 + Vector3.Cross(a, b) * -m.M44) / det; return new RenderView { ViewProj = m, CameraPos = eye, Origin = vp.Pos, Size = new(d->Width, d->Height) };
        }
    }
    public bool Ground(Vector3 from, float down, out Vector3 p) { p = default; if (!BGCollisionModule.RaycastMaterialFilter(from, -Vector3.UnitY, out var hit, down)) return false; p = hit.Point; return true; }
    public bool Blocked(Vector3 a, Vector3 b) { var d = b - a; float len = d.Length(); return len > .6f && BGCollisionModule.RaycastMaterialFilter(a, d / len, out _, len - .35f); }
    public IDisposable Font(int size) { var f = size >= 54 ? big : size >= 32 ? mid : small; return (f.Available ? f : Svc.Pi.UiBuilder.DefaultFontHandle).Push(); }

    /// <summary>Skips drawing FFXIV's interface pieces. Nothing about them is changed, so there is nothing to put back.</summary>
    void OnHudDraw(AddonEvent type, Dalamud.Game.Addon.Lifecycle.AddonArgTypes.AddonArgs args) { if (hudHidden) args.PreventOriginal(); }
    public void ShowNativeHud(bool show) => hudHidden = !show;
    public void Play(Sfx s) => mixer.Play(s); public void Music(Track t) => mixer.Music(t); public void Volume(float s, float m, bool mute) { mixer.Volume(s, m); MuteGame(mute); }
    void MuteGame(bool mute) { if (mute == cfg.MusicMutedByUs) return; try { if (mute) { if (Svc.Config.TryGet(SystemConfigOption.IsSndBgm, out bool already) && already) return; Svc.Config.Set(SystemConfigOption.IsSndBgm, true); cfg.MusicMutedByUs = true; } else { Svc.Config.Set(SystemConfigOption.IsSndBgm, false); cfg.MusicMutedByUs = false; } saveCfg(); } catch (Exception e) { Svc.Log.Warning(e, "Couldn't change the music setting"); } }
}
