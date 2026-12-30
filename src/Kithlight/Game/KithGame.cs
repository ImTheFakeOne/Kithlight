using System.Numerics; using Kithlight.Core; using Kithlight.Core.Models; using Kithlight.Core.Net;
namespace Kithlight.Game;

public enum Nature { Calm, Curious, Shy, Bold }
public enum Doing { Idle, Stroll, Look, Approach, Retreat, Chase }
public sealed class WildOne { public required WildSpawn Spawn; public required Actor A; public Nature Nature; public Doing Doing; public bool Bold => Nature == Nature.Bold; public bool Chasing => Doing == Doing.Chase; public float Think, Since, Cool, Yaw, Lost; public int Shied; public double NextEye; public Vector3 Goal; public string Key => Spawn.Id; }
public sealed class SightActor { public required Sight S; public required Actor A; public bool Hailed; public float Look, Yaw; }
public sealed class FellowKeeper { public required Actor A; public readonly Follower F = new(); public Passerby Body; public NetPlayer? P; public bool Seen; }
public sealed class Dialogue { public string Speaker = ""; public List<string> Pages = new(); public int Page; public float Age; public Action? Done; public Actor? Who; /* Ends by itself if you walk or ride off */ public bool Leash; }
public sealed class TradeState { public required NetPlayer With; public Kith? Mine, Theirs; public bool IReady, TheyReady; }

/// <summary>Kithlight itself: what is around you, what you can do, and what happens next.</summary>
public sealed class KithGame : IDisposable
{
    public readonly IGameHost Host; public readonly Stage Stage; public readonly Settings Cfg; public SaveData Save = new(); public readonly WorldClient Net = new(); public WorldServer? Hosting; public readonly Hud Hud; public readonly Satchel Satchel;
    readonly string dir; SaveWriter? writer; /* Why the save could not be opened, for the plugin to tell the player */ public string Trouble { get; private set; } = ""; readonly Random rng, whim = new(11); /* whim: who looks where and wanders when; kept apart so movement never touches battle luck */ double clock, nextScan, nextSave, nextJoin, idleUntil; bool dirty; uint zone; int joinTries;
    public bool Active { get; private set; } public ZoneInfo? Zone { get; private set; } public readonly List<WildOne> Wild = new(); public readonly List<SightActor> Sights = new(); public readonly Dictionary<string, FellowKeeper> Fellows = new(); public Actor? Companion, Guide; public (Actor A, ElderInfo E)? Elder; public readonly List<(Actor A, Kith K)> Starters = new();
    public Battle? Battle; public Dialogue? Talk; public TradeState? Trade; public (int Id, NetPlayer From, InviteKind Kind)? Invitation; public string Prompt = "", PromptWho = ""; Action? promptDo; public readonly List<(string Text, uint Col, float Age)> Toasts = new(); public string Banner = "", BannerSub = ""; public float BannerAge = 99; public bool Hurry, Resting; /// <summary>Moves waiting to be learned, one decision at a time.</summary>
    public readonly List<(Kith K, string Move)> Learning = new(); (int Key, double At) early = (-1, -9); readonly Queue<(string T, string S)> banners = new(); public float Intro = 99, Dt;
    readonly List<WildSpawn> spawnBuf = new(); readonly List<Sight> sightBuf = new(); readonly HashSet<string> gone = new(); readonly Dictionary<string, double> later = new(); readonly List<Actor> all = new(), leaving = new(); readonly Follower heel = new(); Vector3 lastPos; float pace; NetPlayer? duelFoe;
    /// <summary>Too busy for an invitation. Having the satchel open doesn't count.</summary>
    public bool Occupied => Battle is not null || Learning.Count > 0 || Talk is not null || Trade is not null; public bool Free => Battle is null && Learning.Count == 0 && Talk is null && !Satchel.Open; public bool Running => Active && Host.Ready && !Host.Suspended; public double Clock => clock; static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds(); public Func<long>? TimeSource; long Unix => TimeSource?.Invoke() ?? Now;

    public KithGame(IGameHost host, Settings cfg, string dataDir, int? seed = null)
    {
        rng = seed is { } sd ? new Random(sd) : new Random(); Host = host; Cfg = cfg; dir = dataDir; Stage = new Stage(host); Hud = new Hud(this); Satchel = new Satchel(this);
        Net.AutoReconnect = true; Net.CanSettle = () => Battle is null && Learning.Count == 0; Net.TradeSaved += TradeDone; Net.Notice += s => Toast(s); Net.Disconnected += () => { Toast("The shared world went quiet. " + Net.LastError, Ui.Red); Trade = null; Invitation = null; nextJoin = clock + 20; };
        Net.InviteReceived += (id, p, k) => { if (!Active || Occupied || Invitation is not null || !Save.Started || Host.Suspended) { Net.Answer(id, false); return; } Invitation = (id, p, k); Host.Play(Sfx.Alert); }; Net.InviteClosed += (id, why) => { if (Invitation?.Id == id) Invitation = null; if (why != "") Toast(why); };
        Net.DuelTeamRequested += () => { Satchel.Open = false; Net.SendDuelTeam(Save.Team); }; Net.DuelStarted += StartDuel; Net.DuelTurn += e => Battle?.Push(e); Net.DuelAwaitingAction += swap => { if (Battle is { Kind: BattleKind.Duel }) pendingTurn = swap ? 2 : 1; };
        Net.DuelEnded += (r, why) => { pendingTurn = 0; if (Battle is { Kind: BattleKind.Duel } b) { if (b.Result < 0) { b.Push([new BattleEvent { Kind = EventKind.End, Result = r, Text = why }]); } } else if (why != "") Toast(why); };
        Net.TradeOpened += p => { Trade = new TradeState { With = p }; Satchel.Show(Page.Trade); }; Net.TradeUpdated += (m, t, r1, r2) => { if (Trade is not null) { if (t is not null && Trade.Theirs?.Id != t.Id) Host.Play(Sfx.Open); Trade.Mine = m; Trade.Theirs = t; Trade.IReady = r1; Trade.TheyReady = r2; } }; Net.TradeClosed += w => { if (Trade is not null) { Trade = null; if (Satchel.Page == Page.Trade) Satchel.Show(Page.Keepers); } Toast(w); };
    }
    int pendingTurn;
    public void Toast(string t, uint col = Ui.Cream) { if (t.Length == 0) return; Toasts.RemoveAll(x => x.Text == t); Toasts.Add((t, col, 0)); if (Toasts.Count > 5) Toasts.RemoveAt(0); }
    public void Announce(string t, string sub) { if (BannerAge < 2.4f) { banners.Enqueue((t, sub)); return; } Banner = t; BannerSub = sub; BannerAge = 0; }
    public void Seen(int s, bool prismatic = false) { if (Save.Seen.Add(s)) dirty = true; if (prismatic && Save.PrismaticSeen.Add(s)) dirty = true; }
    public void Touch() => dirty = true;

