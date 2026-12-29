using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>
/// He sits at Juan's door and throws one bone each second into his bag, and says its number. In the fight the same is shown low and small, because it decides the home bonus.
/// </summary>
public partial class DoorCountView : PanelContainer
{
    private readonly BoneThrower _thrower = new();
    private readonly Label _what = Style.Text("HE COUNTS YOUR BONES INTO HIS BAG", 28, Style.White, false);
    private readonly Label _spanish = Style.Text("", 46, Style.Whistle);
    private readonly Label _english = Style.Text("", 32, Style.Whistle, false);
    private readonly Label _left = Style.Text("", 34, Style.White);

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
        VBoxContainer words = Style.Column(2, _what, _spanish, _english, _left);
        words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(words);
        AddChild(row);
    }

    public void Show(int counted, int total, bool isFight, double dt, bool settled)
    {
        _thrower.Pass(isFight, counted != Counted && counted < total + 1, settled ? BoneThrower.InTheAir : dt, counted > 0);
        Counted = counted;
        bool isDone = counted >= total;
        _what.Visible = !isFight;
        _spanish.CustomMinimumSize = new Vector2(isFight ? 470 : 540, 0);
        int size = isFight ? 38 : 46;
        if (_spanish.GetThemeFontSize("font_size") != size)
            _spanish.AddThemeFontSizeOverride("font_size", size);
        Style.Say(_what, isDone ? "HE HAS COUNTED YOUR BONES" : "HE COUNTS YOUR BONES INTO HIS BAG", Style.White);
        Style.Say(_spanish, isDone ? $"ALL {total}" : counted == 0 ? "\u2026" : NumberWords.Spanish(counted).ToUpperInvariant(), Style.Whistle);
        _english.Visible = !isFight || isDone;
        Style.Say(_english, isDone ? "HALF THE HOME BONUS IS LEFT" : counted == 0 ? " " : NumberWords.English(counted), Style.Whistle);
        Style.Say(_left, isDone ? "DRIVE HIM OFF" : isFight && counted > 0 ? $"{NumberWords.English(counted)}: {total - counted} LEFT" : $"{total - counted} LEFT", Style.White);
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

    /// <summary>His dark shape before the moonlit wall. In the fight only his hand and the bag.</summary>
    private sealed partial class BoneThrower : Control
    {
        public const double InTheAir = 0.34;
        private const double FallSeconds = 0.75;
        private static readonly Vector2 PictureSize = new(1024, 800), Hand = new(632, 392), Bag = new(795, 560);
        private static readonly Rect2 All = new(40, 20, 940, 780), Near = new(540, 330, 420, 470);
        private double _since = 99;
        private bool _isFight;

        public override void _Ready()
        {
            MouseFilter = MouseFilterEnum.Ignore;
            ClipContents = true;
        }

        public void Pass(bool isFight, bool isNew, double dt, bool hasCounted)
        {
            _isFight = isFight;
            CustomMinimumSize = isFight ? new Vector2(94, 105) : new Vector2(265, 220);
            _since = isNew && hasCounted ? dt : _since + dt;
            QueueRedraw();
        }

        public override void _Draw()
        {
            Rect2 part = _isFight ? Near : All;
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
