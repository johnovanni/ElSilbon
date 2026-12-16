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

    /// <summary>What a careful traveler makes on foot, running, walking and hiding. Only for telling the player how long the way is.</summary>
    public double UsualPace { get; init; } = 4.75;
    public double RoadHelpTurnSpeed { get; init; } = 0.35;
    public double RoadHelpWait { get; init; } = 0.3;
    public double StandStillSecondsToHide { get; init; } = 1;
    public double HideDistance { get; init; } = 4;
    public double WalkingStride { get; init; } = 1.6;
    public double RunningStride { get; init; } = 2.3;
    public double HorseStride { get; init; } = 2.6;

    // El Silbón
    public double HuntDistance { get; init; } = 120;
    public double JungleHuntFactor { get; init; } = 0.5;

    /// <summary>However drunk or loud Juan is, he hunts no sooner than this: he may appear at 300 meters, and must not hunt at once.</summary>
    public double HuntDistanceMost { get; init; } = 270;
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
    public double ClosedCourage { get; init; } = 5;
    public double ReachSeconds { get; init; } = 1.1;

    /// <summary>No attack that must be answered is faster than this.</summary>
    public double ReachLeast { get; init; } = 0.7;
    public double LargeAttackTime { get; init; } = 1.15;
    public double TrickTime { get; init; } = 0.85;
    public double FirstTimeFactor { get; init; } = 1.5;

    /// <summary>Each time he has been driven off, this much of the time is left.</summary>
    public double PaceAfterEach { get; init; } = 0.93;

    // Each comes when he has attacked so often this night, and then makes up this share of his attacks.
    public int SackAfter { get; init; } = 3;
    public int BothHandsAfter { get; init; } = 5;
    public int TrickAfter { get; init; } = 7;
    public double SackShare { get; init; } = 0.2;
    public double BothHandsShare { get; init; } = 0.15;
    public double TrickShare { get; init; } = 0.15;
    public double DuckGrip { get; init; } = 5;
    public double DuckCourage { get; init; } = 8;
    public double PushGrip { get; init; } = 10;
    public double PushCourage { get; init; } = 8;

    /// <summary>How often one attack follows another at once.</summary>
    public double AtOnceChance { get; init; } = 0.2;
    public double AtOnceWait { get; init; } = 0.15;

    /// <summary>What is left of that time when his courage is gone.</summary>
    public double DesperateFactor { get; init; } = 0.75;
    public double FirstReachAfter { get; init; } = 1.2;
    public double BetweenHandsLeast { get; init; } = 0.45;
    public double BetweenHandsMost { get; init; } = 0.9;
    public double TooSoonSeconds { get; init; } = 0.6;
    public double TooSoonGrip { get; init; } = 7;
    public double BlindSeconds { get; init; } = 4;
    public double BlindFactor { get; init; } = 1.6;

    /// <summary>With a dog hanging on to that arm.</summary>
    public double HeldFactor { get; init; } = 1.8;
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

    /// <summary>On a short night, which begins on the road.</summary>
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

    /// <summary>In one place with Juan, until a tired dog is fresh again.</summary>
    public double DogRestSeconds { get; init; } = 40;

    /// <summary>How long a tired one keeps up with a runner.</summary>
    public double DogKeepsUpSeconds { get; init; } = 6;
    public double DogAwayShortest { get; init; } = 60;
    public double DogAwayLongest { get; init; } = 115;
    public double TurecoTimes { get; init; } = 2;
    public double TurecoChance { get; init; } = 0.14;

    // Things to find
    public double UseDistance { get; init; } = 5.5;
    public double CatChance { get; init; } = 0.5;
    public int CoinsLeast { get; init; } = 2;
    public int CoinsMost { get; init; } = 5;

    // Villages. Minutes are of the night, and money is in bolívares.
    public int MoneyAtStart { get; init; } = 40;
    public int DrinkMinutes { get; init; } = 20;
    public double DrinkStrength { get; init; } = 20;
    public IReadOnlyList<int> DrinkPoints { get; init; } = [200, 250, 300, 350];
    public int SleepMinutes { get; init; } = 90;
    public double DrunkAfterSleep { get; init; } = 50;
    public double SecondsPerDrunkPoint { get; init; } = 5;
    public double DrunkBreathFrom { get; init; } = 60;
    public double DrunkRunSeconds { get; init; } = 10;
    public int DanceMinutes { get; init; } = 40;
    public int DanceSteps { get; init; } = 12;

    /// <summary>For each step that is just in time, and for each that is nearly so.</summary>
    public int DancePoints { get; init; } = 25;
    public int DanceGoodPoints { get; init; } = 15;
    public double DanceGreat { get; init; } = 0.13;
    public double DanceGood { get; init; } = 0.3;
    public double DanceBeat { get; init; } = 0.75;

    /// <summary>Before the first step, so that there is time to look.</summary>
    public double DanceLead { get; init; } = 3;

    /// <summary>Whether there are turns (up) as well as steps and stamps.</summary>
    public bool DanceTurns { get; init; } = true;
    public int EatMinutes { get; init; } = 15;
    public int EatPrice { get; init; } = 2;
    public double EatSobers { get; init; } = 25;
    public int ChiliPrice { get; init; } = 3;
    public int WhipPrice { get; init; } = 15;
    public int ArepaPrice { get; init; } = 2;

    // Rides
    public double HorseSpeed { get; init; } = 10;
    public double HorseJungle { get; init; } = 6;
    public double HorseEarsDistance { get; init; } = 250;
    public double HorseShiesDistance { get; init; } = 60;
    public double HorseThrowsDistance { get; init; } = 25;

    /// <summary>When it is afraid, it goes in no direction nearer to his than this, in radians.</summary>
    public double HorseWontGoWithin { get; init; } = 1.3;
    public double HorseChance { get; init; } = 0.5;
    public double HorseRunsSeconds { get; init; } = 5;

    /// <summary>Whoever rides round a village loses the horse this far beyond it.</summary>
    public double HorseGoesPastBy { get; init; } = 60;
    public double HorseRunSpeed { get; init; } = 13;
    public int MotorcyclePrice { get; init; } = 15;
    public double MotorcycleSpeed { get; init; } = 18;
    public double MotorcycleChance { get; init; } = 1 / 3.0;
    public double FuelMeters { get; init; } = 2000;
    public double EngineLure { get; init; } = 1.5;

    /// <summary>The quiet time after a village passes this many times as fast while the engine runs.</summary>
    public double EngineShortensPeace { get; init; } = 2;
    /// <summary>Standing still for so long, it goes off, and one can listen.</summary>
    public double EngineStopsAfter { get; init; } = 3;
    public double HeadlightReach { get; init; } = 150;
    public double HeadlightHalfAngle { get; init; } = 0.4;
    public int BusPrice { get; init; } = 8;
    public double BusSpeed { get; init; } = 14;
    public int BusEvery { get; init; } = 60;
    public double BusBreaksChance { get; init; } = 0.3;
    public double BusBrokenSeconds { get; init; } = 45;

    /// <summary>Somebody who got off a broken bus is told of it up to here.</summary>
    public double BusSeenFrom { get; init; } = 120;

    /// <summary>The bus starts and stops this far from the middle of a village.</summary>
    public double BusStop { get; init; } = 12;
    public double RideBackward { get; init; } = 2;
    public double RideGains { get; init; } = 7;
    public double RideBrakes { get; init; } = 14;
    public double RideTurnSpeed { get; init; } = 1.1;
    public double RideHelpTurnSpeed { get; init; } = 1.2;

    /// <summary>Anything faster than this is too fast to pick something up.</summary>
    public double SlowEnough { get; init; } = 5;
    public double GetOnDistance { get; init; } = 3.5;

    // Points
    public int VillagePoints { get; init; } = 250;
    public int DrivenOffPoints { get; init; } = 300;
    public int DrivenOffCounts { get; init; } = 5;
    public int HomePoints { get; init; } = 3000;
    public int MinutePoints { get; init; } = 5;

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
        Difficulty.Easy => new() { HuntStart = 4.5, HuntGain = 0.05, HuntMost = 7.5, GripPerSecond = 2, ClosedGrip = 16, ReachSeconds = 1.35, SackAfter = 4, BothHandsAfter = 7, TrickAfter = 10, AtOnceChance = 0.1, PaceAfterEach = 0.95, DanceBeat = 0.9, DanceTurns = false, NightRealMinutes = 45 },
        Difficulty.Hard => new() { HuntStart = 5.5, HuntGain = 0.15, HuntMost = 8.5, GripPerSecond = 5, ClosedGrip = 26, ReachSeconds = 0.95, SackAfter = 0, BothHandsAfter = 0, TrickAfter = 0, AtOnceChance = 0.3, PaceAfterEach = 0.9, DanceBeat = 0.62, NightRealMinutes = 30 },
        _ => new(),
    };
}
