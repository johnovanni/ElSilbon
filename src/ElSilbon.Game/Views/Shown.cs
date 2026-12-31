using ElSilbon.Core;

namespace ElSilbon.Game.Views;

/// <summary>One dog, as it is now.</summary>
public sealed record DogShown(string Name, int Look, DogState State, Vec2 Position, double Heading, double Speed = 0, bool IsTired = false, bool IsBiting = false, bool IsPointing = false)
{
    /// <summary>On which side of him it attacks, as the player sees it.</summary>
    public Side Side { get; init; }

    /// <summary>It hangs on to his arm, which is slow then.</summary>
    public bool HoldsArm { get; init; }

    /// <summary>How far a tired dog has rested, from 0 to 1.</summary>
    public double Rested { get; init; }

    /// <summary>It is tired, and the player runs.</summary>
    public bool IsFallingBehind { get; init; }

    public static DogShown From(Dog dog) =>
        new(dog.Name, dog.Look, dog.State, dog.Position, dog.Heading, dog.Speed, dog.IsTired, dog.IsBiting, dog.IsPointing) { Rested = dog.Rested, IsFallingBehind = dog.IsFallingBehind };
}

/// <summary>One horse, mule or boat, as it is now.</summary>
public sealed record RideShown(RideKind Kind, Vec2 Position, double Heading, double Speed = 0, bool IsThere = true);

/// <summary>What Juan rides, as he sees it from the saddle or the seat.</summary>
/// <param name="Ears">Where the horse's ears point, if it feels him: how far from straight ahead, to the right, in radians.</param>
/// <param name="MetersLeft">To where the boat lands.</param>
/// <param name="StuckFor">Seconds until the boat is free.</param>
/// <param name="IsAfraid">He is so near that the animal goes no nearer, or not at all.</param>
/// <param name="Turned">How far Juan's head is turned from where the boat goes, to the right, in radians.</param>
public sealed record RidingShown(RideKind Kind, double Speed = 0, double? Ears = null, double MetersLeft = 0, double StuckFor = 0, string Where = "", bool IsAfraid = false, double Turned = 0);

/// <param name="Attack">What he is doing now.</param>
/// <param name="Reach">How far it has come, from 0 to 1.</param>
/// <param name="CourageMost">The most courage he has: more at Juan's door.</param>
public sealed record FightShown(double Grip, double Courage, Attack? Attack = null, double Reach = 0, bool IsBlinded = false, double CourageMost = 100);

/// <summary>A blow before he took hold.</summary>
/// <param name="Since">Seconds since then.</param>
/// <param name="Courage">What he has left now.</param>
public sealed record BlowShown(DefenseKind Kind, double Since, double Courage, double CourageMost = 100);

