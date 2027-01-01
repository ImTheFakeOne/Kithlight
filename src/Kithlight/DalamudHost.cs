using Action = System.Action; using System.Numerics; using System.Runtime.InteropServices;
using Dalamud.Game.Addon.Lifecycle; using Dalamud.Game.ClientState.Conditions; using Dalamud.Game.ClientState.Keys; using Dalamud.Game.ClientState.Objects.Enums; using Dalamud.Game.ClientState.Objects.SubKinds; using Dalamud.Game.Config; using Dalamud.Interface.GameFonts; using Dalamud.Interface.ManagedFontAtlas; using Dalamud.IoC; using Dalamud.Plugin; using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Control; using FFXIVClientStructs.FFXIV.Client.UI; using FFXIVClientStructs.FFXIV.Common.Component.BGCollision; using Lumina.Excel.Sheets; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Game; using Kithlight.Render;

namespace Kithlight;

internal sealed class Svc
{
    [PluginService] public static IDalamudPluginInterface Pi { get; private set; } = null!; [PluginService] public static IClientState Client { get; private set; } = null!; [PluginService] public static IObjectTable Objects { get; private set; } = null!; [PluginService] public static ICondition Cond { get; private set; } = null!; [PluginService] public static IPlayerState Me { get; private set; } = null!;
    [PluginService] public static IKeyState Keys { get; private set; } = null!; [PluginService] public static IFramework Framework { get; private set; } = null!; [PluginService] public static ICommandManager Commands { get; private set; } = null!; [PluginService] public static IDataManager Data { get; private set; } = null!; [PluginService] public static IPluginLog Log { get; private set; } = null!; [PluginService] public static IGameConfig Config { get; private set; } = null!; [PluginService] public static IAddonLifecycle Addons { get; private set; } = null!; [PluginService] public static IChatGui Chat { get; private set; } = null!; [PluginService] public static IGameInteropProvider Interop { get; private set; } = null!;
}

