# Decisions

Each entry is a decision that still governs the project: the choice, the reason in Chloe's words where
the reason was taste, and what it replaced. Nothing else belongs here — no dates, no revision
narration, no deliberation. Reasoning about what a build did lives in the system documents and the
milestone reviews; decisions D1–D21 are in `archive/superseded/decisions-1-21.md`.

Her wording is quoted verbatim, including its spelling.

---

## D22 — Mechanics-first action/adventure; keep narrative lean

**Choice.** The simplified premise is a place controlled by robot AI. The human player uses a brain interface to hack things and move through the level to defeat robot enemies. The design priority is a fun game with cool mechanics; do not let elaborate narrative construction constrain mechanics or gameplay features.

**Her wording (verbatim from chat).** "cutting scope of that narrative, still keep the ideas under the surface when we think of how to design the mechanics and gameplay features. but the narrative is simplified: it's a place controlled by robot AI, human with brain interface hacks stuff and moving in the level to defeat the robot enemies. not good to be too constrained by a narrative construction- it's not the part i'm most interested in creating. the point is to make a fun game with cool mechanics and focus on that"

**Replaces.** D4's coexistence spine, D6's human-built enemy-source constraint, D8–D10's researcher/observation objective and policy payoff, D19's observation-led core loop, and D20's requirement that five optional mechanics serve the safe-observation-channel plot.

## D23 — Two new cross-class requirements: level design + 3D animation, and the prioritization rule

**Two new assignments use this project as the final product.** The initial 18-row brief came from the **programming class**; two more assignments come from separate classes and must land in the same deliverable:

**a) Level design.** A design document arguing for a level, with blueprints. Deliverable: `docs/LEVEL_DESIGN.md` (or equivalent) plus blueprint imagery. This is a standalone graded artifact — it needs to be readable as a design argument, not only as engine data.

**b) 3D animation.** 3 enemy characters in 3D, 1 of them a boss, with 8 animated actions distributed across the three (the exact per-character split is open; must add up to 8 distinct animated actions total). All characters are enemies (not neutral NPCs), and at least one is a boss-tier character.

**Prioritization rule (hers, verbatim intent).** "Recommended and not diminishing to the result: to make other parts of the game (like the 2 other bosses in requirements) less polished / focused. Really prioritize the delivery of those specific requirements." Interpretation: the programming-class brief still requires three bosses total, but only the boss that counts toward the animation-class requirement gets full polish. The other two programming-class bosses should be built to satisfy the requirement with deliberately lower polish/scope so time concentrates on the animation-class characters and the level-design document.

**Replaces.** Nothing — the two assignments are new obligations on the same deliverable.

## D24 — After the first playtest: climb must top out, flight becomes a directional dash

**Her verdict (verbatim from chat).** "i played the sandbox. feels awkward and bad. climbing doesn't let the player actually go over and on top of the wall, and flying is not meant to be a freefly without limits. we can have a quick dash flight that goes in any direction so the player can propell themselves up. i'm still thinking what the movement is going to be set as."

**Choice.** Climb gains a **mantle** so it ends standing on the ledge. The free-fly toggle is **removed** and replaced by a **bounded directional dash**: a short burst along the look direction that can be aimed up to gain height, with one dash per airtime and a cooldown, after which gravity owns the player again.

**Her second instruction, same session (verbatim).** "let's keep testing but also developing more of the features. the awkward will be more filled out when there's stuff to do with all the planned mechanics."

**Replaces.** The free-fly toggle the comparison sandbox was built around. Its sustained flight was never a design choice — it was the thing being compared against climbing.

## D25 — Motor architecture: five answers after the second playtest

Asked after playtest 2, five questions batched, each with a recommendation and what it blocked. Her answers:

