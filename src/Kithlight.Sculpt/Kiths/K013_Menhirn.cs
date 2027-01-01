using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A standing stone that no longer stands still. Three lines are cut into its chest, each with a mark before it, and they still burn: promises, kept.</summary>
public static class Menhirn
{
    [Kith(13)] public static void Make(Sculpt s)
    {
        s.Joint("spine1", "root", 0, 20.5f, -1.6f, Anim.Spine).Joint("spine2", "spine1", 0, 27, -.4f, Anim.Spine).Joint("chest", "spine2", 0, 34, 1.5f, Anim.Chest).Joint("neck1", "chest", 0, 46.5f, 7, Anim.Neck).Joint("head", "neck1", 0, 50, 10, Anim.Skull).Joint("jaw", "head", 0, 49.6f, 9.6f, Anim.Jaw, .2f);
        s.Joint("arm1L", "chest", 15.5f, 45.5f, 4.6f, Anim.Arm, .42f).Joint("arm2L", "arm1L", 21.8f, 30.4f, 4.4f, Anim.Elbow, .45f).Joint("arm3L", "arm2L", 22.4f, 10.5f, 6.2f, Anim.Hand); s.Joint("leg1L", "root", 6.2f, 16.5f, -1.6f, Anim.Hip).Joint("leg2L", "leg1L", 7.2f, 10, -.4f, Anim.Knee).Joint("leg3L", "leg2L", 8.4f, 5, -1.4f, Anim.Foot);
        const float z = 2; var up = V(0, 0, 1);
        s.Use("earth", melt: 2); s.Loft([V(0, 14, -2), V(0, 24, -.8f), V(0, 36, 1), V(0, 46, 3), V(0, 52, 9.5f)], [7, 8, 11, 6.6f, 4.6f], [6, 6.4f, 6.6f, 4.4f, 4], RockParts.Earth, up).On("root", "spine1", "spine2", "chest", "neck1", "head"); s.Loft([V(10, 44, 4), V(17, 44, 5), V(21.4f, 32, 4.6f), V(22.4f, 18, 5.6f), V(22.4f, 7, 7.4f)], [3.6f, 3.6f, 3, 3.2f, 3.4f], null, RockParts.Earth, up).On("chest", "arm1L", "arm2L", "arm3L").Pair(); s.Loft([V(5.4f, 17, -1.8f), V(6.8f, 11, -.8f), V(8.4f, 4, -1)], [4, 3.4f, 3.6f], null, RockParts.Earth, up).On("leg1L", "leg2L", "leg3L").Pair(); s.Relief(1.4f, p => 1.8f * (Noise(p * V(.7f, .25f, .7f)) - .5f));
        RockParts.Stone(s, "hips", V(.1f, 17.2f, -2.2f), V(9.2f, 5, 7.6f), V(4, 10, -4), 41, "root", 0x554D4A, z); RockParts.Stone(s, "waist", V(.1f, 24.9f, -.6f), V(10.6f, 4.6f, 7.9f), V(-4, -14, 5), 42, "spine1", 0x6A6159, z);
        RockParts.Stone(s, "trunk", V(0, 38, 2.6f), V(15.6f, 11.4f, 10), V(-9, 0, -2), 43, "chest", 0x7B7164, z, .85f, 7, .28f, 2.2f, p => .62f * (1 - Smooth(.25f, .62f, Rune(p))), (ref Spot p) => { float d = Rune(p.P); if (p.N.Z < .05f) return; float cut = 1 - Smooth(.22f, .50f, d); p.C = Vector3.Lerp(p.C, Rgb(0x2A1D18), .7f * (1 - Smooth(.45f, 1.1f, d))); p.C = Vector3.Lerp(p.C, Rgb(0xF0A840), cut); p.Glow = MathF.Max(p.Glow, cut * .9f); if (cut > .3f) p.Stuff = Stuff.Ember; });
        // Head, chin, eyes.
        var pale = new Coat(Stuff.Stone, 0x92866F); RockParts.Stone(s, "head", V(.2f, 55, 12.6f), V(8.1f, 4.6f, 7.4f), V(7, 4, 2), 44, "head", 0x92866F, z, .72f, 6, .24f, 1.3f); s.Loft([V(-7, 55.4f, 17), V(-3.4f, 54.3f, 20.2f), V(0, 53.9f, 20.9f), V(3.4f, 54.4f, 20.1f), V(7, 55.6f, 16.8f)], [1.5f, 1.8f, 1.5f, 1.8f, 1.5f], [1.1f, 1.4f, 1.2f, 1.4f, 1.1f], pale).On("head").Blend(.9f); s.Loft([V(-7.6f, 52.4f, 15), V(-3.8f, 51.9f, 19.3f), V(0, 51.6f, 20.9f), V(3.8f, 51.9f, 19.2f), V(7.6f, 52.5f, 14.8f)], [2.6f, 2.6f, 2.4f, 2.6f, 2.6f], [1.35f, 1.6f, 1.6f, 1.6f, 1.35f], RockParts.Dark).Carve(.4f);
        s.Eye(V(3.7f, 52.1f, 18), 1.35f, V(.30f, -.04f, .95f), 0xFFC04A, Pupil.Slit, .8f, upper: 17, lower: 20, tilt: -13, joint: "head", glow: .9f, pit: 0x100B0E);
        RockParts.Stone(s, "chin", V(.2f, 49.3f, 13.4f), V(6.5f, 2.1f, 5.8f), V(-3, 3, -2), 45, "jaw", 0x6E655B, z, .75f, 6, .24f); RockParts.Stone(s, "cap", V(.6f, 60.4f, 12.4f), V(4.4f, 2.4f, 4.6f), V(5, 24, -8), 46, "head", 0x675E55, z, .85f, 5);
        foreach (float k in new[] { 1f, -1 })
        {
            string a = k > 0 ? "L" : "R"; int n = k > 0 ? 50 : 80; float w = k > 0 ? .97f : 1.05f;
            RockParts.Stone(s, "sh" + a, V(18.4f * k, 45.4f, 5), V(6.7f, 6.5f, 6.4f) * w, V(12, 25 * k, 20 * k), n, "arm1" + a, 0x8E826E, z); RockParts.Stone(s, "up" + a, V(21.9f * k, 34.2f, 4.7f), V(4.5f, 4.8f, 4.9f) * w, V(-8, 40 * k, 10 * k), n + 1, "arm1" + a, 0x595150, z); RockParts.Stone(s, "fo" + a, V(22.7f * k, 21, 5.5f), V(5.5f, 7.6f, 5.6f) * w, V(4, 15 * k, -5 * k), n + 2, "arm2" + a, 0x7E7467, z); RockParts.Stone(s, "ha" + a, V(22.4f * k, 7.7f, 7.4f), V(6.6f, 4.6f, 6.8f), V(6, 10 * k, 4 * k), n + 3, "arm3" + a, 0x8E826E, z);
            foreach (var (x, d, r) in new[] { (18.6f, 13.2f, 2.1f), (22.8f, 14.2f, 2.35f), (26.8f, 12.4f, 2.1f) }) RockParts.Stone(s, "fi" + a + x, V(x * k, 3.4f, d), V(r, r * 1.35f, r * 1.25f), V(-14, (x - 22.5f) * 5 * k, 0), n + 5 + (int)x - 18, "arm3" + a, 0x6E655B, z, .85f, 4);
            RockParts.Stone(s, "th" + a, V(6.7f * k, 12.4f, -1.4f), V(4.9f, 5.4f, 4.9f), V(0, 20 * k, 6 * k), n + 16, "leg1" + a, 0x635A54, z); RockParts.Stone(s, "ft" + a, V(8.7f * k, 4.1f, -.6f), V(6, 3.9f, 7), V(0, 8 * k, 0), n + 17, "leg3" + a, 0x514A49, z); foreach (var (x, r) in new[] { (5f, 1.85f), (8.8f, 2.05f), (12.5f, 1.85f) }) RockParts.Stone(s, "to" + a + x, V(x * k, r * .92f, 6.6f - MathF.Abs(x - 8.8f) * .25f), V(r, r * .92f, r * 1.2f), V(0, (x - 8.8f) * 6 * k, 0), n + 18 + (int)x, "leg3" + a, 0x85796A, z, .9f, 3);
        }
        RockParts.Cushion(s, "collar", V(0, 47.6f, -.6f), V(14.2f, 3.4f, 8.6f), "chest", 50, 8, 5, z, p => p.Z < 6 ? 1 : 0); RockParts.Cushion(s, "mantle", V(0, 43, -4.4f), V(13.6f, 3.6f, 6), "chest", 46, 0, 6, z, p => p.Z < 0 ? 1 : 0); RockParts.Cushion(s, "tuft", V(.2f, 62.6f, 11.6f), V(4.7f, 1.7f, 4.6f), "head", 24, 9, 2.8f, 1.5f); RockParts.Daisy(s, "head", V(2.2f, 63.4f, 12.2f), V(3.4f, 69, 12.8f), 1.2f);
    }
    /// <summary>How far a place on the chest is from the nearest cut. Three lines, a tick before each.</summary>
    static float Rune(Vector3 p)
    {
        if (p.Z < 5 || p.Y is < 28 or > 48) return 9; float best = 9; var q = new Vector2(p.X, p.Y - .05f * p.X); void Cut(float ax, float ay, float bx, float by) { Vector2 a = new(ax, ay), d = new Vector2(bx, by) - a, v = q - a; best = MathF.Min(best, (v - d * Math.Clamp(Vector2.Dot(v, d) / d.LengthSquared(), 0, 1)).Length()); }
        for (int l = 0; l < 3; l++)
        {
            float y = 40.4f - l * 4.2f, x = -8.4f + l * .6f; Cut(x - .2f, y + .2f, x + .7f, y - 1); Cut(x + .7f, y - 1, x + 2.3f, y + 1.5f); x += 4.1f; int n = 5 - l; for (int i = 0; i < n; i++)
            {
                // Signs of our own, made of slants, darts and points; they spell nothing.
                int h = (l * 7 + i * 5 + 3) % 6; float w = h is 2 ? 1 : 1.5f, m = x + w / 2; if (h == 0) { Cut(m, y - 1.3f, m, y + 1.4f); Cut(x, y - .5f, x + w, y + .5f); } if (h == 1) { Cut(x, y - .2f, m, y + 1.3f); Cut(m, y + 1.3f, x + w, y - .2f); Cut(m, y - 1.2f, m, y - 1.1f); } if (h == 2) { Cut(x, y - 1.3f, x + .5f, y + 1.3f); Cut(x + w, y - 1.1f, x + w + .5f, y + 1.5f); } if (h == 3) { Cut(m, y + 1.4f, m, y - 1.3f); Cut(x, y - .2f, m, y - 1.3f); Cut(m, y - 1.3f, x + w, y - .2f); } if (h == 4) { Cut(x, y, m, y + 1.2f); Cut(m, y + 1.2f, x + w, y); Cut(x + w, y, m, y - 1.2f); Cut(m, y - 1.2f, x, y); } if (h == 5) { Cut(x, y + 1, x + w, y + 1.3f); Cut(x, y - .1f, x + w * .7f, y + .1f); Cut(x, y - 1.2f, x + w, y - 1); } x += w + 1.25f;
            }
        }
        return best;
    }
}
