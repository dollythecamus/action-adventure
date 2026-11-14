# Action/Adventure — build plan

Revision 13 · 2026-11-12 · D22 replaces the narrative-led coexistence/observation frame with a lean robot-AI-controlled setting and mechanics-first action/adventure: a human with an embodied brain interface hacks systems, traverses levels and defeats robot enemies. Earlier worldbuilding is optional subtext, not a gameplay constraint. D21's bounded climb/flight sandbox remains the only approved prototype; whole-project scope/schedule are still unbaselined against the hard **2026-12-04** deadline.

Status: **P0 scaffold landed; bounded movement comparison built.** The sandbox scene has climb and flight routes. Next: Chloe playtests both and reports what feels fun/unclear; iterate movement before defining more mechanics. No broader gameplay implementation or asset import is authorized before scope/schedule re-baselining. See D22 for superseded narrative decisions and `docs/DECISIONS.md` for current/open design state.

## 0. Facts this plan is built on (verified 2026-11-07)

| Fact | How it was proved |
|---|---|
| Unity **6000.6.3f1** is the only editor installed | `ls /home/chloe/Unity/Hub/Editor` → `6000.6.3f1` |
| Build targets possible today: **Linux x86_64, Windows x86_64, Android** | `ls <editor>/Editor/Data/PlaybackEngines/` |
| Project created from the **URP blank** template, headless, and imported twice | `Logs/import-1.log`, `Logs/import-2.log` → `Exiting batchmode successfully now!`, 0 `error CS` |
| Packages resolved: URP 17.6.0, Input System 1.19.0, Cinemachine (bundled **6.6.0**, the 3.x API), Timeline 6.6.0, ProBuilder 6.1.2, AI Navigation 2.0.12, uGUI 2.6.0, Test Framework 1.8.0, MCP for Unity v10.0.0, built-in modules | `Packages/packages-lock.json` (43 packages) |
| **Deadline: 2026-12-04 (Friday)** | Chloe's message in chat, 2026-11-10; `date -d 2026-12-04 '+%A'` |
| Time available: 24 calendar days / 18 weekdays from 2026-11-10 | calendar arithmetic in Python, 2026-11-10 |
| Art must look like a game, with near-zero asset-authoring time (hers, 2026-11-07) | her message → §5 |
| Current game direction | D22: mechanics-first action/adventure in a place controlled by robot AI; human with embodied brain interface hacks systems, traverses levels and defeats robot enemies; narrative stays lean (Chloe, 2026-11-12) |
| Code is **written fresh** — no files copied from `hero-shooter` (hers, 2026-11-07) | answer to Q6 |
| Free disk on `/home` | `df -h /home` → 46 G free |

## 1. One-sentence goal

A first-person action/adventure set in a place controlled by robot AI. The human player uses a brain interface to hack environmental systems, move through the levels and defeat robot enemies. The design priority is fun movement, hacking and combat mechanics; narrative stays lean and earlier worldbuilding remains optional subtext. The assignment's traversal, weapon, enemy, boss, animation, diegetic UI, build and documentation requirements still need to be scoped honestly against 2026-12-04.

## 2. Project identity

| | |
|---|---|
| Path | `/home/chloe/projects/action-adventure` (renameable until the theme is chosen) |
| Engine | Unity 6000.6.3f1, **URP** (PC renderer asset in `Assets/Settings/`) |
| Language / assembly | C#, single `Assembly-CSharp` (no asmdefs — fastest iteration); **written fresh** |
| Builds | Linux x86_64 + Windows x86_64 (both modules installed) |
| Distribution | itch.io page: cover, ≥3 screenshots, description, two build uploads |
| Git | local repo, `origin` created on first push (`github.com/dollythecamus`) |
| Docs | `docs/ASSIGNMENT.md` (brief + 18-row checklist) · `docs/PLAN.md` (this) · `docs/WORKING_RULES.md` (two modes, in trial) · `docs/PROJECT_LEDGER.md` · `docs/DESIGN.md` (**the graded design document**) · `docs/DECISIONS.md` (taste decisions) · `docs/LOOP.md` (core loop, row 10) · `docs/features/*` |
| Editor automation | **MCP for Unity v10** as a UPM git dependency; she starts the bridge, the agent drives the editor. Fallback: `unity-maestro` skill, `references/mcp-for-unity-bridge.md` |

**Graded deliverables** (no presentation, so this is the whole surface): the working build · the design document ·
the itch.io page · all 18 checklist rows demonstrable in the build. Revision 1's `CODE_DEFENSE.md` is dropped —
but the code is still written to be read, because the design document has to explain it and because a system
nobody can explain is the one that breaks in the last week.

