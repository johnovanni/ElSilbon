# El Silbón: requirements

Date: 2026-12-14. Taken from the [approved design](superpowers/specs/2026-12-14-el-silbon-design.md).
Test cases are in [test-cases.md](test-cases.md).

**How to read this:** each rule has a number, such as WHI-3. **Stage** is when it is built. **[Owner]** marks a rule the owner
asked for. Distances are in meters, speeds in meters per second (m/s). Where Easy and Hard differ, see DIF.

| Stage | What it is |
|---|---|
| 1 | The night road |
| 2 | Fighting back |
| 3 | Villages and rides |
| 4 | The whole tale |
| 5 | Extras, each can be dropped |

## GEN: the game as a whole

| No. | Requirement | Stage |
|---|---|---|
| GEN-1 | The game is first-person. The player is Juan Hilario. **[Owner]** | 1 |
| GEN-2 | It is written in object-oriented C#, using the Godot engine. **[Owner]** | 1 |
| GEN-3 | All rules are in `ElSilbon.Core`, which doesn't depend on Godot. | 1 |
| GEN-4 | All chance comes from one seed. The same seed and the same key presses give exactly the same game. | 1 |
| GEN-5 | Every number in the rules is in one place, `GameBalance`. The shapes of roads and the spacing of plants are with the code that makes them. | 1 |
| GEN-6 | Reaching home finishes the game. **[Owner]** | 1 |
| GEN-7 | No gore. Dogs and horses are never hurt. | 2 |
| GEN-8 | A game that reaches home takes about 20–30 real minutes. | 4 |

## JRN: the journey

| No. | Requirement | Stage |
|---|---|---|
| JRN-1 | The map is made new each game from a seed, which can be typed in to play the same map again. | 1 |
| JRN-2 | A full map has a starting village, 4 more villages and home, joined by 5 stretches with a main road of about 7 km in total. | 3 |
| JRN-3 | Each stretch has a main road of about 1.4 km and a dark trail of about 1 km, with a sign at the fork saying which is which. | 1 |
| JRN-4 | On the trail the view is shorter, there is more to find, and El Silbón starts 300 m away instead of 450 m. | 1 |
| JRN-5 | The player can leave the road anywhere and walk through the jungle. **[Owner]** | 1 |
| JRN-6 | Tree trunks stop the player. Bushes slow them to jungle speed. Deep water stops them too, once there are rivers (stage 4). | 1 |
| JRN-7 | Bushes grow along both sides of the road. **[Owner]** | 1 |
| JRN-8 | *(Dropped in stage 4a.)* Rivers with bridges became the caño, a creek across one stretch: see ENC-9. | 4a |
| JRN-9 | The night runs from 7:00 PM to 5:30 AM in about 35 real minutes. The clock stops on pause and shop screens, but not while the map is open. | 1 |
| JRN-10 | If dawn comes before home, the journey fails with "He reached your house first." | 1 |
| JRN-11 | The distance home and an arrow toward it are always on screen. | 1 |
| JRN-12 | The map shows roads, trails, villages and home, but not El Silbón. It stops nothing: he comes on, whistles and is seen through it, and the player can walk. **[Owner, 2026-12-15]** | 1 |
| JRN-13 | The player can't walk off the edge of the world. Jungle too thick to enter closes it off, and the screen says so. | 1 |

## MOV: walking, running and rides

