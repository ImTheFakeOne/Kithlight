using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Harbourne
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(26)] public static void Make(Sculpt s)
    {
        var puddle = new Coat(Stuff.Ember, 0xA1D7D5, Gloss: 0, Glow: .9f); // 1B3A5A 28597F 35769C 4B96B4 6FB6C5 A1D7D5 DFF5EA
        var sole = new Coat(Stuff.Skin, 0xCCCCBA, 0x959996, Gloss: 0); // 2A2C38 565A66 757A7F 959996 B2B5A9 CCCCBA E2DEC8 F0EBD5 FAF6E2
        var eelskin = new Coat(Stuff.WetSkin, 0x6B9188, 0x375765, Gloss: .18f); // 0E1822 1A2B39 273E4E 375765 4D7377 6B9188 91B19D BDD0B4 E6ECD0
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var amber = new Coat(Stuff.Ember, 0xE79A2C, Gloss: 0, Glow: .9f); // A8551C A8551C E79A2C FFD56A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var hull = new Coat(Stuff.Skin, 0x416B8F, 0x21355E, Gloss: .26f); // 090D1C 111830 192546 21355E 2C4C76 416B8F 6692A8 9BBDC1 D5E6DA
        var plank = new Coat(Stuff.Skin, 0x997454, 0x624534, Gloss: 0); // 1A1214 33231F 493228 624534 7D5B43 997454 B6926B D0B088 E8D0A6
        var barnacle = new Coat(Stuff.Skin, 0xC9C4B4, 0xABA79C, Gloss: 0); // 2C2C36 666468 898683 ABA79C C9C4B4 E1DCC9 F4F0DC
        var rope = new Coat(Stuff.Cloth, 0xCBAF7D, 0xAE9062, Gloss: 0); // 33261C 6A5236 8D704B AE9062 CBAF7D E1CA9A F2E2B8
        var weed = new Coat(Stuff.Skin, 0x518047, 0x2B5539, Gloss: 0); // 0C1C1A 173228 204331 2B5539 3B6A41 518047 6E964C 8EAB57 B0BF66
        var lamp = new Coat(Stuff.Ember, 0xFFE589, Gloss: 0, Glow: .9f); // 9A4A18 EC9A30 FBC653 FFE589 FFF6C8
        var ochre = new Coat(Stuff.Skin, 0xDDA043, 0xAB6628, Gloss: .2f); // 35180F 6A3519 8B4C20 AB6628 C78330 DDA043 ECBC5F F7D486 FFEAB0

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("foot");
        s.Loft([V(0, 1.35f, -21), V(0, 1.35f, -14.63f), V(0, 1.35f, -8.25f), V(0, 1.35f, -1.88f), V(0, 1.35f, 4.5f), V(0, 1.35f, 10.88f), V(0, 1.35f, 17.25f)], [.9f, 5.1f, 7.95f, 9.3f, 9, 7.8f, 3.9f], [.6f, 1.05f, 1.28f, 1.35f, 1.35f, 1.28f, .9f], sole, sq: 2.6f); // snail.py:46 puddlop, painted there
        s.Use("body");
        s.Loft([V(0, 2.25f, -18.75f), V(0, 3.9f, -10.5f), V(0, 6, 0), V(0, 6.6f, 9), V(0, 9.9f, 15.3f), V(0, 13.2f, 19.5f), V(0, 12, 22.8f)], [1.37f, 5.47f, 7.52f, 7.7f, 6.67f, 5.99f, 3.76f], [.99f, 3.14f, 4.95f, 5.94f, 6.27f, 5.94f, 3.63f], eelskin); // snail.py:48 puddlop, painted there
        s.Loft([V(-2.55f, 16.23f, 19.39f), V(-4.23f, 23.68f, 19.83f), V(-5.24f, 27.15f, 21.62f)], [2.25f, 1.43f, 1.35f], null, eelskin, up: V(0, 0, 1)).Light(.04f); // snail.py:52 puddlop
        s.Ball(V(-5.24f, 27.15f, 21.62f), V(2.18f, 2.18f, 2.18f), eelskin).Light(.05f); // snail.py:52 puddlop
        s.Loft([V(-4.49f, 28.65f, 20.72f), V(-5.84f, 29.18f, 22.67f), V(-7.04f, 27.98f, 23.72f)], [1.05f, 1.5f, .6f], [.75f, .83f, .45f], eelskin).Light(.14f); // snail.py:53 puddlop
        s.Loft([V(-1.95f, 13.62f, 21.33f), V(-3, 12.89f, 24.82f), V(-3.45f, 10.35f, 26.3f)], [1.13f, .9f, .68f], null, eelskin).Light(.03f); // snail.py:54 puddlop
        s.Loft([V(2.55f, 16.23f, 19.39f), V(4.32f, 23.69f, 20.02f), V(5.56f, 27.19f, 22.38f)], [2.25f, 1.43f, 1.35f], null, eelskin, up: V(0, 0, 1)).Light(.04f); // snail.py:52 puddlop
        s.Ball(V(5.56f, 27.19f, 22.38f), V(2.18f, 2.18f, 2.18f), eelskin).Light(.05f); // snail.py:52 puddlop
        s.Loft([V(4.81f, 28.69f, 21.48f), V(6.16f, 29.22f, 23.43f), V(7.36f, 28.02f, 24.48f)], [1.05f, 1.5f, .6f], [.75f, .83f, .45f], eelskin).Light(.14f); // snail.py:53 puddlop
        s.Loft([V(1.95f, 13.62f, 21.33f), V(3, 12.89f, 24.82f), V(3.45f, 10.78f, 26.28f)], [1.13f, .9f, .68f], null, eelskin).Light(.03f); // snail.py:54 puddlop
        s.Use("shell");
        s.Loft([V(6.93f, 14.83f, -2.09f), V(8.38f, 14.49f, -5.62f), V(8.24f, 14.09f, -9.33f), V(6.61f, 13.83f, -12.57f), V(3.88f, 13.86f, -14.81f), V(.6f, 14.3f, -15.75f), V(-2.61f, 15.16f, -15.31f), V(-5.16f, 16.37f, -13.7f), V(-6.63f, 17.82f, -11.31f), V(-6.81f, 19.34f, -8.65f), V(-5.76f, 20.77f, -6.27f), V(-3.73f, 21.97f, -4.62f), V(-1.16f, 22.84f, -3.97f), V(1.44f, 23.37f, -4.43f), V(3.6f, 23.6f, -5.87f), V(4.96f, 23.6f, -7.98f), V(5.33f, 23.51f, -10.38f), V(4.71f, 23.45f, -12.63f), V(3.29f, 23.55f, -14.37f), V(1.39f, 23.87f, -15.35f), V(-.59f, 24.45f, -15.5f), V(-2.3f, 25.25f, -14.87f), V(-3.44f, 26.21f, -13.7f), V(-3.85f, 27.25f, -12.26f), V(-3.53f, 28.25f, -10.89f), V(-2.61f, 29.15f, -9.86f), V(-1.32f, 29.87f, -9.34f), V(.06f, 30.39f, -9.42f), V(1.27f, 30.75f, -10.04f), V(2.11f, 30.96f, -11.04f), V(2.45f, 31.12f, -12.23f), V(2.31f, 31.27f, -13.38f), V(1.77f, 31.48f, -14.3f), V(.99f, 31.78f, -14.89f), V(.16f, 32.18f, -15.1f), V(-.54f, 32.67f, -14.97f), V(-1.02f, 33.22f, -14.63f), V(-1.2f, 33.77f, -14.19f), V(-1.12f, 34.3f, -13.79f), V(-.84f, 34.76f, -13.54f), V(-.48f, 35.14f, -13.46f), V(-.13f, 35.45f, -13.56f), V(.12f, 35.69f, -13.79f), V(.23f, 35.88f, -14.06f), V(.22f, 36.03f, -14.29f), V(.15f, 36.14f, -14.44f)], [9.23f, 9, 8.77f, 8.54f, 8.32f, 8.1f, 7.87f, 7.65f, 7.43f, 7.21f, 6.99f, 6.77f, 6.56f, 6.34f, 6.13f, 5.92f, 5.71f, 5.5f, 5.29f, 5.08f, 4.87f, 4.67f, 4.47f, 5.09f, 4.89f, 4.69f, 4.5f, 4.3f, 4.11f, 3.92f, 3.73f, 3.54f, 3.36f, 3.18f, 3, 2.82f, 2.65f, 2.48f, 2.32f, 2.16f, 2, 1.85f, 1.71f, 1.57f, 1.45f, 1.35f], [8.86f, 8.64f, 8.42f, 8.2f, 7.99f, 7.77f, 7.56f, 7.35f, 7.13f, 6.92f, 6.71f, 6.5f, 6.3f, 6.09f, 5.88f, 5.68f, 5.48f, 5.28f, 5.07f, 4.88f, 4.68f, 4.48f, 4.29f, 4.89f, 4.69f, 4.5f, 4.32f, 4.13f, 3.94f, 3.76f, 3.58f, 3.4f, 3.23f, 3.05f, 2.88f, 2.71f, 2.55f, 2.38f, 2.23f, 2.07f, 1.92f, 1.78f, 1.64f, 1.51f, 1.39f, 1.3f], hull); // snail.py:60 puddlop, painted there
        s.Loft([V(0, 9.77f, -6.29f), V(0, 17.07f, -8.55f), V(0, 26.82f, -11.56f), V(0, 34.13f, -13.82f)], [8.4f, 8.4f, 3.3f, .45f], null, hull, up: V(0, 0, 1)).Light(-.1f); // snail.py:61 puddlop
        s.Use("board0");
        s.Loft([V(-6.78f, 19.28f, 1.14f), V(-8.47f, 20.09f, 3.48f), V(-11.18f, 21.19f, 7.29f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(-.05f); // snail.py:21 harbour
        s.Loft([V(-1.32f, 19.88f, 3.07f), V(-1.65f, 20.84f, 5.9f), V(-2.09f, 21.96f, 9.78f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6); // snail.py:21 harbour
        s.Loft([V(4.45f, 19.65f, 2.32f), V(5.56f, 20.55f, 4.96f), V(7.73f, 22.08f, 10.17f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(.03f); // snail.py:21 harbour
        s.Loft([V(9.17f, 18.64f, -.93f), V(11.46f, 19.29f, .89f), V(14.55f, 19.99f, 3.4f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(-.05f); // snail.py:21 harbour
        s.Loft([V(11.73f, 17.1f, -5.93f), V(14.67f, 17.36f, -5.35f), V(19.4f, 17.58f, -4.36f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6); // snail.py:21 harbour
        s.Loft([V(11.54f, 15.38f, -11.49f), V(14.42f, 15.21f, -12.3f), V(19.71f, 14.69f, -13.72f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(.03f); // snail.py:21 harbour
        s.Loft([V(8.62f, 13.89f, -16.3f), V(10.78f, 13.35f, -18.32f), V(13.47f, 12.5f, -20.79f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(-.05f); // snail.py:21 harbour
        s.Loft([V(3.68f, 12.98f, -19.24f), V(4.6f, 12.21f, -21.99f), V(6.31f, 10.57f, -27.05f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6); // snail.py:21 harbour
        s.Loft([V(-2.13f, 12.87f, -19.61f), V(-2.66f, 12.07f, -22.45f), V(-3.5f, 10.62f, -26.86f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(.03f); // snail.py:21 harbour
        s.Use("board1");
        s.Loft([V(-4.17f, 19.68f, 2.42f), V(-5.21f, 20.59f, 5.09f), V(-6.54f, 21.43f, 8.58f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(.03f); // snail.py:21 harbour
        s.Loft([V(1.62f, 19.87f, 3.03f), V(2.02f, 20.82f, 5.85f), V(2.72f, 22.13f, 10.86f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(-.05f); // snail.py:21 harbour
        s.Loft([V(7.02f, 19.23f, .97f), V(8.78f, 20.02f, 3.27f), V(11.81f, 21.05f, 7.35f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6); // snail.py:21 harbour
        s.Loft([V(10.77f, 17.92f, -3.28f), V(13.47f, 18.38f, -2.04f), V(16.92f, 18.67f, -.36f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(.03f); // snail.py:21 harbour
        s.Loft([V(11.99f, 16.24f, -8.72f), V(14.99f, 16.28f, -8.84f), V(20.78f, 16, -8.96f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(-.05f); // snail.py:21 harbour
        s.Loft([V(10.39f, 14.58f, -14.06f), V(12.99f, 14.21f, -15.52f), V(16.75f, 13.35f, -17.53f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6); // snail.py:21 harbour
        s.Loft([V(6.34f, 13.35f, -18.06f), V(7.92f, 12.67f, -20.51f), V(10.28f, 11.33f, -24.07f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(.03f); // snail.py:21 harbour
        s.Loft([V(.8f, 12.82f, -19.76f), V(1, 12.01f, -22.65f), V(1.38f, 10.1f, -28.05f)], [1.58f, 1.83f, 1.83f], [.63f, .63f, .63f], plank, up: V(0, .96f, -.3f), sq: 6).Light(-.05f); // snail.py:21 harbour
        s.Use("weed0");
        s.Loft([V(-15.89f, 12.78f, -7.71f), V(-16.94f, 10.38f, -7.74f), V(-16.64f, 6.18f, -7.73f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(-.99f, .2f, -.02f)); // snail.py:30 harbour
        s.Loft([V(-8.98f, 16.8f, 5.27f), V(-9.57f, 14.4f, 6.14f), V(-8.72f, 6.6f, 5.89f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(-.55f, .2f, .84f)); // snail.py:30 harbour
        s.Loft([V(6.19f, 17.25f, 6.73f), V(6.6f, 14.85f, 7.7f), V(5.92f, 8.85f, 7.42f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(.4f, .2f, .93f)); // snail.py:30 harbour
        s.Loft([V(15.67f, 13.72f, -4.68f), V(16.7f, 11.32f, -4.5f), V(16.2f, 7.12f, -4.55f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(1, .2f, .18f)); // snail.py:30 harbour
        s.Loft([V(10.74f, 9.45f, -18.46f), V(11.45f, 7.05f, -19.24f), V(11.99f, -.75f, -19.02f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(.69f, .2f, -.73f)); // snail.py:30 harbour
        s.Use("weed1");
        s.Loft([V(-14.17f, 14.19f, -.11f), V(-15.11f, 11.79f, .37f), V(-14.21f, 5.79f, .23f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(-.88f, .2f, .46f)).Light(.03f); // snail.py:30 harbour
        s.Loft([V(-1.59f, 16.73f, 8.12f), V(-1.69f, 14.33f, 9.16f), V(-1.56f, 10.13f, 8.86f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(-.09f, .2f, 1.01f)).Light(.03f); // snail.py:30 harbour
        s.Loft([V(12.45f, 14.98f, 2.45f), V(13.28f, 12.58f, 3.1f), V(12.32f, 4.78f, 2.91f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(.79f, .2f, .63f)).Light(.03f); // snail.py:30 harbour
        s.Loft([V(15.05f, 10.54f, -11.91f), V(16.04f, 8.14f, -12.25f), V(16.25f, 2.14f, -12.15f)], [1.05f, 1.43f, .3f], [.45f, .45f, .15f], weed, up: V(.96f, .2f, -.31f)).Light(.03f); // snail.py:30 harbour
        s.Use("rest");
        s.Net(9, [0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, -.75f, 0, .24f, 2.67f, 1.95f, .24f, 1.41f, 2.68f, .24f, -.75f, 2.04f, .24f, -3.02f, 0, .24f, -3.99f, -2.06f, .24f, -3.04f, -2.72f, .24f, -.75f, -1.97f, .24f, 1.44f, 0, .24f, 2.67f, 0, .24f, 6.1f, 3.9f, .24f, 3.58f, 5.37f, .24f, -.75f, 4.08f, .24f, -5.28f, 0, .24f, -7.22f, -4.13f, .24f, -5.34f, -5.43f, .24f, -.75f, -3.95f, .24f, 3.63f, 0, .24f, 6.1f, 0, .24f, 9.52f, 5.85f, .24f, 5.74f, 8.05f, .24f, -.75f, 6.12f, .24f, -7.55f, 0, .24f, -10.46f, -6.19f, .24f, -7.63f, -8.15f, .24f, -.75f, -5.92f, .24f, 5.82f, 0, .24f, 9.52f, 0, .23f, 12.95f, 7.79f, .23f, 7.91f, 10.73f, .23f, -.75f, 8.16f, .23f, -9.81f, 0, .23f, -13.69f, -8.26f, .23f, -9.92f, -10.87f, .23f, -.75f, -7.89f, .23f, 8.01f, 0, .23f, 12.95f, 0, .2f, 17.51f, 10.39f, .2f, 10.79f, 14.31f, .2f, -.75f, 10.88f, .2f, -12.83f, 0, .2f, -18.01f, -11.01f, .2f, -12.98f, -14.49f, .2f, -.75f, -10.52f, .2f, 10.93f, 0, .2f, 17.51f, 0, .16f, 20.94f, 12.34f, .16f, 12.95f, 16.99f, .16f, -.75f, 12.92f, .16f, -15.1f, 0, .16f, -21.24f, -13.07f, .16f, -15.27f, -17.21f, .16f, -.75f, -12.49f, .16f, 13.13f, 0, .16f, 20.94f, 0, .1f, 24.36f, 14.29f, .1f, 15.12f, 19.68f, .1f, -.75f, 14.96f, .1f, -17.36f, 0, .1f, -24.48f, -15.14f, .1f, -17.56f, -19.92f, .1f, -.75f, -14.47f, .1f, 15.32f, 0, .1f, 24.36f, 0, 0, 27.78f, 16.24f, 0, 17.28f, 22.36f, 0, -.75f, 17, 0, -19.63f, 0, 0, -27.72f, -17.2f, 0, -19.85f, -22.64f, 0, -.75f, -16.44f, 0, 17.51f, 0, 0, 27.78f], puddle); // snail.py:43 puddlop, painted there
        s.Alone(s.Ball(V(-5.76f, 27.53f, 22.3f), V(1.78f, 1.78f, 1.78f), eye)); // parts.py:12 eye
        s.Alone(s.Ball(V(-6.04f, 27.63f, 22.7f), V(1.52f, 1.42f, 1.52f), amber).Light(-.1f)); // parts.py:13 eye
        s.Alone(s.Ball(V(-6.28f, 27.72f, 23.18f), V(1.12f, 1.22f, 1.12f), eye).Light(-.5f)); // parts.py:13 eye
        s.Alone(s.Ball(V(-6.55f, 28.68f, 23.61f), V(.5f, .5f, .5f), glint)); // parts.py:14 eye
        s.Alone(s.Ball(V(6.09f, 27.57f, 23.05f), V(1.78f, 1.78f, 1.78f), eye)); // parts.py:12 eye
        s.Alone(s.Ball(V(6.36f, 27.66f, 23.45f), V(1.52f, 1.42f, 1.52f), amber).Light(-.1f)); // parts.py:13 eye
        s.Alone(s.Ball(V(6.6f, 27.76f, 23.93f), V(1.12f, 1.22f, 1.12f), eye).Light(-.5f)); // parts.py:13 eye
        s.Alone(s.Ball(V(6.87f, 28.72f, 24.36f), V(.5f, .5f, .5f), glint)); // parts.py:14 eye
        s.Alone(s.Loft([V(-1.65f, 11.28f, 22.5f), V(0, 10.94f, 23.19f), V(1.65f, 11.28f, 22.5f)], [.23f, .45f, .23f], [.23f, .33f, .23f], eye).Light(-.2f)); // snail.py:55 puddlop
        s.Alone(s.Loft([V(-10.5f, 19.6f, 6.74f), V(-5.05f, 20.36f, 9.17f), V(.93f, 20.56f, 9.82f), V(6.81f, 20.18f, 8.61f), V(11.98f, 19.27f, 5.66f), V(15.9f, 17.92f, 1.3f), V(18.15f, 16.27f, -4.04f), V(18.5f, 14.5f, -9.77f), V(16.91f, 12.78f, -15.32f), V(13.56f, 11.3f, -20.09f), V(8.78f, 10.22f, -23.59f), V(3.08f, 9.65f, -25.45f), V(-2.93f, 9.64f, -25.47f)], [.75f, .75f, .75f, .75f, .75f, .75f, .75f, .75f, .75f, .75f, .75f, .75f, .75f], null, plank).Light(-.12f)); // snail.py:22 harbour
        s.Alone(s.Loft([V(-10.89f, 12.99f, 8.69f), V(-10.89f, 20.87f, 6.25f), V(-10.98f, 27.5f, 4.33f)], [1.17f, 1.28f, 1.2f], null, plank, up: V(0, 0, 1)).Light(.02f)); // snail.py:24 harbour
        s.Alone(s.Ball(V(-10.98f, 27.5f, 4.33f), V(1.28f, .75f, 1.28f), barnacle).Light(-.05f)); // snail.py:24 harbour
        s.Alone(s.Loft([V(5.18f, 13.8f, 11.33f), V(5.18f, 21.68f, 8.89f), V(5.22f, 27.17f, 7.34f)], [1.17f, 1.28f, 1.2f], null, plank, up: V(0, 0, 1)).Light(.02f)); // snail.py:24 harbour
        s.Alone(s.Ball(V(5.22f, 27.17f, 7.34f), V(1.28f, .75f, 1.28f), barnacle).Light(-.05f)); // snail.py:24 harbour
        s.Alone(s.Loft([V(17.48f, 10.48f, .6f), V(17.48f, 18.37f, -1.83f), V(17.62f, 25.26f, -3.91f)], [1.17f, 1.28f, 1.2f], null, plank, up: V(0, 0, 1)).Light(.02f)); // snail.py:24 harbour
        s.Alone(s.Ball(V(17.62f, 25.26f, -3.91f), V(1.28f, .75f, 1.28f), barnacle).Light(-.05f)); // snail.py:24 harbour
        s.Alone(s.Loft([V(16.19f, 5.68f, -14.93f), V(16.19f, 13.56f, -17.37f), V(16.31f, 19.13f, -19.17f)], [1.17f, 1.28f, 1.2f], null, plank, up: V(0, 0, 1)).Light(.02f)); // snail.py:24 harbour
        s.Alone(s.Ball(V(16.31f, 19.13f, -19.17f), V(1.28f, .75f, 1.28f), barnacle).Light(-.05f)); // snail.py:24 harbour
        s.Alone(s.Loft([V(1.71f, 2.96f, -23.73f), V(1.71f, 10.84f, -26.16f), V(1.73f, 17.39f, -28.34f)], [1.17f, 1.28f, 1.2f], null, plank, up: V(0, 0, 1)).Light(.02f)); // snail.py:24 harbour
        s.Alone(s.Ball(V(1.73f, 17.39f, -28.34f), V(1.28f, .75f, 1.28f), barnacle).Light(-.05f)); // snail.py:24 harbour
        s.Alone(s.Loft([V(-11.07f, 25.81f, 4.98f), V(-8.63f, 24.98f, 6.78f), V(-5.99f, 24.47f, 8.09f), V(-3.22f, 24.27f, 8.88f), V(-.38f, 24.37f, 9.13f), V(2.47f, 24.78f, 8.84f), V(5.26f, 25.49f, 8.01f)], [.6f, .6f, .6f, .6f, .6f, .6f, .6f], null, rope)); // snail.py:26 harbour, painted there
        s.Alone(s.Loft([V(5.26f, 25.49f, 8.01f), V(8, 24.49f, 7.26f), V(10.55f, 23.74f, 6), V(12.85f, 23.26f, 4.26f), V(14.84f, 23.06f, 2.1f), V(16.49f, 23.15f, -.45f), V(17.76f, 23.56f, -3.33f)], [.6f, .6f, .6f, .6f, .6f, .6f, .6f], null, rope)); // snail.py:26 harbour, painted there
        s.Alone(s.Loft([V(17.76f, 23.56f, -3.33f), V(18.59f, 21.6f, -5.58f), V(19, 20, -8.04f), V(18.99f, 18.75f, -10.64f), V(18.55f, 17.89f, -13.33f), V(17.7f, 17.43f, -16.04f), V(16.44f, 17.38f, -18.71f)], [.6f, .6f, .6f, .6f, .6f, .6f, .6f], null, rope)); // snail.py:26 harbour, painted there
        s.Alone(s.Loft([V(16.44f, 17.38f, -18.71f), V(14.72f, 15.77f, -20.8f), V(12.63f, 14.66f, -22.73f), V(10.23f, 14.08f, -24.45f), V(7.56f, 14.05f, -25.91f), V(4.71f, 14.56f, -27.09f), V(1.74f, 15.62f, -27.96f)], [.6f, .6f, .6f, .6f, .6f, .6f, .6f], null, rope)); // snail.py:26 harbour, painted there
        s.Alone(s.Loft([V(-11.33f, 24.77f, 5.68f), V(-11.63f, 19.97f, 6.88f), V(-12.23f, 14.87f, 7.18f)], [.63f, .63f, .57f], null, rope, up: V(0, 0, 1))); // snail.py:27 harbour, painted there
        s.Alone(s.Ball(V(-12.23f, 14.27f, 7.18f), V(1.05f, 1.2f, 1.05f), rope)); // snail.py:27 harbour
        s.Alone(s.Loft([V(-14.99f, 8.48f, -9.74f), V(-17.99f, 7.93f, -10.34f)], [1.84f, .74f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(-17.92f, 7.95f, -10.33f), V(.44f, .44f, .44f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(-15.28f, 10.11f, -5.56f), V(-18.21f, 9.9f, -5.33f)], [1.7f, .68f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(-18.14f, 9.9f, -5.34f), V(.41f, .41f, .41f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(-13.74f, 12.89f, -.03f), V(-16.56f, 13.24f, 1.34f)], [1.87f, .75f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(-16.49f, 13.23f, 1.3f), V(.45f, .45f, .45f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(-11.43f, 13.57f, 3.4f), V(-13.99f, 14.1f, 5.66f)], [2.13f, .85f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(-13.92f, 14.09f, 5.6f), V(.51f, .51f, .51f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(-5.31f, 15.37f, 6.48f), V(-6.61f, 16.39f, 9.7f)], [2.27f, .91f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(-6.58f, 16.37f, 9.62f), V(.54f, .54f, .54f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(-.9f, 14.22f, 8.22f), V(-1.11f, 14.94f, 11.78f)], [2.28f, .91f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(-1.11f, 14.93f, 11.7f), V(.55f, .55f, .55f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(3.87f, 16.72f, 6.82f), V(4.66f, 17.85f, 9.58f)], [1.82f, .73f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(4.64f, 17.82f, 9.51f), V(.44f, .44f, .44f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(8.4f, 15.09f, 5.19f), V(9.93f, 15.8f, 7.37f)], [1.54f, .62f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(9.89f, 15.79f, 7.32f), V(.37f, .37f, .37f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(13.06f, 14.45f, -.21f), V(15.85f, 15.14f, 1.18f)], [1.91f, .77f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(15.78f, 15.12f, 1.14f), V(.46f, .46f, .46f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(14.66f, 11.04f, -3.05f), V(17.87f, 11, -2.24f)], [2.01f, .8f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(17.79f, 11, -2.26f), V(.48f, .48f, .48f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(14.64f, 10.07f, -8.97f), V(18.01f, 9.81f, -9.49f)], [2.11f, .84f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(17.93f, 9.81f, -9.48f), V(.51f, .51f, .51f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(13.31f, 10.47f, -13.44f), V(15.71f, 10.34f, -14.64f)], [1.49f, .6f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(15.66f, 10.34f, -14.62f), V(.36f, .36f, .36f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(9.17f, 5.84f, -17.84f), V(10.93f, 4.81f, -19.97f)], [1.71f, .68f], null, barnacle).Light(-.22f)); // snail.py:29 harbour, painted there
        s.Alone(s.Ball(V(10.89f, 4.83f, -19.92f), V(.41f, .41f, .41f), barnacle).Light(-.75f)); // snail.py:29 harbour
        s.Alone(s.Loft([V(0, 35.85f, -14.35f), V(0, 36.85f, -14.66f)], [4.05f, 4.35f], null, plank, up: V(0, 0, 1), sq: 2.2f)); // snail.py:32 harbour
        s.Alone(s.Loft([V(.78f, 36.99f, -12.2f), V(.78f, 41.87f, -13.71f)], [.39f, .39f], null, eye, up: V(0, 0, 1)).Light(.3f)); // snail.py:33 harbour
        s.Alone(s.Loft([V(2.62f, 36.99f, -14.67f), V(2.62f, 41.87f, -16.18f)], [.39f, .39f], null, eye, up: V(0, 0, 1)).Light(.3f)); // snail.py:33 harbour
        s.Alone(s.Loft([V(.85f, 36.99f, -17.19f), V(.85f, 41.87f, -18.7f)], [.39f, .39f], null, eye, up: V(0, 0, 1)).Light(.3f)); // snail.py:33 harbour
        s.Alone(s.Loft([V(-2.1f, 36.99f, -16.28f), V(-2.1f, 41.87f, -17.79f)], [.39f, .39f], null, eye, up: V(0, 0, 1)).Light(.3f)); // snail.py:33 harbour
        s.Alone(s.Loft([V(-2.15f, 36.99f, -13.2f), V(-2.15f, 41.87f, -14.7f)], [.39f, .39f], null, eye, up: V(0, 0, 1)).Light(.3f)); // snail.py:33 harbour
        s.Alone(s.Loft([V(0, 36.99f, -14.71f), V(0, 39.29f, -15.42f), V(0, 41.72f, -16.17f)], [2.03f, 2.4f, 1.95f], null, lamp, up: V(0, 0, 1)).Light(.12f)); // snail.py:34 harbour
        s.Alone(s.Loft([V(0, 41.72f, -16.17f), V(0, 42.58f, -16.44f), V(0, 44.44f, -17.01f), V(0, 46.16f, -17.55f)], [3.6f, 3.3f, 1.35f, .23f], null, ochre, up: V(0, 0, 1)).Light(-.05f)); // snail.py:34 harbour
        s.Alone(s.Ball(V(-12.9f, .75f, -13.5f), V(.93f, 1.08f, .93f), puddle).Light(.2f)); // snail.py:65 puddlop
        s.Alone(s.Ball(V(13.2f, 2.79f, 3), V(.93f, 1.08f, .93f), puddle).Light(.2f)); // snail.py:65 puddlop
    }
}
