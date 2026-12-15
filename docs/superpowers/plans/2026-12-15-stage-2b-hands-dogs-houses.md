# Stage 2b: his hands, dogs that point, solid houses

> Built in one session with superpowers:executing-plans, with one independent review at the end.

**Goal:** Replace the swinging sack with a fight against his reaching hands, make chili and dogs help instead of win, let the dogs really point, and make the houses solid.

**Why:** The owner's fight on Easy (2026-12-15) was won with two chilies and the dogs, without one strike. Measured with 2,000 fights each, that wins 43%, 81% and 97% with one,
two and three dogs, **the same on every level**. The sack had little to do with him grabbing Juan. The dogs' pictures could only face left or right, and they only pointed while the player stood still.

**Approved by the owner:** 2026-12-15 ("Yes, all three").

**Spec:** `docs/superpowers/specs/2026-12-14-el-silbon-design.md`, changed by this plan.

## Approaches considered for aiming

| Way | For | Against |
|---|---|---|
| **His hands, left or right (chosen)** | It is him who is fought; two large directions; seen, not heard; works with keys or mouse | Needs quick reading of left and right |
| Aim freely with the mouse | Like other games | Small, fast aiming; hard by keyboard |
| Keep the ring, but on his chest | Little work | Still a trick of timing with no meaning |

## Rules

- **One hand at a time** reaches from the left or the right, never more than three times running from the same side. It lights up. How long it takes: `ReachSeconds` (Easy longest, Hard shortest), down to
  three quarters of that as his courage goes to 0.
- **Strike that side in time:** his grip loosens and his courage falls. **Wrong side, or too late:** the hand closes and his grip tightens by `ClosedGrip`.
- **Striking when no hand comes** leaves the arm busy for a moment and costs a little grip, so hammering the keys loses.
- **Keys:** ← or A, → or D, or a click on that side of the screen (the pointer is shown during a fight). Space only says which keys to use.
- **Chili** blinds him for 4 seconds: in a fight his hands are slow, in the open he stands still. It loosens his grip, and costs him little courage.
- **The first dog to bite hangs on to one arm,** and that arm can't reach. All biting dogs wear down his courage slowly.

## Targets, each a test

| What | Target |
|---|---|
| Hammering both keys, any level | Wins under 5% |
| Two chili, three dogs, no strikes | Wins under 10% on every level; three brave dogs alone win sometimes, but rarely |
| Whip only, by the share of hands struck away | Easy turns at about 6 in 10, Normal 7 in 10, Hard 8 in 10 |
| The least time for a hand | Never under 0.7 seconds |

## Tasks

1. Core: `Fighting/Fight.cs` (hands), `Defending`, `Silbon.BlindFor`, `DogPack.HeldArm`, balance, events; tests T-FIG and T-DOG.
2. Screen: `FightView` with separate arms, lit hand, arrows; keys; pointer; help page; samples; smoke checks.
3. Dogs: views from the front, the back and at an angle; they stop and point when they first notice him; a shadow under each.
4. Houses: solid walls, gables and roof in the painted style; Juan can't walk through them if he couldn't before.
5. Full tests, pictures, speed, independent review, documents.

## Review focus

- A key held down when he grabs, or pressed for steering just then, must not count as a strike.
- Both keys in one frame. A press just after a hand closed.
- A dog that takes hold of the arm that is reaching, or lets go in the middle of a reach.
- Pause, Alt+Tab and the pointer: in, during and after a fight.
- A dog ahead of, behind and beside him: does the picture point the right way, also while the player turns?
