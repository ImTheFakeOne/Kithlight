using Kithlight.Core.Models; using static Kithlight.Sculpting.Sculpt;
namespace Kithlight.Sculpting;

public static class Footnote
{
    // Drafted from our concept sculpt by Drafts/draft.py. Units: 24 to a yalm of the concept.
    [Kith(46)] public static void Make(Sculpt s)
    {
        var margin = new Coat(Stuff.Skin, 0x63429D, 0x3D2769, Gloss: 0); // 100A1C 1F1438 2D1C50 3D2769 4F3483 63429D 7C58B5 9974CA B796DE
        var marginlow = new Coat(Stuff.Skin, 0x462F74, 0x2D1D4E, Gloss: 0); // 0E0918 1A1130 23163E 2D1D4E 382561 462F74 563C87 674B9A 7A5CAC
        var milkfang = new Coat(Stuff.Horn, 0xB2A595, 0xB2A595, Gloss: 0); // 2A2028 8A7C78 B2A595 D3C8B3 EEE6D0
        var limefoot = new Coat(Stuff.WetSkin, 0x92B43B, 0x5B7E24, Gloss: 0); // 16210F 2F4618 44621D 5B7E24 769B2D 92B43B AECB4D C6DD6E DCEC92
        var inkpit = new Coat(Stuff.Skin, 0x171024, 0x0E0A18, Gloss: 0); // 0A0712 0E0A18 171024 2A1F3C
        var limeeye = new Coat(Stuff.Ember, 0xA4D42C, Gloss: 0, Glow: .9f); // 1C2C10 5C8A1C A4D42C E0F878
        var binding = new Coat(Stuff.Skin, 0xA23163, 0x701C47, Gloss: .2f); // 22081A 43102E 59153A 701C47 892455 A23163 BA4274 CE5D87 E07C9C
        var leafpage = new Coat(Stuff.Leaf, 0xE3D2AD, 0xBEA889, Gloss: 0); // 3A2A30 8A7460 A58F75 BEA889 D3BF9B E3D2AD EEE0C0 F5EBD0 FAF4E0

        // Joints: see docs/SCULPT.md. Everything hangs on "root" until you say otherwise.

        s.Use("hind");
        s.Loft([V(0, 7.5f, -3.58f), V(0, 8.62f, -5.38f), V(0, 8.85f, -8.51f), V(0, 7.84f, -11.65f), V(0, 7.17f, -12.99f)], [1.79f, 4.14f, 5.04f, 3.02f, .56f], [1.57f, 3.47f, 4.14f, 2.58f, .56f], margin); // footnote.py:61 footnote, painted there
        s.Use("fore");
        s.Loft([V(0, 7.17f, -4.03f), V(0, 7.95f, -1.57f), V(0, 9.39f, 3.13f), V(0, 9.09f, 5.81f), V(0, 8.62f, 7.24f)], [2.35f, 4.14f, 4.82f, 4.37f, 3.47f], [2.02f, 3.14f, 3.58f, 3.36f, 2.46f], margin); // footnote.py:62 footnote, painted there
        s.Use("jaw-1");
        s.Loft([V(1.29f, 7.78f, 6.19f), V(1.46f, 6.49f, 7.25f), V(1.42f, 5.03f, 7.23f)], [1.29f, 1.34f, .9f], [1.23f, 1.29f, .84f], marginlow).Pair(); // footnote.py:66 footnote
        s.Use("palp-1");
        s.Loft([V(-2.58f, 7.24f, 5.71f), V(-3.36f, 7.57f, 8.2f), V(-2.91f, 5.23f, 9.65f), V(-2.58f, 4.01f, 9.36f)], [.69f, .67f, .76f, .45f], null, marginlow); // footnote.py:67 footnote
        s.Use("palpt-1");
        s.Ball(V(-2.63f, 4.23f, 9.49f), V(.81f, .9f, .81f), limefoot); // footnote.py:67 footnote
        s.Use("eye-1.06.46");
        s.Loft([V(.25f, 10.22f, 7.57f), V(-.45f, 10.15f, 7.44f), V(-1.14f, 10.08f, 7.31f), V(-1.84f, 10.01f, 7.18f), V(-2.53f, 9.94f, 7.05f), V(-3.23f, 9.87f, 6.92f), V(-3.92f, 9.8f, 6.79f)], [0, .67f, .84f, .9f, .84f, .67f, 0], [0, 1.37f, 1.73f, 1.83f, 1.73f, 1.37f, 0], inkpit, up: V(-.06f, .98f, -.18f)); // anatomy.py:12 lambda
        s.Use("brow-1");
        s.Loft([V(.34f, 11.67f, 6.83f), V(1.85f, 11.95f, 6.95f), V(3.7f, 11.93f, 6.17f)], [.67f, .84f, .13f], [.5f, .5f, .11f], margin, up: V(.01f, .39f, .93f)).Light(.05f).Pair(); // anatomy.py:8 lock
        s.Use("jaw1");
        s.Use("palp1");
        s.Loft([V(2.58f, 7.24f, 5.71f), V(3.36f, 7.57f, 8.2f), V(2.91f, 6.17f, 9.7f), V(2.58f, 4.95f, 9.41f)], [.69f, .67f, .76f, .45f], null, marginlow); // footnote.py:67 footnote
        s.Use("palpt1");
        s.Ball(V(2.63f, 5.17f, 9.53f), V(.81f, .9f, .81f), limefoot); // footnote.py:67 footnote
        s.Use("eye1.06.46");
        s.Loft([V(3.92f, 9.8f, 6.79f), V(3.23f, 9.87f, 6.92f), V(2.53f, 9.94f, 7.05f), V(1.84f, 10.01f, 7.18f), V(1.14f, 10.08f, 7.31f), V(.45f, 10.15f, 7.44f), V(-.25f, 10.22f, 7.57f)], [0, .67f, .84f, .9f, .84f, .67f, 0], [0, 1.37f, 1.73f, 1.83f, 1.73f, 1.37f, 0], inkpit, up: V(.06f, .98f, -.18f)); // anatomy.py:12 lambda
        s.Use("brow1");
        s.Use("th-10");
        s.Loft([V(3.14f, 6.5f, 2.24f), V(4.34f, 9.43f, 4.18f), V(5.54f, 10.8f, 6.12f)], [1.06f, 1.16f, .86f], null, margin).Pair(); // footnote.py:83 footnote, painted there
        s.Ball(V(5.54f, 10.8f, 6.12f), V(.99f, .99f, .99f), margin).Pair(); // footnote.py:83 footnote
        s.Use("sh-10");
        s.Loft([V(5.54f, 10.8f, 6.12f), V(6.66f, 8.01f, 7.84f), V(7.78f, 5.21f, 9.56f)], [.87f, .83f, .67f], null, marginlow).Light(.05f).Pair(); // footnote.py:84 footnote
        s.Use("ft-10");
        s.Loft([V(7.51f, 5.88f, 9.14f), V(7.87f, 2.56f, 9.8f), V(7.94f, .39f, 10)], [.81f, .81f, .42f], null, limefoot).Pair(); // footnote.py:84 footnote
        s.Use("th-11");
        s.Loft([V(3.14f, 6.5f, .67f), V(5.24f, 9.61f, 1.28f), V(7.35f, 11.15f, 1.89f)], [.99f, 1.08f, .8f], null, margin).Pair(); // footnote.py:83 footnote, painted there
        s.Ball(V(7.35f, 11.15f, 1.89f), V(.92f, .92f, .92f), margin).Pair(); // footnote.py:83 footnote
        s.Use("sh-11");
        s.Loft([V(7.35f, 11.15f, 1.89f), V(9.26f, 8.25f, 2.5f), V(11.17f, 5.36f, 3.1f)], [.81f, .77f, .62f], null, marginlow).Light(.05f).Pair(); // footnote.py:84 footnote
        s.Use("ft-11");
        s.Loft([V(10.71f, 6.05f, 2.96f), V(11.39f, 2.63f, 3.11f), V(11.57f, .39f, 3.11f)], [.75f, .75f, .4f], null, limefoot).Pair(); // footnote.py:84 footnote
        s.Use("th-12");
        s.Loft([V(3.14f, 6.5f, -.9f), V(5.26f, 9.68f, -1.88f), V(7.38f, 11.29f, -2.87f)], [.99f, 1.08f, .8f], null, margin).Pair(); // footnote.py:83 footnote, painted there
        s.Ball(V(7.38f, 11.29f, -2.87f), V(.92f, .92f, .92f), margin).Pair(); // footnote.py:83 footnote
        s.Use("sh-12");
        s.Loft([V(7.38f, 11.29f, -2.87f), V(9.31f, 8.35f, -3.66f), V(11.23f, 5.42f, -4.45f)], [.81f, .77f, .62f], null, marginlow).Light(.05f).Pair(); // footnote.py:84 footnote
        s.Use("ft-12");
        s.Loft([V(10.77f, 6.12f, -4.26f), V(11.45f, 2.65f, -4.66f), V(11.63f, .39f, -4.83f)], [.75f, .75f, .4f], null, limefoot).Pair(); // footnote.py:84 footnote
        s.Use("th-13");
        s.Loft([V(3.14f, 6.5f, -2.46f), V(4.14f, 9.71f, -5.24f), V(5.14f, 11.36f, -8.01f)], [1.06f, 1.16f, .86f], null, margin).Pair(); // footnote.py:83 footnote, painted there
        s.Ball(V(5.14f, 11.36f, -8.01f), V(.99f, .99f, .99f), margin).Pair(); // footnote.py:83 footnote
        s.Use("sh-13");
        s.Loft([V(5.14f, 11.36f, -8.01f), V(6.08f, 8.4f, -10.25f), V(7.03f, 5.45f, -12.48f)], [.87f, .83f, .67f], null, marginlow).Light(.05f).Pair(); // footnote.py:84 footnote
        s.Use("ft-13");
        s.Loft([V(6.8f, 6.15f, -11.95f), V(7.09f, 2.67f, -13.07f), V(7.14f, .39f, -13.55f)], [.81f, .81f, .42f], null, limefoot).Pair(); // footnote.py:84 footnote
        s.Use("th10");
        s.Use("sh10");
        s.Use("ft10");
        s.Use("th11");
        s.Use("sh11");
        s.Use("ft11");
        s.Use("th12");
        s.Use("sh12");
        s.Use("ft12");
        s.Use("th13");
        s.Use("sh13");
        s.Use("ft13");
        s.Use("bkc-1");
        s.Loft([V(-.14f, 13.23f, -7.98f), V(3.78f, 13.82f, -7.64f), V(8.24f, 14.51f, -7.25f)], [6.72f, 6.72f, 6.72f], [.47f, .47f, .47f], binding, up: V(-.17f, .85f, .49f), sq: 7).Pair(); // footnote.py:24 book, painted there
        s.Use("bkp-1");
        s.Loft([V(-.05f, 14.2f, -7.42f), V(.73f, 15.11f, -6.9f), V(2.59f, 15.46f, -6.7f), V(5.31f, 15.51f, -6.67f), V(7.24f, 15.56f, -6.65f)], [6.05f, 6.05f, 6.05f, 6.05f, 6.05f], [.5f, 1.06f, 1.06f, .9f, .74f], leafpage, up: V(-.17f, .85f, .49f), sq: 7).Pair(); // footnote.py:32 book, painted there
        s.Use("bkc1");
        s.Use("bkp1");
        s.Use("bks");
        s.Loft([V(0, 16.66f, -13.75f), V(0, 13.32f, -7.92f), V(0, 9.98f, -2.09f)], [1.12f, 1.12f, 1.12f], [.84f, .84f, .84f], binding); // footnote.py:33 book
        s.Use("ribbon");
        s.Loft([V(.11f, 17.71f, -11.86f), V(.11f, 14.73f, -7.12f), V(.11f, 11.77f, -1.71f), V(.56f, 9.6f, -1.54f), V(1.13f, 8.27f, -1.91f)], [.47f, .47f, .47f, .47f, .56f], [.18f, .18f, .18f, .18f, .18f], limefoot); // footnote.py:88 footnote
        s.Use("rest");
        s.Alone(s.Loft([V(1.42f, 5.13f, 7.46f), V(1.36f, 4.11f, 7.87f), V(.9f, 3.24f, 7.25f)], [.56f, .32f, .08f], null, milkfang).Pair()); // footnote.py:66 footnote
        s.Alone(s.Loft([V(-.47f, 9.94f, 8.12f), V(-.96f, 9.89f, 8.03f), V(-1.45f, 9.84f, 7.94f), V(-1.94f, 9.79f, 7.85f), V(-2.43f, 9.74f, 7.75f), V(-2.92f, 9.69f, 7.66f), V(-3.41f, 9.64f, 7.57f)], [0, .47f, .59f, .63f, .59f, .47f, 0], [0, .83f, 1.05f, 1.11f, 1.05f, .83f, 0], limeeye, up: V(-.06f, .98f, -.18f))); // anatomy.py:12 lambda
        s.Alone(s.Loft([V(1.97f, 8.95f, 8.45f), V(2.03f, 9.87f, 8.28f), V(2.09f, 10.78f, 8.11f)], [.06f, .6f, .06f], null, inkpit, up: V(.98f, -.1f, -.18f)).Pair()); // anatomy.py:18 eye
        s.Alone(s.Ball(V(-2.32f, 10.31f, 8.28f), V(.27f, .27f, .22f), milkfang).Light(.4f)); // footnote.py:70 footnote
        s.Alone(s.Ball(V(3.98f, 10.16f, 5.64f), V(.69f, .72f, .56f), limeeye).Light(.05f).Pair()); // footnote.py:71 footnote
        s.Alone(s.Ball(V(3.36f, 11.23f, 3.33f), V(.45f, .45f, .45f), limeeye).Pair()); // footnote.py:71 footnote
        s.Alone(s.Loft([V(3.41f, 9.64f, 7.57f), V(2.92f, 9.69f, 7.66f), V(2.43f, 9.74f, 7.75f), V(1.94f, 9.79f, 7.85f), V(1.45f, 9.84f, 7.94f), V(.96f, 9.89f, 8.03f), V(.47f, 9.94f, 8.12f)], [0, .47f, .59f, .63f, .59f, .47f, 0], [0, .83f, 1.05f, 1.11f, 1.05f, .83f, 0], limeeye, up: V(.06f, .98f, -.18f))); // anatomy.py:12 lambda
        s.Alone(s.Ball(V(1.31f, 10.31f, 8.28f), V(.27f, .27f, .22f), milkfang).Light(.4f)); // footnote.py:70 footnote
        s.Alone(s.Loft([V(0, 11.09f, -7.84f), V(0, 13.55f, -7.5f)], [1.46f, 1.12f], null, marginlow)); // footnote.py:87 footnote
    }
}
