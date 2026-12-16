# El Silbón: design

Date: 2026-12-14. Status: revised after a game-design review (section 18) and then moved from WPF to the Godot engine, both
requested or approved by the owner. **Approved by the owner on 2026-12-14.**

**[Owner]** marks what the owner asked for or chose. Everything else is R. Claude's proposal, open to change.

![Sample of the look](../../mockups/moonlit-look.png)

## 1. What it is

A first-person Windows game **[Owner]**. It is night in the river forests near Guanarito, Venezuela, around 1970.
Juan Hilario **[Owner]** is on his way home from a party. He can walk, ride a horse or a motorcycle, or take the bus,
along jungle roads or straight through the jungle **[Owner]**. El Silbón, the Whistler, hunts him, and the quieter the
whistle, the closer he is **[Owner]**. Villages are safe, and partying in them scores points **[Owner]**. The game is
finished by reaching home **[Owner]**.

**Why:** for the fun of building and playing it together, with the folklore done right.

### Goals
- A spooky, funny, replayable trip of 20–30 minutes, different every time.
- One tempting question all night: *one more drink, or leave now?*
- A jungle worth looking at, in a style that owes something to Venezuelan art **[Owner]**.
- Fully playable with no sound at all.
- Object-oriented C#, with a design, requirements and test cases **[Owner]**. First asked for in WPF; moved to Godot for a
  better display **[Owner]**.

### Not in version 1
Gamepad, phone version, multiplayer, voices, story missions, installer, GitHub.

### What would make it a failure
- A player who can't hear is at a disadvantage.
- Death feels unfair: he appears from nowhere with no warning.
- Gore, or any harm to a dog or horse.
- The player has to remember controls or rules that are not on screen.

## 2. The legend: what is real and what is ours

| In the game | Where it comes from |
|---|---|
| Near whistle means far, far whistle means near | Traditional; told in most versions |
| He whistles do, re, mi, fa, sol, la, si | Traditional |
| Very tall, thin, wide hat, bag of bones | Traditional |
| He goes after drunkards and partygoers | Traditional |
| Dogs, chili and the whip drive him off | Traditional (the whip appears in fewer versions) |
| He sits by a house and counts bones | Traditional |
| Juan Hilario, a partygoer from Portuguesa who ignores a friend's warning | Traditional |
| Musicians coming from a party find him | Traditional; in the game they rescue him |
| Tureco, the dog that pursues El Silbón forever | In the version credited to Juan Liscano |
| Fireball that leads night travelers astray; insults drive it off, prayers draw it | Plains legend of the Bola de Fuego |
| Cat-o'-nine-tails | The owner's invention |
| Animals fall silent near him; jungle hides you; villages are safe; losing part of the prize if he finishes his count | Invented for the game |

Sources are mostly popular retellings and they disagree on details. An in-game page, "About the legend and the art",
says which parts are invented and lists the sources.

The plains (llanos) are mostly open grassland. The game stays in the forest that lines their rivers, which is where
"jungle" is accurate.

## 3. Approaches considered

| Approach | For | Against |
|---|---|---|
| **A. Godot engine with C# (chosen) [Owner]** | Real 3D space, so the player can turn and walk anywhere; mist, glow, blur and color draining built in; menus and directional sound built in; free | An engine to download and learn; different from the owner's other apps |
| B. Painted 2D layers in WPF | Same tools as Night Pursuit | Depth is imitated, so turning and leaving the road may look false; blur and mist are slow |
| C. MonoGame | Plain C# code, no engine | Menus, text and most effects must be written by hand |
| D. Glowing line art in WPF | Quickest; proven | Bushes are only outlines |

The moonlit painted look **[Owner]** is the same in all but D.

## 4. The look and Venezuelan art

Inspired by these, never copied from a particular work. The in-game page credits each one.