1. **Scope of this pass** — *(hybrid)* "Crouch/prone + walk/sprint tiers + wall hang + wall jump; climb/mantle rebuilt into the same motor; flight dash untouched." Every verb on her list gets a declared state; only these get tuned now.
2. **Camera policy** — "climb yaw free, pitch clamped, mantle allows for slight drift clamped while the short script plays." Not a full look lock on the mantle, and not free look either: a scripted arc with a small clamped drift.
3. **Dash** — "Dash along your movement input (horizontal), with Space adding the upward component; plus a world-space ground marker showing where the burst will put you." Looking up stops being how she goes up, which is the point: that was the cause of the disorientation.
4. **Climb and mantle pacing** — "Climb 4.2 m/s (from 3.2), mantle 0.5 s with a fast pull then a settle, reaching the ledge with momentum kept."
5. **In-view body** — "write the plans for hands + legs fully visible and building a placeholder body but don't implement it now. and considering in the controller architecture how the movement state has to animate the body rig."

**Choice.** The motor is rewritten as a state machine with one owner per concern (movement, camera, feedback) rather than extended branch by branch. Her explicit instruction is that the body rig is planned and not built this pass; the seam it needs — every state publishing a pose block and the four movement events — is what does get built, because retrofitting it later means reopening the motor.

**Replaces.** `SandboxMovementController`'s single `Update` with a chain of `if`s over private fields, which multiplied branches per verb and had no single owner of camera authority, FOV or feedback.

## D26 — Mantle affordances authored at the level

Her proposal, unprompted after reading the runtime mantle contract: "it would be better even for level design and the feedback problems we have to actually have it deffined at the level where the player can mantle in relation to a wall- this would be another architecture change and allows more options for the level design and movement. so the mantle contract test wouldn't depend on where the player is looking ever, or checking clearence for the surface, those things were already designed at the level." Then, asked how it is authored in the editor, three answers:

1. **Authoring unit** — "Per-ledge `MantlePoint` volume with an authored exit transform." A prefab kit can be built on top later; the per-ledge volume is the primitive.
2. **Gating** — "Only walls carrying mantle data are climbable — no data means no climb, so a wall can never be climbed into a top that has no exit." This deletes the failure class she hit in playtest 2 rather than guarding against it.
3. **Tooling** — "All three: gizmos, the click-to-place tool, and the validator that reports bad exits and climbable walls with no point."

**Choice.** The mantle target is authored data. The runtime ledge probe, the highest-surface rule, the ray fan and the clearance test are deleted, and look direction cannot participate. The validator becomes the place where "the level already designed it correctly" is *checked*.

**Replaces.** The runtime mantle contract: an emergent grab found by raycasts, with the highest walkable surface winning.

## D27 — The movement feel pass: her eight decisions

She played the movement build and answered with a change list instead of verdicts.

| # | Decision | Her words (verbatim) | Replaces |
|---|---|---|---|
| D27.1 | **The key map**: `Space` jump, hold `Space` at a wall to climb, `Space` while climbing = wall jump, `Shift` dash, `Ctrl` tap = crouch, `Ctrl` hold = prone | "the keybinds are awkward. i'll tell you my prefered keybinds instead of what is defined now…" | `E` climb, `F` dash, `C` crouch, `Ctrl` prone, `Shift` sprint |
| D27.2 | **No sprint key** — sprint is entered after a dash and held until speed falls under an absolute threshold | "notice no keybind to sprint defined, so changes to sprinting and velocities: after dashing, enter sprint until velocity is below some absolute threshold" | a `Shift` tier maintained while held |
| D27.3 | **Dash is horizontal only, along the movement input** | "change dash to only horizontal in the direction of input, dash won't get vertical, better for controlling within direction of movement with gravity, better legibility without any landing indicator" | any-direction dash with `Space` lift and a straight-up no-input burst |
| D27.4 | **The landing marker is scrapped** | "landing indicator itself is confusing, not accurate. prefer to scrap it" | the world-space ring built to answer playtest 2's "don't know where i'm landing" |
| D27.5 | **Every speed +30 %** (walk was "dragging") | "walk speed still feels too slow, feels dragging, increase some 30% … actually increase by some 30% all other speeds too, and dash speed" | the pre-pass speed set |
| D27.6 | **Blended stance transitions** | "sudden change to the camera height when going into crouching or prone feels bad, prefer to add slight transitions between modes of movement" | capsule and eye height written in one frame |
| D27.7 | **Mantle lands at her own column**, not a fixed authored point | "prefer to mantle toward a position above the wall but in the same relative position (horizontally at the wall) as when the player started climbing and got to the mantle threshold" | D26's "ends exactly at the authored exit" for the lateral coordinate; height and inset stay authored |
| D27.8 | **A new movement mode: crouch slide** | "crouch slide, hold cntrl while sprinting or above a certain velocity treshold, or going at an angle downhill, sliding downhill, keeping momentum forward until friction with the floor lowers the velocity. jump or walk or dash or stop holding cntrl to stop sliding" | nothing — a new state |

