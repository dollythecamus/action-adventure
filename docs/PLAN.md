# Action/Adventure — build plan

Revision 21 · 2026-11-17 · D22 remains the current game frame. The movement sprint is complete and accepted. D31–D37 set the slice-first order and full-brief target. D38 replaces a fixed hour budget with daily, organic phase-by-phase progress through **2026-12-04**; actual completion will be assessed near the deadline. The **103–171 hour** full-effort estimate remains planning context, not a daily quota or a promise of full coverage.

Status: **Movement sprint complete and accepted 2026-11-17.** Next for level creation: prove a modular terrace-band authoring loop in a separate one-pocket kit workbench (D47), then use the kit for the playable lower-tower entry / first-terrace slice and integrate the existing melee pursuer. The slice rises through dense terrace pockets toward a landmark visible ahead and also serves as the level-design assignment. Keep the full-height non-playable tower experiment separate. Author the blueprint and design deliverable in Markdown; resolve the Notion gap when those artifacts are due. Advance daily according to Chloe's priorities, verify each phase, and reassess scope near 2026-12-04; no fixed hours-per-day or guarantee of full-brief completion.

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
| 10 | Coherent core loop | `docs/LOOP.md`: **movement + stealth spine (D44)** — read the room, learn what is watching it, take a line the machines never see, and when a threat blocks the only line, remove it, slip it or turn it off. **Combat is a cost and pays nothing but the removal of one immediate threat**; the three boss arenas are the game's only mandatory combat and carry the melee/ranged/magic depth. Narrative is lean context, not the loop's constraint. Cadence and the loop's payoff structure still being defined forward with her (D44). | P2 & ongoing |
| 11 | Low poly, above Minecraft level | One CC0 kit family, faceted/PBR-lite materials, no photoreal attempts | P7 |
| 12 | Lighting, fog, AO, occlusion culling, post, skybox | URP volume profile + baked/mixed lights per zone + Occlusion Culling bake | P9 |
| 13 | Cinemachine, shaders, particles | CM virtual cameras per context; 2–3 Shader Graph shaders; particle systems | P1/P7 |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple on enemies/items/traversal points | `PlayerMotor` states + `GrappleGun` with three target types | P1 |
| 15 | Diegetic start and save | `DiegeticStart` terminal boots the run; `SaveShrine` writes `SaveSystem` (versioned JSON) | P6 |
| 16 | Epic endgame | Finale: three-phase final encounter reusing every verb, on a collapsing arena | P8 |
| 17 | +5 mechanics of choice | Define five mechanics for fun, distinctive movement/hacking/action play; exact choices follow playtesting. **D44 makes stealth mechanics the natural first candidates** (it is the loop's spine, and the brief does not require stealth, so it belongs to this row); D20's old safe-channel examples are optional inspirations only (D22). | Scope TBD |
| 18 | Free theme / theme selected by Chloe | Robot-AI-controlled place; embodied human uses a brain interface to hack, traverse and defeat robot enemies; keep narrative lean and mechanics central (D22) | D22 |
| **19** | **Level design document + blueprints (level design class, D23)** | `docs/LEVEL_DESIGN.md` (or equivalent): a standalone design argument with blueprint imagery. Separate graded artifact | Docs |
| **20** | **3D animation — 3 enemies, 1 boss, 8 animated actions (3D animation class, D23)** | 3 rigged+animated enemy characters; 1 is the animation-class boss (full polish); 2 non-boss enemies; 8 distinct animated actions distributed across the three. Separate graded artifact | P7 / animation |

## 5. Mode B decisions — theme, art sourcing, mechanics and loop

**Current direction (D22, 2026-11-12).** Set the game in a place controlled by robot AI; a human with an embodied brain interface hacks environmental systems, moves through levels and defeats robot enemies. The design priority is a fun, mechanics-led action/adventure; narrative remains deliberately lean. D22 supersedes D4, D6, D8–D10 and D19 where they made coexistence, human security, research/observation or a policy payoff load-bearing; D20's safe-channel purpose is also superseded. D5/D7's embodied brain interface remains. D11's all-women presentation is not revisited here. Earlier coexistence, nonhuman-AI, body/wire and ecology ideas are optional undercurrent, not required worldbuilding or gameplay content.

Asset workflow remains: generic blocks for mechanics prototypes; Quaternius is the eventual base plus a procedural-visual layer, with exact pack/import deferred until whole-project scope is bounded. D21's climb/flight sandbox was the only approved gameplay prototype; it became the motor rewrite and its five playtest rounds closed on 2026-11-17, accepted. D22 resets the game's frame to movement, environmental hacking and robot combat. D19's observation loop and D20's safe-channel puzzle purpose are superseded; the five optional mechanics remain undefined and should be chosen for fun and mechanical identity, not to satisfy old lore. Robot-enemy designs and bosses remain open. D31–D37 define one playable lower-entry slice, its melee-pursuer encounter, its rising dense-pocket route, its use as the level-design assignment, Markdown-first authoring with Notion resolution deferred, and the full-brief coverage target before the deadline. The full-height non-playable tower experiment remains a separate reference. Do not implement post-movement gameplay or import an asset pack before scope/schedule re-baselining.

## 6. Schedule and effort estimate — full-brief target, dates not yet baselined

The 2026-12-04 deadline remains hard. The former schedule is superseded and must not be used. The movement sprint is complete and accepted. D31–D36 set the slice-first direction; D37 keeps that order while targeting all 18 game requirements plus both cross-class deliverables by the deadline, with a separate estimate required before implementation. The full-height non-playable tower experiment remains separate.

**Measured starting point.** The tracked scenes are the Unity sample scene, `99_MovementSandbox`, and three generated authoring scenes (`ValidationSection`, `ServiceBend`, `EntryBlockout`); no playable tower-slice scene exists. The motor is built and accepted, including locomotion, crouch/prone, jump/fall, dash, climb/mantle, wall hang, wall jump and slide. The generated movement sandbox also contains prototype `PlayerCombat`, `SentryDrone`, `HackConsole` and `SecurityDoor` systems. Those are not yet a production level or a full enemy FSM. Cinemachine is installed, but the current player camera is a custom rig. `Vault`, `WallRun`, `Grapple` and `Impact` are unbuilt; the implemented jump is single-jump with coyote/buffer grace, not double jump. The separate dash landing marker was removed and should not be counted as satisfying the brief's "prediction Jump" without clarifying what the rubric means. These facts bound the estimates below; the scene/asset state still needs to be verified at each implementation phase.

**Planning estimate (not an availability claim).** A slice-first package is estimated at **24 hours**: route/scope baseline 2h; playable slice blockout 6h; one melee pursuer 5h; encounter integration and playtest 4h; Markdown blueprint/design deliverables 3h; verification/freeze 2h; buffer 2h. This covers the first slice and its level-design assignment, not the entire brief.

| Additional work after the slice-first package | Brief rows / evidence | Estimated hours |
|---|---|---:|
| Story, dialogue and playable tutorial | 1–3; no production narrative/tutorial systems are present | 7–13 |
| Melee/ranged/magic weapon breadth and Cinemachine integration | 4; current data-spike prototype is not the required three-weapon set | 5–9 |
| Ranged enemy and fuller five-state FSM beyond the slice pursuer | 5; current sentry has simple patrol/chase/contact behavior | 4–7 |
| Three distinct bosses and arenas | 6; no boss system or boss scenes are present | 12–20 |
| Puzzle/item systems beyond the hack-console/door prototype | 7 | 2–4 |
| Production diegetic/spatial interfaces | 8; the sandbox also has a screen-space debug panel that must not ship as player UI | 2–4 |
| Character/UI/environment animation, plus 3 enemies + 1 boss and 8 actions | 9 and animation assignment; assumes suitable imported rigs/clips can be found | 12–24 |
| Core-loop integration and tuning | 10 | 2–4 |
| Low-poly kit selection and project integration | 11; exact Quaternius pack/version is unverified | 3–6 |
| Lighting, fog, AO, post-processing and occlusion bake | 12; URP is configured, per-level setup is not | 2–4 |
| Shaders and particles | 13; packages are available, authored effects are not | 2–5 |
| Remaining traversal verbs and grapple target types | 14; see missing verbs above | 6–10 |
| Diegetic start and save | 15; no production start/save flow is present | 3–5 |
| Epic endgame sequence beyond the final boss fight | 16 | 4–7 |
| Choose and implement five optional mechanics | 17; choices remain open and are taste decisions | 8–16 |
| Theme write-up | 18; theme is already chosen in D22 | 0–1 |
| Build, clean-folder launch checks and itch.io delivery | project deliverables in §2 | 5–8 |
| **Additional work estimate** | **Rows 1–18 and project delivery, with slice work not counted twice** | **79–147** |

The level-design document and blueprint (cross-class requirement 19) are included in the 24-hour slice package; the animation assignment (cross-class requirement 20) is included in the animation estimate above. Therefore the estimated full effort is **103–171 hours**, with a **137-hour planning midpoint**. This is a rough estimate, not a promise: it assumes blockout geometry, reuse of the motor and existing prototypes, suitable CC0 character/animation assets, and no major rubric-driven redesign. The Markdown authoring time is included; Notion migration is not. The previous class rubric/headings and asset availability remain unverified.

**Progress model (D38).** Chloe does not want a fixed total-hour or hours-per-day commitment: this project is her highest priority through the deadline, and progress will be worked out organically, one plan step at a time each day. Keep the full brief as the target, but do not promise that every requirement will be complete. At each step, follow her chosen focus, finish and verify that phase, then reassess the next step and remaining rubric coverage. Near 2026-12-04, freeze and report what is actually complete; anything unfinished remains explicitly incomplete rather than being silently counted as covered. The 103–171h figure is only a rough effort estimate, not a time quota or evidence of available hours.

| Status | Work |
|---|---|
| Superseded | All dates, phases and gates from revision 2; see git history for the previous schedule |
| Built | Bounded movement sandbox: climb + flight comparison; see `docs/features/movement-sandbox.md` |
| **Done 2026-11-17** | The movement sprint: motor rewrite (S1–S7), five feel rounds (T1–T8), her verdict "i'm satisfied with the movement like this for now". Accepted; the branch is not yet merged to `main` |
| **Built 2026-11-23** | Tower authoring milestones: shared section builder, cable authoring/baking, unified red alert, second section and `EntryBlockout` draft. Gate green; no playable encounter or cross-band connector. |
| **Next for level creation** | Prove placement, rearrangement, Undo and independent band inspection with a one-pocket workbench (D47). Verify that saved parts stay reusable. It is not a playable level. |
| **Then** | Design and block out the playable entry slice for the movement-and-stealth loop; integrate the existing melee pursuer. Actual level functions and playable routes belong here, not in the workbench. |


## 7. Cut list — superseded pending re-baseline

The previous cut order is not approved for the 2026-12-04 deadline. The movement sprint is complete; reconsider cuts and retained requirements during the post-movement scope re-baseline. The prior list is preserved in git history.

## 8. Decisions

**Answered 2026-11-12:** D22's mechanics-first direction: a robot-AI-controlled place; a human with an embodied brain interface hacks environmental systems, traverses levels and defeats robot enemies; fun mechanics are primary and narrative stays lean. Prior coexistence/research/observation details are optional subtext, not required worldbuilding or gameplay constraints. The bounded climb/flight movement sandbox remains the only approved prototype; the hard deadline is **2026-12-04**. Quaternius remains the selected eventual asset base; exact pack/version and scope are open. **D23 (2026-11-12): two additional cross-class requirements (level design document + blueprints; 3D animation — 3 enemies, 1 boss, 8 actions total) are recorded. Prioritization rule: polish concentrates on the animation-class characters (especially the boss among them) and the level-design document; the other 2 programming-class bosses are deliberately lower-polish to protect delivery.**

**Still owed:**

1. Define five optional mechanics for fun and mechanical identity during the re-baseline, not to satisfy the superseded D20 safe-channel story.
2. D33 chooses one melee pursuer for the first slice's initial encounter. Its identity/behavior and the wider enemy roster, including the three required boss identities/placement, remain open. D23 requires one animation-class showcase boss and two lower-polish programming-class bosses.
3. D37 keeps slice-first order while targeting full brief coverage by 2026-12-04. D38 sets daily organic progress with no fixed hour budget; reassess coverage near the deadline and report only completed work. Exact footprint/connections, landmark identity/placement, pursuer behavior, wider roster, rubric and phase gates remain to be resolved step by step.
4. Exact Quaternius pack/version and asset scope, after re-baselining.
5. Design document language: PT-BR, English, or both.
6. Level-design assignment: D35 selects the first playable slice as the assignment level; D36 selects Markdown-first authoring and defers the Notion gap. The prior-class rubric/headings and the eventual Notion submission workflow remain to be checked before final delivery.
7. 3D-animation assignment: per-character split of the 8 animated actions, and which of the three programming-class bosses is the animation-class boss (ties into Q2).

## 9. Risks

| Risk | Mitigation |
|---|---|
| Deadline and unbaselined wider scope: 18 assignment requirements remain against 2026-12-04. The slice also serves the level-design assignment, but footprint, landmark, pursuer behavior, wider roster, blueprint requirements, cuts and gates remain | Re-baseline before implementation; do not promise all rows without a feasible plan |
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
`docs/tasks/2026-11-13_motor-rewrite.md`. **S8, her playtest, was completed on 2026-11-17 and movement was accepted** (see §11); the branch remains unmerged to `main` until she decides. `docs/features/motor.md` is the built state.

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
| R2 | The mantle target is `point.Exit.position`, authored. **Superseded 2026-11-17 (§11.8):** the authored point keeps the **height and inset**; the **lateral column comes from where she is on the wall**. Look direction still never participates. | Look direction, ray hits and geometry never decide where she ends up |
| R3 | The motor never raycasts for a top surface, never tests ledge clearance, never ranks surfaces. | Those became authoring-time questions (the validator, §10.12) |
| R4 | A started mantle is **committed**: no re-evaluation, no interrupt except death. | Removes the in-between state by construction |
| R5 | Grab conditions are authored too: `entryNormal`, horizontal `reach`, and the feet-height band that may grab. | A mantle is a designed affordance, so its limits are design data |
| R6 | Two beats over `duration`: rise 0–60 %, travel 42–100 %, momentum kept on exit. | Her answer: fast pull then settle |
| R7 | Camera plays `PlayMantleScript(exit, duration)` — an **8° clamped drift** budget, ending pitched ~8° down at the landing. | Her answer: "slight drift clamped while the short script plays" |
| R8 | An unreachable exit is an **authoring error**, reported by the validator — never discovered by a player. | Moves the failure to the only person who can fix it |

**Numbers:** climb **4.2 m/s** (hers, from 3.2); mantle **0.5 s** default, per-point override.

**Deleted by this decision:** the ray fan, the highest-surface rule, the runtime clearance test, and the earlier note that
"pitch never participates" — with nothing to interpret, that is now vacuous rather than a guarantee.

### 10.6 Climb pacing (her answer) — speed superseded 2026-11-17 by §11.3 (+30 % → 5.46 m/s); the pacing and the exits stand.

The 2026-11-13 version:

`climbSpeed` 4.2 m/s (from 3.2), so climb and mantle belong to the same body. Climb enters only on a
climbable normal, follows the wall as it moves, and exits by mantling, by losing the wall, or by hanging.

### 10.7 Dash (her answer) — **superseded 2026-11-17 by §11.4**: horizontal only, along the movement input, no `Space` lift, no straight-up dash, no landing marker. Kept as history.

The 2026-11-13 version:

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

> **Superseded 2026-11-17 (§11.2 and §11.3):** the **input** column no longer describes the game — `Shift` is dash, `Space`
> climbs (`E` gone), `Ctrl` tap/holds crouch/prone (`C` and `F` gone), there is no sprint key, and every speed is ×1.3.
> The table is kept as the record of what S1–S7 built.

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

---

## 11. Feel pass — her 2026-11-17 playtest change list (mode B)

**Status: built 2026-11-17 (T1–T8, gated; movement accepted).** This section is kept as the record of her decisions and the build sequence. The numbers she gave are hers, the numbers filled in to make the section buildable are marked *(my default — override freely)*.

Scope note: this is a **tuning pass on the motor built in §10.14 S1–S7**, not a new architecture. The five pieces and the
state machine stay (`MotorContext`, `IMotorState`, one state per verb, camera policy published by the state). Two things
are genuinely new — a `Slide` state, and a small input reader that owns press/hold timing — and one contract changes (the
mantle exit becomes a line rather than a point).

### 11.1 The delta, system by system

| System | Today (built) | Target (hers, 2026-11-17) | Where it lands |
|---|---|---|---|
| Keys | `E` climb, `F` dash, `C` crouch, `Ctrl` prone, `Shift` sprint | `Space` jump / hold-to-climb / wall-jump, `Shift` dash, `Ctrl` tap = crouch, `Ctrl` hold = prone, no sprint key | `MotorInput` + a press/hold reader (§11.2) |
| Sprint | a `Shift` tier | momentum after a dash, held until speed falls under a threshold | `LocomotionState` + a `groundDrag` number (§11.5) |
| Dash | any direction, `Space` adds lift, straight up with no input | **horizontal only, along the input**, no lift, no upward dash | `PlayerMotor.ComputeDashDirection`, `DashState` (§11.4) |
| Landing marker | world-space ring predicting the ballistic end | **deleted** | `DashLandingMarker` + its scene object + material (§11.4) |
| Stances | capsule and eye height snap | blended transitions ~0.18 s | `MotorContext` + `PlayerCameraRig` (§11.5) |
| Walk bob | none (pose carries `BobPhase`, unused) | subtle vertical head bob while walking, scaled by speed | `PlayerCameraRig` reading `Pose.BobPhase` (§11.5) |
| Climb entry | `E` held | `Space` held at an authored face | 4 call sites (§11.7) |
| Amber wall | band starts 2.12 m above the floor — grab illegal from the ground | grabbable from its own floor; the validator must catch this class | `MantleTooling` + the builder (§11.7) |
| Mantle exit | one fixed authored point per volume | authored **height and inset**, column from **her** position | `MantlePoint` + `MantleState` (§11.8) |
| Speeds | walk 3.2 / sprint 6.0 / crouch 1.8 / prone 0.9 / dash 20 / climb 4.2 | **+30 % on every speed**, hers | `MovementProfile.asset` (§11.3) |
| New mode | — | **crouch slide**, momentum with floor friction | new `SlideState` (§11.6) |
| Control sign in the sandbox | still reads "HOLD E at an authored wall" | rewritten with the new scheme | `MovementSandboxBuilder` |

### 11.2 The input scheme

| Key | Action |
|---|---|
| `WASD` / arrows | move; mouse look |
| `Space` | jump; **hold at an authored wall to climb**; **press while climbing = wall jump** |
| `Shift` | dash (horizontal, along the input) |
| `Ctrl` tap | crouch on / crouch off |
| `Ctrl` hold (≥ 0.22 s) | prone *(my default for the threshold)* |
| `Ctrl` / `Space` / `Shift` press **while prone** | leave prone, then that verb runs |
| `Q` (hold) | brain link at a console |
| Left mouse | attack |
| `Esc` | free the cursor |

**Two mechanisms the scheme needs, beyond rebinding.**

1. **A press/hold reader.** `MotorInput.Read()` is stateless — it cannot know whether `Ctrl` has been down for 0.22 s.
   Add `MotorInputReader` (a small class the motor owns, not a component) that accumulates hold time and emits
   one-frame edges: `CrouchToggled` (tap released under the threshold), `ProneEntered` (threshold crossed while held),
   `ProneHoldReleased`. The snapshot stays a struct of plain values, so **probes keep synthesising it directly** — that
   seam is what made the 2026‑11‑13 probes possible and must not be lost to a component.
2. **Leave-prone-before-any-verb.** One rule in one place, at the top of `LocomotionState.Tick`: if the tier is `Prone`
   and any of `Ctrl`/`Space`/`Shift` was pressed, return to `Walk` (or `Crouch` if standing headroom is blocked) *and*
   run the verb that was pressed in the same frame. That is her sentence — "cntrl or space or shift entering some other
   mode of movement gets up from prone" — read as: the mode you are entering is what gets you up.

**Rules that replace §10.13's input column** (R1–R9 style, same as §10.5):

- **IN1** — `Space` press, grounded, **no authored face in reach** → jump. Unchanged.
- **IN2** — `Space` press with an authored face in reach and facing it (dot ≤ −0.5) → climb starts **on the press**, not
  after a hold. A 0.22 s delay before a climb starts reads as lag; the hold in her sentence is how you keep climbing,
  not how you start it. Consequence: you cannot jump while facing a climbable wall — the level decides where climbing
  exists, so this is a level-design fact, not a loss.
- **IN3** — the climb **latches**: releasing `Space` does not drop her. A fresh `Space` press while climbing is a
  **wall jump** (her words). `Ctrl` press drops straight down. **Answered Q‑A, 2026-11-17:** "Climb latches: Space at the
  wall starts it, releasing keeps you on it, a fresh Space press wall-jumps, Ctrl drops straight down."
- **IN4** — wall hang keeps its 0.25 s idle rule; `Space` wall-jumps, `Ctrl` drops.
- **IN5** — `Shift` press → dash on the ground or in the air, per the existing charge rule; `Shift` press from prone →
  stand, then dash.
- **IN6** — `Ctrl` behaviour depends on speed and ground, which is the one place two of her sentences overlap:
  held while sliding-capable → **slide**; held while slow and grounded → **prone** after the threshold. **Answered Q‑B:**
  "Hold Ctrl: fast or on a downhill slope → slide; slow and flat → prone after 0.22 s; releasing mid-slide ends it into
  crouch/walk."

### 11.3 Numbers — the +30 % rule

Her rule, applied literally: **every translation speed × 1.3**. Jump height, cooldowns, thresholds and camera clamps are
**not** speeds and stay where they are — scaling jump height would silently change which ledges are reachable.

| Number | Was | Now | Note |
|---|---|---|---|
| `walkSpeed` | 3.2 | **4.16** | the "dragging" complaint |
| `sprintSpeed` | 6.0 | **7.80** | now momentum-only |
| `crouchSpeed` | 1.8 | **2.34** | |
| `proneSpeed` | 0.9 | **1.17** | |
| `dashSpeed` | 20 | **26.0** | hers: "and dash speed" |
| `climbSpeed` | 4.2 | **5.46** | her 4.2 was hers; the rule moves it too |
| `climbLateralSpeed` | 3.2 | **4.16** | |
| `mantleExitSpeed` | 1.7 | **2.21** | |
| `wallJumpOut` / `wallJumpUp` | 4.0 / 5.0 | **5.2 / 6.5** | the green wall may need its own check at this push |
| `groundAcceleration` | 24 | 24 | unchanged — acceleration is not a speed |
| `jumpHeight` | 1.4 | 1.4 | **deliberately not scaled** |

New numbers the pass introduces *(my defaults)*: `groundDrag` **3.5 m/s²** (how fast a post-dash sprint decays),
`sprintExitSpeed` **4.0 m/s** (drops to `Walk` under it), `proneHoldTime` **0.22 s**, `stanceBlendTime` **0.18 s**,
`bobAmplitude` **0.035 m at walk** with `bobFrequency` tied to stride, slide numbers in §11.6.

### 11.4 Dash — horizontal only, marker deleted

- **Direction:** `direction = DesiredDirection(input)` (camera-relative, flattened). Look pitch cannot steer it, there is
  no `Space` lift, and `dashLift` is deleted from the profile. With no movement input the fallback is the **camera's
  flattened forward** — her answer to Q‑C, "Toward the camera's forward, ignoring body yaw" — never up. In this rig that
  is the same vector as the body's forward (the camera rig writes `_yaw` into `body.rotation`), so the two readings agree
  today; the code takes it from the pivot so that a later aim-assist or a decoupled rig does not silently change the dash.
- **Gravity during the burst:** keep the current vertical velocity instead of zeroing it, so a dash off a ledge keeps
  falling and a grounded dash stays flat. The burst is still bounded by `dashDuration`; this only stops the dash from
  cancelling gravity, which is what makes the landing predictable without a marker.
- **Exit:** retained fraction of `dashSpeed` along the flattened direction → **`Sprint` tier on the ground** (§11.5),
  `Air` otherwise.
- **Marker:** delete `Scripts/Player/Traversal/DashLandingMarker.cs`, its scene root (`Dash Landing Marker` + `Ring`), the
  `Dash Marker — Cyan` material, the two `Wire`/`AssertWired` lines, and the `LateUpdate` prediction. Keep
  `PlayerMotor.PreviewDashDirection` — it costs one line, it is the direction a probe compares against, and the marker was
  its only consumer.
- Gate: at look pitch +45°, 0°, −45°, a dash with `W` moves along the flattened camera forward within 1° and **does not
  change y** while grounded; with no input it goes along body forward; `Shift` from prone stands and dashes.

### 11.5 Sprint as momentum, stances with a clock, camera transitions and bob

**Sprint.** No key, so no input can sustain it. Sprint is a **momentum tier**: entered on dash exit (and on a slide exit
above the threshold), it does **not** accelerate toward `sprintSpeed` — input only steers — and `groundDrag` bleeds the
speed off. When speed drops under `sprintExitSpeed` the tier returns to `Walk` and input takes over again. This is exactly
"after dashing, enter sprint until velocity is below some absolute threshold", and it gives the slide a friction model to
share. `HandleStance` in `LocomotionState` is replaced wholesale (it currently reads `SprintHeld`, which no longer exists).

**Crouch / prone.** `C` is gone. `Ctrl` tap toggles crouch (existing headroom refusal kept); `Ctrl` held past
`proneHoldTime` enters prone; leaving prone returns to `Walk`, or `Crouch` where standing is blocked, and then runs the
verb that got her up (IN3/IN6).

**Blended stance transitions.** Today `SetStanceCapsule` + `ApplyStancePresentation` write the new height in one frame,
which is the "sudden change" she felt. Two halves, deliberately different:

- **Capsule:** shrink **instantly** (safe — nothing new is occupied), grow **over `stanceBlendTime`** with a headroom
  re-check every frame; if the growing capsule would overlap, the blend cancels and she stays at the current height. This
  keeps the low-duct rule intact (it is what stops her standing up inside geometry).
- **Eye height:** `PlayerCameraRig` blends `pivot.localPosition.y` toward `policy.EyeHeight` with the same time constant.
  Doing it in the rig rather than per-state means every transition benefits at once — crouch, prone, air→ground and the
  climb→stand handover — and the pose value the body rig will read stays the target, not the animated value.

**Walk bob.** `BodyPose` already publishes `BobPhase` and `StrideLength` every tick and nothing reads them. The rig derives
a **vertical** bob (`sin(2π·phase) × bobAmplitude × speedFactor`) plus a small lateral component at half amplitude, scaled
by horizontal speed, **suppressed** in crouch, prone, air, climb, mantle, slide and while a stance blend is running. It is
camera-only — the capsule does not move — so it cannot break the headroom or mantle maths.

### 11.6 Crouch slide — a new state

Her mode, as specified: momentum forward, downhill accelerates, floor friction bleeds it, and jump / walk / dash /
releasing `Ctrl` ends it.

**Entry** (`Locomotion`, `Sprint` or `Air`→landed-sprint): `Ctrl` held **and** on the ground **and** (horizontal speed
≥ `slideMinSpeed` **or** ground slope ≥ `slideMinSlope` downhill). Crouch-height capsule (`slideHeight` 1.0 m), eye 1.15 m,
FOV unchanged.

**Physics** (needs one new helper: `MotorContext.ProbeGround(out Vector3 normal, out float slope)` — a short downward ray
from `feet + 0.1 m`; `CharacterController.isGrounded` gives no normal, and this is the first state that needs one):

- keep planar velocity, clamp to `slideSpeedCap`;
- `planar += ProjectOnPlane(gravity · dt, normal) × slideGravityScale` — downhill acceleration with no scripted angle check;
- friction: `speed -= (slideFlatFriction + slideVelocityFriction × speed) · dt`;
- steering: `A`/`D` nudge the direction, capped at `slideSteerDegrees` per second — a slide she can aim but not pivot.

**Exit**: `Space` → stand + jump (headroom-checked); any fresh `WASD` press → `Walk`; `Shift` → dash; `Ctrl` released →
`Crouch`/`Walk` by headroom and speed. Minimum duration 0.15 s so a tap does not flicker.
Numbers *(my defaults)*: `slideMinSpeed` 4.5 m/s · `slideMinSlope` 8° · `slideSpeedCap` 9 m/s · `slideGravityScale` 1.0 ·
`slideFlatFriction` 6 m/s² · `slideVelocityFriction` 0.25 /s · `slideSteerDegrees` 90 °/s · `slideHeight` 1.0 m.
Pose: `CrouchAmount` 1, `LeanDegrees` 12 into the slide; event `Slid` for the feedback layer.

Gate: speed trace at 10 Hz — enters at ≥ 4.5 m/s, decays under friction on flat ground, **gains** speed down the amber
ramp (slope ≥ 8°), and each of the four exits reproduces from the same start.

### 11.7 Climb entry, and why the amber wall was inconsistent

**Entry** (§11.2 IN2/IN3): four call sites change — `LocomotionState` (was `ClimbHeld`), `AirState` (was `ClimbHeld`),
`ClimbState`'s release check (was `!ClimbHeld`), `WallHangState`'s release check. All four move to the latch rules; none of
them starts raycasting. The authored gate (R1: no point, no climb) is untouched.

**The amber wall — diagnosed, not guessed.** The sandbox's amber face is `Climb Wall` at (−7, 2.5, 8), 5 m tall, with its
authored exit at y **5.32**. Its point was placed with `heightBandHigh` **3.2**, and `MantlePoint.Covers` requires
`exit.y − feet.y ∈ [−0.2, 3.2]` — so a grab is legal only from feet **y ≥ 2.12 m**. From the floor she is 5.32 below the
exit: *no grab exists*, and pressing the climb key does nothing, every time. The green hang wall's exit is at y 3.22 with a
band to 3.4, which covers the floor — that is why it always worked. Three checks also gate a grab (`distance ≤ reach 1.9`,
`dot(facing, normal) ≤ −0.5`, volume enabled); the band is the one that differs between the two walls.

**What changes, per her answer to Q‑E** ("No — keep the bands as they are; a high wall is grabbed from a jump or a higher
ledge, not from its floor"): **the bands are not rewritten and there is no floor-grab rule.** The band is the design: a
tall face is entered from the air, a short face from standing. Three consequences, in order of how easy they are to get
wrong:

1. **The key change is what makes it read correctly.** Grabbing the amber wall mid-air with `E` felt like a separate
   system doing something inconsistent; grabbing it mid-jump with the same key that jumps reads as one verb. The
   diagnosis above stands as the explanation of the old behaviour — it just is not a defect to fix.
2. **The dash no longer gives height**, so the old route to the amber band (dash up, then grab) is gone: jump reaches
   1.4 m and the band starts at 2.12 m. **The sandbox therefore gains one approach step next to the amber wall** — a
   2.6 m block at its base (my call, yours to move) — so the face keeps a *jumpable* approach and stops being dead
   content. Level design that wants a tall face climbable authors that (or a lower band); the sandbox should demonstrate
   the pattern the answer describes.
3. **The validator reports it as information, not an error.** One warning on a point whose band starts more than 0.3 m
   above its wall's base: *"grab starts N.N m above the wall base — reachable only from the air"*. It never blocks a
   play-build, and on the sandbox after the approach step it should read as expected for the amber wall and absent for the
   green one. The existing "climbable-looking wall with no point within 3 m" error is untouched.

### 11.8 Mantle — the exit becomes a line, not a point

She asked for a mantle that lands "above the wall but in the same relative position (horizontally at the wall)" as where
she was. The authored exit keeps everything that must be designed — the **height** of the ledge surface, the **inset** from
the lip, the side, the duration — and gives up one thing: the lateral coordinate.

- `MantlePoint` gains `exitLateralSpan` (defaults to the volume's own width, so no re-authoring is needed) and keeps
  `EntryNormal` as the lateral basis: `lateral = cross(up, EntryNormal)`.
- `MantleState.Enter` computes `_to` = authored exit **+ lateral × (herColumn − authoredColumn)**, clamped to
  `±(halfWidth − margin)`, then a single downward ray at `_to` (feet height + 1 m, `SolidMask`) must find a surface —
  if it does not, `_to` falls back to the authored exit rather than dropping her off the level.
- The camera script still turns her to face `_to`, so the "ends facing where you land" property survives.
- `climbColumn` is captured **when the mantle begins** — her answered Q‑D, "The top-out threshold — where you are on the
  wall at the moment the mantle starts". (At the grab, a climb that drifts sideways would still land back where she
  started, which is the complaint.)

**Partial supersede of D26 / §10.5:** the rule "the mantle ends exactly at the authored exit" becomes "ends at the authored
**height and inset**, at her own column". The reason is preserved (the level still decides where a mantle exists and how
tall the ledge is; nothing raycasts for a top surface, no look direction participates). Gate: mantle from the amber wall's
left edge, centre and right edge → each ends within **0.15 m of its own column** and standing on the platform.

### 11.9 Implementation sequence

Branch `motor-rewrite`, checkpoint tag **`mode-b-2026-11-17`** before the first change, one commit per step, one tuning
session reverted as a whole. Each step lands *and* raises the taste-debt rows it closes.

| Step | What lands | Files | Gate before moving on |
|---|---|---|---|
| **T1** | Input scheme (IN1–IN6 + the press/hold reader), sprint as momentum with `groundDrag`, dash horizontal-only, marker deleted, +30 % numbers | `MotorInput.cs` (+ reader), `PlayerMotor.cs`, `MotorStates/{Locomotion,Dash}State.cs`, `MovementProfile` asset values, `MovementSandboxBuilder.cs` (marker, control sign); `DESIGN.md` §3.2/§3.3 rewritten in place | Shift dashes flat at ±45° pitch; direction dot ≥ 0.9998 with each of `WASD`; no-input dash = body forward, dy = 0; tier reads `Sprint` after a dash and drops to `Walk` under 4.0 m/s with no input; the marker object and script are gone (`git ls-files`, scene grep) |
| **T2** | Stance clock (tap / hold / leave-prone), blended capsule + eye transitions, walk bob | `LocomotionState.cs`, `MotorContext.cs`, `PlayerCameraRig.cs`, `FeedbackProfile` (bob) | Per-frame trace of capsule height and `pivot.y` across walk→crouch→prone→walk: no single-frame step > 0.05 m; `Space` from prone → `Air` with +Y velocity and the headroom refusal still blocks a stand under the duct |
| **T3** | Climb on `Space` + latch + wall-jump re-press; the amber wall's approach step; validator **warning** (bands unchanged, per Q‑E) | the four call sites, `Editor/MantleTooling.cs` (warning only), builder | Standing at the green wall: `Space` → `Climb`, then a fresh `Space` → `WallJump` with +Y; from the new step beside the amber wall: jump, hold `Space` mid-air → `Climb`; standing on the floor at the amber wall: `Space` jumps and does **not** climb (the band is the design); an unpointed wall → jump only; validator: 0 errors, 1 warning on the amber point, none on the green |
| **T4** | Mantle lateral projection + the surface check | `Traversal/MantlePoint.cs`, `MotorStates/MantleState.cs` | Three columns on the amber wall → each within 0.15 m of its own column, standing, no state resting between the cubes |
| **T5** | `Slide` state, `ProbeGround`, pose/event | new `MotorStates/SlideState.cs`, `MotorTypes.cs` (`Slide` id), `MotorContext.cs`, `MovementProfile.cs`, `MotorFeedback.cs` | 10 Hz speed trace: entry ≥ 4.5, flat decay, downhill gain, all four exits |
| **T6** | Full re-probe of the §10.10 gate table against the changed numbers, `DESIGN.md` §3.2–§3.4, then her playtest | docs + probes | Every §10.10 gate still passes at the new speeds, **then S8-style playtest** — feel is hers |

### 11.10 What this makes stale (fix in the same pass, not later)

- **§10.13's input column is superseded by §11.2** (`E`/`F`/`C`/`Ctrl`/`Shift`) — patched in place with a pointer.
- **`DESIGN.md` §3.2 (input table) and §3.3 (dash row, stance row) are read as truth** and would now lie: rewritten in
  place during T1, no revision line, no changelog, per that file's own contract.
- **The sandbox's control sign** (`HOLD E at an authored wall`, `SPACE wall-jumps`) is wrong the moment T1 lands.
- **The scene is generator-owned**: the fixes land in `MovementSandboxBuilder` and the scene is regenerated from its menu,
  then the mantle validator re-run — never hand-edited YAML while the editor holds the project.
- **`wallJumpOut/Up` +30 %** widens the push-off; the green hang wall was tuned at 4.0/5.0, so T3 re-checks that she does
  not overshoot its landing.
- **Taste debt** gains the bob, blend, hold-threshold and slide numbers (mine until she plays T5/T6); the six rows her
  playtest answered leave the list when T1–T4 land.
- **`MotorStateId.Slide`** joins the enum the body rig will read — planned only, nothing renders it.

### 11.11 Her answers (asked 2026-11-17, all five resolved in one form)

| # | The clause that could not be built two ways | Her answer (verbatim) | Binds |
|---|---|---|---|
| **Q‑A** | `Space`'s three jobs (jump, hold-to-climb, wall-jump) | "Climb latches: Space at the wall starts it, releasing keeps you on it, a fresh Space press wall-jumps, Ctrl drops straight down" | §11.2 IN2/IN3, T3 |
| **Q‑B** | `Ctrl` hold is both prone and slide | "Hold Ctrl: fast or on a downhill slope → slide; slow and flat → prone after 0.22 s; releasing mid-slide ends it into crouch/walk" | §11.2 IN6, §11.5, §11.6, T2/T5 |
| **Q‑C** | Where a no-input dash goes | "Toward the camera's forward, ignoring body yaw" | §11.4, T1 |
| **Q‑D** | Which moment fixes the mantle column | "The top-out threshold — where you are on the wall at the moment the mantle starts" | §11.8, T4 |
| **Q‑E** | Whether authored bands must reach the wall's own floor | "No — keep the bands as they are; a high wall is grabbed from a jump or a higher ledge, not from its floor" | §11.7, T3 |

Nothing in §11 is waiting on her any more. **T1 can start on her go.**

---

*End of §11. Nothing in this section is built. `docs/tasks/2026-11-17_feel-plan.md` holds the probe commands each gate will
run, written when T1 starts.*

---

## 12. Her fourth playtest — the readout's blind spot, coyote time, and input that arrives early (mode B, 2026-11-17)

**Status: built 2026-11-17 in `6320b97` (T7 + T8 probed; T9 is her fifth playtest).** Her fourth pass produced two items: the readout shows `0.0 m/s` during a dash, and
movement transitions should tolerate input that lands a frame or two on the wrong side of the ground flag — jump after
leaving a ledge (coyote time), slide at the moment of landing while `Ctrl` is held in the air. The mechanism is settled
below (mine). **All four answers arrived in one form the same session (§12.6) and are folded in below: coyote 0.10 s, landing-slide
window 0.10 s, a readout line for the last assisted jump, and the buffered jump in this pass at ≤ 0.10 s.**

### 12.1 Why `Dash` reads `0.0 m/s` — the readout is honest, the dash is the outlier

| What | Where |
|---|---|
| The number on screen is `motor.HorizontalSpeed` | `MotorDebugHud.cs:39` |
| `HorizontalSpeed` is the length of `PlanarVelocity` | `MotorContext.cs:56-59` |
| `DashState.Enter` **zeroes** `PlanarVelocity` | `DashState.cs:31` |
| The burst moves the controller from a **private** vector, never through `PlanarVelocity` | `DashState.cs:67-69` |
| `Tick` publishes `Pose.Speed = 0` | `DashState.cs:78` |
| On exit it writes the retained speed and hands over to `Sprint` | `DashState.cs:83-94` |

Every other state keeps its speed in the shared field. `Dash` alone keeps its own copy, so the readout shows `0.0` for
the whole burst and a number only once the state has handed over to sprint. That is exactly what she saw, and it is a
**code fact, not a play-mode measurement** — the diagnosis is read from the six lines above, play mode was stopped when
this section was written (`isPlaying=False`, scene clean).

It is not cosmetic. `HorizontalSpeed` is the quantity `SlideState.EntryAllowed` compares against `slideMinSpeed`
(`SlideState.cs:24`) and the one `LeaveTo` uses to decide a slide keeps its momentum into a sprint (`SlideState.cs:130`);
`Pose.Speed` is what the camera bob and the future body rig read. A consumer sampling during a dash gets a lie — and a
slide that failed to start out of a dash would have been invisible on the very readout she is using.

**Fix — the dash writes the shared field, and nothing about the burst changes.**

- `Enter`: `context.PlanarVelocity = _direction * context.Profile.dashSpeed` instead of `Vector3.zero`.
- `Tick`: move from `PlanarVelocity` (`Move((PlanarVelocity + Vector3.up * VerticalVelocity) * dt)`), gravity unchanged,
  and publish `Pose.Speed = context.HorizontalSpeed`.
- `Exit`: unchanged — the retained speed is already written there.

Consequences checked before proposing it: the walk bob is gated on `pose.State == Locomotion`
(`PlayerCameraRig.cs:158-160`), so a 26 m/s dash does not start bobbing the camera; nothing brakes the burst, because air
control lives in `AirState` and `AirState` is not ticking; `CanDash`, `dashCooldown` and `airDashCharges` are untouched.

Gate (T7): sampled **inside** `dashDuration`, `HorizontalSpeed ≥ 20` and the readout line reads `26.0`; at the handover
it reads `8.3` (`26 × 0.32`); and a `Ctrl` press at the end of a dash starts a slide, which is the case the old readout
made untestable. Measured twice — once through `PlayerMotor.StartDash` and once through a synthetic `Shift` edge — and
reported as which of the two, because only the second one proves the input path.

### 12.2 Coyote time — one timer, one owner, three call sites

The grace is a number and a clock, not a new state.

**`MovementProfile` gains `coyoteTime` = 0.10 s** (hers, Q‑F — the tight end on purpose: floor flicker is forgiven, a
deliberate step off a ledge can still miss, which she chose over a floaty late jump). **`MotorContext` gains two fields**, both public
like `DashCooldownLeft`: `CoyoteLeft` (seconds of grace remaining) and `SlideIntentLeft` (seconds a slide request
survives, §12.3).

**`PlayerMotor.Update` owns both clocks**, beside the `Ctrl` hold clock and the dash cooldown it already decrements —
one owner, so no two states can disagree about how much grace is left:

```
_context.Grounded = _context.Controller.isGrounded;
if (_context.Grounded) _context.CoyoteLeft = _context.Profile.coyoteTime;
else _context.CoyoteLeft = Mathf.Max(0f, _context.CoyoteLeft - dt);
if (_context.SlideIntentLeft > 0f) _context.SlideIntentLeft = Mathf.Max(0f, _context.SlideIntentLeft - dt);
```

It cannot live inside a state: two states read it (`Locomotion` and `Air`), and a per-state timer would be reset on the
very handover frame the jump arrives in — the one frame it exists to cover.

**Two verbs on `MotorContext`**, so the jump sites cannot drift apart:

```
public bool CanCoyoteJump { get { return Grounded || CoyoteLeft > 0f; } }
public void Jump(float height)
{
    VerticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(Profile.gravity) * height);
    CoyoteLeft = 0f;          // one ground jump per leave-ground: the grace can never become a double jump
}
```

**Where the jump is read — three sites, and the third is the one that matters:**

1. `LocomotionState.Tick` — `wantsJump = input.JumpPressed && context.CanCoyoteJump && tier is Walk or Sprint`. This is
   the old line with `Grounded` replaced by the grace test; the jump height formula moves into `context.Jump(...)`.
2. `AirState.Tick` — after the climb-grab check and the dash check: `input.JumpPressed && context.CoyoteLeft > 0f &&
   context.VerticalVelocity <= 0.01f` → `context.Jump(jumpHeight)` and keep the pose/air bookkeeping. Without this site,
   coyote time would only work inside the frame or two before the state machine moves her to `Air`.
3. The climb/mantle grab checks stay **before** the jump in both states: at an authored wall `Space` is a grab, not a
   jump (IN2 unchanged).

**Why `AirState` is the essential site, not a belt-and-braces extra:** `LocomotionState` leaves for `Air` when
`!Grounded && TimeInState > 0.05f` (`LocomotionState.cs:96`), and `TimeInState` is the **age of the Locomotion state**,
not the time since her feet left the ground. Walking for a second and then stepping off a ledge therefore leaves
`Locomotion` on the *first* frame without ground — the 0.05 s is not a grace period at all. So today: ledge → `Air` →
`Space` does nothing. That is the reported bug, exactly.

**Zeroing rules** (each one is a design call, so each is written down):

| Trigger | Effect |
|---|---|
| a frame on the ground | refills to `coyoteTime` — walking over bumps keeps it full, which is the point |
| a jump (`context.Jump`) | zero — one jump per leave-ground |
| entering `Dash`, `Climb`, `Mantle`, `WallHang`, `WallJump` | zero, in one hook in `PlayerMotor.ChangeState` (`if (next != Locomotion && next != Air) CoyoteLeft = 0f`) — a dash off a ledge must not stack a ground jump on top of the burst |
| the air-dash charge | **not** refreshed by the grace — `AirDashesLeft` still keys off the real `Grounded`, so a ledge run does not hand her a free dash |

### 12.3 The other direction — input that arrives slightly early (slide on landing)

Coyote time tolerates input *after* the ground is gone. Her `Ctrl`-in-the-air case is the mirror image: the input arrives
*before* the state that can honour it. `AirState` does not read `Ctrl` at all, and `LocomotionState` starts a slide only
on the `CtrlPressed` **edge** (`LocomotionState.cs:58`) — the edge that happened in mid-air. So holding `Ctrl` all the
way through a landing can never start a slide today.

Same seam, one latch:

- `AirState.Tick`: while airborne, if `input.CtrlHeld` and `context.HorizontalSpeed >= profile.slideMinSpeed`, set
  `context.SlideIntentLeft = profile.slideLandBuffer` **= 0.10 s** (hers, Q‑G — deliberately only the handover gap, not an
  early-commit window); if `!input.CtrlHeld`, clear it (her word was *holding*, so letting go cancels the request).
- `LocomotionState.Tick`, slide entry becomes
  `if ((input.CtrlPressed || context.SlideIntentLeft > 0f) && !ctrlConsumed && SlideState.EntryAllowed(context))`.
  Entering `Slide` clears the latch.
- Nothing else moves: `EntryAllowed` still demands real ground and real speed, so the latch decides *when a request is
  still valid*, never whether the slide is legal.

Result: holding `Ctrl` off a ledge at 6 m/s slides on touchdown at the speed she landed with (air keeps the momentum —
`AirState` does not brake), a `Ctrl` press up to `slideLandBuffer` before touchdown also slides, and releasing `Ctrl`
before touchdown does not. This is also what turns the dash-end case in §12.1 into something she can see.

**What this does not change (her 2026-11-17 correction stands):** a slide still exits only on `!CtrlHeld` or
`speed <= slideStopSpeed`. Coyote time adds **no jump out of a slide** — sliding off a ledge stays a slide until it slows
or she releases `Ctrl`. If a jump-exit ever comes back, it is one condition in `SlideState.Tick`; it is not in this pass
because she asked for those two exits specifically.

**Third member of the family — the buffered jump is in this pass** (her Q‑I answer: "in this pass but tighter at 0.1s or
less"). Same latch, its own field and its own ceiling:

- `MovementProfile` gains `jumpBufferTime` **= 0.10 s** — her ceiling, adjustable only downwards.
- `AirState.Tick`, after the grab and dash checks (a press that grabbed a wall or dashed is not a jump request): a
  `JumpPressed` with no grab and no dash sets `context.JumpIntentLeft = profile.jumpBufferTime`.
- `AirState`'s landing branch: when `Grounded && VerticalVelocity <= 0`, raise `Landed` as it does today, then — if
  `JumpIntentLeft > 0` **and** the tier is `Walk` or `Sprint` (a crouched landing does not auto-jump, same rule as the
  ground jump) — call `context.Jump(jumpHeight, MotorAssistKind.Buffered)`, clear the latch, and **stay in `Air`**. The
  next tick's `MoveWithGravity` sees a positive `VerticalVelocity`, so the `Grounded && VerticalVelocity <= 0` reset cannot
  eat the launch.
- Cleared on consumption, on expiry, and on entering `Slide`/`Climb`/`Mantle`/`WallHang`/`WallJump` with the coyote timer.

**The readout line she asked for (Q‑H).** Not "grace remaining" — *which jump was assisted, and how long ago*:
`MotorContext` gains `LastAssist` (`MotorAssistKind.None | Coyote | Buffered`), `LastAssistAt`, `CoyoteJumps`,
`BufferedJumps`; `context.Jump(height, assist)` stamps them. `MotorDebugHud` gains one line:

```
assist   coyote 1.4 s ago (3)          // or: buffered 0.3 s ago (1) · or: none
```

Counters live in the context, not in the label, so a probe asserts `CoyoteJumps == 1` and reads the label second.

### 12.4 Sequence

Branch `motor-rewrite`. No new checkpoint tag: `mode-b/2026-11-17` is already the revert point for this pass, and these
three steps land as commits on top of it, one per step.

| Step | What lands | Files | Gate before moving on |
|---|---|---|---|
| **T7** | the dash writes `PlanarVelocity` and `Pose.Speed`; the readout stops lying; `DESIGN.md` §3.3's slide row corrected (see §12.5) | `MotorStates/DashState.cs`, `docs/DESIGN.md` | mid-dash `HorizontalSpeed ≥ 20` and the readout reads `26.0`; `8.3` at the handover; `Ctrl` at the end of a dash enters `Slide`. Through the intent call **and** a synthetic `Shift` edge |
| **T8** | `coyoteTime` 0.10, `CoyoteLeft`, `SlideIntentLeft` 0.10, `JumpIntentLeft` 0.10 (buffered jump), `MotorContext.Jump` + the assist counters, the four call sites, the zeroing hook, the readout's `assist` line | `MovementProfile.cs` + `MovementProfile.asset`, `MotorTypes.cs` (`MotorAssistKind`), `MotorContext.cs`, `PlayerMotor.cs`, `MotorStates/{Locomotion,Air,Slide}State.cs`, `MotorDebugHud.cs` | seven probes, each with its number written down: jump 0.06 s after leaving a ledge → `Air` with +Y velocity and `CoyoteJumps == 1`; at 0.20 s → nothing (`CoyoteJumps` stays 0); two presses inside the window → exactly one launch; `Space` pressed 0.06 s before touchdown → a launch on the landing frame, `BufferedJumps == 1`; pressed 0.20 s before → lands normally; `Ctrl` held off a ledge at ≥ `slideMinSpeed` → `Slide` on touchdown at ≥ `slideMinSpeed`; `Ctrl` released 0.10 s+ before touchdown → `Locomotion` |
| **T9** | re-probe the §10.10 table against the changed behaviour, then her playtest | docs + probes | every §10.10 gate still passes at the new grace numbers, and the readout answers the two questions it could not before (dash speed, and a slide that starts from the air); then feel is hers |

### 12.5 What this makes stale (fix in the same pass, not later)

- **`DESIGN.md` §3.3, slide row** — read as truth in a file with no revision history, and it currently says a slide is
  left by "jump, walk, dash or letting go". Her 2026-11-17 correction reduced that to two exits. Corrected during T7, in
  place, no changelog (that file's own contract).
- **`DESIGN.md` §3.3, jump row** ("Jump, double jump … refreshing in air") — that row is a candidate verb list, not a
  build claim, and coyote time does **not** make it true: the grace is one jump per leave-ground. Left as it is, with
  this line as the pointer so a later pass does not read the new code as a double jump.
- **The readout's own meaning.** After T7 the number is the state's real speed in every state; before it, `Dash` was the
  exception. Anything that recorded a dash speed in an earlier pass (the 26 m/s figures in §11.4's gates) was measured by
  displacement, not by the readout, and stays valid — but say which, because the two will now agree and that is new.
- **Taste debt** gains `coyoteTime` 0.10, `slideLandBuffer` 0.10 and `jumpBufferTime` 0.10 as rows until her playtest reads
  them — the numbers are hers, but whether the *feel* is right is the playtest's call, and all three are one asset edit.

### 12.6 Her answers (asked 2026-11-17 18:4x, all four resolved in one form)

| # | Question | Her answer (verbatim) | Binds |
|---|---|---|---|
| **Q‑F** | How long is the jump grace after leaving the ground? | "0.10 s — tighter; only floor flicker is forgiven, a deliberate step off a ledge can miss" | `coyoteTime` 0.10, §12.2, T8 |
| **Q‑G** | How long does a `Ctrl` press in the air survive before touchdown? | "0.10 s — only the Air→Locomotion handover gap is bridged" | `slideLandBuffer` 0.10, §12.3, T8 |
| **Q‑H** | Should the readout gain a line for the grace? | "some data like 'last time since a coyote time was triggered' - then i'll know in which jumps it was affecting" | the `assist` line and the four assist fields, §12.3, T8 |
| **Q‑I** | Buffered jump — now or queued? | "in this pass but tigher at 0.1s or less" | `jumpBufferTime` 0.10, §12.3, T8 |

Nothing in §12 is waiting on her any more. **T7 and T8 are built and probed** (`docs/tasks/2026-11-17_transition-grace.md`); T9 is her fifth playtest.

---

## 13. Tower level build — the first slice, and the piece vocabulary it produces

> **Current plan for tower tooling:** [Tower authoring architecture](TOWER_AUTHORING_ARCHITECTURE.md).
> The corridor/room look study is accepted as a reference; do not polish it. The authoring architecture
> replaces the prototype-to-art workflow below (the look pocket, vocabulary, blockout and art-pass steps,
> along with their gates and estimates). The lower-entry slice, pursuer work and Markdown-first
> level-design deliverable remain in scope; this is not a new commitment on build dates.
>
> **Status 2026-11-23:** the shared section builder, cable authoring/baking, unified red alert and the
> second-section/`EntryBlockout` draft are built and committed (`545a848`, `8f46d93`). No playable encounter or
> cross-band connector exists yet; see `TOWER_AUTHORING_ARCHITECTURE.md` §5 and
> `docs/features/tower-authoring.md`.

### Earlier plan (context, not implementation instructions)

Her requirement, and what each sentence changed:

> "let's plan for the tower level design building" · "i see the kit. it sucks. it's just the most basic boring grey
> pieces. needs better" · "first, ok then we could start with making the first slice of the tower, have the pieces we
> want on it, figure it out aesthetically and go from there"

| Her sentence | What it changes |
|---|---|
| *the kit sucks — basic, boring, grey* | the four starter prefabs are **fixtures, never art**. A look pass is a phase with its own gate, not a polish step at the end. |
| *start with the first slice, have the pieces we want on it* | the order inverts. The slice is built first and **the kit is extracted from it**; the old order (perfect the kit, then build) is withdrawn. |
| *figure it out aesthetically and go from there* | the look is decided against **rendered pixels on one pocket**, at play distance, before the vocabulary is frozen. |

### 13.1 The inversion, and why

A piece is judged in a view: at 1.6 m eye height, in the level's fog, from below, with a rail in front of it and a
landmark behind it. A vocabulary designed before anything is placed is a guess about that view — which is exactly
what four 4 m boxes are. So the build order is **look pocket → vocabulary → blockout → art pass → pursuer → the
graded document**, and T2 is the moment the four starter prefabs stop being the kit.

What this costs, stated: the first pocket is authored twice (once to find the look, once with the final pieces). That
is cheaper than committing a piece set nobody has seen.

### 13.2 "Grey" is three problems with three budgets

Run the diagnosis in this order, because the third one is what most "boring" turns out to be and it is days cheaper
than the second:

| # | Cause | How to tell it is the cause | What fixes it | Cost |
|---|---|---|---|---|
| 1 | **No materials** — default grey shader, no trim, no emissive, no palette | one pocket with a real material set and the zone's lighting already reads as a place | material set + trim + emissive + URP volume | hours |
| 2 | **Scale has no witness** — nothing at human size, so 4 m reads as nothing | after pass 1 the pocket still feels like a box with a texture on it; there is no object a player can size herself against | rails, fixtures, signage, cable runs, vents at 0.4–1.2 m | hours |
| 3 | **Shape is box-level** — a box is a box at any distance and in any material | after passes 1–2 the silhouette still reads as boxes; every edge is a 90° corner with no break | chamfers, recesses, panel breaks, greebles, off-axis details | days |

The look pocket in T1 exists to separate these three on pixels instead of on argument.

### 13.3 Phase T1 — the look pocket

Her direction arrived as two descriptions rather than a style pick, and they are now the brief for the look
(`DESIGN.md` §11, rules 1–2):

> "energy poles transporting energy, exageratedly tangled and with the hanging attachments that looking at it
> in the landscape every day nobody is really understanding where the cables go, what do those the boxes do?
> they're just out of the way, so i don't have to bother knowing. looking at it longer is not helping my
> understanding. just know they serve some purpose"

> "the diegetic base of the player's interface extends to the whole structure. it's a stealth game, and when
> the enemies are looking for you, or are certain of your location and in pursuit, the walls react. not
> actively, but they display the information that the structure have. lights that run at the bottom edge of
> walls glow brighter red in the whole structure, then 3 streaks of light and pulsing lights increase the
> tension for the player, knowing that they're being hunted."

So T1 is **not** three styles. It is **one pocket carrying both rules**, built three times over three surface
treatments, because the surface is the only dimension still genuinely open:

| Variant | Surface | Why it is worth seeing |
|---|---|---|
| **A — structural mass** | dark, desaturated concrete and steel; few panels; cabling and hanging boxes carry the detail | the alert red is the only saturated colour in the frame — the cleanest test of rule 2 |
| **B — maintained machine** | panel-grid plating, painted trim, hazard striping, cyan work light | detail competes with the alert — does rule 2 survive a busier surface |
| **C — bone casing** | pale plating, rust bleed, vents, cables recessed into grooves | the alert bounces off pale surfaces — does it read as light rather than paint |

Every variant carries, because these are rules and not options: poles with tangles, hanging attachments out of
the walking line, and an emissive strip along the base of every wall.

**Captures, per variant, three:** first person at 1.6 m in the calm state, the same frame in the hunted state
(base strip at full red, three streaks lit, pulse at peak), and one wide shot across the pocket. Nine images.
The judgement she makes is which surface carries the two rules best — not which is prettiest.

**Not in T1:** the alert system's behaviour (driver, response curve, pulse rate). T1 shows the states that
system will have to hit; the system itself lands at T4.

**Harness:** its own scene, `00_TowerLookTest.unity`, generated by `Assets/Editor/TowerLookProbe.cs`. The
workbench is her authoring scene and is not regenerated, dirtied or captured by a look pass.

Cost: ~3 h.

**Resolved, second pass (2026-11-22 23:50–00:30).** She answered the three rows and added four corrections, which
supersede the three-surface comparison: **A, darker still** (D53); **no poles — cables hang from walls and ceilings
and span between adjacent walls** (D53); **corridors, narrow and non-straight, some of it maze-like** (D53);
**denser floor plating** (D53); **the alert must be seen as a transition — low working light, then all red lights
blinking** (D54); **every prop does a job**, and the geometry carries hiding crevices and corners with unknown
danger inside them (D55). Density is settled at what the corridor carries — it does not go up.

The harness now builds **one** wing instead of three islands: a 2.4 m corridor with a full-height hiding crevice, a
lowered-ceiling stretch, a T junction into a second corridor with a ladder to a ceiling hatch, and a chamber with a
terrace edge, bench and drain. It renders five stills (low light / rising / alert / turn / chamber / crevice) and a
**6-second transition clip** at 12 fps, encoded to `Assets/Screenshots/look/tower_alert_transition.mp4`. Captures are
evidence of direction; the pieces still get modelled in T2.

### 13.4 Phase T2 — extract the vocabulary from the chosen look

The piece set is whatever the chosen pocket needs to be rebuilt plus one connection to a neighbour. Names are
provisional; the list is the outcome of T1:

| Piece | What it must carry |
|---|---|
| Deck band | the walkable terrace floor at band height, 4 m module, snap both axes |
| Wall panel | the inner-wall face; where a mantle point and a climb band get authored |
| Corner / edge rail | kills the fall, and is the human-scale witness in 13.2 #2 |
| Stair or ramp | the walkable transition between band heights |
| Link | the gap bridge between pockets |
| Portal | the door frame the link's actuator drives |
| Ledge underside | a legal pursuer surface — see the rule below |
| Wall opening / room | the secondary path into the wall |
| Landmark fragment | the one piece class allowed to be non-modular |

**Rules the vocabulary must carry, before any of it is modelled:**

- **Every surface the pursuer may walk is authored.** §5.1 makes walls and ceilings legal ground: each traversable
  piece gets the authored surface component, never a runtime raycast. This is a collider and data change, not a look
  change — which is why piece authoring and pursuer placement are one phase and not two.
- **One material family, 4–6 instance tints.** The look comes from lighting and emissive, not from twenty textures.
  A piece that needs its own texture is a landmark.
- **Grid discipline.** Pieces snap to 0.5 m, bands to their own elevation, walls to a 4 m module. Anything that
  cannot snap is a landmark, and lands in a separate folder so the kit stays tileable.
- **First-person legal.** Nothing thinner than 0.15 m that the camera can be inside, no face a mantle can clip into,
  and every piece's collider matches its silhouette closely enough that the walk does not read as floating.

**Gate:** the T1 pocket rebuilt with the extracted pieces reads at least as good as the T1 capture *and* tiles to a
second pocket without hand-fitting. Cost: ~5 h.

### 13.5 Phase T3 — the first slice's blockout

Route shape from D31–D34: the lower-tower entry / first-terrace district, rising through dense terrace pockets toward
a landmark visible ahead, with one melee pursuer in its initial encounter.

The blockout is what answers the two open questions — **slice footprint and pocket connections**, and **landmark
identity and placement** — by being built and walked rather than argued. Her calls still, asked when the blockout
reaches each one, not before.

Every pocket gets a sentence before it gets geometry: *a sight line · a climb · a slide · a mantle chain · a stealth
crossing · the encounter*. A pocket with no verb in it is cut or merged, not decorated.

**Gate:** walkable end-to-end at the motor's real numbers (mantle bands, climb heights, dash distance 4.7 m) with no
route that needs a verb the zone has not taught. Cost: ~8 h.

### 13.6 Phase T4 — the slice's art pass

The T1 look applied to the whole blockout: materials, URP volume (fog, AO, bloom, tonemap, skybox), lighting per
pocket, occlusion-culling bake. **Gate:** a first-person walkthrough capture, and her verdict on one question —
does this read as the game, or as a better blockout. Cost: ~5 h.

### 13.7 Phase T5 — the pursuer, modified, with clip assets

Her requirement this session: the melee pursuer **needs modification**, and the animation **clip assets must be seen
for it** — procedural motion alone no longer satisfies it.

- **The modification's content: TBD, hers.** The body currently reads as approved ("it looks cute ! i think they're
  adorable"), so this is a level-geometry and legibility critique rather than a look critique: proportions, plating,
  and how the silhouette reads from below, above and across a terrace are the open dimensions.
- **Discrete actions become `.anim` clips on a rigged body:** blade swing, rear-up and wind-up, stagger, collapse on
  death, shutdown drop. The **gait stays procedural** — a radial five-leg IK gait that must hold on floors, walls and
  ceilings is not a clip set, and authoring one would break §5.1's one rule (the legs drive the body).
- **This is the project's first rigged asset**, so it carries rig + import + Animator + the brain's calls into clip
  playback. It is also where the animation assignment's eight actions first become real — five of the eight live here.
- **Then placement:** the encounter in the slice, with the console shutdown wired (`PursuerBody.Shutdown()` exists and
  is unused).

**Gate:** the five clips exist as `.anim` assets on a rigged prefab, play from the brain in the real encounter, and
her look at it in first person. Cost: **~12–20 h** — the single biggest item in this section, and the one most
likely to be cut.

### 13.8 Phase T6 — the graded level-design document

`docs/LEVEL_DESIGN.md`, Markdown-first (D36): the design argument, the route, the pocket inventory with each pocket's
verb, the pursuer's role and the encounter's read, plus blueprint imagery captured from the built slice. Written
**after** T4, because a level-design document that describes a level which does not exist is a proposal, not the
deliverable. Cost: ~3 h.

### 13.9 Gate table

| Step | Artifact a command or a capture produces | Her judgement |
|---|---|---|
| T1 | nine captures — three variants × calm / hunted / wide | which surface carries the two rules best |
| T2 | the same pocket rebuilt from extracted pieces; a second pocket tiled from them | does it read at play distance |
| T3 | a walked route end to end at real motor numbers | is the route the level she wants |
| T4 | a walkthrough capture of the whole slice | *this reads as the game* |
| T5 | five `.anim` assets + the encounter running | does the modified body read, do the clips read |
| T6 | `docs/LEVEL_DESIGN.md` with blueprints | is this the assignment's document |

### 13.10 What this does not include

The other districts, the three bosses, the ranged body, the stealth/perception model, the diegetic UI and the
full-height tower. The untracked `00_TowerInteriorExperiment` showcase stays a non-playable reference and is not
edited by any phase here.

### 13.11 Budget against the deadline

T1 3 h · T2 5 h · T3 8 h · T4 5 h · T5 12–20 h · T6 3 h → **36–44 h**, against 10 weekdays to 2026-12-04. That does
not fit *alongside* the rest of the brief; it fits *instead of* it, which is a scope decision and hers (§13.12).

### 13.12 Decisions needed (hers)

| # | Decision | Blocks | Recommendation |
|---|---|---|---|
| 1 | Which **surface** the two identity rules are built on (structural mass / maintained machine / bone casing / a mix) | T1's gate, therefore everything | judge it on the nine captures, dimension by dimension |
| 2 | Slice footprint: how many pockets, and whether the first slice is one band or rises through two or three | T3 | decide at the blockout, not on paper |
| 3 | Landmark identity and placement — what is visible ahead | T3's route | decide once the pocket reads; it is the slice's orientation anchor |
| 4 | What the pursuer modification changes | T5 | see it in the slice's geometry first |
| 5 | Replace the four starter prefabs, or extend them | T2 | replace; they are fixtures and would keep the grey in the project |
| 6 | Does T5 (rig + clips) stay in the slice budget, or move after the graded document | what the 12 days buy | decide at T4, with the real hours spent |
