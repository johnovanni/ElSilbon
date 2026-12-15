# El Silbón Stage 1, The Night Road: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A playable moonlit walk home, 10–15 minutes long, in which El Silbón hunts the player and can be heard and seen coming.

**Architecture:** `ElSilbon.Core` holds every rule in plain C# and steps at 1/60 s. `ElSilbon.Game` is a Godot project that reads
keys, steps Core, and draws and plays what Core reports. Nothing in Game decides a rule.

**Tech Stack:** C#, .NET 10, Godot 4.7.2 .NET edition, xUnit 2.9.3.

**Spec:** `docs/superpowers/specs/2026-12-14-el-silbon-design.md`, with `docs/requirements.md` (stage 1 rows) and
`docs/test-cases.md` (Stage 1 table). Read all three.

## Global Constraints

- `ElSilbon.Core` and its tests never reference Godot. Every rule number is in `GameBalance`.
- All chance goes through `SeededRandom`. No `System.Random`, no clock time in Core.
- Text is at least 24 px at 1920×1080, contrast at least 4.5:1. US spelling. Spanish words have English beside them.
- Everything that matters is on screen. No rule, hint or warning is given by sound alone.
- Nothing flashes more than three times a second.
- All artwork and sounds are made by our own code. No Yare masks, no Ye'kuana designs.
- Pictures are made only by the game saving its own view. No screen capture scripts. Keep launches of Godot few.
- Downloads need the owner's yes. Nothing goes to GitHub.
- **Commit steps run only if the owner has allowed local commits.** Otherwise skip them and say so.
- Automated tests carry their number from `test-cases.md` in their name: `T_WHI_1_LevelsAndLoudness`.
- Judgement calls are added to `docs/decisions.md`.

## Review Focus

1. **Switching windows with a key held:** the game pauses and Juan doesn't walk on by himself (T-CTL-2, Task 12).
2. **A freeze, or the PC sleeping:** time doesn't jump and he doesn't cross the map in one step (T-TEC-4, Task 9).
3. **Walking away from the road for minutes:** the world closes off gently, with no crash or empty ground (T-JRN-11, Task 5).
4. **Odd text typed as a seed:** every text starts a game (T-CTL-4, Task 2).
5. **Unusual window sizes:** nothing is cut off at 1280×720, ultrawide or tall (T-CTL-3, Task 12).

## File Structure

```
ElSilbon.slnx, Directory.Build.props, .gitignore, README.md, Play El Silbon.cmd
src/ElSilbon.Core/
  Vec2.cs  SeededRandom.cs  Difficulty.cs  GameBalance.cs  GameClock.cs
  World/   RoadPath.cs  Stretch.cs  Place.cs  World.cs  WorldGenerator.cs  Plant.cs  JungleGenerator.cs
  Player.cs  PlayerInput.cs  WhistleModel.cs  Captions.cs
  Silbon/  Silbon.cs  SilbonSenses.cs  SilbonState.cs (base)  Wandering.cs  Stalking.cs  Hunting.cs  Searching.cs  Withdrawing.cs  Standing.cs
  Encounters/  Encounter.cs  StandingInRoad.cs  LongStraight.cs
  Game.cs  GameEvent.cs
src/ElSilbon.Game/
  project.godot  ElSilbon.Game.csproj  Main.tscn  Main.cs  CommandLine.cs  Snapshots.cs  SpeedTest.cs
  Painting/  PlantPainter.cs  SkyPainter.cs  SilbonPainter.cs        -> art/*.png
  Views/     JungleView.cs  SkyView.cs  SilbonView.cs  MistView.cs
  Hud/       HudView.cs  CaptionView.cs  WhistleNotesView.cs  DangerBandView.cs  MapView.cs  Theme.cs
  Screens/   TitleScreen.cs  HowToPlayScreen.cs  DifficultyScreen.cs  PauseScreen.cs  EndScreen.cs
  Sound/     SoundPlayer.cs    -> sounds/*.wav
  PlayerKeys.cs
tests/ElSilbon.Core.Tests/    one file per Core class, plus ComputerPlayers.cs
tools/ElSilbon.SynthSounds/   Program.cs (writes the WAV files)
tools/godot/                  Godot itself (git-ignored)
```

---

### Task 1: Godot runs our C# on this PC

Proves the one pairing nobody has confirmed: Godot 4.7.2 with .NET 10.

