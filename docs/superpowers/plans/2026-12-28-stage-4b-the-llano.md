# Stage 4b, the sounds of the llano and a finished game: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** The five things found while playing stage 4a are fixed, the llano gets its animals, two more encounters and a harp, and the game gets settings, saving, scores and a page about the legend.

**Architecture:** Rules stay in `ElSilbon.Core`: `AnimalChorus` decides who calls, when and from where; the two encounters are `Encounter` subclasses; a save is a plain record (`NightSave`) that `Game` can make and be made from. Files on disk are handled by one class, `Shelf`, also in Core, so it can be tested without Godot. The Godot side only draws, plays and lists.

**Tech Stack:** C# (.NET 10), Godot 4.7.2 .NET, xUnit, System.Text.Json. Helpers in `.superpowers/env.sh`.

**Spec:** `docs/superpowers/specs/2026-12-17-stage-4-design.md`, part 4b (approved 2026-12-17), and the owner's words of 2026-12-26 to 28 about ES-022 to ES-026.

## Global Constraints

- Everything that matters is on screen; nothing depends on sound. No setting can turn off an on-screen warning.
- Spanish has English beside it, except on the road signs (owner, 2026-12-28).
- All numbers of the rules in `GameBalance`; all chance from the seed, each purpose with its own fork.
- Nothing Venezuelan without a source or a plain "guess" in `docs/culture.md`. US spelling. "Bag of bones", never "sack".
- Nothing flashes more than 3 times a second. No dog or horse is hurt. Only El Silbón is truly black.
- 60 frames a second on average and 30 in the slowest 1%.
- The tests never touch the player's own files in `%AppData%\ElSilbon`.
- Commit locally after each task. Nothing goes to GitHub and nothing is merged.

## Review Focus

1. A save file that is cut off, empty, nonsense, from another version, or can't be written because the disk refuses: the game starts and plays on, says so on screen, and never overwrites the damaged file. (Task 6, `T_SAV_3_DamagedFiles`, `T_SAV_3b_ADiskThatRefuses`.)
2. Closing the game right after being captured, to avoid paying for going back: Continue costs the same 1,000 points. (Task 6, `T_SAV_2b_ClosingAfterCapture`.)
3. Arriving by boat, on a mule, drunk, or with dogs that have run off: what comes back is what was there. (Task 6, `T_SAV_1_TheSameNight`.)
4. A full bag beside a bush, a hut or a waiting mule, and a mule under Juan at a bush he can't pick from: E always does something useful. (Task 1, `T_FND_*`.)
5. The largest captions in the smallest window, with three messages, an animal and the whistle at once: nothing is covered or cut. (Task 5, smoke check.)

---

### Task 1: The five fixes

**Files:** Core `Game.cs`, `World/Find.cs`, `World/FindGenerator.cs`, `Home/HomeCount.cs`, `GameEvent.cs`, new `Home/NumberWords.cs`; Game `Hud/HudView.cs`, new `Hud/DoorCountView.cs`, `BonesView.cs`, `Views/PlacesView.cs`, `Views/NightView.cs`, `Views/SceneView.cs`; tests `FindTests.cs`, `EmptyHouseTests.cs`, `HomeTests.cs`.

**Produces:** `NumberWords.Spanish(int)`, `NumberWords.English(int)` for 1 to 60; `BoneCounted(int Number, int Total) : GameEvent`; `Find.Instead` (`(FindKind Kind, int Count)?`), set for chili in a hut.

- [x] Tests first, each seen to fail:
  - `T_FND_1_AFullBagNeverStandsBeforeAMule`: 5 chili, a waiting mule and a bush both in reach: the prompt starts with `E   GET ON THE MULE` and names the full bag; E gets on. The same with a lost dog and no arepa.
  - `T_FND_2_OnAMuleAtABushWithAFullBag`: E gets off, and the prompt still says that there is no room.
  - `T_ENC_5d`: with 5 chili the hut gives arepas or reales, at once, and the hut is empty afterward.
  - `T_HOM_8_EachBoneIsTold`: one `BoneCounted` a second, 1 to the total, also in the fight, none in a pause; words right at 1, 16, 21, 22, 30, 31, 50.
