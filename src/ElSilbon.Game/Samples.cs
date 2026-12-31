using ElSilbon.Core;
using ElSilbon.Game.Screens;
using ElSilbon.Game.Views;

namespace ElSilbon.Game;

/// <summary>Made-up moments for sample pictures. They use the real map and the real rules for words.</summary>
public static class Samples
{
    public const string Seed = "jungle";

    public static Shown? Make(string scene)
    {
        Core.Game game = scene.StartsWith("cano", StringComparison.Ordinal) ? WithCreek() : scene.StartsWith("hut", StringComparison.Ordinal) ? WithHut()
            : new(GameOptions.Short(Seed, Difficulty.Normal));
        World world = game.World;
        Stretch first = world.Stretches[0], last = world.Stretches[^1];
        Stretch stretch = world.Stretches.FirstOrDefault(s => s.Encounter == EncounterKind.StandingInRoad) ?? world.Stretches[0];
        Stretch bare = world.Stretches.FirstOrDefault(s => s.Straight is not null) ?? stretch;
        RoadPath main = stretch.Main, trail = stretch.Trail;
        double onRoad = StraightestPiece(main, 110);

        Shown At(RoadPath way, double along, double turn = 0, double? his = null, double hisBearing = 0, double view = 250, double side = 0)
        {
            double heading = way.HeadingAt(along) + turn;
            Vec2 player = way.PointAt(along) + Vec2.FromHeading(way.HeadingAt(along) + Math.PI / 2) * side;
            Vec2? silbon = his is { } distance ? player + Vec2.FromHeading(heading + hisBearing) * distance : null;
            WhistleReading whistle = silbon is { } s ? WhistleModel.Read(s, player, heading, game.Balance) : default;
            return Shown.From(game) with
            {
                Player = player, Heading = heading, Silbon = silbon, ViewDistance = view, Whistle = whistle,
                Caption = Captions.Whistle(whistle, whistle.Direction, false, Difficulty.Normal), Time = "2:40 AM", Breath = 0.8,
            };
        }

        Shown AheadOnRoad(double meters)
        {
            Vec2 from = main.PointAt(onRoad), to = main.PointAt(onRoad + meters);
            return At(main, onRoad, his: from.DistanceTo(to), hisBearing: Vec2.WrapAngle(from.HeadingTo(to) - main.HeadingAt(onRoad)));
        }

        // On a straight road, and a place so far ahead and so far to the right of its middle.
        (Shown, Vec2) Glimpse(double ahead, double aside)
        {
            Stretch open = world.Stretches.First(s => s.Straight is not null);
            double from = open.Straight!.Value.From + 20, to = from + ahead;
            return (At(open.Main, from), open.Main.PointAt(to) + Vec2.FromHeading(open.Main.HeadingAt(to) + Math.PI / 2) * aside);
        }

        // Among the trees before a treasure. This night may not have every kind.
        Shown AtTreasure(Func<Treasure, bool> which, double away)
        {
            Core.Game other = Enumerable.Range(0, 60).Select(i => new Core.Game(new GameOptions($"{Seed} treasure {i}", Difficulty.Normal, SilbonOn: false))).First(g => g.Finds.Any(f => f.Treasure is { } t && which(t)));
            Find find = other.Finds.First(f => f.Treasure is { } t && which(t));
            (Stretch on, bool isMain, _, double along) = other.World.NearestWay(find.Position);
            Vec2 road = (isMain ? on.Main : on.Trail).PointAt(along), from = find.Position + (road - find.Position).Normalized() * away;
            return At(main, onRoad) with
            {
                World = other.World, Jungle = other.Jungle, Finds = other.Finds, Player = from, Heading = from.HeadingTo(find.Position), Silbon = null, Whistle = default, Caption = CaptionText.None,
                ViewDistance = 120, Prompt = away < 6 ? find.Treasure!.Prompt : null,
            };
        }

        // As one sees the light from the way.
        Shown FromTheRoad(double further, bool isTrinket)
        {
            Func<Treasure, bool> which = t => t.Kind == (isTrinket ? TreasureKind.Medal : TreasureKind.Jar);
            Shown near = AtTreasure(which, 5);
            Find find = near.Finds.First(f => f.Treasure is { } t && which(t));
            (Stretch on, bool isMain, _, double along) = near.World.NearestWay(find.Position);
            Vec2 from = (isMain ? on.Main : on.Trail).PointAt(along + further);
            return near with { Player = from, Heading = from.HeadingTo(find.Position), Prompt = null, ViewDistance = isMain ? 250 : 120 };
        }

        // He holds Juan.
        Shown Held(double grip, double courage, Attack? attack, double reach, Belongings have, params DogShown[] dogs) =>
            At(main, onRoad, his: 2.5) with { Fight = new FightShown(grip, courage, attack, reach, have.Chili == 4), Belongings = have, Dogs = dogs };

        Belongings Carrying(int chili, bool cat)
        {
            var have = new Belongings(game.Balance);
            have.AddChili(chili);
            if (cat)
                have.TakeGarrocha();
            return have;
        }

        // Three friends in front of the player.
        Shown WithDogs(Shown now, bool pointing)
        {
            Vec2 Near(double ahead, double right) => now.Player + Vec2.FromHeading(now.Heading) * ahead + Vec2.FromHeading(now.Heading + Math.PI / 2) * right;
            (string, int, Vec2, bool)[] three = [("CANELO", 0, Near(5, -2.3), false), ("CAPITÁN", 2, Near(5.6, 2.4), false), ("TURECO", 5, Near(8, -0.6), true)];
            return now with
            {
                Dogs = [.. three.Select(d => new DogShown(d.Item1, d.Item2, DogState.Following, d.Item3, d.Item3.HeadingTo(now.Silbon ?? default), 0, d.Item4, false, pointing) { Rested = 0.4 })],
                GrowlToward = pointing ? now.Whistle.Direction : null, CanSendDogs = pointing, Belongings = Carrying(3, true),
            };
        }

        // Standing a little before something that lies beside the way.
        Shown Before(Vec2 thing, string prompt)
        {
            (Stretch on, bool isMain, _, double along) = world.NearestWay(thing);
            RoadPath way = isMain ? on.Main : on.Trail;
            return At(way, along - 5, view: isMain ? 250 : 120) with { Prompt = prompt, Whistle = default, Caption = CaptionText.None };
        }

        Shown Drunk(Shown now, int much) => now with { Drunk = much, Points = (700, 750) };

        // On the river, some way beyond the first village, looking this far to the side.
        Shown Afloat(double turned, double stuck = 0, double? his = null)
        {
            RoadPath river = world.River!;
            double at = world.LandingAt(0) + 330, heading = river.HeadingAt(at) + turned;
            Vec2 player = river.PointAt(at);
            Vec2? silbon = his is { } distance ? world.OnLand(player + Vec2.FromHeading(heading + 0.2) * distance, 2) : null;
            WhistleReading whistle = silbon is { } s ? WhistleModel.Read(s, player, heading, game.Balance) : default;
            return At(main, onRoad) with
            {
                Player = player, Heading = heading, Silbon = silbon, Whistle = whistle, Caption = Captions.Whistle(whistle, whistle.Direction, false, Difficulty.Normal),
                Riding = new(RideKind.Boat, stuck > 0 ? 0 : 7, MetersLeft: 640, StuckFor: stuck, Where: "EL SAMÁN", Turned: turned),
                Prompt = stuck > 0 ? $"STUCK: {stuck:0} SECONDS.   E   GO ASHORE HERE" : "E   GO ASHORE HERE",
                Dogs = [new DogShown("CANELO", 0, DogState.Riding, default, 0), new DogShown("CAPITÁN", 2, DogState.Riding, default, 0, IsTired: true) { Rested = 0.6 }],
            };
        }

        // On the bank at the landing of the second village.
        Shown OnTheBank(double ahead)
        {
            RoadPath river = world.River!;
            double at = world.LandingAt(1);
            Vec2 player = world.OnLand(river.PointAt(at - ahead), 3);
            return At(main, onRoad) with
            {
                Player = player, Heading = player.HeadingTo(river.PointAt(at + 2)),
                Rides = [new(RideKind.Boat, river.PointAt(at + 45), river.HeadingAt(at + 45) + Math.PI)],
            };
        }

        // Before the caño, with him waiting on the far bank.
        Shown AtTheCreek(bool isTrail)
        {
            Stretch dealt = world.Stretches.First(s => s.Creek is not null);
            Creek creek = dealt.Creek!;
            RoadPath way = isTrail ? dealt.Trail : dealt.Main;
            double crossing = way.Nearest(isTrail ? creek.Log : creek.Ford).Along;
            Vec2 him = way.PointAt(crossing + game.Balance.CanoWaitsBeyond);
            Shown now = At(way, crossing - 14, view: isTrail ? 120 : 250);
            return now with { Silbon = him, Whistle = new WhistleReading(WhistleLevel.Faint, Direction.Ahead, 0, 0.3), Caption = new EdgeReached(IsCreek: true).Caption is { } words ? new CaptionText("WHISTLE: faint, straight ahead", words) : CaptionText.None };
        }

        // On the road toward the hut, with him at its door, or not.
        Shown AtTheHut(bool isCounting)
        {
            Hut hut = world.Huts.First(h => !h.IsOnTrail);
            RoadPath way = world.Stretches[hut.Stretch].Main;
            double along = way.Nearest(hut.House.Door).Along - 34;
            Shown now = At(way, along) with { Silbon = isCounting ? hut.Seat : null, Whistle = default, Caption = CaptionText.None, BonesCounted = isCounting ? 23 : 0, IsSitting = isCounting };
            return now with { Heading = now.Player.HeadingTo(hut.House.Door) };
        }

        // Inside the gate of home: he sits at the door and counts, and Juan's dogs stand by it.
        Shown AtHome()
        {
            RoadPath way = world.Stretches[^1].Main;
            Vec2 seat = world.HomeSeat;
            double along = way.Length;
            while (along > 0 && way.PointAt(along).DistanceTo(seat) < 34)
                along -= 0.5;
            House home = world.HomeHouse;
            Vec2 ahead = Vec2.FromHeading(home.Facing), aside = Vec2.FromHeading(home.Facing + Math.PI / 2);
            Shown now = At(way, along) with
            {
                Silbon = seat, IsSitting = true, HomeCount = (17, 40), Whistle = default, Caption = Captions.AtTheDoor(Direction.Ahead, isSitting: true, isHidden: false, 0, false, game.Belongings, game.Balance), HisCourage = (142, 150),
                Dogs = [new DogShown("NEGRO", 3, DogState.AtHome, home.Door + ahead * 2.5 - aside * 3.2, home.Facing), new DogShown("CANELA", 0, DogState.AtHome, home.Door + ahead * 2.5 + aside * 3.2, home.Facing)],
            };
            return now with { Heading = now.Player.HeadingTo(seat) };
        }

        // Both beside the road, turned this way.
        static Shown WithRides(Shown now, double turned = 1.1)
        {
            Vec2 Near(double ahead, double right) => now.Player + Vec2.FromHeading(now.Heading) * ahead + Vec2.FromHeading(now.Heading + Math.PI / 2) * right;
            return now with
            {
                Rides = [new(RideKind.Horse, Near(7, -2.6), now.Heading + turned), new(RideKind.Mule, Near(6, 1.6), now.Heading + turned)],
                Prompt = "E   GET ON THE MULE",
            };
        }

        // Among the houses, looking along the ring of them.
        Shown Beside(RoadPath way, Vec2 village)
        {
            double back = way.HeadingAt(way.Length) + Math.PI;
            Vec2 player = village + Vec2.FromHeading(back) * 6;
            return At(way, way.Length - 6) with { Player = player, Heading = back + 1.15 };
        }

        return scene switch
        {
            "fight" => Held(31, 79, null, 0, Carrying(2, false)),
            "fight-left" => Held(40, 64, new Attack(AttackKind.Hand, Side.Left), 0.35, Carrying(0, false)),
            "fight-right" => Held(57, 44, new Attack(AttackKind.Hand, Side.Right), 0.9, Carrying(1, false), new DogShown("CANELO", 0, DogState.Attacking, default, 0, 0, false, true) { HoldsArm = true }, new DogShown("CAPITÁN", 2, DogState.Attacking, default, 0) { Side = Side.Right }),
            "fight-sack" => Held(44, 70, new Attack(AttackKind.Sack, Side.Right, true), 0.55, Carrying(1, false)),
            "fight-sack-near" => Held(44, 70, new Attack(AttackKind.Sack, Side.Left), 0.85, Carrying(1, false)),
            "fight-both" => Held(35, 60, new Attack(AttackKind.BothHands, Side.Left, true), 0.5, Carrying(0, false), new DogShown("CANELO", 0, DogState.Following, default, 0)),
            "fight-trick" => Held(35, 60, new Attack(AttackKind.Trick, Side.Right, true), 0.5, Carrying(0, false)),
            "fight-held" => Held(52, 48, new Attack(AttackKind.Hand, Side.Left), 0.7, Carrying(1, false), new DogShown("CANELO", 0, DogState.Attacking, default, 0, 0, false, true) { HoldsArm = true }, new DogShown("RAYO", 3, DogState.Following, default, 0)),
            "fight-sack-held" => Held(52, 48, new Attack(AttackKind.Sack, Side.Right), 0.6, Carrying(1, false), new DogShown("CAPITÁN", 2, DogState.Attacking, default, 0, 0, false, true) { HoldsArm = true, Side = Side.Right }),
            "fight-pole" => Held(40, 64, new Attack(AttackKind.Hand, Side.Left), 0.5, Carrying(3, true)),
            "fight-pole-hit" => Held(40, 64, null, 0, Carrying(3, true)) with { FightBlow = new Struck(DefenseKind.Garrocha, 46, Side.Left) },
            "fight-pole-miss" => Held(52, 64, null, 0, Carrying(0, true)) with { FightBlow = new AttackLanded(new Attack(AttackKind.Hand, Side.Left), Answer.StrikeRight, DefenseKind.Garrocha) },
            "fight-cat" => Held(72, 30, new Attack(AttackKind.Hand, Side.Left), 0.6, Carrying(4, true), [.. new[] { 3, 1, 5 }.Select((look, i) => new DogShown(look == 5 ? "TURECO" : "PIMIENTA", look, DogState.Attacking, default, 0, 0, false, true) { Side = i == 1 ? Side.Right : Side.Left, HoldsArm = i == 1 })]),
            "dogs" => WithDogs(At(main, onRoad, his: 30, hisBearing: 0.5), true),
            "dogs-behind" => WithDogs(At(main, onRoad, his: 60, hisBearing: 2.9), true),
            "dogs-left" => WithDogs(At(main, onRoad, his: 60, hisBearing: -1.6), true),
            "dogs-walk" => WithDogs(At(main, onRoad, his: 500), false),
            "lost-dog" => Before(game.Dogs.All[0].Position, "E   GIVE THE DOG AN AREPA (YOU HAVE 3)"),
            "chili" => Before(game.Finds.First(f => world.NearestWay(f.Position).IsMain).Position, "E   PICK THE CHILI (YOU HAVE 0 OF 5)"),
            "cat" => WithCat(Before(trail.PointAt(trail.Length / 2), "E   TAKE THE GARROCHA (CATTLE POLE)")),
            "title" => At(main, onRoad, his: 10, hisBearing: 0.42) with { Whistle = default, Caption = CaptionText.None },
            "road" => At(main, onRoad),
            "trail" => At(trail, trail.Length / 2, view: 120),
            "jungle" => At(main, 500, turn: 0.4, side: 45),
            "fork" => At(first.Main, first.Fork + 16),
            "village" => At(first.Main, first.Main.Length - 48),
            "village-side" => Beside(first.Main, world.Places[1].Position),
            "edge" => At(first.Main, 0, turn: Math.PI, side: 0) with { Player = world.Places[0].Position - Vec2.FromHeading(first.Main.HeadingAt(0)) * 298 },
            "home" => At(last.Main, last.Main.Length - 34),
            "straight" => At(bare.Main, bare.Straight!.Value.From),
            "silbon" => At(main, onRoad, his: 9, hisBearing: 0.06),
            "hit-pole" => At(main, onRoad, his: 7, hisBearing: 0.06) with { Belongings = Carrying(2, true), Blow = new BlowShown(DefenseKind.Garrocha, 0.18, 86) },
            "hit-pole-back" => At(main, onRoad, his: 11, hisBearing: 0.06) with { Belongings = Carrying(2, true), Blow = new BlowShown(DefenseKind.Garrocha, 0.6, 86) },
            "hit-whip" => At(main, onRoad, his: 4.6, hisBearing: -0.2) with { Belongings = Carrying(1, false), Blow = new BlowShown(DefenseKind.Whip, 0.2, 97) },
            "hit-chili" => At(main, onRoad, his: 10, hisBearing: 0.1) with { Belongings = Carrying(1, false), Blow = new BlowShown(DefenseKind.Chili, 0.25, 97) },
            "hit-behind" => At(main, onRoad, his: 6, hisBearing: 2.6) with { Belongings = Carrying(2, true), Blow = new BlowShown(DefenseKind.Garrocha, 0.18, 79) },
            "near-30" or "near-80" or "near-130" => At(main, onRoad, his: int.Parse(scene[5..], System.Globalization.CultureInfo.InvariantCulture), hisBearing: 2.6),
            "animal-toad" or "animal-potoo" or "animal-pauraque" or "animal-thickknee" or "animal-howler" or "animal-chachalaca" =>
                At(main, onRoad, his: 320, hisBearing: -0.5) with { Whistle = default, Heard = Enum.GetValues<AnimalKind>().First(k => scene.EndsWith(k.ToString(), StringComparison.OrdinalIgnoreCase)) is var kind ? new AnimalHeard(kind, WhistleModel.DirectionOf((int)kind * 1.2 - 2.4), (int)kind * 1.2 - 2.4) : null },
            "treasure" or "treasure-far" => AtTreasure(t => t.Kind == TreasureKind.Jar, scene == "treasure" ? 5 : 32),
            "treasure-spur" => AtTreasure(t => t.Kind == TreasureKind.Spur, 5),
            "treasure-medal" => AtTreasure(t => t.Kind == TreasureKind.Medal, 5),
            "treasure-purse" => AtTreasure(t => t.Kind == TreasureKind.Purse, 5),
            "treasure-road" or "treasure-road-2" or "treasure-road-3" or "treasure-road-4" => FromTheRoad(scene[^1] switch { '2' => 0, '3' => -30, '4' => 12, _ => -14 }, scene[^1] == '4'),
            "treasure-false" => AtTreasure(t => t.IsFalse, 7) with { Drunk = 60, Thinks = 2000, Points = (700, 750) },
            "toad" => At(main, onRoad) is var hops ? hops with { Toad = (hops.Player + Vec2.FromHeading(hops.Heading + 0.2) * 3.5, 0.4) } : null!,
            "dart" or "dart-far" => Glimpse(scene == "dart" ? 85 : 105, 2) is var (at, him) ? at with { Silbon = him } : null!,
            "dart-side" => Glimpse(85, 11) is var (at, him) ? at with { Silbon = him } : null!,
            "shadow" => Glimpse(60, 6) is var (at, it) ? at with { Shadow = new(it, 1) } : null!,
            "shadow-in" => Glimpse(60, 12) is var (at, it) ? at with { Shadow = new(it, 1) } : null!,
            "shadow-trail" => At(trail, trail.Length / 2, view: 120) with { Shadow = new(trail.PointAt(trail.Length / 2 + 48) + Vec2.FromHeading(trail.HeadingAt(trail.Length / 2 + 48) + Math.PI / 2) * 4, 1) },
            "storm" or "storm-lightning" => At(main, onRoad, his: 160, hisBearing: 2.8, view: 130) is var wet && scene == "storm" ? wet with { Rain = 1 } : wet with { Rain = 1, Flash = 1, Bolt = (wet.Heading + 0.3, 7, 1) },
            "storm-trail" => At(trail, trail.Length / 2, his: 160, hisBearing: 2.8, view: 85) with { Rain = 1, Sky = new Thunder().Caption },
            "near-trail" => At(trail, trail.Length / 2, his: 35, hisBearing: 2.6, view: 120),
            "whistle-loud" => At(main, onRoad, his: 320, hisBearing: 0.5),
            "whistle-medium" => At(main, onRoad, his: 190, hisBearing: -0.9),
            "whistle-faint" => AheadOnRoad(75),
            "whistle-silent" => AheadOnRoad(22),
            "whistle-behind" => At(main, onRoad, his: 90, hisBearing: 3.0),
            "hidden" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { Cover = Cover.Hidden },
            "hide-help" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { Cover = Cover.Bushes },
            "hide-bare" => At(main, 500, turn: -1.4, side: 9, his: 60, hisBearing: 0.4) with { Cover = Cover.Bare },
            "searching" => At(main, onRoad, side: 5.5, turn: 2.9, his: 10, hisBearing: 0.2) with
            {
                Cover = Cover.Hidden, Caption = Captions.Whistle(new(WhistleLevel.Silent, Direction.Ahead, 0.2, 0), Direction.Behind, false, Difficulty.Normal, hidden: true),
            },
            "coins" => Before(game.Finds.First(f => f.Kind == FindKind.Coins && world.NearestWay(f.Position).IsMain).Position, "E   PICK UP THE 4 COINS"),
            "drunk-40" or "drunk-60" or "drunk-80" => Drunk(AheadOnRoad(75), int.Parse(scene[6..], System.Globalization.CultureInfo.InvariantCulture)),
            "drunk-village" => Drunk(At(first.Main, first.Main.Length - 48), 65),
            "musicians-horse" => At(main, onRoad) with { Riding = new(RideKind.Horse, 1.4), IsEscorted = true, Musicians = main.PointAt(onRoad + 8) + Vec2.FromHeading(main.HeadingAt(onRoad) + Math.PI / 2) * 1.6, Whistle = default, Caption = CaptionText.None },
            "ride-horse" => At(main, onRoad) with { Riding = new(RideKind.Horse, 10) },
            "ride-horse-right" => At(main, onRoad, his: 180, hisBearing: 1.3) with { Riding = new(RideKind.Horse, 10, 1.3) },
            "ride-horse-behind" => At(main, onRoad, his: 50, hisBearing: 2.9) with { Riding = new(RideKind.Horse, 0, 2.9, IsAfraid: true) },
            "ride-mule" => At(main, onRoad) with { Riding = new(RideKind.Mule, 6) },
            "ride-mule-stands" => At(main, onRoad, his: 48, hisBearing: 0.12) with { Riding = new(RideKind.Mule, IsAfraid: true) },
            "ride-boat" => Afloat(0),
            "ride-boat-side" => Afloat(-world.RiverSide * 1.2, his: 60),
            "ride-boat-back" => Afloat(Math.PI * 0.9),
            "ride-boat-stuck" => Afloat(0.3, 21),
            "river" => OnTheBank(14),
            "river-far" => OnTheBank(70),
            "silbon-drunk" => Drunk(At(main, onRoad, his: 14, hisBearing: 0.06), 69),
            "silbon-sober" => At(main, onRoad, his: 14, hisBearing: 0.06),
            "fight-drunk" => Held(57, 64, new Attack(AttackKind.Hand, Side.Right), 0.6, Carrying(1, false)) with { Drunk = 100 },
            "fight-drunk-sack" => Held(30, 64, new Attack(AttackKind.Sack, Side.Left), 0.55, Carrying(1, false)) with { Drunk = 60 },
            "fallen" => Drunk(At(main, onRoad, his: 120, hisBearing: 0.4), 80) with { IsDown = true },
            "rides" => WithRides(At(main, onRoad)),
            "rides-behind" => WithRides(At(main, onRoad), Math.PI * 0.8),
            "cano-trail" or "cano-road" => AtTheCreek(scene == "cano-trail"),
            "hut" or "hut-counting" => AtTheHut(scene == "hut-counting"),
            "musicians" => At(main, onRoad) with { Musicians = main.PointAt(onRoad + 12) + Vec2.FromHeading(main.HeadingAt(onRoad) + Math.PI / 2) * 1.6, Whistle = default, Caption = CaptionText.None },
            "lost-dog-crying" => At(main, onRoad) with { Whistle = default, Caption = new CaptionText("", new DogWhimpers(Direction.Left).Caption!) },
            "home-count" => AtHome(),
            "home-blow" => AtHome() is var hurt ? hurt with { Blow = new BlowShown(DefenseKind.Garrocha, 0.3, 129, 150), Belongings = Carrying(3, true), HisCourage = (129, 150) } : null,
            "home-fight" => Held(38, 120, new Attack(AttackKind.Hand, Side.Left), 0.45, Carrying(0, false),
                new DogShown("NEGRO", 3, DogState.Attacking, default, 0, 0, false, true), new DogShown("CANELA", 0, DogState.Attacking, default, 0, 0, false, true) { Side = Side.Right }) is var door ? door with { HomeCount = (31, 40), Fight = door.Fight! with { CourageMost = 150 } } : null,
            "map-long" => Shown.From(InVillage(2)),
            "map" => Shown.From(Halfway()),
            "map-near" => AheadOnRoad(14),
            _ => null,
        };
    }

