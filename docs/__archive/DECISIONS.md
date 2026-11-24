# Decisions — action-adventure

Mode B (human pass), **decisions-only**: no build step in this session. 2026-11-10 · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · checkpoint `mode-b/2026-11-10` = `88c6b18ab87853ce0282b3f50366e3556d6151c2` (pre-session tree).

This decision log keeps Chloe's wording verbatim where quoted; all **Reconciled** sections are the agent's interpretation of what the choice changes in the plan.

---

## D1 — Asset sourcing and early prototyping

**Choice.** Once theme and narrative are more settled, search a popular open asset library (Kenny's is an example) for premade assets including 3D, textures and sounds; generic blocks are acceptable for early mechanic prototypes.

**Her rationale (verbatim from chat).** "accepted the option of using premade assets (3d, textures, sounds etc) from some popular open source asset library (something like Kenny's) once the theme and narrative are more set. we should search for those assets when fixing this decision but for a initial phase, it's acceptable to use prototyping generic blocks to test the first mechanics before art"

**Replaces.** The plan's previous coupling of theme to an already-selected KayKit or Quaternius family and importing that family before P1.

**Reconciled.** The premise can lead asset selection rather than being constrained by the packs previously proposed. Initial mechanics may be tested with generic blockout geometry; asset discovery was deferred until the world/narrative became specific enough to judge fit. D15 now selects Quaternius as the premade base plus a procedural visual-identity layer; the exact pack/version, licence verification and import remain pending scope re-baseline.

## D2 — Deadline

**Choice.** Project deadline: 2026-12-04 (Friday).

**Her rationale (verbatim from chat).** "and got a set deadline for it: december 4th"

**Replaces.** The plan's assumed mid-December date of 2026-12-15.

**Reconciled.** The former plan schedule is no longer valid. Scope and gates must be re-baselined before implementation; do not infer that all 18 requirements plus the previous deliverables can fit by the new date.

## D3 — World/story seed (historical exploration; superseded as current frame by D22)

**Seed from Chloe (verbatim from chat).** "as just seeds? a dissociation story in sci-fi and psych horror, room size computers with dangling colorful wires tangled around human bodies, uploading human minds to run on computers or connected with a brain interface. i'm getting inspiration from the anime serial experiments lain, ok. crash it with an impersonal robot species of beings that evolved from ai development and lost human control, but with their unnaligned goals, they didn't become hostile to humans but ignoring it and acting outside human domains independently- like not competing for niche resources as both of the social intelligent species on earth, but just isolated and doing their own thing, humans observe their actions but as long as the two species are both isolated and non-competing, remain in harmony. all characters are women prefered to go all out with these ideas but going forward we are better with reducing scoped design than having to create more later-"

**Current reading (historical, superseded by D22).** The exploratory seed was psychological horror around dissociation and human/computer interfaces, plus a self-directed AI-descended species separate from humans. This is inspiration only now; do not use it as a required premise or constrain mechanics/worldbuilding with it. Lain remains an inspiration reference, not a request to reproduce its story or characters.

**Reconciled.** At the time, this replaced the old dungeon/sci-fi pack-led framing with a human/AI world question. **D22 (2026-11-12) replaces that current frame** with a simpler robot-AI-controlled setting and a mechanics-first action game; the earlier material may remain under the surface as optional inspiration.

---

## D4 — Main emotional spine (superseded by D22)

**Choice.** Human–AI coexistence is the story's spine: center the two species' separate goals and mutual observation; use interfaces as the human-side texture.

**Her rationale (selected option text, verbatim).** "Human–AI coexistence as the spine: center the two species' separate goals and mutual observation; use interfaces as the human-side texture. Distinctive social sci-fi, but needs more worldbuilding and may soften the personal horror."

**Replaces.** The open narrative-focus choice in D3; it chooses coexistence over personal dissociation horror as the primary emotional weight.

**Reconciled.** The AI-descended species remains non-hostile and is not automatically an enemy. Keep the body/interface horror as support for the human perspective. Because the assignment still requires melee/ranged enemies and three boss fights, we must choose a separate source for combat and boss encounters rather than making the AI species hostile by default. **Superseded by D22 (2026-11-12):** coexistence is no longer the story spine or a constraint on gameplay; these ideas may remain optional subtext.

---

## D5 — Player's relationship to the species (AI-contact premise superseded by D22; brain interface retained in D7)

**Choice.** Give the player unusually direct access to the AI-descended species through a brain interface or an uploaded mind.

**Her rationale (selected option text, verbatim).** "A person with unusually direct access to the AI species (through a brain interface or uploaded mind): puts mutual observation in the foreground, but makes the player/AI boundary and the required combat much harder to keep coherent."

**Replaces.** The open player-viewpoint question from D4; the player is not merely an outside observer.

**Reconciled.** The human–AI coexistence spine gains a direct experiential bridge, making mutual observation playable rather than only something seen at a distance. D7 selects an embodied brain interface, not a mind upload; the combat/boss source remains human-built security systems rather than the AI species. **D22 (2026-11-12) supersedes the direct-AI-contact purpose and the human-security constraint; only the embodied brain interface itself remains current.**

---

## D6 — Source of combat and bosses (superseded by D22)

**Choice.** Use human-built containment/security systems around interface sites—drones, defense rigs or other human-made mechanisms—as the enemy/boss source; keep these visually and narratively distinct from the autonomous AI species.

**Her rationale (selected option text, verbatim).** "Human-built containment/security systems around interface sites (Recommended): drones, defense rigs or other human-made mechanisms can supply enemy FSMs and bosses while the AI species stays non-hostile. Fits the computer/body imagery, but we must make these threats visually and narratively distinct from the AI species."

**Replaces.** The open question of what the required melee/ranged enemies and three boss fights would be; the AI-descended species remains non-hostile.

**Reconciled.** The assignment's combat requirements now have a compatible source without turning the coexistence partner into an antagonist. The enemy design must read clearly as human technology, not the AI species. The specific mechanism, operators and boss identities remain open. **Superseded by D22 (2026-11-12):** robot enemies are now part of the simplified premise; combat is no longer restricted to human-built containment systems.

---

## D7 — Form of direct access (embodied interface retained; D22 changes its gameplay purpose)

**Choice.** The player remains embodied and connects to the AI species through a brain interface.

**Her rationale (selected option text, verbatim).** "Brain interface while remaining embodied (Recommended): supports the first-person action/adventure and lets the player observe/communicate across the boundary; less direct identity-loss than a full upload."

**Replaces.** The open D5 question of brain interface vs mind upload vs both; full mind upload and dual-state transitions are not the chosen baseline.

**Reconciled.** The player remains embodied; full mind-upload traversal is not the baseline. **D22 (2026-11-12) retains the brain interface as the player's means to hack environmental systems, not as a required link for observing or communicating with a separate AI species.**

---

## D8 — Protagonist's reason for connecting (superseded by D22)

**Choice.** The player is a voluntary researcher/observer who seeks to understand the AI species' independent goals.

**Her rationale (selected option text, verbatim).** "A voluntary researcher/observer seeking to understand the AI species' independent goals (Recommended): directly supports mutual observation and can respect their separation; needs a concrete playable task so the protagonist does not feel passive."

**Replaces.** The open question of why the embodied protagonist uses the brain interface and what she wants from contact.

**Reconciled.** The protagonist's intent aligns with the premise of non-hostile, independent species and does not assume the AI needs saving or defeating. A specific playable objective is still required; it must make the player act while preserving the AI species' separation and agency. **Superseded by D22 (2026-11-12):** the protagonist's current role is a human using a brain interface to hack and fight through a robot-AI-controlled place; a researcher/observer motive is no longer required.

---

## D9 — First playable objective (superseded by D22)

**Choice.** Restore a safe observation channel at one interface site; navigate, solve and clear the human-built security systems to observe the AI species without intruding on it.

**Her rationale (selected option text, verbatim).** "Restore a safe observation channel at one interface site (Recommended): the researcher must navigate, solve, and clear human-built security systems to observe the AI species without intruding on it. This connects the plot to playable action while staying geographically contained; the risk is a small objective that needs a meaningful consequence."

**Replaces.** The open question of what makes the researcher active; she now has a geographically contained task tied to traversal, puzzles and the chosen security-system combat source.

**Reconciled.** This sets a strong prototype-sized slice without committing to a whole multi-zone campaign. Observation must remain safe and non-intrusive, consistent with the AI species' autonomy. D10 establishes the consequence as evidence supporting human independence/non-competition; its on-screen staging remains open. **Superseded by D22 (2026-11-12):** restoring a safe observation channel is no longer the first playable objective; movement, hacking and defeating robot enemies are the simplified action premise.

---

## D10 — Consequence of restoring observation (superseded by D22)

**Choice.** The observation provides evidence that supports humans leaving the AI species independent and non-competing.

**Her rationale (selected option text, verbatim).** "The observation provides evidence that supports humans leaving the AI species independent and non-competing: reinforces the coexistence thesis and is easy to stage in one site; the payoff is quieter than a dramatic revelation."

**Replaces.** The open question of what changes when the safe observation channel is restored.

**Reconciled.** The payoff is a human-side change in understanding/policy, not a demand that the AI species change its goals or rescue humans. Keep the consequence tangible enough to matter in the playable slice even though it is quieter than a twist or battle. **Superseded by D22 (2026-11-12):** no policy or coexistence payoff is required; prioritize the player's fun and mechanical payoff.

## D11 — Cast presentation

**Choice.** Every character, including the AI species, is presented as a woman.

**Her rationale (selected option text, verbatim).** "Every character, including the AI species, is presented as a woman: most literal reading of 'all characters are women', but it makes the AI species' gender expression a deliberate part of its design."

**Replaces.** The open question of whether the all-women cast was only a seed.

**Reconciled.** Women are the presentation for both human and AI characters. D12 resolves the AI's visible/audible form as distributed, non-humanoid presences with feminine identities/voices; D15 adds a procedural visual-identity layer on a Quaternius base. Exact assets and how that identity is expressed remain open.

---

## D12 — AI species' feminine/non-human presentation

**Choice.** Present the AI species as distributed, non-humanoid presences with feminine identities/voices.

**Her rationale (selected option text, verbatim).** "Distributed, non-humanoid presences with feminine identities/voices (Recommended): preserves their non-human independence and makes them visibly unlike the human-built security enemies; the cost is that character presence must be conveyed through spatial signals, sound and behavior rather than readable humanoid acting."

**Replaces.** The open question of how the AI species is represented as women.

**Reconciled.** Their non-human embodiment and feminine identities/voices are settled; D16 extends this into an exploratory direction of physical, arthropod-inspired machine bodies with procedural articulation and legged motion. Their actions should read as intentional character behavior, not decoration; sound and spatial VFX remain important. Their exact goal/niche is still open. **D22 (2026-11-12) makes these presentation details optional subtext rather than requirements for the robot AI or enemies; use them only if they serve the mechanics-first game.**

---

## D13 — Narrative tone and body/wire imagery (superseded as a constraint by D22)

**Choice.** Keep science-fiction coexistence as the tone; use body/wire horror imagery as occasional motifs, not as a core style rule.

**Rationale.** The exact selected option text was not preserved in the handoff; no rationale is recorded here.

**Replaces.** The open question of whether psychological horror and room-sized computer/body-wire imagery define the whole tone.

**Reconciled.** The world is not locked to horror aesthetics. D15 sets the asset direction as Quaternius foundation + procedural visual identity; the exact pack/style/technique remain open. Body/wire elements remain optional accents, not a requirement that should drive the asset choice. **Superseded by D22 (2026-11-12):** sci-fi coexistence is no longer a required tone; body/wire motifs are optional only if they support play and visual identity.

## D14 — Keep the asset search open; compare non-pack approaches

**Choice.** Keep Quaternius in consideration, but continue searching for more candidates and explore alternatives to premade asset packs before selecting a source or workflow.

**Her rationale (verbatim from chat).** "quaternius looks interesting that seem more complete with a variety of assets, not just level buildings. but prefer to keep looking for more candidates and an exploration of alternative options to pre-made asset packs"

**Replaces.** The immediate next step of choosing a visual direction from the first shortlist; the shortlist is expanded, not rejected.

**Reconciled.** The requested broader comparison has been completed and recorded in `docs/ASSET_CANDIDATES.md`. D15 supersedes D14's unresolved asset direction: Quaternius is now the premade base, with a procedural-identity layer; other libraries remain fallback options if exact coverage or fit is inadequate.

---

## D15 — Quaternius base with procedural visual identity

**Choice.** Use Quaternius as the premade asset base and add procedural visual identity using VFX/shaders, some procedural geometry and animated visuals.

**Her rationale (verbatim from chat).** "having Quaternius as a solid base. add to that the procedural identity with VFX shaders / some procedural geometry / animated visuals. understand that it adds to scope but procedural visuals are a particular interest that i like to explore."

**Replaces.** The unresolved asset-approach choice from D1/D14; Quaternius becomes the chosen library foundation, while the request to compare alternatives is complete.

**Reconciled.** This chooses a direction, not a specific Quaternius pack/version or detailed art/technical design. D16 gives the procedural-identity layer an exploratory embodiment in articulated arthropod-inspired machine bodies, but exact movement/shape rules remain open. The procedural identity's target, dominant visual language and production budget remain open. The procedural work knowingly adds scope and must be bounded against the 2026-12-04 deadline before implementation. Do not download/import a pack until the scope is re-baselined.

---

## D16 — Procedurally animated machine bodies and distant ecology

**Current direction (exploratory, not final canon).** Give the AI species physical, non-humanoid machine bodies with procedurally animated stepping legs and chained/segmented joints, taking form inspiration from arthropods such as centipedes. They move through natural environments, interact with each other, avoid human settlements and build their own settlements in places humans cannot access or do not interfere with. Their goals and ecological niche are intentionally still unresolved; they may remain unclear from distant observation.

**Her wording (verbatim from chat).** "AI machine bodies animated procedurally. stepping legs, chained segmented jointed body like centipedes. getting form inspiration with arthopod body shapes. the machines act in the natural environment and interacting with each other, avoiding human settlements, creating their own settlements in places innaccessible or not interfered by humans. unclear goals from distant observation - im still thinking about what is their goal and niche, really"

**Replaces / extends.** Extends D12's abstract distributed non-humanoid presentation with embodied machine creatures and observable behavior, while keeping their non-hostile independence and feminine identities/voices. It refines D15's procedural-identity direction; it does not set rig design, exact anatomy, or a gameplay encounter.

**Reconciled.** Their apparent ecology can be witnessed without requiring the player to enter their settlements or define their purpose yet. D17 selects resource gathering/transport as a first observable behavior, but leaves the material and reason unresolved. Procedural animation can communicate character actions and cooperation for the assignment, while the species remains distinct from human-built security threats. The goal/niche is a design question, not a gap to fill by invention; keep all asset and behavior work inside the Dec 4 re-baselined scope. **D22 (2026-11-12) moves this ecology/body plan to optional subtext: it is not a required enemy, level, or animation design.**

---

## D17 — First distant observation: resource gathering or transport

**Choice.** The AI machines are first observed gathering resources or transporting materials; it is a clue toward their niche, not an explanation of their goal.

**Her rationale (selected option text, verbatim).** "Resource gathering or transport: offers clues toward an ecological niche, but starts implying what they need and adds resource props/behavior."

**Replaces.** The open question of what the player first sees of the species' behavior from afar.

**Reconciled.** This accepted the narrative implication and the added prop/behavior work while keeping the resource itself, purpose and ecological niche unresolved. D18 deferred material design until the core loop and playable scope could be priced. **D22 (2026-11-12) makes resource gathering/transport a possible background detail, not a required first observation or mechanic; no resource props/material work is currently owed.**

---

## D18 — Defer resource-material design until scope is clearer (historical; no active material task)

**Choice.** Keep resource gathering/transport as the observed behavior, but postpone choosing and designing the material until the core loop and playable scope are clearer.

**Her rationale (selected option text, verbatim).** "Leave the material design for later, after the core loop/scope are clearer; keep only resource-gathering as a behavior decision for now."

**Replaces.** The immediate open question of what the resource is and how recognizable it should be.

**Reconciled.** This deferred resource material and props while the coexistence narrative was in scope. **Superseded by D22 (2026-11-12):** no material design is currently owed; return to it only if it becomes useful to the mechanics-first action game.

---

## D19 — Observation/puzzle-led core-loop emphasis (superseded by D22)

**Choice.** Center the core loop on inspecting the environment and interface, interpreting clues and solving access puzzles, handling occasional human-built security encounters, then observing the AI machines.

**Her rationale (selected option text, verbatim).** "Observation/puzzle-led: inspect the environment and interface → interpret clues/solve access puzzles → handle occasional security encounters → observe the machines. Strongest coexistence focus, but combat still needs enough weight for the assignment."

**Replaces.** The unresolved core-loop emphasis and the earlier unapproved explore → puzzle → fight → boss → story beat → new verb/item sequence in the plan.

**Reconciled.** The experience's center of gravity is investigation and puzzle-solving, not combat. The assignment's melee/ranged enemy behaviors and three boss fights remain requirements; their amount/placement must be scoped and re-baselined rather than removed or allowed to take over the loop. Resource materials/props remain deferred under D18. **Superseded by D22 (2026-11-12):** observation/puzzle-led play is no longer the core-loop constraint; movement, hacking and defeating robot enemies now guide gameplay design.

---

## D20 — Environmental puzzle toolkit for the five optional mechanics (superseded by D22)

**Choice.** The five optional mechanics collectively manipulate human infrastructure to restore the safe observation channel; the selected option named reroute, align, energize, sequence and redirect as illustrative verbs.

**Her rationale (selected option text, verbatim).** "Environmental puzzle toolkit: five verbs manipulate human infrastructure—reroute, align, energize, sequence, or redirect systems to restore the safe channel. Tactile and puzzle-rich, but creates more puzzle content and interaction logic to build."

**Replaces.** The open question of what broad role the five optional mechanics should serve. This does not yet lock the exact five mechanics or their individual rules; the listed verbs remain examples until separately confirmed.

**Reconciled.** The optional mechanics support the D19 investigation/puzzle-led loop and act on human-built systems, not the AI species. The six mandatory traversal verbs and required melee/ranged/magic categories remain separate. The added interaction/puzzle-authoring cost must be addressed in the playable-scope re-baseline. D21 later authorized a bounded climb/flight movement prototype only; D20's puzzle-mechanic implementation remains parked. **Superseded by D22 (2026-11-12):** the optional-mechanic examples no longer need to serve a safe observation channel or the old narrative. Keep them only as candidates if they make the action game more fun.

---

## D21 — Movement prototype starts with climb and flight

**Choice.** Start developing movement in a sandbox rather than defining the five optional puzzle mechanics first. Build a small climb-versus-flight comparison and prioritize precise, readable control.

**Her wording (verbatim, 2026-11-12).** "don't need exact mechanics definitions. i'd rather we just start developing now and figure it out along the way. start by movement mechanics, and a sandbox scene. offload this\nabstractly, my ideas is the puzzle focused levels will involve fancy movement mechanics. something like a climb or flight to reach somewhere far. take this seed and let's start developing"

**Follow-up choices.** "Build a small test of both, then compare"; "Precise, readable control for solving routes."

**Scope.** This explicitly authorizes a bounded movement prototype (first-person controller plus climb/flight sandbox). It does not approve the previous whole-project scope or schedule, nor implementation of unrelated gameplay before that is re-baselined. The prototype uses provisional serialized movement values to test the chosen control direction; their feel remains unvalidated until Chloe plays it.

---

## D22 — Mechanics-first action/adventure; keep narrative lean

**Choice.** The simplified premise is a place controlled by robot AI. The human player uses a brain interface to hack things and move through the level to defeat robot enemies. The design priority is a fun game with cool mechanics; do not let elaborate narrative construction constrain mechanics or gameplay features.

**Her wording (verbatim, 2026-11-12).** "cutting scope of that narrative, still keep the ideas under the surface when we think of how to design the mechanics and gameplay features. but the narrative is simplified: it's a place controlled by robot AI, human with brain interface hacks stuff and moving in the level to defeat the robot enemies. not good to be too constrained by a narrative construction- it's not the part i'm most interested in creating. the point is to make a fun game with cool mechanics and focus on that"

**Supersedes.** D4's coexistence spine, D6's human-built enemy-source constraint, D8–D10's researcher/observation objective and policy payoff, D19's observation-led core loop, and D20's requirement that five optional mechanics serve the safe-observation-channel plot. These remain in the log as superseded history, not current design constraints.

**Reconciled.** Keep earlier ideas—coexistence, AI independence, body/wire imagery, distant machine activity—as optional subtext or atmosphere only. Use them when they make a mechanic or play experience more interesting; do not require additional worldbuilding, scenes, objectives, or special mechanics to justify them. The embodied brain interface and movement sandbox still fit. This narrative reset does not expand D21's implementation authorization: the bounded movement sandbox is still the only approved prototype until whole-project scope/schedule is agreed.

---

## D23 — Two new cross-class requirements: level design + 3D animation, and the prioritization rule

**Two new assignments use this project as the final product.** The initial 18-row brief came from the **programming class**; two more assignments come from separate classes and must land in the same deliverable:

**a) Level design.** A design document arguing for a level, with blueprints. Deliverable: `docs/LEVEL_DESIGN.md` (or equivalent) plus blueprint imagery. This is a standalone graded artifact — it needs to be readable as a design argument, not only as engine data.

