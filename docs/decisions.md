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

**D4. When he loses you he comes to look.** He stops 10 m away, stands there, and gives up after 12 seconds. *(Changed on 2026-12-15, see D18. At first he
stopped wherever he was, so that you never saw him.)*

**D5. HIDDEN means hidden.** Once the screen says HIDDEN, he can't find you, however near he is (see D18). He searches, gives up and goes back to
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
| The same, but 11 seconds slow to notice | 53% get home | 23% | 6% |
| On the road, hides only when the whistle has stopped | caught 4 times in 100 | 2 | 4 |
| On the dark trail, hides at once | 88% get home | 96% | 88% |
| Through the jungle beside the road, hides at once | 100% get home | 95%, the rest meet dawn | 33%, the rest meet dawn |

A careful game takes about 10 minutes by the road, 7 by the trail and 13 through the jungle. A real person will be somewhere between these, so your own games
are the real test. *(Measured again on 2026-12-15, after the changes in D18.)*

**D16. The jungle is safe but slow.** A player who creeps through it and always hides is never hunted at all, but may meet dawn. That could turn out dull. I left it, to see
whether you are ever tempted to play that way.

**D17. What the final review found (2026-12-15).** A fresh reviewer read everything and played hundreds of games by computer. These are fixed, each with a test that failed first:
hiding could still get you killed; going round the middle village meant that home didn't count; Start gave the same map again; the village message never
appeared; the edge of the world was an invisible wall; the size of the notes didn't quite match the words; "last heard" didn't turn with you; M didn't close the map; and the map-word box
ignored the arrow keys.

**D18. What you found in your first game (2026-12-15).** One of these was a plain fault: a computer player who waited for "RUN OR HIDE!" and then hid was caught 40 times in
100 on Normal, and 38 of those while the screen said HIDDEN. Now it is 2 in 100, and never while HIDDEN.

| You said | Why it happened | What I changed |
|---|---|---|
| The game ends suddenly | The night stopped the moment he touched you | "HE IS REACHING FOR YOU!" comes first. Then the view turns to him, "HE HAS YOU", and it grows dark |
| I never saw him | He nearly always comes from behind | You see him when he catches you, and when he comes to look for you while you hide |
| Hiding did no good | Within 25 m hiding didn't count, and beside the road 3 or 4 places in 10 were too bare, without a word about it | HIDDEN always works. A bush within 4 m is enough, not 2.5. The screen says what is missing |
| Several clicks needed | Making the next scene took 1 to 4 seconds, with nothing to show that the click had worked | Words appear at once. Going back to the title no longer makes it all again |
| Whistle too loud, too often | Every 6 seconds, wherever he was | About every 36 seconds when far, 20 in between and 6 when near, and faster. At its loudest it has about a third of the strength it had |
| Footsteps very loud | My guess at the level | About a quarter of the strength |

I can't hear, so the two loudness levels are guesses again. The closer he is the quieter he whistles, still: only the pace goes the other way, as you asked.

After he has looked for you he now leaves you alone for 50 seconds instead of 30, because hiding takes longer. With 30, he was back almost at once.

**D19. What you found in your second game (2026-12-15).**

| You said | Why it happened | What I changed |
|---|---|---|
| Still too loud, and too little difference between the levels | Loud, medium and faint were only 2 to 4 decibels apart, which is hard for anyone to notice | Now 7 to 9 apart: about −22 for loud, −31 for medium and −37 for faint. They were −11, −13 and −17. Ten decibels less sounds about half as loud |
| Opening the map stopped the whistle | I had made the map a separate screen that stopped the whole night | The map is a sheet you can see through. You can walk, and he goes on hunting and whistling |

I took "too loud" to mean the whistle. I also made the footsteps softer (−24, from −18), so that they don't cover his faint whistle.
The faint whistle may now be too soft for you to hear. The notes, stripes and words on screen are as clear as before.

Esc closes the map if it is open, and pauses the game if it isn't. Going to another window still pauses.

**D20. The Shift key and Windows (2026-12-15).** Five quick presses of Shift make Windows ask about Sticky Keys, and holding the right Shift for 8 seconds makes it
ask about Filter Keys. I kept Shift for running, because you like it. Instead, the game turns those two shortcuts off while you are in its window. It puts them back when you
go to another window or close the game. Nothing is saved in Windows, so if the game were ever cut off, the shortcuts would be back the next time you sign in.
If you use Sticky Keys or Filter Keys, the game leaves that one alone.

## Stage 2: fighting back (2026-12-15)

