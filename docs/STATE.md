# State

## Playable now

| System | Current state | Evidence |
|---|---|---|
| Level Kit | The scene-first kit has editable structure, painted climbs, elevation pieces, exposed and covered routes, tower dressing, and a searchable catalog with work-plane controls. The mood control is a preview, not live alert. Phase 4 wiring and Chloe’s hands-on acceptance are open. | [Structure and elevation](archive/log/level-kit-phase1-2_revised2.md), [routes](archive/log/level-kit-phase2.md), [tower look](archive/log/level-kit-phase3.md), [editor QoL](archive/log/level-kit-qol-pass1.md) |
| Motor | The accepted shared motor runs the kit routes with the real player. Chloe’s annotated issues remain open. | [Movement review](archive/M1-movement-2026-11-17/review.md) |
| Pursuer | The arena has a procedural pursuer with a slash telegraph and authored traversal surfaces. It has no animation clips and is not wired into a Level Kit encounter. | [Pursuer review](archive/M2-pursuer-2026-11-18/review.md) |
| Prototype interactions | The movement sandbox has a console, security door, sentry and data spike. This is not the kit’s retargetable interaction workflow. | [Prototype slice](systems/prototype-slice.md) |

The kit and [legacy TowerAuthoring](systems/tower-authoring.md) share the player runtime, not the
authoring workflow. The legacy draft is not the slice’s authoring base.

## Next action

Close [M5](PLAN.md#remaining-milestones) against the [Level Kit’s Phase 4 acceptance](../tower-level-building-plan.md#5-build-order-and-human-acceptance).

## Open questions

- Which annotated motor issues affect the slice routes with real inputs?
- Does the pursuer make the two routes feel different? What distinct route decision would another enemy add?
- Which enemy is the animation showcase boss, and what blueprint format does the level-design class require?
