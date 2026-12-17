using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The horse, the mule and the river boat: as they are in the world, and as Juan sees them when he is on them.</summary>
public static class RidePainter
{
    public static readonly Vector2I HorseSize = new(1080, 900), BoatmanSize = new(900, 1000), WoodSize = new(1024, 256);

    /// <summary>How high these pictures are in the world, in meters.</summary>
    public const float HorseHeight = 2.8f, MuleHeight = 2.55f, BoatmanHeight = 3.4f;

    private static readonly Color Coat = new("#9a5730"), CoatLight = new("#e8b07a"), Mane = new("#3a2018"), Red = new("#8f3f34"), Gold = new("#f2b63c"), Cream = new("#fff0c8"), Ink = new("#120c14"), Leather = new("#7a4c2c");

    /// <param name="Ears">How long, where a horse has 1.</param>
    private sealed record Breed(Color Coat, Color Light, Color Mane, Color Muzzle, float Ears);

    private static readonly Breed HorseBreed = new(Coat, CoatLight, Mane, Coat.Darkened(0.35f), 1), MuleBreed = new(new("#5f4a44"), new("#b9a08a"), new("#2a1d1e"), new("#c9b49a"), 1.75f);

    public static void Horse(Canvas c, bool runs, int view) => new HorseBody(c, SolidPainter.TurnOf(view), HorseBreed).Paint(runs);

    public static void Mule(Canvas c, bool runs, int view) => new HorseBody(c, SolidPainter.TurnOf(view), MuleBreed).Paint(runs);

    public static void Boatman(Canvas c, int view) => new BoatmanBody(c, SolidPainter.TurnOf(view)).Paint();

    private sealed class HorseBody(Canvas c, float turn, Breed breed) : SolidPainter(c, breed.Light, new Vector2(500, 868), turn)
    {
        private Color Coat => breed.Coat;

        private Color CoatLight => breed.Light;

        private Color Mane => breed.Mane;

