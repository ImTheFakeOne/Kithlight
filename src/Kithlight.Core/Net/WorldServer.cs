using System.Net; using System.Net.Sockets; using System.Security.Cryptography; using System.Text; using System.Threading.Channels;
namespace Kithlight.Core.Net;

/// <summary>The meeting point where Keepers see, duel and trade with each other. It knows names and zones, never positions or account details.</summary>
public sealed class WorldServer : IDisposable
{
    sealed class Client
    {
        public int Id; public required TcpClient Tcp; public required string Ip; public bool In; public NetPlayer P = new(); public string Loc = ""; public Duel? Duel; public Trade? Trade; public double Tokens = 60; public long Last = Environment.TickCount64, Refill = Environment.TickCount64;
        public readonly Channel<byte[]> Out = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(256) { FullMode = BoundedChannelFullMode.Wait, SingleReader = true });
        public void Send(Msg m) { if (!Out.Writer.TryWrite(Wire.Pack(m))) Kill(); }
        public void Kill() { Out.Writer.TryComplete(); try { Tcp.Close(); } catch (SocketException) { } }
    }
    sealed class Invite { public int Id; public required Client From, To; public InviteKind Kind; public long Until; }
    sealed class Duel { public required Client[] C; public List<Kith>?[] Team = new List<Kith>?[2]; public BattleEngine? E; public BattleAction?[] Act = new BattleAction?[2]; public int[] Missed = new int[2]; public long Until; }
    sealed class Trade { public required Client[] C; public Kith?[] Offer = new Kith?[2]; public bool[] Ready = new bool[2]; public int[] Rev = new int[2]; }

    readonly object gate = new(); readonly int port, max; readonly byte[] pass; readonly Dictionary<int, Client> clients = new(); readonly Dictionary<int, Invite> invites = new(); readonly List<Duel> duels = new();
    TcpListener? listener; CancellationTokenSource? cts; Timer? timer; int next = 1, nextInvite = 1; public int TurnSeconds { get; init; } = 45; public int IdleSeconds { get; init; } = 45; public int PerIp { get; init; } = 8; public double MessagesPerSecond { get; init; } = 20;
    public bool Running { get; private set; } public int Port { get; private set; } public event Action<string>? Log; public int PlayerCount { get { lock (gate) return clients.Values.Count(c => c.In); } }
    public WorldServer(int port, string password, int maxPlayers) { this.port = port; max = Math.Clamp(maxPlayers, 2, 1000); pass = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? "")); }

    public void Start()
    {
        if (Running) return; listener = new TcpListener(IPAddress.Any, port); listener.Start(64); Port = ((IPEndPoint)listener.LocalEndpoint).Port; cts = new(); Running = true;
        _ = Accept(listener, cts.Token); timer = new Timer(_ => Tick(), null, 250, 250); Log?.Invoke($"World open on port {Port}.");
    }
    public void Stop()
    {
        if (!Running) return; Running = false; cts!.Cancel(); timer?.Dispose(); listener!.Stop(); lock (gate) { foreach (var c in clients.Values) c.Kill(); clients.Clear(); invites.Clear(); duels.Clear(); } cts.Dispose(); Log?.Invoke("World closed.");
    }
    public void Dispose() => Stop();

    async Task Accept(TcpListener l, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient t; try { t = await l.AcceptTcpClientAsync(ct).ConfigureAwait(false); } catch (OperationCanceledException) { return; } catch (ObjectDisposedException) { return; } catch (SocketException) { if (ct.IsCancellationRequested) return; await Task.Delay(50, CancellationToken.None).ConfigureAwait(false); continue; }
            Client c; try { t.NoDelay = true; c = new Client { Tcp = t, Ip = (t.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? "" }; } catch (SocketException) { t.Dispose(); continue; }
            lock (gate) { if (!Running || clients.Count >= max + 16 || clients.Values.Count(x => x.Ip == c.Ip) >= PerIp) { t.Dispose(); continue; } c.Id = next++; clients[c.Id] = c; }
            _ = Serve(c, ct);
        }
    }
    async Task Serve(Client c, CancellationToken ct)
    {
        try
        {
            var s = c.Tcp.GetStream(); var writer = Task.Run(async () => { try { await foreach (var b in c.Out.Reader.ReadAllAsync(ct).ConfigureAwait(false)) { using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct); limit.CancelAfter(10000); await s.WriteAsync(b, limit.Token).ConfigureAwait(false); } } catch (Exception e) when (e is IOException or OperationCanceledException or ObjectDisposedException or SocketException) { } finally { c.Tcp.Close(); } }, CancellationToken.None);
            int junk = 0;
            await foreach (var m in Wire.Read(s, ct).ConfigureAwait(false))
            {
                if (m is null) { if (++junk > 5) break; continue; }
                lock (gate)
                {
                    if (!clients.ContainsKey(c.Id)) break; long now = Environment.TickCount64; c.Tokens = Math.Min(60, c.Tokens + (now - c.Refill) * MessagesPerSecond / 1000); c.Refill = c.Last = now; if (--c.Tokens < 0) break;
                    try { Handle(c, m); } catch (Exception e) when (e is not OutOfMemoryException) { Log?.Invoke($"Ignored a bad message from {c.P.Name}: {e.GetType().Name}"); if (++junk > 5) break; }
                }
            }
        }
        catch (Exception e) when (e is IOException or InvalidOperationException or ObjectDisposedException or SocketException) { }
        finally { lock (gate) Drop(c); }
    }
    void Drop(Client c)
    {
        if (!clients.Remove(c.Id)) return; if (c.Duel is { } d) EndDuel(d, 1 - Side(d, c), "The other Keeper left."); if (c.Trade is { } t) EndTrade(t, "The other Keeper left.");
        foreach (var i in invites.Values.Where(i => i.From == c || i.To == c).ToList()) CloseInvite(i, "They left."); string loc = c.Loc; c.Loc = ""; if (c.In) { Around(loc, new Msg { T = "gone", Id = c.Id }); Count(); } c.Kill();
    }
    void Around(string loc, Msg m, Client? not = null) { if (loc != "") foreach (var o in clients.Values.ToList()) if (o != not && o.In && o.Loc == loc) o.Send(m); }
    void Count() { int n = clients.Values.Count(x => x.In); foreach (var o in clients.Values.ToList()) if (o.In) o.Send(new Msg { T = "count", N = n }); }
    static int Side(Duel d, Client c) => d.C[0] == c ? 0 : 1; static int Side(Trade t, Client c) => t.C[0] == c ? 0 : 1;
    static bool Free(Client c) => c.Duel is null && c.Trade is null && !c.P.Busy;

    void Handle(Client c, Msg m)
    {
        if (!c.In)
        {
            void No(string why) { c.Send(new Msg { T = "no", S = why }); c.Out.Writer.TryComplete(); }
            if (m.T != "hello") { No("Say hello first."); return; } if (m.V != Wire.Version) { No("This world uses a different version of Kithlight. Update the plugin."); return; }
            if (!CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(m.P ?? "")), pass)) { No("Wrong password."); return; } if (clients.Values.Count(x => x.In) >= max) { No("This world is full."); return; }
            string name = KithFactory.CleanName(m.S, 32); if (name.Length < 2) { No("A name is needed."); return; } c.P = new NetPlayer { Id = c.Id, Name = name, HomeWorld = KithFactory.CleanName(m.W, 24) };
            foreach (var old in clients.Values.Where(x => x.In && x.P.Name == c.P.Name && x.P.HomeWorld == c.P.HomeWorld && x.Ip == c.Ip).ToList()) Drop(old);
            c.In = true; c.Send(new Msg { T = "welcome", Id = c.Id }); Count(); Log?.Invoke($"{name} arrived."); return;
        }
        switch (m.T)
        {
            case "ping": c.Send(new Msg { T = "pong" }); return;
            case "at":
                {
                    string loc = KithFactory.CleanName(m.Key, 64); var w = m.Who; if (w is not null) { c.P.CompanionSpecies = GameData.SpeciesExists(w.CompanionSpecies) ? w.CompanionSpecies : 0; c.P.CompanionLevel = Math.Clamp(w.CompanionLevel, 1, BattleRules.MaxLevel); c.P.CompanionName = KithFactory.CleanName(w.CompanionName); c.P.CompanionPrismatic = w.CompanionPrismatic; c.P.Busy = w.Busy; }
                    if (loc != c.Loc) { Around(c.Loc, new Msg { T = "gone", Id = c.Id }, c); c.Loc = loc; c.Send(new Msg { T = "zone", All = clients.Values.Where(o => o != c && o.In && loc != "" && o.Loc == loc).Take(200).Select(o => o.P).ToList() }); }
                    Around(loc, new Msg { T = "see", Who = c.P }, c); return;
                }
            case "invite":
                {
                    if (!Enum.IsDefined(m.Kind) || !clients.TryGetValue(m.Id, out var to) || to == c || !to.In || to.Loc != c.Loc || c.Loc == "") { c.Send(new Msg { T = "note", S = "They're not here any more." }); return; }
                    if (c.Duel is not null || c.Trade is not null || !Free(to)) { c.Send(new Msg { T = "note", S = $"{to.P.Name} is busy right now." }); return; } if (invites.Values.Any(i => i.From == c)) { c.Send(new Msg { T = "note", S = "You already have an invitation out." }); return; }
                    var v = new Invite { Id = nextInvite++, From = c, To = to, Kind = m.Kind, Until = Environment.TickCount64 + 30000 }; invites[v.Id] = v; to.Send(new Msg { T = "invite", Id = v.Id, Who = c.P, Kind = v.Kind }); c.Send(new Msg { T = "note", S = $"Waiting for {to.P.Name}..." }); return;
                }
            case "uninvite": foreach (var i in invites.Values.Where(i => i.From == c).ToList()) CloseInvite(i, "Invitation withdrawn."); return;
            case "answer":
                {
                    if (!invites.TryGetValue(m.Id, out var i) || i.To != c) return; if (!m.Ok) { CloseInvite(i, $"{c.P.Name} declined."); return; } invites.Remove(i.Id);
                    if (i.From.Duel is not null || i.From.Trade is not null || c.Duel is not null || c.Trade is not null) { i.From.Send(new Msg { T = "uninvite", Id = i.Id, S = "Too late, someone is busy." }); c.Send(new Msg { T = "uninvite", Id = i.Id, S = "Too late, someone is busy." }); return; }
                    if (i.Kind == InviteKind.Duel) { var d = new Duel { C = [i.From, c], Until = Environment.TickCount64 + 20000 }; i.From.Duel = c.Duel = d; duels.Add(d); foreach (var x in d.C) x.Send(new Msg { T = "team?" }); }
                    else { var t = new Trade { C = [i.From, c] }; i.From.Trade = c.Trade = t; i.From.Send(new Msg { T = "trade", Who = c.P }); c.Send(new Msg { T = "trade", Who = i.From.P }); }
                    return;
                }
            case "team":
                {
                    if (c.Duel is not { E: null } d) return; int s = Side(d, c); var team = (m.Team ?? new()).Take(BattleRules.MaxTeam).Where(k => KithFactory.Sanitize(k)).ToList(); if (team.Count == 0) { EndDuel(d, 1 - s, "No kith to battle with."); return; } d.Team[s] = team;
                    if (d.Team[0] is null || d.Team[1] is null) return; d.E = new BattleEngine(d.Team[0]!, d.Team[1]!, false, RandomNumberGenerator.GetInt32(int.MaxValue), true) { FlatItemsOff = true }; var open = d.E.Start();
                    for (int k = 0; k < 2; k++) d.C[k].Send(new Msg { T = "duel", Who = d.C[1 - k].P, Ev = For(open, k), A = d.E.View(k), B = Hide(d.E.View(1 - k)) }); Await(d); return;
                }
            case "act":
                {
                    if (c.Duel is not { E: not null } d || m.Act is null) return; int s = Side(d, c); if ((d.E.NeedsSwap(0) || d.E.NeedsSwap(1)) && !d.E.NeedsSwap(s)) return; if (d.Act[s] is not null) return;
                    if (!d.E.IsLegal(s, m.Act, out var why)) { c.Send(new Msg { T = "note", S = why }); c.Send(new Msg { T = "go", Ok = d.E.NeedsSwap(s) }); return; } d.Act[s] = m.Act; TryTurn(d); return;
                }
            case "forfeit": if (c.Duel is { } fd) EndDuel(fd, 1 - Side(fd, c), $"{c.P.Name} gave up the duel."); return;
            case "offer":
                {
                    if (c.Trade is not { } t) return; int s = Side(t, c); var k = m.K; if (k is not null && !KithFactory.Sanitize(k)) k = null; t.Offer[s] = k; t.Rev[s]++; t.Ready[0] = t.Ready[1] = false; ShowTrade(t); return;
                }
            case "ready":
                {
                    if (c.Trade is not { } t) return; int s = Side(t, c); if (m.Ok && (t.Offer[0] is null || t.Offer[1] is null || m.N != t.Rev[1 - s] || m.V != t.Rev[s])) { ShowTrade(t); return; } t.Ready[s] = m.Ok; if (!(t.Ready[0] && t.Ready[1])) { ShowTrade(t); return; }
                    for (int k = 0; k < 2; k++) t.C[k].Trade = null; for (int k = 0; k < 2; k++) { var got = KithFactory.Clone(t.Offer[1 - k]!); got.Id = Guid.NewGuid(); t.C[k].Send(new Msg { T = "traded", Gid = t.Offer[k]!.Id, K = got }); } return;
                }
            case "untrade": if (c.Trade is { } ut) EndTrade(ut, $"{c.P.Name} ended the trade."); return;
        }
    }
    void ShowTrade(Trade t) { for (int k = 0; k < 2; k++) t.C[k].Send(new Msg { T = "offers", K = t.Offer[k], K2 = t.Offer[1 - k], R1 = t.Ready[k], R2 = t.Ready[1 - k], N = t.Rev[1 - k], V = t.Rev[k] }); }
    void EndTrade(Trade t, string why) { foreach (var c in t.C) { c.Trade = null; c.Send(new Msg { T = "untrade", S = why }); } }
    void CloseInvite(Invite i, string why) { invites.Remove(i.Id); foreach (var c in new[] { i.From, i.To }) c.Send(new Msg { T = "uninvite", Id = i.Id, S = c == i.From ? why : "" }); }
    static FighterView? Hide(FighterView? v) => v is null ? null : new FighterView { Species = v.Species, Name = v.Name, Level = v.Level, Prismatic = v.Prismatic, Hp = v.Hp, MaxHp = v.MaxHp, Status = v.Status, Offence = v.Offence, Ward = v.Ward, Swift = v.Swift, TeamIndex = v.TeamIndex, TeamAlive = v.TeamAlive, TeamSize = v.TeamSize };
    static List<BattleEvent> For(List<BattleEvent> ev, int side) => ev.Select(e => new BattleEvent { Kind = e.Kind, Side = side == 0 ? e.Side : 1 - e.Side, Text = e.Text, MoveKey = e.MoveKey, Value = e.Value, Multiplier = e.Multiplier, Critical = e.Critical, View = e.Side == side ? e.View : Hide(e.View), Result = side == 1 && (e.Result is 0 or 1) && e.Kind == EventKind.End ? 1 - e.Result : e.Result }).ToList();
    void Await(Duel d) { d.Act[0] = d.Act[1] = null; d.Until = Environment.TickCount64 + TurnSeconds * 1000L; bool swap = d.E!.NeedsSwap(0) || d.E.NeedsSwap(1); for (int k = 0; k < 2; k++) if (!swap || d.E.NeedsSwap(k)) d.C[k].Send(new Msg { T = "go", Ok = swap }); }
    void TryTurn(Duel d)
    {
        bool swap = d.E!.NeedsSwap(0) || d.E.NeedsSwap(1); for (int k = 0; k < 2; k++) if (d.Act[k] is null && (!swap || d.E.NeedsSwap(k))) return;
        var ev = d.E.Resolve(d.Act[0], d.Act[1]); for (int k = 0; k < 2; k++) d.C[k].Send(new Msg { T = "turn", Ev = For(ev, k) }); if (d.E.Over) EndDuel(d, d.E.Result, ""); else Await(d);
    }
    void EndDuel(Duel d, int winner, string why) { duels.Remove(d); for (int k = 0; k < 2; k++) if (d.C[k].Duel == d) { d.C[k].Duel = null; d.C[k].Send(new Msg { T = "over", N = winner is 0 or 1 ? winner == k ? 0 : 1 : 2, S = why }); } }
    void Tick()
    {
        lock (gate)
        {
            if (!Running) return; long now = Environment.TickCount64; foreach (var i in invites.Values.Where(i => i.Until < now).ToList()) CloseInvite(i, "No answer.");
            foreach (var d in duels.Where(d => d.Until < now).ToList())
            {
                if (d.E is null) { EndDuel(d, d.Team[0] is null && d.Team[1] is null ? 2 : d.Team[0] is null ? 1 : 0, "The duel never got started."); continue; } bool swap = d.E.NeedsSwap(0) || d.E.NeedsSwap(1); int quit = -1;
                for (int k = 0; k < 2; k++) if (d.Act[k] is null && (!swap || d.E.NeedsSwap(k))) { if (++d.Missed[k] >= 3) quit = quit == -1 ? k : 2; d.Act[k] = d.E.NeedsSwap(k) ? d.E.ChooseAi(k) : new BattleAction { Type = ActionType.Guard }; }
                if (quit >= 0) EndDuel(d, quit == 2 ? 2 : 1 - quit, "Ran out of time."); else TryTurn(d);
            }
            foreach (var c in clients.Values.Where(c => now - c.Last > (c.In ? IdleSeconds : 8) * 1000L).ToList()) Drop(c);
        }
    }
}