**Her verdicts on what was built:** "climbing: ok 50%"; "climb->mantle reads as one move ok"; "the added wall, green-cyan colored climbs and mantles ok". The 50 % is why the pass keeps the climb/mantle scaffolding and changes the key, the band and the destination rather than rebuilding it.

**The five clauses that could not be built two ways** — asked as one form, all answered the same session:

| # | Clause | Her answer (verbatim) |
|---|---|---|
| Q‑A | `Space`'s three jobs | "Climb latches: Space at the wall starts it, releasing keeps you on it, a fresh Space press wall-jumps, Ctrl drops straight down" |
| Q‑B | `Ctrl` hold = prone vs slide | "Hold Ctrl: fast or on a downhill slope → slide; slow and flat → prone after 0.22 s; releasing mid-slide ends it into crouch/walk" |
| Q‑C | No-input dash direction | "Toward the camera's forward, ignoring body yaw" |
| Q‑D | Which moment fixes the mantle column | "The top-out threshold — where you are on the wall at the moment the mantle starts" |
| Q‑E | Bands must reach the wall's floor? | "No — keep the bands as they are; a high wall is grabbed from a jump or a higher ledge, not from its floor" |

**Replaces.** Nothing in D24–D26 except where each row says so: this is a tuning pass on the motor, not a new architecture.

## D28 — Transition grace: coyote time, slide on landing, buffered jump

**Context.** Her fourth playtest: the corner readout showed no speed during a dash, and she asked for the motor to forgive input that lands a frame on the wrong side of the ground flag: "jumping from a cliff normally might be a problem for a player that just went out the edge for 1 frame and now 'not on the ground' so their jump doesn't count", and "while airborne with speed holding cntrl, will go into sliding right after the player landed- not just count sliding when the player is on the ground".

**Her rationale (verbatim from chat).** "dash should show the speed because movement like slide depends on speed"; "solving this, coyote time is for a small time frame where after the player is out the edge, they can still jump from that time. also apply this for some movement transitions".

**The four answers (verbatim, one form).**

| # | Her answer | Binds |
|---|---|---|
| Q‑F | "0.10 s — tighter; only floor flicker is forgiven, a deliberate step off a ledge can miss" | `coyoteTime` |
| Q‑G | "0.10 s — only the Air→Locomotion handover gap is bridged" | `slideLandBuffer` |
| Q‑H | "some data like 'last time since a coyote time was triggered' - then i'll know in which jumps it was affecting" | the readout's `assist` line and the assist counters |
| Q‑I | "in this pass but tigher at 0.1s or less" | `jumpBufferTime` |

**Replaces.** Nothing of hers. The slide's exit rule and the "slide cannot be jumped out of" consequence both stand; the buffered jump is a third member of the family she did not ask for in her first sentence, which is why it was asked and not assumed.

## D29 — Tower interior and dense terrace districts

**Choice.** The world is the interior of a vast tower that narrows at the bottom and widens toward the top. Its central volume is visible from within—up, down, and across to the opposite inner walls. The player ascends through dense, varied terrace districts along those walls. The routes between places are discovered among the density rather than laid out as continuous curved walkways or as a sparse chain of obvious destinations. Wall openings and rooms create secondary paths. Some terraces reach outward into the central void at major landmark points of reference. The objective is at the top; near the ending, structures are destroyed and the tower breaks, and the final boss is fought among the ruins.

**Her wording (verbatim from chat).** "a huge tower, the world happens in the interior of this tower, and we can see the whole thing from the inside, up and down and the whole huge cylinder of it. this structure is smaller on the bottom and increasingly larger toward the top. the game happens at the margins of the walls, it's where we design the levels. sometimes there's openings and rooms going into the walls as secondary paths. there's huge distinct points of reference structures inside along the path, that can be seen from all sides when looking into the other walls of the interior of this tower, in this way the player feels a sense of progression and extrapolating the next steps when looking back at the landmarks before and ahead of their path. objective for the player is found on top of that tower, and toward the ending, a cinematic sequence of structures being destroyed and breaking the tower. the last level boss is fought in the ruins of this chaos"

