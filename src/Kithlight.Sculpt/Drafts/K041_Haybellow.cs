using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Haybellow
{
    // Drafted from our concept sculpt by Drafts/draft.py (places may be off by 0.6). Units: 24 to a yalm of the concept.
    [Kith(41)] public static void Make(Sculpt s)
    {
        var haydark = new Coat(Stuff.Skin, 0x855C35, 0x583822, Gloss: 0); // 160E0C 301D14 442A1B 583822 6F492B 855C35 9C7141 B2874F C89E60
        var hay = new Coat(Stuff.Skin, 0xCBA04F, 0x8F662D, Gloss: 0); // 20140E 4A3018 6C4922 8F662D B0843B CBA04F E1BD6E F1D895 FBEEC0
        var haypale = new Coat(Stuff.Skin, 0xE2C88A, 0xB09056, Gloss: 0); // 2C1E14 6C5030 8F7041 B09056 CCAE6F E2C88A F1DEA7 FAEDC2 FFF8DC
        var poppy = new Coat(Stuff.Petal, 0xEE6241, 0xD73E2D, Gloss: 0); // 30080C 80181C B02522 D73E2D EE6241 FC916A FFC49C
        var bullpit = new Coat(Stuff.Skin, 0x131726, 0x0A0C16, Gloss: 0); // 05060C 0A0C16 131726 1F253A
        var bullhide = new Coat(Stuff.ShortFur, 0x445379, 0x293354, Gloss: .12f); // 0A0C18 161C32 1F2743 293354 354267 445379 57678B 6E7D9E 8896B0
        var bullnose = new Coat(Stuff.Skin, 0xA48484, 0x6D555D, Gloss: .3f); // 160F16 3A2C34 534048 6D555D 886C70 A48484 BE9E97 D3B5AB E4CCC0
        var bulleye = new Coat(Stuff.Ember, 0xFFED8F, Gloss: 0, Glow: .9f); // 4A2A0C E09A20 F7CB48 FFED8F FFFCE0
        var bolt = new Coat(Stuff.Ember, 0xFFFDDF, Gloss: 0, Glow: .9f); // 8A5A14 E8AC2C FBD858 FFF3A2 FFFDDF FFFFFF
        var bullhoof = new Coat(Stuff.Horn, 0x36323E, 0x22202B, Gloss: .25f); // 08070C 14131C 1B1923 22202B 2B2934 36323E 433F4A 534F5A 64606A

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("trunk");
        s.Loft([V(0, 23.46f, -16.56f), V(0, 24.93f, -12.88f), V(0, 24.75f, -3.68f), V(0, 27.14f, 5.52f), V(0, 26.4f, 11.59f)], [4.23f, 8.65f, 10.12f, 10.67f, 6.99f], [5.52f, 8.65f, 10.12f, 12.14f, 9.2f], haydark).Light(-.06f); // haybellow.py:46 haybellow
        s.Loft([V(0, 26.73f, 9.83f), V(0, 27.68f, 16.36f)], [6.99f, 4.97f], [8.83f, 5.34f], haydark); // haybellow.py:56 haybellow
        s.Use("c0-10");
        s.Loft([V(-5.17f, 21.94f, -15.61f), V(-6.75f, 17.24f, -15.98f), V(-6.77f, 13.31f, -16.33f), V(-6.16f, 11.39f, -16.5f)], [2.24f, 2.99f, 2.09f, .09f], [1.02f, 1.02f, .81f, .07f], haydark, up: V(-.96f, -.21f, 0)).Light(-.09f); // haybellow.py:16 hank, painted there
        s.Loft([V(-8.16f, 22.21f, -11.97f), V(-9.6f, 16.96f, -12.15f), V(-9.5f, 12.54f, -12.32f), V(-8.82f, 10.37f, -12.4f)], [2.25f, 2.99f, 2.1f, .09f], [1.02f, 1.02f, .81f, .07f], haydark, up: V(-.96f, -.21f, 0)).Light(-.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.15f, 21.59f, -4.16f), V(-10.83f, 17.03f, -4.02f), V(-10.94f, 13.24f, -3.9f), V(-10.37f, 11.4f, -3.83f)], [2.13f, 2.83f, 1.98f, .09f], [.96f, .96f, .77f, .07f], haydark, up: V(-.96f, -.21f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.86f, 23.02f, 3.61f), V(-11.81f, 17.81f, 3.13f), V(-12.18f, 13.42f, 2.7f), V(-11.74f, 11.26f, 2.47f)], [2.4f, 3.2f, 2.24f, .09f], [1.09f, 1.09f, .87f, .07f], haydark, up: V(-.96f, -.21f, 0)).Light(-.08f); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.91f, 23.56f, 9.26f), V(-9.79f, 17.53f, 9.17f), V(-10.08f, 12.41f, 9.1f), V(-9.61f, 9.87f, 9.06f)], [2.35f, 3.13f, 2.19f, .09f], [1.06f, 1.06f, .85f, .07f], haydark, up: V(-.96f, -.21f, 0)).Light(-.05f); // haybellow.py:16 hank, painted there
        s.Use("c0-11");
        s.Loft([V(-6.92f, 22.19f, -14.32f), V(-8.38f, 16.87f, -14.53f), V(-8.3f, 12.39f, -14.71f), V(-7.63f, 10.18f, -14.81f)], [2.31f, 3.08f, 2.16f, .09f], [1.05f, 1.05f, .84f, .07f], hay, up: V(-.96f, -.21f, 0)).Light(-.09f); // haybellow.py:16 hank, painted there
        s.Loft([V(-8.79f, 21.81f, -8.24f), V(-10.31f, 15.56f, -8.59f), V(-10.28f, 10.24f, -8.9f), V(-9.64f, 7.59f, -9.06f)], [2.29f, 3.06f, 2.14f, .09f], [1.04f, 1.04f, .83f, .07f], hay, up: V(-.96f, -.21f, 0)).Light(-.06f); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.59f, 22.13f, -.25f), V(-11.44f, 16.54f, -.46f), V(-11.7f, 11.81f, -.65f), V(-11.21f, 9.48f, -.76f)], [2, 2.67f, 1.87f, .09f], [.91f, .91f, .73f, .07f], hay, up: V(-.96f, -.21f, 0)).Light(-.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.33f, 23.5f, 6.8f), V(-11.29f, 17.83f, 6.47f), V(-11.67f, 13.03f, 6.16f), V(-11.24f, 10.66f, 6)], [2.31f, 3.07f, 2.15f, .09f], [1.05f, 1.05f, .84f, .07f], hay, up: V(-.96f, -.21f, 0)).Light(-.07f); // haybellow.py:16 hank, painted there
        s.Use("c010");
        s.Loft([V(5.17f, 21.94f, -15.61f), V(6.75f, 16.04f, -15.54f), V(6.77f, 11.04f, -15.48f), V(6.16f, 8.55f, -15.44f)], [2.36f, 3.15f, 2.2f, .09f], [1.07f, 1.07f, .86f, .07f], haydark, up: V(.98f, -.21f, 0)).Light(-.05f); // haybellow.py:16 hank, painted there
        s.Loft([V(8.16f, 22.21f, -11.97f), V(9.6f, 17.17f, -12.12f), V(9.5f, 12.94f, -12.26f), V(8.82f, 10.86f, -12.33f)], [2.26f, 3.01f, 2.11f, .09f], [1.02f, 1.02f, .82f, .07f], haydark, up: V(.98f, -.21f, 0)).Light(-.08f); // haybellow.py:16 hank, painted there
        s.Loft([V(9.15f, 21.59f, -4.16f), V(10.83f, 16.67f, -4.11f), V(10.94f, 12.55f, -4.06f), V(10.37f, 10.53f, -4.04f)], [2.41f, 3.22f, 2.25f, .09f], [1.09f, 1.09f, .88f, .07f], haydark, up: V(.98f, -.21f, 0)).Light(-.03f); // haybellow.py:16 hank, painted there
        s.Loft([V(9.86f, 23.02f, 3.61f), V(11.81f, 17.82f, 3.13f), V(12.18f, 13.44f, 2.69f), V(11.74f, 11.28f, 2.46f)], [2.08f, 2.78f, 1.94f, .09f], [.94f, .94f, .75f, .07f], haydark, up: V(.98f, -.21f, 0)); // haybellow.py:16 hank, painted there
        s.Loft([V(7.91f, 23.56f, 9.26f), V(9.79f, 17.75f, 8.86f), V(10.08f, 12.82f, 8.51f), V(9.61f, 10.38f, 8.32f)], [2.3f, 3.07f, 2.15f, .09f], [1.04f, 1.04f, .83f, .07f], haydark, up: V(.98f, -.21f, 0)).Light(-.09f); // haybellow.py:16 hank, painted there
        s.Use("c011");
        s.Loft([V(6.92f, 22.19f, -14.32f), V(8.38f, 16.79f, -14.76f), V(8.3f, 12.23f, -15.16f), V(7.63f, 9.98f, -15.36f)], [2.12f, 2.82f, 1.97f, .09f], [.96f, .96f, .77f, .07f], hay, up: V(.98f, -.21f, 0)).Light(0); // haybellow.py:16 hank, painted there
        s.Loft([V(8.79f, 21.81f, -8.24f), V(10.31f, 16.94f, -8.26f), V(10.28f, 12.86f, -8.28f), V(9.64f, 10.86f, -8.29f)], [2.24f, 2.98f, 2.09f, .09f], [1.01f, 1.01f, .81f, .07f], hay, up: V(.98f, -.21f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(9.59f, 22.13f, -.25f), V(11.44f, 16.5f, -.11f), V(11.7f, 11.74f, .01f), V(11.21f, 9.38f, .07f)], [2.34f, 3.11f, 2.18f, .09f], [1.06f, 1.06f, .85f, .07f], hay, up: V(.98f, -.21f, 0)).Light(-.09f); // haybellow.py:16 hank, painted there
        s.Loft([V(9.33f, 23.5f, 6.8f), V(11.29f, 18.72f, 6.46f), V(11.67f, 14.73f, 6.16f), V(11.24f, 12.78f, 6)], [2.36f, 3.15f, 2.2f, .09f], [1.07f, 1.07f, .86f, .07f], hay, up: V(.98f, -.21f, 0)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Use("c1-10");
        s.Loft([V(-6.34f, 25.36f, -15.03f), V(-8.1f, 19.36f, -15.31f), V(-8.29f, 13.58f, -15.57f), V(-7.76f, 10.38f, -15.7f)], [2.43f, 3.23f, 2.26f, .09f], [1.1f, 1.1f, .88f, .07f], haypale, up: V(-.96f, .27f, 0)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(-8.91f, 26.23f, -10.22f), V(-10.37f, 20.64f, -10.39f), V(-10.3f, 15.22f, -10.54f), V(-9.63f, 12.21f, -10.62f)], [2.3f, 3.06f, 2.14f, .09f], [1.04f, 1.04f, .83f, .07f], haydark, up: V(-.96f, .27f, 0)).Light(-.06f); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.77f, 26.51f, -2.23f), V(-11.28f, 20.04f, -2.5f), V(-11.25f, 13.84f, -2.74f), V(-10.61f, 10.41f, -2.87f)], [2.27f, 3.03f, 2.12f, .09f], [1.03f, 1.03f, .82f, .07f], haypale, up: V(-.96f, .27f, 0)); // haybellow.py:16 hank, painted there
        s.Loft([V(-10.16f, 28.87f, 5.32f), V(-11.99f, 22.32f, 5.37f), V(-12.25f, 16.05f, 5.41f), V(-11.76f, 12.59f, 5.43f)], [2.49f, 3.32f, 2.33f, .09f], [1.13f, 1.13f, .9f, .07f], haydark, up: V(-.96f, .27f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.42f, 28.03f, 10.4f), V(-9.38f, 22.77f, 10.29f), V(-9.77f, 17.65f, 10.19f), V(-9.34f, 14.8f, 10.14f)], [2.16f, 2.88f, 2.02f, .09f], [.98f, .98f, .78f, .07f], haypale, up: V(-.96f, .27f, 0)).Light(-.01f); // haybellow.py:16 hank, painted there
        s.Use("c1-11");
        s.Loft([V(-7.98f, 26.09f, -13.34f), V(-9.56f, 20.41f, -13.5f), V(-9.6f, 14.92f, -13.64f), V(-8.99f, 11.87f, -13.71f)], [2.34f, 3.12f, 2.19f, .09f], [1.06f, 1.06f, .85f, .07f], hay, up: V(-.96f, .27f, 0)).Light(-.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.38f, 26.06f, -6.17f), V(-10.81f, 20.37f, -6.57f), V(-10.71f, 14.86f, -6.93f), V(-10.03f, 11.81f, -7.12f)], [2.29f, 3.06f, 2.14f, .09f], [1.04f, 1.04f, .83f, .07f], hay, up: V(-.96f, .27f, 0)).Light(-.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(10.23f, 27.85f, 1.73f), V(11.89f, 23.12f, 1.59f), V(12, 18.49f, 1.48f), V(11.42f, 15.9f, 1.41f)], [2.47f, 3.3f, 2.31f, .09f], [1.12f, 1.12f, .9f, .07f], hay, up: V(.98f, .27f, 0)).Light(.05f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(9.08f, 28.73f, 8.08f), V(11.02f, 23.63f, 8.01f), V(11.39f, 18.66f, 7.94f), V(10.95f, 15.89f, 7.9f)], [2.24f, 2.98f, 2.09f, .09f], [1.01f, 1.01f, .81f, .07f], hay, up: V(.98f, .27f, 0)).Light(.02f).Pair(); // haybellow.py:16 hank, painted there
        s.Use("c110");
        s.Loft([V(6.34f, 25.36f, -15.03f), V(8.1f, 19.95f, -15.08f), V(8.29f, 14.7f, -15.12f), V(7.76f, 11.78f, -15.14f)], [2.19f, 2.92f, 2.04f, .09f], [.99f, .99f, .79f, .07f], haypale, up: V(.98f, .27f, 0)); // haybellow.py:16 hank, painted there
        s.Loft([V(8.91f, 26.23f, -10.22f), V(10.37f, 21.12f, -10.66f), V(10.3f, 16.14f, -11.06f), V(9.63f, 13.36f, -11.27f)], [2.27f, 3.03f, 2.12f, .09f], [1.03f, 1.03f, .82f, .07f], haydark, up: V(.98f, .27f, 0)).Light(-.03f); // haybellow.py:16 hank, painted there
        s.Loft([V(9.77f, 26.51f, -2.23f), V(11.28f, 20.09f, -2.08f), V(11.25f, 13.93f, -1.94f), V(10.61f, 10.53f, -1.87f)], [2.36f, 3.15f, 2.21f, .09f], [1.07f, 1.07f, .86f, .07f], haypale, up: V(.98f, .27f, 0)).Light(.05f); // haybellow.py:16 hank, painted there
        s.Loft([V(10.16f, 28.87f, 5.32f), V(11.99f, 23.16f, 4.79f), V(12.25f, 17.63f, 4.3f), V(11.76f, 14.57f, 4.05f)], [2.31f, 3.08f, 2.15f, .09f], [1.05f, 1.05f, .84f, .07f], haydark, up: V(.98f, .27f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(7.42f, 28.03f, 10.4f), V(9.38f, 22.79f, 10.12f), V(9.77f, 17.69f, 9.86f), V(9.34f, 14.85f, 9.73f)], [2.34f, 3.12f, 2.19f, .09f], [1.06f, 1.06f, .85f, .07f], haypale, up: V(.98f, .27f, 0)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Use("c111");
        s.Loft([V(7.98f, 26.09f, -13.34f), V(9.56f, 20.65f, -13.42f), V(9.6f, 15.38f, -13.49f), V(8.99f, 12.44f, -13.53f)], [2.2f, 2.94f, 2.06f, .09f], [1, 1, .8f, .07f], hay, up: V(.98f, .27f, 0)).Light(.05f); // haybellow.py:16 hank, painted there
        s.Loft([V(9.38f, 26.06f, -6.17f), V(10.81f, 20.35f, -6.06f), V(10.71f, 14.83f, -5.96f), V(10.03f, 11.77f, -5.91f)], [2.31f, 3.07f, 2.15f, .09f], [1.05f, 1.05f, .84f, .07f], hay, up: V(.98f, .27f, 0)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Use("c2-10");
        s.Loft([V(-4.34f, 27.77f, -15.61f), V(-7.29f, 24.41f, -16.04f), V(-8.87f, 20.41f, -16.43f), V(-9.22f, 17.88f, -16.63f)], [2.52f, 3.36f, 2.35f, .09f], [1.14f, 1.14f, .91f, .07f], hay, up: V(-.74f, .68f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(-6.86f, 30.15f, -11.97f), V(-9.6f, 26.73f, -12.05f), V(-11, 22.68f, -12.12f), V(-11.25f, 20.11f, -12.16f)], [2.43f, 3.24f, 2.27f, .09f], [1.1f, 1.1f, .88f, .07f], hay, up: V(-.74f, .68f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.69f, 30.54f, -4.16f), V(-10.13f, 26.79f, -4.37f), V(-11.26f, 22.45f, -4.55f), V(-11.37f, 19.73f, -4.65f)], [2.36f, 3.15f, 2.21f, .09f], [1.07f, 1.07f, .86f, .07f], hay, up: V(-.74f, .68f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(-8.29f, 33.73f, 3.61f), V(-10.76f, 30.99f, 3.67f), V(-11.92f, 27.56f, 3.73f), V(-12.05f, 25.32f, 3.76f)], [2.56f, 3.42f, 2.39f, .09f], [1.16f, 1.16f, .93f, .07f], hay, up: V(-.74f, .68f, 0)).Light(-.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(-6.65f, 33.06f, 9.26f), V(-9.45f, 29.49f, 8.83f), V(-10.89f, 25.31f, 8.44f), V(-11.17f, 22.68f, 8.24f)], [2.42f, 3.23f, 2.26f, .09f], [1.1f, 1.1f, .88f, .07f], hay, up: V(-.74f, .68f, 0)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Use("c2-11");
        s.Loft([V(-5.82f, 29.22f, -14.32f), V(-8.7f, 25.23f, -14.86f), V(-10.23f, 20.65f, -15.35f), V(-10.55f, 17.82f, -15.61f)], [2.47f, 3.3f, 2.31f, .09f], [1.12f, 1.12f, .9f, .07f], haypale, up: V(-.74f, .68f, 0)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.39f, 30.28f, -8.24f), V(-9.95f, 26.85f, -8.32f), V(-11.2f, 22.8f, -8.39f), V(-11.37f, 20.23f, -8.43f)], [2.43f, 3.23f, 2.26f, .09f], [1.1f, 1.1f, .88f, .07f], haydark, up: V(-.74f, .68f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(8.07f, 31.95f, -.25f), V(10.47f, 28.5f, -.3f), V(11.57f, 24.43f, -.35f), V(11.66f, 21.85f, -.38f)], [2.27f, 3.03f, 2.12f, .09f], [1.03f, 1.03f, .82f, .07f], haypale, up: V(.76f, .68f, 0)).Light(-.01f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.84f, 34.13f, 6.8f), V(-10.47f, 31.33f, 6.88f), V(-11.76f, 27.85f, 6.95f), V(-11.96f, 25.59f, 6.99f)], [2.24f, 2.98f, 2.09f, .09f], [1.01f, 1.01f, .81f, .07f], haydark, up: V(-.74f, .68f, 0)).Light(-.01f); // haybellow.py:16 hank, painted there
        s.Use("c210");
        s.Loft([V(4.34f, 27.77f, -15.61f), V(7.29f, 25.12f, -15.59f), V(8.87f, 21.77f, -15.56f), V(9.22f, 19.58f, -15.55f)], [2.32f, 3.09f, 2.16f, .09f], [1.05f, 1.05f, .84f, .07f], hay, up: V(.76f, .68f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(6.86f, 30.15f, -11.97f), V(9.6f, 26.65f, -11.88f), V(11, 22.53f, -11.8f), V(11.25f, 19.93f, -11.76f)], [2.17f, 2.9f, 2.03f, .09f], [.99f, .99f, .79f, .07f], hay, up: V(.76f, .68f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(7.69f, 30.54f, -4.16f), V(10.13f, 27.27f, -4.26f), V(11.26f, 23.35f, -4.34f), V(11.37f, 20.86f, -4.39f)], [2.28f, 3.04f, 2.13f, .09f], [1.03f, 1.03f, .83f, .07f], hay, up: V(.76f, .68f, 0)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(8.29f, 33.73f, 3.61f), V(10.76f, 29.79f, 3.2f), V(11.92f, 25.28f, 2.83f), V(12.05f, 22.47f, 2.63f)], [2.12f, 2.82f, 1.98f, .09f], [.96f, .96f, .77f, .07f], hay, up: V(.76f, .68f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(6.65f, 33.06f, 9.26f), V(9.45f, 29.74f, 9.29f), V(10.89f, 25.78f, 9.31f), V(11.17f, 23.27f, 9.33f)], [2.52f, 3.36f, 2.36f, .09f], [1.14f, 1.14f, .92f, .07f], hay, up: V(.76f, .68f, 0)).Light(0); // haybellow.py:16 hank, painted there
        s.Use("c211");
        s.Loft([V(5.82f, 29.22f, -14.32f), V(8.7f, 26.2f, -14.24f), V(10.23f, 22.5f, -14.17f), V(10.55f, 20.13f, -14.14f)], [2.37f, 3.15f, 2.21f, .09f], [1.07f, 1.07f, .86f, .07f], haypale, up: V(.76f, .68f, 0)).Light(-.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(7.39f, 30.28f, -8.24f), V(9.95f, 26.39f, -8.64f), V(11.2f, 21.91f, -9.01f), V(11.37f, 19.12f, -9.2f)], [2.45f, 3.26f, 2.28f, .09f], [1.11f, 1.11f, .89f, .07f], haydark, up: V(.76f, .68f, 0)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Loft([V(7.84f, 34.13f, 6.8f), V(10.47f, 30.1f, 6.42f), V(11.76f, 25.49f, 6.08f), V(11.96f, 22.64f, 5.9f)], [2.2f, 2.94f, 2.06f, .09f], [1, 1, .8f, .07f], haydark, up: V(.76f, .68f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Use("c3-10");
        s.Loft([V(-2.73f, 30.6f, -15.03f), V(-5.25f, 27.9f, -15.01f), V(-6.96f, 24.12f, -14.99f), V(-7.61f, 21.54f, -14.99f)], [2.21f, 2.94f, 2.06f, .09f], [1, 1, .8f, .07f], haydark, up: V(-.38f, .94f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(-3.84f, 32.92f, -10.22f), V(-7.02f, 31.15f, -10.3f), V(-9.34f, 28.22f, -10.37f), V(-10.31f, 26.07f, -10.41f)], [2.05f, 2.73f, 1.91f, .09f], [.93f, .93f, .74f, .07f], haypale, up: V(-.38f, .94f, 0)).Light(-.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.21f, 34.08f, -2.23f), V(-7.62f, 31.35f, -2.25f), V(-10.14f, 27.55f, -2.27f), V(-11.22f, 24.96f, -2.28f)], [2.08f, 2.77f, 1.94f, .09f], [.94f, .94f, .75f, .07f], haydark, up: V(-.38f, .94f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.38f, 37.67f, 5.32f), V(-7.89f, 35.27f, 4.94f), V(-10.51f, 31.78f, 4.6f), V(-11.63f, 29.35f, 4.41f)], [2.43f, 3.23f, 2.26f, .09f], [1.1f, 1.1f, .88f, .07f], haypale, up: V(-.38f, .94f, 0)).Light(-.06f); // haybellow.py:16 hank, painted there
        s.Loft([V(-3.2f, 35.19f, 10.4f), V(-5.99f, 33.05f, 10.18f), V(-7.96f, 29.79f, 9.98f), V(-8.74f, 27.48f, 9.88f)], [2.4f, 3.2f, 2.24f, .09f], [1.09f, 1.09f, .87f, .07f], haydark, up: V(-.38f, .94f, 0)).Light(-.05f); // haybellow.py:16 hank, painted there
        s.Use("c3-11");
        s.Loft([V(-3.44f, 32.22f, -13.34f), V(-6.38f, 29.81f, -13.75f), V(-8.47f, 26.3f, -14.12f), V(-9.32f, 23.85f, -14.32f)], [2.4f, 3.2f, 2.24f, .09f], [1.09f, 1.09f, .87f, .07f], hay, up: V(-.38f, .94f, 0)).Light(.05f); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.04f, 33.12f, -6.17f), V(-7.35f, 30.43f, -6.05f), V(-9.77f, 26.67f, -5.93f), V(-10.8f, 24.09f, -5.87f)], [2.16f, 2.88f, 2.01f, .09f], [.98f, .98f, .78f, .07f], hay, up: V(-.38f, .94f, 0)); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.41f, 36.23f, 1.73f), V(-7.93f, 33.9f, 1.64f), V(-10.56f, 30.46f, 1.57f), V(-11.69f, 28.05f, 1.53f)], [2.27f, 3.02f, 2.12f, .09f], [1.03f, 1.03f, .82f, .07f], hay, up: V(-.38f, .94f, 0)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Loft([V(3.91f, 36.96f, 8.08f), V(7.14f, 34.26f, 8.21f), V(9.5f, 30.49f, 8.32f), V(10.48f, 27.91f, 8.38f)], [2.02f, 2.69f, 1.88f, .09f], [.92f, .92f, .73f, .07f], hay, up: V(.4f, .94f, 0)).Light(.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Use("c310");
        s.Loft([V(2.73f, 30.6f, -15.03f), V(5.25f, 27.73f, -15.54f), V(6.96f, 23.81f, -16), V(7.61f, 21.15f, -16.24f)], [2.13f, 2.85f, 1.99f, .09f], [.97f, .97f, .77f, .07f], haydark, up: V(.4f, .94f, 0)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Loft([V(3.84f, 32.92f, -10.22f), V(7.02f, 30.99f, -10.48f), V(9.34f, 27.92f, -10.72f), V(10.31f, 25.7f, -10.85f)], [2, 2.67f, 1.87f, .09f], [.91f, .91f, .73f, .07f], haypale, up: V(.4f, .94f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(4.21f, 34.08f, -2.23f), V(7.62f, 32.04f, -2.56f), V(10.14f, 28.87f, -2.86f), V(11.22f, 26.61f, -3.02f)], [2.31f, 3.08f, 2.16f, .09f], [1.05f, 1.05f, .84f, .07f], haydark, up: V(.4f, .94f, 0)).Light(.01f); // haybellow.py:16 hank, painted there
        s.Loft([V(4.38f, 37.67f, 5.32f), V(7.89f, 35.63f, 5.2f), V(10.51f, 32.46f, 5.09f), V(11.63f, 30.2f, 5.04f)], [2.12f, 2.82f, 1.98f, .09f], [.96f, .96f, .77f, .07f], haypale, up: V(.4f, .94f, 0)).Light(-.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(3.2f, 35.19f, 10.4f), V(5.99f, 32.86f, 10.15f), V(7.96f, 29.42f, 9.93f), V(8.74f, 27.01f, 9.81f)], [2.32f, 3.1f, 2.17f, .09f], [1.05f, 1.05f, .84f, .07f], haydark, up: V(.4f, .94f, 0)).Light(-.05f); // haybellow.py:16 hank, painted there
        s.Use("c311");
        s.Loft([V(3.44f, 32.22f, -13.34f), V(6.38f, 30.47f, -13.57f), V(8.47f, 27.55f, -13.78f), V(9.32f, 25.42f, -13.89f)], [2.26f, 3.02f, 2.11f, .09f], [1.03f, 1.03f, .82f, .07f], hay, up: V(.4f, .94f, 0)).Light(.04f); // haybellow.py:16 hank, painted there
        s.Loft([V(4.04f, 33.12f, -6.17f), V(7.35f, 30.87f, -6.54f), V(9.77f, 27.52f, -6.88f), V(10.8f, 25.16f, -7.05f)], [2.27f, 3.03f, 2.12f, .09f], [1.03f, 1.03f, .82f, .07f], hay, up: V(.4f, .94f, 0)).Light(-.05f); // haybellow.py:16 hank, painted there
        s.Loft([V(4.41f, 36.23f, 1.73f), V(7.93f, 33.41f, 1.67f), V(10.56f, 29.53f, 1.62f), V(11.69f, 26.9f, 1.6f)], [2.13f, 2.84f, 1.99f, .09f], [.97f, .97f, .77f, .07f], hay, up: V(.4f, .94f, 0)).Light(-.05f); // haybellow.py:16 hank, painted there
        s.Use("rg-10");
        s.Loft([V(.55f, 36.66f, 11.13f), V(3.2f, 36.82f, 9.2f), V(5.11f, 35.96f, 7.45f), V(5.89f, 35.07f, 6.53f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], hay, up: V(.46f, .91f, 0)).Light(.06f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 39.39f, 6.06f), V(3.2f, 39.37f, 4.13f), V(5.11f, 38.37f, 2.38f), V(5.89f, 37.39f, 1.46f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], hay, up: V(.46f, .91f, 0)).Light(.02f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 35.61f, -1.5f), V(3.2f, 35.72f, -3.43f), V(5.11f, 34.83f, -5.18f), V(5.89f, 33.92f, -6.1f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], hay, up: V(.46f, .91f, 0)).Light(.01f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 34.32f, -9.49f), V(3.2f, 34.52f, -11.42f), V(5.11f, 33.71f, -13.17f), V(5.89f, 32.84f, -14.09f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], hay, up: V(.46f, .91f, 0)).Light(-.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 31.77f, -14.29f), V(3.2f, 32.13f, -16.22f), V(5.11f, 31.46f, -17.97f), V(5.89f, 30.66f, -18.89f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], hay, up: V(.46f, .91f, 0)).Light(-.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Use("rg10");
        s.Use("rg-11");
        s.Loft([V(.55f, 38.6f, 8.82f), V(3.2f, 38.64f, 6.89f), V(5.11f, 37.68f, 5.14f), V(5.89f, 36.73f, 4.22f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], haypale, up: V(.46f, .91f, 0)).Light(.01f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 37.89f, 2.46f), V(3.2f, 37.91f, .53f), V(5.11f, 36.94f, -1.22f), V(5.89f, 35.99f, -2.14f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], haypale, up: V(.46f, .91f, 0)).Light(.01f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 34.57f, -5.44f), V(3.2f, 34.73f, -7.37f), V(5.11f, 33.89f, -9.12f), V(5.89f, 33, -10.04f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], haypale, up: V(.46f, .91f, 0)).Light(-.02f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(.55f, 33.53f, -12.61f), V(3.2f, 33.79f, -14.54f), V(5.11f, 33.04f, -16.29f), V(5.89f, 32.19f, -17.21f)], [2.07f, 2.76f, 1.93f, .09f], [.94f, .94f, .75f, .07f], haypale, up: V(.46f, .91f, 0)).Light(.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Use("rg11");
        s.Use("pop");
        s.Ball(V(-.91f, 43.41f, 4.77f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-1.78f, 43.41f, 5.64f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-2.66f, 43.41f, 4.77f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-1.79f, 43.41f, 3.89f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(3.63f, 39.78f, -1.96f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(2.76f, 39.78f, -1.08f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(1.88f, 39.78f, -1.96f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(2.76f, 39.78f, -2.83f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-.19f, 38.46f, -9.95f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-1.06f, 38.46f, -9.07f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-1.93f, 38.46f, -9.94f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Ball(V(-1.06f, 38.46f, -10.82f), V(.97f, .57f, .97f), poppy); // haybellow.py:39 poppy
        s.Use("nk0");
        s.Loft([V(-5.08f, 22.91f, 12.57f), V(-7.56f, 18.29f, 14), V(-8.42f, 13.63f, 14.5f), V(-8.26f, 10.96f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], hay, up: V(-.82f, .31f, .48f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(5.61f, 27.84f, 12.57f), V(8.25f, 22.83f, 13.96f), V(9.23f, 17.85f, 14.47f), V(9.11f, 15.03f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], haydark, up: V(.86f, .29f, .45f)).Light(.02f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(-2.4f, 31.52f, 12.57f), V(-3.82f, 26.53f, 14.31f), V(-4.15f, 21.31f, 14.72f), V(-3.9f, 18.24f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], haypale, up: V(-.56f, .44f, .7f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(2.4f, 31.52f, 12.57f), V(3.82f, 26.53f, 14.31f), V(4.15f, 21.31f, 14.72f), V(3.9f, 18.24f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], hay, up: V(.58f, .44f, .7f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(5.08f, 22.91f, 12.57f), V(7.56f, 18.29f, 14), V(8.42f, 13.63f, 14.5f), V(8.26f, 10.96f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], haypale, up: V(.84f, .31f, .48f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Use("nk1");
        s.Loft([V(-5.85f, 25.32f, 12.57f), V(-8.58f, 20.46f, 13.94f), V(-9.61f, 15.63f, 14.46f), V(-9.51f, 12.9f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], haypale, up: V(-.85f, .28f, .43f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.38f, 30.03f, 12.57f), V(-6.62f, 24.97f, 14.07f), V(-7.34f, 19.86f, 14.55f), V(-7.12f, 16.93f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], hay, up: V(-.78f, .34f, .53f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(0, 32.05f, 12.57f), V(0, 27.16f, 14.52f), V(0, 21.88f, 14.87f), V(0, 18.71f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], haydark, up: V(.01f, .53f, .86f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(4.38f, 30.03f, 12.57f), V(6.62f, 24.97f, 14.07f), V(7.34f, 19.86f, 14.55f), V(7.12f, 16.93f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], haypale, up: V(.8f, .34f, .53f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Loft([V(5.85f, 25.32f, 12.57f), V(8.58f, 20.46f, 13.94f), V(9.61f, 15.63f, 14.46f), V(9.51f, 12.9f, 14.41f)], [1.86f, 2.48f, 1.74f, .09f], [.84f, .84f, .68f, .07f], hay, up: V(.87f, .28f, .43f)).Light(.02f); // haybellow.py:16 hank, painted there
        s.Use("head");
        s.Loft([V(0, 27.53f, 15.54f), V(0, 27.97f, 18.4f), V(0, 27.14f, 22), V(0, 24.9f, 25.52f), V(0, 23.12f, 28.25f), V(0, 22.63f, 29.64f)], [3.31f, 4.42f, 3.86f, 3.13f, 3.22f, 1.84f], [3.13f, 4.23f, 3.86f, 3.04f, 2.76f, 1.66f], bullhide, up: V(0, 1.1f, .07f), sq: 2.4f); // haybellow.py:22 bull_head
        s.Use("eye-1.025.76");
        s.Loft([V(-2.5f, 27.44f, 25.12f), V(-2.95f, 27.31f, 24.63f), V(-3.39f, 27.18f, 24.14f), V(-3.83f, 27.04f, 23.65f), V(-4.28f, 26.91f, 23.16f), V(-4.72f, 26.77f, 22.67f), V(-5.16f, 26.64f, 22.18f)], [0, .63f, .8f, .85f, .8f, .63f, 0], [0, 1.3f, 1.64f, 1.74f, 1.64f, 1.3f, 0], bullpit, up: V(-.12f, .98f, -.16f)); // anatomy.py:12 lambda
        s.Use("er-1");
        s.Loft([V(-6.07f, 27.54f, 18.37f), V(-6.41f, 25.14f, 18.67f), V(-6.61f, 22.99f, 18.61f), V(-6.68f, 21.86f, 18.44f)], [.9f, 1.2f, .84f, .09f], [.41f, .41f, .33f, .07f], hay, up: V(-.28f, -.04f, .96f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.69f, 27.04f, 18.34f), V(-8.07f, 24.68f, 18.64f), V(-8.31f, 22.56f, 18.59f), V(-8.4f, 21.46f, 18.41f)], [.9f, 1.2f, .84f, .09f], [.41f, .41f, .33f, .07f], hay, up: V(-.28f, -.04f, .96f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-9.31f, 26.53f, 18.31f), V(-9.73f, 24.21f, 18.61f), V(-10.01f, 22.14f, 18.56f), V(-10.12f, 21.05f, 18.39f)], [.9f, 1.2f, .84f, .09f], [.41f, .41f, .33f, .07f], hay, up: V(-.28f, -.04f, .96f)); // haybellow.py:16 hank, painted there
        s.Use("bolt-1");
        s.Loft([V(2.48f, 30.54f, 18.17f), V(5.87f, 31.03f, 18.08f), V(9.19f, 31.51f, 17.99f)], [1.61f, 1.51f, 1.4f], null, bolt, up: V(.01f, .02f, 1), sq: 2.6f).Light(-.2f).Pair(); // haybellow.py:20 zigzag
        s.Loft([V(8.78f, 30.96f, 17.92f), V(8.4f, 33.24f, 18.31f), V(8.03f, 35.45f, 18.69f)], [1.4f, 1.3f, 1.19f], null, bolt, up: V(.01f, .02f, 1), sq: 2.6f).Light(-.2f).Pair(); // haybellow.py:20 zigzag
        s.Loft([V(7.69f, 34.96f, 18.6f), V(11.23f, 35.75f, 18.77f), V(14.71f, 36.53f, 18.93f)], [1.19f, 1.09f, .98f], null, bolt, up: V(.01f, .02f, 1), sq: 2.6f).Light(-.2f).Pair(); // haybellow.py:20 zigzag
        s.Loft([V(14.47f, 36.13f, 18.82f), V(13.66f, 38.74f, 19.55f), V(12.88f, 41.29f, 20.27f)], [.98f, .88f, .77f], null, bolt, up: V(.01f, .02f, 1), sq: 2.6f).Light(-.2f).Pair(); // haybellow.py:20 zigzag
        s.Loft([V(12.74f, 40.87f, 20.16f), V(15.28f, 42.84f, 20.61f), V(17.76f, 44.76f, 21.05f)], [.77f, .67f, .56f], null, bolt, up: V(.01f, .02f, 1), sq: 2.6f).Light(-.2f).Pair(); // haybellow.py:20 zigzag
        s.Loft([V(17.64f, 44.44f, 20.99f), V(17.2f, 47.55f, 21.5f), V(16.8f, 50.46f, 21.98f)], [.56f, .46f, .06f], null, bolt, up: V(.01f, .02f, 1), sq: 2.6f).Light(-.2f).Pair(); // haybellow.py:20 zigzag
        s.Use("eye1.025.76");
        s.Loft([V(5.16f, 26.64f, 22.18f), V(4.72f, 26.77f, 22.67f), V(4.28f, 26.91f, 23.16f), V(3.83f, 27.04f, 23.65f), V(3.39f, 27.18f, 24.14f), V(2.95f, 27.31f, 24.63f), V(2.5f, 27.44f, 25.12f)], [0, .63f, .8f, .85f, .8f, .63f, 0], [0, 1.3f, 1.64f, 1.74f, 1.64f, 1.3f, 0], bullpit, up: V(.12f, .98f, -.16f)); // anatomy.py:12 lambda
        s.Use("er1");
        s.Loft([V(6.07f, 28.39f, 18.43f), V(6.41f, 25.99f, 18.72f), V(6.61f, 23.84f, 18.66f), V(6.68f, 22.71f, 18.49f)], [.9f, 1.2f, .84f, .09f], [.41f, .41f, .33f, .07f], hay, up: V(.3f, -.04f, .96f)); // haybellow.py:16 hank, painted there
        s.Loft([V(7.69f, 27.89f, 18.4f), V(8.07f, 25.53f, 18.69f), V(8.31f, 23.41f, 18.64f), V(8.4f, 22.31f, 18.47f)], [.9f, 1.2f, .84f, .09f], [.41f, .41f, .33f, .07f], hay, up: V(.3f, -.04f, .96f)); // haybellow.py:16 hank, painted there
        s.Loft([V(9.31f, 27.38f, 18.36f), V(9.73f, 25.06f, 18.66f), V(10.01f, 22.99f, 18.61f), V(10.12f, 21.9f, 18.44f)], [.9f, 1.2f, .84f, .09f], [.41f, .41f, .33f, .07f], hay, up: V(.3f, -.04f, .96f)); // haybellow.py:16 hank, painted there
        s.Use("bolt1");
        s.Use("fr0");
        s.Loft([V(3.96f, 31.08f, 19.16f), V(5.25f, 30.48f, 21.49f), V(5.54f, 29.33f, 22.33f), V(5.28f, 28.45f, 22.2f)], [1.21f, 1.61f, 1.13f, .09f], [.55f, .55f, .44f, .07f], hay, up: V(.55f, .39f, .76f)).Light(.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(1.26f, 31.87f, 19.81f), V(1.7f, 31.11f, 23.36f), V(1.78f, 29.71f, 25.11f), V(1.67f, 28.66f, 25.37f)], [1.21f, 1.61f, 1.13f, .09f], [.55f, .55f, .44f, .07f], hay, up: V(.21f, .44f, .88f)).Light(.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(2.4f, 31.6f, 19.66f), V(3.23f, 31.06f, 22.39f), V(3.39f, 29.9f, 23.46f), V(3.2f, 28.98f, 23.39f)], [1.21f, 1.61f, 1.13f, .09f], [.55f, .55f, .44f, .07f], hay, up: V(.37f, .42f, .84f)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Use("fr1");
        s.Loft([V(3.33f, 31.34f, 19.44f), V(4.44f, 30.52f, 22.53f), V(4.67f, 29.14f, 24), V(4.44f, 28.13f, 24.18f)], [1.21f, 1.61f, 1.13f, .09f], [.55f, .55f, .44f, .07f], haypale, up: V(.48f, .4f, .8f)).Light(.03f).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(0, 32.14f, 19.87f), V(0, 31.63f, 23.09f), V(0, 30.46f, 24.51f), V(0, 29.52f, 24.58f)], [1.21f, 1.61f, 1.13f, .09f], [.55f, .55f, .44f, .07f], haypale, up: V(.01f, .45f, .9f)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Use("fr2");
        s.Loft([V(-2.4f, 31.6f, 19.66f), V(-3.23f, 31.06f, 22.39f), V(-3.39f, 29.9f, 23.46f), V(-3.2f, 28.98f, 23.39f)], [1.21f, 1.61f, 1.13f, .09f], [.55f, .55f, .44f, .07f], hay, up: V(-.35f, .42f, .84f)).Light(.03f); // haybellow.py:16 hank, painted there
        s.Use("brd");
        s.Loft([V(2.21f, 22.09f, 21.7f), V(2.76f, 20.27f, 22.56f), V(2.77f, 18.63f, 22.89f), V(2.55f, 17.76f, 22.86f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.73f, .02f, .69f)).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(1.26f, 22.03f, 22.71f), V(1.63f, 19.9f, 23.22f), V(1.62f, 17.97f, 23.12f), V(1.46f, 16.96f, 22.81f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.52f, .02f, .86f)).Pair(); // haybellow.py:16 hank, painted there
        s.Loft([V(0, 21.97f, 23.72f), V(0, 19.52f, 23.87f), V(0, 17.31f, 23.34f), V(0, 16.15f, 22.76f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.01f, .02f, 1)); // haybellow.py:16 hank, painted there
        s.Use("ft-1True");
        s.Loft([V(-5.89f, 6.07f, 9.29f), V(-5.89f, 4.07f, 10.12f), V(-5.89f, 2.25f, 10.43f), V(-5.89f, 1.29f, 10.4f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.01f, .02f, 1)); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.29f, 6.07f, 8.37f), V(-3.57f, 4.45f, 8.78f), V(-3.3f, 2.98f, 8.94f), V(-3.33f, 2.21f, 8.92f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.88f, .02f, .5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.3f, 6.07f, 6.52f), V(-3.58f, 4.07f, 6.1f), V(-3.31f, 2.25f, 5.95f), V(-3.35f, 1.29f, 5.97f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.87f, .02f, -.5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-5.9f, 6.07f, 5.61f), V(-5.91f, 4.45f, 4.78f), V(-5.91f, 2.98f, 4.47f), V(-5.91f, 2.21f, 4.51f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(0, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.49f, 6.07f, 6.55f), V(-8.22f, 4.07f, 6.14f), V(-8.49f, 2.25f, 5.99f), V(-8.45f, 1.29f, 6.01f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(-.86f, .02f, -.49f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.47f, 6.07f, 8.39f), V(-8.18f, 4.45f, 8.82f), V(-8.45f, 2.98f, 8.98f), V(-8.42f, 2.21f, 8.96f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(-.85f, .02f, .51f)); // haybellow.py:16 hank, painted there
        s.Use("ft-1False");
        s.Loft([V(-5.89f, 6.07f, -8.74f), V(-5.89f, 4.07f, -7.91f), V(-5.89f, 2.25f, -7.6f), V(-5.89f, 1.29f, -7.64f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.01f, .02f, 1)); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.29f, 6.07f, -9.66f), V(-3.57f, 4.45f, -9.25f), V(-3.3f, 2.98f, -9.1f), V(-3.33f, 2.21f, -9.12f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.88f, .02f, .5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-4.3f, 6.07f, -11.51f), V(-3.58f, 4.07f, -11.93f), V(-3.31f, 2.25f, -12.08f), V(-3.35f, 1.29f, -12.07f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.87f, .02f, -.5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-5.9f, 6.07f, -12.42f), V(-5.91f, 4.45f, -13.25f), V(-5.91f, 2.98f, -13.56f), V(-5.91f, 2.21f, -13.52f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(0, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.49f, 6.07f, -11.48f), V(-8.22f, 4.07f, -11.89f), V(-8.49f, 2.25f, -12.04f), V(-8.45f, 1.29f, -12.02f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(-.86f, .02f, -.49f)); // haybellow.py:16 hank, painted there
        s.Loft([V(-7.47f, 6.07f, -9.64f), V(-8.18f, 4.45f, -9.21f), V(-8.45f, 2.98f, -9.05f), V(-8.42f, 2.21f, -9.07f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(-.85f, .02f, .51f)); // haybellow.py:16 hank, painted there
        s.Use("ft1True");
        s.Loft([V(5.89f, 6.07f, 11.68f), V(5.89f, 4.07f, 12.52f), V(5.89f, 2.25f, 12.82f), V(5.89f, 1.29f, 12.79f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.01f, .02f, 1)); // haybellow.py:16 hank, painted there
        s.Loft([V(7.48f, 6.07f, 10.76f), V(8.21f, 4.45f, 11.17f), V(8.47f, 2.98f, 11.33f), V(8.44f, 2.21f, 11.31f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.88f, .02f, .5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(7.48f, 6.07f, 8.92f), V(8.19f, 4.07f, 8.5f), V(8.46f, 2.25f, 8.34f), V(8.43f, 1.29f, 8.36f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.87f, .02f, -.5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(5.87f, 6.07f, 8), V(5.87f, 4.45f, 7.17f), V(5.86f, 2.98f, 6.86f), V(5.86f, 2.21f, 6.9f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(0, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Loft([V(4.28f, 6.07f, 8.94f), V(3.56f, 4.07f, 8.53f), V(3.29f, 2.25f, 8.38f), V(3.32f, 1.29f, 8.4f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(-.86f, .02f, -.49f)); // haybellow.py:16 hank, painted there
        s.Loft([V(4.31f, 6.07f, 10.79f), V(3.59f, 4.45f, 11.21f), V(3.33f, 2.98f, 11.37f), V(3.36f, 2.21f, 11.35f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(-.85f, .02f, .51f)); // haybellow.py:16 hank, painted there
        s.Use("ft1False");
        s.Loft([V(5.89f, 6.07f, -11.13f), V(5.89f, 4.07f, -10.3f), V(5.89f, 2.25f, -9.99f), V(5.89f, 1.29f, -10.03f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.01f, .02f, 1)); // haybellow.py:16 hank, painted there
        s.Loft([V(7.48f, 6.07f, -12.06f), V(8.21f, 4.45f, -11.64f), V(8.47f, 2.98f, -11.49f), V(8.44f, 2.21f, -11.51f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.88f, .02f, .5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(7.48f, 6.07f, -13.9f), V(8.19f, 4.07f, -14.32f), V(8.46f, 2.25f, -14.48f), V(8.43f, 1.29f, -14.46f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.87f, .02f, -.5f)); // haybellow.py:16 hank, painted there
        s.Loft([V(5.87f, 6.07f, -14.81f), V(5.87f, 4.45f, -15.64f), V(5.86f, 2.98f, -15.95f), V(5.86f, 2.21f, -15.92f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(0, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Loft([V(4.28f, 6.07f, -13.87f), V(3.56f, 4.07f, -14.28f), V(3.29f, 2.25f, -14.43f), V(3.32f, 1.29f, -14.42f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(-.86f, .02f, -.49f)); // haybellow.py:16 hank, painted there
        s.Loft([V(4.31f, 6.07f, -12.03f), V(3.59f, 4.45f, -11.6f), V(3.33f, 2.98f, -11.45f), V(3.36f, 2.21f, -11.46f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(-.85f, .02f, .51f)); // haybellow.py:16 hank, painted there
        s.Use("tail");
        s.Loft([V(0, 15.92f, -20.61f), V(-.54f, 12.36f, -21.47f), V(-1.03f, 9.15f, -21.58f), V(-1.29f, 7.45f, -21.34f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], hay, up: V(.01f, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Loft([V(0, 15.92f, -20.61f), V(0, 12.36f, -21.47f), V(0, 9.15f, -21.58f), V(0, 7.45f, -21.34f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haypale, up: V(.01f, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Loft([V(0, 15.92f, -20.61f), V(.54f, 12.36f, -21.47f), V(1.03f, 9.15f, -21.58f), V(1.29f, 7.45f, -21.34f)], [1.03f, 1.38f, .97f, .09f], [.47f, .47f, .38f, .07f], haydark, up: V(.01f, .02f, -1)); // haybellow.py:16 hank, painted there
        s.Use("rest");
        s.Alone(s.Loft([V(-1.84f, 38.9f, 4.31f), V(-1.79f, 42.95f, 4.68f)], [.22f, .2f], null, haydark)); // haybellow.py:39 poppy
        s.Alone(s.Ball(V(-1.79f, 43.6f, 5.46f), V(.51f, .46f, .46f), bullpit).Light(.2f)); // haybellow.py:39 poppy
        s.Alone(s.Loft([V(2.58f, 35.27f, -2.42f), V(2.76f, 39.32f, -2.05f)], [.22f, .2f], null, haydark)); // haybellow.py:39 poppy
        s.Alone(s.Ball(V(2.76f, 39.96f, -1.27f), V(.51f, .46f, .46f), bullpit).Light(.2f)); // haybellow.py:39 poppy
        s.Alone(s.Loft([V(-1.1f, 33.95f, -10.41f), V(-1.06f, 38, -10.04f)], [.22f, .2f], null, haydark)); // haybellow.py:39 poppy
        s.Alone(s.Ball(V(-1.06f, 38.65f, -9.26f), V(.51f, .46f, .46f), bullpit).Light(.2f)); // haybellow.py:39 poppy
        s.Alone(s.Loft([V(0, 24.25f, 26.29f), V(0, 23, 28.44f), V(0, 22.4f, 30.03f)], [3.04f, 3.5f, 2.21f], [2.3f, 2.58f, 1.75f], bullnose, up: V(0, 1.1f, .07f))); // haybellow.py:22 bull_head
        s.Alone(s.Loft([V(0, 23.77f, 20.78f), V(0, 21.28f, 25.09f), V(0, 20.29f, 28.08f)], [2.76f, 2.12f, 1.47f], [1.66f, 1.29f, .92f], bullhide, up: V(0, 1.1f, .07f)).Light(-.08f)); // haybellow.py:22 bull_head
        s.Alone(s.Ball(V(1.72f, 23.08f, 30.48f), V(.74f, .57f, .55f), bullpit).Pair()); // haybellow.py:24 bull_head
        s.Alone(s.Loft([V(-3.3f, 27.03f, 25.14f), V(-3.62f, 26.94f, 24.79f), V(-3.93f, 26.84f, 24.44f), V(-4.24f, 26.75f, 24.1f), V(-4.55f, 26.65f, 23.75f), V(-4.87f, 26.56f, 23.41f), V(-5.18f, 26.46f, 23.06f)], [0, .45f, .56f, .6f, .56f, .45f, 0], [0, .71f, .9f, .95f, .9f, .71f, 0], bulleye, up: V(-.12f, .98f, -.16f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(-4.05f, 28.58f, 18.23f), V(-7.69f, 27.16f, 17.95f), V(-10.73f, 25.1f, 18.43f)], [1.1f, 1.84f, .28f], [.55f, .74f, .18f], bullhide, up: V(0, .4f, 1))); // haybellow.py:25 bull_head
        s.Alone(s.Loft([V(5.18f, 26.46f, 23.06f), V(4.87f, 26.56f, 23.41f), V(4.55f, 26.65f, 23.75f), V(4.24f, 26.75f, 24.1f), V(3.93f, 26.84f, 24.44f), V(3.62f, 26.94f, 24.79f), V(3.3f, 27.03f, 25.14f)], [0, .45f, .56f, .6f, .56f, .45f, 0], [0, .71f, .9f, .95f, .9f, .71f, 0], bulleye, up: V(.12f, .98f, -.16f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(4.05f, 28.58f, 18.23f), V(7.69f, 28.01f, 18), V(10.73f, 25.95f, 18.48f)], [1.1f, 1.84f, .28f], [.55f, .74f, .18f], bullhide, up: V(0, .4f, 1))); // haybellow.py:25 bull_head
        s.Alone(s.Loft([V(-5.89f, 20.7f, 8.83f), V(-5.89f, 10.9f, 7.54f), V(-5.89f, 3.13f, 7.73f)], [3.68f, 2.76f, 2.21f], [4.23f, 3.13f, 2.39f], bullhide, up: V(0, 0, 1))); // haybellow.py:66 haybellow
        s.Alone(s.Loft([V(-6.9f, 3.31f, 7.36f), V(-7.13f, 1.75f, 8.19f), V(-7.27f, .28f, 9.2f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(-4.88f, 3.31f, 7.36f), V(-4.65f, 1.75f, 8.19f), V(-4.51f, .28f, 9.2f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(-5.89f, 20.7f, -11.59f), V(-5.89f, 10.9f, -11.68f), V(-5.89f, 3.13f, -10.3f)], [3.68f, 2.76f, 2.21f], [4.23f, 3.13f, 2.39f], bullhide, up: V(0, 0, 1))); // haybellow.py:66 haybellow
        s.Alone(s.Loft([V(-6.9f, 3.31f, -10.67f), V(-7.13f, 1.75f, -9.84f), V(-7.27f, .28f, -8.83f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(-4.88f, 3.31f, -10.67f), V(-4.65f, 1.75f, -9.84f), V(-4.51f, .28f, -8.83f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(5.89f, 20.7f, 8.83f), V(5.89f, 10.9f, 8.74f), V(5.89f, 3.13f, 10.12f)], [3.68f, 2.76f, 2.21f], [4.23f, 3.13f, 2.39f], bullhide, up: V(0, 0, 1))); // haybellow.py:66 haybellow
        s.Alone(s.Loft([V(4.88f, 3.31f, 9.75f), V(4.65f, 1.75f, 10.58f), V(4.51f, .28f, 11.59f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(6.9f, 3.31f, 9.75f), V(7.13f, 1.75f, 10.58f), V(7.27f, .28f, 11.59f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(5.89f, 20.7f, -11.59f), V(5.89f, 10.9f, -12.88f), V(5.89f, 3.13f, -12.7f)], [3.68f, 2.76f, 2.21f], [4.23f, 3.13f, 2.39f], bullhide, up: V(0, 0, 1))); // haybellow.py:66 haybellow
        s.Alone(s.Loft([V(4.88f, 3.31f, -13.06f), V(4.65f, 1.75f, -12.24f), V(4.51f, .28f, -11.22f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(6.9f, 3.31f, -13.06f), V(7.13f, 1.75f, -12.24f), V(7.27f, .28f, -11.22f)], [1.47f, 1.66f, 1.38f], [1.75f, 2.02f, 1.56f], bullhoof, up: V(0, 1, .2f))); // haybellow.py:67 haybellow
        s.Alone(s.Loft([V(0, 27.14f, -16.56f), V(0, 22.54f, -19.87f), V(0, 15.18f, -20.61f)], [1.1f, .83f, .74f], null, haydark)); // haybellow.py:69 haybellow
    }
}
