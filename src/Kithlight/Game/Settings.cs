using System.Text.Json;
using System.Text.Json.Serialization;
namespace Kithlight.Game;

/// <summary>Made while compiling, so that nothing about Settings stays behind when the plugin is unloaded.</summary>
[JsonSerializable(typeof(Settings))] sealed partial class SettingsJson : JsonSerializerContext;
public sealed class Settings
{
    public float SfxVolume { get; set; } = .5f; public float MusicVolume { get; set; } = .35f; public bool MuteGameMusic { get; set; } = true; public bool HideHud { get; set; } = true;
    public bool BoldKith { get; set; } = true; /// <summary>How many wild kith to show: 0 a few, 1 as usual, 2 as many as there are.</summary>
    public int WildKith { get; set; } = 1; /// <summary>How finely kith and growth are drawn: 0 low, 1 normal, 2 high.</summary>
    public int Detail { get; set; } = 1; public float UiScale { get; set; } = 1f; public bool StartWithGame { get; set; } /// <summary>Draw kith in FFXIV's own frame, so walls hide them. Off: the simple way.</summary>
    public bool InWorld { get; set; } = true; /// <summary>Written while a way of drawing is new, so that a crash is noticed at the next start. See FirstSteps.</summary>
    public string DrawMark { get; set; } = "";
    /// <summary>Grass over FFXIV's own land, and how far: 0 near by only, 1 to the horizon, 2 to the horizon and thicker on the way there.</summary>
    public bool Meadow { get; set; } = true; public int MeadowFar { get; set; } = 1;
    public bool AutoJoin { get; set; } = true; public string Host { get; set; } = ""; public int Port { get; set; } = 47800; public string Password { get; set; } = ""; public int HostPort { get; set; } = 47800; public string HostPassword { get; set; } = "";
    /// <summary>Travel on foot: no mounts, flying or teleporting until the story opens them.</summary>
    public bool OnFoot { get; set; } = true;
    /// <summary>True while FFXIV's music is muted by us, so it can be put back even after a crash.</summary>
    public bool MusicMutedByUs { get; set; }
    /// <summary>Settings from a newer version, carried along untouched.</summary>
    [JsonExtensionData] public Dictionary<string, JsonElement>? Extra { get; set; }
    static readonly JsonSerializerOptions Opt = new() { WriteIndented = true, TypeInfoResolver = new SettingsJson() };
    static bool Trouble(Exception e) => e is IOException or UnauthorizedAccessException or System.Security.SecurityException;
    static Settings? Read(string? path) { try { return path is not null && File.Exists(path) ? JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Opt) : null; } catch (Exception e) when (e is JsonException || Trouble(e)) { return null; } }
    static float Between(float v, float min, float max, float usual) => float.IsFinite(v) ? Math.Clamp(v, min, max) : usual;
    /// <summary>A world.json beside the plugin sets the world players join by themselves, unless they have typed in their own.</summary>
    public static Settings Load(string path, string? defaultWorldFile)
    {
        bool own = File.Exists(path); var s = Read(path); if (own && s is null) { try { File.Copy(path, path + ".unreadable", true); } catch (Exception e) when (Trouble(e)) { } s = Read(path + ".bak"); }
        var world = Read(defaultWorldFile); if (s is null) s = (own ? null : world) ?? new(); if (string.IsNullOrWhiteSpace(s.Host) && world is { Host.Length: > 0 }) { s.Host = world.Host; s.Port = world.Port; s.Password = world.Password; }
        s.Host ??= ""; s.DrawMark ??= ""; s.Password ??= ""; s.HostPassword ??= ""; s.Port = Math.Clamp(s.Port, 1, 65535); s.HostPort = Math.Clamp(s.HostPort, 1, 65535); s.WildKith = Math.Clamp(s.WildKith, 0, 2); s.Detail = Math.Clamp(s.Detail, 0, 2); s.MeadowFar = Math.Clamp(s.MeadowFar, 0, 2); s.UiScale = Between(s.UiScale, .7f, 1.6f, 1); s.SfxVolume = Between(s.SfxVolume, 0, 1, .5f); s.MusicVolume = Between(s.MusicVolume, 0, 1, .35f); return s;
    }
    /// <summary>Losing a setting is no reason to bother anyone, so trouble writing them is ignored.</summary>
    public void Save(string path)
    {
        try { Directory.CreateDirectory(Path.GetDirectoryName(path)!); string tmp = path + ".tmp"; using (var f = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { JsonSerializer.Serialize(f, this, Opt); f.Flush(true); } if (File.Exists(path)) File.Replace(tmp, path, path + ".bak"); else File.Move(tmp, path); } catch (Exception e) when (Trouble(e)) { }
    }
}