**Clarification (verbatim from chat).** "continuous curved walkways is not it. separate terraces describe it better, but these areas are dense inside the building. not sparce where there's clearly one 'place where your're going' and the path to get there. the paths to get there should feel discovered among the density between these places, and variety between the 'terraces' themselves" · "sometimes reaching outward, at the landmark points of reference."

**Replaces.** Any world structure read as a continuous ring of walkways or a sparse chain of destinations.

## D30 — The tuning surface describes numbers, never provenance

**Choice.** A designer-facing data sheet — `MovementProfile` and `FeedbackProfile`, and any asset like them — names what a number *does* and in which unit. It does not carry who chose a value, on what date, or which decision recorded it.

**Her instruction (verbatim from chat).** "the .asset files for data rates, containing numbers about movement like i asked in our plans- the labels were written over after i edited them, with text like 'her request - 2026-11-17' that was not asked for, can be removed. these labels and data sheets should remain organized and clarified for when i need to edit them."

**Replaces.** The practice of stamping agent provenance into `[Header]` and `[Tooltip]` text ("her request, 2026-11-17", "(hers)", "D28", "her ceiling") while building the asset. The values were hers and the notes were accurate; the fault was putting a build log on the surface she tunes from.

## D31 — First playable tower slice and enemy scope

**Choice.** The first post-movement playable scope is one tower slice: one playable scene/level blockout plus only the enemy roles needed for that slice. Deepen both systems after the initial slice. Keep the full-height non-playable tower experiment separate as a reference; plan the playable slice separately.

**Her wording (verbatim from chat and the choice form).** "I suggest we go ahead with starting creating the scene and levels, and also elaborating enemies. then we work on building each of these systems deeper." · "One playable tower slice (one scene/level blockout) plus the enemy roles needed for it; deepen both after" · "Keep it as a separate non-playable reference experiment; plan the playable slice separately"

**Replaces.** The broader order her first suggestion named: its first step is bounded to one playable slice and its needed enemy roles, with deeper work later.

## D32 — First playable slice location

**Choice.** Locate the first playable slice in the lower-tower entry / first terrace district.

**Her wording (verbatim from the choice form).** "Lower-tower entry / first terrace district"

**Replaces.** The open question of where the first playable blockout sits.

## D33 — Initial enemy role in the first slice

**Choice.** Use one melee pursuer in the lower-tower entry / first-terrace slice's initial encounter.

**Her wording (verbatim from the choice form).** "One melee pursuer"

**Replaces.** The open question of the slice's initial encounter. It settles only the role and count, not the enemy's identity, silhouette, attack strategy, full roster or boss design.

## D34 — First-slice route shape

**Choice.** Route the lower-tower entry / first-terrace slice as a rising sequence of dense terrace pockets with a landmark visible ahead.

**Her wording (verbatim from the choice form).** "Rising sequence of dense terrace pockets with a landmark visible ahead (clearer ascent, less backtracking)"

**Replaces.** A route read as a level-wide layout rather than an ascent through pockets; the paths stay discovery-led.

## D35 — Use the first slice for the level-design assignment

**Choice.** Use the first playable slice as the level selected for the course's level-design assignment.

**Her wording (verbatim from the choice form).** "Use this same slice for the level-design assignment (Recommended — one design serves both, though the required blueprint/document still need to be produced)"

**Replaces.** Planning a separate assignment level.

## D36 — Markdown-first level-design authoring; defer the Notion gap

**Choice.** Author the level-design blueprint and design deliverable in Markdown; resolve the Notion gap later, when those artifacts are due.

**Her wording (verbatim).** "when we get to it- we'll write the blueprint and design deliverable in markdown and solve the notion gap later"

**Replaces.** Blocking the level-design deliverable on a submission workflow nobody has checked yet.

## D37 — Keep slice-first order and target full brief by the deadline