**D21. What Juan has until there are shops.** The design lets him buy a whip in the first village. Shops come in stage 3, so for now a friend gives him a whip and 3 arepas
(corn cakes) at the start, and the village on the way gives 2 more. Coins would be of no use yet, so they wait for the shops.

**D22. The ring.** *(Replaced by D29.)* His sack swings once every 1.6 seconds and is in the ring for half a second of that, at the end of the swing, where it is slowest. The ring turns green and
says NOW! only when a strike would really count double. Nobody has to be quicker than about a quarter of a second.

**D23. How hard the fight is.** *(Replaced by D30.)* The design guessed that a quarter of the strikes in the ring would win half the fights. Measured with players who aim at every swing and
sometimes miss, it turns at about one strike in three on Normal, and three in five on Hard. Easy is won without the ring. Whole nights, 50 on Normal and 20 on the others, by a player who
never hides:

| Player who walks on and fights | Easy | Normal | Hard |
|---|---|---|---|
| Never hits the ring, with dogs and chili | 100% get home | 36% | 25% |
| A quarter in the ring, with dogs and chili | 100% | 66% | 30% |
| Half in the ring, with dogs and chili | 100% | 88% | 60% |
| Half in the ring, whip only | 100% | 84% | 15% |

Hiding at once is still the safest: 100% by the road on every level. **On Easy, anyone who keeps pressing Space wins every fight.** If that is too easy, tell me.

**D24. Dogs run in front of you,** not behind, so that you see when they growl and point. One dog always waits beside the road before the first fork, so nobody misses it.
In about one map in seven one of the dogs is Tureco. A cat-o'-nine-tails hangs beside a dark trail in about half the maps.

**D25. You can throw chili or send the dogs while you hide,** and it doesn't give you away. The story might say otherwise, but HIDDEN must keep its promise (D18).

**D26. The capture scene.** He looms larger, it grows dark, and then he sits before the moon and counts your bones into his bag, from uno (one) to diez (ten). Only dark shapes; Juan's
hat lies on the ground. After the first second, Space goes on.

**D27. What the review of stage 2 found.** A fresh reviewer read everything. Nothing was critical, and all 11 points are fixed, each with a check. The ones you would have noticed: hitting him before
he took hold was only heard and not shown; "YOU DROVE HIM OFF!" was replaced at once by a message about a dog; a dog sent just before a village stayed tired for the whole next
stretch; NOW! appeared when a strike couldn't work; and Space pressed once too often skipped the bones and started a new night.

**D28. Speed with the fight on screen:** average 90 on the directly connected screen and 66 on a USB screen, with the slowest moments at 38 and 34. The goal is 60 and 30.

### After your first fights (2026-12-15)

**D29. His hands instead of his sack.** You said that a swinging sack is a poor target, and I agree: it had little to do with him grabbing you. Now his hands reach for you, one at a time, from the
left or the right. Strike the hand that lights up: ← or A, → or D, or a click on that side. During a fight the mouse pointer is shown for that. A hand takes 1.6 seconds on Easy, 1.3 on
Normal and 1 on Hard, and a little less as he gets desperate. Space no longer strikes in a fight, because your left or right is the whole point; it only says which keys to use.

**D30. Skill decides, not help alone.** Your fight, with two chilies and the dogs and no blow, won 43, 81 or 97 times in 100 with one, two or three dogs, the same on every level. That was my mistake.
Now it never wins. Measured with computer players:

| Whip only, time from the light to the key | Easy | Normal | Hard |
|---|---|---|---|
| 0.6 seconds | 100% of fights won | 100% | 91% |
| 0.8 seconds | 100% | 99% | 6% |
| 1 second | 98% | 30% | 0% |
| 1.2 seconds | 44% | 0% | 0% |

- **Chili** blinds him for 4 seconds: his hands are slow, or he stands still if he doesn't hold you yet. For somebody a little too slow for the level, two chilies raise the wins from about 40 to 80 in 100.
- **Dogs:** the first to bite hangs on to one arm, and that arm can't reach. Together they wear him down slowly.
- **Three brave dogs sent early,** before he takes hold, can still drive him off alone, as you asked, but rarely. In a fight they can't do it without you. I had told you they sometimes could; that made
  blind hammering on the keys win too often.
- **Hammering both keys** wins at most 3 fights in 100. With three dogs and two chilies it is up to 35 in 100, because that much help is worth something.
- **When one of his hands closes,** he also takes heart (+8 courage).
- **The whip before he takes hold** only stings (3 courage), and it gives you away if you are hidden. Otherwise he could be whipped away from a bush without any fight. Chili from a hiding place is still safe (D25).

