using ElSilbon.Core;
using ElSilbon.Game.Painting;
using ElSilbon.Game.Views;
using Godot;

namespace ElSilbon.Game.Hud;

/// <summary>What can be heard, in words. They are the same size and brightness however faint the whistle is.</summary>
public partial class CaptionView : VBoxContainer
{
    public const int MainSize = 40, DetailSize = 30, AnimalSize = 28;
    private readonly Label _main = Style.Text("", MainSize, Style.Whistle);
    private readonly Label _detail = Style.Text("", DetailSize, Style.Warm);
    private readonly Label _rule = Style.Text("Quiet means close", DetailSize, Style.White);
    private CaptionSize _size;
    private readonly PanelContainer _animal = Style.Box(24, 4);
    private readonly TextureRect _animalPicture = new()
    {
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, CustomMinimumSize = new Vector2(56, 56), MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly Label _animalWords = Style.Text("", AnimalSize, Style.White, false);
    private readonly PanelContainer _keysBox = Style.Box(30, 6);
    private readonly PanelContainer _prompt = Style.Box(40, 8);
    private readonly Label _promptWords = Style.Text("", 38, Style.Green);
    private const string OnFoot = "W or ↑ walk     S or ↓ back     A D or ← → or mouse turn     Shift run     Space strike     M map     Esc pause";
    private readonly Label _keys = Style.Text(OnFoot, 26, Style.Pale, false);

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        AddThemeConstantOverride("separation", 10);
        // The keys stay at the bottom, however many words are above them.
        Alignment = AlignmentMode.End;
        PanelContainer words = Style.Box(40);
        words.AddChild(Style.Column(2, _main, _detail, _rule));
        words.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _keysBox.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _keysBox.AddChild(_keys);
        _prompt.AddChild(_promptWords);
        _prompt.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _prompt.Visible = false;
        var animal = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        animal.AddThemeConstantOverride("separation", 16);
        animal.AddChild(_animalPicture);
        animal.AddChild(_animalWords);
        _animal.AddChild(animal);
        _animal.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        _animal.Visible = false;
        AddChild(_prompt);
        AddChild(_animal);
        AddChild(words);
        AddChild(_keysBox);
        Style.Pin(this, LayoutPreset.CenterBottom, 18);
    }

    /// <summary>The size of words about sounds, as the player wants them.</summary>
    public static int Sized(int size) => (int)Math.Round(size * Preferences.Now.CaptionScale);

    private void TakeSize()
    {
        if (_size == Preferences.Now.Captions)
            return;
        _size = Preferences.Now.Captions;
        foreach ((Label words, int size) in new[] { (_main, MainSize), (_detail, DetailSize), (_rule, DetailSize), (_animalWords, AnimalSize) })
            words.AddThemeFontSizeOverride("font_size", Sized(size));
    }

    /// <summary>The words about his whistle, in one line.</summary>
    public string Whistle => $"{_main.Text} {_detail.Text}";

    /// <summary>The words about an animal, while they are there.</summary>
    public string Animal => _animal.Visible ? _animalWords.Text : "";

    /// <summary>The animal that has just called. It has a line of its own, smaller than his.</summary>
    /// <param name="sky">Thunder, when there is some. No animal calls in the rain.</param>
    public void Say(AnimalHeard? animal, string? sky = null)
    {
        (_animal.Visible, _animalPicture.Visible) = (animal is not null || sky is not null, animal is not null);
        if (animal is null)
        {
            _animalWords.Text = sky ?? "";
            return;
        }

        _animalWords.Text = new AnimalCalls(animal.Kind, default, animal.Direction).Caption;
        _animalPicture.Texture = Space.Picture(AnimalPainter.NameOf(animal.Kind));
    }

    /// <param name="prompt">What the E key does here, if it does anything.</param>
    /// <param name="riding">What Juan rides. It has its own keys.</param>
    /// <param name="isEscorted">Musicians walk beside Juan, who keeps their pace unless Shift is held.</param>
    /// <param name="isAtTheDoor">He is at Juan's door. The caption says what helps there, and nothing else is needed.</param>
    public void Say(CaptionText caption, string? prompt = null, RideKind? riding = null, bool isEscorted = false, bool isAtTheDoor = false)
    {
        TakeSize();
        (_keysBox.Visible, _rule.Visible) = (!isAtTheDoor, !isAtTheDoor);
        string keys = riding switch
        {
            null => isEscorted ? OnFoot.Replace("Shift run", "Shift run ahead", StringComparison.Ordinal) : OnFoot,
            RideKind.Boat => "A D or ← → or mouse look about     E go ashore     M map     Esc pause",
            // E does what the prompt says, if there is one.
            _ => $"W or ↑ ride     S or ↓ back     A D or ← → or mouse turn     {(isEscorted ? "Shift ride ahead     " : "")}{(prompt is null ? "E get off     " : "")}M map     Esc pause",
        };
        if (_keys.Text != keys)
            _keys.Text = keys;
        (_promptWords.Text, _prompt.Visible) = (prompt ?? "", prompt is not null);
        (_main.Text, _main.Visible) = (caption.Main, caption.Main != "");
        (_detail.Text, _detail.Visible) = (caption.Detail, caption.Detail != "");
    }
}