**Files:** Create the root files, the three projects, `Main.tscn`, `Main.cs`, `CommandLine.cs`.

**Interfaces:**
- Produces: `CommandLine.Parse(string[] args)` → `CommandLine` with `string? SnapshotScene, string? SnapshotFile, double? SpeedTestSeconds,
  int Screen, bool Smoke, bool Paint`. Our own options come after Godot's `--`.

- [ ] **Step 1:** With the owner's yes, download `Godot_v4.7.2-stable_mono_win64.zip` (116,582,061 bytes) and `SHA512-SUMS.txt` from
  `https://github.com/godotengine/godot/releases/download/4.7.2-stable/` into a new empty scratch folder. Compare the SHA-512. Stop if
  it differs. Unzip into `tools/godot/` and add an empty file `_sc_` there, which keeps Godot's own settings in that folder.
- [ ] **Step 2:** Create `ElSilbon.Core` (`net10.0`), `ElSilbon.Core.Tests` (`net10.0`; Microsoft.NET.Test.Sdk 17.14.1, xunit 2.9.3,
  xunit.runner.visualstudio 3.1.4, coverlet.collector 6.0.4) and `ElSilbon.Game` (`Sdk="Godot.NET.Sdk/4.7.2"`, `net10.0`, references Core).
  `Directory.Build.props`: Nullable, ImplicitUsings, Version 0.1.0, TreatWarningsAsErrors. `.gitignore`: `bin/ obj/ .vs/ *.user .godot/
  tools/godot/ snapshots/ private/`.
- [ ] **Step 3:** Write `T_GEN_3_CoreHasNoGodot`: `Assert.DoesNotContain(typeof(Vec2).Assembly.GetReferencedAssemblies(), a => a.Name!.Contains("Godot"))`.
  It needs `Vec2`; create it here as `public readonly record struct Vec2(double X, double Y)`.
- [ ] **Step 4:** `Main.cs` with `--smoke` prints `SMOKE OK <Environment.Version> <Vec2 value from Core>` and quits with code 0.
- [ ] **Step 5:** Run `dotnet test` (expect 1 passed), `dotnet build src/ElSilbon.Game`, then
  `tools/godot/<exe name ending _console.exe> --headless --path src/ElSilbon.Game -- --smoke`.
  Expected: `SMOKE OK 10.` and code 0. **If it can't load .NET 10:** ask the owner to allow the newest 4.8 release instead, and log it.
- [ ] **Step 6:** Commit "Set up projects; Godot runs our C#".

### Task 2: Numbers, chance, places and time

**Files:** `Vec2.cs`, `SeededRandom.cs`, `Difficulty.cs`, `GameBalance.cs`, `GameClock.cs` and their tests.

**Interfaces:**
- Produces: `Vec2` with `Length`, `DistanceTo(Vec2)`, `Normalized()`, `+ - *`, `static FromHeading(double radians)`, `HeadingTo(Vec2)`. X is east,
  Y is north. **Heading 0 is north and grows clockwise**, in radians, everywhere in Core.
- `SeededRandom(ulong seed)`: `NextDouble()`, `Range(double, double)`, `Pick<T>(IReadOnlyList<T>)`, `Fork(string name)`;
  `static ulong SeedFrom(string text)`. Use SplitMix64, and FNV-1a over the trimmed UTF-8 text, so a seed means the same on any .NET version.
- `enum Difficulty { Easy, Normal, Hard }`; `GameBalance.For(Difficulty)`.
- `GameClock(GameBalance b, int startMinute)`: `Advance(double seconds)`, `double Minutes` (since 7:00 PM), `bool IsDawn`, `string Text`.

`GameBalance` values:

| Name | Value |
|---|---|
| WalkSpeed, WalkJungle, RunSpeed, RunJungle | 4, 2.5, 7, 5.5 |
| RunSeconds, RecoverSeconds | 15, 15 |
| HuntDistance, JungleHuntFactor, HiddenHuntDistance, GiveUpExtra | 120, 0.5, 25, 80 |
| StalkSpeed, WanderDistance, JungleSpeedFactor | 3.5, 400, 0.8 |
| HuntStart, HuntGain, HuntMost | Easy 4.5, 0.05, 7.5; Normal 5, 0.1, 8; Hard 5.5, 0.15, 8.5 |
| GrabDistance, VillageLimit | 3, 60 |
| SearchSeconds, WithdrawDistance, NoHuntSeconds, VillageGraceSeconds | 10, 200, 30, 60 |
| AppearAfterSeconds, AppearNearest, AppearFarthest | 20, 300, 400 |
| StartDistanceRoad, StartDistanceTrail | 450, 300 |
| ViewRoad, ViewTrail | 250, 120 |
| LoudFrom, MediumFrom, FaintFrom, SilentFrom | 400, 250, 120, 40 |
| NightMinutes | 630 |
| NightRealMinutes | Easy 45, Normal 35, Hard 30 |
| StandStillSecondsToHide | 1 |
| RoadHalfWidth, TrailHalfWidth, WorldHalfWidth | 4, 1.5, 300 |

