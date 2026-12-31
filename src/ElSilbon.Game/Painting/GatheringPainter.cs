using ElSilbon.Core;
using Godot;

namespace ElSilbon.Game.Painting;

/// <summary>
/// A joropo in a village of the plains, about 1880 to 1900, from what eyewitnesses wrote and drew. The sources are in docs/culture.md.
/// Every person is somebody: an age, a face and clothes of their own.
/// </summary>
public static class GatheringPainter
{
    public static readonly Vector2I Size = new(1920, 1080);

    private const float Ground = 590;
    private static readonly Color Ink = new("#1a1830"), Linen = new("#ddd3bb"), Unbleached = new("#c9b994"), Black = new("#241d20"), Gray = new("#a8a49c");

    private enum Hat { None, Palm, Felt, Kerchief }

    private enum Hair { Short, Bun, Braid, Shawl, Curly }

    private enum Cloth { Plain, Checks, Stripes, Flowers }

    /// <param name="Look">-1 to the left, 1 to the right.</param>
    /// <param name="Build">1 is an average grown person.</param>
    private sealed record Person(Vector2 Foot, Color Skin, float Look, float Build = 1, float Wide = 1)
    {
        public Hat Hat { get; init; }
        public Hair Hair { get; init; }
        public Color HairColor { get; init; } = new("#241d20");
        public bool IsOld { get; init; }
        public bool HasMustache { get; init; }
        public bool Sings { get; init; }
        public Color Top { get; init; } = new("#ddd3bb");
        public Cloth TopCloth { get; init; }
        public Color Bottom { get; init; } = new("#c9b994");
        public Cloth BottomCloth { get; init; }
        public Color Pattern { get; init; } = new("#7c8a9c");
        public Color Head { get; init; } = new("#8a4a3c");
        public bool HasSandals { get; init; }

        /// <summary>Noses differ a little, as everybody's do.</summary>
        public float Nose { get; init; }
    }

    public static void Paint(Canvas c)
    {
        var random = new SeededRandom(417);
        Sky(c, random);
        foreach ((float x, float tall) in new[] { (40f, 360f), (250f, 280f), (1010f, 300f), (1500f, 330f), (1700f, 270f), (1880f, 350f) })
            Palm(c, x, 500, tall);
        c.DrawRect(new Rect2(0, 470, Size.X, Size.Y - 470), new Color("#1a2148"));
        Cottage(c, new Vector2(1490, 500), 1);
        Cottage(c, new Vector2(1800, 486), 0.8f);
        Earth(c, random);
        Shed(c, random);
        foreach ((float x, float y) in new[] { (872f, 562f), (1128f, 520f), (1432f, 552f) })
            Torch(c, new Vector2(x, y));

        Musicians(c);
        Watchers(c);
        Dancers(c, new Vector2(1010, Ground + 34), false);
        Dancers(c, new Vector2(1235, Ground + 4), true);
        Dog(c, new Vector2(1420, Ground + 74));
    }

    // ---- The night and the place ----

    private static void Sky(Canvas c, SeededRandom random)
    {
        float Between(double a, double b) => (float)random.Range(a, b);
        c.DrawRect(new Rect2(Vector2.Zero, Size), new Color("#101c50"));
        for (int i = 0; i < 1500; i++)
        {
            float y = Between(-10, 500), x = Between(-60, Size.X), wide = Between(50, 190);
            Color blue = new Color("#0c1642").Lerp(new Color("#3a66aa"), Mathf.Clamp(y / 640 + Between(-0.22, 0.2), 0, 1));
            c.Line(new Color(blue, 0.7f), Between(5, 15), Canvas.Curve(new(x, y), new(x + wide / 2, y + Between(-12, 12)), new(x + wide, y + Between(-8, 8)), 6));
        }

        for (int i = 0; i < 90; i++)
            c.Dot(Between(0, Size.X), Between(0, 300), Between(1.4, 3.2), new Color("#dfe8ff"));
        for (int i = 7; i > 0; i--)
            c.Dot(1592, 236, 56 + i * 15, new Color(0.75f, 0.83f, 1, 0.05f));
        c.Dot(1592, 236, 56, new Color("#f3f1dc"));
        c.Dot(1572, 220, 11, new Color("#d8d6c0"));
        c.Dot(1612, 252, 8, new Color("#d8d6c0"));
    }

    private static void Palm(Canvas c, float x, float foot, float tall)
    {
        var dark = new Color("#14305a");
        c.Limb(dark, 20, 12, new(x, foot), new(x + 12, foot - tall / 2), new(x + 4, foot - tall));
        // Fans, as the thatch palm of the plains has them.
        for (int i = 0; i < 11; i++)
        {
            float a = Mathf.Pi * (-0.12f + i * 0.124f);
            Vector2 top = new(x + 4, foot - tall), stem = top + new Vector2(-Mathf.Cos(a), -Mathf.Sin(a)) * 44;
            c.Line(dark, 4, top, stem);
            for (int k = -4; k <= 4; k++)
                c.Line(k % 2 == 0 ? new Color("#1d4a78") : dark, 5, stem, stem + new Vector2(-Mathf.Cos(a + k * 0.16f), -Mathf.Sin(a + k * 0.16f)) * (42 - Math.Abs(k) * 2));
        }
    }