## 3. Architecture

```
Assets/
  _Project/
    Scenes/
      00_Boot.unity            # flow controller lives here; nothing else
      10_Zone_Entry.unity      # tutorial zone, diegetic start terminal
      20_Zone_Approach.unity   # puzzles, ranged/melee gauntlet
      30_Arena_Boss01.unity    # boss arenas are separate scenes -> cheap iteration
      40_Zone_Depths.unity
      50_Arena_Boss02.unity
      60_Zone_Spire.unity
      70_Arena_Boss03.unity
      90_Endgame.unity
    Scripts/
      Core/       GameFlow, Health, IDamageable, ObjectPool, IPooled, SaveSystem, StoryFlags
      Player/     InputReader, PlayerMotor, MotorStates/, FirstPersonRig, GrappleGun, PlayerStatus
      Combat/     WeaponBase, MeleeWeapon, RangedWeapon, SpellWeapon, Projectile, ProjectilePool
      Enemies/    EnemyBrain, Perception, FSM/ (IState, StateMachine), Attacks/ (Melee, Ranged)
      Bosses/     BossBrain, Phases/, ArenaController
      Puzzles/    PuzzleActuator, IPuzzleSource, PressurePlate, KeyItemSocket, HookTarget, SequencePuzzle
      Narrative/  DialogueRunner, CutscenePlayer, IDialogueSpeaker
      Tutorial/   TutorialDirector, TutorialStep
      UI/         DiegeticCanvas, SpatialPanel, WorldHealthBar, TerminalUI
      Data/       EnemyDefinition, WeaponDefinition, BossDefinition, DialogueNode, TutorialStep
      Design/     IDesignTunable, DesignStrings, Editor/DesignSurfaceWindow — the mode-B surface
      VFX/        VfxOneShot, VfxPool
    Art/          Materials/, Shaders/, Characters/, Animations/, VFX/, Kits/ (imported CC0 packs)
    Prefabs/
  Settings/       URP assets + volume profile (fog, AO, bloom, tonemap, skybox)
docs/
```

Rules that keep it buildable in six weeks and readable afterwards:

1. **One responsibility per file.** A 400-line "PlayerController" cannot be written up in a design document and
   cannot be debugged at speed.
2. **One generic mechanism + a per-variant strategy** instead of near-copies: `EnemyBrain` + `IEnemyAttack`
   ("one brain, two bodies"), `WeaponBase` + three firing strategies, `BossBrain` + a phase table,
   `PuzzleActuator` + pluggable `IPuzzleSource`. Three bosses are data + three phase strategies, **not** three
   copies of a boss script.
3. **Data over hardcode.** Stats, waves, dialogue, tutorial steps, boss phase thresholds are ScriptableObjects;
   every tunable definition implements `IDesignTunable`, and strings live in a `DesignStrings` asset rather than
   in prefabs — that is what lets the mode-B design surface rewrite numbers, choices and UI text in one window
   (`docs/WORKING_RULES.md`). Hardcoded numbers or hardcoded prefab text are what make that tool impossible to
   build later.
4. **Diegetic-only rule (row 8), enforced mechanically:** no `Screen Space - Overlay` canvas may exist except the
   pause/options screen; the gate is `grep -rn "RenderMode.ScreenSpaceOverlay" Assets` → pause menu only. Health,
   ammo, magic charge and objective text are world-space or on the body.
5. **Asset workflow:** use generic blocks for early mechanics prototypes, then a Quaternius premade base plus a deliberately small procedural-visual identity layer. Check the exact pack contents, licence, visual coherence and Unity compatibility before import. The dominant procedural visual language and final pack/version remain undecided; keep custom geometry/VFX bounded to the agreed Dec 4 scope.

## 4. Requirement → system map

Same 18 rows as the checklist in `docs/ASSIGNMENT.md`, in the same order.

