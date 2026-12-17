using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;
using Side = ElSilbon.Core.Side;

namespace ElSilbon.Game.Hud;

/// <summary>
/// He holds Juan, and the view fills with him. Two bars, his attacks, and what can be done now. What must be answered is lit. Nothing here is blurred or fades.
/// </summary>
public partial class FightView : Control
{
    private const double BlowSeconds = 0.9;
    private const double BackSeconds = 0.22;
    private const double DuckSeconds = 0.5;
    private static readonly Color Far = new("#ffd27a"), Near = new("#ff6a3c"), Dark = new("#51618f"), Black = new("#04050c");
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

    /// <summary>What the screen says to do, with its arrow.</summary>
    public string Where => Visible && _where.Visible ? _where.Text : "";

    /// <summary>The line at the bottom.</summary>
    public string Act => _act.Text;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _pictures = [.. new[] { "silbon-bust", "silbon-arm", "silbon-hand", "silbon-hand-light", "silbon-sack", "silbon-sack-light", "silbon-reaching", "silbon-sitting" }.Select(Space.Picture)];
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
        _courage.Show(fight.Courage, fight.CourageMost);
        _left.Value = fight.Attack?.Wanted is null ? 0 : 1 - fight.Reach;
        (string arrow, string act) = fight.Attack switch
        {
            { Kind: AttackKind.Trick, IsFirst: true } => ("WAIT", "A DARK HAND IS A TRICK. DO NOTHING"),
            { Wanted: Answer.StrikeLeft } => ("← LEFT", "STRIKE LEFT:   ←  OR  A"),
            { Wanted: Answer.StrikeRight } => ("RIGHT →", "STRIKE RIGHT:   →  OR  D"),
            { Wanted: Answer.Duck } => ("↓ DUCK", "HIS BAG OF BONES! DUCK:   ↓  OR  S"),
            { Wanted: Answer.Push } => ("↑ PUSH", "BOTH HANDS! PUSH:   ↑  OR  W"),
            _ when fight.IsBlinded => ("", "HE CAN'T SEE. HE IS SLOW"),
            _ => ("", "WATCH FOR WHAT LIGHTS UP"),
        };
        Style.Say(_act, act, arrow == "" ? Style.Pale : Style.Whistle);
        bool pole = have.InHand == DefenseKind.Garrocha;
        _ways.Text = string.Join("          ", new[]
        {
            pole ? $"GARROCHA: {have.GarrochaStrikes} LEFT" : null,
            have.Chili > 0 ? $"3:  THROW CHILI ({have.Chili})" : null,
            now.Dogs.Count(d => d is { State: DogState.Following, IsTired: false }) is > 0 and var ready ? $"F:  SEND THE DOGS ({ready})" : null,
            pole && have.HasWhip ? "1:  TAKE THE WHIP" : null,
            !pole && have.GarrochaStrikes > 0 ? "2:  TAKE THE GARROCHA (CATTLE POLE)" : null,
        }.Where(w => w is not null));
        _ways.Visible = _ways.Text != "";
        _where.Visible = arrow != "";
        _where.Text = arrow;
        Put(_where, fight.Attack switch
        {
            { Wanted: Answer.Duck } => new Vector2(Size.X / 2, Size.Y * 0.6f),
            { Wanted: Answer.Push } => new Vector2(Size.X / 2, Size.Y * 0.47f),
            { } one => new Vector2(Size.X / 2 + Way(one.Side) * Size.X * 0.4f, Size.Y * 0.24f),
            _ => default,
        });
        _blow.Visible = _sinceBlow < BlowSeconds;
        Put(_blow, new Vector2(Size.X / 2, Size.Y * 0.7f));
        DogShown[] biting = Biting(now);
        for (int i = 0; i < _names.Length; i++)
        {
            _names[i].Visible = i < biting.Length;
            if (i >= biting.Length)
                continue;
            _names[i].Text = $"{biting[i].Name} {(biting[i] is { HoldsArm: true } ? "HANGS ON HIS ARM" : biting[i].IsBiting ? "BITES HIM" : "ATTACKS")}";
            Rect2 at = DogPlace(biting, i);
            Put(_names[i], new Vector2(Math.Clamp(at.GetCenter().X, 210, Size.X - 210), HangsInside(biting[i]) ? at.End.Y - 60 : at.Position.Y - 22));
        }

