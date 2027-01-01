using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Portcullin
{
    // Drafted from our concept sculpt by Drafts/draft.py (places may be off by 0.6). Units: 24 to a yalm of the concept.
    [Kith(32)] public static void Make(Sculpt s)
    {
        var ironhide = new Coat(Stuff.Metal, 0x9C847A, 0x644E54, Gloss: 0); // 17111B 33262F 4A3942 644E54 806766 9C847A B9A391 D2C0AA E8DAC2
        var iron = new Coat(Stuff.Metal, 0x5E6672, 0x373D4D, Gloss: .34f); // 0C0E18 1B1F2D 272D3D 373D4D 49505F 5E6672 798086 989F9D BCC0B6
        var rust = new Coat(Stuff.Skin, 0x654C48, 0x422F32, Gloss: 0); // 120C12 251A20 332429 422F32 533D3D 654C48 795D54 8E7266 A48A7A
        var latchpit = new Coat(Stuff.Skin, 0x18151E, 0x0D0C14, Gloss: 0); // 08080F 0D0C14 18151E 272029
        var brass = new Coat(Stuff.Metal, 0xBF8B3B, 0x845226, Gloss: .42f); // 1E1118 47281F 653C22 845226 A36E2E BF8B3B D7A950 E8C675 F6E2A0
        var latcheye = new Coat(Stuff.Ember, 0xFABB59, Gloss: 0, Glow: .9f); // 2A1410 A8561C DC8B28 FABB59 FFE39A

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 16, 13), V(0, 18.2f, 7.6f), V(0, 19.4f, 0), V(0, 18, -8), V(0, 14.6f, -14.6f)], [5.2f, 7.4f, 8.4f, 7.2f, 4.2f], [5.6f, 6.6f, 7.4f, 6.6f, 4.4f], ironhide).Light(-.1f); // portcullin.py:22 portcullin
        s.Loft([V(0, 15.8f, 10.4f), V(0, 16.11f, 15.8f)], [5, 4.6f], [5.4f, 4.4f], ironhide); // portcullin.py:44 portcullin
        s.Loft([V(-5.6f, 20.25f, 9.3f), V(-5.6f, 16.6f, 9.5f), V(-5.94f, 8.13f, 6.62f)], [3.12f, 3.87f, 2.87f], [3.75f, 5, 3.37f], ironhide, up: V(0, 0, 1)).Light(-.03f); // anatomy.py:34 foreleg
        s.Loft([V(5.2f, 19.92f, -9), V(5.2f, 14.94f, -9), V(5.82f, 8.3f, -4.68f)], [3.04f, 4.05f, 2.59f], [4.5f, 5.85f, 3.37f], ironhide, up: V(0, 0, 1)).Light(-.03f).Pair(); // anatomy.py:39 hindleg
        s.Loft([V(5.6f, 20.25f, 9.3f), V(5.6f, 16.6f, 9.5f), V(5.94f, 8.13f, 7.18f)], [3.12f, 3.87f, 2.87f], [3.75f, 5, 3.37f], ironhide, up: V(0, 0, 1)).Light(-.03f); // anatomy.py:34 foreleg
        s.Use("back");
        s.Plate([V(0, 16.6f, 14.6f), V(0, 18.2f, 7.6f), V(0, 19.4f, 0), V(0, 18, -8), V(0, 14.6f, -14.6f), V(0, 13.4f, -17)], [5.8f, 8.8f, 10, 8.8f, 5.8f, 4], [5.8f, 7.6f, 8.8f, 8, 5.6f, 3.8f], iron, .12f, .88f, .7f).Light(.02f); // portcullin.py:26 portcullin, painted there
        s.Use("rim-1");
        s.Loft([V(5.15f, 13.56f, 11.94f), V(6.24f, 13.72f, 8.34f), V(6.93f, 13.94f, 4.54f), V(7.25f, 14.1f, .6f), V(7.07f, 13.85f, -3.53f), V(6.48f, 13.33f, -7.62f), V(5.46f, 12.44f, -11.38f), V(4.32f, 11.61f, -14.48f), V(3.59f, 11.51f, -16.04f)], [.62f, .62f, .62f, .62f, .62f, .62f, .62f, .62f, .62f], [.95f, .95f, .95f, .95f, .95f, .95f, .95f, .95f, .95f], rust, sq: 3).Light(.02f).Pair(); // portcullin.py:31 portcullin
        s.Use("sp-10");
        s.Loft([V(5.84f, 14.17f, 10.16f), V(6.08f, 12.18f, 10.16f), V(6.22f, 11.02f, 10.16f), V(6.25f, 10.81f, 10.16f), V(6.33f, 10.1f, 10.16f), V(6.43f, 9.27f, 10.16f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-11");
        s.Loft([V(6.73f, 14.35f, 6.47f), V(7.02f, 12, 6.47f), V(7.2f, 10.5f, 6.47f), V(7.23f, 10.23f, 6.47f), V(7.34f, 9.32f, 6.47f), V(7.47f, 8.25f, 6.47f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-12");
        s.Loft([V(7.26f, 14.59f, 2.59f), V(7.56f, 12.07f, 2.59f), V(7.76f, 10.4f, 2.59f), V(7.8f, 10.11f, 2.59f), V(7.92f, 9.09f, 2.59f), V(8.06f, 7.9f, 2.59f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-13");
        s.Loft([V(7.34f, 14.56f, -1.43f), V(7.63f, 12.09f, -1.43f), V(7.82f, 10.48f, -1.43f), V(7.86f, 10.19f, -1.43f), V(7.98f, 9.21f, -1.43f), V(8.11f, 8.06f, -1.43f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-14");
        s.Loft([V(6.93f, 14.15f, -5.63f), V(7.2f, 11.87f, -5.63f), V(7.38f, 10.42f, -5.63f), V(7.41f, 10.16f, -5.63f), V(7.51f, 9.29f, -5.63f), V(7.64f, 8.25f, -5.63f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-15");
        s.Loft([V(6.15f, 13.48f, -9.51f), V(6.4f, 11.37f, -9.51f), V(6.55f, 10.09f, -9.51f), V(6.58f, 9.87f, -9.51f), V(6.67f, 9.09f, -9.51f), V(6.78f, 8.18f, -9.51f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-16");
        s.Loft([V(4.96f, 12.49f, -13.08f), V(5.19f, 10.56f, -13.08f), V(5.32f, 9.45f, -13.08f), V(5.35f, 9.25f, -13.08f), V(5.43f, 8.58f, -13.08f), V(5.52f, 7.78f, -13.08f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("sp-17");
        s.Loft([V(4.03f, 12.02f, -15.44f), V(4.24f, 10.27f, -15.44f), V(4.35f, 9.33f, -15.44f), V(4.37f, 9.16f, -15.44f), V(4.44f, 8.58f, -15.44f), V(4.52f, 7.91f, -15.44f)], [.74f, .68f, .62f, .99f, .53f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.04f).Pair(); // portcullin.py:6 spike
        s.Use("rim1");
        s.Use("sp10");
        s.Use("sp11");
        s.Use("sp12");
        s.Use("sp13");
        s.Use("sp14");
        s.Use("sp15");
        s.Use("sp16");
        s.Use("sp17");
        s.Use("up-10");
        s.Loft([V(2.5f, 23.55f, 9.6f), V(3.16f, 25.74f, 8.68f), V(3.54f, 27.02f, 8.14f), V(3.61f, 27.25f, 8.04f), V(3.84f, 28.03f, 7.72f), V(4.12f, 28.95f, 7.33f)], [.92f, .85f, .77f, 1.23f, .66f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.02f).Pair(); // portcullin.py:6 spike
        s.Use("up10");
        s.Use("up-11");
        s.Loft([V(2.99f, 25.86f, 3.91f), V(3.85f, 28.71f, 2.72f), V(4.42f, 30.6f, 1.92f), V(4.52f, 30.94f, 1.78f), V(4.86f, 32.09f, 1.29f), V(5.27f, 33.44f, .73f)], [.92f, .85f, .77f, 1.23f, .66f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.02f).Pair(); // portcullin.py:6 spike
        s.Use("up11");
        s.Use("up-12");
        s.Loft([V(3.05f, 26.36f, -2.13f), V(3.99f, 29.51f, -3.46f), V(4.64f, 31.68f, -4.37f), V(4.76f, 32.07f, -4.53f), V(5.15f, 33.39f, -5.09f), V(5.62f, 34.94f, -5.74f)], [.92f, .85f, .77f, 1.23f, .66f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.02f).Pair(); // portcullin.py:6 spike
        s.Use("up12");
        s.Use("up-13");
        s.Loft([V(2.63f, 24.1f, -8.22f), V(3.49f, 26.94f, -9.42f), V(4.05f, 28.84f, -10.21f), V(4.16f, 29.18f, -10.36f), V(4.5f, 30.33f, -10.84f), V(4.91f, 31.68f, -11.41f)], [.92f, .85f, .77f, 1.23f, .66f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.02f).Pair(); // portcullin.py:6 spike
        s.Use("up13");
        s.Use("up-14");
        s.Loft([V(1.83f, 19.52f, -13.49f), V(2.52f, 21.83f, -14.46f), V(2.94f, 23.22f, -15.04f), V(3.01f, 23.47f, -15.15f), V(3.27f, 24.31f, -15.5f), V(3.56f, 25.31f, -15.92f)], [.92f, .85f, .77f, 1.23f, .66f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.02f).Pair(); // portcullin.py:6 spike
        s.Use("up14");
        s.Use("tail");
        s.Plate([V(0, 15.3f, -11.2f), V(-.14f, 11, -19.2f), V(-.47f, 5.8f, -25.2f), V(-1.54f, 2.8f, -31.6f), V(-2, 2.9f, -36)], [4.6f, 3.9f, 3.2f, 2.5f, 1.7f], [4.3f, 3.5f, 2.8f, 2.1f, 1.5f], iron, .02f, .98f, .5f); // portcullin.py:39 portcullin, painted there
        s.Use("knob");
        s.Ball(V(-2.12f, 2.93f, -37.19f), V(3, 2.6f, 3), rust).Light(.04f); // portcullin.py:40 portcullin
        s.Use("kn0");
        s.Loft([V(-2.04f, 2.78f, -36.36f), V(-2.29f, 3.2f, -38.78f), V(-2.45f, 3.46f, -40.26f), V(-2.47f, 3.51f, -40.53f), V(-2.57f, 3.66f, -41.43f), V(-2.68f, 3.85f, -42.49f)], [.85f, .78f, .71f, 1.14f, .61f, .06f], null, iron, sq: 2.6f); // portcullin.py:6 spike
        s.Use("kn1.25");
        s.Loft([V(-1.3f, 2.8f, -37.01f), V(-3.46f, 3.14f, -37.49f), V(-4.7f, 3.34f, -37.76f), V(-4.92f, 3.38f, -37.81f), V(-5.67f, 3.5f, -37.97f), V(-6.56f, 3.64f, -38.17f)], [.85f, .78f, .71f, 1.14f, .61f, .06f], null, iron, sq: 2.6f); // portcullin.py:6 spike
        s.Use("kn-1.25");
        s.Loft([V(-2.89f, 2.8f, -36.85f), V(-.88f, 3.14f, -37.76f), V(.28f, 3.34f, -38.28f), V(.48f, 3.38f, -38.37f), V(1.19f, 3.5f, -38.69f), V(2.02f, 3.64f, -39.07f)], [.85f, .78f, .71f, 1.14f, .61f, .06f], null, iron, sq: 2.6f); // portcullin.py:6 spike
        s.Use("head");
        s.Loft([V(0, 16.17f, 14.37f), V(0, 16.94f, 17.74f), V(0, 16.59f, 21.46f), V(0, 15.41f, 25.52f), V(0, 14.48f, 28.99f), V(0, 14.16f, 30.71f)], [3.64f, 4.45f, 3.91f, 2.7f, 1.82f, 1], [3.4f, 4, 3.5f, 2.5f, 1.6f, .9f], ironhide).Light(.05f); // portcullin.py:45 portcullin
        s.Use("h0.-2");
        s.Loft([V(3.63f, 18.22f, 18.87f), V(4.42f, 18.42f, 16.45f), V(4.75f, 18.44f, 14.38f), V(4.57f, 18.27f, 12.85f)], [1.68f, 2.1f, 1.76f, .34f], [.4f, .62f, .56f, .2f], iron, up: V(.93f, .41f, -.01f), sq: 2.3f).Light(.05f).Pair(); // latchling.py:13 plate
        s.Use("h0.-1");
        s.Loft([V(2.17f, 19.7f, 18.78f), V(2.64f, 20.27f, 16.34f), V(2.84f, 20.45f, 14.26f), V(2.73f, 20.19f, 12.74f)], [1.68f, 2.1f, 1.76f, .34f], [.4f, .62f, .56f, .2f], iron, up: V(.56f, .84f, -.04f), sq: 2.3f).Light(-.05f).Pair(); // latchling.py:13 plate
        s.Use("h0.0");
        s.Loft([V(0, 20.25f, 18.75f), V(0, 20.97f, 16.3f), V(0, 21.2f, 14.22f), V(0, 20.91f, 12.7f)], [1.68f, 2.1f, 1.76f, .34f], [.4f, .62f, .56f, .2f], iron, up: V(.01f, 1.01f, -.05f), sq: 2.3f).Light(.05f); // latchling.py:13 plate
        s.Use("h0.1");
        s.Use("h0.2");
        s.Use("h1.-2");
        s.Loft([V(3.63f, 17.98f, 15.75f), V(4.42f, 18.18f, 13.34f), V(4.75f, 18.19f, 11.27f), V(4.57f, 18.02f, 9.74f)], [1.68f, 2.1f, 1.76f, .34f], [.4f, .62f, .56f, .2f], iron, up: V(.93f, .41f, -.01f), sq: 2.3f).Light(.05f).Pair(); // latchling.py:13 plate
        s.Use("h1.-1");
        s.Loft([V(2.17f, 19.39f, 15.67f), V(2.64f, 19.97f, 13.23f), V(2.84f, 20.15f, 11.15f), V(2.73f, 19.89f, 9.63f)], [1.68f, 2.1f, 1.76f, .34f], [.4f, .62f, .56f, .2f], iron, up: V(.56f, .84f, -.04f), sq: 2.3f).Light(-.05f).Pair(); // latchling.py:13 plate
        s.Use("h1.0");
        s.Loft([V(0, 19.92f, 15.64f), V(0, 20.64f, 13.19f), V(0, 20.87f, 11.11f), V(0, 20.58f, 9.59f)], [1.68f, 2.1f, 1.76f, .34f], [.4f, .62f, .56f, .2f], iron, up: V(.01f, 1.01f, -.05f), sq: 2.3f).Light(.05f); // latchling.py:13 plate
        s.Use("h1.1");
        s.Use("h1.2");
        s.Use("visor");
        s.Loft([V(-4.97f, 17.71f, 21.11f), V(-3.12f, 20.05f, 22.25f), V(0, 20.8f, 22.77f), V(3.12f, 20.05f, 22.25f), V(4.97f, 17.71f, 21.11f)], [1, 1.7f, 1.9f, 1.7f, 1], [.55f, .8f, .9f, .8f, .55f], rust, up: V(0, 1.19f, .78f)).Light(.03f); // portcullin.py:49 portcullin
        s.Use("vz0");
        s.Loft([V(0, 20.29f, 24.34f), V(0, 19.02f, 25.48f), V(0, 18.18f, 26.22f), V(0, 18.03f, 26.35f), V(0, 17.53f, 26.81f), V(0, 16.93f, 27.34f)], [.5f, .46f, .42f, .67f, .36f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.05f); // portcullin.py:6 spike
        s.Use("vz-1.35");
        s.Loft([V(1.88f, 19.83f, 23.8f), V(2.01f, 18.47f, 25.01f), V(2.09f, 17.56f, 25.83f), V(2.11f, 17.39f, 25.98f), V(2.16f, 16.84f, 26.47f), V(2.22f, 16.18f, 27.06f)], [.5f, .46f, .42f, .67f, .36f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.05f).Pair(); // portcullin.py:6 spike
        s.Use("vz1.35");
        s.Use("vz-4.0");
        s.Loft([V(5.64f, 18.21f, 21.29f), V(5.8f, 16.44f, 21.68f), V(5.9f, 15.24f, 21.94f), V(5.92f, 15.03f, 21.99f), V(5.99f, 14.3f, 22.15f), V(6.07f, 13.45f, 22.34f)], [.5f, .46f, .42f, .67f, .36f, .06f], null, iron, up: V(0, .02f, 1), sq: 2.6f).Light(.05f).Pair(); // portcullin.py:6 spike
        s.Use("vz4.0");
        s.Use("eye-1.023.27");
        s.Loft([V(-2.29f, 18.03f, 24.27f), V(-2.64f, 17.88f, 23.91f), V(-3, 17.73f, 23.54f), V(-3.35f, 17.57f, 23.18f), V(-3.7f, 17.42f, 22.82f), V(-4.06f, 17.26f, 22.45f), V(-4.41f, 17.11f, 22.09f)], [0, .5f, .63f, .67f, .63f, .5f, 0], [0, 1.02f, 1.29f, 1.37f, 1.29f, 1.02f, 0], latchpit, up: V(-.05f, .94f, -.35f)); // anatomy.py:12 lambda
        s.Use("fore-1.0");
        s.Loft([V(-5.94f, 9.13f, 6.62f), V(-6.37f, 5.73f, 7.43f), V(-6.8f, 3.32f, 7.57f), V(-6.8f, 1.25f, 8.4f)], [2.8f, 2.55f, 2.15f, 2.25f], [3.25f, 2.75f, 2.25f, 2.37f], ironhide, up: V(0, 0, 1)).Light(-.03f); // anatomy.py:35 foreleg
        s.Use("p-1True");
        s.Ball(V(-6.71f, 1.68f, 8), V(2.48f, 1.94f, 2.7f), ironhide).Light(-.06f); // anatomy.py:21 paw
        s.Use("p-1Truet0");
        s.Ball(V(-9.05f, 1.19f, 9.56f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p-1Truet1");
        s.Ball(V(-7.3f, 1.19f, 10.67f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p-1Truet2");
        s.Ball(V(-5.25f, 1.19f, 10.4f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("sh-1");
        s.Loft([V(7.96f, 19.78f, 9.68f), V(9.37f, 16.33f, 9.32f), V(10.15f, 13.28f, 9), V(10.05f, 10.87f, 8.77f)], [2.4f, 3, 2.52f, .48f], [.4f, .62f, .56f, .2f], iron, up: V(.99f, .21f, .01f), sq: 2.3f).Light(.03f).Pair(); // latchling.py:13 plate
        s.Use("hind-1.0");
        s.Loft([V(-5.82f, 9.3f, -4.68f), V(-5.98f, 6.47f, -8.3f), V(-6.11f, 4.98f, -11.25f)], [2.59f, 2.14f, 1.62f], [3.37f, 2.47f, 1.8f], ironhide, up: V(0, 0, 1)).Light(-.03f); // anatomy.py:40 hindleg
        s.Loft([V(-6.11f, 5.18f, -11.45f), V(-6.26f, 2.49f, -9.76f), V(-6.4f, 1.13f, -7.6f)], [1.66f, 1.57f, 1.98f], [1.91f, 1.71f, 2.02f], ironhide, up: V(0, 0, 1)).Light(-.07f); // anatomy.py:41 hindleg
        s.Use("p-1False");
        s.Ball(V(-6.31f, 1.68f, -8), V(2.48f, 1.94f, 2.7f), ironhide).Light(-.06f); // anatomy.py:21 paw
        s.Use("p-1Falset0");
        s.Ball(V(-8.65f, 1.19f, -6.44f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p-1Falset1");
        s.Ball(V(-6.9f, 1.19f, -5.33f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p-1Falset2");
        s.Ball(V(-4.85f, 1.19f, -5.6f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("eye1.023.27");
        s.Loft([V(4.41f, 17.11f, 22.09f), V(4.06f, 17.26f, 22.45f), V(3.7f, 17.42f, 22.82f), V(3.35f, 17.57f, 23.18f), V(3, 17.73f, 23.54f), V(2.64f, 17.88f, 23.91f), V(2.29f, 18.03f, 24.27f)], [0, .5f, .63f, .67f, .63f, .5f, 0], [0, 1.02f, 1.29f, 1.37f, 1.29f, 1.02f, 0], latchpit, up: V(.05f, .94f, -.35f)); // anatomy.py:12 lambda
        s.Use("fore1.0");
        s.Loft([V(5.94f, 9.13f, 7.18f), V(6.37f, 5.73f, 9.11f), V(6.8f, 3.32f, 10.37f), V(6.8f, 1.25f, 11.2f)], [2.8f, 2.55f, 2.15f, 2.25f], [3.25f, 2.75f, 2.25f, 2.37f], ironhide, up: V(0, 0, 1)).Light(-.03f); // anatomy.py:35 foreleg
        s.Use("p1True");
        s.Ball(V(6.71f, 1.68f, 10.8f), V(2.48f, 1.94f, 2.7f), ironhide).Light(-.06f); // anatomy.py:21 paw
        s.Use("p1Truet0");
        s.Ball(V(5.25f, 1.19f, 13.2f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p1Truet1");
        s.Ball(V(7.3f, 1.19f, 13.47f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p1Truet2");
        s.Ball(V(9.05f, 1.19f, 12.36f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("sh1");
        s.Use("hind1.0");
        s.Loft([V(5.82f, 9.3f, -4.68f), V(5.98f, 6.48f, -9.73f), V(6.11f, 4.98f, -13.85f)], [2.59f, 2.14f, 1.62f], [3.37f, 2.47f, 1.8f], ironhide, up: V(0, 0, 1)).Light(-.03f); // anatomy.py:40 hindleg
        s.Loft([V(6.11f, 5.18f, -14.05f), V(6.26f, 2.49f, -12.36f), V(6.4f, 1.13f, -10.2f)], [1.66f, 1.57f, 1.98f], [1.91f, 1.71f, 2.02f], ironhide, up: V(0, 0, 1)).Light(-.07f); // anatomy.py:41 hindleg
        s.Use("p1False");
        s.Ball(V(6.31f, 1.68f, -10.6f), V(2.48f, 1.94f, 2.7f), ironhide).Light(-.06f); // anatomy.py:21 paw
        s.Use("p1Falset0");
        s.Ball(V(4.85f, 1.19f, -8.2f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p1Falset1");
        s.Ball(V(6.9f, 1.19f, -7.93f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("p1Falset2");
        s.Ball(V(8.65f, 1.19f, -9.04f), V(.89f, 1.13f, 1.35f), ironhide).Light(-.02f); // anatomy.py:23 paw
        s.Use("rest");
        s.Alone(s.Ball(V(0, 14.86f, 30.53f), V(1.15f, .9f, .8f), latchpit).Light(.2f)); // portcullin.py:45 portcullin
        s.Alone(s.Loft([V(0, 13.63f, 21.92f), V(0, 13, 25.66f), V(0, 13.19f, 28.78f)], [2.5f, 1.8f, .9f], [1.3f, .9f, .6f], ironhide).Light(-.12f)); // portcullin.py:46 portcullin
        s.Alone(s.Loft([V(0, 23.62f, 21.31f), V(0, 23.07f, 21.78f), V(0, 21.98f, 22.74f), V(0, 20.67f, 23.88f), V(0, 19.47f, 24.94f), V(0, 18.75f, 25.57f)], [1.01f, 2.26f, 2.9f, 2.67f, 1.59f, .29f], [.29f, .64f, .81f, .81f, .58f, .23f], brass, up: V(0, .66f, .75f)).Light(.03f)); // latchling.py:26 lockplate, painted there
        s.Alone(s.Loft([V(-2.94f, 17.76f, 24.34f), V(-3.19f, 17.65f, 24.08f), V(-3.44f, 17.54f, 23.82f), V(-3.69f, 17.43f, 23.57f), V(-3.94f, 17.33f, 23.31f), V(-4.18f, 17.22f, 23.05f), V(-4.43f, 17.11f, 22.8f)], [0, .35f, .44f, .47f, .44f, .35f, 0], [0, .53f, .66f, .7f, .66f, .53f, 0], latcheye, up: V(-.05f, .94f, -.35f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.91f, 16.95f, 23.99f), V(3.94f, 17.5f, 23.78f), V(3.97f, 18.05f, 23.58f)], [.05f, .4f, .05f], null, latchpit, up: V(.67f, -.29f, -.69f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(-8.6f, 1.2f, 10.1f), V(-8.9f, 1.9f, 12.74f), V(-9, .2f, 14.5f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(-7.1f, 1.2f, 10.5f), V(-7.1f, 1.9f, 13.14f), V(-7.1f, .2f, 14.9f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(-5.6f, 1.2f, 10.1f), V(-5.3f, 1.9f, 12.74f), V(-5.2f, .2f, 14.5f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(-8.2f, 1.2f, -5.9f), V(-8.5f, 1.9f, -4.22f), V(-8.6f, .2f, -3.1f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(-6.7f, 1.2f, -5.5f), V(-6.7f, 1.9f, -3.82f), V(-6.7f, .2f, -2.7f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(-5.2f, 1.2f, -5.9f), V(-4.9f, 1.9f, -4.22f), V(-4.8f, .2f, -3.1f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(4.43f, 17.11f, 22.8f), V(4.18f, 17.22f, 23.05f), V(3.94f, 17.33f, 23.31f), V(3.69f, 17.43f, 23.57f), V(3.44f, 17.54f, 23.82f), V(3.19f, 17.65f, 24.08f), V(2.94f, 17.76f, 24.34f)], [0, .35f, .44f, .47f, .44f, .35f, 0], [0, .53f, .66f, .7f, .66f, .53f, 0], latcheye, up: V(.05f, .94f, -.35f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(5.6f, 1.2f, 12.9f), V(5.3f, 1.9f, 15.54f), V(5.2f, .2f, 17.3f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(7.1f, 1.2f, 13.3f), V(7.1f, 1.9f, 15.94f), V(7.1f, .2f, 17.7f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(8.6f, 1.2f, 12.9f), V(8.9f, 1.9f, 15.54f), V(9, .2f, 17.3f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(5.2f, 1.2f, -8.5f), V(4.9f, 1.9f, -6.82f), V(4.8f, .2f, -5.7f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(6.7f, 1.2f, -8.1f), V(6.7f, 1.9f, -6.42f), V(6.7f, .2f, -5.3f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
        s.Alone(s.Loft([V(8.2f, 1.2f, -8.5f), V(8.5f, 1.9f, -6.82f), V(8.6f, .2f, -5.7f)], [1, .8f, .1f], null, brass).Light(-.02f)); // portcullin.py:60 portcullin
    }
}
