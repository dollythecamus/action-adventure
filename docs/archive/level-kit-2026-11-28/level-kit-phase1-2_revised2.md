# Level Kit — Phases 1–2, modular follow-up

- **Spec:** after the plan revision, add only the pieces the kit lacked: independent floors, ceilings and walls, climbability painted onto existing faces, steps, stairs and slopes, and tighter vents. Keep every existing prefab, scene and the shared motor.
- **Plan:** [Phases 1–2 of the tower plan](../../../tower-level-building-plan.md#5-build-order-and-human-acceptance) now read as built, each with its follow-up requirements and acceptance.
- **Structure:** 21 prefabs in `Assets/LevelKit/Pieces/Modular Structure` — floors and ceilings at 2×2, 4×4 and 6×4 m in both 0.18 m and 1 m thickness, and walls at 2, 4 or 6 m spans by 2.5, 3.5 or 5 m heights. The floor top and ceiling underside sit on the work plane; the wall's interior face passes through the pivot with its thickness outward.
- **Climb paint:** **Paint Climb** marks a region on any visible wall mesh, including a scaled hand-built cube. The marker stores the hit surface, approach, exit, width and grab band, supports editing handles, erase and Undo, and drives the existing mantle API. An unpainted column gains nothing.
- **Elevation:** four pure stair and step prefabs with no entry or exit landing, plus eight ramps — 30°, 45°, 60° and 75° at 2 m and 3 m widths — each with closed 1 m side walls, `In` at +0 m and `Out` at the listed rise.
- **Vents:** `Vent Straight 1x0.85` and `Vent Bend 1x0.85` bring the tight variant to 1.0 m clear beside the existing 2 m pieces; the catalog width filter now offers 1 m.
- **Review:** [Modular Kit Review](../../../Assets/LevelKit/Scenes/Modular%20Kit%20Review.unity) holds nine elevation lanes, the 1 m vent lane, a parts-built pocket and one painted climb with the real player start.
- **Verification:** edit checks passed for slab datums at zero and raised planes, fixed-root thin/solid swaps, every wall span, every stair tread, measured ramp grades within 0.25°, closed ramp sides, both vent apertures, paint/erase/save/reopen and the rebuilt scene.
- **Play:** the real motor walked stairs 0.60 and 1.20, the 30° and 45° ramps, and both steps onto separate upper floors without jumping, then crawled the 1 m straight and elbow to a standing exit.
- **Finding:** 60° and 75° exceed the motor's 48° slope limit, so the player stops at the base (0.05 m rise). They are catalogued as barriers, not walks.
- **Regression:** all three Phase 2 route probes still pass; no baseline prefab, existing scene, `Foundation.unity` or player file changed.
- **Handoff:** Chloe's build-and-play check remains the acceptance gate. Nothing committed.
