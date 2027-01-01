using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Puddlop
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(25)] public static void Make(Sculpt s)
    {
        var puddle = new Coat(Stuff.Ember, 0xA1D7D5, Gloss: 0, Glow: .9f); // 1B3A5A 28597F 35769C 4B96B4 6FB6C5 A1D7D5 DFF5EA
        var sole = new Coat(Stuff.Skin, 0xCCCCBA, 0x959996, Gloss: 0); // 2A2C38 565A66 757A7F 959996 B2B5A9 CCCCBA E2DEC8 F0EBD5 FAF6E2
        var snail = new Coat(Stuff.Skin, 0x8FB2AE, 0x4F7180, Gloss: .22f); // 14202C 24394A 365365 4F7180 6C9299 8FB2AE B4CEC0 D8E5D0 F4F6E4
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var amber = new Coat(Stuff.Ember, 0xE79A2C, Gloss: 0, Glow: .9f); // A8551C A8551C E79A2C FFD56A
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var whorl = new Coat(Stuff.Skin, 0x5582AC, 0x2A4477, Gloss: .34f); // 0E1226 171F41 1F2F5B 2A4477 3A5F92 5582AC 7FABC2 B3D3D3 E2F0E2

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("foot");
        s.Loft([V(0, .9f, -14), V(0, .9f, -9.75f), V(0, .9f, -5.5f), V(0, .9f, -1.25f), V(0, .9f, 3), V(0, .9f, 7.25f), V(0, .9f, 11.5f)], [.6f, 3.4f, 5.3f, 6.2f, 6, 5.2f, 2.6f], [.4f, .7f, .85f, .9f, .9f, .85f, .6f], sole, sq: 2.6f); // snail.py:46 puddlop, painted there
        s.Use("body");
        s.Loft([V(0, 1.5f, -12.5f), V(0, 2.6f, -7), V(0, 4, 0), V(0, 4.4f, 6), V(0, 6.6f, 10.2f), V(0, 8.8f, 13), V(0, 8, 15.2f)], [.8f, 3.2f, 4.4f, 4.5f, 3.9f, 3.5f, 2.2f], [.6f, 1.9f, 3, 3.6f, 3.8f, 3.6f, 2.2f], snail); // snail.py:48 puddlop, painted there
        s.Loft([V(-1.7f, 10.82f, 12.93f), V(-2.82f, 15.79f, 13.22f), V(-3.49f, 18.1f, 14.42f)], [1.5f, .95f, .9f], null, snail, up: V(0, 0, 1)).Light(.04f); // snail.py:52 puddlop
        s.Ball(V(-3.49f, 18.1f, 14.42f), V(1.45f, 1.45f, 1.45f), snail).Light(.05f); // snail.py:52 puddlop
        s.Loft([V(1.3f, 9.08f, 14.22f), V(2, 8.6f, 16.55f), V(2.3f, 7.19f, 17.52f)], [.75f, .6f, .45f], null, snail).Light(.03f).Pair(); // snail.py:54 puddlop
        s.Loft([V(1.7f, 10.82f, 12.93f), V(2.88f, 15.8f, 13.34f), V(3.71f, 18.13f, 14.92f)], [1.5f, .95f, .9f], null, snail, up: V(0, 0, 1)).Light(.04f); // snail.py:52 puddlop
        s.Ball(V(3.71f, 18.13f, 14.92f), V(1.45f, 1.45f, 1.45f), snail).Light(.05f); // snail.py:52 puddlop
        s.Use("shell");
        s.Loft([V(3.92f, 9.72f, -1.93f), V(4.8f, 9.54f, -4.28f), V(4.48f, 9.34f, -6.7f), V(3.09f, 9.28f, -8.64f), V(1.03f, 9.49f, -9.69f), V(-1.17f, 10.02f, -9.68f), V(-2.96f, 10.84f, -8.7f), V(-3.94f, 11.86f, -7.09f), V(-3.9f, 12.93f, -5.31f), V(-2.93f, 13.9f, -3.83f), V(-1.31f, 14.65f, -3.04f), V(.53f, 15.13f, -3.11f), V(2.11f, 15.35f, -4.01f), V(3.08f, 15.38f, -5.49f), V(3.25f, 15.33f, -7.2f), V(2.61f, 15.34f, -8.74f), V(1.4f, 15.49f, -9.77f), V(-.06f, 15.85f, -10.12f), V(-1.39f, 16.42f, -9.78f), V(-2.28f, 17.14f, -8.93f), V(-2.55f, 17.93f, -7.84f), V(-2.18f, 18.69f, -6.83f), V(-1.32f, 19.33f, -6.16f), V(-.23f, 19.81f, -6.01f), V(.81f, 20.12f, -6.38f), V(1.55f, 20.29f, -7.16f), V(1.85f, 20.39f, -8.16f), V(1.66f, 20.5f, -9.12f), V(1.11f, 20.67f, -9.86f), V(.35f, 20.94f, -10.23f), V(-.39f, 21.32f, -10.22f), V(-.93f, 21.78f, -9.91f), V(-1.18f, 22.29f, -9.45f), V(-1.11f, 22.78f, -8.98f), V(-.78f, 23.22f, -8.66f), V(-.32f, 23.58f, -8.56f), V(.12f, 23.86f, -8.7f), V(.45f, 24.07f, -9.01f), V(.59f, 24.24f, -9.4f), V(.55f, 24.41f, -9.78f), V(.39f, 24.58f, -10.05f), V(.18f, 24.78f, -10.2f), V(-.01f, 25, -10.23f), V(-.11f, 25.21f, -10.18f), V(-.13f, 25.4f, -10.12f), V(-.1f, 25.52f, -10.08f)], [5.65f, 5.51f, 5.37f, 5.24f, 5.1f, 4.96f, 4.83f, 4.69f, 4.56f, 4.42f, 4.29f, 4.16f, 4.03f, 3.89f, 3.76f, 3.63f, 3.51f, 3.38f, 3.25f, 3.12f, 3, 2.87f, 2.75f, 2.63f, 2.51f, 2.39f, 2.27f, 2.15f, 2.03f, 1.91f, 1.8f, 1.69f, 1.57f, 1.46f, 1.36f, 1.25f, 1.14f, 1.04f, .94f, .84f, .75f, .65f, .57f, .48f, .41f, .35f], [5.42f, 5.29f, 5.16f, 5.03f, 4.89f, 4.76f, 4.63f, 4.5f, 4.37f, 4.25f, 4.12f, 3.99f, 3.86f, 3.74f, 3.61f, 3.49f, 3.37f, 3.24f, 3.12f, 3, 2.88f, 2.76f, 2.64f, 2.52f, 2.41f, 2.29f, 2.18f, 2.06f, 1.95f, 1.84f, 1.73f, 1.62f, 1.51f, 1.41f, 1.3f, 1.2f, 1.1f, 1, .9f, .81f, .72f, .63f, .54f, .47f, .39f, .34f], whorl); // snail.py:60 puddlop, painted there
        s.Loft([V(0, 6.51f, -4.19f), V(0, 11.38f, -5.7f), V(0, 17.88f, -7.71f), V(0, 22.75f, -9.21f)], [5.6f, 5.6f, 2.2f, .3f], null, whorl, up: V(0, 0, 1)).Light(-.1f); // snail.py:61 puddlop
        s.Use("rest");
        s.Net(9, [0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, -.5f, 0, .16f, 1.66f, 1.08f, .16f, .86f, 1.49f, .16f, -.5f, 1.13f, .16f, -1.93f, 0, .16f, -2.54f, -1.15f, .16f, -1.95f, -1.51f, .16f, -.5f, -1.1f, .16f, .88f, 0, .16f, 1.66f, 0, .16f, 3.82f, 2.17f, .16f, 2.23f, 2.98f, .16f, -.5f, 2.27f, .16f, -3.36f, 0, .16f, -4.58f, -2.29f, .16f, -3.39f, -3.02f, .16f, -.5f, -2.19f, .16f, 2.26f, 0, .16f, 3.82f, 0, .16f, 5.98f, 3.25f, .16f, 3.59f, 4.47f, .16f, -.5f, 3.4f, .16f, -4.79f, 0, .16f, -6.62f, -3.44f, .16f, -4.84f, -4.53f, .16f, -.5f, -3.29f, .16f, 3.64f, 0, .16f, 5.98f, 0, .15f, 8.14f, 4.33f, .15f, 4.96f, 5.96f, .15f, -.5f, 4.53f, .15f, -6.22f, 0, .15f, -8.66f, -4.59f, .15f, -6.28f, -6.04f, .15f, -.5f, -4.38f, .15f, 5.03f, 0, .15f, 8.14f, 0, .13f, 11.02f, 5.77f, .13f, 6.78f, 7.95f, .13f, -.5f, 6.04f, .13f, -8.12f, 0, .13f, -11.38f, -6.12f, .13f, -8.21f, -8.05f, .13f, -.5f, -5.85f, .13f, 6.87f, 0, .13f, 11.02f, 0, .11f, 13.18f, 6.86f, .11f, 8.14f, 9.44f, .11f, -.5f, 7.18f, .11f, -9.55f, 0, .11f, -13.42f, -7.26f, .11f, -9.66f, -9.56f, .11f, -.5f, -6.94f, .11f, 8.25f, 0, .11f, 13.18f, 0, .06f, 15.33f, 7.94f, .06f, 9.51f, 10.93f, .06f, -.5f, 8.31f, .06f, -10.98f, 0, .06f, -15.47f, -8.41f, .06f, -11.1f, -11.07f, .06f, -.5f, -8.04f, .06f, 9.63f, 0, .06f, 15.33f, 0, 0, 17.49f, 9.02f, 0, 10.87f, 12.42f, 0, -.5f, 9.45f, 0, -12.41f, 0, 0, -17.51f, -9.56f, 0, -12.55f, -12.58f, 0, -.5f, -9.13f, 0, 11.01f, 0, 0, 17.49f], puddle); // snail.py:43 puddlop, painted there
        s.Alone(s.Ball(V(-3.84f, 18.35f, 14.87f), V(1.32f, 1.32f, 1.32f), eye)); // parts.py:12 eye
        s.Alone(s.Ball(V(-4.05f, 18.43f, 15.16f), V(1.12f, 1.05f, 1.12f), amber).Light(-.1f)); // parts.py:13 eye
        s.Alone(s.Ball(V(-4.22f, 18.49f, 15.52f), V(.83f, .9f, .83f), eye).Light(-.5f)); // parts.py:13 eye
        s.Alone(s.Ball(V(-4.42f, 19.2f, 15.84f), V(.37f, .37f, .37f), glint)); // parts.py:14 eye
        s.Alone(s.Ball(V(4.06f, 18.38f, 15.37f), V(1.32f, 1.32f, 1.32f), eye)); // parts.py:12 eye
        s.Alone(s.Ball(V(4.26f, 18.45f, 15.66f), V(1.12f, 1.05f, 1.12f), amber).Light(-.1f)); // parts.py:13 eye
        s.Alone(s.Ball(V(4.44f, 18.52f, 16.02f), V(.83f, .9f, .83f), eye).Light(-.5f)); // parts.py:13 eye
        s.Alone(s.Ball(V(4.64f, 19.23f, 16.34f), V(.37f, .37f, .37f), glint)); // parts.py:14 eye
        s.Alone(s.Loft([V(-1.1f, 7.52f, 15), V(0, 7.29f, 15.46f), V(1.1f, 7.52f, 15)], [.15f, .3f, .15f], [.15f, .22f, .15f], eye).Light(-.2f)); // snail.py:55 puddlop
        s.Alone(s.Ball(V(-8.6f, .5f, -9), V(.62f, .72f, .62f), puddle).Light(.2f)); // snail.py:65 puddlop
        s.Alone(s.Ball(V(8.8f, 1.86f, 2), V(.62f, .72f, .62f), puddle).Light(.2f)); // snail.py:65 puddlop
    }
}