| # | Requirement | System that satisfies it | Phase |
|---|---|---|---|
| 1 | Linear story + cutscenes | `GameFlow` scene chain + `Timeline` sequences played by `CutscenePlayer` | P4 |
| 2 | Character dialogue | `DialogueRunner` over `DialogueNode` assets, typewriter, speaker swap, story flags | P4 |
| 3 | Playable tutorial | `TutorialDirector` + `TutorialStep` assets, gated on doing the verb, not on reading it | P4 |
| 4 | FP camera, melee/ranged/magic | `FirstPersonRig` (Cinemachine) + `WeaponBase` with three strategies | P1/P2 |
| 5 | Ranged/Melee enemies, FSM ×5 states | `EnemyBrain` + `StateMachine`: Search, Chase, Attack, Flee, Return; attack strategy per body type | P2 |
| 6 | Three boss fights, arenas on the map | `BossBrain` + `BossDefinition` phase table, 3 prefabs, 3 arena scenes at different heights. **D23 polish split**: one boss is the animation-class showcase (full polish); the other two are minimum-viable to satisfy the programming-class requirement | P5 |
| 7 | Puzzles open passages / grant items | `PuzzleActuator` + sources; each actuator drives a passage (door, bridge, lift) or an item grant | P3 |
| 8 | Diegetic + spatial UI only | `DiegeticCanvas`/`SpatialPanel`, health on the body, objective as an in-world marker | P6 |
| 9 | Characters, UI, scenery animated | Animator controllers on rigged kit characters; tweened diegetic UI; animated props. **D23**: the 3 animation-class enemies (1 boss + 2 non-boss) carry the bulk of this requirement's character-animation weight, with 8 distinct animated actions distributed across them | P7 |
| 10 | Coherent core loop | `docs/LOOP.md`: mechanics-first action—move through levels, hack environmental systems via the brain interface, and defeat robot enemies. Exact cadence/reward structure should emerge from movement and gameplay tests; narrative is lean context, not the loop's constraint. Three boss fights remain assignment requirements, identities/scope still open. | P2 & ongoing |
| 11 | Low poly, above Minecraft level | One CC0 kit family, faceted/PBR-lite materials, no photoreal attempts | P7 |
| 12 | Lighting, fog, AO, occlusion culling, post, skybox | URP volume profile + baked/mixed lights per zone + Occlusion Culling bake | P9 |
| 13 | Cinemachine, shaders, particles | CM virtual cameras per context; 2–3 Shader Graph shaders; particle systems | P1/P7 |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple on enemies/items/traversal points | `PlayerMotor` states + `GrappleGun` with three target types | P1 |
| 15 | Diegetic start and save | `DiegeticStart` terminal boots the run; `SaveShrine` writes `SaveSystem` (versioned JSON) | P6 |
| 16 | Epic endgame | Finale: three-phase final encounter reusing every verb, on a collapsing arena | P8 |
| 17 | +5 mechanics of choice | Define five mechanics for fun, distinctive movement/hacking/action play; exact choices follow playtesting. D20's old safe-channel examples are optional inspirations only (D22) | Scope TBD |
| 18 | Free theme / theme selected by Chloe | Robot-AI-controlled place; embodied human uses a brain interface to hack, traverse and defeat robot enemies; keep narrative lean and mechanics central (D22) | D22 |
| **19** | **Level design document + blueprints (level design class, D23)** | `docs/LEVEL_DESIGN.md` (or equivalent): a standalone design argument with blueprint imagery. Separate graded artifact | Docs |
| **20** | **3D animation — 3 enemies, 1 boss, 8 animated actions (3D animation class, D23)** | 3 rigged+animated enemy characters; 1 is the animation-class boss (full polish); 2 non-boss enemies; 8 distinct animated actions distributed across the three. Separate graded artifact | P7 / animation |

## 5. Mode B decisions — theme, art sourcing, mechanics and loop

**Current direction (D22, 2026-11-12).** Set the game in a place controlled by robot AI; a human with an embodied brain interface hacks environmental systems, moves through levels and defeats robot enemies. The design priority is a fun, mechanics-led action/adventure; narrative remains deliberately lean. D22 supersedes D4, D6, D8–D10 and D19 where they made coexistence, human security, research/observation or a policy payoff load-bearing; D20's safe-channel purpose is also superseded. D5/D7's embodied brain interface remains. D11's all-women presentation is not revisited here. Earlier coexistence, nonhuman-AI, body/wire and ecology ideas are optional undercurrent, not required worldbuilding or gameplay content.

Asset workflow remains: generic blocks for mechanics prototypes; Quaternius is the eventual base plus a procedural-visual layer, with exact pack/import deferred until whole-project scope is bounded. D21's climb/flight sandbox is the only approved gameplay prototype; Chloe's playtest is next. D22 resets the game's frame to movement, environmental hacking and robot combat. D19's observation loop and D20's safe-channel puzzle purpose are superseded; the five optional mechanics remain undefined and should be chosen for fun and mechanical identity after testing movement, not to satisfy old lore. Robot-enemy designs and bosses remain open. Do not implement unrelated gameplay or import an asset pack before scope/schedule re-baselining.
## 6. Schedule — full project remains unbaselined