- [ ] **Step 1: Write the failing tests**
  - `Heading`: `Vec2.FromHeading(Math.PI/2)` is (1, 0) within 1e-9; `new Vec2(0,0).HeadingTo(new Vec2(0,-1))` is π.
  - `Random_IsFixedForever`: the first three `NextDouble()` of seed 1 equal three literals recorded from the first run, so a later change is noticed.
  - `T_CTL_4_AnySeedText`: theory over `"0"`, `"-5"`, `"jungle"`, 60 digits, `"ñ"`: same text gives the same seed, no exception; `" jungle "`
    equals `"jungle"`.
  - `T_JRN_6_NightLength`: theory (Easy 45, Normal 35, Hard 30): start 0, advance that many minutes in 1/60 s steps: `Text == "5:30 AM"`, `IsDawn`.
  - `ClockText`: minute 0 → `"7:00 PM"`, 300 → `"12:00 AM"`, 360 → `"1:00 AM"`.
- [ ] **Step 2:** Run `dotnet test`. Expected: fails to compile.
- [ ] **Step 3:** Implement the five files.
- [ ] **Step 4:** Run `dotnet test`. Expected: all pass.
- [ ] **Step 5:** Commit "Add seeded chance, balance numbers and the night clock".

### Task 3: Paint the jungle and measure the speed

**This is the gate.** If it fails after every fallback, stop and ask the owner before doing Task 4.

**Files:** `Painting/*`, `Views/JungleView.cs`, `SkyView.cs`, `MistView.cs`, `SpeedTest.cs`, `art/*.png`.

**Interfaces:**
- Produces: `--paint` writes the PNG files: 5 palettes × 3 bushes, 5 palettes × 2 palms, 4 flowers, sky, moon, El Silbón.
- `JungleView.Show(IEnumerable<PlantCard> cards)` with `record struct PlantCard(Vec2 Position, int Picture, float Height, bool Mirrored)`.
- `static Vector3 ToGodot(Vec2 p, double height)` = `(X, height, -Y)`. A heading h is a Godot Y rotation of `-h`.

- [ ] **Step 1:** Port `leaf`, `bush`, `palm`, `silbon`, the sky strokes and the moon from `docs/mockups/moonlit-look.html` to `_Draw()` code, rendered in
  a transparent `SubViewport` (bushes 512×384, palms 512×768, sky 4096×1024 that joins at its ends) and saved with `SavePng`.
- [ ] **Step 2:** Build the scene. One `MultiMeshInstance3D` per picture, with upright cards that turn to face the player about the vertical axis
  only; alpha scissor, not blending, so overlapping leaves sort properly; depth fog in night blue, ending at the view distance; glow on; 40 soft
  mist cards; 150 fireflies; renderer `mobile`.
- [ ] **Step 3:** `--speedtest <seconds> --screen <n> --blur <0|1|2>` fills a 1 km road with 6,000 cards, about 2,500 of them in view, moves along it at
  7 m/s with slow turns, full screen at 1920×1080. It writes the average, the slowest 1%, the card count, renderer and graphics chip to
  `snapshots/speed-<screen>-<blur>.txt`. Blur 1 is far blur; blur 2 is double vision with the whole scene softened.
- [ ] **Step 4:** Make one picture and look at it beside the approved sample. Fix the mood before measuring.
- [ ] **Step 5 (T-TEC-1):** Run 60 seconds on the directly connected screen and on one USB screen, blur 0 and blur 2. Expected: average at least 60 or
  the screen's own limit, slowest 1% at least 30. If not, apply the design's fallbacks in order, measuring after each: fewer far cards
  and thinner mist; 3D scale 0.75; renderer `gl_compatibility` with our own blur.
