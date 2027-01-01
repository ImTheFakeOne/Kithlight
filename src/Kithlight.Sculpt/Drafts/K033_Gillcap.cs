using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Gillcap
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(33)] public static void Make(Sculpt s)
    {
        var toad = new Coat(Stuff.Skin, 0x87876F, 0x525451, Gloss: .12f); // 14141D 2A2933 3D3D43 525451 6B6D5F 87876F A4A180 C0BC97 DCD8B2
        var toadbelly = new Coat(Stuff.WetSkin, 0xB9AF95, 0x81776D, Gloss: 0); // 1F1A24 4B4248 655C5A 81776D 9E9481 B9AF95 D1C8AB E3DCBF F2ECD4
        var toadpit = new Coat(Stuff.Skin, 0x1B1620, 0x100D16, Gloss: 0); // 0A0810 100D16 1B1620 2C2430
        var toadeye = new Coat(Stuff.Ember, 0xE0ED70, Gloss: 0, Glow: .9f); // 1C2A0C 7EA022 B7CD3A E0ED70 F8FFB0
        var venom = new Coat(Stuff.Skin, 0xB1D44E, 0x6E9B2C, Gloss: .3f); // 16260F 35591B 507A23 6E9B2C 8FBA36 B1D44E D1E86F E7F497 F8FCC0
        var gills = new Coat(Stuff.Fungus, 0xA99089, 0x745C65, Gloss: 0); // 1C1420 41313F 5A4552 745C65 8F7577 A99089 C2AC9A D7C4AB E8DABE
        var cap = new Coat(Stuff.Fungus, 0x875185, 0x552E5D, Gloss: .26f); // 150C1E 2B1836 3F2249 552E5D 6D3D72 875185 A36B99 C08CAF DCB2C6

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 4.8f, -8.6f), V(0, 5.9f, -6), V(0, 6.6f, -1.6f), V(0, 6.6f, 2.6f), V(0, 6.5f, 6)], [2, 5.6f, 7.2f, 6.6f, 5.4f], [1.8f, 4.4f, 5.3f, 4.9f, 4], toad, sq: 2.2f); // gillcap.py:16 gillcap, painted there
        s.Loft([V(0, 7.24f, 4.68f), V(0, 7.95f, 7.22f), V(0, 8.04f, 9.62f), V(0, 7.67f, 11.58f), V(0, 7.37f, 12.42f)], [5.4f, 6.1f, 5.4f, 3.4f, 1.2f], [3.8f, 3.8f, 3.1f, 2.2f, 1], toad, sq: 2.3f); // gillcap.py:20 gillcap, painted there
        s.Use("throat");
        s.Ball(V(0, 5.23f, 8.85f), V(4.2f, 2.1f, 2.9f), toadbelly).Light(-.02f); // gillcap.py:22 gillcap
        s.Use("orb-1");
        s.Ball(V(3.7f, 10.69f, 8.2f), V(1.9f, 1.9f, 1.9f), toad).Light(.05f).Pair(); // gillcap.py:25 gillcap
        s.Loft([V(2.4f, 11.99f, 9.75f), V(4.2f, 12.46f, 9.09f), V(5.6f, 11.55f, 7.79f)], [.45f, .65f, .35f], [.4f, .5f, .3f], toad).Light(.12f).Pair(); // gillcap.py:27 gillcap
        s.Use("eye-1.09.42");
        s.Loft([V(-3.09f, 11.27f, 10.67f), V(-3.53f, 11.27f, 10.24f), V(-3.98f, 11.27f, 9.81f), V(-4.42f, 11.27f, 9.39f), V(-4.86f, 11.27f, 8.96f), V(-5.31f, 11.27f, 8.54f), V(-5.75f, 11.27f, 8.11f)], [0, .58f, .73f, .78f, .73f, .58f, 0], [0, 1.18f, 1.5f, 1.59f, 1.5f, 1.18f, 0], toadpit, up: V(.11f, .99f, -.11f)); // anatomy.py:12 lambda
        s.Use("th-1");
        s.Loft([V(4.4f, 5.3f, -6.2f), V(7.1f, 7, -3.7f), V(8.6f, 7.5f, -1.2f)], [2, 2.9f, 1.7f], [2.2f, 3.2f, 1.9f], toad, up: V(0, 0, 1)).Light(.03f).Pair(); // gillcap.py:32 gillcap
        s.Use("sh-1");
        s.Loft([V(8.6f, 7.5f, -1.2f), V(8.6f, 3.75f, -4.4f), V(7.2f, .9f, -6)], [1.55f, 1.35f, .9f], null, toad, up: V(0, 0, 1)).Light(-.03f).Pair(); // gillcap.py:32 gillcap
        s.Use("ft-1");
        s.Loft([V(7.2f, .7f, -5.6f), V(6.14f, 1.05f, -3.32f), V(5.27f, .35f, -1.48f)], [.75f, .5f, .42f], [.6f, .42f, .34f], toad).Light(.02f).Pair(); // gillcap.py:33 gillcap, painted there
        s.Loft([V(7.2f, .7f, -5.6f), V(7.02f, 1.05f, -3.01f), V(6.86f, .35f, -.92f)], [.75f, .5f, .42f], [.6f, .42f, .34f], toad).Light(.02f).Pair(); // gillcap.py:33 gillcap, painted there
        s.Loft([V(7.2f, .7f, -5.6f), V(7.93f, 1.05f, -3.15f), V(8.52f, .35f, -1.16f)], [.75f, .5f, .42f], [.6f, .42f, .34f], toad).Light(.02f).Pair(); // gillcap.py:33 gillcap, painted there
        s.Loft([V(7.2f, .7f, -5.6f), V(8.71f, 1.05f, -3.71f), V(9.94f, .35f, -2.18f)], [.75f, .5f, .42f], [.6f, .42f, .34f], toad).Light(.02f).Pair(); // gillcap.py:33 gillcap, painted there
        s.Use("arm-1");
        s.Loft([V(-5, 5.1f, 4.2f), V(-7.2f, 3.56f, 4.05f), V(-5.6f, .8f, 5.9f)], [1.8f, 1.45f, 1.05f], null, toad, up: V(0, 0, 1)).Light(.03f); // gillcap.py:35 gillcap
        s.Use("hd-1");
        s.Loft([V(-5.6f, .6f, 6.1f), V(-4.24f, .9f, 6.74f), V(-3.25f, .35f, 7.21f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Loft([V(-5.6f, .6f, 6.1f), V(-4.78f, .9f, 7.35f), V(-4.18f, .35f, 8.27f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Loft([V(-5.6f, .6f, 6.1f), V(-5.56f, .9f, 7.6f), V(-5.52f, .35f, 8.7f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Loft([V(-5.6f, .6f, 6.1f), V(-6.35f, .9f, 7.4f), V(-6.89f, .35f, 8.36f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Use("orb1");
        s.Use("eye1.09.42");
        s.Loft([V(5.75f, 11.27f, 8.11f), V(5.31f, 11.27f, 8.54f), V(4.86f, 11.27f, 8.96f), V(4.42f, 11.27f, 9.39f), V(3.98f, 11.27f, 9.81f), V(3.53f, 11.27f, 10.24f), V(3.09f, 11.27f, 10.67f)], [0, .58f, .73f, .78f, .73f, .58f, 0], [0, 1.18f, 1.5f, 1.59f, 1.5f, 1.18f, 0], toadpit, up: V(-.11f, .99f, -.11f)); // anatomy.py:12 lambda
        s.Use("th1");
        s.Use("sh1");
        s.Use("ft1");
        s.Use("arm1");
        s.Loft([V(5, 5.1f, 4.2f), V(7.2f, 3.57f, 4.35f), V(5.6f, .8f, 6.5f)], [1.8f, 1.45f, 1.05f], null, toad, up: V(0, 0, 1)).Light(.03f); // gillcap.py:35 gillcap
        s.Use("hd1");
        s.Loft([V(5.6f, .6f, 6.7f), V(4.24f, .9f, 7.34f), V(3.25f, .35f, 7.81f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Loft([V(5.6f, .6f, 6.7f), V(4.78f, .9f, 7.95f), V(4.18f, .35f, 8.87f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Loft([V(5.6f, .6f, 6.7f), V(5.56f, .9f, 8.2f), V(5.52f, .35f, 9.3f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Loft([V(5.6f, .6f, 6.7f), V(6.35f, .9f, 8), V(6.89f, .35f, 8.96f)], [.7f, .48f, .42f], [.55f, .4f, .32f], toad).Light(.03f); // gillcap.py:36 gillcap, painted there
        s.Use("cap");
        s.Loft([V(0, 14.04f, -3.12f), V(0, 13.94f, -3.1f), V(0, 13.35f, -3.03f), V(0, 13.54f, -3.05f), V(0, 14.64f, -3.19f), V(0, 16.62f, -3.45f), V(0, 18.5f, -3.7f), V(0, 19.59f, -3.84f), V(0, 19.89f, -3.88f)], [2.4f, 6, 9.4f, 10.4f, 10.3f, 9, 6.2f, 3, .05f], null, cap, up: V(0, 0, 1)); // gillcap.py:44 gillcap, painted there
        s.Use("rest");
        s.Alone(s.Loft([V(-3.89f, 11.07f, 10.71f), V(-4.2f, 11.07f, 10.41f), V(-4.51f, 11.07f, 10.11f), V(-4.82f, 11.07f, 9.81f), V(-5.14f, 11.07f, 9.51f), V(-5.45f, 11.07f, 9.21f), V(-5.76f, 11.07f, 8.91f)], [0, .41f, .51f, .55f, .51f, .41f, 0], [0, .72f, .91f, .96f, .91f, .72f, 0], toadeye, up: V(.11f, .99f, -.11f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(-5.75f, 11.14f, 9.54f), V(-5.13f, 11.14f, 10.13f), V(-4.52f, 11.14f, 10.72f)], [.1f, .36f, .1f], [.1f, .34f, .1f], toadpit)); // gillcap.py:26 gillcap
        s.Alone(s.Ball(V(1, 9.01f, 11.82f), V(.32f, .28f, .3f), toadpit).Pair()); // gillcap.py:28 gillcap
        s.Alone(s.Ball(V(4.9f, 9.2f, 5.05f), V(1.3f, 1.5f, 2.7f), venom).Light(-.24f).Pair()); // gillcap.py:28 gillcap
        s.Alone(s.Ball(V(6.4f, 7.9f, -1.4f), V(.76f, .95f, .95f), venom).Light(-.2f).Pair()); // gillcap.py:29 gillcap
        s.Alone(s.Ball(V(6, 6.7f, 1.6f), V(.6f, .75f, .75f), venom).Light(-.2f).Pair()); // gillcap.py:29 gillcap
        s.Alone(s.Ball(V(5.6f, 8.3f, -4.4f), V(.64f, .8f, .8f), venom).Light(-.2f).Pair()); // gillcap.py:29 gillcap
        s.Alone(s.Loft([V(5.76f, 11.07f, 8.91f), V(5.45f, 11.07f, 9.21f), V(5.14f, 11.07f, 9.51f), V(4.82f, 11.07f, 9.81f), V(4.51f, 11.07f, 10.11f), V(4.2f, 11.07f, 10.41f), V(3.89f, 11.07f, 10.71f)], [0, .41f, .51f, .55f, .51f, .41f, 0], [0, .72f, .91f, .96f, .91f, .72f, 0], toadeye, up: V(-.11f, .99f, -.11f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(4.52f, 11.14f, 10.72f), V(5.13f, 11.14f, 10.13f), V(5.75f, 11.14f, 9.54f)], [.1f, .36f, .1f], [.1f, .34f, .1f], toadpit)); // gillcap.py:26 gillcap
        s.Alone(s.Loft([V(0, 8.51f, -2.19f), V(0, 11.28f, -2.65f), V(0, 14.24f, -3.14f)], [3.9f, 2.8f, 2.6f], null, gills, up: V(0, 0, 1)).Light(.12f)); // gillcap.py:39 gillcap
        s.Alone(s.Loft([V(2.47f, 18.97f, .3f), V(2.67f, 19.59f, .55f), V(2.79f, 19.96f, .7f), V(2.84f, 20.11f, .76f)], [2, 1.96f, 1.24f, .05f], null, venom, up: V(.95f, -.3f, -.02f)).Light(.05f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(7.15f, 16.99f, -4.81f), V(7.69f, 17.42f, -4.96f), V(8.01f, 17.67f, -5.05f), V(8.13f, 17.77f, -5.09f)], [1.6f, 1.57f, .99f, .05f], null, venom, up: V(.62f, -.79f, -.01f)).Light(.07f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(1.18f, 17.76f, -8.43f), V(1.27f, 18.28f, -8.89f), V(1.33f, 18.59f, -9.17f), V(1.35f, 18.71f, -9.27f)], [1.8f, 1.76f, 1.12f, .05f], null, venom, up: V(.98f, -.2f, -.02f)).Light(.03f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(-6.05f, 16.01f, -8.64f), V(-6.48f, 16.36f, -9.07f), V(-6.74f, 16.57f, -9.32f), V(-6.84f, 16.65f, -9.42f)], [1.5f, 1.47f, .93f, .05f], null, venom, up: V(.63f, .78f, -.01f)).Light(-.02f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(-4.71f, 18.58f, -1.19f), V(-5.09f, 19.15f, -1.06f), V(-5.32f, 19.49f, -.99f), V(-5.41f, 19.62f, -.96f)], [1.9f, 1.86f, 1.18f, .05f], null, venom, up: V(.83f, .56f, -.02f)).Light(-.02f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(0, 19.4f, -3.02f), V(0, 20.1f, -3.05f), V(0, 20.52f, -3.07f), V(0, 20.68f, -3.08f)], [1.9f, 1.86f, 1.18f, .05f], null, venom, up: V(1, 0, -.02f)).Light(.02f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(7.1f, 16.37f, 2.26f), V(7.58f, 16.76f, 2.59f), V(7.86f, 16.99f, 2.79f), V(7.97f, 17.08f, 2.87f)], [1.25f, 1.23f, .78f, .05f], null, venom, up: V(.63f, -.78f, -.01f)).Light(.06f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(6.53f, 14.64f, -9.7f), V(6.97f, 14.92f, -10.17f), V(7.23f, 15.08f, -10.46f), V(7.33f, 15.14f, -10.56f)], [1.2f, 1.18f, .74f, .05f], null, venom, up: V(.52f, -.85f, -.01f)).Light(.06f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(-2.84f, 14.08f, -12.11f), V(-3.03f, 14.32f, -12.74f), V(-3.14f, 14.47f, -13.12f), V(-3.18f, 14.53f, -13.26f)], [1.25f, 1.23f, .78f, .05f], null, venom, up: V(.81f, .59f, -.02f)).Light(0)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(-9.28f, 15.24f, -3.86f), V(-9.9f, 15.56f, -3.94f), V(-10.27f, 15.75f, -3.99f), V(-10.41f, 15.82f, -4.01f)], [1.2f, 1.18f, .74f, .05f], null, venom, up: V(.46f, .89f, -.01f)).Light(-.03f)); // gillcap.py:46 gillcap
        s.Alone(s.Loft([V(-4.42f, 17.11f, 4.04f), V(-4.73f, 17.53f, 4.51f), V(-4.91f, 17.78f, 4.79f), V(-4.98f, 17.88f, 4.89f)], [1.4f, 1.37f, .87f, .05f], null, venom, up: V(.8f, .6f, -.02f)).Light(-.01f)); // gillcap.py:46 gillcap
    }
}
