using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Burrling
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(7)] public static void Make(Sculpt s)
    {
        var fawn = new Coat(Stuff.Skin, 0xAC7244, 0x70432D, Gloss: 0); // 1F1213 38211D 523125 70432D 8E5937 AC7244 C88E58 DFAE75 F0CD98
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var leaf_eye = new Coat(Stuff.Ember, 0x86B83C, Gloss: 0, Glow: .9f); // 3F6A2C 3F6A2C 86B83C D5EF7A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var burr = new Coat(Stuff.Skin, 0x938740, 0x60572B, Gloss: 0); // 1A1710 332D1C 494123 60572B 786E35 938740 AFA24D C6BA66 DBD183
        var sprig = new Coat(Stuff.Skin, 0x5F8E3C, 0x336535, Gloss: 0); // 10211D 1D3F2C 265231 336535 467A38 5F8E3C 7EA441 9FBA52 C3D069
        var bug = new Coat(Stuff.Skin, 0xD64F33, 0xAA2A28, Gloss: .5f); // 2A0C14 6E1620 8C1F24 AA2A28 C33B2D D64F33 E76A43 F48A5E FFAB7A
        var nose = new Coat(Stuff.Skin, 0x43353C, 0x292027, Gloss: .5f); // 0D0A0E 19131A 211920 292027 352A30 43353C 56474C 705F63 8C7A7C
        var cream = new Coat(Stuff.Skin, 0xD5B590, 0xA98162, Gloss: 0); // 3A231F 6F4A3A 8D654D A98162 C09C79 D5B590 E5CCA7 F0DEBC F8ECD0
        var hoofy = new Coat(Stuff.Horn, 0x4B3937, 0x322528, Gloss: .2f); // 100C10 1F171B 281E21 322528 3E2E2F 4B3937 5B4642 6E574F 83695D

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 23.1f, -11.5f), V(0, 23.4f, -9.2f), V(0, 22.6f, -4.5f), V(0, 22.3f, 1.5f), V(0, 22.6f, 6.5f), V(0, 22.8f, 9.8f)], [1.6f, 3.7f, 3.5f, 4.15f, 3.7f, 2], [2.2f, 4.4f, 4, 4.9f, 4.7f, 3], fawn, sq: 2.15f); // fawn.py:51 burrling, painted there
        s.Loft([V(0, 23.3f, 6.6f), V(0, 24.1f, 9), V(0, 30.19f, 12.07f), V(0, 35.18f, 11.96f)], [3, 2.9f, 2.2f, 2], [4.4f, 3.9f, 2.7f, 2.3f], fawn, up: V(0, .7f, -.7f)); // fawn.py:56 burrling, painted there
        s.Loft([V(-2.7f, 23.6f, 6.6f), V(-2.76f, 19.44f, 6.05f), V(-2.83f, 16.3f, 5.38f)], [1.6f, 2, 1.35f], [2.4f, 3, 1.7f], fawn, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Loft([V(-2.6f, 24.7f, -8.2f), V(-2.95f, 19.95f, -7.05f), V(-3.38f, 16.1f, -5.64f)], [1.68f, 2.1f, 1.4f], [2.8f, 3.5f, 2], fawn, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Loft([V(2.7f, 23.6f, 6.6f), V(2.76f, 19.43f, 6.24f), V(2.83f, 16.3f, 5.8f)], [1.6f, 2, 1.35f], [2.4f, 3, 1.7f], fawn, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Loft([V(2.6f, 24.7f, -8.2f), V(2.95f, 19.95f, -7.39f), V(3.38f, 16.1f, -6.39f)], [1.68f, 2.1f, 1.4f], [2.8f, 3.5f, 2], fawn, up: V(0, .01f, 1)).Light(.02f); // parts.py:25 bone
        s.Use("head");
        s.Loft([V(0, 36.06f, 10), V(0, 36.46f, 12.77f), V(0, 35.83f, 15.66f), V(0, 34.34f, 18.69f), V(0, 33.4f, 21.21f), V(0, 33.26f, 22.1f)], [1.7f, 3.3f, 3.1f, 1.85f, 1.45f, .8f], [1.8f, 3.1f, 2.95f, 1.9f, 1.45f, .8f], fawn, sq: 2.2f); // fawn.py:58 burrling, painted there
        s.Loft([V(1.92f, 37.61f, 14.36f), V(2.96f, 37.6f, 15.61f), V(2.66f, 36.47f, 17.2f)], [.4f, .52f, .2f], [.3f, .36f, .15f], fawn).Light(.14f).Pair(); // fawn.py:61 burrling
        s.Use("ear-1");
        s.Loft([V(-1.92f, 38.12f, 12.14f), V(-4.75f, 40.7f, 11.34f), V(-7.23f, 42.47f, 10.36f), V(-9.72f, 43.97f, 9.48f)], [.9f, 1.95f, 2, .15f], [.7f, .7f, .55f, .1f], fawn, up: V(0, .36f, .94f)).Light(.02f); // fawn.py:63 burrling, painted there
        s.Use("ear1");
        s.Loft([V(1.92f, 38.12f, 12.14f), V(4.75f, 40.7f, 11.34f), V(7.23f, 42.98f, 10.41f), V(9.72f, 44.83f, 9.57f)], [.9f, 1.95f, 2, .15f], [.7f, .7f, .55f, .1f], fawn, up: V(0, .36f, .94f)).Light(.02f); // fawn.py:63 burrling, painted there
        s.Use("burr1");
        s.Ball(V(3.49f, 26.53f, -7.6f), V(1.57f, 1.57f, 1.57f), burr); // fawn.py:17 burr
        s.Loft([V(3.91f, 27.53f, -7.2f), V(4.42f, 28.74f, -6.71f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.58f, 27.17f, -7.29f), V(1.47f, 27.94f, -6.91f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.78f, 27.3f, -7.12f), V(1.92f, 28.24f, -6.53f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.04f, 26.59f, -6.58f), V(4.7f, 26.65f, -5.35f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.54f, 26.32f, -8.22f), V(1.39f, 26.07f, -8.98f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.53f, 26.6f, -8.11f), V(5.79f, 26.68f, -8.72f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.4f, 26.17f, -7.59f), V(1.06f, 25.73f, -7.57f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.3f, 27.43f, -6.9f), V(3.07f, 28.52f, -6.05f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.55f, 25.87f, -7.66f), V(1.4f, 25.07f, -7.74f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.56f, 27.01f, -7.12f), V(1.42f, 27.58f, -6.53f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.5f, 26, -7.78f), V(5.73f, 25.36f, -8)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.55f, 26.87f, -7.26f), V(5.82f, 27.27f, -6.84f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.15f, 25.44f, -7.49f), V(2.74f, 24.1f, -7.35f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.58f, 25.53f, -8.16f), V(3.69f, 24.3f, -8.84f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.41f, 25.39f, -7.72f), V(3.3f, 24, -7.86f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.71f, 26.61f, -8.73f), V(3.97f, 26.71f, -10.11f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.11f, 27.45f, -7.27f), V(4.85f, 28.57f, -6.87f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.71f, 27.23f, -8.08f), V(1.76f, 28.08f, -8.66f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.1f, 25.79f, -6.96f), V(4.85f, 24.88f, -6.19f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.48f, 25.41f, -7.88f), V(3.45f, 24.05f, -8.22f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.55f, 26.84f, -8.71f), V(3.63f, 27.22f, -10.06f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.44f, 26.72f, -8.04f), V(1.17f, 26.95f, -8.58f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.64f, 27.01f, -8.64f), V(3.82f, 27.59f, -9.9f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.72f, 27.63f, -7.87f), V(4, 28.97f, -8.19f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(2.67f, 27.3f, -7.34f), V(1.67f, 28.23f, -7.03f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.08f, 26.31f, -8.57f), V(4.79f, 26.03f, -9.75f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.35f, 25.96f, -6.61f), V(3.18f, 25.27f, -5.4f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.6f, 25.61f, -8.28f), V(3.74f, 24.48f, -9.1f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.29f, 27.14f, -8.18f), V(5.25f, 27.88f, -8.87f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.49f, 27.33f, -6.76f), V(3.49f, 28.3f, -5.75f)], [.33f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Use("burr2");
        s.Ball(V(4.42f, 25.71f, 5.6f), V(1.66f, 1.66f, 1.66f), burr); // fawn.py:17 burr
        s.Loft([V(4.75f, 24.78f, 4.87f), V(5.16f, 23.66f, 3.98f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.5f, 26.39f, 6.03f), V(2.38f, 27.22f, 6.56f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.97f, 26.78f, 5.99f), V(3.42f, 28.08f, 6.46f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.84f, 26.74f, 5.27f), V(3.13f, 27.98f, 4.88f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4, 24.71f, 6.17f), V(3.5f, 23.5f, 6.87f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.27f, 26.52f, 4.7f), V(4.09f, 27.51f, 3.6f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.54f, 24.82f, 6.44f), V(4.7f, 23.75f, 7.45f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.83f, 26.43f, 6.5f), V(5.33f, 27.31f, 7.59f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.91f, 26.11f, 6.64f), V(3.29f, 26.59f, 7.9f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.71f, 24.96f, 4.95f), V(2.84f, 24.04f, 4.15f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(5.17f, 25.82f, 6.56f), V(6.08f, 25.96f, 7.73f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(5.52f, 26.03f, 6.03f), V(6.85f, 26.42f, 6.56f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.27f, 26.45f, 4.64f), V(4.1f, 27.35f, 3.46f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.14f, 25.87f, 6.78f), V(3.81f, 26.06f, 8.22f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.77f, 24.79f, 5.12f), V(2.98f, 23.67f, 4.54f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(5.13f, 25.54f, 6.58f), V(6, 25.33f, 7.77f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.47f, 26.28f, 6.12f), V(2.32f, 26.98f, 6.76f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.49f, 25.81f, 6.39f), V(2.37f, 25.93f, 7.36f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.46f, 26.18f, 6.73f), V(4.51f, 26.76f, 8.1f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.81f, 25.31f, 4.51f), V(5.28f, 24.83f, 3.18f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(5.55f, 25.37f, 5.29f), V(6.93f, 24.95f, 4.91f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.32f, 26.34f, 4.56f), V(4.19f, 27.12f, 3.29f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.82f, 24.75f, 6.07f), V(3.09f, 23.59f, 6.64f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.48f, 26.93f, 5.59f), V(4.55f, 28.42f, 5.58f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.39f, 26.37f, 5.49f), V(2.15f, 27.17f, 5.37f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.76f, 25.25f, 6.52f), V(2.96f, 24.68f, 7.65f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(5.13f, 26.54f, 5.05f), V(5.99f, 27.55f, 4.38f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.67f, 26.67f, 5.49f), V(2.77f, 27.85f, 5.35f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(3.64f, 25.57f, 4.67f), V(2.69f, 25.4f, 3.53f)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(4.58f, 26.69f, 4.88f), V(4.78f, 27.87f, 4)], [.35f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Use("burr3");
        s.Ball(V(-4.08f, 25.98f, -1.6f), V(1.52f, 1.52f, 1.52f), burr); // fawn.py:17 burr
        s.Loft([V(-3.39f, 25.11f, -1.46f), V(-2.54f, 24.06f, -1.29f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.92f, 25.31f, -1.92f), V(-5.94f, 24.5f, -2.31f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-5.1f, 25.86f, -2.04f), V(-6.35f, 25.72f, -2.57f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.97f, 26.05f, -1.72f), V(-1.62f, 26.14f, -1.86f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.32f, 25.39f, -2.52f), V(-4.62f, 24.68f, -3.64f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.74f, 26.79f, -2), V(-5.54f, 27.78f, -2.49f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.98f, 25.75f, -1.57f), V(-1.65f, 25.47f, -1.54f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.07f, 26.33f, -1.93f), V(-1.84f, 26.77f, -2.33f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.18f, 26.28f, -.53f), V(-4.3f, 26.64f, .78f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.36f, 25.72f, -.55f), V(-4.71f, 25.41f, .73f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.85f, 25.72f, -.83f), V(-5.79f, 25.41f, .1f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.35f, 26.09f, -.76f), V(-2.46f, 26.23f, .26f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-5.08f, 26.34f, -1.94f), V(-6.3f, 26.78f, -2.35f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-5.1f, 26.15f, -1.17f), V(-6.34f, 26.35f, -.65f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.51f, 24.94f, -1.57f), V(-5.03f, 23.69f, -1.54f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.12f, 26.97f, -1.07f), V(-4.16f, 28.17f, -.44f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.89f, 27.06f, -1.8f), V(-3.66f, 28.38f, -2.04f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.91f, 26.51f, -1.07f), V(-5.93f, 27.15f, -.43f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.36f, 24.94f, -1.3f), V(-4.71f, 23.68f, -.93f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-5.14f, 26.27f, -1.39f), V(-6.43f, 26.63f, -1.14f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-5.04f, 26.01f, -2.17f), V(-6.22f, 26.06f, -2.86f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.72f, 25.01f, -2.03f), V(-3.28f, 23.84f, -2.56f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.77f, 26.49f, -2.55f), V(-3.39f, 27.1f, -3.7f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.73f, 26.41f, -2.4f), V(-5.53f, 26.93f, -3.37f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.2f, 25.32f, -1.4f), V(-2.12f, 24.51f, -1.16f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.75f, 26.88f, -1.61f), V(-5.56f, 27.97f, -1.63f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.25f, 25.19f, -.83f), V(-4.46f, 24.23f, .11f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.54f, 26.52f, -.78f), V(-2.88f, 27.18f, .21f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.72f, 25.32f, -2.43f), V(-3.28f, 24.51f, -3.43f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.49f, 26.69f, -2.36f), V(-5, 27.55f, -3.28f)], [.32f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Use("burr4");
        s.Ball(V(-3.37f, 26.67f, 6.6f), V(1.33f, 1.33f, 1.33f), burr); // fawn.py:17 burr
        s.Loft([V(-3.73f, 26.57f, 7.51f), V(-4.16f, 26.46f, 8.61f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.01f, 25.76f, 6.6f), V(-2.56f, 24.66f, 6.59f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.72f, 26.75f, 5.69f), V(-4.15f, 26.86f, 4.58f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.22f, 26.81f, 7.56f), V(-3.04f, 26.99f, 8.72f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.18f, 26.98f, 5.69f), V(-2.94f, 27.36f, 4.59f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.67f, 26.08f, 6.94f), V(-1.82f, 25.35f, 7.36f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.65f, 25.92f, 6.04f), V(-3.99f, 25, 5.36f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.21f, 27.15f, 6.46f), V(-5.24f, 27.73f, 6.29f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.75f, 25.91f, 6.6f), V(-2, 24.98f, 6.6f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.73f, 26.98f, 5.74f), V(-4.17f, 27.36f, 4.71f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.59f, 26.8f, 5.65f), V(-3.86f, 26.97f, 4.51f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.69f, 26.79f, 7.29f), V(-1.86f, 26.94f, 8.14f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.78f, 26.06f, 6.11f), V(-2.06f, 25.33f, 5.51f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.54f, 27.31f, 7.32f), V(-3.75f, 28.08f, 8.2f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.94f, 26.19f, 5.96f), V(-4.62f, 25.6f, 5.19f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.26f, 26.31f, 6.4f), V(-5.34f, 25.87f, 6.16f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.43f, 26.44f, 6.47f), V(-1.28f, 26.16f, 6.31f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.97f, 25.84f, 6.28f), V(-2.48f, 24.82f, 5.89f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.36f, 27.17f, 5.76f), V(-3.35f, 27.77f, 4.73f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.43f, 26.43f, 6.72f), V(-1.28f, 26.13f, 6.86f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.82f, 27.1f, 7.29f), V(-2.15f, 27.62f, 8.12f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.9f, 26.62f, 7.46f), V(-2.33f, 26.55f, 8.5f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.93f, 27.35f, 6.17f), V(-4.6f, 28.17f, 5.64f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.88f, 27.5f, 6.54f), V(-4.5f, 28.52f, 6.48f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.89f, 27.49f, 6.45f), V(-4.52f, 28.48f, 6.28f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-2.61f, 26.08f, 6.42f), V(-1.69f, 25.36f, 6.21f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.98f, 25.98f, 6.25f), V(-4.71f, 25.15f, 5.82f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.4f, 26.98f, 7.53f), V(-3.44f, 27.35f, 8.66f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-4.02f, 27.3f, 6.22f), V(-4.8f, 28.07f, 5.76f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Loft([V(-3.44f, 25.98f, 5.91f), V(-3.53f, 25.14f, 5.07f)], [.28f, .03f], null, burr).Light(.05f); // fawn.py:18 burr
        s.Use("leg-1True");
        s.Loft([V(-2.83f, 16.8f, 5.38f), V(-2.77f, 12.95f, 6), V(-2.7f, 9.6f, 6.62f)], [1.35f, 1.11f, 1.18f], [1.7f, 1.36f, 1.3f], fawn, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(-2.7f, 9.6f, 6.62f), V(1.27f, 1.36f, 1.36f), fawn).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(-2.7f, 9.6f, 6.62f), V(-2.7f, 6.45f, 5.96f), V(-2.7f, 3.3f, 5.3f)], [1.18f, .82f, .95f], [1.3f, .9f, 1.05f], fawn, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(-2.7f, 3.3f, 5.3f), V(-2.74f, 1.55f, 6.28f)], [.95f, .85f], [1.05f, .95f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg-1Trueh");
        s.Loft([V(-3.05f, 1.93f, 6.07f), V(-3.25f, .7f, 6.9f), V(-3.25f, .15f, 7.9f)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(-2.41f, 1.93f, 6.07f), V(-2.25f, .7f, 6.9f), V(-2.25f, .15f, 7.9f)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("leg-1False");
        s.Loft([V(-3.38f, 16.6f, -5.64f), V(-3.05f, 13.25f, -8.2f), V(-2.73f, 10.4f, -10.76f)], [1.4f, 1.15f, 1.12f], [2, 1.6f, 1.35f], fawn, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(-2.73f, 10.4f, -10.76f), V(1.21f, 1.29f, 1.42f), fawn).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(-2.73f, 10.4f, -10.76f), V(-2.73f, 6.95f, -9.78f), V(-2.73f, 3.5f, -8.8f)], [1.12f, .82f, .95f], [1.35f, .9f, 1.05f], fawn, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(-2.73f, 3.5f, -8.8f), V(-2.78f, 1.61f, -7.96f)], [.95f, .85f], [1.05f, .95f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg-1Falseh");
        s.Loft([V(-3.09f, 2.02f, -8.14f), V(-3.31f, .7f, -7.4f), V(-3.31f, .15f, -6.4f)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(-2.45f, 2.02f, -8.14f), V(-2.31f, .7f, -7.4f), V(-2.31f, .15f, -6.4f)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("leg1True");
        s.Loft([V(2.83f, 16.8f, 5.8f), V(2.77f, 12.95f, 6.86f), V(2.7f, 9.6f, 7.92f)], [1.35f, 1.11f, 1.18f], [1.7f, 1.36f, 1.3f], fawn, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(2.7f, 9.6f, 7.92f), V(1.27f, 1.36f, 1.36f), fawn).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(2.7f, 9.6f, 7.92f), V(2.7f, 6.45f, 7.66f), V(2.7f, 3.3f, 7.4f)], [1.18f, .82f, .95f], [1.3f, .9f, 1.05f], fawn, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(2.7f, 3.3f, 7.4f), V(2.74f, 1.55f, 8.38f)], [.95f, .85f], [1.05f, .95f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg1Trueh");
        s.Loft([V(2.41f, 1.92f, 8.17f), V(2.25f, .7f, 9), V(2.25f, .15f, 10)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(3.05f, 1.92f, 8.17f), V(3.25f, .7f, 9), V(3.25f, .15f, 10)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("leg1False");
        s.Loft([V(3.38f, 16.6f, -6.39f), V(3.06f, 13.25f, -9.45f), V(2.73f, 10.4f, -12.51f)], [1.4f, 1.15f, 1.12f], [2, 1.6f, 1.35f], fawn, up: V(0, .01f, 1)); // parts.py:25 bone
        s.Ball(V(2.73f, 10.4f, -12.51f), V(1.21f, 1.29f, 1.42f), fawn).Light(.04f); // fawn.py:89 burrling
        s.Loft([V(2.73f, 10.4f, -12.51f), V(2.73f, 6.95f, -11.9f), V(2.73f, 3.5f, -11.3f)], [1.12f, .82f, .95f], [1.35f, .9f, 1.05f], fawn, up: V(0, .01f, 1)).Light(-.04f); // parts.py:25 bone, painted there
        s.Loft([V(2.73f, 3.5f, -11.3f), V(2.78f, 1.61f, -10.46f)], [.95f, .85f], [1.05f, .95f], cream, up: V(0, .01f, 1)).Light(-.08f); // parts.py:25 bone
        s.Use("leg1Falseh");
        s.Loft([V(2.45f, 2.01f, -10.64f), V(2.31f, .7f, -9.9f), V(2.31f, .15f, -8.9f)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Loft([V(3.09f, 2.01f, -10.64f), V(3.31f, .7f, -9.9f), V(3.31f, .15f, -8.9f)], [.7f, .75f, .35f], [.8f, .85f, .3f], hoofy, up: V(0, 1, .3f)); // fawn.py:91 burrling
        s.Use("rest");
        s.Alone(s.Ball(V(2.62f, 36.12f, 15.63f), V(1.35f, 1.35f, 1.35f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(2.93f, 36.14f, 15.84f), V(1.15f, 1.07f, 1.15f), leaf_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(3.19f, 36.15f, 16.13f), V(.85f, .92f, .85f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(3.5f, 36.81f, 16.37f), V(.37f, .37f, .37f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(1.19f, 38.58f, 13.21f), V(1.47f, 40.3f, 13.04f), V(1.92f, 41.54f, 13.16f)], [.62f, .5f, .3f], null, burr).Pair()); // fawn.py:65 burrling
        s.Alone(s.Loft([V(-1.86f, 41.31f, 13.14f), V(-1.97f, 41.97f, 13.16f), V(-2.18f, 43.18f, 13.18f), V(-2.49f, 45.15f, 12.28f)], [.15f, .76f, 1.05f, .1f], [.12f, .25f, .3f, .1f], sprig, up: V(.01f, -.1f, 1.01f)).Light(.06f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(1.86f, 41.31f, 13.14f), V(2.13f, 41.92f, 13.56f), V(2.63f, 43.07f, 14.33f), V(3.39f, 44.92f, 14.53f)], [.15f, .76f, 1.05f, .1f], [.12f, .25f, .3f, .1f], sprig, up: V(.01f, -.1f, 1.01f)).Light(.06f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(.39f, 27.42f, 3), V(1.19f, 27.22f, 2.44f), V(2.68f, 26.84f, 1.4f), V(4.2f, 25.2f, -.2f)], [.15f, 1.66f, 2.3f, .1f], [.12f, .25f, .3f, .1f], sprig, up: V(.6f, .81f, .01f)).Light(.03f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(-.4f, 27.4f, 1), V(-1.15f, 27.18f, .37f), V(-2.55f, 26.76f, -.8f), V(-3.92f, 25.03f, -2.6f)], [.15f, 1.58f, 2.2f, .1f], [.12f, .25f, .3f, .1f], sprig, up: V(-.58f, .81f, .01f)).Light(.03f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(0, 26.84f, -3), V(.71f, 26.81f, -3.59f), V(2.04f, 26.75f, -4.7f), V(3.5f, 25.61f, -6.4f)], [.15f, 1.66f, 2.3f, .1f], [.12f, .25f, .3f, .1f], sprig, up: V(.49f, .88f, .01f)).Light(.08f)); // parts.py:17 leaf, painted there
        s.Alone(s.Loft([V(-.34f, 26.64f, -5), V(-1.05f, 26.62f, -5.63f), V(-2.35f, 26.58f, -6.8f), V(-3.7f, 25.51f, -8.6f)], [.15f, 1.44f, 2, .1f], [.12f, .25f, .3f, .1f], sprig, up: V(-.53f, .84f, .01f)).Light(.06f)); // parts.py:17 leaf, painted there
        s.Alone(s.Ball(V(0, 27.22f, -9.6f), V(1, .75f, 1.2f), bug)); // fawn.py:72 burrling
        s.Alone(s.Ball(V(0, 27.17f, -8.45f), V(.55f, .5f, .5f), nose)); // fawn.py:72 burrling
        s.Alone(s.Loft([V(0, 24.5f, -10.8f), V(0, 24.8f, -13), V(0, 22.9f, -14.4f)], [1, 1.45f, .3f], [.8f, 1, .2f], cream)); // fawn.py:73 burrling
    }
}
