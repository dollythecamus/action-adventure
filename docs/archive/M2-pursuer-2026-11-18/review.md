# M2 — post-movement scope, pursuer, tower kit

- **Closed:** 2026-11-18 (-03)
- **Scope:** what the project built after movement was accepted — the re-scope direction, the first enemy, the first level-authoring tool, and three movement defects her replay surfaced.
- **Outcome:** pursuer built and gated; scope still unbaselined.

## Tasks in scope

| Date | Request | Result |
|---|---|---|
| 2026-11-17 19:07 | Tower-level direction | D29: dense terraces, discovered routes, secondary openings, top objective, destruction near the ending. Recorded in DESIGN and DECISIONS |
| 2026-11-17 19:33 | Offload a bounded tower experiment | Non-playable `00_TowerInteriorExperiment.unity`: six districts, one closed interior, 84 renderers, 0 validation issues, deliberately out of Build Settings |
| 2026-11-17 19:47 | First playable scope | D31–D34: one playable tower slice, lower-tower entry / first terrace, one melee pursuer, rising dense pockets toward a visible landmark |
| 2026-11-17 22:40 | Define the pursuer | Decision-only pass; D39–D43 plus round 2's D44–D46 from her answers: 1 m body rearing to strike, core-light intent, limbs spread evenly, strikes from any surface, two endings; then combat as a cost, vertical flee, wind-up as the dodge window |
| 2026-11-17 22:40 → 00:40 | Build the pursuer | `EnemyBrain` + `PursuerBody` + legs + slash attack, authored-surface arena, probe player; six probe defects found and fixed, one of them real gameplay (strike from a walking body) |
| 2026-11-18 00:40 | Independent review | Gate re-run; the build was accepted with the crawl defect still in it, which her play caught instead |
| 2026-11-18 morning | Her eyes on the arena | The walk was crawling (a real bug: the leg-reach clamp applied every frame); `PursuerProfile` data asset, `PursuerDebug` overlay with click-to-travel and surface labels, `PursuerGate` editor menu. 24/24 checks |
| 2026-11-18 | Better level-building tools, mode B | D47: one terrace band at a time, a separate one-pocket workbench; four starter prefabs with box colliders; placement/Undo probed 5 → 6 → 5 |
| 2026-11-18 | Three movement reports from her play | D48: dash→sprint coast (6.93 m → 1.37 m), climb re-grab at the mantle landing (`Climb+Mantle` 180° → `Air` 0°), bob frequency not following the setting (6.47 Hz → 1.47 Hz). Movement gate added, 15/15 |

## Decisions

D29, D31–D34 (world, slice, location, encounter, route shape), D35–D38 (same slice for the level-design assignment, Markdown-first, slice-first, organic daily pace), D39–D46 (pursuer identity and the combat-as-cost reframe), D47 (tower band discipline), D48 (defects fixed as defects; `bobFrequency` as a setting).

D44 is the largest decision of the project after D22: combat becomes a cost rather than a ladder, and stealth becomes the spine. Everything written after this date assumes it.

## Evidence

- `evidence/pursuer-probe.json` — 24 checks, 24 passed, 0 failed.
- `evidence/2026-11-17_pursuer-build.md` — commands, probe transcripts, the six defects.
- Commits: `6f9b53b` (D39–D46 docs), `834f592` (docs-only checkpoint), `14ee773` (pursuer build + crawl fix + profile + debug + gate), `dd76712` (tower kit workbench), `064d20c` (her bob values), `426500e` (movement defect pass), `9403bb4` (her pursuer gait values).

## Not verified at close

- Pursuer: no human has fought it; the encounter has no console wiring and no `.anim` clips (the project still has zero animation assets).
- Tower kit: Scene-view mouse placement and the band guard were never hand-driven; only the method-level placement/Undo probe ran.
- Movement: the three fixes were probed, her replay is the closing evidence; the merge to `main` is still not taken.

## Archived out

The tower showcase scene and its layout studies stay in `Assets/` as an untracked non-playable experiment, not as a document. The four-prefab kit document is in `superseded/`.