- [ ] **Step 6:** Write the numbers and the settings chosen in `docs/decisions.md`. Show the owner the picture and the numbers.
- [ ] **Step 7:** Commit "Paint the jungle and prove the drawing speed".

### Task 4: The road, the trail and the map of the world

**Files:** `World/RoadPath.cs`, `Stretch.cs`, `Place.cs`, `World.cs`, `WorldGenerator.cs`, tests.

**Interfaces:**
- Consumes: `Vec2`, `SeededRandom`, `GameBalance`.
- Produces: `RoadPath(IReadOnlyList<Vec2> points)`: `double Length`, `Vec2 PointAt(double s)`, `double HeadingAt(double s)`, `(double Distance, double S) Nearest(Vec2 p)`.
- `enum EncounterKind { StandingInRoad, LongStraight }`; `record Stretch(int Index, RoadPath Main, RoadPath Trail, EncounterKind Encounter, (double From, double To)? Straight)`.
- `record Place(string Name, Vec2 Position, bool IsHome)`; a place's lamps reach 30 m.
- `enum Terrain { Road, Trail, Jungle, Village, ThickJungle }`.
- `World`: `ulong Seed`, `IReadOnlyList<Stretch> Stretches`, `IReadOnlyList<Place> Places`, `Terrain TerrainAt(Vec2)`, `Place? VillageAt(Vec2)`,
  `double DistanceHome(Vec2)`, `double DirectionHome(Vec2)`. `static World WorldGenerator.Create(ulong seed, int stretches)`.

Rules the tests don't show: main roads are smooth curves with no bend tighter than 40 m. The trail leaves the road after 100–200 m and
returns 100–200 m before the next village, staying at least 40 m from the road between. It is shorter because the main road swings wide. `Trail`
includes the shared ends, so both lengths are village to village. `ThickJungle` is anything more than 300 m from every road. The arrow home points
60 m ahead along the main road, or at the nearest point of road or trail when the player is off both. With two stretches, the first is
`LongStraight` or `StandingInRoad` by chance and the second is the other.

- [ ] **Step 1: Write the failing tests**
  - `T_JRN_1_Lengths`: seeds 1–200, 2 stretches: each `Main.Length` in 1300–1500, `Trail.Length` in 900–1100, both start and end within 1 m of the same places.
  - `T_GEN_2_SeedsMakeMaps`: `Create(1,2)` twice gives equal points; `Create(2,2)` doesn't.
  - `T_JRN_9_DirectionHome`: on the main road facing `HeadingAt(s)`, the relative direction is within 30° of ahead; facing 90° clockwise of that, it is
    within 30° of left. `DistanceHome` at the start equals the sum of the main roads within 5 m, and never rises while moving along them.
  - `StraightIsStraight`: on every `LongStraight`, headings inside `Straight` differ by less than 2°, and it is 200 m long.
  - `RoadsDoNotCross`: for 200 seeds no two roads come within 20 m, except at shared ends and places.
- [ ] **Step 2:** Run; expected to fail to compile. **Step 3:** Implement. **Step 4:** Run; all pass.
- [ ] **Step 5:** Commit "Generate roads, trails and villages from a seed".

### Task 5: Plants and walking among them

**Files:** `World/Plant.cs`, `World/JungleGenerator.cs`, `Player.cs`, `PlayerInput.cs`, tests.

**Interfaces:**
- Produces: `enum PlantKind { Bush, Palm, Flower }`; `record struct Plant(Vec2 Position, PlantKind Kind, double Size, int Variant, double Radius)`. Palms
  block within `Radius`; bushes hide within 2.5 m.
- `JungleGenerator(World)`: `IReadOnlyList<Plant> PlantsIn(int cellX, int cellY)` for 20 m cells, `IEnumerable<Plant> Near(Vec2 p, double distance)`,
  `bool IsAmongBushes(Vec2)`.
- `record struct PlayerInput(double Forward, double Turn, double MouseTurn, bool Run)`: Forward and Turn are −1 to 1; MouseTurn is radians.
- `Player(Vec2 position, double heading)`: `Position`, `Heading`, `double Breath` (0 to 1), `bool IsRunning`, `bool IsHidden`,
  `void Step(PlayerInput input, World world, JungleGenerator jungle, GameBalance b, double dt)`.

Rules: turning by key is 1.6 radians per second. Walking backward is half speed. Breath empties in 15 s of running and fills in 15 s; once
empty, running needs it full again. Road help turns the player toward the road at up to 0.35 radians per second, only while moving forward on a road or
trail, with no turn key or mouse movement for 0.3 s, and only within 45° of the road's direction. Trunks and thick jungle let the player slide along them.

