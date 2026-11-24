# Plan

Target: the full course brief — the 18 game requirements plus the level-design and animation deliverables
— by **2026-12-04**. Coverage is the target, not a guarantee (D37, D38). Progress is daily and organic;
there is no hour budget. Current state and the one next action are in [STATE.md](STATE.md); milestones, not
steps, are the unit here.

## Requirement → system map

Same rows and order as the checklist in [reference/ASSIGNMENT.md](reference/ASSIGNMENT.md), plus the two
cross-class rows (D23).

| # | Requirement | System that satisfies it |
|---|---|---|
| 1 | Linear story + cutscenes | `GameFlow` scene chain + `Timeline` sequences played by a cutscene player |
| 2 | Character dialogue | A dialogue runner over node assets: typewriter, speaker swap, story flags |
| 3 | Playable tutorial | A step director gated on doing the verb, not on reading it |
| 4 | First-person camera, melee/ranged/magic | The camera rig (Cinemachine) + one weapon base with three firing strategies |
| 5 | Ranged/melee enemies, five-state FSM | `EnemyBrain` + state machine: search, chase, attack, flee, return; one attack strategy per body. Search/chase/attack/flee/return run on the pursuer today |
| 6 | Three boss fights, arenas on the map | One boss brain + a phase table, three prefabs, three arena scenes at different heights. One boss is the animation-class showcase; the other two are minimum-viable (D23) |
| 7 | Puzzles open passages / grant items | An actuator wired to sources; each actuator drives a passage (door, bridge, lift) or an item grant |
| 8 | Diegetic + spatial UI only | World-space canvases and body-mounted readouts; health on the body, objective as an in-world marker. No screen-space HUD except pause/options |
| 9 | Characters, UI, scenery animated | Animator controllers on rigged characters, tweened diegetic UI, animated props. The three animation-class enemies (one boss, two non-boss) carry the character-animation weight, with eight distinct actions (D23) |
| 10 | Coherent core loop | Movement + stealth spine (D44): read the room, learn what watches it, take a line the machines never see, and when a threat blocks the only line, remove it, slip it or turn it off. Combat pays nothing but the removal of one threat; the three arenas carry the weapon depth |
| 11 | Low poly, above Minecraft level | One kit family, faceted or PBR-lite materials, no photoreal attempts |
| 12 | Lighting, fog, AO, occlusion culling, post, skybox | A URP volume profile per zone, baked or mixed lights, occlusion bake per scene |
| 13 | Cinemachine, shaders, particles | Virtual cameras per context, a small set of Shader Graph shaders, particle systems |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple on enemies/items/traversal points | The motor's states (dash, slide, climb, hang, wall jump built; wall run, vault, grapple, impact, double jump, prediction jump and the permanence of the dash unbuilt) |
| 15 | Diegetic start and save | An in-world terminal boots the run; an in-world shrine writes one versioned save |
| 16 | Epic endgame | A finale that reuses every verb, on a collapsing arena |
| 17 | +5 mechanics of choice | Five mechanics chosen for mechanical identity; stealth is the natural first candidate (D44), the rest TBD |
| 18 | Free theme, in genre | Robot-AI-controlled tower; an embodied human with a brain interface hacks, traverses and fights (D22) |
| **19** | **Level-design document + blueprints** (level-design class) | A standalone design argument with blueprint imagery, on the first playable slice (D35), authored Markdown-first (D36) |
| **20** | **3D animation — 3 enemies, 1 boss, 8 actions** (animation class) | Three rigged, animated enemies; one is the animation-class boss; eight distinct actions split across them |

## Remaining milestones

**M5 — close the tower authoring draft.** Chloe reviews `EntryBlockout` in the Scene View, cable density
first; a density and silhouette pass on the three cable families follows, then a cross-band connector and
the tower-wide alert state (`systems/tower-authoring.md`, known gaps). Closes when the draft is accepted as
the base the slice is built on, walkable with the real motor.

**M6 — the pursuer goes into the slice.** A rigged, modified body with its five `.anim` clips, the post
marker, the console wired to `Shutdown()`, and the authored surfaces it may walk. Closes when the
encounter runs in the slice and Chloe has looked at it — the first time a human fights this body.

**M7 — re-baseline the remainder.** With a slice, an encounter and a measured density in hand, decide what
of rows 1–18 plus the two cross-class deliverables fits before the deadline, and in what order. The cut
list is decided here, not carried. The level-design document is scheduled at least a week before the
deadline because it needs a built level to argue for.

**Deadline — 2026-12-04.** Freeze, build both platforms, launch from a clean folder, publish the itch.io
page, and report coverage honestly: finished rows counted, unfinished rows named as unfinished. Nothing is
silently counted as covered.

The milestone boundaries are Chloe's to move. Each closes at her verdict, not at a green gate alone.
