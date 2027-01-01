using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Kithlight.Core;

public sealed record ShopItem(string Key, string Name, int Price, int Amount, string Description);
public static class Shop
{
    public const int MaxStack = 999;
    public static readonly IReadOnlyList<ShopItem> Items =
    [
        new("salve", "Salve", 80, 1, "Restores half of a kith's Vigor."),
        new("tonic", "Bright tonic", 70, 1, "In battle: clears bad conditions and restores half of a kith's stamina."), new("starbell", "Starbell", 240, 1, "Wakes a worn-out kith with half Vigor."),
    ];
    public static bool Give(SaveData d, string key, int n)
    {
        if (key == "glimmer") { d.Glimmer = Math.Min(9_999_999, d.Glimmer + n); return true; }
        int have = d.Items.GetValueOrDefault(key); if (have >= MaxStack) return false; d.Items[key] = Math.Min(MaxStack, have + n); return true;
    }
    public static bool Buy(SaveData d, ShopItem i) { if (d.Glimmer < i.Price || !Give(d, i.Key, i.Amount)) return false; d.Glimmer -= i.Price; return true; }
    /// <summary>Whether shops will sell you this lantern yet.</summary>
    public static bool Sells(SaveData d, Lantern l) => l.Price > 0 && d.SigilCount >= l.Sigils;
    public static bool Buy(SaveData d, Lantern l, int n) { n = Math.Min(n, MaxStack - d.Items.GetValueOrDefault(l.Key)); if (n <= 0 || !Sells(d, l) || d.Glimmer < l.Price * n || !Give(d, l.Key, n)) return false; d.Glimmer -= l.Price * n; return true; }
    /// <summary>Heals the team. A Keeper with no lantern who can't buy one here is given a few, so nobody is ever stuck: because they have no glimmer, or because this is a checkpoint, where nobody sells any. Says how many.</summary>
    public static int Rest(SaveData d, bool shop = true) { foreach (var k in d.Team) KithFactory.Heal(k); if (shop && d.Glimmer >= Lanterns.All[0].Price || Lanterns.All.Any(l => l.Key != "everlight" && d.Items.GetValueOrDefault(l.Key) > 0)) return 0; Give(d, "paper", 3); return 3; }

    // --- What battles pay ---
    /// <summary>For winning against wild kith, whether they were beaten or came along.</summary>
    public static int WildPrize(IEnumerable<Kith> foes) => foes.Sum(k => 10 + k.Level / 4);
    /// <summary>For beating a rival: mostly their strongest kith, and a little for each one.</summary>
    public static int RivalPrize(IReadOnlyCollection<Kith> team) => team.Count == 0 ? 0 : 40 + 3 * team.Max(k => k.Level) + 5 * team.Count;
    /// <summary>What you drop on the way when your team is worn out. More as you go, never the last hundred.</summary>
    public static int LossCost(SaveData d) => d.Team.Count == 0 ? 0 : Math.Clamp(d.Team.Max(k => k.Level) * (2 + d.SigilCount) / 4, 0, Math.Max(0, d.Glimmer - 100));
    /// <summary>What an Elder gives along with the sigil: glimmer, and five of a lantern shops have just begun to sell. The eighth gives the Everlight. Call it after the sigil is added.</summary>
    public static (int Glimmer, string Lantern, int Count) SigilPrize(SaveData d, int elderLevel) => (100 + 8 * elderLevel, d.SigilCount switch { 1 => "glass", 2 => "patient", 3 => "silver", 4 => "cradle", 5 => "moonlit", 6 => "kindred", 7 => "dawn", >= 8 => "everlight", _ => "paper" }, d.SigilCount >= 8 ? 1 : 5);
}

