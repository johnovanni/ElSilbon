# Stage 4a, the road and the door: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every stretch gets one encounter from a deck of six, the musicians may rescue a dancer, and the night ends at Juan's door with El Silbón counting bones.

**Architecture:** The deck is dealt when the map is made (`WorldGenerator`), so the same word gives the same night. Each encounter is an `Encounter` subclass in `ElSilbon.Core/Encounters` with a road form and a trail form. The world carries what an encounter needs on the map: the straight, the hut, the creek. The ending at home is a new state of El Silbón (`AtTheDoor`), a home count kept by `Game`, and home rules kept in `GameBalance`. The Godot side only draws what `Shown` says.

**Tech Stack:** C# (.NET 10), Godot 4.7.2 .NET, xUnit. Helpers in `.superpowers/env.sh`: `ft "filter"`, `full`, `smoke`, `snap`, `b`, `paintonly`, `ci`.

**Spec:** `docs/superpowers/specs/2026-12-17-stage-4-design.md` (approved 2026-12-17). The earlier rules are in `docs/superpowers/specs/2026-12-16-late-1800s-design.md` and `docs/requirements.md`.

## Global Constraints

- Everything that matters is on screen; nothing depends on sound. Spanish always with English beside it.
- All numbers in `GameBalance`; all chance from the seed (`SeededRandom`, forked by name).
- 1890: no engines, no glass. Nobody drunk but Juan. No caricature. Nothing Venezuelan drawn without a line in `docs/culture.md`, documented or marked "guess".
- Player text: "bag of bones" or "bag", never "sack". US spelling.
- He never stands in or beyond the river. No dog or horse is ever hurt.
- Speed: 60 frames a second on average and 30 in the slowest 1%.
- Requirements, test cases and decisions (D58 onward) are kept current. Commit locally after each task; nothing goes to GitHub.

## Review Focus

1. A player who reaches home while El Silbón holds him, is driven off, or was just rescued: the ending must still begin and be winnable. (Task 6 test `T_HOM_6_TheEndingBeginsWhateverHeWasDoing`.)
2. Dawn during the count, and a pause or another window during it: the count stops in a pause and dawn still ends the night. (Task 6 test `T_HOM_7_DawnAtTheDoor`; smoke check.)
3. Taking a boat, the jungle or the other way past an encounter: it is met on the other way, or, by boat only, skipped. (Task 1 test `T_ENC_12_EveryWayMeetsIt`.)
4. A horse or mule ridden into an encounter: the horse refuses and the mule stands as usual, and he can't take Juan from a boat. (Task 3 test `T_ENC_13_RidingIntoTheHut`.)
5. The rescue when Juan has danced only in a village that came after a capture save, or danced and then was rescued once already: it happens exactly once a night. (Task 5 test `T_FIG_17_OnlyOnce`.)

---

### Task 1: The deck

**Files:**
- Modify: `src/ElSilbon.Core/World/Stretch.cs`, `src/ElSilbon.Core/World/WorldGenerator.cs`, `src/ElSilbon.Core/Game.cs` (`StepEncounter`), `src/ElSilbon.Core/GameBalance.cs`
- Test: `tests/ElSilbon.Core.Tests/EncounterTests.cs`

**Interfaces:**
- Produces: `enum EncounterKind { StandingInRoad, LongStraight, EmptyHouse, LostDog, Musicians, Cano }`; `static class EncounterDeck { static EncounterKind[] Deal(SeededRandom random, int stretches); static bool IsHard(EncounterKind); static bool IsGentle(EncounterKind); }` in `Encounters/EncounterDeck.cs`; `Stretch.Encounter` keeps its name.
- `Encounter.TryStart(EncounterScene)` and `Encounter.Step` stay as they are. Each new kind gets a class in Task 2–4; until then `Game.StepEncounter` falls back to `StandingInRoad`.

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void T_ENC_11_TheDeck()
// 500 maps of 5 stretches: no kind twice in a night; [0] is gentle (LostDog or Musicians);
// [^1] is hard (LongStraight or Cano); every kind is dealt at least 300 times in all.
// Maps of 2 stretches: [0] gentle, [1] hard.