| No. | Requirement | Stage |
|---|---|---|
| MOV-1 | Walking is 4 m/s, or 2.5 in jungle. | 1 |
| MOV-2 | Running is 7 m/s, or 5.5 in jungle. It lasts 15 seconds and takes 15 seconds of not running to recover. | 1 |
| MOV-3 | With drunkenness of 30 or more, running lasts only 10 seconds. From 50 he weaves when he walks, and sways now and then while he hides: the leaves rustle, the screen says so, and he must stand still again. From 70 he may stumble when he runs, and is down for 2 seconds. | 3 |
| MOV-4 | On a road, steering gently helps to follow it when no turn key is held. | 1 |
| MOV-5 | Horse: 10 m/s, or 6 in jungle. Free, in about half the villages, for one stretch. Then it goes home, and can be had there again. Nobody can hide on it. **[Owner]** | 3 |
| MOV-6 | The horse turns its ears toward El Silbón within 250 m, and the screen says where. Within 60 m it goes no nearer to him, and says so. It throws the rider if he gets within 25 m, then runs to the next village and can be ridden again from there. | 3 |
| MOV-7 | Mule: 6.5 m/s, or 4 in jungle, 10 reales, in nearly half the villages, for two stretches. It throws nobody. **[Owner: instead of a motorcycle]** | 3 |
| MOV-8 | Within 60 m of El Silbón a mule takes no step, and the screen says so. It walks on when he is 80 m away. Juan can always get off. | 3 |
| MOV-9 | A river runs beside the whole way, on the side away from the road, past every village. Nobody crosses it on foot, and the screen says why. El Silbón never goes onto or over it. | 3 |
| MOV-10 | River boat (*bongo*): 7 m/s, 8 reales, one village onward, every 60 night minutes, not on the last stretch. It takes the bends of the river gradually. On about half the trips it runs onto a sandbank for 30 seconds; the screen counts them. **[Owner: instead of a bus]** | 3 |
| MOV-11 | El Silbón can't reach anybody in the boat, moving or stuck. | 3 |
| MOV-12 | The player can get off a ride anywhere with E. A horse or a mule waits there. The boat puts him ashore on the near bank and goes on without him. | 3 |
| MOV-13 | Nobody, Juan or dog, walks through a house. At a slant he slides along the wall, and dogs go round. | 2 |

## SIL: El Silbón

| No. | Requirement | Stage |
|---|---|---|
| SIL-1 | El Silbón pursues the player at times during the journey. **[Owner]** | 1 |
| SIL-2 | More than 400 m away he wanders, drifting toward the player. | 1 |
| SIL-3 | Between 120 and 400 m he stalks at 3.5 m/s. | 1 |
| SIL-4 | Within 120 m he hunts. He starts at 5 m/s and gains 0.1 m/s each second, up to 8. In jungle he goes at 80% of that. | 1 |
| SIL-5 | Drunkenness widens the hunting distance evenly, from 120 m when sober to 240 m at 100. | 3 |
| SIL-6 | When the player is in jungle, the hunting distance is halved. | 1 |
| SIL-7 | Standing still for a second with a bush within 4 m hides the player, and the screen says HIDDEN. Until then it says "IN THE BUSHES: STAND STILL TO HIDE" or "NO BUSHES HERE: GO FARTHER IN", when he is near or the player has stopped. | 1 |
| SIL-8 | HIDDEN means hidden, however near he is. **[Owner, 2026-12-15]** He comes to look, stops 10 m away, gives up after 12 seconds and goes back to about 200 m. He can't hunt for 50 seconds, and his speed starts over. If the player walks while he looks, the hunt goes on. | 1 |
| SIL-9 | A hunt ends only when the player hides, reaches a village, rides away, drives him off, or gets 80 m beyond the hunting distance. | 1 |
| SIL-10 | Left more than 400 m behind for 20 seconds, he can appear ahead of the player, but never nearer than 300 m and never in view. | 1 |
| SIL-11 | He never hunts in the first 60 seconds after the player leaves a village, and backs away if the player comes within 130 m. | 1 |
| SIL-12 | He always passes through every whistle step on his way in. | 1 |
| SIL-13 | He stops 60 m from a village's lamps. Villages are safe. **[Owner]** | 1 |
| SIL-14 | Within 3 m he takes hold and the fight starts. In stage 1, before there are fights, the player is captured. | 1 |
| SIL-15 | Driven off, he is moved at least 500 m away and stays gone for 2 minutes. | 2 |
| SIL-16 | He is tall and thin with a wide hat and a bag of bones, drawn as a plain black shape. | 1 |
| SIL-17 | When he captures the player he kills him and puts his bones in his bag **[Owner]**, told as a dark silhouette scene with no blood. | 2 |
| SIL-18 | Capture is never sudden. Within 15 m the screen says "HE IS REACHING FOR YOU!". When he catches the player, the view turns round to him, wherever he came from, with the words "HE HAS YOU", and then goes dark before the last page. **[Owner, 2026-12-15]** | 1 |

## WHI: the whistle

