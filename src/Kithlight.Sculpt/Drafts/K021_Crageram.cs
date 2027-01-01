using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Crageram
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(21)] public static void Make(Sculpt s)
    {
        var cragwool = new Coat(Stuff.LongFur, 0xA2A19E, 0x676770, Gloss: 0); // 17161C 33333C 4B4B56 676770 858589 A2A19E BFBBB1 D9D4C5 F0EBDA
        var craghide = new Coat(Stuff.ShortFur, 0x6A483C, 0x452D2A, Gloss: 0); // 130C0E 26181A 352222 452D2A 573A32 6A483C 7E5846 936C53 AA8263
        var cragpit = new Coat(Stuff.Skin, 0x1B161B, 0x100D12, Gloss: 0); // 0A080C 100D12 1B161B 2B2428
        var crageye = new Coat(Stuff.Ember, 0xD3FAEF, Gloss: 0, Glow: .9f); // 1A2C34 4AA0AC 96DAD3 D3FAEF FFFFFF
        var craghoof = new Coat(Stuff.Horn, 0x3D3337, 0x282127, Gloss: .25f); // 0C0A0E 18141A 201A20 282127 322A2E 3D3337 4B3F42 5C4F4E 6E5F5A
        var cragrock = new Coat(Stuff.Stone, 0x868280, 0x53525A, Gloss: .1f); // 14131A 2B2A34 3E3D46 53525A 6B696E 868280 A19C94 BDB6A8 D8D0BC

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("wool");
        s.Loft([V(0, 21.47f, -12.92f), V(0, 22.61f, -9.12f), V(0, 22.23f, -1.9f), V(0, 22.61f, 5.13f), V(0, 23.56f, 10.07f)], [3.23f, 7.03f, 7.79f, 8.36f, 6.08f], [3.8f, 7.03f, 7.6f, 9.12f, 7.03f], cragwool).Light(-.05f); // crageram.py:25 crageram
        s.Loft([V(0, 23.56f, 10.07f), V(0, 27.27f, 11.38f), V(0, 29.07f, 13.22f)], [6.08f, 5.13f, 3.99f], [7.03f, 5.7f, 4.37f], cragwool, up: V(0, .7f, -.7f)); // crageram.py:35 crageram
        s.Loft([V(-4.56f, 25.04f, 7.6f), V(-4.56f, 20.9f, 7.79f), V(-4.83f, 11.31f, 4.55f)], [2.37f, 2.94f, 2.18f], [2.85f, 3.8f, 2.56f], cragwool, up: V(0, 0, 1)).Light(.02f); // anatomy.py:34 foreleg
        s.Loft([V(4.37f, 24.66f, -8.93f), V(4.37f, 19.02f, -8.93f), V(4.89f, 11.5f, -4.04f)], [2.44f, 3.25f, 2.08f], [3.61f, 4.69f, 2.71f], cragwool, up: V(0, 0, 1)).Light(.02f).Pair(); // anatomy.py:39 hindleg
        s.Loft([V(4.56f, 25.04f, 7.6f), V(4.56f, 20.9f, 7.79f), V(4.83f, 11.31f, 5.07f)], [2.37f, 2.94f, 2.18f], [2.85f, 3.8f, 2.56f], cragwool, up: V(0, 0, 1)).Light(.02f); // anatomy.py:34 foreleg
        s.Use("bank01");
        s.Ball(V(-4.19f, 20.39f, -12.42f), V(3.74f, 3.44f, 4.11f), cragwool); // crageram.py:32 crageram
        s.Ball(V(-2.54f, 25.2f, -12.42f), V(3.39f, 3.12f, 3.73f), cragwool).Light(-.01f); // crageram.py:32 crageram
        s.Ball(V(2.54f, 25.2f, -12.42f), V(3.67f, 3.37f, 4.03f), cragwool).Light(0); // crageram.py:32 crageram
        s.Ball(V(4.19f, 20.39f, -12.42f), V(3.2f, 2.95f, 3.53f), cragwool).Light(.03f); // crageram.py:32 crageram
        s.Ball(V(7.79f, 22.39f, -2.4f), V(3.53f, 3.25f, 3.88f), cragwool).Light(-.05f).Pair(); // crageram.py:32 crageram
        s.Ball(V(2.38f, 29.29f, -2.4f), V(2.99f, 2.75f, 3.28f), cragwool).Light(.05f).Pair(); // crageram.py:32 crageram
        s.Ball(V(6.24f, 26.67f, -2.4f), V(3.68f, 3.38f, 4.05f), cragwool).Light(-.01f); // crageram.py:32 crageram
        s.Ball(V(-6.56f, 21.26f, 9.41f), V(3.31f, 3.04f, 3.64f), cragwool).Light(.02f); // crageram.py:32 crageram
        s.Ball(V(-3.97f, 29.61f, 9.41f), V(3.14f, 2.89f, 3.46f), cragwool); // crageram.py:32 crageram
        s.Ball(V(3.97f, 29.61f, 9.41f), V(3.35f, 3.08f, 3.68f), cragwool).Light(.01f); // crageram.py:32 crageram
        s.Ball(V(6.56f, 21.26f, 9.41f), V(2.83f, 2.6f, 3.11f), cragwool).Light(-.01f); // crageram.py:32 crageram
        s.Use("bank00");
        s.Ball(V(4.13f, 23.06f, -12.42f), V(3.7f, 3.4f, 4.07f), cragwool).Pair(); // crageram.py:32 crageram
        s.Ball(V(0, 26.01f, -12.42f), V(3.59f, 3.31f, 3.95f), cragwool).Light(-.03f); // crageram.py:32 crageram
        s.Ball(V(-6.24f, 26.67f, -2.4f), V(2.95f, 2.72f, 3.25f), cragwool).Light(0); // crageram.py:32 crageram
        s.Ball(V(6.47f, 25.89f, 9.41f), V(2.82f, 2.6f, 3.1f), cragwool).Light(-.03f).Pair(); // crageram.py:32 crageram
        s.Ball(V(0, 31.02f, 9.41f), V(3.11f, 2.86f, 3.42f), cragwool).Light(.01f); // crageram.py:32 crageram
        s.Use("bank11");
        s.Ball(V(-6.59f, 22.5f, -10.55f), V(3.78f, 3.48f, 4.16f), cragwool).Light(-.01f); // crageram.py:32 crageram
        s.Ball(V(-2.01f, 28.49f, -10.55f), V(2.94f, 2.71f, 3.23f), cragwool).Light(.01f); // crageram.py:32 crageram
        s.Ball(V(5.28f, 26.21f, -10.55f), V(3.45f, 3.17f, 3.8f), cragwool).Light(-.04f); // crageram.py:32 crageram
        s.Ball(V(-7.77f, 20.07f, 2.62f), V(3.71f, 3.41f, 4.08f), cragwool); // crageram.py:32 crageram
        s.Ball(V(4.71f, 29.02f, 2.62f), V(3.28f, 3.01f, 3.6f), cragwool).Light(.05f).Pair(); // crageram.py:32 crageram
        s.Ball(V(7.77f, 20.07f, 2.62f), V(3.08f, 2.83f, 3.38f), cragwool).Light(.03f); // crageram.py:32 crageram
        s.Use("bank10");
        s.Ball(V(-5.28f, 26.21f, -10.55f), V(3.77f, 3.47f, 4.14f), cragwool).Light(.04f); // crageram.py:32 crageram
        s.Ball(V(2.01f, 28.49f, -10.55f), V(3.49f, 3.21f, 3.84f), cragwool).Light(.04f); // crageram.py:32 crageram
        s.Ball(V(6.59f, 22.5f, -10.55f), V(3.27f, 3.01f, 3.6f), cragwool); // crageram.py:32 crageram
        s.Ball(V(7.67f, 25.04f, 2.62f), V(3.7f, 3.4f, 4.07f), cragwool).Light(-.01f).Pair(); // crageram.py:32 crageram
        s.Ball(V(0, 30.54f, 2.62f), V(3.77f, 3.47f, 4.15f), cragwool).Light(-.01f); // crageram.py:32 crageram
        s.Use("bank21");
        s.Ball(V(7.06f, 20.52f, -6.62f), V(3.25f, 2.99f, 3.58f), cragwool).Light(-.03f).Pair(); // crageram.py:32 crageram
        s.Ball(V(-4.28f, 28.32f, -6.62f), V(3.3f, 3.04f, 3.63f), cragwool).Light(.01f); // crageram.py:32 crageram
        s.Ball(V(4.28f, 28.32f, -6.62f), V(3.03f, 2.79f, 3.34f), cragwool).Light(.04f); // crageram.py:32 crageram
        s.Ball(V(8.1f, 22.92f, 6.11f), V(2.83f, 2.6f, 3.11f), cragwool).Light(.02f).Pair(); // crageram.py:32 crageram
        s.Ball(V(-2.47f, 30.88f, 6.11f), V(3, 2.76f, 3.3f), cragwool).Light(-.04f); // crageram.py:32 crageram
        s.Ball(V(6.5f, 27.85f, 6.11f), V(3, 2.76f, 3.3f), cragwool); // crageram.py:32 crageram
        s.Use("bank20");
        s.Ball(V(6.97f, 24.85f, -6.62f), V(3.27f, 3.01f, 3.6f), cragwool).Light(.02f).Pair(); // crageram.py:32 crageram
        s.Ball(V(0, 29.63f, -6.62f), V(3.74f, 3.44f, 4.11f), cragwool).Light(.01f); // crageram.py:32 crageram
        s.Ball(V(-6.5f, 27.85f, 6.11f), V(3.67f, 3.38f, 4.04f), cragwool).Light(.04f); // crageram.py:32 crageram
        s.Ball(V(2.47f, 30.88f, 6.11f), V(3.58f, 3.29f, 3.94f), cragwool).Light(.01f); // crageram.py:32 crageram
        s.Use("beard0");
        s.Loft([V(-5.49f, 18.29f, 8.86f), V(-6.75f, 15.83f, 9.14f), V(-6.73f, 12.66f, 8.86f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(-.92f, .12f, .36f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(3.33f, 17.85f, 10.62f), V(4.03f, 15.03f, 11.25f), V(3.94f, 11.43f, 10.62f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(.57f, .12f, .82f)).Light(-.05f).Pair(); // anatomy.py:8 lock
        s.Loft([V(0, 17.68f, 11.29f), V(-.16f, 14.51f, 12.04f), V(-.36f, 10.46f, 11.29f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(.01f, .12f, 1)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(5.49f, 18.29f, 8.86f), V(6.96f, 15.83f, 9.14f), V(7.2f, 12.66f, 8.86f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(.94f, .12f, .36f)).Light(-.05f); // anatomy.py:8 lock
        s.Use("beard1");
        s.Loft([V(-4.61f, 18.04f, 9.85f), V(-5.5f, 15.41f, 10.32f), V(-5.26f, 12.02f, 9.85f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(-.77f, .12f, .62f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(-1.74f, 17.72f, 11.12f), V(-2.11f, 14.73f, 11.84f), V(-2.07f, 10.9f, 11.12f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(-.28f, .12f, .95f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(1.74f, 17.72f, 11.12f), V(1.94f, 14.73f, 11.84f), V(1.68f, 10.9f, 11.12f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(.3f, .12f, .95f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(4.61f, 18.04f, 9.85f), V(5.82f, 15.41f, 10.32f), V(5.97f, 12.02f, 9.85f)], [1.6f, 1.99f, .11f], [1, 1, .09f], cragwool, up: V(.79f, .12f, .62f)).Light(-.05f); // anatomy.py:8 lock
        s.Use("head");
        s.Loft([V(0, 29.39f, 11.84f), V(0, 29.92f, 14.39f), V(0, 29.39f, 17.59f), V(0, 27.58f, 20.99f), V(0, 26.3f, 23.33f), V(0, 25.88f, 24.4f)], [2.66f, 3.7f, 3.23f, 2.47f, 1.99f, 1.14f], [2.66f, 3.61f, 3.23f, 2.47f, 1.9f, 1.04f], craghide, sq: 2.3f); // crageram.py:36 crageram
        s.Loft([V(1.28f, 31.62f, 18.65f), V(3.4f, 31.41f, 18.22f), V(4.26f, 30.13f, 16.31f)], [.57f, .81f, .38f], [.47f, .66f, .38f], craghide).Light(.06f).Pair(); // crageram.py:39 crageram
        s.Use("poll");
        s.Ball(V(2.72f, 32.65f, 15.41f), V(1.61f, 1.42f, 1.52f), cragwool).Light(.02f).Pair(); // crageram.py:37 crageram
        s.Ball(V(1.67f, 32.91f, 15.99f), V(1.61f, 1.42f, 1.52f), cragwool).Light(-.02f).Pair(); // crageram.py:37 crageram
        s.Ball(V(0, 33.01f, 16.2f), V(1.61f, 1.42f, 1.52f), cragwool).Light(.02f); // crageram.py:37 crageram
        s.Use("eye-1.018.96");
        s.Loft([V(-2.28f, 30.33f, 19.06f), V(-2.54f, 30.19f, 18.69f), V(-2.79f, 30.06f, 18.32f), V(-3.05f, 29.92f, 17.95f), V(-3.31f, 29.78f, 17.58f), V(-3.56f, 29.64f, 17.2f), V(-3.82f, 29.5f, 16.83f)], [0, .44f, .56f, .59f, .56f, .44f, 0], [0, .91f, 1.15f, 1.22f, 1.15f, .91f, 0], cragpit, up: V(-.08f, .95f, -.3f)); // anatomy.py:12 lambda
        s.Use("fore-1.0");
        s.Loft([V(-4.83f, 12.44f, 4.55f), V(-4.6f, 8.58f, 5.51f), V(-4.37f, 5.86f, 5.71f), V(-4.37f, 3.05f, 6.65f)], [2.13f, 1.94f, 1.63f, 1.71f], [2.47f, 2.09f, 1.71f, 1.8f], craghide, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("fet-1True");
        s.Loft([V(-4.37f, 4.76f, 7.6f), V(-4.37f, 3.39f, 8.23f), V(-4.37f, 1.72f, 8.36f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.01f, .02f, 1)); // anatomy.py:8 lock
        s.Loft([V(-3.19f, 4.76f, 6.74f), V(-2.56f, 3.39f, 6.9f), V(-2.38f, 1.72f, 6.91f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.96f, .02f, .31f)); // anatomy.py:8 lock
        s.Loft([V(-3.65f, 4.76f, 5.36f), V(-3.26f, 3.39f, 4.77f), V(-3.15f, 1.72f, 4.57f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.59f, .02f, -.81f)); // anatomy.py:8 lock
        s.Loft([V(-5.11f, 4.76f, 5.37f), V(-5.51f, 3.39f, 4.79f), V(-5.62f, 1.72f, 4.59f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.59f, .02f, -.8f)); // anatomy.py:8 lock
        s.Loft([V(-5.54f, 4.76f, 6.76f), V(-6.17f, 3.39f, 6.94f), V(-6.35f, 1.72f, 6.94f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.94f, .02f, .32f)); // anatomy.py:8 lock
        s.Use("hind-1.0");
        s.Loft([V(-4.89f, 12.63f, -4.04f), V(-4.75f, 9.43f, -8.27f), V(-4.63f, 7.74f, -11.74f)], [2.08f, 1.71f, 1.3f], [2.71f, 1.99f, 1.44f], craghide, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(-4.63f, 7.93f, -11.93f), V(-4.5f, 4.92f, -10.05f), V(-4.37f, 3, -7.6f)], [1.34f, 1.26f, 1.59f], [1.53f, 1.37f, 1.62f], craghide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("fet-1False");
        s.Loft([V(-4.37f, 4.76f, -6.65f), V(-4.37f, 3.39f, -6.02f), V(-4.37f, 1.72f, -5.89f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.01f, .02f, 1)); // anatomy.py:8 lock
        s.Loft([V(-3.19f, 4.76f, -7.51f), V(-2.56f, 3.39f, -7.35f), V(-2.38f, 1.72f, -7.34f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.96f, .02f, .31f)); // anatomy.py:8 lock
        s.Loft([V(-3.65f, 4.76f, -8.89f), V(-3.26f, 3.39f, -9.48f), V(-3.15f, 1.72f, -9.68f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.59f, .02f, -.81f)); // anatomy.py:8 lock
        s.Loft([V(-5.11f, 4.76f, -8.88f), V(-5.51f, 3.39f, -9.46f), V(-5.62f, 1.72f, -9.66f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.59f, .02f, -.8f)); // anatomy.py:8 lock
        s.Loft([V(-5.54f, 4.76f, -7.49f), V(-6.17f, 3.39f, -7.31f), V(-6.35f, 1.72f, -7.31f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.94f, .02f, .32f)); // anatomy.py:8 lock
        s.Use("eye1.018.96");
        s.Loft([V(3.82f, 29.5f, 16.83f), V(3.56f, 29.64f, 17.2f), V(3.31f, 29.78f, 17.58f), V(3.05f, 29.92f, 17.95f), V(2.79f, 30.06f, 18.32f), V(2.54f, 30.19f, 18.69f), V(2.28f, 30.33f, 19.06f)], [0, .44f, .56f, .59f, .56f, .44f, 0], [0, .91f, 1.15f, 1.22f, 1.15f, .91f, 0], cragpit, up: V(.08f, .95f, -.3f)); // anatomy.py:12 lambda
        s.Use("fore1.0");
        s.Loft([V(4.83f, 12.44f, 5.07f), V(4.6f, 8.58f, 7.05f), V(4.37f, 5.86f, 8.27f), V(4.37f, 3.05f, 9.21f)], [2.13f, 1.94f, 1.63f, 1.71f], [2.47f, 2.09f, 1.71f, 1.8f], craghide, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("fet1True");
        s.Loft([V(4.37f, 4.76f, 10.16f), V(4.37f, 3.39f, 10.79f), V(4.37f, 1.72f, 10.92f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.01f, .02f, 1)); // anatomy.py:8 lock
        s.Loft([V(5.55f, 4.76f, 9.31f), V(6.18f, 3.39f, 9.47f), V(6.36f, 1.72f, 9.47f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.96f, .02f, .31f)); // anatomy.py:8 lock
        s.Loft([V(5.09f, 4.76f, 7.93f), V(5.48f, 3.39f, 7.34f), V(5.59f, 1.72f, 7.14f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.59f, .02f, -.81f)); // anatomy.py:8 lock
        s.Loft([V(3.63f, 4.76f, 7.94f), V(3.23f, 3.39f, 7.36f), V(3.12f, 1.72f, 7.16f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.59f, .02f, -.8f)); // anatomy.py:8 lock
        s.Loft([V(3.2f, 4.76f, 9.33f), V(2.57f, 3.39f, 9.5f), V(2.39f, 1.72f, 9.51f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.94f, .02f, .32f)); // anatomy.py:8 lock
        s.Use("hind1.0");
        s.Loft([V(4.89f, 12.63f, -4.04f), V(4.75f, 9.43f, -9.74f), V(4.63f, 7.74f, -14.4f)], [2.08f, 1.71f, 1.3f], [2.71f, 1.99f, 1.44f], craghide, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(4.63f, 7.93f, -14.59f), V(4.5f, 4.92f, -12.71f), V(4.37f, 3, -10.26f)], [1.34f, 1.26f, 1.59f], [1.53f, 1.37f, 1.62f], craghide, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("fet1False");
        s.Loft([V(4.37f, 4.76f, -9.31f), V(4.37f, 3.39f, -8.68f), V(4.37f, 1.72f, -8.55f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.01f, .02f, 1)); // anatomy.py:8 lock
        s.Loft([V(5.55f, 4.76f, -10.17f), V(6.18f, 3.39f, -10.01f), V(6.36f, 1.72f, -10)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.96f, .02f, .31f)); // anatomy.py:8 lock
        s.Loft([V(5.09f, 4.76f, -11.55f), V(5.48f, 3.39f, -12.14f), V(5.59f, 1.72f, -12.34f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(.59f, .02f, -.81f)); // anatomy.py:8 lock
        s.Loft([V(3.63f, 4.76f, -11.54f), V(3.23f, 3.39f, -12.12f), V(3.12f, 1.72f, -12.32f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.59f, .02f, -.8f)); // anatomy.py:8 lock
        s.Loft([V(3.2f, 4.76f, -10.15f), V(2.57f, 3.39f, -9.97f), V(2.39f, 1.72f, -9.97f)], [.84f, 1.04f, .11f], [.47f, .47f, .09f], cragwool, up: V(-.94f, .02f, .32f)); // anatomy.py:8 lock
        s.Use("horn-1");
        s.Loft([V(1.28f, 29.92f, 15.25f), V(2.02f, 32.26f, 14.18f), V(2.36f, 38.54f, 12.57f), V(3.02f, 38.63f, 10.31f), V(3.54f, 38.1f, 8.14f), V(4.03f, 37.01f, 6.23f), V(4.49f, 35.48f, 4.71f), V(4.94f, 33.62f, 3.67f), V(5.37f, 31.6f, 3.18f), V(5.79f, 29.56f, 3.25f), V(6.21f, 27.66f, 3.85f), V(6.61f, 26.03f, 4.91f), V(7.01f, 24.78f, 6.33f), V(7.4f, 23.99f, 7.98f), V(7.79f, 23.68f, 9.72f), V(8.17f, 23.86f, 11.42f), V(8.55f, 24.48f, 12.95f), V(8.93f, 25.46f, 14.21f), V(9.3f, 26.72f, 15.1f), V(9.66f, 28.12f, 15.59f), V(10.03f, 29.56f, 15.65f), V(10.39f, 30.91f, 15.32f), V(10.74f, 32.08f, 14.62f), V(11.1f, 32.98f, 13.66f), V(11.45f, 33.55f, 12.5f), V(11.8f, 33.76f, 11.27f), V(12.15f, 33.63f, 10.05f), V(12.5f, 33.18f, 8.95f)], [1.57f, 2.19f, 2.8f, 2.95f, 3.1f, 3.25f, 3.18f, 3.1f, 3.03f, 2.95f, 2.88f, 2.8f, 2.73f, 2.65f, 2.58f, 2.5f, 2.43f, 2.35f, 2.15f, 1.94f, 1.73f, 1.52f, 1.32f, 1.11f, .9f, .69f, .49f, .28f], [1.44f, 2.01f, 2.58f, 2.72f, 2.85f, 2.99f, 2.92f, 2.85f, 2.78f, 2.72f, 2.65f, 2.58f, 2.51f, 2.44f, 2.37f, 2.3f, 2.23f, 2.17f, 1.97f, 1.78f, 1.59f, 1.4f, 1.21f, 1.02f, .83f, .64f, .45f, .26f], cragrock, up: V(1, .02f, 0), sq: 2.8f).Light(.04f).Pair(); // crageram.py:20 horns, painted there
        s.Use("horn1");
        s.Use("rest");
        s.Alone(s.Loft([V(0, 26.52f, 16.95f), V(0, 24.82f, 20.35f), V(0, 24.28f, 22.91f)], [2.37f, 1.71f, 1.04f], [1.42f, 1.14f, .76f], craghide).Light(-.08f)); // crageram.py:36 crageram
        s.Alone(s.Loft([V(-2.84f, 30.04f, 19.02f), V(-3.02f, 29.94f, 18.76f), V(-3.2f, 29.85f, 18.5f), V(-3.38f, 29.75f, 18.24f), V(-3.56f, 29.65f, 17.98f), V(-3.74f, 29.55f, 17.72f), V(-3.92f, 29.46f, 17.45f)], [0, .31f, .39f, .42f, .39f, .31f, 0], [0, .47f, .59f, .63f, .59f, .47f, 0], crageye, up: V(-.08f, .95f, -.3f))); // anatomy.py:12 lambda
        s.Alone(s.Ball(V(1.01f, 26.52f, 23.97f), V(.43f, .38f, .47f), cragpit).Pair()); // crageram.py:39 crageram
        s.Alone(s.Loft([V(3.62f, 29.5f, 14.18f), V(6.38f, 28.36f, 14.39f), V(8.09f, 26.45f, 15.03f)], [.85f, 1.23f, .19f], [.47f, .57f, .14f], craghide, up: V(0, .4f, 1)).Light(.03f).Pair()); // crageram.py:40 crageram
        s.Alone(s.Loft([V(-5.08f, 2.86f, 6.27f), V(-5.32f, 1.43f, 7.13f), V(-5.46f, .2f, 8.08f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(-3.66f, 2.86f, 6.27f), V(-3.42f, 1.43f, 7.12f), V(-3.28f, .2f, 8.08f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(-5.08f, 2.86f, -7.98f), V(-5.32f, 1.43f, -7.12f), V(-5.46f, .2f, -6.17f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(-3.66f, 2.86f, -7.98f), V(-3.42f, 1.43f, -7.12f), V(-3.28f, .2f, -6.17f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(3.92f, 29.46f, 17.45f), V(3.74f, 29.55f, 17.72f), V(3.56f, 29.65f, 17.98f), V(3.38f, 29.75f, 18.24f), V(3.2f, 29.85f, 18.5f), V(3.02f, 29.94f, 18.76f), V(2.84f, 30.04f, 19.02f)], [0, .31f, .39f, .42f, .39f, .31f, 0], [0, .47f, .59f, .63f, .59f, .47f, 0], crageye, up: V(.08f, .95f, -.3f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(3.66f, 2.86f, 8.83f), V(3.42f, 1.43f, 9.69f), V(3.28f, .2f, 10.64f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(5.08f, 2.86f, 8.83f), V(5.32f, 1.43f, 9.69f), V(5.46f, .2f, 10.64f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(3.66f, 2.86f, -10.64f), V(3.42f, 1.43f, -9.79f), V(3.28f, .2f, -8.84f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(5.08f, 2.86f, -10.64f), V(5.32f, 1.43f, -9.79f), V(5.46f, .2f, -8.84f)], [1.09f, 1.28f, 1.04f], [1.33f, 1.61f, 1.23f], craghoof, up: V(0, 1, .2f))); // crageram.py:48 crageram
        s.Alone(s.Loft([V(0, 23.75f, -13.68f), V(0, 21.03f, -15.87f), V(0, 17.1f, -16.53f)], [1.75f, 2.18f, .11f], [1.53f, 1.53f, .09f], cragwool, up: V(.01f, .31f, -.96f))); // anatomy.py:8 lock
    }
}
