# Action/Adventure — build plan

Revision 2 · 2026-11-07 · supersedes revision 1. What changed and why: the deadline is known ("mid-December",
assumed **2026-12-15**); there is **no presentation** — so the oral defence is gone and the graded surface is a
build, a design document and an itch.io page; code is **written fresh**, nothing copied from `hero-shooter`
(her Q6); art is imported, not authored, but must not look like programmer art; and theme, art family and the
five free mechanics are **deferred to the mode-B session on 2026-11-08 10:00**.
Status: **P0 (scaffold) landed.** No gameplay code. Next phase waits on the mode-B decisions.

## 0. Facts this plan is built on (verified 2026-11-07)

| Fact | How it was proved |
|---|---|
| Unity **6000.6.3f1** is the only editor installed | `ls /home/chloe/Unity/Hub/Editor` → `6000.6.3f1` |
| Build targets possible today: **Linux x86_64, Windows x86_64, Android** | `ls <editor>/Editor/Data/PlaybackEngines/` |
| Project created from the **URP blank** template, headless, and imported twice | `Logs/import-1.log`, `Logs/import-2.log` → `Exiting batchmode successfully now!`, 0 `error CS` |
| Packages resolved: URP 17.6.0, Input System 1.19.0, Cinemachine (bundled **6.6.0**, the 3.x API), Timeline 6.6.0, ProBuilder 6.1.2, AI Navigation 2.0.12, uGUI 2.6.0, Test Framework 1.8.0, MCP for Unity v10.0.0, built-in modules | `Packages/packages-lock.json` (43 packages) |
| **Deadline: mid-December**, no presentation, itch.io page wanted, design document required (hers, 2026-11-07) | her message; exact date unconfirmed — **assumed 2026-12-15, a Tuesday** |
| Time available: **37 calendar days / 27 weekdays** from 2026-11-07 to that assumption | `date -d 2026-12-15 '+%A'`; weekday count in Python |
| Art must look like a game, with near-zero asset-authoring time (hers, 2026-11-07) | her message → §5 |
| Free, licence-clean sources that are rigged **and** animated: **KayKit** (CC0, characters + 161 humanoid animations, FBX/glTF), **Quaternius** (CC0 packs + Universal Animation Library for retargeting), **Mixamo** (free with an Adobe ID, royalty-free for games, no Creative Cloud subscription) | KayKit itch pages (CC0 badge + animation list); Quaternius pack pages via the Free-Game-Dev-Assets catalogue (CC0, verified 2026-10); Adobe Mixamo FAQ |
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
5. **One art family, imported not authored.** A single CC0 kit family + a single animation source, converted to
   URP once. Mixing packs is exactly what makes a low-poly game read as an asset flip.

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
| 10 | Coherent core loop | `docs/LOOP.md`: explore → puzzle → fight → boss → story beat → new verb/item; tuned via SOs | P2 & ongoing |
| 11 | Low poly, above Minecraft level | One CC0 kit family, faceted/PBR-lite materials, no photoreal attempts | P7 |
| 12 | Lighting, fog, AO, occlusion culling, post, skybox | URP volume profile + baked/mixed lights per zone + Occlusion Culling bake | P9 |
| 13 | Cinemachine, shaders, particles | CM virtual cameras per context; 2–3 Shader Graph shaders; particle systems | P1/P7 |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple on enemies/items/traversal points | `PlayerMotor` states + `GrappleGun` with three target types | P1 |
| 15 | Diegetic start and save | `DiegeticStart` terminal boots the run; `SaveShrine` writes `SaveSystem` (versioned JSON) | P6 |
| 16 | Epic endgame | Finale: three-phase final encounter reusing every verb, on a collapsing arena | P8 |
| 17 | +5 mechanics of choice | Ranked set in §5 — **decided in mode B 2026-11-08**, pinned by P2 | P2–P6 |
| 18 | Free theme | **Decided in mode B 2026-11-08**; shapes art and level heights only, not the architecture | P0 |

## 5. Deferred to the mode-B session (2026-11-08 10:00)

Three decisions, all hers. They share one constraint: she does not want session time spent authoring assets, and
she refuses a programmer-art look. **Theme and art family are therefore one decision, not two** — a theme the
free kits cannot dress is a theme that costs modelling days.

**Theme × art family, coupled options:**

- **A. Stylised dungeon/ruin — KayKit family (CC0).** Rigged characters (adventurers, skeletons), 161 humanoid
  animations covering locomotion, melee, ranged and hits; dungeon and forest kits in one gradient-atlas style.
  A ruin that grew over itself, arenas at three depths, wall-run and grapple read naturally on broken masonry.
  **Recommended:** highest look-per-hour, and the clips for every verb the brief names already exist.
- **B. Stylised sci-fi/industrial — Quaternius kits (CC0)** + Mixamo for humanoid clips. Closest to what she has
  built before (the substation level), but the free sci-fi kits are thin on vertical ruin geometry.
- **C. Buy a pack (Synty POLYGON-class, ~US$25–50).** Best look-per-hour of all; costs money and needs a licence
  read. Only if A and B both look wrong to her on sight.

**The five free mechanics** (ranked by grade-per-hour; each ~0.5 day because it piggybacks a system the brief
already forces) — she picks or swaps:

- **A. Perfect-dodge time-slow** — dodge inside a 0.25 s window → time slows 3× for 1 s. Reuses `PlayerStatus` +
  `Time.timeScale`. *Recommended.*
