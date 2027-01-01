using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Snowpip
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(37)] public static void Make(Sculpt s)
    {
        var pipfur = new Coat(Stuff.ShortFur, 0xC2D3D7, 0x8297A9, Gloss: 0); // 1A2232 3E4E64 5F7388 8297A9 A4B8C4 C2D3D7 DCE7E4 EFF5EE FDFDF6
        var pippit = new Coat(Stuff.Skin, 0x20202E, 0x14141E, Gloss: 0); // 0C0C14 14141E 20202E 30303E
        var pipeye = new Coat(Stuff.Ember, 0xC18C4F, Gloss: 0, Glow: .9f); // 1A1418 5A3820 8E5B2C C18C4F F0CC88
        var drop = new Coat(Stuff.Skin, 0xCCDEDB, 0xB4CCCE, Gloss: 0); // 2A3C44 7898A0 97B3B8 B4CCCE CCDEDB E0ECE6 F0F6F2 FFFFFF
        var pipleaf = new Coat(Stuff.Leaf, 0x579267, 0x2F644D, Gloss: .14f); // 0E1C1C 1A3A34 234E41 2F644D 3F7A59 579267 74A878 94BE8B B4D4A0
        var pipshade = new Coat(Stuff.Skin, 0xB3BFC6, 0x7D8DA0, Gloss: 0); // 1C2234 46526A 617086 7D8DA0 99A8B5 B3BFC6 CBD4D3 DDE2DD ECEEE6
        var snow = new Coat(Stuff.Skin, 0xCFDCE3, 0xBCCDD8, Gloss: 0); // 3C4C62 8EA2B6 A5B8C8 BCCDD8 CFDCE3 DFE9EC EDF3F3 FBFDFA

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 5.8f, -8), V(0, 7.4f, -6), V(0, 8.1f, -2.4f), V(0, 7.4f, 1.8f), V(0, 7.6f, 4.4f)], [2, 5.4f, 6, 5, 3.6f], [2, 5, 5.6f, 4.6f, 3.8f], pipfur); // snowpip.py:30 snowpip, painted there
        s.Use("scut");
        s.Ball(V(0, 8.4f, -8.6f), V(2.3f, 2.2f, 1.9f), pipfur).Light(.08f); // snowpip.py:30 snowpip
        s.Use("head");
        s.Loft([V(0, 12.16f, 1.67f), V(0, 13.05f, 3.56f), V(0, 13.48f, 6.17f), V(0, 13.14f, 8.87f), V(0, 12.46f, 10.61f), V(0, 12.34f, 11.4f)], [2.6f, 4.4f, 4.7f, 3.5f, 2.1f, 1], [2.4f, 3.9f, 4, 3.1f, 1.9f, .9f], pipfur); // snowpip.py:32 snowpip, painted there
        s.Ball(V(.88f, 11.83f, 10.46f), V(1.15f, .95f, 1.1f), pipfur).Light(.05f).Pair(); // snowpip.py:33 snowpip
        s.Ball(V(3.19f, 11.45f, 7.74f), V(1.9f, 1.9f, 2.1f), pipfur).Light(.03f).Pair(); // snowpip.py:33 snowpip
        s.Loft([V(1.87f, 15.46f, 8.81f), V(3.41f, 15.71f, 8.11f), V(4.4f, 14.74f, 6.57f)], [.3f, .5f, .3f], [.3f, .42f, .3f], pipfur).Light(.06f).Pair(); // snowpip.py:36 snowpip
        s.Use("eye-1.08.22");
        s.Loft([V(-2.31f, 14.22f, 9.78f), V(-2.61f, 14.22f, 9.25f), V(-2.9f, 14.22f, 8.72f), V(-3.19f, 14.22f, 8.19f), V(-3.49f, 14.22f, 7.66f), V(-3.78f, 14.22f, 7.13f), V(-4.07f, 14.22f, 6.6f)], [0, .57f, .72f, .76f, .72f, .57f, 0], [0, 1.17f, 1.47f, 1.56f, 1.47f, 1.17f, 0], pippit, up: V(.18f, .98f, -.1f)); // anatomy.py:12 lambda
        s.Use("ear-1");
        s.Loft([V(-1.87f, 16.27f, 3.61f), V(-4.25f, 19.97f, 1.17f), V(-6.67f, 21.81f, -1.93f)], [1, 2.2f, .14f], [.7f, .6f, .12f], pipleaf, up: V(0, .3f, 1)); // snowpip.py:37 snowpip, painted there
        s.Use("fl-1");
        s.Loft([V(2.4f, 6.8f, 3.2f), V(2.45f, 4.2f, 3), V(2.5f, .8f, 3.8f)], [1.9f, 1.5f, 1.1f], null, pipfur, up: V(0, 0, 1)).Pair(); // snowpip.py:39 snowpip
        s.Use("pf-1");
        s.Ball(V(2.5f, .9f, 3.58f), V(1.33f, 1.04f, 1.45f), pipshade).Light(.06f).Pair(); // anatomy.py:21 paw
        s.Use("pf-1t0");
        s.Ball(V(3.54f, .64f, 4.67f), V(.48f, .61f, .72f), pipshade).Light(.1f).Pair(); // anatomy.py:23 paw
        s.Use("pf-1t1");
        s.Ball(V(2.5f, .64f, 5.05f), V(.48f, .61f, .72f), pipshade).Light(.1f).Pair(); // anatomy.py:23 paw
        s.Use("pf-1t2");
        s.Ball(V(1.46f, .64f, 4.67f), V(.48f, .61f, .72f), pipshade).Light(.1f).Pair(); // anatomy.py:23 paw
        s.Use("hl-1");
        s.Loft([V(3.4f, 9.2f, -4.8f), V(4.5f, 7, -3.8f), V(4.4f, 4, -2.2f)], [2.2f, 2.8f, 1.6f], [2.8f, 3.6f, 2], pipfur, up: V(0, 0, 1)).Light(.02f).Pair(); // snowpip.py:41 snowpip
        s.Loft([V(4.4f, 4.4f, -2.4f), V(3.6f, 2.4f, -4), V(3.6f, 1, -4.2f)], [1.9f, 1.5f, 1.2f], null, pipfur, up: V(0, 0, 1)).Pair(); // snowpip.py:41 snowpip
        s.Use("ph-1");
        s.Loft([V(3.6f, .9f, -4.6f), V(3.6f, 1, -1.6f), V(3.6f, .8f, 1)], [1.2f, 1.4f, .9f], [.9f, 1, .7f], pipshade).Light(.05f).Pair(); // snowpip.py:41 snowpip
        s.Use("eye1.08.22");
        s.Loft([V(4.07f, 14.22f, 6.6f), V(3.78f, 14.22f, 7.13f), V(3.49f, 14.22f, 7.66f), V(3.19f, 14.22f, 8.19f), V(2.9f, 14.22f, 8.72f), V(2.61f, 14.22f, 9.25f), V(2.31f, 14.22f, 9.78f)], [0, .57f, .72f, .76f, .72f, .57f, 0], [0, 1.17f, 1.47f, 1.56f, 1.47f, 1.17f, 0], pippit, up: V(-.18f, .98f, -.1f)); // anatomy.py:12 lambda
        s.Use("ear1");
        s.Loft([V(1.87f, 16.27f, 3.61f), V(4.99f, 19.97f, 1.17f), V(7.41f, 21.81f, -1.93f)], [1, 2.2f, .14f], [.7f, .6f, .12f], pipleaf, up: V(0, .3f, 1)); // snowpip.py:37 snowpip, painted there
        s.Use("fl1");
        s.Use("pf1");
        s.Use("pf1t0");
        s.Use("pf1t1");
        s.Use("pf1t2");
        s.Use("hl1");
        s.Use("ph1");
        s.Use("pt0");
        s.Loft([V(-.45f, 25.75f, 10.33f), V(-1.9f, 23.87f, 10.53f), V(-2.29f, 21.9f, 11.27f), V(-1.61f, 20.97f, 12.02f)], [.42f, 1.42f, 1.31f, .13f], [.31f, .47f, .42f, .1f], drop, up: V(-.92f, -.16f, -.35f)); // snowpip.py:15 snowdrop
        s.Use("pt1");
        s.Loft([V(-.45f, 25.75f, 10.33f), V(.8f, 23.73f, 10.22f), V(1.14f, 21.72f, 10.88f), V(.55f, 20.86f, 11.77f)], [.42f, 1.42f, 1.31f, .13f], [.31f, .47f, .42f, .1f], drop, up: V(.8f, -.26f, -.55f)); // snowpip.py:15 snowdrop
        s.Use("pt2");
        s.Loft([V(-.45f, 25.75f, 10.33f), V(-.26f, 24.79f, 12.5f), V(-.21f, 23.06f, 13.77f), V(-.3f, 21.71f, 13.6f)], [.42f, 1.42f, 1.31f, .13f], [.31f, .47f, .42f, .1f], drop, up: V(.12f, .42f, .9f)); // snowpip.py:15 snowdrop
        s.Use("cap");
        s.Ball(V(-1.8f, 13, -3.6f), V(1.8f, .82f, 1.5f), snow).Light(.05f); // snowpip.py:43 snowpip
        s.Ball(V(1.6f, 13.4f, -1.6f), V(1.56f, .71f, 1.3f), snow).Light(.05f); // snowpip.py:43 snowpip
        s.Ball(V(.2f, 13.2f, -5.4f), V(1.68f, .77f, 1.4f), snow).Light(.05f); // snowpip.py:43 snowpip
        s.Use("rest");
        s.Alone(s.Ball(V(0, 12.66f, 11.36f), V(.75f, .5f, .45f), pippit).Light(.3f)); // snowpip.py:34 snowpip
        s.Alone(s.Loft([V(-3.09f, 14.06f, 9.59f), V(-3.29f, 14.06f, 9.22f), V(-3.5f, 14.06f, 8.84f), V(-3.71f, 14.06f, 8.47f), V(-3.91f, 14.06f, 8.1f), V(-4.12f, 14.06f, 7.72f), V(-4.32f, 14.06f, 7.35f)], [0, .4f, .51f, .54f, .51f, .4f, 0], [0, .71f, .89f, .95f, .89f, .71f, 0], pipeye, up: V(.18f, .98f, -.1f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(4.18f, 13.36f, 8.73f), V(4.03f, 14.14f, 8.65f), V(3.89f, 14.92f, 8.57f)], [.05f, .79f, .05f], null, pippit, up: V(.48f, 0, -.88f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Ball(V(3.79f, 14.41f, 8.88f), V(.34f, .34f, .34f), drop).Light(.5f).Pair()); // snowpip.py:36 snowpip
        s.Alone(s.Loft([V(4.32f, 14.06f, 7.35f), V(4.12f, 14.06f, 7.72f), V(3.91f, 14.06f, 8.1f), V(3.71f, 14.06f, 8.47f), V(3.5f, 14.06f, 8.84f), V(3.29f, 14.06f, 9.22f), V(3.09f, 14.06f, 9.59f)], [0, .4f, .51f, .54f, .51f, .4f, 0], [0, .71f, .89f, .95f, .89f, .71f, 0], pipeye, up: V(-.18f, .98f, -.1f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(0, 17.3f, 4.82f), V(0, 22.03f, 3.99f), V(-.23f, 26.43f, 5.65f), V(-.45f, 27.86f, 8.78f), V(-.45f, 25.94f, 10.24f)], [.63f, .55f, .48f, .42f, .42f], null, pipleaf)); // snowpip.py:13 snowdrop
        s.Alone(s.Ball(V(-.45f, 25.94f, 10.24f), V(.89f, 1, .89f), pipleaf).Light(.05f)); // snowpip.py:13 snowdrop
        s.Alone(s.Loft([V(-.45f, 25.94f, 10.24f), V(-.45f, 24.41f, 10.95f), V(-.45f, 23.18f, 11.53f)], [.73f, 1.21f, 1.15f], null, drop, up: V(0, -.42f, -.91f))); // snowpip.py:14 snowdrop, painted there
        s.Alone(s.Loft([V(0, 22.55f, 4.82f), V(0, 24.4f, 2.92f), V(0, 26.77f, 1.48f)], [.59f, .73f, .12f], [.33f, .33f, .1f], pipleaf, up: V(.01f, -.1f, -.99f))); // anatomy.py:8 lock
    }
}
