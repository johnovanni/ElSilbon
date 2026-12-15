using ElSilbon.Core;
using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

public sealed partial class TitleScreen(string word, Action<string> start, Action<string> howToPlay, Action quit) : Menu
{
    private readonly LineEdit _word = new()
    {
        Text = word, PlaceholderText = "leave empty for a new map", CustomMinimumSize = new Vector2(560, 60), Alignment = HorizontalAlignment.Center, MaxLength = 60,
    };

    protected override float Shade => 0.3f;

    protected override void Fill()
    {
        Add(Style.Loose("EL SILBÓN", 150, Style.Whistle));
        Add(Style.Loose("The Whistler. Quiet means close.", 40, Style.White));
        Choice("Start", () => start(_word.Text));
        Choice("How to play", () => howToPlay(_word.Text));
        Choice("Quit", quit);
        PanelContainer box = Style.Box();
        _word.AddThemeFontSizeOverride("font_size", 30);
        // Ready for typing as soon as it is reached, by arrow keys too.
        _word.FocusEntered += () => _word.Edit();
        _word.GuiInput += e =>
        {
            if (!e.IsActionPressed("ui_up") && !e.IsActionPressed("ui_down"))
                return;
            _word.AcceptEvent();
            Buttons[e.IsActionPressed("ui_up") ? Buttons.Count - 1 : 0].GrabFocus();
        };
        _word.TextSubmitted += typed => start(typed);
        _word.AddThemeColorOverride("font_placeholder_color", Style.Pale);
        box.AddChild(Style.Column(6, Style.Text("Map word: the same word makes the same map", 28, Style.White), _word));
        Add(box);
    }
}

public sealed partial class DifficultyScreen(Action<Difficulty> chosen) : Menu
{
    protected override void Fill()
    {
        Add(Style.Loose("How hard?", 64, Style.Whistle));
        Choice("Easy", () => chosen(Difficulty.Easy), "He is slower, and the words explain the whistle");
        Choice("Normal", () => chosen(Difficulty.Normal), "As the legend tells it");
        Choice("Hard", () => chosen(Difficulty.Hard), "He is faster, and dawn comes sooner");
    }
}

public sealed partial class HowToPlayScreen(Action done) : Menu
{
    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("How to play", 56, Style.Whistle));
        PanelContainer box = Style.Box(40, 18);
        box.AddChild(Style.Column(
            10,
            Line("Walk home along the road before dawn. El Silbón is out there. He whistles seldom when far away, and often when near."),
            Line("His whistle is backwards: the closer he is, the quieter it gets. Watch the notes and the stripes.", Style.Whistle),
            new WhistleStepView(WhistleLevel.Loud, "Loud, with large notes and bright stripes: he is far away"),
            new WhistleStepView(WhistleLevel.Medium, "Softer and smaller: he is coming closer"),
            new WhistleStepView(WhistleLevel.Faint, "Faint and tiny: he is NEAR. Hide now"),
            new WhistleStepView(WhistleLevel.Silent, "Silence, and the color goes out of the world: he is upon you. Hide at once"),
            Line("W walks, Shift runs, and A and D or the mouse turn you. The keys are always listed at the bottom."),
            Line("To hide, step off the road among the bushes and stand still until you see HIDDEN. Then he can't find you.", Style.Green),
            Line("He may come and look for you. Turn and watch him, but don't walk until he has gone.", Style.Green),
            Line("You run faster than he walks, but not for long, and he gets faster the longer he hunts."),
            Line("Villages are safe. The dark trail is shorter than the road, but he starts closer there.")));
        Add(box);
        Choice("Back", done);
    }

    private static Label Line(string text, Color? color = null)
    {
        Label line = Style.Text(text, 30, color ?? Style.White, false);
        line.HorizontalAlignment = HorizontalAlignment.Left;
        return line;
    }
}

public sealed partial class PauseScreen(string word, string why, Action resume, Action howToPlay, Action title, Action quit) : Menu
{
    protected override void Fill()
    {
        Add(Style.Loose("Paused", 72, Style.Whistle));
        if (why != "")
            Add(Style.Loose(why, 30, Style.White));
        Choice("Go on", resume);
        Choice("How to play", howToPlay);
        Choice("Back to the title", title);
        Choice("Quit", quit);
        Add(Style.Loose($"Map word: {word}", 30, Style.Pale, false));
    }
}

public sealed partial class EndScreen(Core.Game game, string word, Action same, Action another, Action title) : Menu
{
    protected override float Shade => game.Status == GameStatus.Home ? 0.6f : 0.88f;

    protected override void Fill()
    {
        (string head, string line) = game.Status switch
        {
            GameStatus.Home => ("YOU ARE HOME", $"You closed the door at {game.Clock.Text}."),
            GameStatus.Captured => ("EL SILBÓN HAS YOUR BONES", $"He put them in his sack at {game.Clock.Text}, and walked on."),
            _ => ("DAWN", "He reached your house first."),
        };
        Add(Style.Loose(head, 80, Style.Whistle));
        Add(Style.Loose(line, 38, Style.White));
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 40);
        if (game.Status != GameStatus.Home)
            row.AddChild(new TextureRect
            {
                Texture = GD.Load<Texture2D>("res://art/silbon-pale.png"),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                CustomMinimumSize = new Vector2(280, 370),
            });
        row.AddChild(new MapView { World = game.World, Player = game.Player.Position, Heading = null, Route = game.Route, CustomMinimumSize = new Vector2(720, 370) });
        Add(row);
        Choice("Same road again", same);
        Choice("A new road", another);
        Choice("Back to the title", title);
        Add(Style.Loose($"Map word: {word}", 28, Style.Pale, false));
    }
}

public sealed partial class MapScreen(Core.Game game, Action close) : Menu
{
    protected override string BackKeys => "M or Esc";

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.M })
        {
            GetViewport().SetInputAsHandled();
            close();
            return;
        }

        base._UnhandledInput(e);
    }

    protected override void Fill()
    {
        Add(Style.Loose("The map", 48, Style.Whistle));
        Add(new MapView { World = game.World, Player = game.Player.Position, Heading = game.Player.Heading, Route = game.Route, CustomMinimumSize = new Vector2(1500, 660) });
        Add(Style.Loose("Wide line: road.   Thin line: dark trail.   Dots: where you have been.   He is not on any map.", 28, Style.Pale, false));
        Choice("Back", close);
    }
}
