using System.Text.Json;
using System.Text.Json.Serialization;
namespace Kithlight.Core.Net;

public enum NetState { Offline, Connecting, Online }
public enum InviteKind { Duel, Trade }
public sealed class NetPlayer
{
    public int Id { get; set; } public string Name { get; set; } = ""; public string HomeWorld { get; set; } = "";
    public int CompanionSpecies { get; set; } public int CompanionLevel { get; set; } public string CompanionName { get; set; } = ""; public bool CompanionPrismatic { get; set; } public bool Busy { get; set; }
}
/// <summary>One line of the wire format. Unused fields are left out.</summary>
public sealed class Msg
{
    public string T { get; set; } = ""; public int V { get; set; } public int Id { get; set; } public string? S { get; set; } public string? P { get; set; } public string? W { get; set; }
    public string? Key { get; set; } public bool Ok { get; set; } public InviteKind Kind { get; set; } public NetPlayer? Who { get; set; } public List<NetPlayer>? All { get; set; }
    public Kith? K { get; set; } public Kith? K2 { get; set; } public bool R1 { get; set; } public bool R2 { get; set; } public Guid Gid { get; set; }
    public List<Kith>? Team { get; set; } public BattleAction? Act { get; set; } public List<BattleEvent>? Ev { get; set; } public FighterView? A { get; set; } public FighterView? B { get; set; } public int N { get; set; }
}
static class Wire
{
    public const int Version = 2, MaxLine = 65536;
    public static readonly JsonSerializerOptions Opt = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault, MaxDepth = 16 };
    public static byte[] Pack(Msg m) { var b = JsonSerializer.SerializeToUtf8Bytes(m, Opt); var r = new byte[b.Length + 1]; b.CopyTo(r, 0); r[^1] = (byte)'\n'; return r; }
    /// <summary>Reads lines, refusing any that grow past the limit. Returns null when the other side is gone.</summary>
    public static async IAsyncEnumerable<Msg?> Read(Stream s, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var buf = new byte[8192]; var line = new MemoryStream();
        while (true)
        {
            int n; try { n = await s.ReadAsync(buf, ct).ConfigureAwait(false); } catch (Exception e) when (e is IOException or OperationCanceledException or ObjectDisposedException or System.Net.Sockets.SocketException) { yield break; }
            if (n == 0) yield break; int from = 0;
            for (int i = 0; i < n; i++) if (buf[i] == '\n')
            {
                line.Write(buf, from, i - from); from = i + 1; Msg? m = null; bool bad = line.Length > MaxLine;
                if (!bad) try { m = JsonSerializer.Deserialize<Msg>(line.GetBuffer().AsSpan(0, (int)line.Length), Opt); } catch (Exception e) when (e is JsonException or NotSupportedException or InvalidOperationException) { }
                line.SetLength(0); yield return m; if (bad) yield break;
            }
            line.Write(buf, from, n - from); if (line.Length > MaxLine) yield break;
        }
    }
}
