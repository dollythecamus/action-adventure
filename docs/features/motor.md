# Motor architecture — the rewritten movement layer

**Status:** built 2026-11-13 on branch `motor-rewrite` (S1–S7 of `docs/PLAN.md` §10.14) and **probe-verified in the
live editor the same night** — every behavioural gate in `PLAN.md` §10.10 was measured in play mode, four defects were
found and fixed, and the numbers are in `docs/tasks/2026-11-13_motor-rewrite.md`. **Nobody has played it yet**: feel is
her gate (S8), and it is the only one still open.

This file describes the motor as built. It replaces `SandboxMovementController`, which is deleted (it survives in
git at tag `mode-b-2026-11-13`). `docs/features/movement-sandbox.md` describes the previous generation.

## Shape — five pieces, one owner each

| Piece | File | Owns | Never does |
|---|---|---|---|
| `MotorInput` | `Scripts/Player/MotorInput.cs` | one immutable snapshot per frame: move, look delta, held/pressed flags | read a device anywhere else |
| `PlayerMotor` | `Scripts/Player/PlayerMotor.cs` | the state machine, `CharacterController`, velocities, timers, which state is current | write a camera, an FOV or a pose |
| `IMotorState` + seven states | `Scripts/Player/MotorStates/` | `Enter` / `Tick` / `Exit` for one verb, plus the pose it publishes | know that other states exist |
| `PlayerCameraRig` | `Scripts/Player/PlayerCameraRig.cs` | yaw, pitch, per-state clamp, the mantle script, roll, shake offset, FOV | decide when a state changes |
| `MotorFeedback` | `Scripts/Player/MotorFeedback.cs` | shake and FOV kick driven by motor events | change movement |

Numbers live in two assets created by the scene builder: `Assets/_Project/Data/MovementProfile.asset` and
`FeedbackProfile.asset`. One edit moves every mantle/climb/camera value.

## States

| State | Built | Verb | Notes |
|---|---|---|---|
| `Locomotion` | yes | walk, sprint, crouch, prone | one state, four stances (`Tier`); capsule and eye height are set from the stance |
| `Air` | yes | jump, fall, air control | the only place a jump starts; landing raises `Landed` with the fall speed. Air control **steers, it does not brake**: with no movement input the momentum a dash left her with survives the fall (it used to be bled off at 8 m/s², which ate 1.8 m of every dash) |
| `Dash` | yes | dash (conditional permanence, hers) | direction from movement input, `Space` adds lift, no input = straight up |
| `Climb` | yes | climb | only on an authored `MantlePoint` — no point, no climb |
| `Mantle` | yes | mantle | committed, two beats, ends on the authored exit |
| `WallHang` | yes | hang from a wall | idle on the wall, yaw clamped ±20° around the wall facing |
| `WallJump` | yes | jump from a wall | push along the authored normal, 0.15 s lock, then `Air` |

Declared but not built (deliberately, `PLAN.md` §10.11): `Vault`, `WallRun`, `Grapple`, `Impact`. Stealth exists as
a modifier concept only.

Transitions are explicit and happen in one place (`PlayerMotor.ChangeState`): a state calls
`Motor.RequestState(...)` and the motor performs `Exit` → `Enter` after the tick returns, so a state can never be
ticked after it has left.

## Per-state numbers as built

Read them from `MovementProfile`; these are the defaults the asset was created with. **(hers)** marks values Chloe
chose (D25); everything else is a legibility default.

| Verb | Input | Numbers | Camera | FOV |
|---|---|---|---|---|
| Walk | `WASD` | 3.2 m/s, ground accel 24 | free, pitch ±82° | 75 |
| Sprint | `Shift` held while moving | 6.0 m/s, 8° lean | free | 82 |
| Crouch | `C` toggle | 1.8 m/s, capsule 1.2 m, eye 1.15 m | free, lower | 75 |
| Prone | `Ctrl` held | 0.9 m/s, capsule 0.7 m, eye 0.55 m | pitch ±45° | 72 |
| Jump | `Space` | 1.4 m apex, gravity −22 | free | 75 |
| Dash | `F` | 20 m/s × 0.18 s, cooldown 0.45 s, 1 air charge, 0.32 kept, lift 0.6 | free | 82 |
| Climb | `E` held at an authored point | 4.2 m/s **(hers)**, lateral 3.2 m/s | pitch ±35°, roll 5° toward the wall | 78 |
| Mantle | auto at an authored point | 0.5 s **(hers)**, rise 0–60 %, travel 42–100 % | scripted arc + ±8° drift | 78 |
| Wall hang | `E` with no vertical input for 0.25 s | holds position, no gravity | yaw ±20°, pitch ±35° | 78 |
| Wall jump | `Space` while climbing or hanging | 4.0 m/s out, 5.0 m/s up | free | 82 |

Two rules that are not optional and are enforced in code: **headroom before standing** (crouch → stand is refused
while the standing capsule is blocked, so she cannot stand up inside a duct) and **capsule changes are
state-owned** (`CharacterController.height`/`center` move with the stance and the eye height comes from the same
stance value).

## The mantle contract as built

The level owns the mantle, not the motor (`PLAN.md` §10.5):

- `MantlePoint` sits on a trigger volume parented to the wall geometry, on layer **`Mantle`** (index 8).
- Fields: `exit` (child transform, where her feet end up), `entryNormal` (outward face normal), `reach` 1.9 m,
  `heightBandLow`/`heightBandHigh` (feet-height band relative to the exit), `duration`, `style`, `usableFrom`.
- `MantlePoint.TryFind(feet, facing, source, out point)` returns the nearest point whose band, reach, face and
  source all match. **No raycast, no clearance test, no ledge ranking exists anywhere in the motor** — the
  "climbed into a top with no exit" state cannot be authored by accident because a wall with no point is not
  climbable at all.