[Fact] public void T_ENC_12_EveryWayMeetsIt()
// For each kind, 40 nights by a Walker on the road and 40 by a Walker on the trail:
// EncounterStarted with that kind is told on that stretch both ways.
```

- [ ] **Step 2: Run** `ft "FullyQualifiedName~T_ENC_11|FullyQualifiedName~T_ENC_12"`. Expected: build errors for the new names.
- [ ] **Step 3: Implement `EncounterDeck.Deal`**, and use it in `WorldGenerator.Create` (its own fork, `"deck"`, so the roads stay as they are). `Game.StepEncounter` picks the class by kind, on either way. The long straight on the trail is `StandingInRoad`, as now.
- [ ] **Step 4: Run** the same filter, then `ft "FullyQualifiedName~EncounterTests|FullyQualifiedName~WorldGeneratorTests"`. Expected: PASS.
- [ ] **Step 5: Commit** with `ci "The encounter deck: five of six, gentle first and hard last"`.

### Task 2: The caño

**Files:**
- Create: `src/ElSilbon.Core/Encounters/Cano.cs`
- Modify: `World/Stretch.cs` (add `Creek? Creek`), `World/WorldGenerator.cs`, `World/World.cs`, `Player.cs`, `src/ElSilbon.Game/Views/NightView.cs`, `Views/GroundView.cs`, `Views/PlacesView.cs` (log and stones), `Hud/MapView.cs`
- Test: `tests/ElSilbon.Core.Tests/CanoTests.cs`

**Interfaces:**
- Produces: `sealed record Creek(RoadPath Water, double HalfWidth, Vec2 Log, double LogHeading, Vec2 Ford)` in `World/Creek.cs`. `World.IsInCreek(Vec2 p, double around = 0)`. `Terrain.Water` covers the creek too, except on the log (1 m wide, 9 m long) and the ford (4 m wide).
- Numbers: `CreekHalfWidth = 3.5`, `CanoWaitsBeyond = 12` (meters beyond the crossing, on the far side).

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void T_CAN_1_TheCreekCrossesBothWays()
// 100 maps with a caño: the creek crosses Main and Trail of its stretch once each, between 35% and 65% of their length;
// it ends in the river on one side and at least 150 m beyond the road on the other; it never touches a village, house or find.

[Fact] public void T_CAN_2_OnlyAtTheLogOrTheFord()
// A player walking straight across the creek anywhere but the crossings stops at the edge (EdgeReached, IsRiver: true);
// on the log and over the ford he crosses. He never stands in the water.

[Fact] public void T_CAN_3_HeWaitsBeyond()
// Coming along the trail, he stands 12 m beyond the log; on the road, 12 m beyond the ford; hard: he hunts once Juan steps off the far end.
```

- [ ] **Step 2: Run** `ft "FullyQualifiedName~CanoTests"`. Expected: build errors.
- [ ] **Step 3: Implement.** The creek is made only for a stretch dealt `Cano`, from its own fork (`"creek {i}"`). `Cano : Encounter` places him with `Silbon.PlaceAt` at the far side of the way Juan is on, then `StandStill(StandingSeconds)`. He may cross the creek; the player only at the crossings. Draw it with `GroundView.AddRiver(points, CreekHalfWidth)`, a log card or a box, and a row of stones.
- [ ] **Step 4: Run** `ft "FullyQualifiedName~CanoTests|FullyQualifiedName~RiverTests|FullyQualifiedName~HouseTests"`. Expected: PASS.
- [ ] **Step 5: Snapshots** `cano-trail`, `cano-road` (new in `Samples.cs`): look at them. **Commit:** `ci "The caño: a creek with a log on the trail and a ford on the road"`.

### Task 3: The empty house

**Files:**
- Create: `Encounters/EmptyHouse.cs`, `Silbon/Counting.cs`
- Modify: `World/World.cs` (huts in `Houses`), `World/House.cs` (`EmptyLook = 4`), `Game.cs` (loot by E), `Silbon/Silbon.cs`, `GameEvent.cs`, `Game/Views/SilbonView.cs` (sitting picture), `Painting/HousePainter.cs` (a dark hut), `Hud/CaptionView` or `HudView` (the count)
- Test: `tests/ElSilbon.Core.Tests/EmptyHouseTests.cs`

**Interfaces:**
- Produces: `SilbonStateKind.Counting`; `Silbon.BonesCounted` (int, 0 when not counting); `record HutLoot(Vec2 Door, FindKind? Kind, int Count)` per hut, kept in `World.Huts`; event `CountingBones(int Count)` each new number. Prompt `"E   LOOK INSIDE THE HUT"`.
- Numbers: `CountSeconds = 60`, `CountNoticesWalking = 25`, `CountNoticesRunning = 60`.

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void T_ENC_5_HeCountsAtTheHut()
// He sits at the door of a dark hut 300 to 400 m ahead, beside the way Juan is on, and counts for 60 s: the screen shows each number.
// Walking past at 30 m: he goes on counting. Running within 60 m, walking within 25 m, or a strike: he hunts at once.
// When he has counted he gets up and withdraws, and E at the door gives what is inside (once).

