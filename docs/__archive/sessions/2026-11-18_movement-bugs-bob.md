# 2026-11-18 · movement bugs and bob frequency

- **Date:** 2026-11-18 · **session:** `local-dc9072aa9498c7c7a6c841c3d83c97a903b070d46274dfd8c7aaa7eeef1fb7f7`
- **Mode:** agent pass (defect fixes; no taste decisions taken silently)
- **Subject:** three movement reports from her play session

## Requirements (her words, this session)

> - if i dash and not have any other input direction, the player in sprint tier keeps sliding for a long distance across the surface like there's very little friction. weird because when not pressing any buttons on the ground the player really expects to not move at all
> - wall climbing bug: when i'm up on the wall and on the edge where the mantle lands, if i press space to jump- it's like the mantle and climbing position locks go in effect again, even that it seems i'm not looking at the wall at all- i'm above the wall- then the camera locks and spins the camera 180 degrees backwards or back to that mantle position
> - walk bobbing: there seems to be something wrong with the function for bobbing, no matter what i tune in the settings, the actual frequency of bobs doesn't change. changing the smoothing and exponent seem affect the amplitude but not the frequency. the problem of weird looking bobs is high frequency, frequency of this subtle movement feedback needs to be lower.

## Investigation

(entries appended as work proceeds)

## Investigation (root causes, measured)

All three reproduced first in a new movement probe run inside the open editor (`99_MovementSandbox`), with the
four pre-existing probe paths as controls. Pre-fix report: **8 failed, 5 passed**.

1. **Dash → sprint coast.** A grounded dash exits with `dashSpeed 26 × dashExitRetain 0.32 = 8.32 m/s` and
   `Tier = Sprint`. `LocomotionState.MoveWithMomentum` subtracted only `groundDrag` (3.5 m/s²) whether or not
   input was held, so releasing every key coasted **6.93 m over 1.251 s** before the tier fell back to walk and
   `AccelerateTowards` finished the stop. Measured from the probe: `dash_burst_m 4.781`, then the 6.93 m slide.
   The walk tier stops at `groundAcceleration` 24 m/s²; the sprint simply never used it.
2. **Climb re-grab at the mantle landing.** The sandbox's climb-wall point sits at `exit = (-7, 5.32, 8.10)`,
   `entryNormal = -z`, volume front face `z 7.50–7.80`. Standing one step past the exit at `z 8.90` and facing
   **away** from the wall (+z, the yaw the mantle leaves her), `MantlePoint.Covers` still answered yes: rise 0.02 m
   is inside the authored band, `dot(forward, normal) = -1` reads as "facing into the face", horizontal distance
   1.10 m is inside `reach 1.9`. Nothing tested that she was on the *outward* side of the face. So Space ran
   `Locomotion`'s climb-entry branch before the jump: `Climb` for one tick (it drops her to the top-out window),
   then `Mantle`, and `PlayMantleScript` aimed yaw at the exit **behind** her: **yaw 0.0 → 180.0**. The probe
   recorded states `Climb, Mantle` and no `Air`.
3. **Bob frequency.** `LocomotionState` advanced `Pose.BobPhase` by `HorizontalSpeed × dt × 1.6` — 1.6 turns per
   metre, **6.65 Hz at walk** — and `FeedbackProfile` had no frequency field at all: the only bob knobs were
   amplitude, reference speed, exponent, lateral and smoothing. Measured camera oscillation **6.47 Hz**, phase
   **6.59 Hz**, matching the speed derivation. Changing `bobSmoothing` / `bobSpeedExponent` changes how much of
   that 6.5 Hz signal survives the low-pass (amplitude), which is exactly what she observed. Her uncommitted asset
   values (amplitude 0.12, reference 8, exponent 1, smoothing 0.3) were committed as their own commit `064d20c`
   before any code touched the file (D30).

## What changed

- `MotorStates/LocomotionState.cs` — no-input sprint brakes at `groundAcceleration`; `Pose.BobPhase` advances at
  `FeedbackProfile.bobFrequency` and only while grounded and moving.
- `Traversal/MantlePoint.cs` — `Covers` rejects a grab from on top of / behind the authored face (horizontal delta
  must oppose `EntryNormal` by ≥ 0.02 m).
- `Player/PlayerCameraRig.cs` — the mantle script keeps the current yaw when the exit lies more than 90° away.
- `Player/FeedbackProfile.cs` + `Assets/_Project/Data/FeedbackProfile.asset` — new `bobFrequency` (cycles/s, 1.6).
- `Player/PlayerMotor.cs` — read-only `Feedback` accessor for the probe (beside `Profile`).
- `Player/MovementProbe.cs` + `Editor/MovementProbeRunner.cs` — the movement gate (15 checks) and its menu.

## Verification

`Logs/movement-probe.json`, final run: **15 passed, 0 failed** (pre-fix 8 failed / 5 passed). The full table,
raw values and the mutation are in `docs/tasks/2026-11-18_movement-probe.md`. Numbers that matter: coast 6.93 m →
**1.37 m**, stop 1.25 s → **0.35 s**; at the landing `Climb + Mantle` and **180.0°** → `Air`, **0.0°**; bob
6.47 Hz → **1.47 Hz** at the shipped setting and **3.24 Hz** when the setting is doubled at runtime. The mantleyaw
guard was mutated out and the guard check went red (180° → 360°) before restoring it.

Regression controls in the same suite: Shift with no direction still starts a dash, the burst still leaves a
Sprint and falls back to Walk, and Space from the authored approach step still starts a climb.

## Second writer observed

While this session ran, another workstream committed `dd76712` (tower kit workbench + D47, DESIGN §8, PLAN
status) and left its tower-kit paragraph in `Next action` uncommitted. My commits stage only the paths this
session owns; the ledger's next-action paragraph keeps their tower-kit statement and adds the movement status
beside it.

## Close

Ledger now says: D48 (three movement defects fixed as defects), the three Issues rows **fixed** with the probe as
evidence, a Taste-debt row for `bobFrequency` 1.6, and the movement gate 15/15 in `Evidence`. Handoff: her replay
of the three situations is the closing evidence. Commits this session: `064d20c` (her bob values, as their own
commit), `426500e` (code + probe + feature doc + task doc + D48 + DESIGN §15), `9403bb4` (her pursuer gait values,
as their own commit). This log and the ledger land in the docs commit on top of `9403bb4`.
