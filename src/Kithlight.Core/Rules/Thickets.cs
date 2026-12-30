namespace Kithlight.Core;

public enum ThicketKind { LanternGrass, Reeds, GlowFern, EmberBrush, FrostBloom, CrystalScrub, MistBells, SeaHolly }
/// <summary>One patch of strange growth. Always in the same place, for everybody. An uneven round: Edge(angle) gives how far out it reaches.</summary>
public sealed record Thicket(string Id, uint Territory, float X, float Z, float Radius, ThicketKind Kind, uint Seed)
{
    /// <summary>How far the growth reaches in this direction, between 0.7 and 1 times Radius.</summary>
    public float Edge(float angle) { float a = Seed % 628 / 100f, b = Seed / 628 % 628 / 100f; return Radius * (.85f + .09f * MathF.Sin(angle * 3 + a) + .06f * MathF.Sin(angle * 5 + b)); }
    public bool Holds(float x, float z) { float dx = x - X, dz = z - Z, d = dx * dx + dz * dz; return d < Radius * Radius && MathF.Sqrt(d) < Edge(MathF.Atan2(dz, dx)); }
}
