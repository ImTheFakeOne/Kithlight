using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Rimekit
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(14)] public static void Make(Sculpt s)
    {
        var rime = new Coat(Stuff.Crystal, 0x90AEBF, 0x4F6D8A, Gloss: 0); // 141A2C 28364E 3A4F6B 4F6D8A 6D8DA6 90AEBF B5CDD6 D8E8E8 F2F9F4
        var rimebelly = new Coat(Stuff.Crystal, 0xBAD0D6, 0x7895AB, Gloss: 0); // 1B2236 3C4C66 58718C 7895AB 9AB4C2 BAD0D6 D5E5E5 EAF3EF FAFCF6
        var rimepit = new Coat(Stuff.Crystal, 0x141C30, 0x0C1222, Gloss: 0); // 090D1A 0C1222 141C30 1E2A42
        var rimeeye = new Coat(Stuff.Ember, 0x99EAEF, Gloss: 0, Glow: .9f); // 0D1C30 2F8FAE 5EC4D6 99EAEF D8FFF8
        var rimedeep = new Coat(Stuff.Crystal, 0x336186, 0x203E60, Gloss: 0); // 0D1326 16243F 1B304F 203E60 274E73 336186 44799A 5F93AD 7FB0C0
        var ice = new Coat(Stuff.Crystal, 0xA3DBE3, 0x5EA8C3, Gloss: .45f); // 17304C 2F6488 4387A8 5EA8C3 80C4D5 A3DBE3 C5ECEE E3F8F7 FFFFFF

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 12.2f, -10.4f), V(0, 13, -8), V(0, 12.8f, -3.5f), V(0, 12.7f, 1.5f), V(0, 13.2f, 5.6f), V(0, 13.6f, 8.4f)], [1.8f, 4.3f, 4.2f, 4.5f, 4.2f, 2.6f], [2.2f, 5, 4.5f, 5.2f, 5.2f, 3.6f], rime); // rimekit.py:19 rimekit, painted there
        s.Loft([V(0, 14, 5.4f), V(-.08f, 16.88f, 7.45f), V(-.2f, 19.24f, 9.42f)], [4, 3.9f, 3.9f], [5, 4.5f, 4], rime, up: V(0, .7f, -.7f)); // rimekit.py:22 rimekit, painted there
        s.Loft([V(3, 15.86f, 5.6f), V(3, 13, 5.8f), V(3.18f, 6.37f, 3.98f)], [2.02f, 2.51f, 1.86f], [2.43f, 3.24f, 2.19f], rime, up: V(0, 0, 1)).Light(.02f).Pair(); // anatomy.py:34 foreleg, painted there
        s.Loft([V(2.7f, 16.32f, -7.2f), V(2.7f, 12.24f, -7.2f), V(3.02f, 6.8f, -3.66f)], [1.96f, 2.61f, 1.67f], [2.9f, 3.77f, 2.17f], rime, up: V(0, 0, 1)).Light(.02f).Pair(); // anatomy.py:39 hindleg, painted there
        s.Use("head");
        s.Loft([V(-.28f, 18.96f, 5.88f), V(-.35f, 20.23f, 7.71f), V(-.36f, 21.2f, 10.46f), V(-.27f, 21.11f, 13.18f), V(-.15f, 20.4f, 15.04f), V(-.1f, 20.27f, 16.14f)], [2.6f, 4.6f, 5, 3.9f, 2.1f, 1.1f], [2.2f, 3.9f, 4, 3.1f, 1.7f, 1], rime); // rimekit.py:25 rimekit, painted there
        s.Ball(V(1.03f, 19.65f, 15.28f), V(1.22f, 1.02f, 1.25f), rimebelly).Light(.04f).Pair(); // rimekit.py:26 rimekit
        s.Loft([V(-1.45f, 22.79f, 13.13f), V(-3.39f, 22.84f, 12.41f), V(-5.11f, 21.55f, 10.94f)], [.35f, .5f, .3f], [.32f, .42f, .3f], rime).Light(.1f); // rimekit.py:31 rimekit
        s.Loft([V(.56f, 22.99f, 13.07f), V(2.41f, 23.39f, 12.24f), V(4.25f, 22.45f, 10.66f)], [.35f, .5f, .3f], [.32f, .42f, .3f], rime).Light(.1f); // rimekit.py:31 rimekit
        s.Use("eye-1.013.68");
        s.Loft([V(-1.14f, 22.17f, 14.22f), V(-1.73f, 22.07f, 14.01f), V(-2.31f, 21.96f, 13.79f), V(-2.9f, 21.85f, 13.58f), V(-3.49f, 21.74f, 13.36f), V(-4.08f, 21.64f, 13.15f), V(-4.66f, 21.53f, 12.93f)], [0, .6f, .75f, .8f, .75f, .6f, 0], [0, 1.22f, 1.54f, 1.64f, 1.54f, 1.22f, 0], rimepit, up: V(-.04f, .93f, -.37f)); // anatomy.py:12 lambda
        s.Use("ruff-1");
        s.Loft([V(-3.66f, 20.52f, 10.91f), V(-5.84f, 19.27f, 10.69f), V(-7.92f, 17.64f, 9.92f)], [1.2f, 1.5f, .12f], [.67f, .67f, .1f], rimebelly, up: V(-.74f, .14f, .65f)).Light(-.02f); // anatomy.py:8 lock
        s.Loft([V(-3.55f, 19.45f, 11.23f), V(-5.36f, 17.72f, 11.38f), V(-7, 15.5f, 11.05f)], [1.36f, 1.7f, .12f], [.76f, .76f, .1f], rimebelly, up: V(-.74f, .14f, .65f)).Light(-.02f); // anatomy.py:8 lock
        s.Loft([V(-3.46f, 18.6f, 11.5f), V(-4.34f, 16.77f, 12.2f), V(-4.83f, 14.43f, 12.56f)], [1.28f, 1.6f, .12f], [.72f, .72f, .1f], rimebelly, up: V(-.74f, .14f, .65f)).Light(-.02f); // anatomy.py:8 lock
        s.Use("eye1.013.53");
        s.Loft([V(4.01f, 22.02f, 12.8f), V(3.42f, 22.13f, 13), V(2.83f, 22.23f, 13.2f), V(2.24f, 22.33f, 13.41f), V(1.65f, 22.44f, 13.61f), V(1.05f, 22.54f, 13.81f), V(.46f, 22.65f, 14.01f)], [0, .6f, .75f, .8f, .75f, .6f, 0], [0, 1.22f, 1.54f, 1.64f, 1.54f, 1.22f, 0], rimepit, up: V(.01f, .9f, -.43f)); // anatomy.py:12 lambda
        s.Use("ruff1");
        s.Loft([V(3.03f, 21.16f, 10.71f), V(5.39f, 20.34f, 10.36f), V(7.69f, 19.14f, 9.46f)], [1.2f, 1.5f, .12f], [.67f, .67f, .1f], rimebelly, up: V(.76f, .29f, .61f)).Light(-.02f); // anatomy.py:8 lock
        s.Loft([V(3.14f, 20.09f, 11.04f), V(5.26f, 18.74f, 11.06f), V(7.26f, 16.87f, 10.63f)], [1.36f, 1.7f, .12f], [.76f, .76f, .1f], rimebelly, up: V(.76f, .29f, .61f)).Light(-.02f); // anatomy.py:8 lock
        s.Loft([V(3.23f, 19.24f, 11.3f), V(4.48f, 17.61f, 11.94f), V(5.42f, 15.41f, 12.25f)], [1.28f, 1.6f, .12f], [.72f, .72f, .1f], rimebelly, up: V(.76f, .29f, .61f)).Light(-.02f); // anatomy.py:8 lock
        s.Use("fore-1.0");
        s.Loft([V(-3.18f, 7.15f, 3.66f), V(-3.14f, 4.49f, 4.51f), V(-3.1f, 2.6f, 4.85f), V(-3.1f, .81f, 5.5f)], [1.81f, 1.65f, 1.39f, 1.46f], [2.11f, 1.78f, 1.46f, 1.54f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("p-1True");
        s.Ball(V(-3.06f, 1.33f, 5.18f), V(2.08f, 1.55f, 2.15f), rimedeep).Light(.06f); // anatomy.py:21 paw
        s.Use("p-1Truet0");
        s.Ball(V(-4.87f, .95f, 6.59f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p-1Truet1");
        s.Ball(V(-3.84f, .95f, 7.09f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p-1Truet2");
        s.Ball(V(-2.76f, .95f, 7.22f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p-1Truet3");
        s.Ball(V(-1.64f, .95f, 6.97f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("hind-1.0");
        s.Loft([V(-3.02f, 7.62f, -3.66f), V(-3.1f, 5.3f, -6.7f), V(-3.16f, 4.08f, -9.19f)], [1.67f, 1.38f, 1.04f], [2.17f, 1.59f, 1.16f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(-3.16f, 4.28f, -9.39f), V(-3.23f, 2.04f, -7.97f), V(-3.3f, .73f, -6.2f)], [1.07f, 1.01f, 1.28f], [1.23f, 1.1f, 1.3f], rime, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("p-1False");
        s.Ball(V(-3.26f, 1.24f, -6.5f), V(1.93f, 1.44f, 2), rimedeep).Light(.06f); // anatomy.py:21 paw
        s.Use("p-1Falset0");
        s.Ball(V(-4.94f, .88f, -5.19f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p-1Falset1");
        s.Ball(V(-3.98f, .88f, -4.72f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p-1Falset2");
        s.Ball(V(-2.98f, .88f, -4.6f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p-1Falset3");
        s.Ball(V(-1.94f, .88f, -4.83f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("fore1.0");
        s.Loft([V(3.18f, 7.15f, 3.98f), V(3.14f, 4.49f, 5.47f), V(3.1f, 2.6f, 6.45f), V(3.1f, .81f, 7.1f)], [1.81f, 1.65f, 1.39f, 1.46f], [2.11f, 1.78f, 1.46f, 1.54f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("p1True");
        s.Ball(V(3.06f, 1.33f, 6.78f), V(2.08f, 1.55f, 2.15f), rimedeep).Light(.06f); // anatomy.py:21 paw
        s.Use("p1Truet0");
        s.Ball(V(1.64f, .95f, 8.57f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p1Truet1");
        s.Ball(V(2.76f, .95f, 8.82f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p1Truet2");
        s.Ball(V(3.84f, .95f, 8.69f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p1Truet3");
        s.Ball(V(4.87f, .95f, 8.19f), V(.74f, .9f, 1.07f), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("hind1.0");
        s.Loft([V(3.02f, 7.62f, -3.66f), V(3.1f, 5.3f, -7.75f), V(3.16f, 4.08f, -11.09f)], [1.67f, 1.38f, 1.04f], [2.17f, 1.59f, 1.16f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(3.16f, 4.28f, -11.29f), V(3.23f, 2.04f, -9.87f), V(3.3f, .73f, -8.1f)], [1.07f, 1.01f, 1.28f], [1.23f, 1.1f, 1.3f], rime, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("p1False");
        s.Ball(V(3.26f, 1.24f, -8.4f), V(1.93f, 1.44f, 2), rimedeep).Light(.06f); // anatomy.py:21 paw
        s.Use("p1Falset0");
        s.Ball(V(1.94f, .88f, -6.73f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p1Falset1");
        s.Ball(V(2.98f, .88f, -6.5f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p1Falset2");
        s.Ball(V(3.98f, .88f, -6.62f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("p1Falset3");
        s.Ball(V(4.94f, .88f, -7.09f), V(.69f, .84f, 1), rimedeep).Light(.1f); // anatomy.py:23 paw
        s.Use("rest");
        s.Alone(s.Ball(V(.03f, 18.46f, 14.82f), V(1.25f, .85f, 1.35f), rimebelly).Light(-.06f)); // rimekit.py:27 rimekit
        s.Alone(s.Loft([V(-.2f, 21.08f, 15.54f), V(-.17f, 21.01f, 16.26f), V(-.1f, 20.4f, 16.57f)], [.95f, .85f, .2f], [.45f, .5f, .2f], rimepit).Light(.25f)); // rimekit.py:27 rimekit
        s.Alone(s.Loft([V(-1.86f, 21.99f, 14.63f), V(-2.28f, 21.91f, 14.48f), V(-2.69f, 21.84f, 14.32f), V(-3.1f, 21.76f, 14.17f), V(-3.52f, 21.68f, 14.02f), V(-3.93f, 21.61f, 13.87f), V(-4.34f, 21.53f, 13.72f)], [0, .42f, .53f, .56f, .53f, .42f, 0], [0, .74f, .93f, .99f, .93f, .74f, 0], rimeeye, up: V(-.04f, .93f, -.37f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(-3.22f, 21.12f, 14.82f), V(-3.25f, 21.89f, 14.52f), V(-3.29f, 22.66f, 14.22f)], [.05f, .4f, .05f], null, rimepit, up: V(.93f, .17f, .34f))); // anatomy.py:18 eye
        s.Alone(s.Loft([V(-1.9f, 21.46f, 14.31f), V(-1.69f, 20.62f, 15.15f)], [.22f, .12f], null, rimedeep).Light(-.05f)); // rimekit.py:32 rimekit
        s.Alone(s.Loft([V(-3.91f, 22.5f, 9), V(-5.37f, 24.55f, 8.13f), V(-6.75f, 26.54f, 7.05f)], [2.3f, 1.75f, .25f], [1, .75f, .2f], rime, up: V(0, .2f, 1)).Light(-.04f)); // rimekit.py:35 rimekit
        s.Alone(s.Loft([V(-3.91f, 23.24f, 9.81f), V(-5.37f, 24.75f, 8.8f), V(-6.75f, 25.67f, 7.16f)], [1.5f, 1.15f, .12f], [.35f, .3f, .1f], rimedeep).Light(-.03f)); // rimekit.py:36 rimekit
        s.Alone(s.Loft([V(-6.75f, 25.34f, 7.05f), V(-7, 27.14f, 6.85f), V(-7.89f, 28.54f, 6.35f)], [.55f, .42f, .08f], null, rimedeep).Light(.02f)); // rimekit.py:37 rimekit
        s.Alone(s.Loft([V(3.69f, 22.07f, 13.58f), V(3.27f, 22.14f, 13.72f), V(2.85f, 22.22f, 13.87f), V(2.44f, 22.29f, 14.01f), V(2.02f, 22.36f, 14.15f), V(1.6f, 22.44f, 14.29f), V(1.19f, 22.51f, 14.44f)], [0, .42f, .53f, .56f, .53f, .42f, 0], [0, .74f, .93f, .99f, .93f, .74f, 0], rimeeye, up: V(.01f, .9f, -.43f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(2.57f, 21.7f, 14.7f), V(2.58f, 22.45f, 14.35f), V(2.59f, 23.2f, 13.99f)], [.05f, .4f, .05f], null, rimepit, up: V(.93f, -.16f, -.32f))); // anatomy.py:18 eye
        s.Alone(s.Loft([V(1.33f, 21.77f, 14.21f), V(1.32f, 20.91f, 15.06f)], [.22f, .12f], null, rimedeep).Light(-.05f)); // rimekit.py:32 rimekit
        s.Alone(s.Loft([V(2.78f, 23.14f, 8.81f), V(3.77f, 25.42f, 7.86f), V(4.69f, 27.64f, 6.71f)], [2.3f, 1.75f, .25f], [1, .75f, .2f], rime, up: V(0, .2f, 1)).Light(-.04f)); // rimekit.py:35 rimekit
        s.Alone(s.Loft([V(2.78f, 23.89f, 9.61f), V(3.77f, 25.63f, 8.53f), V(4.69f, 26.77f, 6.82f)], [1.5f, 1.15f, .12f], [.35f, .3f, .1f], rimedeep).Light(-.03f)); // rimekit.py:36 rimekit
        s.Alone(s.Loft([V(4.69f, 26.44f, 6.71f), V(4.94f, 28.24f, 6.51f), V(5.82f, 29.64f, 6.01f)], [.55f, .42f, .08f], null, rimedeep).Light(.02f)); // rimekit.py:37 rimekit
        s.Alone(s.Loft([V(-4.95f, .78f, 7.31f), V(-5.04f, .56f, 8), V(-5.08f, .09f, 8.38f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-3.92f, .78f, 7.81f), V(-4.01f, .56f, 8.5f), V(-4.05f, .09f, 8.88f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-2.85f, .78f, 7.94f), V(-2.93f, .56f, 8.62f), V(-2.98f, .09f, 9.01f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-1.73f, .78f, 7.7f), V(-1.81f, .56f, 8.38f), V(-1.86f, .09f, 8.77f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-5.03f, .72f, -4.51f), V(-5.1f, .52f, -3.88f), V(-5.14f, .08f, -3.52f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-4.07f, .72f, -4.05f), V(-4.14f, .52f, -3.41f), V(-4.18f, .08f, -3.06f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-3.06f, .72f, -3.93f), V(-3.14f, .52f, -3.29f), V(-3.18f, .08f, -2.94f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-2.02f, .72f, -4.15f), V(-2.1f, .52f, -3.52f), V(-2.14f, .08f, -3.16f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(1.73f, .78f, 9.3f), V(1.81f, .56f, 9.98f), V(1.86f, .09f, 10.37f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(2.85f, .78f, 9.54f), V(2.93f, .56f, 10.22f), V(2.98f, .09f, 10.61f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(3.92f, .78f, 9.41f), V(4.01f, .56f, 10.1f), V(4.05f, .09f, 10.48f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(4.95f, .78f, 8.91f), V(5.04f, .56f, 9.6f), V(5.08f, .09f, 9.98f)], [.34f, .19f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(2.02f, .72f, -6.05f), V(2.1f, .52f, -5.42f), V(2.14f, .08f, -5.06f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(3.06f, .72f, -5.83f), V(3.14f, .52f, -5.19f), V(3.18f, .08f, -4.84f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(4.07f, .72f, -5.95f), V(4.14f, .52f, -5.31f), V(4.18f, .08f, -4.96f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(5.03f, .72f, -6.41f), V(5.1f, .52f, -5.78f), V(5.14f, .08f, -5.42f)], [.32f, .18f, .03f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(0, 14.2f, -9.2f), V(0, 14.8f, -13), V(0, 17.8f, -15.8f), V(-1.02f, 22, -16.2f), V(-1.22f, 25, -14.4f)], [1.7f, 1.9f, 2.15f, 2.45f, .9f], null, rime, up: V(1, 0, 0)).Light(.02f)); // rimekit.py:54 rimekit, painted there
        s.Alone(s.Loft([V(.42f, 17.45f, 7), V(.7f, 19.6f, 6.3f), V(1.05f, 21.25f, 5)], [.8f, .55f, .06f], null, ice).Light(.02f)); // rimekit.py:57 rimekit
        s.Alone(s.Loft([V(-.36f, 17.43f, 5), V(-.6f, 19.98f, 4.3f), V(-.9f, 22.13f, 3)], [.8f, .55f, .06f], null, ice).Light(.02f)); // rimekit.py:57 rimekit
        s.Alone(s.Loft([V(.36f, 17.16f, 2.8f), V(.6f, 19.49f, 2.1f), V(.9f, 21.36f, .8f)], [.8f, .55f, .06f], null, ice).Light(.02f)); // rimekit.py:57 rimekit
        s.Alone(s.Loft([V(-.3f, 16.89f, .6f), V(-.5f, 19, -.1f), V(-.75f, 20.59f, -1.4f)], [.8f, .55f, .06f], null, ice).Light(.02f)); // rimekit.py:57 rimekit
        s.Alone(s.Loft([V(.3f, 16.6f, -1.8f), V(.5f, 18.53f, -2.5f), V(.75f, 19.9f, -3.8f)], [.8f, .55f, .06f], null, ice).Light(.02f)); // rimekit.py:57 rimekit
        s.Alone(s.Loft([V(-.24f, 16.49f, -4.2f), V(-.4f, 18.19f, -4.9f), V(-.6f, 19.29f, -6.2f)], [.8f, .55f, .06f], null, ice).Light(.02f)); // rimekit.py:57 rimekit
        s.Alone(s.Loft([V(-2.37f, 23.86f, 9.95f), V(-2.62f, 25.46f, 9.65f), V(-2.87f, 26.56f, 8.95f)], [.55f, .4f, .06f], null, ice)); // rimekit.py:58 rimekit
        s.Alone(s.Loft([V(-.2f, 24.71f, 10.04f), V(.05f, 26.56f, 9.74f), V(.3f, 27.91f, 9.04f)], [.55f, .4f, .06f], null, ice)); // rimekit.py:58 rimekit
        s.Alone(s.Loft([V(1.43f, 23.99f, 9.44f), V(1.68f, 25.39f, 9.14f), V(1.93f, 26.29f, 8.44f)], [.55f, .4f, .06f], null, ice)); // rimekit.py:58 rimekit
    }
}
