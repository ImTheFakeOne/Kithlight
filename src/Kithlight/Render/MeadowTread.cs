using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
namespace Kithlight.Render;

/// <summary>Who stands and walks where: a small map round the eye, a dot every .4 yalms. Grass is pushed aside by everybody who stands in it, and stands up again slowly once they have gone. Round small kith it is low as well, in a shallow bowl: their feet may hide in it, their faces not. Any number of them cost the card the same.</summary>
sealed class MeadowTread
{
    static readonly float[] Count = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15]; const int Side = MeadowShaders.PressSide, All = Side * Side; const float Cell = MeadowShaders.PressCell, Lasts = .90f, Side1 = .27f;
    /// <summary>Four maps: push along x and z, how flat it lies, how much is missing of Top in height.</summary>
    float[] push = new float[All], side = new float[All], flat = new float[All], low = new float[All], spare = new float[All]; readonly float[] wanted = new float[All];
    /// <summary>For the card: push along x and z as signed bytes, how flat, how low.</summary>
    public readonly uint[] Map = new uint[All]; int ox = int.MinValue, oz; float clock = float.NaN; bool any, bowls; readonly List<Vector4> steps = new(256); readonly List<Vector4> small = new(256);
    /// <summary>Grass is never higher than this, so a bowl starts here.</summary>
    public const float Top = 1.6f;
    /// <summary>Set when the map is different from the last time.</summary>
    public bool Changed { get; private set; }
    public void Step(Vector3 at, float r) { if (float.IsFinite(at.X + at.Y + at.Z + r) && r > 0 && steps.Count < 1024) steps.Add(new(at, MathF.Min(r, 4))); }
    /// <summary>A kith so and so tall. The smaller it is, the lower the grass round it: a quarter of its height close by, and higher with every yalm. Towards the eye it rises no steeper than one looks down there, so that the kith shows over the grass in front of it.</summary>
    public void Small(Vector3 at, float tall) { if (float.IsFinite(at.X + at.Z + tall) && tall is > .05f and < 2.4f && small.Count < 1024) small.Add(new(at, tall)); }

    void Move(ref float[] map, int dx, int dz) { Array.Clear(spare); if (Math.Abs(dx) < Side && Math.Abs(dz) < Side) for (int z = Math.Max(0, -dz); z < Math.Min(Side, Side - dz); z++) { int x0 = Math.Max(0, -dx), x1 = Math.Min(Side, Side - dx); map.AsSpan((z + dz) * Side + x0 + dx, x1 - x0).CopyTo(spare.AsSpan(z * Side + x0)); } (map, spare) = (spare, map); }
    /// <summary>Moves the map to where the eye is and a moment on. X and Y: what to add to a place relative to the eye, counted in dots. W: 1 when anything is there.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public Vector4 Turn(Vector3 eye, float time)
    {
        int nx = (int)MathF.Floor(eye.X / Cell) - Side / 2, nz = (int)MathF.Floor(eye.Z / Cell) - Side / 2; float dt = time - clock; if (!(dt >= 0 && dt < .5f)) dt = dt < 0 && dt > -3600.5f || dt >= .5f ? .1f : 0; clock = time; Changed = any || steps.Count + small.Count > 0;
        if (nx != ox || nz != oz) { if (any) { int dx = ox == int.MinValue ? Side : nx - ox, dz = nz - oz; Move(ref push, dx, dz); Move(ref side, dx, dz); Move(ref flat, dx, dz); Move(ref low, dx, dz); } ox = nx; oz = nz; }
        if (!Changed) return default; if (bowls || small.Count > 0) Array.Clear(wanted); bowls = small.Count > 0;
        foreach (var s in small)
        {
            float px = s.X / Cell - ox, pz = s.Z / Cell - oz, tall = s.W, body = .25f + .45f * tall, floor = MathF.Max(.06f, .25f * tall), ex = eye.X - s.X, ez = eye.Z - s.Z, away = MathF.Max(.5f, MathF.Sqrt(ex * ex + ez * ez)), look = Math.Clamp((eye.Y - s.Y - tall * .4f) / away * .62f, .11f, Side1), deep = Top - .2f - floor, reach = MathF.Min(4.6f, body + deep / Side1), lane = MathF.Min(MathF.Min(8, away), body + deep / look); if (reach <= body) continue; ex /= away; ez /= away;
            float ax = px + ex * lane / Cell, az = pz + ez * lane / Cell, n = reach / Cell, m = (body + 1) / Cell; int x0 = Math.Max(0, (int)MathF.Min(px - n, ax - m)), x1 = Math.Min(Side - 1, (int)MathF.Max(px + n, ax + m) + 1), z0 = Math.Max(0, (int)MathF.Min(pz - n, az - m)), z1 = Math.Min(Side - 1, (int)MathF.Max(pz + n, az + m) + 1);
            int wide = Vector<float>.Count; var zero = Vector<float>.Zero; for (int z = z0; z <= z1; z++)
            {   // Eight dots at a time: a bowl round it, and a lane that opens towards the eye.
                float dz = (z - pz) * Cell; var vz = new Vector<float>(dz); var row = wanted.AsSpan(z * Side, Side); for (int i = x0; i <= x1; i += wide)
                {
                    int x = Math.Min(i, Side - wide); var dx = (new Vector<float>(Count) + new Vector<float>(x - px)) * Cell; var d = Vector.SquareRoot(dx * dx + vz * vz); var on = dx * ex + vz * ez; var off = Vector.Abs(dx * ez - vz * ex);
                    var w = (new Vector<float>(Top - floor) - Vector.Max(zero, d - new Vector<float>(body)) * Side1) * (1 / Top) * Vector.Min(Vector<float>.One, Vector.Max(zero, (new Vector<float>(reach) - d) * 2)); var w2 = (new Vector<float>(Top - floor) - Vector.Max(zero, on - new Vector<float>(body)) * look - Vector.Max(zero, off - new Vector<float>(body)) * .9f) * (1 / Top) * Vector.Min(Vector<float>.One, Vector.Max(zero, (new Vector<float>(lane) - on) * .7f));
                    w = Vector.Max(w, Vector.ConditionalSelect(Vector.GreaterThan(on, zero), w2, zero)); var q = row.Slice(x, wide); Vector.Max(w, new Vector<float>(q)).CopyTo(q);
                }
            }
        }
        {   // Everything fades at once, eight dots at a time; the bowls go to where they are wanted, quickly but not in a jump.
            var keep = new Vector<float>(MathF.Exp(-dt * Lasts)); var go = new Vector<float>(1 - MathF.Exp(-dt * 7)); var least = new Vector<float>(.012f); var on = Vector<float>.Zero; int n = Vector<float>.Count; var p = MemoryMarshal.Cast<float, Vector<float>>(push.AsSpan()); var s = MemoryMarshal.Cast<float, Vector<float>>(side.AsSpan()); var f = MemoryMarshal.Cast<float, Vector<float>>(flat.AsSpan()); var l = MemoryMarshal.Cast<float, Vector<float>>(low.AsSpan()); var w = MemoryMarshal.Cast<float, Vector<float>>(wanted.AsSpan());
            for (int i = 0; i < p.Length; i++) { var a = f[i] * keep; var stays = Vector.GreaterThan(a, least); var z = Vector<float>.Zero; f[i] = Vector.ConditionalSelect(stays, a, z); p[i] = Vector.ConditionalSelect(stays, p[i] * keep, z); s[i] = Vector.ConditionalSelect(stays, s[i] * keep, z); var b = l[i] + (w[i] - l[i]) * go; l[i] = Vector.ConditionalSelect(Vector.GreaterThan(b, least), b, z); on = Vector.Max(on, Vector.Max(f[i], l[i])); } any = Vector.GreaterThanAny(on, Vector<float>.Zero);
        }
        foreach (var s in steps)
        {
            float px = s.X / Cell - ox, pz = s.Z / Cell - oz, r = s.W + .42f, n = r / Cell; int x0 = Math.Max(0, (int)(px - n)), x1 = Math.Min(Side - 1, (int)(px + n) + 1), z0 = Math.Max(0, (int)(pz - n)), z1 = Math.Min(Side - 1, (int)(pz + n) + 1); for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { float dx = (x - px) * Cell, dz = (z - pz) * Cell, d = MathF.Sqrt(dx * dx + dz * dz), p = 1 - d / r; if (p <= 0) continue; p = MathF.Min(1, p * 2); p = p * p * (3 - 2 * p); int i = z * Side + x; if (p < flat[i]) continue; float k = MathF.Min(1, d / .2f) * p / MathF.Max(d, .02f); push[i] += (dx * k - push[i]) * .75f; side[i] += (dz * k - side[i]) * .75f; flat[i] += (p - flat[i]) * .75f; any = true; }
        }
        steps.Clear(); small.Clear();
        {
            var p = MemoryMarshal.Cast<float, Vector<float>>(push.AsSpan()); var s = MemoryMarshal.Cast<float, Vector<float>>(side.AsSpan()); var f = MemoryMarshal.Cast<float, Vector<float>>(flat.AsSpan()); var l = MemoryMarshal.Cast<float, Vector<float>>(low.AsSpan()); var o = MemoryMarshal.Cast<uint, Vector<int>>(Map.AsSpan()); var half = new Vector<float>(127); var full = new Vector<float>(255); var mask = new Vector<int>(255); var one = Vector<float>.One;
            for (int i = 0; i < o.Length; i++) o[i] = Vector.ConvertToInt32(Vector.Max(-one, Vector.Min(one, p[i])) * half) & mask | (Vector.ConvertToInt32(Vector.Max(-one, Vector.Min(one, s[i])) * half) & mask) << 8 | Vector.ConvertToInt32(Vector.Min(one, f[i]) * full) << 16 | Vector.ConvertToInt32(Vector.Min(one, l[i]) * full) << 24;
        }
        return new((float)(eye.X / (double)Cell - ox), (float)(eye.Z / (double)Cell - oz), 0, 1);
    }
}
