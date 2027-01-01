using System.Numerics;
namespace Kithlight.Core;

/// <summary>Arrays to borrow and to give back. Whoever gives one back must have forgotten it. For one thread.</summary>
sealed class Shelf<T>
{
    readonly Stack<T[]>[] by = new Stack<T[]>[31];
    /// <summary>One with room for at least n. What is in it is left over from somebody else.</summary>
    public T[] Take(int n) { int b = BitOperations.Log2((uint)Math.Max(15, n - 1)) + 1; return by[b] is { Count: > 0 } s ? s.Pop() : GC.AllocateUninitializedArray<T>(1 << b); }
    public void Back(T[] a) { if (a.Length == 0) return; int b = BitOperations.Log2((uint)a.Length); (by[b] ??= new()).Push(a); }
}

/// <summary>A list whose array can be borrowed from, and which never gives its memory up. For places that would otherwise make large arrays all the time.</summary>
sealed class Heap<T>(int start)
{
    public T[] All = new T[start]; public int Count;
    public void Add(in T t) { if (Count == All.Length) Array.Resize(ref All, Count * 2); All[Count++] = t; }
    /// <summary>Room for n more at the end, as they come.</summary>
    public Span<T> More(int n) { if (Count + n > All.Length) Array.Resize(ref All, Math.Max(All.Length * 2, Count + n)); Count += n; return All.AsSpan(Count - n, n); }
    public Span<T> Span => All.AsSpan(0, Count); public ref T this[int i] => ref All[i]; public void Clear() => Count = 0;
}

/// <summary>
/// The large memory the map works with. It is made once and goes from one zone to the next, so that entering a zone leaves hardly any rubbish behind: collecting it would hold up FFXIV's own frames.
/// Belongs to one thread and to one MeadowLand at a time; a new land takes it over, and the old one must not be asked again.
/// </summary>
public sealed class MeadowDesk
{
    internal readonly GameBytes File = new(); internal readonly GroundShape Shape = new(); internal readonly SolidReader Solids = new(); internal readonly GrassBins Bins = new();
    internal readonly Shelf<int> Ints = new(); internal readonly Shelf<GroundSpot> Spots = new(); internal readonly Shelf<Vector3> Corners = new(); internal readonly Shelf<byte> Bytes = new(); internal readonly Shelf<GrassBin> Plants = new();
    internal readonly Heap<GroundSpot> Flat = new(24000); internal readonly Heap<Vector3> Water = new(256); internal readonly Heap<PlacedModels.Part> Parts = new(1024); internal readonly Heap<Thing> Things = new(1024); internal readonly Heap<(int Thing, int Next)> Links = new(4096); internal readonly List<int> Near = new();
    internal readonly Learning Learn = new(); MeadowSheet? fine, broad; internal MeadowSheet Fine => fine ??= new(MeadowTile.Side, 1, 0); internal MeadowSheet Broad => broad ??= new((MeadowBroad.Side - 1) * 4 + 1, 4, 2);
    internal MeadowLand? Owner;
}

/// <summary>What MeadowLand.Learn works on: one plate at every whole yalm.</summary>
sealed class Learning { public float[] Height = [], Level = []; public int[] Count = [], Chosen = []; public byte[] Steps = []; public void Size(int n) { if (Height.Length == n) return; Height = new float[n]; Level = new float[n]; Count = new int[n]; Chosen = new int[n]; Steps = new byte[n]; } }