| No. | Requirement | Stage |
|---|---|---|
| WHI-1 | The closer he is, the quieter the whistle. **[Owner]** | 1 |
| WHI-2 | Over 400 m: no whistle. Over 250 to 400: loud. Over 120 to 250: medium. 40 to 120: faint. Under 40: silence. | 1 |
| WHI-3 | The whistle is the seven notes do, re, mi, fa, sol, la, si, rising. | 1 |
| WHI-4 | Seven notes are drawn rising from his direction: large when loud, medium, then small when faint. If he is behind, they appear at the bottom edge. | 1 |
| WHI-5 | A caption gives loudness and direction in words, such as "WHISTLE: faint, behind you". | 1 |
| WHI-6 | Under 40 m the caption says "THE WHISTLE HAS STOPPED. RUN, HIDE OR FIGHT!" and "Last heard: behind you.", which stays true when the player turns. To a hidden player it says "HE IS LOOKING FOR YOU. DON'T MOVE!" and where he is. | 1 |
| WHI-7 | The danger band is wide and bright when he is far, thin and dim as he nears, dark and still under 40 m, and absent over 400 m. It is strongest on his side. | 1 |
| WHI-8 | Under 40 m the picture loses most of its color. | 1 |
| WHI-9 | "Quiet means close" is on screen all night. | 1 |
| WHI-10 | The caption's words never shrink or fade. | 1 |
| WHI-11 | On Easy the caption also says "He is far away", "He is coming closer" or "He is NEAR". | 1 |
| WHI-12 | He whistles rarely when far away, and more often and faster as he nears: every 45 seconds at 400 m, 30 at 250, 10 at 120 and 3 at 40. A tune comes within 8 seconds of his coming a step nearer. **[Owner, 2026-12-15]** | 1 |

## FIG: the fight

