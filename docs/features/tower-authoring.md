# Tower authoring — reusable sections, cables and alert

**Status 2026-11-23.** Built on branch `motor-rewrite` (`545a848`, `8f46d93`, docs `fdf5388`). This doc describes the authoring system as built. It is not a playable level: the three generated scenes are authoring/validation scenes, and `EntryBlockout` is a blockout draft with gameplay markers only.

## Run it

Open the editor, then **Action Adventure → Tower Authoring**:

| Menu | What it does |
|---|---|
| **Open Palette** | Section picker, recipe working copy, Scene View handles, cable editor, alert preview, proof render |
| **Rebuild Fixtures And Sections** | Regenerates the fixture catalog/prefabs, upgrades every recipe, rebuilds every registered scene |
| **Rebuild Active Section** | Rebuilds only the section scene that is open |
| **Create Validation Section** | First-time creation of the disposable validation fixture |
| **Run Authoring Gate** | Reads recipes/catalog only, writes `Logs/TowerAuthoring/authoring-gate.json` |
| **Render Alert Proof** | Renders calm/rising/pursuit stills and a 12-frame clip for the active section |

Batch entry point: `TowerAuthoringBatch.Execute` with `-towerCommand` (`describe`, `validate`, `preview`, `build`, `export`), `-towerRecipe`, `-towerRevision`, `-towerTarget`, `-towerReport`, `-towerSvg`. It exits non-zero on errors.

## What exists

**Catalog revision 2** (`Assets/_Project/TowerAuthoring/Fixtures/ValidationCatalog.asset`).

| Part | Ports | Sockets | Fixtures | Mantle |
|---|---|---|---|---|
| `corridor-straight` | in/out | wall-left/right low/high, ceiling front/back, tray, brackets | strips ×2, streaks ×3, work lamp + lens, service indicator | — |
| `corridor-straight-ribbed` | in/out | same | same, plus a header rib detail | — |
| `corridor-corner` | in/out | wall-left/back low/high, ceiling front/back | strip left, streaks ×3, work lamp + lens, service indicator | — |
| `room-recess` | in, internal hide | wall-left/right low/high, ceiling front/back, tray | strips ×2, streaks ×3, work lamp + lens, service indicator | service ledge, normal local `(0,0,-1)` |
| `terrace-deck` | in/out | wall-left/back low/high, tray | strips ×3, streaks ×3, wall work lamp + lens, service indicator | — |

**Cable profiles:** `asymmetric-span` (sag 0.55 m), `tray-bend` (sag 0.10 m), `return-loop` (sag 0.42 m). Runs store `module:socket` anchors, a seed and optional `hanging-box` attachments. The builder bakes one tube mesh per run under `Assets/_Project/TowerAuthoring/Meshes/<section>/`.

**Alert:** `TowerAlertProfile` holds calm/alert colours and intensities, Search strip level, transition time, blink rate and pulse depth. `TowerAlertController` owns one clock per loaded section. Calm is captured from the authored scene per fixture, so restore is exact. `TowerFixtureBinding` binds lights and emissive material slots by category; an unbound light or emissive renderer blocks publish.

**Sections:** `validation-section`, `service-bend`, `entry-blockout`. Each recipe owns one scene, one `Generated` root and one `Hand Authored` root. `entry-blockout` declares the seam `entry-to-service` to `service-bend`. `TowerSectionMarker` records player start, pursuer post, console, landmark, gate and proof camera; markers are hooks, not implemented gameplay.

**Ownership:** a rebuild replaces only that section's `Generated` root. Hand-authored objects survive; a `TowerStableBinding` resolves a placement/socket by stable ID instead of a scene reference. An orphan binding, a direct reference into `Generated`, or a stale recipe revision refuses the build.

## Validation rules

