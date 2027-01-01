using Lumina.Data; using Kithlight.Core;
namespace Kithlight.Game;

/// <summary>The player's own FFXIV files, for MeadowMap. Lumina unpacks them; every look inside is our own. Only ever reads.</summary>
/// <param name="bg">A zone's own path, TerritoryType.Bg, or null.</param>
public sealed class GameFiles(Lumina.GameData data, Func<uint, string?> bg) : IGameFiles
{
    /// <summary>"ffxiv/abc/fld/a1b2/level/a1b2" gives "bg/ffxiv/abc/fld/a1b2".</summary>
    public string? Zone(uint territory) { try { var p = bg(territory); int cut = p?.IndexOf("/level/", StringComparison.Ordinal) ?? -1; return cut > 0 ? "bg/" + p![..cut] : null; } catch (Exception) { return null; } }
    public byte[]? File(string path) { try { return path.Length is > 4 and < 260 && path.Contains('/') && data.FileExists(path) ? data.GetFile<FileResource>(path)?.Data : null; } catch (Exception) { return null; } }
}