public sealed class SaveData
{
    /// <summary>Version is the format this was last written in. Needs is the oldest format that can read it safely: raise it only when an older
    /// Kithlight would do harm by opening the save. New fields and new kith don't need that, since older versions carry along what they don't know.</summary>
    public const int Current = 4, CurrentNeeds = 3;
    public int Version { get; set; } = 1; public int Needs { get; set; } = 1; public string Keeper { get; set; } = "";
    [JsonConverter(typeof(KithListConverter))] public List<Kith> Team { get; set; } = new(); [JsonConverter(typeof(KithListConverter))] public List<Kith> Den { get; set; } = new();
    /// <summary>From before 0.4. Turned into paper lanterns when a save is opened.</summary>
    public int Oil { get; set; } public int Glimmer { get; set; } = 200; public Dictionary<string, int> Items { get; set; } = new() { ["salve"] = 3, ["paper"] = 10 };
    /// <summary>How often each Elder, by index, has beaten this Keeper. They hold back a little more each time (BattleEngine.Mercy).</summary>
    public Dictionary<int, int> ElderLosses { get; set; } = new();
    public int Sigils { get; set; } public HashSet<int> Seen { get; set; } = new(); public HashSet<int> Befriended { get; set; } = new(); public HashSet<int> PrismaticSeen { get; set; } = new();
    public int BattlesWon { get; set; } public int RivalsBeaten { get; set; } public int DuelsWon { get; set; } public bool Started { get; set; }
    /// <summary>Rivals beaten and pickups taken recently, with the time they can be forgotten.</summary>
    public Dictionary<string, long> Done { get; set; } = new();
    /// <summary>Tips already given, so that each is only ever given once.</summary>
    public HashSet<string> Tips { get; set; } = new();
    /// <summary>The story: quests, chapters, checkpoints.</summary>
    public JourneyState Journey { get; set; } = new();
    /// <summary>Trades waiting to be settled, and how recent ones ended.</summary>
    public TradeBook Trades { get; set; } = new();
    /// <summary>Kith this version doesn't understand, kept exactly as they were until one that does comes along.</summary>
    public List<JsonElement> Strays { get; set; } = new();
    [JsonExtensionData] public Dictionary<string, JsonElement>? Extra { get; set; }
    /// <summary>Something the player should be told about how this save was opened, or empty.</summary>
    [JsonIgnore] public string Note { get; set; } = "";
    [JsonIgnore] public int SigilCount => System.Numerics.BitOperations.PopCount((uint)Sigils); /// <summary>How far kith can grow. The story sets it.</summary>
    [JsonIgnore] public int LevelCap => Kithlight.Core.Journey.LevelCap(this);
    /// <summary>A copy that shares nothing that can change, so that a worker may write it down while the game goes on. Quick: a full den takes some hundredths of a millisecond, where turning it into JSON takes several.
    /// Simple values come along by themselves. Every list, set or class of our own has to be named here; NetTests finds one that was forgotten.</summary>
    public SaveData Copy()
    {
        var c = (SaveData)MemberwiseClone(); c.Team = Team.ConvertAll(k => k.Copy()); c.Den = Den.ConvertAll(k => k.Copy()); c.Items = new(Items); c.ElderLosses = new(ElderLosses); c.Seen = new(Seen); c.Befriended = new(Befriended); c.PrismaticSeen = new(PrismaticSeen); c.Done = new(Done); c.Tips = new(Tips); c.Journey = Journey.Copy(); c.Trades = Trades.Copy(); c.Strays = new(Strays); c.Extra = Extra is null ? null : new(Extra); return c;
    }
    public bool HasSigil(int i) => (Sigils & (1 << i)) != 0;
    public bool Add(Kith k) { Befriended.Add(k.Species); Seen.Add(k.Species); if (k.Prismatic) PrismaticSeen.Add(k.Species); if (Team.Count < BattleRules.MaxTeam) { Team.Add(k); return true; } KithFactory.Heal(k); Den.Add(k); return false; }
}

/// <summary>Reads a list of kith one at a time, so a single one that makes no sense can't cost anybody the rest.</summary>
sealed class KithListConverter : JsonConverter<List<Kith>>
{
    [ThreadStatic] public static List<JsonElement>? Strays;
    public override List<Kith> Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o)
    {
        var l = new List<Kith>(); if (r.TokenType != JsonTokenType.StartArray) throw new JsonException("A list of kith was expected.");
        while (r.Read() && r.TokenType != JsonTokenType.EndArray)
        {
            if (r.TokenType == JsonTokenType.Null) continue; var start = r;
            try { if (JsonSerializer.Deserialize<Kith>(ref r, o) is { } k && GameData.SpeciesExists(k.Species)) { l.Add(k); continue; } } catch (JsonException) { }
            r = start; Strays?.Add(JsonElement.ParseValue(ref r));
        }
        return l;
    }
    public override void Write(Utf8JsonWriter w, List<Kith> v, JsonSerializerOptions o) { w.WriteStartArray(); foreach (var k in v) JsonSerializer.Serialize(w, k, o); w.WriteEndArray(); }
}

/// <summary>The save can't be opened or written just now, and has been left exactly as it is. The message is fit to show.</summary>
public class SaveBlockedException(string message) : IOException(message);
/// <summary>The save was written by a newer Kithlight than this one.</summary>
public sealed class SaveTooNewException() : SaveBlockedException("This save was made by a newer Kithlight. Update the plugin to keep playing. Nothing has been changed.");

