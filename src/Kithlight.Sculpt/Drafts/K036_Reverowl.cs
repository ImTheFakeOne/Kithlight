using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Reverowl
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(36)] public static void Make(Sculpt s)
    {
        var rose = new Coat(Stuff.Petal, 0xB06774, 0x763A52, Gloss: 0); // 1F0F1E 3F1E34 5A2A43 763A52 934E61 B06774 C9848B DEA4A5 EFC6C0
        var rosedark = new Coat(Stuff.Petal, 0x723650, 0x4B213B, Gloss: 0); // 170B18 2B1428 3B1A32 4B213B 5E2A45 723650 86455D 9A586C AE6E7C
        var cream = new Coat(Stuff.Skin, 0xDAC4AB, 0x9F847E, Gloss: 0); // 241722 54404A 7B6265 9F847E BFA595 DAC4AB EDDDC2 F9EED9 FFFAF0
        var owlpit = new Coat(Stuff.Skin, 0x241424, 0x150C18, Gloss: 0); // 0E0810 150C18 241424 382238
        var owleye = new Coat(Stuff.Ember, 0xF9C45D, Gloss: 0, Glow: .9f); // 3A1810 B06A1C DE9928 F9C45D FFE9A0
        var beak = new Coat(Stuff.Horn, 0xB8843C, 0x81552E, Gloss: .4f); // 1B1016 4C2F24 664129 81552E 9C6B34 B8843C CF9C4D E0B468 F0CD84
        var pearl = new Coat(Stuff.Ember, 0xE6E0FA, Gloss: 0, Glow: .9f); // 2C2448 6A5AA0 9988CC C4B7EA E6E0FA FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 7.22f, -3.14f), V(0, 9.76f, -1.41f), V(0, 14.44f, -.07f), V(0, 19.68f, .78f), V(0, 24.04f, 1.57f), V(0, 26.66f, 2.08f)], [1.76f, 4.58f, 5.98f, 6.07f, 4.58f, 3.52f], [1.76f, 4.05f, 5.28f, 5.28f, 4.22f, 3.34f], rose, up: V(0, -.06f, 1)); // reverowl.py:9 reverowl, painted there
        s.Use("tl0");
        s.Loft([V(1.58f, 9.91f, -3.87f), V(2.37f, 7.23f, -6.67f), V(3.33f, 3.04f, -9.74f)], [1.13f, 1.41f, .11f], [.25f, .25f, .09f], rose, up: V(.01f, .95f, -.37f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Use("tl1");
        s.Loft([V(1.06f, 9.91f, -3.87f), V(1.58f, 7.15f, -6.68f), V(2.22f, 2.86f, -9.75f)], [1.13f, 1.41f, .11f], [.25f, .25f, .09f], rosedark, up: V(.01f, .95f, -.37f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Use("tl2");
        s.Loft([V(.53f, 9.91f, -3.87f), V(.79f, 7.07f, -6.68f), V(1.11f, 2.68f, -9.77f)], [1.13f, 1.41f, .11f], [.25f, .25f, .09f], rose, up: V(.01f, .95f, -.37f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Use("tl3");
        s.Loft([V(0, 9.91f, -3.87f), V(0, 6.99f, -6.69f), V(0, 2.51f, -9.78f)], [1.13f, 1.41f, .11f], [.25f, .25f, .09f], rosedark, up: V(.01f, .95f, -.37f)).Light(-.03f); // anatomy.py:8 lock
        s.Use("tl4");
        s.Use("tl5");
        s.Use("tl6");
        s.Use("ru0");
        s.Loft([V(3.2f, 25.51f, .66f), V(4.84f, 23.58f, -.15f), V(5.6f, 21.09f, -.56f)], [1.34f, 1.67f, .11f], [.75f, .75f, .09f], cream, up: V(.91f, .12f, -.41f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Loft([V(2.96f, 25.35f, 3.35f), V(4.48f, 22.91f, 4.09f), V(5.18f, 19.78f, 4.25f)], [1.34f, 1.67f, .11f], [.75f, .75f, .09f], cream, up: V(.85f, .12f, .54f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Loft([V(0, 25.27f, 4.64f), V(0, 22.58f, 6.12f), V(0, 19.16f, 6.56f)], [1.34f, 1.67f, .11f], [.75f, .75f, .09f], cream, up: V(.01f, .12f, 1)).Light(-.03f); // anatomy.py:8 lock
        s.Use("ru1");
        s.Loft([V(3.51f, 25.43f, 2.03f), V(5.31f, 23.24f, 2.01f), V(6.14f, 20.42f, 1.89f)], [1.34f, 1.67f, .11f], [.75f, .75f, .09f], rose, up: V(1, .12f, .07f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Loft([V(1.69f, 25.29f, 4.3f), V(2.55f, 22.67f, 5.58f), V(2.95f, 19.33f, 5.95f)], [1.34f, 1.67f, .11f], [.75f, .75f, .09f], rose, up: V(.49f, .12f, .87f)).Light(-.03f).Pair(); // anatomy.py:8 lock
        s.Use("head");
        s.Loft([V(0, 28.52f, -1.74f), V(0, 29.15f, -.09f), V(0, 29.35f, 2.52f), V(0, 28.98f, 5.15f), V(0, 28.66f, 6.47f)], [1.76f, 4.22f, 5.28f, 4.58f, 2.82f], [1.67f, 3.87f, 4.58f, 4.31f, 3.08f], rose, up: V(0, 1.06f, -.04f)); // reverowl.py:14 reverowl, painted there
        s.Use("cr0");
        s.Loft([V(0, 33.44f, 2.17f), V(0, 35.53f, .05f), V(0, 37.22f, -2.92f)], [.86f, 1.14f, .07f], [.48f, .48f, .07f], rose, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl
        s.Use("cr1");
        s.Loft([V(-.99f, 32.77f, 2.07f), V(-2.25f, 35.25f, -.44f), V(-3.72f, 37.26f, -3.97f)], [.89f, 1.19f, .07f], [.5f, .5f, .07f], rosedark, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl
        s.Use("cr2");
        s.Loft([V(.99f, 32.77f, 2.07f), V(2.19f, 35.12f, -.31f), V(4.14f, 37.03f, -3.66f)], [.89f, 1.19f, .07f], [.5f, .5f, .07f], rosedark, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl
        s.Use("cr3");
        s.Loft([V(1.99f, 32.1f, 1.98f), V(3.75f, 35.43f, -1.39f), V(5.94f, 38.13f, -6.14f)], [.99f, 1.32f, .07f], [.55f, .55f, .07f], rose, up: V(0, .82f, .67f)).Light(.03f).Pair(); // reverowl.py:18 reverowl
        s.Use("cr4");
        s.Use("cr5");
        s.Loft([V(-2.91f, 31.48f, 1.89f), V(-5.38f, 36.12f, -2.8f), V(-9.1f, 39.87f, -9.41f)], [1.12f, 1.5f, .07f], [.63f, .63f, .07f], rosedark, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl, painted there
        s.Use("cr6");
        s.Loft([V(2.91f, 31.48f, 1.89f), V(5.47f, 36.32f, -3), V(8.91f, 40.23f, -9.88f)], [1.12f, 1.5f, .07f], [.63f, .63f, .07f], rosedark, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl, painted there
        s.Use("cr7");
        s.Loft([V(-3.6f, 31.01f, 1.83f), V(-5.29f, 33.76f, -.95f), V(-7.36f, 35.98f, -4.86f)], [.86f, 1.14f, .07f], [.48f, .48f, .07f], rose, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl
        s.Use("cr8");
        s.Loft([V(3.6f, 31.01f, 1.83f), V(5.23f, 33.63f, -.82f), V(7.76f, 35.74f, -4.54f)], [.86f, 1.14f, .07f], [.48f, .48f, .07f], rose, up: V(0, .82f, .67f)).Light(.03f); // reverowl.py:18 reverowl
        s.Use("rim");
        s.Loft([V(-5.08f, 28.72f, 4.52f), V(-4.48f, 28.72f, 4.72f), V(-3.88f, 28.72f, 4.93f), V(-3.28f, 28.72f, 5.13f), V(-2.68f, 28.72f, 5.34f), V(-2.08f, 28.72f, 5.54f), V(-1.48f, 28.72f, 5.74f), V(-.88f, 28.72f, 5.95f), V(-.28f, 28.72f, 6.15f), V(.32f, 28.72f, 6.36f), V(.92f, 28.72f, 6.56f)], [0, .53f, .7f, .81f, .86f, .88f, .86f, .81f, .7f, .53f, 0], [0, 2.43f, 3.24f, 3.71f, 3.97f, 4.05f, 3.97f, 3.71f, 3.24f, 2.43f, 0], rosedark, up: V(.01f, 1, -.04f)); // reverowl.py:21 reverowl
        s.Loft([V(-.92f, 28.72f, 6.56f), V(-.32f, 28.72f, 6.36f), V(.28f, 28.72f, 6.15f), V(.88f, 28.72f, 5.95f), V(1.48f, 28.72f, 5.74f), V(2.08f, 28.72f, 5.54f), V(2.68f, 28.72f, 5.34f), V(3.28f, 28.72f, 5.13f), V(3.88f, 28.72f, 4.93f), V(4.48f, 28.72f, 4.72f), V(5.08f, 28.72f, 4.52f)], [0, .53f, .7f, .81f, .86f, .88f, .86f, .81f, .7f, .53f, 0], [0, 2.43f, 3.24f, 3.71f, 3.97f, 4.05f, 3.97f, 3.71f, 3.24f, 2.43f, 0], rosedark, up: V(-.01f, 1, -.04f)); // reverowl.py:21 reverowl
        s.Use("dish");
        s.Loft([V(-4.76f, 28.73f, 4.95f), V(-4.25f, 28.73f, 5.13f), V(-3.73f, 28.73f, 5.3f), V(-3.22f, 28.73f, 5.48f), V(-2.7f, 28.73f, 5.66f), V(-2.18f, 28.73f, 5.83f), V(-1.67f, 28.73f, 6.01f), V(-1.15f, 28.73f, 6.18f), V(-.63f, 28.73f, 6.36f), V(-.12f, 28.73f, 6.53f), V(.4f, 28.73f, 6.71f)], [0, .5f, .67f, .77f, .82f, .84f, .82f, .77f, .67f, .5f, 0], [0, 2.11f, 2.82f, 3.23f, 3.45f, 3.52f, 3.45f, 3.23f, 2.82f, 2.11f, 0], cream, up: V(.01f, 1, -.04f)); // reverowl.py:21 reverowl, painted there
        s.Loft([V(-.4f, 28.73f, 6.71f), V(.12f, 28.73f, 6.53f), V(.63f, 28.73f, 6.36f), V(1.15f, 28.73f, 6.18f), V(1.67f, 28.73f, 6.01f), V(2.18f, 28.73f, 5.83f), V(2.7f, 28.73f, 5.66f), V(3.22f, 28.73f, 5.48f), V(3.73f, 28.73f, 5.3f), V(4.25f, 28.73f, 5.13f), V(4.76f, 28.73f, 4.95f)], [0, .5f, .67f, .77f, .82f, .84f, .82f, .77f, .67f, .5f, 0], [0, 2.11f, 2.82f, 3.23f, 3.45f, 3.52f, 3.45f, 3.23f, 2.82f, 2.11f, 0], cream, up: V(-.01f, 1, -.04f)); // reverowl.py:21 reverowl, painted there
        s.Use("eye-1.07.24");
        s.Loft([V(-.33f, 29.78f, 6.93f), V(-.94f, 29.58f, 6.73f), V(-1.56f, 29.38f, 6.53f), V(-2.17f, 29.18f, 6.33f), V(-2.78f, 28.98f, 6.13f), V(-3.4f, 28.78f, 5.93f), V(-4.01f, 28.58f, 5.73f)], [0, .63f, .8f, .85f, .8f, .63f, 0], [0, 1.3f, 1.64f, 1.74f, 1.64f, 1.3f, 0], owlpit, up: V(-.27f, .95f, -.13f)); // anatomy.py:12 lambda
        s.Use("brow-1");
        s.Loft([V(.37f, 29.55f, 7.55f), V(3.31f, 31.38f, 6.24f), V(6.9f, 33.58f, 3.47f)], [.88f, 1.1f, .11f], [.61f, .61f, .09f], cream, up: V(.01f, .06f, 1)).Light(.04f).Pair(); // anatomy.py:8 lock
        s.Use("chin-1");
        s.Loft([V(.56f, 26.65f, 7.48f), V(1.4f, 24.8f, 7.49f), V(2.43f, 22.5f, 6.53f)], [.67f, .84f, .11f], [.38f, .38f, .09f], cream, up: V(.01f, .06f, 1)).Light(-.04f).Pair(); // anatomy.py:8 lock
        s.Use("w-1");
        s.Loft([V(4.58f, 24.58f, 1.42f), V(6.86f, 20.73f, 1.02f), V(7.22f, 14.67f, -.93f), V(5.63f, 8.7f, -4.29f)], [1.58f, 2.82f, 2.82f, .88f], [1.06f, 1.67f, 1.5f, .44f], rose, up: V(1, .2f, .01f)).Pair(); // reverowl.py:29 reverowl
        s.Use("f-100");
        s.Loft([V(7.39f, 18.32f, 2.99f), V(7.32f, 15.48f, 1.39f), V(6.16f, 12.01f, -.57f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.03f).Pair(); // anatomy.py:8 lock
        s.Use("f-101");
        s.Loft([V(7.39f, 17.9f, 1.86f), V(7.32f, 14.92f, .25f), V(6.16f, 11.28f, -1.71f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.03f).Pair(); // anatomy.py:8 lock
        s.Use("f-102");
        s.Loft([V(7.39f, 17.48f, .73f), V(7.32f, 14.37f, -.88f), V(6.16f, 10.56f, -2.86f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.03f).Pair(); // anatomy.py:8 lock
        s.Use("f-103");
        s.Loft([V(7.39f, 17.06f, -.39f), V(7.32f, 13.81f, -2.02f), V(6.16f, 9.83f, -4)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.03f).Pair(); // anatomy.py:8 lock
        s.Use("f-104");
        s.Loft([V(7.39f, 16.65f, -1.52f), V(7.32f, 13.25f, -3.15f), V(6.16f, 9.11f, -5.15f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.03f).Pair(); // anatomy.py:8 lock
        s.Use("f-105");
        s.Loft([V(7.39f, 16.23f, -2.65f), V(7.32f, 12.7f, -4.29f), V(6.16f, 8.38f, -6.29f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.03f).Pair(); // anatomy.py:8 lock
        s.Use("f-110");
        s.Loft([V(7.39f, 13.64f, 1.65f), V(7, 9.17f, -.6f), V(5.46f, 3.71f, -3.36f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], cream, up: V(1.01f, .02f, 0)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-111");
        s.Loft([V(7.39f, 13.22f, .52f), V(7, 8.61f, -1.74f), V(5.46f, 2.99f, -4.5f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rosedark, up: V(1.01f, .02f, 0)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-112");
        s.Loft([V(7.39f, 12.8f, -.61f), V(7, 8.06f, -2.87f), V(5.46f, 2.26f, -5.65f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-113");
        s.Loft([V(7.39f, 12.38f, -1.73f), V(7, 7.5f, -4.01f), V(5.46f, 1.54f, -6.79f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rosedark, up: V(1.01f, .02f, 0)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-114");
        s.Loft([V(7.39f, 11.97f, -2.86f), V(7, 6.95f, -5.15f), V(5.46f, .81f, -7.94f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-115");
        s.Loft([V(7.39f, 11.55f, -3.99f), V(7, 6.51f, -6.28f), V(5.46f, .35f, -9.08f)], [1.09f, 1.36f, .11f], [.35f, .35f, .09f], rosedark, up: V(1.01f, .02f, 0)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("lg-1");
        s.Loft([V(2.64f, 9.64f, .7f), V(2.73f, 5.7f, 1.58f), V(2.82f, 2.82f, 1.76f)], [2.38f, 1.76f, .97f], [2.55f, 1.85f, .97f], cream, up: V(0, 0, 1)).Light(-.08f).Pair(); // reverowl.py:32 reverowl
        s.Use("eye1.07.24");
        s.Loft([V(4.01f, 28.58f, 5.73f), V(3.4f, 28.78f, 5.93f), V(2.78f, 28.98f, 6.13f), V(2.17f, 29.18f, 6.33f), V(1.56f, 29.38f, 6.53f), V(.94f, 29.58f, 6.73f), V(.33f, 29.78f, 6.93f)], [0, .63f, .8f, .85f, .8f, .63f, 0], [0, 1.3f, 1.64f, 1.74f, 1.64f, 1.3f, 0], owlpit, up: V(.27f, .95f, -.13f)); // anatomy.py:12 lambda
        s.Use("brow1");
        s.Use("chin1");
        s.Use("w1");
        s.Use("f100");
        s.Use("f101");
        s.Use("f102");
        s.Use("f103");
        s.Use("f104");
        s.Use("f105");
        s.Use("f110");
        s.Use("f111");
        s.Use("f112");
        s.Use("f113");
        s.Use("f114");
        s.Use("f115");
        s.Use("lg1");
        s.Use("rest");
        s.Alone(s.Loft([V(-.98f, 29.33f, 7.36f), V(-1.42f, 29.18f, 7.22f), V(-1.85f, 29.04f, 7.08f), V(-2.28f, 28.9f, 6.94f), V(-2.71f, 28.76f, 6.79f), V(-3.14f, 28.62f, 6.65f), V(-3.57f, 28.48f, 6.51f)], [0, .45f, .56f, .6f, .56f, .45f, 0], [0, .58f, .74f, .78f, .74f, .58f, 0], owleye, up: V(-.27f, .95f, -.13f))); // anatomy.py:12 lambda
        s.Alone(s.Ball(V(2.38f, 28.92f, 7.24f), V(.44f, .58f, .44f), owlpit).Pair()); // reverowl.py:23 reverowl
        s.Alone(s.Loft([V(2.82f, 3.17f, 1.76f), V(2.82f, .79f, 1.94f)], [.75f, .84f], null, beak).Light(-.12f).Pair()); // reverowl.py:32 reverowl
        s.Alone(s.Loft([V(2.82f, .7f, 2.2f), V(3.67f, 1.5f, 3.57f), V(4.33f, .97f, 4.63f), V(4.8f, .18f, 5.37f)], [.72f, .62f, .46f, .05f], null, beak).Pair()); // reverowl.py:33 reverowl
        s.Alone(s.Loft([V(2.82f, .7f, 2.2f), V(2.82f, 1.5f, 3.92f), V(2.82f, .97f, 5.24f), V(2.82f, .18f, 6.16f)], [.72f, .62f, .46f, .05f], null, beak).Pair()); // reverowl.py:33 reverowl
        s.Alone(s.Loft([V(2.82f, .7f, 2.2f), V(1.96f, 1.5f, 3.57f), V(1.3f, .97f, 4.63f), V(.84f, .18f, 5.37f)], [.72f, .62f, .46f, .05f], null, beak).Pair()); // reverowl.py:33 reverowl
        s.Alone(s.Loft([V(3.57f, 28.48f, 6.51f), V(3.14f, 28.62f, 6.65f), V(2.71f, 28.76f, 6.79f), V(2.28f, 28.9f, 6.94f), V(1.85f, 29.04f, 7.08f), V(1.42f, 29.18f, 7.22f), V(.98f, 29.33f, 7.36f)], [0, .45f, .56f, .6f, .56f, .45f, 0], [0, .58f, .74f, .78f, .74f, .58f, 0], owleye, up: V(.27f, .95f, -.13f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(0, 29.99f, 7.07f), V(0, 29.21f, 8.41f), V(0, 27.45f, 8.85f), V(0, 25.82f, 7.7f)], [.53f, .92f, .65f, .05f], [.48f, .84f, .62f, .05f], beak, up: V(0, .04f, 1.06f))); // reverowl.py:34 reverowl
        s.Alone(s.Ball(V(0, 33.06f, 6.57f), V(1.01f, 1.16f, .81f), pearl).Light(-.24f)); // reverowl.py:36 reverowl
        s.Alone(s.Ball(V(1.77f, 33.67f, 5.71f), V(.69f, .79f, .55f), pearl).Light(-.28f).Pair()); // reverowl.py:36 reverowl
    }
}