    private static void Earth(Canvas c, SeededRandom random)
    {
        float Between(double a, double b) => (float)random.Range(a, b);
        for (int i = 16; i > 0; i--)
            c.Ellipse(930, 620, 560 + i * 34, 56 + i * 12, 0, new Color(0.58f, 0.36f, 0.22f, 0.07f));
        for (int i = 0; i < 900; i++)
        {
            float x = Between(0, Size.X), y = Between(500, Size.Y);
            float lit = Mathf.Clamp(1 - new Vector2((x - 930) / 1050, (y - 620) / 250).Length(), 0, 1);
            c.Line(new Color(new Color("#2a3566").Lerp(new Color("#b98254"), lit), 0.4f), Between(3, 7), new(x, y), new(x + Between(20, 70), y + Between(-4, 4)));
        }
    }

    /// <summary>The open house where the music is: a steep palm roof on posts, with one wall of cane and clay.</summary>
    private static void Shed(Canvas c, SeededRandom random)
    {
        // The wall at the back, in the light of clay lamps, with the cane showing where the clay has come off.
        c.DrawRect(new Rect2(110, 300, 700, 262), new Color("#7a5638"));
        for (int i = 0; i < 420; i++)
        {
            float x = (float)random.Range(114, 790), y = (float)random.Range(304, 556);
            c.Line(new Color(new Color("#9a6d45").Lerp(new Color("#5f412b"), (float)random.NextDouble()), 0.5f), (float)random.Range(3, 8), new(x, y), new(x + (float)random.Range(10, 34), y + (float)random.Range(-3, 3)));
        }

        for (int i = 0; i < 9; i++)
            c.Line(new Color("#4a3322"), 3, new Vector2(706 + i * 11, 318), new Vector2(704 + i * 11, 380 + i % 3 * 9));
        // A hammock between two posts, empty now.
        c.Shape(new Color("#b7a27a"), [.. Canvas.Curve(new(150, 372), new(258, 470), new(372, 366), 16), .. Canvas.Curve(new(372, 366), new(258, 436), new(150, 372), 16)]);
        for (int i = 1; i < 6; i++)
            c.Line(new Color("#7f6a48"), 2, Canvas.Curve(new(150, 372), new(258, 436 + i * 6), new(372, 366), 12));
        foreach (float x in new[] { 420f, 606f })
        {
            for (int k = 6; k > 0; k--)
                c.Dot(x, 388, 10 + k * 17, new Color(1, 0.7f, 0.3f, 0.05f));
            c.Line(new Color("#3a2a20"), 2, new Vector2(x - 13, 394), new Vector2(x, 340), new Vector2(x + 13, 394));
            c.Shape(new Color("#5a3a26"), [.. Canvas.Curve(new(x - 15, 394), new(x, 414), new(x + 15, 394), 8)]);
            c.Ellipse(x, 386, 4, 9, 0, new Color("#ffe9a8"));
        }

        foreach (float x in new[] { 128f, 372, 812 })
            c.Limb(new Color("#4a3426"), 21, 17, new(x, 574), new(x + 4, 430), new(x - 2, 280));
        // The roof comes down low all round.
        c.Shape(new Color("#3a2c24"), new(28, 330), new(920, 330), new(690, 52), new(258, 52));
        for (int row = 0; row < 11; row++)
            for (int i = 0; i < 80; i++)
            {
                float t = row / 11f, x = Mathf.Lerp(Mathf.Lerp(258, 28, t), Mathf.Lerp(690, 920, t), (i + 0.5f) / 80), y = 46 + row * 26;
                c.Line(new Color("#86704f").Darkened(0.08f + (i * 7 + row * 5) % 11 * 0.045f), 7, new(x, y), new(x + (x - 474) * 0.07f + i % 3 - 1, y + 46));
            }

        c.Limb(new Color("#6d5a3e"), 15, 15, new(246, 54), new(474, 40), new(702, 54));
    }

    private static void Cottage(Canvas c, Vector2 foot, float k)
    {
        Vector2 At(float x, float y) => foot + new Vector2(x, y) * k;
        c.Shape(new Color("#6a5344"), At(-128, 0), At(128, 0), At(128, -96), At(-128, -96));
        c.Shape(new Color("#2a1f20"), At(-30, 0), At(22, 0), At(22, -78), At(-30, -78));
        c.Shape(new Color("#e0a458"), At(-24, 0), At(-4, 0), At(-4, -72), At(-24, -72));
        c.Shape(new Color("#2a1f20"), At(62, -34), At(96, -34), At(96, -68), At(62, -68));
        c.Shape(new Color("#332a2c"), At(-170, -80), At(170, -80), At(84, -212), At(-84, -212));
        for (int row = 0; row < 7; row++)
            for (int i = 0; i < 34; i++)
            {
                float t = row / 7f, x = Mathf.Lerp(Mathf.Lerp(-84, -170, t), Mathf.Lerp(84, 170, t), (i + 0.5f) / 34), y = -212 + row * 19;
                c.Line(new Color("#5d5348").Darkened(0.1f + (i * 5 + row * 3) % 7 * 0.05f), 6 * k, At(x, y), At(x * 1.05f, y + 30));
            }
    }

    private static void Torch(Canvas c, Vector2 foot)
    {
        for (int i = 8; i > 0; i--)
            c.Dot(foot.X, foot.Y - 196, 14 + i * 19, new Color(1, 0.66f, 0.26f, 0.035f));
        c.Limb(new Color("#4a3426"), 10, 8, foot, foot + new Vector2(2, -90), foot + new Vector2(0, -180));
        c.Shape(new Color("#e4762e"), Canvas.Smooth(foot + new Vector2(-11, -184), foot + new Vector2(-13, -204), foot + new Vector2(-2, -236), foot + new Vector2(12, -208), foot + new Vector2(10, -184)));
        c.Shape(new Color("#ffd884"), Canvas.Smooth(foot + new Vector2(-6, -186), foot + new Vector2(-6, -200), foot + new Vector2(0, -218), foot + new Vector2(6, -200), foot + new Vector2(5, -186)));
    }

