namespace ElSilbon.Core;

/// <summary>Every number in the rules. Meters, seconds and meters per second unless the name says otherwise.</summary>
public sealed record GameBalance
{
    // Juan
    public double WalkSpeed { get; init; } = 4;
    public double WalkJungle { get; init; } = 2.5;
    public double RunSpeed { get; init; } = 7;
    public double RunJungle { get; init; } = 5.5;
    public double RunSeconds { get; init; } = 15;
    public double RecoverSeconds { get; init; } = 15;
    public double BackwardFactor { get; init; } = 0.5;
    public double TurnSpeed { get; init; } = 1.6;
    public double RoadHelpTurnSpeed { get; init; } = 0.35;
    public double RoadHelpWait { get; init; } = 0.3;
    public double StandStillSecondsToHide { get; init; } = 1;
    public double HideDistance { get; init; } = 4;
    public double WalkingStride { get; init; } = 1.6;
    public double RunningStride { get; init; } = 2.3;

    // El Silbón
    public double HuntDistance { get; init; } = 120;
    public double JungleHuntFactor { get; init; } = 0.5;
    public double GiveUpExtra { get; init; } = 80;
    public double StalkSpeed { get; init; } = 3.5;
    public double WanderDistance { get; init; } = 400;
    public double JungleSpeedFactor { get; init; } = 0.8;
    public double HuntStart { get; init; } = 5;
    public double HuntGain { get; init; } = 0.1;
    public double HuntMost { get; init; } = 8;
    public double GrabDistance { get; init; } = 3;
    public double SearchSeconds { get; init; } = 12;
    public double SearchSpeed { get; init; } = 5;
    public double SearchNearest { get; init; } = 10;
    public double ReachingDistance { get; init; } = 15;
    public double WithdrawSpeed { get; init; } = 9;
    public double WithdrawDistance { get; init; } = 200;
    public double NoHuntSeconds { get; init; } = 50;
    public double VillageGraceSeconds { get; init; } = 60;
    public double KeepsAway { get; init; } = 130;
    public double AppearAfterSeconds { get; init; } = 20;
    public double AppearNearest { get; init; } = 300;
    public double AppearFarthest { get; init; } = 400;
    public double AppearBesideNearest { get; init; } = 12;
    public double AppearBesideFarthest { get; init; } = 60;
    public double MoveHimOnlyBeyond { get; init; } = 250;
    public double StartDistanceRoad { get; init; } = 450;
    public double StartDistanceTrail { get; init; } = 300;

    // The fight
    public double GripPerSecond { get; init; } = 3;
    public double ClosedGrip { get; init; } = 17;

    /// <summary>What he takes heart by when a hand of his closes.</summary>
    public double ClosedCourage { get; init; } = 8;
    public double ReachSeconds { get; init; } = 1.3;

    /// <summary>What is left of that time when his courage is gone.</summary>
    public double DesperateFactor { get; init; } = 0.75;
    public double FirstReachAfter { get; init; } = 1.2;
    public double BetweenHandsLeast { get; init; } = 0.45;
    public double BetweenHandsMost { get; init; } = 0.9;
    public double TooSoonSeconds { get; init; } = 0.6;
    public double TooSoonGrip { get; init; } = 7;
    public double BlindSeconds { get; init; } = 4;
    public double BlindFactor { get; init; } = 1.6;
    public double CourageBackPerSecond { get; init; } = 2;
    public double CalmAfterSeconds { get; init; } = 2.5;
    public double HeldTurnSpeed { get; init; } = 7;
    public double StruggleGrip { get; init; } = 1;
    public double StruggleCourage { get; init; } = 1;
    public double WhipSeconds { get; init; } = 1.5;
    public double WhipGrip { get; init; } = 7;
    public double WhipCourage { get; init; } = 10;

    /// <summary>Before he takes hold he is out of good reach, and a lash only stings.</summary>
    public double WhipOpenCourage { get; init; } = 3;
    public double WhipReach { get; init; } = 5;
    public double CatGrip { get; init; } = 10;
    public double CatCourage { get; init; } = 18;
    public int CatStrikes { get; init; } = 8;
    public double ChiliSeconds { get; init; } = 1;
    public double ChiliGrip { get; init; } = 20;
    public double ChiliCourage { get; init; } = 3;
    public double ChiliReach { get; init; } = 12;
    public int ChiliMost { get; init; } = 5;
    public int ArepasAtStart { get; init; } = 3;
    public double GoneDistance { get; init; } = 500;
    public double GoneSeconds { get; init; } = 130;
    public double FleeSpeed { get; init; } = 60;

    // Dogs
    public int DogsMost { get; init; } = 3;
    public double DogWarnDistance { get; init; } = 200;
    public double DogSendDistance { get; init; } = 40;
    public double DogLetsGoDistance { get; init; } = 70;
    public double DogSpeed { get; init; } = 10;
    public double DogAttackSpeed { get; init; } = 14;
    public double DogGrip { get; init; } = 2;
    public double DogCourage { get; init; } = 3;

    /// <summary>While he holds Juan he is bolder.</summary>
    public double DogFightCourage { get; init; } = 2;
    public double DogBiteShortest { get; init; } = 6;
    public double DogBiteLongest { get; init; } = 12;
    public double DogBraveryLeast { get; init; } = 0.4;
    public double DogBraveryMost { get; init; } = 0.9;
    public double DogBraveryPerFriend { get; init; } = 0.1;
    public double DogAwayShortest { get; init; } = 60;
    public double DogAwayLongest { get; init; } = 115;
    public double TurecoTimes { get; init; } = 2;
    public double TurecoChance { get; init; } = 0.14;

    // Things to find
    public double UseDistance { get; init; } = 5.5;
    public double CatChance { get; init; } = 0.5;
    public int VillageArepas { get; init; } = 2;

    // Encounters
    public double StandingFarthest { get; init; } = 340;
    public double StandingSeconds { get; init; } = 90;
    public double StraightStartsWithin { get; init; } = 40;
    public double StraightSeconds { get; init; } = 75;
    public double StraightStalkSpeed { get; init; } = 8;

    // The whistle
    public double LoudFrom { get; init; } = 400;
    public double MediumFrom { get; init; } = 250;
    public double FaintFrom { get; init; } = 120;
    public double SilentFrom { get; init; } = 40;

    // The world
    public double ViewRoad { get; init; } = 250;
    public double ViewTrail { get; init; } = 120;
    public double RoadHalfWidth { get; init; } = 4;
    public double TrailHalfWidth { get; init; } = 1.5;
    public double WorldHalfWidth { get; init; } = 300;
    public double LampReach { get; init; } = 30;
    public double VillageLimit { get; init; } = 60;

    // The night
    public double NightMinutes { get; init; } = 630;
    public double NightRealMinutes { get; init; } = 35;

    public static GameBalance For(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => new() { HuntStart = 4.5, HuntGain = 0.05, HuntMost = 7.5, GripPerSecond = 2, ClosedGrip = 16, ReachSeconds = 1.6, NightRealMinutes = 45 },
        Difficulty.Hard => new() { HuntStart = 5.5, HuntGain = 0.15, HuntMost = 8.5, GripPerSecond = 5, ClosedGrip = 26, ReachSeconds = 1, NightRealMinutes = 30 },
        _ => new(),
    };
}
