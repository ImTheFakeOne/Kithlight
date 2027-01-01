using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Glintlet
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(18)] public static void Make(Sculpt s)
    {
        var sunlight = new Coat(Stuff.Ember, 0xFFEDB0, Gloss: 0, Glow: .9f); // 7A2A14 C8561A E67D20 F8A232 FDC252 FFDB7F FFEDB0 FFF9DC FFFFFF
        var sunpit = new Coat(Stuff.Skin, 0x3A181A, 0x260F16, Gloss: 0); // 1A0A12 260F16 3A181A 55261E
        var sunhull = new Coat(Stuff.Skin, 0x975426, 0x643120, Gloss: .25f); // 1E0D16 3A1A1E 4E251F 643120 7D4122 975426 B26A2C C8843C DCA050
        var sunstone = new Coat(Stuff.Stone, 0xDA9845, 0x974F28, Gloss: .4f); // 24101A 472024 6D3424 974F28 BC7130 DA9845 EFBF6E F9E1A5 FFF6D6

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("lo0");
        s.Loft([V(1.14f, 7.58f, 1.03f), V(2.43f, 8.43f, 2.87f), V(3.08f, 9.23f, 3.82f), V(3.52f, 10.03f, 4.49f), V(3.83f, 10.82f, 4.98f), V(4.06f, 11.6f, 5.35f), V(4.21f, 12.38f, 5.62f), V(4.31f, 13.16f, 5.81f), V(4.34f, 13.93f, 5.92f)], [.71f, 1.99f, 2.65f, 3.07f, 3.22f, 3.23f, 2.63f, 1.78f, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunhull, up: V(.59f, .05f, .81f)).Light(.03f); // glintlet.py:21 husk, painted there
        s.Use("lo1");
        s.Loft([V(1.6f, 7.61f, -.39f), V(3.72f, 8.5f, -1.1f), V(4.79f, 9.33f, -1.46f), V(5.53f, 10.14f, -1.71f), V(6.07f, 10.94f, -1.9f), V(6.46f, 11.74f, -2.04f), V(6.73f, 12.52f, -2.15f), V(6.91f, 13.3f, -2.22f), V(7, 14.08f, -2.26f)], [.71f, 1.99f, 2.65f, 3.07f, 3.22f, 3.23f, 2.63f, 1.78f, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunhull, up: V(.95f, .07f, -.31f)).Light(.03f); // glintlet.py:21 husk, painted there
        s.Use("lo2");
        s.Loft([V(.39f, 7.54f, -1.27f), V(.35f, 8.31f, -3.55f), V(.31f, 9.08f, -4.73f), V(.26f, 9.85f, -5.55f), V(.22f, 10.61f, -6.16f), V(.18f, 11.38f, -6.62f), V(.13f, 12.15f, -6.95f), V(.09f, 12.92f, -7.19f), V(.05f, 13.69f, -7.32f)], [.71f, 1.99f, 2.65f, 3.07f, 3.22f, 3.23f, 2.63f, 1.78f, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunhull, up: V(0, .02f, -1)).Light(.03f); // glintlet.py:21 husk, painted there
        s.Use("lo3");
        s.Loft([V(-.81f, 7.47f, -.39f), V(-3.02f, 8.12f, -1.1f), V(-4.18f, 8.82f, -1.46f), V(-5, 9.55f, -1.71f), V(-5.63f, 10.28f, -1.9f), V(-6.11f, 11.03f, -2.04f), V(-6.47f, 11.78f, -2.15f), V(-6.73f, 12.53f, -2.22f), V(-6.91f, 13.29f, -2.26f)], [.71f, 1.99f, 2.65f, 3.07f, 3.22f, 3.23f, 2.63f, 1.78f, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunhull, up: V(-.95f, -.03f, -.31f)).Light(.03f); // glintlet.py:21 husk, painted there
        s.Use("lo4");
        s.Loft([V(-.35f, 7.5f, 1.03f), V(-1.73f, 8.19f, 2.87f), V(-2.47f, 8.92f, 3.82f), V(-2.99f, 9.66f, 4.49f), V(-3.39f, 10.41f, 4.98f), V(-3.71f, 11.16f, 5.35f), V(-3.95f, 11.92f, 5.62f), V(-4.13f, 12.68f, 5.81f), V(-4.25f, 13.44f, 5.92f)], [.71f, 1.99f, 2.65f, 3.07f, 3.22f, 3.23f, 2.63f, 1.78f, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunhull, up: V(-.59f, -.01f, .81f)).Light(.03f); // glintlet.py:21 husk, painted there
        s.Use("chin");
        s.Loft([V(.41f, 7.29f, 1.88f), V(.39f, 7.66f, 3.03f), V(.37f, 8.03f, 3.8f), V(.35f, 8.39f, 4.42f), V(.32f, 8.76f, 4.92f), V(.3f, 9.13f, 5.35f), V(.28f, 9.49f, 5.73f), V(.26f, 9.86f, 6.06f), V(.24f, 10.23f, 6.34f)], [1.13f, 1.82f, 2.28f, 2.62f, 2.76f, 2.8f, 2.33f, 1.6f, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunhull, up: V(0, .02f, 1)).Light(.05f); // glintlet.py:21 husk, painted there
        s.Use("up2");
        s.Loft([V(1.03f, 21.71f, -1.98f), V(2.57f, 20.49f, -4), V(3.44f, 19.24f, -5.1f), V(4.06f, 17.97f, -5.85f), V(4.52f, 16.69f, -6.38f), V(4.85f, 15.41f, -6.73f), V(5.05f, 14.12f, -6.91f), V(5.12f, 12.82f, -6.91f), V(5.02f, 11.51f, -6.67f)], [1.3f, 2.62f, 3.34f, 3.79f, 3.9f, 3.85f, 3.06f, 2, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunstone, up: V(.59f, .05f, -.81f)); // glintlet.py:21 husk, painted there
        s.Use("up3");
        s.Loft([V(-1.84f, 21.55f, -1.98f), V(-3.23f, 20.16f, -4), V(-3.96f, 18.82f, -5.1f), V(-4.43f, 17.49f, -5.85f), V(-4.74f, 16.17f, -6.38f), V(-4.92f, 14.86f, -6.73f), V(-4.98f, 13.55f, -6.91f), V(-4.9f, 12.25f, -6.91f), V(-4.66f, 10.96f, -6.67f)], [1.3f, 2.62f, 3.34f, 3.79f, 3.9f, 3.85f, 3.06f, 2, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunstone, up: V(-.59f, -.01f, -.81f)); // glintlet.py:21 husk, painted there
        s.Use("up1");
        s.Loft([V(1.92f, 21.76f, .76f), V(4.36f, 20.59f, 1.53f), V(5.73f, 19.37f, 1.95f), V(6.69f, 18.12f, 2.24f), V(7.38f, 16.86f, 2.44f), V(7.86f, 15.58f, 2.57f), V(8.15f, 14.29f, 2.64f), V(8.22f, 12.99f, 2.64f), V(8.02f, 11.68f, 2.55f)], [1.3f, 2.62f, 3.34f, 3.79f, 3.9f, 3.85f, 3.06f, 2, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunstone, up: V(.95f, .07f, .31f)); // glintlet.py:21 husk, painted there
        s.Use("up4");
        s.Loft([V(-2.72f, 21.5f, .76f), V(-5.02f, 20.06f, 1.53f), V(-6.24f, 18.69f, 1.95f), V(-7.05f, 17.34f, 2.24f), V(-7.6f, 16.01f, 2.44f), V(-7.93f, 14.69f, 2.57f), V(-8.07f, 13.38f, 2.64f), V(-8, 12.08f, 2.64f), V(-7.65f, 10.79f, 2.55f)], [1.3f, 2.62f, 3.34f, 3.79f, 3.9f, 3.85f, 3.06f, 2, .25f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunstone, up: V(-.95f, -.03f, .31f)); // glintlet.py:21 husk, painted there
        s.Use("hood");
        s.Loft([V(-.41f, 21.77f, 2.49f), V(-.37f, 21.09f, 4.06f), V(-.33f, 20.42f, 5.12f), V(-.3f, 19.74f, 5.99f), V(-.26f, 19.07f, 6.75f), V(-.22f, 18.4f, 7.46f), V(-.18f, 17.72f, 8.13f), V(-.14f, 17.05f, 8.79f), V(-.11f, 16.37f, 9.44f)], [1.74f, 2.84f, 3.59f, 4.15f, 4.41f, 4.55f, 3.85f, 2.72f, .33f], [.55f, .61f, .68f, .74f, .8f, .67f, .54f, .41f, .28f], sunstone, up: V(0, .02f, 1)).Light(.03f); // glintlet.py:21 husk, painted there
        s.Use("eye-1.07.00");
        s.Loft([V(-.68f, 14.38f, 7.57f), V(-1.27f, 14.23f, 7.37f), V(-1.87f, 14.09f, 7.16f), V(-2.46f, 13.95f, 6.96f), V(-3.06f, 13.81f, 6.76f), V(-3.65f, 13.67f, 6.56f), V(-4.25f, 13.53f, 6.36f)], [0, .6f, .76f, .81f, .76f, .6f, 0], [0, 1.24f, 1.57f, 1.66f, 1.57f, 1.24f, 0], sunpit, up: V(-.19f, .97f, -.12f)); // anatomy.py:12 lambda
        s.Use("eye1.07.00");
        s.Loft([V(4.33f, 13.81f, 6.38f), V(3.73f, 13.95f, 6.57f), V(3.14f, 14.09f, 6.76f), V(2.54f, 14.23f, 6.95f), V(1.94f, 14.37f, 7.15f), V(1.34f, 14.51f, 7.34f), V(.74f, 14.65f, 7.53f)], [0, .6f, .76f, .81f, .76f, .6f, 0], [0, 1.24f, 1.57f, 1.66f, 1.57f, 1.24f, 0], sunpit, up: V(.18f, .97f, -.16f)); // anatomy.py:12 lambda
        s.Use("fl0");
        s.Loft([V(-.34f, 20.53f, 1.6f), V(-.5f, 23.27f, 1), V(-.59f, 25.01f, -.44f), V(-.63f, 25.66f, -2)], [1.08f, 1.35f, .74f, .08f], [1.76f, 1.62f, .81f, .08f], sunlight, up: V(0, 0, 1)); // glintlet.py:32 glintlet, painted there
        s.Use("fl1");
        s.Loft([V(-.35f, 20.67f, -.4f), V(-.72f, 24.41f, -1), V(-1.1f, 27.02f, -2.44f), V(-1, 28.01f, -4)], [1.24f, 1.55f, .85f, .08f], [2.02f, 1.86f, .93f, .08f], sunlight, up: V(0, 0, 1)); // glintlet.py:32 glintlet, painted there
        s.Use("fl2");
        s.Loft([V(-.33f, 20.32f, -2.4f), V(-.68f, 23.05f, -3), V(-1.07f, 24.75f, -4.44f), V(-.91f, 25.41f, -6)], [1.08f, 1.35f, .74f, .08f], [1.76f, 1.62f, .81f, .08f], sunlight, up: V(0, 0, 1)); // glintlet.py:32 glintlet, painted there
        s.Use("fl3");
        s.Loft([V(-.29f, 19.64f, -4), V(-.49f, 21.73f, -4.6f), V(-.69f, 22.88f, -6.04f), V(-.63f, 23.32f, -7.6f)], [.84f, 1.05f, .58f, .08f], [1.37f, 1.26f, .63f, .08f], sunlight, up: V(0, 0, 1)); // glintlet.py:32 glintlet, painted there
        s.Use("ring");
        s.Loft([V(0, 11.27f, 11.08f), V(1.46f, 11.7f, 11.11f), V(2.89f, 12.17f, 10.95f), V(4.27f, 12.69f, 10.6f), V(5.58f, 13.24f, 10.07f), V(6.79f, 13.82f, 9.36f), V(7.89f, 14.41f, 8.5f), V(8.85f, 15.01f, 7.49f), V(9.66f, 15.61f, 6.35f), V(10.31f, 16.18f, 5.11f), V(10.78f, 16.73f, 3.77f), V(11.06f, 17.25f, 2.37f), V(11.16f, 17.72f, .94f), V(11.06f, 18.15f, -.52f), V(10.78f, 18.51f, -1.96f), V(10.31f, 18.81f, -3.38f), V(9.66f, 19.03f, -4.73f), V(8.85f, 19.19f, -6), V(7.89f, 19.26f, -7.17f), V(6.79f, 19.26f, -8.22f), V(5.58f, 19.18f, -9.13f), V(4.27f, 19.02f, -9.88f), V(2.89f, 18.79f, -10.46f), V(1.46f, 18.49f, -10.86f), V(0, 18.13f, -11.08f), V(-1.46f, 17.7f, -11.11f), V(-2.89f, 17.23f, -10.95f), V(-4.27f, 16.71f, -10.6f), V(-5.58f, 16.16f, -10.07f), V(-6.79f, 15.58f, -9.36f), V(-7.89f, 14.99f, -8.5f), V(-8.85f, 14.39f, -7.49f), V(-9.66f, 13.79f, -6.35f), V(-10.31f, 13.22f, -5.11f), V(-10.78f, 12.67f, -3.77f), V(-11.06f, 12.15f, -2.37f), V(-11.16f, 11.68f, -.94f), V(-11.06f, 11.25f, .52f), V(-10.78f, 10.89f, 1.96f), V(-10.31f, 10.59f, 3.38f), V(-9.66f, 10.37f, 4.73f), V(-8.85f, 10.21f, 6), V(-7.89f, 10.14f, 7.17f), V(-6.79f, 10.14f, 8.22f), V(-5.58f, 10.22f, 9.13f), V(-4.27f, 10.38f, 9.88f), V(-2.89f, 10.61f, 10.46f), V(-1.46f, 10.91f, 10.86f), V(0, 11.27f, 11.08f)], [.46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f], [.46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f, .46f], sunstone).Light(-.02f); // glintlet.py:40 glintlet
        s.Use("rest");
        s.Alone(s.Ball(V(0, 14.5f, -.2f), V(6.38f, 6.38f, 6.38f), sunlight).Light(-.13f)); // glintlet.py:14 glintlet
        s.Alone(s.Ball(V(.03f, 14, 3.1f), V(5.3f, 3.3f, 4.2f), sunpit)); // glintlet.py:14 glintlet
        s.Alone(s.Loft([V(-1.34f, 13.99f, 7.96f), V(-1.76f, 13.89f, 7.82f), V(-2.18f, 13.79f, 7.68f), V(-2.6f, 13.7f, 7.54f), V(-3.02f, 13.6f, 7.4f), V(-3.43f, 13.5f, 7.25f), V(-3.85f, 13.4f, 7.11f)], [0, .43f, .54f, .57f, .54f, .43f, 0], [0, .75f, .95f, 1.01f, .95f, .75f, 0], sunlight, up: V(-.19f, .97f, -.12f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.93f, 13.7f, 7.13f), V(3.51f, 13.8f, 7.27f), V(3.09f, 13.89f, 7.4f), V(2.67f, 13.99f, 7.54f), V(2.25f, 14.09f, 7.67f), V(1.83f, 14.19f, 7.81f), V(1.41f, 14.29f, 7.94f)], [0, .43f, .54f, .57f, .54f, .43f, 0], [0, .75f, .95f, 1.01f, .95f, .75f, 0], sunlight, up: V(.18f, .97f, -.16f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(1.14f, 8.02f, 2.48f), V(1.1f, 3.81f, 3.71f), V(3.1f, .56f, 3.27f), V(.54f, .35f, 2.24f)], [.5f, .4f, .34f, .06f], null, sunlight)); // glintlet.py:36 glintlet, painted there
        s.Alone(s.Loft([V(2.96f, 8.12f, .04f), V(5.1f, 5.28f, -.24f), V(4.45f, 2.87f, -.78f), V(5.12f, .83f, -1.15f)], [.5f, .4f, .34f, .06f], null, sunlight)); // glintlet.py:36 glintlet, painted there
        s.Alone(s.Loft([V(1.21f, 8.02f, -2.46f), V(2.87f, 4.35f, -4.28f), V(.82f, 1.22f, -4.91f), V(3.94f, .35f, -4.61f)], [.5f, .4f, .34f, .06f], null, sunlight)); // glintlet.py:36 glintlet, painted there
        s.Alone(s.Loft([V(-1.71f, 7.86f, -1.56f), V(-2.71f, 5.16f, -2.82f), V(-2.99f, 3.03f, -3.42f), V(-1.87f, 1.24f, -3.36f)], [.5f, .4f, .34f, .06f], null, sunlight)); // glintlet.py:36 glintlet, painted there
        s.Alone(s.Loft([V(-1.75f, 7.85f, 1.5f), V(-3.73f, 4.3f, 2.12f), V(-1.57f, 1.66f, 1.64f), V(-3.82f, .35f, .87f)], [.5f, .4f, .34f, .06f], null, sunlight)); // glintlet.py:36 glintlet, painted there
        s.Alone(s.Ball(V(5.35f, 13.14f, 10.17f), V(1.15f, 1.1f, 1.15f), sunlight).Light(-.25f)); // glintlet.py:42 glintlet
        s.Alone(s.Ball(V(9.79f, 19, -4.49f), V(1.15f, 1.1f, 1.15f), sunlight).Light(-.25f)); // glintlet.py:42 glintlet
        s.Alone(s.Ball(V(-5.35f, 16.26f, -10.17f), V(1.15f, 1.1f, 1.15f), sunlight).Light(-.25f)); // glintlet.py:42 glintlet
        s.Alone(s.Ball(V(-9.79f, 10.4f, 4.49f), V(1.15f, 1.1f, 1.15f), sunlight).Light(-.25f)); // glintlet.py:42 glintlet
    }
}