    // ---- The musicians on the road ----

    /// <summary>The picture is painted this much larger than its own measure.</summary>
    public const float WalkersScale = 2.2f;
    public static readonly Vector2I WalkersSize = new(300, 285);

    /// <summary>Where the lantern hangs, in the picture's own measure.</summary>
    public static readonly Vector2 LanternAt = new(36, 62);

    /// <summary>
    /// Three musicians going home from a joropo, as the 1870s engraving in culture.md shows them: a harp, a small guitar, maracas, and a lantern on a pole.
    /// </summary>
    public static void Walkers(Canvas c)
    {
        const float ground = 275;
        // The harpist carries his harp at his side.
        var harpist = new Person(new(150, ground), new("#8a5a3c"), 1, 1) { Hat = Hat.Palm, HasMustache = true, HairColor = Gray, IsOld = true, Top = Linen, Bottom = Unbleached };
        Harp(c, harpist.Foot + new Vector2(-10, -6));
        Standing(c, harpist, new(30, -150), new(58, -120), 6);

        var lantern = new Person(new(66, ground + 4), new("#a5744e"), 1, 0.97f) { Hat = Hat.Felt, Top = new("#8c9a86"), TopCloth = Cloth.Checks, Pattern = new("#5d6f62"), Bottom = Linen, HasSandals = true };
        Vector2 hand = lantern.Foot + new Vector2(-30, -150);
        c.Limb(new Color("#5a4030"), 6, 5, hand + new Vector2(6, 40), hand, LanternAt + new Vector2(0, -8));
        Standing(c, lantern, hand - lantern.Foot, new(28, -112), 8);
        Guitar(c, lantern.Foot + new Vector2(24, 6));
        for (int i = 5; i > 0; i--)
            c.Dot(LanternAt.X, LanternAt.Y, 6 + i * 6, new Color(1, 0.75f, 0.35f, 0.07f));
        c.Shape(new Color("#3a2a20"), LanternAt + new Vector2(-8, -10), LanternAt + new Vector2(8, -10), LanternAt + new Vector2(6, 12), LanternAt + new Vector2(-6, 12));
        c.Shape(new Color("#ffd884"), LanternAt + new Vector2(-5, -6), LanternAt + new Vector2(5, -6), LanternAt + new Vector2(4, 9), LanternAt + new Vector2(-4, 9));

        var singer = new Person(new(236, ground + 2), new("#95694a"), -1, 1.02f, 0.95f) { Hat = Hat.Kerchief, Head = new("#5a6f8c"), HasMustache = true, Nose = -0.5f, Top = Linen, TopCloth = Cloth.Stripes, Pattern = new("#8f7f66"), Bottom = new("#a99a7c") };
        Standing(c, singer, new(-34, -128), new(36, -132), 7);
        Maraca(c, singer.Foot + new Vector2(-34, -128), new(-8, -22));
        Maraca(c, singer.Foot + new Vector2(36, -132), new(10, -22));
    }

    public static readonly Vector2I DoorwaySize = new(760, 560);

    /// <summary>
    /// The end of the night: Juan's mother in the lit doorway of his whitewashed house, and his two dogs. How she looks is a guess, from the clothes of older women of the plains in culture.md.
    /// </summary>
    public static void Doorway(Canvas c)
    {
        var random = new SeededRandom(17);
        c.Shape(new Color("#141a38"), new(0, 0), new(760, 0), new(760, 560), new(0, 560));
        for (int i = 0; i < 40; i++)
            c.Dot((float)random.Range(0, 760), (float)random.Range(0, 70), (float)random.Range(0.8, 2), new Color(1, 1, 0.9f, (float)random.Range(0.3, 0.8)));

        // The whitewashed wall, blue in the night and warm by the door.
        c.Shape(new Color("#8e93ad"), new(40, 110), new(720, 110), new(720, 520), new(40, 520));
        for (int i = 8; i > 0; i--)
            c.Ellipse(380, 360, 90 + i * 30, 130 + i * 30, 0, new Color(1, 0.78f, 0.45f, 0.045f));
        c.Shape(new Color("#3a3446"), new(40, 500), new(720, 500), new(720, 520), new(40, 520));

        // The doorway, and the lamp inside.
        c.Shape(new Color("#4a3426"), new(282, 520), new(478, 520), new(478, 172), new(282, 172));
        c.Shape(new Color("#e7a65a"), new(294, 520), new(466, 520), new(466, 184), new(294, 184));
        c.Shape(new Color("#f6c77e"), new(318, 470), new(442, 470), new(442, 214), new(318, 214));
        c.Dot(430, 250, 30, new Color(1, 0.9f, 0.6f, 0.5f));
        c.Dot(430, 250, 9, new Color("#fff2c4"));
        c.Shape(new Color("#5e4430"), new(270, 176), new(490, 176), new(490, 164), new(270, 164));

        // The palm roof hangs low over the wall.
        c.Shape(new Color("#332a2c"), new(0, 40), new(760, 40), new(760, 128), new(0, 128));
        for (int i = 0; i < 80; i++)
        {
            float x = i * 9.6f;
            c.Line(new Color("#5d5348").Darkened(0.1f + (i * 5) % 7 * 0.05f), 6, new(x, 46), new(x + 4, 136 + (i * 7) % 11));
        }

        // The yard, lit before the door.
        c.Shape(new Color("#2e2836"), new(0, 520), new(760, 520), new(760, 560), new(0, 560));
        c.Ellipse(380, 532, 170, 22, 0, new Color(1, 0.78f, 0.45f, 0.22f));

        // His mother: a wide skirt with one ruffle, a jacket with long sleeves, and a shawl. One hand on the door frame; the other held out to him.
        var mother = new Person(new(372, 512), new("#8f6446"), 1, 0.98f, 1.08f)
        {
            Hair = Hair.Shawl, HairColor = Gray, IsOld = true, Head = new("#4e4362"),
            Top = new("#6b5c58"), Bottom = new("#55657c"), BottomCloth = Cloth.Stripes, Pattern = new("#7d8ca2"),
        };
        Shadow(c, mother.Foot, 90);
        Woman(c, mother, new(-70, -150), new(46, -104));

        // NEGRO, dark as the night but not black, and CANELA, the color of cinnamon.
        Dog(c, new(170, 540), new Color("#4d5472"), 1);
        Dog(c, new(590, 546), new Color("#b06a3c"), -1);
    }