- [ ] **Step 1: Write the failing tests**
  - `T_MOV_1_Speeds`: one second gives 4, 2.5, 7 and 5.5 m within 0.01.
  - `T_MOV_2_Breath`: Run held 20 s: running ends at 15 s ± 0.1; after 15 s of walking it starts again; after 10 s it doesn't.
  - `T_MOV_3_RoadHelp`: 50 seeds, Forward only for 75 s: always on `Road`; with Turn = 1 the player leaves it.
  - `T_JRN_4_Jungle`: walking off the road reaches `Jungle`; aimed at a palm's center for 5 s, the player is never inside its radius and ends past it or beside it, not stopped.
  - `T_JRN_5_Bushes`: 50 seeds: each 20 m of road has a bush within 12 m on each side, except inside `Straight`, where there is none within 25 m.
  - `T_JRN_11_EdgeOfTheWorld`: 36 directions, 10 minutes each: never in `ThickJungle`, no exception, and turning round moves the player back.
  - `Hidden`: still for 1 s within 2.5 m of a bush → `IsHidden`; any movement ends it at once; never on a road or trail.
  - `NothingOnTheRoad`: no plant closer to a road than its half width plus 0.5 m.
- [ ] **Step 2:** Run; fails. **Step 3:** Implement. **Step 4:** Run; all pass.
- [ ] **Step 5:** Commit "Grow the jungle and let Juan walk in it".

### Task 6: The whistle and its words

**Files:** `WhistleModel.cs`, `Captions.cs`, tests.

**Interfaces:**
- Produces: `enum WhistleLevel { None, Loud, Medium, Faint, Silent }`, `enum Direction { Ahead, Right, Behind, Left }`.
- `record struct WhistleReading(WhistleLevel Level, Direction Direction, double Bearing, double Loudness)`; Bearing is relative to the player, −π to π.
- `static WhistleReading WhistleModel.Read(Vec2 silbon, Vec2 player, double heading, GameBalance b)`.
- `static CaptionText Captions.Whistle(WhistleReading now, Direction lastHeard, Difficulty d)` → `record CaptionText(string Main, string Detail)`.

Loudness: 0 over 400 m and under 40 m. Between, `0.12 + 0.88 * (distance − 40) / 360`.

| Level | Main | Detail on Easy |
|---|---|---|
| Loud | `WHISTLE: loud, behind you` | `He is far away.` |
| Medium | `WHISTLE: softer, behind you` | `He is coming closer.` |
| Faint | `WHISTLE: faint, behind you` | `He is NEAR.` |
| Silent | `THE WHISTLE HAS STOPPED. RUN OR HIDE!` | `Last heard: behind you.` (on every difficulty) |

The direction words are `straight ahead`, `to your right`, `behind you`, `to your left`; each covers a quarter turn. Going away again, Medium says `WHISTLE: medium, …` and its
detail is `He is moving off.`, so `Captions.Whistle` also takes `bool movingAway`.

- [ ] **Step 1: Write the failing tests**
  - `T_WHI_1_LevelsAndLoudness`: distances 401, 400, 251, 250, 121, 120, 40, 39 → None, Loud, Loud, Medium, Medium, Faint, Faint, Silent; from 400 down to 40 loudness never rises.
  - `T_WHI_2_Directions`: 4 places × 8 headings give the right `Direction`.
  - `T_WHI_3_Silence`: from 50 m to 39 m behind: the exact Silent row above.
  - `T_WHI_4_OnlyEasyExplains`: Normal and Hard have an empty Detail for Loud, Medium and Faint.
- [ ] **Step 2:** Run; fails. **Step 3:** Implement. **Step 4:** Run; all pass.
- [ ] **Step 5:** Commit "Add the backwards whistle and its captions".

### Task 7: El Silbón

**Files:** everything in `Silbon/`, tests.

**Interfaces:**
- Consumes: `World`, `GameBalance`, `SeededRandom`.
- Produces: `record struct SilbonSenses(Vec2 Player, double PlayerHeading, bool InJungle, bool Hidden, bool InVillage, double SecondsSinceVillage, double ViewDistance)`.
- `enum SilbonStateKind { Wandering, Stalking, Hunting, Searching, Withdrawing, Standing }`.
- `Silbon(Vec2 position, World world, GameBalance b, SeededRandom random)`: `Position`, `State`, `double Speed`, `bool HasCaught`, `void Step(SilbonSenses s, double dt)`,
  `void PlaceAt(Vec2 p)`, `void StandStill(double seconds)`.
