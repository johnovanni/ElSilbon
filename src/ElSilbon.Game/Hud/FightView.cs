using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>
/// He holds Juan, and the view fills with him. Two bars, his swinging sack, the marked ring, and what can be done now. Nothing here is blurred or fades.
/// </summary>
public partial class FightView : Control
{
    private const float Rope = 500;
    private const float RingRadius = 152;
    private const double SwingDegrees = 50;
    private const double BlowSeconds = 0.8;
    private readonly Meter _grip = new("HIS GRIP ON YOU", "At 100 he has you", new Color("#e4572e"));
    private readonly Meter _courage = new("HIS COURAGE", "At 0 he runs", new Color("#5cb8d6"));
    private readonly Label _act = Style.Text("", 44, Style.Whistle);
    private readonly Label _ways = Style.Text("", 30, Style.White);
    private readonly ProgressBar _ready = new() { MinValue = 0, MaxValue = 1, ShowPercentage = false, CustomMinimumSize = new Vector2(620, 16) };
    private readonly Label _now = Style.Loose("NOW!", 64, Style.Green);
    private readonly Label _blow = Style.Loose("", 72, Style.Whistle);
    private readonly Label[] _names = [.. Enumerable.Range(0, 3).Select(_ => Style.Loose("", 32, Style.Green))];
    private Texture2D _sack = null!;
    private Shown? _shown;
    private double _sinceBlow = 99, _time;
    private DefenseKind _last;
    private bool _wasDouble;

    /// <summary>What the last blow did, in words.</summary>
    public string Blow => _blow.Visible ? _blow.Text : "";

    public bool SaysNow => Visible && _now.Visible;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _sack = Space.Picture("silbon-sack");
        var bars = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        bars.AddThemeConstantOverride("separation", 60);
        bars.AddChild(_grip);
        bars.AddChild(_courage);
        AddChild(bars);
        Style.Pin(bars, LayoutPreset.CenterTop, 36);
        _ready.AddThemeStyleboxOverride("fill", Style.Bar(Style.Green));
        _ready.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
        _ready.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        PanelContainer box = Style.Box(40, 12);
        box.AddChild(Style.Column(8, _act, _ready, _ways));
        AddChild(Style.Holder(LayoutPreset.CenterBottom, 24, 0, box));
        foreach (Label words in _names.Append(_now).Append(_blow))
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
        Belongings have = now.Belongings;
        _grip.Show(fight.Grip);
        _courage.Show(fight.Courage);
        _ready.Value = fight.Readiness;
        Style.Say(_act, have.InHand switch
        {
            DefenseKind.Whip => "SPACE:  STRIKE WHEN THE SACK IS IN THE RING",
            DefenseKind.CatONineTails => $"SPACE:  STRIKE  (CAT-O'-NINE-TAILS, {have.CatStrikes} LEFT)",
            _ => "SPACE:  STRUGGLE",
        }, fight.Readiness >= 1 ? Style.Whistle : Style.Pale);
        bool cat = have.InHand == DefenseKind.CatONineTails;
        _ways.Text = string.Join("          ", new[]
        {
            have.Chili > 0 ? $"3:  THROW CHILI ({have.Chili})" : null,
            cat && have.HasWhip ? "1:  TAKE THE WHIP" : null,
            !cat && have.CatStrikes > 0 ? "2:  TAKE THE CAT-O'-NINE-TAILS" : null,
        }.Where(w => w is not null));
        _ways.Visible = _ways.Text != "";
        _now.Visible = have.InHand == DefenseKind.Whip && CountsDouble(fight);
        _blow.Visible = _sinceBlow < BlowSeconds;
        Put(_now, Ring + new Vector2(0, RingRadius + 46));
        Put(_blow, new Vector2(Size.X / 2, Size.Y * 0.72f));
        DogShown[] biting = Biting(now);
        for (int i = 0; i < _names.Length; i++)
        {
            _names[i].Visible = i < biting.Length;
            if (i >= biting.Length)
                continue;
            _names[i].Text = $"{biting[i].Name} {(biting[i].IsBiting ? "HOLDS HIM" : "ATTACKS")}";
            Put(_names[i], DogPlace(i) + new Vector2(200, -24));
        }