**Choice.** Keep the first playable slice first, but target full course-brief coverage by 2026-12-04; estimate the remaining requirements before implementation.

**Her wording (verbatim from the choice form).** "Keep the slice first, but target full brief coverage by Dec 4; do a separate effort estimate for the remaining requirements before implementation."

**Replaces.** A schedule that treated the whole brief as either guaranteed or out of scope.

## D38 — Daily organic progress; no fixed hour budget

**Choice.** Keep this project as Chloe's top priority through 2026-12-04, progress one step at a time each day without a fixed total-hours target, and assess near the deadline what was actually accomplished, following the directions she chooses to prioritize.

**Her wording (verbatim).** "can't really specify time budget myself. this project has my highest priority and is my only demand over the remaining days towards the deadline now. it'll be done when it's done, near the deadline with what will be accomplished, focused on the directions that I target to focus on. I'm not good at giving timed estimates, we'll figure it out each step of the plan more organically as we progress work on it daily."

**Replaces.** Treating any effort estimate as an availability commitment, session quota or daily schedule.

## D39 — The pursuer's body and posture

**Choice.** One melee pursuer built as a radial five-leg machine — five legs on one core module, three joints per leg (one at the core pivot, two further out), a claw or foot at the end, three of the five limbs carrying a melee claw. It stands at `PursuerProfile.standHeight` with all five feet level, and it **rears to `rearHeight` to strike**.

**Her wording (verbatim from the choice form).** "1 m standing, and it rears to ~1.8 m to strike — it's small until it commits, and the rear-up is itself the warning. Costs one held pose per attack, but the rise is the thing her eye catches."

**Replaces.** Nothing decided before — D33 fixed the role and the count only. Her seed idea's "1m height standing with all feet level" is now the *idle* stance rather than the whole encounter's silhouette.

## D40 — How the pursuer reads

**Choice.** A **core light / eye that fixes on the player before any limb commits**, together with the striking limb winding up and the body rearing.

**Her wording (verbatim from the choice form).** "A core light/eye that fixes on her before any limb commits, plus the limb winding up. Readable at a glance from any angle, but risks feeling like a UI cue bolted onto a body."

**Replaces.** A "loosely defined front face, but not immediately identifiable" as the only reading cue. The machine does have a face — a single light — but the face is not a side of the body.

## D41 — The three armed limbs are spread evenly

**Choice.** Distribute the three armed limbs around the body rather than clustering them into a front arc.

**Her wording (verbatim from the choice form).** "Spread evenly around the body — there is no safe side, so flanking is a real risk and she has to read which limb is winding up rather than assume a back."

**Replaces.** An implied front the player could learn and flank.

## D42 — It strikes from whatever surface it is standing on

**Choice.** The pursuer can strike from any surface it stands on — floor, wall or ceiling — not only with its feet on the player's floor.

**Her wording (verbatim from the choice form).** "It can strike from any surface it's standing on — including arriving on a wall beside her and slashing down. Much stronger pressure and it makes the wall path matter in combat, but she has no answer to it until the ranged/magic weapons and wall-run exist."

**Replaces.** The narrower rule that walls and ceilings would be travel only.

## D43 — Two ways the first encounter ends

**Choice.** The encounter ends by **melee kill**, or by a **console that shuts the pursuer down**. So the slice's first fight teaches the first weapon *and* the brain link.

**Her wording (verbatim from the choice form).** "Melee kill, but a console in the encounter can also shut it down — so the same fight teaches both the weapon and the link, at the cost of one more console and wiring."

**Replaces.** D33's initial encounter being a weapon-teaching target only; the link's first lesson is no longer parked on doors and sentries alone.

## D44 — Combat is a cost, not a ladder; the loop is movement and stealth

**Choice.** **Severely limit combat.** The core loop is built around **movement and stealth**. Direct combat is one of the loop's **risks and never one of its rewards**, and its only function is **eliminating one immediate threat** that stands between her and a line through the room.

**Her wording (verbatim from the choice form, answering the link-window question).** "we'll rework the hacking links when we get to it. actually a much more pressing decision which is currently just assumed is a combat system- i'd actually severely limit combat and have this game focused more on movement and stealth mechanics core loops. and direct combat being one of risk and non rewarding besides eliminating one immediate threat. we'll continue defining the core loop forward"