    // ---- The people ----

    private static void Musicians(Canvas c)
    {
        // The harpist sits, with the small harp against the shoulder.
        var harpist = new Person(new(486, Ground + 8), new("#8a5a3c"), 1, 1) { Nose = 1.2f, Hat = Hat.Palm, HasMustache = true, HairColor = Gray, IsOld = true, Top = Linen };
        Shadow(c, harpist.Foot + new Vector2(24, 0), 150);
        Stool(c, harpist.Foot + new Vector2(-16, 0));
        Seated(c, harpist, new(72, -104));
        Harp(c, harpist.Foot);
        Arm(c, harpist, harpist.Foot + new Vector2(14, -140), harpist.Foot + new Vector2(88, -118), 1, true);

        // The small guitar.
        var strummer = new Person(new(706, Ground - 2), new("#a5744e"), -1, 0.98f) { Hat = Hat.Felt, Top = new("#8c9a86"), TopCloth = Cloth.Checks, Pattern = new("#5d6f62"), Bottom = Unbleached };
        Shadow(c, strummer.Foot, 80);
        Standing(c, strummer, new(-58, -134), new(16, -112), 4);
        Guitar(c, strummer.Foot);

        // The singer has the maracas, and looks at whoever has just come in.
        var singer = new Person(new(806, Ground + 14), new("#95694a"), 1, 1.03f, 0.95f) { Hat = Hat.Kerchief, Head = new("#5a6f8c"), HasMustache = true, Nose = -0.5f, Sings = true, Top = Linen, TopCloth = Cloth.Stripes, Pattern = new("#8f7f66"), Bottom = new("#a99a7c") };
        Shadow(c, singer.Foot, 80);
        Standing(c, singer, new(-36, -150), new(44, -138), 7);
        Maraca(c, singer.Foot + new Vector2(-36, -150), new(-10, -24));
        Maraca(c, singer.Foot + new Vector2(44, -138), new(12, -24));
    }

    private static void Watchers(Canvas c)
    {
        // A grandmother on a stool, with her shawl, and a girl who leans on her.
        var grandmother = new Person(new(250, Ground + 20), new("#946548"), 1, 0.94f, 1.1f) { Hair = Hair.Shawl, HairColor = Gray, IsOld = true, Head = new("#3b3a52"), Top = new("#54506a"), Bottom = new("#6f6478") };
        Shadow(c, grandmother.Foot, 120);
        Stool(c, grandmother.Foot + new Vector2(-8, 0));
        SeatedWoman(c, grandmother);
        var girl = new Person(new(338, Ground + 26), new("#946548"), 1, 0.66f) { Hair = Hair.Braid, Top = new("#d8cba8"), Bottom = new("#a86f5c"), BottomCloth = Cloth.Flowers, Pattern = new("#ecdcb4") };
        Shadow(c, girl.Foot, 50);
        Woman(c, girl, new(-22, -92), new(16, -96));

        // Two who talk, with coffee.
        var muleteer = new Person(new(1545, Ground + 22), new("#b08460"), 1, 1.02f, 1.12f) { Nose = 1, Hat = Hat.Felt, HasMustache = true, Top = new("#6f7f98"), TopCloth = Cloth.Checks, Pattern = new("#a9b4c4"), Bottom = new("#b3a27f"), HasSandals = true };
        Shadow(c, muleteer.Foot, 86);
        Standing(c, muleteer, new(-22, -118), new(34, -140), 3);
        Cup(c, muleteer.Foot + new Vector2(36, -146));
        var neighbor = new Person(new(1640, Ground + 14), new("#7d5238"), -1, 0.95f) { Nose = -0.8f, Hair = Hair.Bun, Top = new("#cfc4a6"), Bottom = new("#58718a"), BottomCloth = Cloth.Stripes, Pattern = new("#8299ae") };
        Shadow(c, neighbor.Foot, 90);
        Woman(c, neighbor, new(-26, -122), new(18, -104));
        Cup(c, neighbor.Foot + new Vector2(-27, -128));

        // An old man leaning on his stick, and a boy who would rather dance.
        var old = new Person(new(1812, Ground + 24), new("#8f6446"), -1, 0.95f, 0.92f) { Hat = Hat.Palm, HairColor = new("#d8d4cc"), HasMustache = true, IsOld = true, Top = Linen, Bottom = Linen };
        Shadow(c, old.Foot, 76);
        c.Limb(new Color("#5a4030"), 8, 7, old.Foot + new Vector2(-44, 0), old.Foot + new Vector2(-42, -60), old.Foot + new Vector2(-38, -116));
        Standing(c, old, new(-38, -112), new(-30, -118), 2);
        var boy = new Person(new(1726, Ground + 54), new("#a5744e"), -1, 0.64f) { Hair = Hair.Curly, Top = new("#c7a56a"), Bottom = Unbleached };
        Shadow(c, boy.Foot, 48);
        Standing(c, boy, new(-30, -96), new(26, -92), 9);
    }

