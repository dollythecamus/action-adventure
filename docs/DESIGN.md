# Design document — action-adventure

**Working title:** TBD · **Genre:** first-person action/adventure, linear with story and cutscenes
**Engine:** Unity, URP (`ProjectSettings/ProjectVersion.txt`) · **Platform:** Windows and Linux desktop builds · **Players:** one

> **How this document works.** It states the design as it is. It is read as true: anything written
> here describes the game, and where another project file disagrees with this one, this one is the
> design and the other is out of date. It is edited in place — there is no revision history, no
> changelog, and no superseded text inside it. The reasoning behind a choice lives in
> [DECISIONS.md](DECISIONS.md); what is built and verified lives in [STATE.md](STATE.md).
>
> A `TBD` is a slot with no decision yet. Grep `TBD` to find every one.

---

## 1. High concept

The player is a human inside a vast tower run by machine intelligence, wired to it through an embodied
brain interface. The tower's interior is the world: it narrows toward the bottom and widens as it rises,
opening a huge central volume where the player can look up, down and across to the opposite inner walls.
The link is not a menu and not a cutscene: it is how the player reaches into the world — opening sealed
passages, disarming sentry machines, and turning the environment against the things hunting her.
Everything else is done with the body. She climbs, dashes, grapples and fights upward through dense,
varied terrace districts toward the tower-top objective and the arenas where the machines keep their
strongest bodies. The ending breaks the tower apart; the final boss is fought in the resulting ruins.

The game is built movement-first. Traversal and stealth are the primary skill expression, the brain link is
the secondary one, and **combat is a cost**: it is how a room becomes dangerous when she is caught, never a
reward, never a ladder to climb, and it pays nothing but the removal of one immediate threat. Story exists to give the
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
| Dash | short, bounded **horizontal** burst along the movement input; no lift, so it cannot gain height. It leaves her sprinting | the main "propel yourself" verb; the answer to a gap the jump cannot take. **Permanence: TBD** |
| Sprint | the momentum a dash leaves, held until the ground slows her under the walking speed | the shape of "moving fast" — it is earned, never chosen |
| Slide | crouched momentum down a slope: gravity pulls, friction ends it; it ends when the control key is released or the speed falls below its stop threshold, and nothing else leaves it | speed with a cost — she is low, and steering is limited |
| Wall run | horizontal travel along a wall | crossing a face, chaining into a climb |
| Climb + mantle | ascend a climbable surface and top out onto it | vertical routes; must always end standing on something |
| Wall hang | hold position on a climbable face without ascending | pausing to read the room before committing |
| Wall jump | leave a wall face with an upward push | chaining faces; changing direction high up |
| Obstacle cross (vault) | carry momentum over waist-high geometry | keeping a line through the room instead of around it |
| Stealth | **the loop's spine, not a modifier**: movement tiers change what detects her, and not being detected is the point | bypassing fights without spending them |
| Grapple hook | pull to a traversal point, an item, or an enemy | the only verb that reaches across a room |
| Climb/descend points | authored spots that connect two heights | structure the level designer controls |

The movement set is not finished. Feel is under test, and the profile's values are starting points, not
a design.

**Camera during movement.** Look authority is authored per state rather than globally free:

| State | Yaw | Pitch |
|---|---|---|
| Locomotion, air, dash | free | free |
| Climb | free | clamped to `MovementProfile.climbPitchLimit`, with a slight roll into the wall (`climbRollDegrees`) |
| Mantle | a scripted arc with a small clamped drift (`mantleDriftDegrees`) | clamped, ending at `mantleEndPitch` within `mantlePitchBudget` |
| Wall hang | `hangYawLimit` | clamped |
| Prone | free | clamped to `pronePitchLimit` |

The mantle is the one moment she does not fully own the camera: the arc ends looking where she will be
standing, because the disorientation of arriving somewhere unknown is worse than losing half a second of
control.

**Field of view.** `FeedbackProfile.baseFov` at rest, raised while moving fast (`sprintFov`, `dashFov`,
`climbFov`) and lowered when prone (`proneFov`), blended over `fovBlendTime` rather than snapped. FOV is
feedback here, not decoration: it is how speed and posture are felt without a HUD.

