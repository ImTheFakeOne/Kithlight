using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Bitterush
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(20)] public static void Make(Sculpt s)
    {
        var reedfur = new Coat(Stuff.Leaf, 0xA37C4C, 0x68472E, Gloss: 0); // 1A1210 33221C 4C3324 68472E 865F3B A37C4C BF9B64 D8BA83 EED9A6
        var reedpale = new Coat(Stuff.Leaf, 0xC9AC7E, 0x927351, Gloss: 0); // 221814 54402E 73583E 927351 AF9167 C9AC7E DEC596 EDDAAF F8ECC8
        var dagger = new Coat(Stuff.Skin, 0xB7A04C, 0x827235, Gloss: .4f); // 17150F 4B4324 665A2C 827235 9D893F B7A04C CDB55F DDC978 ECDC92
        var bitternpit = new Coat(Stuff.Skin, 0x1F1416, 0x130C0E, Gloss: 0); // 0C080A 130C0E 1F1416 302022
        var bitterneye = new Coat(Stuff.Ember, 0xFFCA60, Gloss: 0, Glow: .9f); // 3A1410 C0641C E99A27 FFCA60 FFF0A8
        var reeddark = new Coat(Stuff.Leaf, 0x4F3329, 0x362321, Gloss: 0); // 120C0E 22161A 2C1C1D 362321 422A25 4F3329 5D3C2E 6B4733 7A5238
        var marsh = new Coat(Stuff.Skin, 0x3D7E7A, 0x25555A, Gloss: .2f); // 0E1A20 17323A 1D434A 25555A 2E696A 3D7E7A 529488 70AB98 92C2A8
        var shank = new Coat(Stuff.Skin, 0x808E3D, 0x596A2D, Gloss: .2f); // 141A10 36431F 475626 596A2D 6C7C35 808E3D 94A048 A8B157 BCC266
        var stem = new Coat(Stuff.Fungus, 0x5F813E, 0x39572E, Gloss: 0); // 10180F 1F3320 2B4427 39572E 4A6B36 5F813E 779749 94AC58 B2C06A
        var mace = new Coat(Stuff.Skin, 0x8A532E, 0x5C3320, Gloss: 0); // 170C0C 331A16 47261B 5C3320 734226 8A532E A26739 B97E49 CF985C

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 11.63f, -11.94f), V(0, 13.62f, -7.99f), V(0, 15.79f, -1.84f), V(0, 18.8f, 3.75f), V(0, 22.04f, 6.35f)], [1.08f, 3.97f, 5.41f, 4.42f, 2.8f], [.9f, 3.79f, 5.59f, 4.87f, 3.07f], reedfur); // bitterush.py:27 bitterush, painted there
        s.Loft([V(0, 21.07f, 5.57f), V(0, 27.15f, 7.92f), V(0, 31.21f, 4.85f), V(0, 34.56f, 6.06f)], [3.13f, 2.48f, 2.12f, 2.02f], [3.5f, 2.76f, 2.3f, 2.12f], reedfur, up: V(0, .3f, -1)); // bitterush.py:32 bitterush, painted there
        s.Use("bib0");
        s.Loft([V(1.7f, 25.82f, 8.07f), V(2.51f, 23.55f, 8.84f), V(2.63f, 20.67f, 9.22f)], [.85f, 1.06f, .11f], [.48f, .48f, .09f], reedpale, up: V(.85f, .12f, .54f)).Pair(); // anatomy.py:8 lock
        s.Loft([V(0, 25.82f, 9), V(0, 23.14f, 10.21f), V(0, 19.75f, 10.66f)], [.85f, 1.06f, .11f], [.48f, .48f, .09f], reedpale, up: V(.01f, .12f, 1)); // anatomy.py:8 lock
        s.Use("bib1");
        s.Loft([V(.97f, 25.82f, 8.76f), V(1.43f, 23.34f, 9.84f), V(1.5f, 20.21f, 10.28f)], [.85f, 1.06f, .11f], [.48f, .48f, .09f], reedfur, up: V(.49f, .12f, .87f)).Pair(); // anatomy.py:8 lock
        s.Use("head");
        s.Loft([V(0, 34.41f, 3.67f), V(0, 35, 5.5f), V(0, 34.95f, 7.52f), V(0, 34.63f, 9.37f)], [1.56f, 2.3f, 2.02f, 1.1f], [1.56f, 2.12f, 1.84f, 1.01f], reedfur, up: V(0, 1, -.02f)); // bitterush.py:36 bitterush, painted there
        s.Use("eye-1.08.78");
        s.Loft([V(-.67f, 35.11f, 9.06f), V(-.93f, 35.11f, 8.74f), V(-1.19f, 35.11f, 8.41f), V(-1.45f, 35.11f, 8.09f), V(-1.71f, 35.11f, 7.77f), V(-1.97f, 35.11f, 7.45f), V(-2.22f, 35.11f, 7.12f)], [0, .39f, .49f, .52f, .49f, .39f, 0], [0, .8f, 1.01f, 1.07f, 1.01f, .8f, 0], bitternpit, up: V(-.11f, .99f, .09f)); // anatomy.py:12 lambda
        s.Use("nape");
        s.Loft([V(.64f, 36.29f, 5.65f), V(1.02f, 36.4f, 3.3f), V(1.47f, 35.72f, .42f)], [.63f, .78f, .11f], [.35f, .35f, .09f], reeddark, up: V(.01f, 1.02f, 0)).Pair(); // anatomy.py:8 lock
        s.Use("w-1");
        s.Loft([V(3.25f, 19.17f, 3.2f), V(5.05f, 17.26f, -1.84f), V(4.51f, 14.17f, -8.54f), V(2.02f, 10.89f, -12.31f)], [1.29f, 2.48f, 2.12f, .37f], [.92f, 1.29f, 1.01f, .28f], reedfur, up: V(1, .25f, 0)).Light(.03f).Pair(); // bitterush.py:43 bitterush, painted there
        s.Use("f-10");
        s.Loft([V(5.05f, 16.16f, -3.38f), V(4.22f, 13.58f, -8.31f), V(2.39f, 10.34f, -14.33f)], [.96f, 1.2f, .11f], [.36f, .36f, .09f], marsh, up: V(1.01f, .12f, 0)).Pair(); // anatomy.py:8 lock
        s.Use("f-11");
        s.Loft([V(5.05f, 15.27f, -4.61f), V(4.1f, 12.92f, -8.65f), V(2.12f, 9.97f, -13.6f)], [.96f, 1.2f, .11f], [.36f, .36f, .09f], reeddark, up: V(1.01f, .12f, 0)).Pair(); // anatomy.py:8 lock
        s.Use("f-12");
        s.Loft([V(5.05f, 14.38f, -5.83f), V(3.97f, 12.27f, -9), V(1.84f, 9.6f, -12.86f)], [.96f, 1.2f, .11f], [.36f, .36f, .09f], marsh, up: V(1.01f, .12f, 0)).Pair(); // anatomy.py:8 lock
        s.Use("f-13");
        s.Loft([V(5.05f, 13.48f, -7.06f), V(3.85f, 11.61f, -9.34f), V(1.56f, 9.24f, -12.13f)], [.96f, 1.2f, .11f], [.36f, .36f, .09f], reeddark, up: V(1.01f, .12f, 0)).Pair(); // anatomy.py:8 lock
        s.Use("th-1");
        s.Loft([V(-2.21f, 12.54f, -2.76f), V(-2.25f, 9.6f, -3.38f), V(-2.3f, 6.66f, -4)], [1.75f, 1.1f, .66f], [2.02f, 1.29f, .74f], marsh, up: V(0, 0, 1)); // bitterush.py:48 bitterush
        s.Use("sk-1");
        s.Loft([V(-2.3f, 6.66f, -4), V(-2.21f, 3.47f, -2.6f), V(-2.12f, .64f, -1.2f)], [.74f, .57f, .64f], null, shank); // bitterush.py:48 bitterush
        s.Use("tq-1-0.55");
        s.Loft([V(-2.12f, .74f, -1.2f), V(-3.23f, .97f, .37f), V(-4.34f, .32f, 1.94f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("tq-10");
        s.Loft([V(-2.12f, .74f, -1.2f), V(-2.34f, .97f, 1.01f), V(-2.56f, .32f, 3.22f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("tq-10.55");
        s.Loft([V(-2.12f, .74f, -1.2f), V(-1.32f, .97f, .37f), V(-.52f, .32f, 1.94f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("tq-13.0");
        s.Loft([V(-2.12f, .74f, -1.2f), V(-1.83f, .97f, -2.38f), V(-1.54f, .32f, -3.56f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("eye1.08.78");
        s.Loft([V(2.22f, 35.11f, 7.12f), V(1.97f, 35.11f, 7.45f), V(1.71f, 35.11f, 7.77f), V(1.45f, 35.11f, 8.09f), V(1.19f, 35.11f, 8.41f), V(.93f, 35.11f, 8.74f), V(.67f, 35.11f, 9.06f)], [0, .39f, .49f, .52f, .49f, .39f, 0], [0, .8f, 1.01f, 1.07f, 1.01f, .8f, 0], bitternpit, up: V(.11f, .99f, .09f)); // anatomy.py:12 lambda
        s.Use("w1");
        s.Use("f10");
        s.Use("f11");
        s.Use("f12");
        s.Use("f13");
        s.Use("th1");
        s.Loft([V(2.21f, 12.54f, -2.76f), V(2.25f, 9.6f, -2.97f), V(2.3f, 6.66f, -3.17f)], [1.75f, 1.1f, .66f], [2.02f, 1.29f, .74f], marsh, up: V(0, 0, 1)); // bitterush.py:48 bitterush
        s.Use("sk1");
        s.Loft([V(2.3f, 6.66f, -3.17f), V(2.21f, 3.47f, -1.36f), V(2.12f, .64f, .46f)], [.74f, .57f, .64f], null, shank); // bitterush.py:48 bitterush
        s.Use("tq1-0.55");
        s.Loft([V(2.12f, .74f, .46f), V(1.32f, .97f, 2.03f), V(.52f, .32f, 3.6f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("tq10");
        s.Loft([V(2.12f, .74f, .46f), V(2.34f, .97f, 2.67f), V(2.56f, .32f, 4.88f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("tq10.55");
        s.Loft([V(2.12f, .74f, .46f), V(3.23f, .97f, 2.03f), V(4.34f, .32f, 3.6f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("tq13.0");
        s.Loft([V(2.12f, .74f, .46f), V(2.17f, .97f, -.72f), V(2.22f, .32f, -1.91f)], [.51f, .4f, .11f], null, shank); // bitterush.py:49 bitterush
        s.Use("rest");
        s.Alone(s.Loft([V(0, 34.88f, 8.44f), V(0, 34.9f, 11.57f), V(0, 34.71f, 17.65f)], [1.06f, .66f, .06f], [.74f, .51f, .06f], dagger, up: V(0, 1, -.02f))); // bitterush.py:37 bitterush
        s.Alone(s.Loft([V(0, 34.05f, 8.46f), V(0, 34.03f, 11.59f), V(0, 34.23f, 16.55f)], [.92f, .55f, .05f], [.51f, .37f, .05f], dagger, up: V(0, 1, -.02f)).Light(-.12f)); // bitterush.py:37 bitterush
        s.Alone(s.Loft([V(-1.16f, 34.87f, 8.98f), V(-1.34f, 34.87f, 8.76f), V(-1.53f, 34.87f, 8.53f), V(-1.71f, 34.87f, 8.3f), V(-1.89f, 34.87f, 8.07f), V(-2.07f, 34.87f, 7.85f), V(-2.26f, 34.87f, 7.62f)], [0, .27f, .35f, .37f, .35f, .27f, 0], [0, .48f, .61f, .65f, .61f, .48f, 0], bitterneye, up: V(-.11f, .99f, .09f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(1.85f, 34.3f, 8.42f), V(1.91f, 34.83f, 8.46f), V(1.97f, 35.37f, 8.51f)], [.05f, .37f, .05f], null, bitternpit, up: V(.63f, 0, -.78f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(1.1f, 33.97f, 8.65f), V(1.61f, 33.47f, 6.82f), V(1.38f, 32.32f, 4.63f)], [.32f, .46f, .18f], null, reeddark).Pair()); // bitterush.py:40 bitterush
        s.Alone(s.Loft([V(2.26f, 34.87f, 7.62f), V(2.07f, 34.87f, 7.85f), V(1.89f, 34.87f, 8.07f), V(1.71f, 34.87f, 8.3f), V(1.53f, 34.87f, 8.53f), V(1.34f, 34.87f, 8.76f), V(1.16f, 34.87f, 8.98f)], [0, .27f, .35f, .37f, .35f, .27f, 0], [0, .48f, .61f, .65f, .61f, .48f, 0], bitterneye, up: V(.11f, .99f, .09f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(-1.26f, 17.69f, -7.68f), V(-2.29f, 23.07f, -10.74f), V(-3.1f, 27.24f, -13.13f), V(-3.56f, 29.63f, -14.49f)], [.61f, .52f, .43f, .3f], null, stem)); // bitterush.py:17 cattail
        s.Alone(s.Loft([V(-3.01f, 26.77f, -12.86f), V(-3.14f, 27.48f, -13.26f), V(-3.64f, 30.08f, -14.74f), V(-3.79f, 30.87f, -15.19f)], [.73f, 1.46f, 1.46f, .55f], null, mace)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(-3.73f, 30.56f, -15.01f), V(-4.04f, 32.13f, -15.91f), V(-4.31f, 33.55f, -16.72f)], [.33f, .19f, .05f], null, reedpale)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(1.44f, 18.56f, -5.22f), V(2.2f, 25.42f, -9.21f), V(2.66f, 30.74f, -12.37f), V(2.84f, 33.79f, -14.21f)], [.61f, .52f, .43f, .3f], null, stem)); // bitterush.py:17 cattail
        s.Alone(s.Loft([V(2.63f, 30.27f, -12.08f), V(2.67f, 30.98f, -12.51f), V(2.83f, 33.57f, -14.08f), V(2.87f, 34.36f, -14.56f)], [.73f, 1.46f, 1.46f, .55f], null, mace)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(2.85f, 34.04f, -14.37f), V(2.95f, 35.62f, -15.32f), V(3.03f, 37.03f, -16.18f)], [.33f, .19f, .05f], null, reedpale)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(-.72f, 19.21f, -3.38f), V(-1.35f, 27.2f, -8.01f), V(-2.05f, 33.4f, -11.69f), V(-2.57f, 36.95f, -13.83f)], [.61f, .52f, .43f, .3f], null, stem)); // bitterush.py:17 cattail
        s.Alone(s.Loft([V(-1.98f, 32.93f, -11.4f), V(-2.09f, 33.64f, -11.83f), V(-2.46f, 36.22f, -13.38f), V(-2.58f, 37, -13.86f)], [.73f, 1.46f, 1.46f, .55f], null, mace)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(-2.53f, 36.68f, -13.67f), V(-2.76f, 38.25f, -14.61f), V(-2.97f, 39.65f, -15.46f)], [.33f, .19f, .05f], null, reedpale)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(.36f, 18.13f, -6.45f), V(.36f, 22.66f, -9.05f), V(.18f, 26.19f, -11.08f), V(-.03f, 28.21f, -12.25f)], [.61f, .52f, .43f, .3f], null, stem)); // bitterush.py:17 cattail
        s.Alone(s.Loft([V(.23f, 25.71f, -10.81f), V(.16f, 26.43f, -11.22f), V(-.12f, 29.04f, -12.73f), V(-.2f, 29.84f, -13.19f)], [.73f, 1.46f, 1.46f, .55f], null, mace)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(-.17f, 29.52f, -13.01f), V(-.33f, 31.11f, -13.93f), V(-.48f, 32.53f, -14.76f)], [.33f, .19f, .05f], null, reedpale)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(1.8f, 19.65f, -2.15f), V(3.09f, 25.15f, -5.21f), V(4.02f, 29.43f, -7.54f), V(4.52f, 31.87f, -8.84f)], [.61f, .52f, .43f, .3f], null, stem)); // bitterush.py:17 cattail
        s.Alone(s.Loft([V(3.93f, 28.95f, -7.29f), V(4.07f, 29.67f, -7.67f), V(4.6f, 32.31f, -9.07f), V(4.76f, 33.11f, -9.5f)], [.73f, 1.46f, 1.46f, .55f], null, mace)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(4.7f, 32.79f, -9.33f), V(5.02f, 34.39f, -10.18f), V(5.31f, 35.83f, -10.94f)], [.33f, .19f, .05f], null, reedpale)); // bitterush.py:18 cattail
        s.Alone(s.Loft([V(1.26f, 17.37f, -8.6f), V(2.42f, 21.43f, -10.66f), V(3.83f, 26.4f, -15.63f)], [.77f, .97f, .11f], [.24f, .24f, .09f], stem, up: V(.01f, .02f, 1)).Light(.04f)); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-1.99f, 18.02f, -6.76f), V(-4.56f, 22.75f, -9.18f), V(-7.71f, 28.52f, -14.6f)], [.77f, .97f, .11f], [.24f, .24f, .09f], stem, up: V(.01f, .02f, 1)).Light(-.04f)); // anatomy.py:8 lock
        s.Alone(s.Loft([V(2.35f, 18.89f, -4.3f), V(3.89f, 23.32f, -6.36f), V(5.78f, 28.74f, -11.32f)], [.77f, .97f, .11f], [.24f, .24f, .09f], stem, up: V(.01f, .02f, 1)).Light(.04f)); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-2.17f, 19.54f, -2.45f), V(-3.34f, 23.71f, -4.28f), V(-4.78f, 28.81f, -8.97f)], [.77f, .97f, .11f], [.24f, .24f, .09f], stem, up: V(.01f, .02f, 1)).Light(-.04f)); // anatomy.py:8 lock
        s.Alone(s.Loft([V(0, 18.45f, -5.53f), V(.82f, 24.11f, -8.57f), V(1.83f, 31.01f, -14.74f)], [.77f, .97f, .11f], [.24f, .24f, .09f], stem, up: V(.01f, .02f, 1)).Light(.04f)); // anatomy.py:8 lock
    }
}