    /// <summary>A whole night whose map has a caño.</summary>
    private static Core.Game WithCreek()
    {
        for (int i = 0; ; i++)
        {
            Core.Game game = new(new GameOptions($"{Seed} {i}", Difficulty.Normal, SilbonOn: false));
            if (game.World.Creeks.Count > 0)
                return game;
        }
    }

    /// <summary>A whole night whose map has an empty hut.</summary>
    private static Core.Game WithHut()
    {
        for (int i = 0; ; i++)
        {
            Core.Game game = new(new GameOptions($"{Seed} {i}", Difficulty.Normal, SilbonOn: false));
            if (game.World.Huts.Count > 0)
                return game;
        }
    }

    private static Shown WithCat(Shown now) => now with
    {
        Finds = [.. now.Finds, new Find(FindKind.Garrocha, now.Player + Vec2.FromHeading(now.Heading + 0.45) * 5, 1)],
    };

    /// <summary>A night that was lost at dawn, with a jar of gold in the bag that was never one.</summary>
    public static Core.Game WithFalseGold()
    {
        Core.Game game = new(new GameOptions(Seed, Difficulty.Normal));
        if (game.Village!.IsCupOffered)
            game.Village.AnswerCup(CupAnswer.Drink);
        game.Village.Choose(VillageChoice.Walk);
        int find = Enumerable.Range(0, game.Finds.Count).First(i => game.Finds[i].Treasure is { IsFalse: true });
        NightSave save = game.TakeEvents().OfType<NightSaved>().Last().Save;
        // He lies down in a hammock and sleeps until day.
        game = Core.Game.Load(save with { Departure = null, Minutes = game.Balance.NightMinutes - 1, Drunk = 90, FindsTaken = [.. save.FindsTaken, find], InDoubt = [find] });
        if (game.Village!.IsCupOffered)
            game.Village.AnswerCup(CupAnswer.Drink);
        if (game.Status == GameStatus.Playing)
            game.Village.Choose(VillageChoice.Hammock);
        return game;
    }