/// <summary>
/// Everything the screen needs to know about one moment. It comes from the running game, or is made up for a sample picture.
/// </summary>
public sealed record Shown(
    World World, JungleGenerator Jungle, Vec2 Player, double Heading, Vec2? Silbon, double ViewDistance,
    WhistleReading Whistle, CaptionText Caption, Cover Cover, bool IsStill, double Breath, bool IsOutOfBreath, string Time)
{
    /// <summary>How far the eyes are raised, in radians.</summary>
    public double Lift { get; init; } = 0.02;

    /// <summary>Where the player has been, for the map.</summary>
    public IReadOnlyList<Vec2> Route { get; init; } = [];

    public IReadOnlyList<DogShown> Dogs { get; init; } = [];

    public IReadOnlyList<Find> Finds { get; init; } = [];

    public required Belongings Belongings { get; init; }

    /// <summary>Those that Juan isn't on.</summary>
    public IReadOnlyList<RideShown> Rides { get; init; } = [];

    /// <summary>Null when he is on foot.</summary>
    public RidingShown? Riding { get; init; }

    /// <summary>How drunk Juan is, from 0 to 100.</summary>
    public double Drunk { get; init; }

    /// <summary>How tall he is, or seems, to somebody as drunk as that.</summary>
    public double HisHeight => SilbonView.Tall * (1 + (Core.GameBalance.For(Difficulty.Normal) is var b ? b.HisHeightMost / b.HisHeight - 1 : 0) * Drunk / Drunkenness.Most);

    /// <summary>Where the musicians walk, if they are on the road.</summary>
    public Vec2? Musicians { get; init; }

    /// <summary>They walk beside Juan, and he keeps their pace.</summary>
    public bool IsEscorted { get; init; }

    /// <summary>The bone he is counting at a hut's door, or 0.</summary>
    public int BonesCounted { get; init; }

    /// <summary>He counts at a hut, and Juan is near enough to see it.</summary>
    public bool SeesHimCount => BonesCounted > 0 && Fight is null && HomeCount is null && Silbon is { } him && him.DistanceTo(Player) <= ViewDistance;

    /// <summary>He sits, at a hut or at Juan's door.</summary>
    public bool IsSitting { get; init; }

    /// <summary>His count at Juan's door: the bones counted, and how many there are. Null before it begins.</summary>
    public (int Counted, int Total)? HomeCount { get; init; }

    /// <summary>What courage he has left, and the most he can have.</summary>
    public (double Now, double Most) HisCourage { get; init; } = (100, 100);

    /// <summary>He counts at Juan's door, and doesn't hold him yet. The screen is kept as empty as it can be.</summary>
    public bool IsAtTheDoor => HomeCount is not null && Fight is null;

    /// <summary>Juan has stumbled, and lies on the ground.</summary>
    public bool IsDown { get; init; }

    /// <summary>The animal that has just called, if one has.</summary>
    public AnimalHeard? Heard { get; init; }

    /// <summary>How hard it rains, from 0 to 1.</summary>
    public double Rain { get; init; }

    /// <summary>How bright the lightning is, from 0 to 1.</summary>
    public double Flash { get; init; }

    /// <summary>The bolt that stands in the sky now, if one does: where, which shape, and how much of it is still to be seen.</summary>
    public (double Heading, int Shape, double Light)? Bolt { get; init; }

    /// <summary>A shape like his that slips by far off, and isn't he.</summary>
    public Shadow? Shadow { get; init; }

    /// <summary>What can be heard of the sky, if anything can.</summary>
    public string? Sky { get; init; }

    /// <summary>Points that are his, and party points that are still at risk.</summary>
    public (int Safe, int Carried) Points { get; init; }

    /// <summary>What Juan thinks that he has found, in points, while he is too drunk to know better.</summary>
    public int Thinks { get; init; }

    /// <summary>The toad that has just left his bag.</summary>
    public (Vec2 Place, double Since)? Toad { get; init; }

    /// <summary>What the E key does here.</summary>
    public string? Prompt { get; init; }

    /// <summary>Not null while he holds Juan.</summary>
    public FightShown? Fight { get; init; }

    /// <summary>Juan's last blow in the open, for a few seconds.</summary>
    public BlowShown? Blow { get; init; }

    /// <summary>For pictures: what has just happened while he holds Juan.</summary>
    public GameEvent? FightBlow { get; init; }

    /// <summary>Where the dogs point, if they growl.</summary>
    public Direction? GrowlToward { get; init; }

    /// <summary>A dog is ready and he is near enough.</summary>
    public bool CanSendDogs { get; init; }

    public double MetersHome => World.DistanceHome(Player);

    public double ArrowHome => Vec2.WrapAngle(World.DirectionHome(Player) - Heading);

    /// <summary>Help with hiding, when it matters: he is near, or the player has stopped.</summary>
    public string Hiding =>
        Cover == Cover.Hidden || IsStill || Whistle.Level is WhistleLevel.Faint or WhistleLevel.Silent ? Captions.Hiding(Cover) : "";

    public static Shown From(Core.Game game) => new(
        game.World, game.Jungle, game.Player.Position, game.Player.Heading, game.Silbon.Position, game.ViewDistance,
        game.Whistle, game.Caption, game.Player.Cover, !game.Player.IsMoving, game.Player.Breath, game.Player.IsOutOfBreath, game.Clock.Text)
    {
        Route = game.Route,
        // Juan's own dogs are seen, and listed, once he is near home.
        Dogs = [.. game.Dogs.All.Where(d => !d.IsHomeDog || game.Player.Position.DistanceTo(game.World.HomeSeat) <= game.Balance.HomeNear).Select(d => DogShown.From(d) with { Side = game.Dogs.SideOf(d), HoldsArm = game.Dogs.Holder == d })],
        Finds = game.Finds,
        Belongings = game.Belongings,
        Prompt = game.Prompt,
        Fight = game.Fight is { } fight ? new(fight.Grip, game.Silbon.Courage, fight.Now, fight.Reach, game.Silbon.IsBlinded, game.Silbon.CourageCap) : null,
        GrowlToward = game.Dogs.IsGrowling ? WhistleModel.DirectionOf(Vec2.WrapAngle(game.Player.Position.HeadingTo(game.Silbon.Position) - game.Player.Heading)) : null,
        CanSendDogs = game.CanSendDogs,
        Rides = [.. game.Rides.All.Where(r => !r.IsRidden).Select(r => new RideShown(r.Kind, r.Position, r.Heading, r.Speed, r.IsThere))],
        Riding = game.Rides.Current switch
        {
            Horse horse => new(RideKind.Horse, horse.Speed, game.HorseEars is null ? null : Vec2.WrapAngle(game.Player.Position.HeadingTo(game.Silbon.Position) - game.Player.Heading),
                IsAfraid: game.Silbon.Position.DistanceTo(game.Player.Position) < game.Balance.HorseShiesDistance && game.HorseEars is not null),
            Mule mule => new(RideKind.Mule, mule.Speed, IsAfraid: game.IsMuleStanding),
            Boat boat => new(RideKind.Boat, boat.Speed, MetersLeft: boat.MetersLeft, StuckFor: boat.StuckFor, Where: game.World.Places[boat.Stretch + 1].Name.ToUpperInvariant(), Turned: Vec2.WrapAngle(game.Player.Heading - boat.Heading)),
            _ => null,
        },
        IsDown = game.Player.IsDown,
        BonesCounted = game.Silbon.BonesCounted,
        IsSitting = game.Silbon.IsSitting,
        HomeCount = game.HomeCount is { } count ? (count.Counted, count.Total) : null,
        HisCourage = (game.Silbon.Courage, game.Silbon.CourageCap),
        Musicians = game.Musicians?.Position,
        IsEscorted = game.IsEscorted,
        Drunk = game.Drink.Level,
        Heard = game.Heard,
        Rain = game.Rain,
        Shadow = game.Glimpses.Now,
        Thinks = game.Thinks,
        Toad = game.Toad,
        Points = (game.Score.Total, game.Score.Carried),
    };
}
