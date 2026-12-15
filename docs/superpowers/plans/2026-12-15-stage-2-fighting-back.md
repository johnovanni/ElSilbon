# El Silbón Stage 2, Fighting Back: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** When El Silbón takes hold, Juan can fight him off with a whip, a cat-o'-nine-tails, chili and dogs, and losing is told in a silhouette scene.

**Architecture:** As in stage 1. All rules go in `ElSilbon.Core`: `Fight` (grip and swinging sack), `Defense` (one class each), `Belongings`, `Dog`,
`DogPack`, `Find`. `ElSilbon.Game` only shows them: `FightView`, `DogsView`, `FindsView`, `BonesScene`.

**Tech Stack:** C#, .NET 10, Godot 4.7.2, xUnit.

**Spec:** `docs/superpowers/specs/2026-12-14-el-silbon-design.md` sections 6 and 12, stage 2 rows of `docs/requirements.md` and `docs/test-cases.md`.

## Global Constraints

Those of the stage 1 plan, and: no gore; no dog is ever hurt; every sound has words or a picture; new sounds are soft (the owner found stage 1 too loud);
no map, road or plant may change for a map word that was already used.

## Decisions the spec leaves open

| Question | Choice |
|---|---|
| No shops before stage 3 | Juan starts with a whip and 3 arepas from a friend. A village gives 2 more, once. Coins wait for the shops |
| Keys | Space (or a click) uses what is in hand, or struggles with bare hands. 1 and 2 choose. 3 throws chili at once |
| The sack | Swings once in 1.6 s. The ring is at the right end, where it is slowest, so it is inside for half a second. The ring then says NOW |
| "Nothing is attacking him" (FIG-3) | Nothing has hit him for 2.5 s |
| Before he takes hold | Whip and chili work in any direction, without timing. Too far away costs nothing and says so |
| Where things are | One lost dog before the first fork and one in each middle village; more dogs and chili on the trails. The cat-o'-nine-tails is beside a trail in about half the short maps |
| Tureco | In about one map in seven, in place of another dog |

## Review Focus

1. **A press between two steps of the game, or held down:** it counts exactly once (Task 1).
2. **He is driven off near a village, or while an encounter wants him:** he still stays away for 2 minutes (Task 2).
3. **A dog sent just before he leaves, or before the player reaches a village:** it comes back and is never lost (Task 3).
4. **Pausing, switching windows or opening the map in a fight:** nothing is lost and no key stays down (Task 5).
5. **Three dogs, all items and a notice at once on 1280×720:** nothing covers the bars, the ring or the captions (Task 5).

---

### Task 1: The fight

**Files:** Create `Fighting/Fight.cs`, `Fighting/Defense.cs`, `Fighting/Belongings.cs`, `Fighting/Defending.cs`. Modify `PlayerInput.cs`, `Player.cs`, `GameBalance.cs`,
`GameEvent.cs`, `Game.cs`, `Captions.cs`. Test `FightTests.cs`.

**Interfaces:** `[Flags] PlayerActions { Strike, Whip, CatONineTails, Chili, SendDogs, Use }` in `PlayerInput.Pressed`. `Game.Fight` (null when not held) with `Grip`, `SackSwing`
(-1 to 1), `IsInRing`. `Game.Belongings` with `HasWhip`, `CatStrikes`, `Chili`, `Arepas`, `InHand`. Events `Grabbed`, `Struck`, `Refused`.

- [ ] Tests T_FIG_1 to T_FIG_6 fail, then pass. A press given in a frame too short for a step counts once. - [ ] Commit

### Task 2: His courage and flight

**Files:** Modify `Silbon.cs`; create `Silbon/Holding.cs`, `Silbon/DrivenOff.cs`; modify both encounters' starting rule.

**Interfaces:** `Silbon.Courage`, `Silbon.Frighten(double)`, `SilbonStateKind.Holding`, `.DrivenOff`. Event `DrivenOff`.

- [ ] T_FIG_7 (win rates) and T_FIG_8 (500 m, silent for 2 minutes, also beside a village and before an encounter) fail, then pass. - [ ] Commit

### Task 3: Dogs

**Files:** Create `Dogs/Dog.cs`, `Dogs/DogPack.cs`. Test `DogTests.cs`.

**Interfaces:** `Game.Dogs` with `All`, `Friends`, `IsGrowling`. `Dog`: `Name`, `Meaning`, `State` (Lost, Following, Attacking, RunningOff, Away), `IsTired`, `IsTureco`, `IsBiting`, `Position`, `Heading`.
Event `DogDid(Dog, DogDeed)`.

- [ ] T_DOG_1 to T_DOG_7 fail, then pass. - [ ] Commit

### Task 4: Things to find

**Files:** Create `World/Find.cs`, `World/FindGenerator.cs`. Test `FindTests.cs`. `Game.Finds`, `Game.Prompt` (what E does now).

- [ ] T_ENC_3 (200 maps) and picking up, feeding, refusing fail, then pass; old maps are unchanged. - [ ] Commit

### Task 5: On the screen

**Files:** Create `Painting/DogPainter.cs`, `Painting/FightPainter.cs`, `Views/FiguresView.cs`, `Hud/FightView.cs`, `Hud/BelongingsView.cs`, `BonesScene.cs`. Modify `PlayerKeys`, `HudView`, `NightScreen`, `Samples`,
`SoundPlayer`, `SmokeTest`, how-to-play page, `SynthSounds`.

- [ ] Smoke checks for every new key, the whole fight, pausing in a fight, word sizes and overlaps fail, then pass.
- [ ] Pictures: `fight`, `fight-ring`, `fight-dogs`, `dogs`, `lost-dog`, `chili`, `bones-*`, at 1920×1080 and 1280×720. - [ ] Commit

### Task 6: Balance, review, documents

- [ ] T_TEC_3 with a computer player who fights. Rates go in `decisions.md`. - [ ] A fresh reviewer reads the whole branch; what matters is fixed, each with a test that failed first.
- [ ] Full suite, smoke, speed test. README, requirements, test cases, decisions. - [ ] Commit