        QueueRedraw();
    }

    /// <summary>Only when a strike would really count double: not while the arm is still busy.</summary>
    private static bool CountsDouble(FightShown fight) => fight is { IsInRing: true, Readiness: >= 1 };

    public void Struck(Struck blow)
    {
        (_sinceBlow, _last, _wasDouble) = (0, blow.Kind, blow.IsTimed);
        _blow.Text = blow.IsTimed ? "DOUBLE HIT!" : blow.Kind switch
        {
            DefenseKind.Struggle => "YOU STRUGGLE",
            DefenseKind.Chili => "CHILI IN HIS FACE!",
            _ => "HIT",
        };
        _blow.AddThemeColorOverride("font_color", blow.IsTimed ? Style.Green : Style.Whistle);
    }

    private static DogShown[] Biting(Shown now) => [.. now.Dogs.Where(d => d.State == DogState.Attacking).Take(3)];

    private static void Put(Label words, Vector2 middle)
    {
        words.Size = words.GetMinimumSize();
        words.Position = middle - words.Size / 2;
    }

    private Vector2 Pivot => new(Size.X / 2, 130);

    private Vector2 SackAt(double swing)
    {
        double angle = Mathf.DegToRad(SwingDegrees * swing);
        return Pivot + new Vector2((float)Math.Sin(angle), (float)Math.Cos(angle)) * Rope;
    }

    /// <summary>The sack's middle is inside the ring just when a strike counts double.</summary>
    private Vector2 Ring => SackAt(0.88);

    private Vector2 DogPlace(int i) => i switch { 0 => new(30, Size.Y * 0.52f), 1 => new(Size.X - 430, Size.Y * 0.56f), _ => new(300, Size.Y * 0.62f) };

    /// <param name="near">From 0, when he takes hold, to 1, when he has won. He can come nearer still.</param>
    public static Vector2 HisSize(float near) => new Vector2(1180, 885) * (1 + 0.22f * near);

    /// <summary>Him, large and black before a pale light.</summary>
    public static void DrawHim(Control on, float near, Vector2 moved)
    {
        Vector2 window = on.Size, size = HisSize(near);
        on.DrawRect(new Rect2(Vector2.Zero, window), new Color(0.015f, 0.025f, 0.07f, 0.45f));
        for (int i = 0; i < 6; i++)
            on.DrawCircle(new Vector2(window.X / 2, window.Y * 0.48f), 560 - i * 55, new Color(0.46f, 0.56f, 0.82f, 0.13f));
        var at = new Rect2(new Vector2((window.X - size.X) / 2, window.Y * 0.15f) + moved, size);
        on.DrawTextureRect(Space.Picture("silbon-reaching"), at, false);
        // In a tall window there is more of him to see.
        if (at.End.Y < window.Y)
            on.DrawRect(new Rect2(at.GetCenter().X - size.X * 0.081f, at.End.Y - 2, size.X * 0.162f, window.Y - at.End.Y + 2), new Color("#04050c"));
    }

    public override void _Draw()
    {
        if (_shown is not { Fight: { } fight } now)
            return;
        // He bends nearer as his grip tightens, and starts back when he is hit.
        float back = _sinceBlow < 0.3 ? 14 * (1 - (float)_sinceBlow / 0.3f) : 0;
        DrawHim(this, (float)(fight.Grip / 100), new Vector2(8 * Mathf.Sin((float)_time * 1.3f), -back));

        Vector2 sack = SackAt(fight.SackSwing);
        DrawLine(Pivot, sack - (sack - Pivot).Normalized() * 100, new Color("#8fa6d8"), 10, true);
        DrawSetTransform(sack, (float)(-SwingDegrees * fight.SackSwing * Math.PI / 180));
        DrawTextureRect(_sack, new Rect2(-105, -120, 210, 210), false);
        DrawSetTransform(Vector2.Zero);
        if (now.Belongings.InHand == DefenseKind.Whip)
        {
            bool doubled = CountsDouble(fight);
            DrawArc(Ring, RingRadius, 0, Mathf.Tau, 64, new Color(Style.Dark, 0.9f), doubled ? 28 : 18, true);
            DrawArc(Ring, RingRadius, 0, Mathf.Tau, 64, doubled ? Style.Green : Style.Edge, doubled ? 18 : 9, true);
        }

        DogShown[] biting = Biting(now);
        for (int i = 0; i < biting.Length; i++)
        {
            Vector2 at = DogPlace(i) - new Vector2(0, biting[i].IsBiting ? 12 * Math.Abs(Mathf.Sin((float)_time * 6 + i)) : 0);
            DrawTextureRect(Space.Picture(DogPainter.NameOf(biting[i].Look, DogPose.Lunge)), new Rect2(at, new Vector2(i == 1 ? -400 : 400, 320)), false);
        }

        if (_sinceBlow < 0.28)
            DrawBlow(sack, (float)_sinceBlow / 0.28f);
    }

    private void DrawBlow(Vector2 sack, float t)
    {
        var hand = new Vector2(Size.X / 2 - 120, Size.Y);
        Vector2 target = _wasDouble ? sack : new Vector2(Size.X / 2, Size.Y * 0.5f);
        var leather = new Color("#f0cf94", 1 - t * 0.5f);
        switch (_last)
        {
            case DefenseKind.Whip:
                DrawPolyline(Canvas.Curve(hand, hand.Lerp(target, 0.5f) + new Vector2(-260 * (1 - t), -120), hand.Lerp(target, Math.Min(1, t * 2 + 0.3f)), 24), leather, 12, true);
                break;
            case DefenseKind.CatONineTails:
                for (int i = -4; i <= 4; i++)
                    DrawPolyline(Canvas.Curve(hand, hand.Lerp(target, 0.5f) + new Vector2(i * 44, -60), target + new Vector2(i * 40, Math.Abs(i) * 12), 16), leather, 7, true);
                break;
            case DefenseKind.Chili:
                for (int i = 0; i < 30; i++)
                    DrawCircle(new Vector2(Size.X / 2, Size.Y * 0.36f) + Vector2.FromAngle(i * 2.4f) * (30 + i * 7) * (0.4f + t), 13 - 6 * t, new Color(i % 3 == 0 ? "#ff9a2e" : "#f03a22", 1 - t * 0.6f));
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
