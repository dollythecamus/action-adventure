# Design document — action-adventure

**Working title:** TBD · **Genre:** first-person action/adventure, linear with story and cutscenes
**Engine:** Unity 6000.6.3f1, URP · **Platform:** Windows and Linux desktop builds · **Players:** one

> **How this document works.** It states the design as it is. It is read as true: anything written
> here describes the game, and where another project file disagrees with this one, this one is the
> design and the other is out of date. It is edited in place — there is no revision history, no
> changelog, and no superseded text inside it. The reasoning, alternatives and dates behind a choice
> live in `docs/DECISIONS.md`; what is currently built lives in `docs/PROJECT_LEDGER.md`.
>
> A `TBD` is a slot with no decision yet. Grep `TBD` to find every one.

---

## 1. High concept

The player is a human inside a place run by machine intelligence, wired to it through an embodied
brain interface. The link is not a menu and not a cutscene: it is how the player reaches into the
world — opening sealed passages, disarming sentry machines, and turning the environment against the
things hunting her. Everything else is done with the body. She climbs, dashes, grapples and fights
her way through three zones toward the arenas where the machines keep their strongest bodies, and
the game ends in a finale that uses every verb she has learned.

The game is built movement-first. Traversal is the primary skill expression, the brain link is the
secondary one, and combat is what makes both of them dangerous to attempt. Story exists to give the
player somewhere to go and something to want; it is deliberately thin and it never gates a mechanic
behind a scene the player has to sit through.

## 2. Design pillars

1. **Movement is the argument.** Routes are solved with the body. Every level is read as a line the
   player can take through it, and the interesting question in a room is never "which door" but
   "which way up".
2. **The interface is a weapon.** The brain link is a physical, exposed act: stand still, hold the
   connection, accept the risk. It changes the rules of a room instead of adding a new UI panel.
3. **Nothing is written on the screen.** Every number the player needs lives in the world or on her
   body. If a readout can only work as an overlay, the readout is redesigned.
4. **Machines that read clearly.** Enemies telegraph, commit, break off and come back. A player who
   dies should always be able to say what she saw coming.

## 3. The player

### 3.1 Fantasy

An embodied human with an illegal-grade neural link, in a place she was not designed to survive. She
is not a soldier and does not shoot her way through: she moves better than the machines and, briefly
and dangerously, thinks with the building.

### 3.2 Camera and control

First person throughout, driven by Cinemachine virtual cameras. The default rig is a first-person
camera parented to the player body; arena and traversal moments may push a different virtual camera
for readability. Keyboard and mouse, through Unity's Input System.

| Input | Action |
|---|---|
| `WASD` / arrows | move; mouse look |
| `Space` | jump; at an authored wall it starts a climb, and once on the wall it is the wall jump |
| `Shift` | dash — horizontal, along the movement input |
| `Ctrl` (tap) | crouch on and off |
| `Ctrl` (hold) | prone when slow and standing still, a slide when fast or on a downhill slope |
| `Ctrl` / `Space` / `Shift` while prone | get up, and do that thing |
| `Q` (hold) | brain link to a console in reach |
| Left mouse | attack |

There is no sprint key. A sprint is what a dash leaves behind: the retained speed carries her until the
ground bleeds it away.

### 3.3 Movement set

Traversal is a set of motor states on one mover, not a pile of separate controllers. Every verb is
usable in the same body, and any two of them can chain.

| Verb | What it does | Role in a route |
|---|---|---|
| Walk / run | grounded locomotion | baseline; the thing dashes and jumps are measured against |
| Jump, double jump | vertical, refreshing in air | reach and recover |
| Prediction jump | jump aimed at where the player will be, not where she is | long, precise gaps |
| Impact | landing that damages or staggers what is under it | arriving as an attack |
| Walk / sprint / crouch / prone | speed and silhouette tiers of the same locomotion; crouch and prone change her capsule and her eye height, blended rather than snapped | how much room she takes; what a room can hear and see |
| Dash | short, bounded **horizontal** burst along the movement input; no lift, so it cannot gain height. It leaves her sprinting | the main "propel yourself" verb; the answer to a gap the jump cannot take. **Permanence undecided** |
| Sprint | the momentum a dash leaves, held until the ground slows her under the walking speed | the shape of "moving fast" — it is earned, never chosen |
| Slide | crouched momentum down a slope: gravity pulls, friction ends it; it ends when the control key is released or the speed falls below its stop threshold, and nothing else leaves it | speed with a cost — she is low, and steering is limited |
| Wall run | horizontal travel along a wall | crossing a face, chaining into a climb |
| Climb + mantle | ascend a climbable surface and top out onto it | vertical routes; must always end standing on something |
| Wall hang | hold position on a climbable face without ascending | pausing to read the room before committing |
| Wall jump | leave a wall face with an upward push | chaining faces; changing direction high up |
| Obstacle cross (vault) | carry momentum over waist-high geometry | keeping a line through the room instead of around it |
| Stealth | **a modifier, not a state**: movement tiers change what detects her | bypassing fights without spending them |
| Grapple hook | pull to a traversal point, an item, or an enemy | the only verb that reaches across a room |
| Climb/descend points | authored spots that connect two heights | structure the level designer controls |