sealed class Stamp { public int Needs { get; set; } }
/// <summary>Made while compiling, so that nothing about these types stays behind when the plugin is unloaded.</summary>
[JsonSerializable(typeof(SaveData)), JsonSerializable(typeof(Kith)), JsonSerializable(typeof(Stamp))] sealed partial class SaveJson : JsonSerializerContext;

/// <summary>Loads and writes saves. A write either happens completely or not at all, the previous one is kept beside it (.bak), and older copies go in a
/// backups folder. A file that can't be read is set aside, never written over.</summary>
public static class SaveStore
{
    internal static readonly JsonSerializerOptions Opt = new() { Converters = { new JsonStringEnumConverter<Status>() }, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, TypeInfoResolver = new SaveJson() };
    static readonly object disk = new(); static readonly ConcurrentDictionary<string, string> blocked = new(); static readonly ConcurrentDictionary<string, DateTime> copied = new();
    /// <summary>Set by tests, to make days pass.</summary>
    public static Func<DateTime> Clock = () => DateTime.UtcNow;
    /// <summary>Backups are at least this far apart.</summary>
    public static readonly TimeSpan BackupEvery = TimeSpan.FromMinutes(10);
    static bool Trouble(Exception e) => e is IOException or UnauthorizedAccessException or System.Security.SecurityException;
    static string BackupFolder(string path) => Path.Combine(Path.GetDirectoryName(path)!, "backups");

