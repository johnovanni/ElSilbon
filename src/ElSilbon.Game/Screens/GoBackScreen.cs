using System.Globalization;
using ElSilbon.Core;
using ElSilbon.Game.Hud;
using Godot;

namespace ElSilbon.Game.Screens;

/// <summary>After a bad end: the villages where the night can be taken up again, and what is left of the points then.</summary>
public sealed partial class GoBackScreen(NightFile file, Action<int> chosen, Action done) : Menu
{
    // Whoever clicked twice to be sure must not choose something here with the second click.
    protected override double DeafSeconds => 0.4;

    protected override float Shade => 0.78f;

    protected override void Fill()
    {
        Add(Style.Loose("Go back to a village", 56, Style.Whistle));
        Add(Style.Loose($"Each time costs {NightFile.CostEach:N0} points, or as many as there are. All is as it was when you came there.", 30, Style.White));
        foreach (NightSave save in file.Arrivals.Values.OrderByDescending(s => s.Farthest))
            Choice($"{save.Where}, {save.Time}", () => chosen(save.Farthest), $"You had {Number(save.Points)} points, and will have {Number(file.PointsAfterGoingBack(save.Farthest))}", width: 900);
        Choice("Back", done);
    }

    private static string Number(int points) => points.ToString("N0", CultureInfo.InvariantCulture);
}
