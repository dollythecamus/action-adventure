# Level Kit — Phase 3: Tower Look

**Review scene:** [Tower Look](../../../Assets/LevelKit/Scenes/Tower%20Look.unity) · [Quick Start](../../../Assets/LevelKit/Quick%20Start.md#dress-and-preview-a-tower-wing) · [Complete Index](../../../Assets/LevelKit/Complete%20Index.md#tower-look-dressings)

## Design target

Use [the accepted corridor study](../M3-tower-look-2026-11-23/evidence/look-study.md#second-pass--the-corridor-wing-2026-11-22-2350--2026-11-23-0030) and [D51–D56](../../DECISIONS.md#d51--the-towers-detail-is-infrastructure-nobody-explains), not the first look test's poles, pale/blue alternates, or older proportions. At player height the nearest pool should be warm, the next turn readable, and the recess shadowed. Charcoal shell, alternating inset panels, low relief, asymmetrical overhead cables and visible terminations give detail without filling the walking line. Search is a steady base strip; Pursuit is a red takeover rather than a red overlay on warm fixtures. Leave the terrace intentionally open.

## Built

- Proved the palette and dressing first in the standard corridor, turn and through-room/recess. The editable scene continues through the existing Tall Climb Connector to a second corner. It uses ordinary prefab instances and the real Player Start; no build script, scene recipe or legacy TowerAuthoring asset is needed.
- Rolled out the finish across **120 existing prefabs**. The Surface Marker remains a placement aid. Alternating plate tones use the original mesh positions, indices and 0.50 m datum, split into two material slots. The quieter edge/face treatments retain contrast at openings, landing lips and stance routes. Fixed visual overlap in all nine Room variants at alcove returns and all nine Open Terrace variants at parapet/post intersections. No collider or traversal marker changed.
- Added **10** mesh-mounted dressing prefabs. Existing saddles and hangers remain useful supports. Adjustable spans reference real endpoints and follow scene edits without a socket network. The reference uses asymmetrical cross-spans, a ceiling backbone, a corner return, a box drop and a recessed line.
- The same preview root drives Calm, Search, Pursuit and back to Calm in Edit or Play. In Pursuit the work-lamp lenses, work pools, floor washes and beacons all change to red. Base and streak cues stay steady; practicals pulse in alternating groups. Reduced Flash keeps all cues present without pulsing. Phase 4 can call `SetMood`; no alert or interaction wiring was added here.

## Verification

- Unity rendered the corridor in all four preview states, plus eye-height views of the turn and recess. The saved scene reopened with 19 lights, 46 emissive lenses and eight linked spans. All lighting-state and reduced-flash assertions passed, as did 14 floor support checks. Moving a cable's mount changed its mesh, and a conduit placed on the second corner through the mesh placement path kept its edited transform and prefab link after saving and reopening a temporary copy.
- An isolated Linux build ran the actual player prefab with W/A/D and Space input. It crossed the turn, entered and left the service recess, then went through `Climb → Mantle → Locomotion` and walked into the upper corner. No motor settings or traversal volumes were changed.
- The prefab comparison verified 576 unchanged collider blocks and 158 unchanged catalog or traversal-marker components. The Room/Terrace correction is targeted; it is not a general fix for arbitrary piece overlaps or every residual overlap on older climb and route pieces.

## Handoff

Open the scene by itself for Play. Select **Tower Look Preview**, run all four moods, then dress the second corner in a copy. Move a fixture or a linked support, save, reopen, and compare from the player camera. Keep the alcoves usable as cover and leave the climb approach and upper landing clear. Chloe's eye-height and edit/reopen review is still the design acceptance gate.