    /// <summary>Opens a save, or starts a new one if there is none. Look at Note afterwards. Throws SaveBlockedException if there is a save that must be left alone,
    /// and from then on Save refuses to touch that path until it has been opened properly.</summary>
    public static SaveData Load(string path)
    {
        path = Path.GetFullPath(path); lock (disk)
        {
            try { var d = Open(path); blocked.TryRemove(path, out _); copied.TryAdd(path, Clock()); return d; }
            catch (SaveBlockedException e) { blocked[path] = e.Message; throw; }
            catch (Exception e) when (Trouble(e)) { blocked[path] = "Your save can't be opened right now. Nothing has been changed."; throw new SaveBlockedException(blocked[path]); }
        }
    }
    static SaveData Open(string path)
    {
        string bak = path + ".bak"; bool main = File.Exists(path), damaged = false; if (main)
        {
            var b = Bytes(path); if (Unpack(b) is { } d) { if (Clock() - File.GetLastWriteTimeUtc(path) >= BackupEvery) Backup(path, b, File.GetLastWriteTimeUtc(path)); return d; }
            damaged = true; File.Move(path, $"{path}.unreadable-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}");
        }
        // Nothing usable in its place, so go back to the newest copy that is. A finished .tmp only exists if a write was cut off at the very end.
        var others = new List<string> { path + ".tmp", bak }; others.AddRange(Backups(path).Select(x => x.File));
        foreach (var p in others)
        {
            SaveData? d = null; DateTime when = default; try { if (!File.Exists(p)) continue; when = File.GetLastWriteTimeUtc(p); d = Unpack(Bytes(p)); } catch (Exception e) when (Trouble(e) && e is not SaveBlockedException) { }
            if (d is not null) { d.Note = $"{(damaged ? "Your save was damaged" : "Your save was missing")}, so this is the copy from {when.ToLocalTime():d MMMM, HH:mm}."; return d; }
            if (p == bak && File.Exists(bak)) try { File.Move(bak, $"{bak}.damaged-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}"); } catch (Exception e) when (Trouble(e)) { }
        }
        return new SaveData { Version = SaveData.Current, Needs = SaveData.CurrentNeeds, Note = damaged ? "Your save couldn't be read and there was no copy to go back to. The damaged file has been kept." : "" };
    }
    /// <summary>Another program, often a virus scanner, may hold the file for a moment.</summary>
    static byte[] Bytes(string p) { for (int i = 0; ; i++) try { return File.ReadAllBytes(p); } catch (Exception e) when (Trouble(e) && i < 5) { Thread.Sleep(40); } }
    static SaveData? Unpack(byte[] b)
    {
        KithListConverter.Strays = new(); try
        {
            var span = b.AsSpan(); if (span.StartsWith("\uFEFF"u8)) span = span[3..];
            // Ask how new it is before trying to understand the rest
            try { var r = new Utf8JsonReader(span); if (JsonSerializer.Deserialize<Stamp>(ref r, Opt) is { } s && s.Needs > SaveData.Current) throw new SaveTooNewException(); } catch (JsonException) { return null; }
            if (JsonSerializer.Deserialize<SaveData>(span, Opt) is not { } d) return null; d.Strays ??= new(); d.Strays.AddRange(KithListConverter.Strays); return Repair(d);
        }
        catch (Exception e) when (e is JsonException or NotSupportedException or InvalidOperationException) { return null; } finally { KithListConverter.Strays = null; }
    }
    static SaveData Repair(SaveData d)
    {
        d.Team ??= new(); d.Den ??= new(); d.Items ??= new(); d.Seen ??= new(); d.Befriended ??= new(); d.PrismaticSeen ??= new(); d.Done ??= new(); d.Tips ??= new(); d.ElderLosses ??= new(); foreach (int e in d.ElderLosses.Keys.ToList()) if (e is < 0 or > 7) d.ElderLosses.Remove(e); else d.ElderLosses[e] = Math.Clamp(d.ElderLosses[e], 0, 99); d.Keeper ??= ""; d.Trades ??= new(); d.Trades.Repair();
        for (int i = d.Strays.Count - 1; i >= 0; i--) try { if (d.Strays[i].Deserialize<Kith>(Opt) is { } k && GameData.SpeciesExists(k.Species)) { d.Den.Add(k); d.Strays.RemoveAt(i); } } catch (Exception e) when (e is JsonException or InvalidOperationException) { }
        // Before 0.4 everyone shared one xp curve. Keep how far along each was to its next level.
        bool old = d.Version < 3; if (old) foreach (var k in d.Team.Concat(d.Den)) if (k.Level is >= 1 and < BattleRules.MaxLevel) { static double was(double n) => n <= 1 ? 0 : .3 * n * n * n + 9 * n * n; double part = Math.Clamp((k.Xp - was(k.Level)) / (was(k.Level + 1) - was(k.Level)), 0, .99); int from = KithFactory.XpForLevel(k.Species, k.Level); k.Xp = from + (int)(part * (KithFactory.XpForLevel(k.Species, k.Level + 1) - from)); }
        d.Team.RemoveAll(k => !KithFactory.Sanitize(k, own: true)); d.Den.RemoveAll(k => !KithFactory.Sanitize(k, own: true)); while (d.Team.Count > BattleRules.MaxTeam) { d.Den.Add(d.Team[^1]); d.Team.RemoveAt(d.Team.Count - 1); }
        // Kith are told apart by id, so no two may share one
        var ids = new HashSet<Guid>(); foreach (var k in d.Team.Concat(d.Den)) while (k.Id == Guid.Empty || !ids.Add(k.Id)) k.Id = Guid.NewGuid();
        foreach (var key in d.Items.Keys.ToList()) d.Items[key] = Math.Clamp(d.Items[key], 0, Shop.MaxStack); if (old) d.Items["paper"] = Math.Min(Shop.MaxStack, d.Items.GetValueOrDefault("paper") + Math.Clamp(d.Oil, 10, 20)); d.Oil = 0; /* resting used to fill the lantern to 10 for nothing, so that is the least anyone brings along */ d.Glimmer = Math.Clamp(d.Glimmer, 0, 9_999_999); d.Sigils &= 0xFF; if (d.Team.Count == 0 && d.Den.Count > 0) { d.Team.Add(d.Den[0]); d.Den.RemoveAt(0); }
        // Vigor was counted differently before 0.4, so let everyone who could still stand start fresh. Sigils keep their places in the list, whatever each is called now.
        if (old) foreach (var k in d.Team.Concat(d.Den)) if (k.Hp > 0) KithFactory.Heal(k);
        // Before 0.6 there was no story, and sigils alone set how far kith could grow.
        d.Journey ??= new(); if (d.Version < 4) Journey.Credit(d); Journey.Repair(d);
        d.Version = Math.Max(d.Version, SaveData.Current); d.Needs = Math.Max(d.Needs, SaveData.CurrentNeeds); return d;
    }