- A started mantle is **committed**: it plays to the authored exit and ends there, with momentum kept
  (`mantleExitSpeed` 1.7 m/s along the travel direction).

## Editor tooling

`Assets/Editor/MantleTooling.cs`:

- **Add Point On Selected Edge** — select the wall or ledge, one click: finds the thinnest horizontal axis, picks the
  face toward the Scene view pivot, creates the trigger volume (layer `Mantle`, parented so it moves with the
  geometry), raycasts the real surface behind the lip for the exit, and writes every field. Undo-registered.
  Re-running replaces that wall's volume instead of stacking a second one.
- **Validate Mantle Points** — reports, per point: no exit · exit inside geometry · no floor under the exit · entry
  face blocked · band empty or too short · duration at the floor · two points closer than 0.3 m · climbable-looking
  vertical faces with **no** point within 3 m. The window lists every row and clicking one selects and frames the
  offender. The scene builder runs the same validator at the end of every build and prints the summary.
- **Gizmos** (in the component, so they show before Play): volume wire, grab band up the face, entry ray at
  `reach`, exit sphere, a 1.8 m standing line at the exit.

## Feedback and the body-rig seam

Every state publishes a `BodyPose` each tick (`crouchAmount`, `leanDegrees`, `bobPhase`, `strideLength`,
`leftArmReach`, `rightArmReach`, `eyeHeight`, `stateTag`) and the motor raises `Landed`, `Dashed`, `Mantled`,
`WallGrabbed` and `StateChanged`. `MotorFeedback` consumes the events for shake and FOV kick. **No body rig is
built** — hands, legs and the placeholder body stay planned (`PLAN.md` §10.9); the seam exists so adding the rig
does not open the motor again.

## The dash landing marker

`Scripts/Player/Traversal/DashLandingMarker.cs` draws a world-space ring where a dash started now would put her
down: it simulates the same burst (a straight line of `dashSpeed × dashDuration`, then the retained velocity with
`v += gravity·dt` applied before each 60 Hz step — the same order and step the states use) and stops on the first
surface. Measured against a real landing it is **0.147 m** off. It is visible only while airborne with a dash
available, and it is the answer to "I have to look up to dash up, then don't know where I'm landing".

## 2026-11-17 update — the feel pass (T1–T5)

The layer is the same shape; the verbs changed under it, per her decisions in `docs/DECISIONS.md` D27 and her five answers:

- **Key map**: `Space` jump / climb entry / wall jump, `Shift` dash, `Ctrl` tap crouch and hold prone. `E`, `F` and `C` are
  unbound, `MotorInput` lost `SprintHeld`/`ClimbHeld`/`ProneHeld`/`CrouchToggled` and gained `CtrlPressed`, `CtrlHeld` and
  `CtrlHoldTime` (the clock `PlayerMotor` accumulates, so no state owns a timer the probe cannot synthesise).
- **Sprint is a momentum tier**, not a key: a dash leaves `Tier = Sprint`, input only steers, `groundDrag` bleeds it, and it
  falls back to `Walk` under `sprintExitSpeed`.
- **Dash is horizontal only** and `dashLift` is gone; no input dashes along the camera's flattened forward. **The landing
  marker is deleted** — `DashLandingMarker` no longer exists.
- **Stances blend**: the capsule shrinks instantly and grows over `stanceBlendTime` with a headroom re-check; `PlayerCameraRig`
  blends the eye height toward the policy and adds a speed-scaled walk bob from `BodyPose.BobPhase`/`Speed`.
- **`Slide` is a new state** (its own `MotorStateId`, `Slid` event, `BodyPose` values). It is the only state that reads the
  ground normal — `MotorContext.ProbeGround`, which needed `RaycastNonAlloc` because the single-ray version reported her own
  capsule — and it projects her velocity onto the surface so a slide hugs a slope.
- **The mantle exit is a line**: the authored point keeps height and inset, the lateral column comes from where she is when the
  mantle begins, clamped to the volume width with a floor check and a fallback to the authored point.

Numbers, probe commands and the two defects this pass found: `docs/tasks/2026-11-17_feel-pass.md`. Feel is still hers.

**Round 3.** `MotorDebugHud` writes the active state into a corner panel (STATE / tier / speed / ground), over a canvas the
builder authors. The slide leaves **only** on `!CtrlHeld` or `speed <= slideStopSpeed` (2.0, separate from the 5.5 needed to
start one) — movement keys, jump and dash no longer end it.

**Round 2 (her pass on that build).** The climb now **closes in** to `climbStandoff` (0.38 m) instead of holding the distance
she grabbed from; the mantle script **aligns yaw and barely touches pitch** (`mantlePitchBudget`, 10°) because with the yaw
already aligned the old script was a pure 42° → 8° tilt; the **walk bob** uses a 0.35 exponent on the speed ratio (a sprint
is 1.25× a walk), is smoothed (`bobSmoothing`) and has a lateral component (`bobLateral`); **mouse look** runs through a
0.05 s low-pass (`lookSmoothing`); and the slide publishes its own `slideEyeHeight` (0.85) while keeping the last known
ground normal and a stronger stick so the downhill pull survives real contact.

## Open the sandbox

1. Open Unity 6000.6.3f1 on this project.
2. **Action Adventure → Build Movement Sandbox** — required after any motor change; the scene is generated and hand
   edits do not survive. It also creates `Assets/_Project/Data/*.asset` on first run and runs the mantle validator.
3. **Action Adventure → Mantle → Validate Mantle Points** to see the validator window.
4. Play. Controls are on the sign at spawn and in `docs/tasks/2026-11-13_motor-rewrite.md`.
