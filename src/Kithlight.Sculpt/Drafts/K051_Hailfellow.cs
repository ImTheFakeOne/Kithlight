using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Hailfellow
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(51)] public static void Make(Sculpt s)
    {
        var gloom = new Coat(Stuff.Skin, 0x2D3755, 0x1D243D, Gloss: 0); // 0B0E1C 121729 171D32 1D243D 242D49 2D3755 384463 465371 566480
        var scud = new Coat(Stuff.Skin, 0x556381, 0x323E5E, Gloss: 0); // 121729 1C243D 26304D 323E5E 414F6F 556381 6E7C96 8B98AB A9B5BF
        var bolt = new Coat(Stuff.Ember, 0xFFEB9A, Gloss: 0, Glow: .9f); // B06A1E F0AC34 FBD060 FFEB9A FFFBDC
        var heap = new Coat(Stuff.Skin, 0xA8B5C0, 0x63708F, Gloss: 0); // 1F2740 323C5A 485474 63708F 8492A9 A8B5C0 CBD3D4 E6EBE1 FBFBEE
        var spark = new Coat(Stuff.Ember, 0xD4F6FF, Gloss: 0, Glow: .9f); // 3F6FB0 7CC4EE D4F6FF FFFFFF
        var icicle = new Coat(Stuff.Skin, 0xB9E5E8, 0x75BAD0, Gloss: .4f); // 23476E 3D7BA4 579CBC 75BAD0 98D2DD B9E5E8 D6F3F2 ECFBF9 FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("belly");
        s.Loft([V(0, 12.51f, .13f), V(.6f, 16.01f, .3f), V(0, 20.99f, .75f), V(0, 26.97f, 1.35f), V(0, 32.96f, 1.65f)], [2.4f, 5.8f, 9.4f, 12.6f, 13], [2.2f, 5, 8.2f, 10.6f, 10.6f], gloom, up: V(0, 0, 1)); // hailfellow.py:24 hailfellow, painted there
        s.Use("skirt");
        s.Ball(V(0, 27.01f, 10.56f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(7.92f, 27.99f, 7.91f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(11.2f, 26.27f, 1.31f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(7.92f, 28.64f, -5.08f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(0, 27.93f, -7.81f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(-7.92f, 26.94f, -5.17f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(-11.2f, 28.66f, 1.43f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Ball(V(-7.92f, 26.29f, 7.83f), V(4.6f, 4, 4.4f), scud); // hailfellow.py:25 hailfellow
        s.Use("bolt");
        s.Loft([V(0, 13.21f, .16f), V(-1.81f, 10.13f, .36f)], [2.5f, 2.07f], [2, 1.66f], bolt, up: V(0, .01f, 1)).Light(.25f); // hailfellow.py:17 zigzag
        s.Loft([V(-1.81f, 10.13f, .36f), V(1.85f, 8.3f, .48f)], [2.1f, 1.65f], [1.68f, 1.32f], bolt, up: V(0, .01f, 1)).Light(.25f); // hailfellow.py:17 zigzag
        s.Loft([V(1.85f, 8.3f, .48f), V(-2.35f, 4.9f, .7f)], [1.7f, 1.22f], [1.36f, .98f], bolt, up: V(0, .01f, 1)).Light(.25f); // hailfellow.py:17 zigzag
        s.Loft([V(-2.35f, 4.9f, .7f), V(1.87f, 3.07f, .82f)], [1.3f, .8f], [1.04f, .64f], bolt, up: V(0, .01f, 1)).Light(.25f); // hailfellow.py:17 zigzag
        s.Loft([V(1.87f, 3.07f, .82f), V(0, .15f, 1.01f)], [.9f, .37f], [.72f, .3f], bolt, up: V(0, .01f, 1)).Light(.25f); // hailfellow.py:17 zigzag
        s.Use("chest");
        s.Ball(V(0, 35.49f, 1.18f), V(14.5f, 10.5f, 11), heap); // hailfellow.py:13 heap
        s.Ball(V(9.53f, 32.63f, 5.68f), V(5.07f, 4.31f, 5.07f), heap); // hailfellow.py:14 heap
        s.Ball(V(-2.97f, 34.06f, -7.42f), V(6.18f, 5.25f, 6.18f), heap); // hailfellow.py:14 heap
        s.Ball(V(-5.48f, 34.01f, 9.04f), V(4.14f, 3.52f, 4.14f), heap); // hailfellow.py:14 heap
        s.Ball(V(11.18f, 35.34f, -1.89f), V(6.17f, 5.25f, 6.17f), heap); // hailfellow.py:14 heap
        s.Ball(V(-10.95f, 36.13f, -2.27f), V(4.57f, 3.88f, 4.57f), heap); // hailfellow.py:14 heap
        s.Ball(V(4.94f, 36.33f, 9.33f), V(4.85f, 4.12f, 4.85f), heap); // hailfellow.py:14 heap
        s.Ball(V(3.51f, 37.92f, -7.07f), V(5.87f, 4.99f, 5.87f), heap); // hailfellow.py:14 heap
        s.Ball(V(-9.75f, 38.07f, 5.56f), V(4.81f, 4.09f, 4.81f), heap); // hailfellow.py:14 heap
        s.Ball(V(10.56f, 38.96f, 3.15f), V(5.16f, 4.39f, 5.16f), heap); // hailfellow.py:14 heap
        s.Ball(V(-5.87f, 40.15f, -4.99f), V(3.85f, 3.27f, 3.85f), heap); // hailfellow.py:14 heap
        s.Ball(V(-1.27f, 40.24f, 8.61f), V(5.68f, 4.83f, 5.68f), heap); // hailfellow.py:14 heap
        s.Ball(V(6.65f, 41.59f, -2.74f), V(5.14f, 4.37f, 5.14f), heap); // hailfellow.py:14 heap
        s.Ball(V(-7.51f, 42.16f, 1.25f), V(4.61f, 3.92f, 4.61f), heap); // hailfellow.py:14 heap
        s.Ball(V(4.21f, 42.76f, 4.75f), V(5.77f, 4.9f, 5.77f), heap); // hailfellow.py:14 heap
        s.Ball(V(-.15f, 43.83f, -1.08f), V(4.54f, 3.86f, 4.54f), heap); // hailfellow.py:14 heap
        s.Use("sh-1");
        s.Ball(V(14.2f, 39.5f, .98f), V(7, 6.2f, 6.6f), heap).Pair(); // hailfellow.py:13 heap
        s.Ball(V(-9.37f, 39.16f, 3.88f), V(2.79f, 2.37f, 2.79f), heap); // hailfellow.py:14 heap
        s.Ball(V(-15.66f, 40.18f, -4.21f), V(3.4f, 2.89f, 3.4f), heap); // hailfellow.py:14 heap
        s.Ball(V(-16.81f, 40.31f, 5.71f), V(2.28f, 1.94f, 2.28f), heap); // hailfellow.py:14 heap
        s.Ball(V(-9.1f, 41.25f, -.67f), V(3.39f, 2.88f, 3.39f), heap); // hailfellow.py:14 heap
        s.Ball(V(-18.93f, 41.88f, -.77f), V(2.51f, 2.13f, 2.51f), heap); // hailfellow.py:14 heap
        s.Ball(V(-12.22f, 42.2f, 5.14f), V(2.67f, 2.27f, 2.67f), heap); // hailfellow.py:14 heap
        s.Ball(V(-12.95f, 43.21f, -2.55f), V(3.23f, 2.74f, 3.23f), heap); // hailfellow.py:14 heap
        s.Ball(V(-17.07f, 43.57f, 2.74f), V(2.65f, 2.25f, 2.65f), heap); // hailfellow.py:14 heap
        s.Ball(V(-12.27f, 44.25f, 1.62f), V(2.84f, 2.41f, 2.84f), heap); // hailfellow.py:14 heap
        s.Use("sh1");
        s.Ball(V(15.01f, 39.57f, -4.38f), V(2.2f, 1.87f, 2.2f), heap); // hailfellow.py:14 heap
        s.Ball(V(9.78f, 39.75f, 4.42f), V(2.41f, 2.05f, 2.41f), heap); // hailfellow.py:14 heap
        s.Ball(V(19.81f, 40.53f, 1.31f), V(3.19f, 2.71f, 3.19f), heap); // hailfellow.py:14 heap
        s.Ball(V(10.41f, 41.35f, -2.59f), V(2.89f, 2.45f, 2.89f), heap); // hailfellow.py:14 heap
        s.Ball(V(14.37f, 41.54f, 5.91f), V(2.21f, 1.88f, 2.21f), heap); // hailfellow.py:14 heap
        s.Ball(V(17.26f, 42.57f, -2.25f), V(2.68f, 2.28f, 2.68f), heap); // hailfellow.py:14 heap
        s.Ball(V(10.1f, 43, 1.62f), V(2.74f, 2.33f, 2.74f), heap); // hailfellow.py:14 heap
        s.Ball(V(16.89f, 43.56f, 3), V(2.3f, 1.96f, 2.3f), heap); // hailfellow.py:14 heap
        s.Ball(V(13.79f, 44.36f, -.61f), V(3.1f, 2.63f, 3.1f), heap); // hailfellow.py:14 heap
        s.Use("head");
        s.Loft([V(0, 42.69f, 2.51f), V(0, 43.24f, 6.6f), V(0, 42.47f, 11.74f), V(0, 41, 14.2f)], [6.8f, 8.8f, 7.4f, 4], [5.6f, 7, 6.4f, 3.8f], heap).Light(-.06f); // hailfellow.py:32 hailfellow
        s.Use("eyes");
        s.Ball(V(3.3f, 42, 14.21f), V(2.7f, 2, 2.1f), gloom).Light(-.2f).Pair(); // hailfellow.py:33 hailfellow
        s.Use("brow");
        s.Ball(V(1.6f, 44.37f, 14.97f), V(1.87f, 1.22f, 1.7f), heap).Light(.04f).Pair(); // hailfellow.py:37 hailfellow
        s.Ball(V(3.7f, 45.01f, 14.14f), V(2.2f, 1.44f, 2), heap).Light(.04f).Pair(); // hailfellow.py:37 hailfellow
        s.Ball(V(5.9f, 45.44f, 13.28f), V(1.87f, 1.22f, 1.7f), heap).Light(.04f).Pair(); // hailfellow.py:37 hailfellow
        s.Use("tache");
        s.Ball(V(1.7f, 38.52f, 14.73f), V(2.53f, 2.07f, 2.3f), heap).Light(.06f).Pair(); // hailfellow.py:38 hailfellow
        s.Ball(V(4.3f, 38.85f, 13.56f), V(2.53f, 2.07f, 2.3f), heap).Light(.06f).Pair(); // hailfellow.py:38 hailfellow
        s.Ball(V(6.7f, 40.18f, 12.5f), V(2.09f, 1.71f, 1.9f), heap).Light(.06f).Pair(); // hailfellow.py:38 hailfellow
        s.Use("ice-5.8");
        s.Loft([V(-5.8f, 38.66f, 11.69f), V(-5.92f, 34.21f, 11.9f), V(-5.34f, 29.89f, 10.92f)], [1.84f, .96f, .09f], null, icicle).Light(.04f); // hailfellow.py:40 hailfellow, painted there
        s.Use("ice5.8");
        s.Loft([V(5.8f, 38.66f, 11.69f), V(5.92f, 33.76f, 11.85f), V(5.34f, 28.89f, 10.81f)], [1.84f, .96f, .09f], null, icicle).Light(.04f); // hailfellow.py:40 hailfellow, painted there
        s.Use("ice-3.0");
        s.Loft([V(-3, 38.53f, 12.86f), V(-3.06f, 32.06f, 12.85f), V(-2.76f, 25.29f, 11.6f)], [2.06f, 1.08f, .1f], null, icicle).Light(.04f); // hailfellow.py:40 hailfellow, painted there
        s.Use("ice3.0");
        s.Loft([V(3, 38.53f, 12.86f), V(3.06f, 31.62f, 12.8f), V(2.76f, 24.29f, 11.49f)], [2.06f, 1.08f, .1f], null, icicle).Light(.04f); // hailfellow.py:40 hailfellow, painted there
        s.Use("ice0");
        s.Loft([V(0, 38.39f, 14.11f), V(0, 30.36f, 13.93f), V(0, 21.67f, 12.46f)], [2.3f, 1.21f, .11f], null, icicle).Light(.04f); // hailfellow.py:40 hailfellow, painted there
        s.Use("anvil");
        s.Loft([V(-.07f, 47.86f, 7.65f), V(.06f, 50.56f, 7.7f), V(.17f, 52.76f, 7.74f), V(.27f, 54.75f, 7.78f), V(.33f, 55.95f, 7.81f)], [8.2f, 11.5f, 17.5f, 16, 6.5f], [6.6f, 9, 12.5f, 11.5f, 4.5f], heap, up: V(0, 0, 1), sq: 2.3f); // hailfellow.py:43 hailfellow
        s.Ball(V(.17f, 52.63f, 19.34f), V(3.22f, 2.3f, 2.8f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(6.86f, 52.72f, 18.34f), V(2.3f, 1.64f, 2), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(12.32f, 51.62f, 15.48f), V(3.24f, 2.31f, 2.82f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(15.76f, 52.16f, 11.32f), V(4.14f, 2.95f, 3.6f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(16.48f, 52.36f, 6.52f), V(3.17f, 2.26f, 2.76f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(14.34f, 51.76f, 1.92f), V(2.3f, 1.64f, 2), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(9.82f, 52.86f, -1.64f), V(3.29f, 2.34f, 2.86f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(3.59f, 53.06f, -3.6f), V(4.14f, 2.95f, 3.6f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-3.25f, 52.78f, -3.61f), V(3.13f, 2.23f, 2.72f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-9.43f, 53.93f, -1.62f), V(2.31f, 1.64f, 2), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-14.01f, 53.68f, 1.96f), V(3.33f, 2.38f, 2.9f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-16.13f, 53.3f, 6.54f), V(4.13f, 2.95f, 3.59f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-15.38f, 54.04f, 11.35f), V(3.08f, 2.2f, 2.68f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-12.01f, 53.15f, 15.51f), V(2.31f, 1.65f, 2.01f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-6.5f, 52.69f, 18.34f), V(3.38f, 2.41f, 2.94f), heap); // hailfellow.py:44 hailfellow
        s.Ball(V(-3.2f, 55.55f, 6.8f), V(8.5f, 4.2f, 6.4f), heap); // hailfellow.py:13 heap
        s.Ball(V(-.33f, 56, 2.04f), V(3.17f, 2.69f, 3.17f), heap); // hailfellow.py:14 heap
        s.Ball(V(-9.49f, 56.09f, 8.86f), V(2.39f, 2.03f, 2.39f), heap); // hailfellow.py:14 heap
        s.Ball(V(3.05f, 56.54f, 8.5f), V(2.81f, 2.39f, 2.81f), heap); // hailfellow.py:14 heap
        s.Ball(V(-6.16f, 57.26f, 2.72f), V(3.05f, 2.59f, 3.05f), heap); // hailfellow.py:14 heap
        s.Ball(V(-4.62f, 57.27f, 11.09f), V(2.96f, 2.52f, 2.96f), heap); // hailfellow.py:14 heap
        s.Ball(V(1.04f, 58.02f, 4.83f), V(3.23f, 2.74f, 3.23f), heap); // hailfellow.py:14 heap
        s.Ball(V(-7.21f, 58.37f, 6.45f), V(3.16f, 2.68f, 3.16f), heap); // hailfellow.py:14 heap
        s.Ball(V(-1.7f, 58.7f, 8.39f), V(3.23f, 2.75f, 3.23f), heap); // hailfellow.py:14 heap
        s.Use("arm1");
        s.Loft([V(16.5f, 37.4f, 2.87f), V(20.9f, 37.98f, 7.31f), V(24.5f, 37, 10.86f)], [5.2f, 5, 4], null, scud, up: V(0, 0, 1)); // hailfellow.py:54 hailfellow
        s.Ball(V(24.5f, 37, 10.86f), V(4.4f, 4.2f, 4.3f), scud); // hailfellow.py:54 hailfellow
        s.Loft([V(24.5f, 37, 10.86f), V(24, 42.55f, 15.15f), V(23.5f, 48.09f, 19.43f)], [4.1f, 4.4f, 4.6f], null, scud, up: V(0, 0, 1)).Light(.05f); // hailfellow.py:54 hailfellow
        s.Use("arm1h");
        s.Ball(V(23.43f, 48.88f, 20.04f), V(5.2f, 5, 4.6f), heap); // hailfellow.py:13 heap
        s.Ball(V(20.25f, 49.72f, 17.65f), V(2.17f, 1.84f, 2.17f), heap); // hailfellow.py:14 heap
        s.Ball(V(23.9f, 50.03f, 23.64f), V(1.79f, 1.52f, 1.79f), heap); // hailfellow.py:14 heap
        s.Ball(V(25.62f, 50.96f, 17.45f), V(2.2f, 1.87f, 2.2f), heap); // hailfellow.py:14 heap
        s.Ball(V(20.17f, 51.41f, 20.76f), V(1.4f, 1.19f, 1.4f), heap); // hailfellow.py:14 heap
        s.Ball(V(25.74f, 51.99f, 21.41f), V(1.87f, 1.59f, 1.87f), heap); // hailfellow.py:14 heap
        s.Ball(V(22.96f, 52.73f, 18.86f), V(1.67f, 1.42f, 1.67f), heap); // hailfellow.py:14 heap
        s.Use("arm1f0");
        s.Loft([V(20.16f, 50.66f, 21.61f), V(19.66f, 52.67f, 24.22f), V(19.47f, 54.02f, 25.89f)], [2.4f, 2.3f, 1.5f], null, heap, up: V(0, 0, 1)).Light(.03f); // hailfellow.py:56 hailfellow
        s.Use("arm1f1");
        s.Loft([V(23.34f, 50.94f, 21.62f), V(23.11f, 53.54f, 24.67f), V(22.96f, 55.28f, 26.64f)], [2.4f, 2.3f, 1.5f], null, heap, up: V(0, 0, 1)).Light(.03f); // hailfellow.py:56 hailfellow
        s.Use("arm1f2");
        s.Loft([V(26.53f, 51.22f, 21.64f), V(26.68f, 53.18f, 24.17f), V(26.63f, 54.49f, 25.8f)], [2.4f, 2.3f, 1.5f], null, heap, up: V(0, 0, 1)).Light(.03f); // hailfellow.py:56 hailfellow
        s.Use("arm-1");
        s.Loft([V(-16.5f, 37.4f, 2.87f), V(-20.07f, 33.95f, -.05f), V(-23, 29.66f, -2.52f)], [5.2f, 5, 4], null, scud, up: V(0, 0, 1)); // hailfellow.py:54 hailfellow
        s.Ball(V(-23, 29.66f, -2.52f), V(4.4f, 4.2f, 4.3f), scud); // hailfellow.py:54 hailfellow
        s.Loft([V(-23, 29.66f, -2.52f), V(-22.25f, 24.79f, -5.27f), V(-21.5f, 19.93f, -8.01f)], [4.1f, 4.4f, 4.6f], null, scud, up: V(0, 0, 1)).Light(.05f); // hailfellow.py:54 hailfellow
        s.Use("arm-1h");
        s.Ball(V(-21.37f, 19.06f, -8.5f), V(5.2f, 5, 4.6f), heap); // hailfellow.py:13 heap
        s.Ball(V(-24.54f, 19.9f, -10.89f), V(2.17f, 1.84f, 2.17f), heap); // hailfellow.py:14 heap
        s.Ball(V(-20.9f, 20.22f, -4.9f), V(1.79f, 1.52f, 1.79f), heap); // hailfellow.py:14 heap
        s.Ball(V(-19.17f, 21.14f, -11.09f), V(2.2f, 1.87f, 2.2f), heap); // hailfellow.py:14 heap
        s.Ball(V(-24.63f, 21.59f, -7.78f), V(1.4f, 1.19f, 1.4f), heap); // hailfellow.py:14 heap
        s.Ball(V(-19.05f, 22.17f, -7.12f), V(1.87f, 1.59f, 1.87f), heap); // hailfellow.py:14 heap
        s.Ball(V(-21.83f, 22.92f, -9.68f), V(1.67f, 1.42f, 1.67f), heap); // hailfellow.py:14 heap
        s.Use("arm-1f0");
        s.Loft([V(-17.96f, 17.28f, -9.74f), V(-17.3f, 14.99f, -10.03f), V(-17, 13.45f, -10.29f)], [2.4f, 2.3f, 1.5f], null, heap, up: V(0, 0, 1)).Light(.03f); // hailfellow.py:56 hailfellow
        s.Use("arm-1f1");
        s.Loft([V(-21.12f, 16.8f, -9.77f), V(-20.68f, 13.85f, -10.41f), V(-20.39f, 11.89f, -10.9f)], [2.4f, 2.3f, 1.5f], null, heap, up: V(0, 0, 1)).Light(.03f); // hailfellow.py:56 hailfellow
        s.Use("arm-1f2");
        s.Loft([V(-24.28f, 16.33f, -9.79f), V(-24.28f, 14.05f, -10.02f), V(-24.12f, 12.56f, -10.24f)], [2.4f, 2.3f, 1.5f], null, heap, up: V(0, 0, 1)).Light(.03f); // hailfellow.py:56 hailfellow
        s.Use("rest");
        s.Alone(s.Ball(V(3.4f, 41.71f, 15.89f), V(1.45f, 1.15f, .9f), spark).Light(.3f).Pair()); // hailfellow.py:36 hailfellow
        s.Alone(s.Ball(V(0, 40.09f, 16.01f), V(1.7f, 1.35f, 1.5f), scud).Light(.12f)); // hailfellow.py:39 hailfellow
        s.Alone(s.Ball(V(4.06f, 18.83f, 18.19f), V(1.45f, 1.45f, 1.45f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(19.89f, 16.27f, 7.34f), V(1.16f, 1.16f, 1.16f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(22.23f, 21.6f, 2.98f), V(1.08f, 1.08f, 1.08f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(17.12f, 7.26f, -8.13f), V(1.2f, 1.2f, 1.2f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(5.03f, 13.06f, -15.04f), V(1.35f, 1.35f, 1.35f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(-14.95f, 18.82f, -9.14f), V(1.1f, 1.1f, 1.1f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(-18.19f, 18.08f, -6.32f), V(1.18f, 1.18f, 1.18f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(-19.72f, 11.83f, 7.84f), V(1.06f, 1.06f, 1.06f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
        s.Alone(s.Ball(V(-12.77f, 24.86f, 13.49f), V(1.16f, 1.16f, 1.16f), icicle).Light(.1f)); // hailfellow.py:63 hailfellow
    }
}
