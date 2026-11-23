# Tower authoring architecture — proposal

**Status:** planning only. The corridor and room study and its low working light are accepted as a reference. Do not polish or regenerate that scene as part of implementing this plan. The next deliverable is a toolset that builds **new sections** and leaves them editable, not a better render of the prototype.

Design authority: [game design](DESIGN.md), especially world structure, stealth, and diegetic lighting. This document owns the proposed tool architecture and rollout; [the project plan](PLAN.md) owns the rest of the game scope. The first content consumer is still the lower-tower entry / first terrace district, not the whole tower.

## 1. What exists, and what to keep

| Evidence in the project | Reuse / boundary |
|---|---|
| [`TowerKitWindow.cs`](../Assets/Editor/TowerKitWindow.cs) places four named prefab types on a horizontal band plane. It already has snap, preview, prefab links, Undo and band isolation. | Keep those interaction patterns and Unity prefab editing. The four primitive assets remain fixtures; don't extend the fixed list into a production catalog. |
| [`TowerLookProbe.cs`](../Assets/Editor/TowerLookProbe.cs) builds a fixed corridor wing with scripted positions and camera captures. Cable endpoints are coordinates (some suspension wires end short of a real support). Its alert dims warm fixtures but leaves their color warm. | Keep the study as visual reference and as an example of what to test. Do not use scene object names or its hardcoded coordinates as an authoring API. |
| The project pins Unity 6000.6.3f1, URP 17.6.0, ProBuilder 6.1.2, Test Framework 1.8.0, and MCP for Unity v10.0.0 in [editor version](../ProjectSettings/ProjectVersion.txt) and [package manifest](../Packages/manifest.json). | Stay in Unity/C#. Use native prefab, scene, and Undo APIs; ProBuilder is optional for authoring source meshes. No new package, service, or standalone editor is required for the first milestone. Existing MCP may call narrow authoring commands later; it is not the builder. |
| The player uses [`MantlePoint`](../Assets/_Project/Scripts/Player/Traversal/MantlePoint.cs); the pursuer uses [`WalkableSurface`](../Assets/_Project/Scripts/Enemies/WalkableSurface.cs) and [`WalkableSurfaceSet`](../Assets/_Project/Scripts/Enemies/WalkableSurfaceSet.cs). | Emit or preserve the existing authored traversal components where explicitly marked. Never make every wall climbable or use runtime collision to infer the pursuer's route. |

## 2. One authoring model, two ways to use it

```text
Unity Scene View + Inspector           Agent section recipes (versioned JSON)
               \                       /
                Shared edit/validate/build commands
                              |
              Section recipe + reusable prefab catalog
                     /                      \
       Unity scene + runtime bindings       Blueprint + validation report
```