[Fact] public void T_ENC_13_RidingIntoTheHut()
// On a horse at 40 m from the counting man: the horse refuses and turns; on the mule it stands; nothing is taken from a boat.
```

- [ ] **Step 2–4:** red, implement, green as in Task 1. `Counting : SilbonState` returns `Hunting(0)` on the triggers and `Withdrawing` when done.
- [ ] **Step 5: Snapshot** `hut` and `hut-counting`; **commit** `ci "The empty house: he counts the bones at its door"`.

### Task 4: The lost dog and the musicians

**Files:**
- Create: `Encounters/LostDogCrying.cs`, `Encounters/Musicians.cs`, `World/MusiciansWalk.cs`
- Modify: `Dogs/DogPack.cs` (add one dog at night time), `Silbon/SilbonSenses.cs` (`Escorted`), `Silbon/Silbon.cs` (`MayHunt` false while escorted), `Game.cs`, `GameEvent.cs`, `Shown.cs`, `Game/Views/FiguresView.cs` (three musicians), `Painting/` (a new `MusiciansPainter.cs`, from the 1870s engraving in culture.md), `docs/culture.md`
- Test: `tests/ElSilbon.Core.Tests/LostDogAndMusiciansTests.cs`

**Interfaces:**
- Produces: event `DogWhimpers(Direction Where)` every 6 s until the dog is a friend or 150 m behind; `Musicians { Vec2 Position; bool IsWithJuan; double WalkedWith }` in `Game.Musicians` (null when none); event `MusiciansSay(string Spanish, string English)`.
- Numbers: `LostDogAside = (50, 80)`, `LostDogBravery = 0.85`, `MusiciansSpeed = 1.4`, `MusiciansWalkWith = 200`, `MusiciansLight = 40`.

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void T_ENC_6_TheLostDogCries()
// A dog 50 to 80 m off the way; DogWhimpers says its direction at least every 6 s while Juan is within 150 m; an arepa makes it a friend; its bravery is 0.85.
// While it cries, he stalks 15% nearer than usual (`LostDogDrawsHim = 0.85` on his keep-away distance).

[Fact] public void T_ENC_8_TheMusicians()
// They come along the way toward Juan, turn and walk with him at 1.4 m/s for 200 m: while Juan is within 15 m of them, he never comes within 40 m, nor hunts.
// They greet in Spanish with English, and say goodbye when they turn back.
```

- [ ] **Step 2–4:** red, implement, green.
- [ ] **Step 5: Snapshots** `lost-dog-crying`, `musicians`; culture.md gets the musicians' source line; **commit** `ci "The lost dog that cries, and the musicians who walk with Juan"`.

### Task 5: The rescue

**Files:**
- Modify: `Game.cs` (`Defend`), `GameEvent.cs` (`Rescued`), `Villages/VillageStop.cs` (dance text), `ScoreKeeper.cs` (no points), `Game/NightScreen.cs`, `Hud/FightView.cs` (the musicians at the edge)
- Test: `tests/ElSilbon.Core.Tests/FightTests.cs`

**Interfaces:**
- Consumes: `VillagePast.HasDanced` (any village this night), `Belongings.LoseWeapons()`, `Game.Musicians` from Task 4 (the rescuers walk off from where Juan is).
- Produces: event `Rescued`; caption `"MUSICIANS COMING HOME FROM A JOROPO FIND YOU. HE FLEES FROM THEIR MUSIC."`; the dance button's line `"Dancers have friends among the musicians"`.

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void T_FIG_17_TheMusiciansRescueADancer()
// Danced in the first village, then lost a fight on the road: not captured; Rescued told; whip, garrocha and chili gone; points kept;
// he is DrivenOff for GoneSeconds, and DrivenOffPoints are not given. The second lost fight that night: captured.

