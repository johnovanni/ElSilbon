using System.Reflection;
namespace ElSilbon.Core.Tests;

public class FindTests
{
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    [Fact]
    public void T_ENC_3_WhereThingsAre()
    {
        int cats = 0, turecos = 0;
        for (ulong seed = 0; seed < 200; seed++)
        {
            World world = WorldGenerator.Create(seed, 2, B);
            (IReadOnlyList<Find> finds, IReadOnlyList<Dog> dogs) = FindGenerator.Create(world, B);
            Assert.Contains(finds, f => f.Kind == FindKind.Chili);
            foreach (Find cat in finds.Where(f => f.Kind == FindKind.Garrocha))
            {
                cats++;
                Assert.True(world.Stretches.Min(s => s.Main.Nearest(cat.Position).Distance) > 15, $"Value: seed {seed}");
            }

            Assert.True(finds.Count(f => f.Kind == FindKind.Garrocha) <= 1);
            // The first dog comes before the first fork, so nobody misses it. One more is in the village.
            Assert.Contains(dogs, d => world.Stretches[0].Main.Nearest(d.Position) is var n && n.Distance < 6 && n.Along is > 35 and < 110);
            Assert.Contains(dogs, d => d.Position.DistanceTo(world.Places[1].Position) < B.LampReach);
            Assert.Equal(dogs.Count, dogs.Select(d => d.Name).Distinct().Count());
            Assert.True(dogs.Count(d => d.IsTureco) <= 1);
            turecos += dogs.Count(d => d.IsTureco);
            foreach (Vec2 place in finds.Select(f => f.Position).Concat(dogs.Select(d => d.Position)))
                Assert.True(world.NearestWay(place).Distance < B.UseDistance, "Value: out of reach from the way");
            // The same map has the same things.
            Assert.Equal(finds.Select(f => (f.Kind, f.Position)), FindGenerator.Create(world, B).Finds.Select(f => (f.Kind, f.Position)));
        }

        Assert.InRange(cats, 70, 130);
        Assert.InRange(turecos, 12, 50);
    }

    [Fact]
    public void T_DOG_17_NoTwoDogsShareAName()
    {
        // In whole nights, with Juan's own two at the door.
        for (int i = 0; i < 300; i++)
        {
            Game game = new(new GameOptions($"names {i}", Difficulty.Normal));
            IReadOnlyList<Dog> dogs = game.Dogs.All;
            Assert.Equal(2, dogs.Count(d => d.IsHomeDog));
            Assert.True(dogs.Select(d => d.Name).Distinct().Count() == dogs.Count, $"Value: night {i}: {string.Join(", ", dogs.Select(d => d.Name).Order())}");
            Assert.True(dogs.Select(d => d.Meaning).Distinct().Count() == dogs.Count, $"Value: night {i}: {string.Join(", ", dogs.Select(d => d.Meaning).Order())}");
        }
    }

    [Fact]
    public void T_ENC_3b_PickingUp()
    {
        Game game = new(GameOptions.Short("finds", Difficulty.Normal, silbonOn: false));
        Assert.Null(game.Prompt);
        // Not the bush by Juan's fence: on a night without him the night ends at the village of home.
        Find[] chili = [.. game.Finds.Where(f => f.Kind == FindKind.Chili && f.Position.DistanceTo(game.World.HomeHouse.Door) > 30)];
        int carried = 0;
        foreach (Find find in chili)
        {
            Goer.Go(game, find.Position);
            game.Advance(Game.StepSeconds, default);
            bool full = carried == 5;
            // With a full bag the screen says so before E is pressed (ES-022).
            Assert.StartsWith(full ? "NO ROOM FOR THE CHILI" : "E   PICK THE CHILI", game.Prompt);
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            carried = Math.Min(5, carried + find.Count);
            Assert.Equal(carried, game.Belongings.Chili);
            Assert.Equal(!full, find.IsTaken);
            Assert.Contains(game.TakeEvents(), e => full ? e is Refused { Why: "YOU CAN'T CARRY MORE THAN 5 CHILI" } : e is Told);
        }

        Assert.True(chili.Length >= 4);
    }

    [Fact]
    public void T_ENC_3c_TheGarrocha()
    {
        for (int i = 0; ; i++)
        {
            Game game = new(GameOptions.Short($"cat {i}", Difficulty.Normal, silbonOn: false));
            if (game.Finds.FirstOrDefault(f => f.Kind == FindKind.Garrocha) is not { } cat)
                continue;
            Goer.Go(game, cat.Position);
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            Assert.Equal((8, DefenseKind.Garrocha, true), (game.Belongings.GarrochaStrikes, game.Belongings.InHand, cat.IsTaken));
            return;
        }
    }