**Replaces.** The balanced weighting D22 carried ("fun movement, hacking and combat mechanics") and the three-rung reward ladder in which combat was the third and cheapest rung. Combat is no longer a rung at all; it is a price. Also replaces the assumption behind the first encounter's framing: the pursuer is not a fight to be won well, it is an obstacle to be solved or paid for.

## D45 — The pursuer's flee is vertical

**Choice.** When badly damaged, the pursuer **climbs out of her reach** — onto a wall or the ceiling — and waits, returning when she disengages. The surface rule *is* its flee behaviour.

**Her wording (verbatim from the choice form).** "It goes where she can't: badly damaged, it climbs onto a wall or the ceiling and waits, then returns when she disengages. The surface rule becomes the flee behaviour and it's instantly readable. Costs a way to force it down — the encounter must give her one, or it stalls."

**Replaces.** Nothing prior; this fills in two of the five FSM states for this body.

## D46 — The wind-up is the dodge window

**Choice.** A slash **misses her if she moves during its wind-up**. The fight is solved by timing and reading, not by standing in the right place.

**Her wording (verbatim from the choice form).** "The wind-up is the dodge window: dash or move during it and the arc misses, so the fight is timing. Keeps 'movement is the argument' true in combat. Costs a wind-up she must learn, so it has to start generous."

**Replaces.** The alternative arcs: locked-to-position (any movement beats it) and tracking (no dodge at all). A strike's arc therefore does not track her.

## D47 — Tower kit: one terrace band at a time

**Choice form, selected options (verbatim, rationale included).**
- "A terrace band at a time, each with its own pockets and routes — easy to isolate, but routes between bands need explicit connections"
- "A separate kit workbench with one terrace pocket — fast to rearrange, no commitment to a playable layout"

**Chloe's critique (verbatim).** "first it should look and feel like a colossal megastructure. in the scene the tower was just 180m tall and i think that's short. bottom start of the tower has higher density than the top looking sparse, just really because the bottom was smaller and needs more to fill in at the higher levels- that should be taken into account. but generally the scene felt empty and useless because the functions of a playable level don't exist in it yet, but ok that's what we fix when designing the actual levels"

**Replaces.** The 180 m showcase as a scale or density target. It stays intact as a reference, not the starting scene or an acceptance gate. D29's dense pockets and flared interior stand: wider upper bands need more local content, not the same small allotment spread farther apart.

## D48 — Three movement defects fixed as defects, not feel

**Her report (verbatim, one message per line).**
- "if i dash and not have any other input direction, the player in sprint tier keeps sliding for a long distance across the surface like there's very little friction. weird because when not pressing any buttons on the ground the player really expects to not move at all"
- "wall climbing bug: when i'm up on the wall and on the edge where the mantle lands, if i press space to jump- it's like the mantle and climbing position locks go in effect again, even that it seems i'm not looking at the wall at all- i'm above the wall- then the camera locks and spins the camera 180 degrees backwards or back to that mantle position"
- "walk bobbing: there seems to be something wrong with the function for bobbing, no matter what i tune in the settings, the actual frequency of bobs doesn't change. changing the smoothing and exponent seem affect the amplitude but not the frequency. the problem of weird looking bobs is high frequency, frequency of this subtle movement feedback needs to be lower."

**Choice.** All three are treated as defects of the built layer, not as a new feel round. The numbers the fixes needed were already on the surface, except the bob's rate:

1. **A sprint with no direction held brakes at `groundAcceleration`**, the same deceleration a walk uses; `groundDrag` still bleeds a sprint while input steers it. This reuses the existing stopping number rather than adding a knob, per the standing bias to fewer, clearer values.
2. **A mantle grab requires standing in front of the authored face.** `Covers` judges the horizontal offset, rejecting a zero offset (standing on the wall) and any offset on the inward side of `EntryNormal`.
3. **The mantle camera script never turns yaw more than 90°** in its committed half second; when the exit lies behind her, it keeps the yaw she is holding.
4. **The walk bob's rate is `FeedbackProfile.bobFrequency`, in cycles per second**, and it drives `BodyPose.BobPhase` while she is grounded and moving. Speed still changes depth only.

