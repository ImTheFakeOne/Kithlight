using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Rimelynx
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(15)] public static void Make(Sculpt s)
    {
        var rime = new Coat(Stuff.Crystal, 0x90AEBF, 0x4F6D8A, Gloss: 0); // 141A2C 28364E 3A4F6B 4F6D8A 6D8DA6 90AEBF B5CDD6 D8E8E8 F2F9F4
        var rimebelly = new Coat(Stuff.Crystal, 0xBAD0D6, 0x7895AB, Gloss: 0); // 1B2236 3C4C66 58718C 7895AB 9AB4C2 BAD0D6 D5E5E5 EAF3EF FAFCF6
        var rimepit = new Coat(Stuff.Crystal, 0x141C30, 0x0C1222, Gloss: 0); // 090D1A 0C1222 141C30 1E2A42
        var ice = new Coat(Stuff.Crystal, 0xA3DBE3, 0x5EA8C3, Gloss: .45f); // 17304C 2F6488 4387A8 5EA8C3 80C4D5 A3DBE3 C5ECEE E3F8F7 FFFFFF
        var rimeeye = new Coat(Stuff.Ember, 0x99EAEF, Gloss: 0, Glow: .9f); // 0D1C30 2F8FAE 5EC4D6 99EAEF D8FFF8
        var rimedeep = new Coat(Stuff.Crystal, 0x336186, 0x203E60, Gloss: 0); // 0D1326 16243F 1B304F 203E60 274E73 336186 44799A 5F93AD 7FB0C0

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 20.98f, -15.18f), V(0, 22.36f, -12.33f), V(0, 21.34f, -5.52f), V(0, 20.79f, .92f), V(0, 21.34f, 6.62f), V(0, 22.45f, 11.22f)], [2.02f, 4.6f, 3.96f, 4.78f, 4.88f, 3.13f], [2.58f, 5.89f, 4.78f, 6.81f, 7.18f, 4.6f], rime); // rimelynx.py:11 rimelynx, painted there
        s.Loft([V(0, 22.26f, 8.28f), V(-.04f, 25.23f, 12.2f), V(-.1f, 26.02f, 16.23f)], [4.42f, 4.23f, 3.96f], [6.26f, 5.15f, 4.32f], rime, up: V(0, .75f, -.6f)); // rimelynx.py:13 rimelynx, painted there
        s.Loft([V(-3.13f, 28.06f, 9.02f), V(-3.13f, 23, 9.2f), V(-3.32f, 11.27f, 5.34f)], [2.24f, 2.78f, 2.06f], [2.69f, 3.59f, 2.42f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:34 foreleg, painted there
        s.Loft([V(2.76f, 28.52f, 7.73f), V(3.68f, 26.86f, 8.83f), V(4.05f, 23.37f, 9.38f)], [1.1f, 2.12f, 1.84f], [1.29f, 2.39f, 2.21f], rime, up: V(0, 0, 1)).Light(.05f).Pair(); // rimelynx.py:36 rimelynx
        s.Loft([V(2.76f, 26.72f, -11.59f), V(2.76f, 20.04f, -11.59f), V(3.09f, 11.13f, -5.8f)], [2.17f, 2.9f, 1.85f], [3.22f, 4.19f, 2.41f], rime, up: V(0, 0, 1)).Light(.02f).Pair(); // anatomy.py:39 hindleg, painted there
        s.Loft([V(3.13f, 28.06f, 9.02f), V(3.13f, 23, 9.2f), V(3.32f, 11.27f, 6)], [2.24f, 2.78f, 2.06f], [2.69f, 3.59f, 2.42f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:34 foreleg, painted there
        s.Use("head");
        s.Loft([V(-.13f, 26, 13.23f), V(-.16f, 27.04f, 15.38f), V(-.15f, 27.43f, 18.55f), V(-.12f, 27.16f, 21.13f), V(-.08f, 26.57f, 23.19f), V(-.05f, 26.32f, 24.51f)], [2.21f, 3.77f, 4.14f, 3.13f, 2.02f, 1.1f], [2.02f, 3.22f, 3.22f, 2.67f, 1.66f, .92f], rime); // rimelynx.py:17 rimelynx, painted there
        s.Ball(V(1.11f, 25.68f, 23.45f), V(1.33f, 1.01f, 1.47f), rimebelly).Light(.02f).Pair(); // rimelynx.py:18 rimelynx
        s.Loft([V(-.88f, 28.78f, 22.49f), V(-2.98f, 29.61f, 21.09f), V(-5.16f, 29.27f, 18.6f)], [.41f, .69f, .32f], [.39f, .57f, .32f], rime).Light(.02f); // rimelynx.py:24 rimelynx
        s.Loft([V(.49f, 28.85f, 22.48f), V(2.49f, 29.88f, 21.04f), V(4.64f, 29.75f, 18.52f)], [.41f, .69f, .32f], [.39f, .57f, .32f], rime).Light(.02f); // rimelynx.py:24 rimelynx
        s.Use("eye-1.023.42");
        s.Loft([V(-1.23f, 28.67f, 22.07f), V(-1.75f, 28.48f, 21.87f), V(-2.26f, 28.29f, 21.66f), V(-2.78f, 28.09f, 21.45f), V(-3.29f, 27.9f, 21.25f), V(-3.81f, 27.71f, 21.04f), V(-4.33f, 27.52f, 20.83f)], [0, .55f, .7f, .74f, .7f, .55f, 0], [0, 1.13f, 1.43f, 1.52f, 1.43f, 1.13f, 0], rimepit, up: V(-.21f, .92f, -.33f)); // anatomy.py:12 lambda
        s.Use("ruff-1");
        s.Loft([V(-3.48f, 27.53f, 18.07f), V(-5.63f, 26.81f, 16.87f), V(-7.65f, 25.88f, 14.87f)], [1.27f, 1.59f, .11f], [.71f, .71f, .09f], rimebelly, up: V(-.74f, .09f, .66f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(-3.42f, 26.41f, 18.25f), V(-5.63f, 24.92f, 17.49f), V(-7.73f, 23.05f, 16.02f)], [1.44f, 1.8f, .11f], [.81f, .81f, .09f], rimebelly, up: V(-.74f, .09f, .66f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(-3.36f, 25.28f, 18.43f), V(-4.92f, 23.1f, 18.3f), V(-6.21f, 20.38f, 17.61f)], [1.44f, 1.8f, .11f], [.81f, .81f, .09f], rimebelly, up: V(-.74f, .09f, .66f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(-3.32f, 24.38f, 18.58f), V(-3.73f, 21.97f, 19.21f), V(-3.61f, 18.96f, 19.45f)], [1.27f, 1.59f, .11f], [.71f, .71f, .09f], rimebelly, up: V(-.74f, .09f, .66f)).Light(-.05f); // anatomy.py:8 lock
        s.Use("fore-1.0");
        s.Loft([V(-3.32f, 12.65f, 5.34f), V(-3.22f, 7.94f, 6.69f), V(-3.13f, 4.6f, 7.13f), V(-3.13f, .9f, 8.28f)], [2.01f, 1.83f, 1.54f, 1.61f], [2.33f, 1.97f, 1.61f, 1.7f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("p-1True");
        s.Ball(V(-3.09f, 1.54f, 7.91f), V(2.4f, 1.79f, 2.48f), rimedeep).Light(.05f); // anatomy.py:21 paw
        s.Use("p-1Truet0");
        s.Ball(V(-5.14f, 1.09f, 9.58f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p-1Truet1");
        s.Ball(V(-3.94f, 1.09f, 10.13f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p-1Truet2");
        s.Ball(V(-2.7f, 1.09f, 10.25f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p-1Truet3");
        s.Ball(V(-1.41f, 1.09f, 9.95f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("hind-1.0");
        s.Loft([V(-3.09f, 12.47f, -5.8f), V(-3.15f, 8.68f, -10.67f), V(-3.2f, 6.68f, -14.65f)], [1.85f, 1.53f, 1.16f], [2.41f, 1.77f, 1.29f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(-3.2f, 6.86f, -14.83f), V(-3.26f, 3.34f, -12.65f), V(-3.31f, .81f, -9.75f)], [1.19f, 1.13f, 1.42f], [1.37f, 1.22f, 1.45f], rime, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("p-1False");
        s.Ball(V(-3.28f, 1.43f, -10.1f), V(2.22f, 1.66f, 2.3f), rimedeep).Light(.05f); // anatomy.py:21 paw
        s.Use("p-1Falset0");
        s.Ball(V(-5.18f, 1.01f, -8.55f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p-1Falset1");
        s.Ball(V(-4.07f, 1.01f, -8.04f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p-1Falset2");
        s.Ball(V(-2.91f, 1.01f, -7.92f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p-1Falset3");
        s.Ball(V(-1.72f, 1.01f, -8.21f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("eye1.023.37");
        s.Loft([V(4.02f, 27.78f, 20.82f), V(3.5f, 27.97f, 21.01f), V(2.98f, 28.16f, 21.21f), V(2.46f, 28.35f, 21.4f), V(1.94f, 28.53f, 21.6f), V(1.42f, 28.72f, 21.79f), V(.9f, 28.91f, 21.99f)], [0, .55f, .7f, .74f, .7f, .55f, 0], [0, 1.13f, 1.43f, 1.52f, 1.43f, 1.13f, 0], rimepit, up: V(.19f, .91f, -.36f)); // anatomy.py:12 lambda
        s.Use("ruff1");
        s.Loft([V(3.13f, 27.86f, 18.02f), V(5.33f, 27.36f, 16.78f), V(7.39f, 26.62f, 14.75f)], [1.27f, 1.59f, .11f], [.71f, .71f, .09f], rimebelly, up: V(.76f, .16f, .64f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(3.19f, 26.73f, 18.2f), V(5.53f, 25.47f, 17.4f), V(7.77f, 23.82f, 15.89f)], [1.44f, 1.8f, .11f], [.81f, .81f, .09f], rimebelly, up: V(.76f, .16f, .64f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(3.25f, 25.61f, 18.38f), V(5.01f, 23.59f, 18.22f), V(6.55f, 21.01f, 17.5f)], [1.44f, 1.8f, .11f], [.81f, .81f, .09f], rimebelly, up: V(.76f, .16f, .64f)).Light(-.05f); // anatomy.py:8 lock
        s.Loft([V(3.29f, 24.71f, 18.52f), V(3.95f, 22.35f, 19.15f), V(4.14f, 19.34f, 19.39f)], [1.27f, 1.59f, .11f], [.71f, .71f, .09f], rimebelly, up: V(.76f, .16f, .64f)).Light(-.05f); // anatomy.py:8 lock
        s.Use("fore1.0");
        s.Loft([V(3.32f, 12.65f, 6), V(3.22f, 7.94f, 8.68f), V(3.13f, 4.6f, 10.44f), V(3.13f, .9f, 11.59f)], [2.01f, 1.83f, 1.54f, 1.61f], [2.33f, 1.97f, 1.61f, 1.7f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:35 foreleg
        s.Use("p1True");
        s.Ball(V(3.09f, 1.54f, 11.22f), V(2.4f, 1.79f, 2.48f), rimedeep).Light(.05f); // anatomy.py:21 paw
        s.Use("p1Truet0");
        s.Ball(V(1.41f, 1.09f, 13.26f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p1Truet1");
        s.Ball(V(2.7f, 1.09f, 13.57f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p1Truet2");
        s.Ball(V(3.94f, 1.09f, 13.44f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p1Truet3");
        s.Ball(V(5.14f, 1.09f, 12.89f), V(.86f, 1.04f, 1.24f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("hind1.0");
        s.Loft([V(3.09f, 12.47f, -5.8f), V(3.15f, 8.68f, -12.49f), V(3.2f, 6.68f, -17.96f)], [1.85f, 1.53f, 1.16f], [2.41f, 1.77f, 1.29f], rime, up: V(0, 0, 1)).Light(.02f); // anatomy.py:40 hindleg
        s.Loft([V(3.2f, 6.86f, -18.15f), V(3.26f, 3.34f, -15.96f), V(3.31f, .81f, -13.06f)], [1.19f, 1.13f, 1.42f], [1.37f, 1.22f, 1.45f], rime, up: V(0, 0, 1)).Light(-.02f); // anatomy.py:41 hindleg
        s.Use("p1False");
        s.Ball(V(3.28f, 1.43f, -13.41f), V(2.22f, 1.66f, 2.3f), rimedeep).Light(.05f); // anatomy.py:21 paw
        s.Use("p1Falset0");
        s.Ball(V(1.72f, 1.01f, -11.52f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p1Falset1");
        s.Ball(V(2.91f, 1.01f, -11.24f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p1Falset2");
        s.Ball(V(4.07f, 1.01f, -11.35f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("p1Falset3");
        s.Ball(V(5.18f, 1.01f, -11.86f), V(.8f, .97f, 1.15f), rimedeep).Light(.09f); // anatomy.py:23 paw
        s.Use("rest");
        s.Alone(s.Loft([V(.01f, 24.21f, 19.3f), V(.04f, 23.97f, 22.11f), V(.03f, 24.47f, 23.76f)], [2.21f, 1.56f, .74f], [1.1f, .78f, .46f], rimebelly).Light(-.08f)); // rimelynx.py:20 rimelynx
        s.Alone(s.Loft([V(-.1f, 27.2f, 23.9f), V(-.09f, 27.05f, 24.73f), V(-.05f, 26.33f, 24.96f)], [.92f, .83f, .18f], [.46f, .51f, .18f], rimepit).Light(.2f)); // rimelynx.py:20 rimelynx
        s.Alone(s.Loft([V(1.08f, 25.34f, 23.85f), V(1.19f, 24.27f, 24.32f), V(1.14f, 22.94f, 24.01f)], [.39f, .22f, .06f], null, ice).Light(.1f).Pair()); // rimelynx.py:22 rimelynx
        s.Alone(s.Loft([V(-1.86f, 28.36f, 22.44f), V(-2.22f, 28.23f, 22.29f), V(-2.58f, 28.09f, 22.15f), V(-2.95f, 27.96f, 22), V(-3.31f, 27.82f, 21.86f), V(-3.67f, 27.69f, 21.71f), V(-4.04f, 27.55f, 21.56f)], [0, .39f, .49f, .52f, .49f, .39f, 0], [0, .62f, .78f, .83f, .78f, .62f, 0], rimeeye, up: V(-.21f, .92f, -.33f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(2.65f, 27.7f, 22.53f), V(2.78f, 28.33f, 22.28f), V(2.92f, 28.96f, 22.03f)], [.05f, .32f, .05f], null, rimepit, up: V(.89f, -.32f, -.33f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Loft([V(1.63f, 27.71f, 22.55f), V(1.53f, 26.62f, 23.76f)], [.24f, .11f], null, rimedeep).Light(-.1f).Pair()); // rimelynx.py:24 rimelynx
        s.Alone(s.Loft([V(-3.35f, 29.24f, 16.41f), V(-4.61f, 31.51f, 14.77f), V(-5.98f, 33.93f, 13.34f)], [2.12f, 1.56f, .23f], [1.01f, .74f, .18f], rime, up: V(0, .2f, 1)).Light(-.06f)); // rimelynx.py:27 rimelynx
        s.Alone(s.Loft([V(-3.35f, 29.93f, 17.25f), V(-4.61f, 31.63f, 15.47f), V(-5.98f, 33.03f, 13.45f)], [1.29f, .92f, .11f], [.37f, .28f, .09f], rimedeep).Light(-.05f)); // rimelynx.py:27 rimelynx
        s.Alone(s.Loft([V(-5.98f, 32.46f, 13.34f), V(-6.34f, 35.04f, 12.79f), V(-7.52f, 37.8f, 11.31f)], [.69f, .55f, .07f], null, rimedeep).Light(.02f)); // rimelynx.py:27 rimelynx
        s.Alone(s.Loft([V(-5.23f, .9f, 10.42f), V(-5.31f, .65f, 11.21f), V(-5.35f, .1f, 11.65f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-4.03f, .9f, 10.97f), V(-4.11f, .65f, 11.76f), V(-4.15f, .1f, 12.21f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-2.78f, .9f, 11.09f), V(-2.86f, .65f, 11.89f), V(-2.9f, .1f, 12.33f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-1.49f, .9f, 10.79f), V(-1.57f, .65f, 11.58f), V(-1.62f, .1f, 12.03f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Ball(V(-3.13f, 2.51f, 10.21f), V(.39f, .39f, .39f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(-.27f, 4.81f, 6.61f), V(.28f, .28f, .28f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(-6.01f, 7.11f, 6.65f), V(.18f, .18f, .18f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Loft([V(-5.26f, .83f, -7.77f), V(-5.33f, .6f, -7.04f), V(-5.37f, .09f, -6.63f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-4.14f, .83f, -7.26f), V(-4.22f, .6f, -6.53f), V(-4.26f, .09f, -6.12f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-2.99f, .83f, -7.15f), V(-3.06f, .6f, -6.41f), V(-3.1f, .09f, -6)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(-1.8f, .83f, -7.43f), V(-1.87f, .6f, -6.7f), V(-1.91f, .09f, -6.28f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Ball(V(-6.1f, 6.65f, -8.92f), V(.2f, .2f, .2f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(-.36f, 2.05f, -9.13f), V(.41f, .41f, .41f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(-3.51f, 4.35f, -12.6f), V(.3f, .3f, .3f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Loft([V(3.73f, 27.83f, 21.54f), V(3.36f, 27.96f, 21.68f), V(2.99f, 28.1f, 21.82f), V(2.63f, 28.23f, 21.96f), V(2.26f, 28.36f, 22.09f), V(1.89f, 28.5f, 22.23f), V(1.52f, 28.63f, 22.37f)], [0, .39f, .49f, .52f, .49f, .39f, 0], [0, .62f, .78f, .83f, .78f, .62f, 0], rimeeye, up: V(.19f, .91f, -.36f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(2.81f, 29.54f, 16.36f), V(3.82f, 31.93f, 14.7f), V(4.91f, 34.47f, 13.25f)], [2.12f, 1.56f, .23f], [1.01f, .74f, .18f], rime, up: V(0, .2f, 1)).Light(-.06f)); // rimelynx.py:27 rimelynx
        s.Alone(s.Loft([V(2.81f, 30.23f, 17.2f), V(3.82f, 32.04f, 15.4f), V(4.91f, 33.57f, 13.36f)], [1.29f, .92f, .11f], [.37f, .28f, .09f], rimedeep).Light(-.05f)); // rimelynx.py:27 rimelynx
        s.Alone(s.Loft([V(4.91f, 33, 13.25f), V(5.28f, 35.57f, 12.7f), V(6.46f, 38.33f, 11.23f)], [.69f, .55f, .07f], null, rimedeep).Light(.02f)); // rimelynx.py:27 rimelynx
        s.Alone(s.Loft([V(1.49f, .9f, 14.1f), V(1.57f, .65f, 14.89f), V(1.62f, .1f, 15.34f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(2.78f, .9f, 14.41f), V(2.86f, .65f, 15.2f), V(2.9f, .1f, 15.64f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(4.03f, .9f, 14.28f), V(4.11f, .65f, 15.07f), V(4.15f, .1f, 15.52f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(5.23f, .9f, 13.73f), V(5.31f, .65f, 14.52f), V(5.35f, .1f, 14.96f)], [.4f, .22f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Ball(V(6.14f, 4.85f, 10.14f), V(.28f, .28f, .28f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(.42f, 7.15f, 9.76f), V(.18f, .18f, .18f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(2.85f, 2.55f, 13.52f), V(.38f, .38f, .38f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Loft([V(1.8f, .83f, -10.74f), V(1.87f, .6f, -10.01f), V(1.91f, .09f, -9.6f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(2.99f, .83f, -10.46f), V(3.06f, .6f, -9.73f), V(3.1f, .09f, -9.31f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(4.14f, .83f, -10.57f), V(4.22f, .6f, -9.84f), V(4.26f, .09f, -9.43f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Loft([V(5.26f, .83f, -11.09f), V(5.33f, .6f, -10.35f), V(5.37f, .09f, -9.94f)], [.37f, .2f, .04f], null, ice)); // anatomy.py:24 paw
        s.Alone(s.Ball(V(6.1f, 2.09f, -12.23f), V(.4f, .4f, .4f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(3.45f, 4.39f, -15.91f), V(.3f, .3f, .3f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Ball(V(.39f, 6.69f, -12.4f), V(.2f, .2f, .2f), ice).Light(.25f)); // rimelynx.py:40 rimelynx
        s.Alone(s.Loft([V(0, 23, -13.8f), V(0, 20.61f, -18.4f), V(0, 16.74f, -21.53f), V(-1.73f, 15.64f, -25.58f), V(-2.25f, 18.4f, -28.89f)], [1.84f, 1.93f, 2.02f, 2.21f, 1.1f], null, rime, up: V(1, 0, 0)).Light(.02f)); // rimelynx.py:46 rimelynx, painted there
        s.Alone(s.Loft([V(-2.16f, 17.93f, -28.33f), V(-2.48f, 20.28f, -30.35f), V(-2.71f, 23.22f, -31.8f)], [.87f, .64f, .06f], null, ice)); // rimelynx.py:47 rimelynx
        s.Alone(s.Loft([V(-2.16f, 17.93f, -28.33f), V(-1.68f, 19.71f, -29.9f), V(-1.11f, 21.78f, -30.91f)], [.87f, .64f, .06f], null, ice)); // rimelynx.py:47 rimelynx
        s.Alone(s.Loft([V(-2.16f, 17.93f, -28.33f), V(-3.03f, 19.55f, -29.78f), V(-3.82f, 21.44f, -30.67f)], [.87f, .64f, .06f], null, ice)); // rimelynx.py:47 rimelynx
        s.Alone(s.Loft([V(.41f, 27.16f, 14.81f), V(.83f, 29.96f, 13.37f), V(1.41f, 31.66f, 11.35f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(2.39f, 26.06f, 13.89f), V(4.05f, 28.99f, 12.8f), V(5.15f, 29.8f, 10.86f)], [.83f, .55f, .06f], null, ice).Light(-.06f).Pair()); // rimelynx.py:52 rimelynx
        s.Alone(s.Loft([V(-.41f, 26.71f, 11.59f), V(-.83f, 30.13f, 9.83f), V(-1.41f, 32.45f, 7.07f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(2.39f, 25.61f, 10.67f), V(4.05f, 28.81f, 9.05f), V(5.15f, 29.91f, 6.4f)], [.83f, .55f, .06f], null, ice).Light(-.06f).Pair()); // rimelynx.py:52 rimelynx
        s.Alone(s.Loft([V(.46f, 27.22f, 8.37f), V(.92f, 31.19f, 6.32f), V(1.56f, 34.05f, 2.92f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(2.39f, 26.12f, 7.45f), V(4.05f, 29.55f, 5.37f), V(5.15f, 30.92f, 2.1f)], [.83f, .55f, .06f], null, ice).Light(-.06f).Pair()); // rimelynx.py:52 rimelynx
        s.Alone(s.Loft([V(-.46f, 27.06f, 5.15f), V(-.92f, 31.25f, 2.98f), V(-1.56f, 34.34f, -.7f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(2.39f, 25.95f, 4.23f), V(4.05f, 29.49f, 1.95f), V(5.15f, 30.96f, -1.58f)], [.83f, .55f, .06f], null, ice).Light(-.06f).Pair()); // rimelynx.py:52 rimelynx
        s.Alone(s.Loft([V(.41f, 26.49f, 1.93f), V(.83f, 30.22f, 0), V(1.41f, 32.84f, -3.12f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(-.37f, 25.77f, -1.29f), V(-.74f, 28.89f, -2.89f), V(-1.25f, 30.9f, -5.28f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(.32f, 25.04f, -4.51f), V(.64f, 27.61f, -5.83f), V(1.09f, 29.08f, -7.58f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
        s.Alone(s.Loft([V(-.28f, 25.93f, -8.19f), V(-.55f, 28.12f, -9.31f), V(-.94f, 29.2f, -10.59f)], [.97f, .66f, .06f], null, ice).Light(-.02f)); // rimelynx.py:50 rimelynx
    }
}
