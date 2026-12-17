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
    private StillScene? _title;
    private Menu? _menu;

    /// <summary>The word that makes this night's map.</summary>
    public string Word => _word;

    public NightScreen? Night => _behind as NightScreen;

    public Menu? CurrentMenu => _menu;

    /// <summary>A scene is being made. The screen says so, and takes no clicks or keys.</summary>
    public bool IsBusy { get; private set; }

    public override void _ExitTree()
    {
        if (_title is not null && !_title.IsInsideTree())
            _title.Free();
    }

    public override void _Ready()
    {
        GetWindow().Title = "El Silbón";
        ShowTitle();
    }

    public void ShowTitle()
    {
        // Coming back from another page the scene is still there.
        if (_behind is not null && _behind == _title)
            OpenTitle();
        else
            Make("One moment...", () =>
            {
                PutBehind(_title ??= new StillScene("title"));
                OpenTitle();
            });
    }

    private void OpenTitle() => Open(new TitleScreen(_typed, AskDifficulty, typed =>
    {
        _typed = typed;
        ShowHowToPlay(ShowTitle);
    }, Quit));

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

    public void StartNight() => Make("The night begins...", BeginNight);

    private void BeginNight()
    {
        var night = new NightScreen(new GameOptions(_word, _difficulty));
        night.PauseWanted += Pause;
        night.VillageWanted += OpenVillage;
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

    private void OpenVillage()
    {
        NightScreen night = Night!;
        Open(new VillageScreen(night.Game, GoOn, night.Sounds.Do) { Back = () => Pause("") });
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.F11 })
            return;
        bool full = DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Fullscreen;
        DisplayServer.WindowSetMode(full ? DisplayServer.WindowMode.Windowed : DisplayServer.WindowMode.Fullscreen);
    }

    private static string NewWord() => System.Random.Shared.Next(100_000, 1_000_000).ToString(System.Globalization.CultureInfo.InvariantCulture);

    private void ShowHowToPlay(Action done)
    {
        void First() => Open(new HowToPlayScreen(Second, done) { Back = done });
        void Second() => Open(new HowToFightScreen(Third, First) { Back = First });
        void Third() => Open(new HowToPartyScreen(Fourth, Second) { Back = Second });
        void Fourth() => Open(new HowToHomeScreen(Third) { Back = Third });
        First();
    }

    private void Quit() => GetTree().Quit();

    /// <summary>Making a scene takes a second or more, so first the words are drawn, and then the work is done.</summary>
    private async void Make(string words, Action make)
    {
        if (IsBusy)
            return;
        IsBusy = true;
        var veil = new Veil(words);
        AddChild(veil);
        for (int i = 0; i < 2; i++)
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        make();
        // Whatever was clicked or pressed meanwhile arrives now, and is not for the new screen.
        for (int i = 0; i < 3; i++)
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        veil.QueueFree();
        IsBusy = false;
    }

    private void PutBehind(Node scene)
    {
        // The title's scene is kept for the next time.
        if (_behind is not null && _behind == _title)
            RemoveChild(_behind);
        else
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

    /// <summary>The night changed how far one sees, so it is set again each time the title comes back.</summary>
    public override void _EnterTree() => SceneView.SetViewDistance(_shown.ViewDistance);

    public override void _Ready()
    {
        _view = new NightView(_shown.World, _shown.Jungle);
        AddChild(_view);
        _view.Show(_shown, 1, settled: true);
    }
}