- [x] `DoorCountView` replaces the bar: his hand over his bag, a bone falling in each second, `TREINTA Y UNO: thirty-one` and `9 LEFT`. In the fight a low form of the same.
- [x] Signs: `CASA`, village names, `CAMINO REAL x km`, `TROCHA OSCURA x km`.
- [x] The scene's light falls evenly from 120 m to four fifths at 40 m (`Darkening.Of(distance)`), by the global `moonlight`, so words, bars, map and lamps stay as they are.
- [x] Snapshots `home-count`, `home-fight`, `fork`, `near-*` looked at. Commit.

### Task 2: The animals

**Files:** Core new `Animals/Animal.cs`, `Animals/AnimalChorus.cs`; `GameBalance.cs`, `Game.cs`, `GameEvent.cs`; tool `ElSilbon.SynthSounds`; Game new `Painting/AnimalPainter.cs`, `Hud/CaptionView.cs`, `Sound/SoundPlayer.cs`, `Views/Shown.cs`; test new `AnimalTests.cs`.

**Produces:** `enum AnimalKind { Toad, Potoo, Pauraque, ThickKnee, Howler, Chachalaca }`; `AnimalCalls(AnimalKind Kind, Vec2 From) : GameEvent`; `AnimalsFallSilent : GameEvent` with the caption `THE FROGS HAVE GONE QUIET.`; `Game.Heard` (`AnimalHeard(Kind, Direction, Bearing)?`, for 6 seconds) and `Game.AreAnimalsQuiet`.