    /// <summary>Partners who hold both hands and swing, as Sachs saw it, with room between them.</summary>
    private static void Dancers(Canvas c, Vector2 at, bool second)
    {
        Shadow(c, at, 210);
        Person man = second
            ? new Person(at + new Vector2(60, 0), new("#b48a66"), -1, 1.01f) { Hair = Hair.Short, HairColor = new("#4a3324"), Top = new("#a8604a"), TopCloth = Cloth.Plain, Bottom = Linen, HasSandals = true }
            : new Person(at + new Vector2(-62, 0), new("#7a4f36"), 1, 1.04f, 0.96f) { Hat = Hat.Palm, HasMustache = true, Top = Linen, Bottom = Linen };
        Person woman = second
            ? new Person(at + new Vector2(-56, 4), new("#6b4530"), 1, 0.95f) { Hair = Hair.Curly, Top = new("#d8cba8"), Bottom = new("#8d7a4e"), BottomCloth = Cloth.Stripes, Pattern = new("#b9a674") }
            : new Person(at + new Vector2(58, 6), new("#a5744e"), -1, 0.96f) { Hair = Hair.Braid, Top = new("#e0d6bd"), Bottom = new("#9c5a50"), BottomCloth = Cloth.Flowers, Pattern = new("#dcc49a") };
        // Both hands meet in the middle, one pair high and one low.
        Vector2 high = at + new Vector2(0, -146), low = at + new Vector2(second ? -2 : 4, -108);
        Standing(c, man, (second ? high : low) - man.Foot, (second ? low : high) - man.Foot, 12);
        Woman(c, woman, (second ? low : high) - woman.Foot, (second ? high : low) - woman.Foot);
        c.Dot(high.X, high.Y, 6, man.Skin);
        c.Dot(low.X, low.Y, 6, woman.Skin);
    }

    // ---- How a person is drawn ----

    private static void Standing(Canvas c, Person p, Vector2 leftHand, Vector2 rightHand, float step)
    {
        float k = p.Build, w = p.Wide;
        Vector2 At(float x, float y) => p.Foot + new Vector2(x * k, y * k);
        // Bare shins and feet below rolled trousers.
        foreach (int side in new[] { -1, 1 })
        {
            float out1 = side * (11 + step * 0.7f), lift = side * p.Look > 0 ? step * 0.7f : 0;
            c.Limb(p.Skin.Darkened(side < 0 ? 0.14f : 0.04f), 12 * k, 9 * k, At(out1, -34), At(out1 + side, -18), At(out1 + side * 2, -5 - lift));
            c.Ellipse(At(out1 + p.Look * 7, 0).X, At(0, -3 - lift).Y, 13 * k, 5 * k, 0, p.Skin.Darkened(0.1f));
            if (p.HasSandals)
                c.Line(new Color("#4a3426"), 3 * k, At(out1 + p.Look * 7 - 12, 1 - lift), At(out1 + p.Look * 7 + 13, 1 - lift));
            Vector2[] leg = [At(side * 2 - 12 * w, -112), At(side * 2 + 12 * w, -112), At(out1 + 13 * w, -32), At(out1 - 12 * w, -32)];
            Fill(c, leg, p.Bottom.Darkened(side < 0 ? 0.13f : 0.02f), p.BottomCloth, p.Pattern);
            c.Line(p.Bottom.Darkened(0.25f), 4 * k, leg[3], leg[2]);
        }

        Arm(c, p, At(-24 * w, -176), p.Foot + leftHand, -1, true);
        Vector2[] shirt = Canvas.Smooth(At(-24 * w, -186), At(0, -192), At(24 * w, -186), At(27 * w, -150), At(27 * w, -96), At(-27 * w, -96), At(-27 * w, -150));
        Fill(c, shirt, p.Top, p.TopCloth, p.Pattern);
        Folds(c, p, At, -96, -170, 22 * w);
        c.Line(p.Top.Darkened(0.35f), 2, At(p.Look * 4, -190), At(p.Look * 4, -156));
        Arm(c, p, At(24 * w, -176), p.Foot + rightHand, 1, true);
        Head(c, p, At(p.Look * 2, -210));
    }

    private static void Woman(Canvas c, Person p, Vector2 leftHand, Vector2 rightHand)
    {
        float k = p.Build, w = p.Wide;
        Vector2 At(float x, float y) => p.Foot + new Vector2(x * k, y * k);
        foreach (int side in new[] { -1, 1 })
            c.Ellipse(At(side * 10 + p.Look * 5, 0).X, At(0, -2).Y, 12 * k, 5 * k, 0, p.Skin.Darkened(0.1f));
        // A long skirt that swings a little, with one ruffle.
        Vector2[] skirt = Canvas.Smooth(At(-15 * w, -118), At(15 * w, -118), At(30 * w, -70), At(45 * w - p.Look * 5, -12), At(0, -5), At(-45 * w - p.Look * 5, -12), At(-30 * w, -70));
        Fill(c, skirt, p.Bottom, p.BottomCloth, p.Pattern);
        foreach (float x in new[] { -24f, -8, 9, 25 })
            c.Line(new Color(p.Bottom.Darkened(0.3f), 0.7f), 3 * k, Canvas.Curve(At(x * 0.45f, -104), At(x * 0.9f, -60), At(x * 1.25f - p.Look * 4, -24), 8));
        c.Line(p.Bottom.Darkened(0.22f), 5 * k, Canvas.Curve(At(-43 * w - p.Look * 4, -27), At(0, -17), At(43 * w - p.Look * 4, -27), 12));
        Arm(c, p, At(-19 * w, -174), p.Foot + leftHand, -1, false);
        Vector2[] blouse = Canvas.Smooth(At(-19 * w, -182), At(0, -186), At(19 * w, -182), At(22 * w, -150), At(18 * w, -112), At(-18 * w, -112), At(-22 * w, -150));
        Fill(c, blouse, p.Top, p.TopCloth, p.Pattern);
        Folds(c, p, At, -114, -166, 15 * w);
        c.Line(p.Top.Darkened(0.2f), 4 * k, Canvas.Curve(At(-14, -182), At(0, -172), At(14, -182), 8));
        Arm(c, p, At(19 * w, -174), p.Foot + rightHand, 1, false);
        Head(c, p, At(p.Look * 2, -204));
    }