    /// <summary>A night that has come to this end, by playing it.</summary>
    public static Core.Game Ended(GameStatus status)
    {
        Core.Game game = new(GameOptions.Short(Seed, Difficulty.Normal, startMinute: status == GameStatus.Dawn ? 600 : 360, silbonOn: status != GameStatus.Home));
        while (game.Status == GameStatus.Playing)
        {
            Vec2 here = game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(game.World.Ahead(here, 14).Place) - game.Player.Heading);
            game.Advance(0.05, new PlayerInput(Math.Abs(off) < 1 ? 1 : 0, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        return game;
    }

    /// <summary>The menus, filled with sample contents.</summary>
    public static Menu? MakeMenu(string name)
    {
        static void Nothing()
        {
        }

        return name switch
        {
            "title" => new TitleScreen("", new TitleChoices(_ => { }, _ => { }, Nothing)),
            "title-saved" => new TitleScreen("", new TitleChoices(_ => { }, _ => { }, Nothing) { Night = SavedNight(true), News = "Your saved night can't be read, so it was set aside." }),
            "settings" => new SettingsScreen(_ => { }, Nothing) { Back = Nothing },
            "scores" => new ScoresScreen(SomeScores(), Nothing) { Back = Nothing },
            "scores-none" => new ScoresScreen(new ScoreTable(), Nothing) { Back = Nothing },
            "about-1" or "about-2" or "about-3" or "about-4" or "about-5" => new AboutScreen(name[^1] - '1', _ => { }, Nothing) { Back = Nothing },
            "go-back" => new GoBackScreen(SavedNight(true), _ => { }, Nothing) { Back = Nothing },
            "difficulty" => new DifficultyScreen(_ => { }) { Back = Nothing },
            "difficulty-saved" => new DifficultyScreen(_ => { }, SavedNight(false).Newest) { Back = Nothing },
            "howto" => new HowToPlayScreen(Nothing, Nothing) { Back = Nothing },
            "howto-fight" => new HowToFightScreen(Nothing, Nothing) { Back = Nothing },
            "howto-party" => new HowToPartyScreen(Nothing, Nothing) { Back = Nothing },
            "howto-home" => new HowToHomeScreen(Nothing) { Back = Nothing },
            "party" => new VillageScreen(InVillage(0), Nothing) { Back = Nothing },
            "cup" => new VillageScreen(InVillage(0, isWelcomed: false), Nothing) { Back = Nothing },
            "cup-again" => new VillageScreen(InVillage(3, isWelcomed: false), Nothing) { Back = Nothing },
            "verses" => new VillageScreen(InVillage(0, sings: true), Nothing) { Back = Nothing },
            "verses-drunk" => new VillageScreen(InVillage(3, sings: true), Nothing) { Back = Nothing },
            "party-late" => new VillageScreen(InVillage(3), Nothing) { Back = Nothing },
            "dance" => new VillageScreen(InVillage(0, dances: true), Nothing) { Back = Nothing },
            "pause" => new PauseScreen(Seed, "", Nothing, Nothing, Nothing, Nothing, Nothing, SavedNight(false).Newest) { Back = Nothing },
            "end-home" => new EndScreen(Ended(GameStatus.Home), Seed, Nothing, Nothing, Nothing),
            "end-captured" => new EndScreen(Ended(GameStatus.Captured), Seed, Nothing, Nothing, Nothing, Nothing, 3),
            "end-dawn" => new EndScreen(Ended(GameStatus.Dawn), Seed, Nothing, Nothing, Nothing),
            _ => null,
        };
    }

    /// <summary>A night with four villages behind it.</summary>
    private static NightFile SavedNight(bool isOver)
    {
        var file = new NightFile { Id = "sample" };
        foreach (NightSaved e in InVillage(4).TakeEvents().OfType<NightSaved>())
            file.Add(e.Save);
        if (isOver)
            file.End();
        return file;
    }

    private static ScoreTable SomeScores()
    {
        var table = new ScoreTable();
        for (int i = 0; i < 22; i++)
            table.Add(new ScoreLine($"{i}", 11_350 - 487 * i, i % 3 == 0 ? Difficulty.Easy : Difficulty.Normal, i % 4 == 0 ? "caballo viejo" : $"{734_911 - 1234 * i}", $"2026-12-{28 - i:00}", i % 5 != 2));
        return table;
    }

    /// <summary>A night that has come to this village, by boat, with two cups in each.</summary>
    private static Core.Game InVillage(int village, bool dances = false, bool sings = false, bool isWelcomed = true)
    {
        Core.Game game = new(new GameOptions(Seed, Difficulty.Normal, SilbonOn: false));
        game.Belongings.AddMoney(village * 8);
        for (int i = 0; i < village; i++)
        {
            game.Village!.AnswerCup(CupAnswer.Drink);
            game.Village!.Choose(VillageChoice.Cup);
            game.Village!.Choose(VillageChoice.Boat);
            while (game.Village is null && game.Status == GameStatus.Playing)
                game.Advance(0.05, new PlayerInput(0, 0, 0, false, game.Rides.Current is null ? PlayerActions.Use : PlayerActions.None));
        }

        if (isWelcomed)
            game.Village!.AnswerCup(CupAnswer.Drink);
        if (sings)
            game.Village!.Choose(VillageChoice.Verses);
        if (dances)
        {
            game.Village!.Choose(VillageChoice.Dance);
            for (int i = 0; i < 60 * 3.6; i++)
                game.Village!.StepDance(1 / 60.0, PlayerActions.None);
        }

        return game;
    }

    private static Core.Game Halfway()
    {
        Core.Game game = new(GameOptions.Short(Seed, Difficulty.Normal, silbonOn: false));
        for (int i = 0; i < 20 * 300; i++)
        {
            Vec2 here = game.Player.Position;
            double off = Vec2.WrapAngle(here.HeadingTo(game.World.Ahead(here, 14).Place) - game.Player.Heading);
            game.Advance(0.05, new PlayerInput(1, 0, Math.Clamp(off, -0.1, 0.1), false));
        }

        return game;
    }

    private static double StraightestPiece(RoadPath way, double length) =>
        Enumerable.Range(20, 100).Select(i => i * 10.0).Where(s => s + length < way.Length - 150)
            .MinBy(s => length - way.PointAt(s + length).DistanceTo(way.PointAt(s)));
}
