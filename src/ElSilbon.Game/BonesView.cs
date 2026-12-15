using ElSilbon.Game.Hud;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Before the moon he sits and counts Juan's bones into his sack. Only dark shapes, and no blood.</summary>
public partial class BonesView : Control
{
    public const double Seconds = 8;
    private const double FirstAt = 0.9, Every = 0.62;
    private const float PictureWide = 1024, PictureHigh = 800;
    private static readonly string[] Numbers =
        ["uno: one", "dos: two", "tres: three", "cuatro: four", "cinco: five", "seis: six", "siete: seven", "ocho: eight", "nueve: nine", "diez: ten"];

    private readonly Label _head = Style.Loose("HE COUNTS YOUR BONES INTO HIS SACK", 52, Style.Whistle);
    private readonly Label _number = Style.Loose("", 60, Style.White);
    private readonly Label _skip = Style.Loose("Space: go on", 30, Style.Pale, false);
    private double _time;

    /// <summary>How many he has counted.</summary>
    public int Counted => Math.Clamp((int)Math.Floor((_time - FirstAt) / Every) + 1, 0, Numbers.Length);

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_head);
        AddChild(_number);
        AddChild(_skip);
        Style.Pin(_head, LayoutPreset.CenterTop, 50);
        Style.Pin(_number, LayoutPreset.CenterBottom, 110);
        Style.Pin(_skip, LayoutPreset.CenterBottom, 34);
    }

    public void Show(double time)
    {
        _time = time;
        _number.Text = Counted == 0 ? " " : Numbers[Counted - 1];
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), new Color("#0a1434"));
        var middle = new Vector2(Size.X / 2, Size.Y * 0.47f);
        for (int i = 0; i < 5; i++)
            DrawCircle(middle, 470 - i * 18, new Color(0.73f, 0.78f, 0.9f, 0.1f));
        DrawCircle(middle, 380, new Color("#f3f1dc"));
        DrawCircle(middle + new Vector2(-170, -150), 60, new Color(0.77f, 0.78f, 0.75f, 0.5f));
        DrawCircle(middle + new Vector2(210, 90), 44, new Color(0.77f, 0.78f, 0.75f, 0.5f));
        var black = new Color("#04050c");
        float ground = Size.Y * 0.76f;
        DrawColoredPolygon([.. Canvas.Curve(new(0, ground + 30), new(Size.X / 2, ground - 40), new(Size.X, ground + 24), 24), new(Size.X, Size.Y), new(0, Size.Y)], black);
        const float scale = 0.72f;
        Vector2 at = new(Size.X / 2 - PictureWide * scale * 0.5f, ground + 8 - PictureHigh * scale);
        DrawTextureRect(Space.Picture("silbon-sitting"), new Rect2(at, new Vector2(PictureWide, PictureHigh) * scale), false);

        // Juan's straw hat, left where it fell.
        var hat = new Vector2(Size.X / 2 + 480, ground + 26);
        DrawColoredPolygon([.. Canvas.Curve(hat + new Vector2(-44, 0), hat + new Vector2(0, -78), hat + new Vector2(44, 0))], new Color("#b79a5c"));
        DrawSetTransform(hat, 0, new Vector2(1, 0.2f));
        DrawCircle(Vector2.Zero, 92, new Color("#d8bd7c"));
        DrawSetTransform(Vector2.Zero);

        // One bone at a time goes from his hand into the sack.
        if (_time < FirstAt || _time > FirstAt + Every * Numbers.Length)
            return;
        float t = (float)((_time - FirstAt) / Every % 1);
        Vector2 from = at + new Vector2(632, 392) * scale, to = at + new Vector2(795, 560) * scale, over = (from + to) / 2 + new Vector2(0, -150);
        Vector2 bone = from.Lerp(over, t).Lerp(over.Lerp(to, t), t), half = Vector2.FromAngle(0.5f + t * 4) * 36;
        var pale = new Color("#8d8f78");
        DrawLine(bone - half, bone + half, pale, 13, true);
        foreach (Vector2 end in new[] { bone - half, bone + half })
            foreach (int side in new[] { -1, 1 })
                DrawCircle(end + half.Normalized().Orthogonal() * (8 * side), 10, pale);
    }
}
