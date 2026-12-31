# El Silbón

A first-person night walk home through a Venezuelan river forest, hunted by El Silbón, the Whistler. **The quieter his whistle, the closer he is.**
Everything that can be heard can also be seen.

## To play

On Windows 10 or 11, get `ElSilbon-Setup.exe` from [Releases](https://github.com/johnovanni/ElSilbon/releases). It brings everything it needs.

From this repository instead: double-click **`Play El Silbon.cmd`**. The first start takes a little longer.

| Key | What it does |
|---|---|
| W or ↑ | Walk |
| S or ↓ | Go back |
| A D or ← →, or the mouse | Turn |
| Shift | Run, for up to 15 seconds |
| E | Do what the screen names: stop in a village, pick something up, give a dog an arepa, get on an animal. On an animal: get off. In the boat: go ashore |
| Space, or a click | Strike with what is in hand |
| 1, 2 | Take the whip, or the garrocha (the cattlemen's long pole), in hand |
| 3 | Throw chili in his eyes |
| F | Send the dogs at him, within 40 meters |
| M | Map |
| Esc | Pause |
| F11 | Full screen or a window |

To hide, step off the road among the bushes and stand still until the screen says HIDDEN. Then he can't find you. Don't walk until he has gone.

If he takes hold of you, answer what lights up before it reaches you: strike a hand on its side with whatever is in your hand (← or A, → or D), duck under his bag of bones (↓ or S), push him back when both hands come (↑ or W).
A hand that stays dark is a trick: do nothing.
When his courage reaches 0 he runs, and stays away for two minutes.
When his grip reaches 100 he has you. Dogs warn you, and attack when you send them with F. Tired dogs rest while you stay in one place, and stay behind if you run.

## What is here

The whole way home, five stretches from 7:00 PM to dawn, on a night **around 1890** on the plains of Portuguesa. A river runs beside the way.

- **Drink is the trap**, as the legend warns. Every host offers a cup. Drink it, or decline with a verse that rhymes. It never gives points. It blurs your eyes, takes your breath, time and balance, and wears off
  slowly. And the more you have drunk, the taller, faster and stronger he is, or seems.
- **Dance, and answer the singer's verses** for points. You only carry them until the next village. If he catches you, or dawn comes, they are lost.
- **Horse:** free, for one stretch. Its ears turn toward him. **Mule:** slower, for two stretches, and it won't take a step when he is near. **River boat:** once an hour. He can't reach you on the water.
- There isn't time for everything before dawn.
- **On the way**, each stretch holds one meeting with him: he stands in the road, the long straight, an empty hut where he sits counting his bones, a lost dog crying among the trees, musicians who walk
  with you a while, a caño (a deep creek crossed by a log or by stones), a bird that whistles where he isn't, or a rainstorm. If you have danced, musicians may save you once.
- **At your door** he sits and counts your bones. Drive him off before he finishes, with your own dogs Negro and Canela beside you, and your mother opens the door.

- **Animals of the llanos** call at their real hours, with a picture on the side they call from. When he is near they fall silent.
- **The night is saved** in every village. After a bad end you can go back to one, for 1,000 points. The ten best nights of each difficulty are kept.
- **Settings:** four volumes, the same sound in both ears, a lower whistle, larger words about sounds, less sway, less blur, no lightning. The game is complete without any sound.

Settings, the saved night and the best nights are in `%AppData%\ElSilbon`.

What is documented about the people, houses and music, and what we invented, is in [docs/culture.md](docs/culture.md). It still needs a reader from Venezuela.

## What it needs to be built

.NET 10 or later, and Godot 4.7.2 (.NET edition) unpacked into `tools\godot`. Git does not keep that folder. Godot comes from
[godotengine.org](https://godotengine.org/download/archive/4.7.2-stable/) and is under the MIT license.

## For building and checking

- `dotnet test -c Release tests/ElSilbon.Core.Tests`: the rules, including hundreds of whole games. It takes about 20 minutes.
- Godot with `--headless --path src/ElSilbon.Game -- --smoke`: every screen and key, without a window. `--part screens`, `play`, `nights`, `door` or `door2` runs one part, and the five can run at the same time.
- `-- --snapshot <scene> <file>`: the game saves its own picture. `-- --speedtest <seconds> --screen <n>`: drawing speed.
- `-- --paint`: paints all the artwork again.

A release is built by GitHub (`.github/workflows/release.yml`) when a version tag is pushed. The version is in `Directory.Build.props` and `project.godot`, and its notes are in `docs/releases`.

The design, requirements, test cases and decisions are in `docs`.