    private static void Seated(Canvas c, Person p, Vector2 leftHand)
    {
        Vector2 At(float x, float y) => p.Foot + new Vector2(x, y);
        foreach (int side in new[] { -1, 1 })
        {
            float far = side < 0 ? 0 : 14;
            c.Limb(p.Skin.Darkened(0.1f), 12, 9, At(50 + far, -32), At(52 + far, -18), At(52 + far, -6));
            c.Ellipse(p.Foot.X + 60 + far, p.Foot.Y - 3, 14, 5, 0, p.Skin.Darkened(0.1f));
            c.Limb(p.Bottom.Darkened(side < 0 ? 0.14f : 0.02f), 27, 24, At(-12, -70), At(24 + far, -78), At(48 + far, -70));
            c.Limb(p.Bottom.Darkened(side < 0 ? 0.14f : 0.02f), 23, 23, At(48 + far, -70), At(50 + far, -52), At(50 + far, -34));
        }

        Arm(c, p, At(-12, -142), p.Foot + leftHand, -1, true);
        Vector2[] shirt = Canvas.Smooth(At(-28, -150), At(-6, -158), At(18, -150), At(22, -112), At(18, -58), At(-34, -58), At(-34, -112));
        Fill(c, shirt, p.Top, p.TopCloth, p.Pattern);
        foreach (float x in new[] { -22f, -8, 6 })
            c.Line(new Color(p.Top.Darkened(0.25f), 0.7f), 3, Canvas.Curve(At(x, -130), At(x + 3, -96), At(x - 2, -66), 8));
        Head(c, p, At(0, -176));
    }

    private static void SeatedWoman(Canvas c, Person p)
    {
        float k = p.Build;
        Vector2 At(float x, float y) => p.Foot + new Vector2(x, y) * k;
        Vector2[] skirt = Canvas.Smooth(At(-34, -78), At(14, -84), At(46, -74), At(54, -34), At(60, -4), At(-34, -4), At(-44, -40));
        Fill(c, skirt, p.Bottom, p.BottomCloth, p.Pattern);
        foreach (float x in new[] { -18f, 4, 26, 42 })
            c.Line(new Color(p.Bottom.Darkened(0.3f), 0.7f), 3, Canvas.Curve(At(x * 0.7f, -70), At(x, -40), At(x * 1.1f, -10), 8));
        // The shawl over head and shoulders.
        c.Shape(p.Head, Canvas.Smooth(At(-12, -202), At(12, -204), At(22, -178), At(34, -140), At(30, -92), At(-36, -84), At(-40, -134), At(-26, -176)));
        Vector2[] inside = Canvas.Smooth(At(-12, -156), At(16, -158), At(22, -118), At(12, -88), At(-16, -88));
        c.Shape(p.Top, inside);
        Head(c, p, At(2, -178));
        c.Limb(p.Top.Darkened(0.1f), 14, 11, At(20, -132), At(34, -104), At(22, -84));
        c.Dot(At(18, -82).X, At(18, -82).Y, 8, p.Skin);
        c.Dot(At(6, -80).X, At(6, -80).Y, 8, p.Skin.Darkened(0.06f));
    }

    private static void Arm(Canvas c, Person p, Vector2 shoulder, Vector2 hand, int side, bool isLoose)
    {
        Vector2 down = (hand - shoulder), elbow = shoulder + down * 0.5f + new Vector2(side * 9, Math.Abs(down.X) > 30 ? 13 : 4) * p.Build;
        c.Limb(p.Skin, 12 * p.Build, 9 * p.Build, elbow, elbow.Lerp(hand, 0.5f), hand);
        // Sleeves to the elbow and a little farther.
        Vector2 cuff = elbow.Lerp(hand, isLoose ? 0.35f : 0.1f);
        c.Limb(p.Top.Darkened(side < 0 ? 0.12f : 0.05f), 18 * p.Build, 15 * p.Build, shoulder, shoulder.Lerp(elbow, 0.6f), elbow);
        c.Limb(p.Top.Darkened(side < 0 ? 0.12f : 0.05f), 15 * p.Build, 16 * p.Build, elbow, elbow.Lerp(cuff, 0.5f), cuff);
        c.Dot(hand.X, hand.Y, 6.5f * p.Build, p.Skin);
    }