    /// <summary>Everything in the save as bytes. Quick, so it can be done between frames.</summary>
    public static byte[] Pack(SaveData d) { d.Version = Math.Max(d.Version, SaveData.Current); d.Needs = Math.Max(d.Needs, SaveData.CurrentNeeds); return JsonSerializer.SerializeToUtf8Bytes(d, Opt); }
    public static void Save(string path, SaveData d) => Write(path, Pack(d));
    /// <summary>Puts packed bytes on disk. Throws IOException or UnauthorizedAccessException if it can't, with the old save still in place.</summary>
    public static void Write(string path, byte[] bytes)
    {
        path = Path.GetFullPath(path); lock (disk)
        {
            if (blocked.TryGetValue(path, out var why)) throw new SaveBlockedException(why); bool there = File.Exists(path); if (there && !copied.ContainsKey(path)) throw new SaveBlockedException("There is already a save here that hasn't been opened.");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!); string tmp = path + ".tmp"; using (var f = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { f.Write(bytes); f.Flush(true); }
            for (int i = 0; ; i++) try { if (File.Exists(path)) File.Replace(tmp, path, path + ".bak"); else File.Move(tmp, path); break; } catch (Exception e) when (Trouble(e) && i < 4 && File.Exists(tmp)) { Thread.Sleep(15); }
            var now = Clock(); if (now - copied.GetOrAdd(path, now) >= BackupEvery) Backup(path, bytes, now);
        }
    }

    // --- Older copies ---
    const string Stamped = "yyyyMMdd-HHmmss";
    /// <summary>Copies kept in the backups folder, newest first.</summary>
    public static List<(string File, DateTime At)> Backups(string path)
    {
        path = Path.GetFullPath(path); string folder = BackupFolder(path), name = Path.GetFileNameWithoutExtension(path) + "."; var l = new List<(string, DateTime)>(); if (!Directory.Exists(folder)) return l;
        foreach (var f in Directory.EnumerateFiles(folder)) { string n = Path.GetFileName(f); if (n.StartsWith(name, StringComparison.Ordinal) && n.EndsWith(".json", StringComparison.Ordinal) && n.Length == name.Length + Stamped.Length + 5 && DateTime.TryParseExact(n[name.Length..^5], Stamped, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out var at)) l.Add((f, at)); }
        return l.OrderByDescending(x => x.Item2).ToList();
    }
    static void Backup(string path, byte[] bytes, DateTime at)
    {
        // A copy that can't be made is a pity, but no reason to stop the save itself
        try
        {
            copied[path] = Clock(); var have = Backups(path); if (have.Count > 0 && at - have[0].At < BackupEvery) return; Directory.CreateDirectory(BackupFolder(path));
            string p = Path.Combine(BackupFolder(path), $"{Path.GetFileNameWithoutExtension(path)}.{at.ToString(Stamped, System.Globalization.CultureInfo.InvariantCulture)}.json"); File.WriteAllBytes(p + ".tmp", bytes); File.Move(p + ".tmp", p, true);
            // The five newest, then the last of each day for a week, then the last of each week for two months
            var days = new HashSet<long>(); var weeks = new HashSet<long>(); int n = 0; foreach (var (f, t) in Backups(path)) { double age = (Clock() - t).TotalDays; long day = t.Ticks / TimeSpan.TicksPerDay; bool keep = n++ < 5; keep |= days.Add(day) && age < 7; keep |= weeks.Add(day / 7) && age < 60; if (!keep) File.Delete(f); }
        }
        catch (Exception e) when (Trouble(e)) { }
    }
}

/// <summary>Writes a save without holding the game up. Only the newest waits its turn, and an older one never lands on top of a newer one.</summary>
public sealed class SaveWriter(string path) : IDisposable
{
    readonly object turn = new(), slot = new(); SaveData? next; bool busy; volatile string? problem;
    /// <summary>What went wrong with the last write, or null if it worked.</summary>
    public string? Problem => problem;
    /// <summary>True while something is waiting to be written.</summary>
    public bool Busy { get { lock (slot) return busy; } }
    /// <summary>Takes a picture of the save now and writes it in the background.</summary>
    public void Later(SaveData d) { var c = d.Copy(); lock (slot) { next = c; if (busy) return; busy = true; } _ = Task.Run(() => { while (true) lock (turn) { SaveData? x; lock (slot) { x = next; next = null; if (x is null) { busy = false; return; } } Put(x); } }); }
    /// <summary>Writes the save and waits for it to be safe on disk. False if it couldn't be.</summary>
    public bool Now(SaveData d) { lock (turn) { lock (slot) next = null; return Put(d); } }
    bool Put(SaveData d) { try { SaveStore.Write(path, SaveStore.Pack(d)); problem = null; return true; } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { problem = e is SaveBlockedException ? e.Message : "Couldn't write your save. Trying again soon."; return false; } catch (Exception) { /* on a worker nobody would hear of it, and nothing would ever be written again */ problem = "Couldn't write your save. Trying again soon."; return false; } }
    /// <summary>Waits for anything still being written.</summary>
    public void Dispose() { lock (turn) { SaveData? x; lock (slot) { x = next; next = null; } if (x is not null) Put(x); } }
}
