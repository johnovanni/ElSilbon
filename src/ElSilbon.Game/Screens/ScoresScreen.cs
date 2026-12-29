using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>The ten best nights of each difficulty, side by side.</summary>
public sealed partial class ScoresScreen(ScoreTable scores, Action done) : Menu
{
    private const int LongestWord = 11;

    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("The best nights", 56, Style.Whistle));
        var sides = new HBoxContainer();
        sides.AddThemeConstantOverride("separation", 24);
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
            sides.AddChild(Best(difficulty));
        Add(sides);
        Add(Style.Loose("The map word makes the same road again. Each night is here once, with its best end.", 28, Style.White, false));
        Choice("Back", done);
    }

    private PanelContainer Best(Difficulty difficulty)
    {
        IReadOnlyList<ScoreLine> lines = scores.Best(difficulty);
        var table = new GridContainer { Columns = 5 };
        table.AddThemeConstantOverride("h_separation", 16);
        table.AddThemeConstantOverride("v_separation", 6);
        void Put(string text, Color color, HorizontalAlignment side = HorizontalAlignment.Left)
        {
            Label label = Style.Text(text, 26, color, false);
            label.HorizontalAlignment = side;
            table.AddChild(label);
        }

        for (int i = 0; i < lines.Count; i++)
        {
            ScoreLine line = lines[i];
            Color color = i == 0 ? Style.Whistle : Style.White;
            Put($"{i + 1}", Style.Pale, HorizontalAlignment.Right);
            Put(line.Points.ToString("N0", CultureInfo.InvariantCulture), color, HorizontalAlignment.Right);
            Put(line.Word.Length > LongestWord ? line.Word[..(LongestWord - 1)] + "…" : line.Word, color);
            Put(line.Date, Style.Pale);
            Put(line.IsHome ? "HOME" : "lost", line.IsHome ? Style.Green : Style.Warm);
        }

        PanelContainer box = Style.Box(20, 16);
        box.CustomMinimumSize = new Vector2(600, 500);
        box.AddChild(Style.Column(14, Style.Text(difficulty.ToString().ToUpperInvariant(), 34, Style.Whistle),
            lines.Count == 0 ? Style.Text("No night yet", 28, Style.Pale, false) : table));
        return box;
    }
}