The movement set is not finished. Feel is under test, and the numbers below are starting values, not
a design.

**Camera during movement.** Look authority is authored per state rather than globally free:

| State | Yaw | Pitch |
|---|---|---|
| Locomotion, air, dash | free | free |
| Climb | free | clamped to ±35°, with a slight roll into the wall |
| Mantle | a scripted arc with a small clamped drift | clamped |
| Wall hang | ±20° | clamped |
| Prone | free | clamped |

The mantle is the one moment she does not fully own the camera: the arc ends looking where she will be
standing, because the disorientation of arriving somewhere unknown is worse than losing half a second of
control.

**Field of view.** Base 75°, raised while moving fast (sprint and dash 82°, climb 78°) and lowered when
prone (72°), blended rather than snapped. FOV is feedback here, not decoration: it is how speed and
posture are felt without a HUD.

**Body in view.** Hands and forearms are always visible, legs when she looks down, and a placeholder body
carries the silhouette. Movement states drive that rig — stride from speed, lean from sprint, arms
reaching while climbing, both arms back during a dash — so the player can read her own movement without
looking at an instrument. Camera shake marks landing, dash and the end of a mantle. A slight head bob
marks walking, scaled by speed.
The numbers live in one profile asset; they are tuning, not design.

### 3.4 Combat set

Three weapon families, one at a time, all first-person:

- **Melee** — short range, no ammunition, the answer to an enemy that has already closed.
- **Ranged** — a projectile with travel time, for keeping a machine at a distance.
- **Magic** — a charged spell; the charge itself is visible on the player's hand/weapon, which is how
  the player reads her own resource without a HUD.

Exact weapon identities, switching rule, ammo model and damage economy: TBD.

### 3.5 Health, death, respawn

The player has health, takes damage from contact with machines and from their attacks, and respawns
at the last checkpoint after a short delay. Health is displayed on the body or equipment, never as a
screen bar. Death costs position, not progress: a zone is re-entered at its checkpoint with the
world state intact.

### 3.6 Brain link (hacking)

Standing in reach of a console, the player holds `Q` and the link resolves over about a second and a
half. While linking she is stationary and vulnerable — that is the whole cost of the mechanic. A
completed link changes the room: a security door lifts, and the sentries wired to that console go
dark. One console, several visible consequences, so the player learns to look for what a system is
connected to before touching it.

Content that the link can act on beyond doors and sentries: TBD.

## 4. Core loop

**Moment to moment:** read the room → take a line through it with the body → deal with what is
between her and the objective (fight it, avoid it, or turn it off) → link to a system that opens the
way → go deeper.

**Zone loop:** enter → be taught the one new verb or system this zone is built around → cross a
sequence that cannot be passed without it → reach the arena → beat the boss → the zone pays out
(a verb, an item, a passage) → next zone.

**Whole game:** diegetic start → three zones, each ending in an arena → endgame finale.

The loop rewards movement competence first, system knowledge second, combat third. A player who
fights well but moves badly is slower than one who moves well and picks her fights, and the levels
are built so that running past a fight is a legitimate solution that costs something.

## 5. Enemies

Two bodies, one brain. A single state machine (search, chase, attack, flee, return) runs both a melee
body and a ranged body; the difference is the attack strategy, the movement envelope and the body
itself. Three enemy characters carry the animation work; the sentry drone is the prototype body.

| State | Behavior |
|---|---|
| Search | sweeps its patrol/known area, unaware of the player |
| Chase | closes when the player is perceived and holds line of sight |
| Attack | commits to its attack strategy at its own range |
| Flee | breaks off when badly damaged or disarmed, and calls attention |
| Return | disengages to its post and resumes searching |

Enemy identities, the second and third bodies, perception model, group behaviour, and how the player
defeats each: TBD.

## 6. Bosses