- **B. Charge finisher** — damage dealt fills a meter; at full, executes a low-health enemy with a Cinemachine beat.
- **C. Dialogue choices that set story flags** — two or three points change a line and which door opens.
- **D. Lore collectibles → codex at the start terminal** — reuses the diegetic terminal row 15 already needs.
- **E. Traversal-chain flow meter** — wall-run → double jump → grapple chains score; demonstrates row 10 rather
  than asserting it.

Cut candidates (never start before P7): stealth with vision cones (~2 d), parry (~1.5 d), rideable creature (~3 d),
crafting (~3 d), day/night cycle (~1 d, looks good, grades nothing).

**Core loop shape** (row 10) is decided in the same session, because it is what the design document opens with.

## 6. Schedule

Deadline assumed **2026-12-15 (Tue)**; the plan targets **finished 2026-12-12 (Sat)** so the last weekend is
buffer, not development. One phase per session (`docs/WORKING_RULES.md`). At 2–3 sessions a week this schedule has
little slack; at 3 a week it has two spare sessions.

| When | Phase | Output | Gate |
|---|---|---|---|
| 2026-11-08 10:00 | **Mode B #1** | theme + art family + 5 mechanics + core loop; `DESIGN.md` skeleton; first `DECISIONS.md` entries; first pack downloaded | Her sign-off on each decision; decisions written; pack imported once |
| Nov 9–11 | **P1 — the movement game** | FP rig + all six verbs in `99_Gym.unity`, Cinemachine FP cam, first shader | She plays 10 min: every verb fires, no clipping, no falling through geometry |
| Nov 12–15 | **P2 — combat** | Pooled projectiles, three weapon strategies, `Health`, `EnemyBrain` (5 states) + ranged & melee bodies; 5 mechanics pinned | Probe: 200 shots fired, pool count constant; state log shows all 5 states; she kills 10 enemies |
| Nov 16–18 | **P3 — puzzles** | Actuators + 3 puzzle types, each unlocking a real passage | Each puzzle opens its passage from player input only |
| Nov 19–21 | **P4 — narrative** | Scene chain, dialogue, tutorial director, first two cutscenes | Boot → tutorial → zone 2 with no console errors; dialogue flags set |
| Nov 23–27 | **P5 — bosses** | Boss brain + 3 bosses + 3 arenas | Each boss can kill and be killed; each shows ≥2 phases |
| Nov 28–30 | **P6 — diegetic UI + save** | World-space readouts, start terminal, save shrine | `grep ScreenSpaceOverlay` → pause menu only; save survives a restart |
| Dec 1–4 | **P7 — art & animation** | Kit characters with animator controllers, animated props/UI, 2–3 shaders, particles | Every character animated; no T-posing; one art family only |
| Dec 5–7 | **P8 — endgame** | Finale sequence | Final boss reachable and beatable in one run |
| Dec 8–9 | **P9 — lighting & polish** | Volume profile, fog/AO/skybox, occlusion bake, low-poly pass | Frame budget measured; fog and AO visible in every zone; occlusion bake completes |
| Dec 10–11 | **P10 — design document + itch page** | `DESIGN.md` finished, cover + ≥3 screenshots, page copy, two uploads | Page live with both builds downloadable; document matches the build |
| **Dec 12** | **P11 — freeze** | Builds frozen, submission confirmed | Both builds launch from a clean folder; document and page final |
| Dec 12–15 | buffer | fixes for broken things only | — |

Buffer rule: anything unfinished at the end of its slot moves to §7 that evening — **never forward**.

## 7. Cut list (decided in advance, in this order)

1. Boss 3 becomes the two-phase finale boss (it already has to be the epic one).
2. Cutscene count drops from ~5 to 3: intro, mid, finale.
3. Magic weapon becomes a second ranged variant rather than its own damage model.
4. Occlusion culling baked only on the two largest zones.
5. One of the three puzzle types.
6. The 5 free mechanics shrink to 3 that are already half-built (time-slow, finisher, flow meter).
7. Zone count drops from 6 to 4 — arenas unchanged (bosses are a graded row; zone count is not).

## 8. Decisions

**Answered 2026-11-07:** deadline mid-December (assumed 2026-12-15) · no presentation · itch.io page yes ·
design document required, coherent with theme and decisions · Linux + Windows · code written fresh · art imported
rather than authored but not programmer art · everything design-taste goes to mode B on 2026-11-08 10:00.

**Still owed:**

1. The exact deadline date (assumed 2026-12-15 — one line to the professor settles it).
2. Theme + art family + five mechanics + core loop — mode B #1.
3. The design document's language: PT-BR, English, or both (it is graded, and the course is pt-BR).

## 9. Risks

| Risk | Mitigation |
|---|---|
| 27 weekdays, 11 phases, three other live projects | one phase per session; ordered cut list; art imported, not authored |
| Art consistency across packs | one family only (KayKit *or* Quaternius), one animation source, URP conversion once in P1 |
| Animation workload (row 9) | clips come from the pack (161 humanoid animations) — retarget, don't author; Mixamo only for gaps |
| Three bosses is the largest single block | one `BossBrain` + phase table; arenas in separate scenes |
| Diegetic-only UI fights every quick HUD decision | mechanical grep gate; readouts designed in P1, not retrofitted |
| Design document left to the end stops matching the build | `DESIGN.md` is written in each phase's docs step; P10 is a pass over it, not its first draft |
| itch.io page ships builds that do not run on another machine | P11 gate launches both builds from a clean folder |
