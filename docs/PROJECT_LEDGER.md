# Project ledger — action-adventure

Updated: 2026-11-17 19:30 (-03) · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · **After the movement sprint, `PLAN.md` §6 still sets scope/schedule re-baselining as the next gate.** Chloe proposes starting scene/level creation and enemy elaboration, then deepening those systems. The extent and order must be bounded in the re-baseline against 2026-12-04; no implementation has started. The branch-merge decision remains hers.

**Status (2026-11-17 19:30, this session):** The new scene/level and enemy-first sequence is recorded as Chloe's proposed direction for the re-baseline, not as a revised phase list. The plan still requires scope, cuts and gates before gameplay implementation. No Unity scene or code changed; unrelated Unity settings and `notes.md` remain untouched.

**Status (2026-11-17 19:15, this session): movement accepted; the pass was documentation.** Her verdict closes the
movement loop for now — "i'm satisfied with the movement like this for now" — so nothing behavioural changed. Three things
landed: **(1)** `DESIGN.md` **§3.7 "Movement schema"** (new, read-as-true: the seven pieces and what each owns, speed having
one source, the eight states with their entries and exits, a per-input table for grounded / airborne / on a face, the three
grace windows and the four rules that keep them from being free, the stance rules, the authored-mantle rule, and where every
number lives), plus §3.3 pointing at it and **§15's movement rows corrected** to the values the assets actually carry
(they still said walk 5 m/s, dash 20, climb 3.2, mantle 0.3 s). **(2)** `docs/features/motor.md` gained **round 4** (dash
speed, the grace, the zeroing hook, the readout line) and its stale rows were fixed: the `Air`/`Dash` state rows and the
whole per-state numbers table still described the pre-feel-pass key map and the dash lift. **(3)** Both profile scripts were
rewritten as **data sheets**: the dated provenance is gone from every `[Header]` and `[Tooltip]` ("her request, 2026-11-17",
"hers", "D28", "her ceiling" — her words: "the labels were written over after i edited them… can be removed"), the fields are
regrouped by system (body · speeds · sprint · stances · jump and gravity · transition grace · dash · slide · climb · hang ·
mantle · wall jump · look, with `mantlePitchBudget` moved out of the slide block), every field states its unit and effect, and
both assets were re-saved so the YAML order matches the Inspector. **No field, type or value changed** — verified by
extracting all 62 + 22 `public float/int` declarations before and after (0 missing, 0 added, 0 defaults changed) and by
diffing the two assets' name→value maps across the save (72 + 32 keys, 0 value differences). Compile 0 `error CS`.

**Status (2026-11-17 19:05, this session): T7 and T8 are built, compiled and probed.** Her two defects and her request are
one pass: the dash now writes `PlanarVelocity` and `Pose.Speed` like every other state (**26.00 m/s measured on the first tick
of a real `StartDash`**, 8.32 at the handover by the unchanged `dashExitRetain` arithmetic), and the transition grace exists —
one clock in `PlayerMotor.Update` (`coyoteTime` 0.10, `slideLandBuffer` 0.10, `jumpBufferTime` 0.10), one jump verb
(`MotorContext.Jump(height, assist)`) that spends the grace so one leave-ground is worth one jump, and the readout's `assist`
line naming which jump was helped and how long ago. Measured through the project's state seam: a press inside the grace
launches at **7.50 m/s** with `CoyoteJumps=1`; outside it `-2.35` and `0`; two presses inside the window give **one** launch;
a buffered press launches on the touchdown frame (7.85) and does **not** hand over to `Locomotion`; `Ctrl` held at 6.00 m/s in
the air latches 0.10 and the landing enters **`Slide` at 6.00 m/s with no fresh edge**, while the same landing without the
latch stays `Locomotion`; a fresh `Ctrl` edge on the ground still slides. Compile **0 `error CS`**; play mode exited clean.
Numbers and the commands: `docs/tasks/2026-11-17_transition-grace.md`. **Not verified: the device path** (see that doc) and
**feel** — no human has played these windows.

