# Session log — action-adventure

**Date:** 2026-11-17 (Tue) 13:12 → 13:40 · **session:** `local-7ad814605ef855f2461c34425289d528b1ab4a947bd7f2d13af8ad14b0a7760e` · **mode:** B (human pass)
**Subject:** P8 played — her movement change list, turned into `PLAN.md` §11

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`, rewritten from logs like this one at each close.
> Blocks moved here verbatim on 2026-11-17 when the ledger was split; the wording is the session's own.

**Produced:** `PLAN.md` §11 (six tuning phases T1–T6) and `DECISIONS.md` D27, both from her verbatim change list. **No code, scene, prefab or asset written** — play mode was live. Her five answers to the question form are recorded inside the block (D27).

---

2026-11-17 13:12 (-03) — **read-only status pass, session `local-7ad814605ef855f2461c34425289d528b1ab4a947bd7f2d13af8ad14b0a7760e`;
nothing in the tree has changed.** `motor-rewrite` is still `83ff772`, `0 0` against `origin/motor-rewrite`, 4 ahead
of `main`; `git status --porcelain -uall` = the same 4 paths (three `ProjectSettings/*` edits + `notes.md`), all hers
and untouched; no file outside `Library`/`Temp`/`Logs` is newer than 2026-11-16 16:34. The live editor is **up**
(launched 13:04) with `99_MovementSandbox.unity` loaded, `Logs/Editor.log` shows **0 `error CS`**, the MCP bridge
answers on `:8089` (v10.0.0, `--project-scoped-tools`), and **play mode is already running**
(`Application.isPlaying=True`, `timeScale=1`) — so P8 (her playtest) is in progress, not merely next. Human pass (B)
per her 2026-11-13 mode switch; this pass built, opened and saved nothing. Deadline 2026-12-04 is 17 days out.

---

## Her change list (verbatim, in her order)

## 2026-11-17 13:37 — human pass (P8 played): her change list

Session `local-7ad814605ef855f2461c34425289d528b1ab4a947bd7f2d13af8ad14b0a7760e` · mode **B**. Every line is her words, verbatim, in the order she wrote them. What each becomes is
`PLAN.md` §11; the reasoning is `DECISIONS.md` D27.

- **Input scheme (verbatim):** "the keybinds are awkward. i'll tell you my prefered keybinds instead of what is defined now:
  WASD move, space jump, hold space at walls to climb walls, space while climbing will wall jump, shift to dash, cntrl to
  crouch when pressed once, hold cntrl to toggle into prone- then cntrl or space or shift entering some other mode of
  movement gets up from prone."
- **Sprint is not a key (verbatim):** "notice no keybind to sprint defined, so changes to sprinting and velocities: after
  dashing, enter sprint until velocity is below some absolute threshold"
- **Dash (verbatim):** "change dash to only horizontal in the direction of input, dash won't get vertical, better for
  controlling within direction of movement with gravity, better legibility without any landing indicator" · "landing
  indicator itself is confusing, not accurate. prefer to scrap it"
- **Climb (verbatim):** "climbing: ok 50%, changing the hotkey helps be more natural movement than to press a whole
  another button to climb a wall. one climbable wall, pressing the climb button was inconsistent that sometimes didn't
  climb at all- the orange one. the added wall, green-cyan colored climbs and mantles ok."
- **Mantle destination (verbatim):** "problem with mantle: goes to one specific position above the wall, not preferable,
  doesn't feel natural. prefer to mantle toward a position above the wall but in the same relative position (horizontally
  at the wall) as when the player started climbing and got to the mantle threshold. climb-> mantle reads as one move ok"
- **Speeds and walk bob (verbatim):** "walk speed still feels too slow, feels dragging, increase some 30% and add a subtle
  sway of the camera effect, bobbing the head up and down slightly when walking. actually increase by some 30% all other
  speeds too, and dash speed."
- **Stance camera (verbatim):** "sudden change to the camera height when going into crouching or prone feels bad, prefer
  to add slight transitions between modes of movement."
- **New movement mode (verbatim):** "want to add a new mode of movement: crouch slide, hold cntrl while sprinting or above
  a certain velocity treshold, or going at an angle downhill, sliding downhill, keeping momentum forward until friction
  with the floor lowers the velocity. jump or walk or dash or stop holding cntrl to stop sliding"
- **The ask (verbatim):** "write and describe the plan of how these changes would be implemented with the current movement
  system" — deliverable is a plan, **not code**; nothing was built, no scene was touched (play mode was running).
- **2026-11-17 18:0x · same session · her third pass (verbatim):** "bob and smoothing: ok" · "mantle and climbing distance: ok
  fine but still feels slightly dissatisfying but we can move on" · "why am i not sure that i'm actually not sliding? it's
  not ever clear- i need to know which movement state i'm currently in, as a debug display, written on some corner of the
  screen which movement is active now" · "what i suspect is happening with the sliding is that if i press WASD or any other
  button, it goes to that other mode of movement and away from sliding. so, sliding should only go out if: stopped holding
  cntrl or velocity below threshold- and a different threshold for starting sliding than to the minimum velocity threshold
  that sliding would stop automatically". Both changes built and probed the same session.

- **2026-11-17 14:5x · same session · her pass on the T1–T5 build (verbatim, in her order):** "climbing: improved, but still
  weird for a different reason: the player body looks to be floating up away from the wall itself, it should close in toward
  the surface" · "mantle currently rotates the camera at the axis that tilts the camera, this was seen from the past" ·
  "walking head bob looks bad. it is not supposed to scale so much with velocity when sprinting, slightly higher but not by
  much, not linearly scaled with velocity. also i reduced these rates at the FeedbackProfile data file. it would be improved
  by a smoothing of that camera movement, and not just a straight vertical bob, a slight horizontal too" · "want to add a
  smoothing of the camera look generally" · "dash: ok" · "crouch, prone: ok" · "slide: also add the lower eye height to it,
  like done with crouch and prone. feels like it keeps the momentum ok, but also should accelerate with gravity when going
  down a slope- doesn't look like this is happening from playing with it" · "mantle: ok landing" · "walk speeds: ok,
  changed some rates just a bit in the data" · **standing instruction (verbatim):** "my changes to those data files are
  unstaged, commit them for me- accept these kinds of changes to the files when i make the changes". Her direct edits to
  `Assets/_Project/Data/*.asset` are hers: committed as their own commit, never reverted, never re-asked.

- **2026-11-17 14:37 · same session · mode switch to Offloading (verbatim):** "ok offload these phases and let me playtest
  again when the changes are up". T1–T5 built and probed in this session, T6's re-probe included; the scene is rebuilt and
  waiting on her Play. Nothing in the plan was re-scoped; the two ambiguities she left open were resolved by her five answers
  earlier in the same session.

---

2026-11-17 13:40 (-03) — **this session, mode B (planning only).** P8 is played; her change list is recorded verbatim above
and turned into `PLAN.md` §11 (six tuning phases T1–T6) and `DECISIONS.md` D27. **No code, scene, prefab or asset was
written** — the editor had play mode live (`Application.isPlaying=True`) so nothing could be touched anyway. The amber-wall
diagnosis is arithmetic on the saved scene's authored values (`exit.y 5.32 − bandHigh 3.2 = 2.12 m` minimum grab height;
`MantlePoint.Covers` also needs `distance ≤ reach 1.9` and `dot(facing, normal) ≤ −0.5`), **not** a play-mode measurement.
At 13:48 the same session's question form came back with all five answers (§11.11 → D27), and §11.7/§11.4/§11.8 were
rewritten to carry them — still no code and no scene edit. Everything else in this file is unchanged from 2026-11-16.

---

**Status (2026-11-17 13:37, this session):** she played the build (play mode was live in the open editor; `isPlaying=True`). **The movement set is now hers and explicit**: WASD move · `Space` jump · **hold `Space` at a wall to climb** · `Space` while climbing = wall jump · `Shift` dash · `Ctrl` tap = crouch, `Ctrl` hold = prone, and `Ctrl`/`Space`/`Shift` leave prone. **No sprint key** — sprint is entered by a dash and held until velocity drops under a threshold. The dash is **horizontal only** and the **landing marker is scrapped**; every speed goes **up 30 %** including dash; camera eye height gets **blended transitions** and a **walk bob**; a **crouch slide** becomes a new movement mode. Feel verdicts on the S1–S7 build: climb "ok 50 %", climb→mantle "reads as one move ok", dash direction still disorienting because the marker lies about the landing, mantle always lands at one fixed spot, walk "feels dragging", crouch/prone camera height snaps. **Diagnosis (measured, not played):** the amber climb wall's grab band starts at feet y = 2.12 m (exit 5.32 − band high 3.2), so from the floor pressing the climb key is *authored* illegal — that is the "sometimes didn't climb at all". The green hang wall's band covers the floor (exit 3.22 − 3.4), which is why it always worked. Deliverable of this pass: `PLAN.md` §11 + D27 + this ledger. No code, no scene edit.
**Five clauses answered in one form the same session** (verbatim, D27): climb **latches** (`Space` starts it, release keeps
you on it, a fresh `Space` wall-jumps, `Ctrl` drops) · `Ctrl` hold = **slide when fast or on a slope, prone after 0.22 s
when slow** · no-input dash = **camera forward** · mantle column fixed at the **top-out threshold** · **bands stay as
authored** — a tall wall is an airborne grab. That last one turns the amber-wall finding from a defect into the design, and
it has one consequence recorded in §11.7: with the height-less dash the amber band is no longer reachable from the floor, so
the sandbox gains a 2.6 m approach step (my call, hers to move).
