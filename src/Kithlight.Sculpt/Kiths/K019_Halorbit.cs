using System.Numerics; using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

/// <summary>The thought, grown up and crowned. Its husk has opened into long leaves, and three rings keep the time of day, of year, and of something slower.</summary>
public static class Halorbit
{
    [Kith(19)] public static void Make(Sculpt s)
    {
        const float k = 1.35f; var c = V(0, 24, 0); var r = V(8.3f, 9.7f, 8.1f); s.Hover = 2; var b = new SunParts(s, c, r, k); b.Core(); b.Face(V(0, 21.6f, 2.9f), V(6.7f, 6.3f, 5.4f));
        // Long leaves above, ending in points; the two in front part over the face like a cowl. A cup of short ones below.
        foreach (var (i, a, h, to, lift) in new[] { (0, 44f, 27f, .66f, .05f), (1, 316, 27, .66f, .05f), (2, 97, 28, .86f, .02f), (3, 263, 28, .86f, .02f), (4, 150, 29, .88f, .05f), (5, 210, 29, .88f, .05f) }) b.Husk("leaf" + i, a, h, .03f, to, 1, lift, SunParts.Gilt, i, .5f); b.Husk("hood", 0, 24, .03f, .45f, 1, .085f, SunParts.Gilt, 6, .5f);
        foreach (var (i, a) in new[] { (0, 0f), (1, 60), (2, 120), (3, 180), (4, 240), (5, 300) }) b.Husk("cup" + i, a, 29, .66f, .97f, 0, -.03f - .02f * (i % 2), SunParts.Bronze, i + 7, .5f);
        s.Use("pit"); s.Eye(V(2.5f, 22.3f, 7.25f), 1.3f, V(.34f, .0f, .94f), 0xFFBE58, Pupil.None, 1, upper: 17, lower: 23, tilt: 15, joint: "head", glow: .7f, pit: 0x150C0E);
        b.Ring("ringa", 11.9f, 18, 22, 4, 1.25f, .6f, .55f, .55f); b.Ring("ringb", 14.9f, -40, 5, 3, 1.15f, 1.9f, -.35f, .5f); b.Ring("ringc", 17.2f, 82, 4, 2, 1.1f, 1.2f, .18f, .42f);
        s.Joint("flame", "head", 0, 32, -.4f, Anim.Feeler, 1); foreach (var (x, y, z, h, w, lean) in new[] { (0f, 31.4f, 2.2f, 6.6f, 1.25f, 0f), (0, 32, 0, 9.6f, 1.5f, 0), (0, 31.6f, -2.2f, 7.2f, 1.3f, 0), (0, 30.8f, -4.1f, 5, 1, 0), (2.4f, 31, 1.4f, 5, 1.1f, .22f), (2.4f, 31.3f, -.6f, 6.4f, 1.25f, .18f), (2.3f, 30.8f, -2.7f, 5, 1.1f, .22f), (-2.4f, 31, 1.4f, 5, 1.1f, -.22f), (-2.4f, 31.3f, -.6f, 6.2f, 1.25f, -.18f), (-2.3f, 30.8f, -2.7f, 5, 1.1f, -.22f) }) b.Flame(V(x, y - 1.4f, z), V(x + lean * h * .5f, y + h * .52f, z - h * .10f), V(x + lean * h * .8f, y + h, z - h * .48f), w, "flame"); b.Burn(31.5f, 41);
        int no = 0; foreach (var (x, z, l, bend) in new[] { (1.5f, 3f, 12.4f, .9f), (3.6f, .8f, 11f, -1.1f), (2.8f, -2.4f, 13.2f, 1.2f), (.2f, -3.4f, 11.6f, -.8f), (-2.4f, -2.6f, 13f, 1), (-3.6f, .5f, 10.6f, -1.2f), (-1.8f, 2.9f, 12.8f, 1.1f) }) b.Thread(no++, [V(x, 15.8f, z), V(x * 1.35f + bend * .6f, 15.8f - l * .38f, z * 1.25f + .4f), V(x * 1.2f - bend, 15.8f - l * .70f, z * 1.35f - .4f), V(x * 1.5f + bend * .5f, 15.8f - l, z * 1.3f + .6f)], .58f);
    }
}
