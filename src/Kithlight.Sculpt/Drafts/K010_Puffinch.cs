using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Puffinch
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(10)] public static void Make(Sculpt s)
    {
        var teal = new Coat(Stuff.Skin, 0x448C80, 0x215A5E, Gloss: 0); // 0C1A22 12303A 19434B 215A5E 2D7270 448C80 6AA992 9BC9A8 CFE5C0
        var bill = new Coat(Stuff.Skin, 0xE39A3F, 0xB06224, Gloss: .3f); // 33180F 6B3418 8E4A1D B06224 CD7E2C E39A3F F2B65A FBCF7F FFE6A6
        var eye = new Coat(Stuff.Ember, 0x2E2430, Gloss: 0, Glow: .9f); // 0B0910 100C14 1A141D 2E2430 54424C
        var ice_eye = new Coat(Stuff.Ember, 0x62BFE0, Gloss: 0, Glow: .9f); // 2C6F98 2C6F98 62BFE0 D3F7FF
        var glint = new Coat(Stuff.Ember, 0xFFFFFF, Gloss: 0, Glow: .9f); // CFE0E6 E8F3F2 FFFFFF
        var down = new Coat(Stuff.Feather, 0xDBCEB1, 0xB1A08C, Gloss: 0); // 3A3234 7A6C66 968679 B1A08C C8B99F DBCEB1 EBDFC2 F5ECD2 FBF6E2
        var mask = new Coat(Stuff.Skin, 0x1F3E46, 0x172C36, Gloss: 0); // 0A1219 101F28 13252F 172C36 1B353E 1F3E46 264950 2F575C 3A666A

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("bird");
        s.Loft([V(0, 9.6f, -9), V(0, 10.4f, -5.6f), V(0, 12, -.6f), V(0, 14.6f, 3.4f), V(0, 18.4f, 4.2f)], [1.6f, 4.3f, 6.5f, 6.2f, 4.1f], [1.5f, 4, 6.3f, 6, 4], teal, up: V(0, .8f, -.6f)); // finch.py:21 puffinch, painted there
        s.Loft([V(0, 18.8f, 1), V(0, 20.6f, 2.4f), V(0, 21.1f, 5.6f), V(0, 20.5f, 8.6f), V(0, 19.9f, 10.2f)], [2.8f, 4.5f, 5.1f, 3.8f, 1.9f], [2.6f, 4.3f, 4.9f, 3.6f, 1.8f], teal); // finch.py:24 puffinch, painted there
        s.Loft([V(3, 22.55f, 6.2f), V(4.05f, 22.35f, 7.7f), V(2.9f, 21.55f, 9.5f)], [.35f, .5f, .15f], [.3f, .35f, .1f], teal).Light(.1f).Pair(); // finch.py:28 puffinch
        s.Use("bill");
        s.Loft([V(0, 20.35f, 9.4f), V(0, 20.4f, 11), V(0, 19.65f, 13.8f)], [2, 1.45f, .12f], [1.55f, 1.15f, .1f], bill, sq: 2.3f); // finch.py:26 puffinch
        s.Use("bill2");
        s.Loft([V(0, 19.25f, 9.4f), V(0, 19.05f, 10.9f), V(0, 18.95f, 12.8f)], [1.6f, 1.15f, .12f], [.9f, .65f, .1f], bill).Light(-.14f); // finch.py:26 puffinch
        s.Use("crest2");
        s.Loft([V(0, 25, 6.6f), V(.05f, 28.45f, 3.71f), V(.11f, 29.71f, -.37f)], [1, 1.25f, .1f], [.69f, .56f, .08f], teal, up: V(0, 1, .4f)).Light(.05f); // finch.py:31 puffinch
        s.Loft([V(1.3f, 24.54f, 6.21f), V(1.87f, 27.78f, 4.11f), V(2.45f, 28.81f, .82f)], [.92f, 1.15f, .1f], [.63f, .52f, .08f], teal, up: V(0, 1, .4f)).Light(.15f); // finch.py:31 puffinch
        s.Loft([V(2.2f, 24.23f, 5.94f), V(3.13f, 26.87f, 4.91f), V(4.07f, 27.31f, 2.69f)], [.8f, 1, .1f], [.55f, .45f, .08f], teal, up: V(0, 1, .4f)).Light(.1f).Pair(); // finch.py:31 puffinch
        s.Use("crest");
        s.Loft([V(-1.3f, 24.54f, 6.21f), V(-1.77f, 27.8f, 4.2f), V(-2.23f, 28.85f, .99f)], [.92f, 1.15f, .1f], [.63f, .52f, .08f], teal, up: V(0, 1, .4f)).Light(.1f); // finch.py:31 puffinch
        s.Loft([V(-.5f, 24.82f, 5.95f), V(-.65f, 28.89f, 4.75f), V(-.79f, 30.75f, 2.35f)], [.8f, 1, .1f], [.55f, .45f, .08f], teal, up: V(0, 1, .4f)).Light(.05f); // finch.py:31 puffinch
        s.Use("down0");
        s.Loft([V(4.21f, 11.2f, 3.6f), V(4.93f, 8.5f, 3.36f), V(4.29f, 5.8f, 1.93f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.76f, .01f, .66f)).Light(.01f).Pair(); // finch.py:34 puffinch
        s.Loft([V(3.01f, 11.2f, 4.55f), V(3.52f, 8.5f, 4.38f), V(3.07f, 5.8f, 2.7f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.55f, .01f, .84f)).Light(-.02f).Pair(); // finch.py:34 puffinch
        s.Loft([V(1.57f, 11.2f, 5.15f), V(1.83f, 8.5f, 5.03f), V(1.6f, 5.8f, 3.18f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.29f, .01f, .96f)).Light(.01f).Pair(); // finch.py:34 puffinch
        s.Loft([V(0, 11.2f, 5.35f), V(0, 8.5f, 5.25f), V(0, 5.8f, 3.34f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.01f, .01f, 1)).Light(-.02f); // finch.py:34 puffinch
        s.Use("down1");
        s.Loft([V(4.43f, 15.8f, 5.98f), V(5.15f, 13.4f, 5.73f), V(4.52f, 11, 4.28f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.76f, .01f, .66f)).Light(-.02f).Pair(); // finch.py:34 puffinch
        s.Loft([V(2.43f, 15.8f, 7.35f), V(2.83f, 13.4f, 7.18f), V(2.48f, 11, 5.38f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.42f, .01f, .91f)).Light(.01f).Pair(); // finch.py:34 puffinch
        s.Loft([V(0, 15.8f, 7.83f), V(0, 13.4f, 7.7f), V(0, 11, 5.77f)], [1.5f, 1.9f, .2f], [.8f, .7f, .1f], down, up: V(.01f, .01f, 1)).Light(-.02f); // finch.py:34 puffinch
        s.Use("wing-10");
        s.Loft([V(5.4f, 14.8f, 2.6f), V(5.49f, 13.96f, .74f), V(5.62f, 12.78f, -1.86f), V(5.7f, 12, -3.6f)], [.87f, 1.66f, 1.75f, .44f], [.49f, .49f, .39f, .08f], mask, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(5.77f, 14.21f, 2.08f), V(5.62f, 13.39f, -.26f), V(5.41f, 12.25f, -3.53f), V(5.27f, 11.49f, -5.71f)], [.84f, 1.59f, 1.68f, .42f], [.47f, .47f, .38f, .08f], mask, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.04f, 13.78f, 1.79f), V(5.68f, 12.94f, -1.1f), V(5.18f, 11.76f, -5.14f), V(4.84f, 10.97f, -7.83f)], [.8f, 1.53f, 1.61f, .4f], [.45f, .45f, .36f, .08f], mask, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.28f, 13.39f, 1.63f), V(5.72f, 12.51f, -1.84f), V(4.94f, 11.28f, -6.7f), V(4.41f, 10.46f, -9.94f)], [.77f, 1.46f, 1.54f, .38f], [.43f, .43f, .34f, .08f], mask, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather, painted there
        s.Use("wing-11");
        s.Loft([V(5.61f, 14.46f, 2.29f), V(5.57f, 13.65f, .21f), V(5.52f, 12.5f, -2.71f), V(5.49f, 11.74f, -4.66f)], [.86f, 1.63f, 1.71f, .43f], [.48f, .48f, .38f, .08f], mask, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(5.91f, 13.99f, 1.92f), V(5.65f, 13.16f, -.69f), V(5.3f, 12, -4.34f), V(5.06f, 11.23f, -6.77f)], [.82f, 1.56f, 1.64f, .41f], [.46f, .46f, .37f, .08f], mask, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.16f, 13.58f, 1.69f), V(5.7f, 12.72f, -1.48f), V(5.06f, 11.52f, -5.92f), V(4.63f, 10.71f, -8.89f)], [.79f, 1.49f, 1.57f, .39f], [.44f, .44f, .35f, .08f], mask, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Loft([V(6.4f, 13.2f, 1.6f), V(5.74f, 12.3f, -2.18f), V(4.82f, 11.04f, -7.47f), V(4.2f, 10.2f, -11)], [.75f, 1.42f, 1.5f, .37f], [.42f, .42f, .34f, .08f], mask, up: V(.92f, .38f, 0)).Light(.08f).Pair(); // finch.py:12 feather, painted there
        s.Use("cov-1");
        s.Loft([V(5.86f, 16.29f, 3.2f), V(6.19f, 15.65f, 1.46f), V(6.64f, 14.76f, -.98f), V(6.94f, 14.17f, -2.6f)], [.95f, 1.8f, 1.9f, .47f], [.76f, .76f, .61f, .08f], teal, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(6.11f, 15.74f, 2.97f), V(6.32f, 15.03f, 1.15f), V(6.62f, 14.03f, -1.4f), V(6.82f, 13.37f, -3.1f)], [.95f, 1.8f, 1.9f, .47f], [.76f, .76f, .61f, .08f], teal, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(6.36f, 15.19f, 2.75f), V(6.46f, 14.4f, .84f), V(6.6f, 13.3f, -1.82f), V(6.69f, 12.57f, -3.6f)], [.95f, 1.8f, 1.9f, .47f], [.76f, .76f, .61f, .08f], teal, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(6.61f, 14.64f, 2.52f), V(6.6f, 13.78f, .54f), V(6.58f, 12.57f, -2.25f), V(6.57f, 11.77f, -4.1f)], [.95f, 1.8f, 1.9f, .47f], [.76f, .76f, .61f, .08f], teal, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(6.86f, 14.09f, 2.3f), V(6.74f, 13.15f, .23f), V(6.56f, 11.84f, -2.67f), V(6.44f, 10.97f, -4.6f)], [.95f, 1.8f, 1.9f, .47f], [.76f, .76f, .61f, .08f], teal, up: V(.92f, .38f, 0)).Light(.05f).Pair(); // finch.py:12 feather
        s.Loft([V(4.8f, 15.8f, 3.6f), V(5.9f, 14.9f, 3), V(6.4f, 13.4f, 2.1f)], [1.5f, 1.4f, .8f], [1.4f, 1.2f, .7f], teal).Light(.08f).Pair(); // finch.py:41 puffinch
        s.Use("wing10");
        s.Use("wing11");
        s.Use("cov1");
        s.Use("tail0");
        s.Loft([V(.9f, 10, -7.6f), V(1.26f, 9.28f, -10.36f), V(1.76f, 8.27f, -14.22f), V(2.1f, 7.6f, -16.8f)], [.67f, 1.28f, 1.35f, .34f], [.38f, .38f, .3f, .08f], teal, up: V(0, 1, .2f)).Light(.04f).Pair(); // finch.py:12 feather
        s.Loft([V(0, 10, -7.6f), V(0, 9.34f, -9.94f), V(0, 8.42f, -13.22f), V(0, 7.8f, -15.4f)], [.67f, 1.28f, 1.35f, .34f], [.38f, .38f, .3f, .08f], teal, up: V(0, 1, .2f)).Light(.04f); // finch.py:12 feather
        s.Use("tail1");
        s.Loft([V(.45f, 10, -7.6f), V(.63f, 9.31f, -10.15f), V(.88f, 8.34f, -13.72f), V(1.05f, 7.7f, -16.1f)], [.67f, 1.28f, 1.35f, .34f], [.38f, .38f, .3f, .08f], mask, up: V(0, 1, .2f)).Light(.04f).Pair(); // finch.py:12 feather
        s.Use("leg-1");
        s.Loft([V(2.4f, 7, .8f), V(2.65f, 3.75f, 0), V(2.9f, .5f, 1.4f)], [.72f, .6f, .55f], null, bill, up: V(0, 0, 1)).Light(-.1f).Pair(); // finch.py:48 puffinch
        s.Loft([V(2.9f, .5f, 1.4f), V(3.68f, .79f, 2.73f), V(4.21f, .4f, 3.62f)], [.5f, .32f, .15f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Loft([V(2.9f, .5f, 1.4f), V(2.9f, .79f, 2.96f), V(2.9f, .4f, 4)], [.5f, .32f, .15f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Loft([V(2.9f, .5f, 1.4f), V(2.12f, .79f, 2.73f), V(1.59f, .4f, 3.62f)], [.5f, .32f, .15f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Loft([V(2.9f, .5f, 1.4f), V(2.9f, .79f, .44f), V(2.9f, .4f, -.2f)], [.5f, .32f, .15f], null, bill).Light(-.12f).Pair(); // finch.py:49 puffinch
        s.Use("leg1");
        s.Use("rest");
        s.Alone(s.Ball(V(3.95f, 20.95f, 7.85f), V(1.13f, 1.13f, 1.13f), eye).Pair()); // parts.py:12 eye
        s.Alone(s.Ball(V(4.19f, 20.98f, 8.05f), V(.97f, .9f, .97f), ice_eye).Light(-.1f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.4f, 21, 8.31f), V(.71f, .78f, .71f), eye).Light(-.5f).Pair()); // parts.py:13 eye
        s.Alone(s.Ball(V(4.64f, 21.58f, 8.53f), V(.31f, .31f, .31f), glint).Pair()); // parts.py:14 eye
        s.Alone(s.Loft([V(2.4f, 7, .8f), V(2.55f, 5.05f, .32f)], [1.7f, .8f], [1.9f, .9f], down, up: V(0, 0, 1)).Light(-.12f).Pair()); // finch.py:48 puffinch
    }
}