**Body in view.** Hands and forearms are always visible, legs when she looks down, and a placeholder body
carries the silhouette. Movement states drive that rig — stride from speed, lean from sprint, arms
reaching while climbing, both arms back during a dash — so the player can read her own movement without
looking at an instrument. Camera shake marks landing, dash and the end of a mantle. A slight head bob
marks walking, scaled by speed.
The numbers live in one profile asset; they are tuning, not design. How the states are wired, which input can cause
which transition, and where each number is read: §3.7.

### 3.4 Combat set

Combat is deliberately thin. Three weapon families exist because the assignment requires them and because the
boss arenas are built on them; in the traversal districts a weapon is a last resort with a price, not a loop.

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

Standing in reach of a console, the player holds `Q` and the link resolves over the console's hold time.
While linking she is meant to be stationary and vulnerable — that is the whole cost of the mechanic.
A completed link changes the room: a security door lifts, and the sentries wired to that console go
dark. One console, several visible consequences, so the player learns to look for what a system is
connected to before touching it.

Content that the link can act on beyond doors and sentries: TBD.

### 3.7 Movement schema — one motor, one state at a time

The movement is a state machine on one mover, not a pile of controllers. This is how it is wired.

| Piece | Owns |
|---|---|
| `MotorInput` | one immutable snapshot per frame: movement vector, look delta, press edges, holds, and the control-key hold clock |
| `MotorContext` | the shared substrate: planar and vertical velocity, the grounded flag, cooldowns, dash charges, the stance tier, the body pose, the camera policy, the active authored mantle point, the transition timers |
| `PlayerMotor` | the state machine: ticks the single active state and defers every transition to the end of the frame, so no state is ever ticked after it has left |
| `IMotorState` | one object per verb, three calls: `Enter`, `Tick`, `Exit` |
| `PlayerCameraRig` | the only writer of camera rotation, eye height, field of view, roll and shake |
| `MotorFeedback` | motor events into shake and FOV kicks; it never touches movement |
| `MotorDebugHud` | a read-only corner panel: state, stance tier, horizontal speed, ground, last assisted jump |

**Speed has one source.** Planar speed lives in `PlanarVelocity` for every state, and `HorizontalSpeed` is its
magnitude. The readout, the slide's entry test and the body pose all read that one number, and a state that moves her
writes it — including the dash, whose burst is `dashSpeed` for `dashDuration`.

**The eight states.**

| State | Verb | Enters from | Leaves to |
|---|---|---|---|
| Locomotion | ground movement in four stance tiers | touchdown, slide exit, dash exit, mantle end | Air, Dash, Climb, Slide |
| Air | fall, air control, airborne entries | a jump, lost ground, a dash in the air, a wall jump | Locomotion, Dash, Climb, Mantle |
| Dash | bounded horizontal burst | Locomotion, Air while a charge remains | Locomotion with a sprint, or Air |
| Climb | ascend an authored face | the ground or the air, holding jump at that face | Mantle at the top-out, WallHang when idle, WallJump, Air |
| WallHang | hold on a face | a climb with no vertical input | Climb, WallJump, Air |
| WallJump | push off a face | jump while climbing or hanging | Air after the lock time |
| Mantle | committed top-out onto the ledge | a climb's top-out, an airborne grab inside the window | Locomotion |
| Slide | crouched momentum down a slope | Locomotion when fast or steep, from an edge press or a request held in the air | Locomotion |

**What each input can cause.**

