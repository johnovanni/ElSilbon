using System.Reflection;

namespace ElSilbon.Core.Tests;

public class VillageTests
{
    /// <param name="isWelcome">The host holds out the first cup. Otherwise that has been dealt with.</param>
    internal static Game New(string seed = "party", Difficulty difficulty = Difficulty.Normal, bool silbon = false, int start = 0, bool isWelcome = false)
    {
        Game game = new(new GameOptions(seed, difficulty, StartMinute: start, SilbonOn: silbon));
        if (!isWelcome)
            NoCup(game);
        return game;
    }

    /// <summary>As if the host had been answered, without a minute gone.</summary>
    internal static void NoCup(Game game)
    {
        if (game.Village is { } village)
            typeof(VillageStop).GetProperty("IsCupOffered")!.SetValue(village, false);
    }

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
    public void T_DRK_5_TheHostOffersOneCupInEachVillage()
    {
        Game game = New(isWelcome: true);
        VillageStop village = game.Village!;
        Assert.True(village.IsCupOffered);
        // Nothing else happens before the host has an answer.
        foreach (VillageChoice choice in Enum.GetValues<VillageChoice>())
            Assert.Equal(new VillageAnswer(false, ""), village.Choose(choice));
        VillageAnswer drank = village.AnswerCup(CupAnswer.Drink);
        Assert.True(drank.IsDone && drank.Words != "");
        Assert.Equal((20.0, 15.0, 0, 40, 1), (game.Drink.Level, game.Clock.Minutes, game.Score.Carried, game.Belongings.Money, village.Past.Cups));
        Assert.False(village.IsCupOffered);
        Assert.False(village.AnswerCup(CupAnswer.Drink).IsDone);
        // Not again in the same village, but in the next.
        village.Choose(VillageChoice.Walk);
        Step(game);
        Step(game, 1, PlayerActions.Use);
        Assert.False(game.Village!.IsCupOffered);
        game.Village!.Choose(VillageChoice.Walk);
        Goer.Go(game, game.World.Places[1].Position);
        Step(game);
        Step(game, 1, PlayerActions.Use);
        Assert.Equal((1, true), (game.Village!.Index, game.Village!.IsCupOffered));
    }

    [Fact]
    public void T_DRK_5b_DecliningTakesAGoodVerse()
    {
        foreach (bool isGood in new[] { true, false })
        {
            Game game = New(isWelcome: true);
            VillageStop village = game.Village!;
            Assert.True(village.AnswerCup(CupAnswer.Decline).IsDone);
            VerseContest verses = village.Verses!;
            Assert.Equal((true, 1), (verses.IsDecline, verses.Rounds));
            VillageAnswer said = village.AnswerVerse(isGood ? verses.Now.RightOne : (verses.Now.RightOne + 1) % verses.Now.Choices.Count);
            Assert.Equal(isGood, said.IsDone);
            Assert.Equal(isGood ? (0.0, 5.0, 0) : (20.0, 20.0, 1), (Math.Round(game.Drink.Level, 6), game.Clock.Minutes, village.Past.Cups));
            Assert.Null(village.Verses);
            Assert.Equal((false, 0), (village.IsCupOffered, game.Score.Carried));
        }
    }

    [Fact]
    public void T_DRK_5c_TheCupComesRoundAgain()
    {
        foreach ((double drunk, bool again) in new[] { (0.0, false), (25, false), (45, true), (99, false) })
            foreach (bool dances in new[] { true, false })
            {
                Game game = New();
                game.Drink.Add(drunk);
                VillageStop village = game.Village!;
                if (dances)
                {
                    village.Choose(VillageChoice.Dance);
                    DanceWell(village);
                }
                else
                {
                    village.Choose(VillageChoice.Verses);
                    while (village.Verses is { } verses)
                        village.AnswerVerse(verses.Now.RightOne);
                }

                // At 99, an hour and a half of dancing leaves more than the host pours for.
                Assert.Equal(again, village.IsCupOffered);
                Assert.Equal(300, game.Score.Carried);
            }
    }