Fail closed on: unknown schema/catalog/profile IDs, duplicate IDs, missing or non-opposed ports, incompatible port sizes, unreachable ports, obstructed or unsupported walking routes, a module out of bounds, a lock whose target moved, a cable anchor that is not a socket, a span over the profile limit, a cable crossing structure outside its anchor zone, a hanging attachment in standing headroom, density over the profile budget, an unbound/lightmapped alert fixture, a mantle with no floor under its exit, a seam whose remote port changed, and a target that is not a registered section scene.

## Evidence (2026-11-23)

- `Logs/TowerAuthoring/authoring-gate.json` — **ok: true**: 3 cable families, 4 runs, 1 attachment, endpoint error **0.0000 m**, deterministic repeat, bad anchor rejected, pin stable, orphan lock rejected, rotated mantle accepted / original direction rejected, 8.29 m cable over 11.77 m corridor (**0.70 m/m**), 1 seam.
- Scene builds: `ValidationSection` 23 fixtures / 3 lights / 20 emissive / 4 runs; `ServiceBend` 31 / 4 / 27 / 4; `EntryBlockout` 40 / 5 / 35 / 5.
- Alert audit per scene at Pursuit: **0 warm lights, 0 unbound lights, 0 warm emissives**; entry 40 fixtures, service 31, validation 23.
- Play mode on `EntryBlockout`: `MantlePoint` registered with world normal `(-1,0,0)` after the room was placed at yaw 90 from a local normal of `(0,0,-1)`; alert controller reported 40 fixtures at Calm.
- Hand-authored probe survived `Rebuild Active Section` and was then removed.
- Captures: `Assets/Screenshots/tower-authoring/<section>_{calm,rising,pursuit_peak,pursuit_trough}.png` and `<section>_transition.mp4` (2.4 s, 12 frames).

## Verification (2026-11-23, independent pass)

A separate pass re-ran the gate through the menu (**byte-identical**, `ok:true`), validated all three recipes (3/4/5 placements, 4/4/5 cables; zero diagnostics), checked each scene's `recipeRevision` against its recipe SHA-256, and audited the built scenes. At Pursuit: **entry 40 fixtures / 5 lights / 35 emissives; service 31 / 4 / 27; validation 23 / 3 / 20 — 0 warm lights, 0 non-red emissives, 0 lights or emissives outside the controller**, calm restored exactly. Orphan binding, direct reference into `Generated`, unbound light, unbound emissive, baked light, bad anchor, orphan lock, stale seam and stale revision are all refused; a valid `TowerStableBinding` resolves. Play mode on `EntryBlockout`: 1 mantle at `(-1,0,0)`, 40 fixtures at Calm. Probes and numbers: `docs/tasks/2026-11-23_tower-authoring-verification.md`.

Two qualifications of the as-built claims:

- **Cable density does not match the accepted study.** The study is **42 segments, 75.66 m over 10.0 m = 7.57 m/m**; the fixture is **8.291 m over 11.77 m = 0.70 m/m** (10.7× sparser). The calm capture reads as one dominant cable and empty walls. The architecture's "density at the accepted study's level" gate is therefore not met; the profiles and attachments themselves are sound.
- **The alert is per scene, not per loaded tower.** `TowerAlertController.state` is per component and defaults to `Calm`; there is no shared state/clock or on-load sampling, so two loaded sections can disagree during Pursuit.

Also: `*-proof.json` leaves `cableCount`, `cableLength`, `catalogRevision` and `seed` at zero (the scenes have 4/4/5 cable runs), and no committed tool contains the warm/unbound audit — those numbers were reproduced by this pass, not by the proof renderer.

## What it does not do

No pursuer prefab, console wiring or encounter in the draft; no cross-band connector or rising terrace sequence; no runtime cable simulation; no streaming; no prop library; no automatic critical-path decisions. Scene View place/swap/Undo was not hand-driven in the build pass. Cable density has now been compared numerically with the accepted study (0.70 vs 7.57 m/m; 10.7× sparser). Slice footprint, landmark identity and alert feel remain Chloe's.