**D31. Dogs that really point.** You were right to ask. The game knew where he was, but the pictures could only look left or right, and you only saw the pointing dog when you stood still. Now each dog is
painted from nine directions. When he is near, the dogs stop in front of you and point straight at him, with one paw lifted. While you walk they run ahead and point again.

**D32. Solid houses.** Walls and roofs have real sides, with the moon on one side. Nobody walks through them, and the dogs go round. Plants, and El Silbón himself, are still flat paintings that
turn toward you. I left the plants because there are more than 5,000 of them, and him because a flat black shape is what makes him look wrong.

**D33. What this review found.** A fresh reviewer found 12 points, none critical, and all are fixed. The ones you would have noticed: hammering the keys with dogs won most fights; he could be whipped away from a
hiding place; a right blow just after one that came too soon was ignored without a word; and the dogs flickered between running and pointing when you turned slowly.

### After your fights against his hands (2026-12-16)

**D34. He varies his attacks.** You asked for variations, "like dodging or other things". He has four now:

| Attack | What to do |
|---|---|
| One hand lights up | Strike that side: ← or A, → or D |
| His bag of bones swings round at head height | Duck: ↓ or S |
| Both hands light up | Push him back: ↑ or W |
| A hand comes but stays dark | Nothing. It is a trick |

A click in that direction from the middle does the same. The screen always names the answer, except for tricks after the first one. New kinds come one by one (on Easy after 4, 7 and 10 attacks, on Normal
after 3, 5 and 7, on Hard at once), the first time with half as much time again. Now and then one attack follows another at once. The bag is back because ducking under it makes sense, unlike the ring.

**D35. Quicker, and he learns.** A hand takes 1.35 seconds on Easy (it was 1.6), 1.1 on Normal (1.3) and 0.95 on Hard (1), and less as he loses courage, but never under 0.7. Each time you drive him off he
comes back quicker: 5% on Easy, 7% on Normal, 10% on Hard. So the game gets harder for exactly those who win. Measured with computer players, the share of fights won with the whip only:

| Time from the light to the key | Easy: 1st, 2nd, 3rd, 4th fight | Normal |
|---|---|---|
| 0.7 seconds | 100%, 100%, 100%, 100% | 97%, 85%, 55%, 29% |
| 0.8 seconds | 100%, 100%, 99%, 92% | 61%, 29%, 8%, 1% |
| 0.9 seconds | 95%, 85%, 66%, 47% | 14%, 1%, 0%, 0% |

Pressing keys without looking wins at most 19 fights in 100, with three dogs and two chilies, and under 5 without help.

**D36. Dogs wait for F in a fight.** You noticed that they fought without a key. The design said so, but choosing the moment is more fun, and it fits "too easy". The fight screen shows F and how many are ready.

**D37. Tired dogs, as you suggested.** They rest while you stand still: 40 seconds, and the list shows "RESTED 40%". Hiding counts too. Walking on keeps what they have. If you run, the list warns "TIRED! DON'T RUN",
and after 6 seconds they stay behind, under a soft light. Go back for them, or they find you again after one or two minutes, rested. You were right about the missing name: each dog had its own message for six seconds,
in the middle of the fight, so the first was gone before you could look. Now one message names them all after the fight.

A fresh reviewer found 12 points, and all are fixed. The worst: the first dog blocked his left arm completely, so hammering → with three dogs won most fights. Now a dog slows the arm instead.

**D38. "Bag of bones", not "sack" (2026-12-16).** You pointed out that "sack" has another meaning in English. The game now says "bag of bones" everywhere. Older notes, and names inside the code that no player sees, still say sack.

## Stage 3: villages and rides (2026-12-16)

**D39. The night is whole now.** Five stretches, about 7 km, from 7:00 PM. It begins at the party in the first village, with 40 bolívares and no weapon. The friend who gave you a whip is gone: you buy one.
The short night of stages 1 and 2 is still there, but only for my tests.

**D40. Villages open with E.** When you come among the lamps you are safe, your party points become yours, and the screen says so. The party, shop and rides open when you press E, so that nothing jumps up
while you are walking. Only the first village is open from the start.

**D41. Points are safe only at a village farther on.** Walking out of the lamps and back in again doesn't count. The village screen always shows what each choice would lead to, how long it is until dawn, and about
how long the way home takes on foot.

**D42. The dance.** Twelve arrows come toward a ring in groups of three. Press each one when it is in the ring: 25 points if just in time, 15 if nearly. It uses the same arrows as the fight, and no sound. On Easy it is
slower and has only three kinds of step.

**D43. The horse refuses.** The design says that it throws you when he is within 25 m. Measured, that was cruel: it carried you straight to him, and he had you two seconds later. Now it goes no nearer than 60 m, and says
so. That leaves 6 or 7 seconds to turn round or get off. After one stretch it goes home, also if you ride round the village.

