# Action/Adventure — build plan

Revision 1 · 2026-11-06 · first plan, written before any gameplay code.
Status: **P0 (scaffold) landed; schedule not yet calendar-bound — the deadline is not in the brief.**

## 0. Facts this plan is built on (verified 2026-11-06)

| Fact | How it was proved |
|---|---|
| Unity **6000.6.3f1** is the only editor installed | `ls /home/chloe/Unity/Hub/Editor` → `6000.6.3f1` |
| Build targets possible today: **Linux x86_64, Windows x86_64, Android** | `ls <editor>/Editor/Data/PlaybackEngines/` → `LinuxStandaloneSupport`, `WindowsStandaloneSupport`, `AndroidPlayer` |
| Templates on disk: URP blank 17.2.1, 2D cross-platform | `ls <editor>/Editor/Data/Resources/PackageManager/ProjectTemplates/` |
| Project created from the **URP blank** template, headless, and imported | `Logs/import-1.log` → `Exiting batchmode successfully now!`, 0 `error CS` |
| Packages resolved: URP 17.6.0, Input System 1.19.0, Cinemachine 3.1.7, Timeline 6.6.0, ProBuilder 6.1.2, AI Navigation 2.0.12, uGUI 2.6.0, Test Framework 1.8.0, MCP for Unity v10.0.0, built-in modules (ui, physics, animation, audio, particles, video, ai…) | `Packages/packages-lock.json` after import |
| Same course as `hero-shooter` (UNICAP *Level Design e Programação 3D*), **different game and different repository** | Chloe, 2026-11-06: "similar to hero-shooter in the way we will work on it, but it's a different project" |
| Free disk on `/home` | `df -h /home` → 46 G free |

Working assumption to confirm (§8): individual project, graded by presentation + oral code walkthrough as in
`hero-shooter`. If that holds, **half the grade is talking about the code**, which makes architecture shape a
requirement, not a style preference.

## 1. One-sentence goal

A first-person action/adventure where a linear story carries the player through a vertical low-poly world —
teaching six traversal verbs in a playable tutorial, gated by puzzles, fought through ranged and melee FSM
enemies, culminating in three different boss arenas and an epic finale — with every readout in the world
(diegetic/spatial only) and everything animated.

## 2. Project identity

| | |
|---|---|
| Path | `/home/chloe/projects/action-adventure` |
| Engine | Unity 6000.6.3f1, **URP** (PC renderer asset in `Assets/Settings/`) |
| Language / assembly | C#, single `Assembly-CSharp` (no asmdefs — fastest iteration, same as the previous project) |
| Git | local repo, `origin` created on first push (`github.com/dollythecamus`) |
| Docs | `docs/ASSIGNMENT.md` (brief + checklist), `docs/PLAN.md` (this), `docs/WORKING_RULES.md` (two working modes — in trial), `docs/PROJECT_LEDGER.md`, `docs/DECISIONS.md` (taste decisions, mode B), `docs/CODE_DEFENSE.md` (as systems land), `docs/LOOP.md` (core loop, row 10) |
| Editor automation | **MCP for Unity v10** as a UPM git dependency; she starts the bridge, the agent drives the editor. Fallback recipe: `unity-maestro` skill, `references/mcp-for-unity-bridge.md` |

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
      VFX/        VfxOneShot, VfxPool
    Art/          Materials/, Shaders/, Characters/, Animations/, VFX/
    Prefabs/
  Settings/       URP assets + volume profile (fog, AO, bloom, tonemap, skybox)
