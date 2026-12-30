using System.Collections.Concurrent; using System.Net; using System.Net.Sockets; using System.Text; using System.Text.Json; using Kithlight.Core; using Kithlight.Core.Net;
/// <summary>What the tests share.</summary>
static class Bench
{
    public static int Failed; public static void Check(string n, bool ok, string i = "") { Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {n} {i}"); if (!ok) Failed++; }
    public static bool Wait(Func<bool> f, IEnumerable<WorldClient> c, int ms = 8000) { var t = Environment.TickCount64 + ms; while (Environment.TickCount64 < t) { foreach (var x in c.ToList()) x.Poll(); if (f()) return true; Thread.Sleep(1); } return false; }
    public static string Folder() => Directory.CreateTempSubdirectory("kithtest").FullName;
}
/// <summary>Chooses for both spots knowing only what a player is told. Its first choice for a turn may be refused; asked again about the same turn, it rests.</summary>
sealed class Chooser
{
    readonly FighterView?[] mine = new FighterView?[2]; readonly HashSet<int> down = new(); int seen, told = -1, n;
    public BattleAction?[] Choose(List<BattleEvent> story, bool swap, int team)
    {
        for (; seen < story.Count; seen++) if (story[seen] is { Side: 0, View: { } v } e) { mine[e.Slot] = v; if (e.Kind == EventKind.Faint) down.Add(v.TeamIndex); }
        bool again = told == story.Count; told = story.Count; n++; bool Up(int i) => mine[i] is { Hp: > 0 }; var bench = Enumerable.Range(0, team).Where(i => !down.Contains(i) && !mine.Any(m => m is { Hp: > 0 } && m.TeamIndex == i)).ToList();
        BattleAction? Next() { if (bench.Count == 0) return null; int i = bench[^1]; bench.RemoveAt(bench.Count - 1); return new BattleAction { Type = ActionType.Swap, Index = i }; }
        var r = new BattleAction?[2]; for (int i = 0; i < 2; i++) r[i] = swap ? Up(i) ? null : Next() : !Up(i) ? null : again || mine[i]!.Spent ? new BattleAction { Type = ActionType.Rest } : (n + i) % 5 == 4 && Next() is { } s ? s : Move(mine[i]!, i); return r;
    }
    BattleAction Move(FighterView v, int i) { var ready = Enumerable.Range(0, v.Holds!.Count).Where(m => v.Holds[m] == 0).ToList(); return ready.Count == 0 ? new BattleAction { Type = ActionType.Rest } : new BattleAction { Type = ActionType.Move, Index = ready[(n + i) % ready.Count], Target = 2 + (n / 2 + i) % 2 }; }
}
enum Fault { None, Before, After }
/// <summary>Stands between a player and a world, reads along, and breaks the connection on request.</summary>
sealed class Relay : IDisposable
{
    readonly TcpListener l = new(IPAddress.Loopback, 0); readonly ConcurrentDictionary<int, (Socket A, Socket B)> open = new(); int next; volatile bool closed;
    public int Port, Target; public volatile bool Blocked, Frozen; public int Dials; public Func<bool, string, Fault>? Look; public Action? Broke;
    /// <summary>Every line any client sent through any relay, for the privacy test.</summary>
    public static readonly ConcurrentQueue<string> Sent = new(), Received = new();
    public Relay(int target) { Target = target; l.Start(); Port = ((IPEndPoint)l.LocalEndpoint).Port; new Thread(Accept) { IsBackground = true }.Start(); }
    void Accept()
    {
        while (!closed) { Socket a; try { a = l.AcceptSocket(); } catch (Exception) { return; } Interlocked.Increment(ref Dials); if (Blocked) { a.Dispose(); continue; } var b = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true }; a.NoDelay = true; try { b.Connect(IPAddress.Loopback, Target); } catch (SocketException) { a.Dispose(); b.Dispose(); continue; } int id = Interlocked.Increment(ref next); open[id] = (a, b); new Thread(() => Pump(id, a, b, true)) { IsBackground = true }.Start(); new Thread(() => Pump(id, b, a, false)) { IsBackground = true }.Start(); }
    }
    void Pump(int id, Socket from, Socket to, bool up)
    {
        var line = new List<byte>(); var buf = new byte[4096]; try
        {
            while (true)
            {
                int n = from.Receive(buf); if (n == 0) { to.Shutdown(SocketShutdown.Send); return; }
                for (int i = 0; i < n; i++)
                {
                    line.Add(buf[i]); if (buf[i] != '\n') continue; while (Frozen && !closed) Thread.Sleep(5); var b = line.ToArray(); line.Clear(); string s = Encoding.UTF8.GetString(b); (up ? Sent : Received).Enqueue(s); var f = Look?.Invoke(up, s) ?? Fault.None;
                    if (f == Fault.Before) { Break(id); Broke?.Invoke(); return; } to.Send(b); if (f == Fault.After) { to.Shutdown(SocketShutdown.Send); Thread.Sleep(15); Break(id); Broke?.Invoke(); return; }
                }
            }
        }
        catch (Exception e) when (e is SocketException or ObjectDisposedException) { Break(id); }
    }
    void Break(int id) { if (open.TryRemove(id, out var s)) { s.A.Dispose(); s.B.Dispose(); } }
    public void CutAll() { foreach (var id in open.Keys) Break(id); }
    public void Dispose() { closed = true; l.Stop(); CutAll(); }
}
/// <summary>Speaks the wire format by hand, to say things the real client never would.</summary>
sealed class Raw : IDisposable
{
    readonly TcpClient t = new(); readonly StreamReader r; public readonly NetworkStream S; public Raw(int port) { t.Connect(IPAddress.Loopback, port); S = t.GetStream(); S.ReadTimeout = 6000; r = new StreamReader(S); }
    public void Say(string json) { try { S.Write(Encoding.UTF8.GetBytes(json + "\n")); } catch (IOException) { } }
    public void Hello(string name, string pw = "x", int v = 5, string more = "") => Say($"{{\"T\":\"hello\",\"V\":{v},\"S\":\"{name}\",\"W\":\"Lich\",\"P\":\"{pw}\"{more}}}");
    /// <summary>The next line of this kind, or null when the connection ends or nothing comes.</summary>
    public JsonElement? Next(string kind) { try { while (r.ReadLine() is { } s) { var e = JsonDocument.Parse(s).RootElement; if (e.GetProperty("T").GetString() == kind) return e; } } catch (Exception e) when (e is IOException or ObjectDisposedException) { } return null; }
    /// <summary>The next line, whatever it is.</summary>
    public JsonElement? Any() { try { return r.ReadLine() is { } s ? JsonDocument.Parse(s).RootElement : null; } catch (Exception e) when (e is IOException or ObjectDisposedException) { return null; } }
    public bool Closed() { try { while (r.ReadLine() is not null) { } return true; } catch (IOException e) { return e.InnerException is SocketException { SocketErrorCode: not (SocketError.TimedOut or SocketError.WouldBlock) }; } }
    public void Dispose() => t.Dispose();
}
