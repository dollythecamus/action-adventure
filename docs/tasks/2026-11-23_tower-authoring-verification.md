# Tower authoring verification — 2026-11-23

Requirement (verbatim): *"hi, do a verification of the built systems from the recent session that built the kit authoring architecture"*

Scope: the tower authoring system built in `545a848` and `8f46d93` on branch `motor-rewrite` (docs at `3693411`), checked against `docs/TOWER_AUTHORING_ARCHITECTURE.md` §4/§5 and `docs/features/tower-authoring.md`. The pass is read-mostly: no scene, prefab, recipe or asset was saved. The editor was open, idle and clean on `ValidationSection`; the MCP bridge on `127.0.0.1:8089` was used, and the editor was left on the same scene, clean, out of play mode.

## Commands

```bash
export MCP_UNITY_BASE=http://127.0.0.1:8089
PY=/home/chloe/.cache/uv/archive-v0/gYlJXE-ne_EkaagV/bin/python
S=/var/lib/hermes/.hermes/skills/unity-maestro/scripts/unity_mcp_http.py

$PY $S execute_menu_item '{"menu_path":"Action Adventure/Tower Authoring/Run Authoring Gate"}'
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_recipes.cs
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_scenes.cs
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_coverage.cs
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_binding.cs
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_determinism.cs
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_study_density.cs
$PY $S --code-file docs/tasks/2026-11-23_tower-authoring-verification/probe_play.cs
```

## Results

Raw numbers: `results.json`; the gate report this pass reproduced: `authoring-gate.json`.

| Check | Independent result | Verdict |
|---|---|---|
| Authoring gate, re-run through the real menu | `Logs/TowerAuthoring/authoring-gate.json` re-written **byte-identical** to the stored report: `ok:true`, 3 families, 4 runs, 1 attachment, 0.0000 m endpoint error, deterministic, bad anchor/pin/orphan lock/mantle checks green | pass |
| All three recipes validate | validation-section 3 placements / 4 cables; service-bend 4 / 4; entry-blockout 5 / 5; zero diagnostics | pass |
| Scenes match recipes | each scene's `TowerGeneratedSection.recipeRevision` equals the SHA-256 of its recipe file | pass |
| Placement determinism | full placement JSON from two evaluations identical for all three recipes | pass |
| Recipe-level negative cases | `broken-cable-anchor`, `orphan-lock`, `stale-seam`, `missing-boundary`, `duplicate-id`, `unknown-cable-profile` — all refused with the named code | pass |
| Ownership guard | orphan `TowerStableBinding` → `orphan-binding`; direct reference into `Generated` → `manual-reference`; a valid binding `run-a:wall-bracket` accepted, and `Resolve()` returns `Mounts/wall-bracket` | pass |
| Alert takeover, built scenes | entry **40 fixtures / 5 lights / 35 emissives**, service **31 / 4 / 27**, validation **23 / 3 / 20**; at Pursuit peak **0 warm lights, 0 non-red emissives**, worst light-colour delta **0.0000**; `ValidateScene` ok on all three; calm restore delta **0.0000** | pass |
| Alert coverage | **0 lights and 0 emissive renderers outside** the alert controller's root in all three scenes | pass |
| Alert negative fixtures | unbound light → `alert-unbound-light`; unbound emissive → `alert-unbound-emissive`; baked light → `alert-baked-light` | pass |
| Mantle rotation in play mode | `MantlePoint.Count = 1`, normal **(-1.000, 0.000, 0.000)**, exit `(17.40, 1.20, 4.20)`; controller **40 fixtures, Calm** in the same run | pass |
| Blueprint and clips | three SVGs parse (entry 5 rects/20 polylines/16 circles; service 4/16/9; validation 3/13/6); three transition MP4s are **2.400 s** | pass |
| Compile/console | no `error CS`; the console carried two `GPUResidentDrawer` platform notices and three earlier dangling-component warnings from an editor undo — none are compile errors | pass |
| **Cable density vs accepted look study** | study **42 cable segments, 75.66 m over a 10.0 m corridor = 7.566 m/m**; fixture **8.291 m / 11.77 m = 0.704 m/m** — **10.7× lower**; calm capture reads as one dominant cable with visibly empty walls | **fail against the architecture's "density at the accepted study's level" gate** |
| **Cross-section alert state** | `TowerAlertController` holds `state` per component, default `Calm`; there is no shared state/clock and no on-load sampling. Two sections loaded together can disagree (one Pursuit, one Calm) | **not implemented as architecture §3 specifies** |
| Proof reports | `*-proof.json` has `cableCount: 0`, `cableLength: 0`, `catalogRevision: 0`, `seed: 0`, `standHeight: 0`, `bodyRadius: 0` while the scenes hold 4/4/5 cable runs; the warm/unbound alert audit is **not** in any committed report or tool | **evidence under-reports; claim reproduced manually instead** |
| Validator scope | `TowerAlertService.ValidateScene` scans only the `Generated` root; a hand-authored light in `Hand Authored` would not be refused (0 such objects today) | limitation |

