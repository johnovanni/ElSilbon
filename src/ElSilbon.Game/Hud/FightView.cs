using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;
using Side = ElSilbon.Core.Side;

namespace ElSilbon.Game.Hud;

/// <summary>
/// He holds Juan, and the view fills with him. Two bars, his hands that reach from the left or the right, and what can be done now. Nothing here is blurred or fades.
/// </summary>
public partial class FightView : Control
{
    private const double BlowSeconds = 0.9;
    private const double BackSeconds = 0.22;
    private static readonly Color Far = new("#ffd27a"), Near = new("#ff6a3c");
    private readonly Meter _grip = new("HIS GRIP ON YOU", "At 100 he has you", new Color("#e4572e"));
    private readonly Meter _courage = new("HIS COURAGE", "At 0 he runs", new Color("#5cb8d6"));
    private readonly Label _act = Style.Text("", 44, Style.Whistle);
    private readonly Label _ways = Style.Text("", 30, Style.White);
    private readonly ProgressBar _left = new() { MinValue = 0, MaxValue = 1, ShowPercentage = false, CustomMinimumSize = new Vector2(620, 16) };
    private readonly Label _where = Style.Loose("", 72, Style.Whistle);
    private readonly Label _blow = Style.Loose("", 72, Style.Whistle);
    private readonly Label[] _names = [.. Enumerable.Range(0, 3).Select(_ => Style.Loose("", 32, Style.Green))];
    // Kept, so that they are there at once when he takes hold.
    private Texture2D[] _pictures = [];
    private Shown? _shown;
    private double _sinceBlow = 99, _time;
    private GameEvent? _last;
    private double _reachedAtBlow, _reach;

    /// <summary>What came of the last blow, in words.</summary>
    public string Blow => _blow.Visible ? _blow.Text : "";