    [Fact]
    public void T_ENC_9_Coins()
    {
        for (int i = 0; i < 200; i++)
        {
            World world = WorldGenerator.Create((ulong)i, 5, B);
            Find[] coins = [.. FindGenerator.Create(world, B).Finds.Where(f => f.Kind == FindKind.Coins)];
            Assert.InRange(coins.Sum(c => c.Count), 25, 80);
            foreach (Stretch stretch in world.Stretches)
                Assert.Contains(coins, c => world.NearestWay(c.Position).Stretch == stretch);
            // Coins in a hut lie inside it, by its door.
            Assert.All(coins.Where(c => !c.IsInHut), c => Assert.InRange(world.NearestWay(c.Position).Distance, 0, B.UseDistance));
        }

        Game game = new(GameOptions.Short("coins", Difficulty.Normal, silbonOn: false));
        Find find = game.Finds.First(f => f.Kind == FindKind.Coins);
        Goer.Go(game, find.Position);
        game.Advance(Game.StepSeconds, default);
        Assert.StartsWith("E   PICK UP", game.Prompt);
        int before = game.Belongings.Money;
        for (int i = 0; i < 3; i++)
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
        Assert.Equal(before + find.Count, game.Belongings.Money);
        Assert.Contains(game.TakeEvents(), e => e is Told t && t.What.Contains($"{find.Count} REALES"));
    }

    /// <summary>A night with a mule waiting beside a chili bush of the road, and Juan at both, on foot, with a full bag.</summary>
    private static (Game Game, Mule Mule, Find Bush) AtABushWithAMule()
    {
        for (int seed = 0; ; seed++)
        {
            Game game = VillageTests.New($"bush {seed}");
            if (game.Rides.MuleAt(0) is not { } mule)
                continue;
            VillageTests.NoCup(game);
            game.Village!.Choose(VillageChoice.Mule);
            Find bush = game.Finds.First(f => f.Kind == FindKind.Chili && !f.IsInHut && game.World.NearestWay(f.Position) is { IsMain: true, Stretch.Index: 0 });
            Vec2 at = bush.Position + (game.World.NearestWay(bush.Position).Stretch.Main.PointAt(game.World.NearestWay(bush.Position).Along) - bush.Position).Normalized() * 2;
            game.Player.GetType().GetMethod("StepTo", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(game.Player, [at, 0.0]);
            game.Belongings.AddChili(9);
            game.Advance(Game.StepSeconds, default);
            game.TakeEvents();
            return (game, mule, bush);
        }
    }

    private static void Press(Game game) => game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));

    /// <summary>ES-022: chili that can't be taken came before the mule, and Juan couldn't get on again.</summary>
    [Fact]
    public void T_FND_1_AFullBagNeverStandsBeforeAMule()
    {
        (Game game, Mule mule, Find bush) = AtABushWithAMule();
        // In the saddle, E gets off: there is no room for the chili. The screen says so.
        Assert.Contains("NO ROOM", game.Prompt);
        Press(game);
        Assert.Null(game.Rides.Current);
        game.Advance(Game.StepSeconds, default);
        Assert.StartsWith("E   GET ON THE MULE", game.Prompt);
        Assert.Contains("NO ROOM", game.Prompt);
        Press(game);
        Assert.Same(mule, game.Rides.Current);
        Assert.False(bush.IsTaken);
    }

    /// <summary>Riding fast past a bush with a full bag: slowing down would bring nothing, so E gets off, as the screen says.</summary>
    [Fact]
    public void T_FND_1d_NothingToSlowDownFor()
    {
        (Game game, Mule mule, _) = AtABushWithAMule();
        typeof(Mount).GetProperty("Speed")!.SetValue(mule, game.Balance.SlowEnough + 2);
        Press(game);
        Assert.DoesNotContain(game.TakeEvents(), e => e.Caption is { } caption && caption.StartsWith("TOO FAST", StringComparison.Ordinal));
        Assert.Null(game.Rides.Current);
    }

    [Fact]
    public void T_FND_1b_WithRoomTheChiliComesFirst()
    {
        (Game game, _, Find bush) = AtABushWithAMule();
        Press(game);
        game.Belongings.SpendChili();
        game.Advance(Game.StepSeconds, default);
        Assert.StartsWith("E   PICK THE CHILI", game.Prompt);
        Press(game);
        Assert.True(bush.IsTaken);
        game.Advance(Game.StepSeconds, default);
        Assert.StartsWith("E   GET ON THE MULE", game.Prompt);
    }

    [Fact]
    public void T_FND_1c_AFullBagOnFoot()
    {
        (Game game, Mule mule, Find bush) = AtABushWithAMule();
        Press(game);
        typeof(Ride).GetProperty("Position")!.SetValue(mule, game.Player.Position + new Vec2(40, 0));
        game.Advance(Game.StepSeconds, default);
        Assert.StartsWith("NO ROOM", game.Prompt);
        game.TakeEvents();
        Press(game);
        Assert.Contains(game.TakeEvents(), e => e is Refused);
        Assert.False(bush.IsTaken);
    }

    /// <summary>The same with a lost dog that can't be fed.</summary>
    [Fact]
    public void T_FND_2_ADogThatCannotBeFedNeverStandsBeforeAMule()
    {
        (Game game, Mule mule, _) = AtABushWithAMule();
        Dog dog = game.Dogs.All.First(d => d.State == DogState.Lost);
        typeof(Dog).GetProperty("Position")!.SetValue(dog, game.Player.Position + new Vec2(1, 1));
        game.Belongings.SpendChili();
        foreach (Find find in game.Finds)
            typeof(Find).GetProperty("IsTaken")!.SetValue(find, true);
        Assert.Equal(0, game.Belongings.Arepas);
        Press(game);
        game.Advance(Game.StepSeconds, default);
        Assert.StartsWith("E   GET ON THE MULE", game.Prompt);
        Assert.Contains("NO AREPA", game.Prompt);
        Press(game);
        Assert.Same(mule, game.Rides.Current);
    }
}
