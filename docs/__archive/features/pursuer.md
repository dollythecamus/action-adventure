# Feature — the radial five-leg pursuer

The melee enemy from `docs/DESIGN.md` §5.1 (decisions D39–D46), built 2026-11-17 in a dedicated arena scene.
This file is the system's durable note: what exists, how it is verified, what it does not do yet. Design intent
lives in `DESIGN.md`; current build state lives in `docs/PROJECT_LEDGER.md`.

## What exists

| File | Responsibility |
|---|---|
| `Scripts/Enemies/WalkableSurface.cs` | One authored walkable face: the level marks a box face; the rectangle is the box's cross-section. Closest point, distance, border samples. |
| `Scripts/Enemies/WalkableSurfaceSet.cs` | The level's faces and the adjacency between them (faces that share an edge, within 0.25 m), so the body can travel floor → wall → ceiling. Nearest-surface and escape-surface queries. |
| `Scripts/Enemies/PursuerLeg.cs` | One leg: hip at the core, two joints, a claw. Analytic two-bone IK from a foot target; the knee bows outward. |
| `Scripts/Enemies/PursuerBody.cs` | The body: builds the rig from primitives, solves the stance, runs the gait, rears, sweeps the striking limb, travels between surfaces, owns health/damage/death, runs the three-layer telegraph. |
| `Scripts/Enemies/EnemyBrain.cs` | The shared five-state brain (search, chase, attack, flee, return) with perception and the state clock. Bodies supply the state ticks. |
| `Scripts/Enemies/PursuerBrain.cs` | This body's decisions: when to chase, commit, leave the floor, and come back. |
| `Scripts/Enemies/MeleeSlashAttack.cs` | The attack strategy: wind-up / swing / recover timings, the frozen arc, the hit test, damage. |
| `Scripts/Enemies/IDamageable.cs` | What the player's attack can hit. The sentry and the pursuer both implement it; `PlayerCombat` names no body. |
| `Scripts/Enemies/PursuerProfile.cs` | **Every tunable number**, as a ScriptableObject asset. The body, brain and attack read it and own no numbers of their own. |
| `Scripts/Enemies/PursuerDebug.cs` | Her tuning rig: screen overlay (F1) and click-to-walk command mode (T). |
| `Scripts/Enemies/PursuerProbe.cs` | The gate. Runs from the player build (`-pursuerProbe`) or inside the open editor (`Action Adventure → Run Pursuer Probe`). |
| `Editor/PursuerArenaBuilder.cs` | Generates `01_PursuerArena.unity`; creates/wires `Data/PursuerProfile.asset`, the player, the pursuer and the debug rig. |
| `Editor/PursuerGate.cs` | Menu entry that runs the same 24-check gate inside the open editor. |

New scenes: `Assets/_Project/Scenes/01_PursuerArena.unity` (7 authored faces — floor, ceiling, four walls, one
ledge underside — one player, one pursuer, one probe object). Added to Build Settings.

Probe seams added to existing files, both documented at their call sites: `PlayerCameraRig.SetLookAngles`
(a headless process has no cursor to lock, so aiming cannot go through `ApplyLook`) and `PlayerMotor.LastInput`
(the snapshot the motor used this frame).

## The rules the body holds

- **The legs drive the body — but only the rear.** Every foot is an IK target on an authored face. The rear-up is
  the legs pushing the core up, and `ReachCeiling` caps it at what the planted feet can hold, so a body can never
  rear past its legs. **Walking does not cap the height**: a foot that cannot reach is pulled in toward the body
  (`FitFeetToReach`). The first build applied the limit to every frame and the body crawled while walking
  (her eyes, 2026-11-18) — the limit is genuinely about the rear, not about locomotion.
- **One leg at a time.** The gait re-seats the leg whose rest position has drifted furthest, keeping the other
  four planted. No step starts while a strike phase is active, and no strike begins unless all five feet are
  planted — a strike is one limb up on a settled stance, never a limb up on a walking body.
- **Authored surfaces only.** Nothing raycasts for a surface to walk on. The arena's faces are marked in the
  builder; adjacency is derived from the rectangles, not authored twice.
- **The arc does not track her.** The aim is frozen when the wind-up starts; the hit test at 45 % of the swing
  compares her position against that frozen aim, so moving through the wind-up is the dodge. A missed swing still
  completes its arc before the limb returns.
- **The flee is vertical.** Below 40 % health the brain sends the body to an overhead face (preferring the
  ceiling), where it waits. It comes back when she is 8 m away, unseen for 3 s, or has spent 6 s outside the
  exchange — and the return is itself an announced travel, not a teleport.

