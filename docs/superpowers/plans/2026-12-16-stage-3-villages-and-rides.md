# Stage 3: villages and rides

> Built in one session with superpowers:executing-plans, tests first, with one independent review at the end.

**Goal:** the whole road home, with parties that tempt, drink that shows, points at risk, a shop, and three ways to ride.

**Why now (owner, 2026-12-16):** "The fights are good, start stage 3."

**Spec:** [design](../specs/2026-12-14-el-silbon-design.md), sections 5, 6 and 7. **Requirements:** JRN-2, MOV-3, MOV-5 to 12, SIL-5, VIL-1 to 9, DRK-1 to 5, DOG-10, ENC-13, PTS-1, PTS-2, SND-7.

## Rules that hold for all of it

- Nothing depends on sound. Every new sound has words or a picture.
- "Bag of bones", never "sack". US spelling. Spanish always with English beside it.
- No dog or horse is ever hurt.
- All numbers are in `GameBalance`. All chance comes from the seed.
- A new game begins in the first village. A short night that begins on the road (`GameOptions.Short`) stays for the tests and sample pictures.

## What the player meets

| Where | What |
|---|---|
| Start | The first village's screen is open. 40 bolívares, no weapon. A friend says not to go tonight |
| At a village's lamps | "You are safe." Party points become his. **E** opens the village's screen. Nothing opens by itself |
| Village screen | A painted party. Three columns of large choices: PARTY (drink, dance, eat), SHOP (chili, whip, arepa), GO ON (walk, horse, motorcycle, bus). Each says what it costs and gives. Below: what it would be afterward. What can't be had says why. The clock stands still, and each choice takes its minutes |
| Dance | Twelve steps in threes come toward a ring. Press their arrow as each one reaches it. No sound needed |
| Horse | 10 m/s, 6 in jungle. Its ears turn toward him from 250 m. Within 25 m it throws Juan and runs to the next village. One stretch |
| Motorcycle | 18 m/s, not into the jungle, 2 km of fuel. "ENGINE TOO LOUD TO HEAR": no whistle, notes, caption or band. The headlight shows him from 150 m |
| Bus | Drives by itself to the next village, once an hour, not on the last stretch. May stop once for 45 seconds |
| E on a ride | Gets off, anywhere. The horse and motorcycle wait there, and can be ridden again |

## Decided here

| Question | Answer |
|---|---|
| Points of drink and dance | Safe only at a village farther on than any before, or at home. Walking out and back in doesn't count |
| The horse that ran off | Waits in the next village and can be ridden again from there |
| Hiding on a horse | Not possible. The screen says so, and that E gets off |
| Dogs | Run beside the horse. Ride on the bus, and rest there. One fits on the motorcycle; the others wait in the next village. None is ever lost |
| Hunting distance | 120 m, up to twice that with drink, and half as much again for the engine, but never over 270, because he may appear at 300 |
| Moving bus | He can't hunt or take hold. No encounter begins |

## Order of work, each with its tests first and a commit

1. Full map, `GameOptions`, coins, money, `ScoreKeeper`, `Drunkenness` (hunting distance, breath).
2. `VillageStop` with one class for each choice, and `Dance`.
3. `Ride`: `Horse`, `Motorcycle`, `Bus`; the dogs with each.
4. Computer players for whole nights.
5. Pictures: party, horse from nine directions, motorcycle, bus, coins.
6. Screens: village, dance, points and drunkenness while walking, rides, last page, help page.
7. Blur and sway, then speed.
8. Sounds: hooves, engine, coins, stamping.

## Review focus

- Keys held while a screen opens or closes; Alt+Tab in the village and in the dance.
- Money, minutes or drunkenness just at the limit; dawn during a drink, a dance or the wait for the bus.
- Getting off at the worst moment: in jungle, at a village's edge, in a fight, as the bus starts again, out of fuel.
- Going back to an earlier village; going round one; a ride left behind; a horse that runs home on the last stretch.
- Dogs away, left behind or tired when a ride begins or ends.
- Anything on screen that gives him away while the engine runs, or any danger that isn't shown.
- Words that cover each other at 1280×720 and 1200×1600.
