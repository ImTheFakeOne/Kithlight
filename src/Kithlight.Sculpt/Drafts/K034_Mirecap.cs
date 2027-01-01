using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Mirecap
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(34)] public static void Make(Sculpt s)
    {
        var toad = new Coat(Stuff.Skin, 0x87876F, 0x525451, Gloss: .12f); // 14141D 2A2933 3D3D43 525451 6B6D5F 87876F A4A180 C0BC97 DCD8B2
        var toadbelly = new Coat(Stuff.WetSkin, 0xB9AF95, 0x81776D, Gloss: 0); // 1F1A24 4B4248 655C5A 81776D 9E9481 B9AF95 D1C8AB E3DCBF F2ECD4
        var toadpit = new Coat(Stuff.Skin, 0x1B1620, 0x100D16, Gloss: 0); // 0A0810 100D16 1B1620 2C2430
        var toadeye = new Coat(Stuff.Ember, 0xE0ED70, Gloss: 0, Glow: .9f); // 1C2A0C 7EA022 B7CD3A E0ED70 F8FFB0
        var venom = new Coat(Stuff.Skin, 0xB1D44E, 0x6E9B2C, Gloss: .3f); // 16260F 35591B 507A23 6E9B2C 8FBA36 B1D44E D1E86F E7F497 F8FCC0
        var gills = new Coat(Stuff.Fungus, 0xA99089, 0x745C65, Gloss: 0); // 1C1420 41313F 5A4552 745C65 8F7577 A99089 C2AC9A D7C4AB E8DABE
        var cap = new Coat(Stuff.Fungus, 0x875185, 0x552E5D, Gloss: .26f); // 150C1E 2B1836 3F2249 552E5D 6D3D72 875185 A36B99 C08CAF DCB2C6
        var veil = new Coat(Stuff.Skin, 0x987C93, 0x614A66, Gloss: 0); // 170F1C 33243A 49364F 614A66 7C627D 987C93 B399A9 CBB5BB E2D2CC

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 10.22f, -11.27f), V(0, 12.07f, -9.08f), V(0, 15.07f, -3.99f), V(0, 17.75f, 1.26f), V(0, 19.79f, 5.59f)], [2.21f, 5.52f, 6.62f, 6.81f, 5.52f], [2.02f, 4.42f, 5.15f, 5.24f, 4.23f], toad, sq: 2.2f); // mirecap.py:13 mirecap, painted there
        s.Loft([V(0, 21.41f, 3.76f), V(0, 21.93f, 7.3f), V(0, 21.63f, 10.36f), V(0, 20.75f, 12.81f), V(0, 20.14f, 13.98f)], [4.78f, 5.98f, 5.43f, 3.59f, 1.2f], [3.5f, 3.4f, 2.76f, 1.93f, .83f], toad, up: V(0, 1.28f, .03f), sq: 2.4f); // mirecap.py:17 mirecap, painted there
        s.Use("throat");
        s.Ball(V(0, 18.14f, 8.28f), V(5.18f, 2.54f, 3.49f), toadbelly).Light(-.06f); // mirecap.py:21 mirecap
        s.Use("orb-1");
        s.Ball(V(4.47f, 24.96f, 8.77f), V(2.3f, 2.21f, 2.39f), toad).Light(.03f).Pair(); // mirecap.py:23 mirecap
        s.Use("eye-1.011.46");
        s.Loft([V(-3.55f, 25.61f, 11.86f), V(-4.12f, 25.5f, 11.4f), V(-4.69f, 25.38f, 10.94f), V(-5.27f, 25.26f, 10.48f), V(-5.84f, 25.14f, 10.03f), V(-6.41f, 25.03f, 9.57f), V(-6.98f, 24.91f, 9.11f)], [0, .7f, .88f, .93f, .88f, .7f, 0], [0, 1.42f, 1.8f, 1.91f, 1.8f, 1.42f, 0], toadpit, up: V(-.07f, .98f, -.16f)); // anatomy.py:12 lambda
        s.Use("brow-1");
        s.Loft([V(2, 25.37f, 11.73f), V(4.59f, 26.86f, 11.05f), V(7.07f, 26.73f, 8.34f)], [.64f, .97f, .46f], [.51f, .69f, .37f], toad).Light(.05f).Pair(); // mirecap.py:25 mirecap
        s.Use("gl-1");
        s.Loft([V(5.89f, 23.69f, 7.57f), V(6.83f, 23.28f, 4.5f), V(6.36f, 22.17f, 1.18f)], [1.1f, 1.84f, .74f], [.92f, 1.29f, .55f], venom).Light(-.28f).Pair(); // mirecap.py:26 mirecap
        s.Use("th-1");
        s.Loft([V(4.6f, 11.56f, -8.44f), V(8.19f, 13.97f, -4.59f), V(10.49f, 15.27f, -.74f)], [2.3f, 2.94f, 1.75f], [2.58f, 3.4f, 1.93f], toad, up: V(0, 0, 1)).Light(.03f).Pair(); // mirecap.py:30 mirecap
        s.Use("sh-1");
        s.Loft([V(10.49f, 15.27f, -.74f), V(9.98f, 8.23f, -6.26f), V(8.37f, 1.2f, -9.2f)], [1.66f, 1.56f, .92f], null, toad, up: V(0, 0, 1)).Light(-.03f).Pair(); // mirecap.py:30 mirecap
        s.Use("ft-1");
        s.Loft([V(8.37f, .92f, -8.83f), V(6.99f, 1.29f, -5.32f), V(5.83f, .41f, -2.48f)], [.92f, .57f, .46f], [.74f, .46f, .39f], toad).Light(.01f).Pair(); // mirecap.py:31 mirecap, painted there
        s.Loft([V(8.37f, .92f, -8.83f), V(8.13f, 1.29f, -4.98f), V(7.94f, .41f, -1.86f)], [.92f, .57f, .46f], [.74f, .46f, .39f], toad).Light(.01f).Pair(); // mirecap.py:31 mirecap, painted there
        s.Loft([V(8.37f, .92f, -8.83f), V(9.31f, 1.29f, -5.13f), V(10.1f, .41f, -2.13f)], [.92f, .57f, .46f], [.74f, .46f, .39f], toad).Light(.01f).Pair(); // mirecap.py:31 mirecap, painted there
        s.Loft([V(8.37f, .92f, -8.83f), V(10.37f, 1.29f, -5.75f), V(12.04f, .41f, -3.26f)], [.92f, .57f, .46f], [.74f, .46f, .39f], toad).Light(.01f).Pair(); // mirecap.py:31 mirecap, painted there
        s.Use("arm-1");
        s.Loft([V(-5.52f, 17.37f, 3.47f), V(-8.19f, 14.04f, 3.98f), V(-10.3f, 9.6f, 4.5f), V(-8.92f, 4.8f, 7.4f), V(-6.81f, 1.1f, 9.66f)], [2.21f, 1.84f, 1.47f, 1.56f, 1.06f], null, toad, up: V(0, 0, 1)).Light(.03f); // mirecap.py:34 mirecap
        s.Use("hd-1");
        s.Loft([V(-6.81f, .83f, 9.94f), V(-4.86f, 1.33f, 11.33f), V(-3.37f, .41f, 12.4f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Loft([V(-6.81f, .83f, 9.94f), V(-5.77f, 1.33f, 12.09f), V(-4.97f, .41f, 13.75f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Loft([V(-6.81f, .83f, 9.94f), V(-6.93f, 1.33f, 12.33f), V(-7.02f, .41f, 14.16f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Loft([V(-6.81f, .83f, 9.94f), V(-8.06f, 1.33f, 11.98f), V(-9.02f, .41f, 13.54f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Use("orb1");
        s.Use("eye1.011.46");
        s.Loft([V(6.98f, 24.91f, 9.11f), V(6.41f, 25.03f, 9.57f), V(5.84f, 25.14f, 10.03f), V(5.27f, 25.26f, 10.48f), V(4.69f, 25.38f, 10.94f), V(4.12f, 25.5f, 11.4f), V(3.55f, 25.61f, 11.86f)], [0, .7f, .88f, .93f, .88f, .7f, 0], [0, 1.42f, 1.8f, 1.91f, 1.8f, 1.42f, 0], toadpit, up: V(.07f, .98f, -.16f)); // anatomy.py:12 lambda
        s.Use("brow1");
        s.Use("gl1");
        s.Use("th1");
        s.Use("sh1");
        s.Use("ft1");
        s.Use("arm1");
        s.Loft([V(5.52f, 17.37f, 3.47f), V(8.19f, 14.04f, 4.35f), V(10.3f, 9.6f, 5.23f), V(8.92f, 4.8f, 8.5f), V(6.81f, 1.1f, 11.13f)], [2.21f, 1.84f, 1.47f, 1.56f, 1.06f], null, toad, up: V(0, 0, 1)).Light(.03f); // mirecap.py:34 mirecap
        s.Use("hd1");
        s.Loft([V(6.81f, .83f, 11.41f), V(4.86f, 1.33f, 12.8f), V(3.37f, .41f, 13.87f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Loft([V(6.81f, .83f, 11.41f), V(5.77f, 1.33f, 13.56f), V(4.97f, .41f, 15.22f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Loft([V(6.81f, .83f, 11.41f), V(6.93f, 1.33f, 13.8f), V(7.02f, .41f, 15.63f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Loft([V(6.81f, .83f, 11.41f), V(8.06f, 1.33f, 13.45f), V(9.02f, .41f, 15.02f)], [.87f, .57f, .48f], [.69f, .46f, .4f], toad).Light(.02f); // mirecap.py:35 mirecap, painted there
        s.Use("cap");
        s.Net(9, [0, 24.7f, -3.86f, -1.95f, 24.61f, -4.66f, -2.76f, 24.42f, -6.6f, -1.95f, 24.22f, -8.55f, 0, 24.14f, -9.35f, 1.95f, 24.22f, -8.55f, 2.76f, 24.42f, -6.6f, 1.95f, 24.61f, -4.66f, 0, 24.7f, -3.86f, 0, 24.44f, .95f, -5.31f, 24.64f, -1.29f, -7.51f, 23.74f, -6.54f, -5.31f, 23.32f, -11.83f, 0, 23.32f, -14.05f, 5.31f, 23.12f, -11.81f, 7.51f, 24.02f, -6.56f, 5.31f, 24.45f, -1.27f, 0, 24.44f, .95f, 0, 22.19f, 5.26f, -8.19f, 23.78f, 1.69f, -11.58f, 21.25f, -6.29f, -8.19f, 20.92f, -14.48f, 0, 21.6f, -17.96f, 8.19f, 20.01f, -14.39f, 11.58f, 22.54f, -6.42f, 8.19f, 22.87f, 1.78f, 0, 22.19f, 5.26f, 0, 20.77f, 7.28f, -9.51f, 23.43f, 3.05f, -13.45f, 19.78f, -6.14f, -9.51f, 19.59f, -15.68f, 0, 20.82f, -19.76f, 9.51f, 18.16f, -15.53f, 13.45f, 21.81f, -6.34f, 9.51f, 21.99f, 3.2f, 0, 20.77f, 7.28f, 0, 23.46f, 6, -8.8f, 25.53f, 2.13f, -12.44f, 22.5f, -6.41f, -8.8f, 22.23f, -15.23f, 0, 23.16f, -18.98f, 8.8f, 21.09f, -15.11f, 12.44f, 24.12f, -6.57f, 8.8f, 24.39f, 2.24f, 0, 23.46f, 6, 0, 26.58f, 3.34f, -7.15f, 27.67f, .26f, -10.11f, 25.73f, -6.74f, -7.15f, 25.36f, -13.89f, 0, 25.8f, -16.91f, 7.15f, 24.71f, -13.82f, 10.11f, 26.65f, -6.83f, 7.15f, 27.02f, .32f, 0, 26.58f, 3.34f, 0, 29.95f, -1.42f, -4.39f, 30.2f, -3.27f, -6.21f, 29.38f, -7.6f, -4.39f, 29.05f, -11.97f, 0, 29.1f, -13.8f, 4.39f, 28.85f, -11.95f, 6.21f, 29.67f, -7.63f, 4.39f, 30, -3.25f, 0, 29.95f, -1.42f, 0, 33, -6.07f, -1.85f, 32.94f, -6.83f, -2.61f, 32.74f, -8.67f, -1.85f, 32.56f, -10.5f, 0, 32.5f, -11.27f, 1.85f, 32.55f, -10.5f, 2.61f, 32.75f, -8.67f, 1.85f, 32.93f, -6.83f, 0, 33, -6.07f, 0, 34.34f, -9.14f, -.03f, 34.33f, -9.15f, -.05f, 34.33f, -9.19f, -.03f, 34.33f, -9.22f, 0, 34.33f, -9.23f, .03f, 34.33f, -9.22f, .05f, 34.33f, -9.19f, .03f, 34.33f, -9.15f, 0, 34.34f, -9.14f], cap); // mirecap.py:43 mirecap, painted there
        s.Use("veil0");
        s.Loft([V(1.51f, 21.4f, 6.32f), V(1.51f, 20.83f, 6.36f), V(1.42f, 20.06f, 5.59f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.13f, .12f, .99f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(9.43f, 22.47f, 2.05f), V(9.57f, 20.22f, 2.16f), V(9.13f, 17.4f, 1.76f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.75f, .12f, .66f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(12.6f, 22.37f, -6.34f), V(12.47f, 19.32f, -6.47f), V(11.5f, 15.51f, -6.64f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(1.01f, .12f, 0)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(9.44f, 19.07f, -14.41f), V(9.6f, 15.15f, -14.33f), V(9.18f, 10.28f, -13.69f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.76f, .12f, -.66f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(1.53f, 21.21f, -18.81f), V(1.51f, 16.69f, -18.87f), V(1.38f, 11.08f, -18.13f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.13f, .12f, -.99f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-7.15f, 20.26f, -16.57f), V(-7.26f, 16.93f, -16.67f), V(-6.93f, 12.77f, -16.12f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.55f, .12f, -.82f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(-12.24f, 20.55f, -9.21f), V(-12.11f, 16.51f, -9.09f), V(-11.17f, 11.49f, -8.75f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.96f, .12f, -.24f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-11.17f, 22.43f, -.48f), V(-11.34f, 20.49f, -.58f), V(-10.84f, 18.05f, -1.08f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.87f, .12f, .46f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(-4.48f, 22.75f, 5.45f), V(-4.43f, 21.8f, 5.53f), V(-4.09f, 20.55f, 4.86f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.34f, .12f, .93f)).Light(-.08f); // anatomy.py:8 lock
        s.Use("veil1");
        s.Loft([V(4.46f, 22.02f, 5.53f), V(4.59f, 21.23f, 5.66f), V(4.46f, 20.19f, 5.05f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.36f, .12f, .93f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(11.16f, 22.2f, -.44f), V(11.18f, 19.35f, -.43f), V(10.48f, 15.79f, -.8f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.89f, .12f, .46f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(12.24f, 21.79f, -9.32f), V(12.17f, 19.25f, -9.41f), V(11.29f, 16.07f, -9.33f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.98f, .12f, -.24f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(7.17f, 18.96f, -16.43f), V(7.35f, 14.52f, -16.33f), V(7.11f, 9.01f, -15.53f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.58f, .12f, -.82f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-1.51f, 21.41f, -18.83f), V(-1.65f, 17.49f, -18.98f), V(-1.73f, 12.63f, -18.35f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.11f, .12f, -.99f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(-9.43f, 20.34f, -14.56f), V(-9.42f, 16.48f, -14.55f), V(-8.79f, 11.68f, -14)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.73f, .12f, -.66f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-12.6f, 20.43f, -6.17f), V(-12.56f, 16.79f, -6.1f), V(-11.69f, 12.26f, -6.02f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.99f, .12f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(-9.44f, 23.73f, 1.9f), V(-9.62f, 22.07f, 1.8f), V(-9.24f, 19.96f, 1.14f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.74f, .12f, .66f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-1.53f, 21.6f, 6.3f), V(-1.38f, 20.75f, 6.45f), V(-1.1f, 19.64f, 5.84f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.11f, .12f, .99f)).Light(-.03f); // anatomy.py:8 lock
        s.Use("veil2");
        s.Loft([V(7.15f, 22.54f, 4.06f), V(7.34f, 21.35f, 4.22f), V(7.1f, 19.81f, 3.75f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.57f, .12f, .82f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(12.24f, 22.26f, -3.3f), V(12.14f, 19.15f, -3.39f), V(11.24f, 15.28f, -3.7f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.98f, .12f, .24f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(11.17f, 20.38f, -12.03f), V(11.22f, 17.19f, -12.03f), V(10.56f, 13.22f, -11.65f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.89f, .12f, -.46f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(4.48f, 20.05f, -17.96f), V(4.59f, 15.39f, -17.92f), V(4.43f, 9.61f, -17.1f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(.36f, .12f, -.93f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(-4.46f, 20.79f, -18.04f), V(-4.63f, 17.77f, -18.2f), V(-4.56f, 14, -17.64f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.34f, .12f, -.93f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-11.16f, 20.6f, -12.07f), V(-11.04f, 16.49f, -11.97f), V(-10.19f, 11.39f, -11.48f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.87f, .12f, -.46f)).Light(-.03f); // anatomy.py:8 lock
        s.Loft([V(-12.24f, 21.01f, -3.2f), V(-12.32f, 18.23f, -3.23f), V(-11.63f, 14.74f, -3.46f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.96f, .12f, .24f)).Light(-.08f); // anatomy.py:8 lock
        s.Loft([V(-7.17f, 23.84f, 3.92f), V(-7.26f, 22.69f, 3.89f), V(-6.91f, 21.21f, 3.19f)], [1.29f, 1.61f, .11f], [.35f, .35f, .09f], veil, up: V(-.56f, .12f, .82f)).Light(-.03f); // anatomy.py:8 lock
        s.Use("rest");
        s.Alone(s.Loft([V(-4.45f, 25.22f, 12.01f), V(-4.85f, 25.14f, 11.69f), V(-5.25f, 25.06f, 11.37f), V(-5.66f, 24.98f, 11.05f), V(-6.06f, 24.89f, 10.72f), V(-6.46f, 24.81f, 10.4f), V(-6.86f, 24.73f, 10.08f)], [0, .49f, .62f, .66f, .62f, .49f, 0], [0, .72f, .92f, .97f, .92f, .72f, 0], toadeye, up: V(-.07f, .98f, -.16f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(-6.91f, 24.96f, 10.76f), V(-6.03f, 24.96f, 11.49f), V(-5.14f, 24.96f, 12.23f)], [.09f, .33f, .09f], [.09f, .33f, .09f], toadpit)); // mirecap.py:24 mirecap
        s.Alone(s.Ball(V(1.3f, 22.39f, 13.32f), V(.39f, .31f, .37f), toadpit).Pair()); // mirecap.py:25 mirecap
        s.Alone(s.Ball(V(6.16f, 18.53f, -.53f), V(.81f, 1.01f, 1.01f), venom).Light(-.24f).Pair()); // mirecap.py:27 mirecap
        s.Alone(s.Ball(V(6.35f, 15.23f, -3.66f), V(.96f, 1.2f, 1.2f), venom).Light(-.24f).Pair()); // mirecap.py:27 mirecap
        s.Alone(s.Ball(V(5.34f, 15.34f, -8.18f), V(.74f, .92f, .92f), venom).Light(-.24f).Pair()); // mirecap.py:27 mirecap
        s.Alone(s.Loft([V(4.29f, 21.19f, .33f), V(5.74f, 23.26f, .85f)], [.85f, .69f], null, gills, up: V(.82f, -.57f, -.02f)).Light(.1f).Pair()); // mirecap.py:7 toadstool
        s.Alone(s.Loft([V(5.4f, 22.77f, .73f), V(5.35f, 22.71f, .71f), V(5.76f, 23.29f, .86f), V(6.19f, 23.91f, 1.01f), V(6.44f, 24.27f, 1.1f)], [.81f, 1.92f, 2.02f, 1.21f, .05f], null, cap, up: V(.82f, -.57f, -.02f)).Pair()); // mirecap.py:7 toadstool
        s.Alone(s.Ball(V(-5.92f, 24.22f, 1.02f), V(.53f, .53f, .53f), venom)); // mirecap.py:7 toadstool
        s.Alone(s.Loft([V(4.96f, 15.84f, -7.05f), V(6.48f, 17.36f, -7.55f)], [.7f, .56f], null, gills, up: V(.7f, -.71f, -.02f)).Light(.1f).Pair()); // mirecap.py:7 toadstool
        s.Alone(s.Loft([V(6.13f, 17.02f, -7.44f), V(6.09f, 16.97f, -7.42f), V(6.5f, 17.38f, -7.56f), V(6.93f, 17.81f, -7.71f), V(7.18f, 18.07f, -7.79f)], [.66f, 1.57f, 1.66f, .99f, .05f], null, cap, up: V(.7f, -.71f, -.02f)).Pair()); // mirecap.py:7 toadstool
        s.Alone(s.Ball(V(-6.75f, 18.1f, -7.73f), V(.43f, .43f, .43f), venom)); // mirecap.py:7 toadstool
        s.Alone(s.Loft([V(6.86f, 24.73f, 10.08f), V(6.46f, 24.81f, 10.4f), V(6.06f, 24.89f, 10.72f), V(5.66f, 24.98f, 11.05f), V(5.25f, 25.06f, 11.37f), V(4.85f, 25.14f, 11.69f), V(4.45f, 25.22f, 12.01f)], [0, .49f, .62f, .66f, .62f, .49f, 0], [0, .72f, .92f, .97f, .92f, .72f, 0], toadeye, up: V(.07f, .98f, -.16f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(5.14f, 24.96f, 12.23f), V(6.03f, 24.96f, 11.49f), V(6.91f, 24.96f, 10.76f)], [.09f, .33f, .09f], [.09f, .33f, .09f], toadpit)); // mirecap.py:24 mirecap
        s.Alone(s.Ball(V(6.58f, 23.76f, 1.02f), V(.53f, .53f, .53f), venom)); // mirecap.py:7 toadstool
        s.Alone(s.Ball(V(7.22f, 17.64f, -7.73f), V(.43f, .43f, .43f), venom)); // mirecap.py:7 toadstool
        s.Alone(s.Loft([V(0, 17.32f, -5.52f), V(0, 21.14f, -6.09f), V(0, 24.6f, -6.62f)], [4.23f, 3.04f, 2.76f], null, gills, up: V(0, 0, 1)).Light(.06f)); // mirecap.py:39 mirecap
        s.Alone(s.Loft([V(3.86f, 27.15f, 1.31f), V(4.01f, 27.74f, 1.74f), V(4.11f, 28.14f, 2.03f), V(4.15f, 28.28f, 2.14f)], [2.12f, 2.07f, 1.27f, .05f], null, venom, up: V(.97f, -.24f, -.02f)).Light(.02f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(6.67f, 28.56f, -7.94f), V(7.13f, 29.13f, -8.05f), V(7.44f, 29.52f, -8.12f), V(7.55f, 29.66f, -8.15f)], [1.66f, 1.62f, .99f, .05f], null, venom, up: V(.78f, -.62f, -.02f)).Light(.05f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(3.23f, 24.85f, -15.88f), V(3.54f, 25.32f, -16.35f), V(3.75f, 25.64f, -16.68f), V(3.82f, 25.76f, -16.79f)], [2.02f, 1.98f, 1.21f, .05f], null, venom, up: V(.83f, -.56f, -.02f)).Light(.02f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-4.71f, 27.95f, -12.03f), V(-5.07f, 28.44f, -12.44f), V(-5.32f, 28.78f, -12.73f), V(-5.41f, 28.9f, -12.83f)], [1.84f, 1.8f, 1.1f, .05f], null, venom, up: V(.81f, .58f, -.02f)).Light(-.04f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-8.4f, 26.59f, -1.83f), V(-8.88f, 27.15f, -1.77f), V(-9.21f, 27.53f, -1.72f), V(-9.33f, 27.67f, -1.7f)], [2.21f, 2.16f, 1.32f, .05f], null, venom, up: V(.76f, .65f, -.02f)).Light(-.04f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-.96f, 31.4f, -4.77f), V(-1.04f, 32.02f, -4.37f), V(-1.1f, 32.44f, -4.09f), V(-1.12f, 32.59f, -3.99f)], [1.38f, 1.35f, .83f, .05f], null, venom, up: V(.99f, .15f, -.02f)).Light(-.01f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(9.48f, 23.27f, 1.51f), V(9.98f, 23.65f, 1.89f), V(10.33f, 23.91f, 2.15f), V(10.46f, 24, 2.25f)], [1.56f, 1.53f, .94f, .05f], null, venom, up: V(.61f, -.79f, -.01f)).Light(.04f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(10.18f, 20.59f, -13.29f), V(10.66f, 20.85f, -13.78f), V(11, 21.03f, -14.11f), V(11.12f, 21.1f, -14.24f)], [1.66f, 1.62f, .99f, .05f], null, venom, up: V(.46f, -.89f, -.01f)).Light(.04f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-2.11f, 22.08f, -18.64f), V(-2.28f, 22.38f, -19.29f), V(-2.39f, 22.58f, -19.74f), V(-2.43f, 22.66f, -19.9f)], [1.47f, 1.44f, .88f, .05f], null, venom, up: V(.89f, .46f, -.02f)).Light(-.01f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-12.32f, 21.4f, -7.41f), V(-12.99f, 21.7f, -7.47f), V(-13.44f, 21.92f, -7.5f), V(-13.61f, 21.99f, -7.52f)], [1.75f, 1.71f, 1.05f, .05f], null, venom, up: V(.42f, .91f, -.01f)).Light(-.05f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-7.33f, 24.01f, 3.86f), V(-7.65f, 24.4f, 4.41f), V(-7.86f, 24.66f, 4.78f), V(-7.94f, 24.76f, 4.91f)], [1.38f, 1.35f, .83f, .05f], null, venom, up: V(.76f, .64f, -.02f)).Light(-.03f)); // mirecap.py:48 mirecap
        s.Alone(s.Loft([V(-.96f, 31.55f, -11.1f), V(-1.17f, 31.97f, -11.66f), V(-1.31f, 32.27f, -12.05f), V(-1.36f, 32.37f, -12.19f)], [1.29f, 1.26f, .77f, .05f], null, venom, up: V(.91f, .41f, -.02f)).Light(-.02f)); // mirecap.py:48 mirecap
    }
}
