# El Silbón: decisions to review

Judgement calls made while planning and building, newest at the bottom. Each says what was decided and why. Nothing here is
final: say which ones you disagree with.

## Before building stage 1 (2026-12-14)

**D1. Stage 1 is a short map.** One village to leave, one to pass through and then home: two stretches, about 2.8 km. It starts at
1:00 AM so that dawn still matters. That makes a 10–15 minute game, long enough to judge whether it is spooky.

**D2. A and D turn; they don't step sideways.** With W or S to move and Shift to run, the whole game can be played with the left
hand. The mouse can turn instead.

**D3. You can see about 250 m on the moonlit road and 120 m on the trail.** Mist hides everything beyond. He is only ever moved at
300 m or more, so he never pops into view.

**D4. When he loses you he stops and looks around.** He doesn't walk to where he last saw you, because that is usually the bush
you are hiding in.

**D5. HIDDEN means hidden.** Once the screen says HIDDEN, he can't find you, unless he was already within 25 m. He searches, gives up and goes back to
about 200 m. *(Changed on 2026-12-15. At first he could still walk up to a hidden player who stayed too long. The final review showed that this killed
careful players who had done exactly what the screen told them.)* What stops you from sitting in a bush all night is the clock: dawn comes.

**D6. "He stands in the road" starts 300–340 m away.** The first idea was 180–240 m, but then the loud whistle would be skipped,
which breaks the fairness rule (SIL-12).

**D7. He can pass between tree trunks that stop you.** He is a spirit, and it keeps him from getting stuck behind a palm.

**D8. Godot is kept inside the project folder,** in `tools\godot`, and git ignores it. Nothing is installed into Windows. Deleting the
folder removes it.

**D9. Stage 1 starts from a file to double-click, `Play El Silbon.cmd`.** Making an ordinary .exe needs a further 1.2 GB download,
so that waits until the game is worth it.

## While building stage 1

**D10. Speed: it passes on your PC (2026-12-14).** Sixty-second runs on a full jungle road with about 4,300 plants in view, with mist and
fireflies. The goal was an average of 60 frames per second, with the slowest 1% at 30 or more.

| Screen | View | Average | Slowest 1% |
|---|---|---|---|
| Directly connected (60 Hz) | Clear | 135 | 66 |
| Directly connected | Double vision | 109 | 53 |
| USB (75 Hz) | Clear | 82 | 38 |
| USB | Double vision | 68 | 34 |

On the USB screens the jungle is drawn at three quarters of full sharpness, which is the design's second fallback. Words stay fully sharp. The
directly connected screen needs no fallback. **Play on the directly connected screen if you can: it is smoother.**

The blur of distant things alone is the slowest effect: 66 average in an earlier 20-second run on the direct screen, and 46 on a USB screen at
1080 lines. It needs another look in stage 3, when drinking is built.

**D11. Godot runs our C# on .NET 11,** the newest on your PC, though our projects ask for .NET 10. It works without errors.

**D12. The villages have invented names:** La Ceiba, El Samán, Las Garzas, El Morrocoy and El Merey. They are ordinary Venezuelan words for trees and
animals, and not meant to be real villages. If you would like real places near Guanarito, tell me.

**D13. On the long straight he comes faster before he hunts.** At his usual stalking pace he would never catch up with a walking player, so nothing would
happen there. For up to 75 seconds he gains on you at 8 m/s.

**D14. Just after a village he keeps his distance.** For the first minute he stays about 130 m away, and backs off if you walk at him. Otherwise he could
stand beside you when the minute ends.

**D15. How hard it is, from games played by computer** (200 on Normal on the road, fewer for the others):

| Player | Easy | Normal | Hard |
|---|---|---|---|
| Walks on and never reacts | always caught | always caught | always caught |
| On the road, hides as soon as the whistle is faint | 100% get home | 100% | 100% |
| The same, but 8 seconds slow to notice | 69% get home | 34% | 15% |
| On the dark trail, hides at once | 90% get home | 89% | 88% |
| Through the jungle beside the road, hides at once | 100% get home | 100% | 47%, the rest meet dawn |

A careful game takes about 9 minutes by the road, 6 by the trail and 13 through the jungle. A real person will be somewhere between these, so your own games
are the real test. *(Measured again on 2026-12-15, after the change in D5.)*

**D16. The jungle is safe but slow.** A player who creeps through it and always hides is never hunted at all, but may meet dawn. That could turn out dull. I left it, to see
whether you are ever tempted to play that way.

**D17. What the final review found (2026-12-15).** A fresh reviewer read everything and played hundreds of games by computer. These are fixed, each with a test that failed first:
hiding could still get you killed; going round the middle village meant that home didn't count; Start gave the same map again; the village message never
appeared; the edge of the world was an invisible wall; the size of the notes didn't quite match the words; "last heard" didn't turn with you; M didn't close the map; and the map-word box
ignored the arrow keys.

**Known and left as they are:**
- On the dark trail, "he stands in the road" can't be seen before he starts to hunt, because you see only 120 m there. You still get the whistle.
- A careful player who never runs often meets dawn on Hard.
- The ground just outside a village's lamps is safe too, because he stays 60 m away from them.
- Capture goes straight to the last page. The scene with his sack comes in stage 2.
- At the very edge of the world on a USB screen, double vision would fall just short of the speed goal (55 on average, 28 in the slowest moments). Nobody is drunk before stage 3, when it will be measured again.