    public void Toggle() { if (Active) Leave(); else Enter(); }
    public void Enter()
    {
        if (Active || !Host.Ready) return; Trouble = ""; string who = string.Concat($"{Host.Name}@{Host.HomeWorld}".Select(c => char.IsLetterOrDigit(c) || c is '@' or '\'' or '-' ? c : '_')); string path = Path.Combine(dir, "saves", who + ".json"); try { Save = SaveStore.Load(path); } catch (SaveBlockedException e) { Trouble = e.Message; return; }
        Active = true; Save.Keeper = Host.Name; var w = writer = new SaveWriter(path); var mine = Save; Net.UseSave(mine, () => w.Now(mine)); if (Save.Note != "") Toast(Save.Note, Ui.Red);
        Intro = 0; Host.Play(Sfx.Kindle); zone = 0; nextScan = 0; nextJoin = clock + 2; joinTries = 0; Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, Cfg.MuteGameMusic); Host.Music(Track.Road); if (Save.Team.Count > 0) { Companion = NewActor(Lead()!); heel.Reset(); }
    }
    public void Leave() { if (!Active) return; Conclude(); Learning.Clear(); if (Battle is { Kind: BattleKind.Duel }) Net.ForfeitDuel(); Flush(true); writer?.Dispose(); writer = null; Active = false; Battle = null; Talk = null; Trade = null; Invitation = null; Satchel.Open = false; ClearWorld(); Companion = null; Net.Disconnect(); StopHosting(); Host.Music(Track.None); Host.ShowNativeHud(true); Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, false); Cfg.Save(Path.Combine(dir, "settings.json")); }
    public void Dispose() { Leave(); Net.Dispose(); }
    public void SaveSettings() { Cfg.Save(Path.Combine(dir, "settings.json")); Host.Volume(Cfg.SfxVolume, Cfg.MusicVolume, Active && Cfg.MuteGameMusic); }
    /// <summary>Writes the save if anything changed: in the background while playing, and at once when it matters.</summary>
    void Flush(bool force = false) { if (writer is not { } w) return; if (w.Problem is { } bad) { dirty = true; Toast(bad, Ui.Red); } if (!dirty && !force) return; nextSave = clock + 20; if (!force) { w.Later(Save); dirty = false; } else if (w.Now(Save)) dirty = false; else { dirty = true; Toast(w.Problem ?? "", Ui.Red); } }
    /// <summary>Lets something of ours fade away instead of blinking out.</summary>
    void Retire(Actor a) { a.Hidden = true; if (!leaving.Contains(a)) leaving.Add(a); }
    void ClearWorld() { leaving.Clear(); later.Clear(); Wild.Clear(); Sights.Clear(); Fellows.Clear(); Elder = null; Guide = null; Starters.Clear(); Stage.Clear(); }
    Actor NewActor(Kith k) => new() { Model = k.Species, Prismatic = k.Prismatic, Elder = k.Elder, Pos = Host.PlayerPos, Seed = (k.Id.GetHashCode() & 1023) / 100f, Fade = 0 };
    public void SetCompanion(int i) { if (i <= 0 || i >= Save.Team.Count) return; (Save.Team[0], Save.Team[i]) = (Save.Team[i], Save.Team[0]); RefreshCompanion(); }
    public void RefreshCompanion() { dirty = true; if (Save.Team.Count == 0) { Companion = null; return; } var pos = Companion?.Pos; Companion = NewActor(Lead()!); if (pos is { } p) Companion.Pos = p; else heel.Reset(); Stage.Burst(Companion.Mid, 0xFFD98A, 14, 1.6f, .06f, .7f, 1, 0); }

    // --- Shared world ---
    public void Join(string host, int port, string pw) { if (host.Trim() == "") { Toast("Type a world address first."); return; } Net.Connect(host.Trim(), port, pw, Host.Name, Host.HomeWorld); }
    public void StartHosting() { try { StopHosting(); Hosting = new WorldServer(Cfg.HostPort, Cfg.HostPassword, 64) { LedgerPath = Path.Combine(dir, "world", "trades.log") }; Hosting.Start(); Join("127.0.0.1", Cfg.HostPort, Cfg.HostPassword); Toast($"Your world is open on port {Cfg.HostPort}.", Ui.Green); } catch (System.Net.Sockets.SocketException) { Hosting?.Dispose(); Hosting = null; Toast("That port is already in use.", Ui.Red); } }
    public void StopHosting() { Hosting?.Dispose(); Hosting = null; }

    // --- Every frame ---
    public void Update(float dt)
    {
        dt = Math.Clamp(dt, 0, .1f); Dt = dt; clock += dt; Net.Poll(); if (!Active) return; if (!Host.Ready) { Leave(); return; }
        if (Net.State == NetState.Offline && Net.WorthRetrying && Cfg.AutoJoin && Cfg.Host != "" && Hosting is null && clock > nextJoin && Save.Started) { nextJoin = clock + Math.Min(300, 20 * Math.Pow(2, joinTries++)); Join(Cfg.Host, Cfg.Port, Cfg.Password); } if (Net.State == NetState.Online) joinTries = 0;
        Net.SetPresence(Host.Suspended ? 0 : Host.Territory, Host.CurrentWorld, Host.Instance, Save.Started ? Save.Team.FirstOrDefault() : null, Occupied || !Save.Started); Host.ShowNativeHud(Host.Suspended || !Cfg.HideHud);
        Host.WantKeys(!Host.Suspended && (Battle is not null || Invitation is not null || Learning.Count > 0), !Host.Suspended && (Satchel.Open || Battle is not null)); if (Host.Suspended) { Prompt = ""; if (Satchel.Open) Satchel.Open = false; if (clock > nextSave) Flush(); return; }
        Intro += dt; BannerAge += dt; if (BannerAge > 2.8f && banners.TryDequeue(out var nb)) { Banner = nb.T; BannerSub = nb.S; BannerAge = 0; } for (int i = Toasts.Count - 1; i >= 0; i--) { var t = Toasts[i]; t.Age += dt; if (t.Age > 5) Toasts.RemoveAt(i); else Toasts[i] = t; }
        if (Host.Territory != zone) NewZone(); if (clock > nextSave) Flush(); if (clock > nextScan) { nextScan = clock + .8; Scan(); }
        if (Host.Pressed(GameKey.Satchel) && Battle is null && Talk is null && Learning.Count == 0 && Save.Started) { if (Satchel.Open) Satchel.Close(); else Satchel.Show(Trade is not null ? Page.Trade : Page.Team); } if (Host.Pressed(GameKey.Back)) { if (Satchel.Open) Satchel.Back(); else if (Battle is { Choosing: true }) Choose(8); }
        var stepped = Host.PlayerPos - lastPos; stepped.Y = 0; lastPos = Host.PlayerPos; if (dt > 0) pace += (MathF.Min(12, stepped.Length() / dt) - pace) * MathF.Min(1, dt * 6); Stage.Gather(all, Host.PlayerPos);
        TickWild(dt); TickCompanion(dt); TickFellows(dt); foreach (var s in Sights) TickSight(s, dt);
        if (Guide is not null) { Guide.Face(Host.PlayerPos, dt, 4); Stage.Settle(Guide, dt); } if (Elder is { } el) { if (Battle?.Foe != el.A) { el.A.Face(Host.PlayerPos, dt, 1.5f); Stage.Settle(el.A, dt); } } foreach (var s in Starters) { s.A.Face(Host.PlayerPos, dt, 4); Stage.Settle(s.A, dt); }
        if (!Save.Started) Opening(); if (Talk is not null) TickTalk(dt); else if (Battle is not null) TickBattle(dt); else if (Learning.Count > 0) { Prompt = ""; for (int i = 0; i < 5; i++) if (Host.Pressed(GameKey.D1 + i)) { Learn(i); break; } } else FindPrompt();
        if (Invitation is { } iv) { if (Host.Pressed(GameKey.D1)) AnswerInvite(true); else if (Host.Pressed(GameKey.D2)) AnswerInvite(false); }
        all.Clear(); all.AddRange(Wild.Select(w => w.A)); all.AddRange(Sights.Select(s => s.A)); all.AddRange(Fellows.Values.Select(f => f.A)); all.AddRange(Starters.Select(s => s.A)); if (Companion is not null) all.Add(Companion); if (Guide is not null) all.Add(Guide); if (Elder is { } e2) all.Add(e2.A); leaving.RemoveAll(a => !a.Hidden || a.Fade < .03f); all.AddRange(leaving); if (Battle is not null) { if (!all.Contains(Battle.Ally)) all.Add(Battle.Ally); if (!all.Contains(Battle.Foe)) all.Add(Battle.Foe); } Stage.Tick(all, dt * (Hurry ? 2.4f : 1));
    }
    public void AnswerInvite(bool yes) { if (Invitation is not { } i) return; Net.Answer(i.Id, yes); Invitation = null; }
    public void Draw() { if (!Active || !Host.Ready || Host.Suspended) return; Stage.Draw(all); Hud.Draw(); }

    bool Near(Actor a, float r) { var d = a.Pos - Host.PlayerPos; return d.X * d.X + d.Z * d.Z < r * r && MathF.Abs(d.Y) < 6; }
    static float Flat(Vector3 a, Vector3 b) { a -= b; return MathF.Sqrt(a.X * a.X + a.Z * a.Z); }
    void NewZone()
    {
        Conclude(); zone = Host.Territory; ClearWorld(); if (Battle is not null) { if (Battle.Kind == BattleKind.Duel) Net.ForfeitDuel(); Battle = null; Hurry = false; Companion = Lead() is { } ld ? NewActor(ld) : null; Host.Music(Track.Road); } Talk = null; Zone = Zones.Get(zone, Host.FieldZone); idleUntil = clock + 4; heel.Reset(); if (Companion is not null) { Companion.Pos = Host.PlayerPos; Companion.Fade = 0; } string n = Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName;
        if (Save.Started) Announce(n, Zone is null ? "No wild kith here. A good place to rest." : $"Wild kith, levels {Zone.MinLevel}-{Zone.MaxLevel}");
    }
    void Scan()
    {
        Resting = Host.Aetheryte is { } ae && Vector3.Distance(ae, Host.PlayerPos) < 14; if (Zone is null || !Save.Started) return; var p = Host.PlayerPos; bool night = Host.EorzeaHour is < 6 or >= 18; long now = Unix; foreach (var k in Save.Done.Where(x => x.Value < now).Select(x => x.Key).ToList()) { Save.Done.Remove(k); dirty = true; }
        Spawner.SpawnsNear(zone, Host.Instance, p.X, p.Z, now, night, 48, spawnBuf); Wild.RemoveAll(w => { bool out_ = Battle?.Wild != w.Spawn && (gone.Contains(w.Key) || Vector3.Distance(w.A.Pos, p) > 75 || (!spawnBuf.Any(s => s.Id == w.Key) && Flat(w.A.Pos, p) > 20)); if (out_) Retire(w.A); return out_; });
        int tries = clock < idleUntil + 3 ? 4 : 2; foreach (var s in spawnBuf.OrderBy(s => (s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z)).Take(9))
        {
            if (tries == 0) break; if (Wild.Count >= 9 || gone.Contains(s.Id) || later.GetValueOrDefault(s.Id) > clock || Wild.Any(w => w.Key == s.Id) || (s.X - p.X) * (s.X - p.X) + (s.Z - p.Z) * (s.Z - p.Z) < 64) continue; tries--; var a = NewActor(s.Kith); a.Yaw = s.Facing; a.FadeRate = 2.2f;
            // Never inside a wall, on a sliver of ledge or somewhere you couldn't walk to. The view may be different later, so look again then.
            if (!Stage.Place(a, s.X, s.Z, p.Y) || Stage.Crowded(a, a.Pos, .8f, out _) || !Stage.Roomy(a.Pos, a.Radius) || !Stage.Reachable(a.Pos, p)) { later[s.Id] = clock + 20; continue; } Wild.Add(new WildOne { Spawn = s, A = a, Goal = a.Pos, Yaw = a.Yaw, Think = whim.NextSingle() * 6, Nature = NatureOf(s.Kith, Save.Team.Count > 0 ? Save.Team[0].Level : 5) });
        }
        Spawner.SightsNear(zone, Host.Instance, p.X, p.Z, now, 44, sightBuf); Sights.RemoveAll(s => { bool out_ = Battle?.Rival != s.S && Talk?.Who != s.A && (Save.Done.ContainsKey(s.S.Id) || Vector3.Distance(s.A.Pos, p) > 70); if (out_) Retire(s.A); return out_; }); tries = 2;
        foreach (var s in sightBuf) { if (tries == 0) break; if (Sights.Count >= 8 || Save.Done.ContainsKey(s.Id) || later.GetValueOrDefault(s.Id) > clock || Sights.Any(x => x.S.Id == s.Id)) continue; tries--; var a = new Actor { Model = s.Kind == SightKind.Rival ? KithModels.Rival + (int)s.Element : KithModels.Pickup + s.Item switch { "paper" => 0, "glimmer" => 1, "salve" => 2, "tonic" => 3, _ => 4 }, Yaw = s.Facing, Seed = s.X % 5, Fade = 0, FadeRate = 3 }; if (!Stage.Place(a, s.X, s.Z, p.Y) || !Stage.Roomy(a.Pos, .5f) || !Stage.Reachable(a.Pos, p)) { later[s.Id] = clock + 20; continue; } Sights.Add(new SightActor { S = s, A = a, Yaw = s.Facing }); }
        if (Zones.ElderIn(zone) is { } el && !Save.HasSigil(el.Index)) { if (Elder is null && Host.Aetheryte is { } at && later.GetValueOrDefault("elder") <= clock) { later["elder"] = clock + 6; var a = new Actor { Model = el.Species, Elder = true, Scale = 2.1f, Fade = 0 }; for (int i = 0; i < 12 && Elder is null; i++) { float ang = .8f + i * 1.6f; if (Stage.Place(a, at.X + MathF.Cos(ang) * 17, at.Z + MathF.Sin(ang) * 17, at.Y) && (i > 7 || Stage.Roomy(a.Pos, 1.5f) && Stage.Reachable(a.Pos, at))) Elder = (a, el); } } } else if (Battle?.Elder is null && (Elder is not { } last || Talk?.Who != last.A)) Elder = null;
    }

    /// <summary>The first kith able to walk with you.</summary>
    Kith? Lead() => Save.Team.FirstOrDefault(k => k.Hp > 0) ?? Save.Team.FirstOrDefault();
    /// <summary>Decides a waiting move: 0-3 replaces that move, 4 keeps things as they are.</summary>
    public void Learn(int slot)
    {
        if (Learning.Count == 0) return; var (k, key) = Learning[0]; Learning.RemoveAt(0); string n = KithFactory.DisplayName(k), m = GameData.GetMove(key).Name;
        if (slot is >= 0 and < 4 && slot < k.Moves.Count) { string old = GameData.GetMove(k.Moves[slot]).Name; k.Moves[slot] = key; Toast($"{n} forgot {old} and learned {m}!", Ui.Gold); Host.Play(Sfx.LevelUp); } else { Toast($"{n} did not learn {m}. You can still teach it from the satchel."); Host.Play(Sfx.Click); } dirty = true;
    }
    /// <summary>How a wild kith behaves around people: its temperament first, coloured by its element and by how it measures up to yours.</summary>
    public static Nature NatureOf(Kith k, int lead)
    {
        var up = GameData.TemperamentStats(k.Temperament).Up; var sp = GameData.GetSpecies(k.Species); bool fierce = sp.Primary is Element.Fire or Element.Shadow or Element.Venom or Element.Storm, gentle = sp.Primary is Element.Water or Element.Plant or Element.Ice or Element.Wind, small = k.Level <= lead - 6;
        int bold = (up == Stat.Might ? 3 : up == Stat.Swift ? 1 : up == Stat.Ward ? -1 : 0) + (fierce ? 2 : 0) - (small ? 3 : 0), shy = (up == Stat.Ward ? 3 : up == Stat.Swift ? 2 : 0) + (gentle ? 1 : 0) + (small ? 2 : 0) + (sp.Rarity == Rarity.Rare ? 1 : 0);
        return bold >= 3 ? Nature.Bold : shy >= 3 ? Nature.Shy : up == Stat.Spirit || sp.Primary is Element.Mind or Element.Light ? Nature.Curious : Nature.Calm;
    }
    void Do(WildOne w, Doing d) { w.Doing = d; w.Since = 0; w.Lost = 0; if (d == Doing.Idle) { w.Yaw = w.A.Yaw; w.Think = 2 + whim.NextSingle() * 6; } }
    void TickWild(float dt)
    {
        foreach (var w in Wild) w.A.Hidden = Battle is not null && !Battle.All.Any(x => x.A == w.A) && Flat(w.A.Pos, Battle.Centre) < 11; int strolling = Wild.Count(w => w.Doing == Doing.Stroll); var you = Host.PlayerPos; bool peace = !Free || Invitation is not null || clock < idleUntil || Host.Mounted;
        foreach (var w in Wild)
        {
            if (Battle?.Wild == w.Spawn) continue; var a = w.A; float d = Flat(a.Pos, you), near = d - a.Radius; bool level = MathF.Abs(a.Pos.Y - you.Y) < 4; w.Since += dt; w.Cool -= dt;
            // Noticing you takes a clear line of sight, and only once it has finished with the last surprise.
            if (w.Doing is Doing.Idle or Doing.Stroll && !peace && w.Cool <= 0 && near < 9 && level && a.Fade > .6f && clock >= w.NextEye) { w.NextEye = clock + .6; if (Stage.Clear(a.Mid, you + new Vector3(0, 1.3f, 0))) { Do(w, Doing.Look); if (w.Bold && Cfg.BoldKith) { Host.Play(Sfx.Alert); Stage.Float(a.Top, "!", Ui.Gold, 46); } } }
            if (peace && w.Doing is Doing.Look or Doing.Approach or Doing.Retreat or Doing.Chase) { if (peace) { Do(w, Doing.Idle); w.Cool = MathF.Max(w.Cool, 2); } }
            switch (w.Doing)
            {
                case Doing.Look:
                    a.Face(you, dt, 5); Stage.Settle(a, dt); if (w.Since < .85f) break; if (near > 12) { Do(w, Doing.Idle); break; }
                    if (w.Bold && Cfg.BoldKith && level) Do(w, Doing.Chase); else if (w.Nature == Nature.Curious && near > 2.6f) Do(w, Doing.Approach); else if (w.Nature == Nature.Shy && w.Shied < 2 && near < 7 && (pace > 2 || near < 2.5f)) { if (Backstep(w, you)) { w.Shied++; Do(w, Doing.Retreat); } else w.Shied = 9; } else if (w.Since > 4.5f) { if (near < 5) break; Do(w, Doing.Idle); w.Cool = 5; w.Shied = 0; } break;
                case Doing.Approach:
                    a.Face(you, dt, 4); if (near > 2.3f && w.Since < 7) { if (!Stage.Move(a, you, 1.7f + a.Radius * .4f, dt, false) || Walled(w, you, dt)) w.Since = 7; } else { Stage.Settle(a, dt); if (w.Since > 11) { Do(w, Doing.Idle); w.Cool = 14; } } if (near > 13) { Do(w, Doing.Idle); w.Cool = 6; } break;
                case Doing.Retreat:
                    if (w.Since > 2.4f || Flat(a.Pos, w.Goal) < .3f || !Stage.Move(a, w.Goal, 3.1f, dt, false)) Do(w, Doing.Look); break;
                case Doing.Chase:
                    // A fair chase: slower than your run, never over a cliff or through a wall, and it tires.
                    if (!Cfg.BoldKith || near > 13 || !level || w.Since > 8 || Flat(a.Pos, a.Home) > 22 || !Stage.Move(a, you, 4.1f, dt, false) || Walled(w, you, dt)) { Do(w, Doing.Idle); w.Cool = 14; w.Think = 2.5f; break; } if (near < 1.4f && a.Speed >= 0) { StartWild(w); return; } break;
                case Doing.Stroll:
                    if (w.Since > 9 || Flat(a.Pos, w.Goal) < .25f || !Stage.Move(a, w.Goal, 1 + MathF.Min(.8f, a.Radius * .5f), dt, false)) Do(w, Doing.Idle); break;
                default:
                    if (Battle is { } b && Flat(a.Pos, b.Centre) < 18) a.Face(b.Centre, dt, 3); else if (near < 5 && level) a.Face(you, dt, 3); else a.Turn(w.Yaw, dt, 2.2f); Stage.Settle(a, dt); if ((w.Think -= dt) > 0 || a.Hidden) break;
                    if (Stage.Crowded(a, a.Pos, .25f, out var away)) { w.Goal = a.Pos + Vector3.Normalize(away + new Vector3(.001f, 0, 0)) * (1.2f + a.Radius); if (Stage.Stroll(a, w.Goal, out w.Goal)) Do(w, Doing.Stroll); else w.Think = 1; break; }
                    // Far from you nobody would notice more than a glance; close by, only a few wander at once.
                    if (whim.NextSingle() < .35f || d > 45) { w.Yaw = a.Yaw + (whim.NextSingle() - .5f) * 2.6f; w.Think = 2 + whim.NextSingle() * 4; break; } if (strolling >= 1 + Wild.Count / 4) { w.Think = .8f + whim.NextSingle() * 2; break; }
                    float ang = whim.NextSingle() * MathF.Tau, r = 1 + whim.NextSingle() * 4; var to = a.Home + new Vector3(MathF.Cos(ang) * r, 0, MathF.Sin(ang) * r); var gap = to - a.Pos; gap.Y = 0; float len = gap.Length(); if (len > 6) to = a.Pos + gap * (6 / len);
                    if (len > .8f && !Stage.Crowded(a, to, .7f, out _) && !Wild.Any(o => o != w && Flat(o.Goal, to) < o.A.Radius + a.Radius + .7f) && Stage.Stroll(a, to, out w.Goal)) { Do(w, Doing.Stroll); strolling++; } else w.Think = 1 + whim.NextSingle() * 1.5f; break;
            }
        }
    }
    /// <summary>Has something solid come between them for a while?</summary>
    bool Walled(WildOne w, Vector3 you, float dt) { if (clock >= w.NextEye) { w.NextEye = clock + .4; w.Lost = Stage.Clear(w.A.Mid, you + new Vector3(0, 1, 0)) ? 0 : w.Lost + 1; } return w.Lost >= 2; }
    bool Backstep(WildOne w, Vector3 you)
    {
        var a = w.A; var back = a.Pos - you; back.Y = 0; back = back.LengthSquared() < .01f ? new(0, 0, 1) : Vector3.Normalize(back); foreach (float turn in new[] { .25f, -.45f, 1f, -1.2f }) { var to = a.Pos + Vector3.Transform(back, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)) * 3.6f; if (Flat(to, a.Home) < 12 && !Stage.Crowded(a, to, .4f, out _) && Stage.Stroll(a, to, out w.Goal)) return true; } return false;
    }
    void TickSight(SightActor s, float dt)
    {
        var a = s.A; if (s.S.Kind == SightKind.Rival) { if (Near(a, 9) || Talk?.Who == a) { a.Face(Host.PlayerPos, dt, 4); if (!s.Hailed && !a.Hidden && Free) { s.Hailed = true; Host.Play(Sfx.Alert); } } else { if ((s.Look -= dt) <= 0) { s.Look = 3 + whim.NextSingle() * 5; s.Yaw = s.S.Facing + (whim.NextSingle() - .5f) * 1.8f; } a.Turn(s.Yaw, dt, 2); } } Stage.Settle(a, dt);
    }

    /// <summary>Walks a companion at its Keeper's side. It keeps to the path they took, a little behind and to one side where there is room, and makes itself at home when they stop.</summary>
    void Follow(Actor a, Follower f, Vector3 lead, float rot, bool hide, bool mine, float dt)
    {
        float r = a.Radius, gap = 1.1f + r * 1.25f, wide = .65f + r; bool walked = f.Trail.Lay(lead); if (!walked) f.Lost = true; if (dt > 0) { float v = f.Known ? MathF.Min(14, Flat(lead, f.Last) / dt) : 0; f.Lead += (v - f.Lead) * MathF.Min(1, dt * 8); } f.Last = lead; f.Known = true;
        if (hide) { a.Hidden = true; f.Lost = true; Stage.Settle(a, dt); return; } if (f.Lost) { if (a.Fade > .06f) { a.Hidden = true; Stage.Settle(a, dt); return; } Rejoin(a, f, lead, rot, gap, wide); return; } a.Hidden = false;
        float flat = Flat(a.Pos, lead), end = f.Trail.End; f.S = Math.Clamp(f.S, f.Trail.Start, end); while (f.S + .25f <= end && Flat(f.Trail.At(f.S + .25f), a.Pos) <= Flat(f.Trail.At(f.S), a.Pos) + .001f) f.S += .25f;
        if (flat > 30 || MathF.Abs(a.Pos.Y - lead.Y) > 16) { f.Lost = true; return; }
        // The leader doubled back or circled: cut across if the way is open.
        if (f.Going && end - f.S > flat * 1.5f + 2 && flat < 9 && MathF.Abs(a.Pos.Y - lead.Y) < .9f && clock >= f.NextCut) { f.NextCut = clock + .5; if (Stage.Clear(a.Pos + new Vector3(0, .8f, 0), lead + new Vector3(0, .8f, 0))) f.S = MathF.Max(f.S, end - gap); }
        bool apart = MathF.Abs(a.Pos.Y - lead.Y) > 2.2f && !a.InAir; if (!f.Going) { if (flat > gap + (f.Lead > 2.5f ? .9f : 1.7f) || apart && f.Lead < 1) { f.Going = true; f.Stepping = false; f.Stuck = 0; f.Probe = 0; } else { Idle(a, f, lead, rot, gap, wide, mine, dt); return; } }
        float left = end - gap - f.S, ahead = MathF.Min(f.S + 1.3f + a.Speed * .28f, MathF.Max(end - gap, f.S)); var at = f.Trail.At(ahead); float on = MathF.Min(f.S + 1.3f, end); var dir = f.Trail.At(MathF.Min(end, on + .5f)) - f.Trail.At(on - .8f); dir.Y = 0; dir = dir.LengthSquared() < .01f ? new(MathF.Sin(rot), 0, MathF.Cos(rot)) : Vector3.Normalize(dir); var beside = new Vector3(dir.Z, 0, -dir.X) * f.Side * wide;
        // Beside the path where there is room; on it through doors and along bridges.
        f.Closed -= a.Speed * dt; if ((f.Probe -= a.Speed * dt) <= 0) { f.Probe = mine ? 1.2f : 2.2f; if (f.Closed <= 0) { var from = a.Pos + new Vector3(0, .75f, 0); var to = at + beside + new Vector3(0, .75f, 0); var on2 = to - from; float l = on2.Length(); if (l > .3f && !Stage.Clear(from, to + on2 / l * (r + .5f))) Narrow(f); else f.OpenTo = 1; } }
        f.Open += Math.Clamp(f.OpenTo - f.Open, -5 * dt, 2.5f * dt); var goal = at + beside * f.Open; float speed = Math.Clamp(f.Lead + left * 1.5f, 1.4f, 13); // On the inside of a sharp corner the nearest bit of path can fall behind; reaching the mark counts as passing it.
        if (Flat(a.Pos, goal) < 1) f.S = MathF.Max(f.S, ahead - .5f); if (!apart && Flat(a.Pos, goal) < .3f && f.Lead < .4f && left < .8f || left < .2f && f.Lead < .4f && flat < gap + wide + .3f && !apart) { f.Going = false; f.Wait = 1.2f + whim.NextSingle() * 2; f.Yaw = rot; f.WatchLead = whim.Next(2) == 0; Stage.Settle(a, dt); return; }
        a.OffPath = false; Stage.Move(a, goal, speed, dt, true, f.Trail.At(f.S + 1).Y, MathF.Min(f.Trail.At(f.S + 3).Y, f.Trail.At(f.S + 6).Y)); if (a.OffPath && f.Open > .15f) { Narrow(f); f.Open *= .3f; }
        if (a.Speed < .35f && (flat > gap + 3 || apart)) { if ((f.Stuck += dt) > 2.5f) f.Lost = true; } else f.Stuck = 0;
    }
    static void Narrow(Follower f) { if (f.OpenTo == 0 || f.Open < .1f) f.Side = -f.Side; f.OpenTo = 0; f.Closed = 2.4f; }
    /// <summary>Left behind for good, or just climbed down from a mount: fade in beside the Keeper.</summary>
    void Rejoin(Actor a, Follower f, Vector3 lead, float rot, float gap, float wide)
    {
        Vector3 back = new(-MathF.Sin(rot), 0, -MathF.Cos(rot)), side = new(-back.Z, 0, back.X), best = lead; foreach (var to in new[] { back * gap + side * wide * f.Side, back * gap - side * wide * f.Side, side * (gap + .3f), -side * (gap + .3f), back * gap }) { var q = lead + to; if (!Stage.Floor(q.X, q.Z, lead.Y, out var y, 3) || MathF.Abs(y - lead.Y) > 1.5f || !Stage.Clear(lead + new Vector3(0, .9f, 0), new(q.X + to.X * .3f, y + .8f, q.Z + to.Z * .3f))) continue; best = new(q.X, y, q.Z); break; }
        if (best == lead && Stage.Floor(lead.X, lead.Z, lead.Y, out var ly, 4)) best.Y = ly; Stage.Warp(a, best); a.Yaw = Actor.Wrap(rot); a.Hidden = false; a.Fade = 0; f.Lost = f.Going = f.Stepping = false; f.Trail.Clear(); f.Trail.Lay(lead); f.S = f.Trail.End; f.Open = f.OpenTo = 1; f.Stuck = f.InWay = 0; f.Wait = 1.5f; f.Yaw = a.Yaw;
    }
    /// <summary>Is it standing between the camera and your character?</summary>
    bool InView(Actor a, Vector3 at, Vector3 lead)
    {
        var cam = Host.View.CameraPos; var line = lead - cam; var to = at - cam; float q = line.X * line.X + line.Z * line.Z; if (q < .5f) return false; float t = (to.X * line.X + to.Z * line.Z) / q; if (t is < 0 or > .97f) return false; float off = MathF.Abs(to.X * line.Z - to.Z * line.X) / MathF.Sqrt(q); return off < a.Radius + .3f && cam.Y + (lead.Y + .1f - cam.Y) * t < at.Y + a.Top.Y - a.Pos.Y;
    }
    void Idle(Actor a, Follower f, Vector3 lead, float rot, float gap, float wide, bool mine, float dt)
    {
        float r = a.Radius, flat = Flat(a.Pos, lead); if (f.Stepping) { f.Step -= dt; if (f.Step <= 0 || Flat(a.Pos, f.Goal) < .15f || !Stage.Move(a, f.Goal, flat < r + .6f ? 2.6f : 1.5f, dt, false)) { f.Stepping = false; f.Wait = 2 + whim.NextSingle() * 4; f.Yaw = a.Yaw; } return; }
        // Don't stand on anyone's toes, or in your view.
        bool toes = flat < r + .55f; if (mine && InView(a, a.Pos, lead)) f.InWay += dt; else f.InWay = 0; if ((toes || f.InWay > 1.1f) && f.Probe <= 0) { f.Probe = .5f; float now = MathF.Atan2(a.Pos.X - lead.X, a.Pos.Z - lead.Z); foreach (float turn in toes ? new[] { 0, .7f, -.7f, 1.5f, -1.5f, 2.3f } : [.9f, -.9f, 1.4f, -1.4f, 2f, -2f]) if (Go(now + turn, gap)) { f.InWay = 0; return; } } f.Probe -= dt;
        bool Go(float ang, float dist) { var to = lead + new Vector3(MathF.Sin(ang), 0, MathF.Cos(ang)) * dist; if (mine && InView(a, to, lead) || Stage.Crowded(a, to, .1f, out _) || !Stage.Stroll(a, to, out f.Goal)) return false; f.Stepping = true; f.Step = 3; return true; }
        if (f.WatchLead) a.Face(lead, dt, 3); else a.Turn(f.Yaw, dt, 2.5f); Stage.Settle(a, dt); if ((f.Wait -= dt) > 0) return; f.Wait = 2.5f + whim.NextSingle() * 4.5f; int pick = whim.Next(11); f.WatchLead = pick < 4; if (pick is >= 4 and < 6) f.Yaw = rot; else if (pick is 6 or 7) f.Yaw = a.Yaw + (whim.NextSingle() - .5f) * 2.6f; else if (pick > 7) { float ang = MathF.Atan2(a.Pos.X - lead.X, a.Pos.Z - lead.Z) + (whim.NextSingle() - .5f) * 1.1f; Go(ang, Math.Clamp(flat + (whim.NextSingle() - .5f) * 1.2f, r + 1, gap + 1)); }
    }
    void TickCompanion(float dt) { if (Companion is null) return; if (Battle is not null) { heel.Trail.Lay(Host.PlayerPos); heel.Last = Host.PlayerPos; heel.Going = heel.Stepping = false; if (Battle.Spots[0].Any(x => x.A == Companion)) return; } Follow(Companion, heel, Host.PlayerPos, Host.PlayerRot, Host.Mounted || Battle is not null || Save.Team.All(k => k.Hp <= 0), true, dt); }
    void TickFellows(float dt)
    {
        foreach (var f in Fellows.Values) f.Seen = false; if (Net.State == NetState.Online && Net.Nearby.Count > 0) foreach (var o in Host.Others) foreach (var p in Net.Nearby.Values) if (p.Name == o.Name && p.HomeWorld == o.World) { string k = p.Name + "@" + p.HomeWorld; if (!Fellows.TryGetValue(k, out var f)) Fellows[k] = f = new FellowKeeper { A = new Actor { Pos = o.Pos, Fade = 0, Seed = p.Id % 9 } }; f.Body = o; f.P = p; f.Seen = true; f.A.Model = Math.Max(1, p.CompanionSpecies); f.A.Prismatic = p.CompanionPrismatic; Follow(f.A, f.F, o.Pos, o.Rot, p.CompanionSpecies == 0 || Battle is { Kind: BattleKind.Duel } && (p.Busy || p.Id == duelFoe?.Id), false, dt); }
        foreach (var k in Fellows.Where(f => !f.Value.Seen).Select(f => f.Key).ToList()) { Retire(Fellows[k].A); Fellows.Remove(k); }
    }

    // --- Things you can walk up to ---
    void FindPrompt()
    {
        Prompt = ""; promptDo = null; if (Satchel.Open || Host.Mounted || Invitation is not null) return; float best = 99; void Offer(float d, float reach, string t, string who, Action a, float first = 0) { if (d < reach && d - first < best) { best = d - first; Prompt = t; PromptWho = who; promptDo = a; } }
        foreach (var s in Starters) Offer(Flat(s.A.Pos, Host.PlayerPos), 2.4f, $"Choose {GameData.GetSpecies(s.K.Species).Name}", "", () => ChooseStarter(s.K, s.A)); if (!Save.Started)
        {
            if (Starters.Count > 0 && Guide is { } tallow && !Host.Mounted && Starters.All(s => Flat(s.A.Pos, Host.PlayerPos) > 40)) { foreach (var s in Starters) Retire(s.A); Starters.Clear(); Beside(tallow, Ahead(Host.PlayerPos, Host.PlayerRot, 3.2f, 1.6f)); tallow.Fade = 0; ShowStarters(); Toast("Tallow and the youngsters hurry after you."); } else DoPrompt(); return;
        }
        // People come first: a curious kith at your feet shouldn't talk over a rival or an Elder.
        for (int i = Sights.Count - 1; i >= 0; i--) { var s = Sights[i]; float d = Flat(s.A.Pos, Host.PlayerPos); if (s.S.Kind == SightKind.Pickup) { if (d < 1.7f && MathF.Abs(s.A.Pos.Y - Host.PlayerPos.Y) < 3) { Sights.RemoveAt(i); PickUp(s); } } else if (!s.A.Hidden && !Save.Done.ContainsKey(s.S.Id)) Offer(d, 4, "Battle", s.S.Name, () => MeetRival(s), 3); }
        foreach (var w in Wild) Offer(Flat(w.A.Pos, Host.PlayerPos) - w.A.Radius, 4.2f, "Approach", $"wild {GameData.GetSpecies(w.Spawn.Kith.Species).Name}", () => StartWild(w)); if (Elder is { } e) Offer(Flat(e.A.Pos, Host.PlayerPos) - e.A.Radius, 6, "Challenge the Elder", e.E.Name, () => MeetElder(e.A, e.E), 3);
        foreach (var f in Fellows.Values) if (f.P is { Busy: false } p) Offer(Flat(f.Body.Pos, Host.PlayerPos) + .5f, 4, "Greet", p.Name, () => { Satchel.Greeting = p.Id; Satchel.Show(Page.Keepers); }); if (Resting && Prompt == "") Offer(50, 99, "Rest and trade at the aetheryte", "", Rest); DoPrompt();
    }
    void DoPrompt() { if (promptDo is not null && Host.Pressed(GameKey.Interact)) { var a = promptDo; promptDo = null; Prompt = ""; a(); } }
    public void ClickPrompt() { var a = promptDo; promptDo = null; Prompt = ""; a?.Invoke(); }
    void PickUp(SightActor s)
    {
        var it = s.S.Item; int n = it switch { "paper" => 3, "glimmer" => 25 + rng.Next(30), _ => 1 }; if (!Shop.Give(Save, it, n)) { Save.Glimmer += 30; Toast("Full up. You sell it on for 30 glimmer."); } else Toast(it switch { "paper" => "Found 3 paper lanterns", "glimmer" => $"Found {n} glimmer", "salve" => "Found a salve", "tonic" => "Found a bright tonic", _ => "Found a starbell" }, Ui.Gold); Save.Done[s.S.Id] = Unix + 7200; Host.Play(Sfx.Pickup); Stage.Burst(s.A.Mid, 0xFFE08A, 18, 1.8f, .06f, .8f, 1, 1); dirty = true;
    }
    void Rest() { Shop.Rest(Save); dirty = true; Host.Play(Sfx.Rest); Stage.Burst(Host.PlayerPos + new Vector3(0, 1, 0), 0x9BD3F0, 30, 2, .07f, 1.2f, 1, -1); Toast("Everyone is rested.", Ui.Green); Satchel.Show(Page.Shop); }

    // --- Dialogue and the opening ---
    public void Say(string who, Actor? a, Action? done, params string[] pages) { Talk = new Dialogue { Speaker = who, Who = a, Pages = pages.ToList(), Done = done }; Prompt = ""; Host.Play(Sfx.Open); }
    void TickTalk(float dt) { var t = Talk!; t.Age += dt; if (t.Leash && t.Who is { } who && (Host.Mounted || Vector3.Distance(who.Pos, Host.PlayerPos) > 14)) { Talk = null; Toast($"You leave {t.Speaker} to it."); return; } if (Host.Pressed(GameKey.Interact)) NextPage(); }
    public void NextPage() { if (Talk is not { } t) return; if (t.Age * 55 < t.Pages[t.Page].Length) { t.Age = 99; return; } Host.Play(Sfx.Click); t.Age = 0; if (++t.Page >= t.Pages.Count) { Talk = null; t.Done?.Invoke(); } }
    void Opening()
    {
        if (Intro < 4.5f || Guide is not null) return; var f = Host.PlayerPos; float r = Host.PlayerRot; Guide = new Actor { Model = KithModels.Guide, Fade = 0, Pos = f }; var gp = Ahead(f, r, 3.2f, 1.6f); Beside(Guide, gp); Stage.Burst(Guide.Mid, 0xFFC65A, 40, 2.5f, .08f, 1.2f, 1, 0);
        string me = Host.Name.Split(' ')[0]; Say("Tallow", Guide, ShowStarters, $"Oh! You can see me. Good. That means your lantern is lit, {me}. Most people walk straight through me, which is rude, but they don't know any better.", "The name's Tallow. I look after the small lights. You know this land for its wars and its crystals, but there's another one tucked in beside it, and it's full of kith.", "Kith aren't monsters, and nobody owns them. If you're patient and hold your light steady, one may decide to travel with you. We call people like that Keepers.", "Three youngsters followed me here this morning. Walk up to the one you like. Take your time. They're looking at you, too.");
    }
    /// <summary>Stands someone near you: at the spot asked for, or the nearest one around you with a floor and nothing in the way.</summary>
    void Beside(Actor a, Vector3 want)
    {
        var p = Host.PlayerPos; foreach (float turn in new[] { 0, .4f, -.4f, .8f, -.8f, 1.3f, -1.3f, 2f, -2f, 2.8f }) { var d = Vector3.Transform(want - p, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)); var q = p + d; if (!Stage.Floor(q.X, q.Z, p.Y + .8f, out var y, 4) || MathF.Abs(y - p.Y) > 1.8f || Stage.Crowded(a, q, .2f, out _) || !Stage.Clear(p + new Vector3(0, 1.2f, 0), new(q.X + d.X * .25f, y + .9f, q.Z + d.Z * .25f))) continue; Stage.Warp(a, new(q.X, y, q.Z)); a.Home = a.Pos; a.Yaw = MathF.Atan2(-d.X, -d.Z); return; }
        if (!Stage.Place(a, want.X, want.Z, p.Y)) Stage.Warp(a, want); a.Home = a.Pos;
    }
    static Vector3 Ahead(Vector3 p, float rot, float forward, float right) => p + new Vector3(MathF.Sin(rot) * forward - MathF.Cos(rot) * right, 0, MathF.Cos(rot) * forward + MathF.Sin(rot) * right);
    void ShowStarters()
    {
        var g = Guide!; float r = Host.PlayerRot; int i = 0; foreach (var no in new[] { 1, 4, 7 }) { var k = KithFactory.Create(no, 5, rng.Next()); var a = NewActor(k); var sp = Ahead(Host.PlayerPos, r, i == 1 ? 3.4f : 2.9f, new[] { -3.0f, -1.25f, 3.1f }[i]); Stage.Gather(Starters.Select(s => s.A).Append(g), Host.PlayerPos); Beside(a, sp); Stage.Burst(a.Mid, 0xFFE08A, 16, 1.8f, .06f, .9f, 1, 0); Starters.Add((a, k)); i++; } Host.Play(Sfx.Bond);
    }
    void ChooseStarter(Kith k, Actor a)
    {
        k.BondedAt = Host.ZoneName; k.BondedBy = Save.Keeper; Save.Add(k); Save.Started = true; foreach (var s in Starters) if (s.A != a) Retire(s.A); Starters.Clear(); Companion = a; heel.Join(Host.PlayerPos); dirty = true; Host.Play(Sfx.Bond); Stage.Burst(a.Mid, 0xFFE08A, 50, 3, .08f, 1.4f, 1, 0); Announce(GameData.GetSpecies(k.Species).Name, "is travelling with you");
        Say("Tallow", Guide, () => { Guide!.Hidden = true; Stage.Burst(Guide.Mid, 0xFFC65A, 30, 2, .07f, 1, 1, 0); Announce(Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName, Zone is null ? "Wild kith live out in the open fields" : $"Wild kith, levels {Zone.MinLevel}-{Zone.MaxLevel}"); }, $"{GameData.GetSpecies(k.Species).Name}! A fine choice, though I'd have said that about any of them.", "Out in the fields, walk up to wild kith to meet them. Tire one out a little, then kindle your lantern. When its trust is full, it's yours, and you're its.", "Rest at any aetheryte. Eight Elders wait beside aetherytes in the old lands, and each will give you a sigil if you prove yourself. Start with Oldmother Bramble in the Central Shroud.", "Begin somewhere gentle: Middle La Noscea, the Central Shroud or Western Thanalan. Go on, then. Mind your wick.");
    }

    // --- Battles ---
    bool CanFight() { if (Save.Team.Any(k => k.Hp > 0)) return true; Toast("Your team is worn out. Rest at an aetheryte.", Ui.Red); return false; }
    void Begin(Battle b, IList<Kith> foes, Actor foe, bool wild, Vector3 foePos)
    {
        Satchel.Open = false; int lead = Save.Team.FindIndex(k => k.Hp > 0); b.Foes = foes.ToList(); b.Engine = new BattleEngine(Save.Team, foes, wild, rng.Next()) { Night = Host.EorzeaHour is < 6 or >= 18, Known = Save.Befriended }; b.Spots[1][0].A = foe; Setup(b, foePos, lead); b.Push(b.Engine.Start()); Host.Music(b.Kind == BattleKind.Elder ? Track.Elder : Track.Battle); Host.Play(Sfx.Alert);
    }
    void Setup(Battle b, Vector3 foePos, int lead)
    {
        var p = Host.PlayerPos; if (Vector3.DistanceSquared(b.Foe.Pos, foePos) > .01f) Stage.Warp(b.Foe, foePos); b.Foe.Hidden = false; var dir = p - foePos; dir.Y = 0; dir = dir.LengthSquared() < .1f ? new(0, 0, 1) : Vector3.Normalize(dir); var k = Save.Team[Math.Max(0, lead)]; bool walks = lead == 0 && Companion is { Hidden: false, Fade: > .3f }; b.Spots[0][0].A = walks ? Companion! : NewActor(k); b.Ally.Elder = false; float gap = 2.2f + b.Foe.Radius + b.Ally.Radius, have = Flat(p, foePos); bool mayMove = b.Kind is BattleKind.Wild or BattleKind.Rival, found = false, some = false; Vector3 FoeSpot, AllySpot;
        FoeSpot = foePos; AllySpot = walks ? b.Ally.Pos : p + dir * .1f; Vector3 eye = p + new Vector3(0, 1.4f, 0), up = new(0, .8f, 0);
        // Look around you for open, fairly level ground where both can be seen. In tight places they line up along the way instead.
        foreach (bool tight in new[] { false, true })
        {
            float between = tight ? gap * .85f : gap, room = between + b.Ally.Radius + 1.2f, aside = tight ? 0 : 1.5f + b.Ally.Radius;
            foreach (float turn in new[] { 0, .5f, -.5f, 1f, -1f, 1.6f, -1.6f, 2.4f, -2.4f, 3.1f })
            {
                var q = Vector3.Transform(dir, Quaternion.CreateFromAxisAngle(Vector3.UnitY, turn)); var f0 = mayMove && (have < room || turn != 0 || tight) ? p - q * MathF.Max(room, MathF.Min(have, room + 3)) : foePos; var a0 = f0 + q * between + new Vector3(q.Z, 0, -q.X) * (turn >= 0 ? -aside : aside);
                if (!Stage.Floor(f0.X, f0.Z, (mayMove ? p.Y : foePos.Y) + .9f, out var fy, 3.6f) || !Stage.Floor(a0.X, a0.Z, p.Y + .9f, out var ay, 3.6f) || MathF.Abs(fy - ay) > 1.6f || MathF.Abs(ay - p.Y) > 2.4f || Flat(a0, p) < .6f + b.Ally.Radius) continue; Vector3 gf = new(f0.X, fy, f0.Z), ga = new(a0.X, ay, a0.Z), mid = (gf + ga) / 2;
                if (!Stage.Floor(mid.X, mid.Z, mid.Y + .5f, out var my, 3) || MathF.Abs(my - mid.Y) > .8f) continue; if (!some) { some = true; FoeSpot = gf; AllySpot = ga; } if (!Stage.Clear(gf + up, ga + up) || !Stage.Clear(eye, gf + up) || !Stage.Clear(eye, ga + up)) continue; FoeSpot = gf; AllySpot = ga; found = true; break;
            }
            if (found) break;
        }
        if (!walks) Stage.Warp(b.Ally, AllySpot); else if (Flat(b.Ally.Pos, AllySpot) > 12) { Stage.Warp(b.Ally, AllySpot); b.Ally.Fade = 0; } b.Spots[0][0].Place = AllySpot; b.Spots[1][0].Place = FoeSpot; b.Centre = (AllySpot + FoeSpot) / 2;
        // The second of each pair stands beside the first, on whichever side has floor.
        foreach (int side in new[] { 0, 1 }) { var one = b.Spots[side][0].Place; var line = b.Centre - one; line.Y = 0; line = line.LengthSquared() < .01f ? new(0, 0, 1) : Vector3.Normalize(line); var across = new Vector3(line.Z, 0, -line.X); float wide = 1.5f + b.Spots[side][0].A.Radius; b.Spots[side][1].Place = one + across * wide; foreach (float w in new[] { wide, -wide, wide * .7f, -wide * .7f }) { var q = one + across * w; if (Stage.Floor(q.X, q.Z, one.Y + .9f, out var y, 3) && MathF.Abs(y - one.Y) < 1.2f && Flat(q, p) > .7f) { b.Spots[side][1].Place = new(q.X, y, q.Z); break; } } }
         Battle = b; Prompt = "";
    }
    void StartWild(WildOne w) { if (Battle is not null || !CanFight()) { idleUntil = clock + 8; return; } Begin(new Battle(this) { Kind = BattleKind.Wild, Wild = w.Spawn, FoeName = GameData.GetSpecies(w.Spawn.Kith.Species).Name }, [w.Spawn.Kith], w.A, true, w.A.Pos); }
    void MeetRival(SightActor s) { if (!CanFight()) return; Say(s.S.Name, s.A, () => { var team = s.S.Team; foreach (var k in team) KithFactory.Heal(k); var d = Vector3.Normalize(Host.PlayerPos - s.A.Pos + new Vector3(.001f, 0, 0)); Begin(new Battle(this) { Kind = BattleKind.Rival, Rival = s.S, FoeName = s.S.Name }, team, NewActor(team[0]), false, s.A.Pos + d * 1.7f); }, s.S.Line); Talk!.Leash = true; }
    void MeetElder(Actor a, ElderInfo e) { if (!CanFight()) return; Say(e.Name, a, () => { var k = KithFactory.Create(e.Species, e.Level, 4242 + e.Index); k.Elder = true; k.Nickname = e.Name; k.Hp = KithFactory.MaxHp(k); Begin(new Battle(this) { Kind = BattleKind.Elder, Elder = e, FoeName = e.Name }, [k], a, true, a.Pos); }, e.Greeting); Talk!.Leash = true; }
    void StartDuel(NetPlayer foe, List<BattleEvent> open)
    {
        Conclude(); Battle = null; Talk = null; duelFoe = foe; pendingTurn = 0; var b = new Battle(this) { Kind = BattleKind.Duel, FoeName = foe.Name }; b.Spots[1][0].A = new Actor { Model = open.FirstOrDefault(e => e.Kind == EventKind.Switch && e.Side == 1)?.View?.Species ?? 1, Fade = 0 }; var body = Fellows.Values.FirstOrDefault(f => f.P?.Id == foe.Id); var p = Host.PlayerPos; var there = body is not null && Flat(body.Body.Pos, p) is > 2 and < 25 ? body.Body.Pos : p + new Vector3(MathF.Sin(Host.PlayerRot), 0, MathF.Cos(Host.PlayerRot)) * 7; var d = there - p; d.Y = 0; float len = d.Length(); d /= len;
        var fp = p + d * MathF.Max(4.6f, len - 1.8f); fp.Y = there.Y; Setup(b, fp, 0); b.Push(open); Satchel.Open = false; Host.Music(Track.Battle); Host.Play(Sfx.Alert);
    }
    void TickBattle(float dt)
    {
        var b = Battle!; Hurry = !b.Choosing && Host.Pressed(GameKey.Interact) || Hurry && (b.Queue.Count > 0 || b.Wait > 0); int n = -1; for (int i = 0; i < 9; i++) if (Host.Pressed(GameKey.D1 + i)) { n = i; break; } if (n >= 0 && !b.Choosing) early = (n, clock); b.Tick(dt); if (b.Kind == BattleKind.Duel && pendingTurn > 0 && b.Queue.Count == 0 && b.Wait <= 0 && b.Result < 0) { b.Ask(pendingTurn == 2); pendingTurn = 0; }
        if (b.Finished)
        {
            if (!b.Paid) { b.Paid = true; b.Outro = .25f; if (b.Result is 0 or 3 && b.Kind != BattleKind.Duel) { if (b.Result == 0 && b.Kind != BattleKind.Elder) b.Foe.Hidden = true; b.Line = Reward(b); b.LineAge = 0; b.Outro = 1.7f; } } if ((b.Outro -= dt) > 0 && !Host.Pressed(GameKey.Interact)) return; EndBattle(); return;
        }
        if ((Host.Mounted || Flat(b.Centre, Host.PlayerPos) > 32 || Host.PlayerPos.Y - b.Centre.Y > 25) && Conclude()) return;
        if (Host.Mounted && b.Kind != BattleKind.Duel || Host.PlayerPos.Y - b.Centre.Y > 25) { if (b.Kind == BattleKind.Duel) Net.ForfeitDuel(); Toast("You ride away from the battle."); b.Result = b.Kind == BattleKind.Rival ? 1 : 2; EndBattle(); return; }
        if (!b.Warned && Flat(b.Centre, Host.PlayerPos) > 20) { b.Warned = true; Toast("Go any further and you'll leave the battle.", Ui.Red); } if (Flat(b.Centre, Host.PlayerPos) < 15) b.Warned = false;
        if (Flat(b.Centre, Host.PlayerPos) > 32) { if (b.Kind == BattleKind.Duel) { Net.ForfeitDuel(); Toast("You walked away from the duel."); } else Toast("You leave the battle behind."); b.Result = b.Kind == BattleKind.Rival ? 1 : 2; EndBattle(); return; } if (!b.Choosing) return;
        if (n < 0 && early.Key >= 0 && clock - early.At < .4 && b.Menu == BattleMenu.Moves) n = early.Key; early = (-1, -9); if (n >= 0) Choose(n);
    }
    /// <summary>Moves: 1-4 moves, 5 rest, 6 lanterns, 7 swap, 8 items, 9 leave, or back to the first kith. Team, Items, Lanterns and Aim: a place in the list, 9 goes back.</summary>
    public void Choose(int n)
    {
        if (Battle is not { Choosing: true } b) return; bool duel = b.Kind == BattleKind.Duel; void Open(BattleMenu m) { b.Menu = m; Host.Play(Sfx.Open); }
        switch (b.Menu)
        {
            case BattleMenu.Moves:
                if (n < 4) Give(b, new() { Type = ActionType.Move, Index = n }); else if (n == 4) Give(b, new() { Type = ActionType.Rest }); else if (n == 5) Open(BattleMenu.Lanterns); else if (n == 6) Open(BattleMenu.Team); else if (n == 7) { if (duel) Toast("No items in a duel."); else Open(BattleMenu.Items); }
                else if (b.Slot == 1 && b.Plan[0] is not null) { b.Plan[0] = null; b.Slot = 0; Host.Play(Sfx.Open); } else if (duel) Net.ForfeitDuel(); else Give(b, new() { Type = ActionType.Flee }); return;
            case BattleMenu.Team: if (n == 8) { if (!b.MustSwap) Open(BattleMenu.Moves); else if (b.Slot == 1 && b.Plan[0] is not null) { b.Plan[0] = null; b.Slot = 0; } return; } if (n < Save.Team.Count) Give(b, new() { Type = ActionType.Swap, Index = n }); return;
            case BattleMenu.Items: if (n == 8) Open(BattleMenu.Moves); else if (n < Items.Length) Give(b, new() { Type = ActionType.Item, Item = Items[n], Target = -1 }); return;
            case BattleMenu.Lanterns: if (n == 8) Open(BattleMenu.Moves); else if (n < Carried.Count) Give(b, new() { Type = ActionType.Lantern, Item = Carried[n].Key, Target = -1 }); return;
            case BattleMenu.Aim: if (n == 8 || b.Pending is null) { b.Pending = null; Open(BattleMenu.Moves); return; } var at = AimSpots(b); if (n < at.Count) { b.Pending.Target = at[n]; Settle(b, b.Pending); } return;
        }
    }
    /// <summary>Lanterns you have at least one of, in shop order.</summary>
    public List<Lantern> Carried => Lanterns.All.Where(l => Save.Items.GetValueOrDefault(l.Key) > 0).ToList();
    /// <summary>Target numbers offered while aiming, in the order the keys pick them.</summary>
    public List<int> AimSpots(Battle b) => b.Pending switch { { Type: ActionType.Lantern } => new[] { 2, 3 }.Where(t => b.Target(t).On).ToList(), { Type: ActionType.Item } => new[] { 0, 1 }.Where(t => b.Target(t).On).ToList(), { Type: ActionType.Move } a when b.KithAt(b.Slot) is { } k && a.Index < k.Moves.Count => b.Aims(b.Slot, GameData.GetMove(k.Moves[a.Index])), _ => [] };
    /// <summary>Checks what was picked, and asks who it is for if that isn't clear.</summary>
    void Give(Battle b, BattleAction a)
    {
        int slot = b.Slot; bool duel = b.Kind == BattleKind.Duel;
        if (a.Type == ActionType.Lantern) { if (Save.Items.GetValueOrDefault(a.Item) - b.Plan.Count(p => p?.Type == ActionType.Lantern && p.Item == a.Item) <= 0) { Toast("You have none left."); return; } }
        if (a.Type == ActionType.Item && Save.Items.GetValueOrDefault(a.Item) - b.Plan.Count(p => p?.Type == ActionType.Item && p.Item == a.Item) <= 0) { Toast("You don't have one of those."); return; }
        if (a.Type == ActionType.Swap && b.Plan[1 - slot] is { Type: ActionType.Swap } o && o.Index == a.Index) { Toast("Your other kith is already making way for that one."); return; }
        b.Pending = a; if (a.Type == ActionType.Move && b.KithAt(slot) is { } k && a.Index < k.Moves.Count) { var m = GameData.GetMove(k.Moves[a.Index]); if (Refused(b, slot, a)) return; if (!BattleEngine.Picks(m)) { a.Target = b.Aims(slot, m).FirstOrDefault(); Settle(b, a); return; } }
        if (a.Type is ActionType.Move or ActionType.Lantern || a is { Type: ActionType.Item, Item: not "starbell" }) { var at = AimSpots(b); if (at.Count > 1) { b.Menu = BattleMenu.Aim; Host.Play(Sfx.Open); return; } a.Target = at.Count > 0 ? at[0] : 2; }
        Settle(b, a);
    }
    bool Refused(Battle b, int slot, BattleAction a)
    {
        string why = ""; if (b.Engine is { } e) { if (e.IsLegal(0, slot, a, out why)) return false; }
        else { var v = b.At(0, slot).V; if (a.Type == ActionType.Move) why = b.KithAt(slot) is not { } k || a.Index >= k.Moves.Count ? "No move there." : v.Spent ? "It pushed too hard, and has to rest this turn." : v.Holds?.ElementAtOrDefault(a.Index) is > 0 and var h ? h == 1 ? "Ready next turn." : $"Ready in {h} turns." : ""; else if (a.Type == ActionType.Swap) why = b.HpOf(a.Index).Hp <= 0 ? "Too tired to battle." : !b.Bench().Contains(a.Index) ? "Already out here." : v.Conditions.Any(c => c.Status == Status.Rooted) && !b.MustSwap ? "It's Rooted, and can't leave." : ""; else if (a.Type is ActionType.Lantern) why = "That kith already has a Keeper."; else if (a.Type == ActionType.Item) why = "No items in a duel."; if (why == "") return false; }
        Toast(why); b.Pending = null; return true;
    }
    void Settle(Battle b, BattleAction a)
    {
        int slot = b.Slot; if (a.Type == ActionType.Lantern && b.Target(a.Target).V.Level > Save.LevelCap + 4) { Toast("It's too strong to trust you yet. Earn another sigil first.", Ui.Red); b.Pending = null; b.Menu = BattleMenu.Moves; return; } if (a.Type != ActionType.Move && Refused(b, slot, a)) { if (b.Menu == BattleMenu.Aim) b.Menu = BattleMenu.Moves; return; }
        Host.Play(Sfx.Click); b.Pending = null; b.Plan[slot] = a; if (a.Type == ActionType.Flee) { Submit(b); return; } if (slot == 0 && b.Wants(1)) { b.Slot = 1; b.Menu = b.MustSwap ? BattleMenu.Team : BattleMenu.Moves; return; } Submit(b);
    }
    void Submit(Battle b)
    {
        BattleAction?[] act = [b.Plan[0], b.Plan[1]]; b.Choosing = false; b.Menu = BattleMenu.Moves; if (b.Kind == BattleKind.Duel) { b.Line = $"Waiting for {b.FoeName}..."; Net.SendDuelAction(act); return; }
        foreach (var a in act) if (a is { Type: ActionType.Lantern or ActionType.Item } && !act.Any(q => q?.Type == ActionType.Flee)) { Save.Items[a.Item] = Math.Max(0, Save.Items.GetValueOrDefault(a.Item) - 1); dirty = true; } for (int i = 0; i < 2; i++) if (b.At(0, i).On) b.Fought.Add(b.At(0, i).V.TeamIndex); var e = b.Engine!; b.Push(e.Resolve(act, e.NeedsSwap(0) && !e.NeedsSwap(1) ? null : e.ChooseAi(1)));
    }
    public static readonly string[] Items = ["salve", "tonic", "starbell"];

    /// <summary>The rules have already decided this one: hand over what was won before anything can sweep the battle away.</summary>
    bool Conclude() { if (Battle is not { Kind: not BattleKind.Duel, Engine: { Over: true } e } b) return false; b.Result = e.Result; if (!b.Paid) { b.Paid = true; if (b.Result is 0 or 3) Reward(b); } EndBattle(); return true; }
    void EndBattle()
    {
        if (Battle is not { } b) return; Battle = null; if (b.Kind is BattleKind.Rival or BattleKind.Duel) Retire(b.Foe); if (b.Spots[1][1].V.Species > 0) Retire(b.Spots[1][1].A); if (b.Spots[0][1].V.Species > 0) Retire(b.Spots[0][1].A); if (b.Ally != Companion && b.Kind == BattleKind.Duel) Retire(b.Ally); Hurry = false; idleUntil = clock + 5; Host.Music(Track.Road); dirty = true; if (b.Kind == BattleKind.Duel) { if (b.Result == 0) { Save.DuelsWon++; Announce("Duel won", $"against {b.FoeName}"); Host.Play(Sfx.Win); } else Announce(b.Result == 1 ? "Duel lost" : "A draw", $"{b.FoeName} was a worthy Keeper"); if (Companion is not null) { Companion.Fainting = false; Companion.Faint = 0; if (Save.Team.Count > 0) { Companion.Model = Save.Team[0].Species; Companion.Prismatic = Save.Team[0].Prismatic; } } return; }
        if (b.Wild is { } w) { if (b.Result is 0 or 3 || b.Engine?.Caught.Count > 0) { gone.Add(w.Id); Wild.RemoveAll(x => x.Spawn == w); Retire(b.Foe); } else { KithFactory.Heal(w.Kith); if (Wild.FirstOrDefault(x => x.Spawn == w) is { } back) { back.A.Fainting = false; back.Doing = Doing.Idle; back.Think = 2; back.Cool = 12; back.A.Home = back.A.Pos; } } }
        foreach (var k in b.Engine?.Caught ?? []) { k.BondedAt = Zone is { Name.Length: > 0 } ? Zone.Name : Host.ZoneName; k.BondedBy = Save.Keeper; bool first = !Save.Befriended.Contains(k.Species), team = Save.Add(k); Announce(k.Prismatic ? $"Prismatic {GameData.GetSpecies(k.Species).Name}!" : GameData.GetSpecies(k.Species).Name, team ? first ? "A new friend for your field book" : "joins your team" : "is waiting in your den"); }
        if (b.Rival is { } r && b.Result == 0) { Save.RivalsBeaten++; Save.Done[r.Id] = Unix + 86400; int g = 30 + r.Team.Sum(k => k.Level) * 4; Save.Glimmer += g; var a = Sights.FirstOrDefault(s => s.S == r)?.A; Say(r.Name, a, () => { if (a is not null) a.Hidden = true; }, r.Defeat); Toast($"{r.Name} gives you {g} glimmer.", Ui.Gold); }
        if (b.Elder is { } e) { if (b.Result == 0) { Save.Sigils |= 1 << e.Index; Save.Glimmer += 400; Host.Play(Sfx.Evolve); Announce(e.SigilName, $"Your kith can now reach level {Save.LevelCap}"); b.Foe.Fainting = false; var a = b.Foe; Say(e.Name, a, () => { a.Hidden = true; Elder = null; }, "Yes. That will do nicely.", Save.SigilCount >= 8 ? "That was the last of us. The whole road is lit now, Keeper. Walk it as slowly as you like." : $"The next to seek is {Zones.Elders.First(x => !Save.HasSigil(x.Index)).Name}, in {Zones.Elders.First(x => !Save.HasSigil(x.Index)).ZoneName}."); } else { b.Foe.Fainting = false; } }
        if (b.Result == 1) { int lost = Save.Glimmer * 6 / 100; Save.Glimmer -= lost; foreach (var k in Save.Team) { k.Status = Status.None; k.Hp = Math.Max(k.Hp, KithFactory.MaxHp(k) / 5); } Host.Play(Sfx.Lose); Announce("Your team needs a rest", lost > 0 ? $"You dropped {lost} glimmer on the way" : "Find an aetheryte"); }
        if (Lead() is { } lead) { bool same = b.Ally == Companion && Companion is not null; if (!same || Companion!.Model != lead.Species || Companion.Prismatic != lead.Prismatic) { var pos = b.Ally.Pos; Retire(b.Ally); if (Companion is { } old && old != b.Ally) Retire(old); Companion = NewActor(lead); Companion.Pos = pos; Companion.Yaw = b.Ally.Yaw; } Companion!.Fainting = false; Companion.Elder = false; } Flush(true);
    }
    /// <summary>Shares out xp and glimmer, and returns the line that says so.</summary>
    string Reward(Battle b)
    {
        int found = 0; if (b.Result == 0) { Save.BattlesWon++; if (b.Kind == BattleKind.Wild) Save.Glimmer += found = b.Foes.Sum(f => 4 + f.Level * 2); Host.Play(Sfx.Win); } bool capped = false; string said = "";
        for (int i = 0; i < Save.Team.Count; i++)
        {
            var k = Save.Team[i]; bool fought = b.Fought.Contains(i), down = k.Hp <= 0; if (down && !fought || (b.Engine?.Caught.Contains(k) ?? false)) continue; if (fought) foreach (var f in b.Foes) KithFactory.Train(k, f); if (k.Level >= Save.LevelCap && k.Level < BattleRules.MaxLevel) { capped |= fought; continue; } int xp = b.Foes.Sum(f => KithFactory.XpReward(f, k.Level, fought)); if (fought && said == "") said = $"{KithFactory.DisplayName(k)} gains {xp:N0} xp.";
            string name = KithFactory.DisplayName(k); var g = KithFactory.AddXp(k, xp, Save.LevelCap); if (down) k.Hp = 0; if (g.LevelsGained == 0) continue; if (g.EvolvedTo != 0) { Seen(g.EvolvedTo); Save.Befriended.Add(g.EvolvedTo); Host.Play(Sfx.Evolve); Announce($"{name} has grown", $"into {GameData.GetSpecies(g.EvolvedTo).Name}"); Stage.Burst(b.Ally.Mid, 0xFFE9A8, 60, 3.2f, .09f, 1.6f, 1, 0); } else { Host.Play(Sfx.LevelUp); Toast($"{name} reached level {k.Level}", Ui.Gold); } foreach (var m in g.LearnedMoves) Toast($"{name} learned {GameData.GetMove(m).Name}", Ui.Blue); foreach (var m in g.PendingMoves) Learning.Add((k, m));
        }
        if (capped) Toast($"Level {Save.LevelCap} is the limit until your next sigil."); return $"{(b.Fought.Count > 1 || said == "" ? "Your team gains xp." : said)}{(found > 0 ? $" You find {found} glimmer." : "")}";
    }
    /// <summary>The trade is already in the save by now. This is only the welcome.</summary>
    void TradeDone(Kith got, int slot) { Trade = null; dirty = true; if (slot == 0) RefreshCompanion(); Host.Play(Sfx.Bond); Announce(KithFactory.DisplayName(got), "has come to travel with you"); if (Satchel.Open && Satchel.Page == Page.Trade) Satchel.Show(slot >= 0 ? Page.Team : Page.Den); }
    public (string Title, string Detail) Goal()
    {
        if (!Save.Started) return Starters.Count > 0 ? ("Choose a companion", "Walk up to one and press F") : ("", ""); if (Save.Team.All(k => k.Hp <= 0)) return ("Rest at an aetheryte", "Your team is worn out"); if (Save.Befriended.Count < 2) return ("Befriend a wild kith", Zone is null ? "Head out into the fields" : "Tire it out, then kindle your lantern"); var e = Zones.Elders.FirstOrDefault(x => !Save.HasSigil(x.Index)); if (e is null) return ($"Fill your field book, {Save.Befriended.Count} of {GameData.AllSpecies.Count}", "Something walks between dusk and dawn..."); return ($"Seek {e.Name}", $"{e.ZoneName}, level {e.Level}, by the aetheryte");
    }
}
