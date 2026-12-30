using System.Collections.Concurrent; using System.Net.Sockets; using System.Threading.Channels;
namespace Kithlight.Core.Net;

/// <summary>Connects to a world. Everything is raised from Poll, on the game thread.</summary>
public sealed class WorldClient : IDisposable
{
    readonly Dictionary<int, NetPlayer> near = new(); ConcurrentQueue<Msg> inbox = new(); Channel<Msg>? outbox; CancellationTokenSource? cts; string lastAt = ""; long lastSent; int revTheirs, revMine;
    public NetState State { get; private set; } public string LastError { get; private set; } = ""; public int PlayerCount { get; private set; } public IReadOnlyDictionary<int, NetPlayer> Nearby => near;
    public event Action<int, NetPlayer, InviteKind>? InviteReceived; public event Action<int, string>? InviteClosed; public event Action? DuelTeamRequested; public event Action<NetPlayer, List<BattleEvent>, FighterView, FighterView>? DuelStarted; public event Action<List<BattleEvent>>? DuelTurn; public event Action<bool>? DuelAwaitingAction; public event Action<int, string>? DuelEnded;
    public event Action<NetPlayer>? TradeOpened; public event Action<Kith?, Kith?, bool, bool>? TradeUpdated; public event Action<Guid, Kith>? TradeCompleted; public event Action<string>? TradeClosed, Notice; public event Action? Disconnected;

    public void Connect(string host, int port, string password, string name, string homeWorld)
    {
        Disconnect(); State = NetState.Connecting; LastError = ""; lastAt = ""; cts = new(); var ct = cts.Token; var q = inbox = new(); var o = outbox = Channel.CreateBounded<Msg>(256); o.Writer.TryWrite(new Msg { T = "hello", V = Wire.Version, S = name, W = homeWorld, P = password });
        _ = Task.Run(async () =>
        {
            string why = "The world closed the connection.";
            try
            {
                using var tcp = new TcpClient { NoDelay = true }; using (var t = CancellationTokenSource.CreateLinkedTokenSource(ct)) { t.CancelAfter(8000); await tcp.ConnectAsync(host, port, t.Token).ConfigureAwait(false); }
                var s = tcp.GetStream(); var w = Task.Run(async () => { try { await foreach (var m in o.Reader.ReadAllAsync(ct).ConfigureAwait(false)) await s.WriteAsync(Wire.Pack(m), ct).ConfigureAwait(false); } catch (Exception e) when (e is IOException or OperationCanceledException or ObjectDisposedException or SocketException) { } }, CancellationToken.None);
                await foreach (var m in Wire.Read(s, ct).ConfigureAwait(false)) if (m is not null) { if (q.Count > 2000) break; q.Enqueue(m); }
            }
            catch (OperationCanceledException) { why = "Nobody answered at that address."; } catch (SocketException) { why = "Couldn't reach that world."; } catch (Exception e) when (e is IOException or InvalidOperationException or ArgumentException) { why = "The connection was lost."; }
            q.Enqueue(new Msg { T = "\0lost", S = why });
        }, CancellationToken.None);
    }
    public void Disconnect() { cts?.Cancel(); cts?.Dispose(); cts = null; outbox?.Writer.TryComplete(); outbox = null; inbox = new(); near.Clear(); PlayerCount = 0; State = NetState.Offline; }
    public void Dispose() => Disconnect();
    void Send(Msg m) { if (State == NetState.Online) { outbox?.Writer.TryWrite(m); lastSent = Environment.TickCount64; } }
    public void SetPresence(uint territory, string currentWorld, uint instance, Kith? c, bool busy)
    {
        if (State != NetState.Online) return; string loc = territory == 0 ? "" : $"{territory}/{currentWorld}/{instance}", key = $"{loc}|{c?.Species}|{c?.Level}|{c?.Nickname}|{c?.Prismatic}|{busy}";
        if (key != lastAt) { lastAt = key; Send(new Msg { T = "at", Key = loc, Who = new NetPlayer { CompanionSpecies = c?.Species ?? 0, CompanionLevel = c?.Level ?? 1, CompanionName = c?.Nickname ?? "", CompanionPrismatic = c?.Prismatic ?? false, Busy = busy } }); } else if (Environment.TickCount64 - lastSent > 15000) Send(new Msg { T = "ping" });
    }
    public void Invite(int id, InviteKind k) => Send(new Msg { T = "invite", Id = id, Kind = k }); public void Answer(int id, bool ok) => Send(new Msg { T = "answer", Id = id, Ok = ok }); public void CancelInvite() => Send(new Msg { T = "uninvite" });
    public void SendDuelTeam(IList<Kith> team) => Send(new Msg { T = "team", Team = team.ToList() }); public void SendDuelAction(BattleAction a) => Send(new Msg { T = "act", Act = a }); public void ForfeitDuel() => Send(new Msg { T = "forfeit" });
    public void OfferTrade(Kith? k) => Send(new Msg { T = "offer", K = k }); public void ConfirmTrade(bool ready) => Send(new Msg { T = "ready", Ok = ready, N = revTheirs, V = revMine }); public void CancelTrade() => Send(new Msg { T = "untrade" });

