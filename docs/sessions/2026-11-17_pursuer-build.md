# Session 2026-11-17 — melee pursuer build (offload)

2026-11-17 · session `20261117_224017_af98130b` · mode **offload (agent pass)** · subject: build the defined
melee pursuer enemy (DESIGN §5.1, D39–D46).

Branch `motor-rewrite`, HEAD `6f9b53b` (docs-only). Not-my-changes already in the tree from the tower
experiment session: `ProjectSettings/*` modifications and the untracked `00_TowerInteriorExperiment` scene +
`Assets/Screenshots/*` + `TowerExperiment` materials — left untouched.

## Requirement (verbatim, Discord thread 1572426175236808766)

> hi
> at project action-adventure, offload build of the defined melee pursuer enemy

Read as: implement the enemy already defined in `docs/DESIGN.md` §5.1 / decisions D39–D46. The design pass
(2026-11-17 `pursuer-decisions`) settled identity and behaviour; nothing was built. Tuning numbers are hers and
stay defaults for a later human pass.

## Entries

- 22:43 — requirement logged. Read for scope: `DESIGN.md` §5/§5.1/§12/§14/§15, `PLAN.md` §6, ledger,
  `SentryDrone.cs`, `PlayerCombat.cs`, `HackConsole.cs`, `MovementSandboxBuilder.cs`, feel-pass task doc (probe
  recipe), last session log. Batched decision form sent (4 rows: scope, look, animation deliverable,
  verification/editor launch).
- 22:52 — **her four answers**: (1) body + brain + a small authored-surface test arena in a new scene, console
  wiring left to the encounter phase; (2) block-body primitives + one emissive core eye; (3) procedural only this
  pass, `.anim` clips deferred; (4) **headless batchmode** — compile plus an automated play-mode probe, no editor
  window.
- 23:05 — tooling established (this is the recipe every run below used):
  `steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec <Unity> -batchmode -nographics -logFile <log>
  -projectPath <repo> -executeMethod <method>'`. Plain execution fails on `libpango`; steam-run alone fails on
  `libtinfo.so.6` for `UnityShaderCompiler`; the `LD_LIBRARY_PATH` var is the piece that makes the shader
  compiler connect (the same fix the Hub wrapper carries in `~/nixos/home/programs/unity.nix`).
- 23:10–00:10 — runtime written (`Assets/_Project/Scripts/Enemies/`): `IDamageable`, `WalkableSurface`,
  `WalkableSurfaceSet`, `PursuerLeg`, `PursuerBody`, `EnemyBrain`, `MeleeSlashAttack`, `PursuerBrain`,
  `PursuerProbe`; editor builder `Assets/Editor/PursuerArenaBuilder.cs`; `PlayerCombat` now targets
  `IDamageable` (the sentry implements it, behaviour unchanged); `PlayerCameraRig.SetLookAngles` and
  `PlayerMotor.LastInput` added as probe seams.
- 23:15 — arena scene generated: `Assets/_Project/Scenes/01_PursuerArena.unity` (7 authored faces: floor,
  ceiling, four walls, one ledge underside), added to Build Settings.
- 00:05 — probe player built to `Builds/pursuer-probe/PursuerProbe.x86_64` (107 MB; `/Builds/` added to
  `.gitignore`).

## Defects the probe caught, and what each one was

1. **Stance measured mid-chase.** The first run reported `planted=4` and a 1.16 m shell top because the brain was
   already chasing when the stance was sampled. Fixed in the probe: the brain is parked for the stance check.
2. **Strike started from a walking body.** `gait_min_planted=3` — a strike limb folding back while a leg was
   stepping. Fixed in the body: a strike begins only from a fully planted stance (`TryBegin` requires
   `PlantedCount == legs`), and no new step starts while any strike phase is active.
3. **Wind-up measured from its tail.** The dodge pressed D only after the probe had *measured* the whole
   wind-up, so the swing always landed. Fixed in the probe: the wind-up loop presses D as it measures.
4. **`flee.returns_when_she_disengages` never fired.** "Disengaged" was distance-only, and the arena is 14 m
   across. Fixed in the brain: disengage is distance **or** unseen **or** six seconds spent outside the exchange
   (`fleeHoldSeconds`) — the readable version of "she stopped pressing".
