using Xunit.Abstractions;

namespace ElSilbon.Core.Tests;

/// <summary>From the first party to the door, as the player plays it.</summary>
public class WholeNightTests(ITestOutputHelper output)
{
    [Fact]
    public void T_JRN_12b_WholeNights()
    {
        var kinds = new (string Name, Habits Habits)[]
        {
            ("sober, on foot", new Habits()),
            ("sober, with rides", new Habits(0, false, true, VillageChoice.Motorcycle, VillageChoice.Horse, VillageChoice.Bus)),
            ("two drinks, on foot", new Habits(2)),
            ("two drinks, with rides", new Habits(2, false, true, VillageChoice.Motorcycle, VillageChoice.Horse, VillageChoice.Bus)),
            ("three drinks and a dance, with rides", new Habits(3, true, true, VillageChoice.Motorcycle, VillageChoice.Horse, VillageChoice.Bus)),
            ("four drinks, with rides", new Habits(4, false, true, VillageChoice.Motorcycle, VillageChoice.Horse, VillageChoice.Bus)),
            ("everything, with rides", new Habits(4, true, true, VillageChoice.Motorcycle, VillageChoice.Horse, VillageChoice.Bus)),
            ("no weapon, on foot", new Habits(0, false, false)),
        };
        var homes = new Dictionary<string, (double Home, double Points)>();
        foreach ((string name, Habits habits) in kinds)
        {
            const int many = 24;
            var ends = new (GameStatus Status, int Points, double Minutes, string Clock)[many];
            Parallel.For(0, many, i =>
            {
                Game game = new(new GameOptions($"night {i}", Difficulty.Normal));
                int frames = 0;
                new Traveler(habits, new Person(0.75, 0.06, new SeededRandom((ulong)i))).Play(game, g =>
                {
                    frames++;
                    // What is always true.
                    Assert.True(g.Rides.Current is not Motorcycle || g.Whistle.Level == WhistleLevel.None);
                    Assert.Equal(g.Belongings.Money, Math.Max(0, g.Belongings.Money));
                    Assert.True(g.Dogs.Friends.Count <= 3);
                });
                Assert.NotEqual(GameStatus.Playing, game.Status);
                ends[i] = (game.Status, game.Score.Total, frames * ComputerPlayer.Frame / 60, game.Clock.Text);
            });
            double Share(GameStatus status) => ends.Average(e => e.Status == status ? 1 : 0);
            output.WriteLine($"RATES {name}: home {Share(GameStatus.Home):P0}, captured {Share(GameStatus.Captured):P0}, dawn {Share(GameStatus.Dawn):P0}; {ends.Average(e => e.Points):0} points; {ends.Average(e => e.Minutes):0.0} minutes outside villages; home at {string.Join(", ", ends.Where(e => e.Status == GameStatus.Home).Select(e => e.Clock).Take(3))}");
            homes[name] = (Share(GameStatus.Home), ends.Average(e => e.Points));
            if (name == "sober, on foot")
            {
                // What the village screen says about the way home is about right.
                Game game = new(new GameOptions("night 0", Difficulty.Normal));
                Assert.InRange(game.Village!.MinutesHomeOnFoot / (ends.Average(e => e.Minutes) * 18), 0.85, 1.15);
            }

        }

        // Care is rewarded, a little drink more so, and there isn't time for everything.
        foreach (string careful in new[] { "sober, on foot", "sober, with rides", "two drinks, with rides" })
            Assert.True(homes[careful].Home >= 0.6, $"Value: {careful}: {homes[careful].Home:P0} get home");
        Assert.True(homes["two drinks, with rides"].Points > homes["sober, with rides"].Points + 500, "Value: drinking isn't worth it");
        foreach (string greedy in new[] { "two drinks, on foot", "four drinks, with rides", "everything, with rides" })
            Assert.True(homes[greedy].Home <= 0.35, $"Value: {greedy}: {homes[greedy].Home:P0} get home");
    }
}
