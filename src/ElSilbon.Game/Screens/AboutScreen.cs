using ElSilbon.Core;
using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>One page about the legend and the art. After those comes Godot's license.</summary>
/// <param name="page">From 0.</param>
public sealed partial class AboutScreen(int page, Action<int> turn, Action done) : Menu
{
    public static int PageCount => About.Pages.Count + 1;

    protected override float Shade => 0.82f;

    protected override void Fill()
    {
        bool isLicense = page >= About.Pages.Count;
        Add(Style.Loose(isLicense ? "Godot's license" : About.Pages[page].Title, 56, Style.Whistle));
        PanelContainer box = Style.Box(40, 22);
        VBoxContainer lines = Style.Column(20);
        foreach (string line in isLicense ? License() : About.Pages[page].Lines)
        {
            Label words = HowToPlayScreen.Line(line);
            words.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            words.CustomMinimumSize = new Vector2(1600, 0);
            lines.AddChild(words);
        }

        box.AddChild(lines);
        Add(box);
        if (page + 1 < PageCount)
            Choice($"Next page ({page + 1} of {PageCount})", () => turn(page + 1));
        Choice("Back", page == 0 ? done : () => turn(page - 1));
    }

    /// <summary>Its paragraphs. Lines were broken for a narrower page.</summary>
    private static IReadOnlyList<string> License() =>
        [.. Engine.GetLicenseText().Replace("\r", "").Trim().Split("\n\n").Select(p => p.StartsWith("Copyright", StringComparison.Ordinal) ? p : p.Replace('\n', ' '))];
}
