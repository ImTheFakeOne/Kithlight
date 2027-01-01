using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Thunderquill
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(30)] public static void Make(Sculpt s)
    {
        var stormfur = new Coat(Stuff.ShortFur, 0x4F6583, 0x293452, Gloss: 0); // 0B0D19 14182B 1D243D 293452 39496A 4F6583 6F87A0 99B0BD C8D8D8
        var snout = new Coat(Stuff.Skin, 0x463D45, 0x2D2731, Gloss: .5f); // 0D0B11 1B171F 241F28 2D2731 39313B 463D45 584D55 70656A 8A7E82
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var ice_eye = new Coat(Stuff.Ember, 0x62BFE0, Gloss: 0, Glow: .9f); // 2C6F98 2C6F98 62BFE0 D3F7FF
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var lance = new Coat(Stuff.Skin, 0x455577, 0x252D4B, Gloss: 0); // 090B16 131729 1B2039 252D4B 333F60 455577 607391 8296AD A9BCCB
        var pads = new Coat(Stuff.Skin, 0x65626C, 0x474552, Gloss: 0); // 17161F 2E2C38 3A3845 474552 56535F 65626C 767378 888484 9B9690
        var quilltip = new Coat(Stuff.Horn, 0xEBD592, 0xB8A16B, Gloss: 0); // 2E2A34 6F6458 958361 B8A16B D6BD7C EBD592 F6E7AD FCF3C8 FFFBE2
        var spark = new Coat(Stuff.Ember, 0xD4F6FF, Gloss: 0, Glow: .9f); // 3F6FB0 7CC4EE D4F6FF FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 16.94f, -16.08f), V(0, 19.08f, -11.52f), V(0, 21.33f, -4.02f), V(0, 21.28f, 4.02f), V(0, 20.66f, 10.18f)], [2.77f, 6.68f, 8.07f, 6.91f, 5.07f], [2.89f, 6.27f, 7.72f, 6.51f, 5.07f], stormfur); // quill.py:24 statling, painted there
        s.Loft([V(0, 26.22f, 11.09f), V(0, 26.82f, 13.94f), V(0, 26.44f, 17.7f), V(0, 24.75f, 21.96f), V(0, 23.48f, 25.76f), V(0, 23.18f, 27.5f)], [5.09f, 6.16f, 5.76f, 4.02f, 3.08f, 2.01f], [5.09f, 6.03f, 5.63f, 4.02f, 3.08f, 2.01f], stormfur, sq: 2.2f); // quill.py:27 statling, painted there
        s.Loft([V(2.77f, 28.91f, 18.33f), V(4.16f, 28.56f, 19.94f), V(3.27f, 27.42f, 21.85f)], [.54f, .67f, .2f], [.4f, .47f, .13f], stormfur).Light(.16f).Pair(); // quill.py:30 statling
        s.Use("q00");
        s.Loft([V(-4.64f, 20.28f, -12.73f), V(-8.88f, 23.21f, -20.87f), V(-13.11f, 22.44f, -29.01f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(.15f, 23.29f, -12.73f), V(.05f, 27.78f, -23.19f), V(-.04f, 27.98f, -33.65f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(4.47f, 20.64f, -12.73f), V(8.82f, 23.72f, -20.79f), V(13.18f, 23.09f, -28.84f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q01");
        s.Loft([V(-2.82f, 22.46f, -12.73f), V(-5.38f, 26.73f, -22.1f), V(-7.95f, 27.01f, -31.48f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(2.75f, 22.5f, -12.73f), V(5.37f, 26.13f, -22.22f), V(7.98f, 25.76f, -31.71f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q10");
        s.Loft([V(-6.12f, 21.34f, -8.71f), V(-11.24f, 25.36f, -18.66f), V(-16.36f, 24.85f, -28.62f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(-1.83f, 25.49f, -8.71f), V(-4.04f, 31.8f, -20.95f), V(-6.26f, 32.92f, -33.2f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(4.26f, 24.18f, -8.71f), V(8.95f, 29.9f, -19.44f), V(13.64f, 30.75f, -30.16f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q11");
        s.Loft([V(-4.45f, 24.01f, -8.71f), V(-8.64f, 29.56f, -19.69f), V(-12.83f, 30.25f, -30.67f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(1.76f, 25.5f, -8.71f), V(3.46f, 32.16f, -20.93f), V(5.15f, 33.63f, -33.15f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(6.09f, 21.44f, -8.71f), V(11.47f, 25.09f, -18.58f), V(16.85f, 24.2f, -28.46f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q20");
        s.Loft([V(-6.64f, 23.83f, -4.02f), V(-12.13f, 28.85f, -15.1f), V(-17.62f, 28.81f, -26.19f)], [1.39f, 1.74f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(-1.63f, 28.01f, -4.02f), V(-3.8f, 36.35f, -17.07f), V(-5.96f, 38.97f, -30.12f)], [1.39f, 1.74f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(4.94f, 26.28f, -4.02f), V(9.65f, 33.43f, -15.82f), V(14.37f, 35.2f, -27.62f)], [1.39f, 1.74f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q21");
        s.Loft([V(-4.74f, 26.46f, -4.02f), V(-9.49f, 33.14f, -15.97f), V(-14.24f, 34.44f, -27.92f)], [1.39f, 1.74f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(1.86f, 27.96f, -4.02f), V(3.96f, 36.93f, -16.8f), V(6.05f, 40.17f, -29.57f)], [1.39f, 1.74f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(6.59f, 23.96f, -4.02f), V(12.15f, 28.19f, -15.22f), V(17.7f, 27.38f, -26.41f)], [1.39f, 1.74f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q30");
        s.Loft([V(-5.62f, 24.25f, 1.61f), V(-10.68f, 29.2f, -8.56f), V(-15.75f, 29.49f, -18.73f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(-.13f, 27.4f, 1.61f), V(-.08f, 36.65f, -10.07f), V(-.02f, 40.53f, -21.76f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(5.8f, 23.91f, 1.61f), V(10.81f, 28.67f, -8.64f), V(15.82f, 28.78f, -18.88f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q31");
        s.Loft([V(-3.19f, 26.59f, 1.61f), V(-6.88f, 33.86f, -9.38f), V(-10.56f, 36.11f, -20.38f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(3.02f, 26.68f, 1.61f), V(6.59f, 34.66f, -9.09f), V(10.16f, 37.62f, -19.78f)], [1.34f, 1.68f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q40");
        s.Loft([V(-4.41f, 24.3f, 6.16f), V(-8.14f, 28.48f, -1.63f), V(-11.87f, 29.08f, -9.42f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(.22f, 26.4f, 6.16f), V(.55f, 33.83f, -2.29f), V(.88f, 37.25f, -10.75f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(4.33f, 24.4f, 6.16f), V(7.58f, 28.6f, -1.84f), V(10.83f, 29.22f, -9.84f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q41");
        s.Loft([V(-2.5f, 25.83f, 6.16f), V(-4.74f, 31.92f, -2.07f), V(-6.98f, 34.21f, -10.3f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Loft([V(2.45f, 25.85f, 6.16f), V(4.59f, 32.19f, -1.97f), V(6.72f, 34.71f, -10.11f)], [1.23f, 1.54f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("q50");
        s.Loft([V(-2.57f, 24.54f, 9.65f), V(-4.56f, 28.26f, 4.32f), V(-6.54f, 29.5f, -1.01f)], [1.07f, 1.34f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Loft([V(2.76f, 24.42f, 9.65f), V(4.66f, 28.48f, 4.46f), V(6.57f, 30.06f, -.72f)], [1.07f, 1.34f, .13f], null, lance, up: V(0, .3f, 1)).Light(-.02f); // quill.py:35 quill, painted there
        s.Use("q51");
        s.Loft([V(-.22f, 25.32f, 9.65f), V(-.12f, 30.36f, 4.06f), V(-.01f, 32.72f, -1.53f)], [1.07f, 1.34f, .13f], null, lance, up: V(0, .3f, 1)).Light(.03f); // quill.py:35 quill, painted there
        s.Use("crest2");
        s.Loft([V(2.14f, 31.27f, 16.27f), V(5.12f, 35.31f, 12.38f), V(8.09f, 37.07f, 8.48f)], [.69f, .86f, .13f], null, lance, up: V(0, .3f, 1)).Light(.05f).Pair(); // quill.py:35 quill, painted there
        s.Loft([V(1.01f, 31.23f, 16.61f), V(2.86f, 36.42f, 11.45f), V(4.72f, 38.93f, 6.29f)], [.69f, .86f, .13f], null, lance, up: V(0, .3f, 1)).Light(.05f).Pair(); // quill.py:35 quill, painted there
        s.Use("crest0");
        s.Loft([V(0, 31.2f, 16.91f), V(0, 38.58f, 11.88f), V(0, 42.88f, 6.85f)], [.69f, .86f, .13f], null, lance, up: V(0, .3f, 1)).Light(.05f); // quill.py:35 quill, painted there
        s.Use("tail");
        s.Loft([V(1.07f, 16.94f, -15.01f), V(2.18f, 17.17f, -18.97f), V(3.29f, 15.75f, -22.93f)], [.91f, 1.14f, .13f], null, lance, up: V(0, .3f, 1)).Pair(); // quill.py:35 quill, painted there
        s.Loft([V(0, 16.94f, -15.01f), V(0, 17.15f, -19.12f), V(0, 15.71f, -23.22f)], [.91f, 1.14f, .13f], null, lance, up: V(0, .3f, 1)); // quill.py:35 quill, painted there
        s.Use("leg-1True");
        s.Loft([V(-4.1f, 19.69f, 7.5f), V(-4.77f, 14.43f, 6.68f), V(-5.43f, 9.97f, 5.85f), V(-5.53f, 5.86f, 6.95f), V(-5.63f, 2.28f, 7.37f)], [3.08f, 3.08f, 2.28f, 1.81f, 1.88f], [3.62f, 3.48f, 2.55f, 1.88f, 1.88f], stormfur, up: V(0, 0, 1)).Light(-.02f); // quill.py:51 statling
        s.Loft([V(-5.63f, 1.88f, 6.03f), V(-5.63f, 1.94f, 8.58f), V(-5.63f, 1.21f, 10.59f)], [2.01f, 2.48f, 1.61f], [1.47f, 1.68f, .94f], pads).Light(.02f); // quill.py:51 statling
        s.Use("leg-1False");
        s.Loft([V(5.07f, 17.21f, -8.31f), V(5.76f, 12.59f, -6.75f), V(6.45f, 8.78f, -5.2f), V(6.56f, 5.61f, -8.94f), V(6.7f, 2.28f, -7.64f)], [3.89f, 4.02f, 2.68f, 1.81f, 2.01f], [5.09f, 4.96f, 3.08f, 2.01f, 2.01f], stormfur, up: V(0, 0, 1)).Light(-.02f).Pair(); // quill.py:51 statling
        s.Loft([V(6.7f, 1.88f, -8.98f), V(6.7f, 1.94f, -6.43f), V(6.7f, 1.21f, -4.42f)], [2.01f, 2.48f, 1.61f], [1.47f, 1.68f, .94f], pads).Light(.02f).Pair(); // quill.py:51 statling
        s.Use("leg1True");
        s.Loft([V(4.1f, 19.69f, 7.5f), V(4.77f, 14.43f, 7.17f), V(5.43f, 9.97f, 6.83f), V(5.53f, 5.86f, 8.37f), V(5.63f, 2.28f, 9.25f)], [3.08f, 3.08f, 2.28f, 1.81f, 1.88f], [3.62f, 3.48f, 2.55f, 1.88f, 1.88f], stormfur, up: V(0, 0, 1)).Light(-.02f); // quill.py:51 statling
        s.Loft([V(5.63f, 1.88f, 7.91f), V(5.63f, 1.94f, 10.45f), V(5.63f, 1.21f, 12.46f)], [2.01f, 2.48f, 1.61f], [1.47f, 1.68f, .94f], pads).Light(.02f); // quill.py:51 statling
        s.Use("leg1False");
        s.Use("spark");
        s.Loft([V(-5.96f, 38.97f, -30.12f), V(-6.44f, 40.38f, -28.64f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-6.44f, 40.38f, -28.64f), V(-7.39f, 39.3f, -28.12f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-7.39f, 39.3f, -28.12f), V(-7.04f, 39.59f, -26.63f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-7.04f, 39.59f, -26.63f), V(-9.49f, 40.8f, -25.82f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-9.49f, 40.8f, -25.82f), V(-7.97f, 39.11f, -24.83f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-7.97f, 39.11f, -24.83f), V(-8.65f, 39.35f, -23.69f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-8.65f, 39.35f, -23.69f), V(-9.66f, 38.5f, -22.82f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-9.66f, 38.5f, -22.82f), V(-11.27f, 37.38f, -21.68f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-11.27f, 37.38f, -21.68f), V(-10.56f, 36.11f, -20.38f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-12.83f, 30.25f, -30.67f), V(-9.9f, 32.95f, -30.04f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-9.9f, 32.95f, -30.04f), V(-5.57f, 34.67f, -31.48f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-5.57f, 34.67f, -31.48f), V(-5.21f, 29.52f, -30.58f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-5.21f, 29.52f, -30.58f), V(.84f, 32.28f, -30.06f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(.84f, 32.28f, -30.06f), V(-1.78f, 32.66f, -31.08f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(-1.78f, 32.66f, -31.08f), V(8.21f, 33.91f, -29.6f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(8.21f, 33.91f, -29.6f), V(7.65f, 33.02f, -29.77f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(7.65f, 33.02f, -29.77f), V(10.04f, 30.39f, -30.31f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Loft([V(10.04f, 30.39f, -30.31f), V(13.64f, 30.75f, -30.16f)], [.46f, .46f], null, spark, up: V(0, .01f, 1)).Light(.5f); // quill.py:17 arc
        s.Use("rest");
        s.Alone(s.Ball(V(0, 24.12f, 27.59f), V(2.28f, 1.68f, 1.41f), snout)); // quill.py:28 statling
        s.Alone(s.Loft([V(-1.64f, 21.59f, 25.69f), V(0, 21.14f, 26.41f), V(1.64f, 21.59f, 25.69f)], [.2f, .43f, .2f], [.2f, .27f, .2f], eye).Light(-.2f)); // quill.py:28 statling
        s.Alone(s.Ball(V(4.22f, 26.56f, 19.67f), V(1.66f, 1.66f, 1.66f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(4.56f, 26.59f, 19.99f), V(1.42f, 1.33f, 1.42f), ice_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.85f, 26.6f, 20.38f), V(1.05f, 1.14f, 1.05f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.19f, 27.43f, 20.73f), V(.46f, .46f, .46f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(3.78f, 29.32f, 15.46f), V(5.42f, 31.1f, 15.38f), V(6.05f, 32.13f, 15.23f)], [1.88f, 2.08f, .67f], [.94f, .94f, .4f], stormfur, up: V(0, .1f, 1.01f)).Light(.06f).Pair()); // quill.py:31 statling, painted there
        s.Alone(s.Loft([V(-6.9f, 1.34f, 10.18f), V(-7.1f, 1.27f, 11.66f), V(-7.17f, .4f, 12.86f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(-5.63f, 1.34f, 10.18f), V(-5.63f, 1.27f, 11.66f), V(-5.63f, .4f, 12.86f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(-4.35f, 1.34f, 10.18f), V(-4.15f, 1.27f, 11.66f), V(-4.09f, .4f, 12.86f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(7.97f, 1.34f, -4.82f), V(8.17f, 1.27f, -3.35f), V(8.24f, .4f, -2.14f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f).Pair()); // quill.py:52 statling
        s.Alone(s.Loft([V(6.7f, 1.34f, -4.82f), V(6.7f, 1.27f, -3.35f), V(6.7f, .4f, -2.14f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f).Pair()); // quill.py:52 statling
        s.Alone(s.Loft([V(5.43f, 1.34f, -4.82f), V(5.23f, 1.27f, -3.35f), V(5.16f, .4f, -2.14f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f).Pair()); // quill.py:52 statling
        s.Alone(s.Loft([V(4.36f, 1.34f, 12.06f), V(4.15f, 1.27f, 13.53f), V(4.09f, .4f, 14.74f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(5.63f, 1.34f, 12.06f), V(5.63f, 1.27f, 13.53f), V(5.63f, .4f, 14.74f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f)); // quill.py:52 statling
        s.Alone(s.Loft([V(6.9f, 1.34f, 12.06f), V(7.1f, 1.27f, 13.53f), V(7.17f, .4f, 14.74f)], [.56f, .32f, .08f], null, quilltip).Light(-.12f)); // quill.py:52 statling
    }
}