**D44. The motorcycle.** It was completely safe at first, because his quiet minute after a village covered nearly the whole stretch. With the engine running that minute now passes twice as fast. If you stand still for 3 seconds
the engine goes off, and you can listen. The reviewer found the reason: standing with the engine on, he could take hold of you without any sign.

**D45. Time is the price of a party.** Whole nights on Normal, 24 each, by computer players who are careful and always hide:

| Player | Gets home | Points, on average |
|---|---|---|
| Sober, on foot | 100% | 4,936 |
| Sober, with rides | 100% | 5,480 |
| Two drinks in each village, with rides | 100% | 6,785 |
| Two drinks in each village, on foot | 8%, the rest meet dawn | 1,805 |
| Three or four drinks in each village, with rides | none, all meet dawn | 1,650 to 1,940 |

So a drink or two pays, and greed doesn't. Somebody who always hides at once is still never caught (D15), with or without a weapon. Real people are slower, so your own nights are the real test.
The fourth drink is tuned in stage 4, as planned.

**D46. Drink and the eyes.** Over 30 distant things go soft, over 50 everything, with halos round the lamps, and over 70 you see double. The view sways slowly, by 4 degrees at most. Words, signs and he himself in a fight stay
sharp. If it makes you dizzy, tell me: the setting for less sway and blur is planned for stage 4, and I can bring it forward.

**D47. Smoother than before.** New jungle used to be made in bursts, which stuttered at a gallop. Now a little is made in each frame. The slowest moments got faster on foot too. Average and slowest 1%, in frames per second:

| | Directly connected screen | USB screen |
|---|---|---|
| On foot, sober | 114 and 50 (slowest before: 30 to 36) | 76 and 38 (before: 26 to 34) |
| On the motorcycle | 109 and 36 | 81 and 38 |
| On the horse, very drunk | 86 and 35 | 64 and 32 |

Measured with the finished stage, on a PC warm from hours of tests. An hour earlier the directly connected screen was faster: 131 and 56 on foot, 131 and 55 on the motorcycle, 111 and 50 on the horse.

**D48. What this review found.** A fresh reviewer found 11 points, none critical, and all are fixed. The ones you would have noticed: the silent motorcycle (D44); "Last heard" pointing the wrong way after a ride; a broken bus that drove off
without a word while you hid beside it; dogs waiting in a "next village" on the last stretch, where there is none; E getting you off at full speed when you meant the coins; and the dance starting again the
instant a pause ended.

**Known and left as they are:**
- On the dark trail, "he stands in the road" can't be seen before he starts to hunt, because you see only 120 m there. You still get the whistle.
- A careful player who never runs often meets dawn on Hard.
- The ground just outside a village's lamps is safe too, because he stays 60 m away from them.
- At the very edge of the world on a USB screen, double vision fell just short of the speed goal in stage 1 (55 on average, 28 in the slowest moments). Everything is faster since D47, but that one place was not measured again.

## A night around 1890 (2026-12-16)

You asked that the game honor Venezuelan culture and not turn it into a caricature, and set the time in the late 1800s. This replaces D44 and the parts of D39, D42, D45 and D46 about money, drinks and the bus.

**D49. What changed, and why.** No motorcycle, no bus, no cat-o'-nine-tails, no bolívares. Instead a mule, a river boat, the cattlemen's pole and reales. The village is a new painting, made from what eyewitnesses wrote and drew, and so are
the clay houses with palm roofs, the torches and the cart road. [culture.md](culture.md) says what is documented, what is a guess and what we invented.

**D50. Drink is a trap, never a reward.** This is your point about the legend. A cup gives nothing at all. Every host offers one, and a good verse is the way out. I added three things of my own, so that drinking on really is the
end of a night:
- From 50, Juan sways now and then while he hides, and **the leaves rustle**. The screen says so, and you stand still again. One cup in each village keeps you below 50.
- From 70, **nobody puts him on a horse, a mule or a boat** until he has slept. The villagers look after him.
- Once he has had a few, the cup comes round again after every dance and song.

**D51. The river.** It runs beside the whole way, and the road always swings to the other side. He never goes onto or over it. That is what makes the boat safe. At first he got stuck in the corner between the river and a village, and stood
there whistling softly until dawn. Computer players found that, and now he goes off along the bank.

**D52. In the boat you can look all around**, at the water, the boatman and your dogs. E puts you ashore on the side where the road is, and the boat goes on without you. On about half of the trips it runs onto a sandbank for 30 seconds.
You can wait there in safety; it only costs time.