| Part of the picture | Inspiration |
|---|---|
| Plants, flowers, animals, villages: flat bright shapes filled with dots and leaf veins | Venezuelan naive painting, above all **Feliciano Carvallo**, who painted finely detailed jungles with animals. (The dots are our own touch) |
| Night sky, mist and distance: layered blue brushstrokes | **Armando Reverón**'s blue period (about 1919–1924), where a dominant blue adds mystery. (They are not night scenes as such) |
| Danger band across the top and around the edges: thin colored stripes | Kinetic art: **Carlos Cruz-Diez** and **Jesús Soto** |

- **The danger band** copies the whistle: wide and bright when he is far, thin and dim as he nears, dark and still when
  he is upon you. It is strongest on the side he is on. It moves slowly and never flickers.
- **El Silbón** is the one thing with no pattern: a plain black shape with pale bones in his bag.
- **Left out on purpose:** the Dancing Devils masks of Yare (a religious tradition from another region) and Ye'kuana
  basket designs (an indigenous people's own designs, not ours to reuse without knowing their meaning).
- **How it becomes 3D:** plants and people are flat paintings standing up in a real 3D scene, like a paper theater. Houses are solid, and dogs are painted from nine directions
  **[Owner, 2026-12-15]**.
  The ground, road and rivers are real surfaces. Mist drifts between the plants, and fireflies and lamps glow.
- All artwork is painted by our own code and saved as picture files in the project. No downloaded images.
- The sample picture above was drawn before the move to Godot. It shows the look to aim for, not what Godot has produced.

## 5. The journey

- **Map:** new each game, made from a number (seed) that can be typed in to replay a map. A winding main road of about
  7 km joins the starting village, 4 more villages and home. Two rivers, each with a road bridge
  and a log bridge on the trail.
- **Forks:** each of the five stretches between villages has at least one choice, with a sign saying what it is:

  | | Main road | Dark trail |
  |---|---|---|
  | Length | About 1.4 km | About 1 km |
  | View | Long, moonlit | Short, under the trees |
  | Things to find | Few | More, including the cat-o'-nine-tails |
  | El Silbón | Starts at his usual distance | Starts nearer (300 m) |
  | Bus | Yes | No |

- **The jungle is open:** the player can leave the road anywhere and walk between the plants **[Owner]**. Tree trunks
  and deep water block; bushes slow.
- **Night:** 7:00 PM to 5:30 AM, about 35 real minutes. The clock also runs in villages; each activity there costs a
  stated number of minutes. It stops on pause and shop screens, but not while the map is open.
- **Dawn before home:** the journey fails. "He reached your house first." The score is halved. Waiting in a village
  until morning is therefore not a way to win.
- **Finding the way:** "HOME 6.2 km" and an arrow are always on screen. The map shows road, trails and villages, not
  El Silbón.

### Getting around

| Way | Speed (m/s) | Good | Bad |
|---|---|---|---|
| Walking | 4 (2.5 in jungle) | Quiet; can go anywhere | Slow |
| Running | 7 (5.5 in jungle) | Buys time to hide | Tires after 15 s (10 s when drunkenness is over 60); recovers in 15 s of walking; he gets faster, you don't |
| Horse | 10 (6 in jungle) | Shies and turns its ears toward him within 250 m | Throws you if he gets within 25 m, then runs to the next village |
| Motorcycle | 18, road and trails only | Fastest | Engine hides the whistle, notes, caption and danger band for everyone ("ENGINE TOO LOUD TO HEAR"). The headlight still picks him out from 150 m, and a dog still warns; little fuel; draws him from farther |
| Bus | 14, road only | He can't catch it while it moves | Costs money; runs to a timetable; may break down once, for 45 s |

*(Changed on 2026-12-16, while building: the horse goes no nearer to him than 60 m, and the motorcycle's engine goes off when it stands for 3 seconds. See decisions D43 and D44.)*

Rides help with one stretch, never the whole way home:
- **Horse:** free, in about half the villages. It turns back for home at the next village.
- **Motorcycle:** 15 bolívares, in about a third of the villages, with fuel for about 2 km.
- **Bus:** 8 bolívares, one village onward, once every 60 minutes of night. It doesn't run the last stretch home.

The player can get off anywhere. Steering on a road gently helps to keep to it.

## 6. El Silbón

### What he does

| State | Behavior |
|---|---|
| Wandering | More than 400 m away; drifts toward the player |
| Stalking | 120–400 m; follows between the trees at 3.5 m/s |
| Hunting | Starts inside 120 m. Comes straight at 5 m/s and gains 0.1 m/s every second, up to 8. In jungle he goes at 80% of that |
| Grabbing | Within 3 m: the fight starts |
| Driven off | Moved at least 500 m away and gone for 2 minutes |

- **Drink attracts him.** The 120 m hunting distance grows to as much as 240 m when Juan is very drunk.
- **Jungle hides Juan.** Off the road the hunting distance is halved. Standing still among bushes hides him
  completely, and the screen says HIDDEN. El Silbón comes to look, stops 10 m away, gives up after 12 seconds and goes back to
  about 200 m. He can't hunt again for 50 seconds, and his speed starts over. *(Changed 2026-12-15 after the owner's first game.)*
- **He doesn't give up easily:** a hunt ends only when Juan hides, reaches a village, rides away, drives him off, or gets
  80 m beyond the distance where hunting starts.
- **Getting ahead of you:** if he is left more than 400 m behind he can reappear ahead, like a ghost, but never nearer
  than 300 m and never in view.
- **Fairness:** he never hunts in the first 60 seconds after a village. He always passes through every whistle step on
  his way in, so there is always a warning.
- **Getting away with no weapon:** running only buys time. By simulation on Normal, a player who alternates running and
  walking on the road is caught about 70 seconds after a hunt starts at 120 m, or 37 seconds if he was already at 40 m.
  That is time to reach bushes, a village or a ride. On Easy it is 111 and 74 seconds; on Hard, 53 and 25.
- **Village limits:** he stops 60 m from a village's lamps.

### The whistle

| Distance | Sound | Notes on screen | Danger band | Caption |
|---|---|---|---|---|
| Over 400 m | None | None | None | None; the animals are calling |
| 250–400 m | Loud | Seven large notes | Wide, bright | WHISTLE: loud, behind you |
| 120–250 m | Medium | Medium notes | Medium | WHISTLE: softer, behind you |
| 40–120 m | Faint | Small notes | Thin, dim | WHISTLE: faint, behind you |
| Under 40 m | Silence | None | Dark and still; the picture loses most of its color | THE WHISTLE HAS STOPPED. RUN, HIDE OR FIGHT! |

- **What you see does exactly what the sound does**, so the backwards rule works the same for a player who hears nothing.
- **Rare when far, quick when near** (added 2026-12-15 **[Owner]**)**:** a tune every 45 seconds at 400 m, 30 at 250, 10 at 120 and 3 at 40.
- **"Quiet means close"** stays on screen all night, so nobody has to remember it.
- **The caption's words never shrink or fade.** Only the notes and the band do.
- The notes rise from his direction, and the caption gives it in words (ahead, behind, left, right). If he is behind, they
  appear at the bottom edge. The last direction stays on the silent caption: "Last heard: behind you."
- On Easy the caption also explains: "He is far away", "He is coming closer", "He is NEAR".

### The fight

*(Changed on 2026-12-15 after the owner's first fights: his hands replace the swinging sack. See the plan `2026-12-15-stage-2b-hands-dogs-houses.md`.)*

He takes hold and the view fills with him. Two large bars show **his grip** and **his courage**. Grip rises slowly by itself. At 100 Juan is captured. When courage falls from
100 to 0, he is driven off. Courage comes back at 2 per second when nothing has hurt him for 2.5 seconds.

**His attacks** **[Owner, 2026-12-16]**. What must be answered lights up, grows as it comes, and is named on screen with its arrow:

| Attack | Answer |
|---|---|
| One hand, from the left or the right | Strike that side (← →) |
| His bag of bones, at head height | Duck (↓): −5 grip, −8 courage |
| Both hands | Push him back (↑): −10 grip, −8 courage |
| A hand that stays dark | A trick. Do nothing |

The wrong answer, or too late, and his grip tightens. New kinds come one by one over the night. The more frightened he is, the faster he attacks, and each time he is driven off he comes back a little quicker.

| | Easy | Normal | Hard |
|---|---|---|---|
| A hand takes | 1.35 s, later 1.0 | 1.1 s, later 0.8 | 0.95 s, later 0.7 |
| An attack that comes through (he also takes heart: +5 courage) | +16 grip | +17 | +26 |
| Grip by itself | +2 per s | +3 | +5 |

| Defense | Grip | Courage | Limits |
|---|---|---|---|
| Bare hands (always available) | −1 | −1 | Win time but not the fight |
| Whip **[Owner]** | −7 | −10 | For each hand struck away |
| Cat-o'-nine-tails **[Owner]** | −10 | −18 | Wears out after 8 strikes; rare, found off the road |
| Chili | −20 | −3 | Blinds him for 4 s: his hands are slow. One use each; carry up to 5 |
| Each attacking dog **[Owner]** | −2 per s | −2 per s | Until it stops or runs off. The first to bite hangs on to one arm and slows it |

The whip and chili also work before he grabs: whip to 5 m, chili to 12 m. There a lash costs him only 3 courage, and gives a hidden Juan away. Blinded in the open, he stands still.
While a dog is attacking him in the open he stands still and loses 3 courage per second, so Juan can get away.

**Capture:** El Silbón kills Juan and puts his bones in his bag **[Owner]**. It is told with a dark silhouette scene
and bones being counted. No blood.
**One rescue:** if Juan has danced at a party that night, musicians arrive the first time he would be captured. He
wakes at the roadside with all his points, but his whip, cat-o'-nine-tails and chili are gone. (At home he wakes by the fence.) It never happens twice.

### Dogs **[Owner]**

- Found along the roads and in villages. Feeding one an arepa makes it a friend. Up to three follow.
- **They warn:** within 200 m they growl, stop in front of Juan and point at him with their noses. While he walks they run ahead and point again. A caption says it too.
- **They attack and can drive him off** when sent with one key, within 40 m or in a fight. Sent early, they can drive him off before he reaches Juan.
- **Sometimes they run off:** each dog has a courage from 40% to 90%. When told or needing to attack, it either attacks
  or bolts. Every other dog present adds 10%. A dog that attacks stays 6–12 s.
- **They tire** **[Owner, 2026-12-16]**: a dog that has attacked still follows and warns, but won't attack again until it has rested. It rests while Juan stays in one place (40 seconds) or in a
  village. If he runs, a tired dog stays behind after 6 seconds, and finds him again in 1–2 minutes.
- A dog that bolts comes back in 1–2 minutes, or waits at the next village.
- Dogs are never hurt.
- **Tureco** is a rare black dog who never runs off and counts double. He tires like the others.
- With a horse they run alongside. On the bus they ride. One fits on the motorcycle; the others wait at the next village.

## 7. Villages

El Silbón can't enter **[Owner]**. The village is a painted scene with large labeled choices, not a place to walk around.

| Choice | Costs | Gives |
|---|---|---|
| Drink **[Owner]** | 20 min | 200, 250, 300, then 350 party points; +20 drunkenness. After four the village stops pouring |
| Dance the joropo **[Owner: party]** | 40 min, once per village | Up to 300 party points from a short timing game played by eye; makes musician friends, who can rescue you once |
| Eat an arepa, drink coffee | 15 min, 2 bolívares | −25 drunkenness |
| Shop | Money | Chili 3, whip 15, arepas for dogs 2 (bolívares) |
| Ride | Money for motorcycle and bus | Horse, motorcycle, or wait for the bus |

- **The game opens in the first village**, at the end of a party, with a friend's warning not to go tonight. It is a full
  village and always sells a whip. Juan starts with 40 bolívares and no weapon.
- **Party points are at risk.** Points from drinking and dancing are carried, shown as "CARRYING 750", and become yours
  only at the lamps of the next village, or when your own door opens. If he captures you, or dawn comes, they are gone.
- **One more drink?** The village screen shows what you would carry, how drunk you would be and the time it would be. By
  arithmetic, the fourth drink is worth it only if it raises the chance of capture by less than about 12 in 100. The
  computer player in the tests will show whether it really is a close call, and the numbers are tuned until it is.
- **Why not stay all night:** doing everything in all five villages costs more time than the night has, even on
  horseback all the way. Something must be skipped, and every drink makes the next stretch more dangerous.
- **Drunkenness** runs 0–100 and wears off about 1 point every 5 s while traveling. It sways the view slowly and draws El Silbón. At
  100 Juan falls asleep: 90 minutes lost and it returns to 50.
- **Drink blurs the view [Owner].** It changes gradually, and clears as the drink wears off or with food and coffee:

  | Drunkenness | What Juan sees |
  |---|---|
  | Under 30 | Clear |
  | 30–50 | Distant things go soft, so El Silbón is harder to pick out far ahead |
  | 50–70 | The whole scene is soft and the moon and lamps have halos |
  | Over 70 | Double vision: a second, faint picture drifts slowly beside the first |

  Only the scene blurs. Captions, notes, danger band, bars, buttons and the map always stay sharp, and so do El Silbón
  and his lit hands during a fight.

## 8. What happens on the road

**One planned encounter per stretch.** Each game deals five different ones from this list, so no stretch is empty and no two
games match. The first is gentle and the last is hard. Each comes at least 60 seconds after a village, with quiet road
before and after it. Between them El Silbón follows his own rules.

| Encounter | What happens |
|---|---|
| He stands in the road | A tall shape far ahead, not moving. Go round through the jungle, take the trail, or face him |
| The long straight | Open road with no bushes for 200 m, and the whistle starts behind you |
| The empty house | He sits at a dark house counting bones. Something useful is inside |
| The lost dog | Whimpering off the road, deep among the trees |
| The wrong whistle | The whistle seems to come from two sides. One is a bird, and the caption for that one says "a bird" |
| The musicians | They walk the other way and go back with you for 200 m. He stays away, but you go at their pace |
| The bridge | He waits at the far end. Cross and fight, use the log bridge, or draw him off and double back |
| Rainstorm | Shorter view, soft lightning, and the animals are quiet anyway, so their silence stops being a warning |

**Things to find:** chili bushes, coins, lost dogs, the cat-o'-nine-tails.

## 9. Home

El Silbón sits by the door, counting the bones in his bag. The count starts when Juan comes through the gate, 60 m away.
It runs for 50 seconds on Easy, 40 on Normal and 35 on Hard, as large numbers on screen and bones laid in a row.

- **Drive him off before the count ends** and the full home bonus is yours. If he finishes, the bonus is halved, and the
  fight goes on.
- Here he is stronger (courage 150), but Juan's own two dogs are at the house. They never bolt, stop or tire.
- **The fight can always be won**, even with no weapon, as long as Juan keeps struggling. By simulation that takes about 13
  seconds, or 27 from the gate at a walk. So the count punishes hesitating, not being unarmed.
- He doesn't leave the door, so Juan can back off and get ready. A chili bush grows by the fence, but the count doesn't wait.

Then the door opens: the results show the points, the hour and his route on the map.

### Points
Village reached 250; drinks and dancing as above, once carried safely to the next village; El Silbón driven off 300 (first
five times); home 3,000 (1,500 if he finishes his count), plus 5 for every minute left before dawn. Not reaching home halves the
total. Ten best scores are kept for each difficulty.

## 10. Sound

- Sound effects are made by the program, in the way Night Pursuit's are, and any of them can be replaced by
  dropping in a WAV file.
- The whistle, footsteps, hooves, engine, bus, rain, thunder, dogs, whip, and a simple original harp tune in villages.
- **Jungle animals [Owner]:** each has its own sound, a caption with a small picture, and the right hours:

  | Animal | When | Sound |
  |---|---|---|
  | Cane toad (sapo) | All night, more in damp weather | Long, low trill |
  | Common potoo (nictibio) | Deep night, in moonlight | About eight sad notes, falling and fading |
  | Pauraque, a nightjar (aguaitacamino) | Dusk, moonlight, dawn | A whistle ending on a long note. A false alarm: the caption says "a bird" |
  | Double-striped thick-knee (alcaraván) | Night, only near open grassland | Loud "kee-kee-kee" |
  | Jaguar (stage 5) | Rare, at most once a game, never seen | Hoarse, coughing grunts |
  | Red howler monkey (araguato) | The last two hours before dawn | Long, deep group roars |
  | Rufous-vented chachalaca (guacharaca) | Only near dawn | Low phrases answered by a high one |

  So the howlers and chachalacas also tell the player that dawn is near.
- **They fall silent within 150 m of El Silbón.** The caption says so: "The frogs have gone quiet."

## 11. Seeing instead of hearing

- Every sound that matters has a caption and something to see. No setting is needed to turn this on.
- Text is at least 24 px at 1920×1080, with strong contrast. Color is never the only sign.
- The controls that work right now are always listed on screen.
- Settings: sound volumes; same sound in both ears; lower whistle pitch; less sway; less blur; no lightning; caption size.
- Nothing flashes more than three times a second.
- Spanish words always have English beside them.

## 12. Controls

Arrow keys or WASD to move and turn; mouse also turns; Shift runs; E does the thing named on screen; Space strikes or
struggles; 1 whip, 2 cat-o'-nine-tails, 3 chili; F sends the dogs; M map; Esc pause.

Screens: title, how to play (one page), difficulty (Easy, Normal, Hard), play, map, village, fight, pause, settings,
capture, home, scores, about the legend and the art.

**Saving:** the game saves on arriving at each village and on leaving it. "Continue" uses the latest save.
**After capture or dawn** the player may go back to *arriving* at the last village, or at any earlier one, at a cost of 1,000
points each time (never below zero), or end the game there. Going back to arrival, not leaving, means there is always a
save with enough night left. The results list how many times this was used. Capture removes the save made on leaving, so
"Continue" can't be used to avoid the cost. Closing the game on the road goes back to leaving the last village, at no
cost; that is accepted.

| | Easy | Normal | Hard |
|---|---|---|---|
| Grip per second | 7 | 10 | 12 |
| Hunting speed (m/s): start, gain per second, most | 4.5, 0.05, 7.5 | 5, 0.1, 8 | 5.5, 0.15, 8.5 |
| Night, real minutes | 45 | 35 | 30 |
| Count at home, seconds | 50 | 40 | 35 |
| Whistle caption explains itself | Yes | No | No |

## 13. How it is built

C# with the **Godot** engine, .NET edition **[Owner]**. Project at `C:\repos\ElSilbon`, local git only.

| Project | Holds |
|---|---|
| `ElSilbon.Core` | All rules in plain C#. It knows nothing about Godot, so it is fully testable |
| `ElSilbon.Game` | The Godot project: the 3D scene, screens, input and sound. It shows what Core says and decides nothing |
| `ElSilbon.Core.Tests` | xUnit tests, run without Godot |

**Main classes in Core**
- `Game` runs fixed steps of 1/60 s and raises events (whistle changed, dog bolted, village reached).
- `Player`, `Silbon` (one class per state), `Dog`, `Inventory`, `GameClock`, `ScoreKeeper`.
- `Ride` with `OnFoot`, `Horse`, `Motorcycle`, `Bus`.
- `Defense` with `Struggle`, `Whip`, `CatONineTails`, `Chili`.
- `VillageActivity` with one class per choice. `Encounter` with one class per kind, dealt by `EncounterDeck`.
- `World` with `RoadNetwork`, `River`, `Village`, and `JungleGenerator`, which makes plants in squares around the
  player from the seed.
- `Fight`, `WhistleModel`, `AnimalChorus`. Chance always comes through one seeded source, so tests repeat exactly.
- Movement and bumping into things are worked out in Core, not by Godot's physics, so they can be tested too.
- All numbers in this design sit in one `GameBalance` file.

**Main classes in Game:** `JungleView`, `SilbonView`, `VillageView`, `FightView`, `HudView`, `CaptionView`, `SoundPlayer`,
`PlayerInput`. Each is a Godot node that draws or plays one thing.

**Whistle loudness** comes from `WhistleModel`. Godot's own "farther is quieter" setting is turned off for it, because ours
is the other way round. Godot is used only for its direction.

**Versions:** Godot 4.7.2 (August 2026), because 4.8 came out on December 10, 2026 and is very new. Our projects use .NET 10.
Godot 4.7.2's own C# library is built for .NET 8, and 4.8's for .NET 10. A .NET 10 project should be able to use either, but
that is proven in the first test. If 4.7.2 gives trouble, the newest 4.8 is used instead.

**Downloads, each needing the owner's yes first:** Godot's .NET edition, and later its .NET "export templates", which turn the
project into an ordinary Windows program to double-click. Both come from godotengine.org. Godot is free under the MIT license;
the game must include its license notice, shown on the "About" page.

### Speed
Goal: 60 frames per second at 1920×1080, never below 30. **This is measured first**, before the rest is built, with a full jungle,
mist and the drunken blur. The owner's PC has built-in Intel Iris Xe graphics, one screen connected directly and two through
USB (DisplayLink), all 1920×1080. Both kinds are measured.

Godot has three drawing methods. We start with **Mobile**: despite the name it runs on Windows, is lighter than the richest one
(Forward+), and still has glow, distance blur and color control. If it falls short, in this order:
1. Fewer distant plants, and thinner mist.
2. Draw the 3D scene at a lower resolution. Words, captions and bars stay at full sharpness.
3. Godot's lightest method, Compatibility, with our own simple blur, since it has no distance blur.
4. Stop and ask the owner.

### Checking
- **Pictures without screen captures:** `--snapshot <scene> <file>` makes the game save its own picture as a PNG. Godot can't draw
  in its windowless mode, so the game window opens briefly for this. Launches are kept few, because of the antivirus.
- **Opening every screen:** a windowless run loads each screen and reports any error.
- **Balance:** a simple computer player runs hundreds of games in the tests.

Settings, scores and the saved game are in `%AppData%\ElSilbon`. A damaged file is set aside and the game starts fresh.

## 14. Requirements and test cases

Two documents, written straight after this design is approved and before any code:
- `docs/requirements.md`: every rule above as a numbered requirement (for example WHI-3).
- `docs/test-cases.md`: numbered test cases, each naming its requirement, automated or by hand, steps and expected
  result, with a table showing that every requirement is covered.

Automated tests carry their test-case number in their names. Checks only the owner can do are listed separately.

## 15. Order of building

Each stage can be played.
1. **The night road:** Godot, .NET 10 and speed test, moonlit jungle, walking and running, hiding, the map, a fork, El Silbón, whistle, notes,
   band and captions, two encounters, a simple ending if he catches you, and a plain arrival at home. **Then stop: the owner plays it and says whether it is
   spooky.** If it isn't, that is fixed before anything is added.
2. **Fighting back:** whip, cat-o'-nine-tails, chili, dogs, capture.
3. **Villages and rides:** parties, drunken sway and blur, carried points, shop, horse, motorcycle, bus.
4. **The whole tale:** animals and other sounds, the remaining encounters, rescue, the count at home, saving, scores, settings.
5. **Extras**, each of which can be dropped without harm:
   - Bolas criollas, a Venezuelan bowling game: 30 minutes, once per village, one aimed throw, wins up to 15 bolívares.
   - The fireball: a light that looks like a lamp down a false trail. Q insults it and it flees (+100 points).
   - Fuel cans that add 1 km to the motorcycle.
   - The jaguar's call.
   - Shallow river fords.

## 16. Left to the builder

Exact shapes and colors, plant density, sound recipes, road curves, wording of captions, fine tuning of any number here
after playing. Judgement calls are logged in `docs/decisions.md` for the owner to review.

## 17. Sources

**Legend:** [Cultura Genial](https://www.culturagenial.com/es/el-silbon/) ·
[Wikipedia](https://en.wikipedia.org/wiki/El_Silb%C3%B3n) ·
[Pacarina del Sur](https://www.pacarinadelsur.com/mitos-leyendas/el-silbon/) ·
[Solo en Venezuela, Juan Hilario](https://www.soloenvenezuela.net/entretenimiento/juan-hilario/) ·
[Psicología y Mente](https://psicologiaymente.com/cultura/mitos-venezolanos) ·
[Global Voices](https://globalvoices.org/?p=351302) ·
[La Bolefuego](https://en.wikipedia.com/wiki/Candileja)

**Art:** [Carvallo, Wikipedia](https://es.wikipedia.org/wiki/Feliciano_Carvallo) ·
[Carvallo, Ascaso Gallery](http://www.ascasogallery.com/artist/feliciano-carvallo/) ·
[Reverón, Cultura Genial](https://www.culturagenial.com/es/armando-reveron-obras/) ·
[Cruz-Diez, MoMA](https://www.moma.org/collection/works/205930) ·
[Soto, Wikipedia](https://en.wikipedia.com/wiki/Jesus_Soto)

**Godot:** [Windows download](https://godotengine.org/download/windows/) ·
[4.7.2](https://godotengine.org/download/archive/4.7.2-stable/) ·
[License](https://godotengine.org/license/) ·
[Drawing methods compared](https://docs.godotengine.org/en/4.7/tutorials/rendering/renderers.html) ·
[Command line](https://docs.godotengine.org/en/4.7/tutorials/editor/command_line_tutorial.html) ·
[System requirements](https://docs.godotengine.org/en/stable/about/system_requirements.html)

**Animals:** [Guanare–Guanarito road study](https://www.redalyc.org/pdf/449/44930117007.pdf) (howler, pauraque) ·
[Howler](https://primate.wisc.edu/primate-info-net/pin-factsheets/pin-factsheet-red-howler-monkey/) ·
[Potoo](https://sta.uwi.edu/fst/lifesciences/sites/default/files/lifesciences/documents/ogatt/Nyctibius_griseus%20-%20Common%20Potoo.pdf) ·
[Pauraque](https://nationalzoo.si.edu/node/9447) ·
[Thick-knee](https://en.wikipedia.org/wiki/Double-striped_thick-knee) ·
[Chachalaca](https://en.wikipedia.org/wiki/Rufous-vented_chachalaca) ·
[Cane toad](https://amphibiaweb.org/species/229) ·
[Jaguar](https://animaldiversity.org/accounts/Panthera_onca/)

### Not confirmed
- Godot has not been run on the owner's PC yet, so its speed there and the .NET 10 pairing are untested.
- No species list was found for the river forest at Guanarito itself. The animals rest on state-wide lists and a nearby
  road study. The Portuguesa bird list, the MoMA page and the cane toad page were read only as search summaries.
- No record was found of the cane toad in Portuguesa in particular, only in Venezuela generally.
- The jaguar's range includes Portuguesa, where it is declining; no confirmed sighting at Guanarito was found.
- The Tureco detail and the Juan Hilario story as an El Silbón tale were read in search summaries, not the full pages.
- The fireball's "insult it" belief comes from one source, about the Colombian plains.

## 18. What changed after the first version

**Later requests [Owner]:** drink blurs the view (section 7); Godot instead of WPF (3, 4, 13).

**The game-design review:**

| Problem found | Fix |
|---|---|
| Alternating running and walking always escaped | He speeds up during a hunt and doesn't give up easily (section 6) |
| Taking every drink was always best, and dancing was better still | Party points are at risk until the next village; dancing pays less (7) |
| Three dogs won 67% of the time with no key pressed | A dog that attacks is tired until the next village (6) |
| The rescue could cost more than capture; a late save could not be won | Rescue costs only weapons; the game also saves on arrival (6, 12) |
| The danger band gave away the whistle riddle | Everything on screen fades with the whistle (4, 6) |
| Long empty walks | One encounter per stretch, and forks (5, 8) |
| The ending had no tension | He counts bones against the clock (9) |
| Too much to build at once | Extras moved to stage 5; the owner plays stage 1 first (15) |

**Not tested yet:** the simulations cover chases from behind on a straight road, the fights, and the sums for drinks. They
don't cover him appearing ahead, chases in the jungle, or whether any of this is fun.