**Status (2026-11-17 18:38, this session): her fourth pass is running and the readout is doing its job — it immediately showed a bug.** She reports: `Dash` but `0.0 m/s`, a number only after the handover to `Sprint`; and she wants the state
machine to tolerate input that lands a frame on the wrong side of the ground flag — **coyote time** for a jump just after
leaving a ledge, and a `Ctrl` held in the air **sliding on touchdown** instead of only counting on the ground. Both are real
and both are diagnosed: the dash is the only state that keeps its speed in a private vector (`DashState.cs:31,67-69,78`)
while the readout reads the shared `PlanarVelocity` (`MotorContext.cs:56-59`, `MotorDebugHud.cs:39`); and `LocomotionState`
leaves for `Air` on the *first* frame without ground (`TimeInState` is the state's age, not the time off the ground), so a
ledge jump has nowhere to be read. Deliverable of this pass: **`PLAN.md` §12** (mechanism, files, three steps T7–T9, the
zeroing rules, the gates). **No code written; play mode was stopped and the scene clean when this was written.**
Four numbers and one scope call are hers — Q‑F … Q‑I in §12.6; **T7 waits on that form.**

**Status (2026-11-17 18:15, this session): her third pass answered with a debug readout and a slide-exit fix.** Approved this
round: bob and look smoothing **ok**, mantle/climb distance **ok** ("still feels slightly dissatisfying but we can move on" —
recorded as accepted, not fixed). Two changes: a **corner state readout** (new `MotorDebugHud` over a canvas the builder
authors — STATE / tier / speed / ground, plus eye height in the low states) because she could not tell which movement mode
was active, and the **slide now leaves only by `!CtrlHeld` or `speed <= slideStopSpeed`** — her suspicion was right, a
movement key used to end it on the first pressed frame. Measured: with `D` held still `Slide` (9.13 m/s), with `W` still
`Slide` (8.94), with `Space` still `Slide`, Ctrl released → `Locomotion`, and on flat ground it ends at **2.08 m/s** against
`slideStopSpeed` 2.0 with `slideMinSpeed` 5.5 as the separate start threshold. Numbers:
`docs/tasks/2026-11-17_feel-pass.md` round 3.

**Status (2026-11-17 15:05, this session): her second pass is in, and five of its six items are fixed.** Verdicts on T1–T5:
dash **ok**, crouch/prone **ok**, mantle **landing ok**, walk speeds **ok** — and she tuned the data herself (committed as
hers: stand 1.68, eye stand 1.54, eye prone 0.45, crouch 2.3, prone 1.2, drag 3, bob amp 0.03 / reference 8). Fixed this
round: the climb **held her a metre off the wall** (it preserved the grab distance; now it closes to `climbStandoff` 0.38 —
measured 1.00 → 0.40 m), the mantle script was **a 42°→8° pitch swing with zero yaw** (now yaw aligns and pitch may move at
most `mantlePitchBudget` 10° — 42.2 → 32.3, and 0 removes it), the **walk bob** is sub-linear in speed (sprint 1.25× walk,
measured 0.036 vs 0.045 pk2pk), smoothed, and lateral as well as vertical, **mouse look is smoothed** (0.05 s: 0.438° on
the first frame of a 1.6°/frame move, 80.6 of 84.8° total after 53 frames), and the slide got **its own eye height 0.85**
plus a downhill pull that now works **with the real grounded flag** (5.00 → 7.26 m/s down the 32° ramp). Numbers:
`docs/tasks/2026-11-17_feel-pass.md` round 2. **Still hers to feel.**

**Status (2026-11-17 14:35, this session): T1–T5 are BUILT and PROBE-VERIFIED; feeling them is the only thing left.** Her
"offload these phases and let me playtest again when the changes are up" was executed in **Offloading** mode. Shipped: the
new key map (`Space` jump/climb/wall-jump, `Shift` dash, `Ctrl` tap crouch / hold prone, no sprint key), sprint as a
momentum tier with `groundDrag`, a **horizontal-only** dash (no lift, no straight-up; no-input = camera forward), the
landing marker **deleted**, +30 % on every speed, blended stance transitions, a walk bob, the mantle exit **projected to her
own column** (three columns land within 0.00 m of their own line), the climb **latched** on Space with `Ctrl` to drop, a new
**`Slide` state** with a 32° ramp in the sandbox, and the amber wall reachable from a new 2.4 m approach stair (her Q‑E rule:
a tall face is an airborne grab). Numbers, commands and the two defects found while probing: `docs/tasks/2026-11-17_feel-pass.md`.
**No human has felt any of it yet.** Two probe-found defects were fixed in the pass: `ProbeGround` returned false inside her
own capsule, and the slide left the surface instead of following the slope.

**Status (2026-11-17 13:37, this session):** she played the build (play mode was live in the open editor; `isPlaying=True`). **The movement set is now hers and explicit**: WASD move · `Space` jump · **hold `Space` at a wall to climb** · `Space` while climbing = wall jump · `Shift` dash · `Ctrl` tap = crouch, `Ctrl` hold = prone, and `Ctrl`/`Space`/`Shift` leave prone. **No sprint key** — sprint is entered by a dash and held until velocity drops under a threshold. The dash is **horizontal only** and the **landing marker is scrapped**; every speed goes **up 30 %** including dash; camera eye height gets **blended transitions** and a **walk bob**; a **crouch slide** becomes a new movement mode. Feel verdicts on the S1–S7 build: climb "ok 50 %", climb→mantle "reads as one move ok", dash direction still disorienting because the marker lies about the landing, mantle always lands at one fixed spot, walk "feels dragging", crouch/prone camera height snaps. **Diagnosis (measured, not played):** the amber climb wall's grab band starts at feet y = 2.12 m (exit 5.32 − band high 3.2), so from the floor pressing the climb key is *authored* illegal — that is the "sometimes didn't climb at all". The green hang wall's band covers the floor (exit 3.22 − 3.4), which is why it always worked. Deliverable of this pass: `PLAN.md` §11 + D27 + this ledger. No code, no scene edit.
**Five clauses answered in one form the same session** (verbatim, D27): climb **latches** (`Space` starts it, release keeps
you on it, a fresh `Space` wall-jumps, `Ctrl` drops) · `Ctrl` hold = **slide when fast or on a slope, prone after 0.22 s
when slow** · no-input dash = **camera forward** · mantle column fixed at the **top-out threshold** · **bands stay as
authored** — a tall wall is an airborne grab. That last one turns the amber-wall finding from a defect into the design, and
it has one consequence recorded in §11.7: with the height-less dash the amber band is no longer reachable from the floor, so
the sandbox gains a 2.6 m approach step (my call, hers to move).

**Status (2026-11-13 23:59, this session):** the pass is built **and probed**. She opened the editor and cleared probe testing, so every gate in `PLAN.md` §10.10 was measured in play mode over MCP (:8089): mantle 4/4 from feet 3.3–4.6 ending 0.000–0.060 m from the authored exit in 0.50 s, climb 4.20 m/s topping out into the mantle, dash direction = input with no-input straight up, landing marker 0.147 m from the real landing, camera clamps ±82/±35/±45 with the mantle script ending at the exit direction, stances 3.20/6.00/1.80/0.90 m/s with capsules 1.80/1.20/0.70, the crouch-duct headroom refusal, wall hang 2 s with zero slip, wall jump away + up, all four events, and the slice's spike/hack/door numbers reproduced. The probe pass found and fixed **four real defects** (air control braking the dash, a marker integration error, the climb clamp using the grab band as a descent limit, and intent methods throwing NREs before `Awake` on respawn across a domain reload) — all in the commit "Motor: four defects the live probe pass found". **Nothing has been played by a human: feel is S8 and it is hers.** `main` is untouched; the branch is pushed.

**Status history (22:39, before the probe pass):** the halt is lifted. Her go — "continue project action-adventure sprint offload planned. the editor is closed so you can't do probe testing verification now, but build to be verified later" — was executed in **Offloading** mode: `docs/PLAN.md` §10.14 **S1–S7 are built** on branch `motor-rewrite`. Five owned pieces (`MotorInput`, `PlayerMotor`, seven `IMotorState` verbs, `PlayerCameraRig`, `MotorFeedback`), numbers in two `ScriptableObject` assets, the mantle authored at the level (`MantlePoint` + `Mantle` layer, no raycast or clearance test anywhere in the motor), editor tooling (place-on-edge, validator window, gizmos), the dash rebuilt around movement input with a world-space landing marker, walk/sprint/crouch/prone with the headroom rule, wall hang + wall jump, and the `BodyPose`/event seam the body rig will plug into. `SandboxMovementController` is deleted (git keeps it). **Verified headless only:** 0 `error CS` across two batchmode runs, the scene regenerates with every serialized reference wired, 3 authored mantle points, 0 validator errors on the sandbox. **No play-mode probe ran and nothing has been played** — every behavioural gate in §10.10 is open, and the branch is **not merged to `main`** (hers to say).

**Status history (21:45, before her go — kept for the pre-rewrite tree):** P0 scaffold complete and committed (`fbc2333`, plus the docs commits). Unity 6000.6.3f1 URP project imports clean (**0 C# compile errors in the open Editor**). A bounded first-person climb/flight sandbox is built in `Assets/_Project/Scenes/99_MovementSandbox.unity`; Chloe's playtest is still pending. D22 sets the current direction: mechanics-first action/adventure in a robot-AI-controlled place, with a human brain-interface user hacking systems, traversing levels and defeating robot enemies; earlier coexistence/story ideas are optional subtext. The **2026-12-04** deadline remains hard. **2026-11-13:** first human playtest happened — verdict "feels awkward and bad": the climb cannot top out onto the wall, and free-fly is the wrong shape for the movement set. Both are **built and probe-verified in the same session**: climb now mantles onto the ledge, and the free-fly toggle is replaced by a bounded directional dash. Per her instruction ("the awkward will be more filled out when there's stuff to do"), a first gameplay slice ships inside the same scene: hack console → security door → two sentry drones → data spike, with player HP and respawn. **Second playtest done:** climb/mantle and dash both work in principle and both are **wrong in feel** — the mantle is inconsistent and gets stuck between the two colliders of the test wall, climb is too slow against the mantle's speed, and looking up to dash leaves her unsure where she lands. She asked for a real motor architecture, the fuller verb set, per-state camera constraints and in-view body feedback. The movement set as a whole remains undecided; dash numbers are legibility defaults, not design. Whole-project scope/schedule are unbaselined; only the movement prototype is authorized. Working-method trial remains in `docs/WORKING_RULES.md` rev 1; session mode was Offloading for the build, **switched to Human pass (B) at 21:19` by her request** ("go mode B for defining these types of decisions").

**Next action (2026-11-17 19:15):** **two things are hers, in this order.** (1) **Merge `motor-rewrite` → `main`** — the
movement is accepted and the branch is 8 commits ahead of `main`; `mode-b-2026-11-13` is the revert point. (2) **Re-baseline
the whole-project scope before 2026-12-04** (17 days out): the plan still says scope and schedule are unbaselined while the
tower direction (D29) and the level blueprint work move on the design side. Neither is agent-side work until she says which.
Still open from earlier rounds, hers too: whether a slide should ever be jumpable.

**Next action (superseded 2026-11-17 19:15: she played it and is satisfied — no further movement round is owed):** **her fifth playtest (T9)** — press Play in `99_MovementSandbox.unity` and read the
`assist` line: run off the sandbox's edge and press `Space` on the way down (does a jump inside 0.10 s feel like a grace or
like nothing?), hold `Ctrl` off a ledge at speed (does the slide start on touchdown?), and press `Space` a frame before
landing (does the buffered jump feel causal or late?). Then the two asks still open from earlier rounds: whether a slide
should ever be jumpable, and the `motor-rewrite` → `main` merge.

**Next action (superseded 2026-11-17 19:05: T7/T8 are built — the run is hers to play now):** **her four answers (Q‑F … Q‑I in `PLAN.md` §12.6)**

**Next action (superseded 2026-11-17 18:38: her fourth pass happened — the readout works and produced §12):** **her fourth playtest** — press Play and read the corner panel: it names the active
state every frame, so the slide question now has an answer on screen. What is still hers to settle: whether the readout's
corner and size work for her, whether a slide should be jumpable (it currently is not, per her "only these two exits"), and
whether the climb/mantle distance stays acceptable. Then her call on merging `motor-rewrite` to `main`
(`mode-b-2026-11-13` is the revert point).

**Next action (superseded 2026-11-17: P8 was played — her verdict is the change list above):** P8 (her playtest) — the only gate left. The scene is open in the editor at `Assets/_Project/Scenes/99_MovementSandbox.unity`, play mode is stopped; press Play. What to judge: does the climb→mantle read as one move, can she tell where a dash lands, do the stance keys work under her hands, and is the wall hang worth keeping. Gates P1–P7 are measured and pass (numbers in `docs/tasks/2026-11-13_motor-rewrite.md`). After her verdict: one tuning session against the taste-debt rows, then decide whether `motor-rewrite` merges to `main` — **that merge is hers to say**, with `mode-b-2026-11-13` as the revert point. Vocabulary: plan steps **S1–S8 = ledger phases P1–P8** (P8 her playtest); the plan keeps its S# names.

Phase list: P0 scaffold — **done** · D15 Quaternius base + procedural identity — **chosen; exact pack deferred** · D4–D20 story/loop details — **historical or superseded where conflicting; optional undercurrent per D22** · D21 climb/flight movement sandbox — **built, awaiting human playtest** · D22 mechanics-first robot-AI action-game direction — **current** · movement iteration (mantle + directional dash) — **built + probe-verified 2026-11-13, awaiting her playtest** · first gameplay slice (hack console + security door + sentry drones + data spike) — **built + probe-verified 2026-11-13, unplayed** · authored mantle affordances (`PLAN.md` §10.5/§10.12, decided as D26: per-ledge point, gated climbability, all three editor tools) — **built 2026-11-13** (`MantlePoint` + `Mantle` layer, place-on-edge, validator window, gizmos; validator 0 errors on the sandbox) · motor architecture rewrite (`PLAN.md` §10.14 S1–S7 = P1–P7; five decisions taken as D25) — **built 2026-11-13 on `motor-rewrite`, compile-verified headless, every behavioural gate unrun**; 7 states, body rig still planned only · movement-set and combat-number tuning — **after the rewrite, one tuning session, one commit** · fun-first optional mechanics and robot-enemy/boss details — **remaining** · **movement-transition grace (`PLAN.md` §12: T7 dash speed, T8 coyote + landing slide, T9 re-probe + her playtest) — **planned 2026-11-17, waiting on her four answers (Q‑F … Q‑I); nothing built** · motor gate pass + her playtest (S8 = P8) — **her fourth pass done** · **transition grace — T7 + T8 built + probed 2026-11-17; T9 (her fifth playtest) next** · whole-project scope/schedule — **to be re-baselined before further implementation**.

## Key dates

| Date | Weekday | What | Who set it |
|---|---|---|---|
| 2026-11-08 10:00 | Sunday | **Mode B #1** — theme, art family, 5 mechanics, core loop. Slot passed without the session running; superseded by this session | hers, 2026-11-07 |
| 2026-12-04 | Friday | **Project deadline** | Chloe, 2026-11-10 |
| ~2026-12-15 | Tuesday | **Superseded deadline assumption** — prior "mid December" interpretation | agent, 2026-11-07; superseded 2026-11-10 by Dec 4 |

## Requirements log

- **2026-11-06 20:48** · session `20261106_204821_4957cccd` · Brief received in chat (18 bullet rows,
  transcribed verbatim to `docs/ASSIGNMENT.md`; no LMS screenshot exists, the pasted text is the source of
  record). Hardware/system requirements are unusually specific compared to `hero-shooter`: three bosses,
  Timeline-style cutscenes, **diegetic/spatial UI only**, six named traversal verbs, diegetic start and save,
  epic endgame, +5 free mechanics, free theme.
- **2026-11-17 18:38** · session `local-5265f39c6ad62db566d0e4d32ad9ce73b6f15e08f36d329b651eec2c1e82467b` · Her fourth pass,
  two asks: **coyote time** — "a small time frame where after the player is out the edge, they can still jump from that
  time" — and the same tolerance **before** a transition, "while airborne with speed holding cntrl, will go into sliding
  right after the player landed". Plus the readout defect above. Written as `PLAN.md` §12; mechanism mine, Q‑F … Q‑I hers.
- **2026-11-17 19:07** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · Mode B tower-level direction: dense, varied terraces along the interior walls; routes discovered among the density rather than continuous curved walks or a sparse, obvious path; secondary wall openings/rooms; occasional outward reaches at landmark points; top objective; destruction of the tower near the ending and the final boss in the ruins. Recorded in `DESIGN.md` §§1, 6, 8 and `DECISIONS.md` D29. Specific layouts and landmark identities remain open.
- **2026-11-17 19:15** · session `local-5265f39c6ad62db566d0e4d32ad9ce73b6f15e08f36d329b651eec2c1e82467b` · Movement accepted: "i'm satisfied
  with the movement like this for now". Two documentation asks: update the recent movement changes, and write the
  **movement schema into `DESIGN.md`**. Plus the standing rule for the tuning surface (verbatim): "the .asset files for
  data rates… the labels were written over after i edited them, with text like 'her request - 2026-11-17' that was not
  asked for, can be removed. these labels and data sheets should remain organized and clarified for when i need to edit
  them."
- **2026-11-17 19:30** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · Proposed post-movement direction: "I suggest we go ahead with starting creating the scene and levels, and also elaborating enemies. then we work on building each of these systems deeper." Record this as the focus to consider in the scope/schedule re-baseline, not yet as an implementation phase list; the plan's re-baseline gate still requires scope, cuts and phases to be set against 2026-12-04.
- **2026-11-06 20:52** · same session · Clarification from Chloe: "similar to hero-shooter in the way we will
  work on it, but it's a different project." So: new repository, new game, same working method — no
  continuation of the hero-shooter content.

- **2026-11-06 23:59** · same session · **Working-method trial**: two modes — (A) agent pass, one plan phase
  per session, autonomous to ~70 % of the project; (B) human pass, called by her, where taste decisions are
  asked and recorded, backed by a single-window design surface for tunable numbers. Written to
  `docs/WORKING_RULES.md`. Explicitly **not** project execution — no gameplay code until she names a mode.

## Decisions

- 2026-11-10 — **Premade open-library assets are accepted after theme/narrative are more settled**; early mechanic tests may use generic block prototypes. Search for suitable 3D, texture, and sound assets only after the setting/narrative direction is clearer. Chloe's choice; replaces the plan's forced coupling of theme to a preselected KayKit/Quaternius family and importing that pack before P1.
- 2026-11-06 — Project is a **new repo** at `/home/chloe/projects/action-adventure`, not a branch or a
  folder of `hero-shooter`. Working slug `action-adventure`; renameable until the first push, after the theme
  is chosen.
- 2026-11-06 — Created from the **URP blank template** (`com.unity.template.urp-blank-17.2.1.tgz`) by
  extraction, not by `-createProject`, because only explicit templates exist on disk (see `unity-maestro`
  `references/headless-project-creation.md`).
- 2026-11-06 — Dropped the template's `collab-proxy` and `visualscripting`; added ProBuilder, Cinemachine and
  MCP for Unity, plus the built-in modules a 3D game needs (`particlesystem`, `ui`, `physics`, `animation`,
  `audio`, `video`, `ai`, `uielements`, `imgui`, `jsonserialize`). Rationale: `hero-shooter` proved a missing
  `com.unity.modules.*` entry breaks compilation (`UnityEngine.ParticleSystem` did not exist until the module
  was added).
- 2026-11-06 — `Packages/manifest.json` keeps `com.unity.cinemachine: 3.1.7` while the editor resolves its
  bundled **6.6.0** (`Packages/packages-lock.json`, `source: builtin`). 6.6.0 is the Cinemachine 3.x API
  (`CinemachineCamera`, `CinemachineFollow`, `CinemachineThirdPersonFollow` all present under
  `Library/PackageCache/com.unity.cinemachine@1b8d58983403/Runtime/`). P1 code must use the 3.x names.

- **2026-11-07 00:05** · same session · Working-rules trial v1 answers (hers): **Q7** log the taste default
  and continue — a later taste decision may force a large rework, which is acceptable because mode A is the
  fast mode; **Q8** the design surface covers non-numeric choices too, including menus and HUD with arbitrary
  written text, all through the one interface; **Q9** one commit per tuning session (not one per change);
  **Q10** the rules stay local to this project while on trial, and are reviewed against results before being
  applied to other projects. Folded into `docs/WORKING_RULES.md` as revision 1.
  **Q10 superseded 2026-11-08**: she asked for the rules to be written as a skill usable in other sessions —
  the skill is `two-mode-work` (SKILL.md + `templates/WORKING_RULES.md` + `references/design-surface.md`).
  Adoption remains opt-in per project: the skill refuses to retrofit itself onto a project that has not
  adopted the modes, so "usable elsewhere" never became "silently applied everywhere".

- **2026-11-07 00:35** · same session · Plan answers (Q1–Q6): deadline **mid-December, no presentations**;
  wants an **itch.io page** and a **design document coherent with the theme and the decisions**; theme, the
  five free mechanics and the art/animation approach deferred to a **mode B session 2026-11-08 10:00**; builds
  **Linux + Windows**; code **written fresh** (no reuse from `hero-shooter`); art imported rather than authored,
  but must not look like programmer art. Applied as `docs/PLAN.md` revision 2.

- **2026-11-08 21:08** · same session · She asked for the two-mode rules to be promoted into a **skill**
  (`two-mode-work`) so other sessions load them. Written with the per-project adoption rule and a bootstrap
  template; the local `docs/WORKING_RULES.md` stays the project's own copy, not a mirror.
  Same check: the **mode B #1 slot (2026-11-08 10:00) passed without the session running** — no decision
  recorded, no `mode-b/2026-11-08` tag, tree clean. Superseded by the current session.
- **2026-11-10 20:57** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe set the project deadline to **December 4** (recorded as 2026-12-04, Friday). Accepted production direction: once theme and narrative are more settled, source premade 3D/textures/sounds from a popular open asset library (Kenny's is an example); early mechanic prototypes may use generic blocks. This replaces the plan's assumption that a particular KayKit or Quaternius family must be coupled to the theme and imported before movement prototyping. No library is chosen yet; browse only after the world premise is clearer.
- **2026-11-10 21:17** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe offered a **tentative world/story seed, not yet canon**: dissociation in sci-fi/psychological horror; room-sized computers and colorful wires connected to human bodies; mind uploads/brain interfaces; *Serial Experiments Lain* as inspiration; and an autonomous, impersonal AI-descended species that is not hostile and remains separate from humans. She also proposed all characters being women. Working-process preference: explore the ideas broadly, then reduce playable scope early rather than adding more later. See D3 in `docs/DECISIONS.md`; emotional focus and which parts become canon remain open.

- **2026-11-10 21:19** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose **human–AI coexistence as the story spine** (see D4 in `docs/DECISIONS.md`): the species' separate goals and mutual observation are central; interfaces provide the human-side texture. The AI species remains non-hostile by default. The initial fit problem with required combat/bosses was resolved by D6 below; the AI species is not assumed hostile.

- **2026-11-10 21:25** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose a player with **unusually direct access to the AI species**, through brain interface or uploaded mind (exact mechanism later resolved by D7). This replaces the outside-observer viewpoint proposal, makes coexistence playable at close range, and sharpens the encounter-source question; D6 chose human-built security systems rather than making the non-hostile AI species the enemies by assumption.

- **2026-11-10 21:28** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose **human-built containment/security systems around interface sites** (drones, defense rigs or similar human mechanisms) as the source of combat and bosses, explicitly keeping them distinct from the non-hostile AI species. This resolves the assignment/fiction conflict without turning the coexistence partner into an enemy; detailed systems and boss identities remain open (D6).

- **2026-11-10 21:30** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose an **embodied brain-interface player**, rather than a full mind upload or dual-state world (D7). This keeps first-person movement grounded while enabling observation/communication across the human–AI boundary; full uploaded-world traversal is not assumed.

- **2026-11-10 21:33** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose a **voluntary researcher/observer seeking to understand the AI species' independent goals** (D8). This motivates direct access without presuming hostility. The concrete playable task was then open; **superseded by D9**.

- **2026-11-10 21:35** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose the first playable objective: **restore a safe observation channel at one interface site** by navigating, solving and clearing human-built security systems without intruding on the AI species (D9). This gives a bounded playable slice; its meaningful consequence was open, then **resolved by D10**.

- **2026-11-10 21:38** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe decided the observation outcome supports humans leaving the AI species **independent and non-competing** (D10), and decided **every character, including the AI species, is presented as a woman** (D11). The species' form/voice/avatar design remains open and must reflect that presentation without erasing their non-human nature.

- **2026-11-10 21:41** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose the AI species' presentation as **distributed, non-humanoid presences with feminine identities/voices** (D12). This preserves non-human independence and separates them from human security machines. Their signals/behavior must still visibly read as animated characters for the assignment; sound and spatial VFX matter.

- **2026-11-10 21:46** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe decided **sci-fi coexistence is the tone; body/wire horror is an occasional motif, not a core style rule** (D13). The premise is now clear enough to start researching licensed/open asset candidates; final style/pack remains Chloe's decision after visual review.

- **2026-11-10 21:51** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · broad, source-verified comparison of Kenney, Quaternius and Poly Haven candidates is documented in `docs/ASSET_CANDIDATES.md`, with publisher preview images and checked licence/coverage details. No pack was downloaded/imported or chosen; Chloe owns the visual-direction choice after reviewing the previews. That immediate visual-choice next action was superseded at 22:16 by D14's request to expand the search and compare non-pack approaches.

- **2026-11-10 22:16** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe's choice: keep Quaternius interesting but continue searching and compare alternatives to premade asset packs (D14). The expanded comparison, including more pack families and pack/hybrid/custom/procedural approaches, is documented in `docs/ASSET_CANDIDATES.md`. No pack or workflow selected; no candidate imported.

- **2026-11-10 22:26** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose Quaternius as the solid premade base plus procedural identity—VFX/shaders, some procedural geometry, animated visuals—and acknowledged the added scope while saying procedural visuals are a particular interest. Recorded as D15; exact pack and procedural visual choices remain open; no downloads/imports.

- **2026-11-10 23:02** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe gave an exploratory direction for AI embodiment: procedurally animated, arthropod-inspired machine bodies with stepping legs/segmented joints; they interact in nature, avoid human settlements and form remote ones. Their purpose/niche remains unclear to her from distant observation (D16). Recorded as exploratory, not fixed canon; no implementation.

- **2026-11-10 23:07** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe selected resource gathering/transport as the AI's first behavior observed from a distance, accepting that it hints at a niche and adds resource props/behavior (D17). D18 defers the actual material/props until the core loop and scope are clearer; purpose/niche remain unresolved.

- **2026-11-10 23:17** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose to defer material design until core loop/scope are clearer, keeping only resource gathering as a behavior decision (D18).

- **2026-11-10 23:24** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe chose an observation/puzzle-led core-loop emphasis: inspect environment/interface, interpret clues/solve access puzzles, handle occasional security encounters, then observe the machines. Required enemy/boss content remains but must not make combat the loop's center (D19).

## 2026-11-12 requirement and verification

- **2026-11-12 09:51** · session `local-8da597a43bdddcaf529fe73f9857e11c3dc16102114a011f6fa4f2af29cb9dc3` · Chloe switched this project session from Integration to Offloading and authorized a bounded movement prototype now instead of waiting to specify the five puzzle mechanics. Her choices: compare climb and flight in a sandbox; prioritize precise/readable control. This is a scoped exception, not full scope/schedule approval. See D21 and `docs/features/movement-sandbox.md`.
- **2026-11-12 14:34** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe narrowed the narrative to a robot-AI-controlled place; a human with a brain interface hacks systems, moves through levels and defeats robot enemies. She wants fun and cool mechanics to be the focus and narrative construction not to constrain gameplay. Earlier themes are optional undercurrent. Recorded as D22; supersedes the current-story constraints in D4, D6, D8–D10, D19 and D20. D21's bounded movement prototype remains the only authorized gameplay implementation.
- **2026-11-12 15:15** · session current · **Two new cross-class requirements** (D23): (a) a **level design** assignment — a design document arguing for a level, with blueprints; (b) a **3D animation** assignment — **3 enemy characters in 3D, 1 of them a boss, 8 animated actions distributed across the three**. Both use this project as the final product. The initial project requirements came from the programming class; these two come from separate classes. **Prioritization strategy**: concentrate polish on the animation-class characters (especially the boss among them) and the level-design document; deliberately reduce polish/scope on the other 2 programming-class bosses to protect delivery of these specific requirements. See D23 in `docs/DECISIONS.md`.

## 2026-11-13 requirements and playtest

- **2026-11-13 20:28** · session `local-151191a7ee6a16325423b78a36786e6f00ce0fb5bec6d0fba8a2f428bbf3c6b3` · **First human playtest of the climb/flight sandbox** (hers, verbatim): "i played the
  sandbox. feels awkward and bad. climbing doesn't let the player actually go over and on top of the wall, and flying
  is not meant to be a freefly without limits. we can have a quick dash flight that goes in any direction so the
  player can propell themselves up. i'm still thinking what the movement is going to be set as." Two findings:
  climbing must top out onto the surface; flight must become a bounded directional dash. The movement set as a whole
  is **not decided** — nothing built here is a final movement design.
- **2026-11-13 20:28** · same session · **Her read on the awkwardness, plus a scope instruction** (verbatim): "let's keep testing
  but also developing more of the features. the awkward will be more filled out when there's stuff to do with all
  the planned mechanics." So: keep iterating on feel through playtests, and in parallel build the planned mechanics —
  the bare gym is not where the feel question gets answered. This widens work beyond D21's movement-only prototype
  within this sandbox; it is **not** a re-baseline of the whole project (still owed before 2026-12-04). Mechanic
  choices the brief does not fix are the agent's, with taste defaults logged in Taste debt.

## 2026-11-13 21:0x — playtest 2 and mode B

- **2026-11-13 21:19** · session `local-151191a7ee6a16325423b78a36786e6f00ce0fb5bec6d0fba8a2f428bbf3c6b3` · **Second playtest (hers, verbatim fragments):** "climbing mantle is inconsistent and feels
  weird"; "the rate going up is too slow, and the mantle is quick in comparison"; the test wall "is constructed weird,
  it's two pieces" (wall cube + top floor cube) so "the climbing state gets ambiguous about which cube piece it's getting
  the track to mantle and gets stuck in between"; "not sure where to look when mantling ... looking up above the wall
  mantles more consistently but looking more down gets stuck"; "if i look up, i'm disoriented about where i actually am
  stepping once i mantle". Dash: "flying dash is fine ... it gets up and i can go up the platforms", but "disorienting
  sometimes because i have to look up to dash up, then don't know where i'm landing". Enemies/hacking: "all fine for now
  ... good to have some base for it".
- **2026-11-13 21:19** · same session · **Movement set to carry (hers, verbatim):** "stealth movement, crouching, walking,
  sprinting, climbing, mantling, jumping from wall, hanging from wall, prone crawling, jumping, crossing over obstacles,
  flight dash (maybe, undecided if we'll use it) etc, we continue prototyping". **Flight dash is conditional** — it
  exists, its permanence is undecided.
- **2026-11-13 21:19** · same session · **Architecture requirement (hers, verbatim):** "there needs to be changes to that player
  controller to take in more movement options and constrained in some specific ways sometimes. we'll add more movement
  options soon, it needs a decent architecture behind it." One motor with named states and explicit transitions,
  per-state look constraints and a channel for feedback — not more branches in one `Update`.
- **2026-11-13 21:19** · same session · **Feedback requirement (hers, verbatim):** "all this movement will need some animation and
  feedback to the player, for legibility of what's happening. like some arms and legs moving in front of the camera,
  camera shaking sometimes"; "when climbing and in some other movements we can constrain the camera look while that
  movement happens"; "perhaps a slightly higher FOV for that legibility too."
- **2026-11-13 21:19** · same session · **Mode switch:** "go mode B for defining these types of decisions" → **Human pass** from now
  on: options with costs first, build second, one commit per tuning session off checkpoint tag `mode-b-2026-11-13`.

- **2026-11-13 21:28** · session `local-151191a7ee6a16325423b78a36786e6f00ce0fb5bec6d0fba8a2f428bbf3c6b3` · **Mode B round 1 answered** (five decisions, verbatim in `DECISIONS.md` D25): hybrid verb
  scope for this pass (crouch/prone, walk/sprint tiers, wall hang, wall jump, climb/mantle rebuilt, flight dash untouched);
  climb yaw free + pitch clamped, mantle on a short script allowing a slight clamped drift; **dash now follows the movement
  input with `Space` for lift, plus a world-space landing marker**; climb 4.2 m/s with a 0.5 s fast-pull-then-settle mantle
  keeping momentum; **body rig (hands + legs, placeholder body) planned only, not built** — but the motor must expose the pose
  block and events it will need. Plan and gates: `docs/PLAN.md` §10. **Nothing implemented yet**; tag `mode-b-2026-11-13` is
  the pre-rewrite checkpoint.

- **2026-11-13 21:38** · session `local-151191a7ee6a16325423b78a36786e6f00ce0fb5bec6d0fba8a2f428bbf3c6b3` · **Her proposal: mantle affordances authored at the level** (verbatim): "it would be better
  even for level design and the feedback problems we have to actually have it deffined at the level where the player can mantle
  in relation to a wall- this would be another architecture change and allows more options for the level design and movement. so
  the mantle contract test wouldn't depend on where the player is looking ever, or checking clearence for the surface, those
  things were already designed at the level." Recorded as a **requirement, not yet a decision**: it supersedes the runtime
  probe in `PLAN.md` §10.5 in principle, and §10.12 holds the three authoring options with their costs. She asked how it is done
  in the editor; the answer (component, gizmos, placement tool, validator, runtime registry) is in §10.12.
- **2026-11-13 21:45** · session `local-151191a7ee6a16325423b78a36786e6f00ce0fb5bec6d0fba8a2f428bbf3c6b3` · **Mode B round 2 answered** (D26): per-ledge
  `MantlePoint` with an authored exit · climbability **gated** on that data (no data = no climb) · **all three** editor tools
  (gizmos, click-to-place, validator). Consequence: the runtime ledge probe, highest-surface rule, ray fan and clearance test
  are all deleted; look direction cannot participate in a mantle.
- **2026-11-13 21:45** · same session · **Halt (verbatim):** "halt, dont build now. just write plans." Writes stopped immediately. Two seed
  scripts written before the halt were moved out of `Assets/` to `~/.hermes/cache/scratch/mantle-draft/` (never compiled,
  never wired) so the editor cannot pick up a half-built file; the pass now waits on an explicit go. Delivered instead:
  `PLAN.md` §10.5 (the authored mantle contract, rules R1–R8), §10.12 (data model + editor workflow), §10.13 (per-verb spec
  for the seven verbs this pass) and §10.14 (implementation sequence S1–S8 with a gate per step).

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

## Open questions (hers)

1. **Five optional mechanics** — after the climb/flight playtest, choose for fun and identity; D20's old examples may inspire but do not need to serve a story objective.
2. **Robot-enemy designs/behaviors and three boss identities/placement** — details remain open.
3. **Reduced playable scope and schedule** — Chloe decides ambition/cuts after movement playtest.
4. **Exact Quaternius pack/version and asset scope** — wait for mechanics and the re-baseline.
5. **Design document language** — Chloe decides before finalizing it.

## Evidence

- `Logs/import-1.log` → `Exiting batchmode successfully now!`, `grep -c "error CS"` = 0; `Library/` = 1.1 G;
  `Packages/packages-lock.json` = 43 packages.
- `Logs/import-2.log` → same two checks after the folder tree was created (`.meta` files generated).
- `Assets/_Project/**` folder tree exists; `Assets/Settings/` holds the template's URP PC/Mobile assets and
  volume profile.
- **2026-11-13** (live editor, MCP for Unity v10 on :8089, full commands in
  `docs/tasks/2026-11-13_movement-and-slice.md`): 0 `error CS`; scene rebuilt 15 → 30 root children with
  `missing=[]` across every serialized reference. Mantle: ledge probe returns the landing top at
  `y=5.32` from player `y=4.00` and the mantle ends at `(-7.000, 5.320, 8.070)` grounded, with no
  trigger from `y=0.5/2.0/3.3`. Dash: direction `(0.000, 0.707, 0.707)` on a 45°-up look, apex
  `y=3.064`, settles back to `y=0.080` (bounded, no hover), `F` edge starts it (`DashesStarted` 0→1).
  Contact damage 100 → 52 HP over 4 hits; 3 data spikes take a sentry 30 → 0 and destroy it (`Kills=1`);
  hack at 0.8 s reads 0.50 progress and on completion opens the door (`blocker.enabled=false`, `1.50 →
  4.70`), disarms its sentry and sets the label to `LINK ESTABLISHED`. **No human has played the new
  build; feel is unvalidated.**
- **2026-11-13 22:2x–22:39, headless (this session)** — `Logs/import-motor.log`: 0 `error CS`,
  `Exiting batchmode successfully now!`, `Assembly-CSharp.dll` + `Assembly-CSharp-Editor.dll` rebuilt.
  `Logs/build-scene-motor3.log`: `Movement sandbox built at
  Assets/_Project/Scenes/99_MovementSandbox.unity …`, 0 `warning CS`, no `is null after wiring`, no
  `no serialized field`; `MantleTooling` → **3 points, 0 errors, 3 warnings** (Vault Wall Back, Vault
  Wall East, Security Door look climbable with no point within 3 m). Authored exits read out of the saved
  scene: climb wall `(-7.00, 5.32, 8.10)`, hang wall `(2.00, 3.22, 2.15)`, vault west `(8.55, 3.02, 4.00)`;
  the climb exit's `y=5.32` is the same surface the retired runtime probe found. 0 references to the
  deleted controller's GUID remain in the scene.
- **2026-11-13 23:4x–23:59, live editor, play mode** (her go: "ok to probe verify, mcp server is running now") —
  headless auto-start was off and the editor she had launched at 22:54 died with the session restart at 23:16, so
  the session cleared the stale `Temp/UnityLockfile`, set `MCPForUnity.AutoStartOnLoad`/`UseHttpTransport` in
  `~/.local/share/unity3d/prefs`, and relaunched the GUI editor with `XAUTHORITY=/run/user/1000/.mutter-Xwaylandauth.*`
  (without it Unity exits with `cannot open display :0`) — the bridge then auto-started on :8089. Probes: 22
  serialized references all non-null; 3 mantle points; R1 gating; mantle 4/4 (0.000–0.060 m from the exit, 0.50 s);
  climb 4.20 m/s with automatic top-out; climb camera ±35°/78/−5° roll; dash direction dot 1.000 with body forward
  and right, no input = (0,1,0); landing marker 0.147 m; standing/climb/prone clamps ±82/±35/±45; mantle script ends
  yaw 0.0 / pitch 8.0 with drift held to ±8°; stances 3.20/6.00/1.80/0.90 m/s, capsules 1.80/1.20/0.70, eyes
  1.62/1.15/0.55; headroom refusal under the 1.35 m duct and stand-up in the open; hang 0.25 s → 2 s at 0.000 m
  drift; wall jump dy +0.16 dz −2.00; poses per state; `Landed`/`Dashed`/`Mantled`/`WallGrabbed` all logged; slice
  30→0 in 3 spikes (`kills=1`), contact 12/hit, hack 0.50 @0.8 s → door open, blocker off, sentry disarmed.
  **Four defects found and fixed in the pass** (see Status). Play mode exited cleanly, 0 `error CS`.
  **No human has played the new build.**

## Evidence — 2026-11-17 18:15 (play mode, third pass)

Readout live in play mode: `STATE   Locomotion / tier    Walk / speed   0.0 m/s / ground  yes`, updating every frame
(`frame=8293` when sampled). Slide exits with synthesised input on the 32° ramp at 8 m/s: `D` held → `Slide` 9.13 m/s,
`W` held → `Slide` 8.94, `Space` → `Slide`, Ctrl released → `Locomotion`, flat ground → exit at `2.08 m/s`
(`slideStopSpeed` 2.0, `slideMinSpeed` 5.5). Compile 0 `error CS`; scene rebuilt; validator 0 errors / 5 warnings.
Note for the next session: **play-mode requests are dropped while the editor is importing the rebuilt scene** — the first
two `isPlaying = true` calls did nothing and only the third took.

## Evidence — 2026-11-17 15:05 (play mode, second pass)

Numbers and commands: `docs/tasks/2026-11-17_feel-pass.md` (round 2 section). Climb gap `1.00 → 0.40`; mantle
`bodyYaw 0.0` with pitch `42.2 → 32.3` (budget 10, not 42 → 8); bob peak-to-peak walk `0.036 m` Y / `0.021 m` X vs sprint
`0.045 m` Y; look smoothing `0.438°` first frame, `80.6/84.8°` after 53 frames; slide eye policy `0.85` and `5.00 → 7.26 m/s`
downhill with `controller.isGrounded` read every tick. Compile: 0 `error CS`; console after the probes: no exceptions.
Her unstaged tuning committed as `248b962` (data files only).

## Evidence — 2026-11-17 14:35 (play mode, regenerated scene)

Full commands and every number: `docs/tasks/2026-11-17_feel-pass.md`. Summary: 0 `error CS`; dash direction `y=0.000` for
W/D/A/S/W+D and no-input = camera forward `(0.728, 0.000, 0.686)`; real dash `26 m/s × 0.18 s` → `tier=Sprint` → `Walk`
under 4.0; capsule `1.8 → 1.2` instant, growth spread over 0.18 s; eye `1.62 → 1.15` blended; bob amplitude 0.035 m;
`amber_from_floor=False, amber_from_stepB=True, green_from_floor=True`; `Space → Climb → (release) Climb → (Ctrl) Air`;
mantle three columns `dx=0.00`; slide `6.00 → 6.91 → 7.74` down a 32.3° ramp then `6.48` on the flat; validator 0 errors /
5 warnings (2 new band-vs-base, 3 pre-existing). Console after all probes: no exceptions.

## Scope/schedule re-baseline is pending

The complete 2026-12-04 playable scope and phase schedule remain unbaselined. D21 authorizes only the bounded climb/flight movement sandbox; do not treat D22's mechanics-first direction as approval for unrelated implementation. D22 makes the current frame a robot-AI-controlled place with brain-interface hacking, movement and robot enemies; previous coexistence/observation/AI-ecology ideas are optional subtext. D19/D20 are superseded where they constrained play to observation or restoring a safe channel. Five optional mechanics and robot-enemy/boss designs remain open. Quaternius is still the eventual base, but exact package contents/import are unverified. Three pre-existing working-tree changes remain untouched: `ProjectSettings/Packages/com.unity.probuilder/Settings.json` (modified), `ProjectSettings/QualitySettings.asset` (modified), and `notes.md` (untracked). **2026-11-13:** a fourth path appeared — `ProjectSettings/URPProjectSettings.asset` gained one field (`m_ProjectSettingFolderPath: URPDefaultResources`) written by the running editor during this session; it is not hers and was deliberately left uncommitted. **2026-11-17:** two more `ProjectSettings` paths appeared. `ProjectSettings.asset` gained `runInBackground: 1`, which **I
set** through a probe so the play loop would tick while the editor was unfocused (it was not ticking, and the first two
play-mode requests were silently dropped) — harmless for a prototype, not hers, and revertible in one line.
`TimeManager.asset` was rewritten by the editor into `serializedVersion: 2` on its own. Both left uncommitted.

**Also not mine:** `Assets/_Project/Scenes/99_MovementSandbox.unity` shows 445 changed lines of URP re-serialization (`UniversalAdditionalLightData` added to the lights) that the editor wrote on its own refresh while the scripts were being added; the committed scene at `601f221` is the one she played, and the scene regenerates from `MovementSandboxBuilder` in one menu click either way. Left uncommitted rather than committed under my name.

## Documents

| Doc | Role | Authority |
|---|---|---|
| `docs/DESIGN.md` | the design as it is; edited in place, `TBD` marks open slots | claims to win over any other project file that disagrees. **Landed 2026-11-13 20:39 in commit `dd33b7e`, authored as Chloe but not written by this session** — and it already quotes this session's numbers (dash 20 m/s / 0.18 s / 0.45 s cooldown / 1 air dash / 0.32 kept; mantle 0.3 s, rise ≤ 1.55 m; sentry patrol 1.7, chase 2.9, sight 14, contact 1.5 m / 12 dmg), so whoever wrote it read this session's uncommitted code. Its movement, hack (`Q`, hold) and sentry content matches what is built. |
| `docs/DECISIONS.md` | reasoning, alternatives, dates behind a choice | history; a decision here does not override DESIGN.md |
| `docs/PLAN.md` | the build plan | intent; superseded where DESIGN.md differs |
| `docs/features/*.md` | what is built, and how it was verified | state of a system as built |

**Design-vs-build gap found 2026-11-13:** DESIGN.md §3.6 says the player is "stationary and vulnerable"
while linking. `HackConsole` does not enforce that — the player can walk away mid-hack and the progress
simply pauses out of range. Either the code enforces the cost or DESIGN.md drops the claim; that is a
design decision, not a mechanical one.

## Nothing shared

Single-author repo (Chloe); the ledger stays tracked in `docs/`. A second writer was active in this tree
during the 2026-11-13 session (see Documents), so a future session should re-read `git log` before
assuming this ledger is the newest statement in the repo.

## Taste debt

| Date | Defaulted in | Value taken | Decision it needs |
|---|---|---|---|
| 2026-11-06 | P0 scaffold (mode A) | Working slug `action-adventure`; project name not chosen | Theme + game title (PLAN §8 Q2) |
| 2026-11-12 | Movement sandbox | Provisional values: walk 5 m/s, ground acceleration 24 m/s², jump height 1.4 m, gravity −22 m/s², mouse sensitivity 0.08, climb speed 3.2 m/s, wall reach 1.05 m, flight speed 6 m/s, flight acceleration 18 m/s² | Chloe playtests and retunes movement feel |
| 2026-11-13 | Dash replaces free-fly | Provisional: dash speed 16 m/s, dash duration 0.16 s, cooldown 0.45 s, 1 air dash (refreshed on ground), mantle 0.28 s — chosen for legibility, not tuned | She decides the movement set; retune after her next playtest |
| 2026-11-13 | Motor rewrite (offload) | Walk **5 → 3.2 m/s** (a feel change she has not played), sprint 6.0, crouch 1.8, prone 0.9; keys `C` crouch / `Ctrl` prone / `E` climb / `Space` wall-jump / `F` dash; eye heights 1.62 / 1.15 / 0.55; camera clamps ±35° climb, ±20° yaw + ±35° pitch hang, ±45° prone, ±8° mantle drift; mantle exit momentum 1.7 m/s; no-input dash = straight up; climb roll 5° | Her playtest: these are legibility defaults, and the walk-speed cut and the keys are the two most likely to be argued with |
| 2026-11-13 | Mode B round 1 | Climb 4.2 m/s and mantle 0.5 s fast-pull-then-settle are **hers** (D25). The default set around them is not: proposed keys `C` crouch / `Ctrl` prone / `Space` wall-jump / `E` climb, FOV 75 base → sprint+dash 82, climb 78, prone 72, camera clamps ±35 climb / ±20 hang / ±45 prone, shake amplitudes | Confirm or change in the next playtest; the keys are the ones most likely to be argued with |
| 2026-11-17 | her playtest (P8) | The six stance/camera/feel rows above are **answered and now built** (T1–T5): keys are her scheme, sprint is momentum-driven, dash horizontal-only, marker scrapped, every speed +30 %, mantle exit projected. Cleared from this list | — |
| 2026-11-17 | **her own data tuning, committed `248b962`** | stand 1.68, eye stand 1.54, eye prone 0.45, crouch 2.3, prone 1.2, `groundDrag` 3, bob amp 0.03 / reference 8 | These are hers now, not debt: they arrived as file edits. Her remaining calls in the same files: `mantlePitchBudget` (10; 0 = no mantle pitch), `lookSmoothing` (0.05; 0 = raw), `climbStandoff` (0.38), `slideEyeHeight` (0.85) |
| 2026-11-17 | Feel-pass numbers I chose to make §11 buildable, now in the build | bob **0.035 m** at walk · stance blend **0.18 s** · prone hold **0.22 s** · `groundDrag` **3.5** · `sprintExitSpeed` **4.0** · sprint steer **220 °/s** · slide **4.5 m/s / 8° / cap 9 / friction 6+0.25v / steer 90 °/s / capsule 1.0** · amber approach **stair 1.2 m + 2.4 m** · slide ramp **32.3°** | Her replay says which of these move; all of them are one asset edit |
| 2026-11-17 | **Transition grace (D28)** | `coyoteTime` 0.10 · `slideLandBuffer` 0.10 · `jumpBufferTime` 0.10 | **ACCEPTED 2026-11-17** — "i'm satisfied with the movement like this for now". Closed by her instruction, not tuned: nothing is planned against it, and each value is still one asset edit if it comes back |
| 2026-11-17 | Feel-pass defaults I take to make §11 buildable (original list) | walk bob **0.035 m at walk, scaling with speed, suppressed in crouch/prone/air**; stance transition **0.18 s**; slide numbers (**trigger 4.5 m/s**, flat friction **6 m/s²**, downhill accel **gravity × sin(slope)**, cap **9 m/s**, crouch-height capsule **1.0 m**); prone hold threshold **0.22 s**; the amber approach step **2.6 m** (no-input dash left this row — her Q‑C answer made it camera forward, hers) | Any of these that your next playtest reads as wrong is a change, not a debate — say which and T-numbers move |

## Issues

| Date | Issue (their words) | Severity | Status |
|---|---|---|---|
| 2026-11-13 | "climbing doesn't let the player actually go over and on top of the wall" | blocks-use | accepted — mantle onto the ledge, built this session |
| 2026-11-13 | "flying is not meant to be a freefly without limits. we can have a quick dash flight that goes in any direction so the player can propell themselves up" | friction | accepted — free-fly toggle removed, replaced by a bounded directional dash |
| 2026-11-13 | "climbing mantle is inconsistent and feels weird" | friction | open — rewritten as a committed mantle on an authored exit; **probe: 4/4 landings on the authored exit in 0.50 s**; feel still hers to judge |
| 2026-11-13 | "the rate going up is too slow, and the mantle is quick in comparison" | friction | open — **probe: climb 4.20 m/s, mantle 0.50 s** (her numbers); feel still hers to judge |
| 2026-11-13 | "the climbing state gets ambiguous about which cube piece it's getting the track to mantle and gets stuck in between" | blocks-use | open — removed by construction (authored exit, committed mantle, no surface resolution); **probe: no state rests between the cubes at any of four grab heights**; her replay still the closing evidence |
| 2026-11-13 | "if i look up, i'm disoriented about where i actually am stepping once i mantle" | friction | open — **probe: mantle script ends at the exit yaw with pitch 8°, drift capped at ±8° under adversarial input**; also ±35° climb, ±20° hang, ±45° prone |
| 2026-11-13 | "i have to look up to dash up, then don't know where i'm landing" | friction | open — **probe: dash direction follows input (no input = straight up), landing ring within 0.147 m**; feel still hers to judge |
| 2026-11-17 | "the keybinds are awkward" | friction | **fixed 2026-11-17 — built**: `Space` jump/climb/wall-jump, `Shift` dash, `Ctrl` tap/hold; state chain probed (task doc T3). Her replay is the closing evidence |
| 2026-11-17 | "landing indicator itself is confusing, not accurate. prefer to scrap it" | polish | **fixed 2026-11-17 — built**: marker object and script deleted, dash horizontal-only with y=0.000 at every input and pitch |
| 2026-11-17 | "one climbable wall, pressing the climb button was inconsistent that sometimes didn't climb at all- the orange one" | blocks-use | **declined as a defect 2026-11-17** — the band is `-0.2 … 3.2` against an exit at y 5.32, so the grab is illegal below feet y 2.12 and legal above it; her Q‑E answer: "keep the bands as they are; a high wall is grabbed from a jump or a higher ledge". The fix is the key (T3) plus a jumpable 2.6 m approach step, since the height-less dash killed the old route |
| 2026-11-17 | "mantle ... goes to one specific position above the wall, not preferable, doesn't feel natural" | friction | **fixed 2026-11-17 — built**: exit projected to her column; three columns (−8.60 / −7.00 / −5.40) each end at dx = 0.00, same height and inset |
| 2026-11-17 | "walk speed still feels too slow, feels dragging" | friction | **fixed 2026-11-17 — built**: walk 3.2 → 4.16 and every other speed ×1.3 (dash 26, climb 5.46, wall jump 5.2/6.5); feel is hers on replay |
| 2026-11-17 | "sudden change to the camera height when going into crouching or prone feels bad" | friction | **fixed 2026-11-17 — built**: capsule growth over 0.18 s (peak 0.080 m/frame vs a 0.60 m snap), eye height blended in the rig |
| 2026-11-17 | "climbing: ok 50%" | polish | open — the two halves she named: the key (T1/T3) and the climb's feel (hers to re-judge after T3) |
| 2026-11-17 | "the player body looks to be floating up away from the wall itself, it should close in toward the surface" | friction | **fixed 2026-11-17 — built**: climb closes to `climbStandoff` 0.38 m (measured 1.00 → 0.40 over 20 ticks) instead of holding the grab distance |
| 2026-11-17 | "mantle currently rotates the camera at the axis that tilts the camera" | friction | **fixed 2026-11-17 — built**: measured `bodyYaw = 0.0` through the whole mantle with pitch swinging 42° → 8°; pitch is now capped at `mantlePitchBudget` 10° (42.2 → 32.3), yaw alignment kept |
| 2026-11-17 | "walking head bob looks bad … not linearly scaled with velocity … smoothing … a slight horizontal too" | friction | **fixed 2026-11-17 — built**: exponent 0.35 on the speed ratio (sprint 1.25× walk), `bobSmoothing` 0.09 s, `bobLateral` 0.6; her own amplitude/reference values kept |
| 2026-11-17 | "want to add a smoothing of the camera look generally" | polish | **fixed 2026-11-17 — built**: `lookSmoothing` 0.05 s on the delta; 0.438° on the first frame of a 1.6°/frame move |
| 2026-11-17 | "slide … also add the lower eye height to it … should accelerate with gravity when going down a slope - doesn't look like this is happening" | friction | **fixed 2026-11-17 — built**: `slideEyeHeight` 0.85 published in the policy; downhill pull re-measured with the real grounded flag (5.00 → 7.26 m/s); last normal retained on a missed probe, stick −2 m/s |
| 2026-11-17 | "dash: ok" · "crouch, prone: ok" · "mantle: ok landing" · "walk speeds: ok" | — | **approved 2026-11-17** (her words) — the six rows those replace stay closed |
| 2026-11-17 | "i need to know which movement state i'm currently in, as a debug display, written on some corner of the screen" | blocks-use | **fixed 2026-11-17 — built**: `MotorDebugHud` over a builder-authored canvas; live text verified in play mode |
| 2026-11-17 | "if i press WASD or any other button, it goes to that other mode of movement and away from sliding … sliding should only go out if: stopped holding cntrl or velocity below threshold" | blocks-use | **fixed 2026-11-17 — built**: the `walkAgain` exit is gone and jump/dash no longer leave a slide; `slideStopSpeed` 2.0 is separate from `slideMinSpeed` 5.5. Probed: D/W/Space all keep `Slide`; flat exit at 2.08 m/s |
| 2026-11-17 | "when clicked dash, state is dash- but speed shows 0.0 m/s. only after going to sprinting, the speed updates" | friction | **fixed 2026-11-17 — built (T7)**: `DashState` writes `PlanarVelocity` and `Pose.Speed`. Probe: `StartDash` → `HorizontalSpeed 26.00`, `PlanarVelocity (0,0,26.00)`, `Pose.Speed 26.00` after one tick. Evidence `docs/tasks/2026-11-17_transition-grace.md` |
| 2026-11-17 | "while airborne with speed holding cntrl, will go into sliding right after the player landed- not just count sliding when the player is on the ground" | friction | **fixed 2026-11-17 — built (T8)**: the air latch is set while `CtrlHeld` above `slideMinSpeed` and consumed by the landing. Probe: latch 0.10 while airborne at 6.00 m/s → landing (`Ctrl` still held, no fresh edge) enters **`Slide` at 6.00 m/s**; the same landing without the latch stays `Locomotion`. Her replay is the closing evidence |
| 2026-11-17 | "the .asset files for data rates… the labels were written over after i edited them, with text like 'her request - 2026-11-17' that was not asked for, can be removed. these labels and data sheets should remain organized and clarified for when i need to edit them" | friction | **fixed 2026-11-17** — every dated provenance removed from both profile scripts' headers and tooltips, fields regrouped by system with units and effects, both assets re-saved in that order. Rule recorded as **D30**: the tuning surface names what a number does, never who chose it or when |
| 2026-11-17 | "mantle and climbing distance: ok fine but still feels slightly dissatisfying but we can move on" | polish | **accepted 2026-11-17** — not fixed by her instruction; the standoff (0.38) and mantle pitch budget (10°) are the two knobs if it comes back |

## 2026-11-13 12:5x — remote created, D23 docs committed

- `github.com/dollythecamus/action-adventure` created **private** (coursework default; make it public with
  `gh repo edit dollythecamus/action-adventure --visibility public`), `origin` set, `main` pushed:
  `c7fad4f` = `git ls-remote origin main`, 124 tracked files, 2 LFS objects uploaded. **Before today this repo
  had no remote at all — it had no backup.**
- Committed the pending D23 docs block (`docs/DECISIONS.md`, `docs/PLAN.md`, `docs/PROJECT_LEDGER.md`) as
  `c7fad4f` so the remote carries the current three-class scope. `notes.md` and the two `ProjectSettings`
  edits are hers and were left uncommitted and untouched.
- No play mode run, no code change. Next action is unchanged: Chloe's climb/flight playtest.

## Evidence — 2026-11-17 19:05 (play mode, T7 + T8)

Everything, with the probe transcripts: `docs/tasks/2026-11-17_transition-grace.md`. Compile 0 `error CS` (whole
`Logs/Editor.log`), `Assembly-CSharp.dll` rebuilt 18:46:57. **T7:** `StartDash` → `HorizontalSpeed 26.00`,
`PlanarVelocity (0,0,26.00)`, `Pose.Speed 26.00` after one tick. **T8:** coyote fires (vY **7.50**, `CoyoteJumps 1`) /
refuses outside the window (**-2.35**, 0); two presses inside the window → **one** launch; buffered press → **7.85** on the
touchdown frame, `BufferedJumps 1`, no `Locomotion` handover; `Ctrl` held at 6.00 m/s in the air → latch **0.10** → landing
enters **`Slide` at 6.00 m/s** with no fresh edge, while the same landing without the latch stays `Locomotion`; the old
ground-edge path still slides. Clock: refills to **0.100** on the ground, **0.000** in the air — the one-frame step is the
0.333 s clamped frame after an MCP call, 3× the grace, so **consumers were verified at dt = 0.016** and the decay curve
cannot be resolved in this editor without lowering `maximumDeltaTime`. **Not verified: the device path** (state-seam
measurement, as labelled in the task doc) and **feel**.

## Last verified

2026-11-17 19:32 (-03) — **status question answered from the plan, read-only on code.** Measured this pass: one scene exists
(`Assets/_Project/Scenes/99_MovementSandbox.unity`), **0 `.anim` assets**, and **no player build anywhere in the tree** (no
`*.x86_64`, `*.exe`, `Build*/`, `*_Data/`), so the itch.io/`P1x` delivery gate has nothing behind it yet. Deadline
2026-12-04 is **17 days** out. Two stale plan lines corrected in place: §6's schedule row still read "Next: Chloe's playtest
and movement feedback", and §5 still called the climb/flight sandbox "the only approved prototype" with "her playtest is
next" — the movement sprint is done and accepted.

## Last verified

2026-11-17 19:15 (-03) — **documentation pass, no behaviour touched.** `refresh_unity` compiled the rewritten profile
scripts: `Assembly-CSharp.dll` rebuilt 19:12:30, **0 `error CS`** in `Logs/Editor.log`. Both assets re-saved through the
editor and their name→value maps compared before/after (72 keys `MovementProfile`, 32 `FeedbackProfile`, **0 differences**,
no key added or lost); all 62 + 22 `public float/int` declarations in the two scripts compared against `HEAD` (0 missing,
0 added, 0 defaults changed), so the relabelling is text-only. `DESIGN.md` §3.7 added, §3.3 and §15 corrected;
`docs/features/motor.md` round 4 added and its stale rows fixed. Play mode was not entered this pass. Her five
`ProjectSettings/*` edits and `notes.md` remain uncommitted and untouched. **This ledger, `DESIGN.md` and `DECISIONS.md`
also carry another session's in-flight work** (`D29` + the tower world text, session
`local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3`) — preserved verbatim, not authored here.

2026-11-17 19:05 (-03) — **live editor, play mode entered and exited by this pass.** Ten files committed in `6320b97`
(nine under `Assets/`, one doc); compile 0 `error CS`; the T7 and T8 gates above carry their numbers, each measured through
the state seam and labelled as such — the device press path was **not** re-proven. Play mode ended with
`Application.isPlaying=False`, the scene `isDirty:false` and the player back at its scene position. Her five
`ProjectSettings/*` edits and `notes.md` remain uncommitted and untouched. This ledger and
`docs/tasks/2026-11-17_transition-grace.md` are the docs commit on top.

2026-11-17 18:38 (-03) — **read-only this pass: scene open at `99_MovementSandbox.unity`, `isPlaying=False`, scene clean**
(`manage_scene get_active`), `PlayerMotor` present in edit mode with `Context=null` (Awake has not run), which is why every
number in §12.1 is a **code read** and not a measurement. Nothing built, nothing played by me. `git status --porcelain
-uall` unchanged from the 18:15 block: five `ProjectSettings/*` edits plus `notes.md`, all hers and untouched. Files
written this session: `PLAN.md` (§12) and this ledger. Her words, verbatim, are the two Issues rows of 2026-11-17.

2026-11-17 18:15 (-03) — **this session, live editor, play mode, third pass.** The state readout is live and updates every
frame; the slide's exit rule is the two-condition rule she specified, measured. Compiled 0 `error CS`, scene regenerated,
validator 0 errors / 5 warnings. **Not verified: feel** of the readout's placement, and whether a slide should be jumpable —
it is not, by the literal reading of her instruction. Uncommitted at this timestamp: this round's code, scene and docs.

2026-11-17 15:05 (-03) — **this session, live editor, play mode, second pass.** Five fixes compiled (0 `error CS`) and
probed; every number is in `docs/tasks/2026-11-17_feel-pass.md` round 2. Two of the five were real defects in the build she
played rather than tuning: the climb preserved her grab distance (floating), and the slide's downhill pull did not survive
contact with the real `isGrounded` flag. The mantle's "rotation on the tilt axis" was confirmed by measurement — `bodyYaw`
never moved — and is now bounded. **Not verified: feel**, and the physical-key path. Uncommitted at this timestamp: the code
of this round plus these docs.

2026-11-17 14:35 (-03) — **this session, live editor, play mode.** T1–T5 built, compiled (0 `error CS`) and probed; every
number in the Evidence block above was read out of the running editor after the scene was regenerated from
`MovementSandboxBuilder`, and the mantle validator ran on the rebuilt scene (0 errors / 5 warnings). Two defects were found
and fixed by probing: `ProbeGround`'s single ray reported her own capsule inside a slide, and a horizontal move plus a
per-tick −1 m/s stick lifted her off a 32° ramp within two ticks. **What is NOT verified: feel** — no human has played this
build — and the device path for the new keys (injected key edges do not land at this editor's ~10 fps; the states' decisions
were verified with synthesised snapshots and intent calls instead). Uncommitted at this timestamp: the whole pass.

2026-11-17 13:40 (-03) — **this session, mode B (planning only).** P8 is played; her change list is recorded verbatim above
and turned into `PLAN.md` §11 (six tuning phases T1–T6) and `DECISIONS.md` D27. **No code, scene, prefab or asset was
written** — the editor had play mode live (`Application.isPlaying=True`) so nothing could be touched anyway. The amber-wall
diagnosis is arithmetic on the saved scene's authored values (`exit.y 5.32 − bandHigh 3.2 = 2.12 m` minimum grab height;
`MantlePoint.Covers` also needs `distance ≤ reach 1.9` and `dot(facing, normal) ≤ −0.5`), **not** a play-mode measurement.
At 13:48 the same session's question form came back with all five answers (§11.11 → D27), and §11.7/§11.4/§11.8 were
rewritten to carry them — still no code and no scene edit. Everything else in this file is unchanged from 2026-11-16.

2026-11-17 13:12 (-03) — **read-only status pass, session `local-7ad814605ef855f2461c34425289d528b1ab4a947bd7f2d13af8ad14b0a7760e`;
nothing in the tree has changed.** `motor-rewrite` is still `83ff772`, `0 0` against `origin/motor-rewrite`, 4 ahead
of `main`; `git status --porcelain -uall` = the same 4 paths (three `ProjectSettings/*` edits + `notes.md`), all hers
and untouched; no file outside `Library`/`Temp`/`Logs` is newer than 2026-11-16 16:34. The live editor is **up**
(launched 13:04) with `99_MovementSandbox.unity` loaded, `Logs/Editor.log` shows **0 `error CS`**, the MCP bridge
answers on `:8089` (v10.0.0, `--project-scoped-tools`), and **play mode is already running**
(`Application.isPlaying=True`, `timeScale=1`) — so P8 (her playtest) is in progress, not merely next. Human pass (B)
per her 2026-11-13 mode switch; this pass built, opened and saved nothing. Deadline 2026-12-04 is 17 days out.

2026-11-16 16:34 (-03) — **read-only re-verification, session `20261116_163151_d989b472`**. Nothing has moved since
2026-11-13 23:56: `motor-rewrite` HEAD is still `83ff772`, 4 commits ahead of `main` (`34f56de`) and level with
`origin/motor-rewrite` (`git rev-list --left-right --count origin/motor-rewrite...motor-rewrite` → `0 0`); `main`
== `origin/main`. `git status --porcelain -uall` = 4 paths, all hers and untouched: the three `ProjectSettings/*`
edits plus `notes.md` (untracked, mtime 2026-11-10). No non-`Library`/`Logs` file is newer than 2026-11-13 23:59, so
every number in the 23:59 block below still describes the tree, and **feel is still unplayed**. Two things this pass
measured that the older block did not: **no player build exists anywhere in the repo** (no `Build*/`, no `.exe`, no
`.x86_64`), and `Assets/_Project/Scripts/Enemies/` holds only `SentryDrone.cs` — D23's class deliverable of three
animated enemy characters (1 boss, 8 actions) has no content yet, and there is no level-design document with
blueprints. Deadline 2026-12-04 is **18 days** out.

2026-11-13 23:59 (-03) — this session, **live editor**. Every gate in `PLAN.md` §10.10 measured in play mode and
passing (numbers in `docs/tasks/2026-11-13_motor-rewrite.md`), four defects found by probing and fixed, play mode
exited cleanly with 0 `error CS`. What is **not** verified: feel — no human has played this build — and the two
taste-debt rows from this pass (the walk-speed cut to 3.2 and the key layout) are still hers to accept or change.
`main` untouched, branch `motor-rewrite` pushed with the fixes; the merge is her call.

2026-11-13 22:39 (-03) — this session, **headless only**. The motor rewrite (S1–S7) is built on branch
`motor-rewrite` and compiles clean: two batchmode runs (`Logs/import-motor.log`, `Logs/build-scene-motor3.log`),
0 `error CS`, 0 `warning CS`, scene regenerated with every reference wired, 3 authored mantle points, validator
0 errors / 3 blockout warnings. One real defect was found and fixed inside the pass: colliders created in the same
frame are not queryable until `Physics.SyncTransforms()`, so the exit ray missed and every authored exit landed
*inside* the ledge behind the lip (the validator caught all three). **Nothing here is a behaviour result** — the
editor was closed by her instruction, so no play mode was entered and `PLAN.md` §10.10's gates are all still open.
The six Issues rows are unchanged in count (5 open incl. 1 blocks-use); their statuses now say what was rewritten
and that it is unverified. Feel remains unvalidated, `main` is untouched, and the 2026-12-04 deadline is 21 days out.

2026-11-13 21:0x (-03) — nightly review, read-only. **Six commits landed today**: `c7fad4f` and `d4787d6`
(12:27/12:29 — D23 cross-class scope, the new remote), `dd33b7e` (20:39 — `docs/DESIGN.md`, 17,030 bytes,
read-as-true skeleton), then `601f221` + `cc597b1` + `a174a48` (20:52–20:53 — mantle/dash replacement,
hack console → security door → two sentries → data spike slice, ledger). `main` is level with `origin/main`
(`a174a48`), so every commit is pushed. Working tree after the session: `99_MovementSandbox.unity`,
`ProjectSettings/Packages/com.unity.probuilder/Settings.json`, `ProjectSettings/QualitySettings.asset` and
`ProjectSettings/URPProjectSettings.asset` modified (4 paths) plus `notes.md` untracked (hers, 2026-11-10,
untouched).
The live-editor probes, the 0-`error CS` result and the slice's behaviour are **the authoring session's
evidence, not re-run by this review**; the ledger itself says feel is unvalidated and nobody has played
the new build. Issues: **2 open, 1 blocks-use** — the climb row ("climbing doesn't let the player actually
go over and on top of the wall") and the free-fly row, both raised by her playtest today and marked
`accepted`, not `fixed`: until she replays, neither is verified by the person who raised it. The
2026-12-04 deadline is unchanged and whole-project scope is still unbaselined.

2026-11-13 20:5x (-03) — this session, live editor. Play mode entered and exited cleanly, 0 `error CS`, scene regenerated and re-wired with every serialized reference non-null. All six checks in `Evidence` were run against the running editor; the movement/hack probes drove intent methods (`StartDash`, `FireDataSpike`, `AdvanceHack`) where a held key cannot be simulated, and the `F`/contact paths were also driven through their device entries. The editor ran at ~0.1 s frames, which is why the dash arc was sampled at `Time.timeScale=0.2`. **Feel is unvalidated — no human played this build.**

superseded 2026-11-13: the 2026-11-12 entry below described the climb/free-fly build, which no longer exists.

2026-11-12 21:1x (-03) — nightly review, read-only. The D23 block above is real: `docs/DECISIONS.md`
(20:39:52), `docs/PLAN.md` (20:39:57) and this ledger (20:38:40) all carry it, written by session
`20261112_203728_b5f03e` whose only prompt is at 20:37 — so the "15:15" time on that requirements line is
wrong, the content is not. HEAD `8c74756` (14:38) and `0fcd607` (10:10) both land today; nothing was
committed after D23. Working tree: `ProjectSettings/Packages/com.unity.probuilder/Settings.json`,
`ProjectSettings/QualitySettings.asset`, `docs/{DECISIONS,PLAN,PROJECT_LEDGER}.md` modified and `notes.md`
untracked — the three pre-existing paths plus today's two docs writes. The Unity play-mode evidence is the
authoring session's, not re-run here.

2026-11-12 — Unity 6000.6.3f1 open Editor compiled the new scripts and built/saved `Assets/_Project/Scenes/99_MovementSandbox.unity`. MCP reported the scene active and clean with one player movement controller; Play mode reported a grounded player at (-7.00, 0.05, 0.00), and the Game view showed the two traversal routes and readable control sign. C# compile errors: 0; play-mode C# exceptions: 0. Flight-toggle probe: injected F edge reached controller Update and set `FlightEnabled=True`. Movement-route feel and actual human play remain unverified. Unity's `GPUResidentDrawer` unsupported-platform warning is present. Unrelated changes to ProBuilder settings, quality settings and `notes.md` remain untouched.

## 2026-11-13 20:3x — design document created (offloaded)

- **Requirement (hers, verbatim):** "we should write a design document for project action-adventure. but this
  document is operated differently than the other documents you write. it's edited and taken as true in itself
  when read. and not adding to the document logs of when that design decision change… i want to read it and have
  it taken as true about our project. first just have a template of a common design document, fill it out with
  the current state of decisions about the project, offloaded this. and then let me edit to define that design."
- `docs/DESIGN.md` created: a standard game-design-document skeleton (high concept, pillars, player, movement,
  combat, hacking, core loop, enemies, bosses, puzzles, world structure, narrative, interface, art, animation,
  audio, technical design, starting values, content inventory, requirement-coverage appendix) filled with the
  decisions that exist.
- **Operating rule encoded in the file itself:** read as true; edited in place; no revision history, no
  superseded text, no decision IDs or dates inside the body — reasoning stays in `docs/DECISIONS.md`, build state in this ledger.
  Every undecided item is an inline `TBD`; use `grep TBD docs/DESIGN.md` to find the current edit list.
- Session `local-ce97ca6ae11602c01c93f1cc231f18d3ebe42c6a7dc1bc96b9134832189b87b2` · mode: Offloading ·
  `README.md` reading order updated to put the design document second.
- Numbers in §15 were read from the current scripts, not copied from this ledger (dash is 20 m/s in code, not
  the 16 m/s taste-debt row above).
- Whole-project scope/schedule re-baseline still owed, unchanged by this doc.

## Design document open decisions (hers to edit)

The current `TBD` slots in `docs/DESIGN.md` are the design unknown list; they replace this ledger as the
place to look for "what is not decided about the game". Open questions above that are scope/schedule rather
than design (playable scope, cuts, asset scope, submission language) stay here.
