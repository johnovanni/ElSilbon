using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>
/// He sits at Juan's door and throws one bone each second into his bag, and says its number. In one small panel, so that the door itself can be seen (ES-027).
/// In the fight the same is shown, because it decides the home bonus. His courage stands there by itself.
/// </summary>
public partial class DoorCountView(bool isFight) : PanelContainer
{
    private readonly BoneThrower _thrower = new();
    private readonly Label _spanish = Style.Text("", 38, Style.Whistle);
    private readonly Label _english = Style.Text("", 28, Style.Whistle, false);
    private readonly Label _left = Style.Text("", isFight ? 34 : 28, Style.White);
    private readonly Label _courageWord = Style.Text("HIS COURAGE", 24, Style.White);
    private readonly ProgressBar _courage = new() { MinValue = 0, ShowPercentage = false, CustomMinimumSize = new Vector2(190, 20) };

    public double Courage => _courage.Value;

    /// <summary>How many he has thrown in, as it is shown.</summary>
    public int Counted { get; private set; }

    public string Words => $"{_spanish.Text} {_english.Text} {_left.Text}";

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style.BoxStyle(20, 8));
        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 26);
        _thrower.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(_thrower);
        HBoxContainer number = Row(14, _spanish, _english), below = Row(16, _left, _courageWord, _courage);
        number.CustomMinimumSize = new Vector2(isFight ? 470 : 500, 0);
        (_courageWord.Visible, _courage.Visible) = (!isFight, !isFight);
        _courage.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        _courage.AddThemeStyleboxOverride("fill", Style.Bar(new Color("#5cb8d6")));
        _courage.AddThemeStyleboxOverride("background", Style.Bar(new Color("#26345a")));
        VBoxContainer words = Style.Column(2, number, below);
        words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(words);
        AddChild(row);
    }

    private static HBoxContainer Row(int gap, params Control[] parts)
    {
        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore, Alignment = BoxContainer.AlignmentMode.Center };
        row.AddThemeConstantOverride("separation", gap);
        foreach (Control part in parts)
            row.AddChild(part);
        return row;
    }

    public void Show(int counted, int total, (double Now, double Most) courage, double dt, bool settled)
    {
        _thrower.Pass(counted != Counted && counted < total + 1, settled ? BoneThrower.InTheAir : dt, counted > 0);
        Counted = counted;
        bool isDone = counted >= total;
        (_courage.MaxValue, _courage.Value) = (courage.Most, courage.Now);
        Style.Say(_spanish, isDone ? $"ALL {total}" : counted == 0 ? "\u2026" : NumberWords.Spanish(counted).ToUpperInvariant(), Style.Whistle);
        _english.Visible = isDone || (counted > 0 && !isFight);
        Style.Say(_english, isDone ? "HALF THE BONUS IS LEFT" : NumberWords.English(counted), Style.Whistle);
        Style.Say(_left, isDone ? isFight ? "DRIVE HIM OFF" : "COUNTED" : isFight && counted > 0 ? $"{NumberWords.English(counted)}: {total - counted} LEFT" : $"{total - counted} LEFT", Style.White);
    }

    /// <summary>One bone, as in all pictures of his bag.</summary>
    public static void DrawBone(CanvasItem on, Vector2 middle, float angle, float scale, Color color)
    {
        Vector2 half = Vector2.FromAngle(angle) * 36 * scale;
        on.DrawLine(middle - half, middle + half, color, 13 * scale, true);
        foreach (Vector2 end in new[] { middle - half, middle + half })
            foreach (int side in new[] { -1, 1 })
                on.DrawCircle(end + half.Normalized().Orthogonal() * (8 * side * scale), 10 * scale, color);
    }

    /// <summary>His hand and the bag before the moonlit wall. He himself is at the door, to be seen there.</summary>
    private sealed partial class BoneThrower : Control
    {
        public const double InTheAir = 0.34;
        private const double FallSeconds = 0.75;
        private static readonly Vector2 PictureSize = new(1024, 800), Hand = new(632, 392), Bag = new(795, 560);
        private static readonly Rect2 Near = new(540, 330, 420, 470);
        private double _since = 99;
        public override void _Ready()
        {
            MouseFilter = MouseFilterEnum.Ignore;
            ClipContents = true;
        }

        public void Pass(bool isNew, double dt, bool hasCounted)
        {
            CustomMinimumSize = new Vector2(94, 105);
            _since = isNew && hasCounted ? dt : _since + dt;
            QueueRedraw();
        }

        public override void _Draw()
        {
            Rect2 part = Near;
            float scale = Math.Min(Size.X / part.Size.X, Size.Y / part.Size.Y);
            DrawRect(new Rect2(Vector2.Zero, Size), new Color("#7d92c4"));
            DrawRect(new Rect2(0, Size.Y * 0.9f, Size.X, Size.Y * 0.1f), new Color("#4a5c8c"));
            Vector2 At(Vector2 inPicture) => (inPicture - part.Position) * scale;
            DrawTextureRect(Space.Picture("silbon-sitting"), new Rect2(At(Vector2.Zero), PictureSize * scale), false);
            if (_since >= FallSeconds)
                return;
            float t = (float)(_since / FallSeconds);
            Vector2 over = (Hand + Bag) / 2 + new Vector2(20, -230);
            Vector2 bone = Hand.Lerp(over, t).Lerp(over.Lerp(Bag, t), t);
            DrawBone(this, At(bone), 0.5f + t * 5, scale * 1.5f, new Color("#f3f1dc"));
        }
    }
}
