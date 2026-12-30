using System.Text.Json;
namespace Kithlight.Game;

public sealed class Settings
{
    public float SfxVolume { get; set; } = .5f; public float MusicVolume { get; set; } = .35f; public bool MuteGameMusic { get; set; } = true; public bool HideHud { get; set; } = true;
    public bool BoldKith { get; set; } = true; public float UiScale { get; set; } = 1f; public bool StartWithGame { get; set; }
    public bool AutoJoin { get; set; } = true; public string Host { get; set; } = ""; public int Port { get; set; } = 47800; public string Password { get; set; } = ""; public int HostPort { get; set; } = 47800; public string HostPassword { get; set; } = "";
    /// <summary>True while FFXIV's music is muted by us, so it can be put back even after a crash.</summary>
    public bool MusicMutedByUs { get; set; }
    static readonly JsonSerializerOptions Opt = new() { WriteIndented = true };
    /// <summary>A world.json beside the plugin sets the world players join by themselves, unless they have typed in their own.</summary>
    public static Settings Load(string path, string? defaultWorldFile)
    {
        Settings s = new(); bool own = File.Exists(path);
        foreach (var f in new[] { own ? path : defaultWorldFile }) try { if (f is not null && File.Exists(f)) s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(f), Opt) ?? s; } catch (Exception e) when (e is JsonException or IOException) { }
        s.Host ??= ""; if (own && s.Host.Trim() == "" && defaultWorldFile is not null && File.Exists(defaultWorldFile)) try { if (JsonSerializer.Deserialize<Settings>(File.ReadAllText(defaultWorldFile), Opt) is { Host.Length: > 0 } w) { s.Host = w.Host; s.Port = w.Port; s.Password = w.Password; } } catch (Exception e) when (e is JsonException or IOException) { } s.Password ??= ""; s.HostPassword ??= ""; s.Port = Math.Clamp(s.Port, 1, 65535); s.HostPort = Math.Clamp(s.HostPort, 1, 65535); s.UiScale = Math.Clamp(s.UiScale, .7f, 1.6f); s.SfxVolume = Math.Clamp(s.SfxVolume, 0, 1); s.MusicVolume = Math.Clamp(s.MusicVolume, 0, 1); return s;
    }
    public void Save(string path) { try { Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(this, Opt)); File.Move(path + ".tmp", path, true); } catch (IOException) { } }
}