docs/
```

Rules that keep it defensible in an oral session — and that the plan is graded against:

1. **One responsibility per file.** No god controllers; a 400-line "PlayerController" cannot be explained, and
   explaining it is half the grade.
2. **One generic mechanism + a per-variant strategy** instead of near-copies: `EnemyBrain` + `IEnemyAttack`
   ("one brain, two bodies"), `WeaponBase` + three firing strategies, `BossBrain` + a phase table,
   `PuzzleActuator` + pluggable `IPuzzleSource`. Three bosses are data + three phase strategies, **not** three
   copies of a boss script.
3. **Data over hardcode.** Stats, waves, dialogue, tutorial steps, boss phase thresholds are ScriptableObjects
   so balancing happens in the inspector during a live demo instead of a recompile. Every tunable definition
   implements `IDesignTunable` so the mode-B design surface (`docs/WORKING_RULES.md`) can list every number in
   one window — and strings live in a `DesignStrings` asset rather than in prefabs, so the surface can rewrite
   menus and HUD copy too. Hardcoded numbers or hardcoded prefab text are what make that tool impossible to
   build later.
4. **Diegetic-only rule (row 8), enforced mechanically:** no `Screen Space - Overlay` canvas may exist except
   the pause/options screen; the gate is `grep`-able — `grep -rn "RenderMode.ScreenSpaceOverlay" Assets` must
   only ever match the pause menu. Health, ammo, magic charge and objective text are world-space or on the body.
5. **Live checks she can run in the defence:** count pooled projectiles at runtime, show the enemy state log,
   open the boss phase table, print the save file.

## 4. Requirement → system map

Same 18 rows as the checklist in `docs/ASSIGNMENT.md`, in the same order.

| # | Requirement | System that satisfies it | Phase |
|---|---|---|---|
| 1 | Linear story + cutscenes | `GameFlow` scene chain + `Timeline` sequences played by `CutscenePlayer` | P4 |
| 2 | Character dialogue | `DialogueRunner` over `DialogueNode` assets, typewriter, speaker swap, story flags | P4 |
| 3 | Playable tutorial | `TutorialDirector` + `TutorialStep` assets, gated on doing the verb, not on reading it | P4 |
| 4 | FP camera, melee/ranged/magic | `FirstPersonRig` (Cinemachine) + `WeaponBase` with three strategies | P1/P2 |
| 5 | Ranged/Melee enemies, FSM ×5 states | `EnemyBrain` + `StateMachine`: Search, Chase, Attack, Flee, **Return/Roam**; attack strategy per body type | P2 |
| 6 | Three boss fights, arenas spread on the map | `BossBrain` + `BossDefinition` phase table, 3 prefabs, 3 arena scenes at different heights | P5 |
| 7 | Puzzles open passages / grant items | `PuzzleActuator` + sources; each actuator drives a `IPassage` (door, bridge, lift) or an item grant | P3 |
| 8 | Diegetic + spatial UI only | `DiegeticCanvas`/`SpatialPanel`, health on the body, objective as an in-world marker | P6 |
| 9 | Characters, UI, scenery animated | Animator controllers on rigged characters; tweened diegetic UI; moving platform/door/prop animation | P7 |
| 10 | Coherent core loop | `docs/LOOP.md`: explore → puzzle → fight → boss → story beat → new verb/item; tuned via SOs | P2 & ongoing |
| 11 | Low poly, above Minecraft level | Blockout + low-poly kit, faceted/trim-sheet materials, flat-ish shading; no photoreal attempts | P7 |
| 12 | Lighting, fog, AO, occlusion culling, post, skybox | URP volume profile + baked/mixed lights per zone + Occlusion Culling bake | P9 |
| 13 | Cinemachine, shaders, particles | CM virtual cameras per context; 2–3 Shader Graph shaders (e.g. dissolve, water/energy, rim); particle systems | P1/P7 |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple on enemies/items/traversal points | `PlayerMotor` states + `GrappleGun` with three target types | P1 |
| 15 | Diegetic start and save | `DiegeticStart` terminal boots the run; `SaveShrine` writes `SaveSystem` (versioned JSON) | P6 |
| 16 | Epic endgame | Finale: three-phase final encounter that reuses every verb learned, on a collapsing arena | P8 |
| 17 | +5 mechanics of choice | Ranked set in §5, pinned by P2 | P2–P6 |
| 18 | Free theme | Decided in §8; shapes art and level heights only, not the architecture | P0 |

## 5. Free-choice scope (proposed — her call)

Five mechanics, ranked by grade-per-hour. All five are chosen because they **piggyback systems the brief already
forces**, so each costs ~half a day instead of a new subsystem.

- **A. Perfect-dodge time-slow** (~0.5 d) — dodging inside a 0.25 s window slows time 3× for 1 s. Reads
  instantly in a demo, reuses `PlayerStatus` + `Time.timeScale`. *Recommended.*
- **B. Charge finisher** (~0.5 d) — damage dealt fills a meter; at full, a finisher executes a low-health enemy
  with a short cinematic beat. Reuses `Health` + Cinemachine.
- **C. Dialogue choices that set story flags** (~0.5 d) — two or three choice points change an intro line and
  which door opens. Makes the "story" row visibly interactive instead of static text.
- **D. Lore collectibles → codex at the start terminal** (~0.5 d) — pickups unlock entries readable at the
  diegetic terminal that already exists for row 15.
- **E. Flow/combo meter for chained traversal** (~0.5 d) — chaining wall-run → double jump → grapple scores and
  feeds the meter; directly demonstrates row 10 (coherent loop) instead of asserting it.

Cut candidates (never start these before P7): stealth crouch with vision cones (~2 d), parry/deflect (~1.5 d),
rideable creature (~3 d), crafting (~3 d), day/night cycle (~1 d, looks good, grades nothing).

## 6. Schedule

Deadline unknown → this is **day-indexed, not calendar-bound**. Once she supplies the date, `D-n` becomes real
dates and the cut list in §7 starts cutting from the bottom.

| Day | Phase | Output | Gate (how we know it is done) |
|---|---|---|---|
| D-13 | **P0 — scaffold** ✅ | Project, docs, ledger, git repo, URP imported | `Logs/import-1.log` says `Exiting batchmode successfully now!`, 0 `error CS`; `Assets/_Project.meta` exists; `git status` clean |
| D-12..D-11 | **P1 — the movement game** | FP rig + all six verbs on a blockout gym (`99_Gym.unity`), Cinemachine FP cam, first Shader Graph shader | She plays 10 minutes: every verb fires, no camera clipping, no falling through geometry |
| D-10..D-9 | **P2 — combat** | Pooled projectiles, three weapon strategies, `Health`, `EnemyBrain` with 5 states + ranged and melee bodies; 5 free mechanics pinned | Probe: 200 projectiles fired, pooled count constant; state log shows all 5 states; she kills 10 enemies |
| D-8 | **P3 — puzzles** | Actuators + 3 puzzle types, each unlocking a real passage | Each puzzle opens its passage in the built scene, from player input only |
| D-7 | **P4 — narrative** | Scene chain, dialogue, tutorial director, first two cutscenes | Boot → tutorial → zone 2 with no console errors; dialogue choices set flags |
| D-6..D-5 | **P5 — bosses** | Boss brain + 3 bosses + 3 arenas | Each boss kills the player and can be killed; each shows ≥2 phases |
| D-4 | **P6 — diegetic UI + save** | World-space readouts, start terminal, save shrine | `grep ScreenSpaceOverlay` → pause menu only; save survives an editor restart |
| D-3 | **P7 — animation & art** | Rigged characters with animator controllers, animated props/UI, shaders, particles | Every character has idle/walk/attack; no T-posing in any scene |
| D-2 | **P8 — endgame** | Finale sequence | Final boss reachable and beatable in one run |
| D-1 | **P9 — lighting & polish** | Volume profile, fog/AO/skybox, occlusion bake, low-poly pass | Frame budget measured; fog and AO visible in every zone; occlusion bake completes |
| **D-0** | **P10 — freeze** | Build (Linux + Windows), walkthrough rehearsed, submitted | Stopwatch run of the oral walkthrough under the slot length; submission confirmed |

Buffer rule: anything unfinished at the end of its day moves to §7 that evening — **never forward**. A plan that
slips keeps nothing; a plan that cuts keeps the demo intact.

## 7. Cut list (decided in advance, in this order)

1. Boss 3 becomes the two-phase finale boss (it already has to be the epic one).
2. Cutscene count drops from ~5 to 3: intro, mid, finale.
3. Magic weapon becomes a second ranged variant rather than its own damage model.
4. Occlusion culling baked only on the two largest zones.
5. Voxel art style → faceted low-poly kit (voxel costs authoring time, grades the same).
6. One of the three puzzle types.
7. The 5 free mechanics shrink to 3 that are already half-built (A, B, E).

## 8. Decisions owed by the user

1. **Deadline and assessment format** — the date and whether it is presentation + oral code walkthrough like
   `hero-shooter`. Blocks the whole §6 schedule.
2. **Theme** — free per the brief. Three candidates, cheapest first:
   - *Vertical ruin-city* ("a tower that grew over itself"): justifies wall-run/double-jump/grapple, gives three
     arenas at three heights, fog and silhouettes look intentional in low-poly. **Recommended.**
   - *Underground temple*: tight corridors, strong lighting, but less room for the vertical verbs.
   - *Derelict industrial facility*: closest to what she already built in `hero-shooter` (substation).
3. **Animation source** — Mixamo-rigged low-poly humanoids + clip library (fast, real skeletal animation, looks
   like a game) vs primitives with procedural/tweened animation (zero asset pipeline, reads as programmer art).
   Row 9 is graded, so this changes how P7 is spent. **Recommended: Mixamo rigs.**
4. **The five free mechanics** — accept §5 A–E or swap any of them.
5. **Build target(s)** — Linux + Windows both available today; confirm, and whether an itch.io page is wanted.
6. **Reuse stance** — copy-and-adapt the proven files from `hero-shooter` (`ObjectPool`, `Health`, `IDamageable`,
   `FSM/*`, `Projectile`) or write everything fresh. **Recommended: copy-and-adapt** — it is her own code, she can
   defend it, and it buys ~3 days.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Scope is 11 phases of work; if the deadline is under ~2 weeks this plan is already late | §7 cut list, ordered; blockout art from day one; ask for the date before P1 |
| "Everything animated" (row 9) needs rigs — the one thing that cannot be blockout-cheap | Decide the animation source in §8.3 now; if Mixamo, do the rig import early in P1, not in P7 |
| Three bosses is the largest single block | One `BossBrain` + phase table; arenas in separate scenes so each boss iterates without loading the world |
| Diegetic-only UI (row 8) fights every quick HUD decision | The architecture rule is mechanical (`grep` gate), and readouts are designed in P1 as world bars, not retrofitted |
| Six traversal verbs + five free mechanics could all land in the motor | Free mechanics chosen to avoid the motor (§5) |
| Oral defence is half the grade | `docs/CODE_DEFENSE.md` written as each system lands, not at the end |
