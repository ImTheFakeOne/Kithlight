using System.Text.Json;
using System.Text.Json.Serialization;
namespace Kithlight.Core;

public sealed record ShopItem(string Key, string Name, int Price, int Amount, string Description);
public static class Shop
{
    public const int MaxOil = 20, RestOil = 10, MaxStack = 99;
    public static readonly IReadOnlyList<ShopItem> Items =
    [
        new("oil", "Lantern oil", 60, 5, "Fuel for five Kindles."), new("salve", "Salve", 80, 1, "Restores half of a kith's Vigor."),
        new("tonic", "Bright tonic", 70, 1, "Cures a status and restores 5 uses of each move."), new("starbell", "Starbell", 240, 1, "Wakes a worn-out kith with half Vigor."),
    ];
    public static bool Give(SaveData d, string key, int n)
    {
        if (key == "oil") { if (d.Oil >= MaxOil) return false; d.Oil = Math.Min(MaxOil, d.Oil + n); return true; }
        if (key == "glimmer") { d.Glimmer = Math.Min(9_999_999, d.Glimmer + n); return true; }
        int have = d.Items.GetValueOrDefault(key); if (have >= MaxStack) return false; d.Items[key] = Math.Min(MaxStack, have + n); return true;
    }
    public static bool Buy(SaveData d, ShopItem i) { if (d.Glimmer < i.Price || !Give(d, i.Key, i.Amount)) return false; d.Glimmer -= i.Price; return true; }
    public static void Rest(SaveData d) { foreach (var k in d.Team) KithFactory.Heal(k); d.Oil = Math.Max(d.Oil, RestOil); }
}

public sealed class SaveData
{
    public int Version { get; set; } = 1; public string Keeper { get; set; } = "";
    public List<Kith> Team { get; set; } = new(); public List<Kith> Den { get; set; } = new();
    public int Oil { get; set; } = 10; public int Glimmer { get; set; } = 200; public Dictionary<string, int> Items { get; set; } = new() { ["salve"] = 3 };
    public int Sigils { get; set; } public HashSet<int> Seen { get; set; } = new(); public HashSet<int> Befriended { get; set; } = new(); public HashSet<int> PrismaticSeen { get; set; } = new();
    public int BattlesWon { get; set; } public int RivalsBeaten { get; set; } public int DuelsWon { get; set; } public bool Started { get; set; }
    /// <summary>Rivals beaten and pickups taken recently, with the time they can be forgotten.</summary>
    public Dictionary<string, long> Done { get; set; } = new();
    [JsonIgnore] public int SigilCount => System.Numerics.BitOperations.PopCount((uint)Sigils); [JsonIgnore] public int LevelCap => Caps[Math.Min(SigilCount, 8)]; static readonly int[] Caps = [16, 23, 32, 37, 40, 45, 49, 53, BattleRules.MaxLevel];
    public bool HasSigil(int i) => (Sigils & (1 << i)) != 0;
    public bool Add(Kith k) { Befriended.Add(k.Species); Seen.Add(k.Species); if (k.Prismatic) PrismaticSeen.Add(k.Species); if (Team.Count < BattleRules.MaxTeam) { Team.Add(k); return true; } KithFactory.Heal(k); Den.Add(k); return false; }
}

public static class SaveStore
{
    static readonly JsonSerializerOptions Opt = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    public static SaveData Load(string path)
    {
        bool found = false;
        foreach (var p in new[] { path, path + ".bak" })
        {
            if (!File.Exists(p)) continue; found = true;
            try { if (JsonSerializer.Deserialize<SaveData>(File.ReadAllText(p), Opt) is { } d) return Repair(d); } catch (Exception e) when (e is JsonException or NotSupportedException or InvalidOperationException) { }
        }
        if (found && File.Exists(path)) File.Move(path, $"{path}.unreadable-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}");
        return new SaveData();
    }
    static SaveData Repair(SaveData d)
    {
        d.Team ??= new(); d.Den ??= new(); d.Items ??= new(); d.Seen ??= new(); d.Befriended ??= new(); d.PrismaticSeen ??= new(); d.Done ??= new(); d.Keeper ??= "";
        d.Team.RemoveAll(k => !KithFactory.Sanitize(k)); d.Den.RemoveAll(k => !KithFactory.Sanitize(k)); while (d.Team.Count > BattleRules.MaxTeam) { d.Den.Add(d.Team[^1]); d.Team.RemoveAt(d.Team.Count - 1); }
        d.Oil = Math.Clamp(d.Oil, 0, Shop.MaxOil); d.Glimmer = Math.Max(0, d.Glimmer); d.Sigils &= 0xFF; if (d.Team.Count == 0 && d.Den.Count > 0) { d.Team.Add(d.Den[0]); d.Den.RemoveAt(0); }
        return d;
    }
    public static void Save(string path, SaveData d)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!); var tmp = path + ".tmp";
        using (var f = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { JsonSerializer.Serialize(f, d, Opt); f.Flush(true); }
        if (File.Exists(path)) File.Replace(tmp, path, path + ".bak"); else File.Move(tmp, path);
    }
}