- **Chloe's workflow:** open a section, snap or replace modules by their ports, draw or adjust a cable from two actual anchors, tune a style preset, scrub Calm → Search → Pursuit, then apply with Undo/Redo. She can lock placements or cable choices and add hand-authored landmarks, set dressing and gameplay hooks. Keep the active band/section isolatable. No JSON editing required.
- **Agent workflow:** read the section brief, port contract and catalog; submit a section recipe; run the same validator and builder; return a top-down blueprint, named diagnostics, first-person stills and (when changing alert behavior) a transition capture. Agents compose authored layouts from approved pieces; the tool does not invent the critical path or encounter decisions.
- **Command boundary:** `DescribeCatalog`, `ValidateSection`, `PreviewSection`, `BuildSection` and `ExportBlueprint` are proposed operations, not existing commands. The GUI and an explicit Unity batch entry point call the same editor service. Batch validation/build accepts a section recipe, expected revision and allowlisted output target, writes a JSON report (status, revision, placements, diagnostics, output paths), and exits nonzero on errors. Without an unlocked project, use an isolated worktree or the authorized GUI command; never start a second editor against the same project. Rendering proof uses a graphics-capable editor, not the no-graphics batch run.
- **Source of truth:** one Git-friendly JSON recipe per section for placed module IDs, connections, cable runs and local offsets, fixture/prop intent, variant overrides, and seed. Unity assets own prefab definitions and `ScriptableObject` style profiles. Scene View handles edit the same recipe through an Undoable serialized working copy with an explicit **Save Recipe**; hand edits to generated children are not a second source of truth. On Save, compare the loaded recipe revision with disk; if newer edits exist, show the conflict and refuse to overwrite. After Save, Undo is available as an edit that can be saved again, not an implicit rewrite of disk. Reopen unsaved work via explicit Save/Discard/Cancel rather than silently reloading.
- **Ownership:** each persisted section scene has `Generated` and `Hand Authored` roots. Replace only that section's generated output; never replace the whole scene, the user's overrides, or neighboring sections. Custom additions that must survive reference stable IDs on a persistent binding root, not transient generated transforms. Preview/dry-run does not write a production scene. Validate against an expected recipe revision and build off-scene before applying; a failed build retains the last good output. Save existing scenes only on explicit request and refuse to act against a dirty or mismatched target.
- **Parallel handoff:** one writer per recipe/section, with reserved IDs and agreed boundary ports. Agents work in separate worktrees or submit recipe patches. One integrator resolves seam or catalog changes, rereads the latest recipes, and builds the composed scene. No concurrent writers to Unity YAML or the open shared editor. Same recipe, catalog revision, builder version and seed should produce the same normalized placements and diagnostics; adding a prop must not reshuffle unrelated cables.

### Data contract (proposed, not implemented)

| Record | Required responsibilities |
|---|---|
| **Band / section** | Stable IDs, local origin/orientation, elevation, bounds, style profile reference, seed, content purpose, neighboring boundary ports. A district can span bands; vertical connections are explicit edges, not mesh proximity. |
| **Module definition / instance** | Stable catalog ID → linked Unity prefab (not a filesystem path in the recipe); transform, occupied bounds, reserved clearance, typed route ports, cable/prop/light sockets and optional gameplay hooks. Ports declare local pose, kind and opening dimensions. Pin exact prefab versions at build inputs, not Unity scene file IDs in recipes. |
| **Route edge / affordance** | From/to `instanceId:portId`, route role (critical / side loop / hide / traversal), required verb or gate, direction, clearance/sightline annotations. Store landmark sightlines separately so a visible landmark does not imply a walkable edge. |
| **Cable run / attachment** | Stable run ID, explicit anchor endpoints, optional support waypoints, profile/seed, and fixed override if chosen. Hanging accessories reference a run parameter plus a connector/socket, or a named structural anchor. |
| **Fixture / prop / override** | Fixture binds Light(s) and emissive renderer slots; prop records what it serves (support socket, hatch, drain, service, cover, etc.). Override records target ID, fields changed and optional lock; regenerate resolves them or reports an orphan, never silently drops one. |

Illustrative recipe fragment for the shared contract (catalog IDs are examples, not assets that exist):

```json
{
  "schemaVersion": 1,
  "sectionId": "entry-service-bend",
  "bandId": "entry-band",
  "styleId": "tower-dark-structure",
  "seed": 1864,
  "modules": [
    {"id": "run-a", "part": "corridor-straight", "atM": [0, 0, 0], "yawDeg": 0},
    {"id": "turn-a", "part": "corridor-corner", "attach": {"port": "in", "to": "run-a:out"}}
  ],
  "routes": [{"from": "run-a:out", "to": "turn-a:in", "role": "critical", "verb": "walk"}],
  "cables": [{"id": "span-01", "profile": "asymmetric-span", "from": "run-a:east-upper", "to": "run-a:west-upper"}]
}
```

Use metres, unit scale, and named port poses; start with orthogonal connection rotations for the proof. Fail closed on unknown schema/catalog IDs, duplicates, incompatible or missing ports, unsupported transforms, and ambiguous ownership. Writes require the expected revision. A validation diagnostic names severity, section, instance or cable ID, and the failing field/constraint. Example: `error entry-service-bend/span-01: to run-a:west-upper is missing`. Optional styling defaults belong in a versioned style asset, not silent repairs to invalid structure.

