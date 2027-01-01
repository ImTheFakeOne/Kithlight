using Lumina.Data; using Kithlight.Core;
namespace Kithlight.Game;

/// <summary>
/// The player's own FFXIV files, for MeadowMap. Only ever reads. Lumina says where in which archive a file lies. It would unpack each file into several new arrays, hundreds of megabytes for one zone, and collecting those holds up FFXIV's frames.
/// So for the map's own thread they are unpacked here, into memory that is used again. Whatever looks unusual is left to Lumina after all.
/// </summary>
/// <param name="bg">A zone's own path, TerritoryType.Bg, or null.</param>
public sealed class GameFiles(Lumina.GameData data, Func<uint, string?> bg) : IGameFiles, IDisposable
{
    /// <summary>"ffxiv/abc/fld/a1b2/level/a1b2" gives "bg/ffxiv/abc/fld/a1b2".</summary>
    public string? Zone(uint territory) { try { var p = bg(territory); int cut = p?.IndexOf("/level/", StringComparison.Ordinal) ?? -1; return cut > 0 ? "bg/" + p![..cut] : null; } catch (Exception) { return null; } }
    public byte[]? File(string path) { try { return Sound(path) && data.FileExists(path) ? data.GetFile<FileResource>(path)?.Data : null; } catch (Exception) { return null; } }
    static bool Sound(string path) => path.Length is > 4 and < 260 && path.Contains('/');
    public bool File(string path, GameBytes into) => Read(path, into, false); public bool Small(string path, GameBytes into) => Read(path, into, true);
    /// <summary>How many files were unpacked here, and how many Lumina had to do.</summary>
    public int Own { get; private set; } public int Left { get; private set; }

    readonly PackedFiles archives = new();
    bool Read(string path, GameBytes into, bool small)
    {
        into.Set(null); if (!Sound(path)) return false; try
        {
            var p = Lumina.GameData.ParseFilePath(path); if (p is null || !data.Repositories.TryGetValue(p.Repository, out var repo) || !Lumina.Data.Repository.CategoryNameToIdMap.TryGetValue(p.Category, out byte id) || !repo.Categories.TryGetValue(id, out var chunks)) return false;
            foreach (var c in chunks) if (c.TryGetFileDatOffset(p, out byte dat, out long at)) { if (!data.ShouldConvertEndianness && c.GetDat(dat) is { } archive && archives.Unpack(archive.File.FullName, at, into, small)) { Own++; return true; } break; }
        }
        catch (Exception) { /* Lumina may still know better */ }
        into.Set(null); var b = File(path); if (b is null) return false; Left++; into.Set(b); return true;
    }
    public void Dispose() => archives.Dispose();
}
