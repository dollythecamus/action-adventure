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

**Status: planned, not implemented.** Five decisions taken by Chloe (`DECISIONS.md` D25) after playtest 2;
checkpoint tag `mode-b-2026-11-13` marks the tree before any of it. Nothing in this section describes
built code — `docs/features/movement-sandbox.md` is the built state.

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

### 10.5 Mantle contract — **under revision, not decided** (her 2026-11-13 proposal: authored at level)

> The runtime-resolution contract below is what an earlier round produced. Chloe's 2026-11-13 answer replaces it in
> principle: mantle affordances belong to the **level**, not to a runtime probe. See §10.12. Keep this text only until
> she picks the authoring unit, then rewrite this section in place.


1. **One target, highest surface.** A downward ray fan (3 forward offsets × 3 lateral offsets) collects
   every walkable hit; the **highest** one above the current feet wins. The test wall being two cubes
   (wall top `y=5.0`, landing top `y=5.3`) stops being ambiguous by construction — the lower one is
   discarded rather than raced against.
2. **Clearance against the target only.** Today a clearance capsule test fails because the landing
   slab's side sits inside the capsule while the probe is aiming at the *lower* wall top. With the
   highest surface chosen and the clearance volume lifted to that surface, the conflict disappears.
3. **Committed once started.** No re-evaluation mid-move and no interrupt except death, so there is no
   "stuck between" state to be in.
4. **Two beats**: a fast pull for the first 60 % of 0.5 s, then a settle, landing with her momentum kept.
5. **Pitch never participates.** The probe reads `transform.forward` flattened. Recorded here so the
   "looking up mantles better" observation is not re-litigated as a code path.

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

### 10.12 Authored mantle affordances — proposal (hers, 2026-11-13)

**Her words.** "it would be better even for level design and the feedback problems we have to actually have it deffined at
the level where the player can mantle in relation to a wall- this would be another architecture change and allows more
options for the level design and movement. so the mantle contract test wouldn't depend on where the player is looking ever,
or checking clearence for the surface, those things were already designed at the level."

**What that means in code.** The motor stops inferring a ledge. A mantle becomes a move to an **authored exit pose**, and
every place a mantle can happen exists because a designer put it there. Consequences:

- The mantle probe, the highest-surface rule, the ray fan and the runtime clearance test in §10.5 all disappear.
- Look direction cannot matter — there is nothing to interpret.
- The camera script (§10.4) gets a target it can author against: the exit pose, not a guess.
- A wall with no mantle data should not be climbable past a point, or the player climbs into a top with no exit — the exact
  bug she hit. Climbability moves from "any vertical face" to "authored climbable geometry".

**The three ways to author it** (choice belongs to her; costs are honest):

| | Authoring unit | Where it lives in the editor | Cost |
|---|---|---|---|
| **A** | Per-ledge `MantlePoint` volume | A box trigger on its own `Mantle` layer hugging the lip, with a child `Exit` transform | One component per ledge; needs a manual pass on every climbable wall; most control |
| **B** | Whole-wall `ClimbableSurface` | Component on the wall; the top edge derives from the renderer bounds or a top-edge child | Cheapest to author; a wall is one unit, so a wall with two lips at different heights cannot be expressed |
| **C** | Prefab kit (`Ledge_PullUp_2m`, `Ledge_Vault_1m`, …) bundling wall + volume + exit | Prefab Browser, dragged in | Best for the level-design class deliverable (the kit *is* the level grammar); limits shapes to what the kit contains |

**How the editor side actually works, either way** — this is the part that has to be built:

1. **Layer.** A `Mantle` layer, so movement queries touch authored volumes and nothing else.
2. **The component.** `MantlePoint` with: `exit` (child transform — the standing position, which is also where the camera
   script ends), `entryNormal`, `width`, `heightBand` (how far up the face it can be grabbed), `usableFrom`
   (Ground / Climb / Air), `style` (PullUp / ClimbOver / Vault), `duration`. Defaults come from one `MovementProfile` asset
   so a kit stays consistent.
3. **Scene-view gizmos.** The grab band drawn as a ribbon on the face, the exit as a standing figure + arrow, and the
   clearance box around the exit. This is the fix for the *feedback* half of her complaint: the designer sees the mantle's
   shape while editing, and the player's camera script has a pose to aim at.
4. **A placement tool.** `Action Adventure/Mantle/Add point on selected edge`: takes the selected object (or the face under
   the scene cursor), finds the lip by raycasting down the face, creates the volume sized to the face width, parents it to
   the geometry, and drops the `Exit` child on the surface with a capsule-check result reported inline. Turns a 30-second
   hand job into a click for every ledge in a blockout.
5. **A validator.** `Action Adventure/Mantle/Validate`: reports per point — exit inside geometry, exit has no floor, entry
   face blocked, duplicate/overlapping points, a climbable wall with no point. This is where "the level already designed it"
   is *checked* rather than assumed, and it is the tool that stops geometry drift from silently creating unclimbable walls.
6. **Runtime query.** `MantleRegistry` (built at scene load from the `Mantle` layer) → the climb state asks for a candidate
   matched by facing, horizontal span and height band → the mantle plays to `exit.position` with `style` picking the curve.
   No raycast fan, no clearance test, no dependence on look.

**What this costs us.** Emergent mantling is gone: the player mantles where the level says so. For a hand-authored, linear,
level-design-graded game that is a feature — routes become authorable and the blueprints can annotate every mantle. It does
mean every climbable wall in the sandbox and every imported Quaternius piece needs a pass, which is why item 4 exists.

**Open in this section:** which authoring unit (A/B/C), whether climbability is gated on authored data, and how much tooling
lands in the same pass as the rewrite.

---

### 10.11 Out of scope this pass

Wall run, grapple, impact, prediction jump, vault, double jump, the permanence of the flight dash, and
all real art or animation. Input keys for crouch/prone/hang are proposed (`C` crouch, `Ctrl` prone,
`Space` wall-jump, `E` still climb) and are **taste defaults to confirm in the playtest**, not settled.