    private static void Head(Canvas c, Person p, Vector2 at)
    {
        float k = p.Build < 0.8f ? p.Build * 1.22f : p.Build, look = p.Look;
        Vector2 At(float x, float y) => at + new Vector2(x * look, y) * k;
        Color shade = p.Skin.Darkened(0.16f), line = p.Skin.Darkened(0.45f);
        c.Limb(shade, 12 * k, 13 * k, At(-2, 8), At(-2, 16), At(-2, 24));
        if (p.Hair == Hair.Shawl)
            c.Shape(p.Head, Canvas.Smooth(At(-19, 10), At(-18, -14), At(-2, -24), At(13, -15), At(15, 2), At(8, 18), At(-10, 22)));
        else if (p.Hair is Hair.Braid or Hair.Bun)
        {
            if (p.Hair == Hair.Bun)
                c.Ellipse(At(-16, 2).X, At(0, 2).Y, 8 * k, 8 * k, 0, p.HairColor);
            else
                for (int i = 0; i < 6; i++)
                    c.Ellipse(At(-14 - i * 0.8f, 8 + i * 8).X, At(0, 8 + i * 8).Y, 5 * k, 5.5f * k, 0, i % 2 == 0 ? p.HairColor : p.HairColor.Lightened(0.1f));
        }

        // The face, turned a little to one side, with a chin and a nose of its own.
        c.Shape(p.Skin, Canvas.Smooth(At(-12, -10), At(0, -17), At(10, -12), At(12, -2), At(10, 9), At(3, 16), At(-5, 14), At(-11, 5)));
        c.Shape(p.Skin, Canvas.Smooth(At(8, -5), At(11.5f, -2), At(14 + p.Nose, 3), At(12.5f, 6), At(8, 6)));
        c.Line(shade, 1.5f * k, Canvas.Curve(At(10, 6.5f), At(12.5f, 7), At(13.5f + p.Nose, 5), 5));
        c.Ellipse(At(-9, 1).X, At(0, 1).Y, 3.2f * k, 4.6f * k, 0, shade);
        Color hair = p.HairColor;
        if (p.Hair == Hair.Curly)
            foreach ((float x, float y) in new[] { (-13f, 2f), (-14f, -6f), (-11f, -13f), (-5f, -18f), (2f, -19f), (8f, -16f), (-9f, 8f) })
                c.Dot(At(x, y).X, At(x, y).Y, 6 * k, hair);
        else if (p.Hair != Hair.Shawl)
            c.Shape(hair, Canvas.Smooth(At(-14, 5), At(-15, -8), At(-8, -19), At(4, -20), At(12, -13), At(3, -13), At(-6, -8), At(-9, 2)));
        else
            c.Line(hair, 4 * k, Canvas.Curve(At(-8, -8), At(0, -17), At(10, -12), 8));
        // Eye, brow and mouth: quiet, and not the same on everyone.
        c.Ellipse(At(6, -2).X, At(0, -2).Y, 2.6f * k, p.IsOld ? 1.3f * k : 1.9f * k, 0, Ink);
        c.Line(p.IsOld ? Gray.Darkened(0.2f) : hair, 2 * k, At(2, -7), At(9.5f, -7.5f));
        if (p.Sings)
            c.Ellipse(At(8, 10.5f).X, At(0, 10.5f).Y, 2.8f * k, 1.9f * k, 0, line);
        else
            c.Line(line, 1.8f * k, Canvas.Curve(At(3.5f, 9.5f), At(7.5f, 11.5f + p.Build), At(11, 9), 5));
        if (p.HasMustache)
            c.Line(p.IsOld ? Gray : hair, 3.4f * k, Canvas.Curve(At(3, 9), At(8, 6.5f), At(12, 8.5f), 6));
        if (p.IsOld)
        {
            c.Line(new Color(line, 0.5f), 1.2f, At(-2, 4), At(2, 9));
            c.Line(new Color(line, 0.5f), 1.2f, At(1, -11), At(8, -11));
        }

        switch (p.Hat)
        {
            case Hat.Palm or Hat.Felt:
                Color straw = p.Hat == Hat.Palm ? new Color("#c9ae74") : new Color("#4d4038");
                c.Shape(straw, Canvas.Smooth(At(-13, -10), At(-11, -27), At(-2, -31), At(9, -27), At(12, -11)));
                c.Shape(straw.Darkened(0.06f), Canvas.Smooth(At(-31, -9), At(-14, -14), At(2, -15), At(16, -13), At(31, -8), At(14, -6), At(-14, -6)));
                c.Line(straw.Darkened(0.4f), 3 * k, Canvas.Curve(At(-12.5f, -13), At(0, -11), At(11.5f, -13), 6));
                break;
            case Hat.Kerchief:
                c.Shape(p.Head, Canvas.Smooth(At(-15, -3), At(-13, -16), At(-2, -22), At(9, -18), At(12, -9), At(0, -10)));
                c.Shape(p.Head.Darkened(0.15f), At(-13, -6), At(-27, 3), At(-19, 7), At(-13, 0));
                foreach ((float x, float y) in new[] { (-8f, -13f), (0f, -16f), (6f, -13f) })
                    c.Dot(At(x, y).X, At(x, y).Y, 1.8f * k, Linen);
                break;
        }
    }

    /// <summary>One piece of cloth, plain or with a woven or printed pattern that ends at its edge.</summary>
    private static void Fill(Canvas c, Vector2[] shape, Color color, Cloth cloth, Color pattern)
    {
        c.Shape(color, shape);
        float left = shape.Min(p => p.X), right = shape.Max(p => p.X), top = shape.Min(p => p.Y), bottom = shape.Max(p => p.Y);
        if (cloth is Cloth.Stripes or Cloth.Checks)
            for (float x = left + 5; x < right; x += 9)
                Cut(new(x, top), new(x, bottom));
        if (cloth == Cloth.Checks)
            for (float y = top + 5; y < bottom; y += 10)
                Cut(new(left, y), new(right, y));
        if (cloth == Cloth.Flowers)
            for (int i = 0; i < 60; i++)
            {
                var at = new Vector2(left + i * 37.7f % (right - left), top + i * 23.3f % (bottom - top));
                if (Geometry2D.IsPointInPolygon(at + new Vector2(4, 0), shape) && Geometry2D.IsPointInPolygon(at - new Vector2(4, 0), shape))
                    c.Dot(at.X, at.Y, 2.6f, pattern);
            }

        void Cut(Vector2 from, Vector2 to)
        {
            foreach (Vector2[] part in Geometry2D.IntersectPolylineWithPolygon(new[] { from, to }, shape))
                c.Line(new Color(pattern, 0.75f), 2, part);
        }
    }