- [x] Hours, in minutes after 7:00 PM: toad 0 to 630; potoo 120 to 540; pauraque all night, four times as often before 90 and after 570; thick-knee 60 to 570 and only at open ground (a village's clearing within 150 m, or the long straight); howler from 510; chachalaca from 590.
- [x] A call every 12 to 26 seconds, from 40 to 110 m away, never during his seven notes, never in a village stop.
- [x] Silent when he is within 150 m, and until he is 175 m off. The words come once each time, if an animal has called in the last minute.
- [x] Tests: `T_SND_3_RightHours` (40 whole nights: each kind only in its hours, every kind heard), `T_SND_3b_SilentWhenHeIsNear`, `T_SND_3c_NeverOverHisWhistle`, `T_SND_3d_EachIsCaptioned` (Spanish, English, direction).
- [x] Six sounds, at least 6 dB below his loudest whistle; six pictures; the smaller second line with picture, name and side. Commit.

### Task 3: The wrong whistle and the rainstorm

**Files:** Core `World/Stretch.cs`, `Encounters/EncounterDeck.cs`, `Encounters/Encounter.cs`, new `Encounters/WrongWhistle.cs`, `Encounters/Rainstorm.cs`; Game new `Views/RainView.cs` with `shaders/rain.gdshader`, `Views/NightView.cs`, `Views/SceneView.cs`, sound; test new `StormTests.cs`.

**Produces:** `EncounterKind.WrongWhistle` (middle), `EncounterKind.Rainstorm` (hard), at the end of the enum; `Game.Rain` (0 to 1); `Lightning : GameEvent`, `Thunder : GameEvent`.

- [x] Wrong whistle: he is put 300 to 340 m behind Juan, and an aguaitacamino whistles from ahead to one side, at least 90 degrees from him, every 8 seconds, for 50 seconds or until he is within 150 m.
- [x] Rainstorm, 90 seconds: it comes and goes over 6 seconds, one sees 130 m on the road and 85 m on the trail, no animal calls, and he gains as on the long straight. Lightning every 9 to 18 seconds, thunder 2 to 4 seconds later. For five minutes of the night afterward the toads call twice as often.
- [x] Tests: `T_ENC_13_WrongWhistle`, `T_ENC_13b_Rainstorm` (100 each, road and trail), `T_SEE_9_SoftLightning` (never two within 2 seconds); `T_ENC_11`, `T_ENC_14` for eight cards. Commit.

### Task 4: The harp

**Files:** Core new `Villages/HarpTune.cs` (`IReadOnlyList<(double At, int Pitch)> Melody`, `double Seconds`); tool; Game `Screens/VillageScreen.cs`; test in `WhistleSoundTests.cs`.

- [x] An original tune in three-four time, about 16 seconds, that repeats without a gap. Every note of the melody is seen rising from the harp when it sounds. `T_SND_4_AllSoundsAreThere` also checks that the tune is as long as the list says. Commit.

### Task 5: Settings

**Files:** Core new `Saving/Settings.cs`; Game new `Screens/SettingsScreen.cs`, `Journey.cs`, `Screens/Menus.cs`, sound, views; smoke test.

**Produces:** `sealed record Settings` with `Whistle`, `Animals`, `Steps`, `Water` (0 to 10, 5 is as built, 3 dB a step, 0 is off), `SameInBothEars`, `LowWhistle`, `LessSway`, `LessBlur`, `NoLightning`, `Captions` (`Normal`, `Large`, `Larger`).

- [x] From the title and from the pause; each change is heard or seen at once and kept.
- [x] Smoke: every setting reached by keys and by mouse, each does what it says, and with everything off or reduced each warning is still on screen; largest captions at 1280×720 cover nothing. Commit.

### Task 6: Saving, going back, scores

**Files:** Core new `Saving/NightSave.cs`, `Saving/NightFile.cs`, `Saving/ScoreTable.cs`, `Saving/Shelf.cs`; `Game.cs`, `ScoreKeeper.cs`, `SeededRandom.cs`, `Fighting/*`, `Dogs/*`, `Rides/*`; Game `Journey.cs`, `Screens/Menus.cs`, new `Screens/ScoresScreen.cs`; test new `SavingTests.cs`.

**Produces:**
- `Game.Load(NightSave)`; `NightSaved(NightSave Save) : GameEvent`. A save is always the state in a village. One made on leaving also has `Departure`, the last choice, which is made again on loading.
- `NightFile`: the arrival saves by village, the newest departure, and whether the night is over. `NightFile.Newest`, `NightFile.Ended()`, `NightFile.GoBackTo(int village)`.
- `ScoreKeeper.TimesBack`, `ForGoingBack`: 1,000 each, never more than there is.
- `ScoreTable.Add(ScoreLine)`: ten best for each difficulty; one line for each night, the best.
- `Shelf(string? folder)`: `settings.json`, `night.json`, `scores.json`; written to a second file first and then moved; a damaged file is renamed to `*.damaged-N.json`; with no folder everything stays in memory.

- [x] Tests: `T_SAV_1_TheSameNight` (at every village, on foot, by mule, by boat, drunk, with dogs: what the player has and sees is equal, and two games loaded from one save play the same to the end), `T_SAV_2_GoingBack` (2,500 points at arrival become 1,500; the departure is gone), `T_SAV_2b`, `T_SAV_3`, `T_SAV_3b`, `T_PTS_2_TenBest`.
- [x] Title: CONTINUE first, with the village, the hour, and what it costs if the night had ended. End page: go back to a village, each with its hour and cost. The results list how often. Commit.

### Task 7: About the legend and the art

- [x] Pages: the legend (documented, guessed, invented), the sources with their years, the art, and Godot's license from `Engine.GetLicenseText()`. It says plainly that nobody from Venezuela has read the verses yet. `T_ART_2` checks the page's words against `culture.md`'s sources. Commit.

### Task 8: Documents and checks

- [x] `requirements.md`, `test-cases.md`, `decisions.md` (from D76), `culture.md`, `README.md`, `how to play` pages.
- [x] `T_GEN_6_HowLongANightTakes`; then `full` and `smoke3`; `speed` alone on a quiet computer.
- [x] One fresh reviewer for the whole branch; Critical and Important findings fixed test-first; commit. Then stop: the owner plays it.
