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
            Assert.StartsWith("E   PICK THE CHILI", game.Prompt);
            game.Advance(Game.StepSeconds, new PlayerInput(0, 0, 0, false, PlayerActions.Use));
            bool full = carried == 5;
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
}