**D53. How the nights end.** Whole nights on Normal, 24 each, by computer players who are careful and hide at once:

| Player | Gets home | Points, on average |
|---|---|---|
| No cup, on foot | 100% | 4,766 |
| No cup, with rides | 100% | 5,213 |
| No cup, verses in every village, with rides | 100% | 6,077 |
| No cup, a dance in every village, with rides | 92% | 5,228 |
| One cup in every village, on foot | 100% | 4,565 |
| One cup in every village, with rides | 100% | 5,028 |
| Two cups in every village, with rides | 42%, the rest meet dawn | 2,093 |
| Two cups in every village, on foot | none, all meet dawn | 525 |
| Every cup there is, with rides | none, all meet dawn | 517 |
| Dance and verses in every village, with rides | 4%, there isn't time | 1,806 |

These players hide perfectly and are never caught. People are slower, so your own nights are the real test.

**D54. The verses.** There are 17, and they are mine, in the form that the singers of the plains use. You choose the answer, and there is no hurry. A sober man is offered answers that plainly don't fit; a drunk one gets answers that nearly do. My
Spanish has been checked by tests for rhyme and for eight syllables, but **no Venezuelan has read them**. Before you share the game, somebody should.

**D55. Words.** The last help page is now "Villages, drink and rides". The points are called "dances and verses" at the end of the night.

**D56. What the review found.** A fresh reviewer found 14 points, and all are fixed. The ones you would have noticed: you could strike him again and again from hiding with the pole, and he never found you; a double click answered the next
question too; the cup screen didn't say how late it was; too drunk for your own mule, you couldn't get back into the village to sleep; one verse was wrong in Spanish ("the woods don't trust"), and another had a host who took offense at a man
who doesn't drink. That one is gone.

**D57. Checks.** All 263 rule tests pass. Average and slowest 1%, in frames per second: on foot 121 and 58 on the directly connected screen; in the boat with two dogs 122 and 60 there, and 76 and 37 on the USB screens; very drunk in the boat 100
and 55. The test moves the boat along the road, so the river fills less of the view than in the game.

## Stage 4a: the road and the door (2026-12-17)

**D58. Six encounters, five a night.** A whole night deals five of the six, no two alike: the lost dog or the musicians first, the long straight or the caño last. Nights shorter than five stretches, used only by tests and samples, keep the old two, "he stands in the road" and "the long straight".

**D59. The caño instead of the bridges.** Rivers with bridges became one creek across one stretch, as you chose. On the trail you cross on a log; on the road, by stepping stones. Your horse or mule fords the stones but won't walk the log. He waits 12 m beyond the crossing, and only hunts once you are on his side. Before the fork the road and the trail are the same way, so the caño's encounter begins 10 m past the fork; on the trail he may be placed from 180 m instead of 300, because the creek can lie that close.

**D60. The empty house.** A dark hut, beside the road or the trail. He sits at its door, counting the bones in his bag, one every 1.5 seconds for a minute, and the screen counts with him. He looks up if you walk within 25 m, run within 60 m or strike him; riding faster than a walk counts as running. Once he has gone, E takes what was left inside: 2 chilies, 2 arepas or 6 to 9 reales. "Somebody left them here."

**D61. The lost dog** whimpers every 6 seconds, 50 to 80 m off the way. Within 150 m the screen says so and from which side, so you don't need to hear it. It is brave, and comes along like the others.

**D62. The musicians.** Three men coming home from a joropo, drawn from the 1870s engraving: a harp, a cuatro, maracas and a lantern on a pole. They greet you ("¡Buenas noches, compadre! Lo acompañamos un rato." — "Good evening, friend! We'll walk with you a while."), walk 200 m with you, and say goodbye ("Hasta aquí llegamos. ¡Que llegue con bien!" — "This is as far as we go. Get home safely!"). He stays out of their light. **No Venezuelan has read their Spanish.**

**D63. The rescue.** If you danced that night, the first time you would be captured on the road, the musicians find you and he flees. You keep your points, lose whip, garrocha and chili, and get no points for it. Once a night, never at home. The dance says "and friends among musicians".

**D64. The ending at the door.** Within 250 m of home he hurries ahead to your door and sits there, whatever he was doing, with courage 150. Come through the gate, 60 m away, and he starts counting your bones, a second each: 50 on Easy, 40 on Normal, 35 on Hard. Drive him off before he finishes for 3,000 points, after it for 1,500, plus the minutes left. A large box and bar show the count, in the fight too. Dawn at the door is still dawn. Home is no longer a safe place while he is out. On a night without him, used by tests and samples, reaching home ends it as before.

