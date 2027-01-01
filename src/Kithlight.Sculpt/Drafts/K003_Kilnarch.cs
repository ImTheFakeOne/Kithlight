using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Kilnarch
{
    // Drafted from our concept sculpt by Drafts/draft.py (places may be off by 0.8). Units: 24 to a yalm of the concept.
    [Kith(3)] public static void Make(Sculpt s)
    {
        var dark = new Coat(Stuff.Skin, 0x774238, 0x472126, Gloss: .18f); // 150B14 23121C 341822 472126 5E2E2C 774238 955E4A B47F61 D2A27C
        var ember = new Coat(Stuff.Ember, 0xFFCC63, Gloss: 0, Glow: .9f); // 4A1118 8F2219 C13B1A E65F1E FA8729 FFAB3E FFCC63 FFE48D FFF3B8
        var slag = new Coat(Stuff.Stone, 0x655956, 0x3C3641, Gloss: 0); // 131019 211D2A 2D2936 3C3641 4E454A 655956 7F7066 9B8A77 B9A78B
        var soot = new Coat(Stuff.Clay, 0x1F111A, 0x1F111A, Gloss: 0); // 120B12 170D15 1F111A 2B171E 3A1D22
        var shell = new Coat(Stuff.Chitin, 0xB85230, 0x732523, Gloss: .3f); // 1B0C15 33111B 51181F 732523 973727 B85230 D47541 EC9C61 FFC890
        var horn = new Coat(Stuff.Horn, 0xA57F5B, 0x6D4A3B, Gloss: .14f); // 1D1218 3C2429 533531 6D4A3B 896349 A57F5B C09D72 D8BC8E F0DCAE

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("rest");
        s.Alone(s.Loft([V(0, 15.51f, -30.36f), V(0, 16.56f, -17.42f), V(0, 18.76f, 1.32f), V(0, 21.92f, 13.02f)], [5.54f, 15.52f, 16.26f, 10.16f], [3.96f, 9.82f, 9.82f, 6.33f], dark)); // kiln.py:58 beetle, painted there
        s.Alone(s.Loft([V(0, 21.96f, -30.8f), V(0, 22.55f, -26.78f), V(0, 23.14f, -22.77f), V(0, 23.73f, -18.75f), V(0, 24.32f, -14.74f), V(0, 24.91f, -10.72f), V(0, 25.49f, -6.71f), V(0, 26.08f, -2.7f), V(0, 26.67f, 1.32f)], [2.08f, 10.81f, 14.41f, 16.58f, 17.25f, 17.54f, 17.32f, 16.35f, 14.24f], [1.49f, 7.94f, 11.5f, 13.95f, 14.69f, 15, 14.74f, 13.62f, 11.61f], ember).Light(-.3f)); // kiln.py:60 beetle
        s.Alone(s.Plate([V(.53f, 21.84f, -31.68f), V(.53f, 22.32f, -28.38f), V(.53f, 22.8f, -25.08f), V(.53f, 23.29f, -21.78f), V(.53f, 23.77f, -18.48f), V(.53f, 24.25f, -15.18f)], [3.62f, 11.47f, 15.25f, 16.82f, 18.39f, 18.35f], [2.99f, 8.52f, 12.03f, 13.84f, 15.64f, 15.62f], slag, .52f, .86f, 1.29f).Light(.04f).Pair()); // kiln.py:70 beetle, painted there
        s.Alone(s.Plate([V(.53f, 24.06f, -16.5f), V(.53f, 24.58f, -12.94f), V(.53f, 25.1f, -9.37f), V(.53f, 25.63f, -5.81f), V(.53f, 26.15f, -2.24f), V(.53f, 26.67f, 1.32f)], [19.66f, 19.64f, 19.63f, 18.71f, 17.53f, 15.15f], [16.93f, 16.93f, 16.93f, 15.92f, 14.61f, 12.35f], slag, .52f, .86f, 1.38f).Light(.04f).Pair()); // kiln.py:70 beetle, painted there
        s.Alone(s.Loft([V(0, 39.21f, -6.67f), V(0, 42.06f, -8.1f), V(0, 45.06f, -9.6f), V(0, 47.07f, -10.61f)], [7.69f, 5.06f, 3.84f, 4.05f], null, slag, up: V(0, 0, 1)).Light(.05f)); // kiln.py:76 beetle, painted there
        s.Alone(s.Loft([V(0, 46.83f, -10.49f), V(0, 47.07f, -10.61f), V(0, 46.68f, -10.41f)], [4.29f, 3.84f, 2.51f], null, soot, up: V(0, 0, 1)).Light(.35f)); // kiln.py:77 beetle
        s.Alone(s.Ball(V(0, 46.85f, -10.49f), V(2.83f, 1.13f, 2.83f), ember).Light(-.41f)); // kiln.py:77 beetle
        s.Alone(s.Loft([V(6.7f, 36.08f, -17.26f), V(7.56f, 38.41f, -18.43f), V(8.37f, 40.59f, -19.52f), V(8.92f, 42.05f, -20.25f)], [5.68f, 3.74f, 2.84f, 2.99f], null, slag, up: V(0, 0, 1)).Light(.05f).Pair()); // kiln.py:76 beetle, painted there
        s.Alone(s.Loft([V(8.83f, 41.82f, -20.14f), V(8.92f, 42.05f, -20.25f), V(8.78f, 41.67f, -20.06f)], [3.17f, 2.84f, 1.85f], null, soot, up: V(0, 0, 1)).Light(.35f).Pair()); // kiln.py:77 beetle
        s.Alone(s.Ball(V(8.84f, 41.84f, -20.14f), V(2.09f, .84f, 2.09f), ember).Light(-.41f).Pair()); // kiln.py:77 beetle
        s.Alone(s.Loft([V(0, 31.3f, -25.48f), V(0, 33.46f, -26.56f), V(0, 35.23f, -27.45f), V(0, 36.41f, -28.04f)], [5.35f, 3.52f, 2.67f, 2.82f], null, slag, up: V(0, 0, 1)).Light(.05f)); // kiln.py:76 beetle, painted there
        s.Alone(s.Loft([V(0, 36.17f, -27.92f), V(0, 36.41f, -28.04f), V(0, 36.02f, -27.84f)], [2.98f, 2.67f, 1.75f], null, soot, up: V(0, 0, 1)).Light(.35f)); // kiln.py:77 beetle
        s.Alone(s.Ball(V(0, 36.19f, -27.93f), V(1.97f, .79f, 1.97f), ember).Light(-.41f)); // kiln.py:77 beetle
        s.Alone(s.Plate([V(0, 24.48f, -.69f), V(0, 24.69f, 3.06f), V(0, 24.32f, 6.8f), V(0, 23.5f, 10.55f), V(0, 22.25f, 14.29f), V(0, 20.55f, 18.04f)], [17.37f, 19.21f, 18.47f, 16.26f, 12.93f, 8.87f], [15.78f, 17.46f, 16.78f, 14.44f, 11.08f, 6.71f], shell, .13f, .87f, 1.34f).Light(.03f)); // kiln.py:83 beetle, painted there
        s.Alone(s.Ball(V(0, 21.66f, 8.68f), V(13.3f, 8.71f, 8.36f), dark).Light(-.1f)); // kiln.py:84 beetle
        s.Alone(s.Loft([V(0, 20.96f, 14.21f), V(0, 21.73f, 21.87f), V(0, 20.2f, 28.25f), V(0, 18.16f, 32.84f)], [7.4f, 8.42f, 6.38f, 3.83f], [6.12f, 6.89f, 4.85f, 2.55f], shell, sq: 2.5f).Light(-.04f)); // kiln.py:87 beetle
        s.Alone(s.Loft([V(0, 17.14f, 23.14f), V(0, 16.63f, 29.52f), V(0, 16.63f, 33.99f)], [5.61f, 4.59f, 2.55f], [2.81f, 2.3f, 1.28f], dark)); // kiln.py:88 beetle
        s.Alone(s.Ball(V(6.64f, 21.98f, 25.19f), V(2.17f, 2.42f, 3.06f), soot).Pair()); // kiln.py:93 beetle
        s.Alone(s.Ball(V(8.42f, 21.73f, 26.21f), V(.83f, .89f, 1.43f), ember).Light(.06f).Pair()); // kiln.py:93 beetle
        s.Alone(s.Loft([V(5.36f, 25.3f, 20.59f), V(7.91f, 25.04f, 25.19f), V(5.87f, 22.75f, 30.29f)], [1.53f, 2.17f, .89f], [1.28f, 1.66f, .77f], shell).Light(.14f).Pair()); // kiln.py:95 beetle
        s.Alone(s.Loft([V(3.57f, 17.14f, 31.06f), V(7.15f, 16.37f, 36.32f), V(5.87f, 16.12f, 41.81f), V(1.53f, 16.63f, 44.84f)], [2.17f, 2.17f, 1.53f, .38f], null, horn).Pair()); // kiln.py:97 beetle
        s.Alone(s.Loft([V(6.51f, 16.25f, 39.06f), V(2.55f, 16.88f, 38.2f)], [1.28f, .19f], null, horn).Pair()); // kiln.py:98 beetle
        s.Alone(s.Loft([V(0, 21.54f, 21.08f), V(0, 24.53f, 24.68f), V(0, 30.52f, 37.27f), V(0, 41.31f, 45.67f), V(0, 52.09f, 45.67f)], [6.54f, 5.17f, 3.62f, 2.82f, 2.93f], [6.54f, 5.68f, 4.13f, 3.1f, 2.58f], dark).Light(.08f)); // kiln.py:103 beetle, painted there
        s.Alone(s.Loft([V(-.54f, 51.01f, 45.67f), V(5.4f, 54.46f, 46.21f), V(8.64f, 62.34f, 44.59f)], [3.03f, 2.27f, .28f], null, horn).Light(.02f).Pair()); // kiln.py:104 beetle
        s.Alone(s.Ball(V(0, 54.19f, 46.27f), V(1.89f, 1.89f, 1.89f), ember).Light(-.1f)); // kiln.py:105 beetle
        s.Alone(s.Loft([V(10.35f, 35.09f, 6.75f), V(12.55f, 39.05f, 13.79f), V(13.43f, 41.68f, 20.83f), V(11.67f, 46.08f, 26.11f)], [4.05f, 3.17f, 2.11f, .26f], null, dark).Light(.12f).Pair()); // kiln.py:108 beetle, painted there
        s.Alone(s.Loft([V(10.16f, 15.77f, 9.68f), V(16.18f, 23.1f, 15.17f), V(22.19f, 28.27f, 20.66f)], [2.46f, 4, 2.46f], [2.77f, 4.77f, 2.62f], dark).Light(.04f).Pair()); // kiln.py:21 leg
        s.Alone(s.Loft([V(18.1f, 25.56f, 16.93f), V(21.79f, 29.56f, 20.19f), V(23.95f, 26.85f, 22.96f), V(24.6f, 22.32f, 24.34f)], [1.69f, 3.14f, 2.65f, .37f], [1.54f, 2.22f, 1.54f, .31f], shell, up: V(0, 1, .01f)).Light(-.07f).Pair()); // kiln.py:23 leg
        s.Alone(s.Loft([V(22.19f, 28.27f, 20.66f), V(24.91f, 18.13f, 25.26f), V(27.26f, 2.93f, 30.09f)], [2.22f, 2.83f, 1.29f], null, dark).Light(-.03f).Pair()); // kiln.py:24 leg
        s.Alone(s.Loft([V(24.9f, 19.65f, 25.05f), V(27.27f, 19.96f, 27.88f), V(29.05f, 17.5f, 30.01f)], [1.54f, .85f, .15f], null, dark).Light(.16f).Pair()); // kiln.py:26 leg
        s.Alone(s.Loft([V(26.52f, 11.55f, 28.07f), V(28.9f, 11.85f, 30.9f), V(30.67f, 9.39f, 33.03f)], [1.54f, .85f, .15f], null, dark).Light(.16f).Pair()); // kiln.py:26 leg
        s.Alone(s.Loft([V(27.26f, 2.93f, 30.09f), V(27.54f, 2.21f, 30.45f), V(27.83f, .56f, 30.8f)], [1.29f, 1.42f, 1.11f], null, dark).Pair()); // kiln.py:27 leg
        s.Alone(s.Loft([V(27.43f, .56f, 30.33f), V(27.91f, 1.33f, 33.54f), V(29.21f, -.67f, 34.86f)], [1.23f, .68f, .12f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(27.43f, .56f, 30.33f), V(30.51f, 1.33f, 31.37f), V(31.58f, -.67f, 32.88f)], [1.23f, .68f, .12f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(10.16f, 15.77f, -3.75f), V(17.96f, 23.1f, -3.89f), V(25.76f, 28.27f, -4.02f)], [2.46f, 4, 2.46f], [2.77f, 4.77f, 2.62f], dark).Light(.04f).Pair()); // kiln.py:21 leg
        s.Alone(s.Loft([V(20.45f, 25.56f, -3.93f), V(25.14f, 29.56f, -4.01f), V(28.53f, 26.8f, -4.09f), V(29.62f, 22.11f, -4.12f)], [1.69f, 3.14f, 2.65f, .37f], [1.54f, 2.22f, 1.54f, .31f], shell, up: V(0, 1, .01f)).Light(-.07f).Pair()); // kiln.py:23 leg
        s.Alone(s.Loft([V(25.76f, 28.27f, -4.02f), V(30.05f, 18.14f, -4.14f), V(33.8f, 2.93f, -4.26f)], [2.22f, 2.83f, 1.29f], null, dark).Light(-.03f).Pair()); // kiln.py:24 leg
        s.Alone(s.Loft([V(30.03f, 19.66f, -4.14f), V(33.72f, 19.96f, -4.22f), V(36.5f, 17.5f, -4.28f)], [1.54f, .85f, .15f], null, dark).Light(.16f).Pair()); // kiln.py:26 leg
        s.Alone(s.Loft([V(32.6f, 11.55f, -4.21f), V(36.3f, 11.86f, -4.29f), V(39.07f, 9.39f, -4.35f)], [1.54f, .85f, .15f], null, dark).Light(.16f).Pair()); // kiln.py:26 leg
        s.Alone(s.Loft([V(33.8f, 2.93f, -4.26f), V(34.24f, 2.21f, -4.27f), V(34.69f, .56f, -4.28f)], [1.29f, 1.42f, 1.11f], null, dark).Pair()); // kiln.py:27 leg
        s.Alone(s.Loft([V(34.07f, .56f, -4.26f), V(36.88f, 1.33f, -2.63f), V(38.73f, -.67f, -2.82f)], [1.23f, .68f, .12f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(34.07f, .56f, -4.26f), V(36.81f, 1.33f, -6.02f), V(38.66f, -.67f, -5.9f)], [1.23f, .68f, .12f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(10.16f, 15.77f, -12.62f), V(16.18f, 23.1f, -18.8f), V(22.19f, 28.27f, -24.97f)], [2.46f, 4, 2.46f], [2.77f, 4.77f, 2.62f], dark).Light(.04f).Pair()); // kiln.py:21 leg
        s.Alone(s.Loft([V(18.1f, 25.56f, -20.77f), V(21.82f, 29.56f, -24.48f), V(23.84f, 26.87f, -27.41f), V(24.5f, 22.41f, -28.96f)], [1.69f, 3.14f, 2.65f, .37f], [1.54f, 2.22f, 1.54f, .31f], shell, up: V(0, 1, .01f)).Light(-.07f).Pair()); // kiln.py:23 leg
        s.Alone(s.Loft([V(22.19f, 28.27f, -24.97f), V(24.86f, 18.14f, -30.08f), V(27.26f, 2.93f, -35.58f)], [2.22f, 2.83f, 1.29f], null, dark).Light(-.03f).Pair()); // kiln.py:24 leg
        s.Alone(s.Loft([V(24.83f, 19.66f, -29.82f), V(27.04f, 19.96f, -32.78f), V(28.69f, 17.5f, -35.01f)], [1.54f, .85f, .15f], null, dark).Light(.16f).Pair()); // kiln.py:26 leg
        s.Alone(s.Loft([V(26.45f, 11.55f, -33.21f), V(28.66f, 11.86f, -36.18f), V(30.31f, 9.39f, -38.4f)], [1.54f, .85f, .15f], null, dark).Light(.16f).Pair()); // kiln.py:26 leg
        s.Alone(s.Loft([V(27.26f, 2.93f, -35.58f), V(27.54f, 2.21f, -35.98f), V(27.83f, .56f, -36.38f)], [1.29f, 1.42f, 1.11f], null, dark).Pair()); // kiln.py:27 leg
        s.Alone(s.Loft([V(27.46f, .56f, -35.88f), V(30.47f, 1.33f, -37.1f), V(31.45f, -.67f, -38.67f)], [1.23f, .68f, .12f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
        s.Alone(s.Loft([V(27.46f, .56f, -35.88f), V(27.75f, 1.33f, -39.12f), V(28.98f, -.67f, -40.51f)], [1.23f, .68f, .12f], null, horn).Light(-.1f).Pair()); // kiln.py:29 leg
    }
}