        QueueRedraw();
    }

    /// <summary>Something Juan did, or something he did not do in time.</summary>
    public void Tell(GameEvent what)
    {
        // A worn-out reach is already gone from the rules when this comes.
        (_sinceBlow, _last, _reachedAtBlow) = (0, what, what is AttackLanded { Given: null } ? 1 : _reach);
        (_blow.Text, Color color) = what switch
        {
            AttackLanded => (what.Caption!, Style.Warm),
            StruckTooSoon => (what.Caption!, Style.Whistle),
            Escaped => (what.Caption!, Style.Green),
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

    /// <summary>How much larger than life he is, because of what Juan has drunk.</summary>
    private float Grown => (float)((_shown?.Drunk ?? 0) / Drunkenness.Most);

    /// <summary>The part of the window's height that he fills.</summary>
    public float HisShare => Him.Size.Y / Size.Y;

    /// <summary>Where he is drawn now.</summary>
    private Rect2 Him
    {
        get
        {
            // He bends nearer as his grip tightens, and starts back when he is hit.
            // When Juan ducks, all of him goes up.
            float moved = _last switch
            {
                Struck when _sinceBlow < 0.3 => -14 * (1 - (float)_sinceBlow / 0.3f),
                Escaped { Attack.Kind: AttackKind.Sack } when _sinceBlow < DuckSeconds => -150 * Mathf.Sin(Mathf.Pi * (float)(_sinceBlow / DuckSeconds)),
                _ => 0,
            };
            // Pushed, he is farther away for a moment.
            float near = (float)((_shown?.Fight?.Grip ?? 0) / 100);
            if (_last is Escaped { Attack.Kind: AttackKind.BothHands } && _sinceBlow < DuckSeconds)
                near -= 1.2f * Mathf.Sin(Mathf.Pi * (float)(_sinceBlow / DuckSeconds));
            return PlaceOf(Size, near, new Vector2(8 * Mathf.Sin((float)_time * 1.3f), moved), Grown);
        }
    }

    /// <summary>A point of his picture, given from its middle line, on the window.</summary>
    private Vector2 OnHim(Vector2 at, Side side)
    {
        Rect2 him = Him;
        float scale = him.Size.X / SilbonPainter.BustSize.X;
        return him.Position + new Vector2(SilbonPainter.BustSize.X / 2 + Way(side) * at.X, at.Y) * scale;
    }

    /// <summary>While the arm it hangs on to reaches for Juan, the dog is on the inner side of it, where the large hand doesn't hide it.</summary>
    private bool HangsInside(DogShown dog) =>
        dog.HoldsArm && _shown?.Fight?.Attack is { Kind: not AttackKind.Sack } attack && attack.Uses(dog.Side);

    /// <summary>The dog that holds his arm is at that arm. The others come from below, each on its own side.</summary>
    private Rect2 DogPlace(DogShown[] biting, int i)
    {
        var size = new Vector2(400, 320);
        Side side = biting[i].Side;
        if (biting[i].HoldsArm)
        {
            // It stays on it, wherever he moves it.
            Vector2 shoulder = OnHim(SilbonPainter.Shoulder, side);
            if (HangsInside(biting[i]))
            {
                Vector2 arm = shoulder.Lerp(HandAt(side, (float)_shown!.Fight!.Reach), 0.45f) + new Vector2(0, 45);
                return new Rect2(side == Side.Left ? arm.X - 50 : arm.X - 350, arm.Y - 100, size);
            }

            Vector2 mouth = _shown?.Fight?.Attack is { Kind: AttackKind.Sack } attack && attack.Side == side ? shoulder + new Vector2(Way(side) * 190, 10) : OnHim(SilbonPainter.Forearm, side);
            // However large he has grown, the dog on his arm stays in sight.
            return new Rect2(Math.Clamp(side == Side.Left ? mouth.X - 350 : mouth.X - 50, -40, Size.X - size.X + 40), Math.Clamp(mouth.Y - 120, Size.Y * 0.2f, Size.Y - size.Y), size);
        }

        // A second one on the same side comes from farther up and out.
        bool second = biting.Take(i).Any(d => d.Side == side);
        return new Rect2(side == Side.Left ? 10 : Size.X - 410, Size.Y * (second ? 0.36f : 0.62f), size);
    }

    /// <param name="near">From 0, when he takes hold, to 1, when he has won. He can come nearer still.</param>
    /// <param name="grown">From 0, when Juan is sober, to 1, when he has drunk all he can.</param>
    public static Vector2 HisSize(float near, float grown = 0) => new Vector2(1180, 885) * (1 + 0.22f * near) * (1 + 0.5f * grown);

    private static Rect2 PlaceOf(Vector2 window, float near, Vector2 moved, float grown)
    {
        Vector2 size = HisSize(near, grown);
        return new Rect2(new Vector2((window.X - size.X) / 2, window.Y * (0.15f - 0.03f * grown)) + moved, size);
    }

    /// <summary>Him, large and black before a pale light.</summary>
    public static void DrawHim(Control on, float near, Vector2 moved, float grown = 0) => DrawHim(on, PlaceOf(on.Size, near, moved, grown), "silbon-reaching");

    private static void DrawHim(Control on, Rect2 at, string picture)
    {
        Vector2 window = on.Size;
        on.DrawRect(new Rect2(Vector2.Zero, window), new Color(0.015f, 0.025f, 0.07f, 0.45f));
        for (int i = 0; i < 6; i++)
            on.DrawCircle(new Vector2(window.X / 2, window.Y * 0.48f), 560 - i * 55, new Color(0.46f, 0.56f, 0.82f, 0.13f));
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
        DrawHim(this, him, "silbon-bust");
        foreach (Side side in new[] { Side.Left, Side.Right })
            if (fight.Attack?.Uses(side) != true && !IsGoingBack(side))
                DrawTextureRect(Space.Picture("silbon-arm"), side == Side.Right ? him : new Rect2(him.Position, new Vector2(-him.Size.X, him.Size.Y)), false);

        DogShown[] biting = Biting(now);
        for (int i = biting.Length - 1; i >= 0; i--)
            if (!HangsInside(biting[i]))
                DrawDog(biting, i);
        if (fight.Attack is { } attack)
            DrawAttack(attack, (float)fight.Reach, Far.Lerp(Near, (float)fight.Reach));
        if (biting.Length > 0 && HangsInside(biting[0]))
            DrawDog(biting, 0);
        if (_last is not null && _sinceBlow < BackSeconds + 0.1)
            DrawBlow((float)(_sinceBlow / (BackSeconds + 0.1)));
    }

    private void DrawDog(DogShown[] biting, int i)
    {
        Rect2 at = DogPlace(biting, i);
        at.Position -= new Vector2(0, biting[i].IsBiting ? 12 * Math.Abs(Mathf.Sin((float)_time * 6 + i)) : 0);
        bool looksLeft = biting[i].Side == Side.Right != HangsInside(biting[i]);
        DrawTextureRect(Space.Picture(DogPainter.NameOf(biting[i].Look, DogPose.Lunge)), new Rect2(at.Position, new Vector2(looksLeft ? -400 : 400, 320)), false);
    }

    /// <summary>For a moment after it was answered, or has come through, the attack is still to be seen.</summary>
    private bool IsGoingBack(Side side) => _sinceBlow < BackSeconds && _shown?.Fight?.Attack is null && LastAttack?.Uses(side) == true;

    private Attack? LastAttack => _last switch
    {
        Struck { Side: { } side } => new Attack(AttackKind.Hand, side),
        Escaped escaped => escaped.Attack,
        AttackLanded landed => landed.Attack,
        _ => null,
    };

    /// <param name="reach">From 0 to 1, and a little more when it has come through.</param>
    private void DrawAttack(Attack attack, float reach, Color light)
    {
        switch (attack.Kind)
        {
            case AttackKind.Sack:
                DrawSack(attack.Side, reach, light);
                break;
            case AttackKind.BothHands:
                DrawHand(Side.Left, reach, light);
                DrawHand(Side.Right, reach, light);
                break;
            case AttackKind.Trick:
                // It comes half the way, and goes back.
                DrawHand(attack.Side, 0.55f * Mathf.Sin(Mathf.Pi * Math.Min(1, reach)), Dark);
                break;
            default:
                DrawHand(attack.Side, reach, light);
                break;
        }
    }

    /// <summary>He swings it up and back, and then round at the height of Juan's head.</summary>
    private void DrawSack(Side side, float reach, Color light)
    {
        int way = Way(side);
        Vector2 shoulder = OnHim(SilbonPainter.Shoulder, side), fist = shoulder + new Vector2(way * 250, -170 - 60 * reach);
        DrawLimb(Canvas.Curve(shoulder, shoulder + new Vector2(way * 210, 40), fist, 14), 24, 40, light, 5);
        DrawCircle(shoulder, 42, Black);
        DrawCircle(fist, 56, light);
        DrawCircle(fist, 49, Black);
        // Back and up for the first half, and then round, larger and larger, at the height of Juan's eyes.
        float back = Mathf.Sin(Math.Min(1, reach / 0.5f) * Mathf.Pi / 2), round = Mathf.Clamp((reach - 0.5f) / 0.5f, 0, 1.6f);
        Vector2 hangs = new(way * Size.X * 0.27f, Size.Y * 0.47f), drawn = new(way * Size.X * 0.4f, Size.Y * 0.34f), comes = new(way * Size.X * 0.02f, Size.Y * 0.44f);
        Vector2 sack = new Vector2(Size.X / 2, 0) + hangs.Lerp(drawn, back) + (comes - drawn) * round * round;
        float size = 230 + 70 * back + 330 * round * round, angle = (sack - fist).AngleTo(Vector2.Down);
        DrawLine(fist, sack, light, 20, true);
        DrawLine(fist, sack, Black, 11, true);
        DrawSetTransform(sack, -angle);
        var at = new Rect2(-size / 2, -size / 2, size, size * 536 / 512);
        DrawTextureRect(Space.Picture("silbon-sack-light"), at, false, light);
        DrawTextureRect(Space.Picture("silbon-sack"), at, false);
        DrawSetTransform(Vector2.Zero);
    }

    /// <summary>An arm that gets thicker toward its end, with a light around it.</summary>
    private void DrawLimb(Vector2[] arm, float from, float to, Color light, float edge)
    {
        foreach (bool isLight in new[] { true, false })
            for (int i = 0; i < arm.Length; i++)
            {
                float thick = Mathf.Lerp(from, to, i / (arm.Length - 1f)) + (isLight ? edge : 0);
                DrawCircle(arm[i], thick, isLight ? light : Black);
                if (i > 0)
                    DrawLine(arm[i - 1], arm[i], isLight ? light : Black, thick * 2);
            }
    }

    private Vector2 HandAt(Side side, float reach)
    {
        Vector2 from = OnHim(SilbonPainter.Shoulder, side) + new Vector2(Way(side) * 90, 120), to = new(Size.X / 2 + Way(side) * Size.X * 0.27f, Size.Y * 0.56f);
        return from.Lerp(to, Mathf.Sqrt(reach));
    }

    /// <summary>His whole arm, from the shoulder to the open hand, with a light around it. The nearer it comes, the larger it is.</summary>
    private void DrawHand(Side side, float reach, Color light)
    {
        Vector2 shoulder = OnHim(SilbonPainter.Shoulder, side), hand = HandAt(side, reach);
        float size = (190 + 400 * reach) * (1 + 0.15f * Grown);
        Vector2[] arm = Canvas.Curve(shoulder, shoulder + new Vector2(Way(side) * 230, 60 + 60 * reach), hand + new Vector2(Way(side) * 0.07f, 0.33f) * size, 18);
        DrawLimb(arm, 24, size * 0.1f, light, 4 + size * 0.018f);

        // It grows out of his shoulder.
        DrawCircle(shoulder, 42, Black);
        var at = new Rect2(hand - new Vector2(size, size) / 2, new Vector2(side == Side.Right ? size : -size, size));
        DrawTextureRect(Space.Picture("silbon-hand-light"), at, false, light);
        DrawTextureRect(Space.Picture("silbon-hand"), at, false);
    }

    private void DrawBlow(float t)
    {
        float reached = (float)_reachedAtBlow;
        if (LastAttack is { } attack && IsGoingBack(attack.Side))
        {
            float gone = (float)(_sinceBlow / BackSeconds);
            bool isGood = _last is Struck or Escaped;
            // Struck, a hand goes back. The sack that missed swings on, and whatever comes through comes nearer still.
            DrawAttack(attack, isGood && attack.Kind != AttackKind.Sack ? reached * (1 - gone) : Mathf.Lerp(reached, 1.25f, gone), isGood ? Style.Green : Near);
        }

        if (_last is AttackLanded && _sinceBlow < 0.3)
            DrawRect(new Rect2(Vector2.Zero, Size), new Color(Near, 0.75f), false, 46);
        // Only a blow shows the whip.
        Side? struckAt = _last switch
        {
            Struck { Side: { } side } => side,
            AttackLanded { Given: Answer.StrikeLeft } => Side.Left,
            AttackLanded { Given: Answer.StrikeRight } => Side.Right,
            StruckTooSoon { Answer: Answer.StrikeLeft } => Side.Left,
            StruckTooSoon { Answer: Answer.StrikeRight } => Side.Right,
            _ => null,
        };
        Side at = struckAt ?? Side.Left;
        var hand = new Vector2(Size.X / 2 + Way(at) * -60, Size.Y);
        Vector2 target = HandAt(at, Math.Max(0.5f, reached));
        var leather = new Color("#f0cf94", 1 - t * 0.5f);
        switch (_last)
        {
            case Struck { Kind: DefenseKind.Chili }:
                for (int i = 0; i < 30; i++)
                    DrawCircle(new Vector2(Size.X / 2, Size.Y * 0.36f) + Vector2.FromAngle(i * 2.4f) * (30 + i * 7) * (0.4f + t), 13 - 6 * t, new Color(i % 3 == 0 ? "#ff9a2e" : "#f03a22", 1 - t * 0.6f));
                break;
            case Struck { Kind: DefenseKind.Garrocha }:
                // A straight thrust, and back.
                Vector2 point = hand.Lerp(target, 0.35f + 0.65f * Mathf.Sin(Mathf.Pi * Math.Min(1, t * 1.4f)));
                DrawLine(hand, point, new Color("#6d4c34", 1 - t * 0.4f), 22, true);
                DrawLine(hand, point, leather, 13, true);
                DrawCircle(point, 13, new Color("#c8cfe4", 1 - t * 0.4f));
                break;
            case Struck { Kind: DefenseKind.Struggle }:
                break;
            default:
                if (struckAt is null)
                    break;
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

        public void Show(double value, double most = 100) => (_bar.MaxValue, _bar.Value, _number.Text) = (most, value, $"{Math.Ceiling(value):0}");
    }
}