    static NetPlayer Clean(NetPlayer? p) => p is null ? new() { Name = "Keeper" } : new() { Id = p.Id, Name = KithFactory.CleanName(p.Name, 32), HomeWorld = KithFactory.CleanName(p.HomeWorld, 24), CompanionSpecies = GameData.SpeciesExists(p.CompanionSpecies) ? p.CompanionSpecies : 0, CompanionLevel = Math.Clamp(p.CompanionLevel, 1, BattleRules.MaxLevel), CompanionName = KithFactory.CleanName(p.CompanionName), CompanionPrismatic = p.CompanionPrismatic, Busy = p.Busy };
    static FighterView Clean(FighterView? v) { v ??= new(); if (!GameData.SpeciesExists(v.Species)) v.Species = 1; v.Name = KithFactory.CleanName(v.Name, 20); v.MaxHp = Math.Clamp(v.MaxHp, 1, 99999); v.Hp = Math.Clamp(v.Hp, 0, v.MaxHp); v.Level = Math.Clamp(v.Level, 1, BattleRules.MaxLevel); v.Uses = v.Uses?.Take(4).Select(u => Math.Clamp(u, 0, 99)).ToList(); v.TeamSize = Math.Clamp(v.TeamSize, 0, 6); v.TeamAlive = Math.Clamp(v.TeamAlive, 0, 6); v.TeamIndex = Math.Clamp(v.TeamIndex, 0, 5); return v; }
    static List<BattleEvent> Clean(List<BattleEvent>? l) => (l ?? new()).Where(e => e is not null).Take(100).Select(e => { e.Side = Math.Clamp(e.Side, 0, 1); e.Text = KithFactory.CleanName(e.Text, 140); e.MoveKey ??= ""; if (e.View is not null) e.View = Clean(e.View); return e; }).ToList();
    public void Poll()
    {
        var q = inbox;
        for (int n = 0; n < 200 && q == inbox && q.TryDequeue(out var m); n++)
        {
            switch (m.T)
            {
                case "\0lost": { bool was = State == NetState.Online; string err = LastError != "" ? LastError : m.S ?? ""; Disconnect(); LastError = err; if (was) Disconnected?.Invoke(); break; }
                case "no": LastError = KithFactory.CleanName(m.S, 120); break; case "welcome": State = NetState.Online; break; case "count": PlayerCount = Math.Max(0, m.N); break;
                case "zone": near.Clear(); foreach (var p in (m.All ?? new()).Where(p => p is not null).Take(200)) near[p.Id] = Clean(p); break;
                case "see": if (m.Who is not null && (near.Count < 300 || near.ContainsKey(m.Who.Id))) near[m.Who.Id] = Clean(m.Who); break; case "gone": near.Remove(m.Id); break; case "note": Notice?.Invoke(KithFactory.CleanName(m.S, 120)); break;
                case "invite": if (Enum.IsDefined(m.Kind)) InviteReceived?.Invoke(m.Id, Clean(m.Who), m.Kind); break; case "uninvite": InviteClosed?.Invoke(m.Id, KithFactory.CleanName(m.S, 120)); break;
                case "team?": DuelTeamRequested?.Invoke(); break; case "duel": DuelStarted?.Invoke(Clean(m.Who), Clean(m.Ev), Clean(m.A), Clean(m.B)); break; case "turn": DuelTurn?.Invoke(Clean(m.Ev)); break; case "go": DuelAwaitingAction?.Invoke(m.Ok); break; case "over": DuelEnded?.Invoke(m.N, KithFactory.CleanName(m.S, 120)); break;
                case "trade": revTheirs = revMine = 0; TradeOpened?.Invoke(Clean(m.Who)); break; case "offers": revTheirs = m.N; revMine = m.V; TradeUpdated?.Invoke(KithFactory.Sanitize(m.K) ? m.K : null, KithFactory.Sanitize(m.K2) ? m.K2 : null, m.R1, m.R2); break;
                case "traded": if (KithFactory.Sanitize(m.K)) TradeCompleted?.Invoke(m.Gid, m.K!); else TradeClosed?.Invoke("The trade didn't go through."); break; case "untrade": TradeClosed?.Invoke(KithFactory.CleanName(m.S, 120)); break;
            }
        }
    }
}
