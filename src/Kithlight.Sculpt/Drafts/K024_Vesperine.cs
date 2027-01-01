using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Vesperine
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(24)] public static void Make(Sculpt s)
    {
        var dawn = new Coat(Stuff.Skin, 0xE4CB9A, 0xAB865B, Gloss: .1f); // 2C1A18 5E4030 856243 AB865B CCAB78 E4CB9A F3E2B8 FBF1D2 FFFBEA
        var vespit = new Coat(Stuff.Skin, 0x151122, 0x0B0914, Gloss: 0); // 07060E 0B0914 151122 231D34
        var sunfire = new Coat(Stuff.Ember, 0xFFEDA6, Gloss: 0, Glow: .9f); // 7A2A14 D8701C ED982B FBBB48 FFD870 FFEDA6 FFFBE0
        var eveningdark = new Coat(Stuff.Skin, 0x2E2954, 0x1B1837, Gloss: .45f); // 070612 0E0C20 14112B 1B1837 231F44 2E2954 3C3667 4E487C 645C94
        var evening = new Coat(Stuff.Skin, 0x4F4681, 0x2C2656, Gloss: .16f); // 0A0818 15122E 1F1B42 2C2656 3B336A 4F4681 6A5E9A 897DB4 ACA0CC
        var moonfire = new Coat(Stuff.Ember, 0xF3F8FF, Gloss: 0, Glow: .9f); // 2A2C58 7C86C4 A3AFDE C7D2F1 E1EAFD F3F8FF FFFFFF
        var dawngold = new Coat(Stuff.Metal, 0xE8B349, 0xB47426, Gloss: .42f); // 2C1414 6C3A1C 915620 B47426 D29432 E8B349 F6CE69 FCE391 FFF4BC

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 29.79f, -11.52f), V(0, 30.87f, -9), V(0, 29.61f, -2.7f), V(0, 29.88f, 3.24f), V(0, 31.05f, 8.46f)], [1.8f, 4.68f, 4.05f, 5.31f, 3.42f], [2.16f, 5.4f, 4.41f, 6.66f, 4.86f], dawn); // vesperine.py:57 vesperine, painted there
        s.Loft([V(0, 31.05f, 5.76f), V(0, 37.89f, 10.8f), V(0, 44.1f, 11.7f), V(0, 49.81f, 11.56f)], [3.96f, 3.06f, 2.43f, 2.25f], [6.48f, 4.14f, 3.06f, 2.7f], dawn, up: V(0, .7f, -.7f)); // vesperine.py:59 vesperine, painted there
        s.Use("head");
        s.Loft([V(0, 50.5f, 10.37f), V(0, 51.09f, 12.55f), V(0, 50.8f, 15.32f), V(0, 49.51f, 18.68f), V(0, 48.42f, 21.46f), V(0, 48.12f, 22.45f)], [1.89f, 2.7f, 2.34f, 1.62f, 1.26f, .72f], [1.89f, 2.61f, 2.34f, 1.71f, 1.26f, .72f], dawn); // vesperine.py:60 vesperine, painted there
        s.Use("eye-1.017.68");
        s.Loft([V(-1.44f, 51.91f, 17.01f), V(-1.71f, 51.78f, 16.62f), V(-1.98f, 51.64f, 16.24f), V(-2.24f, 51.51f, 15.85f), V(-2.51f, 51.37f, 15.46f), V(-2.78f, 51.24f, 15.07f), V(-3.04f, 51.1f, 14.68f)], [0, .46f, .58f, .62f, .58f, .46f, 0], [0, .94f, 1.19f, 1.26f, 1.19f, .94f, 0], vespit, up: V(-.07f, .96f, -.28f)); // anatomy.py:12 lambda
        s.Use("man-10");
        s.Loft([V(-3.24f, 31.95f, 8.1f), V(-4.05f, 29.25f, 9.02f), V(-4.32f, 25.83f, 9.18f)], [1.22f, 1.53f, .11f], [.69f, .69f, .09f], eveningdark, up: V(-.59f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(-2.74f, 36.81f, 10.12f), V(-3.43f, 34.5f, 11.03f), V(-3.57f, 31.55f, 11.2f)], [1.08f, 1.35f, .11f], [.61f, .61f, .09f], eveningdark, up: V(-.59f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(-2.23f, 41.67f, 12.13f), V(-3.13f, 39.75f, 13.05f), V(-3.52f, 37.28f, 13.21f)], [.94f, 1.17f, .11f], [.53f, .53f, .09f], eveningdark, up: V(-.59f, .12f, .8f)); // anatomy.py:8 lock
        s.Use("man-11");
        s.Loft([V(-2.99f, 34.38f, 9.11f), V(-3.69f, 31.87f, 10.02f), V(-3.84f, 28.69f, 10.19f)], [1.15f, 1.44f, .11f], [.65f, .65f, .09f], evening, up: V(-.59f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(-2.48f, 39.24f, 11.12f), V(-3.28f, 37.12f, 12.04f), V(-3.53f, 34.42f, 12.2f)], [1.01f, 1.26f, .11f], [.57f, .57f, .09f], evening, up: V(-.59f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(-1.98f, 44.1f, 13.14f), V(-2.9f, 42.37f, 14.06f), V(-3.32f, 40.14f, 14.22f)], [.86f, 1.08f, .11f], [.49f, .49f, .09f], evening, up: V(-.59f, .12f, .8f)); // anatomy.py:8 lock
        s.Use("arm-1");
        s.Loft([V(-4.14f, 35.01f, 2.7f), V(-7.17f, 35.57f, -3.84f), V(-7.92f, 30.72f, -5.51f), V(-5.9f, 22.36f, -12.72f)], [2.16f, 1.98f, 1.44f, .45f], [1.8f, 1.53f, 1.08f, .36f], evening, up: V(0, 1, .1f)); // vesperine.py:20 wing
        s.Use("q0-10");
        s.Loft([V(-4.8f, 35.41f, 1.61f), V(-4.82f, 32.19f, -3.17f), V(-4.18f, 28.05f, -9.01f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0-11");
        s.Loft([V(-5.48f, 35.7f, .15f), V(-5.51f, 32.27f, -4.92f), V(-4.88f, 27.88f, -11.11f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0-12");
        s.Loft([V(-6.14f, 35.94f, -1.28f), V(-6.18f, 32.31f, -6.63f), V(-5.56f, 27.67f, -13.17f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0-13");
        s.Loft([V(-6.72f, 36.01f, -2.55f), V(-6.78f, 32.17f, -8.18f), V(-6.17f, 27.28f, -15.07f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0-14");
        s.Loft([V(-7.36f, 35.53f, -3.88f), V(-7.43f, 31.48f, -9.8f), V(-6.85f, 26.34f, -17.04f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0-15");
        s.Loft([V(-7.66f, 34.83f, -4.23f), V(-7.75f, 30.58f, -10.43f), V(-7.19f, 25.18f, -18.01f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0-16");
        s.Loft([V(-7.87f, 33.91f, -4.34f), V(-7.98f, 29.45f, -10.82f), V(-7.44f, 23.79f, -18.74f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0-17");
        s.Loft([V(-7.98f, 32.81f, -4.46f), V(-8.12f, 28.15f, -11.2f), V(-7.63f, 22.25f, -19.44f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0-18");
        s.Loft([V(-7.93f, 30.92f, -5.22f), V(-8.11f, 26.06f, -12.22f), V(-7.66f, 19.91f, -20.77f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0-19");
        s.Loft([V(-7.7f, 29.48f, -6.31f), V(-7.92f, 24.41f, -13.56f), V(-7.52f, 18.01f, -22.43f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0-110");
        s.Loft([V(-7.32f, 27.83f, -7.71f), V(-7.58f, 22.56f, -15.22f), V(-7.24f, 15.91f, -24.39f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0-111");
        s.Loft([V(-6.84f, 26.08f, -9.28f), V(-7.16f, 21.17f, -16.24f), V(-6.87f, 14.98f, -24.74f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0-112");
        s.Loft([V(-6.12f, 23.42f, -11.69f), V(-6.46f, 19.03f, -17.89f), V(-6.22f, 13.47f, -25.47f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], eveningdark, up: V(-.95f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q1-10");
        s.Loft([V(-5.25f, 35.55f, 1.61f), V(-5.32f, 33.6f, -1.31f), V(-4.74f, 31.01f, -4.88f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q1-11");
        s.Loft([V(-5.93f, 35.84f, .15f), V(-6, 33.74f, -2.98f), V(-5.43f, 30.97f, -6.8f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q1-12");
        s.Loft([V(-6.89f, 36.14f, -1.94f), V(-6.98f, 33.9f, -5.27f), V(-6.41f, 30.95f, -9.34f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q1-13");
        s.Loft([V(-7.63f, 35.91f, -3.54f), V(-7.73f, 33.52f, -7.08f), V(-7.17f, 30.39f, -11.4f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q1-14");
        s.Loft([V(-7.97f, 35.35f, -4.1f), V(-8.08f, 32.8f, -7.84f), V(-7.54f, 29.49f, -12.41f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q1-15");
        s.Loft([V(-8.32f, 34.04f, -4.34f), V(-8.44f, 31.35f, -8.28f), V(-7.93f, 27.85f, -13.1f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q1-16");
        s.Loft([V(-8.44f, 32.34f, -4.61f), V(-8.59f, 29.5f, -8.74f), V(-8.1f, 25.83f, -13.78f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q1-17");
        s.Loft([V(-8.38f, 31.06f, -5.22f), V(-8.56f, 28.07f, -9.53f), V(-8.1f, 24.22f, -14.81f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q1-18");
        s.Loft([V(-7.97f, 28.81f, -6.98f), V(-8.18f, 25.68f, -11.47f), V(-7.77f, 21.64f, -16.97f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q1-19");
        s.Loft([V(-7.29f, 26.21f, -9.28f), V(-7.54f, 23.19f, -13.6f), V(-7.16f, 19.29f, -18.87f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q1-110");
        s.Loft([V(-6.57f, 23.55f, -11.69f), V(-6.83f, 20.9f, -15.46f), V(-6.49f, 17.46f, -20.07f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], evening, up: V(-.95f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("tr-1");
        s.Loft([V(-2.88f, 35.99f, 6.3f), V(-2.88f, 29.79f, 6.48f), V(-3.05f, 15.42f, 1.83f)], [1.6f, 1.98f, 1.47f], [1.92f, 2.56f, 1.73f], evening, up: V(0, 0, 1)).Light(.02f); // anatomy.py:34 foreleg, painted there
        s.Loft([V(-2.7f, 35.42f, -9.54f), V(-2.7f, 26.97f, -9.54f), V(-3.02f, 15.71f, -2.22f)], [1.68f, 2.24f, 1.43f], [2.48f, 3.23f, 1.86f], evening, up: V(0, 0, 1)).Light(.02f); // anatomy.py:39 hindleg, painted there
        s.Use("fore-1.0");
        s.Loft([V(-3.05f, 17.11f, 1.83f), V(-1.86f, 11.34f, 3.65f), V(-.67f, 7.26f, 4.35f), V(-.67f, 2.26f, 5.76f)], [1.43f, 1.3f, 1.1f, 1.15f], [1.66f, 1.41f, 1.15f, 1.21f], evening, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("hind-1.0");
        s.Loft([V(-3.02f, 17.4f, -2.22f), V(-2.38f, 12.61f, -8.76f), V(-1.85f, 10.07f, -14.12f)], [1.43f, 1.18f, .89f], [1.86f, 1.37f, .99f], evening, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(-1.85f, 10.25f, -14.3f), V(-1.26f, 5.85f, -11.58f), V(-.68f, 2.24f, -7.92f)], [.92f, .87f, 1.09f], [1.06f, .94f, 1.12f], evening, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("eye1.017.68");
        s.Loft([V(3.04f, 51.1f, 14.68f), V(2.78f, 51.24f, 15.07f), V(2.51f, 51.37f, 15.46f), V(2.24f, 51.51f, 15.85f), V(1.98f, 51.64f, 16.24f), V(1.71f, 51.78f, 16.62f), V(1.44f, 51.91f, 17.01f)], [0, .46f, .58f, .62f, .58f, .46f, 0], [0, .94f, 1.19f, 1.26f, 1.19f, .94f, 0], vespit, up: V(.07f, .96f, -.28f)); // anatomy.py:12 lambda
        s.Use("man10");
        s.Loft([V(3.24f, 31.95f, 8.1f), V(4.05f, 29.25f, 9.02f), V(4.32f, 25.83f, 9.18f)], [1.22f, 1.53f, .11f], [.69f, .69f, .09f], dawngold, up: V(.61f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(2.74f, 36.81f, 10.12f), V(3.65f, 34.5f, 11.03f), V(4.06f, 31.55f, 11.2f)], [1.08f, 1.35f, .11f], [.61f, .61f, .09f], dawngold, up: V(.61f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(2.23f, 41.67f, 12.13f), V(2.95f, 39.75f, 13.05f), V(3.11f, 37.28f, 13.21f)], [.94f, 1.17f, .11f], [.53f, .53f, .09f], dawngold, up: V(.61f, .12f, .8f)); // anatomy.py:8 lock
        s.Use("man11");
        s.Loft([V(2.99f, 34.38f, 9.11f), V(3.9f, 31.87f, 10.02f), V(4.3f, 28.69f, 10.19f)], [1.15f, 1.44f, .11f], [.65f, .65f, .09f], dawn, up: V(.61f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(2.48f, 39.24f, 11.12f), V(3.31f, 37.12f, 12.04f), V(3.6f, 34.42f, 12.2f)], [1.01f, 1.26f, .11f], [.57f, .57f, .09f], dawn, up: V(.61f, .12f, .8f)); // anatomy.py:8 lock
        s.Loft([V(1.98f, 44.1f, 13.14f), V(2.67f, 42.37f, 14.06f), V(2.8f, 40.14f, 14.22f)], [.86f, 1.08f, .11f], [.49f, .49f, .09f], dawn, up: V(.61f, .12f, .8f)); // anatomy.py:8 lock
        s.Use("arm1");
        s.Loft([V(4.14f, 35.01f, 2.7f), V(7.17f, 35.57f, -3.84f), V(7.92f, 30.72f, -5.51f), V(5.9f, 22.36f, -12.72f)], [2.16f, 1.98f, 1.44f, .45f], [1.8f, 1.53f, 1.08f, .36f], dawn, up: V(0, 1, .1f)); // vesperine.py:20 wing
        s.Use("q010");
        s.Loft([V(4.8f, 35.41f, 1.61f), V(4.82f, 32.19f, -3.17f), V(4.18f, 28.05f, -9.01f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q011");
        s.Loft([V(5.48f, 35.7f, .15f), V(5.51f, 32.27f, -4.92f), V(4.88f, 27.88f, -11.11f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q012");
        s.Loft([V(6.14f, 35.94f, -1.28f), V(6.18f, 32.31f, -6.63f), V(5.56f, 27.67f, -13.17f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q013");
        s.Loft([V(6.72f, 36.01f, -2.55f), V(6.78f, 32.17f, -8.18f), V(6.17f, 27.28f, -15.07f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q014");
        s.Loft([V(7.36f, 35.53f, -3.88f), V(7.43f, 31.48f, -9.8f), V(6.85f, 26.34f, -17.04f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q015");
        s.Loft([V(7.66f, 34.83f, -4.23f), V(7.75f, 30.58f, -10.43f), V(7.19f, 25.18f, -18.01f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q016");
        s.Loft([V(7.87f, 33.91f, -4.34f), V(7.98f, 29.45f, -10.82f), V(7.44f, 23.79f, -18.74f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q017");
        s.Loft([V(7.98f, 32.81f, -4.46f), V(8.12f, 28.15f, -11.2f), V(7.63f, 22.25f, -19.44f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q018");
        s.Loft([V(7.93f, 30.92f, -5.22f), V(8.11f, 26.06f, -12.22f), V(7.66f, 19.91f, -20.77f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q019");
        s.Loft([V(7.7f, 29.48f, -6.31f), V(7.92f, 24.41f, -13.56f), V(7.52f, 18.01f, -22.43f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0110");
        s.Loft([V(7.32f, 27.83f, -7.71f), V(7.58f, 22.56f, -15.22f), V(7.24f, 15.91f, -24.39f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q0111");
        s.Loft([V(6.84f, 26.08f, -9.28f), V(7.16f, 21.17f, -16.24f), V(6.87f, 14.98f, -24.74f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(.01f); // anatomy.py:8 lock
        s.Use("q0112");
        s.Loft([V(6.12f, 23.42f, -11.69f), V(6.46f, 19.03f, -17.89f), V(6.22f, 13.47f, -25.47f)], [1.41f, 1.76f, .11f], [.32f, .32f, .09f], dawngold, up: V(.97f, .31f, 0)).Light(-.03f); // anatomy.py:8 lock
        s.Use("q110");
        s.Loft([V(5.25f, 35.55f, 1.61f), V(5.32f, 33.6f, -1.31f), V(4.74f, 31.01f, -4.88f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q111");
        s.Loft([V(5.93f, 35.84f, .15f), V(6, 33.74f, -2.98f), V(5.43f, 30.97f, -6.8f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q112");
        s.Loft([V(6.89f, 36.14f, -1.94f), V(6.98f, 33.9f, -5.27f), V(6.41f, 30.95f, -9.34f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q113");
        s.Loft([V(7.63f, 35.91f, -3.54f), V(7.73f, 33.52f, -7.08f), V(7.17f, 30.39f, -11.4f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q114");
        s.Loft([V(7.97f, 35.35f, -4.1f), V(8.08f, 32.8f, -7.84f), V(7.54f, 29.49f, -12.41f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q115");
        s.Loft([V(8.32f, 34.04f, -4.34f), V(8.44f, 31.35f, -8.28f), V(7.93f, 27.85f, -13.1f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q116");
        s.Loft([V(8.44f, 32.34f, -4.61f), V(8.59f, 29.5f, -8.74f), V(8.1f, 25.83f, -13.78f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q117");
        s.Loft([V(8.38f, 31.06f, -5.22f), V(8.56f, 28.07f, -9.53f), V(8.1f, 24.22f, -14.81f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q118");
        s.Loft([V(7.97f, 28.81f, -6.98f), V(8.18f, 25.68f, -11.47f), V(7.77f, 21.64f, -16.97f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("q119");
        s.Loft([V(7.29f, 26.21f, -9.28f), V(7.54f, 23.19f, -13.6f), V(7.16f, 19.29f, -18.87f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(.03f); // anatomy.py:8 lock
        s.Use("q1110");
        s.Loft([V(6.57f, 23.55f, -11.69f), V(6.83f, 20.9f, -15.46f), V(6.49f, 17.46f, -20.07f)], [1.53f, 1.92f, .11f], [.34f, .34f, .09f], dawn, up: V(.97f, .31f, 0)).Light(-.01f); // anatomy.py:8 lock
        s.Use("tr1");
        s.Loft([V(2.88f, 35, 6.3f), V(2.88f, 29.79f, 6.48f), V(3.05f, 17.72f, 5.33f)], [1.6f, 1.98f, 1.47f], [1.92f, 2.56f, 1.73f], dawn, up: V(0, 0, 1)).Light(.02f); // anatomy.py:34 foreleg, painted there
        s.Loft([V(2.7f, 35.42f, -9.54f), V(2.7f, 26.97f, -9.54f), V(3.02f, 15.71f, -2.22f)], [1.68f, 2.24f, 1.43f], [2.48f, 3.23f, 1.86f], dawn, up: V(0, 0, 1)).Light(.02f); // anatomy.py:39 hindleg, painted there
        s.Use("fore1.0");
        s.Loft([V(3.05f, 19.14f, 5.33f), V(1.86f, 14.29f, 6.88f), V(.68f, 10.86f, 7.49f), V(.68f, 6.76f, 10.8f)], [1.43f, 1.3f, 1.1f, 1.15f], [1.66f, 1.41f, 1.15f, 1.21f], dawn, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("hind1.0");
        s.Loft([V(3.02f, 17.4f, -2.22f), V(2.38f, 12.61f, -10.74f), V(1.85f, 10.07f, -17.72f)], [1.43f, 1.18f, .89f], [1.86f, 1.37f, .99f], dawn, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(1.85f, 10.25f, -17.9f), V(1.26f, 5.85f, -15.18f), V(.67f, 2.24f, -11.52f)], [.92f, .87f, 1.09f], [1.06f, .94f, 1.12f], dawn, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("ta-10");
        s.Loft([V(-.22f, 32.13f, -11.34f), V(-.26f, 21.27f, -12.87f), V(-1.71f, 8.55f, -17.55f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], evening, up: V(-.43f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta-11");
        s.Loft([V(-.56f, 32.13f, -11.34f), V(-1.09f, 22.64f, -12.62f), V(-3.15f, 11.61f, -17.01f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], eveningdark, up: V(-.43f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta-12");
        s.Loft([V(-.9f, 32.13f, -11.34f), V(-1.88f, 24.02f, -12.38f), V(-4.48f, 14.67f, -16.47f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], evening, up: V(-.43f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta-13");
        s.Loft([V(-1.24f, 32.13f, -11.34f), V(-2.61f, 25.4f, -12.14f), V(-5.7f, 17.73f, -15.93f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], eveningdark, up: V(-.43f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta10");
        s.Loft([V(.23f, 32.13f, -11.34f), V(-.55f, 21.27f, -12.87f), V(-.09f, 8.55f, -17.55f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], dawn, up: V(.45f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta11");
        s.Loft([V(.56f, 32.13f, -11.34f), V(.08f, 22.64f, -12.62f), V(.9f, 11.61f, -17.01f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], dawngold, up: V(.45f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta12");
        s.Loft([V(.9f, 32.13f, -11.34f), V(.76f, 24.02f, -12.38f), V(2, 14.67f, -16.47f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], dawn, up: V(.45f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("ta13");
        s.Loft([V(1.24f, 32.13f, -11.34f), V(1.49f, 25.4f, -12.14f), V(3.21f, 17.73f, -15.93f)], [1.3f, 1.62f, .11f], [.49f, .49f, .09f], dawngold, up: V(.45f, .2f, -.88f)); // anatomy.py:8 lock
        s.Use("rest");
        s.Alone(s.Loft([V(0, 48.72f, 14.33f), V(0, 47.73f, 17.89f), V(0, 47.23f, 20.86f)], [1.53f, 1.08f, .72f], [1.08f, .81f, .54f], dawn).Light(-.05f)); // vesperine.py:60 vesperine, painted there
        s.Alone(s.Ball(V(0, 48.67f, 22.25f), V(.85f, .67f, .58f), vespit).Light(.2f)); // vesperine.py:60 vesperine
        s.Alone(s.Loft([V(-2.03f, 51.62f, 16.97f), V(-2.21f, 51.52f, 16.69f), V(-2.4f, 51.43f, 16.42f), V(-2.59f, 51.33f, 16.15f), V(-2.78f, 51.24f, 15.87f), V(-2.97f, 51.14f, 15.6f), V(-3.15f, 51.05f, 15.33f)], [0, .32f, .41f, .43f, .41f, .32f, 0], [0, .5f, .64f, .67f, .64f, .5f, 0], sunfire, up: V(-.07f, .96f, -.28f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(-.99f, 52.48f, 16.11f), V(-2.38f, 52.58f, 15.52f), V(-2.97f, 51.69f, 13.73f)], [.36f, .49f, .27f], [.31f, .4f, .27f], eveningdark).Light(.05f)); // vesperine.py:63 vesperine
        s.Alone(s.Loft([V(-2.18f, 52.38f, 11.56f), V(-4.95f, 52.84f, 10.17f), V(-7.92f, 52.44f, 8.59f)], [.72f, 1.35f, .11f], [.45f, .49f, .09f], evening, up: V(0, .5f, .8f))); // vesperine.py:64 vesperine
        s.Alone(s.Loft([V(-1.58f, 53.57f, 11.95f), V(-4.16f, 57.92f, 8.98f), V(-8.51f, 62.87f, 6.8f), V(-10.49f, 69.61f, 7.2f), V(-7.13f, 75.94f, 9.58f), V(-3.37f, 79.11f, 11.56f)], [1.39f, 1.21f, 1.08f, .85f, .49f, .09f], null, eveningdark).Light(.04f)); // vesperine.py:33 antler
        s.Alone(s.Loft([V(-3.37f, 56.74f, 9.77f), V(-4.95f, 59.31f, 13.73f), V(-4.55f, 62.28f, 17.1f)], [.81f, .65f, .09f], null, eveningdark).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(-6.93f, 61.09f, 7.4f), V(-10.69f, 62.08f, 5.02f), V(-14.26f, 65.84f, 3.83f)], [.81f, .65f, .09f], null, eveningdark).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(-9.9f, 65.84f, 6.8f), V(-13.66f, 68.62f, 6.21f), V(-15.84f, 73.56f, 6.61f)], [.76f, .61f, .09f], null, eveningdark).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(-10.3f, 70.79f, 7.6f), V(-11.68f, 75.54f, 8.19f), V(-10.49f, 80.49f, 9.18f)], [.63f, .5f, .09f], null, eveningdark).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(-5.92f, 65.43f, 10.57f), V(-5.18f, 65.69f, 10.57f), V(-4.56f, 66.17f, 10.57f), V(-4.12f, 66.82f, 10.57f), V(-3.92f, 67.58f, 10.57f), V(-3.97f, 68.37f, 10.57f), V(-4.26f, 69.09f, 10.57f), V(-4.78f, 69.69f, 10.57f), V(-5.46f, 70.09f, 10.57f), V(-6.22f, 70.25f, 10.57f), V(-7.01f, 70.16f, 10.57f), V(-7.72f, 69.82f, 10.57f), V(-8.28f, 69.28f, 10.57f)], [.1f, .31f, .61f, .86f, 1.05f, 1.17f, 1.21f, 1.17f, 1.05f, .86f, .61f, .31f, .1f], [.08f, .26f, .49f, .7f, .86f, .96f, .99f, .96f, .86f, .7f, .49f, .26f, .08f], moonfire, up: V(0, 0, 1)).Light(-.05f)); // vesperine.py:39 antler
        s.Alone(s.Loft([V(-.67f, 3.06f, 5.31f), V(-.68f, 1.44f, 6.03f), V(-.67f, .09f, 6.93f)], [1.03f, 1.21f, .9f], [1.17f, 1.44f, .9f], eveningdark, up: V(0, 1, .2f))); // vesperine.py:74 vesperine
        s.Alone(s.Loft([V(-.67f, 5.76f, 5.22f), V(.22f, 3.98f, 4.6f), V(.77f, 1.8f, 4.13f)], [.61f, .76f, .11f], [.34f, .34f, .09f], evening, up: V(.9f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-.67f, 5.76f, 5.22f), V(-.67f, 3.98f, 4.06f), V(-.67f, 1.8f, 3.24f)], [.61f, .76f, .11f], [.34f, .34f, .09f], evening, up: V(.01f, .02f, -1))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-.67f, 5.76f, 5.22f), V(-1.57f, 3.98f, 4.6f), V(-2.12f, 1.8f, 4.13f)], [.61f, .76f, .11f], [.34f, .34f, .09f], evening, up: V(-.88f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-.68f, 3.06f, -8.37f), V(-.68f, 1.44f, -7.65f), V(-.68f, .09f, -6.75f)], [1.03f, 1.21f, .9f], [1.17f, 1.44f, .9f], eveningdark, up: V(0, 1, .2f))); // vesperine.py:74 vesperine
        s.Alone(s.Loft([V(-.68f, 5.76f, -8.46f), V(.22f, 3.98f, -9.08f), V(.77f, 1.8f, -9.55f)], [.61f, .76f, .11f], [.34f, .34f, .09f], evening, up: V(.9f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-.68f, 5.76f, -8.46f), V(-.68f, 3.98f, -9.62f), V(-.68f, 1.8f, -10.44f)], [.61f, .76f, .11f], [.34f, .34f, .09f], evening, up: V(.01f, .02f, -1))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(-.68f, 5.76f, -8.46f), V(-1.57f, 3.98f, -9.08f), V(-2.12f, 1.8f, -9.55f)], [.61f, .76f, .11f], [.34f, .34f, .09f], evening, up: V(-.88f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(3.15f, 51.05f, 15.33f), V(2.97f, 51.14f, 15.6f), V(2.78f, 51.24f, 15.87f), V(2.59f, 51.33f, 16.15f), V(2.4f, 51.43f, 16.42f), V(2.21f, 51.52f, 16.69f), V(2.03f, 51.62f, 16.97f)], [0, .32f, .41f, .43f, .41f, .32f, 0], [0, .5f, .64f, .67f, .64f, .5f, 0], moonfire, up: V(.07f, .96f, -.28f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(.99f, 52.48f, 16.11f), V(2.38f, 52.58f, 15.52f), V(2.97f, 51.69f, 13.73f)], [.36f, .49f, .27f], [.31f, .4f, .27f], dawngold).Light(.05f)); // vesperine.py:63 vesperine
        s.Alone(s.Loft([V(2.18f, 52.38f, 11.56f), V(4.95f, 53.51f, 10.17f), V(7.92f, 53.11f, 8.59f)], [.72f, 1.35f, .11f], [.45f, .49f, .09f], dawn, up: V(0, .5f, .8f))); // vesperine.py:64 vesperine
        s.Alone(s.Loft([V(1.58f, 53.57f, 11.95f), V(3.37f, 58.32f, 9.58f), V(7.33f, 63.86f, 8.59f), V(9.9f, 70.2f, 9.77f), V(8.71f, 76.53f, 11.56f)], [1.39f, 1.26f, 1.12f, .85f, .09f], null, dawngold).Light(.04f)); // vesperine.py:33 antler
        s.Alone(s.Loft([V(2.87f, 57.33f, 9.97f), V(4.36f, 60.79f, 13.93f), V(3.96f, 64.46f, 16.7f)], [.9f, .72f, .09f], null, dawngold).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(5.35f, 61.29f, 8.78f), V(3.17f, 66.04f, 7.6f), V(3.56f, 71.19f, 7.2f)], [.85f, .68f, .09f], null, dawngold).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(8.32f, 66.24f, 8.78f), V(12.28f, 68.42f, 7.99f), V(15.05f, 72.77f, 8.19f)], [.85f, .68f, .09f], null, dawngold).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(9.7f, 70.79f, 9.97f), V(12.87f, 74.55f, 10.76f), V(13.46f, 79.11f, 11.56f)], [.72f, .58f, .09f], null, dawngold).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Loft([V(9.31f, 73.57f, 10.76f), V(6.53f, 76.53f, 11.16f), V(5.35f, 80.1f, 11.56f)], [.63f, .5f, .09f], null, dawngold).Light(.06f)); // vesperine.py:34 antler
        s.Alone(s.Ball(V(6.53f, 67.82f, 11.56f), V(2.61f, 2.61f, 1.8f), sunfire).Light(-.05f)); // vesperine.py:37 antler
        s.Alone(s.Loft([V(9.36f, 68.4f, 11.56f), V(10.15f, 68.56f, 11.56f), V(10.94f, 68.72f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(8.13f, 70.22f, 11.56f), V(8.57f, 70.9f, 11.56f), V(9.37f, 72.1f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(5.96f, 70.65f, 11.56f), V(5.8f, 71.44f, 11.56f), V(5.64f, 72.23f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(4.13f, 69.41f, 11.56f), V(3.46f, 69.86f, 11.56f), V(2.26f, 70.66f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(3.71f, 67.25f, 11.56f), V(2.92f, 67.09f, 11.56f), V(2.12f, 66.93f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(4.94f, 65.42f, 11.56f), V(4.5f, 64.75f, 11.56f), V(3.7f, 63.55f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(7.11f, 65, 11.56f), V(7.27f, 64.21f, 11.56f), V(7.43f, 63.41f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(8.93f, 66.23f, 11.56f), V(9.61f, 65.78f, 11.56f), V(10.81f, 64.99f, 11.56f)], [.49f, .28f, .07f], null, sunfire).Light(.05f)); // vesperine.py:38 antler
        s.Alone(s.Loft([V(.68f, 7.56f, 10.35f), V(.68f, 5.94f, 11.07f), V(.68f, 4.59f, 11.97f)], [1.03f, 1.21f, .9f], [1.17f, 1.44f, .9f], dawngold, up: V(0, 1, .2f))); // vesperine.py:74 vesperine
        s.Alone(s.Loft([V(.68f, 10.26f, 10.26f), V(1.57f, 8.48f, 9.64f), V(2.12f, 6.3f, 9.17f)], [.61f, .76f, .11f], [.34f, .34f, .09f], dawn, up: V(.9f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(.68f, 10.26f, 10.26f), V(.68f, 8.48f, 9.1f), V(.68f, 6.3f, 8.28f)], [.61f, .76f, .11f], [.34f, .34f, .09f], dawn, up: V(.01f, .02f, -1))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(.68f, 10.26f, 10.26f), V(-.22f, 8.48f, 9.64f), V(-.77f, 6.3f, 9.17f)], [.61f, .76f, .11f], [.34f, .34f, .09f], dawn, up: V(-.88f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(.67f, 3.06f, -11.97f), V(.67f, 1.44f, -11.25f), V(.67f, .09f, -10.35f)], [1.03f, 1.21f, .9f], [1.17f, 1.44f, .9f], dawngold, up: V(0, 1, .2f))); // vesperine.py:74 vesperine
        s.Alone(s.Loft([V(.67f, 5.76f, -12.06f), V(1.57f, 3.98f, -12.68f), V(2.12f, 1.8f, -13.15f)], [.61f, .76f, .11f], [.34f, .34f, .09f], dawn, up: V(.9f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(.67f, 5.76f, -12.06f), V(.68f, 3.98f, -13.22f), V(.68f, 1.8f, -14.04f)], [.61f, .76f, .11f], [.34f, .34f, .09f], dawn, up: V(.01f, .02f, -1))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(.67f, 5.76f, -12.06f), V(-.22f, 3.98f, -12.68f), V(-.77f, 1.8f, -13.15f)], [.61f, .76f, .11f], [.34f, .34f, .09f], dawn, up: V(-.88f, .02f, -.45f))); // anatomy.py:8 lock
        s.Alone(s.Loft([V(0, .11f, -18), V(0, .11f, -10.44f), V(0, .11f, -2.88f), V(0, .11f, 4.68f), V(0, .11f, 12.24f), V(0, .11f, 19.8f)], [.04f, .34f, .45f, .45f, .34f, .04f], [.11f, .11f, .11f, .11f, .11f, .11f], sunfire).Light(-.12f)); // vesperine.py:80 vesperine
    }
}