        public void Paint(bool runs)
        {
            Limb(Coat, 176, 168, new(-170, 0, 400), new(0, 0, 382), new(160, 0, 404));
            foreach (int side in new[] { -1, 1 })
            {
                Color shade = side * Sin < -0.3f ? Coat.Darkened(0.32f) : Coat.Darkened(0.08f);
                float lead = side * 34;
                (Vector3 hindKnee, Vector3 hindFoot) = runs ? (new Vector3(-270 + lead, side * 50, 220), new Vector3(-330 + lead, side * 50, 70)) : (new(-214, side * 54, 200), new(-190, side * 54, 18));
                (Vector3 foreKnee, Vector3 foreFoot) = runs ? (new Vector3(270 - lead, side * 46, 250), new Vector3(290 - lead * 2, side * 46, 96)) : (new(168, side * 50, 190), new(166, side * 50, 18));
                Limb(shade, 96, 34, new(-180, side * 50, 350), hindKnee, hindFoot);
                Limb(shade, 78, 32, new(160, side * 46, 330), foreKnee, foreFoot);
                foreach (Vector3 hoof in new[] { hindFoot, foreFoot })
                    Limb(Ink, 34, 38, hoof + new Vector3(0, 0, 4), hoof + new Vector3(4, 0, -4), hoof + new Vector3(8, 0, -10));
            }

            Vector3 up = runs ? new Vector3(60, 0, -70) : Vector3.Zero;
            Tail(runs);
            Limb(Coat, 138, 88, new(180, 0, 430), new(250, 0, 550), new Vector3(318, 0, 664) + up);
            Limb(Mane, 46, 34, new(120, 0, 510), new(205, 0, 620), new Vector3(292, 0, 722) + up);
            Vector3 head = new Vector3(330, 0, 672) + up, nose = new Vector3(452, 0, 566) + up;
            float near = Depth(nose) - 40;
            Add(near, () => { }, () =>
            {
                C.Limb(CoatLight, 96, 66, On(head), On(head.Lerp(nose, 0.5f)), On(nose));
                C.Limb(Coat, 84, 54, On(head), On(head.Lerp(nose, 0.5f)), On(nose));
                C.Dot(On(nose).X, On(nose).Y, 24, breed.Muzzle);
                // A white blaze, as far as it can be seen.
                if (Cos < 0.2f && breed == HorseBreed)
                    C.Limb(Cream, 16, 11, On(head + new Vector3(44, 0, 22)), On(head.Lerp(nose, 0.5f) + new Vector3(30, 0, 22)), On(nose + new Vector3(16, 0, 12)));
                foreach (int side in new[] { -1, 1 })
                    if (Depth(new Vector3(0.4f, side * 0.92f, 0)) < 0.25f)
                    {
                        Vector3 eye = head + new Vector3(26, side * 36, 8);
                        C.Dot(On(eye).X, On(eye).Y, 10, Ink);
                        C.Dot(On(eye).X - 3, On(eye).Y - 4, 3.4f, Cream);
                    }
            });
            foreach (int side in new[] { -1, 1 })
                Limb(Coat.Darkened(0.1f), 30, 9, head + new Vector3(-16, side * 26, 40), head + new Vector3(-20, side * 34 * breed.Ears, 40 + 38 * breed.Ears), head + new Vector3(-10, side * 32 * breed.Ears, 40 + 74 * breed.Ears));

            // The saddle, its blanket and the bridle.
            // From behind nothing of the horse stands before it. From before, the neck does.
            Add(Cos > 0 ? -500 : Depth(new Vector3(20, 0, 470)) - 130, () => { }, () =>
            {
                C.Limb(Cream.Darkened(0.2f), 128, 128, On(new(10, -78, 420)), On(new(10, 0, 560)), On(new(10, 78, 420)));
                C.Limb(Red, 112, 112, On(new(10, -78, 420)), On(new(10, 0, 560)), On(new(10, 78, 420)));
                C.Limb(Mane, 70, 70, On(new(14, -44, 478)), On(new(14, 0, 530)), On(new(14, 44, 478)));
                C.Limb(Mane, 34, 24, On(new(52, 0, 500)), On(new(60, 0, 530)), On(new(64, 0, 552)));
            });
            Spots(CoatLight, new(-110, 0, 398), new(120, 84, 84), 0.96f, 1.2f);
            PaintParts();
        }

        private void Tail(bool runs) => Limb(Mane, 48, 16, new(-252, 0, 452), runs ? new(-350, 0, 470) : new(-322, 0, 360), runs ? new(-430, 0, 390) : new(-300, 0, 170));
    }

    /// <summary>The man who pushes the boat with a pole, the palanca. He stands at the bow.</summary>
    private sealed class BoatmanBody(Canvas c, float turn) : SolidPainter(c, new Color("#c8d4f4"), new Vector2(450, 960), turn)
    {
        private static readonly Color Skin = new("#7d5138"), Shirt = new("#d3c8ae"), Trousers = new("#a8977a"), Straw = new("#c9ae74");

