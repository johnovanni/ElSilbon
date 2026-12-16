using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>The one thing in the game with no pattern: a tall black shape with pale bones in his sack.</summary>
public static class SilbonPainter
{
    public static readonly Vector2I Size = new(1024, 1536);

    /// <summary>The share of the picture's height that he fills.</summary>
    public const float FilledHeight = 0.95f;

    private static readonly Color Black = new("#04050c");
    private static readonly Color Bone = new("#d6d8c4");

    public static void Paint(Canvas c)
    {
        // The sack hangs from his shoulder, lumpy with bones.
        c.Shape(Black, Canvas.Smooth(new(520, 400), new(640, 330), new(800, 420), new(860, 610), new(800, 800), new(650, 840), new(540, 740), new(500, 560)));
        c.Line(Black, 26, Canvas.Curve(new(395, 360), new(500, 300), new(640, 380)));

        // Long thin legs in ragged trousers, and a stooped back.
        c.Limb(Black, 34, 22, new(425, 800), new(398, 1120), new(372, 1500));
        c.Limb(Black, 34, 22, new(480, 800), new(505, 1130), new(498, 1500));
        c.Shape(Black, new(392, 1180), new(372, 1330), new(360, 1290), new(352, 1372), new(398, 1350), new(412, 1398), new(420, 1180));
        c.Shape(Black, new(486, 1180), new(478, 1372), new(502, 1330), new(526, 1392), new(530, 1300), new(528, 1180));
        c.Ellipse(352, 1506, 46, 11, 0, Black);
        c.Ellipse(480, 1506, 48, 11, 0, Black);
        c.Shape(Black, Canvas.Smooth(new(400, 345), new(500, 350), new(540, 440), new(520, 620), new(528, 830), new(390, 830), new(396, 640), new(360, 450)));

        // One arm hangs almost to the knee; the other holds the sack.
        c.Limb(Black, 30, 17, new(378, 400), new(318, 640), new(330, 905));
        foreach ((float x, float y) in new[] { (296f, 985f), (314f, 1010f), (334f, 1016f), (354f, 1000f) })
            c.Limb(Black, 13, 4, new(330, 900), new((x + 326) / 2, 955), new(x, y));
        c.Limb(Black, 30, 18, new(515, 400), new(610, 500), new(596, 372));

        // A thin neck, a long bowed head and the wide hat.
        c.Limb(Black, 34, 26, new(440, 372), new(428, 330), new(418, 290));
        c.Ellipse(410, 250, 40, 64, 0.14f, Black);
        c.Shape(Black, Canvas.Smooth(new(180, 214), new(290, 178), new(420, 170), new(560, 190), new(668, 238), new(540, 236), new(400, 226), new(280, 226)));
        c.Shape(Black, Canvas.Smooth(new(330, 190), new(346, 92), new(420, 70), new(498, 100), new(508, 196)));

        foreach ((float ax, float ay, float bx, float by) in new[]
                 {
                     (600f, 470f, 720f, 440f), (640f, 560f, 780f, 600f), (590f, 640f, 690f, 720f), (740f, 500f, 800f, 560f), (720f, 700f, 770f, 650f),
                 })
            LongBone(c, new(ax, ay), new(bx, by));
    }

    /// <summary>The size of the pictures of him from the waist up.</summary>
    public static readonly Vector2I BustSize = new(1600, 1200);

    /// <summary>How far from the middle of those pictures his shoulders and forearms are.</summary>
    public static readonly Vector2 Shoulder = new(185, 515), Forearm = new(560, 730);

    /// <summary>Face to face, from the waist up, with both long arms reaching out.</summary>
    public static void Reaching(Canvas c)
    {
        Bust(c);
        Arm(c, -1);
        Arm(c, 1);
    }

    /// <summary>The same without his arms. They are drawn by themselves, because they move.</summary>
    public static void Bust(Canvas c)
    {
        c.Shape(Black, Canvas.Smooth(new(640, 480), new(800, 446), new(960, 480), new(985, 620), new(915, 860), new(930, 1200), new(670, 1200), new(685, 860), new(615, 620)));
        c.Limb(Black, 84, 66, new(800, 470), new(795, 400), new(800, 340));
        c.Ellipse(800, 300, 92, 136, 0, Black);
        c.Shape(Black, Canvas.Smooth(new(330, 250), new(560, 178), new(800, 165), new(1040, 178), new(1270, 250), new(1040, 262), new(800, 270), new(560, 262)));
        c.Shape(Black, Canvas.Smooth(new(610, 200), new(640, 60), new(800, 22), new(960, 60), new(990, 200)));
    }

    /// <summary>An arm that holds Juan.</summary>
    /// <param name="side">1 for the right of the picture, -1 for the left.</param>
    public static void Arm(Canvas c, int side)
    {
        Vector2 At(float x, float y) => new(800 + side * x, y);
        // The nearer to the eye, the larger: thin at the shoulder, huge at the hand.
        c.Limb(Black, 54, 62, At(130, 510), At(330, 500), At(470, 640));
        c.Limb(Black, 62, 96, At(470, 640), At(560, 730), At(600, 830));
        c.Ellipse(800 + side * 605, 870, 88, 100, side * -0.2f, Black);
        // Fingers much too long.
        foreach ((float bx, float by, float x, float y) in new[]
                 {
                     (470f, 770f, 350f, 800f), (440f, 900f, 330f, 960f), (460f, 1010f, 380f, 1110f), (560f, 1060f, 510f, 1185f), (690f, 1030f, 690f, 1170f),
                 })
            c.Limb(Black, 62, 13, At(600, 880), At(bx, by), At(x, y));
    }

