# Session log — action-adventure

**Date:** 2026-11-13 (Fri) 12:5x → 23:59 · **session:** `local-151191a7…` for the playtests and mode B; the design-doc and review passes are in the sibling file · **mode:** B (human pass) from 21:19
**Subject:** playtests 1 and 2, mode B rounds 1–2, the motor rewrite, the first live probe pass

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`, rewritten from logs like this one at each close.
> Blocks moved here verbatim on 2026-11-17 when the ledger was split; the wording is the session's own.

**Produced:** the remote `dollythecamus/action-adventure`, D25/D26, `PLAN.md` §10, the motor rewrite on branch `motor-rewrite` (`MotorInput`, `PlayerMotor`, seven state verbs, `PlayerCameraRig`, `MotorFeedback`), `docs/features/motor.md`, and the probe pass that found and fixed four defects. **Not done:** nothing merged to `main`; no human had played the rewrite yet.

---

## 2026-11-13 12:5x — remote created, D23 docs committed

- `github.com/dollythecamus/action-adventure` created **private** (coursework default; make it public with
  `gh repo edit dollythecamus/action-adventure --visibility public`), `origin` set, `main` pushed:
  `c7fad4f` = `git ls-remote origin main`, 124 tracked files, 2 LFS objects uploaded. **Before today this repo
  had no remote at all — it had no backup.**
- Committed the pending D23 docs block (`docs/DECISIONS.md`, `docs/PLAN.md`, `docs/PROJECT_LEDGER.md`) as
  `c7fad4f` so the remote carries the current three-class scope. `notes.md` and the two `ProjectSettings`
  edits are hers and were left uncommitted and untouched.
- No play mode run, no code change. Next action is unchanged: Chloe's climb/flight playtest.

---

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

---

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

---

**Status history (21:45, before her go — kept for the pre-rewrite tree):** P0 scaffold complete and committed (`fbc2333`, plus the docs commits). Unity 6000.6.3f1 URP project imports clean (**0 C# compile errors in the open Editor**). A bounded first-person climb/flight sandbox is built in `Assets/_Project/Scenes/99_MovementSandbox.unity`; Chloe's playtest is still pending. D22 sets the current direction: mechanics-first action/adventure in a robot-AI-controlled place, with a human brain-interface user hacking systems, traversing levels and defeating robot enemies; earlier coexistence/story ideas are optional subtext. The **2026-12-04** deadline remains hard. **2026-11-13:** first human playtest happened — verdict "feels awkward and bad": the climb cannot top out onto the wall, and free-fly is the wrong shape for the movement set. Both are **built and probe-verified in the same session**: climb now mantles onto the ledge, and the free-fly toggle is replaced by a bounded directional dash. Per her instruction ("the awkward will be more filled out when there's stuff to do"), a first gameplay slice ships inside the same scene: hack console → security door → two sentry drones → data spike, with player HP and respawn. **Second playtest done:** climb/mantle and dash both work in principle and both are **wrong in feel** — the mantle is inconsistent and gets stuck between the two colliders of the test wall, climb is too slow against the mantle's speed, and looking up to dash leaves her unsure where she lands. She asked for a real motor architecture, the fuller verb set, per-state camera constraints and in-view body feedback. The movement set as a whole remains undecided; dash numbers are legibility defaults, not design. Whole-project scope/schedule are unbaselined; only the movement prototype is authorized. Working-method trial remains in `docs/WORKING_RULES.md` rev 1; session mode was Offloading for the build, **switched to Human pass (B) at 21:19` by her request** ("go mode B for defining these types of decisions").

---

