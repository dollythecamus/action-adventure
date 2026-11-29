# Level Kit — complete index

[Quick Start](Quick%20Start.md) · [Prefab folder](Pieces/) · [Tower Look](Scenes/Tower%20Look.unity) · [Foundation](Scenes/Foundation.unity) · [Tall Climb Review](Scenes/Tall%20Climb%20Review.unity) · [Route Options](Scenes/Route%20Options.unity) · [Modular Kit Review](Scenes/Modular%20Kit%20Review.unity)

## Playable

### Foundation presets

Each family in this table has a unit-scale variant for every combination of **2, 4 or 6 m clear width** and **2.5, 3.5 or 5 m height**. Asset filenames end in `<width>x<height>.prefab` (for example, [Tall Climb 4x3.5](Pieces/Tall%20Climb%204x3.5.prefab)). Width and height describe the preset, not permission to join it to anything else.

| Catalog family | Prefab name prefix | Openings, collision, dependencies |
| --- | --- | --- |
| Enclosed Corridor | `Corridor` | 4 m long, through both ends; solid floor, sides and ceiling. |
| Enclosed Right Corner | `Corner` | Turns right or left depending on which end you enter. Solid floor, outside wall and ceiling. |
| Through Room | `Room` | 5 m long; solid enclosed shell with two service alcoves widening the center by 2 m. |
| Open Terrace / Bridge | `Open Terrace` | 4 m long, no ceiling; full left wall and a solid right parapet. Height is the side-wall preset. |
| End Wall | `End Wall` | Solid closure, not a doorway. Thickness extends from the placement pivot. |
| Tall Climb Connector | `Tall Climb` | 6 m long, 2.45 m rise from a flat approach, with an open upper outlet. Uses the existing motor and authored mantle API. |
| Short Stepped Mantle | `Climb` | 7.5 m long; two approach steps, 1.5 m total rise and a guarded dead-end landing. Uses the existing motor and authored mantle API. |

**Player Start · Existing Motor** points to the game's [PlayerMotor prefab](../_Project/Prefabs/Player/PlayerMotor.prefab), including the camera and movement profile. The brush adds the rig or moves the scene's existing single motor.

### Independent construction pieces

Find these under [Pieces/Modular Structure](Pieces/Modular%20Structure/). Each is a single solid piece at unit scale, without a built-in room or climb rule.

| Family | Variants | Work-plane placement |
| --- | --- | --- |
| Floor | 2 × 2, 4 × 4 or 6 × 4 m footprint; 0.18 m thin or 1 m solid. | Top at the plane; thickness below. |
| Ceiling | Same footprints and thicknesses as Floor. | Underside at the plane; thickness above. |
| Wall Panel | 2, 4 or 6 m true span × 2.5, 3.5 or 5 m height. | Base at the plane, interior face through the origin, outward thickness along local +Z. No End Wall overhang. |

