using System.Buffers.Binary;
namespace Kithlight.Core;

/// <summary>Where the map reads the player's own FFXIV files. Called on a worker thread only.</summary>
public interface IGameFiles
{
    /// <summary>The folder everything of a zone lies in, such as "bg/ffxiv/abc/fld/a1b2", without a stroke at the end. Null: no such zone.</summary>
    string? Zone(uint territory);
    /// <summary>A file's contents as FFXIV itself would see them, or null if there is none or it can't be read.</summary>
    byte[]? File(string path);
    /// <summary>The same, read into memory that is used again for every file: what was in it before is gone. Of a model only the finest level has to be there. False: no such file, and then it is empty.</summary>
    bool File(string path, GameBytes into) { var b = File(path); into.Set(b); return b is not null; }
    /// <summary>A texture of which only the head and the first level of at most 8 by 8 points have to be there.</summary>
    bool Small(string path, GameBytes into) => File(path, into);
}

/// <summary>A file of unknown worth. Every look at it is checked: what lies outside reads as 0, and Bad says that it happened. Nothing here throws.</summary>
public sealed class GameBytes(byte[]? data = null)
{
    byte[] d = data ?? [], own = []; int length = data?.Length ?? 0; readonly HashSet<string> names = new(StringComparer.Ordinal);
    public bool Bad { get; private set; }
    public int Length => length;
    /// <summary>Looks at this array from now on. It is only read, never written.</summary>
    public void Set(byte[]? data) { d = data ?? []; length = d.Length; Bad = false; }
    /// <summary>Its own memory with room for so many bytes, for whoever reads a file to fill from the start. It keeps its size, so that after the first few files nothing is allocated any more.</summary>
    public byte[] Room(int n) { if (own.Length < n) own = GC.AllocateUninitializedArray<byte>(Math.Max(1 << 20, (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)n))); d = own; length = n; Bad = false; return own; }
    /// <summary>It turned out shorter than the room that was made.</summary>
    public void Cut(int n) => length = Math.Min(length, n);
    /// <summary>What is in it, as it is.</summary>
    public ReadOnlySpan<byte> All => d.AsSpan(0, length);
    /// <summary>True when n bytes from here are really there. Longs, so that huge numbers out of a damaged file can't wrap round.</summary>
    public bool Has(long at, long n) => at >= 0 && n >= 0 && at <= length && n <= length - at;
    ReadOnlySpan<byte> At(long at, int n) { if (Has(at, n)) return d.AsSpan((int)at, n); Bad = true; return Zero.AsSpan(0, n); }
    static readonly byte[] Zero = new byte[16];
    public byte U8(long at) => At(at, 1)[0];
    public ushort U16(long at) => BinaryPrimitives.ReadUInt16LittleEndian(At(at, 2));
    public short I16(long at) => BinaryPrimitives.ReadInt16LittleEndian(At(at, 2));
    public uint U32(long at) => BinaryPrimitives.ReadUInt32LittleEndian(At(at, 4));
    /// <summary>A number that is no number is 0 and marks the file bad.</summary>
    public float F32(long at) { float f = BinaryPrimitives.ReadSingleLittleEndian(At(at, 4)); if (float.IsFinite(f)) return f; Bad = true; return 0; }
    public float F16(long at) { float f = (float)BinaryPrimitives.ReadHalfLittleEndian(At(at, 2)); if (float.IsFinite(f)) return f; Bad = true; return 0; }
    public bool Is(long at, string magic) { for (int i = 0; i < magic.Length; i++) if (U8(at + i) != magic[i]) return false; return true; }
    /// <summary>A text that ends with a 0, at the latest before end.</summary>
    public string Text(long at, long end)
    {
        end = Math.Min(end, length); if (at < 0 || at >= end) return ""; int n = 0; while (at + n < end && n < 300 && d[at + n] != 0) n++;
        Span<char> s = stackalloc char[300]; s = s[..n]; for (int i = 0; i < n; i++) { byte b = d[(int)at + i]; s[i] = b is > 31 and < 127 ? (char)b : '?'; }
        // The same few names come up again and again: each is only made once.
        var known = names.GetAlternateLookup<ReadOnlySpan<char>>(); if (known.TryGetValue(s, out var had)) return had; var made = new string(s); if (names.Count > 20000) names.Clear(); names.Add(made); return made;
    }
}
