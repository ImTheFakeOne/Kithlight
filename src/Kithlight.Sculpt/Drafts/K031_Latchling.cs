using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Latchling
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(31)] public static void Make(Sculpt s)
    {
        var ironhide = new Coat(Stuff.Metal, 0x9C847A, 0x644E54, Gloss: 0); // 17111B 33262F 4A3942 644E54 806766 9C847A B9A391 D2C0AA E8DAC2
        var iron = new Coat(Stuff.Metal, 0x5E6672, 0x373D4D, Gloss: .34f); // 0C0E18 1B1F2D 272D3D 373D4D 49505F 5E6672 798086 989F9D BCC0B6
        var latchpit = new Coat(Stuff.Skin, 0x18151E, 0x0D0C14, Gloss: 0); // 08080F 0D0C14 18151E 272029
        var brass = new Coat(Stuff.Metal, 0xBF8B3B, 0x845226, Gloss: .42f); // 1E1118 47281F 653C22 845226 A36E2E BF8B3B D7A950 E8C675 F6E2A0
        var latcheye = new Coat(Stuff.Ember, 0xFABB59, Gloss: 0, Glow: .9f); // 2A1410 A8561C DC8B28 FABB59 FFE39A

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 10.67f, 8.12f), V(0, 11.72f, 3.94f), V(0, 12.53f, -1.16f), V(0, 11.48f, -6.26f), V(0, 9.05f, -10.44f)], [3.94f, 5.45f, 6.26f, 5.57f, 3.48f], [3.94f, 5.1f, 5.8f, 5.34f, 3.48f], ironhide).Light(-.06f); // latchling.py:39 latchling
        s.Loft([V(0, 9.51f, -9.28f), V(-.12f, 6.96f, -13.92f), V(-.39f, 3.48f, -18.79f), V(-1.23f, 1.97f, -23.66f), V(-1.6f, 1.86f, -27.38f)], [3.36f, 2.9f, 2.32f, 1.62f, .35f], [3.13f, 2.55f, 1.86f, 1.16f, .35f], ironhide).Light(-.1f); // latchling.py:42 latchling
        s.Loft([V(0, 10.67f, 6.96f), V(0, 11.76f, 10.08f)], [3.83f, 3.6f], [3.83f, 3.36f], ironhide); // latchling.py:47 latchling
        s.Loft([V(-3.94f, 12.45f, 5.57f), V(-3.94f, 10.21f, 5.8f), V(-4.18f, 5, 4.03f)], [2.25f, 2.79f, 2.07f], [2.7f, 3.6f, 2.43f], ironhide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:34 foreleg
        s.Loft([V(3.71f, 12.25f, -6.5f), V(3.71f, 9.19f, -6.5f), V(4.16f, 5.11f, -3.84f)], [2.19f, 2.92f, 1.87f], [3.25f, 4.22f, 2.44f], ironhide, up: V(0, 0, 1)).Light(-.02f).Pair(); // anatomy.py:39 hindleg
        s.Loft([V(3.94f, 12.45f, 5.57f), V(3.94f, 10.21f, 5.8f), V(4.18f, 5, 4.4f)], [2.25f, 2.79f, 2.07f], [2.7f, 3.6f, 2.43f], ironhide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:34 foreleg
        s.Use("back");
        s.Plate([V(0, 11.02f, 9.28f), V(0, 11.72f, 3.94f), V(0, 12.53f, -1.16f), V(0, 11.48f, -6.26f), V(0, 9.05f, -10.44f), V(0, 8.35f, -12.3f)], [4.18f, 6.5f, 7.31f, 6.61f, 4.52f, 3.36f], [4.18f, 5.8f, 6.61f, 6.15f, 4.41f, 3.13f], iron, .1f, .9f, .51f).Light(.02f); // latchling.py:43 latchling, painted there
        s.Use("tail");
        s.Plate([V(0, 9.86f, -7.54f), V(-.12f, 6.96f, -13.92f), V(-.39f, 3.48f, -18.79f), V(-1.23f, 1.97f, -23.66f), V(-1.6f, 1.86f, -27.38f)], [4.06f, 3.48f, 2.9f, 2.2f, .58f], [3.83f, 3.13f, 2.44f, 1.74f, .46f], iron, .06f, .94f, .5f).Light(.02f); // latchling.py:44 latchling, painted there
        s.Use("head");
        s.Loft([V(0, 11.76f, 8.92f), V(0, 12.47f, 11.41f), V(0, 12.29f, 14.23f), V(0, 11.32f, 17.36f), V(0, 10.54f, 20), V(0, 10.31f, 21.19f)], [3.02f, 3.71f, 3.36f, 2.32f, 1.45f, .81f], [2.9f, 3.36f, 3.02f, 1.97f, 1.22f, .7f], ironhide).Light(.06f); // latchling.py:48 latchling, painted there
        s.Use("h0.-1");
        s.Loft([V(2.27f, 14.02f, 14.99f), V(2.95f, 14.44f, 13.08f), V(3.23f, 14.52f, 11.47f), V(3.08f, 14.27f, 10.3f)], [1.48f, 1.86f, 1.56f, .3f], [.46f, .72f, .65f, .23f], iron, up: V(.76f, .67f, -.06f), sq: 2.3f).Light(-.04f).Pair(); // latchling.py:13 plate
        s.Use("h0.1");
        s.Use("h1.-1");
        s.Loft([V(2.27f, 14.32f, 12.62f), V(2.95f, 14.74f, 10.72f), V(3.23f, 14.82f, 9.11f), V(3.08f, 14.57f, 7.94f)], [1.48f, 1.86f, 1.56f, .3f], [.46f, .72f, .65f, .23f], iron, up: V(.76f, .67f, -.06f), sq: 2.3f).Light(-.04f).Pair(); // latchling.py:13 plate
        s.Use("h1.0");
        s.Loft([V(0, 15.27f, 12.53f), V(0, 15.99f, 10.59f), V(0, 16.2f, 8.97f), V(0, 15.88f, 7.81f)], [1.48f, 1.86f, 1.56f, .3f], [.46f, .72f, .65f, .23f], iron, up: V(.01f, 1.01f, -.09f), sq: 2.3f).Light(.04f); // latchling.py:13 plate
        s.Use("h1.1");
        s.Use("h2.-2");
        s.Loft([V(2.85f, 13.06f, 10.54f), V(3.72f, 13.17f, 8.66f), V(4.06f, 13.13f, 7.06f), V(3.87f, 12.95f, 5.88f)], [1.48f, 1.86f, 1.56f, .3f], [.46f, .72f, .65f, .23f], iron, up: V(.96f, .33f, -.02f), sq: 2.3f).Light(.04f).Pair(); // latchling.py:13 plate
        s.Use("h2.-1");
        s.Loft([V(1.75f, 14.25f, 10.42f), V(2.28f, 14.8f, 8.5f), V(2.5f, 14.94f, 6.88f), V(2.38f, 14.66f, 5.71f)], [1.48f, 1.86f, 1.56f, .3f], [.46f, .72f, .65f, .23f], iron, up: V(.59f, .82f, -.07f), sq: 2.3f).Light(-.04f).Pair(); // latchling.py:13 plate
        s.Use("h2.0");
        s.Loft([V(0, 14.7f, 10.37f), V(0, 15.43f, 8.43f), V(0, 15.63f, 6.81f), V(0, 15.31f, 5.65f)], [1.48f, 1.86f, 1.56f, .3f], [.46f, .72f, .65f, .23f], iron, up: V(.01f, 1.01f, -.09f), sq: 2.3f).Light(.04f); // latchling.py:13 plate
        s.Use("h2.1");
        s.Use("h2.2");
        s.Use("eye-1.013.24");
        s.Loft([V(-1.51f, 13.06f, 16.28f), V(-1.83f, 13, 15.95f), V(-2.15f, 12.95f, 15.62f), V(-2.47f, 12.9f, 15.29f), V(-2.78f, 12.84f, 14.96f), V(-3.1f, 12.79f, 14.63f), V(-3.42f, 12.74f, 14.3f)], [0, .43f, .55f, .58f, .55f, .43f, 0], [0, .89f, 1.12f, 1.19f, 1.12f, .89f, 0], latchpit, up: V(.13f, .95f, -.28f)); // anatomy.py:12 lambda
        s.Use("fore-1.0");
        s.Loft([V(-4.18f, 5.62f, 4.03f), V(-4.53f, 3.52f, 4.51f), V(-4.87f, 2.04f, 4.59f), V(-4.87f, .9f, 5.1f)], [2.01f, 1.83f, 1.55f, 1.62f], [2.34f, 1.98f, 1.62f, 1.71f], ironhide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:35 foreleg
        s.Use("p-1True");
        s.Ball(V(-4.81f, 1.22f, 4.82f), V(1.81f, 1.42f, 1.97f), ironhide).Light(-.05f); // anatomy.py:21 paw
        s.Use("p-1Truet0");
        s.Ball(V(-6.51f, .87f, 5.95f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p-1Truet1");
        s.Ball(V(-5.24f, .87f, 6.76f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p-1Truet2");
        s.Ball(V(-3.74f, .87f, 6.56f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("sh-1");
        s.Loft([V(5.7f, 11.94f, 5.85f), V(7.17f, 10.01f, 5.29f), V(7.94f, 8.23f, 4.81f), V(7.76f, 6.72f, 4.45f)], [1.76f, 2.2f, 1.85f, .35f], [.46f, .72f, .65f, .23f], iron, up: V(.98f, .25f, .01f), sq: 2.3f).Light(.04f).Pair(); // latchling.py:13 plate
        s.Use("hind-1.0");
        s.Loft([V(-4.16f, 5.72f, -3.84f), V(-4.29f, 3.98f, -6.03f), V(-4.4f, 3.06f, -7.81f)], [1.87f, 1.54f, 1.17f], [2.44f, 1.79f, 1.3f], ironhide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:40 hindleg
        s.Loft([V(-4.4f, 3.3f, -8.05f), V(-4.52f, 1.53f, -6.9f), V(-4.64f, .81f, -5.57f)], [1.2f, 1.14f, 1.43f], [1.38f, 1.23f, 1.46f], ironhide, up: V(0, 0, 1)).Light(-.06f); // anatomy.py:41 hindleg
        s.Use("p-1False");
        s.Ball(V(-4.58f, 1.22f, -5.86f), V(1.81f, 1.42f, 1.97f), ironhide).Light(-.05f); // anatomy.py:21 paw
        s.Use("p-1Falset0");
        s.Ball(V(-6.28f, .87f, -4.72f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p-1Falset1");
        s.Ball(V(-5, .87f, -3.91f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p-1Falset2");
        s.Ball(V(-3.51f, .87f, -4.11f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("eye1.013.24");
        s.Loft([V(3.42f, 12.74f, 14.3f), V(3.1f, 12.79f, 14.63f), V(2.78f, 12.84f, 14.96f), V(2.47f, 12.9f, 15.29f), V(2.15f, 12.95f, 15.62f), V(1.83f, 13, 15.95f), V(1.51f, 13.06f, 16.28f)], [0, .43f, .55f, .58f, .55f, .43f, 0], [0, .89f, 1.12f, 1.19f, 1.12f, .89f, 0], latchpit, up: V(-.13f, .95f, -.28f)); // anatomy.py:12 lambda
        s.Use("fore1.0");
        s.Loft([V(4.18f, 5.62f, 4.4f), V(4.53f, 3.52f, 5.63f), V(4.87f, 2.04f, 6.45f), V(4.87f, .9f, 6.96f)], [2.01f, 1.83f, 1.55f, 1.62f], [2.34f, 1.98f, 1.62f, 1.71f], ironhide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:35 foreleg
        s.Use("p1True");
        s.Ball(V(4.81f, 1.22f, 6.67f), V(1.81f, 1.42f, 1.97f), ironhide).Light(-.05f); // anatomy.py:21 paw
        s.Use("p1Truet0");
        s.Ball(V(3.74f, .87f, 8.42f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p1Truet1");
        s.Ball(V(5.24f, .87f, 8.62f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p1Truet2");
        s.Ball(V(6.51f, .87f, 7.81f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("sh1");
        s.Use("hind1.0");
        s.Loft([V(4.16f, 5.72f, -3.84f), V(4.29f, 3.98f, -6.98f), V(4.4f, 3.06f, -9.55f)], [1.87f, 1.54f, 1.17f], [2.44f, 1.79f, 1.3f], ironhide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:40 hindleg
        s.Loft([V(4.4f, 3.3f, -9.79f), V(4.52f, 1.53f, -8.64f), V(4.64f, .81f, -7.31f)], [1.2f, 1.14f, 1.43f], [1.38f, 1.23f, 1.46f], ironhide, up: V(0, 0, 1)).Light(-.06f); // anatomy.py:41 hindleg
        s.Use("p1False");
        s.Ball(V(4.58f, 1.22f, -7.6f), V(1.81f, 1.42f, 1.97f), ironhide).Light(-.05f); // anatomy.py:21 paw
        s.Use("p1Falset0");
        s.Ball(V(3.51f, .87f, -5.85f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p1Falset1");
        s.Ball(V(5, .87f, -5.65f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("p1Falset2");
        s.Ball(V(6.28f, .87f, -6.46f), V(.65f, .83f, .99f), ironhide).Light(-.01f); // anatomy.py:23 paw
        s.Use("rest");
        s.Alone(s.Ball(V(0, 10.8f, 20.91f), V(.99f, .75f, .7f), latchpit).Light(.2f)); // latchling.py:49 latchling
        s.Alone(s.Loft([V(0, 9.59f, 15.2f), V(0, 9.15f, 17.81f), V(0, 9.36f, 19.88f)], [1.97f, 1.39f, .7f], [1.04f, .7f, .46f], ironhide).Light(-.1f)); // latchling.py:49 latchling
        s.Alone(s.Loft([V(0, 16.42f, 11.51f), V(0, 16.11f, 12.11f), V(0, 15.5f, 13.33f), V(0, 14.76f, 14.79f), V(0, 14.08f, 16.13f), V(0, 13.67f, 16.93f)], [.95f, 2.13f, 2.73f, 2.51f, 1.5f, .27f], [.27f, .6f, .76f, .76f, .55f, .22f], brass, up: V(0, .89f, .45f)).Light(.03f)); // latchling.py:26 lockplate, painted there
        s.Alone(s.Loft([V(-2.11f, 12.92f, 16.31f), V(-2.34f, 12.89f, 16.08f), V(-2.56f, 12.85f, 15.85f), V(-2.79f, 12.81f, 15.62f), V(-3.01f, 12.77f, 15.38f), V(-3.23f, 12.74f, 15.15f), V(-3.46f, 12.7f, 14.92f)], [0, .31f, .39f, .41f, .39f, .31f, 0], [0, .54f, .68f, .72f, .68f, .54f, 0], latcheye, up: V(.13f, .95f, -.28f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.07f, 12.32f, 15.97f), V(2.99f, 12.89f, 15.8f), V(2.91f, 13.47f, 15.63f)], [.06f, .41f, .06f], null, latchpit, up: V(.69f, -.11f, -.71f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(1.74f, 14.11f, 16.14f), V(3.07f, 14.27f, 14.84f), V(3.6f, 13.23f, 13.2f)], [.46f, .64f, .35f], [.46f, .58f, .35f], iron).Light(.05f).Pair()); // latchling.py:58 latchling
        s.Alone(s.Loft([V(3.13f, 13.03f, 11.12f), V(4.52f, 13.53f, 10.37f), V(5.22f, 12.98f, 9.5f)], [1.04f, 1.22f, .29f], [.46f, .46f, .23f], ironhide, up: V(0, .3f, 1)).Light(.04f).Pair()); // latchling.py:58 latchling
        s.Alone(s.Loft([V(-6.23f, .87f, 6.32f), V(-6.46f, 1.28f, 8.06f), V(-6.52f, .12f, 9.22f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(-5.13f, .87f, 6.61f), V(-5.13f, 1.28f, 8.35f), V(-5.13f, .12f, 9.51f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(-4.03f, .87f, 6.32f), V(-3.79f, 1.28f, 8.06f), V(-3.74f, .12f, 9.22f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(-6, .87f, -4.35f), V(-6.23f, 1.28f, -3.24f), V(-6.29f, .12f, -2.49f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(-4.9f, .87f, -4.06f), V(-4.9f, 1.28f, -2.95f), V(-4.9f, .12f, -2.2f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(-3.79f, .87f, -4.35f), V(-3.56f, 1.28f, -3.24f), V(-3.5f, .12f, -2.49f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(3.46f, 12.7f, 14.92f), V(3.23f, 12.74f, 15.15f), V(3.01f, 12.77f, 15.38f), V(2.79f, 12.81f, 15.62f), V(2.56f, 12.85f, 15.85f), V(2.34f, 12.89f, 16.08f), V(2.11f, 12.92f, 16.31f)], [0, .31f, .39f, .41f, .39f, .31f, 0], [0, .54f, .68f, .72f, .68f, .54f, 0], latcheye, up: V(-.13f, .95f, -.28f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(4.03f, .87f, 8.18f), V(3.79f, 1.28f, 9.92f), V(3.74f, .12f, 11.08f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(5.13f, .87f, 8.47f), V(5.13f, 1.28f, 10.21f), V(5.13f, .12f, 11.37f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(6.23f, .87f, 8.18f), V(6.46f, 1.28f, 9.92f), V(6.52f, .12f, 11.08f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(3.79f, .87f, -6.09f), V(3.56f, 1.28f, -4.98f), V(3.5f, .12f, -4.23f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(4.9f, .87f, -5.8f), V(4.9f, 1.28f, -4.69f), V(4.9f, .12f, -3.94f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
        s.Alone(s.Loft([V(6, .87f, -6.09f), V(6.23f, 1.28f, -4.98f), V(6.29f, .12f, -4.23f)], [.72f, .56f, .09f], null, brass).Light(.02f)); // latchling.py:64 latchling
    }
}
