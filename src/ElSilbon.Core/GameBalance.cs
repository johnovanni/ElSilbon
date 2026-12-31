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
    public double MuleStride { get; init; } = 2.2;

    // El Silbón
    public double HuntDistance { get; init; } = 120;
    public double JungleHuntFactor { get; init; } = 0.5;

    /// <summary>However drunk Juan is, he hunts no sooner than this: he may appear at 300 meters, and must not hunt at once.</summary>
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
    public double GarrochaGrip { get; init; } = 10;
    public double GarrochaCourage { get; init; } = 18;
    public int GarrochaStrikes { get; init; } = 8;
    public double GarrochaReach { get; init; } = 8;
    public double GarrochaOpenCourage { get; init; } = 7;
    public double GarrochaSeconds { get; init; } = 1.2;

    /// <summary>Before he takes hold, the pole pushes him back this many meters, in this many seconds.</summary>
    public double GarrochaPush { get; init; } = 5;
    public double GarrochaPushSeconds { get; init; } = 0.5;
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
    public double GarrochaChance { get; init; } = 0.5;
    public int CoinsLeast { get; init; } = 2;
    public int CoinsMost { get; init; } = 5;

    // Villages. Minutes are of the night, and money is in reales.
    public int MoneyAtStart { get; init; } = 40;
    public int CupMinutes { get; init; } = 15;
    public double CupStrength { get; init; } = 20;

    /// <summary>After eating.</summary>
    public double FedCupFactor { get; init; } = 0.5;
    public int DeclineMinutes { get; init; } = 5;

    /// <summary>Ten points an hour, so a cup takes two.</summary>
    public double MinutesPerDrunkPoint { get; init; } = 6;
    public int HammockMinutes { get; init; } = 60;
    public int PassedOutMinutes { get; init; } = 90;
    public double TipsyFrom { get; init; } = 30;
    public double ClumsyFrom { get; init; } = 50;
    public double FallsFrom { get; init; } = 70;
    public double HostStopsAt { get; init; } = 85;
    public double DrunkRunSeconds { get; init; } = 10;
    public double ClumsyTimeFactor { get; init; } = 1.5;

    /// <summary>What is left of the time in which a step is right.</summary>
    public double ClumsyStepFactor { get; init; } = 0.7;

    /// <summary>How far off the straight line Juan drifts at most, in radians a second.</summary>
    public double ClumsyDrift { get; init; } = 0.55;

    /// <summary>How often a man who sees double falls, in each second that he runs.</summary>
    public double FallsPerSecond { get; init; } = 0.06;
    public double FallSeconds { get; init; } = 2;

    /// <summary>How often a man who has drunk all he can sways while he hides, and is heard, in each second. From <see cref="ClumsyFrom"/> on, in proportion.</summary>
    public double RustlesPerSecond { get; init; } = 0.06;

    // What drink makes of El Silbón, when Juan has had all he can hold.
    public double HisHeight { get; init; } = 3.5;
    public double HisHeightMost { get; init; } = 6;
    public double HisSpeedMore { get; init; } = 0.15;
    public double HisStrengthMore { get; init; } = 0.5;
    public int VerseMinutes { get; init; } = 25;
    public int VerseRounds { get; init; } = 3;
    public int VersePoints { get; init; } = 100;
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

    /// <summary>Whoever rides round a village loses the animal this far beyond it.</summary>
    public double GoesPastBy { get; init; } = 60;
    public double HorseRunSpeed { get; init; } = 13;
    public int MulePrice { get; init; } = 10;
    public double MuleSpeed { get; init; } = 6.5;
    public double MuleJungle { get; init; } = 4;
    public double MuleChance { get; init; } = 0.45;
    public int MuleStretches { get; init; } = 2;

    /// <summary>So near to him a mule doesn't move at all.</summary>
    public double MuleStandsDistance { get; init; } = 60;
    public double MuleWalksOnDistance { get; init; } = 80;
    public int BoatPrice { get; init; } = 8;
    public double BoatSpeed { get; init; } = 7;

    /// <summary>The boat takes a bend over this many meters before it and after it.</summary>
    public double BoatBend { get; init; } = 14;
    public int BoatEvery { get; init; } = 60;
    public double BoatGroundsChance { get; init; } = 0.5;
    public double BoatGroundedSeconds { get; init; } = 30;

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
    public double RiverHalfWidth { get; init; } = 7;
    public double CreekHalfWidth { get; init; } = 3.5;

    // At the empty hut: how long he counts, and what makes him look up.
    public double CountSeconds { get; init; } = 60;
    public double SecondsPerBone { get; init; } = 1.5;
    public double CountNoticesWalking { get; init; } = 25;
    public double CountNoticesRunning { get; init; } = 60;

    // The light, as he comes near.
    public double DarkensFrom { get; init; } = 120;
    public double DarkestAt { get; init; } = 40;
    public double DarkestLight { get; init; } = 0.8;

    // What somebody left inside the hut.
    public int HutChili { get; init; } = 2;
    public int HutArepas { get; init; } = 2;
    public int HutCoinsLeast { get; init; } = 6;
    public int HutCoinsMost { get; init; } = 9;

    // The bird that whistles where he isn't.
    public double WrongWhistleSeconds { get; init; } = 50;
    public double WrongWhistleFirst { get; init; } = 2;
    public double WrongWhistleEvery { get; init; } = 8;

    // The rainstorm.
    public double StormSeconds { get; init; } = 90;

    /// <summary>It comes and goes in this time.</summary>
    public double StormChanges { get; init; } = 6;
    public double ViewRoadInRain { get; init; } = 130;
    public double ViewTrailInRain { get; init; } = 85;
    public double LightningLeast { get; init; } = 9;
    public double LightningMost { get; init; } = 18;

    /// <summary>So many of the bolts strike within this angle of where Juan looks. The others may strike anywhere.</summary>
    public double BoltsAhead { get; init; } = 0.6;
    public double BoltsWithin { get; init; } = 0.6;

    /// <summary>After the lightning.</summary>
    public double ThunderLeast { get; init; } = 2;
    public double ThunderMost { get; init; } = 4;

    /// <summary>So long after rain the toads call more often, and by this much.</summary>
    public double WetSeconds { get; init; } = 300;
    public double ToadsWhenWet { get; init; } = 2;

    // Treasures off the way, under a bluish light.
    public int JarPoints { get; init; } = 1000;
    public int SpurPoints { get; init; } = 300;
    public int MedalPoints { get; init; } = 250;
    public int PursePoints { get; init; } = 200;

    /// <summary>So many of the real ones are a jar of gold. It lies deeper among the trees than the others.</summary>
    public double JarChance { get; init; } = 0.4;
    public double JarAsideLeast { get; init; } = 25;
    public double JarAsideMost { get; init; } = 60;
    public double TrinketAsideLeast { get; init; } = 9;
    public double TrinketAsideMost { get; init; } = 18;
    public double FalseAsideLeast { get; init; } = 15;
    public double FalseAsideMost { get; init; } = 50;

    /// <summary>Along the way, the real one and the false one are at least so far apart.</summary>
    public double TreasuresApart { get; init; } = 60;

    /// <summary>The first time in a night that he comes so near to such a light, the screen says what people say about it.</summary>
    public double LightToldWithin { get; init; } = 45;
    public double ToadSeconds { get; init; } = 5;

    // What moves fast, far ahead: he himself, or a shadow.
    public double GlimpsesPerStretch { get; init; } = 0.6;

    /// <summary>It comes when Juan has gone this share of the way, or as soon after as it can be seen.</summary>
    public double GlimpseFromLeast { get; init; } = 0.15;
    public double GlimpseFromMost { get; init; } = 0.5;

    /// <summary>If he himself had no chance to run for this much more of the way, a shadow slips by instead.</summary>
    public double GlimpseWaits { get; init; } = 0.2;

    /// <summary>Farther off than this share of the view, the haze takes too much of it.</summary>
    public double GlimpseWithin { get; init; } = 0.75;

    /// <summary>No farther to the side of where Juan looks than this.</summary>
    public double GlimpseBeside { get; init; } = 0.4;
    public double DartNearest { get; init; } = 75;
    public double DartFarthest { get; init; } = 105;
    public double DartAside { get; init; } = 26;
    public double DartSpeed { get; init; } = 20;

    /// <summary>If Juan looked elsewhere, he tries again after so long.</summary>
    public double DartAgain { get; init; } = 15;

    /// <summary>Seen or not, he then runs off. He stops where he could be put out of sight, or after so many seconds, and hunts nobody for a while.</summary>
    public double DartRunsOffAtMost { get; init; } = 12;
    public double DartNoHunt { get; init; } = 20;
    public double ShadowNearest { get; init; } = 42;
    public double ShadowFarthest { get; init; } = 72;
    public double ShadowAsideNear { get; init; } = 3;
    public double ShadowAsideFar { get; init; } = 21;
    public double ShadowSpeed { get; init; } = 10;
    public double ShadowFades { get; init; } = 0.3;

    /// <summary>He isn't in Juan's sight himself, farther to the side than this.</summary>
    public double InSight { get; init; } = 0.9;
    public double ShadowNotNearHim { get; init; } = 60;

    // The lost dog that cries among the trees.
    public double LostDogAsideLeast { get; init; } = 50;
    public double LostDogAsideMost { get; init; } = 80;
    public double LostDogBravery { get; init; } = 0.85;
    public double WhimperEvery { get; init; } = 6;
    public double WhimperHeard { get; init; } = 150;

    /// <summary>What is left of the distance he keeps while the dog cries.</summary>
    public double LostDogDrawsHim { get; init; } = 0.85;

    // The animals of the night.
    public double AnimalsWaitLeast { get; init; } = 12;
    public double AnimalsWaitMost { get; init; } = 26;
    public double AnimalsNearest { get; init; } = 40;
    public double AnimalsFarthest { get; init; } = 110;

    /// <summary>So near to him they fall silent, and call again when he is farther off than the second.</summary>
    public double AnimalsHearHim { get; init; } = 150;
    public double AnimalsCallAgain { get; init; } = 175;
    public double AnimalsBeginAfter { get; init; } = 3;

    /// <summary>If none has called for so long, nobody notices the silence.</summary>
    public double AnimalsMissedFor { get; init; } = 60;
    public double AnimalShownSeconds { get; init; } = 6;

    /// <summary>At dusk and before dawn the pauraque calls so many times as often.</summary>
    public double PauraqueBusy { get; init; } = 4;
    public double PauraqueBusyUntil { get; init; } = 90;
    public double PauraqueBusyFrom { get; init; } = 570;

    /// <summary>The thick-knee calls this near to a village's clearing, and on the long straight.</summary>
    public double OpenGroundNear { get; init; } = 150;

    // The musicians going home from a joropo.
    public double MusiciansSpeed { get; init; } = 1.4;
    public double MusiciansWalkWith { get; init; } = 200;

    /// <summary>He comes no nearer to their lantern and their music than this.</summary>
    public double MusiciansLight { get; init; } = 40;

    /// <summary>Juan is with them while he is this near.</summary>
    public double MusiciansEscort { get; init; } = 15;

    // At Juan's door.
    public double HomeNear { get; init; } = 250;
    public double HomeGate { get; init; } = 60;
    public double HomeCountSeconds { get; init; } = 40;
    public double HomeCourage { get; init; } = 150;
    public double HomeStruggleGrip { get; init; } = 8;
    public double HomeStruggleCourage { get; init; } = 16;

    /// <summary>Seated at the door, he gets up for anybody this near who isn't hidden, as for anything that hurts him.</summary>
    public double DoorRouses { get; init; } = 13;

    /// <summary>At his door every attack takes this long: he counts with one hand.</summary>
    public double HomeReachSeconds { get; init; } = 1.7;

    /// <summary>What each of Juan's own dogs takes from him in a second.</summary>
    public double HomeDogCourage { get; init; } = 0.6;
    public double HomeDogGrip { get; init; } = 0.5;

    /// <summary>He waits this far beyond the crossing of a caño.</summary>
    public double CanoWaitsBeyond { get; init; } = 12;

    /// <summary>The middle of the river is this far from the middle of a village.</summary>
    public double RiverFromVillage { get; init; } = 26;
    public double LampReach { get; init; } = 30;
    public double VillageLimit { get; init; } = 60;

    // The night
    public double NightMinutes { get; init; } = 630;
    public double NightRealMinutes { get; init; } = 35;

    public static GameBalance For(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => new() { HomeCountSeconds = 50, HuntStart = 4.5, HuntGain = 0.05, HuntMost = 7.5, GripPerSecond = 2, ClosedGrip = 16, ReachSeconds = 1.35, SackAfter = 4, BothHandsAfter = 7, TrickAfter = 10, AtOnceChance = 0.1, PaceAfterEach = 0.95, DanceBeat = 0.9, DanceTurns = false, NightRealMinutes = 45 },
        Difficulty.Hard => new() { HomeCountSeconds = 35, HuntStart = 5.5, HuntGain = 0.15, HuntMost = 8.5, GripPerSecond = 5, ClosedGrip = 26, ReachSeconds = 0.95, SackAfter = 0, BothHandsAfter = 0, TrickAfter = 0, AtOnceChance = 0.3, PaceAfterEach = 0.9, DanceBeat = 0.62, NightRealMinutes = 30 },
        _ => new(),
    };
}