**b) 3D animation.** 3 enemy characters in 3D, 1 of them a boss, with 8 animated actions distributed across the three (the exact per-character split is open; must add up to 8 distinct animated actions total). All characters are enemies (not neutral NPCs), and at least one is a boss-tier character.

**Prioritization rule (hers, verbatim intent).** "Recommended and not diminishing to the result: to make other parts of the game (like the 2 other bosses in requirements) less polished / focused. Really prioritize the delivery of those specific requirements." Interpretation: the programming-class brief still requires three bosses total, but only the boss that counts toward the animation-class requirement gets full polish. The other two programming-class bosses should be built to satisfy the requirement with deliberately lower polish/scope so time concentrates on the animation-class characters and the level-design document.

**Reconciled.** The programming-class three-boss requirement is unchanged, but the *distribution of polish* is now asymmetric: one boss serves double duty (programming + animation class) and gets the bulk of the character/animation work; the remaining two programming-class bosses are satisfied with minimum viable design and simpler animations/AI. The level-design document is a graded artifact independent of whatever level is actually built in-engine — treat it as a first-class deliverable with its own schedule slot. The open question is which of the three programming-class bosses becomes the animation-class boss; that decision shapes enemy design, arena placement and the blueprint content.

---

## Left mechanical (agent's call, not asked)