    /// <summary>Where the screen says a hand comes from.</summary>
    public string Where => Visible && _where.Visible ? _where.Text : "";

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _pictures = [.. new[] { "silbon-bust", "silbon-arm", "silbon-hand", "silbon-hand-light", "silbon-reaching", "silbon-sitting" }.Select(Space.Picture)];
        var bars = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        bars.AddThemeConstantOverride("separation", 60);
        bars.AddChild(_grip);
        bars.AddChild(_courage);
        AddChild(bars);
        Style.Pin(bars, LayoutPreset.CenterTop, 36);
        _left.AddThemeStyleboxOverride("fill", Style.Bar(Style.Edge));
        _left.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
        _left.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        PanelContainer box = Style.Box(40, 12);
        box.AddChild(Style.Column(8, _act, _left, _ways));
        AddChild(Style.Holder(LayoutPreset.CenterBottom, 24, 0, box));
        foreach (Label words in _names.Append(_where).Append(_blow))
            AddChild(words);
    }

    public void Show(Shown now, double dt)
    {
        (_shown, Visible) = (now, now.Fight is not null);
        if (now.Fight is not { } fight)
        {
            _sinceBlow = 99;
            return;
        }

        _time += dt;
        _sinceBlow += dt;
        _reach = fight.Reach;
        Belongings have = now.Belongings;
        _grip.Show(fight.Grip);
        _courage.Show(fight.Courage);
        _left.Value = fight.Reaching is null ? 0 : 1 - fight.Reach;
        Style.Say(_act, fight.Reaching switch
        {
            Side.Left => "STRIKE LEFT:   ←  OR  A",
            Side.Right => "STRIKE RIGHT:   →  OR  D",
            _ when fight.IsBlinded => "HE CAN'T SEE. HIS HANDS ARE SLOW",
            _ => "WATCH FOR HIS HANDS",
        }, fight.Reaching is null ? Style.Pale : Style.Whistle);
        bool cat = have.InHand == DefenseKind.CatONineTails;
        _ways.Text = string.Join("          ", new[]
        {
            cat ? $"CAT-O'-NINE-TAILS: {have.CatStrikes} LEFT" : null,
            have.Chili > 0 ? $"3:  THROW CHILI ({have.Chili})" : null,
            cat && have.HasWhip ? "1:  TAKE THE WHIP" : null,
            !cat && have.CatStrikes > 0 ? "2:  TAKE THE CAT-O'-NINE-TAILS" : null,
        }.Where(w => w is not null));
        _ways.Visible = _ways.Text != "";
        _where.Visible = fight.Reaching is not null;
        _where.Text = fight.Reaching == Side.Left ? "← LEFT" : "RIGHT →";
        if (fight.Reaching is { } side)
            Put(_where, new Vector2(Size.X / 2 + Way(side) * Size.X * 0.4f, Size.Y * 0.24f));
        _blow.Visible = _sinceBlow < BlowSeconds;
        Put(_blow, new Vector2(Size.X / 2, Size.Y * 0.7f));
        DogShown[] biting = Biting(now);
        for (int i = 0; i < _names.Length; i++)
        {
            _names[i].Visible = i < biting.Length;
            if (i >= biting.Length)
                continue;
            _names[i].Text = $"{biting[i].Name} {(biting[i] is { HoldsArm: true } ? "HOLDS HIS ARM" : biting[i].IsBiting ? "BITES HIM" : "ATTACKS")}";
            Rect2 at = DogPlace(biting, i);
            Put(_names[i], new Vector2(Math.Clamp(at.GetCenter().X, 210, Size.X - 210), at.Position.Y - 22));
        }

        QueueRedraw();
    }

    /// <summary>A blow, a hand that closed, or a blow at nothing.</summary>
    public void Tell(GameEvent what)
    {
        // A worn-out reach is already gone from the rules when this comes.
        (_sinceBlow, _last, _reachedAtBlow) = (0, what, what is HandClosed { WrongSide: false } ? 1 : _reach);
        (_blow.Text, Color color) = what switch
        {
            HandClosed { WrongSide: true } => ("WRONG SIDE! HIS GRIP TIGHTENS", Style.Warm),
            HandClosed => ("TOO LATE! HIS GRIP TIGHTENS", Style.Warm),
            StruckTooSoon => ("TOO SOON! WAIT FOR HIS HAND", Style.Whistle),
            Struck { Kind: DefenseKind.Chili } => ("CHILI IN HIS EYES!", Style.Green),
            Struck { Kind: DefenseKind.Struggle } => ("YOU PUSH IT AWAY", Style.Green),
            _ => ("HIT!", Style.Green),
        };
        _blow.AddThemeColorOverride("font_color", color);
    }

    private static DogShown[] Biting(Shown now) => [.. now.Dogs.Where(d => d.State == DogState.Attacking).OrderByDescending(d => d.HoldsArm).Take(3)];

    private static void Put(Label words, Vector2 middle)
    {
        words.Size = words.GetMinimumSize();
        words.Position = middle - words.Size / 2;
    }

    private static int Way(Side side) => side == Side.Left ? -1 : 1;

    /// <summary>Where he is drawn now.</summary>
    private Rect2 Him
    {
        get
        {
            // He bends nearer as his grip tightens, and starts back when he is hit.
            float back = _last is Struck && _sinceBlow < 0.3 ? 14 * (1 - (float)_sinceBlow / 0.3f) : 0;
            return PlaceOf(Size, (float)((_shown?.Fight?.Grip ?? 0) / 100), new Vector2(8 * Mathf.Sin((float)_time * 1.3f), -back));
        }
    }

    /// <summary>A point of his picture, given from its middle line, on the window.</summary>
    private Vector2 OnHim(Vector2 at, Side side)
    {
        Rect2 him = Him;
        float scale = him.Size.X / SilbonPainter.BustSize.X;
        return him.Position + new Vector2(SilbonPainter.BustSize.X / 2 + Way(side) * at.X, at.Y) * scale;
    }

    /// <summary>The dog that holds his arm is at that arm. The others come from below, each on its own side.</summary>
    private Rect2 DogPlace(DogShown[] biting, int i)
    {
        var size = new Vector2(400, 320);
        Side side = biting[i].Side;
        if (biting[i].HoldsArm)
        {
            Vector2 mouth = OnHim(SilbonPainter.Forearm, side);
            return new Rect2(side == Side.Left ? mouth.X - 350 : mouth.X - 50, mouth.Y - 120, size);
        }

        // A second one on the same side comes from farther up and out.
        bool second = biting.Take(i).Any(d => d.Side == side);
        return new Rect2(side == Side.Left ? 10 : Size.X - 410, Size.Y * (second ? 0.36f : 0.62f), size);
    }

    /// <param name="near">From 0, when he takes hold, to 1, when he has won. He can come nearer still.</param>
    public static Vector2 HisSize(float near) => new Vector2(1180, 885) * (1 + 0.22f * near);

    private static Rect2 PlaceOf(Vector2 window, float near, Vector2 moved)
    {
        Vector2 size = HisSize(near);
        return new Rect2(new Vector2((window.X - size.X) / 2, window.Y * 0.15f) + moved, size);
    }

    /// <summary>Him, large and black before a pale light.</summary>
    /// <param name="picture">With both his arms, or without them.</param>
    public static void DrawHim(Control on, float near, Vector2 moved, string picture = "silbon-reaching")
    {
        Vector2 window = on.Size;
        on.DrawRect(new Rect2(Vector2.Zero, window), new Color(0.015f, 0.025f, 0.07f, 0.45f));
        for (int i = 0; i < 6; i++)
            on.DrawCircle(new Vector2(window.X / 2, window.Y * 0.48f), 560 - i * 55, new Color(0.46f, 0.56f, 0.82f, 0.13f));
        Rect2 at = PlaceOf(window, near, moved);
        on.DrawTextureRect(Space.Picture(picture), at, false);
        // In a tall window there is more of him to see.
        if (at.End.Y < window.Y)
            on.DrawRect(new Rect2(at.GetCenter().X - at.Size.X * 0.081f, at.End.Y - 2, at.Size.X * 0.162f, window.Y - at.End.Y + 2), new Color("#04050c"));
    }

    public override void _Draw()
    {
        if (_shown is not { Fight: { } fight } now)
            return;
        Rect2 him = Him;
        DrawHim(this, (float)(fight.Grip / 100), him.Position - PlaceOf(Size, (float)(fight.Grip / 100), Vector2.Zero).Position, "silbon-bust");
        foreach (Side side in new[] { Side.Left, Side.Right })
            if (side != fight.Reaching && !IsGoingBack(side))
                DrawTextureRect(Space.Picture("silbon-arm"), side == Side.Right ? him : new Rect2(him.Position, new Vector2(-him.Size.X, him.Size.Y)), false);

        DogShown[] biting = Biting(now);
        for (int i = biting.Length - 1; i >= 0; i--)
        {
            Rect2 at = DogPlace(biting, i);
            at.Position -= new Vector2(0, biting[i].IsBiting ? 12 * Math.Abs(Mathf.Sin((float)_time * 6 + i)) : 0);
            DrawTextureRect(Space.Picture(DogPainter.NameOf(biting[i].Look, DogPose.Lunge)), new Rect2(at.Position, new Vector2(biting[i].Side == Side.Right ? -400 : 400, 320)), false);
        }

        if (fight.Reaching is { } reaching)
            DrawHand(reaching, (float)fight.Reach, Far.Lerp(Near, (float)fight.Reach));
        if (_last is not null && _sinceBlow < BackSeconds + 0.1)
            DrawBlow((float)(_sinceBlow / (BackSeconds + 0.1)));
    }

    /// <summary>For a moment after it was struck, or has closed, the hand is still to be seen.</summary>
    private bool IsGoingBack(Side side) => _sinceBlow < BackSeconds && _shown?.Fight?.Reaching is null && SideOfLast == side;

    private Side? SideOfLast => _last switch { Struck blow => blow.Side, HandClosed closed => closed.Side, _ => null };

    private Vector2 HandAt(Side side, float reach)
    {
        Vector2 from = OnHim(SilbonPainter.Shoulder, side) + new Vector2(Way(side) * 90, 120), to = new(Size.X / 2 + Way(side) * Size.X * 0.27f, Size.Y * 0.56f);
        return from.Lerp(to, Mathf.Sqrt(reach));
    }

    /// <summary>His whole arm, from the shoulder to the open hand, with a light around it. The nearer it comes, the larger it is.</summary>
    private void DrawHand(Side side, float reach, Color light)
    {
        Vector2 shoulder = OnHim(SilbonPainter.Shoulder, side), hand = HandAt(side, reach);
        float size = 190 + 400 * reach;
        Vector2[] arm = Canvas.Curve(shoulder, shoulder + new Vector2(Way(side) * 230, 60 + 60 * reach), hand + new Vector2(Way(side) * 0.07f, 0.33f) * size, 18);
        foreach (float wider in new[] { 1f, 0 })
            for (int i = 0; i < arm.Length; i++)
            {
                float thick = Mathf.Lerp(24, size * 0.1f, i / (arm.Length - 1f)) + wider * (4 + size * 0.018f);
                DrawCircle(arm[i], thick, wider > 0 ? light : new Color("#04050c"));
                if (i > 0)
                    DrawLine(arm[i - 1], arm[i], wider > 0 ? light : new Color("#04050c"), thick * 2);
            }

        // It grows out of his shoulder.
        DrawCircle(shoulder, 42, new Color("#04050c"));
        var at = new Rect2(hand - new Vector2(size, size) / 2, new Vector2(side == Side.Right ? size : -size, size));
        DrawTextureRect(Space.Picture("silbon-hand-light"), at, false, light);
        DrawTextureRect(Space.Picture("silbon-hand"), at, false);
    }

    private void DrawBlow(float t)
    {
        float reached = (float)_reachedAtBlow;
        if (SideOfLast is { } back && IsGoingBack(back))
        {
            float gone = (float)(_sinceBlow / BackSeconds);
            bool isHit = _last is Struck;
            // Struck, it goes back. Closed, it comes nearer still.
            DrawHand(back, isHit ? reached * (1 - gone) : Mathf.Lerp(reached, 1.25f, gone), isHit ? Style.Green : Near);
        }

        if (_last is HandClosed && _sinceBlow < 0.3)
            DrawRect(new Rect2(Vector2.Zero, Size), new Color(Near, 0.75f), false, 46);
        Side at = _last switch
        {
            Struck { Side: { } struck } => struck,
            HandClosed { WrongSide: true } closed => closed.Side == Side.Left ? Side.Right : Side.Left,
            StruckTooSoon soon => soon.Side,
            _ => Side.Left,
        };
        var hand = new Vector2(Size.X / 2 + Way(at) * -60, Size.Y);
        Vector2 target = HandAt(at, Math.Max(0.5f, reached));
        var leather = new Color("#f0cf94", 1 - t * 0.5f);
        switch (_last)
        {
            case Struck { Kind: DefenseKind.Chili }:
                for (int i = 0; i < 30; i++)
                    DrawCircle(new Vector2(Size.X / 2, Size.Y * 0.36f) + Vector2.FromAngle(i * 2.4f) * (30 + i * 7) * (0.4f + t), 13 - 6 * t, new Color(i % 3 == 0 ? "#ff9a2e" : "#f03a22", 1 - t * 0.6f));
                break;
            case Struck { Kind: DefenseKind.CatONineTails }:
                for (int i = -4; i <= 4; i++)
                    DrawPolyline(Canvas.Curve(hand, hand.Lerp(target, 0.5f) + new Vector2(i * 44, -60), target + new Vector2(i * 40, Math.Abs(i) * 12), 16), leather, 7, true);
                break;
            case Struck { Kind: DefenseKind.Struggle } or HandClosed { WrongSide: false }:
                break;
            default:
                DrawPolyline(Canvas.Curve(hand, hand.Lerp(target, 0.5f) + new Vector2(-Way(at) * 260 * (1 - t), -120), hand.Lerp(target, Math.Min(1, t * 2 + 0.3f)), 24), leather, 12, true);
                break;
        }
    }

    /// <summary>A large bar with a name, a number and what the end of it means.</summary>
    private sealed partial class Meter : PanelContainer
    {
        private readonly Label _number = Style.Text("", 44, Style.White);
        private readonly ProgressBar _bar = new() { MinValue = 0, MaxValue = 100, ShowPercentage = false, CustomMinimumSize = new Vector2(640, 38) };

        public Meter(string name, string meaning, Color color)
        {
            MouseFilter = MouseFilterEnum.Ignore;
            AddThemeStyleboxOverride("panel", Style.BoxStyle(28, 10));
            var line = new HBoxContainer();
            line.AddThemeConstantOverride("separation", 24);
            Label title = Style.Text(name, 34, Style.White), end = Style.Text(meaning, 26, Style.Pale, false);
            end.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            end.HorizontalAlignment = HorizontalAlignment.Left;
            foreach (Control part in new Control[] { title, end, _number })
                line.AddChild(part);
            _bar.AddThemeStyleboxOverride("fill", Style.Bar(color));
            _bar.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
            AddChild(Style.Column(4, line, _bar));
        }

        public void Show(double value) => (_bar.Value, _number.Text) = (value, $"{Math.Ceiling(value):0}");
    }
}