        public void Paint()
        {
            foreach (int side in new[] { -1, 1 })
            {
                float ahead = side * 46;
                // Trousers rolled to the knee, and bare feet.
                Limb(Skin, 26, 22, new(ahead, side * 36, 130), new(ahead + 4, side * 38, 70), new(ahead - 2, side * 38, 14));
                Limb(Skin, 24, 18, new(ahead - 6, side * 38, 12), new(ahead + 12, side * 38, 8), new(ahead + 34, side * 38, 6));
                Limb(Trousers.Darkened(side < 0 ? 0.12f : 0), 62, 50, new(0, side * 24, 262), new(ahead * 0.7f, side * 32, 190), new(ahead, side * 36, 122));
            }

            Limb(Shirt, 104, 118, new(0, 0, 238), new(8, 0, 330), new(22, 0, 408));
            // The pole goes down into the water beside the bow.
            Limb(new Color("#8a6238"), 15, 13, new(150, 120, -30), new(96, 84, 330), new(44, 48, 690));
            Limb(Shirt.Darkened(0.06f), 46, 36, new(24, 56, 424), new(70, 84, 380), new(86, 78, 410));
            Limb(Shirt.Darkened(0.1f), 46, 36, new(24, -56, 424), new(80, -24, 350), new(104, 44, 316));
            Limb(Skin, 28, 26, new(84, 78, 408), new(84, 78, 430), new(82, 76, 452));
            Limb(Skin, 28, 26, new(100, 40, 318), new(106, 60, 312), new(112, 76, 306));
            // The neck and the head, gray hair cut short below the hat, and an ear on each side.
            Limb(Skin, 40, 44, new(24, 0, 424), new(27, 0, 450), new(30, 0, 478));
            Limb(Skin, 62, 64, new(32, 0, 482), new(33, 0, 496), new(33, 0, 512));
            Limb(new Color("#5a5352"), 50, 58, new(16, 0, 494), new(17, 0, 504), new(18, 0, 516));
            foreach (int side in new[] { -1, 1 })
                Limb(Skin.Darkened(0.1f), 13, 12, new(30, side * 31, 486), new(30, side * 32, 492), new(30, side * 32, 499));
            float hat = Depth(new Vector3(34, 0, 530)) - 60;
            Add(hat, () => { }, () =>
            {
                Vector2 brim = On(new Vector3(30, 0, 524));
                C.Ellipse(brim.X, brim.Y, 80, 19, 0, Straw.Darkened(0.35f));
                C.Ellipse(brim.X, brim.Y - 5, 80, 17, 0, Straw);
                C.Limb(Straw, 62, 50, brim + new Vector2(0, -10), brim + new Vector2(0, -22), brim + new Vector2(0, -34));
                C.Line(Straw.Darkened(0.4f), 6, brim + new Vector2(-32, -14), brim + new Vector2(32, -14));
            });
            PaintParts();
        }
    }

    /// <summary>The side of a boat made of one trunk: long marks of the adze, and wet below.</summary>
    public static void Wood(Canvas c)
    {
        var random = new Core.SeededRandom(91);
        float Between(double a, double b) => (float)random.Range(a, b);
        c.DrawRect(new Rect2(Vector2.Zero, WoodSize), new Color("#6b4a34"));
        for (int i = 0; i < 620; i++)
        {
            float x = Between(-40, WoodSize.X), y = Between(0, WoodSize.Y), wide = Between(30, 120);
            c.Line(new Color(new Color("#8e6847").Lerp(new Color("#3f2a22"), Between(0, 1)), 0.55f), Between(3, 8), new(x, y), new(x + wide, y + Between(-4, 4)));
        }

        c.DrawRect(new Rect2(0, 0, WoodSize.X, 18), new Color("#a98258"));
    }

    public static readonly Vector2I NeckSize = new(900, 700), EarSize = new(150, 260);

    /// <summary>Where the ears grow on the picture of the neck, to the side of its middle and from its top.</summary>
    public static readonly Vector2 EarFoot = new(52, 92);

    /// <summary>The horse's neck and head, as its rider sees them. The ears are drawn by themselves, because they turn.</summary>
    public static void Neck(Canvas c) => Neck(c, HorseBreed);

    public static void MuleNeck(Canvas c) => Neck(c, MuleBreed);