The 2026-12-04 deadline remains hard. The former schedule is superseded and must not be used. On 2026-11-12 Chloe explicitly authorized a bounded movement-prototype experiment before the full re-baseline: a generic sandbox comparing climb and flight, tuned toward precise/readable control. This authorizes only this movement work. After her playtest, re-baseline remaining scope, cuts and gates against the deadline before starting unrelated gameplay or importing packs.

| Status | Work |
|---|---|
| Superseded | All dates, phases and gates from revision 2; see git history for the previous schedule |
| Built | Bounded movement sandbox: climb + flight comparison; see `docs/features/movement-sandbox.md` |
| Next | Chloe's playtest and movement feedback; then scope/schedule re-baseline for remaining work |


## 7. Cut list — superseded pending re-baseline

The previous cut order is not approved for the 2026-12-04 deadline. Reconsider cuts and retained requirements after the movement playtest and mechanics-first scope re-baseline; the prior list is preserved in git history.

## 8. Decisions

**Answered 2026-11-12:** D22's mechanics-first direction: a robot-AI-controlled place; a human with an embodied brain interface hacks environmental systems, traverses levels and defeats robot enemies; fun mechanics are primary and narrative stays lean. Prior coexistence/research/observation details are optional subtext, not required worldbuilding or gameplay constraints. The bounded climb/flight movement sandbox remains the only approved prototype; the hard deadline is **2026-12-04**. Quaternius remains the selected eventual asset base; exact pack/version and scope are open. **D23 (2026-11-12): two additional cross-class requirements (level design document + blueprints; 3D animation — 3 enemies, 1 boss, 8 actions total) are recorded. Prioritization rule: polish concentrates on the animation-class characters (especially the boss among them) and the level-design document; the other 2 programming-class bosses are deliberately lower-polish to protect delivery.**

**Still owed:**

1. Chloe's playtest of climb and flight; then define five optional mechanics around what feels fun and distinct, not the superseded D20 safe-channel story.
2. Robot-enemy designs, behaviors and the three required boss identities/placement — now also shaped by D23: one of the three bosses becomes the animation-class showcase and should be chosen with this in mind.
3. Re-baseline playable scope and phase schedule against 2026-12-04 after movement playtest; Chloe decides ambition/cuts. D23's prioritization rule is part of that re-baseline.
4. Exact Quaternius pack/version and asset scope, after re-baselining.
5. Design document language: PT-BR, English, or both.
6. Level-design assignment: which level to argue for, what blueprint format, and deliverable language (ties into Q5 and the level-design class rubric — rubric not yet provided).
7. 3D-animation assignment: per-character split of the 8 animated actions, and which of the three programming-class bosses is the animation-class boss (ties into Q2).

## 9. Risks

| Risk | Mitigation |
|---|---|
| Deadline and unbaselined wider scope: 22 calendar days (from 2026-11-12) and 18 assignment requirements; only the bounded movement experiment is approved | Re-baseline remaining scope; do not promise all rows without a feasible plan |
| **Asset fit / animation workload** | Quaternius is the selected foundation, but exact package contents/Unity fit and procedural-visual effort are unverified; select pack(s), then bound a representative procedural prototype to the re-baselined scope |
| Three bosses is the largest single block | one `BossBrain` + phase table; arenas in separate scenes |
| **Cross-class scope: 3 assignments, 1 deadline (D23)** | Polish split: animation-class boss gets full work; other 2 programming-class bosses are minimum-viable; level-design document is a standalone artifact. Re-baseline the schedule against this asymmetric load |
| Diegetic-only UI fights every quick HUD decision | mechanical grep gate; readouts designed in P1, not retrofitted |
| Design document left to the end stops matching the build | `DESIGN.md` is written in each phase's docs step; P10 is a pass over it, not its first draft |
| itch.io page ships builds that do not run on another machine | P11 gate launches both builds from a clean folder |

## 10. Motor architecture — the plan (decided 2026-11-13, mode B round 1)

**Status: built 2026-11-13 on branch `motor-rewrite` (S1–S7) and probe-verified in the live editor the same night.**
Five decisions taken by Chloe (`DECISIONS.md` D25) after playtest 2; checkpoint tag `mode-b-2026-11-13` marks the
tree before any of it. Every behavioural gate in §10.10 was measured in play mode (mantle 4/4 at 0.50 s, climb
4.20 m/s, dash direction + marker 0.147 m, camera clamps ±82/±35/±45, stances 3.2/6.0/1.8/0.9, hang 2 s no slip,
wall jump away + up, all four events), and the pass found and fixed four defects — see
`docs/tasks/2026-11-13_motor-rewrite.md`. **S8, her playtest, is the only gate still open**; nothing merges to `main`
until she says so. `docs/features/motor.md` is the built state.