## Findings

1. **The code systems are real and gated.** The section service, recipe schema, catalog pin, ownership guard, mantle rotation and alert evaluator all behave as claimed. The stored gate report is reproducible byte-for-byte, and every scene on disk was built from the recipe revision it records.
2. **Cable density is the one substantive look failure.** The accepted study carries ~7.57 m of visible cable per corridor metre in 42 segments; the fixture carries 0.70 m/m in four runs. Denominator caveat: the fixture's 11.77 m is the gate's own sum-of-module-extents, i.e. a generous corridor measure; using the corridor alone would raise the fixture figure but not close an order-of-magnitude gap. The architecture says to compare against the study and keep density at its level. The visual proof agrees: the calm entry capture reads as one thick hose and bare walls. This is a content/taste gap, not a code defect — the profiles and attachment machinery are sound.
3. **The alert is complete per scene but not per loaded tower.** Each scene has its own controller; loading a second section during Pursuit would start it calm. The architecture's "one tower alert state/clock over loaded sections" and on-load sampling are not built. Current scenes are tested separately, so this does not show in today's stills.
4. **The evidence files are weaker than the prose.** The proof JSONs omit cable counts and the alert audit; the session log's "0 warm / 0 unbound" numbers came from an unsaved probe. This independent pass reproduces them, but a future reader cannot re-run them from a committed tool.
5. **The working tree moved after the build commit.** At 09:26 the four fixture prefabs and `ValidationSection` were re-saved. The prefabs are semantically identical (0 differing normalized blocks); the scene gained three URP `UniversalAdditionalLightData` components on prefab-instance lights. `ValidationCatalog.asset` pins the new dependency hashes. The ledger's working-tree note now records these; they are harmless but should be committed or reverted deliberately, not mixed into a docs commit.

## Not verified, and why

- **Scene View place / swap / move / Undo / Redo by hand** — requires the human UI; the menu gate and service-level checks do not exercise pointer interaction.
- **Batch entry point** — the GUI editor holds `Temp/UnityLockfile`; starting a second editor against the same project is refused by rule. Run `TowerAuthoringBatch.Execute -towerCommand validate` after the editor is closed if batch parity is wanted.
- **Rebuild preservation replay** — the session's hand-authored probe was tested live and removed; replaying it would mutate the committed scene. The ownership code and `TowerStableBinding.Resolve` were verified directly, including a positive control.
- **Critical path with the real motor** — no player rig is in `EntryBlockout`; adding one is a scene change, not part of this pass.
- **Reduced-flash render** — not rendered (the architecture lists it as a gap).
- **Cable support move + reopen** — not re-run; the transform contract is covered by endpoint coincidence and the rotation case, not by physically moving a support.
- **Load a section during active Pursuit** — not implemented across sections, so there is nothing to load-test yet.

## Working-tree note

`git status` also shows unrelated `Assets/Settings/`, `ProjectSettings/` and `00_TowerKitWorkbench.unity` changes, untracked transition frames, `notes.md` and the `00_TowerInteriorExperiment` showcase — left untouched.
