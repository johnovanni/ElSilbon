using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>A screen of large choices. Arrow keys and Enter work, and so does the mouse.</summary>
public abstract partial class Menu : CanvasLayer
{
    private readonly List<Button> _buttons = [];
    private readonly Label _keyWords = Style.Text("", 26, Style.Pale, false);

    public IReadOnlyList<Button> Buttons => _buttons;

    protected Menu() => Layer = 3;

    /// <summary>The choice that is ready for Enter when the screen opens.</summary>
    protected virtual Button? First => _buttons.FirstOrDefault();

    /// <summary>What Esc does.</summary>
    public Action? Back { get; init; }

    protected VBoxContainer Column { get; } = Style.Column(18);

    /// <summary>For this long the choices take no key or click, because the player may still be pressing one for the game.</summary>
    protected virtual double DeafSeconds => 0;

    /// <summary>How dark the scene behind becomes.</summary>
    protected virtual float Shade => 0.55f;

    public override void _Ready()
    {
        var all = new Control();
        all.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(all);
        if (Backdrop() is { } backdrop)
            all.AddChild(backdrop);
        var shade = new ColorRect { Color = new Color(0.015f, 0.025f, 0.07f, Shade), MouseFilter = Control.MouseFilterEnum.Stop };
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        all.AddChild(shade);
        Fill();
        all.AddChild(Column);
        PlaceColumn(all);

        PanelContainer keys = Style.Box(30, 6);
        keys.AddChild(_keyWords);
        _keyWords.Text = Keys;
        all.AddChild(keys);
        Style.Pin(keys, Control.LayoutPreset.CenterBottom, 24);
        Input.MouseMode = Input.MouseModeEnum.Visible;
        First?.GrabFocus();
        if (DeafSeconds > 0)
            BeDeaf();
    }

    private async void BeDeaf()
    {
        Button[] all = [.. FindChildren("*", nameof(Button), true, false).OfType<Button>().Where(b => !b.Disabled)];
        foreach (Button button in all)
            button.Disabled = true;
        await ToSignal(GetTree().CreateTimer(DeafSeconds), SceneTreeTimer.SignalName.Timeout);
        if (!IsInstanceValid(this) || !IsInsideTree())
            return;
        // A village may have changed its choices in the meantime.
        foreach (Button button in all.Where(IsInstanceValid))
            button.Disabled = false;
        First?.GrabFocus();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (Back is null || !e.IsActionPressed("ui_cancel"))
            return;
        GetViewport().SetInputAsHandled();
        Back();
    }

    /// <summary>The keys that work here.</summary>
    protected virtual string Keys => "↑ ↓ choose     Enter select" + (Back is null ? "" : "     Esc back") + "     F11 window";

    /// <summary>Says anew which keys work, when that has changed.</summary>
    protected void ShowKeys()
    {
        if (_keyWords.Text != Keys)
            _keyWords.Text = Keys;
    }

    /// <summary>A picture behind it all, instead of the scene.</summary>
    protected virtual Control? Backdrop() => null;

    /// <summary>Puts the column where it belongs.</summary>
    protected virtual void PlaceColumn(Control all)
    {
        Style.Pin(Column, Control.LayoutPreset.Center, 0);
        // A little above the middle, clear of the line of keys.
        Column.OffsetTop -= 34;
        Column.OffsetBottom -= 34;
    }

    /// <summary>Puts the contents into <see cref="Column"/>.</summary>
    protected abstract void Fill();

    protected void Add(Control part)
    {
        part.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        Column.AddChild(part);
    }

    /// <param name="into">Where the button goes, if not into the column.</param>
    protected Button Choice(string text, Action chosen, string? detail = null, Container? into = null, float width = 560, int size = 34, float room = 12)
    {
        var button = new Button
        {
            Text = detail is null ? text : $"{text}\n{detail}",
            CustomMinimumSize = new Vector2(width, 0),
            FocusMode = Control.FocusModeEnum.All,
        };
        Dress(button, size, room);
        button.Pressed += chosen;
        button.MouseEntered += () => button.GrabFocus();
        _buttons.Add(button);
        if (into is null)
            Add(button);
        else
            into.AddChild(button);
        return button;
    }

    /// <summary>Gives a button its colors and edges.</summary>
    protected static void Dress(Button button, int size, float room)
    {
        button.AddThemeFontSizeOverride("font_size", size);
        button.AddThemeColorOverride("font_color", Style.White);
        button.AddThemeColorOverride("font_disabled_color", Style.Pale);
        button.AddThemeColorOverride("font_hover_color", Style.Whistle);
        button.AddThemeColorOverride("font_focus_color", Style.Whistle);
        button.AddThemeColorOverride("font_hover_pressed_color", Style.Whistle);
        button.AddThemeColorOverride("font_pressed_color", Style.Whistle);
        foreach ((string state, Color back, Color edge, int border) in new[]
                 {
                     ("disabled", Style.Panel, new Color(Style.Edge, 0.5f), 2), ("normal", Style.Panel, new Color(Style.Edge, 0.5f), 2), ("hover", new Color("#1c2c5a"), Style.Edge, 4),
                     ("pressed", new Color("#2a3f7a"), Style.Edge, 4), ("focus", new Color(0, 0, 0, 0), Style.Edge, 5),
                 })
        {
            var box = new StyleBoxFlat { BgColor = back, BorderColor = edge, ContentMarginTop = room, ContentMarginBottom = room, ContentMarginLeft = 2 * room, ContentMarginRight = 2 * room };
            box.SetBorderWidthAll(border);
            box.SetCornerRadiusAll(12);
            button.AddThemeStyleboxOverride(state, box);
        }
    }
}
