# Motor architecture — the rewritten movement layer

**Status:** built 2026-11-13 on branch `motor-rewrite` (S1–S7 of `docs/PLAN.md` §10.14), probe-verified in the live editor
the same night, then carried through five human feel passes (2026-11-13 → 2026-11-17) and the transition grace of round 4.
**Played and accepted by the player** as of 2026-11-17: "i'm satisfied with the movement like this for now". The rounds and
their numbers: `docs/tasks/2026-11-13_motor-rewrite.md`, `docs/tasks/2026-11-17_feel-pass.md`,
`docs/tasks/2026-11-17_transition-grace.md`.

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
| `Air` | yes | fall, air control, and the same jump again inside the grace | a jump starts in `Locomotion` (grounded) and in `Air` (inside the coyote window, or buffered onto the touchdown frame); landing raises `Landed` with the fall speed. Air control **steers, it does not brake**: with no input the momentum a dash left her with survives the fall |
| `Dash` | yes | dash | horizontal only, along the movement input (no input = the camera's flattened forward); **no lift**. The burst speed is written into `PlanarVelocity`, so the readout, the slide's entry test and the pose all see it while it lasts |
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

**The asset is the source, not this table** — `Assets/_Project/Data/MovementProfile.asset` and `FeedbackProfile.asset`,
whose Inspector is grouped by system with each field's unit and effect. Values as the player last tuned them (2026-11-17);
the schema that shows which state reads which number is `docs/DESIGN.md` §3.7.

| Verb | Input | Numbers | Camera | FOV |
|---|---|---|---|---|
| Walk | `WASD` | 4.16 m/s, ground accel 24 | free, pitch ±82° | 75 |
| Sprint | momentum after a dash, no key | the speed the dash retained (8.32 m/s from the shipped numbers); `groundDrag` 3.5 m/s² bleeds it while input steers, and with no direction held it brakes at `groundAcceleration` 24 m/s²; falls back to walk under 4.0 | free | 82 |
| Crouch | `Ctrl` tap | 2.3 m/s, capsule 1.2 m, eye 1.15 m, blended 0.18 s | free, lower | 75 |
| Prone | `Ctrl` held 0.22 s | 1.2 m/s, capsule 0.7 m, eye 0.45 m | pitch ±45° | 72 |
| Jump | `Space` | 1.4 m apex, gravity −22; also fires inside a 0.10 s coyote window and from a 0.10 s buffered press | free | 75 |
| Dash | `Shift` | 26 m/s × 0.18 s, cooldown 0.45 s, 1 air charge, 0.32 kept on exit; horizontal, no lift | free | 82 |
| Slide | `Ctrl` at ≥ 5.5 m/s or an 8° slope | cap 25 m/s, downhill pull ×1.5, friction 5 m/s² + 0.25/s, ends at 2.0 m/s, capsule 1.0 m, eye 0.85 m | crouched, no roll | 75 |
| Climb | `Space` at an authored face | 5.6 m/s, lateral 2.8 m/s, held 0.38 m off the face | pitch ±35°, roll 5° toward the wall | 78 |
| Mantle | auto at the authored top-out | 0.5 s, exit 2.21 m/s, pitch budget 10° | scripted yaw arc + ±8° drift | 78 |
| Wall hang | no vertical input for 0.25 s while climbing | holds position, no gravity | yaw ±20°, pitch ±35° | 78 |
| Wall jump | `Space` while climbing or hanging | 5.2 m/s out, 6.5 m/s up, 0.15 s lock | free | 82 |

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
  source all match **and from which she stands in front of the authored face** — the facing test alone also passes
  on the ledge above the wall, where a grab is meaningless. **No raycast, no clearance test, no ledge ranking exists
  anywhere in the motor** — the "climbed into a top with no exit" state cannot be authored by accident because a
  wall with no point is not climbable at all.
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

## 2026-11-17 — round 4: the dash's own speed, and the transition grace (T7 + T8)

Her fourth playtest produced one defect and one request, and they are one pass: `PLAN.md` §12, decisions D28.

- **The dash writes the shared speed field.** `DashState` used to keep its burst in a private vector while zeroing
  `PlanarVelocity`, so the readout showed `0.0 m/s` for the whole burst and a number only after the handover to sprint —
  and any consumer of `HorizontalSpeed` (the slide's entry test, the pose) saw the same zero. It now sets
  `PlanarVelocity = direction * dashSpeed` on entry, moves from it, and publishes `Pose.Speed = HorizontalSpeed`.
- **One clock owns the grace.** `PlayerMotor.Update` refills `CoyoteLeft` on every grounded frame and spends it in the
  air; it also expires `SlideIntentLeft` and `JumpIntentLeft`. None of the three lives inside a state, because two states
  read each one and a per-state timer would be reset by exactly the handover the grace covers.
- **One jump verb.** `MotorContext.Jump(height, assist)` is the only place a jump starts. It sets the launch velocity,
  spends the coyote window and clears a buffered request, so one leave-ground is worth exactly one jump — the grace can
  never become a double jump. It also stamps `MotorAssistKind` (none / coyote / buffered) plus counters, which is what the
  readout's new line reports.
- **Coyote jump in two places, on purpose.** `LocomotionState` reads the grace instead of the raw ground flag (a
  `CharacterController` drops `isGrounded` for a frame on a slope or a seam), and `AirState` reads it too — `Locomotion`
  hands over to `Air` on the *first* frame without ground, because `TimeInState` is the age of the state and not the time
  off the ground, so after a ledge the press had nowhere to land.
- **Two intents that arrive early.** `AirState` arms `SlideIntentLeft` while the control key is held above
  `slideMinSpeed`, and consumes `JumpIntentLeft` on the touchdown frame; `LocomotionState` accepts the slide latch as an
  entry as well as the fresh key edge. `SlideState.EntryAllowed` still demands real ground and real speed — the latch only
  decides whether a request is still alive.
- **Zeroed on the way into a verb.** `PlayerMotor.ChangeState` clears all three timers on any transition except
  `Locomotion`/`Air`, and `ResetMotion` clears them too, so a dash off a ledge cannot stack a ground jump on the burst and
  a grab does not carry a stale request to the ledge above. The air-dash charge is still refreshed only by real ground.
- **The readout gained a line:** `assist  coyote 1.4 s ago (3)` / `buffered 0.3 s ago (1)` / `none`, so which jumps the
  grace helped is visible rather than guessed.

Measured through the state seam (numbers and transcripts in `docs/tasks/2026-11-17_transition-grace.md`): dash
`HorizontalSpeed 26.00` on the first tick of a real `StartDash`; a press inside the window launches at 7.50 m/s with one
counter, outside it nothing; two presses inside the window give one launch; a buffered press launches on the touchdown
frame and does not hand over to `Locomotion`; the control key held at 6.00 m/s enters `Slide` at 6.00 m/s on touchdown
with no fresh edge, and the same landing without the latch stays in `Locomotion`. **Not verified: the device press path**
(state-seam measurement) and the authored numbers before her pass.

## 2026-11-18 — three defects from her play session

Her report, the same evening: a no-input dash slid across the ground; a Space press on the ledge a mantle lands
on re-entered the climb and the mantle and spun the camera 180° back toward the wall; and the walk bob's frequency
ignored every setting she changed while looking far too fast. All three were reproduced in the movement probe
before anything changed (`docs/tasks/2026-11-18_movement-probe.md`).

- **No input means standing still on the ground.** A post-dash sprint had 8.32 m/s of momentum and only
  `groundDrag` (3.5 m/s²) against it, so releasing every key from a dash coasted **6.93 m over 1.25 s**. The sprint
  now brakes at `groundAcceleration` (24 m/s²) when no direction is held — the same deceleration a walk uses — and
  still bleeds on `groundDrag` while input steers it. Measured after the fix: **1.37 m over 0.35 s**.
- **A grab must come from in front of the face.** `Covers` tested only the facing direction, and on the landing a
  mantle ends on, the way she faces after the mantle is the same yaw as "facing into the wall". Standing one step
  past the authored exit and pressing Space produced `Climb` + `Mantle` and a **180.0°** view turn. It now also
  requires the nearest point of the volume to lie on the outward side of `EntryNormal` (`dot(delta, normal) <
  -0.02 m`), which rejects standing on top of the wall (zero horizontal delta) and standing past the lip alike.
  After the fix the same press is a jump, the view does not turn, and a grab from the authored approach step still
  starts the climb.
- **The mantle camera never turns past 90°.** A half-second committed move that whips the view 180° is the
  disorientation the script exists to remove, so when the exit lies behind her (she looked over her shoulder on the
  wall) the script keeps the yaw she is holding instead of aligning. The probe drives that path — climb, look back,
  top out — and proves the guard: with the guard removed the same run reports 180° → 360°, i.e. a full turn.
- **The walk bob's rate is a setting.** The phase advanced by `speed × 1.6` turns per metre — **6.47 Hz measured**
  at walk — and no field existed to change it. `FeedbackProfile.bobFrequency` (cycles per second, default **1.6**)
  now drives `BodyPose.BobPhase` while grounded and moving; speed still scales the depth through amplitude and
  exponent, and the camera keeps reading the pose phase. Measured: **1.59–1.60 Hz** at the shipped setting and
  **3.17–3.24 Hz** when the field is set to 3.2 in the same run.

The probe is the movement gate: **15 checks, 15 pass**, run from the open editor on `99_MovementSandbox`
(menu **Action Adventure → Run Movement Probe (Play Mode)**). It also keeps the regression checks the 2026-11-17
pass needed: the dash still starts from a Shift press with no direction, leaves a sprint, and falls back to walk.

## Open the sandbox

1. Open Unity 6000.6.3f1 on this project.
2. **Action Adventure → Build Movement Sandbox** — required after any motor change; the scene is generated and hand
   edits do not survive. It also creates `Assets/_Project/Data/*.asset` on first run and runs the mantle validator.
3. **Action Adventure → Mantle → Validate Mantle Points** to see the validator window.
4. Play. Controls are on the sign at spawn; the corner panel names the active state every frame.