To mark an existing wall or hand-built ledge for traversal, use [Paint Climb](Quick%20Start.md#paint-an-existing-wall-climbable). It creates a scene marker, not a geometry prefab.

### Elevation pieces

Find these under [Pieces/Elevation](Pieces/Elevation/). Stairs, steps and ramps are pure geometry: there is no entry or exit landing, so butt them directly against floor edges. All are solid; stairs and steps have open sides, ramps have closed 1 m side walls. **In** is the lower end at +0 m and **Out** is the upper end at the listed rise.

| Asset | Rise | Run | Pitch |
| --- | --- | --- | --- |
| `Step 0.15` / `Step 0.25` | 0.15 / 0.25 m | 0.40 / 0.45 m | Single riser; 20.6° / 29.1°. 2 m wide. |
| `Stairs 0.60` | 0.60 m | 1.36 m | Four 0.15 m risers on 0.34 m treads; 23.8°. 2 m wide. |
| `Stairs 1.20` | 1.20 m | 1.80 m | Five 0.24 m risers on 0.36 m treads; 33.7°. 2 m wide. |
| `Ramp 30 1.00x2` / `Ramp 30 2.00x3` | 1.00 / 2.00 m | 1.73 / 3.46 m | 30°. |
| `Ramp 45 0.50x2` / `Ramp 45 1.50x3` | 0.50 / 1.50 m | 0.50 / 1.50 m | 45°. |
| `Ramp 60 0.50x2` / `Ramp 60 1.00x3` | 0.50 / 1.00 m | 0.29 / 0.58 m | 60°; steeper than the motor's 48° slope limit. |
| `Ramp 75 0.50x2` / `Ramp 75 1.00x3` | 0.50 / 1.00 m | 0.13 / 0.27 m | 75°; steeper than the motor's 48° slope limit. |

Ramp file names end in `<rise>x<width>`. The existing [Service Ramp](#fixed-size-route-and-space-pieces) keeps its own approach and runout.

### Fixed-size route and space pieces

Find these in [Pieces/Route Options](Pieces/Route%20Options/). All are unit-scale with solid geometry unless noted. The stance and jump pieces use the existing player motor; none needs a scene script, gate, or socket setup.

| Catalog family | Openings, collision, placement |
| --- | --- |
| T Junction | Two 4 × 3.5 m ends and a 2 × 3.5 m right branch; all three have floor support up to their opening plane. |
| Passage Frame | Clear 2 × 2.4 m aperture in a 4 × 3.5 m infill, no door. Place it over an existing floor. |
| Guarded Bridge / Open Terrace | 4 m wide, 4 m long, open to the sky with a 1.10 m parapet on both sides. |
| Diagonal Bend · 45° | 2 × 3.5 m enclosed bend, matched floor and ceiling edges; the outlet turns 45°. |
| Diagonal Wall · 45° / Diagonal Floor / Ceiling Border | Separate wall and triangular floor/ceiling infill share the diagonal and pivot of a 2 × 2 m footprint. |
| Enclosed Curve · R4 Quarter / Eighth | 2 × 3.5 m ends; 90° or 45° sweep, R4 centerline and R3/R5 inner/outer faces. Matched border surfaces with explicit tangents instead of distorted rectangular panels. |
| Curved Wall · R5 Quarter / Eighth | Standalone 3.5 m-high wall, R5 inside face, matches the outer floor edge of the corresponding R4 shell. No floor or ceiling attached. |
| Crouch Passage | 2 × 1.32 m clear, through both ends. Tap Ctrl before entering. |
| Crouch Passage Infill | Closes the space above a 2 × 1.32 m mouth where it meets a 3.5 m shell. Place over a supported floor. |
| Under-Panel Route | 2 × 0.85 m clear, prone below a solid walkable panel at +1.05 m. Access to the top is a separate placement choice. |
| Traversable Vent · Straight / Bend | 2 × 0.85 m clear, prone at both ends. The straight spans 2 m; the elbow turns left from In to Out. |
| Traversable Vent · Tight | `Vent Straight 1x0.85` and `Vent Bend 1x0.85`: 1 × 0.85 m clear. Same 2 m straight and left elbow, for tighter service runs. |
| Service Ramp | Uncovered 2 m-wide connector, 0.75 m rise over 3 m, with a 1 m flat approach and runout. Add side protection where needed. |
| Jump Gap · 1.50 m | 4 m wide, level decks with contrasting lips, side guards and a recessed recovery floor. There is no collider bridging the gap at deck height. |

## Scenery only

[Surface Marker](Pieces/Surface%20Marker.prefab), [Cable Saddle](Pieces/Route%20Options/Cable%20Saddle.prefab) and [Ceiling Cable Hanger](Pieces/Route%20Options/Ceiling%20Cable%20Hanger.prefab) use mesh contact placement. They are decorative: no collider or runtime cable attachment.

**Grated Opening** and **Barred Opening** are sight gaps with full-aperture barrier colliders, not route entrances. **Blind Duct** has a blocked louver and a closed back; use a **Traversable Vent** for real access.

### Tower Look dressings

Filter by **Tower Look** or browse [Pieces/Tower Look](Pieces/Tower%20Look/). These parts mount to visible geometry and have no colliders. They don't alter standing or traversal, but still need to be placed clear of the player. [Quick Start](Quick%20Start.md#dress-and-preview-a-tower-wing) explains how to assemble a pocket.

| Prefab | Mount and purpose |
| --- | --- |
| Rib · Box Section | Ceiling; 4 m span, 0.20 m drop. Ends stop short of a standard bay's walls. |
| Bracketed Cable Tray | Wall; 1.65 m assembly with visible bracket plates and cable bed. |
| Clamped Conduit | Wall or ceiling; 1.40 m run with saddles. |
| Junction Box | Wall; 0.42 m case with an upper gland for a cable drop. |
| Suspended Canister | Ceiling; 0.48 m total drop from a visible plate and strap. |
| Editable Cable Span | Transform endpoints or scene support references; round adjustable strands and midpoint bow. 3.3 m starting length. |
| Caged Work Lamp | Wall or ceiling; warm lens and work pool. Both pulse red in Pursuit. |
| Steady Wall-Base Rail | Wall; 2 m stock length, red from Search onward. |
| Three-Streak Rail | Wall; 2 m stock length with three offset lines, Pursuit only. |
| Pursuit Beacon | Wall or ceiling; normally dark, adds a pulsing red lens and local pool in Pursuit. |

Fixtures preview together under one **Level Kit Look Preview** component. In Play this component is driven manually from its Inspector; nothing is wired to detection yet.

## Prototype

No prototype entries.
