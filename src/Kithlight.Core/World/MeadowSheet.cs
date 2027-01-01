using System.Numerics; using System.Runtime.CompilerServices;
namespace Kithlight.Core;

/// <summary>A layer of ground under one point of a sheet. Held: how much of the plants near by stand on it.</summary>
struct Floor { public GroundSpot Spot; public float Held; public int Next; }

/// <summary>
/// What is known of a piece of land while squares are made from it: one value for every whole yalm, with Margin more on each side than is asked for, because that is how far anything reaches that a point depends on.
/// A MeadowTile and a MeadowBroad are made on sheets of different width by the same steps, so they agree where they meet. What is summed over an area is summed in whole numbers: two sheets that overlap get the same to the last bit.
/// </summary>
sealed class MeadowSheet
{
    public const int Margin = 26; public readonly int Inner, Wide, All, Gap, Beyond, Done;
    /// <summary>Inner: points across that are asked for. Gap: yalms from one point of the finished square to the next. Beyond: how far outside Inner the finished cover is needed.</summary>
    public MeadowSheet(int inner, int gap, int beyond)
    {
        Inner = inner; Gap = gap; Beyond = beyond; Wide = inner + 2 * Margin; All = Wide * Wide; Done = inner + 2 * beyond; First = new int[All]; Y = new float[All]; Up = new float[All]; Thick = new float[All]; Mix = new float[All]; Fit = new float[All]; Tended = new float[All]; Sand = new float[All]; Snow = new float[All]; Earth = new float[All]; Hard = new float[All]; Cover = new float[All]; Blur = new float[All]; Weight = new float[All]; Roots = new int[All]; Coat = new int[All]; Counts = new byte[All]; Steps = new byte[All]; Wet = new byte[All]; Tint = new Vector3[All]; Floors = new(All + All / 2);
        A = new int[All]; B = new int[All]; C = new int[All]; D = new int[All]; E = new int[All]; G = new int[All]; H = new int[All]; rows = new int[All]; column = new int[Wide]; Free = new float[Done * Done]; Land = new float[Done * Done]; int net = MeadowThings.Net(Done); Net = new float[net * net]; Under = new byte[net * net];
    }
    public readonly int[] First, Roots, Coat, A, B, C, D, E, G, H; public readonly float[] Y, Up, Thick, Mix, Fit, Tended, Sand, Snow, Earth, Hard, Cover, Blur, Weight, Free, Net, Land; public readonly byte[] Counts, Steps, Wet, Under; public readonly Vector3[] Tint; public readonly Heap<Floor> Floors; readonly int[] rows, column;
    /// <summary>World place of the first point, margin and all.</summary>
    public int X, Z;

    /// <summary>For each point the sum over a square, so many yalms to each side.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Box(int[] from, int[] into, int reach)
    {
        int w = Wide; for (int z = 0; z < w; z++) { var a = from.AsSpan(z * w, w); var r = rows.AsSpan(z * w, w); int sum = 0; for (int x = 0; x < reach; x++) sum += a[x]; for (int x = 0; x < w; x++) { if (x + reach < w) sum += a[x + reach]; if (x - reach > 0) sum -= a[x - reach - 1]; r[x] = sum; } }
        var c = column.AsSpan(); c.Clear(); for (int z = 0; z < reach; z++) Plus(c, rows.AsSpan(z * w, w)); for (int z = 0; z < w; z++) { if (z + reach < w) Plus(c, rows.AsSpan((z + reach) * w, w)); if (z - reach > 0) Minus(c, rows.AsSpan((z - reach - 1) * w, w)); c.CopyTo(into.AsSpan(z * w, w)); }
    }
    static void Plus(Span<int> a, ReadOnlySpan<int> b) { int i = 0, n = Vector<int>.Count; for (; i <= a.Length - n; i += n) (new Vector<int>(a[i..]) + new Vector<int>(b[i..])).CopyTo(a[i..]); for (; i < a.Length; i++) a[i] += b[i]; }
    static void Minus(Span<int> a, ReadOnlySpan<int> b) { int i = 0, n = Vector<int>.Count; for (; i <= a.Length - n; i += n) (new Vector<int>(a[i..]) - new Vector<int>(b[i..])).CopyTo(a[i..]); for (; i < a.Length; i++) a[i] -= b[i]; }
    /// <summary>Spreads every value a little over its neighbours, up to two yalms. Within two yalms of the sheet's edge it is left as it is.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Soften(float[] v, int times = 1)
    {
        int w = Wide; for (int n = 0; n < times; n++)
        {
            Array.Copy(v, Blur, All); for (int z = 0; z < w; z++) Blend(v, Blur, z * w + 2, w - 4, 1); for (int z = 2; z < w - 2; z++) Blend(Blur, v, z * w, w, w);
        }
        static void Blend(float[] a, float[] to, int at, int count, int s)
        {
            int i = at, end = at + count, n = Vector<float>.Count; var c6 = new Vector<float>(.375f); var c4 = new Vector<float>(.25f); var c1 = new Vector<float>(.0625f);
            for (; i <= end - n; i += n) (new Vector<float>(a, i) * c6 + (new Vector<float>(a, i - s) + new Vector<float>(a, i + s)) * c4 + (new Vector<float>(a, i - 2 * s) + new Vector<float>(a, i + 2 * s)) * c1).CopyTo(to, i); for (; i < end; i++) to[i] = a[i] * .375f + (a[i - s] + a[i + s]) * .25f + (a[i - 2 * s] + a[i + 2 * s]) * .0625f;
        }
    }
}
