# The pursuer

The melee enemy from [DESIGN.md](../DESIGN.md) §5.1: a radial five-leg machine, built as the arena body
the mechanics were proved on. Design intent is the design document; this document is the system as it
exists, what it refuses, and what it does not do.

Verified at [M2](../archive/M2-pursuer-2026-11-18/review.md) (24-check gate).

## Files

All under `Assets/_Project/`.

| File | Responsibility |
|---|---|
| `Scripts/Enemies/WalkableSurface.cs` | One authored walkable face: a marked box face, its rectangle from the box cross-section, closest point, distance, border samples. |
| `Scripts/Enemies/WalkableSurfaceSet.cs` | The level's faces and the adjacency between them (faces sharing an edge within a tolerance), so the body can travel floor → wall → ceiling. Nearest-surface and escape-surface queries. |
| `Scripts/Enemies/PursuerLeg.cs` | One leg: hip at the core, two joints, a claw. Analytic two-bone IK from a foot target; the knee bows outward. |
| `Scripts/Enemies/PursuerBody.cs` | The body: builds the rig from primitives, solves the stance, runs the gait, rears, sweeps the striking limb, travels between surfaces, owns health, damage and death, runs the three-layer telegraph. |
| `Scripts/Enemies/EnemyBrain.cs` | The shared five-state brain — search, chase, attack, flee, return — with perception and the state clock. Bodies supply the state ticks. |
| `Scripts/Enemies/PursuerBrain.cs` | This body's decisions: when to chase, commit, leave the floor, come back. |
| `Scripts/Enemies/MeleeSlashAttack.cs` | The attack strategy: wind-up / swing / recover, the frozen arc, the hit test, damage. |
| `Scripts/Enemies/PursuerProfile.cs` | Every tunable number, as a `ScriptableObject`. |
| `Scripts/Enemies/PursuerDebug.cs` | The tuning rig: F1 overlay, T command mode. |
| `Scripts/Enemies/PursuerProbe.cs` | The gate. |
| `Editor/PursuerArenaBuilder.cs` | Generates `01_PursuerArena.unity` with the authored faces, the player, the pursuer and the debug rig. |
| `Editor/PursuerGate.cs` | Runs the same gate inside the open editor. |

Scene: `Assets/_Project/Scenes/01_PursuerArena.unity` — seven authored faces (floor, ceiling, four
walls, one ledge underside), one player, one pursuer, one probe object. It is in Build Settings.

## The five rules the body holds

1. **The legs drive the body, but only the rear.** Every foot is an IK target on an authored face; the
   rear-up is the legs pushing the core, and `ReachCeiling` caps it at what the planted feet can hold. A
   foot that cannot reach during *walking* is pulled in toward the body (`FitFeetToReach`) — walking does
   not cap the height, and applying that limit to locomotion is the craw bug her play caught.
2. **One leg at a time.** The gait re-seats the leg whose rest position has drifted furthest and keeps
   the other four planted. No step starts during a strike phase, and no strike begins unless all five
   feet are planted: a strike is one limb up on a settled stance.
3. **Authored surfaces only.** Nothing raycasts for a surface to walk on. The level marks faces; adjacency
   is derived from the rectangles rather than authored twice. It goes where its feet can hold, and walls
   and ceilings are walkable ground like the floor.
4. **The arc does not track her.** The aim is frozen when the wind-up starts and the hit test compares her
   position against that frozen aim, so moving through the wind-up is the dodge. A missed swing completes
   its arc before the limb returns, so the miss is visible.
5. **The flee is vertical.** Below `fleeHealthFraction` the brain sends the body to an overhead face,
   preferring the ceiling, where it waits. It returns when she is `disengageDistance` away, unseen for
   `loseSightSeconds`, or outside the exchange for `fleeHoldSeconds` — and the return is an announced
   travel, not a teleport.

## The telegraph

Three layers in the order a player learns them. The core light fixes on her (noticed), the body rears
(committed), the striking limb folds back (where the arc comes from). Because the three armed limbs are
spread, only the limb answers the last question. Arrival on a surface she cannot follow is announced by
the same light and by the sound of its feet, including from overhead.

## Two endings

A melee kill, or a console that shuts it down. `PursuerBody.Shutdown()` exists for the second and is
unused: no console is wired into the arena.

## Tuning it

Everything is in **`Assets/_Project/Data/PursuerProfile.asset`**. The asset is authoritative; the fields
are grouped so the Inspector is the sheet.

| Group | Fields |
|---|---|
| Body | `legCount`, `hipRadius`, `thighLength`, `shinLength`, `clawLength`, `legThickness`, `coreSize`, `standHeight`, `rearHeight`, `footCircleRadius`, `rearFootCircleRadius`, `raiseRate`, `stanceSmoothing`; `Reach` is derived from the leg lengths |
| Gait | `stepStride`, `stepDuration`, `stepLift`, `stepCooldown` (the rest between consecutive steps), `moveSpeed`, `turnRate` — the stride, duration, lift and turn rate are the values she retuned; the doc does not repeat them because the asset moves and the doc does not |
| Travel | `travelDuration`, `travelArcHeight` |
| Attack | `windupDuration`, `swingDuration`, `recoverDuration`, `attackCooldown`, `reach`, `arcHalfAngle`, `verticalTolerance`, `damage`, `staggerSeconds` |
| Engagement | `sightRange`, `loseSightSeconds`, `attackEnterDistance`, `attackExitDistance`, `fleeHealthFraction`, `disengageDistance`, `fleeHoldSeconds`, `maxHealth` |
| Light | `idleGlow`, `alertGlow`, `commitGlow` and their intensities, `logEvents` |

`windupDuration` is the fight's dominant number (D46) and starts generous on purpose.

## The tuning rig

The `Pursuer Debug` object in the arena scene:

| Key | What it does |
|---|---|
| **F1** | overlay on/off — surface label and kind (`floor` / `WALL` / `CEILING`), up vector, core height, raise percentage, planted/stepping/steps per second, travel target, attack phase, health, and the gait values |
| **T** | command mode: the brain stops and the cursor frees; left-click any authored face and the body travels there and walks to the point |
| **R** | back to the brain |

Clicking a wall makes it climb; clicking the ceiling makes it walk upside down. `Esc` frees the cursor if
a click is swallowed by mouse look.

## What it refuses

- Walking on a surface the level did not author.
- A step while striking, or a strike without all five feet planted.
- A rear past what the planted feet can reach.
- A hit against a position the frozen aim does not cover; the arc is spent either way.

## Limits

- **No `.anim` clips.** Locomotion, rear-up, strike, stagger and collapse are procedural. D50 schedules
  the discrete actions as clips on a rigged body; the project has no animation assets yet, and the gait
  stays procedural by design.
- **No console wiring**, so the second ending is unreachable.
- **No audio.** Arrival is announced by the core light only.
- **It does not chase across surfaces.** It travels between faces for flee and return only; a chase stays
  on the face it started on, so if she leaves the floor it keeps to the floor.
- **The core is a point light plus an emissive sphere**, not a textured eye.
- **Not placed in a slice**, and never fought by a human. Every number is a starting value she is tuning.