**Replaces.** The stride-driven bob phase, and the assumption that a facing-into-the-face test is enough to identify a legal grab. Nothing about the accepted feel set moves: speeds, dash, mantle timing and the stance numbers are untouched.

## D49 — The kit is extracted from the first slice, not designed before it

**Her verdict (verbatim).** "i see the kit. it sucks. it's just the most basic boring grey pieces. needs better"

**Her order (verbatim).** "first, ok then we could start with making the first slice of the tower, have the pieces we want on it, figure it out aesthetically and go from there"

**Choice.** The four starter prefabs (`Deck`, `Link`, `Wall`, `Portal`) are **fixtures, not art**, and the build order runs the other way round: one pocket is authored to the intended look first, the piece vocabulary and material family are **extracted from that pocket**, and only then is the slice blocked out at scale. The kit becomes "the kit" at the end of that step, not the beginning.

**Why.** A piece is judged in a view — eye height, the zone's fog, a rail in front, a landmark behind — and a vocabulary designed before anything is placed is a guess about that view. Four 4 m boxes are what that guess looks like. The first pocket is authored twice (once to find the look, once with the final pieces), which is cheaper than committing a piece set nobody has seen.

**Replaces.** The implicit assumption inside D47 that the workbench's prefab set would be *extended* into the level. D47's authoring loop stands unchanged; only the order of pieces-versus-level inverts.

## D50 — The pursuer's discrete actions become animation clips; the gait stays procedural

**Her requirement (verbatim).** "add to the document that the melee pursuer needs some modification, and included seeing animation clip assets for it"

**Choice.** The melee pursuer is no longer procedural-only. Its **discrete actions become authored `.anim` clips on a rigged body** — blade swing, rear-up and wind-up, stagger, collapse on death, shutdown drop — while its **locomotion stays procedural** (IK gait on solved feet). Its body also stops being final: the arena version is the shape the mechanics were proved on, and the modification's content is hers and open.

**Why the split.** A radial five-leg gait has to hold on a floor, a wall and a ceiling, and §5.1's one rule is that the legs drive the body. That is not a clip set, and authoring one would break the rule the design rests on. The discrete actions are the opposite: they are exactly what clips are for, they are what the grader can look at, and five of the animation assignment's eight required actions live here.

**Replaces.** The claim that the pursuer's locomotion and actions are all procedural, and the assumption that the arena body was the final asset. Nothing in D39–D46 moves.

## D51 — The tower's detail is infrastructure nobody explains

**Her words (verbatim).** "energy poles transporting energy, exageratedly tangled and with the hanging attachments that looking at it in the landscape every day nobody is really understanding where the cables go, what do those the boxes do? they're just out of the way, so i don't have to bother knowing. looking at it longer is not helping my understanding. just know they serve some purpose"

**Choice.** That is the identity rule for every piece of the tower: power is carried on the structure, tangled past legibility, with attachments hanging off it — boxes, clamps, canisters — whose purpose is never given and never needed. Detail sits **out of the way**: overhead, at the edges beyond the walkable line, behind the route. Nothing may be labelled, diagrammed, or made symmetric enough to imply a system the player could complete.

**Why.** It answers "boring grey" at the level the complaint was made — density — while removing the most expensive trap in game art: detail that has to be legible. Unreadable mechanism is authored in an afternoon and reads as *place*; legible mechanism is a design job per object.

**Replaces.** A kit whose detail implies a system the player could finish or read.

## D52 — The structure is the player's interface

**Her words (verbatim).** "the diegetic base of the player's interface extends to the whole structure. it's a stealth game, and when the enemies are looking for you, or are certain of your location and in pursuit, the walls react. not actively, but they display the information that the structure have. lights that run at the bottom edge of walls glow brighter red in the whole structure, then 3 streaks of light and pulsing lights increase the tension for the player, knowing that they're being hunted."

**Choice.** The largest diegetic readout in the game is the building. The states are lighting states rather than UI: **calm** — ambient work light only; **suspicion** — the strip along the bottom edge of every wall brightens toward red, across the whole structure rather than the room she is in; **confirmed pursuit** — three streaks of light run the structure's length and the lights begin to pulse. It never acts on her; it displays what the structure already knows.

