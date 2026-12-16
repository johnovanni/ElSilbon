namespace ElSilbon.Core.Tests;

public class VillageTests
{
    private static Game New(string seed = "party", Difficulty difficulty = Difficulty.Normal, bool silbon = false, int start = 0) =>
        new(new GameOptions(seed, difficulty, StartMinute: start, SilbonOn: silbon));

    private static void Step(Game game, int steps = 1, PlayerActions pressed = PlayerActions.None)
    {
        for (int i = 0; i < steps; i++)
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, pressed));
    }

    /// <summary>Does the steps of a dance, this many seconds too late.</summary>
    private static void DanceWell(VillageStop village, double late = 0)
    {
        while (village.Dance is { } dance)
        {
            DanceStep? next = dance.Steps.FirstOrDefault(s => s.Mark is null);
            village.StepDance(1 / 60.0, next is not null && dance.Time + 1 / 60.0 >= next.At + late ? Keys.For(next.Key) : PlayerActions.None);
        }
    }

    [Fact]
    public void T_VIL_2_TheNightBeginsAtTheParty()
    {
        Game game = New();
        Assert.Equal((40, false, 0, 0, DefenseKind.Struggle), (game.Belongings.Money, game.Belongings.HasWhip, game.Belongings.Chili, game.Belongings.Arepas, game.Belongings.InHand));
        VillageStop village = game.Village!;
        Assert.True(village.IsStart);
        Assert.Null(village[VillageChoice.Whip].WhyNot);
        // The night waits.
        Vec2 here = game.Player.Position;
        game.Advance(0.1, new PlayerInput(1, 0, 0, false));
        Assert.Equal((0, here), (game.Clock.Minutes, game.Player.Position));
        Assert.True(village.Choose(VillageChoice.Walk).IsDone);
        Assert.Null(game.Village);
        game.Advance(0.1, new PlayerInput(1, 0, 0, false));
        Assert.NotEqual(here, game.Player.Position);
        Assert.True(game.Clock.Minutes > 0);
    }

    [Fact]
    public void T_VIL_3_FourDrinks()
    {
        Game game = New();
        VillageStop village = game.Village!;
        int points = 0;
        foreach (int worth in new[] { 200, 250, 300, 350 })
        {
            Outlook after = village.After(VillageChoice.Drink);
            Assert.Contains($"+{worth}", village[VillageChoice.Drink].Gives);
            Assert.True(village.Choose(VillageChoice.Drink).IsDone);
            points += worth;
            Assert.Equal((points, after.Carried, after.Drunk, after.Time), (game.Score.Carried, game.Score.Carried, game.Drink.Level, game.Clock.Text));
        }

        Assert.Equal((80.0, 80.0, 1100, 0), (game.Clock.Minutes, game.Drink.Level, game.Score.Carried, game.Score.Total));
        VillageAnswer fifth = village.Choose(VillageChoice.Drink);
        Assert.Equal((false, "THEY POUR NO MORE FOR YOU HERE"), (fifth.IsDone, fifth.Words));
        Assert.Equal(80, game.Clock.Minutes);
    }

    [Fact]
    public void T_DRK_1b_FallsAsleep()
    {
        Game game = New();
        game.Drink.Add(85);
        Outlook after = game.Village!.After(VillageChoice.Drink);
        Assert.Equal((true, 50.0, "8:50 PM", 200), (after.FallsAsleep, after.Drunk, after.Time, after.Carried));
        VillageAnswer answer = game.Village!.Choose(VillageChoice.Drink);
        Assert.Contains("FALL ASLEEP", answer.Words);
        Assert.Contains("8:50 PM", answer.Words);
        Assert.Equal((110.0, 50.0, 200), (game.Clock.Minutes, game.Drink.Level, game.Score.Carried));
    }

    [Fact]
    public void T_VIL_4_TheDance()
    {
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
            foreach ((double late, int points) in new[] { (0.0, 300), (0.2, 180), (0.5, 0) })
            {
                Game game = New(difficulty: difficulty);
                VillageStop village = game.Village!;
                Assert.True(village.Choose(VillageChoice.Dance).IsDone);
                Assert.Equal(40, game.Clock.Minutes);
                Assert.Equal(12, village.Dance!.Steps.Count);
                Assert.False(village.Choose(VillageChoice.Drink).IsDone);
                DanceWell(village, late);
                Assert.Equal(points, game.Score.Carried);
                Assert.Equal("YOU HAVE DANCED HERE ALREADY", village.Choose(VillageChoice.Dance).Words);
                Assert.Equal(40, game.Clock.Minutes);
            }
    }

    [Fact]
    public void T_VIL_4b_HammeringIsNoDance()
    {
        double Points(params PlayerActions[] keys) => Enumerable.Range(0, 10).Average(i =>
        {
            Game game = New($"hammer {i}");
            VillageStop village = game.Village!;
            village.Choose(VillageChoice.Dance);
            for (int k = 0; village.Dance is not null; k++)
                village.StepDance(1 / 60.0, k % 6 == 0 ? keys[k / 6 % keys.Length] : PlayerActions.None);
            return game.Score.Carried;
        });

        Assert.InRange(Points(PlayerActions.StrikeLeft), 0, 80);
        Assert.InRange(Points(PlayerActions.StrikeLeft, PlayerActions.StrikeRight), 0, 80);
        Assert.Equal(0, Points(PlayerActions.StrikeLeft | PlayerActions.StrikeRight | PlayerActions.Duck | PlayerActions.Push));
    }

    [Fact]
    public void T_VIL_4c_NoThreeStepsTheSame()
    {
        for (int i = 0; i < 30; i++)
        {
            Game game = New($"steps {i}", (Difficulty)(i % 3));
            game.Village!.Choose(VillageChoice.Dance);
            IReadOnlyList<DanceStep> steps = game.Village!.Dance!.Steps;
            Assert.True(steps[0].At >= 3);
            for (int k = 2; k < steps.Count; k++)
            {
                Assert.False(steps[k].Key == steps[k - 1].Key && steps[k].Key == steps[k - 2].Key);
                Assert.True(steps[k].At - steps[k - 1].At >= 2 * game.Balance.DanceGood, "Value: two steps could be meant by one key");
            }
        }
    }

    [Fact]
    public void T_VIL_5_FoodAndShop()
    {
        Game game = New();
        VillageStop village = game.Village!;
        Assert.Equal(new VillageAnswer(false, "YOU ARE SOBER"), village.Choose(VillageChoice.Eat));
        game.Drink.Add(40);
        Assert.True(village.Choose(VillageChoice.Eat).IsDone);
        Assert.Equal((15.0, 15.0, 38), (game.Drink.Level, game.Clock.Minutes, game.Belongings.Money));
        Assert.True(village.Choose(VillageChoice.Whip).IsDone);
        Assert.Equal((23, true, DefenseKind.Whip), (game.Belongings.Money, game.Belongings.HasWhip, game.Belongings.InHand));
        Assert.Equal("YOU HAVE A WHIP", village.Choose(VillageChoice.Whip).Words);
        for (int i = 1; i <= 5; i++)
        {
            Assert.True(village.Choose(VillageChoice.Chili).IsDone);
            Assert.Equal((23 - 3 * i, i), (game.Belongings.Money, game.Belongings.Chili));
        }

        Assert.Equal("YOU CAN'T CARRY MORE THAN 5 CHILI", village.Choose(VillageChoice.Chili).Words);
        for (int i = 1; i <= 4; i++)
            Assert.True(village.Choose(VillageChoice.Arepa).IsDone);
        Assert.Equal((0, 4), (game.Belongings.Money, game.Belongings.Arepas));
        Assert.Equal(new VillageAnswer(false, "YOU HAVE ONLY 0 BOLÍVARES"), village.Choose(VillageChoice.Arepa));
        Assert.Equal(4, game.Belongings.Arepas);
        // Only food took time.
        Assert.Equal(15, game.Clock.Minutes);
    }

    [Fact]
    public void T_VIL_6b_PointsAreCarriedThroughTheNight()
    {
        Game game = New();
        game.Village!.Choose(VillageChoice.Drink);
        game.Village!.Choose(VillageChoice.Walk);
        // Out of the lamps and back again makes nothing safe.
        Goer.Go(game, game.World.Stretches[0].Main.PointAt(60));
        Goer.Go(game, game.World.Places[0].Position);
        Assert.Equal((200, 0), (game.Score.Carried, game.Score.Total));
        Step(game);
        Assert.StartsWith("E   STOP IN", game.Prompt);
        Step(game, 1, PlayerActions.Use);
        // The village remembers.
        Assert.Contains("+250", game.Village![VillageChoice.Drink].Gives);
        game.Village!.Choose(VillageChoice.Walk);
        game.TakeEvents();
        Goer.Go(game, game.World.Places[1].Position);
        Assert.Equal((0, 450), (game.Score.Carried, game.Score.Total));
        VillageReached reached = game.TakeEvents().OfType<VillageReached>().Single();
        Assert.Contains("200 PARTY POINTS ARE SAFE", reached.Caption);
    }

    [Fact]
    public void T_VIL_6c_DawnTakesThem()
    {
        foreach (VillageChoice last in new[] { VillageChoice.Drink, VillageChoice.Dance })
        {
            Game game = New(start: 595);
            VillageStop village = game.Village!;
            Assert.True(village.Choose(VillageChoice.Drink).IsDone);
            Assert.True(village.After(last).IsDawn);
            village.Choose(last);
            Assert.Equal(GameStatus.Dawn, game.Status);
            Assert.Null(game.Village);
            Assert.Equal((0, 0), (game.Score.Carried, game.Score.Total));
            Assert.Contains(game.TakeEvents(), e => e is Ended { Status: GameStatus.Dawn });
            Assert.False(village.Choose(VillageChoice.Walk).IsDone);
        }
    }

    [Fact]
    public void T_VIL_1_HeNeverComesIn()
    {
        Parallel.For(0, 4, i =>
        {
            Game game = New($"safe {i}", Difficulty.Hard, silbon: true);
            game.Drink.Add(90);
            game.Village!.Choose(VillageChoice.Walk);
            for (int s = 0; s < 60 * 60 * 29 && game.Status == GameStatus.Playing; s++)
            {
                Step(game);
                Assert.True(game.Silbon.Position.DistanceTo(game.World.Places[0].Position) >= 89.9);
                Assert.Null(game.Fight);
            }
        });
    }

    [Fact]
    public void T_VIL_9_AKeyHeldWhileTheVillageOpensDoesNothingAfterward()
    {
        Game game = New();
        game.Village!.Choose(VillageChoice.Walk);
        // Several steps are owed, and the first opens the village.
        game.Advance(0.1, new PlayerInput(1, 0, 0, true, PlayerActions.Use | PlayerActions.Push));
        Assert.NotNull(game.Village);
        Vec2 here = game.Player.Position;
        game.Village!.Choose(VillageChoice.Walk);
        Step(game);
        Assert.Null(game.Village);
        Assert.Equal(here, game.Player.Position);
    }
}