## 3. Systems the approved direction requires

### Spatial kit: build routes, not rows of cubes

- Minimum structural parts: straight corridor, corner, T-junction, room/transition, wall recess, lowered ceiling, floor/ceiling hatch alternate, and closed end or legitimate gate. Add a terrace edge, link and one approved cross-band connector when the playable entry needs them. Use 2.4 m as the study's corridor baseline, not a universal dimension: calculate clearances from the current motor/controller and test at player scale. Derive narrower or wider openings and traversal dimensions from the actual movement use case.
- Keep structural/collision geometry separate from dense floor-panel relief, trim and emissive strips. Use one dark structural material family (surface A), with interchangeable low-poly variants for wall/floor/ceiling breaks and a tighter floor-panel pattern. Variants preserve port and collision contracts unless they deliberately declare a new traversal type. Put prop and cable keep-out volumes on the intended walk line and exits. No free-standing poles and no automatic prop scatter.
- A hiding recess is a real opening, floor and cover volume, not a shadow or decorative alcove marker. Check entry/exit, stance clearance and sightline breaks. Allow an optional danger/encounter socket without committing the AI or making every nook unsafe. A hatch may signal service access, but if it is meant as a route it needs a real opening, a destination and a verified verb; a ladder to a decorative frame is not a route. Under/over/mantle surfaces opt in per module and are checked on the assembled collision, not inferred from decoration.
- Local routes may turn, fork and loop; the district still ascends toward a landmark visible from occasional terrace openings. Separate reusable section topology from the widening tower shell. Plan density per band/usable span rather than stretching the same few sections as the radius grows. Whole-tower shell generation is not an initial tooling requirement.

### Anchored infrastructure: variation without more clutter

- Prefabs expose compatible wall, ceiling, tray, clamp and box sockets with a position, surface normal, supported direction, and attachment footprint/load category as needed. An authored custom anchor is saved against structural geometry in local space, not as a loose world coordinate. Nominal cable endpoints are snapped to connector geometry and stay attached when a module moves, rotates or is swapped for a compatible variant. If the new part drops an anchor, do not guess a replacement: show a broken reference, omit that preview span, and block the published build until reattached.
- Build tubes or bundles from curves in the editor. Start with an asymmetric wall-to-wall sag, a ceiling/tray run with bends, and a return loop or junction drop. Vary sag, silhouette, bend, thickness and occasional branching within a **capped** density at the accepted study's level; don't solve variety by adding more cables. Normal endpoints, including vertical drops, must visibly terminate at a bracket, tray, junction or loop return. Hanging boxes get an actual mount on the curve or structure, and the connector meets their socket. No floating mass, unmounted ends or physics ropes in the first version.
- The automatic dressing proposal selects compatible anchors inside a module or section and respects seeded variety, shape weights, spacing, fixture/hatch keep-outs and circulation envelopes. Chloe can pin a generated run, move its control point, swap its profile or reattach it without a code change. Sample full tube radius and attachment bounds for solid intersections and headroom; allow contact only at authored mounts. Diagnose and skip invalid automatic candidates within budget, but treat invalid explicit runs as errors. Bake render meshes per section; no runtime cable simulation.

### The building is the alert display

