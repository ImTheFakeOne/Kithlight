using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A cairn that got up. Somebody piled it at a crossing and it has been pointing the way ever since.</summary>
public static class Cobblet
{
    [Kith(12)] public static void Make(Sculpt s)
    {
        s.Joint("spine", "root", 0, 11.6f, .2f, Anim.Spine).Joint("chest", "spine", .3f, 14.6f, .6f, Anim.Chest).Joint("head", "chest", 0, 19, 1.6f, Anim.Skull).Joint("jaw", "head", 0, 20.2f, 1.6f, Anim.Jaw, .22f); s.Joint("arm1L", "chest", 7.4f, 17, 1, Anim.Arm, .6f).Joint("arm2L", "arm1L", 10.4f, 13.6f, 1.4f, Anim.Elbow, .6f).Joint("arm3L", "arm2L", 11.2f, 8.9f, 2, Anim.Hand); s.Joint("leg1L", "root", 3.9f, 7.6f, .2f, Anim.Hip).Joint("leg2L", "leg1L", 4.3f, 4.7f, 1.1f, Anim.Knee).Joint("leg3L", "leg2L", 4.4f, 2.1f, .5f, Anim.Foot);
        // Earth and roots hold the stones to one another.
        s.Use("earth", melt: 1); s.Loft([V(0, 7.5f, 0), V(.1f, 12, .3f), V(.2f, 17, .6f), V(0, 21.5f, 2.2f)], [4.6f, 4.9f, 4.8f, 3.2f], [3.8f, 4, 4, 3.2f], RockParts.Earth, V(0, 0, 1)).On("root", "spine", "chest", "head"); s.Loft([V(5, 16.8f, 1), V(8.6f, 16.2f, 1.2f), V(10.6f, 12.8f, 1.4f), V(11.1f, 7.5f, 2.2f)], [1.9f, 1.6f, 1.3f, 1.5f], null, RockParts.Earth, V(0, 0, 1)).On("chest", "arm1L", "arm2L", "arm3L").Pair(); s.Loft([V(3.4f, 8.6f, 0), V(4.1f, 5, .7f), V(4.4f, 2, .9f)], [2.2f, 1.8f, 1.9f], null, RockParts.Earth, V(0, 0, 1)).On("leg1L", "leg2L", "leg3L").Pair(); s.Relief(.7f, p => .9f * (Noise(p * V(1.3f, .5f, 1.3f)) - .5f));
        RockParts.Stone(s, "hips", V(-.1f, 9.3f, .1f), V(6.5f, 3.3f, 5.1f), V(3, 8, -5), 1, "root", 0x5F5650); RockParts.Stone(s, "trunk", V(.5f, 15.2f, .7f), V(7.1f, 3.6f, 5.4f), V(-4, -12, 6), 2, "chest", 0x7A7062);
        // Head: a heavy slab over a dark gap, with a chin that drops.
        RockParts.Stone(s, "head", V(-.1f, 23.2f, 2.7f), V(5.6f, 2.9f, 5.2f), V(5, 6, -3), 3, "head", 0x8C8170, 1, .7f, 6, .15f); s.Loft([V(-4.6f, 23.2f, 6.2f), V(-2, 22.8f, 7.9f), V(0, 23.2f, 8), V(2.2f, 22.9f, 7.8f), V(4.5f, 23.5f, 6)], [.8f, .95f, .8f, .95f, .8f], [.6f, .75f, .6f, .75f, .6f], new Coat(Stuff.Stone, 0x8C8170)).On("head").Blend(.5f); s.Loft([V(-5.2f, 21.3f, 5), V(-2.6f, 21.1f, 7.4f), V(0, 21, 8.2f), V(2.6f, 21.1f, 7.3f), V(5.2f, 21.4f, 4.8f)], [1.7f, 1.7f, 1.6f, 1.7f, 1.7f], [.95f, 1.1f, 1.1f, 1.1f, .95f], RockParts.Dark).Carve(.25f);
        foreach (float k in new[] { 1f }) s.Eye(V(2.45f, 21.35f, 6.5f), .98f, V(.30f, .02f, .95f), 0xF0A030, Pupil.Round, .74f, upper: 24, lower: 24, tilt: -8 * k, joint: "head", glow: .8f, pit: 0x120D10);
        RockParts.Stone(s, "chin", V(.1f, 19.5f, 3.6f), V(4.3f, 1.25f, 3.9f), V(-4, -4, 2), 4, "jaw", 0x6A6058, 1, .8f, 6, .15f); RockParts.Stone(s, "cap", V(.6f, 27.2f, 2.2f), V(2.9f, 1.7f, 2.6f), V(4, 20, -6), 5, "head", 0x6E645A, 1, .85f, 5);
        foreach (float k in new[] { 1f, -1 })
        {
            string a = k > 0 ? "L" : "R"; int n = k > 0 ? 10 : 30; float w = k > 0 ? 1 : 1.06f; RockParts.Stone(s, "sh" + a, V(8.4f * k, 16.4f, 1.1f), V(2.5f, 2.3f, 2.5f) * w, V(10, 20 * k, 15 * k), n, "arm1" + a, 0x6C6259); RockParts.Stone(s, "fo" + a, V(10.9f * k, 11.3f, 1.5f), V(1.9f, 2.6f, 2), V(-5, 30 * k, 8 * k), n + 1, "arm2" + a, 0x8A7F6E); RockParts.Stone(s, "fi" + a, V(11.1f * k, 5.7f, 2.6f), V(2.9f, 3.1f, 3.2f) * w, V(8, 35 * k, -6 * k), n + 2, "arm3" + a, k > 0 ? 0x6A6159u : 0x93887Au);
            foreach (var (dx, dz, r) in new[] { (-1.5f, 2.4f, .95f), (.3f, 3, 1.05f), (1.9f, 2.1f, .9f) }) RockParts.Stone(s, "kn" + a + dx, V((11.1f + dx) * k, 4.1f, 2.6f + dz), V(r, r * .9f, r), V(20, 30 * dx, 0), n + 4 + (int)(dx * 2), "arm3" + a, 0x7D7366, 1, .9f, 3);
            RockParts.Stone(s, "le" + a, V(4.2f * k, 4.5f, .5f), V(2.9f, 2.7f, 3), V(0, 15 * k, 5 * k), n + 8, "leg1" + a, 0x5A524D); RockParts.Stone(s, "ft" + a, V(4.5f * k, 1.7f, 1.3f), V(3, 1.7f, 3.3f), V(0, 8 * k, 0), n + 9, "leg3" + a, 0x6A6159); foreach (var (dx, r) in new[] { (-1.9f, .95f), (0f, 1.1f), (1.9f, .95f) }) RockParts.Stone(s, "to" + a + dx, V((4.5f + dx) * k, r * .9f, 4.5f - MathF.Abs(dx) * .25f), V(r, r * .9f, r * 1.1f), V(0, 20 * dx, 0), n + 12 + (int)dx, "leg3" + a, 0x8A7F6E, 1, .9f, 3);
        }
        RockParts.Cushion(s, "collar", V(0, 18.2f, -1.2f), V(7.3f, 1.5f, 5.3f), "chest", 46, 8, 2, 1, p => p.Z < 4 ? 1 : 0); RockParts.Cushion(s, "tuft", V(.5f, 28.7f, 2), V(3.1f, 1.15f, 2.8f), "head", 24, 9, 1.5f); RockParts.Daisy(s, "head", V(1.9f, 29.2f, 2.6f), V(3, 34, 3.1f), 1);
    }
}
