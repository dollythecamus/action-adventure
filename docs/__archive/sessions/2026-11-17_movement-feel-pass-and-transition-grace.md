# Session log — action-adventure

**Date:** 2026-11-17 (Tue) 14:35 → 19:15 · **session:** `local-5265f39c6ad62db566d0e4d32ad9ce73b6f15e08f36d329b651eec2c1e82467b` (the id the ledger records on its 18:38 and 19:15 entries) · **mode:** Offloading (her 14:37 switch), play mode over MCP
**Subject:** the movement feel pass T1–T8, probed round by round, then accepted

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`, rewritten from logs like this one at each close.
> Blocks moved here verbatim on 2026-11-17 when the ledger was split; the wording is the session's own.

**Produced:** T1–T8 built and probe-verified — her key map, momentum sprint, horizontal-only dash, the corner state readout, the slide's exit rule, coyote time, the landing slide latch and the jump buffer; both profile scripts rewritten as data sheets (D30); `DESIGN.md` §3.7 movement schema. **Ended with her verdict** — "i'm satisfied with the movement like this for now" — which closes the movement loop. Numbers and commands per round: `../tasks/2026-11-17_feel-pass.md`, `../tasks/2026-11-17_transition-grace.md`.

---

- **2026-11-17 18:38** · session `local-5265f39c6ad62db566d0e4d32ad9ce73b6f15e08f36d329b651eec2c1e82467b` · Her fourth pass,
  two asks: **coyote time** — "a small time frame where after the player is out the edge, they can still jump from that
  time" — and the same tolerance **before** a transition, "while airborne with speed holding cntrl, will go into sliding
  right after the player landed". Plus the readout defect above. Written as `PLAN.md` §12; mechanism mine, Q‑F … Q‑I hers.

---

- **2026-11-17 19:15** · session `local-5265f39c6ad62db566d0e4d32ad9ce73b6f15e08f36d329b651eec2c1e82467b` · Movement accepted: "i'm satisfied
  with the movement like this for now". Two documentation asks: update the recent movement changes, and write the
  **movement schema into `DESIGN.md`**. Plus the standing rule for the tuning surface (verbatim): "the .asset files for
  data rates… the labels were written over after i edited them, with text like 'her request - 2026-11-17' that was not
  asked for, can be removed. these labels and data sheets should remain organized and clarified for when i need to edit
  them."

---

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

---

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

---

**Status (2026-11-17 18:15, this session): her third pass answered with a debug readout and a slide-exit fix.** Approved this
round: bob and look smoothing **ok**, mantle/climb distance **ok** ("still feels slightly dissatisfying but we can move on" —
recorded as accepted, not fixed). Two changes: a **corner state readout** (new `MotorDebugHud` over a canvas the builder
authors — STATE / tier / speed / ground, plus eye height in the low states) because she could not tell which movement mode
was active, and the **slide now leaves only by `!CtrlHeld` or `speed <= slideStopSpeed`** — her suspicion was right, a
movement key used to end it on the first pressed frame. Measured: with `D` held still `Slide` (9.13 m/s), with `W` still
`Slide` (8.94), with `Space` still `Slide`, Ctrl released → `Locomotion`, and on flat ground it ends at **2.08 m/s** against
`slideStopSpeed` 2.0 with `slideMinSpeed` 5.5 as the separate start threshold. Numbers:
`docs/tasks/2026-11-17_feel-pass.md` round 3.

---

**Status (2026-11-17 18:38, this session): her fourth pass is running and the readout is doing its job — it immediately showed a bug.** She reports: `Dash` but `0.0 m/s`, a number only after the handover to `Sprint`; and she wants the state
machine to tolerate input that lands a frame on the wrong side of the ground flag — **coyote time** for a jump just after
leaving a ledge, and a `Ctrl` held in the air **sliding on touchdown** instead of only counting on the ground. Both are real
and both are diagnosed: the dash is the only state that keeps its speed in a private vector (`DashState.cs:31,67-69,78`)
while the readout reads the shared `PlanarVelocity` (`MotorContext.cs:56-59`, `MotorDebugHud.cs:39`); and `LocomotionState`
leaves for `Air` on the *first* frame without ground (`TimeInState` is the state's age, not the time off the ground), so a
ledge jump has nowhere to be read. Deliverable of this pass: **`PLAN.md` §12** (mechanism, files, three steps T7–T9, the
zeroing rules, the gates). **No code written; play mode was stopped and the scene clean when this was written.**
Four numbers and one scope call are hers — Q‑F … Q‑I in §12.6; **T7 waits on that form.**

---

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

---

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

---

## Next actions as they were superseded

**Next action (superseded 2026-11-17 19:15: she played it and is satisfied — no further movement round is owed):** **her fifth playtest (T9)** — press Play in `99_MovementSandbox.unity` and read the
`assist` line: run off the sandbox's edge and press `Space` on the way down (does a jump inside 0.10 s feel like a grace or
like nothing?), hold `Ctrl` off a ledge at speed (does the slide start on touchdown?), and press `Space` a frame before
landing (does the buffered jump feel causal or late?). Then the two asks still open from earlier rounds: whether a slide
should ever be jumpable, and the `motor-rewrite` → `main` merge.

---

**Next action (superseded 2026-11-17 19:05: T7/T8 are built — the run is hers to play now):** **her four answers (Q‑F … Q‑I in `PLAN.md` §12.6)**

**Next action (superseded 2026-11-17 18:38: her fourth pass happened — the readout works and produced §12):** **her fourth playtest** — press Play and read the corner panel: it names the active
state every frame, so the slide question now has an answer on screen. What is still hers to settle: whether the readout's
corner and size work for her, whether a slide should be jumpable (it currently is not, per her "only these two exits"), and
whether the climb/mantle distance stays acceptable. Then her call on merging `motor-rewrite` to `main`
(`mode-b-2026-11-13` is the revert point).

---

**Next action (superseded 2026-11-17: P8 was played — her verdict is the change list above):** P8 (her playtest) — the only gate left. The scene is open in the editor at `Assets/_Project/Scenes/99_MovementSandbox.unity`, play mode is stopped; press Play. What to judge: does the climb→mantle read as one move, can she tell where a dash lands, do the stance keys work under her hands, and is the wall hang worth keeping. Gates P1–P7 are measured and pass (numbers in `docs/tasks/2026-11-13_motor-rewrite.md`). After her verdict: one tuning session against the taste-debt rows, then decide whether `motor-rewrite` merges to `main` — **that merge is hers to say**, with `mode-b-2026-11-13` as the revert point. Vocabulary: plan steps **S1–S8 = ledger phases P1–P8** (P8 her playtest); the plan keeps its S# names.

---

## Evidence blocks

## Evidence — 2026-11-17 14:35 (play mode, regenerated scene)

Full commands and every number: `docs/tasks/2026-11-17_feel-pass.md`. Summary: 0 `error CS`; dash direction `y=0.000` for
W/D/A/S/W+D and no-input = camera forward `(0.728, 0.000, 0.686)`; real dash `26 m/s × 0.18 s` → `tier=Sprint` → `Walk`
under 4.0; capsule `1.8 → 1.2` instant, growth spread over 0.18 s; eye `1.62 → 1.15` blended; bob amplitude 0.035 m;
`amber_from_floor=False, amber_from_stepB=True, green_from_floor=True`; `Space → Climb → (release) Climb → (Ctrl) Air`;
mantle three columns `dx=0.00`; slide `6.00 → 6.91 → 7.74` down a 32.3° ramp then `6.48` on the flat; validator 0 errors /
5 warnings (2 new band-vs-base, 3 pre-existing). Console after all probes: no exceptions.

---

## Evidence — 2026-11-17 15:05 (play mode, second pass)

Numbers and commands: `docs/tasks/2026-11-17_feel-pass.md` (round 2 section). Climb gap `1.00 → 0.40`; mantle
`bodyYaw 0.0` with pitch `42.2 → 32.3` (budget 10, not 42 → 8); bob peak-to-peak walk `0.036 m` Y / `0.021 m` X vs sprint
`0.045 m` Y; look smoothing `0.438°` first frame, `80.6/84.8°` after 53 frames; slide eye policy `0.85` and `5.00 → 7.26 m/s`
downhill with `controller.isGrounded` read every tick. Compile: 0 `error CS`; console after the probes: no exceptions.
Her unstaged tuning committed as `248b962` (data files only).

---

## Evidence — 2026-11-17 18:15 (play mode, third pass)

Readout live in play mode: `STATE   Locomotion / tier    Walk / speed   0.0 m/s / ground  yes`, updating every frame
(`frame=8293` when sampled). Slide exits with synthesised input on the 32° ramp at 8 m/s: `D` held → `Slide` 9.13 m/s,
`W` held → `Slide` 8.94, `Space` → `Slide`, Ctrl released → `Locomotion`, flat ground → exit at `2.08 m/s`
(`slideStopSpeed` 2.0, `slideMinSpeed` 5.5). Compile 0 `error CS`; scene rebuilt; validator 0 errors / 5 warnings.
Note for the next session: **play-mode requests are dropped while the editor is importing the rebuilt scene** — the first
two `isPlaying = true` calls did nothing and only the third took.

---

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

---

## Verification entries

2026-11-17 14:35 (-03) — **this session, live editor, play mode.** T1–T5 built, compiled (0 `error CS`) and probed; every
number in the Evidence block above was read out of the running editor after the scene was regenerated from
`MovementSandboxBuilder`, and the mantle validator ran on the rebuilt scene (0 errors / 5 warnings). Two defects were found
and fixed by probing: `ProbeGround`'s single ray reported her own capsule inside a slide, and a horizontal move plus a
per-tick −1 m/s stick lifted her off a 32° ramp within two ticks. **What is NOT verified: feel** — no human has played this
build — and the device path for the new keys (injected key edges do not land at this editor's ~10 fps; the states' decisions
were verified with synthesised snapshots and intent calls instead). Uncommitted at this timestamp: the whole pass.

---

2026-11-17 15:05 (-03) — **this session, live editor, play mode, second pass.** Five fixes compiled (0 `error CS`) and
probed; every number is in `docs/tasks/2026-11-17_feel-pass.md` round 2. Two of the five were real defects in the build she
played rather than tuning: the climb preserved her grab distance (floating), and the slide's downhill pull did not survive
contact with the real `isGrounded` flag. The mantle's "rotation on the tilt axis" was confirmed by measurement — `bodyYaw`
never moved — and is now bounded. **Not verified: feel**, and the physical-key path. Uncommitted at this timestamp: the code
of this round plus these docs.

---

2026-11-17 18:15 (-03) — **this session, live editor, play mode, third pass.** The state readout is live and updates every
frame; the slide's exit rule is the two-condition rule she specified, measured. Compiled 0 `error CS`, scene regenerated,
validator 0 errors / 5 warnings. **Not verified: feel** of the readout's placement, and whether a slide should be jumpable —
it is not, by the literal reading of her instruction. Uncommitted at this timestamp: this round's code, scene and docs.

---

2026-11-17 18:38 (-03) — **read-only this pass: scene open at `99_MovementSandbox.unity`, `isPlaying=False`, scene clean**
(`manage_scene get_active`), `PlayerMotor` present in edit mode with `Context=null` (Awake has not run), which is why every
number in §12.1 is a **code read** and not a measurement. Nothing built, nothing played by me. `git status --porcelain
-uall` unchanged from the 18:15 block: five `ProjectSettings/*` edits plus `notes.md`, all hers and untouched. Files
written this session: `PLAN.md` (§12) and this ledger. Her words, verbatim, are the two Issues rows of 2026-11-17.

---

2026-11-17 19:05 (-03) — **live editor, play mode entered and exited by this pass.** Ten files committed in `6320b97`
(nine under `Assets/`, one doc); compile 0 `error CS`; the T7 and T8 gates above carry their numbers, each measured through
the state seam and labelled as such — the device press path was **not** re-proven. Play mode ended with
`Application.isPlaying=False`, the scene `isDirty:false` and the player back at its scene position. Her five
`ProjectSettings/*` edits and `notes.md` remain uncommitted and untouched. This ledger and
`docs/tasks/2026-11-17_transition-grace.md` are the docs commit on top.

---

2026-11-17 19:15 (-03) — **documentation pass, no behaviour touched.** `refresh_unity` compiled the rewritten profile
scripts: `Assembly-CSharp.dll` rebuilt 19:12:30, **0 `error CS`** in `Logs/Editor.log`. Both assets re-saved through the
editor and their name→value maps compared before/after (72 keys `MovementProfile`, 32 `FeedbackProfile`, **0 differences**,
no key added or lost); all 62 + 22 `public float/int` declarations in the two scripts compared against `HEAD` (0 missing,
0 added, 0 defaults changed), so the relabelling is text-only. `DESIGN.md` §3.7 added, §3.3 and §15 corrected;
`docs/features/motor.md` round 4 added and its stale rows fixed. Play mode was not entered this pass. Her five
`ProjectSettings/*` edits and `notes.md` remain uncommitted and untouched. **This ledger, `DESIGN.md` and `DECISIONS.md`
also carry another session's in-flight work** (`D29` + the tower world text, session
`local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3`) — preserved verbatim, not authored here.
