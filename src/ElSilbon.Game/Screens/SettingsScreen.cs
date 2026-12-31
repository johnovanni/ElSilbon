using ElSilbon.Core;
using ElSilbon.Game.Hud;
using ElSilbon.Game.Sound;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>What each player sets once. Every change is there at once, and kept.</summary>
/// <param name="changed">Keeps them.</param>
public sealed partial class SettingsScreen(Action<Settings> changed, Action done) : Menu
{
    private const float Wide = 850;
    private readonly SoundPlayer _sounds = new();
    private readonly List<(Button Button, Func<string> Words)> _rows = [];
    private readonly Label _caption = Style.Text("A faint whistle, to the LEFT", CaptionView.MainSize, Style.Whistle);
    private readonly Label _detail = Style.Text("He is NEAR. Hide!", CaptionView.DetailSize, Style.Warm);
    private readonly Label _about = Style.Loose("", 28, Style.White, false);

    private static Settings Now => Preferences.Now;

    /// <summary>The sounds that let one hear a change.</summary>
    public SoundPlayer Sounds => _sounds;

    // Whoever clicked twice to be sure must not choose something here with the second click.
    protected override double DeafSeconds => 0.4;

    protected override float Shade => 0.78f;

    protected override string Keys => "↑ ↓ choose     ← → change     Enter change     Esc back     F11 window";

    protected override void Fill()
    {
        AddChild(_sounds);
        Column.AddThemeConstantOverride("separation", 14);
        Add(Style.Loose("Settings", 56, Style.Whistle));
        var sides = new HBoxContainer();
        sides.AddThemeConstantOverride("separation", 40);
        VBoxContainer hear = Style.Column(10, Style.Loose("WHAT YOU HEAR", 30, Style.Whistle)), see = Style.Column(10, Style.Loose("WHAT YOU SEE", 30, Style.Whistle));
        sides.AddChild(hear);
        sides.AddChild(see);
        Add(sides);

        Loudness(hear, "His whistle and voice", s => s.Whistle, (s, to) => s with { Whistle = to }, HearWhistle);
        Loudness(hear, "Animals and music", s => s.Animals, (s, to) => s with { Animals = to }, _sounds.TryMusic);
        Loudness(hear, "Steps, blows and dogs", s => s.Steps, (s, to) => s with { Steps = to }, () => _sounds.Play(new Footstep(Terrain.Road), default, 0));
        Loudness(hear, "River, rain and thunder", s => s.Water, (s, to) => s with { Water = to }, _sounds.TryWater);
        Switch(hear, "Same sound in both ears", "Where he is, is always on the screen", s => s.SameInBothEars, (s, to) => s with { SameInBothEars = to }, HearWhistle);
        Switch(hear, "Lower whistle", "An octave down, for ears that have lost the high notes", s => s.LowWhistle, (s, to) => s with { LowWhistle = to }, HearWhistle);

        Row(see, "The size of the words about sounds", _ => $"Words about sounds: {Now.Captions switch { CaptionSize.Large => "LARGE", CaptionSize.Larger => "LARGER", _ => "NORMAL" }}",
            by => Set(Now with { Captions = (CaptionSize)(((int)Now.Captions + by + 3) % 3) }));
        Switch(see, "Less sway", "The view stays nearly level, however much Juan drinks", s => s.LessSway, (s, to) => s with { LessSway = to });
        Switch(see, "Less blur", "Drink blurs his eyes much less", s => s.LessBlur, (s, to) => s with { LessBlur = to });
        Switch(see, "No lightning", "Thunder is still told in words", s => s.NoLightning, (s, to) => s with { NoLightning = to });
        PanelContainer sample = Style.Box(30, 10);
        sample.AddChild(Style.Column(2, _caption, _detail));
        sample.CustomMinimumSize = new Vector2(Wide, 160);
        see.AddChild(sample);
        Add(_about);
        Choice("Back", done, room: 8);
        Refresh();
    }

    protected override void PlaceColumn(Control all)
    {
        base.PlaceColumn(all);
        // Up and down go through all of them, for left and right change things.
        for (int i = 0; i < Buttons.Count; i++)
        {
            Buttons[i].FocusNeighborTop = Buttons[i].FocusPrevious = Buttons[(i + Buttons.Count - 1) % Buttons.Count].GetPath();
            Buttons[i].FocusNeighborBottom = Buttons[i].FocusNext = Buttons[(i + 1) % Buttons.Count].GetPath();
        }
    }

    private void Loudness(Container into, string name, Func<Settings, int> of, Func<Settings, int, Settings> to, Action hear) =>
        Row(into, $"0 is off, {Settings.AsMade} is as it was made. Everything can be read on the screen as well", _ =>
        {
            int now = of(Now);
            return $"{name}   {new string('■', now)}{new string('□', Settings.Loudest - now)}   {(now == 0 ? "OFF" : now)}";
        }, by =>
        {
            Set(to(Now, Math.Clamp(of(Now) + by, 0, Settings.Loudest)));
            hear();
        });

    private void Switch(Container into, string name, string about, Func<Settings, bool> of, Func<Settings, bool, Settings> to, Action? hear = null) =>
        Row(into, about, _ => $"{name}: {(of(Now) ? "YES" : "NO")}", _ =>
        {
            Set(to(Now, !of(Now)));
            hear?.Invoke();
        });

    /// <summary>One line: its words, and two buttons for the mouse. Left, right and Enter do the same.</summary>
    private void Row(Container into, string about, Func<Settings, string> words, Action<int> change)
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 8);
        into.AddChild(row);
        Button button = Choice("", () => change(1), null, row, Wide - 156, 30, 9);
        button.Alignment = HorizontalAlignment.Left;
        button.FocusEntered += () => _about.Text = about;
        button.GuiInput += e =>
        {
            if (!e.IsActionPressed("ui_left", true) && !e.IsActionPressed("ui_right", true))
                return;
            button.AcceptEvent();
            change(e.IsActionPressed("ui_left", true) ? -1 : 1);
        };
        foreach ((string sign, int by) in new[] { ("−", -1), ("+", 1) })
        {
            var small = new Button { Text = sign, CustomMinimumSize = new Vector2(70, 0), FocusMode = Control.FocusModeEnum.None };
            Dress(small, 34, 6);
            small.Pressed += () =>
            {
                button.GrabFocus();
                change(by);
            };
            row.AddChild(small);
        }

        _rows.Add((button, () => words(Now)));
    }

    /// <summary>His note from the left, so that it can be heard whether both ears get the same.</summary>
    private void HearWhistle()
    {
        Camera3D? eye = GetViewport().GetCamera3D();
        Vec2 here = eye is null ? default : new Vec2(eye.GlobalPosition.X, -eye.GlobalPosition.Z);
        double heading = eye is null ? 0 : -eye.GlobalRotation.Y;
        _sounds.Play(new WhistleNote(4, WhistleLevel.Loud, 1, -Math.PI / 2), here, heading);
    }

    private void Set(Settings settings)
    {
        Preferences.Now = settings;
        changed(settings);
        Refresh();
    }

    private void Refresh()
    {
        foreach ((Button button, Func<string> words) in _rows)
            if (words() is var text && button.Text != text)
                button.Text = text;
        _caption.AddThemeFontSizeOverride("font_size", CaptionView.Sized(CaptionView.MainSize));
        _detail.AddThemeFontSizeOverride("font_size", CaptionView.Sized(CaptionView.DetailSize));
    }
}
