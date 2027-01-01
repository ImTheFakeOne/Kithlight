using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Musette
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(35)] public static void Make(Sculpt s)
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
        s.Loft([V(0, 3.31f, -2.21f), V(0, 4.97f, -.92f), V(0, 8.1f, -.09f), V(0, 11.41f, .18f), V(0, 14.17f, .64f)], [1.66f, 4.32f, 5.43f, 4.97f, 3.68f], [1.66f, 3.86f, 4.88f, 4.42f, 3.5f], rose, up: V(0, 0, 1)); // musette.py:24 musette, painted there
        s.Use("tl0");
        s.Loft([V(1.29f, 4.78f, -3.13f), V(1.78f, 3.55f, -4.97f), V(2.39f, 1.47f, -6.99f)], [.99f, 1.24f, .11f], [.22f, .22f, .09f], rose, up: V(.01f, .95f, -.37f)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("tl1");
        s.Loft([V(.64f, 4.78f, -3.13f), V(.89f, 3.47f, -4.97f), V(1.2f, 1.29f, -6.99f)], [.99f, 1.24f, .11f], [.22f, .22f, .09f], rosedark, up: V(.01f, .95f, -.37f)).Light(-.02f).Pair(); // anatomy.py:8 lock
        s.Use("tl2");
        s.Loft([V(0, 4.78f, -3.13f), V(0, 3.38f, -4.97f), V(0, 1.1f, -6.99f)], [.99f, 1.24f, .11f], [.22f, .22f, .09f], rose, up: V(.01f, .95f, -.37f)).Light(-.02f); // anatomy.py:8 lock
        s.Use("tl3");
        s.Use("tl4");
        s.Use("head");
        s.Loft([V(0, 16.46f, -3.55f), V(0, 17.18f, -1.95f), V(0, 17.52f, .6f), V(0, 17.51f, 3.19f), V(0, 17.44f, 4.4f)], [1.84f, 4.6f, 5.8f, 5.15f, 3.31f], [1.75f, 4.14f, 5.06f, 4.6f, 3.13f], rose, up: V(0, 1, -.1f)); // musette.py:28 musette, painted there
        s.Use("rim");
        s.Loft([V(-5.18f, 17.27f, 2.56f), V(-4.56f, 17.27f, 2.77f), V(-3.95f, 17.27f, 2.98f), V(-3.33f, 17.27f, 3.19f), V(-2.71f, 17.27f, 3.4f), V(-2.09f, 17.27f, 3.61f), V(-1.47f, 17.27f, 3.82f), V(-.85f, 17.27f, 4.03f), V(-.24f, 17.27f, 4.25f), V(.38f, 17.27f, 4.46f), V(1, 17.27f, 4.67f)], [0, .55f, .74f, .84f, .9f, .92f, .9f, .84f, .74f, .55f, 0], [0, 2.24f, 2.98f, 3.41f, 3.65f, 3.73f, 3.65f, 3.41f, 2.98f, 2.24f, 0], rosedark, up: V(.03f, 1, -.09f)); // musette.py:32 musette
        s.Loft([V(-1, 17.27f, 4.67f), V(-.38f, 17.27f, 4.46f), V(.24f, 17.27f, 4.25f), V(.85f, 17.27f, 4.03f), V(1.47f, 17.27f, 3.82f), V(2.09f, 17.27f, 3.61f), V(2.71f, 17.27f, 3.4f), V(3.33f, 17.27f, 3.19f), V(3.95f, 17.27f, 2.98f), V(4.56f, 17.27f, 2.77f), V(5.18f, 17.27f, 2.56f)], [0, .55f, .74f, .84f, .9f, .92f, .9f, .84f, .74f, .55f, 0], [0, 2.24f, 2.98f, 3.41f, 3.65f, 3.73f, 3.65f, 3.41f, 2.98f, 2.24f, 0], rosedark, up: V(-.03f, 1, -.09f)); // musette.py:32 musette
        s.Use("dish");
        s.Loft([V(-4.85f, 17.3f, 3.01f), V(-4.32f, 17.3f, 3.19f), V(-3.79f, 17.3f, 3.37f), V(-3.26f, 17.3f, 3.55f), V(-2.73f, 17.3f, 3.73f), V(-2.19f, 17.3f, 3.91f), V(-1.66f, 17.3f, 4.1f), V(-1.13f, 17.3f, 4.28f), V(-.6f, 17.3f, 4.46f), V(-.07f, 17.3f, 4.64f), V(.46f, 17.3f, 4.82f)], [0, .52f, .7f, .8f, .86f, .87f, .86f, .8f, .7f, .52f, 0], [0, 1.93f, 2.58f, 2.95f, 3.15f, 3.22f, 3.15f, 2.95f, 2.58f, 1.93f, 0], cream, up: V(.03f, 1, -.09f)); // musette.py:32 musette, painted there
        s.Loft([V(-.46f, 17.3f, 4.82f), V(.07f, 17.3f, 4.64f), V(.6f, 17.3f, 4.46f), V(1.13f, 17.3f, 4.28f), V(1.66f, 17.3f, 4.1f), V(2.19f, 17.3f, 3.91f), V(2.73f, 17.3f, 3.73f), V(3.26f, 17.3f, 3.55f), V(3.79f, 17.3f, 3.37f), V(4.32f, 17.3f, 3.19f), V(4.85f, 17.3f, 3.01f)], [0, .52f, .7f, .8f, .86f, .87f, .86f, .8f, .7f, .52f, 0], [0, 1.93f, 2.58f, 2.95f, 3.15f, 3.22f, 3.15f, 2.95f, 2.58f, 1.93f, 0], cream, up: V(-.03f, 1, -.09f)); // musette.py:32 musette, painted there
        s.Use("eye-1.04.87");
        s.Loft([V(-.08f, 17.68f, 5.14f), V(-.75f, 17.68f, 4.91f), V(-1.42f, 17.68f, 4.68f), V(-2.09f, 17.68f, 4.45f), V(-2.75f, 17.68f, 4.22f), V(-3.42f, 17.68f, 4), V(-4.09f, 17.68f, 3.77f)], [0, .66f, .84f, .89f, .84f, .66f, 0], [0, 1.36f, 1.72f, 1.82f, 1.72f, 1.36f, 0], owlpit, up: V(.03f, 1, -.09f)); // anatomy.py:12 lambda
        s.Use("brow-1");
        s.Loft([V(-.64f, 20.01f, 5.07f), V(-2.67f, 19.79f, 4.59f), V(-5.15f, 19.43f, 3)], [.63f, .78f, .11f], [.39f, .39f, .09f], cream, up: V(.01f, .12f, 1)).Light(.06f); // anatomy.py:8 lock
        s.Use("w-1");
        s.Loft([V(4.32f, 12.88f, .37f), V(5.7f, 10.3f, .18f), V(5.7f, 6.81f, -1.47f), V(4.23f, 3.68f, -4.05f)], [1.38f, 2.39f, 2.21f, .55f], [.92f, 1.38f, 1.2f, .37f], rose, up: V(1, .2f, 0)).Pair(); // musette.py:42 musette
        s.Use("f-10");
        s.Loft([V(6.07f, 8.83f, 1.75f), V(5.99f, 6.51f, .38f), V(4.97f, 3.68f, -1.29f)], [.99f, 1.24f, .11f], [.35f, .35f, .09f], rosedark, up: V(1.01f, .02f, 0)).Light(.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-11");
        s.Loft([V(6.07f, 8.33f, .69f), V(5.99f, 6.07f, -.68f), V(4.97f, 3.31f, -2.35f)], [.99f, 1.24f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-12");
        s.Loft([V(6.07f, 7.82f, -.37f), V(5.99f, 5.63f, -1.73f), V(4.97f, 2.94f, -3.4f)], [.99f, 1.24f, .11f], [.35f, .35f, .09f], rosedark, up: V(1.01f, .02f, 0)).Light(.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-13");
        s.Loft([V(6.07f, 7.31f, -1.43f), V(5.99f, 5.18f, -2.79f), V(4.97f, 2.58f, -4.46f)], [.99f, 1.24f, .11f], [.35f, .35f, .09f], rose, up: V(1.01f, .02f, 0)).Light(.02f).Pair(); // anatomy.py:8 lock
        s.Use("f-14");
        s.Loft([V(6.07f, 6.81f, -2.48f), V(5.99f, 4.74f, -3.85f), V(4.97f, 2.21f, -5.52f)], [.99f, 1.24f, .11f], [.35f, .35f, .09f], rosedark, up: V(1.01f, .02f, 0)).Light(.02f).Pair(); // anatomy.py:8 lock
        s.Use("lg-1");
        s.Loft([V(2.21f, 4.6f, .55f), V(2.31f, 2.62f, 1.06f), V(2.39f, .83f, 1.47f)], [1.93f, 1.47f, .92f], [2.02f, 1.47f, .92f], cream, up: V(0, 0, 1)).Light(-.05f).Pair(); // musette.py:47 musette
        s.Use("eye1.04.87");
        s.Loft([V(4.09f, 17.68f, 3.77f), V(3.42f, 17.68f, 4), V(2.75f, 17.68f, 4.22f), V(2.09f, 17.68f, 4.45f), V(1.42f, 17.68f, 4.68f), V(.75f, 17.68f, 4.91f), V(.08f, 17.68f, 5.14f)], [0, .66f, .84f, .89f, .84f, .66f, 0], [0, 1.36f, 1.72f, 1.82f, 1.72f, 1.36f, 0], owlpit, up: V(-.03f, 1, -.09f)); // anatomy.py:12 lambda
        s.Use("brow1");
        s.Loft([V(.64f, 20.01f, 5.07f), V(2.67f, 20.08f, 4.56f), V(5.15f, 20.07f, 2.93f)], [.63f, .78f, .11f], [.39f, .39f, .09f], cream, up: V(.01f, .12f, 1)).Light(.06f); // anatomy.py:8 lock
        s.Use("w1");
        s.Use("f10");
        s.Use("f11");
        s.Use("f12");
        s.Use("f13");
        s.Use("f14");
        s.Use("lg1");
        s.Use("rest");
        s.Alone(s.Loft([V(-.89f, 17.41f, 5.55f), V(-1.36f, 17.41f, 5.39f), V(-1.83f, 17.41f, 5.23f), V(-2.3f, 17.41f, 5.07f), V(-2.77f, 17.41f, 4.91f), V(-3.24f, 17.41f, 4.75f), V(-3.71f, 17.41f, 4.59f)], [0, .47f, .59f, .63f, .59f, .47f, 0], [0, .82f, 1.04f, 1.1f, 1.04f, .82f, 0], owleye, up: V(.03f, 1, -.09f))); // anatomy.py:12 lambda
        s.Alone(s.Ball(V(2.39f, 17.44f, 5.35f), V(.72f, .77f, .51f), owlpit).Pair()); // musette.py:34 musette
        s.Alone(s.Loft([V(-3.04f, 20.73f, 1.2f), V(-4.51f, 24.58f, -.02f), V(-5.28f, 26.66f, -1.43f)], [1.24f, 1.06f, .11f], [.68f, .5f, .09f], rose, up: V(0, .1f, 1)).Light(.02f)); // musette.py:38 musette
        s.Alone(s.Loft([V(-3.96f, 20.27f, 1.25f), V(-5.61f, 22.68f, .17f), V(-6.75f, 23.94f, -1.15f)], [1.01f, .86f, .11f], [.56f, .4f, .09f], rosedark, up: V(0, .1f, 1)).Light(.02f)); // musette.py:38 musette
        s.Alone(s.Loft([V(2.39f, .51f, 1.66f), V(3, .92f, 2.65f), V(3.57f, .18f, 3.58f)], [.57f, .48f, .07f], null, beak).Pair()); // musette.py:48 musette
        s.Alone(s.Loft([V(2.39f, .51f, 1.66f), V(2.39f, .92f, 2.88f), V(2.39f, .18f, 4.02f)], [.57f, .48f, .07f], null, beak).Pair()); // musette.py:48 musette
        s.Alone(s.Loft([V(2.39f, .51f, 1.66f), V(1.78f, .92f, 2.65f), V(1.21f, .18f, 3.58f)], [.57f, .48f, .07f], null, beak).Pair()); // musette.py:48 musette
        s.Alone(s.Loft([V(3.71f, 17.41f, 4.59f), V(3.24f, 17.41f, 4.75f), V(2.77f, 17.41f, 4.91f), V(2.3f, 17.41f, 5.07f), V(1.83f, 17.41f, 5.23f), V(1.36f, 17.41f, 5.39f), V(.89f, 17.41f, 5.55f)], [0, .47f, .59f, .63f, .59f, .47f, 0], [0, .82f, 1.04f, 1.1f, 1.04f, .82f, 0], owleye, up: V(-.03f, 1, -.09f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.04f, 20.73f, 1.2f), V(4.51f, 24.58f, -.02f), V(6.57f, 26.11f, -1.37f)], [1.24f, 1.06f, .11f], [.68f, .5f, .09f], rose, up: V(0, .1f, 1)).Light(.02f)); // musette.py:38 musette
        s.Alone(s.Loft([V(3.96f, 20.27f, 1.25f), V(5.61f, 22.68f, .17f), V(8.04f, 23.55f, -1.11f)], [1.01f, .86f, .11f], [.56f, .4f, .09f], rosedark, up: V(0, .1f, 1)).Light(.02f)); // musette.py:38 musette
        s.Alone(s.Loft([V(0, 18.35f, 5.14f), V(0, 17.71f, 6.13f), V(0, 16.34f, 6.36f), V(0, 15.46f, 5.8f)], [.51f, .87f, .57f, .07f], [.46f, .74f, .55f, .07f], beak, up: V(0, .1f, 1))); // musette.py:49 musette
        s.Alone(s.Ball(V(0, 20.67f, 4.35f), V(.87f, 1.06f, .74f), pearl).Light(-.24f)); // musette.py:50 musette
    }
}