**Status history (22:39, before the probe pass):** the halt is lifted. Her go — "continue project action-adventure sprint offload planned. the editor is closed so you can't do probe testing verification now, but build to be verified later" — was executed in **Offloading** mode: `docs/PLAN.md` §10.14 **S1–S7 are built** on branch `motor-rewrite`. Five owned pieces (`MotorInput`, `PlayerMotor`, seven `IMotorState` verbs, `PlayerCameraRig`, `MotorFeedback`), numbers in two `ScriptableObject` assets, the mantle authored at the level (`MantlePoint` + `Mantle` layer, no raycast or clearance test anywhere in the motor), editor tooling (place-on-edge, validator window, gizmos), the dash rebuilt around movement input with a world-space landing marker, walk/sprint/crouch/prone with the headroom rule, wall hang + wall jump, and the `BodyPose`/event seam the body rig will plug into. `SandboxMovementController` is deleted (git keeps it). **Verified headless only:** 0 `error CS` across two batchmode runs, the scene regenerates with every serialized reference wired, 3 authored mantle points, 0 validator errors on the sandbox. **No play-mode probe ran and nothing has been played** — every behavioural gate in §10.10 is open, and the branch is **not merged to `main`** (hers to say).

---

**Status (2026-11-13 23:59, this session):** the pass is built **and probed**. She opened the editor and cleared probe testing, so every gate in `PLAN.md` §10.10 was measured in play mode over MCP (:8089): mantle 4/4 from feet 3.3–4.6 ending 0.000–0.060 m from the authored exit in 0.50 s, climb 4.20 m/s topping out into the mantle, dash direction = input with no-input straight up, landing marker 0.147 m from the real landing, camera clamps ±82/±35/±45 with the mantle script ending at the exit direction, stances 3.20/6.00/1.80/0.90 m/s with capsules 1.80/1.20/0.70, the crouch-duct headroom refusal, wall hang 2 s with zero slip, wall jump away + up, all four events, and the slice's spike/hack/door numbers reproduced. The probe pass found and fixed **four real defects** (air control braking the dash, a marker integration error, the climb clamp using the grab band as a descent limit, and intent methods throwing NREs before `Awake` on respawn across a domain reload) — all in the commit "Motor: four defects the live probe pass found". **Nothing has been played by a human: feel is S8 and it is hers.** `main` is untouched; the branch is pushed.

---

## Evidence — the pass's own numbers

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

---

## Verification entries

2026-11-13 20:5x (-03) — this session, live editor. Play mode entered and exited cleanly, 0 `error CS`, scene regenerated and re-wired with every serialized reference non-null. All six checks in `Evidence` were run against the running editor; the movement/hack probes drove intent methods (`StartDash`, `FireDataSpike`, `AdvanceHack`) where a held key cannot be simulated, and the `F`/contact paths were also driven through their device entries. The editor ran at ~0.1 s frames, which is why the dash arc was sampled at `Time.timeScale=0.2`. **Feel is unvalidated — no human played this build.**

superseded 2026-11-13: the 2026-11-12 entry below described the climb/free-fly build, which no longer exists.

---

2026-11-13 23:59 (-03) — this session, **live editor**. Every gate in `PLAN.md` §10.10 measured in play mode and
passing (numbers in `docs/tasks/2026-11-13_motor-rewrite.md`), four defects found by probing and fixed, play mode
exited cleanly with 0 `error CS`. What is **not** verified: feel — no human has played this build — and the two
taste-debt rows from this pass (the walk-speed cut to 3.2 and the key layout) are still hers to accept or change.
`main` untouched, branch `motor-rewrite` pushed with the fixes; the merge is her call.

---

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

---

2026-11-13 22:39 (-03) — this session, **headless only**. The motor rewrite (S1–S7) is built on branch
`motor-rewrite` and compiles clean: two batchmode runs (`Logs/import-motor.log`, `Logs/build-scene-motor3.log`),
0 `error CS`, 0 `warning CS`, scene regenerated with every reference wired, 3 authored mantle points, validator
0 errors / 3 blockout warnings. One real defect was found and fixed inside the pass: colliders created in the same
frame are not queryable until `Physics.SyncTransforms()`, so the exit ray missed and every authored exit landed
*inside* the ledge behind the lip (the validator caught all three). **Nothing here is a behaviour result** — the
editor was closed by her instruction, so no play mode was entered and `PLAN.md` §10.10's gates are all still open.
The six Issues rows are unchanged in count (5 open incl. 1 blocks-use); their statuses now say what was rewritten
and that it is unverified. Feel remains unvalidated, `main` is untouched, and the 2026-12-04 deadline is 21 days out.