- Each state is a class with `SilbonState Step(Silbon him, SilbonSenses s, double dt)` that returns the next state.

Rules the tests don't show:
- Hunting distance = 120, × 0.5 if `InJungle`, or 25 if `Hidden`. A hunt ends past that distance + 80, or at once when `Hidden` and he is over 25 m away.
- Searching: he stands still and turns. If the player stops hiding within the hunting distance, the hunt goes on at the same speed.
- Withdrawing: straight away from the player at 6 m/s to 200 m, then Stalking. No hunt for 30 s from when he started to withdraw.
- He appears ahead after 20 s beyond 400 m: 300–400 m away, along the way home, off the road, beyond `ViewDistance`.
- He never enters the 60 m round a village's lamps (90 m from its center). If the player is inside, he withdraws.
- `PlaceAt` throws if the new place is under 300 m from the player or he is now under 250 m away. Only he and encounters call it.

- [ ] **Step 1: Write the failing tests** `T_SIL_1` to `T_SIL_8`, `T_SIL_10`, each exactly as its row in `test-cases.md`, with those numbers as assertions. Put
  a helper `Scene.Open(double distance)` in the test project: a straight fake road without villages or plants. For `T_SIL_3` the player
  runs 15 s and walks 15 s, starting the moment the hunt starts; assert 60 ≤ seconds ≤ 85.
- [ ] **Step 2:** Run; fails. **Step 3:** Implement. **Step 4:** Run; all pass.
- [ ] **Step 5:** Commit "Bring El Silbón to life".

### Task 8: Two encounters

**Files:** `Encounters/*`, tests.

**Interfaces:**
- Produces: `abstract class Encounter { abstract EncounterKind Kind; abstract bool CanStart(EncounterScene e); abstract void Start(EncounterScene e); abstract bool Step(EncounterScene e, double dt); }`;
  `Step` returns false when it is over. `record EncounterScene(World World, Stretch Stretch, Player Player, Silbon Silbon, double SecondsSinceVillage, bool OnMainRoad)`.

Rules: an encounter can start when the player is past a third of the stretch, at least 60 s have passed since the village, and El Silbón is at least 250 m
away. If that hasn't happened by two thirds of the stretch, it is skipped. `StandingInRoad` puts him on whichever path the player is on, 300–340 m ahead, and is
over when the player is within 120 m, is nearer to the stretch's end than he is, or after 90 s. `LongStraight` starts as the player enters the
straight and puts him 300–400 m behind. A player on the trail gets `StandingInRoad` instead.

- [ ] **Step 1: Write the failing tests** `T_ENC_1`, `T_ENC_2` as in `test-cases.md`, and `T_SIL_8b_NoEncounterInGrace`: none starts before 60 s.
- [ ] **Step 2:** Run; fails. **Step 3:** Implement. **Step 4:** Run; all pass.
- [ ] **Step 5:** Commit "Add the first two encounters".

### Task 9: The whole game, played by computer

**Files:** `Game.cs`, `GameEvent.cs`, `ComputerPlayers.cs`, tests.

**Interfaces:**
- Produces: `record GameOptions(string SeedText, Difficulty Difficulty, int Stretches = 2, int StartMinute = 360, bool SilbonOn = true)`.
- `Game(GameOptions)`: `World`, `Jungle`, `Player`, `Silbon`, `Clock`, `WhistleReading Whistle`, `CaptionText Caption`, `GameStatus Status`, `bool IsHunted`,
  `double ViewDistance`, `IReadOnlyList<Vec2> Route` (a point every 5 s), `void Advance(double realSeconds, PlayerInput input)`, `bool Paused`,
  `IReadOnlyList<GameEvent> TakeEvents()`.
- `enum GameStatus { Playing, Captured, Home, Dawn }`.
- `GameEvent`s: `WhistleNote(int Note, double Loudness, double Bearing)`, `Footstep(Terrain)`, `WhistleChanged(WhistleLevel)`, `HiddenChanged(bool)`,
  `VillageReached(Place)`, `EncounterStarted(EncounterKind)`, `Ended(GameStatus)`. Each has `string? Caption` and `bool HasPictureSign`.

