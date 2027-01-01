using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Tussle
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(40)] public static void Make(Sculpt s)
    {
        var weeddark = new Coat(Stuff.Skin, 0x462F26, 0x30201E, Gloss: 0); // 0F0A0C 1E1416 271A1A 30201E 3A2722 462F26 52382B 614432 705039
        var weedgreen = new Coat(Stuff.Skin, 0x899F49, 0x546C2D, Gloss: 0); // 121A10 2C3C1C 3F5424 546C2D 6C8538 899F49 A9B85F C4CD7C DCE09C
        var weed = new Coat(Stuff.Skin, 0xAE844C, 0x714E2E, Gloss: 0); // 1A1110 3A261C 543824 714E2E 90673B AE844C CAA364 E0C183 F2DCA4
        var stormhide = new Coat(Stuff.ShortFur, 0x506792, 0x2F4069, Gloss: .14f); // 0C1020 1A2440 243154 2F4069 3E527E 506792 6680A5 8099B7 9CB4C8
        var tusspit = new Coat(Stuff.Skin, 0x141828, 0x0B0D18, Gloss: 0); // 06070E 0B0D18 141828 20263C
        var tusseye = new Coat(Stuff.Ember, 0xFFE486, Gloss: 0, Glow: .9f); // 40240C D88A1C F5BD3A FFE486 FFFCE0
        var spark2 = new Coat(Stuff.Ember, 0xDBF8FF, Gloss: 0, Glow: .9f); // 20507C 58B4EC A5DFFA DBF8FF FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("h0");
        s.Loft([V(7.7f, 10.37f, -3.74f), V(6.55f, 11.84f, -5.24f), V(4.85f, 12.86f, -6.56f), V(2.74f, 13.29f, -7.6f), V(.42f, 13.23f, -8.21f), V(-1.94f, 12.87f, -8.18f), V(-4.15f, 12.39f, -7.43f), V(-6, 11.79f, -6.03f), V(-7.35f, 10.96f, -4.23f), V(-8.09f, 9.77f, -2.31f), V(-8.16f, 8.26f, -.47f), V(-7.54f, 6.63f, 1.18f), V(-6.29f, 5.21f, 2.66f)], [.36f, .8f, .87f, .84f, .82f, .8f, .77f, .75f, .72f, .7f, .68f, .43f, .12f], null, weedgreen).Light(.06f); // tussle.py:10 bough
        s.Use("h3");
        s.Loft([V(.98f, 18.84f, 4.16f), V(-1.74f, 18.74f, 3.78f), V(-4.29f, 17.91f, 3.01f), V(-6.29f, 16.76f, 1.59f), V(-7.52f, 15.51f, -.5f), V(-7.92f, 14.15f, -2.89f), V(-7.56f, 12.48f, -5.05f), V(-6.57f, 10.45f, -6.53f), V(-5.03f, 8.26f, -7.22f), V(-2.99f, 6.38f, -7.34f), V(-.51f, 5.3f, -7.19f), V(2.2f, 5.19f, -6.87f), V(4.82f, 5.87f, -6.21f)], [.25f, .54f, .59f, .58f, .56f, .54f, .53f, .51f, .49f, .48f, .46f, .29f, .08f], null, weed).Light(.05f); // tussle.py:10 bough
        s.Use("h11");
        s.Loft([V(6.6f, 5.03f, 1.56f), V(8.33f, 8.13f, 1.08f), V(8.99f, 11.18f, -.96f), V(8.11f, 14.04f, -3.05f), V(5.62f, 16.49f, -4.03f), V(2.16f, 17.84f, -4.43f), V(-1.27f, 17.42f, -5.35f), V(-4.08f, 15.31f, -6.62f), V(-6.12f, 12.31f, -6.83f), V(-7.24f, 9.21f, -5.26f), V(-6.99f, 6.28f, -2.99f), V(-5.08f, 3.61f, -1.55f), V(-1.88f, 1.74f, -1.07f)], [.35f, .79f, .85f, .83f, .81f, .78f, .76f, .74f, .71f, .69f, .67f, .42f, .12f], null, weed).Light(.01f); // tussle.py:10 bough
        s.Use("h14");
        s.Loft([V(-7.8f, 8.19f, 2.12f), V(-7.52f, 7.12f, .37f), V(-6.72f, 6.09f, -1.24f), V(-5.45f, 5.06f, -2.48f), V(-3.82f, 4.07f, -3.24f), V(-1.92f, 3.27f, -3.53f), V(.1f, 2.86f, -3.45f), V(2.12f, 2.98f, -3.11f), V(3.98f, 3.65f, -2.53f), V(5.56f, 4.72f, -1.7f), V(6.72f, 5.97f, -.54f), V(7.38f, 7.22f, .95f), V(7.49f, 8.36f, 2.66f)], [.24f, .54f, .59f, .57f, .56f, .54f, .52f, .51f, .49f, .47f, .46f, .29f, .08f], null, weed).Light(.08f); // tussle.py:10 bough
        s.Use("h19");
        s.Loft([V(-8.41f, 9.15f, .99f), V(-8.37f, 12.61f, -.29f), V(-6.8f, 15.86f, -1.17f), V(-3.95f, 18.08f, -1.92f), V(-.36f, 18.86f, -2.43f), V(3.27f, 18.25f, -2.14f), V(6.26f, 16.47f, -.87f), V(8.06f, 13.72f, .84f), V(8.37f, 10.32f, 2.24f), V(7.12f, 6.95f, 3.18f), V(4.52f, 4.45f, 3.95f), V(1.04f, 3.33f, 4.55f), V(-2.65f, 3.65f, 4.48f)], [.23f, .51f, .56f, .54f, .53f, .51f, .5f, .48f, .46f, .45f, .43f, .27f, .08f], null, weed).Light(.03f); // tussle.py:10 bough
        s.Use("h20");
        s.Loft([V(-3.87f, 4.29f, 4.93f), V(-2.05f, 2.65f, 3.66f), V(.09f, 1.92f, 2.11f), V(2.26f, 2.11f, .36f), V(3.95f, 3.03f, -1.63f), V(4.79f, 4.42f, -3.84f), V(4.74f, 6.18f, -5.99f), V(4.03f, 8.28f, -7.67f), V(2.96f, 10.67f, -8.48f), V(1.69f, 13.13f, -8.32f), V(.13f, 15.24f, -7.39f), V(-1.81f, 16.61f, -6.01f), V(-4.01f, 17.03f, -4.4f)], [.26f, .58f, .63f, .61f, .6f, .58f, .56f, .54f, .53f, .51f, .49f, .31f, .09f], null, weed).Light(.09f); // tussle.py:10 bough
        s.Use("h21");
        s.Loft([V(3.85f, 4.46f, 5.88f), V(1.55f, 2.96f, 5.11f), V(-.65f, 2.04f, 3.61f), V(-2.52f, 1.75f, 1.49f), V(-4.05f, 2.21f, -.89f), V(-5.31f, 3.49f, -3.07f), V(-6.3f, 5.54f, -4.74f), V(-6.85f, 8.13f, -5.83f), V(-6.69f, 10.89f, -6.48f), V(-5.67f, 13.5f, -6.81f), V(-3.86f, 15.7f, -6.79f), V(-1.62f, 17.39f, -6.25f), V(.65f, 18.52f, -5)], [.23f, .5f, .55f, .53f, .52f, .5f, .49f, .47f, .46f, .44f, .43f, .27f, .08f], null, weed).Light(-.05f); // tussle.py:10 bough
        s.Use("h28");
        s.Loft([V(.29f, 2.84f, 4.03f), V(.42f, 2.23f, 2.02f), V(.49f, 2.23f, -.15f), V(.22f, 2.71f, -2.22f), V(-.58f, 3.5f, -4), V(-1.9f, 4.52f, -5.32f), V(-3.47f, 5.78f, -6.13f), V(-4.89f, 7.33f, -6.45f), V(-5.87f, 9.18f, -6.29f), V(-6.34f, 11.17f, -5.66f), V(-6.47f, 13.04f, -4.56f), V(-6.52f, 14.48f, -3.01f), V(-6.63f, 15.31f, -1.08f)], [.25f, .55f, .59f, .58f, .56f, .54f, .53f, .51f, .49f, .48f, .46f, .29f, .08f], null, weed).Light(.06f); // tussle.py:10 bough
        s.Use("h35");
        s.Loft([V(-8.97f, 9.59f, -1.51f), V(-8.67f, 12.99f, -2.21f), V(-7.11f, 16.04f, -2.71f), V(-4.51f, 18.31f, -2.54f), V(-1.26f, 19.46f, -2), V(2.18f, 19.3f, -1.76f), V(5.3f, 17.83f, -2.08f), V(7.66f, 15.3f, -2.49f), V(8.9f, 12.09f, -2.38f), V(8.85f, 8.68f, -1.73f), V(7.52f, 5.53f, -1.14f), V(5.09f, 3.08f, -1.18f), V(1.93f, 1.69f, -1.7f)], [.29f, .63f, .69f, .67f, .65f, .63f, .61f, .59f, .57f, .56f, .54f, .34f, .1f], null, weed).Light(-.08f); // tussle.py:10 bough
        s.Use("h43");
        s.Loft([V(-2.69f, 3.11f, -4.11f), V(-1.76f, 4.24f, -5.92f), V(-.52f, 5.88f, -7.18f), V(.53f, 7.92f, -7.93f), V(.91f, 10.19f, -8.28f), V(.46f, 12.5f, -8.23f), V(-.52f, 14.66f, -7.69f), V(-1.52f, 16.49f, -6.54f), V(-2.15f, 17.83f, -4.76f), V(-2.37f, 18.57f, -2.5f), V(-2.51f, 18.65f, -.07f), V(-2.99f, 18.08f, 2.15f), V(-3.97f, 16.9f, 3.91f)], [.35f, .79f, .85f, .83f, .81f, .78f, .76f, .73f, .71f, .69f, .66f, .42f, .12f], null, weed).Light(-.04f); // tussle.py:10 bough
        s.Use("h44");
        s.Loft([V(4.27f, 17.16f, 5.05f), V(4.49f, 18.53f, 2.4f), V(4.43f, 18.84f, -.54f), V(4.01f, 18.16f, -3.46f), V(2.91f, 16.9f, -5.95f), V(1.01f, 15.46f, -7.7f), V(-1.46f, 13.94f, -8.52f), V(-3.91f, 12.2f, -8.4f), V(-5.78f, 10.13f, -7.41f), V(-6.85f, 7.93f, -5.67f), V(-7.29f, 6.12f, -3.29f), V(-7.37f, 5.21f, -.47f), V(-7.18f, 5.39f, 2.5f)], [.36f, .8f, .87f, .84f, .82f, .79f, .77f, .75f, .72f, .7f, .67f, .43f, .12f], null, weed).Light(-.03f); // tussle.py:10 bough
        s.Use("face");
        s.Loft([V(0, 10.8f, 3.3f), V(0, 11.1f, 5.5f), V(0, 10.8f, 7.7f), V(0, 9.7f, 9.7f), V(0, 9.2f, 10.7f)], [4.2f, 4.9f, 4, 2.4f, 1.1f], [3.8f, 4.4f, 3.6f, 2.2f, 1], stormhide); // tussle.py:30 tussle
        s.Use("eye-1.08.60");
        s.Loft([V(-.42f, 12.54f, 9.51f), V(-1.09f, 12.31f, 9.18f), V(-1.76f, 12.08f, 8.85f), V(-2.43f, 11.85f, 8.53f), V(-3.1f, 11.62f, 8.2f), V(-3.77f, 11.39f, 7.87f), V(-4.44f, 11.16f, 7.54f)], [0, .73f, .93f, .98f, .93f, .73f, 0], [0, 1.5f, 1.9f, 2.01f, 1.9f, 1.5f, 0], tusspit, up: V(-.23f, .95f, -.2f)); // anatomy.py:12 lambda
        s.Use("mn-10");
        s.Loft([V(2.61f, 7.62f, 6.1f), V(3.67f, 6.18f, 6.62f), V(4.97f, 4.4f, 5.7f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weed, up: V(.01f, .02f, 1)).Light(.05f).Pair(); // anatomy.py:8 lock
        s.Use("mn-11");
        s.Loft([V(4.04f, 9.55f, 6.1f), V(5.68f, 8.92f, 6.62f), V(7.69f, 8.16f, 5.7f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weed, up: V(.01f, .02f, 1)).Light(-.05f).Pair(); // anatomy.py:8 lock
        s.Use("mn-12");
        s.Loft([V(3.96f, 11.87f, 6.1f), V(5.57f, 12.23f, 6.62f), V(7.54f, 12.67f, 5.7f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weed, up: V(.01f, .02f, 1)).Light(.05f).Pair(); // anatomy.py:8 lock
        s.Use("mn-13");
        s.Loft([V(2.41f, 13.71f, 6.1f), V(3.39f, 14.86f, 6.62f), V(4.59f, 16.26f, 5.7f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weed, up: V(.01f, .02f, 1)).Light(-.05f).Pair(); // anatomy.py:8 lock
        s.Use("pw-1True");
        s.Ball(V(-4.36f, 1.24f, 3.8f), V(1.84f, 1.44f, 2), stormhide).Light(.06f); // anatomy.py:21 paw
        s.Use("pw-1Truet0");
        s.Ball(V(-6, .88f, 5.07f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw-1Truet1");
        s.Ball(V(-4.66f, .88f, 5.8f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw-1Truet2");
        s.Ball(V(-3.15f, .88f, 5.5f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw-1False");
        s.Ball(V(-4.36f, 1.24f, -4.2f), V(1.84f, 1.44f, 2), stormhide).Light(.06f); // anatomy.py:21 paw
        s.Use("pw-1Falset0");
        s.Ball(V(-6, .88f, -2.93f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw-1Falset1");
        s.Ball(V(-4.66f, .88f, -2.2f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw-1Falset2");
        s.Ball(V(-3.15f, .88f, -2.5f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("eye1.08.60");
        s.Loft([V(4.44f, 11.16f, 7.54f), V(3.77f, 11.39f, 7.87f), V(3.1f, 11.62f, 8.2f), V(2.43f, 11.85f, 8.53f), V(1.76f, 12.08f, 8.85f), V(1.09f, 12.31f, 9.18f), V(.42f, 12.54f, 9.51f)], [0, .73f, .93f, .98f, .93f, .73f, 0], [0, 1.5f, 1.9f, 2.01f, 1.9f, 1.5f, 0], tusspit, up: V(.23f, .95f, -.2f)); // anatomy.py:12 lambda
        s.Use("mn10");
        s.Use("mn11");
        s.Use("mn12");
        s.Use("mn13");
        s.Use("pw1True");
        s.Ball(V(4.36f, 1.24f, 4.8f), V(1.84f, 1.44f, 2), stormhide).Light(.06f); // anatomy.py:21 paw
        s.Use("pw1Truet0");
        s.Ball(V(3.15f, .88f, 6.5f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw1Truet1");
        s.Ball(V(4.66f, .88f, 6.8f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw1Truet2");
        s.Ball(V(6, .88f, 6.07f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw1False");
        s.Ball(V(4.36f, 1.24f, -5.2f), V(1.84f, 1.44f, 2), stormhide).Light(.06f); // anatomy.py:21 paw
        s.Use("pw1Falset0");
        s.Ball(V(3.15f, .88f, -3.5f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw1Falset1");
        s.Ball(V(4.66f, .88f, -3.2f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("pw1Falset2");
        s.Ball(V(6, .88f, -3.93f), V(.66f, .84f, 1), stormhide).Light(.1f); // anatomy.py:23 paw
        s.Use("rest");
        s.Alone(s.Ball(V(0, 10.6f, -.6f), V(7.2f, 7.02f, 7.02f), weeddark).Light(-.1f)); // tussle.py:15 tussle
        s.Alone(s.Loft([V(.97f, 18.24f, -3.03f), V(.45f, 20.66f, -3.35f), V(-.26f, 22.99f, -3.49f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weedgreen, up: V(.13f, .94f, -.37f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-7.22f, 11.94f, 3.82f), V(-9.4f, 12.34f, 4.98f), V(-9.84f, 13.36f, 7.4f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-2.24f, 17.91f, -3.17f), V(-3.06f, 20.58f, -4.33f), V(-1.34f, 22.58f, -6.17f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(2.74f, 3.2f, -2.5f), V(3.39f, 1.47f, -3.08f), V(5, 1.03f, -4.29f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-5.24f, 11.96f, -6.27f), V(-6.54f, 12.3f, -7.83f), V(-6.32f, 11.76f, -9.95f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-5.95f, 8.92f, -5.51f), V(-7.99f, 8.34f, -7.41f), V(-10.73f, 9.63f, -7.71f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(4.17f, 14.08f, -6.25f), V(5.13f, 14.87f, -7.69f), V(5.35f, 14.21f, -9.59f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-3.94f, 5.49f, -5.19f), V(-5.01f, 4.1f, -6.6f), V(-5.34f, 1.72f, -6.41f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-1.46f, 10.31f, -8.15f), V(-1.86f, 10.22f, -10.42f), V(-2.76f, 11.99f, -11.89f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-5.47f, 5.82f, 3.97f), V(-6.2f, 4.43f, 5.51f), V(-6.65f, 3.11f, 7.07f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weedgreen, up: V(-.65f, -.56f, .48f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-5.57f, 5.76f, 3.75f), V(-7.44f, 4.14f, 5), V(-9.87f, 2.9f, 3.87f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(2.91f, 2.9f, -.9f), V(3.54f, 1.26f, -1.09f), V(2.57f, -.34f, -1.41f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(7.88f, 12.87f, -1.15f), V(9.49f, 14.14f, -1.24f), V(10.82f, 15.51f, -1.26f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weedgreen, up: V(.96f, .29f, -.14f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(5.31f, 7.95f, -5.78f), V(6.51f, 7.34f, -7.09f), V(6.12f, 6.7f, -8.96f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-.14f, 11.34f, -8.25f), V(-.17f, 11.48f, -9.81f), V(-.3f, 10.28f, -10.97f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-4.73f, 13.17f, -6.29f), V(-6.09f, 13.91f, -8.1f), V(-6.31f, 12.91f, -10.43f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-3.99f, 17.3f, 2.79f), V(-5.42f, 19.7f, 3.79f), V(-5.93f, 22.45f, 2.32f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(1.17f, 18.67f, -1.4f), V(1.5f, 20.93f, -1.79f), V(3.63f, 22.17f, -2.01f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-.63f, 17.62f, 4.34f), V(-.79f, 19.36f, 5.42f), V(-2.42f, 20.03f, 6.72f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(6.35f, 11.85f, -5.16f), V(8.61f, 12.29f, -7), V(9.07f, 11.1f, -9.87f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-.3f, 6.96f, -7.43f), V(-.38f, 5.94f, -9.52f), V(-.83f, 3.56f, -10.07f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(7.14f, 14.59f, 1.27f), V(9.21f, 15.74f, 1.64f), V(10.28f, 16.45f, 3.86f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(.12f, 12.37f, -8.09f), V(.14f, 12.71f, -9.63f), V(.78f, 11.8f, -10.9f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-3.94f, 3.99f, 3.06f), V(-4.9f, 2.38f, 3.81f), V(-4.58f, 1.36f, 5.68f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(4.4f, 8.55f, -6.71f), V(4.78f, 7.76f, -8.1f), V(4.89f, 6.97f, -9.27f)], [.92f, 1.15f, .12f], [.52f, .52f, .1f], weedgreen, up: V(.54f, -.23f, -.81f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-8.12f, 10.27f, -1.61f), V(-10.23f, 10.18f, -2.03f), V(-11.51f, 8.36f, -2.61f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-.8f, 3.21f, -3.65f), V(-.98f, 1.61f, -4.45f), V(-.14f, -.06f, -3.98f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Loft([V(-.85f, 13.05f, -7.87f), V(-1.01f, 13.52f, -9.39f), V(.2f, 13.75f, -10.57f)], [.52f, .3f, .08f], null, weed).Light(.05f)); // tussle.py:27 tussle
        s.Alone(s.Ball(V(0, 9.7f, 10.7f), V(1.05f, .8f, .7f), tusspit).Light(.3f)); // tussle.py:30 tussle
        s.Alone(s.Loft([V(0, 8.4f, 6.7f), V(0, 7.7f, 8.7f), V(0, 8.1f, 9.9f)], [2.1f, 1.6f, .8f], [.9f, .7f, .5f], stormhide).Light(.1f)); // tussle.py:30 tussle
        s.Alone(s.Loft([V(-1.25f, 12.04f, 9.91f), V(-1.73f, 11.88f, 9.68f), V(-2.2f, 11.72f, 9.44f), V(-2.67f, 11.56f, 9.21f), V(-3.14f, 11.39f, 8.98f), V(-3.61f, 11.23f, 8.75f), V(-4.09f, 11.07f, 8.52f)], [0, .52f, .65f, .69f, .65f, .52f, 0], [0, .82f, 1.04f, 1.1f, 1.04f, .82f, 0], tusseye, up: V(-.23f, .95f, -.2f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(2.69f, 10.72f, 9.84f), V(2.9f, 11.6f, 9.65f), V(3.11f, 12.47f, 9.46f)], [.05f, .69f, .05f], null, tusspit, up: V(.86f, -.29f, -.42f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(.7f, 13.3f, 8.7f), V(2.6f, 14.3f, 8), V(4.5f, 13.9f, 6.1f)], [.45f, .8f, .4f], [.4f, .7f, .35f], weed, up: V(0, 0, 1)).Light(.06f).Pair()); // tussle.py:33 tussle
        s.Alone(s.Loft([V(3.2f, 13.8f, 5.5f), V(4.55f, 15.78f, 5.1f), V(6.2f, 18.2f, 3.5f)], [1.36f, 1.7f, .12f], [.68f, .68f, .1f], stormhide, up: V(.01f, .02f, 1)).Pair()); // anatomy.py:8 lock
        s.Alone(s.Loft([V(2.9f, 14.2f, 6.1f), V(3.67f, 16.54f, 5.79f), V(4.6f, 19.4f, 4.3f)], [.96f, 1.2f, .12f], [.54f, .54f, .1f], weed, up: V(.01f, .02f, 1)).Pair()); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-3.9f, 5.4f, 3), V(-4.55f, 2.7f, 3.75f), V(-4.4f, 1.4f, 4.1f)], [2.2f, 1.9f, 1.6f], null, stormhide, up: V(0, 0, 1))); // tussle.py:39 tussle
        s.Alone(s.Loft([V(-3.9f, 5.4f, -4), V(-4.55f, 2.7f, -3.75f), V(-4.4f, 1.4f, -3.9f)], [2.2f, 1.9f, 1.6f], null, stormhide, up: V(0, 0, 1))); // tussle.py:39 tussle
        s.Alone(s.Loft([V(4.09f, 11.07f, 8.52f), V(3.61f, 11.23f, 8.75f), V(3.14f, 11.39f, 8.98f), V(2.67f, 11.56f, 9.21f), V(2.2f, 11.72f, 9.44f), V(1.73f, 11.88f, 9.68f), V(1.25f, 12.04f, 9.91f)], [0, .52f, .65f, .69f, .65f, .52f, 0], [0, .82f, 1.04f, 1.1f, 1.04f, .82f, 0], tusseye, up: V(.23f, .95f, -.2f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.9f, 5.4f, 3), V(4.55f, 2.7f, 4.25f), V(4.4f, 1.4f, 5.1f)], [2.2f, 1.9f, 1.6f], null, stormhide, up: V(0, 0, 1))); // tussle.py:39 tussle
        s.Alone(s.Loft([V(3.9f, 5.4f, -4), V(4.55f, 2.7f, -4.25f), V(4.4f, 1.4f, -4.9f)], [2.2f, 1.9f, 1.6f], null, stormhide, up: V(0, 0, 1))); // tussle.py:39 tussle
        s.Alone(s.Loft([V(8.85f, 12.37f, -3.1f), V(10.4f, 11.68f, -3.36f)], [.42f, .34f], null, spark2).Light(.3f)); // tussle.py:44 tussle
        s.Alone(s.Loft([V(10.4f, 11.68f, -3.36f), V(10.83f, 13.37f, -3.96f)], [.34f, .24f], null, spark2).Light(.3f)); // tussle.py:44 tussle
        s.Alone(s.Loft([V(10.83f, 13.37f, -3.96f), V(12.69f, 12.64f, -4.3f)], [.26f, .14f], null, spark2).Light(.3f)); // tussle.py:44 tussle
        s.Alone(s.Loft([V(-6.4f, 17.61f, .91f), V(-6.62f, 19.32f, .91f)], [.42f, .34f], null, spark2).Light(.3f)); // tussle.py:44 tussle
        s.Alone(s.Loft([V(-6.62f, 19.32f, .91f), V(-8.38f, 18.9f, 1.21f)], [.34f, .24f], null, spark2).Light(.3f)); // tussle.py:44 tussle
        s.Alone(s.Loft([V(-8.38f, 18.9f, 1.21f), V(-8.72f, 20.89f, 1.22f)], [.26f, .14f], null, spark2).Light(.3f)); // tussle.py:44 tussle
    }
}
