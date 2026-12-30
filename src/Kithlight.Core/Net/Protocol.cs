using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Kithlight.Core.Net;

public enum NetState { Offline, Connecting, Online }
public enum InviteKind { Duel, Trade }
/// <summary>Why a world turned us away. Password, Version and Name won't get better by trying again.</summary>
public enum Refusal { None, Password, Version, Full, Name, TooManyTries, Other }
public sealed class NetPlayer
{
    public int Id { get; set; } public string Name { get; set; } = ""; public string HomeWorld { get; set; } = "";
    public int CompanionSpecies { get; set; } public int CompanionLevel { get; set; } public string CompanionName { get; set; } = ""; public bool CompanionPrismatic { get; set; } public bool Busy { get; set; }
}
/// <summary>One line of the wire format. Unused fields are left out. Adding a field here means adding it to the privacy test too:
/// a client may only ever send its name, home world, zone, companion summary, and the kith it trades or duels with.</summary>
public sealed class Msg
{
    public string T { get; set; } = ""; public int V { get; set; } public int Id { get; set; } public string? S { get; set; } public string? P { get; set; } public string? W { get; set; }
    public string? Key { get; set; } public bool Ok { get; set; } public InviteKind Kind { get; set; } public NetPlayer? Who { get; set; } public List<NetPlayer>? All { get; set; }
    public Kith? K { get; set; } public Kith? K2 { get; set; } public bool R1 { get; set; } public bool R2 { get; set; } public Guid Gid { get; set; }
    public List<Kith>? Team { get; set; } /* one for each of your two spots */ public BattleAction?[]? Acts { get; set; } public List<BattleEvent>? Ev { get; set; } public int N { get; set; }
    /// <summary>A random number for this visit, so a dropped connection can pick its duel up again.</summary>
    public Guid Tok { get; set; }
    /// <summary>The trade being settled, and the world that decides about it.</summary>
    public Guid Tid { get; set; } public Guid Wid { get; set; }
}
/// <summary>Made while compiling. The usual way of finding out about types at run time would keep the plugin in memory after it is unloaded.</summary>
[JsonSerializable(typeof(Msg))] sealed partial class WireJson : JsonSerializerContext;
static class Wire
{
    /// <summary>3: trades are settled in two steps, duels survive a dropped connection. 4: two against two, with an action for each spot. 5: more wild kith, in groups; two players see the same ones only if both count them the same way. 6: fewer of them out in the open, gathered round thickets, at the levels of their area.</summary>
    public const int Version = 6;
    /// <summary>The longest line a world accepts before and after the greeting, and the longest a player accepts.</summary>
    public const int MaxHello = 4096, MaxLine = 65536, MaxFromWorld = 262144;
    static readonly System.Text.Json.Serialization.Metadata.JsonTypeInfo<Msg> Shape = MakeShape();
    static System.Text.Json.Serialization.Metadata.JsonTypeInfo<Msg> MakeShape()
    {
        // Zeroes are left out, and the reader fills in what a new object starts with. Where that isn't zero, a zero has to be sent: spot 0 is a real target.
        var o = new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault, MaxDepth = 16, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, TypeInfoResolver = System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.WithAddedModifier(new WireJson(), t =>
        {
            if (t.Type == typeof(BattleAction) || t.Type == typeof(BattleEvent)) foreach (var p in t.Properties) if (p.Name is nameof(BattleAction.Target) or nameof(BattleEvent.TargetSide) or nameof(BattleEvent.TargetSlot) or nameof(BattleEvent.Multiplier)) p.ShouldSerialize = static (_, _) => true;
        }) };
        return (System.Text.Json.Serialization.Metadata.JsonTypeInfo<Msg>)o.GetTypeInfo(typeof(Msg));
    }
    public static byte[] Pack(Msg m) { var b = JsonSerializer.SerializeToUtf8Bytes(m, Shape); var r = new byte[b.Length + 1]; b.CopyTo(r, 0); r[^1] = (byte)'\n'; return r; }
    public static bool IsNetworkTrouble(Exception e) => e is IOException or OperationCanceledException or ObjectDisposedException or System.Net.Sockets.SocketException;
    /// <summary>Reads lines, refusing any that grow past the limit. An unreadable line comes back as null; the end of the list means the other side is gone.</summary>
    public static async IAsyncEnumerable<Msg?> Read(Stream s, Func<int> limit, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var buf = new byte[8192]; var line = new MemoryStream();
        while (true)
        {
            int n; try { n = await s.ReadAsync(buf, ct).ConfigureAwait(false); } catch (Exception e) when (IsNetworkTrouble(e)) { yield break; }
            if (n == 0) yield break; int from = 0;
            for (int i = 0; i < n; i++) if (buf[i] == '\n')
            {
                line.Write(buf, from, i - from); from = i + 1; Msg? m = null; bool bad = line.Length > limit();
                if (!bad) try { m = JsonSerializer.Deserialize(line.GetBuffer().AsSpan(0, (int)line.Length), Shape); } catch (Exception e) when (e is JsonException or NotSupportedException or InvalidOperationException) { }
                line.SetLength(0); yield return m; if (bad) yield break;
            }
            line.Write(buf, from, n - from); if (line.Length > limit()) yield break;
        }
    }
}
/// <summary>Where a world lives, as people type it: a name or number, with or without a port.</summary>
public static class WorldAddress
{
    /// <summary>Understands "host", "host:port", "1.2.3.4:port", "::1", "[::1]", "[::1]:port", and any of those pasted as a link.</summary>
    public static bool TryParse(string? text, int usualPort, out string host, out int port)
    {
        host = (text ?? "").Trim(); port = usualPort; int link = host.IndexOf("://", StringComparison.Ordinal); if (link >= 0) host = host[(link + 3)..];
        host = host.TrimEnd('/'); string p = "";
        if (host.StartsWith('[')) { int end = host.IndexOf(']'); if (end < 0) return false; p = host[(end + 1)..]; host = host[1..end]; if (p != "" && p[0] != ':') return false; if (p == ":") return false; p = p.TrimStart(':'); }
        else if (host.Count(c => c == ':') == 1) { int c = host.IndexOf(':'); p = host[(c + 1)..]; host = host[..c]; if (p == "") return false; }
        if (p != "" && !int.TryParse(p, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out port)) return false;
        return host.Length is > 0 and <= 255 && port is > 0 and < 65536 && !host.Any(c => char.IsWhiteSpace(c) || c is '/' or '\\' or '@' or '?');
    }
}
