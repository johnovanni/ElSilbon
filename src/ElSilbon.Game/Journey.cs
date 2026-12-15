using ElSilbon.Core;
using ElSilbon.Game.Screens;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Leads from the title through a night to its end, one screen at a time.</summary>
public partial class Journey : Node
{
    private string _typed = "";
    private string _word = "";
    private Difficulty _difficulty = Difficulty.Normal;
    private Node? _behind;
    private Menu? _menu;

    /// <summary>The word that makes this night's map.</summary>
    public string Word => _word;

    public NightScreen? Night => _behind as NightScreen;

    public Menu? CurrentMenu => _menu;

    public override void _Ready()
    {
        GetWindow().Title = "El Silbón";
        ShowTitle();
    }

    public void ShowTitle()
    {
        PutBehind(new StillScene("title"));
        Open(new TitleScreen(_typed, AskDifficulty, typed =>
        {
            _typed = typed;
            ShowHowToPlay(ShowTitle);
        }, Quit));
    }

    public void AskDifficulty(string word)
    {
        _typed = word;
        _word = word.Trim() is { Length: > 0 } typed ? typed : NewWord();
        Open(new DifficultyScreen(difficulty =>
        {
            _difficulty = difficulty;
            StartNight();
        }) { Back = ShowTitle });
    }

    public void StartNight()
    {
        var night = new NightScreen(new GameOptions(_word, _difficulty));
        night.PauseWanted += Pause;
        night.MapWanted += () =>
        {
            night.Stop();
            Open(new MapScreen(night.Game, GoOn) { Back = GoOn });
        };
        night.Ended += () => Open(new EndScreen(night.Game, _word, StartNight, () =>
        {
            (_typed, _word) = ("", NewWord());
            StartNight();
        }, ShowTitle));
        Open(null);
        PutBehind(night);
    }

    public void Pause(string why)
    {
        Night?.Stop();
        Open(new PauseScreen(_word, why, GoOn, () => ShowHowToPlay(() => Pause("")), ShowTitle, Quit) { Back = GoOn });
    }

    public void GoOn()
    {
        Open(null);
        Night?.GoOn();
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.F11 })
            return;
        bool full = DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen;
        DisplayServer.WindowSetMode(full ? DisplayServer.WindowMode.Windowed : DisplayServer.WindowMode.Fullscreen);
    }

    private static string NewWord() => System.Random.Shared.Next(100_000, 1_000_000).ToString(System.Globalization.CultureInfo.InvariantCulture);

    private void ShowHowToPlay(Action done) => Open(new HowToPlayScreen(done) { Back = done });

    private void Quit() => GetTree().Quit();

    private void PutBehind(Node scene)
    {
        _behind?.QueueFree();
        _behind = scene;
        AddChild(scene);
    }

    private void Open(Menu? menu)
    {
        _menu?.QueueFree();
        _menu = menu;
        if (menu is not null)
            AddChild(menu);
    }
}

/// <summary>A sample moment as a background, with its mist and fireflies moving.</summary>
public partial class StillScene(string sample) : Node
{
    private readonly Shown _shown = Samples.Make(sample)!;
    private NightView _view = null!;

    public override void _Ready()
    {
        _view = new NightView(_shown.World, _shown.Jungle);
        AddChild(_view);
        _view.Show(_shown, 1, settled: true);
    }
}
