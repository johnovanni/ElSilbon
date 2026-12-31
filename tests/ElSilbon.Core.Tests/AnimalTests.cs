namespace ElSilbon.Core.Tests;

public class AnimalTests
{
    private const double Dt = 0.25;
    private static readonly GameBalance B = GameBalance.For(Difficulty.Normal);

    /// <summary>Every call of one night, with the minute it came.</summary>
    private static List<(AnimalCalls Call, double Minute)> WholeNight(int night, bool isOpen, double? his = null)
    {
        var chorus = new AnimalChorus(new SeededRandom((ulong)night + 1), B);
        var calls = new List<(AnimalCalls, double)>();
        double perSecond = B.NightMinutes / (B.NightRealMinutes * 60);
        for (double minute = 0; minute < B.NightMinutes; minute += Dt * perSecond)
            foreach (GameEvent e in chorus.Step(Dt, new AnimalMoment(minute, default, 0, his) { IsOpenGround = () => isOpen }))
                if (e is AnimalCalls call)
                    calls.Add((call, minute));
        return calls;
    }

    [Fact]
    public void T_SND_3_RightHours()
    {
        List<(AnimalCalls Call, double Minute)> calls = [.. Enumerable.Range(0, 40).SelectMany(n => WholeNight(n, n % 2 == 0))];
        (AnimalKind Kind, double From, double To)[] hours =
        [
            (AnimalKind.Toad, 0, 630), (AnimalKind.Potoo, 120, 540), (AnimalKind.Pauraque, 0, 630), (AnimalKind.ThickKnee, 60, 570), (AnimalKind.Howler, 510, 630), (AnimalKind.Chachalaca, 590, 630),
        ];
        foreach ((AnimalKind kind, double from, double to) in hours)
        {
            double[] at = [.. calls.Where(c => c.Call.Kind == kind).Select(c => c.Minute)];
            Assert.True(at.Length >= 20, $"{kind}: only {at.Length} calls in 40 nights");
            Assert.All(at, m => Assert.InRange(m, from, to));
        }

        // The pauraque is busiest at dusk and before dawn.
        double Rate(double from, double to) => calls.Count(c => c.Call.Kind == AnimalKind.Pauraque && c.Minute >= from && c.Minute < to) / (to - from);
        Assert.True(Rate(0, 90) > 1.8 * Rate(150, 500), $"{Rate(0, 90)} at dusk, {Rate(150, 500)} at midnight");
        Assert.All(calls, c => Assert.InRange(c.Call.From.DistanceTo(default), 40, 110));
        Assert.InRange(calls.Count / 40.0, 35 * 60 / 26.0, 35 * 60 / 12.0);
        // The thick-knee is a bird of open ground.
        Assert.DoesNotContain(WholeNight(1, false), c => c.Call.Kind == AnimalKind.ThickKnee);
    }

    [Fact]
    public void T_SND_3b_SilentWhenHeIsNear()
    {
        Assert.Empty(WholeNight(1, true, his: 149));
        Assert.NotEmpty(WholeNight(1, true, his: 151));

        // They fall silent once, and begin again only when he is well away.
        var chorus = new AnimalChorus(new SeededRandom(5), B);
        GameEvent[] For(double seconds, double his)
        {
            var all = new List<GameEvent>();
            for (double t = 0; t < seconds; t += Dt)
                all.AddRange(chorus.Step(Dt, new AnimalMoment(200, default, 0, his)));
            return [.. all];
        }

        Assert.Contains(For(60, 300), e => e is AnimalCalls);
        GameEvent only = Assert.Single(For(90, 140));
        Assert.Equal("THE FROGS HAVE GONE QUIET.", Assert.IsType<AnimalsFallSilent>(only).Caption);
        Assert.True(chorus.IsQuiet);
        Assert.Empty(For(60, 170));
        Assert.Contains(For(60, 180), e => e is AnimalCalls);
        Assert.False(chorus.IsQuiet);
        // Nobody has heard an animal for a minute: then there is nothing to tell.
        Assert.Single(For(30, 100).OfType<AnimalsFallSilent>());
        Assert.Empty(For(60, 100));
        Assert.Empty(For(1, 180));
        Assert.Empty(For(5, 100));
    }

    [Fact]
    public void T_SND_3c_NeverOverHisWhistle()
    {
        var chorus = new AnimalChorus(new SeededRandom(7), B);
        for (double t = 0; t < 120; t += Dt)
            Assert.Empty(chorus.Step(Dt, new AnimalMoment(200, default, 0, 300) { IsWhistling = true }));
        Assert.NotEmpty(chorus.Step(Dt, new AnimalMoment(200, default, 0, 300)));

        // And in real nights.
        int calls = 0;
        for (int night = 0; night < 3; night++)
        {
            Game game = new(GameOptions.Short($"calls {night}", Difficulty.Normal));
            int note = 7;
            for (int i = 0; i < 20 * 240 && game.Status == GameStatus.Playing; i++)
            {
                game.Advance(0.05, default);
                foreach (GameEvent e in game.TakeEvents())
                {
                    if (e is WhistleNote n)
                        note = n.Note + 1;
                    if (e is not AnimalCalls)
                        continue;
                    calls++;
                    Assert.True(note == 7 || game.Whistle.Loudness <= 0, $"night {night}: an animal calls after note {note}");
                }
            }
        }

        Assert.True(calls > 5, $"only {calls} calls");
    }

    [Fact]
    public void T_SND_3d_EachIsCaptioned()
    {
        Assert.Equal(Enum.GetValues<AnimalKind>(), Animal.All.Select(a => a.Kind));
        foreach (Animal animal in Animal.All)
            foreach (Direction where in Enum.GetValues<Direction>())
            {
                string words = new AnimalCalls(animal.Kind, default, where).Caption!;
                Assert.Contains(animal.Spanish, words);
                Assert.Contains(animal.English, words);
                Assert.Contains(Captions.Words(where), words);
            }

        Assert.Equal("SAPO (toad) trills, to your left", new AnimalCalls(AnimalKind.Toad, default, Direction.Left).Caption);

        // It is on screen for six seconds, and its side changes as Juan turns.
        Game game = new(GameOptions.Short("heard", Difficulty.Normal, silbonOn: false));
        while (!game.TakeEvents().Any(e => e is AnimalCalls))
            game.Advance(0.05, default);
        AnimalHeard first = Assert.IsType<AnimalHeard>(game.Heard);
        Assert.Equal(WhistleModel.DirectionOf(first.Bearing), first.Direction);
        for (int i = 0; i < 20 * 2; i++)
            game.Advance(0.05, new PlayerInput(0, 1, 0, false));
        Assert.True(Math.Abs(Vec2.WrapAngle(game.Heard!.Bearing - first.Bearing)) > 1, "its side must change when Juan turns");
        for (int i = 0; i < 20 * 4 + 2; i++)
            game.Advance(0.05, default);
        Assert.Null(game.Heard);
    }
}
