# The motor

The movement layer: one state machine on one `CharacterController`, one owner per concern. This
document describes what exists and what it refuses; the design intent is [DESIGN.md](../DESIGN.md) §3.3
and §3.7, and the numbers are in the profile assets.

Verified at [M1](../archive/M1-movement-2026-11-17/review.md) (accepted) and [M2](../archive/M2-pursuer-2026-11-18/review.md)
(three defects fixed).

## Files and what each owns

All under `Assets/_Project/Scripts/Player/`.

| File | Owns | Never does |
|---|---|---|
| `MotorInput.cs` | one immutable snapshot per frame: move vector, look delta, held and pressed edges, and the control-key hold clock | read a device anywhere else |
| `MotorContext.cs` | the shared substrate: `PlanarVelocity`, `VerticalVelocity`, the grounded flag, cooldowns, dash charges, stance tier, the published `BodyPose`, the camera policy, the active mantle point, and the three transition timers | decide a transition |
| `PlayerMotor.cs` | the state machine, the `CharacterController`, the clocks, which state is current | write the camera, an FOV or a pose |
| `IMotorState.cs` + `MotorStates/` | `Enter` / `Tick` / `Exit` for one verb, and the pose it publishes | know that other states exist |
| `PlayerCameraRig.cs` | yaw, pitch, per-state clamp, the mantle script, roll, shake offset, eye-height blend, walk bob, FOV | decide when a state changes |
| `MotorFeedback.cs` | shake and FOV kicks driven by motor events | change movement |
| `MotorDebugHud.cs` | a read-only corner panel: state, tier, horizontal speed, ground, last assisted jump | write state |
| `Traversal/MantlePoint.cs` | the authored climb affordance on the level geometry | decide a route |

`MotorInputReader` behaviour (the hold clock and the press edges) lives in `MotorInput`; the snapshot
stays a struct of plain values so a probe can synthesise it directly. That seam is what makes every
gate in [GATES.md](../verification/GATES.md) runnable without a human at the keyboard.

## The eight states

`MotorStateId` declares exactly these eight. Seven are built; `Slide` is the fourth-state addition
from D27.8. `Vault`, `WallRun`, `Grapple` and `Impact` are design verbs with no state yet.

| State | Verb | Entered from | Leaves to |
|---|---|---|---|
| `Locomotion` | walk, sprint, crouch, prone — four tiers in one state | touchdown, slide exit, dash exit, mantle end | `Air`, `Dash`, `Climb`, `Slide` |
| `Air` | fall, air control, airborne entries | a jump, lost ground, an air dash, a wall jump | `Locomotion`, `Dash`, `Climb`, `Mantle` |
| `Dash` | bounded horizontal burst | `Locomotion`, `Air` while a charge remains | `Locomotion` at sprint, or `Air` |
| `Climb` | ascend an authored face | ground or air, a jump press at a face | `Mantle`, `WallHang`, `WallJump`, `Air` |
| `WallHang` | hold on a face | a climb idle past `hangDelay` | `Climb`, `WallJump`, `Air` |
| `WallJump` | push off a face | a jump while climbing or hanging | `Air` after `wallJumpLock` |
| `Mantle` | committed top-out | a climb's top-out, an airborne grab inside `mantleAirGrabWindow` | `Locomotion` |
| `Slide` | crouched momentum down a slope | `Locomotion` fast or steep, an edge press, or a request armed in the air | `Locomotion` |

Every transition goes through `PlayerMotor.ChangeState`: a state calls `Motor.RequestState(...)`, the
motor runs `Exit` then `Enter` after the tick returns. A state can never be ticked after it has left.

**Speed has one source.** `PlanarVelocity` is the only planar speed store; `HorizontalSpeed` is its
magnitude. The readout, the slide's entry test and the pose all read it. A state that moves her writes
it, including `Dash`, whose burst is `dashSpeed` for `dashDuration`.

## The mantle contract

The level owns the mantle. `MantlePoint` sits on a trigger volume parented to the wall geometry, on
layer `Mantle`, and declares `exit` (child transform), `entryNormal`, `reach`, `heightBandLow` /
`heightBandHigh`, `duration`, `style` and `usableFrom`.

- **No point, no climb.** A wall with no `MantlePoint` is not climbable, so "climbed into a top with no
  exit" cannot be authored by accident.
- **Nothing raycasts for a ledge.** The motor never hunts for a top surface, never ranks surfaces and
  never tests ledge clearance. Those are authoring-time questions, answered by the validator.
- **A grab is made from in front of the face.** `Covers` requires the nearest point of the volume to lie
  on the outward side of `entryNormal`, so standing on the ledge above the wall is not a grab.