`Advance` adds time up, takes 1/60 s steps, and drops anything over 0.1 s. The whistle repeats every 6 s while Loud, Medium or Faint: seven notes, 0.45 s apart.

- [ ] **Step 1: Write the failing tests**
  - `T_GEN_1_SameKeysSameGame`, `T_GEN_5_ReachesHome`, `T_JRN_3`, `T_JRN_7`, `T_JRN_8`, `T_SIL_11`, `T_SEE_1`: as in `test-cases.md`.
  - `T_TEC_4_NoJumpAfterSleep`: `Advance(7200, walk)` moves the clock by at most 0.1 real seconds and the player by at most 0.4 m.
  - `T_SIL_9_NoWhistleStepSkipped`: 300 games by the two computer players: whenever the level gets nearer, it goes one step at a time.
  - `T_TEC_3_ComputerPlayers`: `Walker` follows the road and never reacts. `Hider` leaves the road and stands in bushes at Faint or Silent until the
    level is Medium or farther for 5 s, and jogs otherwise. 200 games each on Normal: Walker captured in at least 60%, Hider home in at
    least 70%. Print both rates, and the same for Easy and Hard without asserting.
- [ ] **Step 2:** Run; fails. **Step 3:** Implement. **Step 4:** Run; all pass, the whole suite in under 60 s.
- [ ] **Step 5:** If the rates miss, change numbers in `GameBalance` only, update the design and requirements to match, and log it.
- [ ] **Step 6:** Commit "Play whole nights from start to home".

### Task 10: Walk through it in Godot

**Files:** `Main.cs`, `PlayerKeys.cs`, `Views/*`, `Snapshots.cs`, `art/` (signs, lamps, house).

**Interfaces:**
- Consumes: `Game`, `JungleView.Show`, `ToGodot`.
- Produces: `PlayerKeys.Read()` → `PlayerInput`, `PlayerKeys.Forget()`. `Snapshots.Make(string scene, string file, Vector2I size)`.

- [ ] **Step 1:** `Main` calls `Game.Advance(delta, PlayerKeys.Read())` each frame, puts the camera 1.65 m above the ground with a gentle walking sway of 3 cm, and hands
  `JungleView` the cards in view. Only cells the player nears are rebuilt, spread over several frames so there is no hitch.
- [ ] **Step 2:** Draw the ground, road with wheel ruts, trail, fork sign (`MAIN ROAD 1.4 km` / `DARK TRAIL 1.0 km`), village lamps and houses, and the home.
  View distance and fog follow `Game.ViewDistance`, changing over 3 s.
- [ ] **Step 3:** `SilbonView`: 2.8 m tall, plain black, always facing the player, with a slow swing of the sack. Not darkened or colored by fog until 80% of the view distance.
- [ ] **Step 4:** `--snapshot` sets up fixed games for `road`, `trail`, `jungle`, `fork`, `silbon`. Make them and check T-GEN-4, T-JRN-2, T-SIL-12 and T-ART-1 by eye.
- [ ] **Step 5:** Repeat the speed test with the real game. It must still meet T-TEC-1.
- [ ] **Step 6:** Commit "Walk the night road in Godot". Show the owner the pictures.

### Task 11: See the whistle

**Files:** `Hud/*`.

**Interfaces:**
- Consumes: `Game.Whistle`, `Game.Caption`, `WhistleNote` events.
- Produces: `Theme.Text(int size)` (at least 24), `Theme.Panel`, and colors with contrast of at least 4.5:1 on the panel.

- [ ] **Step 1:** `HudView`: top left `HOME 6.2 km`, arrow, `11:40 PM   Dawn 5:30 AM`; top right breath bar with the word `BREATH`, `HIDDEN` when hidden; above the caption
  always `Quiet means close`; along the bottom the keys that work now.
- [ ] **Step 2:** `CaptionView`: Main at 36 px, Detail at 29 px, on a dark panel. The size and brightness of the words are the same at every level.
- [ ] **Step 3:** `WhistleNotesView`: one note for each `WhistleNote`, in step with the sound, rising from his bearing: 64, 44 and 28 px for Loud, Medium, Faint. Behind: at the
  bottom edge. Out of view to a side: at that side's edge.
- [ ] **Step 4:** `DangerBandView`: thin stripes across the top and down both sides. Width 28, 18, 9 px and brightness 100, 60, 30% for Loud, Medium, Faint; 9 px,
  unlit and still at Silent; none over 400 m. Brightest toward his bearing. It drifts at most 10 px a second and changes level over 1 s.
