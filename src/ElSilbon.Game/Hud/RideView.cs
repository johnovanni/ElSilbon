using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What Juan sees of his ride: the horse's neck with its ears, the handlebars, or the window of the bus.</summary>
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
        switch (_on)
        {
            case { Kind: RideKind.Horse } horse:
                DrawHorse(horse);
                break;
            case { Kind: RideKind.Motorcycle } motorcycle:
                float shake = motorcycle.Speed > 1 ? 1.6f * (float)Math.Sin(_time * 38) : 0.8f * (float)Math.Sin(_time * 26);
                Vector2 size = (Vector2)RidePainter.BarsSize * 1.16f;
                DrawTextureRect(Space.Picture("motorcycle-bars"), new Rect2(new Vector2((Size.X - size.X) / 2, Size.Y - size.Y + 12 + shake), size), false);
                break;
            case { Kind: RideKind.Bus }:
                DrawTextureRect(Space.Picture("bus-window"), new Rect2(Vector2.Zero, Size), false);
                break;
        }
    }

    private void DrawHorse(RidingShown horse)
    {
        // Between the words at the bottom and the middle of the view, so that the ears are always seen.
        float nod = horse.Speed > 0.5 ? 10 * (float)Math.Sin(_time * 8.5) : horse.IsAfraid ? 7 * (float)Math.Sin(_time * 13) : 2 * (float)Math.Sin(_time * 1.3);
        Vector2 size = (Vector2)RidePainter.NeckSize, at = new((Size.X - size.X) / 2, Size.Y - size.Y + 130 + nod);
        bool feels = horse.Ears is not null;
        // An ear shows its dark inside to what is before it and its back to what is behind. It leans to the side that it points to.
        foreach (int side in new[] { -1, 1 })
        {
            float lean = (float)Math.Sin(_ears) * 0.95f + side * (feels ? 0.06f : 0.24f);
            float tall = 0.62f * (float)(0.75 + 0.25 * Math.Cos(_ears));
            Vector2 foot = at + new Vector2(size.X / 2 + side * RidePainter.EarFoot.X, RidePainter.EarFoot.Y + 14);
            DrawSetTransform(foot, lean, new Vector2(0.62f, tall));
            DrawTextureRect(Space.Picture(Math.Cos(_ears) > 0 ? "horse-ear-back" : "horse-ear"), new Rect2(-RidePainter.EarSize.X / 2f, -RidePainter.EarSize.Y, RidePainter.EarSize), false);
        }

        DrawSetTransform(Vector2.Zero);
        DrawTextureRect(Space.Picture("horse-neck"), new Rect2(at, size), false);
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

    /// <param name="busLeavesIn">Seconds until a broken bus goes on that Juan has got off.</param>
    public void Show(RidingShown? on, double? busLeavesIn = null)
    {
        Visible = on is not null || busLeavesIn is not null;
        if (on is null)
        {
            Style.Say(_name, "THE BUS STILL STANDS", Style.Whistle);
            Style.Say(_how, $"IT GOES ON IN {Math.Ceiling(busLeavesIn ?? 0):0} SECONDS", Style.Warm);
            return;
        }

        (string name, string how, Color color) = on.Kind switch
        {
            RideKind.Horse when on.Ears is { } ears => ("HORSE", $"ITS EARS TURN TOWARD HIM:\n{Captions.Words(WhistleModel.DirectionOf(ears)).ToUpperInvariant()}", Style.Warm),
            RideKind.Horse => ("HORSE", "IT IS CALM", Style.Green),
            RideKind.Motorcycle => ("MOTORCYCLE", string.Create(CultureInfo.InvariantCulture, $"FUEL: {on.MetersLeft / 1000:0.0} km{(on.IsEngineOff ? "\nENGINE OFF: LISTEN" : "")}"), on.MetersLeft < 400 ? Style.Warm : Style.White),
            _ => ("BUS TO " + on.Where, on.BrokenFor > 0 ? $"BROKEN DOWN: {Math.Ceiling(on.BrokenFor):0} SECONDS" : string.Create(CultureInfo.InvariantCulture, $"{on.MetersLeft / 1000:0.0} km TO GO"), on.BrokenFor > 0 ? Style.Warm : Style.White),
        };
        Style.Say(_name, name, Style.Whistle);
        Style.Say(_how, how, color);
    }
}
