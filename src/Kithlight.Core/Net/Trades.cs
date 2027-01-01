using System.Globalization; using System.Text;
namespace Kithlight.Core;

/// <summary>A swap both Keepers have agreed to but that isn't known to be settled yet. It is written to the save before the world hears "ready",
/// so whatever happens next, the answer can be asked for again. Until then the kith being given stays where it is.</summary>
public sealed class PendingTrade
{
    public Guid Id { get; set; } /// <summary>The world that decides about it.</summary>
    public Guid World { get; set; } /// <summary>The id of the kith that leaves.</summary>
    public Guid Given { get; set; } public Kith Got { get; set; } = new(); public string With { get; set; } = ""; public string WithWorld { get; set; } = ""; public long At { get; set; }
}
public sealed class TradeReceipt { public Guid Id { get; set; } public bool Ok { get; set; } public long At { get; set; } }

/// <summary>Trades still waiting for an answer, and how recent ones ended. Part of the save.</summary>
public sealed class TradeBook
{
    /// <summary>After this long without an answer nobody is going to give one, and the kith is simply kept.</summary>
    public const int GiveUpDays = 30, KeepReceipts = 200;
    public List<PendingTrade> Open { get; set; } = new(); public List<TradeReceipt> Past { get; set; } = new();
    /// <summary>See SaveData.Copy.</summary>
    public TradeBook Copy() => new() { Open = Open.ConvertAll(t => new PendingTrade { Id = t.Id, World = t.World, Given = t.Given, Got = t.Got.Copy(), With = t.With, WithWorld = t.WithWorld, At = t.At }), Past = Past.ConvertAll(p => new TradeReceipt { Id = p.Id, Ok = p.Ok, At = p.At }) };
    static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public PendingTrade? Find(Guid id) => Open.FirstOrDefault(t => t.Id == id);
    /// <summary>True while this kith may be about to leave. It can still travel and battle, but not be promised to anyone else.</summary>
    public bool Holds(Guid kith) => Open.Any(t => t.Given == kith);
    public void Close(Guid id, bool ok) { Open.RemoveAll(t => t.Id == id); Past.RemoveAll(t => t.Id == id); Past.Add(new TradeReceipt { Id = id, Ok = ok, At = Now }); if (Past.Count > KeepReceipts) Past.RemoveRange(0, Past.Count - KeepReceipts); }
    public void Repair()
    {
        Open ??= new(); Past ??= new(); Past.RemoveAll(t => t is null); Open.RemoveAll(t => t is null || t.Got is null);
        foreach (var t in Open.Where(t => Now - t.At > GiveUpDays * 86400L).ToList()) Close(t.Id, false);
        foreach (var t in Open) { t.With ??= ""; t.WithWorld ??= ""; KithFactory.Sanitize(t.Got); }
    }
    /// <summary>Carries out a settled trade in one go. Returns the team slot the newcomer took, or -1 for the den.</summary>
    public static int Swap(SaveData d, PendingTrade t)
    {
        d.Trades.Close(t.Id, true); var got = t.Got; if (!GameData.SpeciesExists(got.Species)) { d.Team.RemoveAll(k => k.Id == t.Given); d.Den.RemoveAll(k => k.Id == t.Given); d.Strays.Add(System.Text.Json.JsonSerializer.SerializeToElement(got, SaveStore.Opt)); return -1; }
        d.Seen.Add(got.Species); d.Befriended.Add(got.Species); if (got.Prismatic) d.PrismaticSeen.Add(got.Species);
        int i = d.Team.FindIndex(k => k.Id == t.Given); if (i >= 0) { d.Team[i] = got; return i; }
        int n = d.Den.FindIndex(k => k.Id == t.Given); if (n >= 0) d.Den[n] = got; else d.Den.Add(got); return -1;
    }
}

/// <summary>A world's memory of the trades it has settled. The line is on disk before anyone is told, so a crash in between changes nothing:
/// a trade written here happened, and one that isn't did not.</summary>
sealed class TradeLedger : IDisposable
{
    const string Head = "kithlight-trades 1 "; const int KeepDays = 60, KeepMost = 50000;
    readonly Dictionary<Guid, long> done = new(); readonly Queue<Guid> order = new(); FileStream? file; static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    /// <summary>Stays the same for as long as the file does. Without a file it is new each time, since nothing is remembered.</summary>
    public Guid World { get; private set; } = Guid.NewGuid();
    public TradeLedger(string? path, Action<string> log)
    {
        if (path is null) return;
        try
        {
            path = Path.GetFullPath(path); Directory.CreateDirectory(Path.GetDirectoryName(path)!); var f = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read, 0);
            try
            {
                string text; using (var r = new StreamReader(f, Encoding.ASCII, false, 4096, true)) text = r.ReadToEnd(); var lines = text.Split('\n');
                if (text != "" && !(lines[0].StartsWith(Head, StringComparison.Ordinal) && Guid.TryParse(lines[0][Head.Length..], out _))) { string aside = $"{path}.unreadable-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}"; File.WriteAllText(aside, text); log("The list of finished trades was damaged, so a new one was started."); }
                else if (text != "") World = Guid.Parse(lines[0][Head.Length..]);
                foreach (var l in lines.Skip(1)) { var p = l.Split(' '); if (p.Length == 2 && Guid.TryParse(p[0], out var id) && long.TryParse(p[1], NumberStyles.None, CultureInfo.InvariantCulture, out long at) && Now - at < KeepDays * 86400L) Remember(id, at); }
                // Tidied into a new file that then takes the old one's place, so there is no moment when it is missing.
                if (text == "" || !text.EndsWith('\n') || lines.Length > done.Count + 200 || lines[0] != Head + World)
                {
                    var b = new StringBuilder(Head).Append(World).Append('\n'); foreach (var id in order) b.Append(Line(id, done[id])); string tmp = path + ".tmp";
                    using (var t = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { t.Write(Encoding.ASCII.GetBytes(b.ToString())); t.Flush(true); }
                    f.Dispose(); File.Move(tmp, path, true); f = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read, 0);
                }
                f.Seek(0, SeekOrigin.End); file = f;
            }
            catch { f.Dispose(); throw; }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException) { World = Guid.NewGuid(); done.Clear(); order.Clear(); log("Can't keep a list of finished trades here, so it is only remembered until the world closes."); }
    }
    static string Line(Guid id, long at) => string.Create(CultureInfo.InvariantCulture, $"{id} {at}\n");
    void Remember(Guid id, long at) { if (!done.TryAdd(id, at)) return; order.Enqueue(id); while (order.Count > KeepMost) done.Remove(order.Dequeue()); }
    public bool Has(Guid id) => done.ContainsKey(id);
    /// <summary>False means it could not be written, and the trade must not happen.</summary>
    public bool Commit(Guid id)
    {
        long at = Now; if (file is not null)
        {
            long was = file.Position; try { file.Write(Encoding.ASCII.GetBytes(Line(id, at))); file.Flush(true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { try { file.SetLength(was); file.Position = was; } catch (IOException) { } return false; }
        }
        Remember(id, at); return true;
    }
    public void Dispose() { file?.Dispose(); file = null; }
}
