using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Squallard
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(11)] public static void Make(Sculpt s)
    {
        var gale = new Coat(Stuff.Skin, 0x35787D, 0x1A4853, Gloss: 0); // 08141D 0E2431 133440 1A4853 245E68 35787D 549792 86B9AB C4DFCA
        var bill = new Coat(Stuff.Skin, 0xE39A3F, 0xB06224, Gloss: .3f); // 33180F 6B3418 8E4A1D B06224 CD7E2C E39A3F F2B65A FBCF7F FFE6A6
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var ice_eye = new Coat(Stuff.Ember, 0x62BFE0, Gloss: 0, Glow: .9f); // 2C6F98 2C6F98 62BFE0 D3F7FF
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var down = new Coat(Stuff.Feather, 0xDBCEB1, 0xB1A08C, Gloss: 0); // 3A3234 7A6C66 968679 B1A08C C8B99F DBCEB1 EBDFC2 F5ECD2 FBF6E2
        var night = new Coat(Stuff.Skin, 0x234052, 0x162839, Gloss: 0); // 070D17 0D1826 11202F 162839 1B3344 234052 2E5061 426777 5C8390

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("bird");
        s.Loft([V(0, 19.63f, -14.95f), V(0, 20.93f, -9.1f), V(0, 23.53f, -1.04f), V(0, 27.69f, 4.68f), V(0, 33.67f, 6.76f)], [1.56f, 4.55f, 6.89f, 6.76f, 4.03f], [1.56f, 4.42f, 7.02f, 6.89f, 4.16f], gale, up: V(0, .8f, -.6f)); // finch.py:21 puffinch, painted there
        s.Loft([V(0, 36.48f, 3.69f), V(0, 38.58f, 5.33f), V(0, 39.17f, 9.07f), V(0, 38.47f, 12.58f), V(0, 37.77f, 14.46f)], [3.64f, 5.85f, 6.63f, 4.94f, 2.47f], [3.38f, 5.59f, 6.37f, 4.68f, 2.34f], gale); // finch.py:24 puffinch, painted there
        s.Loft([V(3.51f, 40.87f, 9.78f), V(4.74f, 40.63f, 11.53f), V(3.39f, 39.7f, 13.64f)], [.45f, .65f, .19f], [.39f, .45f, .13f], gale).Light(.1f).Pair(); // finch.py:28 puffinch
        s.Use("bill");
        s.Loft([V(0, 38.47f, 13.29f), V(0, 38.94f, 16.33f), V(0, 38.47f, 19.84f), V(0, 35.66f, 21.59f)], [2.6f, 1.95f, 1.3f, .13f], [2.21f, 1.69f, 1.3f, .13f], bill, sq: 2.3f); // finch.py:26 puffinch
        s.Use("bill2");
        s.Loft([V(0, 37, 13.52f), V(0, 36.77f, 15.28f), V(0, 36.65f, 18.9f)], [2.08f, 1.49f, .16f], [1.17f, .84f, .13f], bill).Light(-.14f); // finch.py:26 puffinch
        s.Use("crest2");
        s.Loft([V(0, 43.73f, 10.24f), V(.06f, 49.2f, 3.57f), V(.13f, 51.82f, -4.67f)], [1.2f, 1.49f, .13f], [.82f, .67f, .1f], gale, up: V(0, 1, .4f)).Light(.05f); // finch.py:31 puffinch, painted there
        s.Loft([V(1.64f, 43.16f, 9.75f), V(2.36f, 47.86f, 4.41f), V(3.07f, 49.71f, -2.49f)], [1.14f, 1.43f, .13f], [.79f, .64f, .1f], gale, up: V(0, 1, .4f)).Light(.15f); // finch.py:31 puffinch, painted there
        s.Loft([V(.94f, 43.4f, 9.96f), V(1.37f, 50.21f, 7.4f), V(1.81f, 54.16f, 3.28f)], [.94f, 1.17f, .13f], [.64f, .53f, .1f], gale, up: V(0, 1, .4f)).Light(.1f); // finch.py:31 puffinch, painted there
        s.Use("crest");
        s.Loft([V(-1.64f, 43.16f, 9.75f), V(-2.23f, 47.77f, 4.56f), V(-2.82f, 49.52f, -2.19f)], [1.14f, 1.43f, .13f], [.79f, .64f, .1f], gale, up: V(0, 1, .4f)).Light(.1f); // finch.py:31 puffinch, painted there
        s.Loft([V(-.7f, 43.49f, 9.45f), V(-.92f, 50.16f, 5.65f), V(-1.14f, 53.97f, .3f)], [1.04f, 1.3f, .13f], [.71f, .58f, .1f], gale, up: V(0, 1, .4f)).Light(.05f); // finch.py:31 puffinch, painted there
        s.Use("down0");
        s.Loft([V(4.59f, 23.01f, 3.97f), V(5.52f, 19.5f, 3.73f), V(4.69f, 15.99f, 1.95f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.76f, .01f, .66f)).Light(.01f).Pair(); // finch.py:34 puffinch
        s.Loft([V(3.28f, 23.01f, 5.01f), V(3.94f, 19.5f, 4.88f), V(3.35f, 15.99f, 2.78f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.55f, .01f, .84f)).Light(-.02f).Pair(); // finch.py:34 puffinch
        s.Loft([V(1.71f, 23.01f, 5.66f), V(2.05f, 19.5f, 5.61f), V(1.74f, 15.99f, 3.3f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.29f, .01f, .96f)).Light(.01f).Pair(); // finch.py:34 puffinch
        s.Loft([V(0, 23.01f, 5.89f), V(0, 19.5f, 5.86f), V(0, 15.99f, 3.49f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.01f, .01f, 1)).Light(-.02f); // finch.py:34 puffinch
        s.Use("down1");
        s.Loft([V(4.84f, 30.03f, 7.03f), V(5.77f, 26.91f, 6.77f), V(4.94f, 23.79f, 4.97f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.76f, .01f, .66f)).Light(-.02f).Pair(); // finch.py:34 puffinch
        s.Loft([V(2.66f, 30.03f, 8.52f), V(3.17f, 26.91f, 8.41f), V(2.71f, 23.79f, 6.16f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.42f, .01f, .91f)).Light(.01f).Pair(); // finch.py:34 puffinch
        s.Loft([V(0, 30.03f, 9.05f), V(0, 26.91f, 8.99f), V(0, 23.79f, 6.59f)], [1.95f, 2.47f, .26f], [1.04f, .91f, .13f], down, up: V(.01f, .01f, 1)).Light(-.02f); // finch.py:34 puffinch
        s.Use("wing-10");
        s.Loft([V(5.85f, 28.21f, 3.38f), V(6.01f, 26.81f, .38f), V(6.22f, 24.84f, -3.83f), V(6.37f, 23.53f, -6.63f)], [1.14f, 2.16f, 2.27f, .57f], [.64f, .64f, .51f, .1f], night, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.28f, 27.35f, 2.71f), V(6.14f, 26, -1.64f), V(5.94f, 24.12f, -7.73f), V(5.81f, 22.86f, -11.79f)], [1.09f, 2.07f, 2.18f, .55f], [.61f, .61f, .49f, .1f], night, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.6f, 26.71f, 2.32f), V(6.2f, 25.36f, -3.46f), V(5.63f, 23.46f, -11.56f), V(5.26f, 22.19f, -16.96f)], [1.04f, 1.98f, 2.09f, .52f], [.58f, .58f, .47f, .1f], night, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.88f, 26.14f, 2.12f), V(6.23f, 24.76f, -5.15f), V(5.31f, 22.82f, -15.33f), V(4.7f, 21.52f, -22.12f)], [1, 1.9f, 2, .5f], [.56f, .56f, .45f, .1f], night, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Use("wing-11");
        s.Loft([V(6.1f, 27.72f, 2.98f), V(6.1f, 26.36f, -.68f), V(6.09f, 24.46f, -5.8f), V(6.09f, 23.2f, -9.21f)], [1.11f, 2.12f, 2.23f, .56f], [.62f, .62f, .5f, .1f], night, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.44f, 27.02f, 2.49f), V(6.17f, 25.67f, -2.57f), V(5.79f, 23.79f, -9.65f), V(5.53f, 22.53f, -14.37f)], [1.07f, 2.03f, 2.14f, .53f], [.6f, .6f, .48f, .1f], night, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.74f, 26.42f, 2.2f), V(6.21f, 25.05f, -4.32f), V(5.47f, 23.14f, -13.45f), V(4.98f, 21.86f, -19.54f)], [1.02f, 1.94f, 2.04f, .51f], [.57f, .57f, .46f, .1f], night, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(7.02f, 25.87f, 2.08f), V(6.24f, 24.47f, -5.95f), V(5.15f, 22.5f, -17.2f), V(4.42f, 21.19f, -24.7f)], [.97f, 1.85f, 1.95f, .49f], [.55f, .55f, .44f, .1f], night, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Use("cov-1");
        s.Loft([V(6.45f, 30.15f, 4.16f), V(6.91f, 29.12f, 1.9f), V(7.56f, 27.69f, -1.27f), V(7.99f, 26.74f, -3.38f)], [1.23f, 2.35f, 2.47f, .62f], [.99f, .99f, .79f, .1f], gale, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(6.74f, 29.37f, 3.87f), V(7.07f, 28.27f, 1.5f), V(7.52f, 26.72f, -1.82f), V(7.82f, 25.7f, -4.03f)], [1.23f, 2.35f, 2.47f, .62f], [.99f, .99f, .79f, .1f], gale, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(7.03f, 28.59f, 3.58f), V(7.22f, 27.41f, 1.1f), V(7.49f, 25.76f, -2.37f), V(7.66f, 24.66f, -4.68f)], [1.23f, 2.35f, 2.47f, .62f], [.99f, .99f, .79f, .1f], gale, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(7.33f, 27.81f, 3.28f), V(7.38f, 26.55f, .7f), V(7.45f, 24.79f, -2.92f), V(7.5f, 23.62f, -5.33f)], [1.23f, 2.35f, 2.47f, .62f], [.99f, .99f, .79f, .1f], gale, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(7.62f, 27.03f, 2.99f), V(7.53f, 25.69f, .3f), V(7.42f, 23.82f, -3.47f), V(7.34f, 22.58f, -5.98f)], [1.23f, 2.35f, 2.47f, .62f], [.99f, .99f, .79f, .1f], gale, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(5.07f, 29.51f, 4.68f), V(6.43f, 28.21f, 3.9f), V(7.02f, 26.13f, 2.73f)], [1.95f, 1.82f, 1.04f], [1.82f, 1.56f, .91f], gale).Light(.08f).Pair(); // finch.py:41 puffinch
        s.Use("wing10");
        s.Use("wing11");
        s.Use("cov1");
        s.Use("tail0");
        s.Loft([V(1.17f, 20.15f, -9.88f), V(1.99f, 18.9f, -17.72f), V(3.14f, 17.15f, -28.69f), V(3.9f, 15.99f, -36.01f)], [.88f, 1.67f, 1.75f, .44f], [.49f, .49f, .39f, .1f], gale, up: V(0, 1, .2f)).Light(.04f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(0, 20.15f, -9.88f), V(0, 19.14f, -14.13f), V(0, 17.72f, -20.08f), V(0, 16.77f, -24.05f)], [.88f, 1.67f, 1.75f, .44f], [.49f, .49f, .39f, .1f], gale, up: V(0, 1, .2f)).Light(.04f); // finch.py:12 feather, painted there
        s.Use("tail1");
        s.Loft([V(.58f, 20.15f, -9.88f), V(.99f, 19.02f, -15.93f), V(1.57f, 17.44f, -24.39f), V(1.95f, 16.38f, -30.03f)], [.88f, 1.67f, 1.75f, .44f], [.49f, .49f, .39f, .1f], night, up: V(0, 1, .2f)).Light(.04f).Pair(); // finch.py:12 feather, painted there
        s.Use("leg-1");
        s.Loft([V(3.3f, 11.96f, -.25f), V(3.44f, 8.45f, -1.3f), V(3.77f, .65f, 1.82f)], [.94f, .78f, .71f], null, bill, up: V(0, 0, 1)).Light(-.1f).Pair(); // finch.py:48 puffinch
        s.Loft([V(3.77f, .65f, 1.82f), V(5.04f, 1.01f, 3.98f), V(5.89f, .49f, 5.42f)], [.65f, .42f, .19f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Loft([V(3.77f, .65f, 1.82f), V(3.77f, 1.01f, 4.36f), V(3.77f, .49f, 6.05f)], [.65f, .42f, .19f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Loft([V(3.77f, .65f, 1.82f), V(2.5f, 1.01f, 3.98f), V(1.65f, .49f, 5.42f)], [.65f, .42f, .19f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Loft([V(3.77f, .65f, 1.82f), V(3.77f, 1.01f, .26f), V(3.77f, .49f, -.78f)], [.65f, .42f, .19f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Use("leg1");
        s.Use("rest");
        s.Alone(s.Ball(V(4.62f, 38.99f, 11.71f), V(1.47f, 1.47f, 1.47f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(4.94f, 39.03f, 11.97f), V(1.26f, 1.17f, 1.26f), ice_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.21f, 39.06f, 12.3f), V(.93f, 1.01f, .93f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(5.52f, 39.81f, 12.59f), V(.41f, .41f, .41f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(3.12f, 16.25f, 1.04f), V(3.31f, 11.57f, -.36f)], [2.65f, 1.25f], [3.21f, 1.52f], down, up: V(0, 0, 1)).Light(-.12f).Pair()); // finch.py:48 puffinch
    }
}
