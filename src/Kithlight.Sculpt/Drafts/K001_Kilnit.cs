using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Kilnit
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(1)] public static void Make(Sculpt s)
    {
        var dark = new Coat(Stuff.Skin, 0x774238, 0x472126, Gloss: .18f); // 150B14 23121C 341822 472126 5E2E2C 774238 955E4A B47F61 D2A27C
        var ember = new Coat(Stuff.Ember, 0xFFCC63, Gloss: 0, Glow: .9f); // 4A1118 8F2219 C13B1A E65F1E FA8729 FFAB3E FFCC63 FFE48D FFF3B8
        var shell = new Coat(Stuff.Chitin, 0xB85230, 0x732523, Gloss: .3f); // 1B0C15 33111B 51181F 732523 973727 B85230 D47541 EC9C61 FFC890
        var pot = new Coat(Stuff.Clay, 0x965845, 0x673631, Gloss: 0); // 1F1016 3C1E28 512A2C 673631 7E453A 965845 AC7152 C48C66 DBA97E
        var soot = new Coat(Stuff.Clay, 0x1F111A, 0x1F111A, Gloss: 0); // 120B12 170D15 1F111A 2B171E 3A1D22
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var amber = new Coat(Stuff.Ember, 0xE79A2C, Gloss: 0, Glow: .9f); // A8551C A8551C E79A2C FFD56A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var horn = new Coat(Stuff.Horn, 0xA57F5B, 0x6D4A3B, Gloss: .14f); // 1D1218 3C2429 533531 6D4A3B 896349 A57F5B C09D72 D8BC8E F0DCAE

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("rest");
        s.Alone(s.Loft([V(0, 7.5f, -12), V(0, 6.98f, -7.43f), V(0, 7.28f, 1.5f), V(0, 9.04f, 6.4f)], [3.06f, 8.57f, 8.98f, 4.95f], [2.2f, 5.46f, 5.46f, 3.52f], dark)); // kiln.py:58 beetle, painted there
        s.Alone(s.Loft([V(0, 11.07f, -12.5f), V(0, 11.14f, -10.75f), V(0, 11.22f, -9), V(0, 11.3f, -7.25f), V(0, 11.37f, -5.5f), V(0, 11.45f, -3.75f), V(0, 11.53f, -2), V(0, 11.6f, -.25f), V(0, 11.68f, 1.5f)], [1.15f, 5.97f, 7.96f, 9.16f, 9.52f, 9.68f, 9.56f, 9.02f, 7.86f], [.83f, 4.41f, 6.39f, 7.75f, 8.16f, 8.33f, 8.19f, 7.57f, 6.45f], ember).Light(-.3f)); // kiln.py:60 beetle
        s.Alone(s.Plate([V(-.2f, 11.02f, -13.5f), V(-.2f, 11.15f, -10.5f), V(-.2f, 11.28f, -7.5f), V(-.2f, 11.42f, -4.5f), V(-.2f, 11.55f, -1.5f), V(-.2f, 11.68f, 1.5f)], [1.22f, 7.96f, 10, 10.27f, 9.94f, 8.36f], [.88f, 6.22f, 8.54f, 8.83f, 8.45f, 6.86f], shell, .14f, .48f, .72f).Light(-.02f)); // kiln.py:70 beetle, painted there
        s.Alone(s.Plate([V(.2f, 11.02f, -13.5f), V(.2f, 11.15f, -10.5f), V(.2f, 11.28f, -7.5f), V(.2f, 11.42f, -4.5f), V(.2f, 11.55f, -1.5f), V(.2f, 11.68f, 1.5f)], [1.22f, 7.96f, 10, 10.27f, 9.94f, 8.36f], [.88f, 6.22f, 8.54f, 8.83f, 8.45f, 6.86f], shell, .52f, .86f, .72f).Light(-.02f)); // kiln.py:70 beetle, painted there
        s.Alone(s.Loft([V(0, 18.06f, -6.24f), V(0, 20.19f, -6.77f), V(0, 21.42f, -7.08f), V(0, 22.23f, -7.28f)], [3.45f, 2.87f, 2.18f, 2.3f], null, pot, up: V(0, 0, 1)).Light(.05f)); // kiln.py:76 beetle, painted there
        s.Alone(s.Loft([V(0, 21.94f, -7.21f), V(0, 22.23f, -7.28f), V(0, 21.75f, -7.16f)], [2.44f, 2.18f, 1.43f], null, soot, up: V(0, 0, 1)).Light(.35f)); // kiln.py:77 beetle
        s.Alone(s.Ball(V(0, 21.96f, -7.21f), V(1.61f, .64f, 1.61f), ember).Light(-.41f)); // kiln.py:77 beetle
        s.Alone(s.Plate([V(0, 10.59f, .66f), V(0, 10.52f, 2.23f), V(0, 10.19f, 3.8f), V(0, 9.62f, 5.36f), V(0, 8.79f, 6.93f), V(0, 7.73f, 8.5f)], [8.46f, 9.36f, 9, 7.92f, 6.3f, 4.32f], [7.86f, 8.69f, 8.36f, 7.19f, 5.52f, 3.34f], shell, .13f, .87f, .66f).Light(.03f)); // kiln.py:83 beetle, painted there
        s.Alone(s.Ball(V(0, 8.34f, 4.58f), V(6.48f, 4.84f, 3.5f), dark).Light(-.1f)); // kiln.py:84 beetle
        s.Alone(s.Loft([V(0, 9.74f, 5.92f), V(0, 10.26f, 11.08f), V(0, 9.23f, 15.38f), V(0, 7.85f, 17.27f)], [4.99f, 5.68f, 4.64f, 3.1f], [4.13f, 4.64f, 3.27f, 1.72f], shell, sq: 2.5f).Light(-.04f)); // kiln.py:87 beetle
        s.Alone(s.Loft([V(0, 7.17f, 11.94f), V(0, 6.82f, 16.24f), V(0, 6.82f, 17.79f)], [3.78f, 3.1f, 1.72f], [1.89f, 1.55f, .86f], dark)); // kiln.py:88 beetle
        s.Alone(s.Ball(V(4.47f, 10.43f, 14), V(1.67f, 1.67f, 1.67f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(4.81f, 10.5f, 14.32f), V(1.43f, 1.33f, 1.43f), amber).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.1f, 10.56f, 14.72f), V(1.05f, 1.15f, 1.05f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.43f, 11.43f, 15.07f), V(.46f, .46f, .46f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(2.58f, 13.53f, 11.25f), V(4.47f, 13.18f, 14), V(4.3f, 12.15f, 16.41f)], [.43f, .77f, .34f], [.43f, .6f, .34f], shell).Light(.12f).Pair()); // kiln.py:94 beetle
        s.Alone(s.Loft([V(1.72f, 7.17f, 15.9f), V(2.41f, 6.65f, 17.79f), V(.86f, 6.65f, 18.82f)], [.86f, .69f, .26f], null, horn).Pair()); // kiln.py:99 beetle
        s.Alone(s.Loft([V(0, 11.48f, 12.17f), V(0, 12.15f, 12.97f), V(0, 13.49f, 15.79f), V(0, 15.91f, 17.67f), V(0, 18.32f, 17.67f)], [3.1f, 2.45f, 1.72f, 1.34f, 1.39f], [3.1f, 2.7f, 1.96f, 1.47f, 1.23f], shell).Light(.08f)); // kiln.py:103 beetle, painted there
        s.Alone(s.Loft([V(-.18f, 17.95f, 17.67f), V(1.84f, 19.13f, 17.85f), V(2.95f, 21.83f, 17.3f)], [1.44f, 1.08f, .13f], null, horn).Light(.02f).Pair()); // kiln.py:104 beetle
        s.Alone(s.Loft([V(5.61f, 6.54f, 5), V(8.03f, 9.06f, 6.87f), V(10.45f, 10.5f, 8.74f)], [1.24f, 2.01f, 1.24f], [1.39f, 2.4f, 1.32f], shell).Light(.04f).Pair()); // kiln.py:21 leg
        s.Alone(s.Loft([V(10.45f, 10.5f, 8.74f), V(11.33f, 7.03f, 10.44f), V(11.76f, 1.83f, 11.96f)], [1.12f, 1.43f, .65f], null, shell).Light(-.03f).Pair()); // kiln.py:24 leg
        s.Alone(s.Loft([V(11.76f, 1.83f, 11.96f), V(11.83f, 1.45f, 12.08f), V(11.9f, .6f, 12.2f)], [.65f, .71f, .56f], null, dark).Pair()); // kiln.py:27 leg
        s.Alone(s.Loft([V(11.7f, .6f, 11.97f), V(11.98f, .99f, 13.58f), V(12.65f, -.02f, 14.23f)], [.62f, .34f, .06f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(11.7f, .6f, 11.97f), V(13.26f, .99f, 12.46f), V(13.81f, -.02f, 13.21f)], [.62f, .34f, .06f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(5.61f, 6.54f, -.66f), V(8.64f, 9.06f, -.71f), V(11.67f, 10.5f, -.75f)], [1.24f, 2.01f, 1.24f], [1.39f, 2.4f, 1.32f], shell).Light(.04f).Pair()); // kiln.py:21 leg
        s.Alone(s.Loft([V(11.67f, 10.5f, -.75f), V(13.14f, 7.03f, -.8f), V(13.99f, 1.83f, -.83f)], [1.12f, 1.43f, .65f], null, shell).Light(-.03f).Pair()); // kiln.py:24 leg
        s.Alone(s.Loft([V(13.99f, 1.83f, -.83f), V(14.12f, 1.45f, -.84f), V(14.24f, .6f, -.84f)], [.65f, .71f, .56f], null, dark).Pair()); // kiln.py:27 leg
        s.Alone(s.Loft([V(13.93f, .6f, -.83f), V(15.35f, .99f, -.01f), V(16.27f, -.02f, -.11f)], [.62f, .34f, .06f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(13.93f, .6f, -.83f), V(15.31f, .99f, -1.71f), V(16.24f, -.02f, -1.66f)], [.62f, .34f, .06f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(5.61f, 6.54f, -4.44f), V(8.03f, 9.06f, -6.55f), V(10.45f, 10.5f, -8.65f)], [1.24f, 2.01f, 1.24f], [1.39f, 2.4f, 1.32f], shell).Light(.04f).Pair()); // kiln.py:21 leg
        s.Alone(s.Loft([V(10.45f, 10.5f, -8.65f), V(11.31f, 7.03f, -10.53f), V(11.76f, 1.83f, -12.27f)], [1.12f, 1.43f, .65f], null, shell).Light(-.03f).Pair()); // kiln.py:24 leg
        s.Alone(s.Loft([V(11.76f, 1.83f, -12.27f), V(11.83f, 1.45f, -12.4f), V(11.9f, .6f, -12.54f)], [.65f, .71f, .56f], null, dark).Pair()); // kiln.py:27 leg
        s.Alone(s.Loft([V(11.71f, .6f, -12.3f), V(13.24f, .99f, -12.87f), V(13.75f, -.02f, -13.66f)], [.62f, .34f, .06f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(11.71f, .6f, -12.3f), V(11.9f, .99f, -13.92f), V(12.53f, -.02f, -14.61f)], [.62f, .34f, .06f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
    }
}
