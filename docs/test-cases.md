# El Silbón: test cases

Date: 2026-12-14. Each case names the [requirements](requirements.md) it checks. Stage 1 was run on 2026-12-15; later stages have not been.

| How | Meaning |
|---|---|
| Auto | An automated test in `ElSilbon.Core.Tests`. The case number is in the test's name, such as `T_WHI_1` |
| Engine | An automatic check that runs Godot itself |
| Picture | R. Claude makes a picture with `--snapshot` and looks at it |
| Read | R. Claude checks the code, files or text by reading |
| Owner | Only the owner can judge it, by playing |

Unless a case says otherwise, it uses Normal difficulty.

## Stage 1: the night road

| No. | Checks | How | What is done | What must happen | Stage 1 result (2026-12-15) |
|---|---|---|---|---|---|
| T-GEN-1 | GEN-4 | Auto | Play 10 minutes twice with seed 1234 and the same recorded keys | Player, El Silbón, clock and events are identical at every step | Pass |
| T-GEN-2 | GEN-4, JRN-1 | Auto | Make maps from seeds 1 and 2 | They differ; making seed 1 again gives the same map | Pass |
| T-GEN-3 | GEN-2, GEN-3 | Auto | Look at which libraries `ElSilbon.Core` uses | None is Godot's | Pass |
| T-GEN-7 | GEN-5 | Read | Look through the rules for numbers | Each rule's number is in `GameBalance` | Pass, apart from the whistle's timing and its quietest loudness, which are with the whistle |
| T-GEN-4 | GEN-1 | Picture | Snapshot `road` | The view is from Juan's eyes, on the road | Pass (picture) |
| T-GEN-5 | GEN-6, CTL-4 | Auto | Walk to home with El Silbón turned off, by the road and round the middle village | The game ends as Home both ways | Pass |
| T-JRN-1 | JRN-3 | Auto | Make 200 maps | Every main road is 1,300–1,500 m and every trail 900–1,100 m; both join the same two places | Pass |
| T-JRN-2 | JRN-3 | Picture | Snapshot `fork` | A sign names the main road and the dark trail, with lengths | Pass (picture) |
| T-JRN-3 | JRN-4 | Auto | Enter a stretch by road, then by trail | El Silbón starts 450 m and 300 m away; view distance is 250 m and 120 m | Pass |
| T-JRN-4 | JRN-5, JRN-6 | Auto | Walk from the road into jungle; walk into a trunk (deep water from stage 4) | Allowed at jungle speed; stopped by the trunk, sliding along and never stuck | Pass |
| T-JRN-5 | JRN-7 | Auto | Count bushes within 12 m of the road on 50 maps | At least one on each side in every 20 m, except on a long straight | Pass |
| T-JRN-6 | JRN-9, DIF-2 | Auto | Run the clock for 35 minutes (Easy 45, Hard 30) from 7:00 PM | It reads 5:30 AM | Pass |
| T-JRN-7 | JRN-9 | Auto | Pause for 60 seconds | The clock doesn't move | Pass |
| T-JRN-8 | JRN-10 | Auto | Stand in a village until dawn | The game ends as Dawn with "He reached your house first." | Pass |
| T-JRN-9 | JRN-11 | Auto | Face home, then turn right by a quarter turn | The arrow points ahead, then left; the distance is along the main road | Pass |
| T-JRN-10 | JRN-12 | Picture | Snapshots `map` and `map-near` | Roads, trails, village, home and the player are shown on the map; El Silbón isn't, but he can be seen behind it, and no warning is covered | Pass (pictures) |
| T-JRN-13 | JRN-9, JRN-12 | Engine | Walk the same night twice, once with the map open all the time | Both nights are the same: clock, places and number of whistled notes | Pass |
| T-JRN-11 | JRN-13 | Auto | Walk in a straight line away from the road for 10 minutes, in 36 directions | The player stops at visibly thick jungle, the screen says so, they can turn back, and nothing fails | Pass |
| T-MOV-1 | MOV-1, MOV-2 | Auto | Walk and run 1 second on road and in jungle | 4, 2.5, 7 and 5.5 m | Pass |
| T-MOV-2 | MOV-2 | Auto | Hold Run for 20 seconds, walk 15, hold Run again | Running stops at 15 seconds and works again after the rest | Pass |
| T-MOV-3 | MOV-4 | Auto | Walk along a bending road with no turn key held | The player is still on the road after 300 m; holding a turn key overrides the help | Pass |
| T-SIL-1 | SIL-1, SIL-2, SIL-3 | Auto | Put him 600 m and then 300 m from a still player, in the open | He comes nearer in both; at 300 m his speed is 3.5 | Pass |
| T-SIL-2 | SIL-4, DIF-1 | Auto | Start a hunt at 119 m on each difficulty | His speed matches DIF-1 at the start, after 10 seconds, and at its highest; in jungle it is 80% | Pass |
| T-SIL-3 | SIL-4, SIL-9 | Auto | Alternate running and walking on a road from 120 m | He catches the player in 60–85 seconds | Pass |
| T-SIL-4 | SIL-6, SIL-7 | Auto | Stand in jungle 100 m from him, then 50; stand still in bushes 30, 24 and 4 m away; read the hiding words; measure the cover beside a road | No hunt at 100; hunt at 50; hidden and safe at all three; the words are those of SIL-7; at least 90% of places beside the road are cover | Pass |
| T-SIL-5 | SIL-8 | Auto | Hide with him 3.5 to 300 m away, before and during a hunt; walk while he looks; 300 games by a player who hides only when the whistle has stopped | He stops 10 m away, gives up after 12 seconds, goes back to 180–220 m and doesn't hunt for 50 seconds. Walking gives the player away. Nobody is ever caught while the screen says HIDDEN | Pass |
| T-SIL-6 | SIL-9 | Auto | During a hunt get to 190 m, then 201 m | Still hunting at 190; stalking at 201 | Pass |
| T-SIL-7 | SIL-10 | Auto | Leave him over 400 m behind, 500 times | Each time he appears ahead he is 300–400 m away and beyond the view distance | Pass |
| T-SIL-8 | SIL-11, ENC-2 | Auto | Leave a village with him at 100 m | No hunt and no encounter for 60 seconds | Pass |
| T-SIL-9 | SIL-12, WHI-2 | Auto | Play 300 whole games by computer and list the whistle steps | Loud, medium, faint and silent are never skipped on the way in | Pass |
| T-SIL-10 | SIL-13 | Auto | Stand in a village for 10 minutes with him hunting | He never comes nearer than 60 m to the lamps | Pass |
| T-SIL-11 | SIL-14, SIL-18 | Auto, engine, picture | Let him reach 3 m from behind; snapshots `caught-12`, `caught-20` and `caught-38` | The game ends as Captured (stage 1 only). First he stands in front of the player with "HE HAS YOU", and the last page comes after 4–7 seconds | Pass |
| T-SIL-12 | SIL-16, ART-4 | Picture | Snapshot `silbon` | Tall, thin, wide hat, bag with bones, plain black | Pass (picture) |
| T-WHI-1 | WHI-1, WHI-2 | Auto | Read the whistle at 401, 400, 251, 250, 121, 120, 40 and 39 m | None, loud, loud, medium, medium, faint, faint, silent; loudness only falls as he nears | Pass |
| T-WHI-2 | WHI-5 | Auto | Put him ahead, right, behind and left, at several headings | The caption has the right word each time | Pass |
| T-WHI-3 | WHI-5, WHI-6, SIL-18 | Auto | Bring him from 50 m to 39 m behind the player, then to 12 m, hidden and not | The caption has the exact words of WHI-6 and SIL-18, with "Last heard: behind you." After half a turn it says "straight ahead" | Pass |
| T-WHI-4 | WHI-11 | Auto | Read each caption on Easy, Normal and Hard | Only Easy has the explanation | Pass |
| T-WHI-5 | WHI-4, WHI-7, WHI-8 | Picture | Snapshots `whistle-loud`, `-medium`, `-faint`, `-silent`, `-behind` | Notes, band and color match WHI-4, WHI-7 and WHI-8 | Pass (pictures) |
| T-WHI-6 | WHI-9, WHI-10 | Picture | The same five snapshots | "Quiet means close" is in every one; caption words are equally large and bright in all | Pass (pictures) |
| T-WHI-7 | WHI-3, SND-1 | Auto | Measure the pitch of each note in the whistle file | Seven rising notes, each within 1% of a C major scale | Pass |
| T-WHI-8 | WHI-12 | Auto | Read the timing at every distance; time the tunes in 80 games | As WHI-12, always with a rest between two tunes | Pass: on average every 36 seconds when loud, 20 when medium and 6 when faint |
| T-ENC-1 | ENC-3 | Auto | Start "he stands in the road" | He is 300–340 m ahead on the road, so the whistle starts loud. He comes into view at 250 m and doesn't move until the player is within 120 m, takes the jungle round him, or 90 seconds pass | Pass |
| T-ENC-2 | ENC-4, JRN-7 | Auto | Make 200 maps with "the long straight" | 200 m of straight road without bushes within 25 m; he starts 260–400 m behind | Pass |
| T-SND-1 | SND-2, SND-8 | Engine | Read the whistle player's volume with him at 325, 185 and 80 m, and that of a footstep | It starts under −19 dB and falls by at least 6.5 dB each time; footsteps are under −22 dB; the engine's distance setting is off | Pass |
| T-SND-2 | SND-1, SND-7 | Engine | Put a test WAV in the sounds folder | It is used in place of ours; a broken one is ignored and ours is played | Pass |
| T-SEE-1 | SEE-1, SEE-2 | Auto | List every sound the game can ask for; play a night through the real screens | Each has a caption or a picture sign, and the messages really appear | Pass |
| T-SEE-2 | SEE-3 | Engine | Measure every text on every screen | None is under 24 px; contrast is at least 4.5 to 1 | Pass: 8 menus and 3 play screens |
| T-SEE-3 | SEE-4, CTL-1, CTL-3 | Picture | All snapshots of play, map and pause | The working keys are listed on each | Pass (pictures) |
| T-SEE-4 | SEE-5 | Read | Check every effect that changes brightness | None goes faster than three times a second | Pass: the fastest is the fireflies, one cycle in about 4 seconds |
| T-SEE-5 | SEE-6 | Read | Check every Spanish word in the game's text | English is beside it, except names | Pass: the only Spanish words are names, and the title has "The Whistler" under it |
| T-CTL-1 | CTL-1, CTL-3, CTL-8 | Engine | Send each key, and mouse movement; click once on each choice, then three times without moving the mouse | Each does what the list on screen says; waiting words appear at once, and the extra clicks do nothing | Pass |
| T-CTL-2 | CTL-6 | Engine | Hold W, switch window, let go, come back | The game paused itself, and Juan stands still after Resume | Pass, with a simulated switch |
| T-CTL-3 | CTL-7 | Picture | Snapshots at 1280×720, 1920×1080, 2560×1080 and 1200×1600 | No text is cut off or covered | Pass (pictures) |
| T-CTL-4 | JRN-1 | Auto | Type these seeds: empty, "0", "-5", "jungle", 60 digits, "ñ" | Each starts a game; the same text always gives the same map; empty gives a random one | Pass |
| T-CTL-5 | CTL-9 | Engine | Read both shortcuts while in the game, in another window, back again, and after closing; also with a help in use or a shortcut already off | Off only while in the game; afterwards exactly as before | Pass, with a simulated switch of windows. In the real game, seen for both: off on opening, back on closing. The owner used Shift in the game on 2026-12-15 and no Windows message appeared |
| T-HOM-1 | HOM-7 | Picture | Snapshot `home` | The hour and the route on the map are shown (points come in stage 3) | Pass (picture) |
| T-ART-1 | ART-1, ART-2, ART-3, GEN-1 | Picture | Snapshots `road`, `trail`, `jungle` | They match the approved sample in mood; patterned plants, blue brushed sky, mist, fireflies | Pass (pictures) |
| T-TEC-1 | TEC-1 | Engine | Speed test for 60 seconds on the directly connected screen and on a USB screen | Average at least 60 (or the screen's own limit), slowest 1% at least 30 | Pass on all three screens: averages 79–139, slowest 1% 32–43. At the thick edge: 63–86 and 32–39 |
| T-TEC-2 | TEC-2, TEC-3 | Engine | Windowless run through every screen | It ends without an error | Pass |
| T-TEC-3 | TEC-4 | Auto | 200 games each by a computer player who only walks, and by ones who hide, on the road, the trail and in the jungle | The walker is usually caught; the hiders usually get home, whichever way they go. The exact rates are reported | Pass: on Normal the walker is always caught; hiders get home 100% by road, 96% by trail, 95% by jungle |
| T-TEC-4 | TEC-5 | Auto | Give one step of 2 hours, as after the PC sleeps | The game moves at most 0.1 seconds | Pass |
| T-OWN-1 | SIL-1, WHI-1 | Owner | Play stage 1 twice | Is it spooky? Do you know when he is near, from the screen alone? | First game, 2026-12-15: a little spooky; knowing when he is near is "very, very clear". Spoiled by a sudden ending, never seeing him, and hiding that did no good (D18). Second game: being able to see him makes it spookier |
| T-OWN-2 | SEE-2, SEE-3 | Owner | Play with the sound off | Is anything unclear or too small to read? | 2026-12-15: all text was fine |
| T-OWN-3 | MOV-4, CTL-1 | Owner | Walk, run and turn with keys, then the mouse | Is it comfortable? Any dizziness? | 2026-12-15: keys were fine. Menus needed several clicks (D18) |
| T-OWN-4 | SND-2, WHI-3 | Owner | Play with the sound on, as far as you can hear it | Can you hear the whistle at all, and is the lowest or highest note the trouble? | 2026-12-15: heard easily; too loud, too often; footsteps very loud (D18). Second game: still too loud, and too little difference between the levels (D19). To be judged again |

## Stage 2: fighting back

| No. | Checks | How | What is done | What must happen | Result |
|---|---|---|---|---|---|
| T-FIG-1 | FIG-2, FIG-3, DIF-3 | Auto | Let him hold the player, who does nothing | Captured after 10–18 seconds on Easy, 8–14 on Normal, 4.5–10 on Hard; hurt courage returns at 2 per second after 2.5 seconds; once grip reached 100 no dog can save him | Pass |
| T-FIG-2 | FIG-4 | Auto | Push a hand away with bare hands | −1 grip and −1 courage | Pass |
| T-FIG-3 | FIG-2, FIG-5, FIG-9, FIG-12, FIG-13, FIG-14 | Auto | Strike the right side, the wrong side, two keys, too late, too soon, and just as he takes hold; watch 2,500 seconds of attacks on each level | −7/−10; three times the attack comes through; +7 grip; nothing. No lit attack takes less than 0.7 seconds, half come from each side, never four running from one, each new kind once with more time, and never two tricks in a row | Pass |
| T-FIG-4 | FIG-6 | Auto | Strike 8 times with the garrocha | −10/−18; then it splinters, also by a blow on the wrong side | Pass |
| T-FIG-18 | FIG-6 | Auto, engine, picture | Miss and strike too soon with the pole, the whip and bare hands; in a fight with the pole press 3 without chili, hit, miss, and take the whip; snapshots `fight-pole`, `fight-pole-hit`, `fight-pole-miss` | The screen names the pole's keys on a line of its own; "YOU HAVE NO CHILI"; "THE POLE HITS HIM!"; a miss is drawn with what was in hand | Pass |
| T-FIG-5 | FIG-7 | Auto | Pick up 6 chili; throw one in a fight and one in the open; use one with none left | Five are carried; −20/−3; his hands are slow, or he stands still, for 4 seconds; using none does nothing and says so | Pass |
| T-FIG-6 | FIG-8 | Auto | Use whip at 5 and 6 m, chili at 12 and 13 m; whip him while hidden; 160 nights by a player who holds him with dogs or chili and whips him | Works, doesn't, works, doesn't; the player is hidden no more; he is seldom driven off before he takes hold | Pass: never with one dog, 2 in 40 with two, 13 in 40 with three |
| T-FIG-7 | FIG-10 | Auto | 6,000 fights on each level by players of every skill, sorted by how many hands they struck away; also by some who hammer the keys in four rhythms, alone and with help, one with bare hands, and one who only lets chili and dogs fight | As FIG-10 says; chili and dogs help somebody who is just too slow for the level | Pass: see D30 |
| T-FIG-8 | SIL-15 | Auto | Drive him off | He is at least 500 m away and silent for 2 minutes | Pass |
| T-FIG-16 | FIG-6 | Auto | Strike him with the garrocha and with the whip before he takes hold; strike 8 times standing still; strike once and run; strike him near a village, at a hut's door, at Juan's door, and while he holds Juan | The garrocha pushes him 5 m back in half a second and he starts again at his slowest; the whip doesn't push; 8 blows win about 12 seconds and never drive him off; he is never pushed among the lamps or into the river; at the hut he gets up; at Juan's door, and holding Juan, he doesn't give way | Pass |
| T-FIG-17 | FIG-6, SEE-4 | Engine, picture | Hit him in the open in the real night; snapshots `hit-pole`, `hit-pole-back`, `hit-whip`, `hit-chili`, `hit-behind` | The blow, "HIT!", his bending back and his courage are seen, also when he is behind Juan; the courage bar goes after 4 seconds | Pass |
| T-FIG-9 | FIG-1, CTL-2, SEE-4 | Picture | Snapshots `fight`, `fight-left`, `fight-right`, `fight-cat` | Two labeled bars with numbers, the lit hand, its side and the keys | Pass (pictures) |
| T-FIG-13 | FIG-5, FIG-9, FIG-12, FIG-13, CTL-2 | Engine | Play a whole fight by arrows, letters and clicks, hold a key down, answer wrongly and to nothing, leave the tricks alone, and pause in each kind of attack | Each press counts once; the words on screen always name the right answer; nothing goes on in a pause; the pointer is there only in the fight; he is driven off | Pass |
| T-FIG-14 | FIG-14 | Auto | Duck and push; do anything else instead; wait too long | −8 courage, and the garrocha doesn't wear; the attack comes through, and the screen says which key would have helped | Pass |
| T-FIG-15 | FIG-15 | Auto | Leave a dark hand alone; strike at one | Nothing; +7 grip and "A TRICK!" | Pass |
| T-FIG-16 | FIG-14, FIG-16 | Auto | Drive him off twice; go from one fight to the next | He is quicker by the stated share; what has been met is not introduced again | Pass |
| T-SEE-8 | SEE-8 | Engine | Give five messages at once; pause for 10 seconds; win fights with dogs in them | None is lost but the oldest; "YOU DROVE HIM OFF!" is first | Pass |
| T-FIG-10 | SIL-17, GEN-7 | Picture | Snapshots of the capture scene | Silhouettes and bones; no blood | Pass (pictures) |
| T-DOG-1 | DOG-1 | Auto | Feed four dogs | Three follow; each costs one arepa; the fourth is refused with a reason | Pass |
| T-DOG-2 | DOG-2 | Auto | Bring him to 201, then 199 m | Nothing, then growl, point and caption | Pass |
| T-DOG-3 | DOG-3, DOG-8 | Auto | Press F at 41 m and 39 m, and in a fight; let him grab without F | Not sent, sent, sent; they wait; he stands still while bitten in the open | Pass |
| T-DOG-4 | DOG-4 | Auto | Let one dog attack in a fight; send three brave ones a hundred times before it | −2 grip and −2 courage per second for 6–12 seconds; three win sometimes, at most one time in five | Pass |
| T-DOG-5 | DOG-5 | Auto | 10,000 orders with 1, 2 and 3 dogs | Attacks are about 65%, 75% and 85% | Pass |
| T-DOG-6 | DOG-6, DOG-7 | Auto | Let one run off and one attack | The first is back in 1–2 minutes; the second is TIRED until it has rested, here in the next village | Pass |
| T-DOG-7 | DOG-9 | Auto | 1,000 orders to Tureco | Never runs off; counts double; tires | Pass |
| T-DOG-8 | GEN-7 | Read | Check all dog and horse states and pictures | None is hurt | Pass. Also read by the reviewer |
| T-DOG-11 | DOG-4 | Auto | Let three dogs attack; watch 1,500 seconds of attacks with a dog on one arm | The first to bite holds the arm on its own side, then the next one; that arm takes 1.8 times as long, and both sides must still be watched | Pass |
| T-DOG-12 | DOG-2 | Auto, Engine, Picture | Stand, walk and run with him at the side and ahead; turn round, fast and slowly; look at a dog from 48 directions | They stop in front of the player and point straight at him; they don't dither; a running dog looks where it runs; the picture is never more than 12 degrees off | Pass |
| T-DOG-13 | DOG-7 | Auto | Stay in one place, walk on, stay again; be held by him | Rested after 40 seconds together; walking keeps it; nobody rests in a fight | Pass |
| T-DOG-14 | DOG-11 | Auto | Run and walk with tired and fresh dogs; go back for one; reach a village | The tired one stays behind after 6 seconds of running and is back in 1–2 minutes, rested; walking and fresh dogs lose nobody | Pass |
| T-DOG-15 | DOG-12 | Auto | 30 nights of fights with dogs | Every message names everyone who is tired, and none comes in the middle of a fight | Pass |
| T-DOG-17 | DOG-1 | Auto | Make 300 whole nights | No two dogs share a name or its meaning, with Juan's own two | Pass |
| T-HOU-1 | MOV-13 | Auto | Walk at every house of a village, straight and at a slant, with dogs | Nobody is ever inside; at a slant one slides along the wall | Pass |
| T-HOU-2 | MOV-13 | Auto | Make 60 maps | No road, dog or thing to find is in a house | Pass |
| T-HOU-4 | MOV-13 | Auto | Put three dogs behind every house of five villages, with the player before it | They come round to the player within 12 seconds, and never run on the spot | Pass |
| T-ENC-3 | ENC-12 | Auto | Make 200 maps | Every map has chili; the garrocha is only off the main road | Pass |
| T-ENC-8 | ENC-14 | Auto | Start a short night | A whip and 3 arepas (stage 2; since stage 3 only for tests) | Pass |
| T-OWN-5 | FIG-5, DOG-3 | Owner | Play five fights | Is the ring fair to time? Are the dogs fun? | 2026-12-15: Easy far too easy, won without one blow; the swinging sack is a poor target; the dogs seemed only to say that they point; dogs and houses look flat (D29–D32) |
| T-ART-6 | ART-6 | Picture | Snapshots `village`, `village-side`, `home`, `dogs`, `dogs-behind`, `dogs-left` | Houses have sides and a roof; each dog looks the way it should | Pass (pictures) |
| T-OWN-6 | FIG-13, DOG-2, ART-6 | Owner | Play five fights against his hands, and walk through a village | Is there time enough? Is Easy still too easy? Can you see where the dogs point? | 2026-12-16: "Better", but still too easy, with lots of time to strike. He should vary his attacks; dogs fought without a key; only one of two tired dogs was named (D34–D37) |
| T-OWN-7 | FIG-14, FIG-15, DOG-7, DOG-11 | Owner | Play five fights with the new attacks; tire the dogs, then rest, and then run | Hard enough, and fair? Is each attack clear at once? Do the dogs rest and fall behind as you imagined? | 2026-12-16: "The fights are good" |

## Stage 3: villages and rides

| No. | Checks | How | What is done | What must happen | Result |
|---|---|---|---|---|---|
| T-JRN-12 | JRN-2 | Auto | Make 200 full maps; let computer players play whole nights in eight ways | 5 villages and home; main roads total 6.5–7.5 km; every night ends; most careful travelers get home | Pass |
| T-VIL-1 | VIL-1, SIL-13 | Auto | Stay 30 minutes in a village, drunk | He never enters | Pass |
| T-VIL-2 | VIL-3 | Auto | Start a game | 40 reales, no weapon, a whip for sale; the night waits | Pass |
| T-VIL-3 | VIL-4, VIL-13 | Auto | Drink the host's cup, eat first, decline with a good verse and with a bad one; go on at 85 | +20, +10, nothing, +20; never a point; nothing else happens before he is answered; at 85 no more; from 70 no horse, mule or boat | Pass |
| T-VIL-4 | VIL-5, DRK-7 | Auto | Dance well, late and not at all, sober and drunk, and twice; hammer the keys | 40 minutes, or 60 drunk; 300, 180 and 0 points, and drunk the time for a step is shorter; then refused; hammering gives under 80 | Pass |
| T-VIL-5 | VIL-6, VIL-7 | Auto | Buy each thing with enough and with too little money | Bought at the right price; refused with the reason | Pass |
| T-VIL-6 | VIL-8 | Auto | Carry points to the next village; go out and in again; be captured; meet dawn; open the home door | Kept, not kept, lost, lost, kept | Pass |
| T-VIL-7 | VIL-2, VIL-9, CTL-5 | Picture | Snapshots `party`, `party-late`, `dance`, also 1280×720 and 1200×1600 | Large labels, costs, and what each choice would lead to | Pass (pictures) |
| T-VIL-9 | CTL-1 | Auto | Hold keys while a village opens | Nothing happens in it, or after it | Pass |
| T-VIL-10 | VIL-2, VIL-4, VIL-11, CTL-6 | Engine | Use a whole village by keys and mouse: decline, buy, drink, three verses, dance; pause in between; another window in the dance; dawn with the cup in hand | Everything does what it says; the dance and the verses wait; the night ends properly | Pass |
| T-VRS-1 | VIL-11, VIL-12 | Auto | Check every verse; sing three rounds, sober and drunk | Each line can be sung in eight syllables; the right answer rhymes fully, the sensible wrong one not at all; 100 points each; harder when drunk | Pass |
| T-ENC-9 | ENC-13 | Auto | Make 200 maps and pick up the coins | Every stretch has coins, and they are counted once | Pass |
| T-DRK-1 | DRK-1, DRK-5 | Auto | Let two hours pass; walk; reach 100 | −20; the same by the clock on every difficulty; passed out, 90 minutes lost | Pass |
| T-DRK-2 | DRK-2, DRK-3, DRK-4 | Picture | Snapshots `drunk-40`, `drunk-60`, `drunk-80`, `drunk-village` | Far blur, soft with halos, double; all words sharp | Pass (pictures) |
| T-DRK-3 | SIL-5, MOV-3, DRK-6 | Auto | Drunkenness 0, 29, 30, 50 and 100 | Hunting distance 120 to 240, running 15 or 10 seconds, height 3.5 to 6 m, speed +0 to 15%, grip +0 to 50%; on no difficulty as fast as a horse | Pass |
| T-DRK-4 | MOV-3 | Auto | Walk and run four minutes at 0, 45, 65, 90 and 95; hide 35 minutes at 0, 45, 60 and 99 | Straight up to 45; weaves at 90; falls only when running from 70; rustles never, never, about once in 40 seconds, about once in 17 seconds | Pass |
| T-MOV-4 | MOV-5, MOV-6 | Auto | Ride one stretch; ride at him; try to hide | 10 m/s; ears, then a refusal, then thrown at 25 m, never within 3.5 seconds of the refusal; the horse is safe in the next village; no hiding | Pass |
| T-MOV-5 | MOV-7, MOV-8 | Auto | Ride a mule two stretches; hold him at 62, 55, 30, 75 and 85 m | 6.5 m/s; goes home after two; stands from 60 m and walks on from 80; throws nobody | Pass |
| T-MOV-6 | MOV-9 | Auto | Make 150 maps; walk into the river; whole nights with him; drive him off beside it | Past every village, never near a road, no house or plant in it; nobody gets in; he stays on this side, reaches Juan along the bank and gets away | Pass |
| T-MOV-7 | MOV-10, MOV-11, MOV-12 | Auto | Take the boat on every stretch in 100 nights; go ashore anywhere | Never caught; never on the last stretch; aground on about half; leaves at the same minute of each hour; ashore on the right side | Pass |
| T-MOV-7c | MOV-10 | Auto | Go down 40 rivers | It never turns faster than 20 degrees a second, points where it goes, and stays within 2 m of the middle | Pass |
| T-MOV-8 | MOV-12, DOG-10 | Auto | Get off each ride mid-road with three dogs; ride with tired dogs and with one that ran off | Always allowed; no dog is lost | Pass |
| T-MOV-13 | MOV-12, SND-7 | Engine, Picture | Each ride through the real screens; snapshots `ride-horse`, `ride-mule-stands`, `ride-boat`, `ride-boat-side`, `river`, `rides` | Right picture and words; the water is soft, and silent in a pause | Pass |
| T-PTS-1 | PTS-1, PTS-2 | Auto | Reach home at 5:00 AM with 2 villages and 6 drive-offs; then fail the same game | 500 + 1,500 + 3,000 + 150 = 5,150; then half of 2,000 | Pass |
| T-TEC-5 | TEC-1 | Measured | In the boat, sober and very drunk, on both kinds of screen | 60 on average, never under 30 in the slowest 1% | Pass: 76 or more on average, 35 or more in the slowest 1% (D57). On a horse, very drunk: 64 and 32 (D47). In the rainstorm (2026-12-28): 111 or more, and 60 or more |
| T-OWN-8 | VIL-4, VIL-11, VIL-14, MOV-7, MOV-10, DRK-3, DRK-6 | Owner | Play two or three whole nights, one of them with a cup in every village | Does drink feel like a trap? Are the verses and the dance fun by eye alone? Does the blur or the weaving go too far? Is he frightening when he has grown? Is the village respectful? | To be played |

## Stage 4a: the road and the door

| No. | Checks | How | What is done | What must happen | Result |
|---|---|---|---|---|---|
| T-ENC-11 | ENC-1, ENC-11 | Auto | Deal 1,000 whole nights, and short ones | Five different of the six, gentle first, hard last; short nights keep the old two | Pass |
| T-ENC-12 | ENC-1 | Auto | Meet each encounter on the road and on the trail | Each has both forms, and starts only once the way is known | Pass |
| T-ENC-5 | ENC-5 | Auto | Walk, run and strike near the hut; wait; look inside | He counts 60 s, looks up at 25 m walking, 60 m running, or a blow; the loot is taken after he goes | Pass |
| T-HOU-5 | ENC-5 | Auto | Walk at every hut | Nobody walks into one | Pass |
| T-ENC-6 | ENC-6 | Auto | Walk past the lost dog, then find it | Whimpers every 6 s with its side, heard within 150 m; quiet once a friend | Pass |
| T-ENC-10 | ENC-8 | Auto | Walk with the musicians | Greeting and farewell in Spanish and English; 200 m together; he keeps away and can't take hold | Pass |
| T-ENC-10b | ENC-8 | Auto | Walk with them, then run | He keeps their pace; running, he leaves them and is told | Pass |
| T-ENC-10c | ENC-8 | Auto | The same on a horse and on a mule | The same, told once; then their walk is over, with no goodbye from afar | Pass |
| T-ENC-10d | ENC-8, MOV-10 | Auto | Ride away from them and take the boat in the next village; board a boat with them beside him | Not a word from them on the water; beside him they say goodbye on the bank | Pass |
| T-ENC-10e | ENC-8 | Auto | Meet them shortly before a village | They say goodbye where the way ends, and don't stand there all night | Pass |
| T-CAN-1 | ENC-9, JRN-6 | Auto | Make maps with a caño | It crosses both road and trail, with a log on the trail and stones on the road | Pass |
| T-CAN-2 | ENC-9 | Auto | Walk and ride into the caño | Only the log or the stones cross it; a horse or mule won't walk the log; the screen says why | Pass |
| T-CAN-3 | ENC-9 | Auto | Come to the caño | He waits beyond it and hunts once the player has crossed | Pass |
| T-FIG-17 | FIG-11 | Auto | Dance, then be captured twice; never dance and be captured | Saved once with all points and no weapons, and no points for it; captured the second time; never without a dance | Pass |
| T-ENC-14 | ENC-1, ENC-2 | Auto | 440 whole nights by careful travelers on foot | Each encounter met at least 160 times; nobody is taken without the whistle or the sight of him in the 30 seconds before | Pass |
| T-CAN-4 | ENC-2, ENC-9 | Auto | Come to the caño within the village's first minute | He may be put beyond it, never where Juan can see | Pass |
| T-HOM-1 | HOM-1, HOM-4 | Auto | Walk home 8 times | He hurries to the door and sits; the count starts at the gate; Negro and Canela are there | Pass |
| T-HOM-2 | HOM-1, DIF-4 | Auto | Wait out the count on each difficulty, with a pause | 50, 40, 35 seconds; the pause stops it | Pass |
| T-HOM-3 | HOM-2 | Auto | Drive him off before and after the count | 3,000 or 1,500, and the minutes left | Pass |
| T-HOM-5 | HOM-3, HOM-5 | Auto | Struggle only, 34 times on each difficulty at drunkenness 0, 50 and 100, and after 0, 2 and 5 drive-offs; hammer; do nothing | Every right-answering fight won; hammering and nothing lose | Pass |
| T-HOM-6 | HOM-1, HOM-3 | Auto | Come home while he hunts, was driven off, or is far | He sits at the door with courage 150 all the same | Pass |
| T-HOM-7 | HOM-2 | Auto | Let dawn come at the door | The night ends as dawn | Pass |
| T-HOM-8 | FIG-11 | Auto | Dance, then lose at the door | No rescue at home | Pass |
| T-HOM-9 | HOM-4 | Auto | Fight at the door | His dogs attack and never tire or run | Pass |
| T-HOM-10 | HOM-6 | Auto | Make 12 maps | One bush of 2, 18 to 22 m from the door, within reach | Pass |
| T-SEE-8 | HOM-1, HOM-8, ENC-5, ENC-6, ENC-8, ENC-9 | Picture | Snapshots of the hut, the count, the musicians, the lost dog, the caño both ways, the count at the door, the fight there, and the end | Every one readable, nothing covered | Pass |
| T-OWN-6 | GEN-8, HOM-1 | Owner | Play three whole games | Is it fun, the right length, and is the ending tense? | |

## Stage 4b: the rest of the tale

| ID | Covers | How | Do this | Expect | Result |
|---|---|---|---|---|---|
| T-FND-1 | ENC-15 | Auto | Stand by a chili bush and a mule with 5 chilies; with room for more; on foot | E gets on the mule; with room the chili comes first; on foot the screen says why nothing fits | Pass |
| T-FND-2 | ENC-15 | Auto | Stand by a mule and a dog without an arepa | E gets on the mule | Pass |
| T-HOM-8 | HOM-1 | Auto | Let him count at the door | One bone each second, each told in Spanish and English | Pass |
| T-SEE-10 | SEE-9 | Auto | Let him come from 200 m to 0 | Full light from 120 m, 80% at 40 m, evenly between | Pass |
| T-ENC-13 | ENC-7, ENC-10 | Auto | Play the wrong whistle and the rainstorm by computer 100 times | Each ends properly and does what its requirement says | Pass |
| T-SEE-9 | SEE-5, ENC-10 | Auto | Follow every lightning of many storms | Soft, slower than three times a second, thunder after 2 to 4 seconds | Pass |
| T-SND-3 | SND-3, SND-4, SND-5 | Auto | Run whole nights and list the animals | Right hours; silent within 150 m and under his whistle; every one captioned | Pass |
| T-SND-4 | SND-6, SND-7 | Auto | Read all sound files, and the harp's tune | Each feature's sound is there; the tune has no gap or click, and its notes sound when the list says | Pass |
| T-SND-9 | SND-9 | Auto, engine | Read the 14 sounds; let him sit down at a hut far off and near, whistle, and count Juan's bones | Each is on its note, and a whisper is less clear than a grunt; from his side; nothing from afar; silent while he whistles; can be turned off; every number is on the screen | Pass |
| T-WHI-7b | SEE-7 | Auto | Measure the lower whistle | The same seven notes, an octave down, each within 1% | Pass |
| T-SAV-1 | SAV-1, SAV-5 | Auto | Save and load at each village, on every kind of ride; compare all that the game remembers | The game goes on exactly the same, to the end of the night | Pass |
| T-SAV-2 | SAV-2, SAV-3 | Auto | Be captured with 2,500 points, go back, then Continue; go back again with nothing left | 1,500 points at arrival; the save made on leaving is gone; no debts | Pass |
| T-SAV-3 | SAV-4 | Auto | Load cut-off, empty, nonsense and impossible files, and nights of another map; let the disk refuse | Set aside, a fresh start, and the player is told | Pass |
| T-SAV-4 | SAV-1, SAV-2, SAV-3, SAV-4, SAV-5, PTS-3, CTL-5 | Engine | On the real screens, by keys: leave a village, close the game, Continue, fail, go back, reach home, damage the files | Each screen leads where it says, and the files are as they should be | Pass |
| T-PTS-2 | PTS-3 | Auto | Add 11 scores, and one night twice | The ten best remain, for that difficulty only, each night once | Pass |
| T-SEE-6 | SEE-7, SEE-1 | Engine | Change every setting by arrows, Enter and mouse; walk the same stretch of a night with every sound on and with all off; show three long messages, an animal and the whistle together in the largest words | Each does what it says; the screen tells the same with and without sound; nothing is covered | Pass |
| T-SEE-11 | SEE-10, CTL-5, ENC-7, ENC-10, SND-3 | Picture | Snapshots of signs, animals, storm, settings, scores, going back, About, and the count at the door | Every one readable, nothing covered | Pass (pictures) |
| T-SEE-8a to h | SEE-8 | Auto | Tell many messages of every weight, close together, over a pause and with the same words | One at a time, each long enough to read; what matters at once and never dropped | Pass |
| T-SEE-9b | SEE-5, ENC-10 | Auto | Follow the light of each bolt | It rises once and only falls after that | Pass |
| T-ENC-10f | ENC-10 | Auto | Look at the bolts of many storms | Most stand where Juan looks, each with a shape of its own | Pass |
| T-HOM-11 | HOM-9 | Engine, auto | Measure all boxes at the door; read its words | Few boxes, one message, the middle free; the words say what helps there | Pass |
| T-ENC-16 | ENC-16 | Auto | Walk many nights and save them | Two or three glimpses; he crosses the road 75 to 105 m ahead; a saved night doesn't repeat them | Pass |
| T-ENC-16d | ENC-16 | Auto | In 60 nights, see where he is when a dart is over; every third time, look away as he starts | He never hunts at once, and at least four of five times he is out of sight | Pass |
| T-ENC-17 | ENC-17 | Auto | Follow every shadow and the whistle | It slips by and is gone; the whistle comes from him, never from it | Pass |
| T-SND-9b | SND-9 | Auto | Stand before the gate, and then inside it | He whistles before, and not while he counts | Pass |
| T-TRE-1 | TRE-1, TRE-3 | Auto | Make 60 maps | One real and one false by each way (at least 95 in 100 places), at their distances, with no plant, water or dog on them; the numbers of the other finds stay | Pass |
| T-TRE-2 | TRE-2 | Auto | Find each kind sober and walk into the next village | 1,000, 300, 250 or 200 points carried, then safe | Pass |
| T-TRE-3 | TRE-3, TRE-4 | Auto | Stand on a false light sober, then drunk | Nothing there; then a jar of gold in the same words as a real one, and no points | Pass |
| T-TRE-4 | TRE-5 | Auto | Sober up with each kind | Real: its points. False: what it is, and nothing; the toad hops off and is gone | Pass |
| T-TRE-5 | TRE-5 | Auto | Pay in a village with it, or leave | The people tell him, in Spanish and English; the real is safe at once | Pass |
| T-TRE-5c | TRE-2, TRE-5, TRE-6 | Auto | Come through a village with gold he can't judge, sober up on the road; or go back to the first village | Safe since the new village; only carried in the old one | Pass |
| T-TRE-6 | TRE-5, TRE-6 | Auto | Save and load; let dawn come | The same is in doubt; the end tells what it was | Pass |
| T-TRE-7 | TRE-7 | Auto | Walk near two lights | It is told at the first only | Pass |
| T-TRE-8 | TRE-1, TRE-3, TRE-4, TRE-5 | Engine | Draw the treasures sober and drunk, the panel, the toad and the last page | What should be there is drawn, and nothing else | Pass |
| T-ART-2 | ART-5 | Auto | Compare the page with the sources in `culture.md` | Every source with its year, what is guessed and invented, Godot's license | Pass |

## Stage 5: extras

| No. | Checks | How | What is done | What must happen |
|---|---|---|---|---|
| T-EXT-1 | EXT-1 | Auto | Throw well, badly, and twice | 15 reales, less, then refused |
| T-EXT-2 | EXT-2 | Auto | Insult the fireball | It flees, +100 |
| T-EXT-4 | EXT-4 | Auto | Run 500 nights | At most one jaguar call each, always captioned |
| T-EXT-5 | EXT-5 | Auto | Cross a river at a ford | Allowed, at jungle speed |

## Which tests cover each requirement

Every requirement has at least one test.

| Requirement | Stage | Tests |
|---|---|---|
| GEN-1 | 1 | T-GEN-4, T-ART-1 |
| GEN-2 | 1 | T-GEN-3 |
| GEN-3 | 1 | T-GEN-3 |
| GEN-4 | 1 | T-GEN-1, T-GEN-2 |
| GEN-5 | 1 | T-GEN-7 |
| GEN-6 | 1 | T-GEN-5 |
| GEN-7 | 2 | T-FIG-10, T-DOG-8 |
| GEN-8 | 4 | T-GEN-6, T-OWN-6 |
| JRN-1 | 1 | T-GEN-2, T-CTL-4 |
| JRN-2 | 3 | T-JRN-12 |
| JRN-3 | 1 | T-JRN-1, T-JRN-2 |
| JRN-4 | 1 | T-JRN-3 |
| JRN-5 | 1 | T-JRN-4 |
| JRN-6 | 1 | T-JRN-4 |
| JRN-7 | 1 | T-JRN-5, T-ENC-2 |
| JRN-8 | 4a | *(dropped)* |
| JRN-9 | 1 | T-JRN-6, T-JRN-7, T-JRN-13 |
| JRN-10 | 1 | T-JRN-8 |
| JRN-11 | 1 | T-JRN-9 |
| JRN-12 | 1 | T-JRN-10, T-JRN-13 |
| JRN-13 | 1 | T-JRN-11 |
| MOV-1 | 1 | T-MOV-1 |
| MOV-2 | 1 | T-MOV-1, T-MOV-2 |
| MOV-3 | 3 | T-DRK-3, T-DRK-4 |
| MOV-4 | 1 | T-MOV-3, T-OWN-3 |
| MOV-5 | 3 | T-MOV-4 |
| MOV-6 | 3 | T-MOV-4 |
| MOV-7 | 3 | T-MOV-5 |
| MOV-8 | 3 | T-MOV-5 |
| MOV-9 | 3 | T-MOV-6 |
| MOV-10 | 3 | T-MOV-7, T-MOV-7c, T-ENC-10d |
| MOV-11 | 3 | T-MOV-7 |
| MOV-12 | 3 | T-MOV-7, T-MOV-8, T-MOV-13 |
| MOV-13 | 2 | T-HOU-1, T-HOU-2, T-HOU-4 |
| SIL-1 | 1 | T-SIL-1, T-OWN-1 |
| SIL-2 | 1 | T-SIL-1 |
| SIL-3 | 1 | T-SIL-1 |
| SIL-4 | 1 | T-SIL-2, T-SIL-3 |
| SIL-5 | 3 | T-DRK-3 |
| SIL-6 | 1 | T-SIL-4 |
| SIL-7 | 1 | T-SIL-4 |
| SIL-8 | 1 | T-SIL-5 |
| SIL-9 | 1 | T-SIL-3, T-SIL-6 |
| SIL-10 | 1 | T-SIL-7 |
| SIL-11 | 1 | T-SIL-8 |
| SIL-12 | 1 | T-SIL-9 |
| SIL-13 | 1 | T-SIL-10, T-VIL-1 |
| SIL-14 | 1 | T-SIL-11 |
| SIL-15 | 2 | T-FIG-8 |
| SIL-16 | 1 | T-SIL-12 |
| SIL-17 | 2 | T-FIG-10 |
| SIL-18 | 1 | T-SIL-11, T-WHI-3 |
| WHI-1 | 1 | T-WHI-1, T-OWN-1 |
| WHI-2 | 1 | T-SIL-9, T-WHI-1 |
| WHI-3 | 1 | T-WHI-7, T-OWN-4 |
| WHI-4 | 1 | T-WHI-5 |
| WHI-5 | 1 | T-WHI-2, T-WHI-3 |
| WHI-6 | 1 | T-WHI-3 |
| WHI-7 | 1 | T-WHI-5 |
| WHI-8 | 1 | T-WHI-5 |
| WHI-9 | 1 | T-WHI-6 |
| WHI-10 | 1 | T-WHI-6 |
| WHI-11 | 1 | T-WHI-4 |
| WHI-12 | 1 | T-WHI-8, T-OWN-4 |
| FIG-1 | 2 | T-FIG-9 |
| FIG-2 | 2 | T-FIG-1 |
| FIG-3 | 2 | T-FIG-1 |
| FIG-4 | 2 | T-FIG-2 |
| FIG-5 | 2 | T-FIG-3, T-OWN-5 |
| FIG-6 | 2 | T-FIG-4, T-FIG-16, T-FIG-17, T-FIG-18 |
| FIG-7 | 2 | T-FIG-5 |
| FIG-8 | 2 | T-FIG-6 |
| FIG-9 | 2 | T-FIG-3, T-FIG-13 |
| FIG-10 | 2 | T-FIG-7 |
| FIG-12 | 2 | T-FIG-3, T-FIG-13 |
| FIG-13 | 2 | T-FIG-3, T-FIG-13, T-OWN-6 |
| FIG-14 | 2 | T-FIG-3, T-FIG-14, T-FIG-16, T-OWN-7 |
| FIG-15 | 2 | T-FIG-15, T-OWN-7 |
| FIG-16 | 2 | T-FIG-16 |
| FIG-11 | 4a | T-FIG-17, T-HOM-8 |
| DOG-1 | 2 | T-DOG-1, T-DOG-17 |
| DOG-2 | 2 | T-DOG-2, T-DOG-12, T-OWN-6 |
| DOG-3 | 2 | T-DOG-3, T-OWN-5 |
| DOG-4 | 2 | T-DOG-4, T-DOG-11 |
| DOG-5 | 2 | T-DOG-5 |
| DOG-6 | 2 | T-DOG-6 |
| DOG-7 | 2 | T-DOG-6, T-DOG-13, T-OWN-7 |
| DOG-8 | 2 | T-DOG-3 |
| DOG-9 | 2 | T-DOG-7 |
| DOG-10 | 3 | T-MOV-8 |
| DOG-11 | 2 | T-DOG-14, T-OWN-7 |
| DOG-12 | 2 | T-DOG-15 |
| VIL-1 | 3 | T-VIL-1 |
| VIL-2 | 3 | T-VIL-7, T-VIL-10 |
| VIL-3 | 3 | T-VIL-2 |
| VIL-4 | 3 | T-VIL-3, T-OWN-8 |
| VIL-5 | 3 | T-VIL-4 |
| VIL-6 | 3 | T-VIL-5 |
| VIL-7 | 3 | T-VIL-5 |
| VIL-8 | 3 | T-VIL-6 |
| VIL-9 | 3 | T-VIL-7 |
| VIL-10 | 3 | T-VIL-8 |
| VIL-11 | 3 | T-VRS-1, T-VIL-10, T-OWN-8 |
| VIL-12 | 3 | T-VRS-1, T-VIL-3 |
| VIL-13 | 3 | T-VIL-3 |
| VIL-14 | 3 | T-OWN-8 |
| DRK-1 | 3 | T-DRK-1 |
| DRK-2 | 3 | T-DRK-2 |
| DRK-3 | 3 | T-DRK-2, T-OWN-8 |
| DRK-4 | 3 | T-DRK-2 |
| DRK-5 | 3 | T-DRK-1 |
| DRK-6 | 3 | T-DRK-3, T-OWN-8 |
| DRK-7 | 3 | T-VIL-4 |
| ENC-1 | 4a | T-ENC-11, T-ENC-12, T-ENC-14 |
| ENC-2 | 1 | T-SIL-8, T-ENC-14, T-CAN-4 |
| ENC-3 | 1 | T-ENC-1 |
| ENC-4 | 1 | T-ENC-2 |
| ENC-5 | 4a | T-ENC-5, T-HOU-5, T-SEE-8 |
| ENC-6 | 4a | T-ENC-6, T-SEE-8 |
| ENC-7 | 4b | T-ENC-13, T-SEE-11 |
| ENC-8 | 4a | T-ENC-10, T-ENC-10b, T-ENC-10c, T-ENC-10d, T-ENC-10e, T-SEE-8 |
| ENC-9 | 4a | T-CAN-1, T-CAN-2, T-CAN-3, T-SEE-8, T-CAN-4 |
| ENC-10 | 4b | T-ENC-13, T-SEE-9, T-SEE-11, T-SEE-9b, T-ENC-10f |
| ENC-11 | 4a | T-ENC-11 |
| ENC-12 | 2 | T-ENC-3 |
| ENC-13 | 3 | T-ENC-9 |
| ENC-14 | 2 | T-ENC-8 |
| ENC-15 | 4b | T-FND-1, T-FND-2 |
| ENC-16 | 4b | T-ENC-16, T-ENC-16d |
| ENC-17 | 4b | T-ENC-17 |
| TRE-1 | 4b | T-TRE-1, T-TRE-8 |
| TRE-2 | 4b | T-TRE-2 |
| TRE-3 | 4b | T-TRE-1, T-TRE-3, T-TRE-8 |
| TRE-4 | 4b | T-TRE-3, T-TRE-8 |
| TRE-5 | 4b | T-TRE-4, T-TRE-5, T-TRE-5c, T-TRE-6, T-TRE-8 |
| TRE-6 | 4b | T-TRE-6 |
| TRE-7 | 4b | T-TRE-7 |
| HOM-1 | 4a | T-HOM-1, T-HOM-2, T-HOM-6, T-SEE-8, T-OWN-6, T-HOM-8 |
| HOM-2 | 4a | T-HOM-3, T-HOM-7 |
| HOM-3 | 4a | T-HOM-5, T-HOM-6 |
| HOM-4 | 4a | T-HOM-1, T-HOM-9 |
| HOM-5 | 4a | T-HOM-5 |
| HOM-6 | 4a | T-HOM-10 |
| HOM-7 | 1 | T-HOM-1 |
| HOM-8 | 4a | T-SEE-8 |
| HOM-9 | 4b | T-HOM-11 |
| PTS-1 | 3 | T-PTS-1 |
| PTS-2 | 3 | T-PTS-1 |
| PTS-3 | 4 | T-PTS-2, T-SAV-4 |
| SND-1 | 1 | T-WHI-7, T-SND-2 |
| SND-2 | 1 | T-SND-1, T-OWN-4 |
| SND-3 | 4 | T-SND-3, T-SEE-11 |
| SND-4 | 4 | T-SND-3 |
| SND-5 | 4 | T-SND-3 |
| SND-6 | 4 | T-SND-4 |
| SND-7 | 1–4 | T-SND-2, T-SND-4 |
| SND-8 | 1 | T-SND-1, T-OWN-4 |
| SND-9 | 4b | T-SND-9, T-SND-9b |
| SEE-1 | 1 | T-SEE-1, T-SEE-6 |
| SEE-2 | 1 | T-SEE-1, T-OWN-2 |
| SEE-3 | 1 | T-SEE-2, T-OWN-2 |
| SEE-4 | 1 | T-SEE-3, T-FIG-9 |
| SEE-5 | 1 | T-SEE-4, T-SEE-9, T-SEE-9b |
| SEE-6 | 1 | T-SEE-5 |
| SEE-7 | 4 | T-SEE-6, T-WHI-7b |
| SEE-8 | 2 | T-SEE-8, T-SEE-8a to h |
| SEE-9 | 4b | T-SEE-10 |
| SEE-10 | 4b | T-SEE-11 |
| CTL-1 | 1 | T-SEE-3, T-CTL-1, T-OWN-3 |
| CTL-2 | 2 | T-FIG-9 |
| CTL-3 | 1 | T-SEE-3, T-CTL-1 |
| CTL-4 | 1 | T-GEN-5 |
| CTL-5 | 4 | T-VIL-7, T-SEE-6, T-SAV-4, T-SEE-11 |
| CTL-6 | 1 | T-CTL-2 |
| CTL-7 | 1 | T-CTL-3 |
| CTL-8 | 1 | T-CTL-1 |
| CTL-9 | 1 | T-CTL-5 |
| SAV-1 | 4 | T-SAV-1, T-SAV-4 |
| SAV-2 | 4 | T-SAV-2, T-SAV-4 |
| SAV-3 | 4 | T-SAV-2, T-SAV-4 |
| SAV-4 | 4 | T-SAV-3, T-SAV-4 |
| SAV-5 | 4 | T-SAV-1, T-SAV-4 |
| DIF-1 | 1 | T-SIL-2 |
| DIF-2 | 1 | T-JRN-6 |
| DIF-3 | 2 | T-FIG-1 |
| DIF-4 | 4 | T-HOM-2 |
| ART-1 | 1 | T-ART-1 |
| ART-2 | 1 | T-ART-1 |
| ART-3 | 1 | T-ART-1 |
| ART-4 | 1 | T-SIL-12 |
| ART-5 | 4 | T-ART-2 |
| ART-6 | 2 | T-ART-6, T-OWN-6 |
| TEC-1 | 1 | T-TEC-1, T-TEC-5 |
| TEC-2 | 1 | T-TEC-2 |
| TEC-3 | 1 | T-TEC-2 |
| TEC-4 | 1 | T-TEC-3 |
| TEC-5 | 1 | T-TEC-4 |
| EXT-1 | 5 | T-EXT-1 |
| EXT-2 | 5 | T-EXT-2 |
| EXT-4 | 5 | T-EXT-4 |
| EXT-5 | 5 | T-EXT-5 |