    [Fact]
    public void T_DRK_6_TheHostPoursNoMore()
    {
        Game game = New();
        game.Drink.Add(84);
        VillageStop village = game.Village!;
        Assert.Null(village[VillageChoice.Cup].WhyNot);
        game.Drink.Add(1);
        VillageAnswer answer = village.Choose(VillageChoice.Cup);
        Assert.False(answer.IsDone);
        Assert.Contains("ENOUGH, JUAN", answer.Words);
        Assert.Null(village[VillageChoice.Hammock].WhyNot);
        // Nor does the next host.
        Game late = New();
        late.Drink.Add(95);
        late.Village!.Choose(VillageChoice.Walk);
        late.Drink.Add(5);
        typeof(Game).GetMethod("StopAt", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(late, [1]);
        Assert.False(late.Village!.IsCupOffered);
    }

    [Fact]
    public void T_DRK_6b_NobodyPutsADrunkManInTheSaddle()
    {
        for (int i = 0, seen = 0; seen < 3; i++)
        {
            Game game = New($"saddle {i}");
            VillageStop village = game.Village!;
            if (village[VillageChoice.Horse].WhyNot is not null || village[VillageChoice.Mule].WhyNot is not null)
                continue;
            seen++;
            game.Drink.Add(69);
            foreach (VillageChoice ride in new[] { VillageChoice.Horse, VillageChoice.Mule, VillageChoice.Boat })
                Assert.Null(village[ride].WhyNot);
            game.Drink.Add(1);
            foreach (VillageChoice ride in new[] { VillageChoice.Horse, VillageChoice.Mule, VillageChoice.Boat })
                Assert.StartsWith("TOO DRUNK", village.Choose(ride).Words);
            Assert.Equal(40, game.Belongings.Money);
            // Nor does he get up by himself, beside the road.
            game.Drink.Add(-70);
            village.Choose(VillageChoice.Mule);
            Goer.Go(game, game.World.Stretches[0].Main.PointAt(80));
            Step(game, 1, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
            game.Drink.Add(90);
            Step(game);
            Assert.StartsWith("E   GET ON THE MULE", game.Prompt);
            game.TakeEvents();
            Step(game, 1, PlayerActions.Use);
            Assert.Null(game.Rides.Current);
            Assert.Contains(game.TakeEvents(), e => e is Refused r && r.Caption!.Contains("TOO DRUNK"));
        }
    }

    [Fact]
    public void T_DRK_6c_TooDrunkForHisMuleHeCanStillGoInAndSleep()
    {
        for (int i = 0; ; i++)
        {
            Game game = New($"mule {i}");
            if (game.Village![VillageChoice.Mule].WhyNot is not null)
                continue;
            game.Village!.Choose(VillageChoice.Mule);
            while (game.World.VillageAt(game.Player.Position) != game.World.Places[1])
            {
                double off = Vec2.WrapAngle(game.Player.Position.HeadingTo(game.World.Ahead(game.Player.Position, 18).Place) - game.Player.Heading);
                game.Advance(Game.StepSeconds, new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
            }

            Step(game, 30);
            Step(game, 1, PlayerActions.Use);
            NoCup(game);
            game.Drink.Add(80);
            game.Village!.Choose(VillageChoice.Walk);
            Assert.Null(game.Rides.Current);
            Step(game);
            Assert.StartsWith("E   STOP IN", game.Prompt);
            Step(game, 1, PlayerActions.Use);
            Assert.NotNull(game.Village);
            return;
        }
    }

    [Fact]
    public void T_DRK_1b_PassesOut()
    {
        Game game = New();
        game.Drink.Add(84);
        Outlook after = game.Village!.After(VillageChoice.Cup);
        // 15 minutes become 23 for somebody so drunk.
        Assert.Equal((true, 85.0, "8:53 PM", 0), (after.PassesOut, after.Drunk, after.Time, after.Carried));
        VillageAnswer answer = game.Village!.Choose(VillageChoice.Cup);
        Assert.Contains("PASS OUT", answer.Words);
        Assert.Contains("8:53 PM", answer.Words);
        Assert.Equal((113.0, after.Drunk, 0), (game.Clock.Minutes, Math.Round(game.Drink.Level, 6), game.Score.Carried));
    }

    [Fact]
    public void T_DRK_7_OnlyTimeHelps()
    {
        Game game = New();
        VillageStop village = game.Village!;
        Assert.Equal("YOU ARE SOBER AND AWAKE", village.Choose(VillageChoice.Hammock).Words);
        game.Drink.Add(40);
        Assert.True(village.Choose(VillageChoice.Hammock).IsDone);
        Assert.Equal((30.0, 60.0), (game.Drink.Level, game.Clock.Minutes));
        // Food and coffee make nobody sober, but the next cup here is weaker.
        Assert.True(village.Choose(VillageChoice.Eat).IsDone);
        Assert.Equal((27.5, 75.0, 38), (game.Drink.Level, game.Clock.Minutes, game.Belongings.Money));
        Assert.Equal(10, village[VillageChoice.Cup].Drunk);
        village.Choose(VillageChoice.Cup);
        Assert.Equal(35, game.Drink.Level);
        Assert.Equal("YOU HAVE EATEN HERE", village.Choose(VillageChoice.Eat).Words);
    }

    [Fact]
    public void T_DRK_5d_EatingBeforeTheCup()
    {
        Game game = New(isWelcome: true);
        VillageAnswer answer = game.Village!.AnswerCup(CupAnswer.EatFirst);
        Assert.StartsWith("YOU EAT FIRST", answer.Words);
        Assert.Equal((10.0, 30.0, 38), (game.Drink.Level, game.Clock.Minutes, game.Belongings.Money));
        Game poor = New(isWelcome: true);
        Assert.True(poor.Belongings.Money == 40);
        poor.Belongings.Pay(39);
        Assert.False(poor.Village!.AnswerCup(CupAnswer.EatFirst).IsDone);
        Assert.Equal("YOU HAVE ONLY 1 REALES", poor.Village!.WhyNotEatFirst);
        Assert.True(poor.Village!.IsCupOffered);
    }

    [Fact]
    public void T_DRK_8_ADrunkManTakesLonger()
    {
        Game game = New();
        VillageStop village = game.Village!;
        Assert.Equal((40, 25, 15, 15, 60), (village[VillageChoice.Dance].Minutes, village[VillageChoice.Verses].Minutes, village[VillageChoice.Cup].Minutes, village[VillageChoice.Eat].Minutes, village[VillageChoice.Hammock].Minutes));
        game.Drink.Add(50);
        Assert.Equal((60, 38, 23, 23, 60), (village[VillageChoice.Dance].Minutes, village[VillageChoice.Verses].Minutes, village[VillageChoice.Cup].Minutes, village[VillageChoice.Eat].Minutes, village[VillageChoice.Hammock].Minutes));
    }

    [Fact]
    public void T_VIL_4_TheDance()
    {
        foreach (Difficulty difficulty in Enum.GetValues<Difficulty>())
            foreach ((double drunk, double late, int points) in new[] { (0.0, 0.0, 300), (0, 0.2, 180), (0, 0.5, 0), (70, 0, 300), (70, 0.17, 180), (70, 0.25, 0) })
            {
                Game game = New(difficulty: difficulty);
                game.Drink.Add(drunk);
                VillageStop village = game.Village!;
                int minutes = village[VillageChoice.Dance].Minutes;
                Assert.True(village.Choose(VillageChoice.Dance).IsDone);
                Assert.Equal(minutes, game.Clock.Minutes);
                Assert.Equal(12, village.Dance!.Steps.Count);
                Assert.False(village.Choose(VillageChoice.Cup).IsDone);
                DanceWell(village, late);
                Assert.Equal(points, game.Score.Carried);
                NoCup(game);
                Assert.Equal("YOU HAVE DANCED HERE ALREADY", village.Choose(VillageChoice.Dance).Words);
                Assert.Equal(minutes, game.Clock.Minutes);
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
    public void T_VIL_5_TheShop()
    {
        Game game = New();
        VillageStop village = game.Village!;
        Assert.True(village.Choose(VillageChoice.Eat).IsDone);
        Assert.Equal((0.0, 15.0, 38), (game.Drink.Level, game.Clock.Minutes, game.Belongings.Money));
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
        Assert.Equal(new VillageAnswer(false, "YOU HAVE ONLY 0 REALES"), village.Choose(VillageChoice.Arepa));
        Assert.Equal(4, game.Belongings.Arepas);
        // Only food took time.
        Assert.Equal(15, game.Clock.Minutes);
    }

    [Fact]
    public void T_VIL_6b_PointsAreCarriedThroughTheNight()
    {
        Game game = New();
        game.Village!.Choose(VillageChoice.Dance);
        DanceWell(game.Village!);
        game.Village!.Choose(VillageChoice.Walk);
        // Out of the lamps and back again makes nothing safe.
        Goer.Go(game, game.World.Stretches[0].Main.PointAt(60));
        Goer.Go(game, game.World.Places[0].Position);
        Assert.Equal((300, 0), (game.Score.Carried, game.Score.Total));
        Step(game);
        Assert.StartsWith("E   STOP IN", game.Prompt);
        Step(game, 1, PlayerActions.Use);
        // The village remembers.
        NoCup(game);
        Assert.Equal("YOU HAVE DANCED HERE ALREADY", game.Village![VillageChoice.Dance].WhyNot);
        game.Village!.Choose(VillageChoice.Walk);
        game.TakeEvents();
        Goer.Go(game, game.World.Places[1].Position);
        Assert.Equal((0, 550), (game.Score.Carried, game.Score.Total));
        VillageReached reached = game.TakeEvents().OfType<VillageReached>().Single();
        Assert.Contains("THE 300 YOU CARRIED ARE SAFE", reached.Caption);
    }

    [Fact]
    public void T_VIL_6c_DawnTakesThem()
    {
        foreach (VillageChoice last in new[] { VillageChoice.Cup, VillageChoice.Verses, VillageChoice.Hammock })
        {
            Game game = New(start: 576);
            VillageStop village = game.Village!;
            game.Drink.Add(20);
            Assert.True(village.Choose(VillageChoice.Dance).IsDone);
            DanceWell(village);
            Assert.Equal(300, game.Score.Carried);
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
    public void T_VIL_6d_DawnWhileTheHostWaits()
    {
        foreach (CupAnswer answer in new[] { CupAnswer.Drink, CupAnswer.EatFirst, CupAnswer.Decline })
        {
            Game game = New(start: 626, isWelcome: true);
            VillageStop village = game.Village!;
            village.AnswerCup(answer);
            if (village.Verses is { } verses)
                village.AnswerVerse((verses.Now.RightOne + 1) % verses.Now.Choices.Count);
            Assert.Equal(GameStatus.Dawn, game.Status);
            Assert.Single(game.TakeEvents(), e => e is Ended);
            Assert.Equal(0, village.Past.Cups);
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
                Assert.True(game.Silbon.Position.DistanceTo(game.World.Places[0].Position) >= 89.9 || game.World.River!.Nearest(game.Silbon.Position).Distance < 8, "Value: among the lamps");
                Assert.True(game.Silbon.Position.DistanceTo(game.World.Places[0].Position) > 60);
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
        NoCup(game);
        game.Village!.Choose(VillageChoice.Walk);
        Step(game);
        Assert.Null(game.Village);
        Assert.Equal(here, game.Player.Position);
    }
}
