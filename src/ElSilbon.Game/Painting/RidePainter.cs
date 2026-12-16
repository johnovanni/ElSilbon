using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The horse, the motorcycle and the bus: as they stand in the world, and as Juan sees them when he is on them.</summary>
public static class RidePainter
{
    public static readonly Vector2I HorseSize = new(1080, 900), MotorcycleSize = new(960, 560);

    /// <summary>How high these pictures are in the world, in meters.</summary>
    public const float HorseHeight = 2.8f, MotorcycleHeight = 1.5f;

    private static readonly Color Coat = new("#9a5730"), CoatLight = new("#e8b07a"), Mane = new("#3a2018"), Red = new("#c2483a"), Gold = new("#f2b63c"), Cream = new("#fff0c8"), Ink = new("#120c14");

    public static void Horse(Canvas c, bool runs, int view) => new HorseBody(c, SolidPainter.TurnOf(view)).Paint(runs);

    public static void Motorcycle(Canvas c, int view) => new MotorcycleBody(c, SolidPainter.TurnOf(view)).Paint();

    private sealed class HorseBody(Canvas c, float turn) : SolidPainter(c, CoatLight, new Vector2(500, 868), turn)
    {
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
                C.Dot(On(nose).X, On(nose).Y, 24, Coat.Darkened(0.35f));
                // A white blaze, as far as it can be seen.
                if (Cos < 0.2f)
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
                Limb(Coat.Darkened(0.1f), 30, 9, head + new Vector3(-16, side * 26, 40), head + new Vector3(-20, side * 34, 78), head + new Vector3(-10, side * 32, 114));

            // The saddle, its blanket and the bridle.
            // From behind nothing of the horse stands before it. From before, the neck does.
            Add(Cos > 0 ? -500 : Depth(new Vector3(20, 0, 470)) - 130, () => { }, () =>
            {
                C.Limb(Gold, 128, 128, On(new(10, -78, 420)), On(new(10, 0, 560)), On(new(10, 78, 420)));
                C.Limb(Red, 112, 112, On(new(10, -78, 420)), On(new(10, 0, 560)), On(new(10, 78, 420)));
                C.Limb(Mane, 70, 70, On(new(14, -44, 478)), On(new(14, 0, 530)), On(new(14, 44, 478)));
                C.Limb(Mane, 34, 24, On(new(52, 0, 500)), On(new(60, 0, 530)), On(new(64, 0, 552)));
            });
            Spots(CoatLight, new(-110, 0, 398), new(120, 84, 84), 0.96f, 1.2f);
            PaintParts();
        }

