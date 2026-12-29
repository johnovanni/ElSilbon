using ElSilbon.Core;
using ElSilbon.Game.Screens;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game;

/// <summary>Leads from the title through a night to its end, one screen at a time.</summary>
/// <param name="shelf">Where settings, scores and the saved night are kept. Without one, only while the game runs.</param>
public partial class Journey(Shelf? shelf = null) : Node
{
    private const string SettingsFile = "settings", NightName = "night", ScoresFile = "scores";
    private readonly Shelf _shelf = shelf ?? new Shelf(null);
    private NightFile? _file;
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
        Preferences.Now = (_shelf.Get<Settings>(SettingsFile) ?? new Settings()).PutRight();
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

    private void OpenTitle()
    {
        NightFile? night = SavedNight();
        // Read here too, so that the title can tell if the list is damaged.
        Scores();
        string[] damaged = [.. _shelf.TakeDamaged().Distinct().Select(n => n switch { NightName => "Your saved night", ScoresFile => "The list of the best nights", _ => "The file of your settings" })];
        string? news = damaged.Length > 0 ? $"{string.Join(", and ", damaged.Select((d, i) => i == 0 ? d : char.ToLowerInvariant(d[0]) + d[1..]))} can't be read, so {(damaged.Length == 1 ? "it was" : "they were")} set aside." : _shelf.Problem;
        Open(new TitleScreen(_typed, new TitleChoices(AskDifficulty, typed =>
        {
            _typed = typed;
            ShowHowToPlay(ShowTitle);
        }, Quit)
        {
            Night = night, News = news, GoOn = () => Continue(night!, night!.Newest!.Farthest), Settings = () => ShowSettings(ShowTitle), About = () => ShowAbout(0),
            Scores = () => Open(new ScoresScreen(Scores(), ShowTitle) { Back = ShowTitle }),
        }));
    }

    /// <summary>The night on the shelf, if there is one that can be gone on with.</summary>
    private NightFile? SavedNight()
    {
        NightFile? night = _shelf.Get<NightFile>(NightName);
        if (night is { CanBeRead: false })
        {
            LoseNight();
            return null;
        }

        return night?.Newest is null ? null : night;
    }

    private void LoseNight() => _shelf.SetAside(NightName);

    private ScoreTable Scores() => (_shelf.Get<ScoreTable>(ScoresFile) ?? new ScoreTable()).PutRight();

    private void ShowSettings(Action done) => Open(new SettingsScreen(settings => _shelf.Put(SettingsFile, settings), done) { Back = done });

    private void ShowAbout(int page)
    {
        Action back = page == 0 ? ShowTitle : () => ShowAbout(page - 1);
        Open(new AboutScreen(page, ShowAbout, ShowTitle) { Back = back });
    }

    /// <summary>Takes the night up again. After a bad end that costs something.</summary>
    private void Continue(NightFile night, int village) => Make("The night goes on...", () =>
    {
        NightSave? save = night.IsOver ? night.GoBackTo(village) : night.GoOn();
        Core.Game? game = save is null ? null : Core.Game.TryLoad(save);
        if (game is null)
        {
            LoseNight();
            PutBehind(_title ??= new StillScene("title"));
            OpenTitle();
            return;
        }

        (_file, _word, _difficulty) = (night, save!.Options.SeedText, save.Options.Difficulty);
        _shelf.Put(NightName, night);
        Begin(new NightScreen(game));
    });

    public void AskDifficulty(string word)
    {
        _typed = word;
        _word = word.Trim() is { Length: > 0 } typed ? typed : NewWord();
        Open(new DifficultyScreen(difficulty =>
        {
            _difficulty = difficulty;
            StartNight();
        }, SavedNight()?.Newest) { Back = ShowTitle });
    }

    public void StartNight() => Make("The night begins...", BeginNight);

    private void BeginNight()
    {
        // It takes the place of the saved night when Juan has left the first village, not before.
        _file = new NightFile { Id = Guid.NewGuid().ToString("N") };
        Begin(new NightScreen(new GameOptions(_word, _difficulty)));
    }

    private void Begin(NightScreen night)
    {
        night.PauseWanted += Pause;
        night.VillageWanted += OpenVillage;
        night.Saved += save =>
        {
            _file!.Add(save);
            _shelf.Put(NightName, _file);
            if (_shelf.Problem is { } problem)
                night.Hud.Tell(problem);
        };
        // Written down at once: whoever closes the game in the last scene has still lost, or won, that night.
        int? place = null;
        night.Decided += () => place = WriteDown(night.Game);
        night.Ended += () => ShowEnd(night.Game, place);
        Open(null);
        PutBehind(night);
    }

    /// <summary>Keeps or ends the saved night, and lists its points.</summary>
    /// <returns>Its place among the ten best, or null.</returns>
    private int? WriteDown(Core.Game game)
    {
        NightFile file = _file!;
        bool isHome = game.Status == GameStatus.Home;
        // Who never left the first village hasn't taken the place of an older night yet.
        bool isOnTheShelf = file.Newest is not null;
        file.End();
        if (isOnTheShelf && (isHome || file.Newest is null))
            _shelf.Remove(NightName);
        else if (isOnTheShelf)
            _shelf.Put(NightName, file);
        ScoreTable scores = Scores();
        if (game.Score.Total > 0 && scores.Add(new ScoreLine(file.Id, game.Score.Total, _difficulty, _word, DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), isHome)))
        {
            _shelf.Put(ScoresFile, scores);
            return scores.Best(_difficulty).TakeWhile(l => l.Night != file.Id).Count() + 1;
        }

        return null;
    }

    private void ShowEnd(Core.Game game, int? place)
    {
        NightFile file = _file!;
        void Again() => ShowEnd(game, place);
        Open(new EndScreen(game, _word, StartNight, () =>
        {
            (_typed, _word) = ("", NewWord());
            StartNight();
        }, ShowTitle, game.Status == GameStatus.Home || file.Newest is null ? null : () => Open(new GoBackScreen(file, village => Continue(file, village), Again) { Back = Again }), place));
    }

    public void Pause(string why)
    {
        Night?.Stop();
        Open(new PauseScreen(_word, why, GoOn, () => ShowHowToPlay(() => Pause("")), () => ShowSettings(() => Pause("")), ShowTitle, Quit, _file?.Newest) { Back = GoOn });
    }

    public void GoOn()
    {
        Open(null);
        Night?.GoOn();
    }

    private void OpenVillage()
    {
        NightScreen night = Night!;
        Open(new VillageScreen(night.Game, GoOn, night.Sounds) { Back = () => Pause("") });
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
    public override void _EnterTree()
    {
        SceneView.SetViewDistance(_shown.ViewDistance);
        SceneView.SetSky(_shown.Rain, 0);
    }

    public override void _Ready()
    {
        _view = new NightView(_shown.World, _shown.Jungle);
        AddChild(_view);
        _view.Show(_shown, 1, settled: true);
    }
}
