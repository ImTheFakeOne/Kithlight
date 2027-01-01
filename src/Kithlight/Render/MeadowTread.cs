using System.Numerics;
namespace Kithlight.Render;

/// <summary>Who walks where: a small map round the eye, a dot every .4 yalms. Grass is pushed aside by everybody who stands in it, and stands up again slowly once they have gone. Any number of walkers cost the card the same.</summary>
sealed class MeadowTread
{
    const int Side = MeadowShaders.PressSide; const float Cell = MeadowShaders.PressCell, Lasts = 3.2f; readonly Vector4[] now = new Vector4[Side * Side], put = new Vector4[Side * Side]; /// <summary>For the card: push along x and z as signed bytes, how flat it lies, 0.</summary>
    public readonly uint[] Map = new uint[Side * Side]; int ox = int.MinValue, oz; float clock = float.NaN; bool any; readonly bool[] live = new bool[Side], drawn = new bool[Side]; /* rows with something in them, now and the last time */ readonly List<Vector4> steps = new(256);
    /// <summary>Set when the map is different from the last time.</summary>
    public bool Changed { get; private set; }
    public void Step(Vector3 at, float r) { if (float.IsFinite(at.X + at.Y + at.Z + r) && r > 0 && steps.Count < 1024) steps.Add(new(at, MathF.Min(r, 4))); }
    /// <summary>Moves the map to where the eye is and a moment on. X and Y: what to add to a place relative to the eye, counted in dots. W: 1 when anything is trodden down.</summary>
    public Vector4 Turn(Vector3 eye, float time)
    {
        int nx = (int)MathF.Floor(eye.X / Cell) - Side / 2, nz = (int)MathF.Floor(eye.Z / Cell) - Side / 2; float dt = time - clock; if (!(dt >= 0 && dt < .5f)) dt = dt < 0 && dt > -3600.5f || dt >= .5f ? .1f : 0; clock = time; Changed = any || steps.Count > 0;
        if (nx != ox || nz != oz) { if (any) { Array.Clear(put); int dx = nx - ox, dz = nz - oz; if (ox != int.MinValue && Math.Abs(dx) < Side && Math.Abs(dz) < Side) for (int z = Math.Max(0, -dz); z < Math.Min(Side, Side - dz); z++) { int x0 = Math.Max(0, -dx), x1 = Math.Min(Side, Side - dx); now.AsSpan((z + dz) * Side + x0 + dx, x1 - x0).CopyTo(put.AsSpan(z * Side + x0)); } put.CopyTo(now, 0); Array.Fill(live, true); Array.Fill(drawn, true); } ox = nx; oz = nz; }
        if (any) { float keep = MathF.Exp(-dt * 2.2f / Lasts * 1.6f); any = false; for (int z = 0; z < Side; z++) { if (!live[z]) continue; bool some = false; var row = now.AsSpan(z * Side, Side); foreach (ref var q in row) { if (q.W <= 0) continue; float w = q.W * keep - dt * .05f; if (w < .004f) { q = default; continue; } q *= w / q.W; some = true; } live[z] = some; any |= some; } }
        foreach (var s in steps)
        {
            float px = s.X / Cell - ox, pz = s.Z / Cell - oz, r = s.W + .28f, n = r / Cell; int x0 = Math.Max(0, (int)(px - n)), x1 = Math.Min(Side - 1, (int)(px + n) + 1), z0 = Math.Max(0, (int)(pz - n)), z1 = Math.Min(Side - 1, (int)(pz + n) + 1); for (int z = z0; z <= z1; z++) { live[z] = true; for (int x = x0; x <= x1; x++) { float dx = (x - px) * Cell, dz = (z - pz) * Cell, d = MathF.Sqrt(dx * dx + dz * dz), p = 1 - d / r; if (p <= 0) continue; p = MathF.Min(1, p * 2); p = p * p * (3 - 2 * p); ref var q = ref now[z * Side + x]; if (p < q.W) continue; float k = MathF.Min(1, d / .2f) * p / MathF.Max(d, .02f); q = Vector4.Lerp(q, new(dx * k, dz * k, p, p), .75f); any = true; } }
        }
        steps.Clear(); if (Changed) for (int z = 0; z < Side; z++) { if (!live[z] && !drawn[z]) continue; drawn[z] = live[z]; for (int i = z * Side; i < (z + 1) * Side; i++) { ref var q = ref now[i]; Map[i] = q.W <= 0 ? 0 : (byte)(sbyte)(Math.Clamp(q.X, -1, 1) * 127) | (uint)(byte)(sbyte)(Math.Clamp(q.Y, -1, 1) * 127) << 8 | (uint)(Math.Clamp(q.Z, 0, 1) * 255) << 16; } }
        return new((float)(eye.X / (double)Cell - ox), (float)(eye.Z / (double)Cell - oz), 0, any || Changed ? 1 : 0);
    }
}
