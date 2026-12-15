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
| M | Map |
| Esc | Pause |
| F11 | Full screen or a window |

To hide, step off the road among the bushes and stand still until the screen says HIDDEN. Then he can't find you. Don't walk until he has gone.

## What is here

This is stage 1, the night road: one village to leave, one to pass through, and home. There are no dogs, weapons, parties or rides yet.

## What it needs

.NET 10 or later, and Godot 4.7.2 (.NET edition) unpacked into `tools\godot`. Git does not keep that folder. Godot comes from
[godotengine.org](https://godotengine.org/download/archive/4.7.2-stable/) and is under the MIT license.

## For building and checking

- `dotnet test -c Release tests/ElSilbon.Core.Tests`: the rules, including hundreds of whole games. It takes about five minutes.
- Godot with `--headless --path src/ElSilbon.Game -- --smoke`: every screen and key, without a window.
- `-- --snapshot <scene> <file>`: the game saves its own picture. `-- --speedtest <seconds> --screen <n>`: drawing speed.
- `-- --paint`: paints all the artwork again.

The design, requirements, test cases and decisions are in `docs`.