    private static void Folds(Canvas c, Person p, Func<float, float, Vector2> at, float bottom, float top, float half)
    {
        foreach (float x in new[] { -0.6f, 0.1f, 0.65f })
            c.Line(new Color(p.Top.Darkened(0.25f), 0.6f), 2.6f, Canvas.Curve(at(x * half * 0.7f, top + 22), at(x * half, (top + bottom) / 2), at(x * half * 1.1f, bottom + 5), 8));
    }

    // ---- Things ----

    /// <summary>The small harp of the plains, against the player's shoulder and between the knees.</summary>
    private static void Harp(Canvas c, Vector2 foot)
    {
        Vector2 At(float x, float y) => foot + new Vector2(x, y);
        Vector2 top = At(26, -206), low = At(104, -8), front = At(122, -196);
        c.Shape(new Color("#4a2c1e"), At(22, -196), At(36, -206), At(124, -14), At(86, -4));
        c.Line(new Color("#c08a54"), 3, At(24, -194), At(90, -6));
        c.Limb(new Color("#3c241a"), 13, 11, top, At(78, -190), front);
        c.Limb(new Color("#3c241a"), 11, 12, front, At(124, -110), low + new Vector2(14, -2));
        for (int i = 1; i < 14; i++)
        {
            float t = i / 14f;
            c.Line(new Color("#e8d8b0"), 1.4f, top.Lerp(low, 0.06f + t * 0.86f), (top + new Vector2(6, 4)).Lerp(front + new Vector2(-4, 8), 0.1f + t * 0.86f));
        }

    }

    private static void Guitar(Canvas c, Vector2 foot)
    {
        var wood = new Color("#b07c46");
        c.Limb(new Color("#5f3d28"), 8, 6, foot + new Vector2(2, -116), foot + new Vector2(-30, -126), foot + new Vector2(-66, -137));
        c.Ellipse(foot.X + 18, foot.Y - 110, 21, 17, 0.25f, wood);
        c.Ellipse(foot.X - 2, foot.Y - 116, 15, 13, 0.25f, wood);
        c.Dot(foot.X + 6, foot.Y - 114, 6, Ink);
        c.Line(new Color("#e8d8b0"), 1.6f, foot + new Vector2(28, -107), foot + new Vector2(-62, -136));
        c.Dot(foot.X + 17, foot.Y - 112, 6.5f, new Color("#a5744e"));
    }

    private static void Maraca(Canvas c, Vector2 hand, Vector2 up)
    {
        c.Limb(new Color("#6d4c34"), 5, 5, hand, hand + up * 0.5f, hand + up);
        Vector2 gourd = hand + up * 1.45f;
        c.Ellipse(gourd.X, gourd.Y, 11, 13, up.X * 0.02f, new Color("#a8743c"));
        c.Line(new Color("#7a4f28"), 2, gourd + new Vector2(-9, 2), gourd + new Vector2(9, 2));
    }

    private static void Cup(Canvas c, Vector2 at)
    {
        // Half a small calabash.
        c.Shape(new Color("#6b4526"), [.. Canvas.Curve(at + new Vector2(-9, -3), at + new Vector2(0, 16), at + new Vector2(9, -3), 8)]);
        c.Ellipse(at.X, at.Y - 3, 9, 3, 0, new Color("#2a1810"));
    }

    private static void Stool(Canvas c, Vector2 foot)
    {
        foreach (int side in new[] { -1, 1 })
            c.Limb(new Color("#4a3426"), 8, 7, foot + new Vector2(side * 20, -58), foot + new Vector2(side * 22, -30), foot + new Vector2(side * 25, 0));
        c.Limb(new Color("#5f4430"), 11, 11, foot + new Vector2(-28, -60), foot + new Vector2(0, -60), foot + new Vector2(28, -60));
    }

    private static void Dog(Canvas c, Vector2 at) => Dog(c, at, new Color("#9a7448"), 1);

    /// <param name="facing">1 to the right, -1 to the left.</param>
    private static void Dog(Canvas c, Vector2 at, Color coat, int facing)
    {
        Vector2 V(float x, float y) => at + new Vector2(x * facing, y);
        Shadow(c, at + new Vector2(0, 2), 100);
        c.Shape(coat, Canvas.Smooth(V(-46, 0), V(-48, -18), V(-20, -30), V(22, -26), V(40, -8), V(40, 0)));
        c.Ellipse(V(44, 0).X, at.Y - 18, 15, 12, 0.1f * facing, coat);
        c.Limb(coat, 11, 8, V(50, -16), V(58, -10), V(66, -6));
        c.Limb(coat.Darkened(0.25f), 9, 7, V(38, -26), V(32, -16), V(34, -6));
        c.Line(Ink, 2, V(46, -19), V(53, -18));
        c.Dot(V(68, 0).X, at.Y - 7, 3, Ink);
        c.Limb(coat, 7, 4, V(-44, -6), V(-66, -4), V(-74, -14));
    }

    private static void Shadow(Canvas c, Vector2 at, float wide) => c.Ellipse(at.X, at.Y + 1, wide / 2 + 10, 8, 0, new Color(0.03f, 0.04f, 0.12f, 0.5f));
}
