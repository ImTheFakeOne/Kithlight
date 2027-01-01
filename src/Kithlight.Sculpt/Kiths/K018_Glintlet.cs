using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>A loose thought of the sun, shut up in a husk of gilded bronze it hasn't quite outgrown.</summary>
public static class Glintlet
{
    [Kith(18)] public static void Make(Sculpt s)
    {
        var c = V(0, 14.2f, 0); var r = V(7.3f, 7.1f, 7.1f); s.Hover = 2; var b = new SunParts(s, c, r, 1); b.Core(); b.Face(V(0, 13.2f, 2.9f), V(5.3f, 3.7f, 4.25f));
        b.Husk("hood", 0, 36, .03f, .47f, 0, .045f, SunParts.Gilt, 0); foreach (var (i, a) in new[] { (1, 72f), (2, 144f), (3, 216f), (4, 288f) }) b.Husk("leaf" + i, a + (a < 180 ? -2 : 2), 32.5f, .03f, .72f, 0, i % 2 * .03f, SunParts.Gilt, i); b.Husk("chin", 0, 46, .64f, .96f, 0, .01f, SunParts.Bronze, 5); foreach (var (i, a) in new[] { (1, 72f), (2, 144f), (3, 216f), (4, 288f) }) b.Husk("low" + i, a + 10, 33, .60f, .96f, 0, -.05f, SunParts.Bronze, i + 5);
        s.Use("pit"); s.Eye(V(2.25f, 13.7f, 6.45f), 1.02f, V(.32f, .03f, .95f), 0xFFC060, Pupil.None, 1, upper: 26, lower: 25, tilt: 5, joint: "head", glow: .6f, pit: 0x150C0E);
        b.Ring("ring", 11.6f, 20, 17, 4, 1.02f, .55f, .5f);
        s.Joint("flame", "head", 0, 20.6f, -.6f, Anim.Feeler, 1); b.Flame(V(0, 20, 1.5f), V(-.1f, 23.6f, .8f), V(-.2f, 26, -1.4f), 1.05f, "flame"); b.Flame(V(.1f, 20.2f, -.5f), V(.1f, 25, -1.2f), V(-.2f, 29, -4), 1.25f, "flame"); b.Flame(V(0, 20, -2.4f), V(0, 23.4f, -3.3f), V(.2f, 26, -6.4f), 1.05f, "flame"); b.Flame(V(0, 19.4f, -3.8f), V(.1f, 21.9f, -5), V(0, 23.4f, -8), .8f, "flame"); b.Burn(20.5f, 28);
        b.Thread(0, [V(1.1f, 8, 2.4f), V(1.3f, 4.6f, 3.5f), V(2.5f, 2.3f, 3.2f), V(1.2f, .5f, 2.4f)], .48f); b.Thread(1, [V(2.8f, 8.1f, 0), V(4.5f, 5.3f, -.2f), V(4.2f, 2.9f, -.8f), V(5, .9f, -1.1f)], .44f); b.Thread(2, [V(1.2f, 8, -2.4f), V(2.3f, 4.6f, -3.6f), V(1.3f, 2, -4.3f), V(2.8f, .5f, -4.5f)], .46f); b.Thread(3, [V(-1.7f, 7.9f, -1.6f), V(-2.6f, 5.2f, -2.8f), V(-3, 3, -3.3f), V(-2, 1.2f, -3.3f)], .42f); b.Thread(4, [V(-1.7f, 7.9f, 1.5f), V(-3.3f, 4.6f, 2.1f), V(-2, 2.2f, 1.7f), V(-3.5f, .5f, 1)], .46f);
    }
}