- Date interpretation is 2026-12-04 because the live project is active in 2026 and the stated deadline is December 4; `date` confirms Friday.
- Generic blocks are treated as prototype-only, not as final art, because Chloe explicitly allowed them to test early mechanics before art.

## D24 — After the first playtest: climb must top out, flight becomes a directional dash

**Her verdict (verbatim, 2026-11-13).** "i played the sandbox. feels awkward and bad. climbing doesn't let the player actually go over and on top of the wall, and flying is not meant to be a freefly without limits. we can have a quick dash flight that goes in any direction so the player can propell themselves up. i'm still thinking what the movement is going to be set as."

**Choice.** Climb gains a **mantle** so it ends standing on the ledge. The free-fly toggle is **removed** and replaced by a **bounded directional dash**: a short burst along the look direction that can be aimed up to gain height, with one dash per airtime and a cooldown, after which gravity owns the player again. `F` starts it; `Space` biases it upward.

**Her second instruction, same session (verbatim).** "let's keep testing but also developing more of the features. the awkward will be more filled out when there's stuff to do with all the planned mechanics."

**Consequence.** Movement alone is not where the feel question gets answered, so the slice that follows adds the first pass at D22's loop (hack console → security door → sentry drones → data spike). This is not a whole-project re-baseline.

**Explicitly still open.** "i'm still thinking what the movement is going to be set as" — the movement set as a whole is undecided. Dash speed/duration/cooldown, air-charge count, dash-on-look vs dash-on-input, and mantle duration are the agent's provisional defaults, logged in the ledger's Taste debt and expected to change on her next playtest.

**Note on the flight removal.** The 2026-11-12 prototype's sustained flight was never a design choice — it was the thing being compared against climbing. Its removal is not a reversal of a decision she made.

---

## D25 — Motor architecture decisions (mode B, round 1, 2026-11-13 21:28)

Asked after playtest 2, five questions batched, each with a recommendation and what it blocked. Her answers:

1. **Scope of this pass** — *(hybrid)* "Crouch/prone + walk/sprint tiers + wall hang + wall jump; climb/mantle rebuilt into the same motor; flight dash untouched." Every verb on her list gets a declared state; only these get tuned now.
2. **Camera policy** — "climb yaw free, pitch clamped, mantle allows for slight drift clamped while the short script plays." Not a full look lock on the mantle, and not free look either: a scripted arc with a small clamped drift.
3. **Dash** — "Dash along your movement input (horizontal), with Space adding the upward component; plus a world-space ground marker showing where the burst will put you." Looking up stops being how she goes up, which is the point: that was the cause of the disorientation.
4. **Climb and mantle pacing** — "Climb 4.2 m/s (from 3.2), mantle 0.5 s with a fast pull then a settle, reaching the ledge with momentum kept."
5. **In-view body** — "write the plans for hands + legs fully visible and building a placeholder body but don't implement it now. and considering in the controller architecture how the movement state has to animate the body rig."

**Settled by this.** The motor is rewritten as a state machine with one owner per concern (movement, camera, feedback) rather than extended branch by branch; the plan and its gates are `docs/PLAN.md` §10. The mantle's ambiguity is treated as a geometry-resolution bug with a contract: highest walkable surface wins, clearance checked against that surface, and a started mantle is committed and uninterruptible.

**Deliberately not settled.** Input keys for the new verbs (`C` crouch, `Ctrl` prone, `Space` wall-jump are proposed defaults), and every FOV/shake/camera-clamp number — all logged as taste debt for her next playtest. The flight dash's existence is still conditional ("maybe, undecided if we'll use it").

**Body rig: planned, not built.** Her explicit instruction. The part that *is* built this pass is the seam it needs — every state publishes a pose block and the four movement events — because retrofitting that later means reopening the motor.

---

## D26 — Mantle affordances authored at the level (mode B, round 2, 2026-11-13 21:45)

Her proposal, unprompted after reading the runtime mantle contract: "it would be better even for level design and the
feedback problems we have to actually have it deffined at the level where the player can mantle in relation to a wall- this
would be another architecture change and allows more options for the level design and movement. so the mantle contract test
wouldn't depend on where the player is looking ever, or checking clearence for the surface, those things were already
designed at the level." Then, asked how it is authored in the editor, three answers:

1. **Authoring unit** — "Per-ledge `MantlePoint` volume with an authored exit transform." A prefab kit can be built on top later; the per-ledge volume is the primitive.
2. **Gating** — "Only walls carrying mantle data are climbable — no data means no climb, so a wall can never be climbed into a top that has no exit." This deletes the failure class she hit in playtest 2 rather than guarding against it.
3. **Tooling** — "All three: gizmos, the click-to-place tool, and the validator that reports bad exits and climbable walls with no point."

**Consequences.** The runtime ledge probe, the highest-surface rule, the ray fan and the clearance test are all deleted; the
mantle target is authored data and look direction cannot participate. The validator becomes the place where "the level
already designed it correctly" is *checked*. Full design, data model, editor workflow and the implementation sequence:
`docs/PLAN.md` §10.5, §10.12, §10.14.

**Cost accepted.** Emergent mantling is gone: she mantles where the level says so. Every existing wall — and every imported
Quaternius piece later — needs a pass, which is why the placement tool is part of the same pass.