**D65. A fight anyone can win.** At the door each attack takes a steady 1.7 seconds, and bare hands loosen 8 and frighten him 16. So somebody who answers rightly within 0.9 seconds always wins, at any drunkenness and after any number of drive-offs: 306 fights by computer, every one won, in about 15 to 17 seconds. Hammering the keys or doing nothing loses every time. The plan said 200 fights for each difficulty and level; I ran 34 of each, to keep the test to a few minutes.

**D66. Juan's dogs and his mother.** NEGRO (Blackie) and CANELA (Cinnamon) wait by the door and attack him by themselves; they never tire or run. Negro is dark slate, not black, so that only El Silbón is truly black. A chili bush of 2 grows by the fence, beside the road 20 m from the door, because everything found must be within reach of the way. At the end your mother stands in the lit doorway with the dogs. How she looks is my guess, from the clothes of older women of the plains in culture.md.

**D67. Meeting every encounter.** Careful computer travelers walked 440 whole nights. Each encounter was met at least 220 times: he stands in the road 318, the long straight 253, the empty hut 237, the lost dog 220, the musicians 306, the caño 240. None of them took anybody without a warning first: in the half minute before he took hold, the whistle was on screen or he could be seen. At first the hut was met only 20 times and the caño 29. They could only begin in a short stretch of the way, which a fast walker passed during the village's first quiet minute. So huts now stand further along the way, and the caño may be set up in that minute, out of sight, since he can't hunt until you have crossed. Riders meet them much less often: a horse passes in seconds, and a boat skips the encounter of its stretch, as planned.

**D68. How the nights end now.** The careful travelers of D53, again, with the ending at the door: on foot 100% get home (4,635 points); with rides 96% (3,998); one cup in every village, on foot 96%; with rides 92%; two cups with rides 38%; two cups on foot 8%; every cup none. Riders score less than in D53, because a horse stops 60 m from him and he sits at the door: they lose time getting down and walking in. Nobody fighting with bare hands was captured at the door.

**D69. Two changes to older checks.** He may step through a caño, though never into the river; only the river stops him. And the careful computer players now walk up to the door and fight there, because hiding can't end the night.

**D70. What the last review found.** A fresh reviewer read the whole of stage 4a. These are fixed, each with a test that failed first:
- At the door a whip was worse than bare hands: 26 seconds of fighting instead of 17, long enough to lose half the home bonus. Now every right answer there does at least what bare hands do.
- He could be worn down from his seat with the whip from 4 m, or with chili from 10 m, and the night ended at home without a fight. Now he gets up and takes hold of whoever comes within 13 m or hurts him from afar.
- The musicians walked at 1.4 m/s while Juan walked on at 4, so their protection lasted seconds. Walking, you now keep their pace; running, you leave them, and the screen says "YOU LEAVE THE MUSICIANS AND THEIR LANTERN".
- In the fight Negro and Canela were both drawn on the left. Now one is on each side.
- Spanish words without English: Negro (Blackie), Canela (Cinnamon), caño (creek), joropo (a country dance).
- Chili in a hut was lost when you already carried 5, and the hut said "PICK THE CHILI". Now it stays there for later, and the hut says "LOOK INSIDE THE HUT".
- Driven off at the door in the very step that dawn came, the night ended twice. Now it ends once.

Two smaller ones are left for later: the list of dogs has room for three, so with three friends Juan's own dogs aren't listed there; and a few counts and distances of the encounters are written in their own code rather than in the game's table of numbers.

## After playing stage 4a (2026-12-26)

**D71. Musicians, animals and boats (ES-018).** You rode away from the musicians, took the boat, and read their goodbye on the water. They had gone on "beside" you however far off you were, until they had walked their 200 m. Now a horse or mule keeps their pace, as you do on foot, and the
keys at the bottom say "Shift ride ahead". Once you are 40 m away their walk is over, without a goodbye that nobody could hear. If you board a boat while they are beside you, they say it on the bank. Two more faults came to light. If they met you less than 200 m before a village, they
stood there for the rest of the night, and no other encounter could begin. And at the edge of their light, "you leave the musicians" could be said twice.

What it costs: their 200 m take about 43 minutes of the night. Of 24 computer riders who danced in every village, 58% got home if they rode on ahead with Shift, and 29% if they stayed beside the musicians each time. Before this change it was 62%. Everybody who had danced less got home about as
often as before.

**D72. The boat (ES-019).** The river is a line of straight pieces, and the boat turned all at once where two of them meet, by up to 2.6 degrees. Now it takes each bend over 14 m before and after it: at most a tenth of a degree at a time, or 6 degrees a second.