/// <summary>Reads the real FFXIV: your character, the camera, the ground and the interface. It never sends anything to the game's servers.</summary>
public sealed unsafe class DalamudHost : IGameHost, IDisposable
{
    readonly Mixer mixer; readonly Settings cfg; readonly Action saveCfg; readonly IFontAtlas atlas; readonly IFontHandle small, mid, big; readonly IFontHandle[][] own; readonly List<Passerby> others = new(); readonly HashSet<GameKey> pressed = new(); readonly bool[] was = new bool[16]; bool hudHidden, numbers, back, first = true; double scan; uint terr, use = uint.MaxValue; bool isField; string zoneName = "", home = "", world = "";
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k); [DllImport("user32.dll")] static extern nint GetForegroundWindow();
    static readonly (GameKey K, VirtualKey V)[] Map = [(GameKey.Interact, VirtualKey.F), (GameKey.Satchel, VirtualKey.TAB), (GameKey.Back, VirtualKey.ESCAPE), (GameKey.D1, VirtualKey.KEY_1), (GameKey.D2, VirtualKey.KEY_2), (GameKey.D3, VirtualKey.KEY_3), (GameKey.D4, VirtualKey.KEY_4), (GameKey.D5, VirtualKey.KEY_5), (GameKey.D6, VirtualKey.KEY_6), (GameKey.D7, VirtualKey.KEY_7), (GameKey.D8, VirtualKey.KEY_8), (GameKey.D9, VirtualKey.KEY_9)];
    // FFXIV's own interface pieces that step aside. The chat log, cast bar and any window you open stay.
    static readonly string[] Hud = ["_ActionBar", "_ActionBar01", "_ActionBar02", "_ActionBar03", "_ActionBar04", "_ActionBar05", "_ActionBar06", "_ActionBar07", "_ActionBar08", "_ActionBar09", "_ActionBarEx", "_ActionCross", "_ActionDoubleCrossL", "_ActionDoubleCrossR", "_ParameterWidget", "_Exp", "_MainCross", "_MainCommand", "_Money", "_BagWidget", "_NaviMap", "_ToDoList", "ScenarioTree", "_DTR", "_PartyList", "_EnemyList", "_LimitBreak", "_Status", "_StatusCustom0", "_StatusCustom1", "_StatusCustom2", "_StatusCustom3", "_TargetInfo", "_TargetInfoMainTarget", "_TargetInfoBuffDebuff", "_TargetInfoCastBar", "_FocusTargetInfo", "NamePlate", "_AreaText", "_LocationTitle", "_LocationTitleShort"];

    /// <summary>Draws kith inside FFXIV's own frame.</summary>
    public WorldLayer Layer { get; } public IWorldLayer? World => Layer; public string Drawing => Layer.Status; public double CardTook => Layer.CardTook;
    // The meadow's ground, from the player's own files. Its thread only starts when the first square is asked for, and all reading is done there.
    readonly MeadowMap map = new(new GameFiles(Svc.Data.GameData, t => Svc.Data.GetExcelSheet<TerritoryType>().GetRowOrDefault(t)?.Bg.ExtractText())); public IMeadowSource Meadow => map;
    public string MeadowNote => $"{map.Count} squares made, the last in {map.TileTook:F1} ms, the land opened in {map.OpenTook:F0} ms{(map.Trouble is { } t ? $", trouble: {t}" : "")}. {Layer.MeadowNote}";
    /// <summary>Only inside FFXIV's own frame: laid on top it would cover the interface, and the simple way can't draw it.</summary>
    public bool MeadowLand => MeadowRules.Land(use, lands.Duty) && Svc.Client.TerritoryType == terr && Layer.Now is WorldLayer.Step.InFrame or WorldLayer.Step.Starting && Svc.Objects.LocalPlayer is not null && !Svc.Client.IsPvP && !Svc.Client.IsGPosing && !Svc.Cond.Any(ConditionFlag.BoundByDuty, ConditionFlag.BoundByDuty56, ConditionFlag.BoundByDuty95, ConditionFlag.InDeepDungeon, ConditionFlag.BetweenAreas, ConditionFlag.BetweenAreas51, ConditionFlag.OccupiedInCutSceneEvent, ConditionFlag.WatchingCutscene, ConditionFlag.WatchingCutscene78);
    public void Grow(IMeadowSource? from, (Vector3 At, float Radius, float Height, Vector3 From)? battle) { MeadowPainter.Battles = battle is { } b ? [new(b.At, b.Radius, b.Height, b.From)] : []; MeadowPainter.Source = from; }
    string? mapTrouble; /// <summary>What went wrong with the files since this was last asked, for the log.</summary>
    public string? MapTrouble() { var t = map.Trouble; if (t == mapTrouble) return null; return mapTrouble = t; } public bool Live => true;

    // Travelling on foot, and what the zone's own map says.
    readonly Lands lands = new(Warn); readonly OnFoot? onFoot; bool active; long heardAt = long.MinValue / 2;
    static void Warn(string m, Exception? e) { if (e is null) Svc.Log.Warning(m); else Svc.Log.Warning(e, m); }
    /// <summary>Null, and FFXIV as it always is, if even the types we need are gone.</summary>
    static OnFoot? Watch(DalamudHost h) { try { return new(Svc.Interop, Lands.Travelling(), h.Standing, h.lands.Ticket, Warn); } catch (Exception e) { Warn("Travelling on foot isn't possible with this version of FFXIV, so it is left out.", e); return null; } }
    /// <summary>How things stand for the travel rules. Kithlight has to have been heard from lately, so a stopped plugin never holds anyone.</summary>
    TravelState Standing() => new() { Playing = active && Environment.TickCount64 - heardAt < 5000, Setting = cfg.OnFoot, OrdinaryPlace = lands.Ordinary && Svc.Client.TerritoryType == terr, Suspended = Suspended, Duty = lands.Duty || Svc.Cond.Any(ConditionFlag.BoundByDuty, ConditionFlag.BoundByDuty56, ConditionFlag.BoundByDuty95, ConditionFlag.InDeepDungeon), Combat = Svc.Cond[ConditionFlag.InCombat], Cutscene = Svc.Cond.Any(ConditionFlag.OccupiedInCutSceneEvent, ConditionFlag.WatchingCutscene, ConditionFlag.WatchingCutscene78), Down = Svc.Cond[ConditionFlag.Unconscious] || Svc.Objects.LocalPlayer is { CurrentHp: 0 }, Mounted = Svc.Cond[ConditionFlag.Mounted], Carried = Svc.Cond.Any(ConditionFlag.RidingPillion, ConditionFlag.UsingChocoboTaxi), Flying = Svc.Cond[ConditionFlag.InFlight] };
    public Travel Allowed { get => onFoot?.Allowed ?? Travel.All; set { if (onFoot is not null) onFoot.Allowed = value; } } public Travel Refused() => onFoot?.Refused() ?? Travel.None;
    public IReadOnlyList<MapPlace> Places => lands.Places; public (string Key, string Name) Area => lands.Area; public bool City => lands.City;
    /// <summary>For /kith travel.</summary>
    public IEnumerable<string> TravelReport() => (onFoot?.Report() ?? ["Travelling on foot isn't possible here, so nothing is refused. /xllog says why."]).Append(lands.Report());

    public DalamudHost(Settings cfg, Action saveCfg)
    {
        Lands.Open(); this.cfg = cfg; this.saveCfg = saveCfg; mixer = new Mixer(m => Svc.Log.Warning(m)); atlas = Svc.Pi.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.Async, false, "Kithlight"); IFontHandle F(float px) => atlas.NewDelegateFontHandle(e => e.OnPreBuild(t => t.AddDalamudDefaultFont(px))); using (atlas.SuppressAutoRebuild()) { small = F(20); mid = F(32); big = F(54); own = [.. Cuts.Select(l => l.Select(c => atlas.NewGameFontHandle(new GameFontStyle(c))).ToArray())]; }
        Svc.Addons.RegisterListener(AddonEvent.PreDraw, Hud, OnHudDraw); if (cfg.MusicMutedByUs) MuteGame(false); Layer = new WorldLayer(() => cfg.InWorld, new FirstSteps(typeof(DalamudHost).Assembly.GetName().Version?.ToString() ?? "", cfg.DrawMark, m => { cfg.DrawMark = m; saveCfg(); })); onFoot = Watch(this);
    }
    public void Dispose() { try { onFoot?.Dispose(); } catch (Exception e) { Warn("Letting go of the travel hooks failed", e); } MeadowPainter.Source = null; Layer.Dispose(); map.Dispose(); Svc.Addons.UnregisterListener(OnHudDraw); ShowNativeHud(true); MuteGame(false); mixer.Dispose(); foreach (var l in own) foreach (var f in l) f.Dispose(); small.Dispose(); mid.Dispose(); big.Dispose(); atlas.Dispose(); }

    public bool Ready => Svc.Client.IsLoggedIn && Svc.Objects.LocalPlayer is not null || Svc.Client.IsLoggedIn && Svc.Cond.Any(ConditionFlag.BetweenAreas, ConditionFlag.BetweenAreas51) && home != "";
    public string Name { get; private set; } = ""; public string HomeWorld => home; public string CurrentWorld => world; public uint Territory => Svc.Client.TerritoryType; public uint Instance => Svc.Client.Instance; public bool FieldZone => isField; public string ZoneName => zoneName;
    public Vector3 PlayerPos { get; private set; } public float PlayerRot { get; private set; } public bool Mounted => Svc.Cond.Any(ConditionFlag.Mounted, ConditionFlag.RidingPillion, ConditionFlag.InFlight); public bool Typing { get; private set; } public float EorzeaHour { get; private set; } = 12; public Vector3? Aetheryte { get; private set; } public Vector4 ChatRect { get; private set; } public IReadOnlyList<Passerby> Others => others;
    public bool Suspended => Svc.Objects.LocalPlayer is null || Svc.Client.IsPvP || Svc.Client.IsGPosing || Svc.Cond.Any(ConditionFlag.InCombat, ConditionFlag.BoundByDuty, ConditionFlag.BoundByDuty56, ConditionFlag.BoundByDuty95, ConditionFlag.BetweenAreas, ConditionFlag.BetweenAreas51, ConditionFlag.OccupiedInCutSceneEvent, ConditionFlag.WatchingCutscene, ConditionFlag.WatchingCutscene78, ConditionFlag.Occupied, ConditionFlag.OccupiedInEvent, ConditionFlag.OccupiedInQuestEvent, ConditionFlag.Occupied33, ConditionFlag.Occupied38, ConditionFlag.Occupied39, ConditionFlag.OccupiedSummoningBell, ConditionFlag.Crafting, ConditionFlag.PreparingToCraft, ConditionFlag.Gathering, ConditionFlag.Unconscious, ConditionFlag.Diving);

    /// <summary>Called once per game tick, before Kithlight thinks.</summary>
    public void Refresh(bool active)
    {
        this.active = active; heardAt = Environment.TickCount64;
        if (Svc.Objects.LocalPlayer is { } me) { PlayerPos = me.Position; if (active) map.Near = me.Position; PlayerRot = me.Rotation; Name = me.Name.TextValue; home = me.HomeWorld.ValueNullable?.Name.ExtractText() ?? ""; world = me.CurrentWorld.ValueNullable?.Name.ExtractText() ?? ""; }
        if (Svc.Client.TerritoryType != terr) { terr = Svc.Client.TerritoryType; var t = Svc.Data.GetExcelSheet<TerritoryType>().GetRowOrDefault(terr); use = t?.TerritoryIntendedUse.RowId ?? uint.MaxValue; zoneName = t?.PlaceName.ValueNullable?.Name.ExtractText() ?? ""; Aetheryte = null; scan = 0; bones.Clear(); things.Clear(); people2.Clear(); lands.Enter(terr); isField = MapRules.Field(use, lands.Duty); _ = lands.Places; /* opened while FFXIV shows its loading screen: it takes a second of work and some memory */ if (active) map.Territory = isField || cfg.Meadow && cfg.InWorld && MeadowRules.Land(use, lands.Duty) ? terr : 0; /* fields are read with the meadow switched off as well: where thickets stand has to come out the same for everybody */ }
        onFoot?.Tick(active, Svc.Cond.Any(ConditionFlag.Jumping, ConditionFlag.Jumping61), m => Svc.Chat.Print("Kithlight: " + m));
        if (!active) { pressed.Clear(); return; }
        var fw = FFXIVClientStructs.FFXIV.Client.System.Framework.Framework.Instance(); if (fw != null) EorzeaHour = fw->ClientTime.EorzeaTime / 3600f % 24; double now = Environment.TickCount64 / 1000.0;
        if (cfg.Meadow && now > look) { look = now + .2; LookRound(); }
        if (now > scan) { scan = now + .5; Vector3? best = null; foreach (var o in Svc.Objects) if (o.ObjectKind == ObjectKind.Aetheryte && (best is null || Vector3.DistanceSquared(o.Position, PlayerPos) < Vector3.DistanceSquared(best.Value, PlayerPos))) best = o.Position; Aetheryte = best; var c = RaptureAtkUnitManager.Instance()->GetAddonByName("ChatLog"); ChatRect = c != null && c->IsVisible ? new(c->X, c->Y, c->X + c->GetScaledWidth(true), c->Y + c->GetScaledHeight(true)) : default; }
        others.Clear(); foreach (var o in Svc.Objects.PlayerObjects) if (o is IPlayerCharacter p && p.Address != Svc.Objects.LocalPlayer?.Address) others.Add(new(p.Name.TextValue, p.HomeWorld.ValueNullable?.Name.ExtractText() ?? "", p.Position, p.Rotation)); ReadKeys();
    }
    // What the server has put on the ground. Aetherytes, things to use, chests and the like get a bare round of their own; people and beasts only part the grass.
    const float ThingsWithin = 60, PeopleWithin = 30; const int MostThings = 24, MostPeople = 40; double look; readonly List<Vector4> things = new(), people2 = new(); public IReadOnlyList<Vector4> Obstacles => things; public IReadOnlyList<Vector4> Standers => people2; Vector3 around; Comparison<Vector4>? nearest;
    void LookRound()
    {
        things.Clear(); people2.Clear(); around = PlayerPos; foreach (var o in Svc.Objects)
        {
            var p = o.Position; float d = Vector3.DistanceSquared(p, around); if (d > ThingsWithin * ThingsWithin || !float.IsFinite(d)) continue; switch (o.ObjectKind)
            {
                case ObjectKind.Aetheryte or ObjectKind.EventObj or ObjectKind.Treasure or ObjectKind.GatheringPoint when Shown(o.Address): things.Add(new(p, Wide(o))); break;
                case ObjectKind.EventNpc or ObjectKind.BattleNpc or ObjectKind.Retainer when d < PeopleWithin * PeopleWithin && Shown(o.Address): people2.Add(new(p, Math.Clamp(o.HitboxRadius, .35f, 3))); break;
            }
        }
        nearest ??= (a, b) => Vector3.DistanceSquared(new(a.X, a.Y, a.Z), around).CompareTo(Vector3.DistanceSquared(new(b.X, b.Y, b.Z), around)); foreach (var (l, most) in new[] { (things, MostThings), (people2, MostPeople) }) { l.Sort(nearest); if (l.Count > most) l.RemoveRange(most, l.Count - most); }
    }
    /// <summary>Many event objects are only places where something happens, with nothing to see. They leave no hole in the grass.</summary>
    static bool Shown(nint address) { var o = (FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject*)address; return o != null && o->DrawObject != null && o->DrawObject->IsVisible; }
    /// <summary>The large aetherytes stand on a round of their own, the small ones in towns don't. Everything else is as wide as FFXIV lets you come near it.</summary>
    static float Wide(Dalamud.Game.ClientState.Objects.Types.IGameObject o) => o.ObjectKind == ObjectKind.Aetheryte ? Svc.Data.GetExcelSheet<Aetheryte>().GetRowOrDefault(o.BaseId) is { IsAetheryte: true } ? 4.5f : 1.3f : Math.Clamp(o.HitboxRadius, .5f, 3);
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
    Sky sky = Sky.Clear, skyNow = Sky.Clear; int weather = -1; long skyAt; ulong lightFrame = ulong.MaxValue; SceneLight light;
    /// <summary>
    /// FFXIV's own sun colour isn't in any structure we know, so colours come from Eorzea's clock and the weather overhead.
    /// The direction is real when it can be: the game's shadow camera looks along the light, so our shading matches the shadows on the ground.
    /// </summary>
    public SceneLight Light
    {
        get
        {
            ulong frame = Svc.Pi.UiBuilder.FrameCount; if (frame == lightFrame) return light; lightFrame = frame; Vector3? towards = null; var env = FFXIVClientStructs.FFXIV.Client.Graphics.Environment.EnvManager.Instance();
            if (env != null)
            {
                if (env->ActiveWeather != weather) { weather = env->ActiveWeather; sky = Svc.Data.GetExcelSheet<Weather>(Dalamud.Game.ClientLanguage.English).GetRowOrDefault((uint)weather)?.Name.ExtractText() is { } name ? Sky.Named(name) : Sky.Clear; }
                Matrix4x4 v = env->ShadowCamera.ViewMatrix; Vector3 back = new(v.M13, v.M23, v.M33); if (back.Y < 0) back = -back; if (back.LengthSquared() is > .98f and < 1.02f && back.Y is > .15f and < .9999f) towards = Vector3.Normalize(back);
            }
            // The weather changes over some seconds, not at once.
            long now = Environment.TickCount64; float t = skyAt == 0 || now - skyAt > 5000 ? 1 : 1 - MathF.Exp(-(now - skyAt) / 4000f); skyAt = now; skyNow = Sky.Mix(skyNow, sky, t); return light = Daylight.At(EorzeaHour, skyNow, towards);
        }
    }
    // Bones that outline a person: head, spine, arms, legs and tail.
    static readonly string[] BoneNames = ["j_kao", "j_kubi", "j_sebo_c", "j_sebo_b", "j_kosi", "j_ude_a_l", "j_ude_b_l", "j_te_l", "j_ude_a_r", "j_ude_b_r", "j_te_r", "j_asi_a_l", "j_asi_b_l", "j_asi_d_l", "j_asi_e_l", "j_asi_a_r", "j_asi_b_r", "j_asi_d_r", "j_asi_e_r", "n_sippo_a", "n_sippo_b", "n_sippo_c", "n_sippo_d", "n_sippo_e"];
    static readonly (int A, int B, float Ra, float Rb)[] Links = [(1, 2, .065f, .14f), (2, 3, .15f, .135f), (3, 4, .135f, .15f), (0, 2, .12f, .12f), (5, 8, .07f, .07f), (5, 6, .062f, .05f), (6, 7, .05f, .04f), (8, 9, .062f, .05f), (9, 10, .05f, .04f), (11, 15, .125f, .125f), (11, 12, .10f, .07f), (12, 13, .068f, .045f), (13, 14, .05f, .045f), (15, 16, .10f, .07f), (16, 17, .068f, .045f), (17, 18, .05f, .045f), (19, 20, .06f, .075f), (20, 21, .075f, .085f), (21, 22, .085f, .08f), (22, 23, .08f, .06f)];
    readonly Dictionary<nint, (int Count, int[] Index)> bones = new(); readonly List<Limb> limbs = new(); readonly List<(float D, nint P)> people = new(); ulong bodyFrame = ulong.MaxValue;
    public IReadOnlyList<Limb> Bodies
    {
        get
        {
            ulong now = Svc.Pi.UiBuilder.FrameCount; if (now == bodyFrame) return limbs; bodyFrame = now; limbs.Clear(); people.Clear();
            foreach (var o in Svc.Objects) if (o.ObjectKind is ObjectKind.Pc or ObjectKind.EventNpc or ObjectKind.BattleNpc) { float d = Vector3.DistanceSquared(o.Position, PlayerPos); if (d < 15 * 15) people.Add((d, o.Address)); }
            people.Sort((a, b) => a.D.CompareTo(b.D)); for (int i = 0; i < people.Count && i < 10; i++) AddBody(people[i].P); return limbs;
        }
    }
    /// <summary>Reads one character's current pose. Anything unexpected is skipped.</summary>
    void AddBody(nint address)
    {
        var obj = (FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject*)address; if (obj == null || obj->DrawObject == null || !obj->DrawObject->IsVisible || obj->DrawObject->GetObjectType() != FFXIVClientStructs.FFXIV.Client.Graphics.Scene.ObjectType.CharacterBase) return;
        var sk = ((FFXIVClientStructs.FFXIV.Client.Graphics.Scene.CharacterBase*)obj->DrawObject)->Skeleton; if (sk == null || sk->PartialSkeletonCount == 0 || sk->PartialSkeletons == null) return; var pose = sk->PartialSkeletons[0].GetHavokPose(0); if (pose == null || pose->Skeleton == null || pose->ModelPose.Data == null || pose->Skeleton->Bones.Data == null) return;
        int n = Math.Min(pose->ModelPose.Length, pose->Skeleton->Bones.Length); if (n is <= 0 or > 2000) return; nint key = (nint)pose->Skeleton;
        if (!bones.TryGetValue(key, out var e) || e.Count != n) { if (bones.Count > 200) bones.Clear(); var ix = new int[BoneNames.Length]; Array.Fill(ix, -1); for (int i = 0; i < n; i++) if (pose->Skeleton->Bones.Data[i].Name.String is { } name && Array.IndexOf(BoneNames, name) is >= 0 and var at) ix[at] = i; bones[key] = e = (n, ix); }
        if (e.Index[0] < 0 || e.Index[4] < 0) return; var t = sk->Transform; Vector3 tp = t.Position, ts = t.Scale; Quaternion tr = t.Rotation; bool Bone(int i, out Vector3 w) { w = default; int b = e.Index[i]; if (b < 0) return false; ref var q = ref pose->ModelPose.Data[b].Translation; w = tp + Vector3.Transform(new Vector3(q.X, q.Y, q.Z) * ts, tr); return float.IsFinite(w.X + w.Y + w.Z); }
        if (!Bone(0, out var head)) return; float size = Math.Clamp(pose->ModelPose.Data[e.Index[0]].Translation.Y * ts.Y / 1.45f, .72f, 1.35f);
        if (Bone(1, out var neck) && (head - neck).LengthSquared() > 1e-6f) { var up = Vector3.Normalize(head - neck); limbs.Add(new(head + up * .03f * size, head + up * .12f * size, .125f * size, .125f * size)); }
        foreach (var (a, b, ra, rb) in Links) if (Bone(a, out var p) && Bone(b, out var q) && Vector3.DistanceSquared(p, q) < 4) limbs.Add(new(p, q, ra * size, rb * size)); foreach (var (elbow, hand) in new[] { (6, 7), (9, 10) }) if (Bone(elbow, out var p) && Bone(hand, out var q) && (q - p).LengthSquared() > 1e-6f) limbs.Add(new(q, q + Vector3.Normalize(q - p) * .11f * size, .045f * size, .035f * size));
    }
    public bool Ground(Vector3 from, float down, out Vector3 p) { p = default; if (!BGCollisionModule.RaycastMaterialFilter(from, -Vector3.UnitY, out var hit, down)) return false; p = hit.Point; return true; }
    public bool Blocked(Vector3 a, Vector3 b) { var d = b - a; float len = d.Length(); return len > .6f && BGCollisionModule.RaycastMaterialFilter(a, d / len, out _, len - .35f); }
    public IDisposable Font(int size) { var f = size >= 54 ? big : size >= 32 ? mid : small; return (f.Available ? f : Svc.Pi.UiBuilder.DefaultFontHandle).Push(); }

    /// <summary>FFXIV's own lettering, read from the player's copy of the game while it runs. In the order of Theme.Cuts, and at those sizes.</summary>
    static readonly GameFontFamilyAndSize[][] Cuts = [[GameFontFamilyAndSize.Axis96, GameFontFamilyAndSize.Axis12, GameFontFamilyAndSize.Axis14, GameFontFamilyAndSize.Axis18, GameFontFamilyAndSize.Axis36], [GameFontFamilyAndSize.MiedingerMid10, GameFontFamilyAndSize.MiedingerMid12, GameFontFamilyAndSize.MiedingerMid14, GameFontFamilyAndSize.MiedingerMid18, GameFontFamilyAndSize.MiedingerMid36], [GameFontFamilyAndSize.TrumpGothic184, GameFontFamilyAndSize.TrumpGothic23, GameFontFamilyAndSize.TrumpGothic34, GameFontFamilyAndSize.TrumpGothic68], [GameFontFamilyAndSize.Jupiter23, GameFontFamilyAndSize.Jupiter46]];
    /// <summary>While a font is still loading, or if it never comes, the plain one stands in: there is always something to read.</summary>
    public IDisposable Font(Letter l, float px) { var f = own[(int)l][Theme.Cut(l, px)]; return f.Available ? f.Push() : Font(px > 36 ? 54 : px > 22 ? 32 : 20); }

    /// <summary>Skips drawing FFXIV's interface pieces. Nothing about them is changed, so there is nothing to put back.</summary>
    void OnHudDraw(AddonEvent type, Dalamud.Game.Addon.Lifecycle.AddonArgTypes.AddonArgs args) { if (hudHidden) args.PreventOriginal(); }
    public void ShowNativeHud(bool show) => hudHidden = !show;
    public void Play(Sfx s) => mixer.Play(s); public void Music(Track t) => mixer.Music(t); public void Volume(float s, float m, bool mute) { mixer.Volume(s, m); MuteGame(mute); }
    void MuteGame(bool mute) { if (mute == cfg.MusicMutedByUs) return; try { if (mute) { if (Svc.Config.TryGet(SystemConfigOption.IsSndBgm, out bool already) && already) return; Svc.Config.Set(SystemConfigOption.IsSndBgm, true); cfg.MusicMutedByUs = true; } else { Svc.Config.Set(SystemConfigOption.IsSndBgm, false); cfg.MusicMutedByUs = false; } saveCfg(); } catch (Exception e) { Svc.Log.Warning(e, "Couldn't change the music setting"); } }
}
