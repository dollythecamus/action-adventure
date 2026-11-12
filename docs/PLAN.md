# Action/Adventure — build plan

Revision 12 · 2026-11-12 · Chloe authorized one bounded movement-prototype phase: compare climb and sustained flight in a generic-block sandbox, with precise/readable control. This is not whole-project scope or schedule approval. The **2026-12-04** deadline remains hard; all non-movement gameplay beyond this prototype stays behind scope/schedule re-baselining. D20's five optional human-infrastructure puzzle mechanics remain undefined; D19's observation/puzzle-led loop remains the direction. D18's resource-material design stays deferred. D15 chooses Quaternius as the eventual premade base; exact pack and AI goals/niche remain open; see `docs/DECISIONS.md`.

Status: **P0 (scaffold) landed; bounded movement comparison built.** The sandbox scene has a climb wall and flight route. Next: human playtest of both routes and movement feedback; then iterate movement. The wider playable scope/schedule, five optional puzzle mechanics and human-security details remain open.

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
| Chosen tone direction | Sci-fi coexistence; body/wire horror as occasional motif | D13, `docs/DECISIONS.md` |
| Code is **written fresh** — no files copied from `hero-shooter` (hers, 2026-11-07) | answer to Q6 |
| Free disk on `/home` | `df -h /home` → 46 G free |

## 1. One-sentence goal

A first-person action/adventure where a linear story carries the player through a low-poly world — teaching six
traversal verbs in a playable tutorial, gated by puzzles, fought through ranged and melee FSM enemies, ending in
three different boss arenas and an epic finale — with every readout in the world (diegetic/spatial only) and
everything animated, shipped as a Linux + Windows build on itch.io with a design document that matches what was
built.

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
| 6 | Three boss fights, arenas on the map | `BossBrain` + `BossDefinition` phase table, 3 prefabs, 3 arena scenes at different heights | P5 |
| 7 | Puzzles open passages / grant items | `PuzzleActuator` + sources; each actuator drives a passage (door, bridge, lift) or an item grant | P3 |
| 8 | Diegetic + spatial UI only | `DiegeticCanvas`/`SpatialPanel`, health on the body, objective as an in-world marker | P6 |
| 9 | Characters, UI, scenery animated | Animator controllers on rigged kit characters; tweened diegetic UI; animated props | P7 |
| 10 | Coherent core loop | `docs/LOOP.md`: inspect the human environment/interface → interpret clues and solve access puzzles → handle occasional human-built security encounters → restore the safe observation channel → observe the AI. Investigation/puzzles lead; assignment-required melee/ranged enemy behaviors and three boss fights remain scoped set pieces, not a license to make combat the loop's main emphasis. | P2 & ongoing |
| 11 | Low poly, above Minecraft level | One CC0 kit family, faceted/PBR-lite materials, no photoreal attempts | P7 |
| 12 | Lighting, fog, AO, occlusion culling, post, skybox | URP volume profile + baked/mixed lights per zone + Occlusion Culling bake | P9 |
| 13 | Cinemachine, shaders, particles | CM virtual cameras per context; 2–3 Shader Graph shaders; particle systems | P1/P7 |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple on enemies/items/traversal points | `PlayerMotor` states + `GrappleGun` with three target types | P1 |
| 15 | Diegetic start and save | `DiegeticStart` terminal boots the run; `SaveShrine` writes `SaveSystem` (versioned JSON) | P6 |
| 16 | Epic endgame | Finale: three-phase final encounter reusing every verb, on a collapsing arena | P8 |
| 17 | +5 mechanics of choice | Family chosen: five human-infrastructure puzzle mechanics to restore the safe channel (D20); exact mechanics/rules are parked until the movement prototype is playtested, and they must not duplicate the six required traversal verbs | Scope TBD |
| 18 | Free theme / theme selected by Chloe | Sci-fi coexistence; body/wire horror as occasional motif, not core style | D13; details in §5 |

## 5. Mode B decisions — theme, art sourcing, mechanics and loop

The chosen theme direction is human–AI coexistence in science fiction. Chloe's 2026-11-10 exploration seed included dissociation, psychological horror, room-sized computers and body/brain interfaces alongside an autonomous AI-descended species that is non-hostile and operates outside human domains. **Decision D4 (2026-11-10): human–AI coexistence is the story spine**, centered on the species' separate goals and mutual observation; interfaces provide human-side texture. **Decisions D5/D7 (2026-11-10): the player has direct access while remaining embodied, through a brain interface**; full mind upload/dual-state traversal is not implied. **Decision D8 (2026-11-10): the protagonist is a voluntary researcher/observer seeking to understand the AI species' independent goals. Decision D9 (2026-11-10): her first objective is to restore a safe observation channel at one interface site**, without intruding on the AI species. **Decision D10 (2026-11-10): the observation supports humans leaving the species independent and non-competing. Decision D11 (2026-11-10): every character, including the AI species, is presented as a woman. Decision D12 (2026-11-10): the AI species is distributed and non-humanoid, with feminine identities/voices; it must visibly animate as character actions. Decision D13 (2026-11-10): sci-fi coexistence is the tone; body/wire horror is occasional, not core. Decision D15 (2026-11-10): Quaternius is the premade base plus procedural visuals.** D16 explores arthropod-inspired machine bodies and remote-settlement activity. **D17 (2026-11-10)** chooses resource gathering/transport as the first distant observation; **D18 defers the resource's material design until playable scope is re-baselined.** The species' actual goal/niche remains open. The payoff remains a human-side change in understanding/policy rather than an AI rescue, and *Serial Experiments Lain* is an inspiration reference, not a request to copy its story. Exact Quaternius package(s) and production scope remain open; candidate research is in `docs/ASSET_CANDIDATES.md`. Explore broadly, then reduce scope before implementation; avoid adding scope later.

