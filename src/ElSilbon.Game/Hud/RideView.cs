using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What Juan sees of the animal he rides: its neck and its ears. The boat is in the scene itself.</summary>
public partial class RideView : Control
{
    private const double TurnsPerSecond = 5;
    private RidingShown? _on;
    private double _ears, _time;

    /// <summary>Where both ears point now: from straight ahead, to the right, in radians.</summary>
    public double EarsTurned => _ears;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    public void Show(RidingShown? on, double dt, bool settled)
    {
        if (on is null && _on is null)
            return;
        _on = on;
        _time += dt;
        double off = Vec2.WrapAngle((on?.Ears ?? 0) - _ears), most = settled ? 9 : TurnsPerSecond * dt;
        _ears = Vec2.WrapAngle(_ears + Math.Clamp(off, -most, most));
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_on is { Kind: RideKind.Horse or RideKind.Mule } animal)
            DrawAnimal(animal, animal.Kind == RideKind.Mule);
    }

    private void DrawAnimal(RidingShown horse, bool isMule)
    {
        string name = isMule ? "mule" : "horse";
        // Between the words at the bottom and the middle of the view, so that the ears are always seen.
        float nod = horse.Speed > 0.5 ? 10 * (float)Math.Sin(_time * 8.5) : horse.IsAfraid ? 7 * (float)Math.Sin(_time * 13) : 2 * (float)Math.Sin(_time * 1.3);
        Vector2 size = (Vector2)RidePainter.NeckSize, at = new((Size.X - size.X) / 2, Size.Y - size.Y + 130 + nod);
        // A mule that won't move lays its ears back.
        double ears = isMule && horse.IsAfraid ? Math.PI : _ears;
        bool feels = horse.Ears is not null;
        // An ear shows its dark inside to what is before it and its back to what is behind. It leans to the side that it points to.
        foreach (int side in new[] { -1, 1 })
        {
            float lean = (float)Math.Sin(ears) * 0.95f + side * (isMule ? horse.IsAfraid ? 0.75f : 0.34f : feels ? 0.06f : 0.24f);
            float tall = 0.62f * (float)(0.75 + 0.25 * Math.Cos(_ears)) * (isMule ? 1.5f : 1);
            Vector2 foot = at + new Vector2(size.X / 2 + side * RidePainter.EarFoot.X, RidePainter.EarFoot.Y + 14);
            DrawSetTransform(foot, lean, new Vector2(0.62f, tall));
            DrawTextureRect(Space.Picture(Math.Cos(ears) > 0 ? $"{name}-ear-back" : $"{name}-ear"), new Rect2(-RidePainter.EarSize.X / 2f, -RidePainter.EarSize.Y, RidePainter.EarSize), false);
        }

        DrawSetTransform(Vector2.Zero);
        DrawTextureRect(Space.Picture($"{name}-neck"), new Rect2(at, size), false);
    }
}

/// <summary>How the ride is doing, in words.</summary>
public partial class RidePanel : PanelContainer
{
    private readonly Label _name = Style.Text("", 26, Style.Whistle);
    private readonly Label _how = Style.Text("", 26, Style.White);

    public RidePanel()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeStyleboxOverride("panel", Style.BoxStyle(22, 10));
        AddChild(Style.Column(4, _name, _how));
        _name.HorizontalAlignment = _how.HorizontalAlignment = HorizontalAlignment.Left;
    }

    public string Words => Visible ? $"{_name.Text} {_how.Text}" : "";

    public void Show(RidingShown? on)
    {
        Visible = on is not null;
        if (on is null)
            return;

        (string name, string how, Color color) = on.Kind switch
        {
            RideKind.Horse when on.Ears is { } ears => ("HORSE", $"ITS EARS TURN TOWARD HIM:\n{Captions.Words(WhistleModel.DirectionOf(ears)).ToUpperInvariant()}", Style.Warm),
            RideKind.Horse => ("HORSE", "IT IS CALM", Style.Green),
            RideKind.Mule => ("MULE", on.IsAfraid ? "IT WON'T MOVE: HE IS NEAR" : on.Speed > 0.5 ? "IT WALKS STEADILY" : "IT WAITS FOR YOU", on.IsAfraid ? Style.Warm : Style.Green),
            _ => ("BOAT TO " + on.Where, on.StuckFor > 0 ? $"ON A SANDBANK: {Math.Ceiling(on.StuckFor):0} SECONDS" : string.Create(CultureInfo.InvariantCulture, $"{on.MetersLeft / 1000:0.0} km TO GO"), on.StuckFor > 0 ? Style.Warm : Style.White),
        };
        Style.Say(_name, name, Style.Whistle);
        Style.Say(_how, how, color);
    }
}