### 10.1 Why a rewrite instead of more branches

`SandboxMovementController` is one `Update` with a chain of `if`s over private fields. It already
carries grounded, climb, mantle and dash, and each verb it gains multiplies the branches. There is also
no single owner of camera authority, FOV or feedback, so each of those gets sprinkled into whichever
branch needs it. Her requirement was literal: "it needs a decent architecture behind it".

### 10.2 Shape — five pieces, one owner each

| Piece | Owns | Does not |
|---|---|---|
| `MotorInput` | one immutable snapshot per frame: move vector, look delta, held/pressed flags | read devices from anywhere else |
| `PlayerMotor` | the state machine, `CharacterController`, velocities, which state is current | write the camera or FOV |
| `IMotorState` (one class per verb, shared `MotorContext`) | `Enter`, `Tick`, `Exit` for that verb | know about other states |
| `PlayerCameraRig` | yaw/pitch application, per-state clamp, scripted arcs, roll, FOV | decide when a state changes |
| `MotorFeedback` | shake, FOV kick, and later body-rig pose + animation events | change movement |

States emit events (`Landed`, `Dashed`, `Mantled`, `WallGrabbed`, `StateChanged`); the camera and
feedback layer subscribe. This is the seam the body rig plugs into later without touching movement code.

### 10.3 States declared now, implemented this pass

Declared in the table so adding them later is a small job rather than a second rewrite:

| State | This pass | Verb |
|---|---|---|
| `Locomotion` (tiers) | **build** | walk, sprint, crouch, prone |
| `Air` | **build** | jump, fall |
| `Dash` | **build** (reworked) | flight dash — untouched in kind, conditional in permanence |
| `Climb` | **build** (reworked) | climb |
| `Mantle` | **build** (reworked) | mantle |
| `WallHang` | **build** | hanging from a wall |
| `WallJump` | **build** | jumping from a wall |
| `Vault` | declare only | crossing over obstacles |
| `WallRun` | declare only | horizontal wall travel |
| `Grapple` | declare only | — |
| `Impact` | declare only | landing attack |
| `Stealth` | **build as a modifier** | detected-speed rules; not a state of its own |

Transitions are explicit and guarded: `Locomotion ⇄ Air` (grounded flag), `Air → Dash` (charge +
cooldown), `Locomotion|Air → Climb` (wall reach + climbable normal), `Climb → Mantle` (mantle target
found), `Climb → WallHang` (no upward input for N frames), `WallHang → WallJump` (jump pressed),
`Climb|WallHang → Air` (wall lost), `Air → Impact` (landing above a fall-speed threshold).

### 10.4 Camera policy per state (her answer)

| State | Yaw | Pitch | Extra |
|---|---|---|---|
| Locomotion, Air, Dash | free | free | — |
| Climb | free | clamped ±35° | 4–6° roll toward the wall |
| Mantle | **scripted arc** | clamped ±6° drift | ends looking where she will stand |
| WallHang | ±20° | clamped | — |
| Prone | free | clamped ±45° | camera height follows the pose |

Her wording: "climb yaw free, pitch clamped, mantle allows for slight drift clamped while the short
script plays" — so the mantle is a script with a *small* amount of look authority left to the player,
not a full lock and not free look.

### 10.5 Mantle contract — **authored at the level** (decided 2026-11-13)

Her call, and it replaces the runtime-probe contract entirely: "it would be better even for level design and the feedback
problems we have to actually have it deffined at the level where the player can mantle in relation to a wall". The level
says where a mantle exists and where it ends; the motor only decides *whether she is in a position to use it*.

**Rules.** These are the contract; the implementation must not add inference back.

| # | Rule | Why |
|---|---|---|
| R1 | A wall is **climbable only** if it (or a child) carries a `MantlePoint`. No point, no climb. | The "climbed into a top with no exit" state cannot be authored by accident — this is the fix for her stuck case, not a guard around it |
| R2 | The mantle target is `point.Exit.position`, authored. | Look direction, ray hits and geometry never decide where she ends up |
| R3 | The motor never raycasts for a top surface, never tests ledge clearance, never ranks surfaces. | Those became authoring-time questions (the validator, §10.12) |
| R4 | A started mantle is **committed**: no re-evaluation, no interrupt except death. | Removes the in-between state by construction |
| R5 | Grab conditions are authored too: `entryNormal`, horizontal `reach`, and the feet-height band that may grab. | A mantle is a designed affordance, so its limits are design data |
| R6 | Two beats over `duration`: rise 0–60 %, travel 42–100 %, momentum kept on exit. | Her answer: fast pull then settle |
| R7 | Camera plays `PlayMantleScript(exit, duration)` — an **8° clamped drift** budget, ending pitched ~8° down at the landing. | Her answer: "slight drift clamped while the short script plays" |
| R8 | An unreachable exit is an **authoring error**, reported by the validator — never discovered by a player. | Moves the failure to the only person who can fix it |

