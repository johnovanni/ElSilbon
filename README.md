# El Silbón

A first-person night walk home through a Venezuelan river forest, hunted by El Silbón, the Whistler. **The quieter his whistle, the closer he is.**
Everything that can be heard can also be seen.

## To play

Double-click **`Play El Silbon.cmd`**. The first start takes a little longer.

| Key | What it does |
|---|---|
| W or ↑ | Walk |
| S or ↓ | Go back |
| A D or ← →, or the mouse | Turn |
| Shift | Run, for up to 15 seconds |
| E | Do what the screen names: pick something up, or give a dog an arepa |
| Space, or a click | Strike with what is in hand |
| 1, 2 | Take the whip, or the cat-o'-nine-tails, in hand |
| 3 | Throw chili in his eyes |
| F | Send the dogs at him, within 40 meters |
| M | Map |
| Esc | Pause |
| F11 | Full screen or a window |

To hide, step off the road among the bushes and stand still until the screen says HIDDEN. Then he can't find you. Don't walk until he has gone.

If he takes hold of you, answer what lights up before it reaches you: strike a hand on its side (← or A, → or D), duck under his bag of bones (↓ or S), push him back when both hands come (↑ or W).
A hand that stays dark is a trick: do nothing.
When his courage reaches 0 he runs, and stays away for two minutes.
When his grip reaches 100 he has you. Dogs warn you, and attack when you send them with F. Tired dogs rest while you stay in one place, and stay behind if you run.

## What is here

This is stage 2, fighting back: one village to leave, one to pass through, and home, with a whip, chili, dogs and, now and then, a cat-o'-nine-tails. There are no
parties, shops or rides yet.

## What it needs

.NET 10 or later, and Godot 4.7.2 (.NET edition) unpacked into `tools\godot`. Git does not keep that folder. Godot comes from
[godotengine.org](https://godotengine.org/download/archive/4.7.2-stable/) and is under the MIT license.

## For building and checking

- `dotnet test -c Release tests/ElSilbon.Core.Tests`: the rules, including hundreds of whole games. It takes about six minutes.
- Godot with `--headless --path src/ElSilbon.Game -- --smoke`: every screen and key, without a window.
- `-- --snapshot <scene> <file>`: the game saves its own picture. `-- --speedtest <seconds> --screen <n>`: drawing speed.
- `-- --paint`: paints all the artwork again.

The design, requirements, test cases and decisions are in `docs`.
