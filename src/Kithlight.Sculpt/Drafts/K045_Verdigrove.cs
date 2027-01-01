using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Verdigrove
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(45)] public static void Make(Sculpt s)
    {
        var patina = new Coat(Stuff.Skin, 0x68B29B, 0x35786D, Gloss: .25f); // 0C1F20 1B423F 275C56 35786D 4A9684 68B29B 8FCDB5 B8E4CD E0F6E4
        var oldcopper = new Coat(Stuff.Metal, 0xB56D41, 0x814429, Gloss: .35f); // 20100F 4A241A 653321 814429 9C5734 B56D41 CC8552 DFA16E EFBF90
        var undergrowth = new Coat(Stuff.Skin, 0x21462B, 0x173323, Gloss: 0); // 081410 0F241A 132B1E 173323 1B3C27 21462B 27512F 2F5D34 386A38
        var growth = new Coat(Stuff.Skin, 0x639C3B, 0x31642B, Gloss: 0); // 0B1A12 17351D 224B24 31642B 468032 639C3B 85B849 ABD264 D2E88C
        var sprout = new Coat(Stuff.Skin, 0x9BC346, 0x61912C, Gloss: 0); // 142412 33591F 487525 61912C 7DAC34 9BC346 B9D760 D3E886 ECF6B0
        var daybloom = new Coat(Stuff.Petal, 0xEE879B, 0xD15076, Gloss: 0); // 4A1030 9C2C54 B73D65 D15076 E36A88 EE879B F7A3AE FCC0C1 FFDCD4
        var bloomheart = new Coat(Stuff.Ember, 0xFCDE7D, Gloss: 0, Glow: .9f); // 6A3C14 D89428 EFBE4A FCDE7D FFF4B8
        var rootwood = new Coat(Stuff.Bark, 0x9A7A54, 0x624732, Gloss: 0); // 170F10 33231D 493327 624732 7E5F41 9A7A54 B7996C D2B88B E8D6AC
        var grovepit = new Coat(Stuff.Skin, 0x172019, 0x0C120E, Gloss: 0); // 070A08 0C120E 172019 25322A
        var groveeye = new Coat(Stuff.Ember, 0xF4BC4F, Gloss: 0, Glow: .9f); // 3A2008 B06C14 D9941E F4BC4F FFE48C
        var grovemoss = new Coat(Stuff.Moss, 0x78953A, 0x486928, Gloss: 0); // 101C10 26401C 365422 486928 5F7F2F 78953A 93A94B AEBD64 C8D080

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("basin");
        s.Loft([V(0, 8.8f, 0), V(0, 9.68f, 0), V(0, 12.32f, 0), V(0, 14.78f, 0), V(0, 16.02f, 0), V(0, 16.72f, 0)], [4.4f, 7.57f, 10.38f, 11.09f, 11.79f, 11.62f], null, patina, up: V(0, 0, 1)); // verdigrove.py:35 cage, painted there
        s.Use("lip");
        s.Loft([V(0, 16.37f, 11.62f), V(1.52f, 16.37f, 11.52f), V(3.01f, 16.37f, 11.22f), V(4.45f, 16.37f, 10.73f), V(5.81f, 16.37f, 10.06f), V(7.07f, 16.37f, 9.22f), V(8.21f, 16.37f, 8.21f), V(9.22f, 16.37f, 7.07f), V(10.06f, 16.37f, 5.81f), V(10.73f, 16.37f, 4.45f), V(11.22f, 16.37f, 3.01f), V(11.52f, 16.37f, 1.52f), V(11.62f, 16.37f, 0), V(11.52f, 16.37f, -1.52f), V(11.22f, 16.37f, -3.01f), V(10.73f, 16.37f, -4.45f), V(10.06f, 16.37f, -5.81f), V(9.22f, 16.37f, -7.07f), V(8.21f, 16.37f, -8.21f), V(7.07f, 16.37f, -9.22f), V(5.81f, 16.37f, -10.06f), V(4.45f, 16.37f, -10.73f), V(3.01f, 16.37f, -11.22f), V(1.52f, 16.37f, -11.52f), V(0, 16.37f, -11.62f), V(-1.52f, 16.37f, -11.52f), V(-3.01f, 16.37f, -11.22f), V(-4.45f, 16.37f, -10.73f), V(-5.81f, 16.37f, -10.06f), V(-7.07f, 16.37f, -9.22f), V(-8.21f, 16.37f, -8.21f), V(-9.22f, 16.37f, -7.07f), V(-10.06f, 16.37f, -5.81f), V(-10.73f, 16.37f, -4.45f), V(-11.22f, 16.37f, -3.01f), V(-11.52f, 16.37f, -1.52f), V(-11.62f, 16.37f, 0), V(-11.52f, 16.37f, 1.52f), V(-11.22f, 16.37f, 3.01f), V(-10.73f, 16.37f, 4.45f), V(-10.06f, 16.37f, 5.81f), V(-9.22f, 16.37f, 7.07f), V(-8.21f, 16.37f, 8.21f), V(-7.07f, 16.37f, 9.22f), V(-5.81f, 16.37f, 10.06f), V(-4.45f, 16.37f, 10.73f), V(-3.01f, 16.37f, 11.22f), V(-1.52f, 16.37f, 11.52f), V(0, 16.37f, 11.62f)], [1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f, 1.01f], null, oldcopper); // verdigrove.py:36 lambda
        s.Use("mass");
        s.Loft([V(0, 16.72f, 0), V(0, 19.89f, 0), V(0, 24.29f, 0), V(0, 28.69f, 0), V(0, 32.56f, 0), V(0, 35.38f, 0), V(0, 36.96f, 0)], [8.98f, 10.03f, 10.21f, 9.5f, 7.22f, 4.22f, .26f], null, growth, up: V(0, 0, 1)).Light(-.12f); // verdigrove.py:40 cage, painted there
        s.Use("rib0");
        s.Loft([V(0, 28.34f, 11.45f), V(0, 30.21f, 10.55f), V(0, 32.09f, 9.65f), V(0, 33.97f, 7.92f), V(0, 35.85f, 6.09f), V(0, 37.72f, 3.64f), V(0, 39.6f, 1.5f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(0, 0, 1)).Light(.05f); // verdigrove.py:48 cage
        s.Use("rib1");
        s.Loft([V(5.76f, 16.37f, 9.98f), V(5.88f, 18.48f, 10.19f), V(6.01f, 20.59f, 10.4f), V(6.11f, 22.7f, 10.58f), V(6, 24.82f, 10.4f), V(5.9f, 26.93f, 10.21f), V(5.56f, 29.04f, 9.62f), V(5.05f, 31.15f, 8.75f), V(4.29f, 33.26f, 7.44f), V(3.29f, 35.38f, 5.7f), V(1.97f, 37.49f, 3.42f), V(.75f, 39.6f, 1.3f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(.5f, 0, .87f)).Light(.05f).Pair(); // verdigrove.py:48 cage
        s.Use("rib2");
        s.Loft([V(9.98f, 16.37f, 5.76f), V(10.19f, 18.48f, 5.88f), V(10.4f, 20.59f, 6.01f), V(10.58f, 22.7f, 6.11f), V(10.4f, 24.82f, 6), V(10.21f, 26.93f, 5.9f), V(9.62f, 29.04f, 5.56f), V(8.75f, 31.15f, 5.05f), V(7.44f, 33.26f, 4.29f), V(5.7f, 35.38f, 3.29f), V(3.42f, 37.49f, 1.97f), V(1.3f, 39.6f, .75f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(.87f, 0, .5f)).Light(.05f).Pair(); // verdigrove.py:48 cage
        s.Use("rib3");
        s.Loft([V(11.53f, 16.37f, 0), V(11.77f, 18.48f, 0), V(12.01f, 20.59f, 0), V(12.21f, 22.7f, 0), V(12, 24.82f, 0), V(11.79f, 26.93f, 0), V(11.11f, 29.04f, 0), V(10.1f, 31.15f, 0), V(8.59f, 33.26f, 0), V(6.58f, 35.38f, 0), V(3.95f, 37.49f, 0), V(1.5f, 39.6f, 0)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(1, 0, 0)).Light(.05f).Pair(); // verdigrove.py:48 cage
        s.Use("scr3");
        s.Loft([V(12.37f, 23.76f, -.25f), V(12.07f, 24.99f, -2.07f), V(11.72f, 26.58f, -2.99f), V(11.83f, 27.63f, -1.91f), V(12.02f, 27.02f, -.84f), V(12.06f, 26.14f, -1.33f)], [.35f, .37f, .35f, .33f, .3f, .18f], null, patina).Pair(); // verdigrove.py:49 cage
        s.Use("scl3");
        s.Loft([V(12.37f, 23.76f, .25f), V(12.07f, 24.99f, 2.07f), V(11.72f, 26.58f, 2.99f), V(11.83f, 27.63f, 1.91f), V(12.02f, 27.02f, .84f), V(12.06f, 26.14f, 1.33f)], [.35f, .37f, .35f, .33f, .3f, .18f], null, patina).Pair(); // verdigrove.py:49 cage
        s.Use("rib4");
        s.Loft([V(9.98f, 16.37f, -5.76f), V(10.19f, 18.48f, -5.88f), V(10.4f, 20.59f, -6.01f), V(10.58f, 22.7f, -6.11f), V(10.4f, 24.82f, -6), V(10.21f, 26.93f, -5.9f), V(9.62f, 29.04f, -5.56f), V(8.75f, 31.15f, -5.05f), V(7.44f, 33.26f, -4.29f), V(5.7f, 35.38f, -3.29f), V(3.42f, 37.49f, -1.97f), V(1.3f, 39.6f, -.75f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(.87f, 0, -.5f)).Light(.05f).Pair(); // verdigrove.py:48 cage
        s.Use("rib5");
        s.Loft([V(5.76f, 16.37f, -9.98f), V(5.88f, 18.48f, -10.19f), V(6.01f, 20.59f, -10.4f), V(6.11f, 22.7f, -10.58f), V(6, 24.82f, -10.4f), V(5.9f, 26.93f, -10.21f), V(5.56f, 29.04f, -9.62f), V(5.05f, 31.15f, -8.75f), V(4.29f, 33.26f, -7.44f), V(3.29f, 35.38f, -5.7f), V(1.97f, 37.49f, -3.42f), V(.75f, 39.6f, -1.3f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(.5f, 0, -.87f)).Light(.05f).Pair(); // verdigrove.py:48 cage
        s.Use("scr5");
        s.Loft([V(5.97f, 23.76f, -10.84f), V(4.24f, 24.99f, -11.49f), V(3.27f, 26.58f, -11.64f), V(4.26f, 27.63f, -11.2f), V(5.28f, 27.02f, -10.83f), V(4.88f, 26.14f, -11.11f)], [.35f, .37f, .35f, .33f, .3f, .18f], null, patina).Pair(); // verdigrove.py:49 cage
        s.Use("scl5");
        s.Loft([V(6.4f, 23.76f, -10.59f), V(7.83f, 24.99f, -9.42f), V(8.45f, 26.58f, -8.65f), V(7.57f, 27.63f, -9.29f), V(6.74f, 27.02f, -9.99f), V(7.18f, 26.14f, -9.78f)], [.35f, .37f, .35f, .33f, .3f, .18f], null, patina).Pair(); // verdigrove.py:49 cage
        s.Use("rib6");
        s.Loft([V(0, 16.37f, -11.53f), V(0, 18.48f, -11.77f), V(0, 20.59f, -12.01f), V(0, 22.7f, -12.21f), V(0, 24.82f, -12), V(0, 26.93f, -11.79f), V(0, 29.04f, -11.11f), V(0, 31.15f, -10.1f), V(0, 33.26f, -8.59f), V(0, 35.38f, -6.58f), V(0, 37.49f, -3.95f), V(0, 39.6f, -1.5f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f, .63f], patina, up: V(0, 0, -1)).Light(.05f); // verdigrove.py:48 cage
        s.Use("rib7");
        s.Use("scr7");
        s.Use("scl7");
        s.Use("rib8");
        s.Use("rib9");
        s.Use("scr9");
        s.Use("scl9");
        s.Use("rib10");
        s.Use("rib11");
        s.Use("hoop");
        s.Loft([V(0, 27.81f, 11.88f), V(1.55f, 27.81f, 11.78f), V(3.07f, 27.81f, 11.48f), V(4.55f, 27.81f, 10.98f), V(5.94f, 27.81f, 10.29f), V(7.23f, 27.81f, 9.43f), V(8.4f, 27.81f, 8.4f), V(9.43f, 27.81f, 7.23f), V(10.29f, 27.81f, 5.94f), V(10.98f, 27.81f, 4.55f), V(11.48f, 27.81f, 3.07f), V(11.78f, 27.81f, 1.55f), V(11.88f, 27.81f, 0), V(11.78f, 27.81f, -1.55f), V(11.48f, 27.81f, -3.07f), V(10.98f, 27.81f, -4.55f), V(10.29f, 27.81f, -5.94f), V(9.43f, 27.81f, -7.23f), V(8.4f, 27.81f, -8.4f), V(7.23f, 27.81f, -9.43f), V(5.94f, 27.81f, -10.29f), V(4.55f, 27.81f, -10.98f), V(3.07f, 27.81f, -11.48f), V(1.55f, 27.81f, -11.78f), V(0, 27.81f, -11.88f), V(-1.55f, 27.81f, -11.78f), V(-3.07f, 27.81f, -11.48f), V(-4.55f, 27.81f, -10.98f), V(-5.94f, 27.81f, -10.29f), V(-7.23f, 27.81f, -9.43f), V(-8.4f, 27.81f, -8.4f), V(-9.43f, 27.81f, -7.23f), V(-10.29f, 27.81f, -5.94f), V(-10.98f, 27.81f, -4.55f), V(-11.48f, 27.81f, -3.07f), V(-11.78f, 27.81f, -1.55f), V(-11.88f, 27.81f, 0), V(-11.78f, 27.81f, 1.55f), V(-11.48f, 27.81f, 3.07f), V(-10.98f, 27.81f, 4.55f), V(-10.29f, 27.81f, 5.94f), V(-9.43f, 27.81f, 7.23f), V(-8.4f, 27.81f, 8.4f), V(-7.23f, 27.81f, 9.43f), V(-5.94f, 27.81f, 10.29f), V(-4.55f, 27.81f, 10.98f), V(-3.07f, 27.81f, 11.48f), V(-1.55f, 27.81f, 11.78f), V(0, 27.81f, 11.88f)], [.65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f, .65f], null, oldcopper); // verdigrove.py:36 lambda
        s.Use("hoop2");
        s.Loft([V(0, 34.32f, 7.67f), V(1, 34.32f, 7.61f), V(1.99f, 34.32f, 7.41f), V(2.94f, 34.32f, 7.09f), V(3.84f, 34.32f, 6.65f), V(4.67f, 34.32f, 6.09f), V(5.43f, 34.32f, 5.43f), V(6.09f, 34.32f, 4.67f), V(6.65f, 34.32f, 3.84f), V(7.09f, 34.32f, 2.94f), V(7.41f, 34.32f, 1.99f), V(7.61f, 34.32f, 1), V(7.67f, 34.32f, 0), V(7.61f, 34.32f, -1), V(7.41f, 34.32f, -1.99f), V(7.09f, 34.32f, -2.94f), V(6.65f, 34.32f, -3.84f), V(6.09f, 34.32f, -4.67f), V(5.43f, 34.32f, -5.43f), V(4.67f, 34.32f, -6.09f), V(3.84f, 34.32f, -6.65f), V(2.94f, 34.32f, -7.09f), V(1.99f, 34.32f, -7.41f), V(1, 34.32f, -7.61f), V(0, 34.32f, -7.67f), V(-1, 34.32f, -7.61f), V(-1.99f, 34.32f, -7.41f), V(-2.94f, 34.32f, -7.09f), V(-3.84f, 34.32f, -6.65f), V(-4.67f, 34.32f, -6.09f), V(-5.43f, 34.32f, -5.43f), V(-6.09f, 34.32f, -4.67f), V(-6.65f, 34.32f, -3.84f), V(-7.09f, 34.32f, -2.94f), V(-7.41f, 34.32f, -1.99f), V(-7.61f, 34.32f, -1), V(-7.67f, 34.32f, 0), V(-7.61f, 34.32f, 1), V(-7.41f, 34.32f, 1.99f), V(-7.09f, 34.32f, 2.94f), V(-6.65f, 34.32f, 3.84f), V(-6.09f, 34.32f, 4.67f), V(-5.43f, 34.32f, 5.43f), V(-4.67f, 34.32f, 6.09f), V(-3.84f, 34.32f, 6.65f), V(-2.94f, 34.32f, 7.09f), V(-1.99f, 34.32f, 7.41f), V(-1, 34.32f, 7.61f), V(0, 34.32f, 7.67f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], null, oldcopper); // verdigrove.py:36 lambda
        s.Use("arch");
        s.Loft([V(-5.74f, 16.37f, 10.5f), V(-5.98f, 20.77f, 10.94f), V(-5.64f, 24.64f, 11.11f), V(-3.31f, 27.46f, 11.72f), V(0, 28.6f, 11.76f), V(3.31f, 27.46f, 11.72f), V(5.64f, 24.64f, 11.11f), V(5.98f, 20.77f, 10.94f), V(5.74f, 16.37f, 10.5f)], [.84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f], [.92f, .92f, .92f, .92f, .92f, .92f, .92f, .92f, .92f], patina, up: V(0, 0, 1), sq: 2.6f).Light(.08f); // verdigrove.py:51 cage
        s.Use("finial");
        s.Loft([V(0, 38.9f, 0), V(0, 40.3f, 0), V(0, 41.36f, 0), V(0, 42.77f, 0), V(0, 44, 0), V(0, 46.64f, 0)], [2.38f, 1.94f, .88f, 1.5f, .97f, .07f], null, oldcopper, up: V(0, 0, 1)); // verdigrove.py:52 cage
        s.Use("gate");
        s.Loft([V(6.02f, 17.16f, 11.01f), V(6.02f, 24.29f, 11.01f), V(8.39f, 26.75f, 12.96f), V(10.48f, 27.63f, 15.14f), V(12.17f, 26.75f, 17.64f), V(13.57f, 24.29f, 20.37f), V(13.57f, 17.16f, 20.37f), V(10.48f, 17.16f, 15.14f), V(6.02f, 17.16f, 11.01f)], [.46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f], null, oldcopper, up: V(.78f, 0, -.63f)); // verdigrove.py:55 cage
        s.Loft([V(6.02f, 21.65f, 11.01f), V(10.48f, 21.65f, 15.14f), V(13.57f, 21.65f, 20.37f)], [.44f, .44f, .44f], null, oldcopper, up: V(.78f, 0, -.63f)); // verdigrove.py:57 cage
        s.Use("gateb");
        s.Loft([V(8.39f, 17.16f, 12.96f), V(8.39f, 21.65f, 12.96f), V(8.39f, 26.75f, 12.96f)], [.37f, .37f, .37f], null, patina, up: V(.78f, 0, -.63f)).Light(.05f); // verdigrove.py:56 cage
        s.Loft([V(10.48f, 17.16f, 15.14f), V(10.48f, 21.65f, 15.14f), V(10.48f, 27.63f, 15.14f)], [.37f, .37f, .37f], null, patina, up: V(.78f, 0, -.63f)).Light(.05f); // verdigrove.py:56 cage
        s.Loft([V(12.17f, 17.16f, 17.64f), V(12.17f, 21.65f, 17.64f), V(12.17f, 26.75f, 17.64f)], [.37f, .37f, .37f], null, patina, up: V(.78f, 0, -.63f)).Light(.05f); // verdigrove.py:56 cage
        s.Use("vine0");
        s.Loft([V(7.34f, 33.97f, 4.93f), V(9.37f, 31.94f, 4.5f), V(10.01f, 29.92f, 4.98f), V(10.16f, 27.9f, 7.19f), V(9.42f, 25.87f, 8.65f), V(9.66f, 23.85f, 8.2f), V(10.89f, 21.82f, 6.54f), V(11.62f, 19.8f, 5.37f), V(11.41f, 17.78f, 6.48f), V(9.96f, 15.75f, 7.79f), V(9.52f, 13.73f, 8.54f)], [.55f, .52f, .49f, .46f, .43f, .4f, .38f, .35f, .32f, .29f, .26f], null, sprout).Light(-.05f); // verdigrove.py:61 cage
        s.Use("bl02");
        s.Loft([V(10.72f, 30.36f, 5.33f), V(11.39f, 30.7f, 4.97f), V(11.74f, 30.94f, 4.45f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.86f, .29f, .41f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(10.72f, 30.36f, 5.33f), V(10.99f, 31.13f, 5.47f), V(10.95f, 31.8f, 5.44f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.85f, .31f, .42f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(10.72f, 30.36f, 5.33f), V(10.83f, 30.7f, 6.08f), V(10.63f, 30.94f, 6.67f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.85f, .29f, .44f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(10.72f, 30.36f, 5.33f), V(11.13f, 30, 5.96f), V(11.22f, 29.53f, 6.44f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.86f, .27f, .44f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(10.72f, 30.36f, 5.33f), V(11.47f, 30, 5.27f), V(11.9f, 29.53f, 5.06f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.87f, .27f, .42f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl02h");
        s.Ball(V(11.09f, 30.48f, 5.51f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl05");
        s.Loft([V(10.27f, 24.29f, 8.71f), V(11, 24.63f, 8.52f), V(11.47f, 24.86f, 8.09f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.74f, .29f, .6f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(10.27f, 24.29f, 8.71f), V(10.5f, 25.06f, 8.91f), V(10.46f, 25.73f, 8.87f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.73f, .31f, .62f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(10.27f, 24.29f, 8.71f), V(10.19f, 24.63f, 9.47f), V(9.85f, 24.87f, 9.99f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.72f, .29f, .63f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(10.27f, 24.29f, 8.71f), V(10.51f, 23.93f, 9.42f), V(10.48f, 23.47f, 9.91f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.73f, .27f, .63f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(10.27f, 24.29f, 8.71f), V(11, 23.93f, 8.84f), V(11.47f, 23.46f, 8.73f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.74f, .27f, .61f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl05h");
        s.Ball(V(10.58f, 24.41f, 8.98f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl08");
        s.Loft([V(12.1f, 18.22f, 6.87f), V(12.79f, 18.56f, 6.54f), V(13.16f, 18.79f, 6.04f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.84f, .29f, .46f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(12.1f, 18.22f, 6.87f), V(12.37f, 18.99f, 7.02f), V(12.32f, 19.66f, 6.99f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.83f, .31f, .47f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(12.1f, 18.22f, 6.87f), V(12.17f, 18.56f, 7.62f), V(11.93f, 18.79f, 8.2f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.82f, .29f, .49f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(12.1f, 18.22f, 6.87f), V(12.47f, 17.86f, 7.52f), V(12.53f, 17.39f, 8)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.83f, .27f, .49f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(12.1f, 18.22f, 6.87f), V(12.85f, 17.86f, 6.85f), V(13.29f, 17.39f, 6.66f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.84f, .27f, .46f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl08h");
        s.Ball(V(12.46f, 18.34f, 7.07f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("vine1");
        s.Loft([V(3.68f, 36.61f, -4.77f), V(4.72f, 34.85f, -6.16f), V(6.64f, 33.09f, -6.44f), V(8.71f, 31.33f, -6.39f), V(9.32f, 29.57f, -7.17f), V(8.43f, 27.81f, -8.92f), V(7.39f, 26.05f, -9.99f), V(8.19f, 24.29f, -10.01f), V(9.97f, 22.53f, -8.42f), V(10.2f, 20.77f, -7.29f), V(9.43f, 19.01f, -8.16f)], [.55f, .52f, .49f, .46f, .43f, .4f, .38f, .35f, .32f, .29f, .26f], null, sprout).Light(-.05f); // verdigrove.py:61 cage
        s.Use("bl12");
        s.Loft([V(7.21f, 33.53f, -6.99f), V(7.09f, 33.87f, -7.73f), V(6.71f, 34.11f, -8.24f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.67f, .29f, -.68f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(7.21f, 33.53f, -6.99f), V(7.43f, 34.3f, -7.2f), V(7.4f, 34.97f, -7.16f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.68f, .31f, -.66f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(7.21f, 33.53f, -6.99f), V(7.96f, 33.86f, -6.84f), V(8.45f, 34.1f, -6.45f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.7f, .29f, -.65f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(7.21f, 33.53f, -6.99f), V(7.94f, 33.17f, -7.16f), V(8.41f, 32.7f, -7.09f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.7f, .27f, -.66f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(7.21f, 33.53f, -6.99f), V(7.4f, 33.17f, -7.71f), V(7.34f, 32.71f, -8.2f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.68f, .27f, -.68f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl12h");
        s.Ball(V(7.5f, 33.65f, -7.28f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl15");
        s.Loft([V(8.98f, 28.25f, -9.5f), V(8.82f, 28.59f, -10.24f), V(8.42f, 28.83f, -10.72f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.64f, .29f, -.71f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(8.98f, 28.25f, -9.5f), V(9.19f, 29.02f, -9.71f), V(9.16f, 29.69f, -9.68f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.65f, .31f, -.69f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(8.98f, 28.25f, -9.5f), V(9.73f, 28.58f, -9.39f), V(10.24f, 28.82f, -9.02f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.67f, .29f, -.68f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(8.98f, 28.25f, -9.5f), V(9.7f, 27.89f, -9.7f), V(10.17f, 27.42f, -9.66f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.67f, .27f, -.69f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(8.98f, 28.25f, -9.5f), V(9.14f, 27.89f, -10.23f), V(9.05f, 27.43f, -10.71f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.65f, .27f, -.71f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl15h");
        s.Ball(V(9.26f, 28.37f, -9.8f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl18");
        s.Loft([V(10.57f, 22.97f, -8.93f), V(10.5f, 23.31f, -9.69f), V(10.16f, 23.55f, -10.21f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.72f, .29f, -.63f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(10.57f, 22.97f, -8.93f), V(10.81f, 23.74f, -9.13f), V(10.77f, 24.41f, -9.09f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.73f, .31f, -.61f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(10.57f, 22.97f, -8.93f), V(11.31f, 23.3f, -8.74f), V(11.77f, 23.53f, -8.31f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.74f, .29f, -.6f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(10.57f, 22.97f, -8.93f), V(11.31f, 22.61f, -9.06f), V(11.78f, 22.14f, -8.96f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.74f, .27f, -.61f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(10.57f, 22.97f, -8.93f), V(10.81f, 22.61f, -9.65f), V(10.78f, 22.15f, -10.13f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(.73f, .27f, -.63f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl18h");
        s.Ball(V(10.89f, 23.09f, -9.2f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("vine2");
        s.Loft([V(-5.64f, 35.73f, -4.44f), V(-6.3f, 33.44f, -6.56f), V(-6.14f, 31.15f, -8.63f), V(-7.01f, 28.86f, -9.72f), V(-8.92f, 26.58f, -9.07f), V(-9.96f, 24.29f, -7.77f), V(-9.77f, 22, -8.14f), V(-8.38f, 19.71f, -9.66f), V(-7.2f, 17.42f, -10.92f), V(-7.75f, 15.14f, -9.99f), V(-9.57f, 12.85f, -8.48f)], [.55f, .52f, .49f, .46f, .43f, .4f, .38f, .35f, .32f, .29f, .26f], null, sprout).Light(-.05f); // verdigrove.py:61 cage
        s.Use("bl22");
        s.Loft([V(-6.6f, 31.59f, -9.27f), V(-7.37f, 31.92f, -9.26f), V(-7.93f, 32.15f, -8.97f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.57f, .29f, -.77f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(-6.6f, 31.59f, -9.27f), V(-6.79f, 32.37f, -9.51f), V(-6.77f, 33.03f, -9.46f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.55f, .31f, -.78f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(-6.6f, 31.59f, -9.27f), V(-6.35f, 31.94f, -9.98f), V(-5.89f, 32.19f, -10.4f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.54f, .29f, -.79f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(-6.6f, 31.59f, -9.27f), V(-6.66f, 31.24f, -10.02f), V(-6.5f, 30.78f, -10.49f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.55f, .27f, -.79f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(-6.6f, 31.59f, -9.27f), V(-7.28f, 31.23f, -9.58f), V(-7.76f, 30.75f, -9.6f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.57f, .27f, -.78f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl22h");
        s.Ball(V(-6.84f, 31.72f, -9.61f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl25");
        s.Loft([V(-10.58f, 24.73f, -8.25f), V(-11.31f, 25.05f, -8.03f), V(-11.77f, 25.28f, -7.58f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.77f, .29f, -.57f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(-10.58f, 24.73f, -8.25f), V(-10.83f, 25.5f, -8.43f), V(-10.8f, 26.17f, -8.38f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.75f, .31f, -.59f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(-10.58f, 24.73f, -8.25f), V(-10.54f, 25.08f, -9), V(-10.22f, 25.33f, -9.54f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.74f, .29f, -.6f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(-10.58f, 24.73f, -8.25f), V(-10.84f, 24.38f, -8.96f), V(-10.83f, 23.92f, -9.45f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.75f, .27f, -.6f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(-10.58f, 24.73f, -8.25f), V(-11.32f, 24.36f, -8.36f), V(-11.78f, 23.89f, -8.24f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.77f, .27f, -.58f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl25h");
        s.Ball(V(-10.91f, 24.85f, -8.51f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl28");
        s.Loft([V(-7.63f, 17.86f, -11.59f), V(-8.4f, 18.2f, -11.61f), V(-8.96f, 18.42f, -11.33f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.54f, .29f, -.79f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(-7.63f, 17.86f, -11.59f), V(-7.81f, 18.64f, -11.83f), V(-7.79f, 19.31f, -11.79f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.52f, .31f, -.79f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(-7.63f, 17.86f, -11.59f), V(-7.35f, 18.22f, -12.29f), V(-6.88f, 18.46f, -12.69f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.51f, .29f, -.81f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(-7.63f, 17.86f, -11.59f), V(-7.66f, 17.51f, -12.34f), V(-7.49f, 17.05f, -12.8f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.52f, .27f, -.81f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(-7.63f, 17.86f, -11.59f), V(-8.3f, 17.5f, -11.92f), V(-8.78f, 17.03f, -11.96f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.54f, .27f, -.8f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl28h");
        s.Ball(V(-7.86f, 17.99f, -11.93f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("vine3");
        s.Loft([V(-6.78f, 34.85f, 4.26f), V(-8.66f, 33.09f, 3.73f), V(-9.69f, 31.33f, 4.05f), V(-9.99f, 29.57f, 5.99f), V(-9.79f, 27.81f, 7.94f), V(-9.8f, 26.05f, 7.69f), V(-11, 24.29f, 6.15f), V(-12.15f, 22.53f, 4.92f), V(-11.79f, 20.77f, 5.09f), V(-10.24f, 19.01f, 6.87f), V(-9.72f, 17.25f, 8.46f)], [.55f, .52f, .49f, .46f, .43f, .4f, .38f, .35f, .32f, .29f, .26f], null, sprout).Light(-.05f); // verdigrove.py:61 cage
        s.Use("bl32");
        s.Loft([V(-10.42f, 31.77f, 4.36f), V(-10.59f, 32.09f, 5.11f), V(-10.42f, 32.3f, 5.73f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.87f, .29f, .39f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 31.77f, 4.36f), V(-10.69f, 32.54f, 4.5f), V(-10.64f, 33.21f, 4.5f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.88f, .31f, .37f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 31.77f, 4.36f), V(-11.05f, 32.13f, 3.96f), V(-11.36f, 32.39f, 3.42f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.89f, .29f, .35f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 31.77f, 4.36f), V(-11.17f, 31.42f, 4.23f), V(-11.59f, 30.97f, 3.97f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.89f, .27f, .36f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 31.77f, 4.36f), V(-10.88f, 31.4f, 4.95f), V(-11.01f, 30.92f, 5.4f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.88f, .27f, .38f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl32h");
        s.Ball(V(-10.8f, 31.89f, 4.52f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl35");
        s.Loft([V(-10.42f, 26.49f, 8.18f), V(-10.38f, 26.81f, 8.94f), V(-10.06f, 27.02f, 9.49f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.74f, .29f, .61f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 26.49f, 8.18f), V(-10.64f, 27.26f, 8.38f), V(-10.59f, 27.93f, 8.37f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.75f, .31f, .59f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 26.49f, 8.18f), V(-11.13f, 26.85f, 7.96f), V(-11.57f, 27.11f, 7.52f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.76f, .29f, .58f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 26.49f, 8.18f), V(-11.17f, 26.14f, 8.25f), V(-11.65f, 25.69f, 8.11f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.76f, .27f, .58f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(-10.42f, 26.49f, 8.18f), V(-10.7f, 26.12f, 8.86f), V(-10.71f, 25.64f, 9.33f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.75f, .27f, .6f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl35h");
        s.Ball(V(-10.74f, 26.61f, 8.43f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("bl38");
        s.Loft([V(-12.52f, 21.21f, 5.41f), V(-12.68f, 21.53f, 6.16f), V(-12.51f, 21.74f, 6.77f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.87f, .29f, .4f)).Light(.16f); // verdigrove.py:25 bloom
        s.Loft([V(-12.52f, 21.21f, 5.41f), V(-12.79f, 21.98f, 5.55f), V(-12.74f, 22.65f, 5.55f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.87f, .31f, .38f)).Light(.1f); // verdigrove.py:25 bloom
        s.Loft([V(-12.52f, 21.21f, 5.41f), V(-13.16f, 21.57f, 5.01f), V(-13.47f, 21.83f, 4.48f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.88f, .29f, .36f)).Light(.04f); // verdigrove.py:25 bloom
        s.Loft([V(-12.52f, 21.21f, 5.41f), V(-13.27f, 20.86f, 5.29f), V(-13.69f, 20.41f, 5.03f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.89f, .27f, .37f)).Light(.06f); // verdigrove.py:25 bloom
        s.Loft([V(-12.52f, 21.21f, 5.41f), V(-12.97f, 20.84f, 6), V(-13.1f, 20.36f, 6.45f)], [.31f, .66f, .15f], [.23f, .25f, .09f], daybloom, up: V(-.88f, .27f, .39f)).Light(.13f); // verdigrove.py:25 bloom
        s.Use("bl38h");
        s.Ball(V(-12.9f, 21.33f, 5.57f), V(.42f, .42f, .42f), bloomheart); // verdigrove.py:26 bloom
        s.Use("leg-11");
        s.Loft([V(6.51f, 13.02f, 5.81f), V(6.51f, 11.62f, 5.81f), V(9.77f, 6.51f, 7.74f), V(8.45f, 2.64f, 7.57f), V(8.45f, .53f, 7.57f)], [3.7f, 3.7f, 2.9f, 2.38f, 2.82f], null, rootwood, up: V(0, .1f, 1)).Pair(); // verdigrove.py:75 verdigrove, painted there
        s.Use("leg-11r");
        s.Loft([V(-5.98f, 2.64f, 7.57f), V(-6.1f, 2.69f, 8.33f), V(-6.45f, 2.72f, 9.02f), V(-7, 2.72f, 9.56f), V(-7.69f, 2.69f, 9.91f), V(-8.45f, 2.64f, 10.03f), V(-9.21f, 2.59f, 9.91f), V(-9.9f, 2.56f, 9.56f), V(-10.44f, 2.56f, 9.02f), V(-10.79f, 2.59f, 8.33f), V(-10.91f, 2.64f, 7.57f), V(-10.79f, 2.69f, 6.81f), V(-10.44f, 2.72f, 6.12f), V(-9.9f, 2.72f, 5.57f), V(-9.21f, 2.69f, 5.22f), V(-8.45f, 2.64f, 5.1f), V(-7.69f, 2.59f, 5.22f), V(-7, 2.56f, 5.57f), V(-6.45f, 2.56f, 6.12f), V(-6.1f, 2.59f, 6.81f), V(-5.98f, 2.64f, 7.57f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f], oldcopper); // verdigrove.py:75 verdigrove
        s.Use("leg-11t0");
        s.Loft([V(9.48f, 1.5f, 7.8f), V(11.54f, 1.14f, 8.26f), V(13.08f, .31f, 8.61f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-11t1");
        s.Loft([V(9.13f, 1.5f, 8.38f), V(10.49f, 1.14f, 9.99f), V(11.51f, .31f, 11.2f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-11t2");
        s.Loft([V(8.5f, 1.5f, 8.62f), V(8.61f, 1.14f, 10.73f), V(8.69f, .31f, 12.31f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-11t3");
        s.Loft([V(7.85f, 1.5f, 8.44f), V(6.66f, 1.14f, 10.18f), V(5.76f, .31f, 11.49f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-1-1");
        s.Loft([V(6.51f, 13.02f, -5.81f), V(6.51f, 11.62f, -5.81f), V(9.77f, 6.51f, -7.74f), V(8.45f, 2.64f, -7.57f), V(8.45f, .53f, -7.57f)], [3.7f, 3.7f, 2.9f, 2.38f, 2.82f], null, rootwood, up: V(0, .1f, 1)).Pair(); // verdigrove.py:75 verdigrove, painted there
        s.Use("leg-1-1r");
        s.Loft([V(-5.98f, 2.64f, -7.57f), V(-6.1f, 2.69f, -6.81f), V(-6.45f, 2.72f, -6.12f), V(-7, 2.72f, -5.57f), V(-7.69f, 2.69f, -5.22f), V(-8.45f, 2.64f, -5.1f), V(-9.21f, 2.59f, -5.22f), V(-9.9f, 2.56f, -5.57f), V(-10.44f, 2.56f, -6.12f), V(-10.79f, 2.59f, -6.81f), V(-10.91f, 2.64f, -7.57f), V(-10.79f, 2.69f, -8.33f), V(-10.44f, 2.72f, -9.02f), V(-9.9f, 2.72f, -9.56f), V(-9.21f, 2.69f, -9.91f), V(-8.45f, 2.64f, -10.03f), V(-7.69f, 2.59f, -9.91f), V(-7, 2.56f, -9.56f), V(-6.45f, 2.56f, -9.02f), V(-6.1f, 2.59f, -8.33f), V(-5.98f, 2.64f, -7.57f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f], oldcopper); // verdigrove.py:75 verdigrove
        s.Use("leg-1-1t0");
        s.Loft([V(9.48f, 1.5f, -7.34f), V(11.54f, 1.14f, -6.87f), V(13.08f, .31f, -6.53f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-1-1t1");
        s.Loft([V(9.13f, 1.5f, -6.76f), V(10.49f, 1.14f, -5.14f), V(11.51f, .31f, -3.93f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-1-1t2");
        s.Loft([V(8.5f, 1.5f, -6.51f), V(8.61f, 1.14f, -4.4f), V(8.69f, .31f, -2.82f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg-1-1t3");
        s.Loft([V(7.85f, 1.5f, -6.7f), V(6.66f, 1.14f, -4.95f), V(5.76f, .31f, -3.65f)], [1.1f, .84f, .22f], null, rootwood).Light(.04f).Pair(); // verdigrove.py:76 verdigrove
        s.Use("leg11");
        s.Use("leg11r");
        s.Loft([V(10.91f, 2.64f, 7.57f), V(10.79f, 2.69f, 8.33f), V(10.44f, 2.72f, 9.02f), V(9.9f, 2.72f, 9.56f), V(9.21f, 2.69f, 9.91f), V(8.45f, 2.64f, 10.03f), V(7.69f, 2.59f, 9.91f), V(7, 2.56f, 9.56f), V(6.45f, 2.56f, 9.02f), V(6.1f, 2.59f, 8.33f), V(5.98f, 2.64f, 7.57f), V(6.1f, 2.69f, 6.81f), V(6.45f, 2.72f, 6.12f), V(7, 2.72f, 5.57f), V(7.69f, 2.69f, 5.22f), V(8.45f, 2.64f, 5.1f), V(9.21f, 2.59f, 5.22f), V(9.9f, 2.56f, 5.57f), V(10.44f, 2.56f, 6.12f), V(10.79f, 2.59f, 6.81f), V(10.91f, 2.64f, 7.57f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f], oldcopper); // verdigrove.py:75 verdigrove
        s.Use("leg11t0");
        s.Use("leg11t1");
        s.Use("leg11t2");
        s.Use("leg11t3");
        s.Use("leg1-1");
        s.Use("leg1-1r");
        s.Loft([V(10.91f, 2.64f, -7.57f), V(10.79f, 2.69f, -6.81f), V(10.44f, 2.72f, -6.12f), V(9.9f, 2.72f, -5.57f), V(9.21f, 2.69f, -5.22f), V(8.45f, 2.64f, -5.1f), V(7.69f, 2.59f, -5.22f), V(7, 2.56f, -5.57f), V(6.45f, 2.56f, -6.12f), V(6.1f, 2.59f, -6.81f), V(5.98f, 2.64f, -7.57f), V(6.1f, 2.69f, -8.33f), V(6.45f, 2.72f, -9.02f), V(7, 2.72f, -9.56f), V(7.69f, 2.69f, -9.91f), V(8.45f, 2.64f, -10.03f), V(9.21f, 2.59f, -9.91f), V(9.9f, 2.56f, -9.56f), V(10.44f, 2.56f, -9.02f), V(10.79f, 2.59f, -8.33f), V(10.91f, 2.64f, -7.57f)], [.55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f, .55f], [.84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f, .84f], oldcopper); // verdigrove.py:75 verdigrove
        s.Use("leg1-1t0");
        s.Use("leg1-1t1");
        s.Use("leg1-1t2");
        s.Use("leg1-1t3");
        s.Use("neck");
        s.Loft([V(0, 19.01f, 4.4f), V(0, 20.42f, 9.24f), V(0, 21.65f, 12.12f), V(0, 21.38f, 14.38f)], [3.87f, 3.52f, 3.08f, 3.08f], [4.05f, 3.7f, 3.26f, 3.17f], rootwood); // verdigrove.py:81 verdigrove, painted there
        s.Use("skull");
        s.Loft([V(0, 21.25f, 12.44f), V(0, 22.18f, 14.96f), V(0, 22.5f, 17.59f), V(0, 22.06f, 20.5f), V(0, 21.46f, 22.38f), V(0, 21.19f, 22.95f)], [2.99f, 3.78f, 3.61f, 2.73f, 2.02f, .26f], [2.9f, 3.17f, 2.82f, 2.2f, 1.67f, .26f], rootwood); // verdigrove.py:84 verdigrove, painted there
        s.Use("jaw");
        s.Loft([V(0, 19.16f, 13.83f), V(0, 19.03f, 17.05f), V(0, 19.34f, 20.21f), V(0, 19.8f, 22.01f)], [2.46f, 2.9f, 2.2f, .79f], [1.14f, 1.23f, .97f, .44f], rootwood).Light(-.04f); // verdigrove.py:84 verdigrove, painted there
        s.Use("eye-1.020.61");
        s.Loft([V(-1.36f, 23.04f, 19), V(-1.86f, 23.11f, 18.7f), V(-2.35f, 23.18f, 18.4f), V(-2.85f, 23.25f, 18.1f), V(-3.34f, 23.31f, 17.8f), V(-3.84f, 23.38f, 17.5f), V(-4.34f, 23.45f, 17.21f)], [0, .55f, .69f, .73f, .69f, .55f, 0], [0, 1.12f, 1.42f, 1.5f, 1.42f, 1.12f, 0], grovepit, up: V(.2f, .97f, -.12f)); // anatomy.py:12 lambda
        s.Use("gbrow-1");
        s.Loft([V(1.32f, 24.79f, 19.19f), V(2.8f, 25.09f, 17.95f), V(4.4f, 24.72f, 15.82f)], [.56f, .7f, .11f], [.56f, .56f, .09f], grovemoss, up: V(.22f, .76f, .64f)).Pair(); // anatomy.py:8 lock
        s.Use("horn-1");
        s.Loft([V(-2.29f, 23.38f, 13.53f), V(-4.4f, 24.89f, 12.94f), V(-6.16f, 27.39f, 13.27f), V(-5.81f, 29.64f, 13.99f), V(-4.4f, 29.75f, 14.68f), V(-4.4f, 28.62f, 14.86f)], [1.01f, .88f, .7f, .53f, .42f, .22f], null, rootwood); // verdigrove.py:90 verdigrove, painted there
        s.Use("eye1.020.61");
        s.Loft([V(4.34f, 23.45f, 17.21f), V(3.84f, 23.38f, 17.5f), V(3.34f, 23.31f, 17.8f), V(2.85f, 23.25f, 18.1f), V(2.35f, 23.18f, 18.4f), V(1.86f, 23.11f, 18.7f), V(1.36f, 23.04f, 19)], [0, .55f, .69f, .73f, .69f, .55f, 0], [0, 1.12f, 1.42f, 1.5f, 1.42f, 1.12f, 0], grovepit, up: V(-.2f, .97f, -.12f)); // anatomy.py:12 lambda
        s.Use("gbrow1");
        s.Use("horn1");
        s.Loft([V(2.29f, 23.38f, 13.53f), V(4.4f, 24.89f, 12.94f), V(6.16f, 27.83f, 13.2f), V(5.81f, 30.08f, 13.92f), V(4.4f, 30.19f, 14.61f), V(4.4f, 29.06f, 14.79f)], [1.01f, .88f, .7f, .53f, .42f, .22f], null, rootwood); // verdigrove.py:90 verdigrove, painted there
        s.Use("beard0");
        s.Loft([V(-1.41f, 18.78f, 18.34f), V(-1.41f, 17.29f, 17.99f), V(-1.41f, 15.79f, 17.64f)], [.88f, .75f, .09f], [.53f, .48f, .09f], grovemoss, up: V(0, .1f, 1)); // verdigrove.py:92 verdigrove
        s.Use("beard1");
        s.Loft([V(0, 18.92f, 19.21f), V(-.15f, 16.81f, 18.86f), V(-.3f, 14.7f, 18.51f)], [.88f, .75f, .09f], [.53f, .48f, .09f], grovemoss, up: V(0, .1f, 1)).Light(.03f); // verdigrove.py:92 verdigrove
        s.Use("beard2");
        s.Loft([V(1.32f, 18.76f, 18.17f), V(1.16f, 17.09f, 17.81f), V(1, 15.41f, 17.46f)], [.88f, .75f, .09f], [.53f, .48f, .09f], grovemoss, up: V(0, .1f, 1)); // verdigrove.py:92 verdigrove
        s.Use("beard3");
        s.Loft([V(-.62f, 18.6f, 17.12f), V(-.64f, 16.75f, 16.77f), V(-.67f, 14.9f, 16.42f)], [.88f, .75f, .09f], [.53f, .48f, .09f], grovemoss, up: V(0, .1f, 1)).Light(.03f); // verdigrove.py:92 verdigrove
        s.Use("beard4");
        s.Loft([V(.7f, 18.52f, 16.6f), V(.84f, 16.58f, 16.25f), V(.97f, 14.64f, 15.9f)], [.88f, .75f, .09f], [.53f, .48f, .09f], grovemoss, up: V(0, .1f, 1)); // verdigrove.py:92 verdigrove
        s.Use("arm-1");
        s.Loft([V(8.45f, 17.78f, 9.33f), V(11.09f, 18.83f, 11.26f), V(12.61f, 14.96f, 11.97f), V(12.69f, 10.74f, 12.14f), V(11.11f, 8.98f, 12.67f), V(10.4f, 10.56f, 12.85f), V(11.46f, 11.44f, 12.67f)], [.92f, .87f, .81f, .75f, .57f, .4f, .22f], null, sprout).Light(-.04f).Pair(); // verdigrove.py:98 verdigrove
        s.Use("arm1");
        s.Use("rest");
        s.Alone(s.Loft([V(0, 15.84f, 0), V(0, 17.16f, 0), V(0, 17.78f, 0)], [10.91f, 10.38f, .09f], null, undergrowth, up: V(0, 0, 1))); // verdigrove.py:37 cage
        s.Alone(s.Loft([V(6.14f, 18.94f, -6.71f), V(6.65f, 19.46f, -8.13f), V(7, 19.79f, -9.32f), V(7.04f, 19.78f, -10.23f)], [.3f, 1.21f, 1.04f, .04f], [.19f, .27f, .22f, .04f], growth, up: V(.55f, .62f, -.59f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.11f, 19.39f, .8f), V(-10.36f, 20, .71f), V(-11.35f, 20.43f, .61f), V(-11.9f, 20.51f, .45f)], [.35f, 1.38f, 1.19f, .04f], [.22f, .3f, .25f, .04f], sprout, up: V(-.79f, .62f, .07f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(7.3f, 19.8f, 5.59f), V(8.02f, 19.46f, 6.5f), V(8.55f, 19, 7.24f), V(8.72f, 18.13f, 7.72f)], [.28f, 1.12f, .96f, .04f], [.18f, .25f, .2f, .04f], sprout, up: V(.64f, .62f, .49f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-1.61f, 20.2f, -9.1f), V(-2.56f, 19.82f, -10.29f), V(-3.41f, 19.3f, -11.22f), V(-4.24f, 18.39f, -11.71f)], [.29f, 1.17f, 1, .04f], [.19f, .26f, .21f, .04f], growth, up: V(-.13f, .62f, -.79f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-4.98f, 20.59f, 7.83f), V(-5.55f, 20.37f, 8.85f), V(-5.97f, 20.02f, 9.64f), V(-6.16f, 19.27f, 10.07f)], [.32f, 1.26f, 1.09f, .04f], [.2f, .28f, .23f, .04f], growth, up: V(-.42f, .62f, .67f)).Light(0)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.01f, 20.97f, -2.42f), V(10.3f, 21.29f, -2.85f), V(11.32f, 21.45f, -3.21f), V(11.94f, 21.24f, -3.46f)], [.43f, 1.7f, 1.46f, .04f], [.27f, .37f, .31f, .04f], growth, up: V(.78f, .62f, -.21f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.31f, 21.33f, -4.32f), V(-9.75f, 22.02f, -4.96f), V(-10.93f, 22.52f, -5.48f), V(-11.74f, 22.67f, -5.8f)], [.34f, 1.36f, 1.17f, .04f], [.22f, .3f, .25f, .04f], growth, up: V(-.7f, .62f, -.37f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(3.61f, 22.05f, -8.73f), V(4.26f, 22.8f, -10.2f), V(4.81f, 23.36f, -11.4f), V(5.2f, 23.59f, -12.21f)], [.35f, 1.41f, 1.21f, .04f], [.23f, .31f, .25f, .04f], growth, up: V(.32f, .62f, -.74f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.59f, 22.39f, 4.02f), V(-9.64f, 22.88f, 4.73f), V(-10.45f, 23.19f, 5.31f), V(-10.85f, 23.15f, 5.72f)], [.36f, 1.46f, 1.25f, .04f], [.23f, .32f, .26f, .04f], sprout, up: V(-.71f, .62f, .34f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.05f, 22.74f, 2.84f), V(10.38f, 22.87f, 3.89f), V(11.46f, 22.84f, 4.82f), V(12.12f, 22.45f, 5.65f)], [.32f, 1.26f, 1.09f, .04f], [.2f, .28f, .23f, .04f], sprout, up: V(.77f, .62f, .24f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-4.74f, 23.08f, -8.18f), V(-5.06f, 22.55f, -9.67f), V(-5.26f, 21.91f, -10.91f), V(-5.23f, 20.85f, -11.8f)], [.33f, 1.33f, 1.14f, .04f], [.21f, .29f, .24f, .04f], growth, up: V(-.39f, .62f, -.69f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(7.68f, 23.74f, -5.4f), V(8.79f, 24.11f, -5.76f), V(9.67f, 24.32f, -5.98f), V(10.21f, 24.16f, -5.94f)], [.36f, 1.46f, 1.25f, .04f], [.23f, .32f, .26f, .04f], growth, up: V(.66f, .62f, -.46f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.27f, 24.07f, -1.2f), V(-10.42f, 23.95f, -1.61f), V(-11.3f, 23.69f, -1.96f), V(-11.75f, 23.05f, -2.27f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(-.78f, .62f, -.1f)).Light(.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(6, 24.39f, 7.13f), V(6.44f, 24.43f, 8.62f), V(6.73f, 24.31f, 9.89f), V(6.71f, 23.82f, 10.85f)], [.39f, 1.57f, 1.35f, .04f], [.25f, .34f, .28f, .04f], growth, up: V(.53f, .62f, .61f)).Light(.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(.38f, 24.71f, -9.28f), V(.5f, 24.85f, -10.63f), V(.6f, 24.82f, -11.71f), V(.68f, 24.43f, -12.36f)], [.36f, 1.43f, 1.23f, .04f], [.23f, .31f, .26f, .04f], growth, up: V(.04f, .62f, -.8f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-6.53f, 25.03f, 6.56f), V(-7.26f, 25.6f, 8.12f), V(-7.81f, 25.99f, 9.46f), V(-8.05f, 26.03f, 10.52f)], [.33f, 1.3f, 1.12f, .04f], [.21f, .29f, .23f, .04f], growth, up: V(-.55f, .62f, .57f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.21f, 25.35f, -.43f), V(10.82f, 25.93f, -.5f), V(12.14f, 26.34f, -.57f), V(13.05f, 26.4f, -.61f)], [.41f, 1.65f, 1.42f, .04f], [.26f, .36f, .3f, .04f], growth, up: V(.81f, .62f, -.04f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-7.06f, 25.66f, -5.89f), V(-8.24f, 26.25f, -6.88f), V(-9.2f, 26.65f, -7.68f), V(-9.85f, 26.71f, -8.22f)], [.4f, 1.6f, 1.38f, .04f], [.26f, .35f, .29f, .04f], growth, up: V(-.6f, .62f, -.51f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(5.21f, 26.28f, -7.49f), V(6.38f, 26.83f, -8.16f), V(7.37f, 27.21f, -8.64f), V(8.14f, 27.23f, -8.73f)], [.42f, 1.69f, 1.45f, .04f], [.27f, .37f, .3f, .04f], growth, up: V(.47f, .62f, -.66f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.88f, 26.59f, 2), V(-10.6f, 26.86f, 1.73f), V(-12.04f, 26.96f, 1.44f), V(-13.08f, 26.7f, 1.02f)], [.34f, 1.36f, 1.17f, .04f], [.22f, .3f, .25f, .04f], growth, up: V(-.77f, .62f, .18f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(7.87f, 26.89f, 4.51f), V(9.27f, 27.43f, 5.17f), V(10.43f, 27.8f, 5.7f), V(11.22f, 27.81f, 6.01f)], [.4f, 1.59f, 1.36f, .04f], [.25f, .35f, .29f, .04f], growth, up: V(.7f, .62f, .4f)).Light(0)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-2.75f, 27.2f, -8.61f), V(-2.5f, 27.68f, -9.9f), V(-2.2f, 27.98f, -10.93f), V(-1.74f, 27.93f, -11.54f)], [.34f, 1.37f, 1.18f, .04f], [.22f, .3f, .25f, .04f], growth, up: V(-.23f, .62f, -.76f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(8.28f, 27.8f, -3.46f), V(9.11f, 28.27f, -4.4f), V(9.71f, 28.56f, -5.2f), V(9.88f, 28.51f, -5.86f)], [.37f, 1.46f, 1.26f, .04f], [.23f, .32f, .26f, .04f], growth, up: V(.75f, .62f, -.31f)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.32f, 28.1f, -2.99f), V(-9.83f, 27.4f, -3.58f), V(-11.06f, 26.6f, -4.07f), V(-11.91f, 25.38f, -4.42f)], [.34f, 1.38f, 1.18f, .04f], [.22f, .3f, .25f, .04f], growth, up: V(-.74f, .62f, -.27f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(4.04f, 28.39f, 7.7f), V(4.31f, 27.98f, 9.06f), V(4.46f, 27.44f, 10.17f), V(4.4f, 26.5f, 10.91f)], [.34f, 1.37f, 1.18f, .04f], [.22f, .3f, .25f, .04f], sprout, up: V(.38f, .62f, .71f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(2.18f, 28.69f, -8.27f), V(1.94f, 28.61f, -9.93f), V(1.66f, 28.39f, -11.3f), V(1.24f, 27.78f, -12.28f)], [.39f, 1.57f, 1.35f, .04f], [.25f, .35f, .28f, .04f], growth, up: V(.21f, .62f, -.77f)).Light(-.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-7.08f, 28.98f, 4.55f), V(-8.46f, 28.52f, 5.24f), V(-9.61f, 27.93f, 5.78f), V(-10.4f, 26.94f, 6.08f)], [.37f, 1.47f, 1.26f, .04f], [.23f, .32f, .26f, .04f], growth, up: V(-.66f, .62f, .43f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(8.15f, 29.27f, 1.4f), V(9.35f, 29.23f, 2.32f), V(10.29f, 29.05f, 3.15f), V(10.8f, 28.48f, 3.95f)], [.28f, 1.11f, .96f, .04f], [.18f, .25f, .2f, .04f], growth, up: V(.8f, .62f, .14f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-4.98f, 29.56f, -6.43f), V(-5.88f, 29.4f, -7.77f), V(-6.62f, 29.11f, -8.88f), V(-7.09f, 28.42f, -9.67f)], [.28f, 1.1f, .95f, .04f], [.18f, .24f, .2f, .04f], growth, up: V(-.48f, .62f, -.63f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-.66f, 29.85f, 7.97f), V(-1.22f, 30.14f, 9.37f), V(-1.73f, 30.26f, 10.5f), V(-2.24f, 30.02f, 11.21f)], [.4f, 1.62f, 1.39f, .04f], [.26f, .36f, .29f, .04f], sprout, up: V(-.06f, .62f, .8f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(5.77f, 30.14f, -5.33f), V(6.55f, 29.76f, -6.46f), V(7.15f, 29.25f, -7.38f), V(7.42f, 28.33f, -8.03f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.6f, .62f, -.54f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-7.72f, 30.43f, .04f), V(-8.85f, 30.88f, .37f), V(-9.72f, 31.16f, .69f), V(-10.15f, 31.09f, 1.03f)], [.39f, 1.55f, 1.34f, .04f], [.25f, .34f, .28f, .04f], sprout, up: V(-.79f, .62f, 0)).Light(.03f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(5.61f, 30.71f, 5.09f), V(7.04f, 31.2f, 5.81f), V(8.23f, 31.52f, 6.36f), V(9.14f, 31.48f, 6.6f)], [.32f, 1.26f, 1.09f, .04f], [.2f, .28f, .23f, .04f], sprout, up: V(.6f, .62f, .54f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-.69f, 31, -7.41f), V(-.81f, 31.62f, -8.71f), V(-.9f, 32.07f, -9.73f), V(-.96f, 32.16f, -10.33f)], [.36f, 1.45f, 1.25f, .04f], [.23f, .32f, .26f, .04f], growth, up: V(-.06f, .62f, -.8f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-4.42f, 31.28f, 5.82f), V(-5.2f, 31.13f, 7.04f), V(-5.81f, 30.83f, 8.04f), V(-6.17f, 30.15f, 8.7f)], [.31f, 1.24f, 1.06f, .04f], [.2f, .27f, .22f, .04f], sprout, up: V(-.47f, .62f, .64f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(7.06f, 31.57f, -1.28f), V(8.41f, 30.92f, -1.63f), V(9.49f, 30.17f, -1.91f), V(10.15f, 29, -2.13f)], [.3f, 1.22f, 1.05f, .04f], [.19f, .27f, .22f, .04f], growth, up: V(.8f, .62f, -.14f)).Light(.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-5.96f, 31.85f, -3.75f), V(-7.26f, 31.32f, -4.43f), V(-8.33f, 30.67f, -4.98f), V(-9.04f, 29.61f, -5.29f)], [.36f, 1.44f, 1.24f, .04f], [.23f, .32f, .26f, .04f], growth, up: V(-.67f, .62f, -.43f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(1.82f, 32.13f, 6.66f), V(2.64f, 32.28f, 7.62f), V(3.36f, 32.27f, 8.34f), V(3.99f, 31.89f, 8.62f)], [.34f, 1.36f, 1.17f, .04f], [.22f, .3f, .24f, .04f], growth, up: V(.22f, .62f, .77f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(3.05f, 32.41f, -5.94f), V(3.53f, 32.94f, -6.96f), V(3.89f, 33.3f, -7.75f), V(4.05f, 33.31f, -8.14f)], [.38f, 1.53f, 1.31f, .04f], [.24f, .34f, .28f, .04f], sprout, up: V(.38f, .62f, -.71f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-6.01f, 32.69f, 2.23f), V(-7.13f, 33.16f, 2.68f), V(-8, 33.46f, 3.03f), V(-8.46f, 33.41f, 3.24f)], [.41f, 1.62f, 1.39f, .04f], [.26f, .36f, .29f, .04f], growth, up: V(-.74f, .62f, .28f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(5.69f, 32.96f, 2.32f), V(6.75f, 32.41f, 3.44f), V(7.57f, 31.75f, 4.43f), V(7.98f, 30.67f, 5.29f)], [.29f, 1.17f, 1.01f, .04f], [.19f, .26f, .21f, .04f], growth, up: V(.75f, .62f, .3f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-2.52f, 33.24f, -5.32f), V(-2.72f, 33.06f, -6.64f), V(-2.83f, 32.75f, -7.71f), V(-2.74f, 32.04f, -8.4f)], [.32f, 1.3f, 1.11f, .04f], [.21f, .29f, .23f, .04f], sprout, up: V(-.33f, .62f, -.72f)).Light(-.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-1.66f, 33.52f, 5.37f), V(-1.48f, 34.32f, 6.98f), V(-1.26f, 34.94f, 8.3f), V(-.87f, 35.22f, 9.23f)], [.32f, 1.29f, 1.11f, .04f], [.21f, .28f, .23f, .04f], growth, up: V(-.23f, .62f, .76f)).Light(-.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(4.63f, 33.79f, -2.71f), V(5.73f, 33.97f, -3.63f), V(6.59f, 33.99f, -4.4f), V(7.09f, 33.64f, -4.97f)], [.32f, 1.27f, 1.09f, .04f], [.2f, .28f, .23f, .04f], growth, up: V(.7f, .62f, -.4f)).Light(.02f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-4.99f, 34.06f, -1.07f), V(-6.31f, 34.53f, -.98f), V(-7.36f, 34.82f, -.86f), V(-8, 34.76f, -.62f)], [.31f, 1.24f, 1.06f, .04f], [.2f, .27f, .22f, .04f], growth, up: V(-.77f, .62f, -.17f)).Light(.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(2.8f, 34.34f, 3.95f), V(3.89f, 34.8f, 5.05f), V(4.81f, 35.09f, 5.92f), V(5.49f, 35.02f, 6.45f)], [.3f, 1.19f, 1.03f, .04f], [.19f, .26f, .21f, .04f], growth, up: V(.47f, .62f, .65f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(.57f, 34.61f, -4.55f), V(.87f, 34.51f, -5.9f), V(1.13f, 34.27f, -6.97f), V(1.34f, 33.64f, -7.63f)], [.39f, 1.56f, 1.34f, .04f], [.25f, .34f, .28f, .04f], sprout, up: V(.11f, .62f, -.79f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-3.29f, 34.88f, 2.8f), V(-4.45f, 35.34f, 3.59f), V(-5.39f, 35.62f, 4.2f), V(-6.01f, 35.54f, 4.53f)], [.28f, 1.12f, .97f, .04f], [.18f, .25f, .2f, .04f], sprout, up: V(-.6f, .62f, .52f)).Light(-.01f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(4.06f, 35.15f, .15f), V(5.37f, 35.14f, .75f), V(6.4f, 34.98f, 1.31f), V(7, 34.43f, 1.89f)], [.32f, 1.29f, 1.11f, .04f], [.21f, .28f, .23f, .04f], growth, up: V(.81f, .62f, .03f)).Light(.04f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Ball(V(0, 16.46f, 12.59f), V(.75f, .75f, .75f), oldcopper).Light(.08f)); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(6.3f, 16.46f, 10.91f), V(.75f, .75f, .75f), oldcopper).Light(.08f).Pair()); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(10.91f, 16.46f, 6.3f), V(.75f, .75f, .75f), oldcopper).Light(.08f).Pair()); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(12.59f, 16.46f, 0), V(.75f, .75f, .75f), oldcopper).Light(.08f).Pair()); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(10.91f, 16.46f, -6.3f), V(.75f, .75f, .75f), oldcopper).Light(.08f).Pair()); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(6.3f, 16.46f, -10.91f), V(.75f, .75f, .75f), oldcopper).Light(.08f).Pair()); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(0, 16.46f, -12.59f), V(.75f, .75f, .75f), oldcopper).Light(.08f)); // verdigrove.py:48 cage
        s.Alone(s.Ball(V(13.25f, 21.65f, 19.71f), V(.97f, 1.06f, .97f), oldcopper).Light(.12f)); // verdigrove.py:57 cage
        s.Alone(s.Loft([V(.36f, 38.54f, 1.18f), V(.81f, 40.26f, 2.61f), V(1.22f, 41.14f, 3.95f), V(1.66f, 40.22f, 5.38f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], sprout, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(1.04f, 38.54f, .67f), V(2.75f, 39.48f, 1.79f), V(4.35f, 39.63f, 2.84f), V(6.06f, 37.93f, 3.96f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(1.22f, 38.54f, -.15f), V(3.71f, 39.66f, -.41f), V(6.05f, 39.98f, -.64f), V(8.54f, 38.46f, -.9f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(.84f, 38.54f, -.9f), V(1.86f, 39.78f, -1.99f), V(2.83f, 40.21f, -3.02f), V(3.85f, 38.81f, -4.11f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], sprout, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(.06f, 38.54f, -1.23f), V(.11f, 39.96f, -3.25f), V(.16f, 40.56f, -5.15f), V(.21f, 39.34f, -7.16f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-.74f, 38.54f, -.98f), V(-2.29f, 39.18f, -2.99f), V(-3.73f, 39.05f, -4.89f), V(-5.28f, 37.05f, -6.9f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-1.2f, 38.54f, -.27f), V(-2.68f, 40.26f, -.62f), V(-4.07f, 41.14f, -.95f), V(-5.54f, 40.22f, -1.3f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], sprout, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-1.1f, 38.54f, .56f), V(-2.81f, 39.48f, 1.5f), V(-4.43f, 39.63f, 2.39f), V(-6.15f, 37.93f, 3.33f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-.48f, 38.54f, 1.14f), V(-1.37f, 39.66f, 3.46f), V(-2.21f, 39.98f, 5.64f), V(-3.1f, 38.46f, 7.96f)], [.37f, 1.5f, 1.29f, .04f], [.24f, .33f, .27f, .04f], growth, up: V(.01f, 1.02f, 0))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.37f, 31.94f, 4.5f), V(10.3f, 31.79f, 4.06f), V(10.97f, 31.65f, 3.53f), V(11.11f, 31.5f, 2.71f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.91f, .02f, .43f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.01f, 29.92f, 4.98f), V(10.24f, 29.77f, 5.99f), V(10.23f, 29.63f, 6.84f), V(9.66f, 29.48f, 7.46f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.91f, .02f, .45f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.16f, 27.9f, 7.19f), V(11.16f, 27.75f, 6.91f), V(11.9f, 27.61f, 6.5f), V(12.18f, 27.46f, 5.71f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.83f, .02f, .58f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.42f, 25.87f, 8.65f), V(9.35f, 25.72f, 9.69f), V(9.11f, 25.58f, 10.5f), V(8.4f, 25.43f, 10.94f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.75f, .02f, .68f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.66f, 23.85f, 8.2f), V(10.68f, 23.7f, 8), V(11.45f, 23.56f, 7.66f), V(11.8f, 23.41f, 6.9f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.77f, .02f, .65f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.89f, 21.82f, 6.54f), V(11.03f, 21.67f, 7.57f), V(10.95f, 21.53f, 8.41f), V(10.34f, 21.38f, 8.98f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.87f, .02f, .51f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(11.62f, 19.8f, 5.37f), V(12.55f, 19.65f, 4.91f), V(13.2f, 19.51f, 4.37f), V(13.33f, 19.36f, 3.54f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.92f, .02f, .42f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(11.41f, 17.78f, 6.48f), V(11.58f, 17.63f, 7.5f), V(11.53f, 17.49f, 8.34f), V(10.93f, 17.34f, 8.93f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.88f, .02f, .49f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.96f, 15.75f, 7.79f), V(10.97f, 15.6f, 7.55f), V(11.73f, 15.46f, 7.18f), V(12.05f, 15.31f, 6.4f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.8f, .02f, .62f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.52f, 13.73f, 8.54f), V(9.47f, 13.58f, 9.57f), V(9.23f, 13.44f, 10.39f), V(8.52f, 13.29f, 10.84f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.75f, .02f, .67f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(4.72f, 34.85f, -6.16f), V(4.47f, 34.7f, -7.17f), V(4.09f, 34.56f, -7.92f), V(3.31f, 34.41f, -8.23f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.62f, .02f, -.79f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(6.64f, 33.09f, -6.44f), V(7.67f, 32.94f, -6.31f), V(8.46f, 32.8f, -6.02f), V(8.86f, 32.65f, -5.28f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.73f, .02f, -.7f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(8.71f, 31.33f, -6.39f), V(8.76f, 31.18f, -7.42f), V(8.61f, 31.04f, -8.25f), V(7.95f, 30.89f, -8.77f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.82f, .02f, -.59f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.32f, 29.57f, -7.17f), V(10.33f, 29.42f, -6.92f), V(11.08f, 29.28f, -6.54f), V(11.39f, 29.13f, -5.76f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.8f, .02f, -.61f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(8.43f, 27.81f, -8.92f), V(8.29f, 27.66f, -9.95f), V(7.99f, 27.52f, -10.74f), V(7.25f, 27.37f, -11.13f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.7f, .02f, -.73f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(7.39f, 26.05f, -9.99f), V(8.43f, 25.9f, -10.04f), V(9.26f, 25.76f, -9.88f), V(9.77f, 25.61f, -9.22f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.6f, .02f, -.8f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(8.19f, 24.29f, -10.01f), V(7.97f, 24.14f, -11.03f), V(7.62f, 24, -11.79f), V(6.85f, 23.85f, -12.13f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.64f, .02f, -.77f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.97f, 22.53f, -8.42f), V(10.99f, 22.38f, -8.23f), V(11.76f, 22.24f, -7.88f), V(12.1f, 22.09f, -7.12f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.77f, .02f, -.65f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.2f, 20.77f, -7.29f), V(10.26f, 20.62f, -8.32f), V(10.12f, 20.48f, -9.16f), V(9.46f, 20.33f, -9.68f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.82f, .02f, -.58f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(9.43f, 19.01f, -8.16f), V(10.46f, 18.86f, -7.97f), V(11.23f, 18.72f, -7.64f), V(11.59f, 18.57f, -6.88f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.77f, .02f, -.65f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-6.3f, 33.44f, -6.56f), V(-7.33f, 33.29f, -6.47f), V(-8.14f, 33.15f, -6.21f), V(-8.56f, 33, -5.49f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.68f, .02f, -.72f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-6.14f, 31.15f, -8.63f), V(-5.86f, 31, -9.62f), V(-5.46f, 30.86f, -10.37f), V(-4.67f, 30.71f, -10.65f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.57f, .02f, -.81f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-7.01f, 28.86f, -9.72f), V(-8.05f, 28.71f, -9.77f), V(-8.88f, 28.57f, -9.63f), V(-9.4f, 28.42f, -8.97f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(-.58f, .02f, -.81f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.92f, 26.58f, -9.07f), V(-8.8f, 26.43f, -10.1f), V(-8.52f, 26.29f, -10.9f), V(-7.78f, 26.14f, -11.3f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.69f, .02f, -.71f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.96f, 24.29f, -7.77f), V(-10.97f, 24.14f, -7.53f), V(-11.73f, 24, -7.16f), V(-12.04f, 23.85f, -6.38f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.78f, .02f, -.61f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.77f, 22, -8.14f), V(-9.75f, 21.85f, -9.18f), V(-9.55f, 21.71f, -10), V(-8.86f, 21.56f, -10.48f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(-.76f, .02f, -.64f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.38f, 19.71f, -9.66f), V(-9.42f, 19.56f, -9.62f), V(-10.24f, 19.42f, -9.4f), V(-10.7f, 19.27f, -8.7f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.65f, .02f, -.76f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-7.2f, 17.42f, -10.92f), V(-6.88f, 17.27f, -11.91f), V(-6.45f, 17.13f, -12.64f), V(-5.65f, 16.98f, -12.89f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.54f, .02f, -.84f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-7.75f, 15.14f, -9.99f), V(-8.79f, 14.99f, -10.01f), V(-9.62f, 14.85f, -9.84f), V(-10.12f, 14.7f, -9.16f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(-.6f, .02f, -.79f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.57f, 12.85f, -8.48f), V(-9.52f, 12.7f, -9.52f), V(-9.29f, 12.56f, -10.33f), V(-8.58f, 12.41f, -10.79f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.74f, .02f, -.66f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-8.66f, 33.09f, 3.73f), V(-8.94f, 32.94f, 4.73f), V(-8.98f, 32.8f, 5.57f), V(-8.45f, 32.65f, 6.23f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.91f, .02f, .4f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.69f, 31.33f, 4.05f), V(-10.6f, 31.18f, 3.56f), V(-11.24f, 31.04f, 3), V(-11.34f, 30.89f, 2.17f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.91f, .02f, .39f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.99f, 29.57f, 5.99f), V(-10.13f, 29.42f, 7.02f), V(-10.06f, 29.28f, 7.86f), V(-9.44f, 29.13f, 8.44f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(-.85f, .02f, .51f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.79f, 27.81f, 7.94f), V(-10.8f, 27.66f, 7.72f), V(-11.57f, 27.52f, 7.36f), V(-11.9f, 27.37f, 6.59f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.77f, .02f, .63f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.8f, 26.05f, 7.69f), V(-9.81f, 25.9f, 8.72f), V(-9.63f, 25.76f, 9.55f), V(-8.95f, 25.61f, 10.05f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.78f, .02f, .62f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-11, 24.29f, 6.15f), V(-11.96f, 24.14f, 5.76f), V(-12.66f, 24, 5.28f), V(-12.85f, 23.85f, 4.46f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(-.86f, .02f, .49f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-12.15f, 22.53f, 4.92f), V(-12.45f, 22.38f, 5.91f), V(-12.51f, 22.24f, 6.75f), V(-11.99f, 22.09f, 7.42f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.92f, .02f, .38f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-11.79f, 20.77f, 5.09f), V(-12.71f, 20.62f, 4.61f), V(-13.35f, 20.48f, 4.06f), V(-13.46f, 20.33f, 3.23f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.91f, .02f, .4f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-10.24f, 19.01f, 6.87f), V(-10.33f, 18.86f, 7.9f), V(-10.22f, 18.72f, 8.74f), V(-9.58f, 18.57f, 9.28f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(-.82f, .02f, .56f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(-9.72f, 17.25f, 8.46f), V(-10.75f, 17.1f, 8.28f), V(-11.52f, 16.96f, 7.94f), V(-11.88f, 16.81f, 7.18f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(-.74f, .02f, .66f)).Light(.05f)); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(12.06f, 7.39f, 7.74f), V(12.95f, 7.92f, 7.98f), V(13.8f, 8.18f, 8.21f), V(14.7f, 7.83f, 8.45f)], [.26f, 1.06f, .91f, .04f], [.17f, .23f, .19f, .04f], sprout, up: V(.01f, 1.02f, 0)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(12.06f, 7.39f, -7.74f), V(12.95f, 7.92f, -7.5f), V(13.8f, 8.18f, -7.28f), V(14.7f, 7.83f, -7.04f)], [.26f, 1.06f, .91f, .04f], [.17f, .23f, .19f, .04f], sprout, up: V(.01f, 1.02f, 0)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(0, 20.97f, 22.1f), V(0, 20.42f, 23.16f), V(0, 19.45f, 23.22f)], [.92f, .52f, .11f], null, oldcopper).Light(.05f)); // verdigrove.py:86 verdigrove
        s.Alone(s.Loft([V(-2.11f, 22.94f, 19.21f), V(-2.46f, 22.99f, 19), V(-2.81f, 23.04f, 18.79f), V(-3.15f, 23.09f, 18.57f), V(-3.5f, 23.14f, 18.36f), V(-3.85f, 23.19f, 18.15f), V(-4.2f, 23.23f, 17.94f)], [0, .39f, .49f, .52f, .49f, .39f, 0], [0, .68f, .86f, .91f, .86f, .68f, 0], groveeye, up: V(.2f, .97f, -.12f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.49f, 22.42f, 18.98f), V(3.33f, 23.17f, 18.89f), V(3.18f, 23.91f, 18.8f)], [.04f, .39f, .04f], null, grovepit, up: V(.85f, .12f, -.51f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(3.08f, 19.92f, 15.31f), V(3.08f, 20.08f, 17.78f), V(1.94f, 20.32f, 20.77f)], [.18f, .23f, .14f], null, grovepit).Pair()); // verdigrove.py:89 verdigrove
        s.Alone(s.Loft([V(-5.63f, 26.03f, 13.12f), V(-6.47f, 26.64f, 12.91f), V(-7.26f, 26.97f, 12.66f), V(-8.1f, 26.71f, 12.27f)], [.27f, 1.1f, .95f, .04f], [.18f, .24f, .2f, .04f], sprout, up: V(.01f, 1, .2f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(2.82f, 21.74f, 13.25f), V(3.95f, 21.82f, 13.37f), V(5.02f, 21.57f, 13.27f), V(6.16f, 20.47f, 12.64f)], [.35f, 1.41f, 1.21f, .04f], [.23f, .31f, .25f, .04f], growth, up: V(.01f, .87f, .53f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(4.2f, 23.23f, 17.94f), V(3.85f, 23.19f, 18.15f), V(3.5f, 23.14f, 18.36f), V(3.15f, 23.09f, 18.57f), V(2.81f, 23.04f, 18.79f), V(2.46f, 22.99f, 19), V(2.11f, 22.94f, 19.21f)], [0, .39f, .49f, .52f, .49f, .39f, 0], [0, .68f, .86f, .91f, .86f, .68f, 0], groveeye, up: V(-.2f, .97f, -.12f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(5.63f, 26.47f, 13.05f), V(6.47f, 27.08f, 12.84f), V(7.26f, 27.41f, 12.59f), V(8.1f, 27.15f, 12.2f)], [.27f, 1.1f, .95f, .04f], [.18f, .24f, .2f, .04f], sprout, up: V(.01f, 1, .2f))); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.51f, 18.91f, 10.87f), V(11.2f, 19.41f, 11.43f), V(11.86f, 19.67f, 11.81f), V(12.56f, 19.46f, 11.84f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(12.01f, 17.23f, 11.73f), V(11.56f, 17.7f, 12.58f), V(11.13f, 17.95f, 13.24f), V(10.68f, 17.72f, 13.56f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(12.77f, 13.87f, 12.04f), V(13.47f, 14.36f, 12.6f), V(14.12f, 14.63f, 12.98f), V(14.82f, 14.42f, 13.01f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(12.69f, 10.74f, 12.14f), V(12.24f, 11.21f, 13), V(11.82f, 11.46f, 13.66f), V(11.37f, 11.23f, 13.98f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(11.48f, 9.12f, 12.56f), V(12.18f, 9.61f, 13.12f), V(12.83f, 9.88f, 13.5f), V(13.53f, 9.67f, 13.53f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.59f, 9.6f, 12.8f), V(10.14f, 10.08f, 13.66f), V(9.72f, 10.33f, 14.32f), V(9.27f, 10.1f, 14.64f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], sprout, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(10.54f, 10.83f, 12.83f), V(11.24f, 11.32f, 13.39f), V(11.9f, 11.59f, 13.77f), V(12.6f, 11.37f, 13.8f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
        s.Alone(s.Loft([V(11.46f, 11.44f, 12.67f), V(11.01f, 11.91f, 13.53f), V(10.58f, 12.17f, 14.18f), V(10.14f, 11.94f, 14.51f)], [.23f, .92f, .79f, .04f], [.15f, .2f, .17f, .04f], growth, up: V(.01f, .82f, .6f)).Pair()); // verdigrove.py:21 leaf, painted there
    }
}
