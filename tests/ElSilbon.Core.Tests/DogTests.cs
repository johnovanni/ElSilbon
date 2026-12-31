namespace ElSilbon.Core.Tests;

public class DogTests
{
    private const double Dt = Game.StepSeconds;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);
    private static readonly World W = WorldGenerator.Create(5, 2, B);

    private sealed class Scene
    {
        public readonly DogPack Pack;
        public readonly Silbon Him;
        public readonly List<GameEvent> Events = [];
        public Vec2 Player;
        public Fight? Fight;

        /// <param name="distance">From the player to him.</param>
        public Scene(int dogs, double distance, ulong seed = 1, double bravery = 0.65, bool tureco = false)
        {
            Player = W.Stretches[0].Main.PointAt(600);
            Him = new Silbon(Player + new Vec2(distance, 0), W, B, new SeededRandom(1));
            Pack = new DogPack(Enumerable.Range(0, dogs).Select(i => new Dog($"Dog{i}", "Dog", Player, bravery, tureco, 0)), B, new SeededRandom(seed));
            foreach (Dog dog in Pack.All)
                Pack.Befriend(dog);
        }

        public Dog First => Pack.All[0];

        public void Go(double seconds, Action? each = null)
        {
            for (int i = 0; i < Math.Round(seconds / Dt); i++)
            {
                Fight?.Step(Dt);
                Events.AddRange(Pack.Step(Player, 0, Him, Fight, Dt));
                each?.Invoke();
            }
        }

        public IEnumerable<DogDeed> Deeds => Events.OfType<DogDid>().Select(e => e.Deed);
    }

    [Fact]
    public void T_DOG_1_ThreeFollowForAnArepaEach()
    {
        Game game = new(GameOptions.Short("dogs", Difficulty.Normal, silbonOn: false));
        // Those by the way: in a village a dog that can't be won gives way to the shop.
        var lost = new Queue<Dog>(game.Dogs.All.Where(d => d.State == DogState.Lost && game.World.VillageAt(d.Position) is null).Take(4));
        Assert.Equal(4, lost.Count);
        game.Belongings.AddArepas(1);
        for (int i = 1; i <= 4; i++)
        {
            Dog dog = lost.Dequeue();
            Goer.Go(game, dog.Position);
            game.Advance(Dt, default);
            Assert.Contains(i < 4 ? "AREPA" : "THREE DOGS ALREADY FOLLOW YOU", game.Prompt);
            game.TakeEvents();
            int arepas = game.Belongings.Arepas;
            Assert.True(arepas > 0);
            game.Advance(Dt, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            Assert.Equal((Math.Min(i, 3), i < 4 ? arepas - 1 : arepas), (game.Dogs.Friends.Count, game.Belongings.Arepas));
            Assert.Equal(i < 4 ? DogState.Following : DogState.Lost, dog.State);
            if (i == 4)
                Assert.Contains(game.TakeEvents(), e => e.Caption == "THREE DOGS ALREADY FOLLOW YOU");
            else
                Assert.Contains(game.TakeEvents(), e => e is DogDid { Deed: DogDeed.Joined } d && d.Dog == dog && d.Caption!.Contains(dog.Meaning));
        }
    }

    [Fact]
    public void T_DOG_1b_NoArepaNoFriend()
    {
        Game game = new(GameOptions.Short("dogs", Difficulty.Normal, silbonOn: false));
        while (game.Belongings.Arepas > 0)
            game.Belongings.SpendArepa();
        Goer.Go(game, game.Dogs.All[0].Position);
        game.Advance(Dt, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        Assert.Contains(game.TakeEvents(), e => e.Caption == "YOU HAVE NO AREPA TO GIVE");
        Assert.Empty(game.Dogs.Friends);
    }

    [Fact]
    public void T_DOG_1c_TheyKeepUpWithARunner()
    {
        var scene = new Scene(3, 5000);
        RoadPath road = W.Stretches[0].Main;
        double along = 600;
        scene.Go(20, () =>
        {
            along += B.RunSpeed * Dt;
            scene.Player = road.PointAt(along);
        });
        Assert.All(scene.Pack.Friends, d => Assert.InRange(d.Position.DistanceTo(scene.Player), 1.5, 14));
        // Not in one another's place.
        Assert.True(scene.Pack.Friends[0].Position.DistanceTo(scene.Pack.Friends[1].Position) > 1.5);
    }

    [Fact]
    public void T_DOG_2_TheyWarn()
    {
        var scene = new Scene(2, 201);
        scene.Go(0.5);
        Assert.False(scene.Pack.IsGrowling);
        Assert.DoesNotContain(scene.Events, e => e is DogsGrowl);
        scene = new Scene(2, 199);
        scene.Go(2.5);
        Assert.True(scene.Pack.IsGrowling);
        Assert.Equal("YOUR DOGS GROWL AND POINT AT HIM!", Assert.Single(scene.Events.OfType<DogsGrowl>()).Caption);
        Assert.All(scene.Pack.Friends, d => Assert.Equal(0, Vec2.WrapAngle(d.Heading - d.Position.HeadingTo(scene.Him.Position)), 2));
    }

    [Fact]
    public void T_DOG_3_SentWithinFortyMeters()
    {
        var far = new Scene(1, 41, bravery: 1);
        far.Events.AddRange(far.Pack.Send(far.Him, 41));
        Assert.Equal("HE IS TOO FAR AWAY FOR THE DOGS", far.Events.OfType<Refused>().Single().Caption);
        Assert.Equal(DogState.Following, far.First.State);

        var near = new Scene(1, 39, bravery: 1);
        near.Events.AddRange(near.Pack.Send(near.Him, 39));
        Assert.Equal(DogState.Attacking, near.First.State);
        Assert.Contains(DogDeed.Attacked, near.Deeds);
        // While he is bitten in the open he stands still, however near the player is.
        Vec2? place = null;
        near.Go(6, () =>
        {
            if (near.First.IsBiting)
                place ??= near.Him.Position;
            if (place is null || !near.First.IsBiting)
                return;
            near.Him.Step(new SilbonSenses(near.Player, 0, false, false, false, 999, 250), Dt);
            Assert.Equal(place.Value, near.Him.Position);
            Assert.False(near.Him.HasCaught);
        });
        Assert.NotNull(place);
    }

    [Fact]
    public void T_DOG_3b_InAFightTheyWaitToBeSent()
    {
        var scene = new Scene(2, 2, bravery: 1) { Fight = new Fight(B, new SeededRandom(2)) };
        scene.Go(3);
        Assert.All(scene.Pack.Friends, d => Assert.Equal(DogState.Following, d.State));
        scene.Pack.Send(scene.Him, 2);
        scene.Go(2);
        Assert.All(scene.Pack.Friends, d => Assert.True(d.IsBiting));
    }

    [Theory]
    [InlineData(false, 2, 2)]
    [InlineData(true, 4, 4)]
    public void T_DOG_4_WhatABiteDoes(bool tureco, double grip, double courage)
    {
        for (ulong seed = 0; seed < 20; seed++)
        {
            var scene = new Scene(1, 2, seed, 1, tureco) { Fight = new Fight(B with { ClosedGrip = 0, GripPerSecond = 8 }, new SeededRandom(2)) };
            scene.Pack.Send(scene.Him, 2);
            scene.Go(4);
            Assert.True(scene.First.IsBiting);
            (double gripBefore, double before) = (scene.Fight.Grip, scene.Him.Courage);
            scene.Go(1);
            Assert.Equal(gripBefore + 8 - grip, scene.Fight.Grip, 3);
            Assert.Equal(before - courage, scene.Him.Courage, 3);

            var whole = new Scene(1, 2, seed, 1) { Fight = new Fight(B, new SeededRandom(2)) };
            double bitten = 0;
            whole.Pack.Send(whole.Him, 2);
            whole.Go(16, () => bitten += whole.First.IsBiting ? Dt : 0);
            Assert.InRange(bitten, 5.9, 12.1);
            Assert.True(whole.First is { State: DogState.Following, IsTired: true });
        }
    }

    [Fact]
    public void T_DOG_5_HowOftenTheyAttack()
    {
        foreach ((int dogs, double expected) in new[] { (1, 0.65), (2, 0.75), (3, 0.84) })
        {
            var braveries = new SeededRandom(3);
            int attacked = 0;
            for (int i = 0; i < 10_000; i++)
            {
                var scene = new Scene(dogs, 30, (ulong)i, braveries.Range(B.DogBraveryLeast, B.DogBraveryMost));
                scene.Pack.Send(scene.Him, 30);
                attacked += scene.Pack.Friends.Count(d => d.State == DogState.Attacking);
            }

            Assert.InRange(attacked / (10_000.0 * dogs), expected - 0.015, expected + 0.015);
        }
    }

    [Fact]
    public void T_DOG_6_BackAgainAndTired()
    {
        var away = new Scene(1, 30, bravery: 0);
        away.Events.AddRange(away.Pack.Send(away.Him, 30));
        Assert.Equal(DogState.RunningOff, away.First.State);
        Assert.Contains(DogDeed.RanOff, away.Deeds);
        double gone = 0;
        away.Go(130, () => gone += away.First.State == DogState.Following ? 0 : Dt);
        Assert.InRange(gone, 60, 121);
        Assert.Contains(DogDeed.CameBack, away.Deeds);
        Assert.False(away.First.IsTired);

        // Or it waits at the next village.
        var waits = new Scene(1, 30, bravery: 0);
        waits.Pack.Send(waits.Him, 30);
        waits.Go(10);
        waits.Events.AddRange(waits.Pack.Rest(waits.Player));
        Assert.Equal(DogState.Following, waits.First.State);
        Assert.Contains(DogDeed.CameBack, waits.Deeds);

        var tired = new Scene(1, 30, bravery: 1);
        tired.Pack.Send(tired.Him, 30);
        tired.Go(20);
        Assert.True(tired.First.IsTired);
        Assert.Equal("NO DOG IS READY", tired.Pack.Send(tired.Him, 30).Single().Caption);
        tired.Fight = new Fight(B, new SeededRandom(2));
        tired.Go(2);
        Assert.Equal(DogState.Following, tired.First.State);
        tired.Fight = null;
        tired.Pack.Rest(tired.Player);
        Assert.False(tired.First.IsTired);
    }

    [Fact]
    public void T_DOG_6b_NoneIsLostWhenHeLeaves()
    {
        foreach (bool bites in new[] { false, true })
        {
            var scene = new Scene(2, 35, bravery: 1);
            scene.Pack.Send(scene.Him, 35);
            scene.Go(bites ? 3.5 : 0.2);
            Assert.Equal(bites, scene.First.IsBiting);
            scene.Him.Frighten(100);
            scene.Him.Step(new SilbonSenses(scene.Player, 0, false, false, false, 999, 250), Dt);
            Assert.Equal(SilbonStateKind.DrivenOff, scene.Him.State);
            scene.Go(6);
            Assert.All(scene.Pack.Friends, d =>
            {
                Assert.Equal((DogState.Following, bites), (d.State, d.IsTired));
                Assert.InRange(d.Position.DistanceTo(scene.Player), 0, 12);
            });
            Assert.False(scene.Pack.IsGrowling);
        }
    }

    [Fact]
    public void T_DOG_6c_AVillageRestsADogThatIsStillAttacking()
    {
        var scene = new Scene(1, 30, bravery: 1);
        scene.Pack.Send(scene.Him, 30);
        scene.Go(3);
        Assert.True(scene.First.IsBiting);
        scene.Pack.Rest(scene.Player);
        scene.Go(15);
        Assert.True(scene.First is { State: DogState.Following, IsTired: false, IsBiting: false });
    }

    [Fact]
    public void T_DOG_8b_TheScreenSaysThatADogHoldsHim()
    {
        for (int i = 0; ; i++)
        {
            Game game = new(GameOptions.Short($"holds {i}", Difficulty.Normal));
            bool bitten = false;
            new Fighter(1, true, i).Play(game, g =>
            {
                // At the door the screen says what helps there (T-HOM-9).
                if (g.Fight is not null || g.HomeCount is not null || !g.Dogs.Friends.Any(d => d.IsBiting))
                    return;
                bitten = true;
                Assert.StartsWith("A DOG HOLDS HIM", g.Caption.Main.Replace("THE DOGS HOLD HIM", "A DOG HOLDS HIM"));
                Assert.Contains("RUN OR HIDE", g.Caption.Main);
            });
            if (bitten)
                return;
        }
    }

    [Fact]
    public void T_DOG_7_Tureco()
    {
        for (int i = 0; i < 1000; i++)
        {
            var scene = new Scene(1, 30, (ulong)i, 0.4, tureco: true);
            scene.Pack.Send(scene.Him, 30);
            Assert.Equal(DogState.Attacking, scene.First.State);
        }
    }

    [Fact]
    public void T_DOG_4b_ThreeBraveDogsCanDriveHimOffButRarely()
    {
        int won = Enumerable.Range(0, 100).Count(i =>
        {
            // Sent early, before he has taken hold.
            var scene = new Scene(3, 30, (ulong)i, 1);
            scene.Pack.Send(scene.Him, 30);
            bool gone = false;
            scene.Go(16, () => gone |= scene.Him.Courage <= 0);
            return gone;
        });
        Assert.InRange(won, 1, 20);
    }

    [Fact]
    public void T_DOG_11_TheFirstToBiteHoldsAnArm()
    {
        var scene = new Scene(3, 2, bravery: 1) { Fight = new Fight(B with { GripPerSecond = 0, ClosedGrip = 0 }, new SeededRandom(2)) };
        Assert.Null(scene.Pack.HeldArm);
        scene.Pack.Send(scene.Him, 2);
        var held = new List<Side?>();
        scene.Go(20, () =>
        {
            Side? now = scene.Pack.HeldArm;
            Assert.Equal(scene.Pack.Friends.Any(d => d.IsBiting), now is not null);
            if (held.Count == 0 || held[^1] != now)
                held.Add(now);
            if (now is null)
                return;
            // It is the arm on the side where that dog is.
            Vec2 toHim = scene.Him.Position - scene.Player;
            Assert.Contains(scene.Pack.Friends.Where(d => d.IsBiting), d =>
            {
                Vec2 toDog = d.Position - scene.Him.Position;
                return toDog.X * toHim.Y - toDog.Y * toHim.X > 0 == (now == Side.Right);
            });
        });
        // One after the other, and never to and fro.
        Assert.InRange(held.Count, 3, 5);
        Assert.Contains(Side.Left, held);
        Assert.Null(held[^1]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(7)]
    public void T_DOG_12_TheyStopAndPoint(double speed)
    {
        // North along a line, with him beside it, so that the direction to him changes on the way.
        foreach (double side in new[] { 60.0, -60 })
        {
            var scene = new Scene(3, 1000);
            Vec2 start = scene.Player;
            scene.Go(2);
            Assert.DoesNotContain(scene.Pack.Friends, d => d.IsPointing);
            var him = new Silbon(start + new Vec2(side, 60), W, B, new SeededRandom(1));
            double pointing = 0, all = 0, inView = 0;
            var pointed = new HashSet<Dog>();
            for (int i = 0; i < 60 * 12; i++)
            {
                scene.Player += new Vec2(0, speed * Dt);
                scene.Pack.Step(scene.Player, 0, him, null, Dt);
                foreach (Dog dog in scene.Pack.Friends)
                {
                    all++;
                    if (!dog.IsPointing)
                        continue;

                    pointing++;
                    pointed.Add(dog);
                    Assert.Equal(0, dog.Speed);
                    Assert.Equal(0, Vec2.WrapAngle(dog.Heading - dog.Position.HeadingTo(him.Position)), 6);
                    inView += dog.Position.Y > scene.Player.Y + 2 ? 1 : 0;
                }

                Assert.All(scene.Pack.Friends, d => Assert.True(d.Position.DistanceTo(scene.Player) < 20));
            }

            Assert.Equal(3, pointed.Count);
            Assert.True(pointing / all > (speed < 1 ? 0.95 : speed < 5 ? 0.4 : 0.2), $"Value: they point {pointing / all:P0} of the time at {speed} m/s");
            Assert.True(inView / pointing > 0.95, $"Value: in front {inView / pointing:P0}");
        }
    }

    [Fact]
    public void T_DOG_12b_ARunningDogLooksWhereItRuns()
    {
        var scene = new Scene(1, 100);
        for (int i = 0; i < 60 * 10; i++)
        {
            Vec2 before = scene.First.Position;
            scene.Player += new Vec2(0, 4 * Dt);
            scene.Go(Dt);
            if (scene.First.Speed > 1)
                Assert.Equal(0, Vec2.WrapAngle(before.HeadingTo(scene.First.Position) - scene.First.Heading), 2);
        }
    }

    [Fact]
    public void T_DOG_12c_TheyPointWhereThePlayerLooks()
    {
        var scene = new Scene(3, 100);
        scene.Go(3);
        Assert.All(scene.Pack.Friends, d => Assert.True(d.IsPointing));
        // The player turns round. They run to where they can be seen, and point again.
        for (int i = 0; i < 60 * 5; i++)
            scene.Pack.Step(scene.Player, Math.PI, scene.Him, null, Dt);
        Assert.All(scene.Pack.Friends, d => Assert.True(d.IsPointing && d.Position.Y < scene.Player.Y - 3));
        // Nothing to point at any more.
        scene.Him.Frighten(100);
        scene.Him.Step(new SilbonSenses(scene.Player, 0, false, false, false, 999, 250), Dt);
        scene.Go(0.1);
        Assert.DoesNotContain(scene.Pack.Friends, d => d.IsPointing);
    }

    [Theory]
    [InlineData(0.2)]
    [InlineData(0.4)]
    [InlineData(-0.8)]
    [InlineData(1.6)]
    public void T_DOG_12d_TheyDontDitherWhenThePlayerTurnsSlowly(double turning)
    {
        var scene = new Scene(3, 100);
        scene.Go(3);
        int changes = 0;
        bool[] before = [.. scene.Pack.Friends.Select(d => d.IsPointing)];
        for (int i = 0; i < 60 * 20; i++)
        {
            scene.Pack.Step(scene.Player, i * Dt * turning, scene.Him, null, Dt);
            bool[] now = [.. scene.Pack.Friends.Select(d => d.IsPointing)];
            changes += now.Zip(before).Count(b => b.First != b.Second);
            before = now;
        }

        Assert.True(changes <= 60, $"Value: {changes} changes in 20 seconds");
    }

    /// <summary>Dogs that have just attacked, far from him now.</summary>
    private static Scene Tired(int dogs)
    {
        var scene = new Scene(dogs, 30, bravery: 1);
        scene.Pack.Send(scene.Him, 30);
        scene.Player += new Vec2(1, 0);
        while (scene.Pack.Friends.Any(d => !d.IsTired))
        {
            // Walking about, so that none rests yet.
            scene.Player += new Vec2(0, 4 * Dt);
            scene.Go(Dt);
        }

        scene.Events.Clear();
        return scene;
    }

    [Fact]
    public void T_DOG_13_InOnePlaceTheyRest()
    {
        Scene scene = Tired(2);
        scene.Go(20);
        Assert.All(scene.Pack.Friends, d => Assert.InRange(d.Rested, 0.3, 0.6));
        // Walking on keeps what they have, however slowly.
        double before = scene.First.Rested;
        for (int i = 0; i < 60 * 20; i++)
        {
            scene.Player += new Vec2(0, 1.2 * Dt);
            scene.Go(Dt);
        }

        Assert.InRange(scene.First.Rested, before, before + 0.02);
        Assert.True(scene.First.IsTired);
        scene.Go(30);
        Assert.All(scene.Pack.Friends, d => Assert.True(d.IsReady));
        Assert.Equal(2, scene.Deeds.Count(d => d == DogDeed.Rested));

        // Not while he holds the player.
        scene = Tired(1);
        double was = scene.First.Rested;
        scene.Fight = new Fight(B with { GripPerSecond = 0, ClosedGrip = 0 }, new SeededRandom(1));
        scene.Go(60);
        Assert.Equal(was, scene.First.Rested);
    }

    private static void Run(Scene scene, double seconds, double speed)
    {
        for (int i = 0; i < seconds * 60; i++)
        {
            scene.Player += new Vec2(0, speed * Dt);
            scene.Go(Dt);
        }
    }

    [Fact]
    public void T_DOG_14_ATiredDogCantKeepUpWithARunner()
    {
        Scene scene = Tired(1);
        Run(scene, 5, B.RunSpeed);
        Assert.True(scene.First is { State: DogState.Following, IsFallingBehind: true });
        Run(scene, 2, B.RunSpeed);
        Assert.Equal(DogState.LeftBehind, scene.First.State);
        Assert.Equal(DogDeed.FellBehind, Assert.Single(scene.Deeds));
        Vec2 place = scene.First.Position;
        Run(scene, 30, B.WalkSpeed);
        Assert.Equal(place, scene.First.Position);
        Assert.False(scene.Pack.IsGrowling);
        Assert.Equal("NO DOG IS READY", scene.Pack.Send(scene.Him, 30).Single().Caption);

        // It finds the player again, rested.
        double gone = 32;
        while (scene.First.State == DogState.LeftBehind)
        {
            Run(scene, 1, B.WalkSpeed);
            gone++;
        }

        Assert.InRange(gone, B.DogAwayShortest - 2, B.DogAwayLongest + 2);
        Assert.Contains(DogDeed.CameBack, scene.Deeds);
        Assert.True(scene.First.IsReady);
        Assert.InRange(scene.First.Position.DistanceTo(scene.Player), 0, 45);

        // A fresh dog runs along for as long as one likes, and a tired one walks along.
        var fresh = new Scene(1, 5000);
        Run(fresh, 60, B.RunSpeed);
        Assert.True(fresh.First.IsReady);
        scene = Tired(1);
        Run(scene, 60, B.WalkSpeed);
        Assert.Equal(DogState.Following, scene.First.State);
    }

    [Fact]
    public void T_DOG_14b_OneCanGoBackForIt()
    {
        Scene scene = Tired(1);
        Run(scene, 7, B.RunSpeed);
        Assert.Equal(DogState.LeftBehind, scene.First.State);
        // Running on past it, it stays. Whoever stops beside it has it back.
        scene.Player = scene.First.Position + new Vec2(2, 0);
        Run(scene, 0.5, B.WalkSpeed);
        Assert.Equal(DogState.LeftBehind, scene.First.State);
        scene.Go(1.5);
        Assert.Equal(DogState.Following, scene.First.State);

        scene = Tired(1);
        Run(scene, 7, B.RunSpeed);
        Run(scene, 10, B.WalkSpeed);
        Run(scene, 11, -B.WalkSpeed);
        Assert.Equal(DogState.Following, scene.First.State);
        Assert.Contains(DogDeed.CameBack, scene.Deeds);

        // In a village all of them are waiting.
        scene = Tired(2);
        Run(scene, 7, B.RunSpeed);
        Assert.Equal(2, scene.Pack.Rest(scene.Player).Count);
        Assert.All(scene.Pack.Friends, d => Assert.True(d.IsReady));
    }

    [Fact]
    public void T_DOG_15_AllTiredDogsAreNamedTogether()
    {
        int together = 0;
        Parallel.For(0, 30, n =>
        {
            Game game = new(GameOptions.Short($"tired {n}", Difficulty.Easy));
            bool inFight = false;
            new Fighter(0.95, true, n).Play(game, g =>
            {
                foreach (GameEvent e in g.TakeEvents())
                {
                    Assert.False(e is DogDid { Deed: DogDeed.Tired or DogDeed.Rested or DogDeed.FellBehind });
                    if (e is not DogsChanged { News: DogNews.Tired } news)
                        continue;
                    // Never in the middle of a fight, and then everyone who is tired.
                    Assert.Null(g.Fight);
                    Assert.Equal(g.Dogs.Friends.Where(d => d.IsTired && d.State == DogState.Following).Select(d => d.Name), news.Names);
                    // Nobody is told to stand still while he is near.
                    Assert.Equal(g.Silbon.State == SilbonStateKind.DrivenOff || g.Silbon.Position.DistanceTo(g.Player.Position) > 200, news.CanRest);
                    if (news.Names.Count > 1 && inFight)
                        Interlocked.Increment(ref together);
                }

                inFight = g.Fight is not null;
            });
        });

        Assert.True(together > 0);
        Assert.Equal("MIEL IS TIRED.\nStay in one place to let it rest. Don't run.", new DogsChanged(["MIEL"], DogNews.Tired).Caption);
        Assert.Equal("MIEL, RAYO AND PINTO ARE TIRED.\nStay in one place to let them rest. Don't run.", new DogsChanged(["MIEL", "RAYO", "PINTO"], DogNews.Tired).Caption);
        Assert.Equal("MIEL AND RAYO ARE RESTED AND READY", new DogsChanged(["MIEL", "RAYO"], DogNews.Rested).Caption);
        Assert.Equal("MIEL AND RAYO ARE TOO TIRED TO RUN, AND STAY BEHIND.\nThey will find you again.", new DogsChanged(["MIEL", "RAYO"], DogNews.LeftBehind).Caption);
        Assert.Equal("MIEL IS TIRED.", new DogsChanged(["MIEL"], DogNews.Tired, false).Caption);
    }
}