| Input | Grounded | Airborne | On an authored face |
|---|---|---|---|
| Move | direction at the stance's speed; a sprint is steered, never accelerated | steered at the air acceleration while held; momentum is not bled off | up and down the face, sideways within its width |
| Jump | jump; at a face in reach and facing it, a climb instead | grab the face (climb, or mantle if inside the exit's grab band); otherwise a jump inside the grace, or a jump request held for the landing | wall jump |
| Dash | horizontal burst along the input, or along the camera's flattened forward with no input | the same, spending an air charge | nothing |
| Control key | tap crouches, holding past the threshold goes prone; at or above the slide's entry speed, or on a steep slope, a slide instead | drops a climb or a hang; arms a slide request for the landing | drop straight down |

**The grace at the edges of a transition.** Three windows, all on one clock the motor itself keeps, all in the
movement profile:

- **Coyote time** (`coyoteTime`): after the ground flag drops, a jump still fires for one short window. This is why a
  step off a ledge, or a frame on a slope where the character controller reports no ground, does not swallow the press.
- **Landing slide** (`slideLandBuffer`): the control key held in the air while above the slide's entry speed arms a
  slide, which starts on touchdown.
- **Buffered jump** (`jumpBufferTime`): a jump pressed in the air fires on the touchdown frame instead of being dropped.

Four rules make them safe rather than free: every grounded frame refills the window; a jump spends it, so one
leave-ground is worth exactly one jump and the grace can never become a double jump; entering a dash, climb, hang or
mantle spends it; and the air-dash charge is refreshed only by real ground, never by the grace. None of the three windows
can end a slide — a slide ends when the control key is released or the speed falls under its stop threshold.

**Stances.** Locomotion carries four tiers. Walk and sprint share the standing capsule; crouch and prone shrink both the
capsule and the eye (`standHeight`, `crouchHeight`, `proneHeight`, `eyeStand`, `eyeCrouch`, `eyeProne`). Shrinking is
instant, growing is blended (`stanceBlendTime`) and refused while standing room is blocked, and the capsule
height and the eye height are always read from the same tier value, so the collider and the camera cannot disagree.

**Climbing exists only where a level authored it.** A mantle point on the wall geometry declares the face, the height
band a grab is legal from, the reach and where she ends up. No point means no climb, and nothing in the motor raycasts for
a ledge or ranks one surface over another.

**The numbers.** `MovementProfile` holds every movement and camera number, `FeedbackProfile` every field-of-view, bob and
shake value; their Inspectors are the tuning sheet, grouped by system with each field's unit and effect. §15 lists the
assets.

## 4. Core loop

**Moment to moment:** read the room → find what is watching it → take a line through it with the body that the
machines never see → when a threat blocks the only line, remove it, slip it, or turn it off → link to a system
that opens the way → go deeper. Combat is the fourth resort in that sentence, not the second sentence.

**Zone loop:** enter → be taught the one new verb or system this zone is built around → cross a
sequence that calls for it → reach an arena when one is scheduled → beat the boss → the zone pays out
(a verb, an item, a passage) → next zone.

**Whole game:** diegetic start → ascend through the tower's dense terrace districts, punctuated by
three boss arenas → cinematic destruction and tower break → final boss in the ruins.

**The loop rewards movement and reading a room's machines, and it never rewards combat.** A fight is entered
to clear one immediate threat off a line she needs, it pays nothing, and it is the riskiest thing she can
choose: a player who fights well but moves and reads badly is slower than one who never has to fight at all.
Levels are built so that slipping past a machine is the good solution and the cost it carries is time and
exposure, not health.

The three boss arenas are the exception and the whole of the game's mandatory combat. Nothing else forces a
fight, so the melee, ranged and magic families and every bit of combat depth live there, and the traversal
districts stay about movement, stealth and the link. Stealth is therefore not a modifier here: reading what can
see her, and moving so that nothing does, is the spine the loop is built on.

## 5. Enemies

Two bodies, one brain. A single state machine (search, chase, attack, flee, return) runs both a melee
body and a ranged body; the difference is the attack strategy, the movement envelope and the body
itself. The first playable slice's initial encounter uses one melee pursuer. The sentry drone remains
the prototype body for broader enemy work. Three enemy characters carry the animation work.

**An enemy is an obstacle, not a prize.** In a traversal district it is something standing on a line she needs:
what it costs is the risk of being seen, of being caught in the open, and of having to spend an exchange on it.
It drops nothing, awards nothing and gates nothing. So each body's design is judged on two questions — *can
she read what it is about to do from across the room*, and *how many ways past it does the room offer* — and
perception is the system that decides whether a district becomes a fight at all.

| State | Behavior |
|---|---|
| Search | sweeps its patrol/known area, unaware of the player |
| Chase | closes when the player is perceived and holds line of sight |
| Attack | commits to its attack strategy at its own range |
| Flee | breaks off when badly damaged or disarmed, and calls attention |
| Return | disengages to its post and resumes searching |

The initial pursuer is the radial five-leg body in §5.1, and how the player defeats it is settled there. The
other enemy bodies, perception model, group behaviour and each one's counter: TBD.

### 5.1 The radial five-leg pursuer

Five legs attach radially to one core module. Each leg has a pivot at the core and two joints further out,
ending in a claw or a foot. Three of the five limbs carry a melee claw; the other two are only feet. It stands
at `PursuerProfile.standHeight` with all five feet level, and it rears to `rearHeight` to strike.

**No front to protect.** The armed limbs are spread around the body and its face is a single core light rather
than a side of the body, so flanking it buys nothing. What the player reads instead is which limb is winding
up.

**The legs drive the body, never the reverse.** Every foot is an IK target on a walkable surface, the gait
keeps four feet planted while the others move, and the core's position and orientation are solved from the
feet that are down. Standing among obstacles it tilts and settles into them instead of fighting the geometry,
and that visible settle is how the player reads its effort. The core is never posed by hand and the rear-up is
not an animation override: the strike posture is the legs pushing the core up, so one rule holds on a floor, a
wall and a ceiling.

**It goes where its feet can hold.** Floors, walls, ceilings and the undersides of ledges, and it strikes from
whichever of them it is standing on. A strike is only legal when its arc can reach her, so it has to be on a
surface adjacent to her — which also puts it inside her own melee reach. Walls are how it arrives, repositions
and escapes, not a place she cannot answer it. Walkable surfaces are authored in the level, the same discipline
as climbing being gated on mantle-point data; nothing raycasts for a surface to walk.

**The telegraph is three layers.** The core light fixes on her, the body rears, the striking limb folds back.
The eye says it has noticed her, the rear says it has committed, the limb says where the arc comes from — and
because the armed limbs are spread, only the limb answers the last question. Arrival on a surface she cannot
follow is announced by the same light and by the sound of its feet, including from overhead.

**Two ways the first encounter ends.** A melee kill, or a console that shuts it down and drops the body. The
console is the answer for a player who cannot win the exchange — the link's stationary cost in front of a
machine that can arrive from above is the price of not fighting it.

**A slash is beaten by movement.** Its arc does not track her: the wind-up is the dodge window, and moving
during it makes the strike miss. An evaded slash is visibly spent — the limb carries on into nothing — so she
can tell she escaped it. The wind-up duration is the fight's dominant number and starts generous.

**Badly damaged, it leaves the floor and waits.** The flee state is vertical: it climbs onto a wall or the
ceiling, out of her reach, and returns when she disengages. When it retreats it visibly gives up the room, so
the retreat reads as a release rather than a stall — which matters, because leaving is a legitimate end to this
encounter.

Its health, speed envelope, damage, wind-up duration, strike arc and reach, and the console's placement: TBD.

**The body is being modified.** The version built for the arena is the shape the mechanics were proved on, not the
final asset. Its look and construction change with the tower's real geometry and with its move to authored
animation (§12), and the modification's content is TBD — proportions, plating, how the limbs read at play
distance, and whether the silhouette survives being seen from below, from above and across a terrace.

## 6. Bosses

Three boss fights, each in its own arena at a different height in the tower, so the fights are reached
by different parts of the movement set. A boss is one brain plus a phase table: phases change attack
patterns, arena rules and traversal affordances rather than swapping to a new script. Arenas are separate
scenes so a fight can be iterated without touching the zone. During the ending, a cinematic sequence
destroys structures and breaks the tower; the final boss is fought amid the resulting ruins.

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

The tower should look and feel like a colossal megastructure, with a radius that grows toward the top.
The full-height showcase experiment is too short as a scale reference; the eventual height is TBD. Its open central volume is a major
orientation space: from within, the player can look up and down and see across to the opposite inner
walls. Large, distinct landmark structures are visible from all sides across the open interior. The
objective is at the top of the tower; what it is: TBD.

**Inside a district, the space is corridors, not halls.** The player moves through narrow hallways whose
working width is the catalog's corridor port width (`ValidationCatalog.asset`) — that turn, fork and double back, with
stretches that read as maze before they read as route. Corridor widths and heights change; a lowered ceiling over one
stretch changes the space without changing the plan. The geometry is broken by alternates — recesses, alcoves, floor
openings, ceiling cavities — and these are where the hiding happens: a crevice deep enough to stand in, close enough to
the walking line that stepping into it is the obvious move, and dark enough that what else might be inside it is
unknown. Hiding is therefore a property of the level's construction, not a prop placed in a room.

The player ascends through dense, varied terrace districts built along the inner walls. These are not
continuous curved walkways, nor a sparse chain of destinations joined by an obvious route. Each
district contains a dense arrangement of spaces and connections. Wider upper bands need more pockets
and connections to keep that density: do not stretch the lower band's piece count over a larger wall.
The route onward is discovered among
them. Openings and rooms that lead into the walls provide secondary paths. The terraces vary in their
spatial character and layout. At major landmark points, some terraces and routes reach outward from
the wall into the central volume, making those structures memorable destinations and cross-tower
references. They also serve as long-range breadcrumbs: looking back at landmarks already passed and
forward to those still ahead lets the player read her progression and extrapolate the next part of the
route. The main progression rises toward the top, while the local paths between districts remain
exploratory.

| Beat | Content | Teaches |
|---|---|---|
| Boot | flow controller only; nothing playable | — |
| Zone 1 — Entry | playable tutorial in the lower-tower entry / first terrace district; rise through dense terrace pockets toward a landmark visible ahead; diegetic start terminal; initial encounter: one melee pursuer | movement, first weapon, the link |
| Zone 2 — Approach | puzzle/gate sequences, melee and ranged gauntlet | grappling, systems, fighting two bodies |
| Arena 1 | first boss | — |
| Zone 3 — Depths | the zone that requires the full movement set | chaining verbs, vertical routes |
| Arena 2 | second boss | — |
| Zone 4 — Spire | the last approach; hardest traversal | precision |
| Endgame | cinematic sequence destroys structures and breaks the tower | everything |
| Arena 3 | third/final boss, fought amid the tower's resulting ruins | — |

The first slice's exact pocket geometry and connections, landmark identity and placement, and the layouts
of other terrace districts: TBD.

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
| **Being hunted** | **the structure itself** — the wall base brightens red as enemies search; on confirmed pursuit, all building lights and emissives switch to red, with three streaks and a pulse. It reports threat without acting on the player. See §11, rule 2. |
| Dialogue | spatial, attached to the speaker or the object speaking |

Objective phrasing, prompt copy, the shrine's look and the style of the world-space labels: TBD.

## 11. Art direction

Low poly, faceted, above blockout quality — never Minecraft or Roblox, voxel sources acceptable.
One coherent kit family as the base (Quaternius), with a procedural identity layer on top: VFX and
shaders, some procedural geometry and animated visuals. No photoreal attempts; materials are faceted
or PBR-lite, and the palette is driven by the lighting.

**Rule 1 — the structure is infrastructure nobody explains.** Power is carried by the structure itself:
trays and conduit brackets bolted to the walls, runs along the ceilings, and spans between adjacent walls
that sag across the corridor overhead. There are no free-standing poles anywhere — the building is the frame,
and a pole in a corridor would be an object standing in the way of the walk. The cables are tangled far past
the point of legibility: too many of them, at angles that never resolve into a circuit. Attachments hang off them — boxes, clamps, canisters, things
with no name — and their purpose is never given and never needed. A player who looks longer does not learn
what they do; she learns only that they do *something*, and stops asking. This is the tower's character
and it is also the cheapest density there is: mechanism is authored as things that serve a purpose
off-screen, so the level is never decorated with explanation.

Consequence for the kit, stated as a rule: detail sits **out of the way** — overhead, at the edges beyond
the walkable line, and above head height — and every piece of it is doing something. Nothing may be labelled,
diagrammed or made symmetric enough to imply a system the player could finish: no signage that names a
machine, no clean cable path, no box whose contents are visible. But **doing nothing is not an option either**:
a ladder has to reach a hatch, crates have to sit under the panel someone brought them for, a spool has to
feed a tray. An object that could have been put anywhere reads as clutter however strange it is; an object
that is evidently in use reads as place. Density is settled: no more of it than a corridor carries now.

**Rule 2 — the structure is the interface.** The largest diegetic surface in the game is the building
itself, and it reports the stealth state at architectural scale. Calm: nothing but ambient work light.
Suspicion: the strip that runs along the bottom edge of every wall brightens toward red, across the whole
structure, not just the room she is in. Confirmed pursuit: every environmental light and emissive in the structure turns red, including the
ordinary work lights and their visible fixtures. The wall-base strip holds red, three streaks signal
certainty, and the red lights pulse. **What sells it is the change** from the accepted low work light
to red throughout the structure, not a few red accents left on top of normal lighting. No colored
work light remains at full alert; clearing alert restores the calm look. The architecture displays what
the structure already knows; it does not act on the player. That makes the alert lighting a load-bearing system rather than an effect, and it means
every wall piece carries an emissive base strip as part of its construction.

Lighting is coherent with each zone: a URP volume profile for fog, ambient occlusion, bloom, tone
mapping and skybox, baked or mixed lights per zone, and occlusion culling baked per scene. Particles
and VFX are part of the identity, not decoration added last. At night-saturated levels of darkness the
alert layer is the only strong colour, which is what makes it read from across the interior.

Dark structural mass (surface A) and low working light are the baseline for corridors and rooms. Keep
the approved cable density, but vary span, bend and loop silhouettes; every end and hanging object has
a real mount to the structure or its supported cable run. Exact Quaternius pack/version, final material
variants and the player character's design: TBD.

## 12. Animation

Everything that moves in the fiction is animated: rigged characters, tweened diegetic UI, moving
props and gates.

Three enemy characters are rigged and animated, one of them a boss, carrying eight distinct animated
actions between them and no fewer than eight total.

| Character | Animated actions |
|---|---|
| Enemy 1 (boss) | TBD |
| Enemy 2 — radial five-leg pursuer (§5.1) | blade swing, rear-up and wind-up, stagger, collapse on death, shutdown drop — authored `.anim` clips on a rigged body. Locomotion stays procedural (IK gait on solved feet): a radial five-leg gait over floors, walls and ceilings is not a clip set |
| Enemy 3 | TBD |

## 13. Audio

TBD — music direction, the machines' voices, and whether the brain link gets a sound of its own.

## 14. Technical design

Section assembly, cable attachments and fixture control are specified in the
[tower authoring system](systems/tower-authoring.md).

- **Engine and pipeline.** Unity (`ProjectSettings/ProjectVersion.txt`), URP with the PC renderer asset, Input System,
  Cinemachine (3.x API), Timeline, ProBuilder for blockout, AI Navigation. Package versions: `Packages/packages-lock.json`.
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

## 15. Where the numbers live

Every number in this design is a value in a data asset, and the asset is authoritative. Documents name
the field; they never quote the value, because the value moves and the document does not.

| Asset | Holds |
|---|---|
| `Assets/_Project/Data/MovementProfile.asset` | body and stance capsule and eye heights, the four locomotion speeds, ground and air acceleration, drag and steering, stance blend and prone hold, jump height and gravity, the three grace windows, the whole dash group, the whole slide group, climb, hang, mantle and wall-jump values, look sensitivity and the camera pitch limits. `MovementProfile.cs` is the sheet: grouped by system, each field with its unit and effect. |
| `Assets/_Project/Data/FeedbackProfile.asset` | field of view per context and its blend, the walk bob's frequency, amplitude, reference speed, exponent, lateral share and smoothing, landing and verb shake amplitudes, and the FOV kicks. |
| `Assets/_Project/Data/PursuerProfile.asset` | the pursuer's leg dimensions and stance heights, gait timing, travel, wind-up/swing/recover, reach, arc, damage, sight, engagement and flee distances, health, and the core-light colours and intensities. |
| `Assets/_Project/TowerAuthoring/Fixtures/ValidationCatalog.asset` | the section parts, their ports and port widths, sockets, and the fixtures each part carries. |
| `Assets/_Project/TowerAuthoring/Fixtures/CableSpan.asset`, `CableTrayBend.asset`, `CableReturnLoop.asset` | one cable family each: radius, sag, sampling, mount drop, lateral jitter, span limit and per-metre budget. |
| `Assets/_Project/TowerAuthoring/Fixtures/TowerAlertProfile.asset` | alert colour, calm and alert intensities per fixture category, the Search strip level, transition time, blink rate, pulse depth and phase alternation. |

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