Three boss fights, one per zone, each in its own arena placed at a different height in the map so the
fights are reached by different parts of the movement set. A boss is one brain plus a phase table:
phases change attack patterns, arena rules and traversal affordances rather than swapping to a new
script. Arenas are separate scenes so a fight can be iterated without touching the zone.

- **Arena boss 1** — TBD
- **Arena boss 2** — TBD
- **Arena boss 3** — TBD

One of the three is the animation showcase: full character and animation polish, and it carries the
most animated actions. The other two are built to satisfy the encounter requirement with deliberately
lower polish, and their arenas are simpler.

## 7. Puzzles and progression gates

A puzzle is an actuator wired to sources: a pressure plate, a socket that takes a key item, a grapple
target that must be reached, or a small ordered sequence. The actuator drives one outcome — a door
that opens, a bridge or lift that extends, or an item that is granted. Passages are the reward for
solving; items are the reward for exploring.

The link overlaps with puzzles but is not the same system: puzzles are solved with the world (weight,
reach, order), the link is solved by standing still and accepting exposure. Puzzle content per zone,
and which puzzles require which traversal verb: TBD.

## 8. World structure

Three zones and three arenas, in one continuous line. Each zone is a different height and a different
machine district; the player moves upward through the game and the endgame happens at the top.

| Beat | Content | Teaches |
|---|---|---|
| Boot | flow controller only; nothing playable | — |
| Zone 1 — Entry | playable tutorial; diegetic start terminal | movement, first weapon, the link |
| Zone 2 — Approach | puzzle/gate sequences, melee and ranged gauntlet | grappling, systems, fighting two bodies |
| Arena 1 | first boss | — |
| Zone 3 — Depths | the zone that requires the full movement set | chaining verbs, vertical routes |
| Arena 2 | second boss | — |
| Zone 4 — Spire | the last approach; hardest traversal | precision |
| Arena 3 | third boss (animation showcase) | — |
| Endgame | finale | everything |

Zone themes, layouts, the level the level-design document argues for, and the map's actual geometry:
TBD.

## 9. Narrative

**Premise.** A place controlled by robot intelligence. A human with an embodied brain interface goes
into it, hacks its systems, and defeats the machines that hold it.

**Cast.** Every character is presented as a woman, machines included. The player character is
embodied and on site; she is not an uploaded mind and does not switch bodies.

**Tone.** Cold infrastructure with a warm body in it. Machines are not evil; they are uninterested.
Anything the player kills was doing a job.

**Delivery.** Linear, with cutscenes (Timeline sequences driven by the flow controller) at zone
transitions, before arenas and at the ending, and dialogue through a data-driven runner with speaker
swaps and story flags.

**Subtext.** Earlier ideas — human/machine coexistence as separate and non-competing, body-and-wire
imagery, machine bodies with their own settlements and unclear goals — exist as atmosphere and
visual suggestion only. Nothing in the game requires the player to know them.

Protagonist identity and motive, the machine intelligence's goal, dialogue content, cutscene
content, and the ending: TBD.

## 10. Interface — diegetic and spatial only

There is no screen-space HUD. The pause/options screen is the only conventional UI in the game.

| Readout | Where it lives |
|---|---|
| Player health | on the body or the equipment, seen by looking down or at the weapon |
| Weapon charge / ammunition | on the weapon or the hand |
| Objective | an in-world marker at the place the objective is |
| Interaction prompt | on the object itself, in the world |
| Console state and link progress | on the console: a world-space label and a ring that fills |
| Save | an in-world shrine the player uses |
| Start | an in-world terminal that boots the run |
| Dialogue | spatial, attached to the speaker or the object speaking |

Objective phrasing, prompt copy, the shrine's look and the style of the world-space labels: TBD.

## 11. Art direction

Low poly, faceted, above blockout quality — never Minecraft or Roblox, voxel sources acceptable.
One coherent kit family as the base (Quaternius), with a procedural identity layer on top: VFX and
shaders, some procedural geometry and animated visuals. No photoreal attempts; materials are faceted
or PBR-lite, and the palette is driven by the lighting.

Lighting is coherent with each zone: a URP volume profile for fog, ambient occlusion, bloom, tone
mapping and skybox, baked or mixed lights per zone, and occlusion culling baked per scene. Particles
and VFX are part of the identity, not decoration added last.

Which Quaternius pack and version, the procedural visual language (shape family, palette, shader
look), and the player character's design: TBD.

## 12. Animation

