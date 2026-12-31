# Clearer screen, real lightning, fast glimpses and treasures

**Goal:** the four things the owner asked for after playing stage 4b (2026-12-30: "Build them all"): ES-027, ES-028, ES-029, ES-031.
**Spec:** the owner's words in the issue list, the proposal they approved, `docs/requirements.md`. Work: inline, test first, one fresh review at the end, local commits only.

## Rules for everything
- Nothing important depends on sound. Words that stand for sounds stay.
- Chance comes from the seed. New chance gets a stream of its own (`Fork`), made from the map, so that nights and saves of before stay as they were.
- `NightSave` stays version 1: new finds stand at the end of `Game.Finds`, new properties have defaults.
- Numbers in `GameBalance`. US spelling. Spanish has English beside it. Guesses are named in `culture.md`.

## 1. One message at a time (SEE-8 new, HOM-9)
- `Core/MessageLine.cs`: `Tell(string words, double seconds, MessageWeight weight)`, `Pass(double dt)`, `string Now`. Weights: `Reply` (why a key did nothing), `News`, `Matters`.
- One message is on screen, never more. Each stays long enough to read: its letters / 18 seconds, from 2 to 5, and at most the time asked for when others wait.
- What matters goes before news at once; the news comes back afterward. Equal weight waits its turn. A reply to a key replaces an older reply, shows at once unless something that matters stands there, and is dropped after 2.5 s of waiting. News is dropped after 9 s of waiting. What matters is never dropped.
- The door panel: one row at the top, with him small, the number, how many are left and his courage. No separate courage box while it is there.
- Bottom line at the door: "HE SITS AT YOUR DOOR. DRIVE HIM OFF!", and when he comes at Juan "HE COMES AT YOU! FIGHT!". While he waits at the door, the row of keys and help with hiding are away; the keys that fight stand in the detail line.
- Tests: `MessageLineTests` (T-SEE-8a…); smoke: at the door at most one message box, no more than 7 boxes in all, and nothing in the middle (x 25–75 %, y 32–72 %).

## 2. Lightning (ENC-10, SEE-5)
- `Lightning(double Heading, int Shape)`; a bolt stands 0.45 s, the sky's light rises in 0.06 s, falls by half in 0.3 s and fades until 1.4 s. It only ever falls after the rise: no flicker.
- Two of three bolts fall within 35° of where Juan looks, so that they are seen. Sky bright, plants and ground nearly black before it. "No lightning" removes both.
- Tests: brightness rises once and then never again; bolts' headings; the picture of the sky is brighter behind darker plants.

## 3. Glimpses (ENC-16, ENC-17)
- `Core/Silbon/Darting.cs`: he himself, stalking or wandering, runs to one side of the road and across it, 75 to 105 m ahead, where Juan sees the road. (Planned as 110 to 200 m; pictures showed that nobody would see him there.) The whistle follows him, since it is him.
- `Core/Glimpses.cs`: which stretches have one, dealt from the map: three in a night of five, at least one of each kind. `Shadow`: a shape like his that slips from plant to plant 42 to 72 m ahead and is gone; only when he himself isn't in view; it changes no rule.
- Tests over many nights: 2 to 3 a night, never in the first minute after a village, never in an encounter, hunt or fight, distance kept, whistle true, the shadow never where he is.

## 4. Treasures (TRE-1 to TRE-6)
- Each way of each stretch has one real treasure: a jar of gold coins 25 to 60 m off (1,000 points), or nearer, 9 to 18 m, a silver spur (300), a saint's medal (250) or a lost purse (200). A bluish light hangs over it.
- Found sober: carried points, safe in the next village.
- From DRUNK (50) up, false lights as well, one by each way. Drunk, Juan can't tell: whatever he finds counts as "JUAN THINKS: … POINTS" (twice what it is worth: he sees double), apart from the points.
- He sees what it is when he is below 50 again, when he pays with it in a village, or when he leaves one: the real becomes points, the false river stones, a rusty stirrup, corn husks, or a toad that hops away.
- Saved with the night. The end of the night settles what is left.

## 5. At the end
Pictures at 1920×1080 and 1280×720, a replay of the real arrival at the door, `smoke3`, `full`, `speed` alone; a fresh review; documents, issue list, local commit. The owner plays.