    public static readonly Vector2I HandSize = new(800, 800);

    /// <summary>An open hand that comes straight at the eye: the one on the right of the screen, with its thumb toward the middle.</summary>
    /// <param name="wider">Makes everything this much thicker, for the light around it.</param>
    public static void Hand(Canvas c, Color color, float wider)
    {
        c.Ellipse(410, 500, 122 + wider, 138 + wider, 0.1f, color);
        foreach ((float fx, float fy, float bx, float by, float x, float y) in new[]
                 {
                     (330f, 560f, 190f, 560f, 120f, 440f), (330f, 420f, 250f, 240f, 170f, 130f), (390f, 390f, 360f, 190f, 330f, 50f),
                     (450f, 400f, 490f, 210f, 510f, 70f), (500f, 440f, 610f, 310f, 670f, 180f),
                 })
            c.Limb(color, 84 + 2 * wider, 20 + 2 * wider, new(fx, fy), new(bx, by), new(x, y));
        c.Limb(color, 130 + 2 * wider, 150 + 2 * wider, new(420, 560), new(440, 640), new(470, 700));
    }

    public static void Hand(Canvas c) => Hand(c, Black, 0);

    /// <summary>The light around that hand. It is white, and colored when it is drawn.</summary>
    public static void HandLight(Canvas c) => Hand(c, new Color("#ffffff"), 15);

    /// <summary>The sack by itself, hanging from the top middle of the picture.</summary>
    public static void Sack(Canvas c)
    {
        c.Line(new Color("#8fa6d8"), 12, [.. Canvas.Smooth(new(256, 96), new(400, 190), new(450, 350), new(380, 480), new(256, 506), new(130, 480), new(62, 350), new(112, 190)), new(256, 96)]);
        c.Shape(Black, Canvas.Smooth(new(256, 96), new(400, 190), new(450, 350), new(380, 480), new(256, 506), new(130, 480), new(62, 350), new(112, 190)));
        c.Shape(Black, new(196, 20), new(316, 20), new(286, 120), new(226, 120));
        c.Line(new Color("#8fa6d8"), 10, new(212, 104), new(300, 104));
        foreach ((float ax, float ay, float bx, float by) in new[]
                 {
                     (150f, 250f, 250f, 210f), (290f, 230f, 370f, 300f), (130f, 340f, 260f, 320f), (200f, 400f, 300f, 450f), (310f, 390f, 390f, 350f),
                 })
            LongBone(c, new(ax, ay), new(bx, by));
    }

    /// <summary>The light around the sack. It is white, and colored when it is drawn.</summary>
    public static void SackLight(Canvas c)
    {
        var white = new Color("#ffffff");
        Vector2[] edge = Canvas.Smooth(new(256, 78), new(416, 180), new(470, 350), new(394, 496), new(256, 526), new(116, 496), new(42, 350), new(96, 180));
        c.Shape(white, edge);
        c.Shape(white, new(180, 4), new(332, 4), new(300, 130), new(212, 130));
    }

    /// <summary>Sitting on a stone with the open sack before him. The hand at (590, 420) holds nothing: the bones are drawn while he counts.</summary>
    public static void Sitting(Canvas c)
    {
        c.Shape(Black, Canvas.Smooth(new(90, 760), new(130, 660), new(260, 630), new(380, 670), new(420, 780)));
        c.Shape(Black, Canvas.Smooth(new(190, 330), new(280, 300), new(350, 360), new(350, 520), new(370, 670), new(190, 670), new(170, 500)));
        c.Limb(Black, 46, 32, new(250, 640), new(420, 600), new(500, 560));
        c.Limb(Black, 34, 24, new(500, 560), new(470, 660), new(490, 775));
        c.Limb(Black, 46, 32, new(300, 650), new(390, 560), new(440, 545));
        c.Limb(Black, 34, 24, new(440, 545), new(415, 660), new(425, 775));
        c.Ellipse(520, 778, 52, 12, 0, Black);
        c.Ellipse(455, 778, 52, 12, 0, Black);
        c.Limb(Black, 34, 22, new(310, 370), new(450, 500), new(585, 425));
        foreach ((float x, float y) in new[] { (615f, 388f), (628f, 410f), (624f, 436f), (604f, 452f) })
            c.Limb(Black, 14, 5, new(582, 426), new((x + 590) / 2, y), new(x, y));
        c.Limb(Black, 36, 26, new(275, 330), new(300, 290), new(330, 262));
        c.Ellipse(345, 232, 42, 60, -0.3f, Black);
        c.Shape(Black, Canvas.Smooth(new(130, 150), new(240, 140), new(370, 160), new(500, 210), new(590, 262), new(460, 232), new(340, 206), new(220, 182)));
        c.Shape(Black, Canvas.Smooth(new(270, 160), new(300, 70), new(380, 64), new(440, 110), new(436, 200)));
        c.Shape(Black, Canvas.Smooth(new(690, 560), new(760, 540), new(850, 545), new(900, 580), new(930, 700), new(900, 785), new(680, 785), new(650, 690)));
        c.Ellipse(795, 560, 100, 22, 0.05f, new Color("#141a33"));
        LongBone(c, new(720, 640), new(800, 660));
        LongBone(c, new(790, 720), new(870, 690));
    }

    public static void LongBone(Canvas c, Vector2 a, Vector2 b)
    {
        c.Line(Bone, 12, a, b);
        Vector2 side = (b - a).Normalized().Orthogonal() * 8;
        foreach (Vector2 end in new[] { a, b })
        {
            c.Dot(end.X + side.X, end.Y + side.Y, 10, Bone);
            c.Dot(end.X - side.X, end.Y - side.Y, 10, Bone);
        }
    }
}