- [ ] **Step 5:** At Silent the scene's color fades to 25% over 1.5 s, and comes back over 3 s. The HUD keeps its color.
- [ ] **Step 6:** Snapshots `whistle-loud`, `-medium`, `-faint`, `-silent`, `-behind`. Check T-WHI-5, T-WHI-6 and T-SEE-4.
- [ ] **Step 7:** Commit "Show everything the whistle says".

### Task 12: Screens, map and pausing

**Files:** `Screens/*`, `Hud/MapView.cs`, `Play El Silbon.cmd`.

- [ ] **Step 1:** Title (Start, How to play, Quit; a box for the seed, empty for a new map), How to play (one page with pictures of the five whistle steps), Difficulty, Pause,
  Map, End. Every choice works by arrow keys and Enter, and by mouse. The game window starts full screen; F11 changes it.
- [ ] **Step 2:** End screens: Captured (a dark silhouette walks off with the sack; `EL SILBÓN HAS YOUR BONES`), Dawn (`He reached your house first.`), Home (`YOU ARE HOME`, the
  hour, the route on the map). Each offers Try the same road, New road, Title.
- [ ] **Step 3 (T-CTL-2):** On losing focus, `Game.Paused = true`, `PlayerKeys.Forget()`, and the pause screen shows. In `--smoke`, press W by a simulated event, send the
  focus-lost notice, resume, step 1 s: the player hasn't moved.
- [ ] **Step 4 (T-CTL-1):** In `--smoke`, send each listed key and a mouse movement and check the effect.
- [ ] **Step 5 (T-TEC-2, T-SEE-2):** `--smoke` opens every screen, and fails if any `Label` or `Button` has a font under 24 px at 1920×1080, contrast under 4.5:1, or a rectangle outside the window.
- [ ] **Step 6 (T-CTL-3, T-JRN-10, T-HOM-1, T-SEE-3):** Snapshots of every screen at 1920×1080, and of `road`, `map` and `title` at 1280×720, 2560×1080 and 1200×1600. Look for cut-off or covered words, the map
  without El Silbón, the hour and route at home, and the working keys on each.
- [ ] **Step 7:** `Play El Silbon.cmd` builds if needed, then starts the game. Commit "Add screens, map and pausing".

### Task 13: Sounds

**Files:** `tools/ElSilbon.SynthSounds/Program.cs`, `Sound/SoundPlayer.cs`, `sounds/*.wav`, tests.

- [ ] **Step 1 (T-WHI-7):** Failing test: in `whistle-1.wav` to `whistle-7.wav`, the pitch found by autocorrelation is within 1% of C5 D5 E5 F5 G5 A5 B5 (523.25, 587.33, 659.25, 698.46, 783.99, 880, 987.77 Hz).
- [ ] **Step 2:** Make them: 0.45 s each, 44.1 kHz mono, a sine with a little breath noise, 5 Hz vibrato of ±0.4%, and a soft start and end. Also four footsteps for road and
  four for leaves.
- [ ] **Step 3:** `SoundPlayer` plays events. Whistle volume is `WhistleNote.Loudness`; direction comes from placing the source 10 m from the player on his bearing with distance
  fading off. At Silent nothing plays.
- [ ] **Step 4 (T-SND-1, T-SND-2):** In `--smoke`, check the volume falls from 300 to 200 to 60 m, and that a WAV in `sounds/custom/` replaces ours while a broken one doesn't.
- [ ] **Step 5:** Commit "Add the whistle and footsteps".

### Task 14: Ready for the owner

- [ ] **Step 1:** Run `dotnet test`, `--smoke`, all snapshots, and the speed test on both kinds of screen. Put each result beside its case in a new column "Stage 1 result" in
  `test-cases.md`, saying plainly what failed or wasn't run. T-SEE-5 and T-ART-1 by reading and looking.
- [ ] **Step 2:** `README.md`: how to start, keys, what is in stage 1, what isn't.
- [ ] **Step 3:** One fresh reviewer reads the whole change against the requirements. Fix what is real.
- [ ] **Step 4:** Commit "Finish stage 1". Give the owner `Play El Silbon.cmd` and questions T-OWN-1 to T-OWN-4. **Stop.** Stage 2 waits for the answer to "Is it spooky?"
