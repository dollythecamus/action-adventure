# State

What exists and is verified now, the one next action, the open questions and the debt in force. This
file is the only place status lives. Verification detail belongs to the milestone reviews it links; no
number from a probe belongs here.

Branch `motor-rewrite`, unmerged to `main` (the merge is Chloe's call).

## Built and verified

| System | State | Verified at |
|---|---|---|
| Motor | Eight states — locomotion (four tiers), air, dash, climb, mantle, wall hang, wall jump, slide — on one mover, with the authored-mantle contract, the stance clock and the three transition-grace windows. Accepted by Chloe: "i'm satisfied with the movement like this for now". Three defects she found in replay were fixed as defects, with the gate extended to cover them. | [M1](archive/M1-movement-2026-11-17/review.md) accepted; [M2](archive/M2-pursuer-2026-11-18/review.md) defects |
| Pursuer | Body, brain and slash attack in `01_PursuerArena`, on seven authored faces, with a procedural gait, the three-layer telegraph, the frozen strike arc and the vertical flee. Tuning profile asset and a debug rig. Not in a slice, not wired to a console, no clips. | [M2](archive/M2-pursuer-2026-11-18/review.md) |
| Tower authoring | One editor service for sections, cables and alert, with three recipe-built scenes (`ValidationSection`, `ServiceBend`, `EntryBlockout`), a versioned catalog, stable-ID bindings that survive rebuilds, three cable families with baked meshes, and a fail-closed validator. Two known gaps: cable density below the accepted study, and the alert held per section rather than tower-wide. | [M4](archive/M4-tower-authoring-2026-11-23/review.md) |
| Corridor look | The corridor/room study and the low working light are accepted as the visual baseline; the alert's red takeover is the built version of it. Reference only — not a scene to polish. | [M3](archive/M3-tower-look-2026-11-23/review.md) |
| Prototype slice | The hack console, security door, sentry and data spike still run inside the movement sandbox. Dormant, not under development. The link's stationary cost is not enforced by the code. | [M1](archive/M1-movement-2026-11-17/review.md); see [systems/prototype-slice.md](systems/prototype-slice.md) |

The three authoring scenes are authoring and validation scenes. `EntryBlockout` is a blockout draft with
markers: no player rig, no pursuer, no encounter, one band. Nothing in the project is a playable tower
level yet.

## Not built

Bosses and boss arenas · puzzles · save and diegetic start · dialogue and cutscenes · tutorial · wall run ·
vault · grapple · impact · prediction jump · double jump · diegetic UI · the perception/stealth model ·
`LEVEL_DESIGN.md` · the Quaternius import · `.anim` clips (the project has none).

## Next action

**Chloe reviews `EntryBlockout` in the editor** — open the scene clean and out of play mode, step the
palette's alert preview through Calm → Search → Pursuit, and judge the terrace, the cables and the red
takeover. The cable-density gap is the first look question, and the density pass follows her verdict on
it. Then the pursuer goes into the slice with its clips and its console wiring (M6,
[PLAN.md](PLAN.md)).

## Open questions

1. **Agent and human workflow** — how the two-mode split changes, now that the session's instruction
   comes per task rather than from a mode. Nothing is set yet: [RULES.md](RULES.md) carries the
   provisional position (Chloe decides per session; no workflow judgement deferred to the agent).
   Decide soon.
2. **Five optional mechanics** (row 17): which five, chosen for fun and mechanical identity? Stealth is
   the natural first candidate now that it is the loop's spine.
3. **Enemy roster and bosses:** the robot-enemy designs and behaviours, the three boss identities and
   their placement — and which of the three is the animation-class showcase (D23)?
4. **The cut:** what of rows 1–18 and the two cross-class deliverables fits before 2026-12-04, and in
   what order? Decided at M7 with a built slice in hand.
5. **Quaternius:** exact pack, version and asset scope.
6. **Design document language:** English, pt-BR, or both?
7. **The slice:** footprint, pocket count, whether the route rises through more than one band, and the
   landmark's identity and placement — what is visible ahead?
8. **The pursuer's modification:** proportions, plating, and whether the silhouette survives being seen
   from below, above and across a terrace.
9. **The rig and clips:** does the rig-and-clips step stay inside the slice budget, or move behind the
   graded level-design document?
10. **Level-design deliverable:** the class's rubric, required blueprint format and the eventual Notion
   submission.
11. **Stealth and perception:** sight, hearing by stance tier, memory and alerting others — and with it
    the hacking-link rework and the console's window inside the pursuer encounter.
12. **The loop's payoff:** combat pays nothing, so what is the player rewarded with — route, depth,
    information, access?
13. **Boss combat depth:** the three arenas are the only mandatory combat, so they carry melee, ranged
    and magic at depth. How much, and in what shape?
14. **Alert feel:** the pulse rate, the exact red, and whether the three streaks read as the intended
    signal. All in `TowerAlertProfile.asset`.
15. **Cable shape and density:** whether the three families read as different objects and whether their
    density and silhouette match the corridor she accepted.

## Live taste debt

Defaults taken in agent passes that no decision has confirmed or replaced. A human pass opens by clearing
this list. Values are in the assets named; none is quoted here.

| Area | Default in force | Needs |
|---|---|---|
| Project identity | working slug `action-adventure`, no title | Theme-derived name |
| Pursuer | every field in `PursuerProfile.asset` | She fights it once and moves them; the wind-up is the fight's dominant number |
| Pursuer audio | none; arrival is the core-light pulse | Audio direction (DESIGN §13 is TBD) |
| Walk bob rate | `FeedbackProfile.bobFrequency` | Her rate; anything faster reintroduces what she called high frequency |
| Movement leftovers | `mantlePitchBudget`, `lookSmoothing`, `climbStandoff`, `slideEyeHeight` in `MovementProfile.asset` | Her call on each; a zero is meaningful for the first two |
| Cables | the three `Cable*.asset` profiles | Her eye on density and silhouette against the accepted study |
| Alert | `TowerAlertProfile.asset` timings and intensities | Her verdict on the transition and pulse |
| Blockout | the route and marker placement in `entry-blockout.json` | Footprint, pocket count and landmark are hers |
| Service ledge | the room's mantle fixture and its local normal | Confirm the ledge reads as a ledge and the mantle is where she would try it |

The transition-grace values, the stance and camera numbers and the three movement defects' fixes left
this list when she accepted the movement.

## Working-tree debt

Not ours, not committed, left alone: modified `Assets/Settings/*`, `ProjectSettings/*` and the authoring
prefabs and scenes the open editor re-saved; untracked `Assets/Screenshots/tower-authoring/*` transition
frames and screenshots; the untracked `00_TowerInteriorExperiment` scene with its materials. They are
local editor output. Commit or revert them deliberately, never as part of a docs commit.
