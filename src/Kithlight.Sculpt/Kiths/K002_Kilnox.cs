using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A rhinoceros beetle whose back is a kiln: burnt clay shell, fire in the seams, three chimneys and a branding iron for a horn. The example in docs/SCULPT.md.</summary>
public static class Kilnox
{
    [Kith(2)] public static void Make(Sculpt s)
    {
        // Units of the concept sculpt: 24 to a yalm there.
        var shell = new Coat(Stuff.Chitin, 0xA8431C, 0x54191A, Gloss: .2f); var dark = new Coat(Stuff.Chitin, 0x5E3230, 0x33191E, Gloss: -.25f); var pot = new Coat(Stuff.Clay, 0x9A5B42, 0x5C2F2A); var soot = new Coat(Stuff.Clay, 0x1D1014); var horn = new Coat(Stuff.Horn, 0xC4A06E, 0x7A5640, Gloss: .15f); var fire = new Coat(Stuff.Ember, 0xFF9A30, Glow: .95f); var core = new Coat(Stuff.Ember, 0xE8641C, Glow: .85f);

        // --- Joints ---
        s.Joint("chest", "root", 0, 14, 6, Anim.Chest).Joint("head", "chest", 0, 13.5f, 13, Anim.Skull).Joint("jawL", "head", 2.6f, 10.6f, 22.4f, Anim.Jaw, .35f, 0, V(0, 1, 0));
        s.Joint("caseL", "root", .8f, 23.5f, 1, Anim.Case, -.45f, 0, V(0, .35f, 1));
        foreach (var (n, hip, knee, foot) in Legs) s.Joint(n + "1L", n == "a" ? "chest" : "root", hip.X, hip.Y, hip.Z, Anim.Hip).Joint(n + "2L", n + "1L", knee.X, knee.Y, knee.Z, Anim.Knee).Joint(n + "3L", n + "2L", foot.X, foot.Y, foot.Z, Anim.Foot);

        // --- The body under the shell: dark, ringed, with fire showing between the rings ---
        s.Use("belly", melt: 1.5f); s.Loft([V(0, 11.2f, -19.5f), V(0, 11.2f, -11.5f), V(0, 12.2f, 1.5f), V(0, 14.1f, 9.9f)], [3.3f, 9.2f, 9.7f, 6.4f], [2.6f, 6.1f, 6.1f, 3.9f], dark).On("root"); s.Ball(V(0, 13.6f, 6.8f), V(8.4f, 5.6f, 6.4f), dark).On("chest");
        foreach (float z in new[] { -14.5f, -8.6f, -2.6f }) { s.Loft([V(0, 11.4f, z), V(0, 11.4f, z + 1.1f)], [10.6f, 10.6f], [7.4f, 7.4f], fire).Ends(.05f).Paint(.5f, 1, true); }
        s.Tint((ref Spot p) => { float side = MathF.Abs(p.P.X) / 9.5f; if (p.P.Y > 12.5f || side < .25f) { p.Glow *= .15f; p.C = Vector3.Lerp(p.C, Rgb(0x33191E), .8f); } });
        s.Use("core").Loft([V(0, 15, -19.2f), V(0, 15.6f, -12), V(0, 16.4f, -3.9f), V(0, 16.9f, 1.5f)], [3.4f, 9.3f, 10.2f, 8.2f], [2.9f, 7.8f, 9.1f, 7], core).On("root");

        // --- Wing covers of fired clay, in two rings. The gap down the middle and between the rings lets the kiln shine through ---
        foreach (var (name, z0, z1, w, h, grow) in new[] { ("rear", -21.2f, -9.4f, new[] { 1.9f, 6.9f, 9.3f, 10.3f, 11 }, new[] { 1.7f, 5.3f, 7.5f, 8.6f, 9.5f }, 0f), ("front", -9.5f, 1.8f, new[] { 11.5f, 11.8f, 11.3f, 10.5f, 9.3f }, new[] { 10, 10.3f, 9.8f, 8.9f, 7.7f }, .3f) })
        {
            s.Use(name, melt: .4f); s.Plate([V(.25f, 14.9f + grow, z0), V(.25f, 15.5f + grow, (z0 + z1) / 2), V(.25f, 16.2f + grow, z1)], w, h, shell, .522f, .87f, 1).On("caseL").Blend(0).Pair();
            s.Tint((ref Spot p) => { float u = (p.P.Z - z0) / (z1 - z0), edge = MathF.Min(u, 1 - u) * (z1 - z0), seam = MathF.Abs(p.P.X), low = Smooth(15, 9, p.P.Y); p.C = Vector3.Lerp(p.C, Rgb(0xD0763A), .38f * Smooth(14, 26, p.P.Y)); p.C *= 1 - .45f * (1 - Smooth(.1f, 1.5f, edge)); p.C = Vector3.Lerp(p.C, Rgb(0x54171A), low * .8f); float hot = (1 - Smooth(.35f, 1.3f, seam)) * Smooth(12, 16, p.P.Y); p.C = Vector3.Lerp(p.C, Rgb(0xE0641E), hot * .5f); float groove = MathF.Abs(MathF.IEEERemainder(MathF.Atan2(p.P.X, p.P.Y - 15) * 2.2f + .5f, 1)); p.C *= 1 - .22f * (1 - Smooth(.02f, .09f, groove)) * Smooth(2, 5, seam); Burn(ref p); });
        }
        // --- The shield over the chest ---
        s.Use("shield", melt: .5f).Plate([V(0, 15.7f, 0), V(0, 15.8f, 2.8f), V(0, 15.5f, 5.5f), V(0, 15, 8.1f), V(0, 14.2f, 10.8f), V(0, 13.1f, 13.7f)], [11.3f, 12.2f, 11.7f, 10.3f, 8.2f, 5.6f], [9.8f, 10.6f, 10.1f, 8.7f, 6.7f, 4.1f], shell, .13f, .87f, 1.1f).On("chest");
        s.Tint((ref Spot p) => { p.C = Vector3.Lerp(p.C, Rgb(0xD0763A), .40f * Smooth(15, 25, p.P.Y)); p.C *= 1 - .4f * (1 - Smooth(.1f, 1.4f, p.P.Z)); p.C *= 1 - .30f * (1 - Smooth(.08f, .5f, MathF.Abs(p.P.X))); p.C = Vector3.Lerp(p.C, Rgb(0x54171A), Smooth(15, 8, p.P.Y) * .8f); Burn(ref p); }); s.Relief(.35f, p => .25f * (1 - Smooth(.05f, .5f, MathF.Abs(p.X))) - .3f * (1 - Smooth(.3f, 1, MathF.Abs(p.Z - 1.1f))));

        // --- Chimneys: wide at the root, burnt black at the mouth, fire down inside ---
        s.Use("vents", melt: .5f, keep: 1.3f); foreach (var (z, y, r, h) in new[] { (-1.4f, 24.6f, 1.9f, 4f), (-8.6f, 24.5f, 2.5f, 5.6f), (-15.8f, 21, 1.8f, 3.6f) })
        {
            var d = Vector3.Normalize(V(0, 1, -.5f)); var b = V(0, y, z); var t = b + d * h; s.Loft([b - d * 1.6f, b + d * h * .25f, b + d * h * .7f, t], [r * 1.6f, r * 1.25f, r * .95f, r], null, pot, V(0, 0, 1)).Ends(.08f).Blend(0).On("root"); s.Loft([t - d * .7f, t + d * .15f], [r * 1.16f, r * 1.12f], null, pot, V(0, 0, 1)).Ends(.35f).Blend(.35f).On("root"); s.Loft([t - d * 1.3f, t - d * .1f, t + d * 1], [r * .55f, r * .8f, r * .9f], null, fire, V(0, 0, 1)).Carve(.25f);
            s.Ball(t, V(r * 1.5f, r * .75f, r * 1.5f), soot).Paint(1.1f, .92f); s.Loft([t - d * 1.5f, t - d * .75f], [r * .7f, r * .75f], null, fire, V(0, 0, 1)).Paint(.5f, 1).Glow(1);
        }

        // --- Head: a low wedge thrust out from under the shield, a heavy brow over a small burning eye ---
        s.Use("head", melt: .9f, fine: .2f, keep: 1.6f); s.Loft([V(0, 13.4f, 9.8f), V(0, 13.9f, 16.2f), V(0, 12.8f, 20.7f), V(0, 11.3f, 24)], [5.2f, 5.9f, 4.4f, 2.6f], [4.3f, 4.8f, 3.4f, 1.8f], shell, sq: 2.4f).On("head"); s.Loft([V(0, 10.7f, 17), V(0, 10.3f, 21.6f), V(0, 10.3f, 24.6f)], [4, 3.2f, 1.9f], [2, 1.7f, 1], dark).On("head").Blend(.3f);
        s.Ball(V(5.5f, 13.6f, 19.2f), V(1.9f, 1.7f, 2.6f), soot).Carve(.5f).Pair(); s.Loft([V(3.3f, 16.9f, 14.4f), V(5.9f, 16.3f, 18.3f), V(4.5f, 14.3f, 22.6f)], [1.1f, 1.45f, .6f], [.9f, 1.05f, .5f], shell).On("head").Blend(.5f).Light(.10f).Pair();
        s.Ball(V(0, 12.5f, 17), V(3, 2, 9), dark).Paint(1.5f, .5f); s.Tint((ref Spot p) => { p.C *= 1 - .3f * Smooth(.15f, 1, MathF.Abs(MathF.Sin(p.P.Z * 1.1f)) * (1 - Smooth(.4f, 2.6f, MathF.Abs(p.P.X)))) * Smooth(13, 15, p.P.Y); });
        s.Eye(V(4.35f, 13.55f, 19.1f), 1.35f, V(.86f, .10f, .5f), 0xFFC24A, Pupil.Slit, size: .80f, upper: 22, lower: 24, tilt: -14, joint: "head", glow: .75f, pit: 0x180C10);
        s.Use("jaws", melt: 0, fine: .2f); s.Alone(s.Loft([V(2.5f, 10.7f, 21.6f), V(5, 10.1f, 25.7f), V(4.2f, 9.9f, 29), V(1, 10.3f, 30.8f)], [1.5f, 1.65f, 1.15f, .12f], [1.1f, 1.15f, .85f, .12f], horn)).On("jawL").Tip(0xE9D3A2).Pair(); s.Alone(s.Loft([V(4.3f, 10, 27), V(3, 10, 28), V(2.3f, 10.1f, 28.4f)], [.8f, .5f, .08f], null, horn)).On("jawL").Pair();

        // --- The horn: an old branding iron, forked, with fire in the fork ---
        s.Use("horn", melt: .5f); s.Loft([V(0, 14, 16), V(0, 15.9f, 18.2f), V(0, 19.5f, 25.7f), V(0, 26, 30.8f), V(0, 32.4f, 30.8f)], [3.5f, 2.8f, 2, 1.55f, 1.6f], [3.5f, 3.1f, 2.25f, 1.7f, 1.4f], dark).On("head").Ends(.2f).Gloss(.05f); s.Relief(.3f, p => { float u = (p.Y - 15) / 18; return u is > .05f and < .8f ? .16f * Smooth(.55f, 1, MathF.Abs(MathF.IEEERemainder(u * 9 + p.Z * .05f, 1)) * 2) : 0; });
        s.Use("fork", melt: .4f); s.Loft([V(-.3f, 31.8f, 30.8f), V(3.1f, 33.8f, 31.1f), V(4.9f, 38.4f, 30.1f)], [1.7f, 1.25f, .1f], null, horn).On("head").Tip(0xEBD6A6).Pair(); s.Ball(V(0, 33.9f, 31.4f), V(1.05f, 1, .95f), fire).On("head").Blend(0);

        // --- Six legs ---
        foreach (var (n, hip, knee, foot) in Legs)
        {
            var o = Vector3.Normalize(V(foot.X - hip.X, 0, foot.Z - hip.Z)); var side = Vector3.Cross(o, Vector3.UnitY); var d = Vector3.Normalize(foot - knee); string a = n + "1L", b = n + "2L", c = n + "3L"; s.Use("leg" + n, melt: .7f);
            s.Loft([hip, (hip + knee) / 2 + V(0, .7f, 0), knee], [1.6f, 2.35f, 1.5f], [1.9f, 2.8f, 1.6f], dark).On(a).Pair(); s.Loft([knee, Vector3.Lerp(knee, foot, .4f) + o * .7f, foot], [1.4f, 1.75f, .8f], null, dark).On(b).Tip(0x7D5540, .5f).Pair(); s.Ball(foot, .95f, dark).On(b, c).Pair(); s.Loft([foot, V(foot.X + o.X * .4f, .75f, foot.Z + o.Z * .4f)], [.85f, .8f], null, dark).On(c).Colour(0x7D5540).Pair();
            s.Use("knee" + n, melt: .3f).Loft([Vector3.Lerp(hip, knee, .62f) + V(0, 1, 0), knee + V(0, .9f, 0) - o * .3f, knee + o * 1.5f + d * 1, knee + o * 1.25f + d * 4.2f], [1, 2, 1.7f, .2f], [.9f, 1.4f, 1, .18f], shell, V(0, 1, .01f)).On(a).Light(.04f).Pair();
            var t = V(foot.X + o.X * .3f, .75f, foot.Z + o.Z * .3f); foreach (float k in new[] { -1f, 1 }) s.Horn([t, t + o * 1.35f + side * k * .95f + V(0, .35f, 0), t + o * 2.4f + side * k * 1.0f - V(0, .7f, 0)], .68f, horn).On(c).Pair(); s.Horn([Vector3.Lerp(knee, foot, .55f) + o * .9f, Vector3.Lerp(knee, foot, .62f) + o * 2.1f], .5f, dark).On(b).Pair();
        }
    }
    /// <summary>Clay that has been through the fire unevenly: dark clouds, and glaze that ran.</summary>
    static void Burn(ref Spot p) { float n = Noise(p.P * .28f) * .65f + Noise(p.P * .75f) * .35f, run = Noise(new(p.P.X * .9f, p.P.Y * .16f, p.P.Z * .9f)); p.C = Vector3.Lerp(p.C, Rgb(0x4A1D1B), .55f * Smooth(.56f, .80f, n)); p.C *= .90f + .22f * run; }
    static readonly (string, Vector3, Vector3, Vector3)[] Legs = [("a", V(6, 10.7f, 7.5f), V(13.9f, 18.2f, 15), V(17.6f, 2.5f, 21.4f)), ("b", V(6, 10.7f, -1.9f), V(16.4f, 18.2f, -2.1f), V(22, 2.5f, -2.2f)), ("c", V(6, 10.7f, -7.7f), V(13.9f, 18.2f, -16.2f), V(17.6f, 2.5f, -23.4f))];
}