[Fact] public void T_FIG_17_OnlyOnce()  // and never without a dance, and never at home (Task 6)
```

- [ ] **Step 2–4:** red, implement, green. **Step 5: commit** `ci "The musicians rescue a dancer, once"`.

### Task 6: The ending at Juan's door

**Files:**
- Create: `Silbon/AtTheDoor.cs`, `Home/HomeCount.cs`
- Modify: `Game.cs` (home is no longer a safe village; gate, count, fight, door), `World/World.cs` (`HomeDoor`, `HomeGate = 60`), `Dogs/DogPack.cs` (Juan's two dogs, `IsHomeDog`), `ScoreKeeper.cs` (`ReachHome(double minutesLeft, bool countFinished)`), `GameBalance.cs` (home numbers), `GameEvent.cs`, `Shown.cs`, `Game/Hud/HomeCountView.cs` (new: large numbers and the row of bones, as `BonesView`), `Game/Views/SilbonView.cs`, `Game/Screens/Menus.cs` (`EndScreen`: the mother in the doorway), `Painting/HomePainter.cs` (new: the doorway with his mother), `Painting/Studio.cs`, `docs/culture.md`
- Test: `tests/ElSilbon.Core.Tests/HomeTests.cs`

**Interfaces:**
- Produces: `SilbonStateKind.AtTheDoor`; `Game.HomeCount` (`double? SecondsLeft`, `int Counted`, `bool IsFinished`); events `HeRushesToTheDoor`, `CountStarted`, `CountFinished`; home dogs with names `("NEGRO", "Blackie")`, `("CANELA", "Cinnamon")` **[Claude]**, who attack by themselves at the door and never tire or run.
- Numbers (`GameBalance`): `HomeNear = 250`, `HomeGate = 60`, `HomeCountSeconds` Easy 50, Normal 40, Hard 35 (`For(Difficulty)`), `HomeCourage = 150`, `HomeStruggleGrip` and `HomeStruggleCourage` tuned so the home test passes; `HomePoints = 3000` halved when the count finished.

- [ ] **Step 1: Write the failing tests**

```csharp
[Fact] public void T_HOM_1_HeIsAtTheDoor()
// Within 250 m of home, wherever he was and unless he holds Juan, he rushes to the door (told on screen) and sits; at 60 m the count starts.

[Theory] [InlineData(Difficulty.Easy, 50)] [InlineData(Difficulty.Normal, 40)] [InlineData(Difficulty.Hard, 35)]
public void T_HOM_2_TheCount(Difficulty d, int seconds)
// The count lasts that long, shown each second; it stops while paused.

[Theory] [InlineData(Difficulty.Easy)] [InlineData(Difficulty.Normal)] [InlineData(Difficulty.Hard)]
public void T_HOM_5_BareHandsAlwaysWin(Difficulty d)
// 200 fights at the door with no weapon and no dogs of the road, by Person(0.9, 0): every one is won, also at drunkenness 0, 50 and 100,
// also after he has been driven off five times that night. Hammering keys and pressing nothing lose every time.

[Fact] public void T_HOM_3_FullOrHalf()
// Driven off before the count ends: 3,000 + minutes; after: 1,500 + minutes. The door opens, and the night ends Home.

[Fact] public void T_HOM_6_TheEndingBeginsWhateverHeWasDoing()
// Arriving while he hunts, was just driven off, or was just rescued: he still sits at the door when Juan reaches the gate.

[Fact] public void T_HOM_7_DawnAtTheDoor()
// Dawn during the count or the fight ends the night as Dawn, never as Home.
```

- [ ] **Step 2–4:** red, implement, green. A chili bush (`FindKind.Chili`, 2) grows by the fence, 20 m from the door. Home's lamps no longer keep him away; home dogs join at the gate and leave none of the road's friends behind.
- [ ] **Step 5: Snapshots** `home-count`, `home-fight`, `end-home` (with the mother). culture.md gets the mother and the dogs; **commit** `ci "The ending at Juan's door: the count, his dogs, and his mother"`.

### Task 7: Words, pages and samples

**Files:** `Screens/Menus.cs` (how-to pages), `README.md`, `docs/requirements.md` (ENC, HOM, FIG-11, JRN-8 removed), `docs/test-cases.md`, `docs/decisions.md` (D58 onward), `Samples.cs`, `SmokeTest.cs`.

- [ ] **Step 1:** the smoke test walks a whole night through every encounter and the ending at the door, by keys; checks every new screen for words that are too small or covered.
- [ ] **Step 2:** `smoke` in the background. Expected: `SMOKE OK`.
- [ ] **Step 3: Commit** `ci "Stage 4a words, pages and checks"`.

### Task 8: Tuning, review and final checks

- [ ] **Step 1:** `T_JRN_12b_WholeNights` stays as in D53: careful players get home; two cups or more don't. Each encounter is met at least 200 times by computer players, and none takes a careful player without a warning on screen first.
- [ ] **Step 2:** a fresh reviewer reads the whole branch (`git diff main..HEAD`), with this plan's Review Focus. Fix every important finding test-first.
- [ ] **Step 3:** `full` (all pass), `smoke` (OK), speed on both screens, snapshots at 1920×1080, 1280×720 and 1200×1600.
- [ ] **Step 4:** decisions, requirements, test cases, README and memory; **commit**. Stop: the owner plays it.
