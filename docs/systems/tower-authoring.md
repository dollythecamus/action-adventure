# Tower authoring

The section, cable and alert tooling that builds tower levels from data. One editor service is called
two ways — by a palette a human drives in the Scene View, and by an agent submitting a recipe — so both
paths produce the same scene. The system is built and gated; it is not a playable level, and its
fixtures are not the production kit.

Verified at [M4](../archive/M4-tower-authoring-2026-11-23/review.md) (independent pass, gate re-run
byte-identical).

## Commands

`Action Adventure → Tower Authoring`:

| Menu | What it does |
|---|---|
| **Open Palette** | Section picker, recipe working copy, Scene View handles, cable editor, alert preview, proof render. |
| **Rebuild Fixtures And Sections** | Regenerates the fixture catalog and prefabs, upgrades every recipe, rebuilds every registered scene. |
| **Rebuild Active Section** | Rebuilds only the open section scene. |
| **Create Validation Section** | First-time creation of the disposable validation fixture. |
| **Run Authoring Gate** | Reads recipes and catalog only; writes `Logs/TowerAuthoring/authoring-gate.json`. |
| **Render Alert Proof** | Renders calm / rising / pursuit stills and a transition clip for the active section. |

The same service answers `describe`, `validate`, `preview`, `build` and `export`. Batch entry is
`TowerAuthoringBatch.Execute` with `-towerCommand`, `-towerRecipe`, `-towerRevision`, `-towerTarget`,
`-towerReport`, `-towerSvg`; it validates against an expected revision and exits non-zero on errors.
Rendering proof needs a graphics-capable editor, not the no-graphics batch run. Never start a second
editor against the same project.

## Data: recipes and the catalog

One Git-friendly JSON recipe per section, under `Assets/_Project/TowerAuthoring/Recipes/`:
`validation-section.json`, `service-bend.json`, `entry-blockout.json`. A recipe carries `schemaVersion`,
`sectionId`, `bandId`, `catalogId`, `catalogRevision`, `styleId`, `purpose`, `seed`, origin and yaw,
bounds, and then modules (each `id`, `part`, either `atM` + `yawDeg` or `attach: {port, to}`), routes
with a role and required verb, cables with profile and `module:socket` anchors, and fixture or prop
overrides.

The catalog is `Assets/_Project/TowerAuthoring/Fixtures/ValidationCatalog.asset`, revision 2, five parts:

| Part | Ports | Sockets | Fixtures | Mantle |
|---|---|---|---|---|
| `corridor-straight` | in / out | wall left/right low and high, ceiling front/back, tray, brackets | strips ×2, streaks ×3, work lamp + lens, service indicator | — |
| `corridor-straight-ribbed` | in / out | same | same, plus a header rib detail | — |
| `corridor-corner` | in / out | wall left/back low and high, ceiling front/back | strip left, streaks ×3, work lamp + lens, service indicator | — |
| `room-recess` | in, internal hide | wall left/right low and high, ceiling front/back, tray | strips ×2, streaks ×3, work lamp + lens, service indicator | service ledge, normal local `(0,0,-1)` |
| `terrace-deck` | in / out | wall left/back low and high, tray | strips ×3, streaks ×3, wall work lamp + lens, service indicator | — |

Port width is a catalog value, not a design constant: the corridor's working width is whatever the port
declares. `ValidationStyle.asset` holds the styling defaults; they are never silent repairs to invalid
structure.

## Sections, seams and ownership

Sections: `validation-section`, `service-bend`, `entry-blockout`, each owning one scene under
`Assets/_Project/TowerAuthoring/` (`ValidationSection.unity`, `ServiceBend.unity`,
`EntryBlockout.unity`), one `Generated` root and one `Hand Authored` root. `entry-blockout` declares the seam `entry-to-service` to
`service-bend`; a seam whose remote port changed refuses publish.

- A rebuild replaces only that section's `Generated` root. Hand-authored objects and overrides survive.
- `TowerStableBinding` resolves a placement or socket by stable ID instead of a scene reference, which is
  what lets a detail survive regeneration.
- `TowerSectionMarker` records player start, pursuer post, console, landmark, gate and proof camera. The
  markers are hooks, not implemented gameplay.