        private void Tail(bool runs) => Limb(Mane, 48, 16, new(-252, 0, 452), runs ? new(-350, 0, 470) : new(-322, 0, 360), runs ? new(-430, 0, 390) : new(-300, 0, 170));
    }

    private sealed class MotorcycleBody(Canvas c, float turn) : SolidPainter(c, new Color("#dfe7ff"), new Vector2(480, 530), turn)
    {
        private static readonly Color Steel = new("#8a94b4"), Dark = new("#262c4c");

        public void Paint()
        {
            foreach (float x in new[] { -262f, 268 })
                Wheel(new Vector3(x, 0, 122));
            Limb(Dark, 126, 112, new(-40, 0, 160), new(10, 0, 150), new(60, 0, 170));
            Limb(Steel, 70, 60, new(0, 0, 214), new(22, 0, 226), new(46, 0, 236));
            Limb(Red, 88, 74, new(-6, 0, 322), new(70, 0, 336), new(146, 0, 330));
            Limb(Ink, 58, 64, new(-232, 0, 318), new(-140, 0, 310), new(-40, 0, 316));
            Limb(Red, 34, 28, new(-350, 0, 218), new(-290, 0, 282), new(-200, 0, 262));
            Limb(Red, 30, 26, new(190, 0, 254), new(262, 0, 280), new(340, 0, 218));
            foreach (int side in new[] { -1, 1 })
            {
                Limb(Steel, 17, 17, new(268, side * 26, 122), new(236, side * 26, 250), new(202, side * 24, 388));
                Limb(Steel, 15, 13, new(206, 0, 396), new(212, side * 70, 420), new(168, side * 142, 412));
                Limb(Ink, 22, 22, new(168, side * 142, 412), new(152, side * 152, 408), new(134, side * 162, 404));
            }

            Limb(new Color("#c8cfe4"), 28, 34, new(20, 62, 104), new(-120, 66, 92), new(-300, 66, 108));
            float lamp = Depth(new Vector3(250, 0, 356)) - 10;
            Add(lamp, () => { }, () =>
            {
                Vector2 at = On(new Vector3(244, 0, 352));
                C.Dot(at.X, at.Y, 40, Steel);
                if (Cos < -0.1f)
                    C.Ellipse(On(new Vector3(268, 0, 352)).X, at.Y, 12 + 22 * -Cos, 32, 0, new Color("#ffe9a8"));
            });
            PaintParts();
        }

        private void Wheel(Vector3 middle) => Add(Depth(middle) + 6, () => { }, () =>
        {
            Vector2[] Ring(float radius, float aside) =>
                [.. Enumerable.Range(0, 33).Select(i => On(middle + new Vector3(radius * Mathf.Cos(i * Mathf.Pi / 16), aside, radius * Mathf.Sin(i * Mathf.Pi / 16))))];
            C.Line(new Color("#dfe7ff"), 46, Ring(98, 0));
            C.Line(Ink, 36, Ring(98, 0));
            C.Line(Steel, 5, Ring(76, 0));
            for (int i = 0; i < 12; i++)
                C.Line(Steel, 3, On(middle), On(middle + new Vector3(76 * Mathf.Cos(i * Mathf.Pi / 6), 0, 76 * Mathf.Sin(i * Mathf.Pi / 6))));
            C.Dot(On(middle).X, On(middle).Y, 14, Gold);
        });
    }

    public static readonly Vector2I NeckSize = new(900, 700), EarSize = new(150, 260);

    /// <summary>Where the ears grow on the picture of the neck, to the side of its middle and from its top.</summary>
    public static readonly Vector2 EarFoot = new(52, 92);

    /// <summary>The horse's neck and head, as its rider sees them. The ears are drawn by themselves, because they turn.</summary>
    public static void Neck(Canvas c)
    {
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
            c.Line(Red, 9, Canvas.Curve(new(450 + side * 66, 150), new(450 + side * 150, 420), new(450 + side * 96, 700), 20));
        c.Line(Red, 10, Canvas.Curve(new(386, 152), new(450, 176), new(514, 152), 10));
        c.Dot(386, 152, 9, Gold);
        c.Dot(514, 152, 9, Gold);
    }

    /// <summary>One ear, upright, with its foot at the middle of the bottom edge.</summary>
    /// <param name="open">Its dark inside is seen.</param>
    public static void Ear(Canvas c, bool open)
    {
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

    public static readonly Vector2I BarsSize = new(1500, 460);

    /// <summary>The handlebars with Juan's hands on them, the lamp from behind, and the red tank.</summary>
    public static void Bars(Canvas c)
    {
        var steel = new Color("#aab4d4");
        c.Shape(Red, Canvas.Smooth(new(560, 470), new(600, 330), new(690, 268), new(810, 268), new(900, 330), new(940, 470)));
        c.Line(Gold, 7, Canvas.Curve(new(610, 350), new(750, 262), new(890, 350), 20));
        c.Dot(750, 340, 22, new Color("#7f2c24"));
        c.Limb(steel, 24, 22, new(750, 236), new(480, 168), new(250, 262));
        c.Limb(steel, 24, 22, new(750, 236), new(1020, 168), new(1250, 262));
        c.Dot(750, 190, 84, new Color("#2b3358"));
        c.Dot(750, 190, 70, new Color("#10142c"));
        for (int i = 0; i < 11; i++)
        {
            float a = Mathf.Pi * (0.8f + i * 0.14f);
            c.Line(Cream, 4, new Vector2(750, 190) + Vector2.FromAngle(a) * 52, new Vector2(750, 190) + Vector2.FromAngle(a) * 63);
        }

        c.Line(new Color("#ff9a76"), 6, new(750, 190), new(790, 150));
        c.Dot(750, 190, 8, Cream);
        foreach (int side in new[] { -1, 1 })
        {
            Vector2 At(float x, float y) => new(750 + side * x, y);
            c.Limb(Ink, 40, 40, At(480, 254), At(540, 280), At(610, 304));
            // The cream sleeve and a brown hand.
            c.Limb(new Color("#efe6cc"), 92, 74, At(610, 470), At(590, 400), At(566, 336));
            c.Ellipse(750 + side * 540, 288, 50, 40, side * 0.35f, new Color("#8a5636"));
            for (int i = 0; i < 4; i++)
                c.Limb(new Color("#9a6340"), 24, 19, At(508 + i * 24, 268 + i * 9), At(502 + i * 24, 290 + i * 9), At(506 + i * 24, 314 + i * 8));
        }
    }

    public static readonly Vector2I WindowSize = new(1920, 1080);

    /// <summary>The bus around its window. The middle is left open.</summary>
    public static void Window(Canvas c)
    {
        var wall = new Color("#2f6f9a");
        c.DrawRect(new Rect2(0, 0, 1920, 64), wall);
        c.DrawRect(new Rect2(0, 900, 1920, 180), wall.Darkened(0.25f));
        c.DrawRect(new Rect2(0, 0, 70, 1080), wall.Darkened(0.12f));
        c.DrawRect(new Rect2(1850, 0, 70, 1080), wall.Darkened(0.12f));
        // Round corners.
        foreach ((float x, float y, float sx, float sy) in new[] { (70f, 64f, 1f, 1f), (1850f, 64f, -1f, 1f), (70f, 900f, 1f, -1f), (1850f, 900f, -1f, -1f) })
        {
            var corner = new List<Vector2> { new(x, y) };
            for (int i = 0; i <= 10; i++)
                corner.Add(new Vector2(x + sx * 70, y + sy * 70) + new Vector2(-sx * Mathf.Cos(i * Mathf.Pi / 20), -sy * Mathf.Sin(i * Mathf.Pi / 20)) * 70);
            c.Shape(wall.Darkened(sy > 0 ? 0.06f : 0.2f), [.. corner]);
        }

        c.Line(new Color("#dfe7ff"), 6, new(70, 899), new(1850, 899));
        for (int x = 34; x < 1920; x += 62)
        {
            c.Dot(x, 930, 9, Gold);
            c.Dot(x + 31, 946, 6, Cream);
        }

        // A little curtain with pompons, as the drivers like it.
        for (int i = 0; i < 24; i++)
        {
            float x = i * 80;
            c.Shape(i % 2 == 0 ? Red : Red.Darkened(0.18f), [.. Canvas.Curve(new(x, 60), new(x + 40, 150), new(x + 80, 60), 10)]);
            c.Dot(x + 40, 112, 10, Gold);
        }

        c.Line(Gold, 8, new(0, 62), new(1920, 62));
    }

    public static readonly Vector2I BusSideSize = new(1536, 512), BusEndSize = new(480, 512);

    public static void BusSide(Canvas c)
    {
        Body(c, BusSideSize.X);
        for (int i = 0; i < 7; i++)
        {
            float x = 90 + i * 196;
            bool door = i == 6;
            c.DrawRect(new Rect2(x, 96, 150, door ? 344 : 136), new Color("#10142c"));
            c.DrawRect(new Rect2(x + 10, 106, 130, door ? 200 : 116), new Color("#ffd884").Darkened(door ? 0.35f : 0.08f));
            if (!door && i % 2 == 1)
                c.Ellipse(x + 76, 190, 26, 36, 0, new Color("#6f4229").Darkened(0.4f));
        }

        for (int x = 40; x < 1260; x += 68)
            for (int k = 0; k < 5; k++)
                c.Dot(x + 11 * Mathf.Cos(k * 1.257f), 330 + 11 * Mathf.Sin(k * 1.257f), 8, k % 2 == 0 ? Gold : new Color("#e0558c"));
        foreach (float x in new[] { 250f, 1180f })
        {
            c.Dot(x, 452, 66, new Color("#10142c"));
            c.Dot(x, 452, 34, new Color("#8a94b4"));
            c.Dot(x, 452, 12, Gold);
        }
    }

    public static void BusFront(Canvas c)
    {
        Body(c, BusEndSize.X);
        Wheels(c);
        c.DrawRect(new Rect2(44, 92, 392, 160), new Color("#10142c"));
        c.DrawRect(new Rect2(56, 104, 368, 136), new Color("#ffd884").Darkened(0.25f));
        c.Ellipse(150, 206, 30, 42, 0, new Color("#3a2018"));
        c.DrawRect(new Rect2(170, 300, 140, 74), new Color("#10142c"));
        for (int i = 0; i < 6; i++)
            c.Line(new Color("#dfe7ff"), 5, new(178, 310 + i * 11), new(302, 310 + i * 11));
        foreach (float x in new[] { 96f, 384f })
        {
            c.Dot(x, 350, 38, new Color("#dfe7ff"));
            c.Dot(x, 350, 30, new Color("#fff3c4"));
        }

        c.DrawRect(new Rect2(20, 440, 440, 30), new Color("#dfe7ff"));
    }

    public static void BusBack(Canvas c)
    {
        Body(c, BusEndSize.X);
        Wheels(c);
        c.DrawRect(new Rect2(80, 100, 320, 130), new Color("#10142c"));
        c.DrawRect(new Rect2(92, 112, 296, 106), new Color("#ffd884").Darkened(0.3f));
        foreach (float x in new[] { 70f, 410f })
            c.Dot(x, 372, 24, new Color("#ff5a4a"));
        c.DrawRect(new Rect2(20, 440, 440, 30), new Color("#dfe7ff").Darkened(0.2f));
    }

    /// <summary>The wheels under its front or back.</summary>
    private static void Wheels(Canvas c)
    {
        foreach (float x in new[] { 24f, 386 })
            c.DrawRect(new Rect2(x, 470, 70, 42), new Color("#10142c"));
    }

    private static void Body(Canvas c, float wide)
    {
        c.DrawRect(new Rect2(0, 0, wide, 480), new Color("#2f6f9a"));
        c.DrawRect(new Rect2(0, 0, wide, 50), new Color("#efe6cc"));
        c.DrawRect(new Rect2(0, 270, wide, 120), Red);
        c.Line(Gold, 8, new(0, 268), new(wide, 268));
        c.Line(Gold, 8, new(0, 392), new(wide, 392));
        for (int x = 16; x < wide; x += 34)
            c.Dot(x, 62, 6, Gold);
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