**D73. Faster checks.** The tests keep all the processor's cores busy already (97% measured), so splitting them further gains nothing. The game's own play-through now has three parts, screens, nights and door, which can run at the same time.

**D74. The dogs' names (ES-020).** You met two dogs with one name. A whole night has up to 16 dogs of the road, and there were 14 names, so 257 nights of 300 had two alike. Now there are 20 names, each with its own coat, and none like those of Juan's own dogs: CANELO (Cinnamon) is gone,
because CANELA at the door means the same.

**D75. The garrocha in the open (ES-021).** You weren't using it wrong. Before he takes hold, a hit was only a line of text, and he came on as if nothing had happened: there was time for one blow, sometimes two, and then he had you. Now the pole is seen going out and hitting him, he bends back,
"HIT!" stands beside him, and his courage bar shows for 4 seconds. The same goes for the whip and for chili. Only the pole pushes him: 5 m back, and he must gather speed again. If you run after one hit, he takes hold after about 23 seconds instead of 4. If you stand still and use all 8 blows, you hold
him off for about 13 seconds instead of less than one. The pole still can't drive him off by itself in the open: 8 blows take 56 of his 100 courage at most.

Two judgement calls. At Juan's own door he doesn't give way, so the last fight stays what it was; his courage and the hit are shown there too. And the pole wears out as before, so blows spent in the open are missing in a fight, where each does more.

## Stage 4b (2026-12-28)

**D76. What E does (ES-022).** E now offers what can be done before what can't. With five chilies in the bag, a bush no longer stands in front of the mule. The same went for the hut, a horse, and a dog when you have no arepa.

**D77. He counts bones at your door (ES-023).** Instead of the bar, he is now seen throwing one bone each second into his bag, and the screen tells each number in Spanish and English and how many are left. In the fight the same picture is smaller, because it still decides the home bonus.

**D78. The empty hut (ES-024).** You found the hut while he was elsewhere, and a full bag kept you out. Now E opens the hut anyway, and you get something else instead of the chilies.

**D79. The signs and the darkening (ES-025, ES-026).** Signs say CASA, CAMINO REAL and TROCHA OSCURA, with the distance in km. The words are a guess for 1890 (see `culture.md`). The night darkens from 120 m, down to 80% of its light at 40 m. More would have hidden him and the words. Before this, only
silence took the color away.

**D80. Animals are quieter than his whistle and never call over it.** Otherwise the most important sound would be harder to pick out, above all for ears like yours. Their pictures stand on the side they call from.

**D81. The wrong whistle is a bird that the screen names.** A player who can't hear must know as much as one who can, so the words always say that it is a bird, and from which side. It is a real one, the pauraque.

**D82. Rain.** The toads call more for 300 seconds of play after rain, not of the clock in the game. Five minutes on that clock would be over in a few seconds. While it rains he comes nearer faster, and the screen says so. He isn't stronger.

**D83. The harp's tune is our own.** Known joropo tunes belong to somebody, or to everybody, and we have nobody who could tell us whether we play them well. During a dance the harp is silent, because its beat isn't the beat of the arrows.

**D84. Settings.** Volumes go from 0 to 10, and 5 is how it was made. All four at 0 is a complete game: a test compares the words on screen with sound and without.

**D85. Saving.** One night is kept. It is saved when you come to a village and when you leave it, never between. Whoever stops the game goes on from there and loses what came after, but no points. That means Esc and "Back to the title" are a way out of his hands, at the price of walking the stretch again. I left it so, because the telephone may ring in the middle of a fight. A new night replaces it only when it leaves its first village.

**D86. Going back costs 1,000 points or as many as there are.** Somebody with 300 points pays 300, and owes nothing later. The night is written down as lost in the moment it is lost, so closing the game while he counts the bones changes nothing. The best nights list a night once, with its best end, so going back can't fill the list.

**D87. A saved night belongs to one version of the map.** If a later version draws the roads differently, an old night is set aside, not loaded wrongly. A test keeps a fingerprint of the map, so that we notice.

**D88. The About pages say what we don't know.** Among them that nobody from Venezuela has read the verses. When somebody has, that line and a test change together.

**D89. What the fresh review of stage 4b found.** A second reader went through all of it and found six important faults, now fixed, each with a test that failed first: damaged files were set aside without a word; when the disk refused, an older night came back; dawn in the first village deleted the older saved night;
going back could cost more than 1,000 points; in the settings the harp could play on without end; and long messages could lie over the panels at the sides (seen when we built the check the reviewer asked for). Smaller ones fixed too: the second of two clicks on Settings no longer changes something there, E pressed
in the moment of arriving no longer loses that village's save, "TOO FAST" no longer comes up for something that wouldn't fit in the bag, and the painters whose work shaped the style are named on the page about the art.

