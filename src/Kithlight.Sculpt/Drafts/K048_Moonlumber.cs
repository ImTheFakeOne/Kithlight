using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Moonlumber
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(48)] public static void Make(Sculpt s)
    {
        var moonhide = new Coat(Stuff.ShortFur, 0xA5A3A9, 0x5B6182, Gloss: 0); // 17182A 282B45 3D4365 5B6182 7F839B A5A3A9 C7BFAF E3D9BB F7F0D6
        var claw_ice = new Coat(Stuff.Horn, 0x95D2DF, 0x6EB5CD, Gloss: .3f); // 1F3F63 35709A 4E93B5 6EB5CD 95D2DF BDE9EC E4FAF6
        var gullet = new Coat(Stuff.Skin, 0x292238, 0x292238, Gloss: 0); // 0F0D18 1A1626 292238 3C2F4E 54406A
        var moonlight = new Coat(Stuff.Ember, 0xFFFADB, Gloss: 0, Glow: .9f); // 6F7BA8 AEBBD6 DADDCA F6F1C9 FFFADB FFFFFF
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var ice_eye = new Coat(Stuff.Ember, 0x62BFE0, Gloss: 0, Glow: .9f); // 2C6F98 2C6F98 62BFE0 D3F7FF
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("body");
        s.Loft([V(0, 16.2f, -22), V(0, 16.33f, -21.05f), V(0, 16.47f, -20.1f), V(0, 16.6f, -19.15f), V(0, 16.73f, -18.2f), V(0, 16.86f, -17.25f), V(0, 16.99f, -16.3f), V(0, 17.11f, -15.35f), V(0, 17.22f, -14.4f), V(0, 17.33f, -13.45f), V(0, 17.44f, -12.5f), V(0, 17.54f, -11.55f), V(0, 17.63f, -10.6f), V(0, 17.72f, -9.65f), V(0, 17.8f, -8.7f), V(0, 17.87f, -7.75f), V(0, 17.93f, -6.8f), V(0, 17.99f, -5.85f), V(0, 18.03f, -4.9f), V(0, 18.07f, -3.95f), V(0, 18.1f, -3), V(0, 18.12f, -2.05f), V(0, 18.13f, -1.1f), V(0, 18.14f, -.15f), V(0, 18.13f, .8f), V(0, 18.12f, 1.75f), V(0, 18.1f, 2.7f), V(0, 18.07f, 3.65f), V(0, 18.03f, 4.6f), V(0, 17.99f, 5.55f), V(0, 17.94f, 6.5f), V(0, 17.88f, 7.45f), V(0, 17.82f, 8.4f), V(0, 17.76f, 9.35f), V(0, 17.69f, 10.3f), V(0, 17.61f, 11.25f), V(0, 17.53f, 12.2f), V(0, 17.45f, 13.15f), V(0, 17.37f, 14.1f), V(0, 17.28f, 15.05f), V(0, 17.2f, 16)], [2.5f, 4.81f, 7.13f, 8.11f, 9.01f, 9.86f, 10.69f, 11.08f, 10.24f, 10.89f, 12.16f, 12.61f, 12.98f, 13.26f, 13.45f, 13.39f, 13.21f, 13.01f, 11.72f, 12.16f, 13.25f, 13.42f, 13.49f, 13.47f, 13.36f, 12.93f, 12.5f, 11.81f, 10.3f, 11.37f, 11.56f, 11.42f, 11.23f, 10.93f, 10.49f, 10, 9.4f, 7.97f, 8.33f, 8.45f, 8.2f], [2.33f, 4.47f, 6.63f, 7.54f, 8.38f, 9.17f, 9.94f, 10.3f, 9.52f, 10.13f, 11.31f, 11.73f, 12.07f, 12.33f, 12.5f, 12.45f, 12.28f, 12.1f, 10.9f, 11.31f, 12.32f, 12.48f, 12.55f, 12.53f, 12.42f, 12.02f, 11.63f, 10.98f, 9.58f, 10.58f, 10.75f, 10.62f, 10.44f, 10.17f, 9.75f, 9.3f, 8.74f, 7.41f, 7.74f, 7.86f, 7.63f], moonhide); // moonlumber.py:34 moonlumber, painted there
        s.Use("head");
        s.Loft([V(0, 17.48f, 12.06f), V(0, 17.36f, 16.06f), V(0, 16.54f, 20.01f), V(0, 15.53f, 22.64f)], [7.4f, 7.7f, 6.4f, 3.8f], [7, 7.3f, 6, 3.8f], moonhide); // moonlumber.py:37 moonlumber, painted there
        s.Loft([V(3.9f, 21.38f, 18.49f), V(5.9f, 20.23f, 20.31f), V(5.2f, 18.48f, 22.07f)], [.9f, 1.35f, .4f], [.7f, .9f, .3f], moonhide).Light(.12f).Pair(); // moonlumber.py:42 moonlumber
        s.Use("snout");
        s.Loft([V(0, 15.52f, 21.43f), V(0, 15.03f, 23.8f), V(0, 14.69f, 25.58f)], [3.7f, 3.5f, 3.1f], null, moonhide).Light(.02f); // moonlumber.py:38 moonlumber
        s.Use("lip");
        s.Loft([V(0, 14.75f, 24.78f), V(0, 14.64f, 25.88f), V(0, 14.58f, 26.47f)], [3.3f, 3.7f, 3], null, claw_ice); // moonlumber.py:39 moonlumber
        s.Use("leg0-1");
        s.Loft([V(6.36f, 14.2f, 11.5f), V(6.36f, 11.2f, 11.5f), V(8.28f, 7.1f, 13.1f), V(8.51f, 6.61f, 13.29f), V(10.2f, 3.6f, 14.7f), V(10.2f, 1.4f, 14.7f)], [3.87f, 4.73f, 4.3f, 3.78f, 3.7f, 2.37f], null, moonhide, up: V(0, 0, 1)).Light(-.02f).Pair(); // moonlumber.py:48 moonlumber
        s.Use("leg0-1c");
        s.Loft([V(11.93f, 2, 16.6f), V(13.34f, 2.4f, 18.66f), V(14.42f, .2f, 20.22f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(10.78f, 2, 16.6f), V(11.56f, 2.4f, 18.97f), V(12.15f, .2f, 20.78f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(9.63f, 2, 16.6f), V(9.55f, 2.4f, 19.1f), V(9.49f, .2f, 21)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(8.48f, 2, 16.6f), V(7.57f, 2.4f, 18.93f), V(6.88f, .2f, 20.7f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Use("leg01");
        s.Use("leg01c");
        s.Use("leg1-1");
        s.Loft([V(7.55f, 14.2f, 2.5f), V(7.55f, 11.2f, 2.5f), V(9.67f, 7.1f, 3), V(9.93f, 6.61f, 3.06f), V(11.8f, 3.6f, 3.5f), V(11.8f, 1.4f, 3.5f)], [4.14f, 5.06f, 4.6f, 4.05f, 3.96f, 2.53f], null, moonhide, up: V(0, 0, 1)).Light(-.02f).Pair(); // moonlumber.py:48 moonlumber
        s.Use("leg1-1c");
        s.Loft([V(13.53f, 2, 5.4f), V(14.94f, 2.4f, 7.46f), V(16.02f, .2f, 9.02f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(12.38f, 2, 5.4f), V(13.16f, 2.4f, 7.77f), V(13.75f, .2f, 9.58f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(11.23f, 2, 5.4f), V(11.15f, 2.4f, 7.9f), V(11.09f, .2f, 9.8f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(10.08f, 2, 5.4f), V(9.17f, 2.4f, 7.73f), V(8.48f, .2f, 9.5f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Use("leg11");
        s.Use("leg11c");
        s.Use("leg2-1");
        s.Loft([V(7.7f, 14.2f, -7), V(7.7f, 11.2f, -7), V(9.85f, 7.1f, -7.3f), V(10.11f, 6.61f, -7.34f), V(12, 3.6f, -7.6f), V(12, 1.4f, -7.6f)], [4.05f, 4.95f, 4.5f, 3.96f, 3.87f, 2.48f], null, moonhide, up: V(0, 0, 1)).Light(-.02f).Pair(); // moonlumber.py:48 moonlumber
        s.Use("leg2-1c");
        s.Loft([V(13.73f, 2, -5.7f), V(15.14f, 2.4f, -3.64f), V(16.22f, .2f, -2.08f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(12.58f, 2, -5.7f), V(13.36f, 2.4f, -3.33f), V(13.95f, .2f, -1.52f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(11.43f, 2, -5.7f), V(11.35f, 2.4f, -3.2f), V(11.29f, .2f, -1.3f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(10.28f, 2, -5.7f), V(9.37f, 2.4f, -3.37f), V(8.68f, .2f, -1.6f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Use("leg21");
        s.Use("leg21c");
        s.Use("leg3-1");
        s.Loft([V(5.92f, 14.2f, -16), V(5.92f, 11.2f, -16), V(7.76f, 7.1f, -18.1f), V(7.98f, 6.61f, -18.35f), V(9.6f, 3.6f, -20.2f), V(9.6f, 1.4f, -20.2f)], [3.69f, 4.51f, 4.1f, 3.61f, 3.53f, 2.26f], null, moonhide, up: V(0, 0, 1)).Light(-.02f).Pair(); // moonlumber.py:48 moonlumber
        s.Use("leg3-1c");
        s.Loft([V(11.33f, 2, -22.1f), V(12.74f, 2.4f, -24.16f), V(13.82f, .2f, -25.72f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(10.18f, 2, -22.1f), V(10.96f, 2.4f, -24.47f), V(11.55f, .2f, -26.28f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(9.03f, 2, -22.1f), V(8.95f, 2.4f, -24.6f), V(8.89f, .2f, -26.5f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Loft([V(7.88f, 2, -22.1f), V(6.97f, 2.4f, -24.43f), V(6.28f, .2f, -26.2f)], [1, .8f, .1f], null, claw_ice).Light(.02f).Pair(); // moonlumber.py:50 moonlumber
        s.Use("leg31");
        s.Use("leg31c");
        s.Use("rest");
        s.Alone(s.Ball(V(0, 14.6f, 26.12f), V(2.5f, 2.5f, .6f), gullet).Light(-.2f)); // moonlumber.py:39 moonlumber
        s.Alone(s.Loft([V(1.2f, 16.77f, 26.55f), V(.48f, 15.4f, 27.14f)], [.55f, .06f], null, moonlight).Pair()); // moonlumber.py:40 moonlumber
        s.Alone(s.Loft([V(2.5f, 14.64f, 26.38f), V(1, 14.55f, 27.07f)], [.55f, .06f], null, moonlight).Pair()); // moonlumber.py:40 moonlumber
        s.Alone(s.Loft([V(1.3f, 12.46f, 26.2f), V(.52f, 13.68f, 27)], [.55f, .06f], null, moonlight).Pair()); // moonlumber.py:40 moonlumber
        s.Alone(s.Ball(V(5.6f, 18.34f, 20.05f), V(1.46f, 1.46f, 1.46f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(5.88f, 18.38f, 20.34f), V(1.24f, 1.16f, 1.24f), ice_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(6.12f, 18.41f, 20.7f), V(.92f, 1, .92f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(6.4f, 19.15f, 21.02f), V(.41f, .41f, .41f), glint).Pair()); // parts.py:14 eye
    }
}
