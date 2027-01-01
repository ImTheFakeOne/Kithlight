using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Brackenbuck
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(8)] public static void Make(Sculpt s)
    {
        var roe = new Coat(Stuff.Skin, 0x97613C, 0x603A2C, Gloss: 0); // 1A1013 2F1C1C 462A25 603A2C 7B4C32 97613C B27A4C CD9B65 E6BF8A
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var leaf_eye = new Coat(Stuff.Ember, 0x86B83C, Gloss: 0, Glow: .9f); // 3F6A2C 3F6A2C 86B83C D5EF7A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var bramble = new Coat(Stuff.Skin, 0x8E6350, 0x5F403A, Gloss: 0); // 1A1218 36242A 4A3132 5F403A 765044 8E6350 A57A5E BC9471 D3B088
        var sprig = new Coat(Stuff.Skin, 0x5F8E3C, 0x336535, Gloss: 0); // 10211D 1D3F2C 265231 336535 467A38 5F8E3C 7EA441 9FBA52 C3D069
        var blossom = new Coat(Stuff.Petal, 0xF0D4D5, 0xD9B3BC, Gloss: 0); // 6A4A5C B48A9C D9B3BC F0D4D5 FBEDE9 FFFFFF
        var burr = new Coat(Stuff.Skin, 0x938740, 0x60572B, Gloss: 0); // 1A1710 332D1C 494123 60572B 786E35 938740 AFA24D C6BA66 DBD183
        var bug = new Coat(Stuff.Skin, 0xD64F33, 0xAA2A28, Gloss: .5f); // 2A0C14 6E1620 8C1F24 AA2A28 C33B2D D64F33 E76A43 F48A5E FFAB7A
        var frond = new Coat(Stuff.Leaf, 0x598543, 0x2D5B3C, Gloss: 0); // 0D1C1C 18342E 214837 2D5B3C 3F6F3F 598543 7C9D4B A2B45D C6CB78
        var cream = new Coat(Stuff.Skin, 0xD5B590, 0xA98162, Gloss: 0); // 3A231F 6F4A3A 8D654D A98162 C09C79 D5B590 E5CCA7 F0DEBC F8ECD0
        var hoofy = new Coat(Stuff.Horn, 0x4B3937, 0x322528, Gloss: .2f); // 100C10 1F171B 281E21 322528 3E2E2F 4B3937 5B4642 6E574F 83695D

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 27.72f, -13.8f), V(0, 28.08f, -11.04f), V(0, 27.12f, -5.4f), V(0, 26.76f, 1.8f), V(0, 27.12f, 7.8f), V(0, 27.36f, 11.76f)], [1.92f, 4.56f, 3.84f, 5.1f, 4.8f, 2.76f], [2.64f, 5.4f, 4.44f, 6.48f, 6.84f, 4.56f], roe, sq: 2.15f); // fawn.py:51 burrling, painted there
        s.Loft([V(0, 27.96f, 7.92f), V(0, 28.92f, 10.8f), V(0, 37.42f, 15.28f), V(0, 44.43f, 15.96f)], [4.03f, 3.9f, 2.96f, 2.69f], [6.23f, 5.52f, 3.82f, 3.26f], roe, up: V(0, .7f, -.7f)); // fawn.py:56 burrling, painted there
        s.Loft([V(-3.24f, 28.32f, 7.92f), V(-3.31f, 23.32f, 7.26f), V(-3.4f, 19.56f, 6.46f)], [1.92f, 2.4f, 1.62f], [2.88f, 3.6f, 2.04f], roe, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Loft([V(-3.12f, 29.64f, -9.84f), V(-3.54f, 23.94f, -8.46f), V(-4.06f, 19.32f, -6.77f)], [2.02f, 2.52f, 1.68f], [3.36f, 4.2f, 2.4f], roe, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Loft([V(3.24f, 28.32f, 7.92f), V(3.31f, 23.32f, 7.49f), V(3.4f, 19.56f, 6.96f)], [1.92f, 2.4f, 1.62f], [2.88f, 3.6f, 2.04f], roe, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Loft([V(3.12f, 29.64f, -9.84f), V(3.54f, 23.94f, -8.86f), V(4.06f, 19.32f, -7.67f)], [2.02f, 2.52f, 1.68f], [3.36f, 4.2f, 2.4f], roe, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Use("head");
        s.Loft([V(0, 45.39f, 13.82f), V(0, 45.84f, 16.85f), V(0, 45.15f, 20.01f), V(0, 43.45f, 23.94f), V(0, 42.24f, 27.3f), V(0, 42.07f, 28.4f)], [2.04f, 3.96f, 3.72f, 2.22f, 1.74f, .96f], [2.16f, 3.72f, 3.54f, 2.28f, 1.74f, .96f], roe, sq: 2.2f); // fawn.py:58 burrling, painted there
        s.Loft([V(2.1f, 47.09f, 18.59f), V(3.24f, 47.08f, 19.96f), V(2.9f, 45.85f, 21.7f)], [.48f, .62f, .24f], [.36f, .43f, .18f], roe).Light(.18f).Pair(); // fawn.py:61 burrling
        s.Use("ear-1");
        s.Loft([V(-2.1f, 47.64f, 16.16f), V(-5.19f, 50.46f, 15.29f), V(-7.91f, 52.4f, 14.21f), V(-10.63f, 54.05f, 13.26f)], [1.08f, 2.34f, 2.4f, .18f], [.84f, .84f, .66f, .12f], roe, up: V(0, .36f, .94f)).Light(.02f); // fawn.py:63 burrling, painted there
        s.Use("flower");
        s.Loft([V(-6.71f, 56.44f, 15.43f), V(-7.87f, 56.9f, 15.17f), V(-8.73f, 57.31f, 14.34f)], [.42f, 1.01f, .42f], [.32f, .34f, .17f], blossom, up: V(-.59f, .12f, .8f)); // fawn.py:25 blossom
        s.Loft([V(-6.71f, 56.44f, 15.43f), V(-7.65f, 55.6f, 15.52f), V(-8.28f, 54.6f, 15.07f)], [.42f, 1.01f, .42f], [.32f, .34f, .17f], blossom, up: V(-.59f, .12f, .8f)); // fawn.py:25 blossom
        s.Loft([V(-6.71f, 56.44f, 15.43f), V(-6.56f, 55.55f, 16.32f), V(-6, 54.51f, 16.76f)], [.42f, 1.01f, .42f], [.32f, .34f, .17f], blossom, up: V(-.59f, .12f, .8f)); // fawn.py:25 blossom
        s.Loft([V(-6.71f, 56.44f, 15.43f), V(-6.1f, 56.82f, 16.48f), V(-5.04f, 57.16f, 17.08f)], [.42f, 1.01f, .42f], [.32f, .34f, .17f], blossom, up: V(-.59f, .12f, .8f)); // fawn.py:25 blossom
        s.Loft([V(-6.71f, 56.44f, 15.43f), V(-6.91f, 57.65f, 15.76f), V(-6.72f, 58.89f, 15.59f)], [.42f, 1.01f, .42f], [.32f, .34f, .17f], blossom, up: V(-.59f, .12f, .8f)); // fawn.py:25 blossom
        s.Loft([V(9.39f, 61.96f, 17.1f), V(8.47f, 62.33f, 18.05f), V(7.17f, 62.59f, 18.43f)], [.46f, 1.09f, .46f], [.34f, .36f, .18f], blossom, up: V(.39f, .2f, .9f)); // fawn.py:25 blossom
        s.Loft([V(9.39f, 61.96f, 17.1f), V(9.13f, 61.01f, 18.06f), V(8.55f, 59.83f, 18.45f)], [.46f, 1.09f, .46f], [.34f, .36f, .18f], blossom, up: V(.39f, .2f, .9f)); // fawn.py:25 blossom
        s.Loft([V(9.39f, 61.96f, 17.1f), V(10.46f, 61.16f, 17.45f), V(11.34f, 60.14f, 17.18f)], [.46f, 1.09f, .46f], [.34f, .36f, .18f], blossom, up: V(.39f, .2f, .9f)); // fawn.py:25 blossom
        s.Loft([V(9.39f, 61.96f, 17.1f), V(10.63f, 62.57f, 17.06f), V(11.68f, 63.09f, 16.36f)], [.46f, 1.09f, .46f], [.34f, .36f, .18f], blossom, up: V(.39f, .2f, .9f)); // fawn.py:25 blossom
        s.Loft([V(9.39f, 61.96f, 17.1f), V(9.4f, 63.3f, 17.43f), V(9.11f, 64.61f, 17.13f)], [.46f, 1.09f, .46f], [.34f, .36f, .18f], blossom, up: V(.39f, .2f, .9f)); // fawn.py:25 blossom
        s.Loft([V(5.69f, 57.4f, 22.98f), V(5.04f, 57.66f, 23.86f), V(4.03f, 57.83f, 24.31f)], [.37f, .89f, .37f], [.28f, .3f, .15f], blossom, up: V(.51f, .22f, .83f)); // fawn.py:25 blossom
        s.Loft([V(5.69f, 57.4f, 22.98f), V(5.62f, 56.61f, 23.78f), V(5.24f, 55.63f, 24.16f)], [.37f, .89f, .37f], [.28f, .3f, .15f], blossom, up: V(.51f, .22f, .83f)); // fawn.py:25 blossom
        s.Loft([V(5.69f, 57.4f, 22.98f), V(6.62f, 56.78f, 23.13f), V(7.33f, 55.99f, 22.8f)], [.37f, .89f, .37f], [.28f, .3f, .15f], blossom, up: V(.51f, .22f, .83f)); // fawn.py:25 blossom
        s.Loft([V(5.69f, 57.4f, 22.98f), V(6.65f, 57.94f, 22.81f), V(7.4f, 58.4f, 22.12f)], [.37f, .89f, .37f], [.28f, .3f, .15f], blossom, up: V(.51f, .22f, .83f)); // fawn.py:25 blossom
        s.Loft([V(5.69f, 57.4f, 22.98f), V(5.68f, 58.49f, 23.25f), V(5.36f, 59.54f, 23.05f)], [.37f, .89f, .37f], [.28f, .3f, .15f], blossom, up: V(.51f, .22f, .83f)); // fawn.py:25 blossom
        s.Use("ear1");
        s.Loft([V(2.1f, 47.64f, 16.16f), V(5.19f, 50.46f, 15.29f), V(7.91f, 52.96f, 14.27f), V(10.63f, 54.98f, 13.35f)], [1.08f, 2.34f, 2.4f, .18f], [.84f, .84f, .66f, .12f], roe, up: V(0, .36f, .94f)).Light(.02f); // fawn.py:63 burrling, painted there
        s.Use("fern00");
        s.Loft([V(.56f, 32.14f, 9.12f), V(3.02f, 31.7f, 8.79f), V(4.7f, 31.05f, 8.52f), V(5.08f, 28.65f, 8.16f), V(5.34f, 27.04f, 7.92f)], [.44f, 1.3f, .87f, 1.98f, 1.16f, 2.44f, 1.35f, 2.7f, 1.43f, 2.76f, 1.41f, 2.62f, 1.29f, 2.28f, 1.06f, 1.74f, .72f, .96f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.78f, .64f, .01f)).Light(-.02f); // fawn.py:22 frond, painted there
        s.Use("fern01");
        s.Loft([V(-.56f, 32.14f, 9.12f), V(-3.02f, 31.8f, 8.89f), V(-4.7f, 31.23f, 8.7f), V(-5.08f, 28.93f, 8.44f), V(-5.34f, 27.39f, 8.27f)], [.44f, 1.3f, .87f, 1.98f, 1.16f, 2.44f, 1.35f, 2.7f, 1.43f, 2.76f, 1.41f, 2.62f, 1.29f, 2.28f, 1.06f, 1.74f, .72f, .96f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(-.76f, .64f, .01f)).Light(-.02f); // fawn.py:22 frond, painted there
        s.Use("fern10");
        s.Loft([V(.46f, 32.94f, 5.52f), V(3.12f, 32.41f, 4.5f), V(4.96f, 31.68f, 3.67f), V(5.6f, 29.12f, 2.56f), V(6.03f, 27.41f, 1.82f)], [.48f, 1.42f, .94f, 2.15f, 1.26f, 2.65f, 1.46f, 2.93f, 1.55f, 3, 1.53f, 2.85f, 1.4f, 2.48f, 1.15f, 1.89f, .78f, 1.04f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.76f, .66f, .01f)).Light(.04f).Pair(); // fawn.py:22 frond, painted there
        s.Use("fern11");
        s.Use("fern20");
        s.Loft([V(.5f, 33.07f, 1.68f), V(2.81f, 32.76f, .01f), V(4.41f, 32.18f, -1.36f), V(4.9f, 29.65f, -3.18f), V(5.22f, 27.96f, -4.4f)], [.46f, 1.36f, .91f, 2.06f, 1.21f, 2.54f, 1.41f, 2.81f, 1.49f, 2.88f, 1.47f, 2.73f, 1.34f, 2.38f, 1.11f, 1.82f, .75f, 1, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.69f, .73f, .01f)).Light(-.02f).Pair(); // fawn.py:22 frond, painted there
        s.Use("fern21");
        s.Use("fern30");
        s.Loft([V(.22f, 32.38f, -3.12f), V(2.15f, 33.16f, -4.93f), V(3.5f, 33.42f, -6.42f), V(4.1f, 31.68f, -8.4f), V(4.5f, 30.52f, -9.72f)], [.39f, 1.13f, .76f, 1.72f, 1.01f, 2.12f, 1.17f, 2.34f, 1.24f, 2.4f, 1.23f, 2.28f, 1.12f, 1.98f, .92f, 1.51f, .63f, .84f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.51f, .87f, .01f)).Light(.04f); // fawn.py:22 frond, painted there
        s.Use("fern31");
        s.Loft([V(-.22f, 32.38f, -3.12f), V(-2.15f, 33.27f, -4.83f), V(-3.5f, 33.62f, -6.22f), V(-4.1f, 32, -8.08f), V(-4.5f, 30.92f, -9.32f)], [.39f, 1.13f, .76f, 1.72f, 1.01f, 2.12f, 1.17f, 2.34f, 1.24f, 2.4f, 1.23f, 2.28f, 1.12f, 1.98f, .92f, 1.51f, .63f, .84f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(-.49f, .87f, .01f)).Light(.04f); // fawn.py:22 frond, painted there
        s.Use("bib0");
        s.Loft([V(2.52f, 34.78f, 10.1f), V(3.94f, 32.12f, 9.14f), V(4.75f, 29.84f, 8.61f), V(4.7f, 26.45f, 8.74f), V(4.66f, 24.18f, 8.83f)], [.39f, 1.13f, .76f, 1.72f, 1.01f, 2.12f, 1.17f, 2.34f, 1.24f, 2.4f, 1.23f, 2.28f, 1.12f, 1.98f, .92f, 1.51f, .63f, .84f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.82f, .25f, -.58f)).Pair(); // fawn.py:22 frond, painted there
        s.Use("bib1");
        s.Loft([V(2.96f, 36.73f, 14.3f), V(4.63f, 34.17f, 14.81f), V(5.58f, 31.96f, 15.1f), V(5.51f, 28.66f, 15.03f), V(5.47f, 26.47f, 14.98f)], [.39f, 1.13f, .76f, 1.72f, 1.01f, 2.12f, 1.17f, 2.34f, 1.24f, 2.4f, 1.23f, 2.28f, 1.12f, 1.98f, .92f, 1.51f, .63f, .84f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.96f, .25f, .33f)).Light(.02f).Pair(); // fawn.py:22 frond, painted there
        s.Use("bib2");
        s.Loft([V(0, 34.78f, 15.82f), V(0, 32.29f, 17.44f), V(.01f, 30.14f, 18.34f), V(.01f, 26.93f, 18.12f), V(.01f, 24.78f, 17.98f)], [.39f, 1.13f, .76f, 1.72f, 1.01f, 2.12f, 1.17f, 2.34f, 1.24f, 2.4f, 1.23f, 2.28f, 1.12f, 1.98f, .92f, 1.51f, .63f, .84f, .12f], [.26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f, .26f], frond, up: V(.01f, .25f, 1.01f)); // fawn.py:22 frond, painted there
        s.Use("bib3");
        s.Use("bib4");
        s.Use("leg-1True");
        s.Loft([V(-3.4f, 20.16f, 6.46f), V(-3.32f, 15.54f, 7.2f), V(-3.24f, 11.52f, 7.94f)], [1.62f, 1.33f, 1.42f], [2.04f, 1.63f, 1.56f], roe, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(-3.24f, 11.52f, 7.94f), V(1.53f, 1.63f, 1.64f), roe).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(-3.24f, 11.52f, 7.94f), V(-3.24f, 7.74f, 7.15f), V(-3.24f, 3.96f, 6.36f)], [1.42f, .98f, 1.14f], [1.56f, 1.08f, 1.26f], roe, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(-3.24f, 3.96f, 6.36f), V(-3.29f, 1.86f, 7.54f)], [1.14f, 1.02f], [1.26f, 1.14f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg-1Trueh");
        s.Loft([V(-3.66f, 2.31f, 7.28f), V(-3.9f, .84f, 8.28f), V(-3.9f, .18f, 9.48f)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(-2.89f, 2.31f, 7.28f), V(-2.7f, .84f, 8.28f), V(-2.7f, .18f, 9.48f)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("leg-1False");
        s.Loft([V(-4.06f, 19.92f, -6.77f), V(-3.67f, 15.9f, -9.84f), V(-3.28f, 12.48f, -12.91f)], [1.68f, 1.38f, 1.34f], [2.4f, 1.92f, 1.62f], roe, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(-3.28f, 12.48f, -12.91f), V(1.45f, 1.55f, 1.7f), roe).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(-3.28f, 12.48f, -12.91f), V(-3.28f, 8.34f, -11.74f), V(-3.28f, 4.2f, -10.56f)], [1.34f, .98f, 1.14f], [1.62f, 1.08f, 1.26f], roe, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(-3.28f, 4.2f, -10.56f), V(-3.34f, 1.93f, -9.55f)], [1.14f, 1.02f], [1.26f, 1.14f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg-1Falseh");
        s.Loft([V(-3.71f, 2.42f, -9.77f), V(-3.97f, .84f, -8.88f), V(-3.97f, .18f, -7.68f)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(-2.94f, 2.42f, -9.77f), V(-2.77f, .84f, -8.88f), V(-2.77f, .18f, -7.68f)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("leg1True");
        s.Loft([V(3.4f, 20.16f, 6.96f), V(3.32f, 15.54f, 8.23f), V(3.24f, 11.52f, 9.5f)], [1.62f, 1.33f, 1.42f], [2.04f, 1.63f, 1.56f], roe, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(3.24f, 11.52f, 9.5f), V(1.53f, 1.63f, 1.64f), roe).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(3.24f, 11.52f, 9.5f), V(3.24f, 7.74f, 9.19f), V(3.24f, 3.96f, 8.88f)], [1.42f, .98f, 1.14f], [1.56f, 1.08f, 1.26f], roe, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(3.24f, 3.96f, 8.88f), V(3.29f, 1.86f, 10.06f)], [1.14f, 1.02f], [1.26f, 1.14f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg1Trueh");
        s.Loft([V(2.89f, 2.31f, 9.8f), V(2.7f, .84f, 10.8f), V(2.7f, .18f, 12)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(3.66f, 2.31f, 9.8f), V(3.9f, .84f, 10.8f), V(3.9f, .18f, 12)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("leg1False");
        s.Loft([V(4.06f, 19.92f, -7.67f), V(3.67f, 15.9f, -11.34f), V(3.28f, 12.48f, -15.01f)], [1.68f, 1.38f, 1.34f], [2.4f, 1.92f, 1.62f], roe, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(3.28f, 12.48f, -15.01f), V(1.45f, 1.55f, 1.7f), roe).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(3.28f, 12.48f, -15.01f), V(3.28f, 8.34f, -14.29f), V(3.28f, 4.2f, -13.56f)], [1.34f, .98f, 1.14f], [1.62f, 1.08f, 1.26f], roe, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(3.28f, 4.2f, -13.56f), V(3.34f, 1.93f, -12.55f)], [1.14f, 1.02f], [1.26f, 1.14f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg1Falseh");
        s.Loft([V(2.94f, 2.42f, -12.77f), V(2.77f, .84f, -11.88f), V(2.77f, .18f, -10.68f)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(3.71f, 2.42f, -12.77f), V(3.97f, .84f, -11.88f), V(3.97f, .18f, -10.68f)], [.84f, .9f, .42f], [.96f, 1.02f, .36f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("rest");
        s.Alone(s.Ball(V(2.87f, 45.46f, 19.98f), V(1.43f, 1.43f, 1.43f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(3.19f, 45.48f, 20.21f), V(1.21f, 1.14f, 1.21f), leaf_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(3.47f, 45.49f, 20.51f), V(.9f, .98f, .9f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(3.8f, 46.19f, 20.76f), V(.4f, .4f, .4f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(-1.36f, 48.03f, 17.32f), V(-2.96f, 52.07f, 15.74f), V(-6.37f, 55.84f, 14.62f), V(-8.41f, 60.24f, 16.31f), V(-7.85f, 64.52f, 19.22f)], [1.2f, .99f, .78f, .57f, .36f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(-2.5f, 51.12f, 16.14f), V(-3.87f, 53.01f, 20.05f), V(-4.78f, 56.18f, 22.61f)], [.86f, .56f, .26f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(-6.03f, 55.49f, 14.71f), V(-9.55f, 56.59f, 13.95f), V(-12.74f, 59.76f, 14.27f)], [.9f, .59f, .27f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(-8.19f, 59.37f, 15.85f), V(-5.69f, 61.42f, 13.69f), V(-5, 64.68f, 13.03f)], [.74f, .48f, .22f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(2.35f, 50.35f, 16.43f), V(4.2f, 49.8f, 17)], [.5f, .04f], null, bramble).Light(.16f).Pair()); // fawn.py:31 brow
        s.Alone(s.Loft([V(-4.78f, 54.43f, 14.98f), V(-3.41f, 55.74f, 15.61f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(-7.73f, 58.05f, 15.34f), V(-9.55f, 57.3f, 16.01f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(-8.41f, 61.75f, 17.2f), V(-10.12f, 62.2f, 17.25f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(-4.09f, 53.74f, 20.75f), V(-5.57f, 53.34f, 21.33f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(-10.46f, 57.28f, 13.9f), V(-10.8f, 55.55f, 14.1f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(-7.85f, 64.29f, 19.2f), V(-7.54f, 64.96f, 19.71f), V(-6.98f, 66.19f, 20.66f), V(-5.91f, 67.77f, 21.04f)], [.18f, 1.08f, 1.5f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(-.19f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(-12.74f, 59.65f, 14.26f), V(-13.36f, 60, 14.41f), V(-14.53f, 60.64f, 14.7f), V(-16.15f, 61.37f, 14.19f)], [.18f, 1.04f, 1.44f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(-.19f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(-4.78f, 56.07f, 22.6f), V(-5.2f, 56.37f, 23.17f), V(-6, 56.93f, 24.24f), V(-7.05f, 57.54f, 24.98f)], [.18f, .99f, 1.38f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(-.19f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(-5.69f, 55.36f, 14.82f), V(-5.33f, 55.91f, 14.55f), V(-4.66f, 56.91f, 14.03f), V(-3.41f, 58.15f, 12.12f)], [.18f, 1.04f, 1.44f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(-.19f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(-8.3f, 58.91f, 15.93f), V(-8.87f, 59.37f, 16.46f), V(-9.94f, 60.22f, 17.45f), V(-11.37f, 61.22f, 17.9f)], [.18f, .95f, 1.32f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(-.19f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Ball(V(-7.08f, 56.52f, 15.93f), V(.71f, .71f, .71f), burr).Light(.25f)); // fawn.py:26 blossom
        s.Alone(s.Ball(V(-10.92f, 58.13f, 14.61f), V(.96f, .96f, .96f), bug).Light(.05f)); // fawn.py:34 brow
        s.Alone(s.Loft([V(1.48f, 48.03f, 17.32f), V(3.21f, 52.4f, 15.77f), V(6.92f, 56.49f, 14.69f), V(9.15f, 61.28f, 16.41f), V(8.53f, 65.96f, 19.37f)], [1.2f, .99f, .78f, .57f, .36f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(2.72f, 51.37f, 16.16f), V(4.2f, 53.46f, 20.1f), V(5.19f, 56.93f, 22.68f)], [.86f, .56f, .26f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(6.55f, 56.11f, 14.78f), V(10.38f, 57.3f, 14.03f), V(13.84f, 60.74f, 14.37f)], [.9f, .59f, .27f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(8.9f, 60.34f, 15.94f), V(6.18f, 62.54f, 13.81f), V(5.44f, 66.08f, 13.17f)], [.74f, .48f, .22f], null, bramble).Light(.05f)); // fawn.py:29 lambda
        s.Alone(s.Loft([V(5.19f, 54.96f, 15.03f), V(3.71f, 56.39f, 15.67f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(8.4f, 58.9f, 15.43f), V(10.38f, 58.09f, 16.09f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(9.15f, 62.93f, 17.32f), V(11, 63.42f, 17.37f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(4.45f, 54.26f, 20.8f), V(6.06f, 53.83f, 21.38f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(11.37f, 58.05f, 13.98f), V(11.74f, 56.17f, 14.16f)], [.5f, .04f], null, bramble).Light(.16f)); // fawn.py:31 brow
        s.Alone(s.Loft([V(8.53f, 65.71f, 19.34f), V(8.2f, 66.43f, 19.87f), V(7.59f, 67.77f, 20.86f), V(6.43f, 69.5f, 21.21f)], [.18f, 1.08f, 1.5f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(.21f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(13.84f, 60.62f, 14.36f), V(14.53f, 61, 14.53f), V(15.8f, 61.7f, 14.84f), V(17.55f, 62.49f, 14.3f)], [.18f, 1.04f, 1.44f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(.21f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(5.19f, 56.81f, 22.67f), V(5.66f, 57.14f, 23.26f), V(6.52f, 57.75f, 24.34f), V(7.66f, 58.43f, 25.07f)], [.18f, .99f, 1.38f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(.21f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(6.18f, 55.97f, 14.89f), V(5.79f, 56.56f, 14.62f), V(5.06f, 57.64f, 14.13f), V(3.71f, 58.97f, 12.21f)], [.18f, 1.04f, 1.44f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(.21f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(9.02f, 59.83f, 16.02f), V(9.65f, 60.33f, 16.57f), V(10.8f, 61.27f, 17.59f), V(12.36f, 62.37f, 18.01f)], [.18f, .95f, 1.32f, .12f], [.14f, .3f, .36f, .12f], sprig, up: V(.21f, .3f, 1.04f)).Light(.02f)); // parts.py:17 leaf, painted there
        s.Alone(s.Ball(V(9.66f, 62.1f, 17.72f), V(.78f, .78f, .78f), burr).Light(.25f)); // fawn.py:26 blossom
        s.Alone(s.Ball(V(5.97f, 57.52f, 23.44f), V(.63f, .63f, .63f), burr).Light(.25f)); // fawn.py:26 blossom
        s.Alone(s.Ball(V(11.87f, 58.97f, 14.69f), V(.96f, .96f, .96f), bug).Light(.05f)); // fawn.py:34 brow
        s.Alone(s.Loft([V(0, 29.4f, -12.96f), V(0, 29.76f, -15.6f), V(0, 27.48f, -17.28f)], [1.2f, 1.74f, .36f], [.96f, 1.2f, .24f], cream)); // fawn.py:73 burrling
    }
}
