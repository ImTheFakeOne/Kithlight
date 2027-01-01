using System.Buffers.Binary; using System.IO.Compression; using Lumina.Data; using Kithlight.Core; using Microsoft.Win32.SafeHandles;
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

    readonly Dictionary<string, SafeFileHandle?> archives = new(); byte[] packed = new byte[1 << 17]; readonly byte[] head = new byte[1 << 15]; readonly Feed feed = new();
    bool Read(string path, GameBytes into, bool small)
    {
        into.Set(null); if (!Sound(path)) return false; try
        {
            var p = Lumina.GameData.ParseFilePath(path); if (p is null || !data.Repositories.TryGetValue(p.Repository, out var repo) || !Lumina.Data.Repository.CategoryNameToIdMap.TryGetValue(p.Category, out byte id) || !repo.Categories.TryGetValue(id, out var chunks)) return false;
            foreach (var c in chunks) if (c.TryGetFileDatOffset(p, out byte dat, out long at)) { if (!data.ShouldConvertEndianness && c.GetDat(dat) is { } archive && Unpack(Archive(archive.File.FullName), at, into, small)) { Own++; return true; } break; }
        }
        catch (Exception) { /* Lumina may still know better */ }
        into.Set(null); var b = File(path); if (b is null) return false; Left++; into.Set(b); return true;
    }
    SafeFileHandle? Archive(string name) { if (archives.TryGetValue(name, out var h)) return h; try { h = System.IO.File.OpenHandle(name, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, FileOptions.RandomAccess); } catch (IOException) { h = null; } return archives[name] = h; }
    public void Dispose() { foreach (var h in archives.Values) h?.Dispose(); archives.Clear(); }

    uint U32(int at) => BinaryPrimitives.ReadUInt32LittleEndian(head.AsSpan(at)); int I32(int at) { uint v = U32(at); return v < 1 << 30 ? (int)v : throw new InvalidDataException(); } int U16(int at) => BinaryPrimitives.ReadUInt16LittleEndian(head.AsSpan(at));
    /// <summary>An entry of an archive: a head that says what kind it is and where its blocks are, then the blocks, each at most 16 KB and packed by itself.</summary>
    bool Unpack(SafeFileHandle? file, long at, GameBytes into, bool small)
    {
        if (file is null || RandomAccess.Read(file, head.AsSpan(0, 4096), at) < 128) return false; int size = I32(0), kind = I32(4), raw = I32(8), blocks = I32(20); if (size is < 24 or > 1 << 20 || raw > 1 << 28) return false; if (size > head.Length) return false; if (size > 4096 && RandomAccess.Read(file, head.AsSpan(0, size), at) < size) return false; long body = at + size;
        switch (kind)
        {
            case 2:
                {
                    if (24 + 8 * (long)blocks > size) return false; var to = into.Room(raw); int n = 0; for (int i = 0; i < blocks; i++) n += Block(file, body + U32(24 + 8 * i), U16(28 + 8 * i), to, n, raw); return n == raw;
                }
            case 3: return Model(file, body, size, into);
            case 4:
                {
                    // Levels of detail, the largest first. The head of the texture itself lies unpacked before them.
                    if (24 + 20 * (long)blocks > size || blocks == 0) return false; int lead = I32(24), table = 24 + 20 * blocks; if (lead is < 80 or > 4096 || lead > raw) return false; Span<byte> top = stackalloc byte[lead]; if (RandomAccess.Read(file, top, body) < lead) return false; int n = lead, from = 0, skip = 0, mark = 0;
                    if (small) { int w = Two(top, 8), h = Two(top, 10), levels = Math.Min(Two(top, 14), 13); if (w > 0 && h > 0 && levels > 0) { mark = 28 + 4 * GroundColour.Level(w, h, levels); from = (int)BinaryPrimitives.ReadUInt32LittleEndian(top[mark..]); if (from < lead) return false; } static int Two(ReadOnlySpan<byte> b, int at) => BinaryPrimitives.ReadUInt16LittleEndian(b[at..]); }
                    // For a colour only the last few levels are needed. They move up to the head, and the head is told.
                    int began = 0; for (; began < blocks && lead + skip + (long)I32(24 + 20 * began + 8) <= from; began++) skip += I32(24 + 20 * began + 8); int room = raw - skip; if (room < lead) return false; var to = into.Room(room); if (skip > 0) BinaryPrimitives.WriteInt32LittleEndian(top[mark..], from - skip); top.CopyTo(to);
                    for (int k = began; k < blocks; k++) { int o = 24 + 20 * k, first = I32(o + 12), count = I32(o + 16); if (table + 2 * ((long)first + count) > size) return false; long where = body + U32(o); for (int i = 0; i < count; i++) { int length = U16(table + 2 * (first + i)); n += Block(file, where, length, to, n, room); where += length; } } into.Cut(n); return true;
                }
            default: return false;
        }
    }
    /// <summary>Of a model the finest level only: its head, its lists, its corners and its triangles, put together as FFXIV itself has them in memory.</summary>
    bool Model(SafeFileHandle file, long body, int size, GameBytes into)
    {
        // After the first 24 bytes: eleven sizes (lists of corners' layouts, everything else, then corners, edges and triangles for three levels each), eleven packed sizes, eleven places, eleven first blocks, eleven counts of blocks.
        const int places = 24 + 88, firsts = places + 44, counts = firsts + 22, rest = counts + 22, table = rest + 8; if (size < table) return false; Span<int> order = [0, 1, 2, 5, 8]; int room = 0x44; foreach (int part in order) { int want = I32(24 + 4 * part); if (want > 1 << 26) return false; room += want + 255 & ~127; } var to = into.Room(room); Array.Clear(to, 0, 0x44); int n = 0x44; Span<int> start = stackalloc int[5]; Span<int> end = stackalloc int[5];
        for (int k = 0; k < 5; k++) { int part = order[k], first = U16(firsts + 2 * part), count = U16(counts + 2 * part); start[k] = n; if (table + 2 * (first + count) > size) return false; long where = body + U32(places + 4 * part); for (int i = 0; i < count; i++) { int packedSize = U16(table + 2 * (first + i)); n += Block(file, where, packedSize, to, n, room); where += packedSize; } end[k] = n; }
        void P(int at, int v) => BinaryPrimitives.WriteInt32LittleEndian(to.AsSpan(at), v); P(0, I32(20)); P(4, end[0] - start[0]); P(8, end[1] - start[1]); head.AsSpan(rest, 4).CopyTo(to.AsSpan(12)); P(16, end[2] > start[2] ? start[2] : 0); P(28, end[4] > start[4] ? start[4] : 0); P(40, end[2] - start[2]); P(52, end[4] - start[4]); to[64] = 1; into.Cut(n); return true;
    }
    /// <summary>One block: 16 bytes of head, then the bytes, packed or as they are. Gives back how many came out.</summary>
    int Block(SafeFileHandle file, long at, int size, byte[] to, int into, int most)
    {
        if (size < 16) throw new InvalidDataException(); if (packed.Length < size) packed = new byte[size * 2]; if (RandomAccess.Read(file, packed.AsSpan(0, size), at) < 16) throw new EndOfStreamException(); int head = BinaryPrimitives.ReadInt32LittleEndian(packed), small = BinaryPrimitives.ReadInt32LittleEndian(packed.AsSpan(8)), full = BinaryPrimitives.ReadInt32LittleEndian(packed.AsSpan(12)); if (head != 16 || full < 0 || into + (long)full > most) throw new InvalidDataException();
        if (small == 32000) { if (16 + full > size) throw new InvalidDataException(); packed.AsSpan(16, full).CopyTo(to.AsSpan(into)); return full; } if (small < 0 || 16 + small > size) throw new InvalidDataException();
        feed.Take(packed, 16, small); using var deflate = new DeflateStream(feed, CompressionMode.Decompress, true); int n = 0; while (n < full) { int got = deflate.Read(to, into + n, full - n); if (got == 0) throw new EndOfStreamException(); n += got; } return full;
    }
    /// <summary>A piece of an array as a stream, used again for every block.</summary>
    sealed class Feed : Stream
    {
        byte[] from = []; int at, end; public void Take(byte[] b, int start, int n) { from = b; at = start; end = start + n; }
        public override int Read(Span<byte> to) { int n = Math.Min(to.Length, end - at); from.AsSpan(at, n).CopyTo(to); at += n; return n; } public override int Read(byte[] to, int o, int n) => Read(to.AsSpan(o, n));
        public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false; public override long Length => end; public override long Position { get => at; set => throw new NotSupportedException(); } public override void Flush() { } public override long Seek(long o, SeekOrigin w) => throw new NotSupportedException(); public override void SetLength(long v) => throw new NotSupportedException(); public override void Write(byte[] b, int o, int n) => throw new NotSupportedException();
    }
}