Everything that moves in the fiction is animated: rigged characters, tweened diegetic UI, moving
props and gates.

Three enemy characters are rigged and animated, one of them a boss, carrying eight distinct animated
actions between them and no fewer than eight total.

| Character | Animated actions |
|---|---|
| Enemy 1 (boss) | TBD |
| Enemy 2 | TBD |
| Enemy 3 | TBD |

## 13. Audio

TBD — music direction, the machines' voices, and whether the brain link gets a sound of its own.

## 14. Technical design

- **Engine and pipeline.** Unity 6000.6.3f1, URP with the PC renderer asset, Input System,
  Cinemachine (3.x API), Timeline, ProBuilder for blockout, AI Navigation.
- **Code.** C# in a single assembly, one responsibility per file, no file copied from another
  project.
- **One mechanism, several variants.** An enemy is a brain plus an attack strategy; a boss is a brain
  plus a phase table; a weapon is a base plus a firing strategy; a puzzle is an actuator plus a source.
  Variants are data and strategies, not copies of a script.
- **Data over hardcode.** Stats, waves, dialogue, tutorial steps, phase thresholds and UI strings are
  ScriptableObjects and string assets, never prefabs and never constants in code. Every tunable
  definition is exposed to one design surface window, so numbers and copy are changed in one place.
- **Save.** One versioned save file written by an in-world shrine; story flags and zone state are what
  it stores.
- **Builds.** Windows and Linux x86_64, distributed through an itch.io page with cover, screenshots
  and both builds.

## 15. Starting values

Numbers that exist today, as starting points for feel passes. None of them is a design decision.

| Value | Starting number |
|---|---|
| Walk speed | 5 m/s, ground acceleration 24 m/s² |
| Jump height | 1.4 m; gravity −22 m/s² |
| Look sensitivity | 0.08 |
| Climb speed | 3.2 m/s; wall reach 1.05 m; mantle 0.3 s, rise ≤ 1.55 m |
| Dash | 20 m/s for 0.18 s, cooldown 0.45 s, one air dash refreshed on ground, 0.32 of speed kept on exit |
| Player health | 100, respawn delay 1.2 s |
| Attack (prototype) | 14 damage, 0.28 s cooldown, 16 m range |
| Sentry drone | patrol 1.7 m/s, chase 2.9 m/s, sight 14 m, contact 1.5 m for 12 damage |
| Brain link | reach 3.2 m, 1.6 s to complete |

## 16. Content inventory

What the game ships with, and the shape of the deliverable.

- Three zones plus a tutorial zone, three boss arenas and an endgame finale.
- Three bosses, one polished as the animation showcase.
- Three rigged, animated enemy characters (one of them a boss) with eight distinct actions.
- Melee, ranged and magic weapon families; the full traversal set in §3.3.
- Five additional mechanics chosen for mechanical identity. TBD — which five.
- Diegetic start, diegetic save, diegetic and spatial UI only.
- Windows and Linux builds, an itch.io page, this document, and a level-design document arguing for
  one level with blueprints.

---

## Appendix A — Requirement coverage

Every required item and where the design answers it. This appendix is an index, not a second design
document; if a row and a section disagree, the section is the design.

| # | Required | Designed in |
|---|---|---|
| 1 | Linear game with story and cutscenes | §4, §8, §9 |
| 2 | Character dialogue | §9, §10 |
| 3 | Playable tutorial | §8 (Zone 1) |
| 4 | First-person camera; melee, ranged, magic | §3.2, §3.4 |
| 5 | Ranged/melee enemies with an FSM | §5 |
| 6 | Three boss fights in arenas across the map | §6, §8 |
| 7 | Puzzles that open passages and grant items | §7 |
| 8 | Diegetic and spatial interfaces only | §10 |
| 9 | Characters, UI and scenery all animated | §12 |
| 10 | Coherent core loop | §4 |
| 11 | Low poly, above Minecraft level | §11 |
| 12 | Coherent lighting, fog, AO, occlusion culling, post, skybox | §11 |
| 13 | Cinemachine, shaders, particles | §3.2, §11 |
| 14 | Wall run, double jump, prediction jump, impact, dash, grapple, climb/descend points | §3.3 |
| 15 | Diegetic start and save | §10 |
| 16 | An epic endgame | §4, §8, §9 |
| 17 | Five mechanics of the student's choice | §16 |
| 18 | Free theme, in genre | §1, §9 |
| 19 | Level-design document with blueprints | §8, §16 |
| 20 | Three animated 3D enemies, one a boss, eight actions | §12 |