**Numbers:** climb **4.2 m/s** (hers, from 3.2); mantle **0.5 s** default, per-point override.

**Deleted by this decision:** the ray fan, the highest-surface rule, the runtime clearance test, and the earlier note that
"pitch never participates" — with nothing to interpret, that is now vacuous rather than a guarantee.

### 10.6 Climb pacing (her answer)

`climbSpeed` 4.2 m/s (from 3.2), so climb and mantle belong to the same body. Climb enters only on a
climbable normal, follows the wall as it moves, and exits by mantling, by losing the wall, or by hanging.

### 10.7 Dash (her answer)

- **Direction is movement input**, camera-relative and horizontal; `Space` adds an upward component;
  no input at all dashes straight up. Looking up no longer steers the dash — that removes the "look up,
  lose your landing" failure.
- **Landing marker**: a world-space ring on the first surface under the burst's ballistic end point,
  visible while a dash is available and the player is airborne. It is the readability answer, not a HUD.
- Cooldown 0.45 s and one dash per airtime carry over unchanged; distance stays 20 m/s × 0.18 s.

### 10.8 FOV and feedback (her answer: "slightly higher FOV for that legibility")

Base 75° → sprint 82°, dash 82°, climb 78°, prone 72°, blended over ~0.2 s. Camera shake on landing
(scaled by fall speed), dash start and exit, and the mantle settle. All values live in one
`FeedbackProfile` asset so tuning is one file, not a search.

### 10.9 Body rig — **planned now, not built** (her instruction)

"write the plans for hands + legs fully visible and building a placeholder body but don't implement it
now. and considering in the controller architecture how the movement state has to animate the body rig."

- **Two rigs, one pose source.** `PlayerBodyRig` (hips, chest, head, upper/lower arms, upper/lower legs,
  all primitives) parented to the player root, visible when looking down; `ViewArmsRig` (forearms + hands)
  parented to the camera for the in-view arms. Both read the same pose block, so they cannot disagree.
- **The contract the motor must expose — built in this pass even though nothing renders:** every state
  publishes a `BodyPose` each tick — `crouchAmount (0–1)`, `leanDegrees`, `bobPhase`, `strideLength`,
  `leftArmReach`/`rightArmReach` (0–1, climb/hang), and `stateTag` — plus events (`Landed`, `Mantled`,
  `Dashed`, `WallGrabbed`). If the motor ships without publishing this, the rig work later needs the
  motor opened again, which is the failure this plan exists to prevent.
- **State → pose mapping** (the table the rig will implement): locomotion cycles stride by horizontal
  speed with bob scaled by tier; sprint adds 8° lean; crouch blends the pose to 1 and lowers camera
  height; prone goes flat with a 72° FOV; climb alternates arm reach by vertical speed; hang is an idle
  with both arms extended; dash throws both arms back and adds the shake; mantle plays the pull beat then
  the settle.
- **Art is not part of this.** The placeholder body stays primitive; real character animation belongs to
  the animation-class requirement (D23) and its 8 actions, which is separate work.

### 10.10 Gates

| Step | Proof it worked |
|---|---|
| Motor refactor with no behaviour change | every existing probe result reproduced from `docs/tasks/2026-11-13_movement-and-slice.md` before any new verb lands |
| Mantle contract | probe: from `y=4.00` at the two-cube wall, the chosen target is `y=5.32`; from every height in 3.3–4.6 the player ends standing on the landing; no state ever rests between the cubes |
| Climb pacing | measured ascent rate ≈ 4.2 m/s and mantle 0.5 s ± one frame |
| Dash rework | from a standstill with no input, dash direction is straight up; with `W` held it is camera-forward horizontal; marker position equals where the player lands within 0.3 m |
| Camera policy | pitch clamps measured per state; the mantle script ends with the camera facing the standing direction |
| Body-rig seam | every state publishes a non-default `BodyPose` and the four events fire on their transitions |
| Feel | her playtest — the only gate that cannot be probed |