    private static void Neck(Canvas c, Breed breed)
    {
        (Color Coat, Color CoatLight, Color Mane) = (breed.Coat, breed.Light, breed.Mane);
        Vector2[] neck = Canvas.Smooth(new(150, 760), new(250, 520), new(342, 300), new(384, 150), new(398, 92), new(450, 70), new(502, 92), new(516, 150), new(558, 300), new(650, 520), new(750, 760), new(450, 800));
        c.Shape(Coat, neck);
        c.Line(CoatLight, 6, [.. neck, neck[0]]);
        var random = new Core.SeededRandom(88);
        for (int i = 0; i < 110; i++)
        {
            float y = (float)random.Range(170, 690), wide = Mathf.Lerp(52, 250, (y - 150) / 550), x = 450 + (float)random.Range(-1, 1) * wide;
            if (Math.Abs(x - 450) > 34)
                c.Dot(x, y, (float)random.Range(3, 7), new Color(CoatLight, 0.8f));
        }

        // The mane falls to the right, thick and wavy.
        c.Shape(Mane, Canvas.Smooth(new(432, 92), new(462, 84), new(492, 150), new(520, 300), new(560, 470), new(606, 720), new(430, 740), new(426, 400), new(434, 200)));
        for (int i = 0; i < 64; i++)
        {
            float y = 92 + i * 9.6f, wide = 34 + i * 1.75f;
            Color hair = (i * 5 % 4) switch { 0 => Mane.Lightened(0.16f), 1 => Mane.Lightened(0.07f), _ => Mane.Darkened(0.2f) };
            c.Limb(hair, 11, 3, new(438 + i % 5 * 4, y), new(446 + wide * 0.5f, y + 22), new(444 + wide * (0.9f + i % 3 * 0.1f), y + 74));
        }

        // The reins.
        foreach (int side in new[] { -1, 1 })
            c.Line(Leather, 9, Canvas.Curve(new(450 + side * 66, 150), new(450 + side * 150, 420), new(450 + side * 96, 700), 20));
        c.Line(Leather, 10, Canvas.Curve(new(386, 152), new(450, 176), new(514, 152), 10));
        c.Dot(386, 152, 9, Gold);
        c.Dot(514, 152, 9, Gold);
    }

    /// <summary>One ear, upright, with its foot at the middle of the bottom edge.</summary>
    /// <param name="open">Its dark inside is seen.</param>
    public static void Ear(Canvas c, bool open) => Ear(c, open, HorseBreed);

    public static void MuleEar(Canvas c, bool open) => Ear(c, open, MuleBreed);

    private static void Ear(Canvas c, bool open, Breed breed)
    {
        (Color Coat, Color CoatLight, Color Mane) = (breed.Coat, breed.Light, breed.Mane);
        Vector2[] ear = Canvas.Smooth(new(48, 246), new(30, 160), new(50, 70), new(78, 14), new(106, 72), new(120, 160), new(102, 246));
        c.Shape(Coat, ear);
        c.Line(CoatLight, 7, [.. ear, ear[0]]);
        if (!open)
        {
            c.Limb(Coat.Darkened(0.22f), 20, 6, new(75, 240), new(72, 150), new(78, 50));
            return;
        }

        c.Shape(Mane, Canvas.Smooth(new(64, 226), new(56, 150), new(66, 90), new(78, 54), new(90, 92), new(96, 150), new(88, 226)));
    }

    /// <summary>A little purse with coins before it, on a flat stone.</summary>
    public static void Coins(Canvas c)
    {
        c.Ellipse(256, 462, 150, 38, 0, new Color("#56608a"));
        c.Ellipse(256, 450, 140, 32, 0, new Color("#8a94b4"));
        c.Shape(new Color("#b0503a"), Canvas.Smooth(new(196, 300), new(230, 270), new(290, 270), new(322, 300), new(350, 380), new(318, 446), new(200, 446), new(166, 380)));
        c.Shape(new Color("#b0503a"), Canvas.Smooth(new(222, 276), new(196, 226), new(250, 244), new(316, 220), new(296, 276)));
        c.Line(Gold, 9, new(216, 276), new(302, 276));
        for (int i = 0; i < 12; i++)
            c.Dot(196 + i % 6 * 24, 350 + i / 6 * 46, 7, Cream);
        foreach ((float x, float y) in new[] { (150f, 446f), (186f, 462f), (330f, 460f), (372f, 448f), (258f, 470f), (350f, 436f) })
        {
            c.Ellipse(x, y + 5, 27, 14, 0, new Color("#b97f1e"));
            c.Ellipse(x, y, 27, 14, 0, new Color("#ffe08a"));
            c.Ellipse(x, y, 17, 8, 0, Gold);
        }
    }
}