5. **The player could not move at all in a headless player** — the important one. `-batchmode` runs unthrottled
   (measured `dt ≈ 2e-5`, ~50 000 fps) and a CharacterController's per-frame move is then smaller than its own
   skin width, so it reports zero velocity: `v=0.16 m/s`, `cv=(0,0,0)`, 0.03 m of travel on a held W. Fixed in the
   probe by capping to 60 fps (`Application.targetFrameRate`), and by re-queuing held keys with an explicit
   `InputSystem.Update()` from a `[DefaultExecutionOrder(-1000)]` Update — a queued state event is not held
   across frames in a headless player. Mouse presses stay on the automatic path, because a forced update from a
   coroutine eats the "pressed this frame" edge the combat component reads.
6. **A vacuous dodge assertion.** The first green dodge run passed because the brain had *aborted* the attack
   (she strafed past `attackExitDistance`), so no swing was ever made — "not hit" with nothing to be hit by.
   Fixed in the probe: she now releases at 0.55 s into the wind-up (outside the frozen arc, inside the exit
   distance), and the check additionally requires a swing to have been counted and the Swing and Recover phases
   to have been observed.

## Evidence

`Logs/pursuer-probe.json` (JSON, 21 checks) and `Logs/pursuer-probe-final.log`; the numbers themselves are in
`docs/tasks/2026-11-17_pursuer-build.md`.

## Dispatch

2026-11-18 00:40 · dispatch → default subagent · independent review of the pursuer build, gates re-run ·
session `20261117_224017_af98130b` · **unverified (running)** at the time of this line; the verdict is folded in
below when it returns.

## Her review with her eyes (2026-11-18, morning) — and the fix pass

She played the arena. Verbatim:

> first, it looks cute ! i think they're adorable (not a problem about if they should look like a proper scary
> enemy, just my taste, it's fine)
> second, as per the image, when they're in the walk cycle, they're not standing at their height, but kind of
> crawling the body on the surface. it should stand while walking
> the legs stride maybe look weird, but probably for the reasons of this walking crawling height, and i can tune
> it, please define a data asset to tune the parameters of the enemy and their procedural animation, stride
> length and durations etc
> also, have a debug display and controls for them to help me tune it
> with the debug controls activated, i click with the mouse and they go walk to target that point on the map. i
> want to really tune the animation for them, i need to know that they are walking on the walls and ceiling

**The crawl was a real bug, and it was mine.** `ClampHeightToPlantedFeet` applied the leg-reach limit on *every*
frame, so one lagging foot during a walk dragged the whole core down to ~0.1 m. The rule it was enforcing is only
true of the **rear-up**. Fixed: `ReachCeiling` now caps the rear only; `FitFeetToReach` pulls an over-stretched
foot in toward the body instead of lowering the body. Probe now measures it: `gait_min_height_m = 0.970`,
`gait_mean_height_m = 0.970` across the whole walk.

Three things built in the same pass, on her ask:

1. **`PursuerProfile` asset** — every number the body, brain and attack use (rig, stance, gait, movement, travel,
   attack, brain, health, telegraph). `Assets/_Project/Data/PursuerProfile.asset`, wired by the arena builder;
   components read it and own no numbers.
2. **`PursuerDebug`** — screen overlay (F1) with surface label and kind (`floor` / `WALL` / `CEILING`), up vector,
   core height, raise %, planted/stepping/steps-per-second, travel target, attack phase, health, and the profile's
   gait numbers; **T** toggles command mode, which stops the brain and frees the cursor, and a left click sends the
   body to the clicked authored face (it travels floor → wall → ceiling, then walks to the point); **R** returns it
   to the brain.
3. **`PursuerGate`** editor menu — rebuild the arena, and run the probe *inside the open editor* (the same 24-check
   gate the player build runs), so an open editor no longer blocks verification.

Numbers after the fix (editor play-mode run, `Logs/pursuer-probe.json`): **24 checks, 24 passed, 0 failed**.
Standing shell 0.970 m, and 0.970 m minimum/mean during the walk; rear caps at 1.667 m because the planted feet
limit it (the design's own rule — the profile's leg lengths and `rearFootCircleRadius` are the levers if she wants
it taller).