### 10.12 Authored mantle affordances — the design and the editor tooling (decided)

**Status: decided 2026-11-13**, three answers from her: per-ledge `MantlePoint` with an authored exit · climbability gated
on the data · all three editor tools (gizmos, click-to-place, validator). Nothing implemented — see §10.14 for sequence.

#### The data model

One component, placed on the level geometry:

| Field | Meaning | Default |
|---|---|---|
| `exit` | child transform: where her feet end up, and the camera script's target | snapped to the top surface |
| `entryNormal` | which face may be grabbed from | face normal |
| `reach` | horizontal grab distance, feet → volume | 1.9 m |
| `heightBandLow` / `heightBandHigh` | feet-height range, relative to the exit height, that may grab | −0.2 / 2.6 m |
| `duration` | seconds for the move | 0.5 s |
| `style` | `PullUp` / `ClimbOver` / `Vault` — picks the curve now, the animation later | PullUp |
| `usableFrom` | `Climb` / `Air` / `Ground` / `Any` | Any |

Requirements on the object: a `BoxCollider` set as a trigger, on a dedicated **`Mantle` layer**, so movement queries touch
authored volumes and nothing else. The volume is parented to the geometry, so it moves with it.

#### Editor workflow — what a level designer actually does

1. **Place.** Select the wall/ledge geometry, run **Action Adventure → Mantle → Add Point On Selected Edge**. The tool finds
   the lip (downward ray along the face from the selection's bounds), creates a child `Mantle Point` sized to that face,
   sets the layer and trigger, and drops an `Exit` child on the surface using a capsule check whose result it prints. One
   click per lip; a whole blockout is minutes. Undo-registered.
2. **See.** The component draws its own gizmos in the Scene view: volume wire, grab band as a line up the face, an entry ray
   showing reach, and the exit as a sphere + a 1.8 m standing line. Authored data is legible **before** Play — this is the
   half of the feedback problem that runtime cannot fix.
3. **Check.** **Action Adventure → Mantle → Validate** reports, per point: missing exit · exit inside geometry (capsule
   check) · no floor under the exit · entry face blocked · band entirely above the wall top (unreachable) · duration ≤ 0 ·
   two points closer than 0.3 m · and **climbable-looking vertical faces with no point within 3 m**. Failures are printed as
   one summary and each bad point is selected on click.
4. **Tune.** Numbers come from one `MovementProfile` asset, so a kit stays consistent and one edit moves every mantle.

#### Runtime flow

1. `E` held + a vertical face in reach → the motor checks `MantlePoint.ExistsFor(hit.collider)`; **no point means no climb**.
2. While climbing, `MantlePoint.TryFind(feet, facing)` returns the nearest authored point whose band, reach and face match.
3. Mantle begins: target `point.Exit.position`, duration `point.Duration`, camera script started, state committed.
4. On exit: momentum kept, state returns to locomotion, `Mantled` event fires (for feedback and the body rig).

#### Migration of the current sandbox

The sandbox scene is generated from `MovementSandboxBuilder`, so the builder creates the points: one on the climb wall face
with its exit on the landing top (`y=5.3`), and points on the vault walls so the climb-over route stays legitimate. Real
levels get them from the placement tool.

**Costs, stated:** emergent mantling is gone — she mantles where the level says so. Every existing wall and every imported
Quaternius piece needs a pass, which is what the placement tool exists for, and geometry drift is caught by the validator
rather than by a player.

### 10.11 Out of scope this pass

Wall run, grapple, impact, prediction jump, vault, double jump, the permanence of the flight dash, and
all real art or animation. Input keys for crouch/prone/hang are proposed (`C` crouch, `Ctrl` prone,
`Space` wall-jump, `E` still climb) and are **taste defaults to confirm in the playtest**, not settled.

### 10.13 Per-verb specification — seven built this pass

Numbers are defaults to prove the mechanism, not design. Her own numbers are marked **(hers)**. Every state publishes a
`BodyPose` block and may raise `Landed` / `Dashed` / `Mantled` / `WallGrabbed` (§10.9).

| Verb | State | Input (proposed) | Numbers | Camera | FOV | Pose published | Gate |
|---|---|---|---|---|---|---|---|
| Walk | `Locomotion.Walk` | `WASD` | 3.2 m/s, accel 24 | free | 75 | stride, bob | measured speed |
| Sprint | `Locomotion.Sprint` | `Shift` held | 6.0 m/s | free | 82 | fast stride, 8° lean | measured speed + lean |
| Crouch | `Locomotion.Crouch` | `C` toggle | 1.8 m/s, capsule 1.2 m, eye 1.15 m | free, lower | 75 | `crouchAmount=1` | capsule height + eye height |
| Prone | `Locomotion.Prone` | `Ctrl` held | 0.9 m/s, capsule 0.7 m, eye 0.55 m | pitch clamped ±45° | 72 | flat prone | same, plus no clipping on entry |
| Air | `Air` | `Space` | jump 1.4 m, gravity −22 | free | 75 | air pose | measured apex |
| Dash | `Dash` | `F` | 20 m/s × 0.18 s, cooldown 0.45 s, one air charge, 0.32 kept; **direction = movement input, `Space` adds lift** | free | 82 | arms back, shake | direction follows input; marker within 0.3 m of the real landing |
| Climb | `Climb` | `E` held at an **authored** point | **4.2 m/s (hers)** | yaw free, pitch ±35°, 4–6° roll | 78 | alternating arm reach | measured ascent rate |
| Mantle | `Mantle` | auto at an authored point | **0.5 s, pull then settle (hers)** | scripted + 8° drift | 78 | pull-up | ends at the authored exit ±0.15 m |
| Wall hang | `WallHang` | `E` with no vertical input for 0.25 s | 0 m/s | yaw ±20° | 78 | hang idle | holds 2 s without slipping |
| Wall jump | `WallJump` | `Space` while climbing or hanging | 4.0 m/s out, 5.0 m/s up | free | 82 | push-off | leaves the face and gains height |

**Two details that are not optional:**

- **Headroom before standing.** Going crouch/prone → stand raycasts the capsule's standing volume first; if it is blocked she
  stays crouched. Without this she stands up inside geometry the first time a low gap is designed.
- **Capsule changes are state-owned.** `CharacterController.height`/`center` move with the state, and the camera height is
  driven from the same pose value, so the eye and the collider can never disagree.

### 10.14 Implementation sequence — the order it gets built

Branch `motor-rewrite`; commits per step; merged to `main` when she says. Checkpoint `mode-b-2026-11-13` is the revert point
for the whole pass.

**Built 2026-11-13 — S1 through S7 landed, S8 open.** Each step below landed as written; the gates in the last column
were **not** run because no editor was open (the build was compile-verified headless instead). Run them in order
before the playtest — the checklist with the exact probes is `docs/tasks/2026-11-13_motor-rewrite.md`.

| Step | What lands | Files | Gate before moving on |
|---|---|---|---|
| **S1** | Motor skeleton: input snapshot, state machine, camera rig. No new verbs. | `MotorInput.cs`, `IMotorState.cs`, `MotorContext.cs`, `PlayerMotor.cs`, `PlayerCameraRig.cs`; `SandboxMovementController.cs` retired; builder rewired | Every probe result in `docs/tasks/2026-11-13_movement-and-slice.md` reproduces except the probe-based mantle (superseded by S2's authored gate) |
| **S2** | Mantle authored at the level: data, registry, gating, authored exit, camera script, builder places points | `Traversal/MantlePoint.cs`; `SandboxMovementBuilder.cs` | A wall with **no** point cannot be climbed; with a point, entering from any height in the band ends at the authored exit ±0.15 m; no state rests between the two cubes |
| **S3** | Editor tools: gizmos (in the component), place-on-edge, validator | `Editor/MantleTooling.cs` | Validator reports the sandbox clean; a deliberately broken exit produces exactly one named error; the tool creates a valid point on the vault wall in one action |
| **S4** | Dash rework + landing marker | `PlayerMotor` states, `Traversal/DashLandingMarker.cs` | No input → straight up; `W` held → camera-forward horizontal; marker within 0.3 m of where she actually lands |
| **S5** | Locomotion tiers, crouch, prone, headroom rule | `LocomotionState.cs` | Measured speeds and eye heights per the table above; standing is refused under a low ceiling |
| **S6** | Wall hang + wall jump | `WallHangState.cs`, `WallJumpState.cs` | Hang holds 2 s; wall jump leaves the face and gains height |
| **S7** | Pose seam, shake, FOV blend | `MotorFeedback.cs` | Every state publishes a non-default pose block; all four events fire on their transitions |
| **S8** | — | — | **Her playtest.** The only gate that cannot be probed |

**Seeds already written, not to be trusted:** two files from before her halt sit in
`~/.hermes/cache/scratch/mantle-draft/` (`MantlePoint.cs`, `PlayerCameraRig.cs`). They were never compiled or wired. Treat
them as notes on the design above, and rewrite rather than import — the contract changed after they were written.