**Process.** Immediately after these answers she halted implementation: "halt, dont build now. just write plans." Two seed
files written before the halt were moved out of `Assets/` unpicked and uncompiled, and the pass now waits on an explicit go.
This is her standing rule (halt = stop writes immediately, wait for a go), not a change of direction.

---

## D27 — The movement feel pass: her eight decisions (mode B, 2026-11-17)

She played the S1–S7 build (P8) and answered with a change list instead of verdicts. Recorded as eight decisions, each
with her word for it. The full implementation plan is `PLAN.md` §11; the state is in the ledger.

| # | Decision | Her words (verbatim) | Replaces | Cost accepted |
|---|---|---|---|---|
| D27.1 | **The key map**: `Space` jump, **hold `Space` at a wall to climb**, `Space` while climbing = wall jump, `Shift` dash, `Ctrl` tap = crouch, `Ctrl` hold = prone, `Ctrl`/`Space`/`Shift` leave prone | "the keybinds are awkward. i'll tell you my prefered keybinds instead of what is defined now…" | `E` climb, `F` dash, `C` crouch, `Ctrl` prone, `Shift` sprint (§10.13) | `E` and `F` are unbound; `Space` carries three jobs, so the climb must **latch** or "space while climbing" cannot be a fresh press (Q‑A) |
| D27.2 | **No sprint key** — sprint is entered after a dash and held until speed falls under an absolute threshold | "notice no keybind to sprint defined, so changes to sprinting and velocities: after dashing, enter sprint until velocity is below some absolute threshold" | a `Shift` tier that was maintained while held | Sprint becomes unexplained by input: she cannot choose to run, only earn it with a dash. It also needs a ground-drag number, which the slide then shares |
| D27.3 | **Dash is horizontal only, along the movement input** | "change dash to only horizontal in the direction of input, dash won't get vertical, better for controlling within direction of movement with gravity, better legibility without any landing indicator" | any-direction dash with `Space` lift and a straight-up no-input burst (§10.7) | Loses the authored lift she asked for on 2026-11-13 (D25 round 1). Vertical travel is now jump only — the dash cannot clear a ledge from below |
| D27.4 | **The landing marker is scrapped** | "landing indicator itself is confusing, not accurate. prefer to scrap it" | the world-space ring built to answer playtest 2's "don't know where i'm landing" | The readability answer for playtest 2 is now "the dash is flat", not an indicator. If flat-plus-gravity still reads badly, the next answer is a different one, not the ring again |
| D27.5 | **Every speed +30 %** (walk was "dragging") | "walk speed still feels too slow, feels dragging, increase some 30% … actually increase by some 30% all other speeds too, and dash speed" | 3.2 / 6.0 / 1.8 / 0.9 / 20 / 4.2 | Jump height is **not** scaled (it is not a speed; scaling it would change which ledges are reachable). Wall jump is (+30 % → 5.2/6.5) and needs its own re-check |
| D27.6 | **Blended stance transitions** | "sudden change to the camera height when going into crouching or prone feels bad, prefer to add slight transitions between modes of movement" | capsule and eye height written in one frame | Capsule shrink stays instant (safe), growth is animated with a headroom re-check; eye height blends in the camera rig so every transition benefits |
| D27.7 | **Mantle lands at her own column**, not a fixed authored point | "prefer to mantle toward a position above the wall but in the same relative position (horizontally at the wall) as when the player started climbing and got to the mantle threshold" | D26's "ends exactly at the authored exit" for the **lateral** coordinate (the height and inset stay authored) | **Partial supersede of D26:** the level still decides where a mantle exists and how tall the ledge is, and nothing raycasts for a top surface — but one authored point now serves a whole ledge width, so a badly placed single point matters less and a badly placed *height* matters more |
| D27.8 | **A new movement mode: crouch slide** | "crouch slide, hold cntrl while sprinting or above a certain velocity treshold, or going at an angle downhill, sliding downhill, keeping momentum forward until friction with the floor lowers the velocity. jump or walk or dash or stop holding cntrl to stop sliding" | nothing — a new state | A new `MotorStateId` (the body rig's enum grows), a slope probe the controller does not provide, and a second consumer of "hold `Ctrl`" that has to be told apart from prone (Q‑B) |

**Her verdicts on what was built, kept because two of them are approvals, not complaints:** "climbing: ok 50%"; "climb->
mantle reads as one move ok"; "the added wall, green-cyan colored climbs and mantles ok". The 50 % is why the pass keeps the
climb/mantle scaffolding and changes the key, the band and the destination rather than rebuilding it.

**Inference to confirm (mine, not hers).** The amber wall's "sometimes didn't climb at all" is **arithmetic, not a bug**:
its authored grab band is `−0.2 … 3.2` against an exit at y 5.32, so the grab is legal only from feet y ≥ 2.12 — from the
floor there is no grab, ever. The green wall's band reaches its floor, which is why it worked. Fix and validator rule in
`PLAN.md` §11.7. Not measured in play mode: this session had play mode running and did not touch the scene.

**The five clauses that could not be built two ways — asked as one form, all answered the same session** (the option
text she picked is quoted, and it is the rationale, not a paraphrase):

| # | Clause | Her answer (verbatim) | Consequence recorded |
|---|---|---|---|
| Q‑A | `Space`'s three jobs | "Climb latches: Space at the wall starts it, releasing keeps you on it, a fresh Space press wall-jumps, Ctrl drops straight down" | For the first time climbing does not require holding a key for the whole ascent; `Ctrl` gains a second duty (drop) |
| Q‑B | `Ctrl` hold = prone vs slide | "Hold Ctrl: fast or on a downhill slope → slide; slow and flat → prone after 0.22 s; releasing mid-slide ends it into crouch/walk" | Speed and slope decide the mode, not a modifier key; prone is untouched in cost but now needs 0.22 s |
| Q‑C | No-input dash direction | "Toward the camera's forward, ignoring body yaw" | In this rig camera yaw and body yaw are the same value, so the reading is currently indistinguishable from body forward — the code takes it from the pivot so a later decoupled rig does not change the dash silently |
| Q‑D | Which moment fixes the mantle column | "The top-out threshold — where you are on the wall at the moment the mantle starts" | The mantle lands where her eyes were when it began, not where she grabbed |
| Q‑E | Bands must reach the wall's floor? | "No — keep the bands as they are; a high wall is grabbed from a jump or a higher ledge, not from its floor" | The amber wall's floor-level failure is **design, not a defect**: it is an airborne grab. Because the dash no longer gains height, the sandbox gets a 2.6 m approach step so the face keeps a jumpable entry, and the validator reports a band that starts high as a **warning**, never an error |

**One thing this answer costs, stated plainly:** the amber wall is climbable only from the air now. Before the dash change
its band was reachable by dashing up; with a horizontal-only dash that route is gone, so without the approach step the wall
would be unreachable and the complaint would come back as "it never climbs" for a second, different reason.

### My defaults in this pass (overridable, and recorded as taste debt)

Not hers, taken to make the plan buildable: walk bob 0.035 m scaling with speed · stance blend 0.18 s · prone hold 0.22 s ·
`groundDrag` 3.5 m/s² · `sprintExitSpeed` 4.0 m/s · slide 4.5 m/s / 8° / cap 9 m/s / flat friction 6 m/s² / steer 90 °/s /
capsule 1.0 m · the amber approach step's 2.6 m height and placement. Each becomes hers the moment she plays T5–T6 and says
otherwise. (No-input dash left this list: her Q‑C answer made it hers.)

---

## Still open (not decided here)

1. **Five optional mechanics** — parked until Chloe playtests climb/flight; then choose for fun and mechanical identity, using D20's former examples only if they help.
2. **Robot-enemy designs/behaviors and the three boss identities/placement** — fit the robot-AI setting; details remain Chloe's design choices. One of the three bosses becomes the animation-class showcase boss (D23); choosing which one shapes enemy design and arena placement.
3. **Reduced playable scope and schedule** — Chloe decides ambition/cuts after the movement playtest; whole-project work remains gated.
4. **Exact Quaternius pack/version and asset scope** — select after mechanics and scope are clear.
5. **Design document language** — Chloe decides before the document is finalized.
6. **Level-design class deliverable** — which level to argue for; blueprint format; language. Awaiting the class rubric/brief if there is one beyond Chloe's description.
7. **3D-animation class deliverable** — per-character split of the 8 animated actions across the 3 characters; which programming-class boss is the animation-class boss; whether the 2 non-boss characters are regular enemies or something else.

## Taste debt

- 2026-11-06 · P0 scaffold (mode A) · working slug `action-adventure` · decision needed: project title after theme.

---

## D28 — Transition grace: coyote time, slide on landing, buffered jump (mode B, 2026-11-17)

**Context.** Her fourth playtest. Two observations, one of them a defect: the corner readout shows `0.0 m/s` while the
state reads `Dash` — the dash is the only motor state that keeps its speed in a private vector instead of the shared
`PlanarVelocity` the readout reads (`PLAN.md` §12.1) — and she asked for the motor to forgive input that lands a frame on
the wrong side of the ground flag: "jumping from a cliff normally might be a problem for a player that just went out the
edge for 1 frame and now 'not on the ground' so their jump doesn't count", and "while airborne with speed holding cntrl,
will go into sliding right after the player landed- not just count sliding when the player is on the ground".

**Her rationale (verbatim from chat).** "dash should show the speed because movement like slide depends on speed";
"solving this, coyote time is for a small time frame where after the player is out the edge, they can still jump from that
time. also apply this for some movement transitions".

**The four answers (verbatim, one form).**

| # | Her answer | What it binds |
|---|---|---|
| Q‑F | "0.10 s — tighter; only floor flicker is forgiven, a deliberate step off a ledge can miss" | `coyoteTime` 0.10 |
| Q‑G | "0.10 s — only the Air→Locomotion handover gap is bridged" | `slideLandBuffer` 0.10 |
| Q‑H | "some data like 'last time since a coyote time was triggered' - then i'll know in which jumps it was affecting" | one `assist` line in the readout + assist counters in `MotorContext` |
| Q‑I | "in this pass but tigher at 0.1s or less" | `jumpBufferTime` 0.10, built with the rest (not queued) |

**What this replaces.** Nothing of hers: the slide's exit rule (only `!CtrlHeld` or `speed <= slideStopSpeed`) and the
"slide cannot be jumped out of" consequence both stand — coyote time adds no jump out of a slide, and that is recorded in
`PLAN.md` §12.3 as a named casualty with its one-condition cost. It *does* add a third member of the family she did not ask
for in her first sentence (the buffered jump), which is why it was asked and not assumed.

**Reconciled.** `PLAN.md` §12 carries the mechanism (one clock in `PlayerMotor.Update`, two latches in `MotorContext`, one
`Jump(height, assist)` verb, the zeroing rules), the three steps **T7** (dash speed), **T8** (the grace), **T9** (re-probe
+ her fifth playtest), and the seven probes T8 must show numbers for. `DESIGN.md` §3.3's slide row is stale against her
2026-11-17 correction and is rewritten in place during T7 — that file has no revision history by contract.

---

## D29 — Tower interior and dense terrace districts (mode B, 2026-11-17)

**Choice.** The world is the interior of a vast tower that narrows at the bottom and widens toward the top. Its central volume is visible from within—up, down, and across to the opposite inner walls. The player ascends through dense, varied terrace districts along those walls. The routes between places are discovered among the density rather than laid out as continuous curved walkways or as a sparse chain of obvious destinations. Wall openings and rooms create secondary paths. Some terraces reach outward into the central void at major landmark points of reference. The objective is at the top; near the ending, structures are destroyed and the tower breaks, and the final boss is fought among the ruins.

**Her wording (verbatim from chat).** "a huge tower, the world happens in the interior of this tower, and we can see the whole thing from the inside, up and down and the whole huge cylinder of it. this structure is smaller on the bottom and increasingly larger toward the top. the game happens at the margins of the walls, it's where we design the levels. sometimes there's openings and rooms going into the walls as secondary paths. there's huge distinct points of reference structures inside along the path, that can be seen from all sides when looking into the other walls of the interior of this tower, in this way the player feels a sense of progression and extrapolating the next steps when looking back at the landmarks before and ahead of their path. objective for the player is found on top of that tower, and toward the ending, a cinematic sequence of structures being destroyed and breaking the tower. the last level boss is fought in the ruins of this chaos"

**Clarification (verbatim from chat).** "continuous curved walkways is not it. separate terraces describe it better, but these areas are dense inside the building. not sparce where there's clearly one 'place where your're going' and the path to get there. the paths to get there should feel discovered among the density between these places, and variety between the 'terraces' themselves" · "sometimes reaching outward, at the landmark points of reference."

**Reconciled.** The tower interior is now the world structure in `DESIGN.md` §§1, 6, and 8: it expands upward around a vast visible central volume; play happens in dense, varied terrace districts along the inner walls, not on a continuous ring. Local routes are discovered among connected spaces, with wall openings and rooms as secondary paths. Terraces may reach into the central void at major landmarks. The objective is atop the tower, and the ending breaks the structure before the final boss fight in the ruins. The particular district layouts, landmarks, objective, and the level selected for the separate blueprint assignment remain open.

---

## D30 — The tuning surface describes numbers, never provenance (2026-11-17)

**Choice.** A designer-facing data sheet — currently `MovementProfile` and `FeedbackProfile`, and any asset like them —
names what a number *does* and in which unit. It does not carry who chose a value, on what date, or which decision
recorded it. Provenance stays in this log and the ledger.

**Her instruction (verbatim from chat).** "the .asset files for data rates, containing numbers about movement like i
asked in our plans- the labels were written over after i edited them, with text like 'her request - 2026-11-17' that was
not asked for, can be removed. these labels and data sheets should remain organized and clarified for when i need to
edit them."

**Replaces.** The practice of stamping agent provenance into `[Header]` and `[Tooltip]` text ("her request, 2026-11-17",
"(hers)", "D28", "her ceiling") while building the asset. The values were hers and the notes were accurate; the fault was
putting a build log on the surface she tunes from.

**Reconciled.** Both profile scripts were rewritten as data sheets: grouped by system in tuning order (body, speeds,
sprint, stances, jump and gravity, transition grace, dash, slide, climb, hang, mantle, wall jump, look), each field with a
short tooltip stating its unit and effect, and no dates, no decision IDs, no "hers". Both assets were re-saved so the YAML
order matches the Inspector. **No field, type or value changed** — proven by comparing every `public float/int` declaration
against `HEAD` (62 + 22, nothing added or lost, no default moved) and by diffing each asset's name→value map across the
save (72 + 32 keys, zero differences). The rule applies to future tuning surfaces in this project: when a number's
provenance matters, it goes in this file, and the designer's sheet says only what the number does.

---

## D31 — First playable tower slice and enemy scope (2026-11-17)

**Choice.** The first post-movement playable scope is one tower slice: one playable scene/level blockout plus only the enemy roles needed for that slice. Deepen both systems after the initial slice. Keep the full-height non-playable tower experiment separate as a reference; plan the playable slice separately.

**Her wording (verbatim from chat and the choice form).** "I suggest we go ahead with starting creating the scene and levels, and also elaborating enemies. then we work on building each of these systems deeper." · "One playable tower slice (one scene/level blockout) plus the enemy roles needed for it; deepen both after" · "Keep it as a separate non-playable reference experiment; plan the playable slice separately"

**What this narrows.** The first suggestion named a broad order. The selected form bounds its first step to one playable slice and its needed enemy roles, with deeper work later. The separate full-height experiment is not the playable slice.

**Reconciled.** `PLAN.md` §§5, 6, and 8 carry this as the first-slice direction for the post-movement scope/schedule re-baseline. D32 chooses its location as the lower-tower entry / first terrace district; D33 selects one melee pursuer for the initial encounter. The slice footprint/layout, pursuer details, wider enemy roster, requirement mapping, cuts, and phase gates still need to be set against the deadline.

---

## D32 — First playable slice location (2026-11-17)

**Choice.** Locate the first playable slice in the lower-tower entry / first terrace district.

**Her wording (verbatim from the choice form).** "Lower-tower entry / first terrace district"

**Reconciled.** This locates D31's one-scene playable slice. D33 selects one melee pursuer for its initial encounter; D34 sets its route shape as a rising sequence of dense terrace pockets with a landmark visible ahead. The blockout footprint, pocket connections, landmark identity/placement, pursuer details, wider enemy roster, requirement mapping, cuts, and phase gates remain open. The full-height non-playable tower experiment remains a separate reference.

---

## D33 — Initial enemy role in the first slice (2026-11-17)

**Choice.** Use one melee pursuer in the lower-tower entry / first-terrace slice's initial encounter.

**Her wording (verbatim from the choice form).** "One melee pursuer"

**Reconciled.** This settles only the initial encounter's role and count, not the enemy's identity, silhouette, attack strategy, full roster, animation assignments, or boss design. It does not determine where the sentry-drone prototype appears in later content.

---

## D34 — First-slice route shape (2026-11-17)

**Choice.** Route the lower-tower entry / first-terrace slice as a rising sequence of dense terrace pockets with a landmark visible ahead.

**Her wording (verbatim from the choice form).** "Rising sequence of dense terrace pockets with a landmark visible ahead (clearer ascent, less backtracking)"

**Reconciled.** This defines the first slice's high-level route shape while keeping the paths discovery-led and avoiding a continuous ring walkway. D35 selects this same slice for the level-design assignment. Exact footprint, pocket connections, landmark identity/placement, pursuer behavior, blueprint/document format, and the wider scope/cut/phase plan remain open.

---

## D35 — Use the first slice for the level-design assignment (2026-11-17)

**Choice.** Use the first playable slice as the level selected for the course's level-design assignment.

**Her wording (verbatim from the choice form).** "Use this same slice for the level-design assignment (Recommended — one design serves both, though the required blueprint/document still need to be produced)"

**Reconciled.** This avoids planning a separate assignment level: the same lower-tower entry / first-terrace slice will serve as the playable blockout and the subject of the level-design blueprint/document. The blueprint, document, format/language and rubric still need to be checked and produced; this choice does not remove those deliverables.

---

## D36 — Markdown-first level-design authoring; defer Notion gap (2026-11-17)

**Choice.** Author the level-design blueprint and design deliverable in Markdown; resolve the Notion gap later, when those artifacts are due.

**Her wording (verbatim).** "when we get to it- we'll write the blueprint and design deliverable in markdown and solve the notion gap later"

**Reconciled.** Markdown is the working authoring format for the blueprint and design deliverable. The previous class deliverable/rubric and the eventual Notion workflow remain to be checked before final submission; this decision defers that integration rather than claiming it is solved.

---

## D37 — Keep slice-first order and target full brief by deadline (2026-11-17)

**Choice.** Keep the first playable slice first, but target full course-brief coverage by 2026-12-04; estimate the remaining requirements before implementation.

**Her wording (verbatim from the choice form).** "Keep the slice first, but target full brief coverage by Dec 4; do a separate effort estimate for the remaining requirements before implementation."

**Reconciled.** The slice remains the first build target; the 18 game requirements and both cross-class deliverables remain in the deadline target. `PLAN.md` §6 records a provisional 103–171-hour estimate (137-hour midpoint) and its assumptions. D38 later clarifies that this estimate is not an availability commitment: work proceeds daily without a fixed hour budget, and full coverage remains a target rather than a guarantee.

---

## D38 — Daily organic progress; no fixed hour budget (2026-11-17)

**Choice.** Keep this project as Chloe's top priority through 2026-12-04, progress one step at a time each day without a fixed total-hours target, and assess near the deadline what was actually accomplished, following the directions she chooses to prioritize.

**Her wording (verbatim).** "can't really specify time budget myself. this project has my highest priority and is my only demand over the remaining days towards the deadline now. it'll be done when it's done, near the deadline with what will be accomplished, focused on the directions that I target to focus on. I'm not good at giving timed estimates, we'll figure it out each step of the plan more organically as we progress work on it daily."

**Reconciled.** D37's full-brief coverage remains the target, not a guarantee. The 103–171-hour estimate is retained as rough effort context only; it is not a user commitment, session quota or daily schedule. Work should progress phase by phase, with Chloe's priorities guiding each next step and the completed scope verified honestly at the deadline.

---

## D39 — The pursuer's body and posture (mode B, decisions-only, 2026-11-17)

**Choice.** One melee pursuer built as a radial five-leg machine — five legs on one core module, three joints
per leg (one at the core pivot, two further out), a claw or foot at the end, three of the five limbs carrying a
melee claw. It stands **1 m tall with all five feet level**, and it **rears to about 1.8 m to strike**.

**Her wording (verbatim from the choice form).** "1 m standing, and it rears to ~1.8 m to strike — it's small
until it commits, and the rear-up is itself the warning. Costs one held pose per attack, but the rise is the
thing her eye catches."

**Replaces.** Nothing decided before — D33 fixed the role and the count only. Her seed idea's "1m height
standing with all feet level" is now the *idle* stance rather than the whole encounter's silhouette.

**Reconciled.** The body drives itself: every foot is an IK target on a walkable surface and the core's
position and orientation are solved from the feet that are down, so the machine tilts and settles into
obstacles instead of fighting them. **The core is never posed by hand, and the rear-up is not an animation
override** — it is the legs pushing the core up (front feet planted close, the rear pair extended), so the
one rule that makes the body legible holds on a floor, a wall and a ceiling alike. Consequence for the build:
the rear-up must be solved procedurally in surface-local space, not authored as one clip; on a wall it reads as
the core pulling *away* from the surface while the striking limb reaches back at it.

---

## D40 — How the pursuer reads (mode B, 2026-11-17)

**Choice.** A **core light / eye that fixes on the player before any limb commits**, together with the
striking limb winding up and the body rearing.

**Her wording (verbatim from the choice form).** "A core light/eye that fixes on her before any limb commits,
plus the limb winding up. Readable at a glance from any angle, but risks feeling like a UI cue bolted onto a
body."

**Replaces.** The spec's "loosely defined front face, but not immediately identifiable" as the only reading cue.
The machine does have a face — a single light — but the face is not a side of the body.

**Reconciled.** Three layers, in the order the player learns them: **the eye says it has noticed her, the rear
says it has committed, and the limb that folds back says where the arc comes from.** Because the armed limbs
are spread (D41), the eye cannot answer the last question — only the limb can. Two consequences the build
inherits: the winding limb needs a cue that works in peripheral vision, since on a radial body a coil can
happen behind her (a limb-side light change and an audible arc); and the overhead case (D42) needs its own cue
or the first death from the ceiling will read as unfair, against pillar 4. Audio content is still TBD in
`DESIGN.md` §13, so the *sound* half of this is a build requirement, not yet a decision.

---

## D41 — The three armed limbs are spread evenly (mode B, 2026-11-17)

**Choice.** Distribute the three armed limbs around the body rather than clustering them into a front arc.

**Her wording (verbatim from the choice form).** "Spread evenly around the body — there is no safe side, so
flanking is a real risk and she has to read which limb is winding up rather than assume a back."

**Replaces.** The option of an implied front the player could learn and flank.

**Reconciled.** **There is no safe side**, which makes the pursuer's answer to positioning be timing rather
than geometry: the player survives an exchange by reading the wind-up, not by standing somewhere safe. It also
keeps "no identifiable front" honest — the machine has a face (D40) but no protected back. The counter-pressure
lands on D43: with no safe side, the console is the only answer that does not require winning the exchange.

---

## D42 — It strikes from whatever surface it is standing on (mode B, 2026-11-17)

**Choice.** The pursuer can strike from any surface it stands on — floor, wall or ceiling — not only with its
feet on the player's floor.

**Her wording (verbatim from the choice form).** "It can strike from any surface it's standing on — including
arriving on a wall beside her and slashing down. Much stronger pressure and it makes the wall path matter in
combat, but she has no answer to it until the ranged/magic weapons and wall-run exist."

**Replaces.** The narrower rule that walls and ceilings would be travel only.

**Reconciled.** The threat volume is surface-relative, so its vertical reach is the design's main pressure.
Two build rules follow from the risk she accepted:

1. **A strike is only legal when its arc can reach her** — so a wall or ceiling strike happens only from a
   surface *adjacent* to her, which also puts the machine inside her own melee reach. That is what keeps her
   answer to a wall attack existing without adding the ranged weapon or wall run first. It bounds the
   advantage to arrival direction, not to untouchable attack positions.
2. **Arrival must be announced** on every surface, ceiling included (D40), because she cannot follow it there:
   `ClimbState` only exists at authored mantle points and there is no wall-run state among the eight built
   states. Unannounced arrival is the failure mode that makes this decision feel unfair rather than strong.

Walkability is authored, not discovered: the blockout declares the surfaces the machine may walk (the same
discipline as climbing being gated on mantle-point data), and nothing raycasts for a surface to climb.

---

## D43 — Two ways the first encounter ends (mode B, 2026-11-17)

**Choice.** The encounter ends by **melee kill**, or by a **console that shuts the pursuer down**. So the
slice's first fight teaches the first weapon *and* the brain link.

**Her wording (verbatim from the choice form).** "Melee kill, but a console in the encounter can also shut it
down — so the same fight teaches both the weapon and the link, at the cost of one more console and wiring."

**Replaces.** D33's initial encounter being a weapon-teaching target only; the link's first lesson is no longer
parked on doors and sentries alone.

**Reconciled.** The console is the answer for a player who cannot win the exchange — which matters more than
usual here, because D41 leaves her no safe side to retreat to. That collides with `DESIGN.md` §3.6: the link
costs about 1.6 s standing still, in front of a machine that can arrive from above (D42). So the console
cannot be reachable at all times or the link is never survivable, and cannot be unreachable or the alternative
answer does not exist.

**Deferred, not open (same session).** *What makes the link window survivable* was put to her as the blocking
question and she deferred it: "we'll rework the hacking links when we get to it." So the console's placement in
the encounter is unset for now and the melee kill is the only end the blockout can route. **D44 then changes
this entry's weight:** with combat made a cost, the console stops being a fallback and becomes the answer the
game prefers.

---

## D44 — Combat is a cost, not a ladder; the loop is movement and stealth (mode B, 2026-11-17)

**Choice.** **Severely limit combat.** The core loop is built around **movement and stealth**. Direct combat is
one of the loop's **risks and never one of its rewards**, and its only function is **eliminating one immediate
threat** that stands between her and a line through the room.

**Her wording (verbatim from the choice form, answering the link-window question).** "we'll rework the hacking
links when we get to it. actually a much more pressing decision which is currently just assumed is a combat
system- i'd actually severely limit combat and have this game focused more on movement and stealth mechanics
core loops. and direct combat being one of risk and non rewarding besides eliminating one immediate threat.
we'll continue defining the core loop forward"

**Replaces.** The balanced weighting D22 carried ("fun movement, hacking and combat mechanics") and
`DESIGN.md` §4's three-rung ladder, where combat was the third and cheapest rung of a reward order. Combat is no
longer a rung at all; it is a price. Also replaces the assumption behind the whole first encounter's framing:
the pursuer is not a fight to be won well, it is an obstacle to be solved or paid for.

**What the brief still requires** (checked against `docs/ASSIGNMENT.md` before recording, since "limit combat"
could strand a graded row): first-person camera with **melee, ranged and magic**; **ranged and melee enemies with
a five-state FSM**; **three boss fights in arenas**. None of those requires combat to be frequent, rewarded or
the game's spine. So the pivot is compatible — but it moves load:

1. **The three boss arenas become the game's only mandatory combat**, and carry the combat budget: melee, ranged
   and magic are exercised there, at depth, because nowhere else forces a fight. Requirement 6 gets heavier;
   rows 1–3 and the traversal rows get lighter.
2. **Stealth stops being "a modifier, not a state"** (`DESIGN.md` §3.3) and becomes the spine of the loop. That
   makes a real perception model load-bearing, and it is currently TBD in §5 — it is the next decision surface.
3. **Row 17 ("+5 mechanics of her choice") gets its first content**: stealth mechanics are the natural candidates
   now, where before they were unassigned.
4. **Nothing pays out for a kill.** No drops, no score, no progression from combat; the reward for removing a
   threat is the path it was blocking. Kill-based incentives are out of the design.
5. **An enemy in a traversal district is an obstacle, not a fight.** The player's preferred answer is to route
   around it, slip past it, or turn it off; fighting it is what she does when the room has already failed her.

**Reconciled.** `DESIGN.md` §1, §3.4, §4 and §5 carry this; `PLAN.md` §4 rows 10 and 17 now name it. **Left open,
and hers:** the perception/stealth model, what replaces combat as the loop's payoff, how the three bosses carry
the combat depth, and — as she said — the core loop continues to be defined going forward.

---

## D45 — The pursuer's flee is vertical (mode B, 2026-11-17)

**Choice.** When badly damaged, the pursuer **climbs out of her reach** — onto a wall or the ceiling — and waits,
returning when she disengages. The surface rule *is* its flee behaviour.

**Her wording (verbatim from the choice form).** "It goes where she can't: badly damaged, it climbs onto a wall
or the ceiling and waits, then returns when she disengages. The surface rule becomes the flee behaviour and it's
instantly readable. Costs a way to force it down — the encounter must give her one, or it stalls."

**Replaces.** Nothing prior; this fills in two of the five FSM states for this body, which D33 left open.

**Reconciled, and the cost she named is already paid by D44.** "The encounter stalls" stops being a defect the
moment combat is non-rewarding: a player who cannot finish the fight is *meant* to leave, and the machine waiting
overhead is the game telling her the room is still hers to route through. The forcing answer, if she wants the
kill, is the console (D43) or waiting it out. So the blockout needs no special "bring it down" verb — but the
machine must visibly *give up* the room when it retreats, or the retreat reads as a stall rather than a release.

---

## D46 — The wind-up is the dodge window (mode B, 2026-11-17)

**Choice.** A slash **misses her if she moves during its wind-up**. The fight is solved by timing and reading,
not by standing in the right place.

**Her wording (verbatim from the choice form).** "The wind-up is the dodge window: dash or move during it and
the arc misses, so the fight is timing. Keeps 'movement is the argument' true in combat. Costs a wind-up she
must learn, so it has to start generous."

**Replaces.** The alternative arcs: locked-to-position (any movement beats it) and tracking (no dodge at all).

**Reconciled.** This is pillar 1 applied inside combat: the answer to the machine is a movement read, which is
exactly what D44 wants a fight to cost her. Two build consequences: the arc does **not** track her, so an evaded
slash must be visibly spent (the limb continues into nothing) — otherwise she cannot tell she escaped; and the
**wind-up duration is the fight's dominant number**, so it is the first entry on the tuning surface and starts
generous, per her own cost line.

---

## D47 — Tower kit: one terrace band at a time (mode B, 2026-11-18)

**Choice form, selected options (verbatim, rationale included).**
- “A terrace band at a time, each with its own pockets and routes — easy to isolate, but routes between bands need explicit connections”
- “A separate kit workbench with one terrace pocket — fast to rearrange, no commitment to a playable layout”

**Chloe’s critique (verbatim).** “first it should look and feel like a colossal megastructure. in the scene the tower was just 180m tall and i think that's short. bottom start of the tower has higher density than the top looking sparse, just really because the bottom was smaller and needs more to fill in at the higher levels- that should be taken into account. but generally the scene felt empty and useless because the functions of a playable level don't exist in it yet, but ok that's what we fix when designing the actual levels”

**Replaces.** The 180 m showcase as a scale or density target. It stays intact as a reference (D31), not the starting scene or an acceptance gate. D29’s dense pockets and flared interior still stand: wider upper bands need more local content, not the same small allotment spread farther apart. D31–D36’s playable entry-slice and blueprint obligations still stand; a kit workbench does not satisfy either.

**Left mechanical.** Save individual prefab instances under independently inspectable band groups; use native scene editing and Undo when available. Keep cross-band connections explicit when a second band is designed, rather than inferring them from height or mesh contact.

**Still open (Chloe).** Overall dimensions and scale cues, how to distribute density in upper bands, and what the first playable pocket is for. The playable pass owns game functions and route/encounter design; the workbench owns the authoring loop only.

---

## D48 — Three movement defects fixed as defects, not feel (2026-11-18)

**Her report (verbatim, one message per line).**
- “if i dash and not have any other input direction, the player in sprint tier keeps sliding for a long distance across the surface like there's very little friction. weird because when not pressing any buttons on the ground the player really expects to not move at all”
- “wall climbing bug: when i'm up on the wall and on the edge where the mantle lands, if i press space to jump- it's like the mantle and climbing position locks go in effect again, even that it seems i'm not looking at the wall at all- i'm above the wall- then the camera locks and spins the camera 180 degrees backwards or back to that mantle position”
- “walk bobbing: there seems to be something wrong with the function for bobbing, no matter what i tune in the settings, the actual frequency of bobs doesn't change. changing the smoothing and exponent seem affect the amplitude but not the frequency. the problem of weird looking bobs is high frequency, frequency of this subtle movement feedback needs to be lower.”

**Choice.** All three are treated as defects of the built layer, not as a new feel round. The numbers the fixes
needed were already on the surface, except the bob's rate:

1. **A sprint with no direction held brakes at `groundAcceleration`** (24 m/s²), the same deceleration a walk uses;
   `groundDrag` (3.5 m/s²) still bleeds a sprint while input steers it. This reuses the existing stopping number rather
   than adding a knob, per the standing bias to fewer, clearer values.
2. **A mantle grab requires standing in front of the authored face.** `Covers` now rejects a zero horizontal offset
   (standing on the wall) and any offset on the inward side of `EntryNormal`. The facing test stays as it was — it was
   never wrong, it was just insufficient.
3. **The mantle camera script never turns yaw more than 90°** in its committed half second; when the exit lies
   behind her, it keeps the yaw she is holding.
4. **The walk bob's rate is `FeedbackProfile.bobFrequency`, in cycles per second, default 1.6**, and it drives
   `BodyPose.BobPhase` while she is grounded and moving. Speed still changes depth only. 1.6 is my value, chosen as
   the lowest rate that still reads as a step cycle at walk; it is hers to change in the asset (D30).

**Replaces.** The stride-driven bob phase (`speed × 1.6` turns per metre, 6.65 Hz at walk) and the assumption that a
facing-into-the-face test is enough to identify a legal grab. Nothing about the accepted 2026-11-17 feel set moves:
speeds, dash, mantle timing and the stance numbers are untouched.

**Reconciled.** The tuning surface stays the only place to change them: `groundAcceleration` and `groundDrag` in
`MovementProfile`, `bobFrequency` beside the other bob fields in `FeedbackProfile`. No new input, no new state, no
new public verb. The probe (`docs/tasks/2026-11-18_movement-probe.md`) is the movement gate from this pass on:
15 checks, 15 pass, after reproducing each report first (6.93 m coast; Climb + Mantle and a 180.0° turn; 6.47 Hz),
and with the mantle-yaw guard mutated out to prove that check can fail.

**Still open (Chloe).** Whether 1.6 Hz is the rate she wants, and whether a sprint with input held should keep its
current long glide — both are one asset edit each, and her replay is the closing evidence.

---

## D49 — The kit is extracted from the first slice, not designed before it (mode B, 2026-11-22)

**Her verdict (verbatim).** "i see the kit. it sucks. it's just the most basic boring grey pieces. needs better"

**Her order (verbatim).** "first, ok then we could start with making the first slice of the tower, have the pieces we
want on it, figure it out aesthetically and go from there"

**Choice.** The four starter prefabs (`Deck`, `Link`, `Wall`, `Portal`) are **fixtures, not art**, and the build order
runs the other way round: one pocket is authored to the intended look first, the piece vocabulary and material family
are **extracted from that pocket**, and only then is the slice blocked out at scale. The kit becomes "the kit" at the
end of that step, not the beginning.

**Why.** A piece is judged in a view — 1.6 m eye height, the zone's fog, a rail in front, a landmark behind — and a
vocabulary designed before anything is placed is a guess about that view. Four 4 m boxes are what that guess looks
like. The cost accepted: the first pocket is authored twice (once to find the look, once with the final pieces),
which is cheaper than committing a piece set nobody has seen.

**Replaces.** The implicit assumption inside D47 that the workbench's prefab set would be *extended* into the level.
D47's authoring loop (one terrace band at a time, separate one-pocket workbench, explicit cross-band connections)
stands unchanged; only the order of pieces-versus-level inverts.

**Diagnosis built into the plan.** "Boring grey" is three separate budgets, and `PLAN.md` §13.2 runs them in cost
order before anything is modelled: no materials (hours) → no human-scale witness in the pocket (hours) → box-level
shape (days). The look pass decides which of the three is actually being complained about, on rendered captures.

**Still open (Chloe).** Which reference look, per dimension (PLAN §13.12 Q1); the slice's footprint and pocket count;
the landmark's identity and placement; whether the four prefabs are replaced or extended (my recommendation: replaced).

---

## D50 — The pursuer's discrete actions become animation clips; the gait stays procedural (2026-11-22)

**Her requirement (verbatim).** "add to the document that the melee pursuer needs some modification, and included
seeing animation clip assets for it"

**Choice.** The melee pursuer is no longer procedural-only. Its **discrete actions become authored `.anim` clips on a
rigged body** — blade swing, rear-up and wind-up, stagger, collapse on death, shutdown drop — while its **locomotion
stays procedural** (IK gait on solved feet). Its body also stops being final: the arena version is the shape the
mechanics were proved on, and the modification's content is hers and open.

**Why the split.** A radial five-leg gait has to hold on a floor, a wall and a ceiling, and §5.1's one rule is that
the legs drive the body. That is not a clip set, and authoring one would break the rule the design rests on. The
discrete actions are the opposite: they are exactly what clips are for, they are what the grader can look at, and five
of the animation assignment's eight required actions live here.

**Replaces.** `DESIGN.md` §12's claim that the pursuer's locomotion and actions are all procedural, and the
assumption that the arena body was the final asset. Nothing in D39–D46 moves: posture, telegraph, armed-limb layout,
surface rule, both endings, the vertical flee and the wind-up-as-dodge-window all stand.

**Consequences.** This is the project's **first rigged asset**, so it carries model, rig, import, Animator and the
brain's calls into clip playback — the largest single item in `PLAN.md` §13 (~12–20 h) and the one flagged as most
likely to be cut. The gait's numbers in `PursuerProfile.asset` stay hers.

**Still open (Chloe).** What the modification changes (proportions, plating, silhouette from below/above/across a
terrace), and whether the rig-and-clips step stays inside the slice budget or moves after the graded document.

---

## D51 — The tower's detail is infrastructure nobody explains (mode B, 2026-11-22)

**Her words (verbatim).** "energy poles transporting energy, exageratedly tangled and with the hanging attachments
that looking at it in the landscape every day nobody is really understanding where the cables go, what do those the
boxes do? they're just out of the way, so i don't have to bother knowing. looking at it longer is not helping my
understanding. just know they serve some purpose"

**Choice.** That is the identity rule for every piece of the tower: power is carried on poles whose cables are
tangled past legibility, with attachments hanging off them — boxes, clamps, canisters — whose purpose is never given
and never needed. Detail sits **out of the way**: overhead, at the edges beyond the walkable line, behind the route.
Nothing may be labelled, diagrammed, or made symmetric enough to imply a system the player could complete.

**Why it is the right rule, not just a taste.** It answers "boring grey" at the level the complaint was made —
density — while removing the most expensive trap in game art: detail that has to be legible. Unreadable mechanism is
authored in an afternoon and reads as *place*; legible mechanism is a design job per object. It also gives the
pursuer something to arrive out of, and it makes the tower's age and ownership tellable without a single line of
narrative.

**Consequences.** Every kit piece carries conduit, clamps or hanging mass as part of its construction, not as
decoration added later; the vocabulary in `PLAN.md` §13.4 inherits it as a rule. The player's route stays clear —
infrastructure frames the walkable line rather than occupying it.

---

## D52 — The structure is the player's interface (mode B, 2026-11-22)

**Her words (verbatim).** "the diegetic base of the player's interface extends to the whole structure. it's a
stealth game, and when the enemies are looking for you, or are certain of your location and in pursuit, the walls
react. not actively, but they display the information that the structure have. lights that run at the bottom edge of
walls glow brighter red in the whole structure, then 3 streaks of light and pulsing lights increase the tension for
the player, knowing that they're being hunted."

**Choice.** The largest diegetic readout in the game is the building. Three states, and they are lighting states
rather than UI: **calm** — ambient work light only; **suspicion** — the strip along the bottom edge of every wall
brightens toward red, across the whole structure rather than the room she is in; **confirmed pursuit** — three
streaks of light run the structure's length and the lights begin to pulse, tightening with the pursuit. It never acts
on her; it displays what the structure already knows.

**Why.** It converts the stealth/perception model — the loop's spine since D44, and still TBD in its own right —
from an invisible system into architecture, so the player reads threat without a HUD and without a metre of UI. It
also gives the level a job no static art can do: the same corridor is calm, and then it is not.

**Consequences.** The emissive base strip is part of every wall piece's construction (a kit rule, not a decal), the
alert driver is one global value the level can set, and the alert layer has to survive being seen at both 1.6 m and
across the interior — which is why it becomes the only saturated colour in the frame. `DESIGN.md` §10 gains the row
and §11 rule 2; `PLAN.md` §13 T1 shows the calm and hunted states, T4 builds the driver.

**Still open (Chloe).** The pulse rate and the exact red, and whether the three streaks read as the intended signal
or as decoration — that verdict is on T1's captures.

---

## D53 — Spaces are corridors, and the infrastructure hangs from the structure (mode B, 2026-11-22)

**Her words (verbatim).** "the poles look completely out of place in this interior. the description of lighting poles
(literal poles) was the part of the description to not take literally. but as the idea describes the cables have to
hang from somewhere, ok. they should go attached to walls, traversing also across the ceilings, between adjacent
walls" · "i want to see narrow hallways and corridors - non-straight paths, some mazes like corridors" · "panels on the
floor can be more dense for visual interest" · "1. surface A because it's darker. could even be darker to my taste"

**Choice.** Three corrections to T1, all of them mine to have got wrong:

1. **No poles.** The "energy poles" in her brief were the idea of carried power, not a piece of furniture. Cables
   attach to walls and ceilings and span between adjacent walls; a pole standing in a corridor would be an object in
   the way of the walk. D51's tangle survives — it hangs from the building instead.
2. **Corridors, not halls.** 2.4 m is the working width, the path turns and forks rather than opening into a room,
   and some of it should read as maze before it reads as route. Corridor height changes matter as much as plan does:
   a lowered ceiling changes a space without moving a wall.
3. **Surface A, darker still.** The palette baseline is A's structural mass, and the render was not dark enough for
   her. Dark is the point: the alert layer has to be the only saturated thing in frame.

Floor plating is denser (1 m plates, alternating tones) and is now part of every floor piece, not an afterthought.

**Consequences.** The piece vocabulary in `PLAN.md` §13.4 gains corridor pieces — straight run, corner, junction,
alcove, lowered-ceiling section — and loses any free-standing prop pose. `DESIGN.md` §8 gains the corridor rule and
§11 rule 1 is rewritten around the structure as the frame.

---

## D54 — The alert is a transition, not a state (mode B, 2026-11-22)

The transition still matters; the lighting behavior described here is superseded by D56 (full red takeover).

**Her words (verbatim).** "alert red lights don't read much like the desired. but i'd like to see the transition of the
environment from a default low light mode, to all red lights blinking- that change would be a big sign of alert"

**Choice.** D52's three states stay as the ladder, but the deliverable changes: what has to work is **the change**, and
the tell is that the wing is lit for work and then is not. The normal warm lighting drops first, the wall base goes red
and stays solid, the streaks light, and then **every** red light in the structure blinks on an alternating phase. A
player who arrives in an already-red corridor has missed the effect, which is why the transition is authored as a
timed sequence rather than a swapped material.

**Consequences.** The alert is a driver, not a look: one alert value plus a blink clock, and the lighting states are
functions of both. T1 renders the sequence as a 6-second clip because a still cannot answer this. The system lands at
`PLAN.md` §13.6 (T4), and it has a hard requirement that came from this: the calm state must be lit well enough to be
worth losing.

---

## D55 — Every prop does a job, and the geometry hides things (mode B, 2026-11-22)

**Her words (verbatim).** "reading as clutter if they don't have any function at all. like the ladder that goes
nowhere. but generally yes the props enhance the scene better" · "we can break the walls, floors and ceilings with
alternates that contain hiding crevases and corners. that in the player could hide in but also unknown dangers" ·
"3. density ok. not more than this"

**Choice.** Two rules that pull against D51 and sharpen it:

1. **A prop earns its place by being used.** The ladder has to reach a ceiling hatch; the crates sit under the service
   panel someone brought them for; the spool feeds the tray above it; the drum sits on a drain. Strange is fine;
   idle is not. An object that could have been put anywhere reads as clutter at any level of detail.
2. **The geometry hides.** Recesses, alcoves, floor openings and ceiling cavities are part of the construction, sized
   so the player can stand inside them, close enough to the walking line that stepping in is the obvious move — and
   dark enough that what else might be in one is unknown. Hiding is a property of the level, not a prop.

Density is settled at what the corridor carries now: it does not go up.

**Consequences.** Every prop placement now has to name what it serves; the piece vocabulary gains the alcove, the
recessed alternate and the floor opening; and stealth gets its first real affordances (with the perception model still
open, question 11).

---

## D56 — Accepted corridor reference; build reusable authoring systems next (2026-11-23)

Chloe accepted the corridor/room study and the low working light as the baseline. At confirmed alert, **all
environmental lights and emissives turn red**, including ordinary work fixtures; this supersedes the work-lamps-
remain-warm behavior in the prototype and the earlier accent-only transition. Preserve the cable density while
varying cable shape and requiring real attachment for spans and hanging objects.

**Scope change:** the study is reference, not a scene to polish. Build shared authoring systems so agents can
assemble bulk sections and Chloe can refine them in Unity without losing her edits on regeneration. The
[architecture plan](TOWER_AUTHORING_ARCHITECTURE.md) specifies the proposal and its gates. No build is authorized
by writing the plan. Her original wording is in the [session log](sessions/2026-11-22_tower-slice-look-and-pursuer-clips.md).