## Verification

The gate is one headless player run; the same binary is the arena. Recipe (from the repo root):

```
steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec \
  <unity-editor>/Unity -batchmode -nographics -logFile Logs/build-probe-player.log \
  -projectPath "$PWD" -executeMethod PursuerArenaBuilder.BuildProbePlayer'

steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec \
  ./Builds/pursuer-probe/PursuerProbe.x86_64 -batchmode -nographics -pursuerProbe \
  -probeOut "$PWD/Logs/pursuer-probe.json" -logFile "$PWD/Logs/pursuer-probe-final.log"'
```

Exit 0 means every check passed; the JSON carries the per-check verdicts and the measured numbers. The arena can
also be rebuilt alone (menu `Action Adventure → Build Pursuer Arena`) or headlessly with
`-executeMethod PursuerArenaBuilder.BuildFromCommandLine`.

Two harness facts that will bite anyone re-running this:

- `-batchmode` runs unthrottled (~50 000 fps, `dt ≈ 2e-5`). At that step a CharacterController's move is smaller
  than its own skin width and it reports zero velocity, so the probe caps the frame rate at 60. Without that cap
  the player appears frozen while the motor insists it is walking at 4.16 m/s.
- A queued Input System state event is not held across frames in a headless player. Held keys are re-queued and
  flushed from a `[DefaultExecutionOrder(-1000)]` `Update`; mouse presses are left on the automatic path because a
  forced update from a coroutine eats the "pressed this frame" edge.

## Tuning it

Everything is in **`Assets/_Project/Data/PursuerProfile.asset`** — stride, step duration and lift, stance heights,
foot radius, leg lengths, travel timings, wind-up / swing / recover, reach, arc, damage, engagement and flee
distances, sight, health, glow colours. Change a value, re-enter play mode.

Her rig, in the arena scene (`Pursuer Debug` object):

| Key | What it does |
|---|---|
| **F1** | overlay on/off — surface label and kind (`floor` / `WALL` / `CEILING`), up vector, core height, raise %, planted/stepping/steps-per-second, travel target, attack phase, health, and the profile's gait numbers |
| **T** | command mode: the brain stops, the cursor frees; **left click** any authored face and the body travels to it (floor → wall → ceiling) and walks to the point |
| **R** | back to the brain |

Clicking a wall makes the body climb it; clicking the ceiling makes it walk upside down. Esc frees the cursor if a
click is swallowed by mouse-look.

## Starting values (agent defaults; hers to move)

None of these is a design decision — they are the numbers the first playable build runs with, and the ledger
carries them as taste debt.

| Value | Starting number |
|---|---|
| Health | 90 (player's data spike does 14) |
| Stance | 0.80 m core centre standing (**0.97 m shell top, measured; unchanged while walking**), rears to 1.60 m core centre (1.667 m shell top measured — the planted feet cap it) |
| Legs | 5, three armed, hip radius 0.26 m, thigh 0.80 m, shin 0.74 m, claw 0.18 m (1.72 m reach) |
| Foot circle | 0.72 m standing, 0.50 m reared |
| Gait | stride 0.42 m, step 0.18 s, lift 0.11 m, one leg at a time |
| Move | 2.2 m/s, turn 7 rad/s |
| Attack | wind-up 1.0 s, swing 0.26 s, recover 0.55 s, cooldown 0.7 s |
| Arc | reach 2.2 m, ±55°, vertical tolerance 1.7 m, damage 18 |
| Engagement | commits at 2.6 m, drops at 3.6 m, flees below 40 % health |
| Disengage | 8 m, or unseen 3 s, or 6 s outside the exchange |

## What this pass does not do

- **No console wiring.** The design's second ending (a hacked console dropping the body) is left to the encounter
  phase, per the scope decision; `PursuerBody.Shutdown()` exists for it and is unused.
- **No `.anim` clips.** Locomotion, rear-up, strike, stagger and collapse are all procedural this pass
  (her call). DESIGN §12 still expects clips for the discrete actions at the animation pass.
- **No audio.** Arrival is announced by the core-light pulse only; the "sound of its feet" is a design line with
  no asset behind it yet.
- **It does not chase across surfaces.** It travels between faces only for flee and return; a chase stays on the
  face it started on. If she leaves the floor, it keeps to the floor.
- **The core light is a point light plus an emissive sphere**, not a textured eye.
- **Her verdict so far (2026-11-18):** "it looks cute ! i think they're adorable" — the block body stays; a proper
  creature look is not wanted for now.