- **Calm:** preserve the accepted low working light. **Search:** let the wall-base strip rise as the early warning. **Confirmed alert/pursuit:** every building light and environmental emissive in the affected tower structure switches to **red**, including ordinary work lamps, lamp faces, strips, streaks, service indicators and prop emissions. There is no warm/white/cyan fixture left on during alert. Restore exact calm settings on clear. This is a state change in fixtures, not a screen filter. Use one tower alert state/clock over loaded sections; phase offsets may shape pulses, not let a section keep its calm colors. On section load it samples the current state before first render.
- A runtime `TowerAlertController` consumes `Calm | Search | Pursuit` (plus a timestamp or intensity where needed). `AlertFixture` binds lights and material slot(s) to a profile with calm/alert color and intensity curves. The Scene View preview and eventual stealth input drive the same evaluator; preview never marks the game as detected. No AI perception logic belongs in the authoring tools. Player/enemy-owned effects are separate from the building lighting; environmental readouts are not an exception.
- Register fixtures and scan the scene for actual unbound Light components and active emissive materials/slots. Reject unsupported animated emission and any baked colored light contribution that would survive red takeover. Use switchable realtime lights and controllable emissive shaders for changing sources; keep any baked ambient base neutral and low, or hold it out of the starter section until demonstrated. Preview in the real URP configuration: post/exposure/bloom can turn an overdriven red core nearly white even if the parameter is red. Prefer many visible emissive lenses with a small profiled budget of contributing realtime lights, not a point light on every emitter. No per-frame material creation or edits to shared project materials. Verify the rendered result as well as bindings.
- Pulse the red lighting after the transition without changing hue; keep the steady red floor line during pursuit. Tune the rate/shape and intensity rather than inheriting the prototype's cadence. A reduced-flash option retains the red takeover with steady lighting. Neutral material reflections and non-emissive surfaces are not required to become solid red.

## 4. Build order and acceptance gates

Work below is a proposal and requires a separate implementation go. Gates are planned, not run.

| Build step | Deliverable | Gate before expanding scope |
|---|---|---|
| **Shared section builder** | Schema/catalog, resolver, validator and builder; smallest Unity authoring palette sharing the same commands as the agent path. New disposable tool-validation section only. Include straight → turn/junction → room, one real recess, representative wall/ceiling mounts, and a draft blueprint output. | **Section and editing proof:** place, swap, move, Undo/Redo, save, close/reopen and rebuild by the actual menu/UI; generate the same layout from an agent recipe. Verify same normalized placement output, linked prefabs, no duplicate instances, clear named negative tests (disconnected port, obstructed path, stale revision), and preservation of a locked detail plus a hand-authored object. Keep existing scenes unchanged. |
| **Cable authoring and baking** | Anchor gizmos, validated snapped endpoints, three distinct profile families, attachable boxes, seeded proposal, and pin/override per run. | **Attachment proof:** build two runs and a suspended box; move/rotate the supporting piece; reopen and regenerate. Ends and mount still coincide, shape variation stays within density and clearance, bad anchor blocks publish, and a fixed override survives. Compare two slot/transform-normalized reports from identical inputs. |
| **Unified red alert** | Fixture binding, alert profile/controller, one shared editor preview and known-state test source. Register one fixture of each category before bulk placement. | **Alert proof:** drive Calm → Search → Pursuit → Calm across the room and corridor and load one section during active pursuit. Inventory every environment light/renderer slot; no unbound or non-red active fixtures at Pursuit, including at pulse trough and after reload. Plant a warm work lamp and an unbound emissive fixture to prove the gate rejects them. View the transition in the same pose; verify red rather than warm/white wash and reduced-flash retains the cue. |
| **Second authoring workflow and first playable section** | A second independent section produced from recipe and joined at a named seam; Chloe edits two details on the result. Then use the proven path for the lower-entry playable blockout and, separately, its existing encounter and level-design document. | **Handoff proof:** agent submits data, not a one-off builder; Chloe can swap a module, reattach/pin one cable, and preview alert without touching code. Rebuild another section without disturbing her changes. Walk the critical path, try one usable hiding nook/side route, and verify planned movement and pursuer affordances with the real motor and authored surfaces. Generate blueprint and route report from the same recipe; play and visual judgment are not replaced by a green validator. |

First milestone is **only the shared builder with one connected test section**. Do not start a full prop library, runtime procedural level generation, cable physics, arbitrary room sculpting, a new MCP service, a tower-wide streaming system, new enemy behavior/animation, or final art before proving it. The first playable blockout can proceed with manual set dressing if tooling slips; do not grow tooling scope to recover schedule. Final footprint, landmark, the placement of dangers, and alert feel stay Chloe's decisions once there is a playable section and a transition to judge.