- **A started mantle is committed.** No re-evaluation and no interrupt short of death. It plays two
  beats — pull, then settle — and leaves with `mantleExitSpeed` along the travel direction.
- **The exit is a line, not a point.** The authored point keeps the height and inset; the lateral column
  is hers, captured when the mantle begins and clamped to the volume's width. The camera script aligns
  yaw, caps the turn at a quarter turn, and keeps pitch inside `mantlePitchBudget`.
- **An unreachable exit is an authoring error**, reported by the validator, never discovered by a player.

## Stances and the grace windows

`Locomotion` carries four tiers. Walk and sprint share the standing capsule; crouch and prone shrink the
capsule and the eye. Shrinking is instant, growing blends over `stanceBlendTime` with a headroom re-check
every frame — standing is refused while the standing capsule is blocked. The eye height the camera uses
comes from the same stance value as the capsule, so they cannot disagree.

Three windows on one clock, owned by `PlayerMotor.Update`: `coyoteTime` (a jump after the ground flag
drops), `slideLandBuffer` (the control key held in the air, consumed on touchdown) and `jumpBufferTime`
(a jump pressed in the air, fired on the touchdown frame). Every grounded frame refills the coyote
window; `MotorContext.Jump(height, assist)` spends it, so one leave-ground is worth exactly one jump.
Entering any state other than `Locomotion` or `Air` clears all three. The air-dash charge is refreshed
only by real ground. Nothing in the family can end a slide.

## Feedback and the body seam

Every state publishes a `BodyPose` each tick — `crouchAmount`, `leanDegrees`, `bobPhase`, `strideLength`,
`leftArmReach`, `rightArmReach`, `eyeHeight`, `stateTag` — and the motor raises `Landed`, `Dashed`,
`Mantled`, `WallGrabbed` and `StateChanged`. `MotorFeedback` consumes the events for shake and FOV kick;
the camera rig reads the pose for the eye blend and the walk bob.

No body rig exists. Hands, legs and the placeholder body are unbuilt; the seam exists so adding them does
not reopen the motor.

## Profile assets

Every number is in `Assets/_Project/Data/` and the asset is authoritative. `MovementProfile.cs` and
`FeedbackProfile.cs` are the tuning sheets: grouped by system in tuning order, each field with its unit
and effect, and no provenance.

| Asset | Groups |
|---|---|
| `MovementProfile.asset` | body and stance capsules, eye heights, four locomotion speeds, ground/air acceleration, drag, steering, stance blend, prone hold, jump, gravity, the three grace windows, dash, slide, climb, hang, mantle, wall jump, look sensitivity and pitch limits |
| `FeedbackProfile.asset` | FOV per context and blend, walk bob (frequency, amplitude, reference speed, exponent, lateral share, smoothing), shake amplitudes, FOV kicks |

## Editor tooling

`Assets/Editor/MantleTooling.cs` and `Assets/Editor/MovementSandboxBuilder.cs`:

| Menu | What it does |
|---|---|
| **Action Adventure → Mantle → Add Point On Selected Edge** | Select the wall or ledge: finds the lip, creates the trigger volume on the `Mantle` layer, raycasts the real surface behind the lip for the exit, writes every field. Undo-registered; re-running replaces that wall's volume. |
| **Action Adventure → Mantle → Validate Mantle Points** | Reports per point: no exit · exit inside geometry · no floor under the exit · entry face blocked · empty or short band · duration at the floor · two points too close · climbable-looking faces with no point. Also reports a band that starts above the wall base as a **warning**, never an error. Each row selects and frames the offender. |
| **Action Adventure → Build Movement Sandbox** | Regenerates `99_MovementSandbox.unity` and the two profile assets on first run. The scene is generator-owned: hand edits do not survive. |
| **Action Adventure → Run Movement Probe (Play Mode)** | Runs the movement gate; see [GATES.md](../verification/GATES.md). |

The gizmos live in the component, so authored data is legible before Play: volume wire, grab band up
the face, entry ray at `reach`, exit sphere and a standing line at the exit.

## What it refuses

- A climb on any wall without a `MantlePoint`.
- A grab from above the ledge or from behind the authored face.
- A mantle that would end in geometry or over no floor — refused at authoring time by the validator.
- Standing up under a blocked ceiling; the blend cancels and she stays low.
- A second jump out of the same leave-ground; the coyote window is spent by `Jump`.
- An air dash refilled by grace rather than by ground.

## Limits

The `Dash` is horizontal only and cannot gain height (D27.3), so vertical reach is jump-only. The walk
bob is camera-only; the capsule never bobs. Nothing here drives a visible body yet. The physical input
path was probed through the intent seam and synthetic edges, not by a human at the keyboard; from M1 on,
feel has been accepted on Chloe's word, not measured.