| No. | Requirement | Stage |
|---|---|---|
| FIG-1 | Two large bars show his grip, from 0 to 100, and his courage, from 100 to 0. | 2 |
| FIG-2 | Grip rises by itself, 3 per second on Normal (Easy 2, Hard 5). Each attack that comes through raises it by 17 (16, 26), and he takes heart: +5 courage. At grip 100 the player is captured. At courage 0 he is driven off. | 2 |
| FIG-3 | Courage comes back at 2 per second when nothing has hurt him for 2.5 seconds. | 2 |
| FIG-4 | Bare hands: pushing his hand away costs him 1 grip and 1 courage. It only wins time. | 2 |
| FIG-5 | Whip: each hand struck away in time costs him 7 grip and 10 courage. **[Owner]** | 2 |
| FIG-6 | Garrocha, the long pole of the cattlemen: 10 grip and 18 courage in a fight, and in the open it reaches 8 m, where the whip reaches 5, and pushes him back 5 m. He must gather speed again, but it never drives him off by itself. It splinters after 8 blows. In a fight the screen says that it is in hand and which keys strike with it, apart from the other keys; a hit names it, and a miss is drawn as the pole **[Owner, 2026-12-31]**. Rare, found beside the dark trail. **[Owner: instead of the cat-o'-nine-tails]** | 2 |
| FIG-7 | Chili: grip −20, courage −3, and he is blind for 4 seconds: his hands are slow in a fight, and in the open he stands still. One use each, at most 5 carried. | 2 |
| FIG-8 | Before he takes hold, the whip (Space) reaches 5 m and costs him 3 courage; it gives a hidden player away. Chili reaches 12 m and doesn't. | 2 |
| FIG-9 | One press is one blow, however long the key is held. Keys pressed for walking just as he takes hold do nothing. | 2 |
| FIG-10 | Skill decides the fight, not help alone **[Owner, 2026-12-15]**. With the whip only, Easy turns at about 65 right answers in 100, Normal at 70 and Hard at 80. Hammering keys wins under 5 in 100 alone, and at most 4 in 10 with three dogs and two chilies. Bare hands never win. Chili and dogs alone never win a fight, but three brave dogs sent early can drive him off before it begins. | 2 |
| FIG-13 | His hands reach from the left or the right, never more than three times running from the same side. What must be answered lights up and grows, and the screen names the answer with its arrow and keys. A hand takes 1.1 seconds on Normal (Easy 1.35, Hard 0.95), down to three quarters of that as his courage fails, but never under 0.7. **[Owner, 2026-12-15]** | 2 |
| FIG-14 | He varies his attacks **[Owner, 2026-12-16]**: one hand (strike that side), his bag of bones at head height (duck), both hands (push him back). New kinds come one by one over the night, the first time with half as much time again. On Hard all come from the start. Sometimes one attack follows another at once. | 2 |
| FIG-15 | A hand that stays dark is a trick and goes back by itself. The first is explained. | 2 |
| FIG-16 | Each time he is driven off he comes back quicker: 7% on Normal, 5% on Easy, 10% on Hard. The screen says so. | 2 |
| FIG-12 | ← or A, → or D, ↓ or S, ↑ or W, or a click in that direction from the middle. The wrong answer, or too late, and the attack comes through. An answer to nothing, or to a trick, costs 7 grip. Each is said in words. | 2 |
| FIG-11 | One rescue a night: if the player has danced that night, the first time he would be captured on the road, musicians coming home from a joropo find them and he flees, as if driven off, with no points for it. Juan keeps his points and loses whip, garrocha and chili. Never at home. The dance offers "up to +300, and friends among musicians". | 4a |

## DOG: dogs

| No. | Requirement | Stage |
|---|---|---|
| DOG-1 | Dogs are found along the way and in villages. An arepa makes one a friend. Up to three follow. **[Owner]** | 2 |
| DOG-2 | Within 200 m of him they growl, with a caption, stop in front of the player and point at him with their noses. While the player walks they run ahead and point again. The picture shows the true direction from any side. | 2 |
| DOG-3 | They attack when sent with F, within 40 m or in a fight. The screen says when they can be sent. **[Owner]** | 2 |
| DOG-4 | Each attacking dog takes 3 courage per second, for 6–12 seconds; in a fight 2 courage and 2 grip. The first to bite hangs on to one of his arms, and whatever he does with it takes 1.8 times as long. Three brave dogs sent early can drive him off alone, but rarely. **[Owner]** | 2 |
| DOG-5 | Sometimes a dog runs off instead. Its courage is 40–90%, plus 10% for each other dog. **[Owner]** | 2 |
| DOG-6 | A dog that runs off comes back in 1–2 minutes or waits at the next village. | 2 |
| DOG-7 | A dog that has attacked is tired and won't attack again until it has rested: 40 seconds while the player stands still, or in a village. Walking on keeps what it has rested. The screen shows each as READY, TIRED or how far it has rested. **[Owner, 2026-12-16]** | 2 |
| DOG-11 | A tired dog keeps up with a runner for 6 seconds. Then it stays behind under a soft light, and finds the player again in 1–2 minutes, rested. Whoever goes back, or stops beside it, has it back at once. The screen warns first. **[Owner, 2026-12-16]** | 2 |
| DOG-12 | One message names all the dogs that are tired, or have stayed behind, or have rested. It doesn't come in the middle of a fight, and tells the player to stand still only when he is gone or far away. **[Owner, 2026-12-16]** | 2 |
| DOG-8 | While a dog attacks him in the open he stands still, and the caption says "A DOG HOLDS HIM! RUN OR HIDE!" | 2 |
| DOG-9 | Tureco, a rare black dog, never runs off and counts double. He tires like the others. | 2 |
| DOG-10 | Dogs run beside a horse or a mule, and sit in the boat with Juan, where tired ones rest. | 3 |

## VIL: villages

| No. | Requirement | Stage |
|---|---|---|
| VIL-1 | The player can stop in villages, safe from El Silbón, and dance, sing, eat, drink and shop. **[Owner]** | 3 |
| VIL-2 | A village is a painted scene with large labeled choices. Each shows its cost in minutes and money, and why it can't be had. It opens with E, never by itself, except at the start. | 3 |
| VIL-3 | The game opens in a full village that always sells a whip. The player has 40 reales and no weapon. | 3 |
| VIL-4 | The host offers a cup on the first visit to every village, also in the first. Juan drinks it, eats first and then drinks it, or declines with a verse (VIL-11). If the verse fails, they laugh kindly and he gets the cup. **Drink never gives points.** **[Owner]** | 3 |
| VIL-5 | Dancing the joropo takes 40 minutes, once per village, for up to 300 points, in a timing game played by eye: 12 arrows in threes, 25 points for each that is just in time (0.13 s) and 15 for each nearly so (0.3 s). | 3 |
| VIL-6 | Food takes 15 minutes and 2 reales, once in each village. It makes nobody sober, but every cup there is half as strong afterward. | 3 |
| VIL-7 | The shop sells chili for 3, a whip for 15 and arepas for 2 reales. | 3 |
| VIL-8 | Points from dancing and verses are carried, shown as "CARRYING 750". They are kept on reaching the next village's lamps or when the home door opens, and lost on capture or at dawn. | 3 |
| VIL-9 | Before every choice the screen shows the points to be carried, the drunkenness, the time and the money afterward. It always shows how long it is until dawn and about how long the way home takes on foot. | 3 |
| VIL-10 | A cup in every village can be survived. Drinking on nearly always ends badly, as the legend warns. | 3 |
| VIL-11 | Verses (*contrapunteo*): once per village, 25 minutes, three rounds, 100 points each. The singer sings two lines; the player chooses the two that rhyme and make sense. No time limit. All in Spanish with English beside it. | 3 |
| VIL-12 | With drunkenness of 30 or more the wrong answers come nearer, and from 50 there is one more of them. The cup also comes round again after every dance and song. | 3 |
| VIL-13 | At 85 the host pours no more, says so, and offers a hammock. An hour in it takes 10 points of drunkenness away. From 70 nobody puts Juan on a horse, a mule or a boat until he has slept. | 3 |
| VIL-14 | The villagers are good hosts and proper company. Nobody but Juan is drunk. Everybody is an individual, dressed as `culture.md` documents. **[Owner]** | 3 |

## DRK: drunkenness

| No. | Requirement | Stage |
|---|---|---|
| DRK-1 | Drunkenness runs from 0 to 100. A cup is 20. It wears off by 10 in an hour of the night, and nothing but time helps. **[Owner: slowly]** | 3 |
| DRK-2 | It sways the view slowly, by about 4 degrees at most. | 3 |
| DRK-3 | It blurs the view **[Owner]**: 30–50 distant things soft, 50–70 the whole scene soft with halos, over 70 double vision. It changes gradually. | 3 |
| DRK-4 | Captions, notes, danger band, bars, buttons, map, and El Silbón and his lit hands in a fight always stay sharp. | 3 |
| DRK-5 | At 100 he passes out, and 90 minutes are lost. | 3 |
| DRK-6 | El Silbón grows with it, evenly from 0 to 100: from 3.5 to 6 m tall, up to 15% faster, his attacks tighten his grip up to half as much again, and in a fight he fills more of the screen. Even so a horse always outruns him, and what must be answered stays as clear. **[Owner]** | 3 |
| DRK-7 | From 50, everything in a village takes half again as long, and dance steps must be more exact. | 3 |

## ENC: encounters

| No. | Requirement | Stage |
|---|---|---|
| ENC-1 | Each stretch has one planned encounter (met by someone walking the way: each at least 160 times in 440 nights), with a form for the road and one for the trail. A whole night deals five different ones of the eight: he stands in the road, the long straight, the empty house, the lost dog, the musicians, the caño, the wrong whistle and the rainstorm. Shorter nights, for tests, keep the first two. | 4a |
| ENC-2 | Nothing threatens the player in the first 60 seconds after leaving a village. Encounters start after that minute; only the caño may be set up sooner, out of sight, since he can't hunt until the player has crossed. | 1, 4a |
| ENC-3 | He stands in the road: a tall shape far ahead, not moving. | 1 |
| ENC-4 | The long straight: 200 m of road with no bushes. The whistle starts behind, and for up to 75 seconds he gains on the player at 8 m/s until he hunts. | 1 |
| ENC-5 | The empty house: a dark hut by the road or the trail. He sits at its door counting the bones in his bag, one every 1.5 seconds, for 60 seconds. He looks up if the player walks within 25 m, runs within 60 m or strikes him. When he has gone, E takes what is inside: 2 chilies, 2 arepas or 6 to 9 reales. Nobody can walk into a hut. | 4a |
| ENC-6 | The lost dog: 50 to 80 m off the way, it whimpers every 6 seconds. Within 150 m the screen says so and from which side. It is brave, and when found it comes along like the others. | 4a |
| ENC-7 | The wrong whistle: while he comes from one side, a pauraque whistles on the other, every 8 seconds for 50 seconds. The screen names the bird and its side. It never whistles into his own tune, and falls silent once he is within 150 m. | 4b |
| ENC-8 | The musicians, with harp, cuatro, maracas and a lantern on a pole, greet the player in Spanish with English beside it and walk with them 200 m at 1.4 m/s. He stays 40 m from their light, and can't take hold within 15 m of them. Walking or riding with them, the player keeps their pace. With Shift the player goes on ahead, and the screen says so; 40 m away, their walk together is over. They also part where the way ends, and on the bank when the player takes a boat. Nobody says goodbye from afar. | 4a |
| ENC-9 | The caño: a creek across the way, too deep to wade. On the trail it is crossed by a log, on the road by stepping stones. He waits 12 m beyond the crossing and hunts once the player is on his side. Horses and mules ford the stones but won't walk the log. | 4a |
| ENC-10 | The rainstorm: 90 seconds in which the view shrinks to 130 m on the road and 85 m on the trail, with lightning every 9 to 18 seconds: a real bolt, most often where the player looks, that lights the sky once and fades; seen but not told in words, and thunder 2 to 4 seconds later, told on screen. The animals are quiet, and he comes nearer faster. Afterwards the toads call about twice as often for 5 minutes of play. | 4b |
| ENC-11 | The first encounter is a gentle one (the lost dog or the musicians) and the last a hard one (the long straight, the caño or the rainstorm). | 4a, 4b |
| ENC-12 | Chili bushes, lost dogs and the garrocha can be found on the way. **[Owner: defenses found]** | 2 |
| ENC-15 | What can be done comes before what can't. With a full bag, a chili bush never stands before the mule, the horse, the dog or the hut; the screen says once why nothing more fits. **[Owner, 2026-12-28]** | 4b |
| ENC-13 | Coins can be found on the way: on each stretch one purse by the road and two by the trail, of 2 to 5 reales. | 3 |
| ENC-14 | *(Ended with stage 3.)* Until there were shops, Juan started with a whip and 3 arepas from a friend. A short night for the tests still begins so. | 2 |
| ENC-16 | **[Owner, 2026-12-30]** Two or three times a night something moves fast far ahead. Sometimes it is he: he races round the player, out of sight, and darts across the road 75 to 105 m ahead. Then he runs off out of sight and hunts nobody for 20 seconds. | 4b |
| ENC-17 | The other times it is only a shadow with his shape, 42 to 72 m ahead, that slips between the plants. It changes nothing, and his whistle always comes from where he really is. | 4b |

## TRE: treasures

| No. | Requirement | Stage |
|---|---|---|
| TRE-1 | **[Owner, 2026-12-30]** Off each way of each stretch lies one treasure, under a bluish light: a jar of gold coins 25 to 60 m among the trees (1,000 points), or nearer, 9 to 18 m, a silver spur (300), a saint's medal (250) or a lost purse (200). | 4b |
| TRE-2 | Its points are carried, and safe in the next new village, whether the player knows by then what it is or not. | 4b |
| TRE-3 | **[Owner, 2026-12-30]** From DRUNK (50) up there are false lights as well, one by each way, each over what looks like a jar of gold. A sober player doesn't see them. | 4b |
| TRE-4 | Drunk, Juan can't tell. Whatever he finds stands apart from the points as "JUAN THINKS: … POINTS", twice what it would be worth. | 4b |
| TRE-5 | **[Owner, 2026-12-30]** With a clear head he sees what it is: the real becomes points, and the false is river stones, a rusty stirrup, corn husks, or a toad that hops away. In a village, whoever he pays tells him, or he learns it on leaving. The end of the night tells the rest. | 4b |
| TRE-6 | What he found and doesn't know yet is saved with the night. | 4b |
| TRE-7 | Once a night, near the first such light, the screen says what people say of it. | 4b |

## HOM: home

| No. | Requirement | Stage |
|---|---|---|
| HOM-1 | Within 250 m of home he hurries ahead to the door, whatever he was doing, and sits. When the player comes through the gate, 60 m away, he counts the bones, one each second: 50 on Easy, 40 on Normal, 35 on Hard. **[Owner, 2026-12-28]** He is seen throwing each bone into his bag, in the fight too, and the screen tells each number in Spanish and English and how many are left. | 4a, 4b |
| HOM-2 | Driven off before the count ends: the full home bonus, 3,000, and the minutes left. After it: 1,500 and the minutes left. The door opens and the night ends. Dawn at the door ends the night as dawn. | 4a |
| HOM-3 | His courage at home is 150. He doesn't go away, and each attack there takes a steady 1.7 seconds. Whoever comes within 13 m of the door, or hurts him from afar, he gets up and takes hold of. A weapon in hand there is never worse than bare hands. | 4a |
| HOM-4 | Juan's own two dogs, NEGRO (Blackie) and CANELA (Cinnamon), are there and attack him by themselves. They never run off, stop or tire. | 4a |
| HOM-5 | The home fight can always be won with bare hands: a player who answers rightly within 0.9 seconds wins on every difficulty, at any drunkenness and after any number of drive-offs. Hammering the keys or pressing nothing loses. | 4a |
| HOM-6 | A chili bush, with 2, grows by the fence, beside the road 20 m from the door. | 4a |
| HOM-7 | The results show the points, the hour and the route on the map. | 1 |
| HOM-8 | At the end, the screen shows Juan's mother in the lit doorway, with his dogs. How she looks is a guess, said so in culture.md. | 4a |
| HOM-9 | **[Owner, 2026-12-30]** At the door the middle of the screen is free, so that he, the house and the dogs are seen. One panel at the top holds his count and his courage; the row of keys and the help with hiding are away. | 4b |

## PTS: points

| No. | Requirement | Stage |
|---|---|---|
| PTS-1 | Village reached 250. Driven off 300, the first five times. Home 3,000, plus 5 for each night minute left. | 3 |
| PTS-2 | Not reaching home halves the total. | 3 |
| PTS-3 | The ten best scores are kept for each difficulty. A night is there once, with its best end. | 4b |

## SND: sounds

| No. | Requirement | Stage |
|---|---|---|
| SND-1 | Sound effects are made by our own program. Any can be replaced by a WAV file. | 1 |
| SND-2 | The whistle comes from his direction. Its loudness follows WHI-2, not the engine's own distance setting. | 1 |
| SND-3 | Jungle animals make sounds. **[Owner]** Cane toad, common potoo, pauraque, double-striped thick-knee, red howler and chachalaca, each at its right hours, with a caption that says from which side, and a picture on that side. | 4b |
| SND-4 | The howler calls in the last two hours before dawn, and the chachalaca only near dawn. | 4 |
| SND-5 | Animals fall silent within 150 m of El Silbón, with the caption "The frogs have gone quiet", and call again when he is 175 m away. None calls while he whistles. | 4b |
| SND-6 | Villages have a simple original harp tune, in three-four time. Its notes are seen rising from the harp as they sound. | 4b |
| SND-7 | Footsteps, hooves, the river, rain, thunder, dogs and whip have sounds, each added with its feature. | 1–4 |
| SND-8 | The whistle is soft even at its loudest. Loud, medium and faint are clearly different: each at least 6.5 decibels below the one before. Footsteps are softer than his faintest whistle. **[Owner, 2026-12-15]** | 1 |
| SND-9 | He counts aloud, at a hut, at Juan's door and with Juan's bones in his hands: no words, but whispers and grunts, seven of each by turns, on the seven notes of his whistle, two octaves lower, from where he sits. While he whistles he doesn't count, so that nothing covers the whistle. At a hut he is heard only where the number is on the screen. The volume of his whistle is that of his voice too. **[Owner, 2026-12-30]** | 4b |

## SEE: playing without hearing

| No. | Requirement | Stage |
|---|---|---|
| SEE-1 | Every sound that matters has a caption and something to see. No setting is needed to turn this on. | 1 |
| SEE-2 | With the sound off, the player gets every piece of information a hearing player gets. | 1 |
| SEE-3 | Text is at least 24 px high at 1920×1080, with a contrast of at least 4.5 to 1. Color is never the only sign. | 1 |
| SEE-4 | The controls that work right now are always listed on screen. | 1 |
| SEE-5 | Nothing flashes more than three times a second. | 1 |
| SEE-6 | Spanish words always have English beside them, except on road signs (SEE-10). | 1 |
| SEE-7 | Settings: four sound volumes, same sound in both ears, a whistle an octave lower, less sway, less blur, no lightning, and three sizes for the words about sounds. Each change is seen or heard at once. With all of them off or reduced, every warning is still on screen. | 4b |
| SEE-9 | **[Owner, 2026-12-28]** Within 120 m of him the night darkens a little, down to 80% of its light at 40 m. Words and whistle signs stay as bright as before. | 4b |
| SEE-10 | **[Owner, 2026-12-28]** Road signs are in Spanish only: CASA, CAMINO REAL, TROCHA OSCURA. The arrow and the screen's own words tell the rest. | 4b |
| SEE-8 | **[Owner, 2026-12-30]** One message is on screen at a time, and it stays long enough to read. What matters comes at once, and the news after it. News that has waited 9 seconds is dropped; what matters never is. A reply to a key shows at once. | 2, 4b |

## CTL: controls and screens

| No. | Requirement | Stage |
|---|---|---|
| CTL-1 | Arrow keys or WASD move and turn. The mouse also turns. Shift runs. | 1 |
| CTL-2 | E does the thing named on screen. Space strikes in the open; in a fight the four arrows, W A S D or a click answer him, and the mouse pointer is shown. 1 whip, 2 garrocha, 3 chili. F sends the dogs. | 2 |
| CTL-3 | M opens and closes the map. Esc closes an open map; otherwise it pauses. | 1 |
| CTL-4 | Screens: title, how to play, difficulty, play, map, pause, captured and home. | 1 |
| CTL-5 | Screens: village, fight, settings, the best nights, going back to a village, and "The legend and the art". | 4b |
| CTL-6 | If the player switches to another window, the game pauses and forgets any key held down. | 1 |
| CTL-7 | Text and panels stay readable and on screen at any window size from 1280×720 up. | 1 |
| CTL-8 | One click is enough. If the next scene takes time to make, the screen says so at once, and clicks made meanwhile do nothing. **[Owner, 2026-12-15]** | 1 |
| CTL-9 | Pressing Shift again and again, or holding it, never calls up Sticky Keys or Filter Keys while the player is in the game. Outside the game's window, and after it closes, those shortcuts are as the player had them. Someone who uses either help keeps it. **[Owner, 2026-12-15]** | 1 |

## SAV: saving

| No. | Requirement | Stage |
|---|---|---|
| SAV-1 | The game saves on arriving at each village and on leaving it. "Continue" on the title uses the latest save. A new night replaces the saved one only when it leaves its first village, and the screen says so. Coming home ends the saved night. | 4b |
| SAV-2 | After capture or dawn the player may go back to arriving at the last village, or an earlier one, for 1,000 points each time, never below zero and without debts for later. The screen shows the hour and the points left before the player chooses, and the results list how often and what it cost. | 4b |
| SAV-3 | Capture or dawn removes the save made on leaving. | 4b |
| SAV-4 | A damaged file is set aside, never deleted, and the game starts fresh and says so. If the disk refuses, the game goes on and says so. | 4b |
| SAV-5 | Settings, scores and the saved game are in `%AppData%\ElSilbon`. | 4b |

## DIF: difficulty

| No. | Requirement | Stage |
|---|---|---|
| DIF-1 | Hunting speed in m/s (start, gain per second, most): Easy 4.5, 0.05, 7.5. Normal 5, 0.1, 8. Hard 5.5, 0.15, 8.5. | 1 |
| DIF-2 | Night length in real minutes: Easy 45, Normal 35, Hard 30. | 1 |
| DIF-3 | Grip per second: Easy 7, Normal 10, Hard 12. | 2 |
| DIF-4 | Count at home in seconds: Easy 50, Normal 40, Hard 35. | 4 |

## ART: the look, the legend and credits

| No. | Requirement | Stage |
|---|---|---|
| ART-1 | Moonlit painted look **[Owner]**: painted plants standing in a 3D scene, blue brushed sky, moon, mist, fireflies. | 1 |
| ART-2 | Venezuelan art shapes the style **[Owner]**: patterned plants after Feliciano Carvallo, the blue sky after Armando Reverón, the danger band after Carlos Cruz-Diez and Jesús Soto. No work is copied. | 1 |
| ART-3 | All artwork is painted by our own code. | 1 |
| ART-4 | Yare devil masks and Ye'kuana basket designs are not used. | 1 |
| ART-5 | "About the legend and the art" credits the artists, lists the sources, says which parts are documented, guessed and invented, says that nobody from Venezuela has checked it yet, and shows Godot's license. | 4b |
| ART-6 | Houses are solid, with a light side and darker sides. Dogs are painted from nine directions and have a shadow. **[Owner, 2026-12-15]** | 2 |

## TEC: speed and checking

| No. | Requirement | Stage |
|---|---|---|
| TEC-1 | 60 frames per second at 1920×1080 on the owner's PC, and never below 30, with full jungle, mist and blur. Measured before the rest is built. | 1 |
| TEC-2 | `--snapshot <scene> <file>` saves the game's own picture as a PNG. No screen capture is used. | 1 |
| TEC-3 | A windowless run opens every screen and reports any error. | 1 |
| TEC-4 | A computer player runs hundreds of games in the tests. | 1 |
| TEC-5 | After a freeze or the PC sleeping, the game goes on from where it was. Time doesn't jump. | 1 |

## EXT: extras (stage 5)

| No. | Requirement | Stage |
|---|---|---|
| EXT-1 | Bolas criollas, a Venezuelan bowling game: 30 minutes, once per village, one aimed throw, up to 15 reales. | 5 |
| EXT-2 | The fireball: a light like a lamp down a false trail. Q insults it and it flees (+100 points). | 5 |
| EXT-4 | The jaguar's call: rare, at most once a game, never seen. | 5 |
| EXT-5 | Shallow river fords. | 5 |