Asset workflow is partly settled: use generic blocks for early mechanics and Quaternius as the premade base. D16 explores AI machine bodies with procedurally animated stepping legs and chained/segmented, arthropod-inspired forms. D17 selects resource gathering/transport as their first observed behavior, which may hint at an ecological niche. D18 defers choosing the material and its visual design until the playable scope is re-baselined; do not add material-specific props or imply a specific need now. The AI's actual goals/niche remain open, as do the exact Quaternius pack/version and animation/geometry rules. Keep the AI visually distinct from human-built security systems, verify package/licence/Unity fit before import, and bound all custom geometry, VFX and behavior to the 2026-12-04 re-baselined scope. **Decision D6 (2026-11-10):** human-built containment/security systems around interface sites supply combat and bosses; specific mechanisms and identities remain open. **Decision D19 (2026-11-10):** the loop is observation/puzzle-led: inspect environment/interface, interpret clues and solve access puzzles, handle occasional security encounters, then observe the AI. Required melee/ranged enemy behaviors and three bosses remain, with placement and amount to be scoped. **Decision D20 (2026-11-10):** the five optional mechanics will be human-infrastructure puzzle tools for restoring the safe channel; examples include reroute/align/energize/sequence/redirect. Those words are not yet a locked mechanic list. Exact puzzle mechanics are parked until the movement prototype is played and movement can inform route design; do not duplicate the six required traversal verbs.
## 6. Schedule — full project remains unbaselined

The 2026-12-04 deadline remains hard. The former schedule is superseded and must not be used. On 2026-11-12 Chloe explicitly authorized a bounded movement-prototype experiment before the full re-baseline: a generic sandbox comparing climb and flight, tuned toward precise/readable control. This authorizes only this movement work. After her playtest, re-baseline remaining scope, cuts and gates against the deadline before starting unrelated gameplay or importing packs.

| Status | Work |
|---|---|
| Superseded | All dates, phases and gates from revision 2; see git history for the previous schedule |
| Built | Bounded movement sandbox: climb + flight comparison; see `docs/features/movement-sandbox.md` |
| Next | Chloe's playtest and movement feedback; then scope/schedule re-baseline for remaining work |


## 7. Cut list — superseded pending re-baseline

The previous cut order is not approved for the 2026-12-04 deadline. Reconsider cuts and retained requirements once the core loop and procedural-visual scope are settled; the prior list is preserved in git history.

## 8. Decisions

**Answered 2026-11-10:** deadline **2026-12-04**; premade assets from a popular open library are acceptable after theme/narrative are clearer; generic blocks are acceptable for early mechanics; human–AI coexistence is the story spine; embodied researcher/observer seeks to restore safe observation; human security systems supply combat; all characters are women-presented; the AI species is distributed/non-humanoid with feminine identities/voices; sci-fi coexistence is the tone, with body/wire horror only occasional; Quaternius is the premade base and procedural visuals are wanted; arthropod-inspired procedurally animated AI machine bodies and remote settlements are an exploratory direction; resource gathering/transport is the first observed behavior; core loop is observation/puzzle-led (D19); five optional mechanics are human-infrastructure puzzle tools for restoring the safe channel (D20). Resource material/props and the AI's purpose/ecological niche remain deferred/unresolved.

**Still owed:**

1. Define the five optional D20 puzzle mechanics after the climb/flight playtest; do not duplicate the mandatory traversal verbs.
2. Specific human security-system concept, operators and boss identities.
3. Re-baseline playable scope and schedule against 2026-12-04 after the movement playtest; Chloe decides ambition and cuts.
4. Exact Quaternius pack/version; select after re-baselining so the asset need is bounded.
5. AI resource material/visual design, intentionally deferred until playable scope is re-baselined (D18); true goal/niche remains open.
6. The design document's language: PT-BR, English, or both.

## 9. Risks

| Risk | Mitigation |
|---|---|
| Deadline and unbaselined wider scope: 22 calendar days (from 2026-11-12) and 18 assignment requirements; only the bounded movement experiment is approved | Re-baseline remaining scope; do not promise all rows without a feasible plan |
| **Asset fit / animation workload** | Quaternius is the selected foundation, but exact package contents/Unity fit and procedural-visual effort are unverified; select pack(s), then bound a representative procedural prototype to the re-baselined scope |
| Three bosses is the largest single block | one `BossBrain` + phase table; arenas in separate scenes |
| Diegetic-only UI fights every quick HUD decision | mechanical grep gate; readouts designed in P1, not retrofitted |
| Design document left to the end stops matching the build | `DESIGN.md` is written in each phase's docs step; P10 is a pass over it, not its first draft |
| itch.io page ships builds that do not run on another machine | P11 gate launches both builds from a clean folder |