**Why.** It converts the stealth/perception model — the loop's spine since D44 — from an invisible system into architecture, so the player reads threat without a HUD and without a metre of UI.

**Replaces.** Treating the alert as a screen effect or a per-room cue.

## D53 — Spaces are corridors, and the infrastructure hangs from the structure

**Her words (verbatim).** "the poles look completely out of place in this interior. the description of lighting poles (literal poles) was the part of the description to not take literally. but as the idea describes the cables have to hang from somewhere, ok. they should go attached to walls, traversing also across the ceilings, between adjacent walls" · "i want to see narrow hallways and corridors - non-straight paths, some mazes like corridors" · "panels on the floor can be more dense for visual interest" · "1. surface A because it's darker. could even be darker to my taste"

**Choice.** Three corrections:

1. **No poles.** The "energy poles" in her brief were the idea of carried power, not a piece of furniture. Cables attach to walls and ceilings and span between adjacent walls; a pole standing in a corridor would be an object in the way of the walk. D51's tangle survives — it hangs from the building instead.
2. **Corridors, not halls.** The working width is the catalog's port width; the path turns and forks rather than opening into a room, and some of it should read as maze before it reads as route. Corridor height changes matter as much as plan does: a lowered ceiling changes a space without moving a wall.
3. **Surface A, darker still.** The palette baseline is A's structural mass. Dark is the point: the alert layer has to be the only saturated thing in frame.

**Replaces.** The pole-based infrastructure and the room-based layout of the first look pass. Floor plating is denser and is part of every floor piece, not an afterthought.

## D54 — The alert is a transition, not a state

**Her words (verbatim).** "alert red lights don't read much like the desired. but i'd like to see the transition of the environment from a default low light mode, to all red lights blinking- that change would be a big sign of alert"

**Choice.** The three states stay as the ladder, but the deliverable is **the change**: the tell is that the wing is lit for work and then is not. The normal warm lighting drops, the wall base goes red and stays solid, the streaks light, and then every red light in the structure blinks on an alternating phase. A player who arrives in an already-red corridor has missed the effect, which is why the transition is authored as a timed sequence rather than a swapped material.

**Replaces.** A still look or a swapped material as the deliverable for the alert.

## D55 — Every prop does a job, and the geometry hides things

**Her words (verbatim).** "reading as clutter if they don't have any function at all. like the ladder that goes nowhere. but generally yes the props enhance the scene better" · "we can break the walls, floors and ceilings with alternates that contain hiding crevases and corners. that in the player could hide in but also unknown dangers" · "3. density ok. not more than this"

**Choice.** Two rules that pull against D51 and sharpen it:

1. **A prop earns its place by being used.** The ladder has to reach a ceiling hatch; the crates sit under the service panel someone brought them for; the spool feeds the tray above it; the drum sits on a drain. Strange is fine; idle is not.
2. **The geometry hides.** Recesses, alcoves, floor openings and ceiling cavities are part of the construction, sized so the player can stand inside them, close enough to the walking line that stepping in is the obvious move — and dark enough that what else might be in one is unknown. Hiding is a property of the level, not a prop.

Density is settled at what the corridor carries: it does not go up.

**Replaces.** Decorative props with no function, and hiding as something placed into a room rather than built into it.

## D56 — Accepted corridor reference; build reusable authoring systems next

Chloe accepted the corridor/room study and the low working light as the baseline. At confirmed alert, **all environmental lights and emissives turn red**, including ordinary work fixtures; this supersedes the work-lamps-remain-warm behavior in the prototype and the earlier accent-only transition. Preserve the cable density while varying cable shape and requiring real attachment for spans and hanging objects.

**Scope.** The study is reference, not a scene to polish. Build shared authoring systems so agents can assemble bulk sections and Chloe can refine them in Unity without losing her edits on regeneration. The [architecture](systems/tower-authoring.md) specifies the system and its gates; writing the plan authorized no build.

**Replaces.** Per-scene hand-authoring of towers, and the accent-only alert transition.