- Preview and dry-run never write a production scene. A failed build keeps the last good output. Saving
  compares the loaded recipe revision with disk and refuses to overwrite newer edits.
- One writer per recipe or section, with reserved IDs and agreed boundary ports. Same recipe, catalog
  revision, builder version and seed produce the same placements and diagnostics.

## Cables

Three profile assets, one family each: `Fixtures/CableSpan.asset` (asymmetric wall-to-wall span),
`Fixtures/CableTrayBend.asset` (ceiling or tray run with bends) and `Fixtures/CableReturnLoop.asset`
(return loop or junction drop). Each holds `radius`, `sag`, `samples`, `mountDropM`, `lateralJitterM`,
`maxSpanM` and `budgetPerMetre`.

- Runs store explicit anchors, a seed and optional `hanging-box` attachment; endpoints snap to connector
  geometry so they stay attached when a module moves, rotates or is swapped.
- The builder bakes one tube mesh per run under `Assets/_Project/TowerAuthoring/Meshes/<section>/`. No
  runtime cable simulation.
- Variation comes from sag, silhouette, bend, thickness and occasional branching **within** the capped
  density — never from adding more cables.
- Every end and hanging object must terminate at a bracket, tray, junction, loop return or structural
  mount. An anchor that is not a socket blocks publish; a broken reference is shown, never guessed.

## The alert

`Fixtures/TowerAlertProfile.asset` holds the alert colour, calm and alert intensities per fixture
category (`strip`, `streak`, `lamp lens`, `service`), the Search strip level, `transitionSeconds`,
`blinkHz`, `pulseDepth` and `alternatePhase`. `TowerAlertController` owns the state and one clock.

- **Calm** is captured per fixture from the authored scene, so restore is exact.
- **Search**: the wall-base strip rises across the structure, broken only at real openings.
- **Pursuit**: every environmental light and emissive turns red, ordinary work lamps and their lenses
  included. No warm, white or cyan fixture is left on. Three streaks light and the red pulses.
- `TowerFixtureBinding` binds lights and emissive material slots by category. An unbound light, an unbound
  emissive renderer, a baked coloured light or a direct reference into `Generated` blocks publish.
- The palette preview and the eventual stealth input drive the same evaluator; preview never marks the
  game as detected. No perception logic lives in the authoring tools.

## Validation — fail closed

Publish is refused on: unknown schema, catalog or profile IDs; duplicate IDs; a missing or non-opposed
port; incompatible port sizes; an unreachable port; an obstructed or unsupported walking route; a module
out of bounds; a lock whose target moved; a cable anchor that is not a socket; a span over its profile
limit; a cable crossing structure outside its anchor zone; a hanging attachment in standing headroom;
density over the profile budget; an unbound or lightmapped alert fixture; a mantle with no floor under
its exit; a seam whose remote port changed; and a target that is not a registered section scene.

A diagnostic names severity, section, instance or cable ID, and the failing field — never a generic
failure. The last good scene stays intact.

## Known gaps

1. **Cable density is far below the accepted study's.** The [M4 review](../archive/M4-tower-authoring-2026-11-23/review.md)
   records the two measurements and the ratio, roughly an order of magnitude apart. The profiles and the
   attachment rule are sound; the fixture is too sparse, so the calm capture reads as one dominant cable
   and empty walls. Density and silhouette are Chloe's eye call.
2. **The alert is per section, not per loaded tower.** `TowerAlertController` holds one state per
   component, defaulting to calm, with no shared clock and no on-load sampling, so two loaded sections can
   disagree during pursuit. The architecture calls for one tower-wide state.
3. **The proof renderer under-reports.** `*-proof.json` leaves `cableCount`, `cableLength`,
   `catalogRevision` and `seed` at zero and carries no fixture audit; those numbers were reproduced by
   hand in the verification pass.

## What it does not do

No pursuer prefab, console wiring or encounter in the blockout; no cross-band connector, so
`entry-blockout` is one band; no runtime streaming, prop library or automatic critical-path decisions; no
final art. Hand-driven Scene-view place/swap/Undo, batch parity with the UI, the rebuild-preservation
replay and the critical path with the real motor were not exercised in the build pass — see the M4
review's "not verified" list.