Left as they are: the first call of an animal may cost a frame while its picture is loaded (not measured), and nothing keeps thunder apart from a faint whistle, which is on screen anyway. If the game is ever given to others as a program of its own, Godot's list of the work of others must be checked and
probably go with it.

**D90. He counts to himself.** You asked for grunts or whispers in the tones of his whistle. There are fourteen: seven whispered, then seven grunted, and so on, climbing the same do, re, mi, fa, sol, la, si as his whistle, two octaves lower, in a man's voice. The mouth makes the vowels of *uno, dos, tres, cuatro, cinco, seis, siete*, but no words.

What I decided: he can't whistle and count at the same time, so he breaks off when he whistles and then counts on. His counting is as loud from far as from near, like a voice at your ear, so it says nothing about how near he is; that is still the whistle's part. At the empty hut, where the bones made no sound before, they knock now and he mutters over them,
but only where the number is on the screen as well. The setting "His whistle and voice" turns both up or down.

## After the owner played stage 4b (2026-12-30)

You asked for five things: a clearer screen at your door (ES-027), lightning you can see (ES-028), fast movement far away (ES-029), his counting voice (ES-030, see D90) and treasures (ES-031).

**D91. One message at a time.** What matters shows at once, news waits behind it, and news older than 9 seconds is dropped. Of his courage after a blow, only the last number is told. At your door one panel at the top holds his count and his courage, and the middle is free.

**D92. Lightning.** A real bolt, for about half a second. Two of three fall where you look, or you would hardly ever see one. The light rises once and only fades after that, so it never flickers. "No lightning" in the settings takes away both.

**D93. How he moves so fast.** He really races round you in a wide circle, too far off to be seen. Then he darts across the road 75 to 105 m ahead. We had said 110 to 200 m, but in the pictures nobody could have seen him there. Afterward he always runs off, goes back to where he came from, and hunts nobody for 20 seconds. So a glimpse is a fright and never a trap, and it costs the stretch no encounter: in 440 nights each kind is met as often as before.

**D94. The shadow.** It is a dark blue, not black, since only he is black. Nothing on the screen says that it isn't he; the how-to-play page says that shadows can fool you and his whistle never does. It is always so: the whistle comes from where he really is.

**D95. What a treasure is worth.** A jar of gold 1,000, a spur 300, a medal 250, a purse 200. Coming home is worth 3,000, so gold is worth a detour and not the whole night. About two of five are jars. Those lie 25 to 60 m among the trees, and the others 9 to 18 m.

**D96. Drunk, he can't tell.** From DRUNK (50) up there is one false light by each way. Everything he finds then, real or not, stands apart as "JUAN THINKS", twice what it would be worth, because he sees double. So you can't tell from the number either. The false gold always looks like a jar.

**D97. When he learns the truth.** With a clear head, when he pays for something in a village, when he leaves one, or when the night ends. What is real and has come as far as a new village is safe from then on, whether he knew what it was or not.

**D98. Older saved nights still work.** The new things stand at the end of the map's list. A night saved before this simply has the treasures too.

**D99. What the fresh review found.** A second reader found one serious fault and four important ones, all fixed, each with a test that failed first. When a dart came to nothing, because you looked away or hid, he stood within reach and hunted at once. A dart could also cost the stretch its encounter. "Eat first, and then drink" swallowed what the shopkeeper said about the gold. Several blows in a row queued up as old news. And a treasure you didn't know the worth of wasn't safe in a village. Two small ones are fixed as well: he no longer whistles while he counts at the door, and dawn at the table no longer hides what the gold was.

**D100. The pole in a fight (ES-032).** You had pressed 3, the key for chili, to strike with the pole. The screen invited that: "GARROCHA: 8 LEFT" stood beside "3: THROW CHILI". Now a line of its own says that the pole is in hand and that ← and → strike with it. A hit says "THE POLE HITS HIM!", a miss is drawn as the pole (it was drawn as a whip, my mistake), and the help page tells it too. How strong anything is stays as it was.

## The first release (2026-12-31)

**D101. Version 0.9.0.** Not 1.0, because nobody from Venezuela has read the verses or checked the pictures yet. The notes say so.

**D102. How it is made.** GitHub builds it, with Godot's export files, so that nobody has to download 1.2 GB here. The finished program plays through a part of the checks there before it is signed. There is an installer and a zip. The game is installed under `Qapow\ElSilbon` like the others, but keeps its own name. The icon is his silhouette from the game, on a moonlit blue. The licenses of Godot, its parts and .NET lie beside the game.
