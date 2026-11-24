# Project ledger — action-adventure

Updated: 2026-11-23 09:50 (-03) · branch `motor-rewrite` · session logs: `docs/sessions/2026-11-23_tower-section-builder.md`, `docs/sessions/2026-11-23_tower-authoring-verification.md` · commits `545a848`, `8f46d93`, `3693411`, `abe3640` (the verification doc, HEAD) · `origin/motor-rewrite` is **32 behind**, worktree **120 paths** (confirmed by the 2026-11-23 22:37 nightly review)

**How this file works.** It holds only what is true about the project **now**. Each session writes its
own log in `docs/sessions/` and, at that session's close, consolidates it into this file; the log stays
behind as the dated record. So there are no dated status blocks here, no stacked verifications, no
superseded next-actions — those live in the session logs and in git. Reasoning and her verbatim wording:
`docs/DECISIONS.md`. Intent and schedule: `docs/PLAN.md`. What the game *is*: `docs/DESIGN.md`.

## Status

**Active**, working a slice-first plan against a hard deadline. The movement work is **closed and
accepted** — the motor rewrite plus eight feel rounds, her verdict 2026-11-17: "i'm satisfied with the
movement like this for now". Branch `motor-rewrite` holds all of it, **not merged**. The merge is hers
(`mode-b-2026-11-13` is the revert point).

The first playable content target is still: **one playable tower slice** — the lower-tower entry / first-terrace
district, routed as a rising sequence of dense terrace pockets with a landmark visible ahead, with **one
melee pursuer** in its initial encounter. The same slice is the level-design assignment's subject (D35),
authored Markdown-first (D36). **No playable tower scene exists yet.** Three generated authoring scenes
exist — `ValidationSection`, `ServiceBend`, `EntryBlockout` — and `EntryBlockout` is a **blockout draft with
markers only**: no player rig, pursuer, console wiring or encounter, and one band rather than a rising
sequence. The `00_TowerInteriorExperiment` showcase stays untracked and outside Build Settings. What runs
today is still the movement sandbox and its prototype slice.

**Tower authoring is built** (2026-11-23, offload): the shared section builder, cable authoring, unified red
alert, and the second-section/playable-draft half of the architecture's build order. Three scenes build from
recipes through one editor service (`ValidationSection`, `ServiceBend`, `EntryBlockout`); `EntryBlockout`
declares the seam `entry-to-service`; cable runs are `module:socket` anchored and baked; every environmental
light and emissive is bound to the alert controller and turns red at Pursuit. The gate is green
(`Logs/TowerAuthoring/authoring-gate.json`): 3 cable families, 0.0000 m endpoint error, deterministic repeat,
bad anchor and orphan lock refused, pin stable, rotated mantle accepted and its original direction rejected,
0 warm/unbound fixtures at Pursuit on all three scenes. Doc: `docs/features/tower-authoring.md`; architecture
status: `TOWER_AUTHORING_ARCHITECTURE.md` §5. **Not done:** the playable encounter, a cross-band connector,
the human Scene View pass, and the density comparison against the accepted look study.

**Independently verified 2026-11-23 (second pass).** The authoring gate re-ran **byte-identical** through the real menu; all three recipes validate (3/4/5 placements, 4/4/5 cables), each scene's `recipeRevision` matches its recipe SHA-256, and placement output is deterministic. At Pursuit every scene has **0 warm lights, 0 non-red emissives, 0 lights or emissives outside the controller** (entry 40/5/35, service 31/4/27, validation 23/3/20) and restores calm exactly; recipe mutants and unbound/baked fixtures are refused; play mode registers the rotated mantle `(-1,0,0)` and 40 fixtures at Calm. **Two gaps found:** cable density is **0.70 m/m against the accepted study's 7.57 m/m (10.7× sparser)**, and the alert controller is **per section**, not the one tower-wide state/clock the architecture specifies. Proof JSONs also omit cable counts and the alert audit. Probes: `docs/tasks/2026-11-23_tower-authoring-verification.md`.

**The pursuer is designed** (D39–D46, one decisions-only pass): a 1 m radial five-leg machine that rears to
~1.8 m to strike, three armed limbs spread so there is no safe side, a core light plus rear plus limb-wind-up
telegraph, a strike legal from any surface it stands on and beaten by moving during its wind-up, a vertical flee
(wall or ceiling) with a return when she disengages, and a console that can shut it down.

**D44 changed the game's shape in the same pass:** combat is now **a cost, not a reward** — the loop's spine is
movement and stealth, a fight exists only to remove one immediate threat off a line, and the three boss arenas
are the game's only mandatory combat. Combat frequency, kill rewards and the old three-rung reward ladder are
gone from the design; stealth and perception are now load-bearing instead.

**It is built** (2026-11-18, offload): `Assets/_Project/Scenes/01_PursuerArena.unity` holds the five-leg body on
seven authored faces — floor, ceiling, four walls, one ledge underside — driven by `PursuerBrain` over
`EnemyBrain` and `MeleeSlashAttack`, with a procedural gait, a procedural rear-up, a frozen-arc strike and the
vertical flee. Her first look (2026-11-18) approved the body ("it looks cute ! i think they're adorable") and found
one real bug: it **crawled while walking**, because the leg-reach limit was applied every frame instead of to the
rear-up only. Fixed the same morning, together with the two things she asked for: a **`PursuerProfile` data asset**
holding every tunable number, and a **debug rig** (F1 overlay, T command mode, click a face to send the body there
— walls and ceiling included). Gate now **24 checks, 24 pass**, in the open editor as well as a player build
(`docs/features/pursuer.md`, `docs/tasks/2026-11-17_pursuer-build.md`). Still **not placed in a slice**, **not wired
to a console**, and every number is a default she is now tuning.

Undecided, and hers: the slice's footprint and pocket connections, the landmark's identity and placement, the
pursuer's tuning numbers, the wider enemy roster, the **stealth/perception model**, what replaces combat as the
loop's payoff, and the cut/phase split for the rest of the brief. The core loop is being defined forward
(D44 — "we'll continue defining the core loop forward").

**Three movement defects she found on 2026-11-18 are fixed and gated** (D48): a no-input dash now stops on the
ground instead of coasting, a mantle grab is refused from the ledge above the wall it belongs to, the mantle camera
never turns more than 90°, and the walk bob's rate is a setting (1.6 Hz default) instead of a speed derivation that
ran at 6.5 Hz. Reproduced first, then measured: `docs/tasks/2026-11-18_movement-probe.md`, **15 checks, 15 pass**.
Her replay is the closing evidence.

## Next action

**Review the `EntryBlockout` draft and judge the look.** Open `Assets/_Project/TowerAuthoring/EntryBlockout.unity`
(clean, out of play mode), use the palette's alert preview to step Calm → Search → Pursuit, and look at the
terrace, the cables and the red takeover. On her verdict, the next build is the **pursuer encounter** in that
draft — a rigged/modified pursuer prefab with its `.anim` clips (D50), its post marker, the console, and the
authored surfaces it may walk. The automated half of the verification pass is done
(`docs/tasks/2026-11-23_tower-authoring-verification.md`); what remains before that wiring is her Scene View
walk of the critical path with a temporary player rig, batch parity, and a rebuild-preservation replay. **Judge
the cable density first:** 0.70 m/m here against 7.57 m/m in the study she accepted, so the draft may need a
density pass before or with the encounter.

**Stopping point:** authoring milestones built and committed; automated verification complete (density gap
open); no playable encounter, no cross-band connector, and no human Scene View pass yet.

### Phase list

- **P0 scaffold** — done (`fbc2333`).
- **Movement sandbox and first gameplay slice** — built and probe-verified, then superseded by the motor
  rewrite; both survive as prototypes (`docs/features/movement-sandbox.md`, `gameplay-slice.md`).
- **Motor architecture rewrite (P1–P7)** — built 2026-11-13 on `motor-rewrite`, every behavioural gate
  probed the same night; **not merged**.
- **Movement feel pass and transition grace (P8, T1–T8)** — built, probed, **accepted 2026-11-17**. Closed.
- **Melee pursuer (body + brain + arena + tuning rig)** — built 2026-11-18, then fixed and instrumented after her
  first look: profile asset for every number, F1/T debug rig, walk-crawl bug fixed. Gate 24/24. Not placed in the
  slice, not wired to a console.
- **Tower authoring systems** — **built 2026-11-23** (`545a848`, `8f46d93`): shared section builder, cable
  authoring/baking, unified red alert, second section with a named seam, and the `EntryBlockout` draft with
  terrace, markers and one authored mantle. Gate green; doc `docs/features/tower-authoring.md`. Automated
  verification 2026-11-23 passed the code, alert and mantle checks; **cable density is 0.70 m/m against the
  study's 7.57 m/m**. Playable encounter, cross-band connector and human Scene View pass remain.
- **First playable slice: entry blockout → integrated encounter** — `EntryBlockout` draft exists (5 modules,
  5 cable runs, 40 fixtures, 6 markers); pursuer, console and encounter not wired. Footprint, landmark,
  perception and the pursuer modification remain open.
- **Level-design blueprint and design deliverable** — on the same slice, Markdown-first, with the blueprint drawn
  from the authored section data; the class's own rubric and prior deliverable are still unchecked.
- **Full-brief remainder** — weapons, ranged enemy and FSM, three bosses, puzzles, diegetic UI, the
  animation set (3 enemies + 1 boss, 8 actions), remaining traversal verbs, start/save, endgame, five
  optional mechanics, kit import, lighting and shaders, build and itch.io delivery. Per-row evidence and
  the 103–171 h estimate: `PLAN.md` §6. Not individually scheduled yet.
- **Animation-class content** — 0 `.anim` assets and no boss exist; D23 concentrates polish here.

## Scope in force

- **Target:** the full course brief — 18 game requirements plus the level-design and animation
  deliverables — by **2026-12-04** (D37). Coverage is the target, not a guarantee (D38).
- **Order:** slice first, then deepen; the full-height tower experiment stays a separate non-playable
  reference (D31).
- **Pace:** daily organic progress, no fixed hour budget (D38). `PLAN.md` §6's 103–171 h planning
  estimate (137 h midpoint) is effort context only — not a commitment, a quota or a schedule.

## Key dates

Only dates that still gate work. Past and superseded dates (the 2026-11-08 mode-B slot, the abandoned
"mid December" reading) are in `docs/sessions/2026-11-06_project-setup-and-working-rules.md`.

| Date | Weekday | What | Who set it |
|---|---|---|---|
| 2026-12-04 | Friday | **Project deadline** — hard | Chloe, 2026-11-10 |

## Open questions (hers)

1. **Five optional mechanics** — after the climb/flight playtest, choose for fun and identity; D20's old examples may inspire but do not need to serve a story objective.
2. **Robot-enemy designs/behaviors and three boss identities/placement** — details remain open.
3. **Reduced playable scope and schedule** — Chloe decides ambition/cuts after movement playtest.
4. **Exact Quaternius pack/version and asset scope** — wait for mechanics and the re-baseline.
5. **Design document language** — Chloe decides before finalizing it.
6. **Slice footprint and pocket connections** — how large the slice is and how the pockets join up
   (D32/D34 leave it open).
7. **Landmark identity and placement** — what the visible landmark *is* (D34 fixes only that one exists
   ahead).
8. **Pursuer — body modification, then clip assets, then numbers** — D39–D46 settle posture, telegraph, armed-limb
   layout, surface rule, both endings, the vertical flee and the dodge rule, but the body itself is open again: on
   2026-11-22 she asked for "some modification" and for animation clip assets (D50; `DESIGN.md` §5.1 and §12;
   `PLAN.md` §13.7). Health, speed, damage, wind-up length, arc and reach stay tuning, moved in a later human pass
   once it is playable.
9. **Cut list and per-phase split** — D37 fixes the target, not the order or what gets cut.
10. **Level-design assignment rubric** — the class's required blueprint/document format is unchecked;
    D36 defers only the Notion gap.
11. **Stealth and perception model** — D44 makes stealth the spine of the loop, so how a machine perceives her
    (sight cone, hearing from stance tiers, memory, alerting others) is now load-bearing and still TBD. The
    **hacking-link rework** belongs to this pass, and with it the console's window in the pursuer encounter,
    which Chloe deferred ("we'll rework the hacking links when we get to it").
12. **The loop's payoff** — combat now pays nothing, so what a player is rewarded *with* (route opened, depth
    gained, information, access) has no decision yet. Being defined forward with her (D44).
13. **Boss combat depth** — the three arenas are now the game's only mandatory combat, so they carry melee,
    ranged and magic at depth. Their identities stay open, but the depth budget has moved onto them (D44).
14. **Tower lighting tuning** — the baseline is accepted and the full red takeover is built. Pulse rate **1.45 Hz**,
    pulse depth **0.5**, transition **0.7 s**, Search strip **1.4** and every calm/alert intensity live in
    `TowerAlertProfile.asset`; her feel call on the transition and pulse.
15. **Slice footprint, pocket count and the landmark** — the `EntryBlockout` draft now shows one route
    (corridor → turn → ribbed run → terrace → service room); footprint, pocket count, landmark identity and
    placement are still hers, with the layout visible.
16. **What the pursuer modification changes** — proportions, plating, whether the silhouette survives being seen
    from below, above and across a terrace (D50). The terrace geometry now exists; asked when she looks at it.
17. **Cable shape and density** — the three profiles (asymmetric span, tray bend, return loop) carry **0.70 m/m**
    of visible cable; the accepted study measures **7.57 m/m** (42 segments, 75.66 m over 10.0 m) — the fixture
    is **10.7× sparser**. Her eye on whether that density and silhouette match the corridor she accepted, and
    whether the three families read as different objects.

## Decisions

One dated line per decision that still moves `Status` or `Next action`. Reasoning, alternatives and her
verbatim wording: `docs/DECISIONS.md` (D1–D46). The pre-2026-11-12 story decisions (D3–D19) are
optional undercurrent after D22 and are recorded in the session logs, not here.

- **2026-11-10** — deadline **2026-12-04**, set by Chloe. Hard.
- **2026-11-12** — **D22**: mechanics-first action/adventure in a robot-AI-controlled place; a
  brain-interface human hacks systems, traverses levels and defeats robot enemies. Fun mechanics first,
  narrative lean; earlier coexistence/observation constraints become optional subtext. **D23**: two
  extra cross-class requirements — a level-design document with blueprints, and 3D animation of three
  enemies (one a boss) with eight actions; polish concentrates on those and on the level-design document.
- **2026-11-13** — **D25/D26**: the movement architecture and the authored-mantle contract (per-ledge
  `MantlePoint`, climbability gated on that data, all three editor tools). **D27/D28**: her key map and
  the transition grace.
- **2026-11-17** — **movement accepted**; no further movement round is owed.
- **2026-11-17** — **D29**: tower interior with dense, varied terrace districts; routes discovered among
  the density. **D30**: the tuning surface names what a number does, never who chose it or when — and her
  own `.asset` edits are hers: committed as their own commit, never reverted, never re-asked.
- **2026-11-17** — **D31–D34**: one playable tower slice in the lower-tower entry / first-terrace
  district, rising dense terrace pockets toward a visible landmark, one melee pursuer. The full-height
  tower experiment stays a separate non-playable reference.
- **2026-11-17** — **D35/D36**: the same slice is the level-design assignment's level; blueprint and
  design deliverable authored in Markdown, the Notion gap deferred.
- **2026-11-17** — **D37/D38**: slice first, full brief targeted by the deadline; daily organic progress
  with no fixed hour budget.
- **2026-11-17** — **D39–D43**: the melee pursuer — 1 m radial five-leg body rearing to ~1.8 m to strike; core
  light + rear + limb wind-up telegraph; three armed limbs spread with no safe side; strikes from any surface it
  stands on, legal only when its arc reaches her; ends by melee kill or console shutdown. Decisions only, nothing
  built.
- **2026-11-17** — **D44**: **combat is a cost, not a reward.** The loop's spine is movement and stealth; direct
  combat is a risk that pays nothing but the removal of one immediate threat; the three boss arenas are the only
  mandatory combat and carry the weapon depth. Replaces D22's equal weighting and `DESIGN.md` §4's three-rung
  reward order. **D45**: the pursuer's flee is vertical — wall or ceiling, returning when she disengages.
  **D46**: a slash's wind-up is its dodge window and its arc does not track her. The hacking links — and with
  them the console's window — are deferred to their own rework.

- 2026-11-18 — **every pursuer number moved into `PursuerProfile.asset`**, and a debug rig (F1 overlay, T command mode with click-a-face travel) was added, on her ask; the walking-crawl bug (reach limit applied to locomotion) was fixed the same pass.
- 2026-11-18 — **the pursuer is built** (offload, her scope answer): body + brain + an authored-surface test arena in `01_PursuerArena`; block-body primitives; procedural animation; console wiring and slice placement left to the encounter phase.
- 2026-11-18 — **D48**: three movement defects fixed as defects — a no-input sprint brakes at `groundAcceleration`, a mantle grab is legal only from in front of the authored face, the mantle camera never turns past 90°, and the walk bob's rate is `FeedbackProfile.bobFrequency` (1.6 Hz default). Probe 15/15 after reproducing all three; her replay is the closing evidence.
- 2026-11-22 — **D49**: **the kit is extracted from the first slice, not designed before it.** Four grey starter prefabs are fixtures; the first slice is built with the pieces she wants and the vocabulary comes out of it. Look decided on rendered captures of one pocket, per dimension. **D50**: the pursuer's discrete actions become **`.anim` clips on a rigged body**; the gait stays procedural; its body's modification is open (a "some modification" she named). Plan: `PLAN.md` §13, ~36–44 h.

## Issues

Her complaints, one row each, in her words. **0 open** — the six movement-era rows were closed by her
2026-11-17 verdict, not by a fix. Rows are never deleted: a closed row keeps the evidence that closed it,
and a false alarm stays as `declined` so a later session can tell "we looked and disagreed" from
"nobody looked".

| Date | Issue (their words) | Severity | Status |
|---|---|---|---|
| 2026-11-13 | "climbing doesn't let the player actually go over and on top of the wall" | blocks-use | accepted — mantle onto the ledge, built 2026-11-13 |
| 2026-11-13 | "flying is not meant to be a freefly without limits. we can have a quick dash flight that goes in any direction so the player can propell themselves up" | friction | accepted — free-fly toggle removed, replaced by a bounded directional dash |
| 2026-11-13 | "climbing mantle is inconsistent and feels weird" | friction | **accepted 2026-11-17** — closed by her movement verdict, not scheduled · rewritten as a committed mantle on an authored exit; **probe: 4/4 landings on the authored exit in 0.50 s**; feel still hers to judge |
| 2026-11-13 | "the rate going up is too slow, and the mantle is quick in comparison" | friction | **accepted 2026-11-17** — closed by her movement verdict, not scheduled · **probe: climb 4.20 m/s, mantle 0.50 s** (her numbers); feel still hers to judge |
| 2026-11-13 | "the climbing state gets ambiguous about which cube piece it's getting the track to mantle and gets stuck in between" | blocks-use | **accepted 2026-11-17** — closed by her movement verdict, not scheduled · removed by construction (authored exit, committed mantle, no surface resolution); **probe: no state rests between the cubes at any of four grab heights**; her replay still the closing evidence |
| 2026-11-13 | "if i look up, i'm disoriented about where i actually am stepping once i mantle" | friction | **accepted 2026-11-17** — closed by her movement verdict, not scheduled · **probe: mantle script ends at the exit yaw with pitch 8°, drift capped at ±8° under adversarial input**; also ±35° climb, ±20° hang, ±45° prone |
| 2026-11-13 | "i have to look up to dash up, then don't know where i'm landing" | friction | **accepted 2026-11-17** — closed by her movement verdict, not scheduled · **probe: dash direction follows input (no input = straight up), landing ring within 0.147 m**; feel still hers to judge |
| 2026-11-17 | "the keybinds are awkward" | friction | **fixed 2026-11-17 — built**: `Space` jump/climb/wall-jump, `Shift` dash, `Ctrl` tap/hold; state chain probed (task doc T3). Her replay is the closing evidence |
| 2026-11-17 | "landing indicator itself is confusing, not accurate. prefer to scrap it" | polish | **fixed 2026-11-17 — built**: marker object and script deleted, dash horizontal-only with y=0.000 at every input and pitch |
| 2026-11-17 | "one climbable wall, pressing the climb button was inconsistent that sometimes didn't climb at all- the orange one" | blocks-use | **declined as a defect 2026-11-17** — the band is `-0.2 … 3.2` against an exit at y 5.32, so the grab is illegal below feet y 2.12 and legal above it; her Q‑E answer: "keep the bands as they are; a high wall is grabbed from a jump or a higher ledge". The fix is the key (T3) plus a jumpable 2.6 m approach step, since the height-less dash killed the old route |
| 2026-11-17 | "mantle ... goes to one specific position above the wall, not preferable, doesn't feel natural" | friction | **fixed 2026-11-17 — built**: exit projected to her column; three columns (−8.60 / −7.00 / −5.40) each end at dx = 0.00, same height and inset |
| 2026-11-17 | "walk speed still feels too slow, feels dragging" | friction | **fixed 2026-11-17 — built**: walk 3.2 → 4.16 and every other speed ×1.3 (dash 26, climb 5.46, wall jump 5.2/6.5); feel is hers on replay |
| 2026-11-17 | "sudden change to the camera height when going into crouching or prone feels bad" | friction | **fixed 2026-11-17 — built**: capsule growth over 0.18 s (peak 0.080 m/frame vs a 0.60 m snap), eye height blended in the rig |
| 2026-11-17 | "climbing: ok 50%" | polish | **accepted 2026-11-17** — closed by her movement verdict, not scheduled · the two halves she named: the key (T1/T3) and the climb's feel (hers to re-judge after T3) |
| 2026-11-17 | "the player body looks to be floating up away from the wall itself, it should close in toward the surface" | friction | **fixed 2026-11-17 — built**: climb closes to `climbStandoff` 0.38 m (measured 1.00 → 0.40 over 20 ticks) instead of holding the grab distance |
| 2026-11-17 | "mantle currently rotates the camera at the axis that tilts the camera" | friction | **fixed 2026-11-17 — built**: measured `bodyYaw = 0.0` through the whole mantle with pitch swinging 42° → 8°; pitch is now capped at `mantlePitchBudget` 10° (42.2 → 32.3), yaw alignment kept |
| 2026-11-17 | "walking head bob looks bad … not linearly scaled with velocity … smoothing … a slight horizontal too" | friction | **fixed 2026-11-17 — built**: exponent 0.35 on the speed ratio (sprint 1.25× walk), `bobSmoothing` 0.09 s, `bobLateral` 0.6; her own amplitude/reference values kept |
| 2026-11-17 | "want to add a smoothing of the camera look generally" | polish | **fixed 2026-11-17 — built**: `lookSmoothing` 0.05 s on the delta; 0.438° on the first frame of a 1.6°/frame move |
| 2026-11-17 | "slide … also add the lower eye height to it … should accelerate with gravity when going down a slope - doesn't look like this is happening" | friction | **fixed 2026-11-17 — built**: `slideEyeHeight` 0.85 published in the policy; downhill pull re-measured with the real grounded flag (5.00 → 7.26 m/s); last normal retained on a missed probe, stick −2 m/s |
| 2026-11-17 | "dash: ok" · "crouch, prone: ok" · "mantle: ok landing" · "walk speeds: ok" | — | **approved 2026-11-17** (her words) — the six rows those replace stay closed |
| 2026-11-17 | "i need to know which movement state i'm currently in, as a debug display, written on some corner of the screen" | blocks-use | **fixed 2026-11-17 — built**: `MotorDebugHud` over a builder-authored canvas; live text verified in play mode |
| 2026-11-17 | "if i press WASD or any other button, it goes to that other mode of movement and away from sliding … sliding should only go out if: stopped holding cntrl or velocity below threshold" | blocks-use | **fixed 2026-11-17 — built**: the `walkAgain` exit is gone and jump/dash no longer leave a slide; `slideStopSpeed` 2.0 is separate from `slideMinSpeed` 5.5. Probed: D/W/Space all keep `Slide`; flat exit at 2.08 m/s |
| 2026-11-17 | "when clicked dash, state is dash- but speed shows 0.0 m/s. only after going to sprinting, the speed updates" | friction | **fixed 2026-11-17 — built (T7)**: `DashState` writes `PlanarVelocity` and `Pose.Speed`. Probe: `StartDash` → `HorizontalSpeed 26.00`, `PlanarVelocity (0,0,26.00)`, `Pose.Speed 26.00` after one tick. Evidence `docs/tasks/2026-11-17_transition-grace.md` |
| 2026-11-17 | "while airborne with speed holding cntrl, will go into sliding right after the player landed- not just count sliding when the player is on the ground" | friction | **fixed 2026-11-17 — built (T8)**: the air latch is set while `CtrlHeld` above `slideMinSpeed` and consumed by the landing. Probe: latch 0.10 while airborne at 6.00 m/s → landing (`Ctrl` still held, no fresh edge) enters **`Slide` at 6.00 m/s**; the same landing without the latch stays `Locomotion`. Her replay is the closing evidence |
| 2026-11-17 | "the .asset files for data rates… the labels were written over after i edited them, with text like 'her request - 2026-11-17' that was not asked for, can be removed. these labels and data sheets should remain organized and clarified for when i need to edit them" | friction | **fixed 2026-11-17** — every dated provenance removed from both profile scripts' headers and tooltips, fields regrouped by system with units and effects, both assets re-saved in that order. Rule recorded as **D30**: the tuning surface names what a number does, never who chose it or when |
| 2026-11-17 | "mantle and climbing distance: ok fine but still feels slightly dissatisfying but we can move on" | polish | **accepted 2026-11-17** — not fixed by her instruction; the standoff (0.38) and mantle pitch budget (10°) are the two knobs if it comes back |
| 2026-11-18 | "if i dash and not have any other input direction, the player in sprint tier keeps sliding for a long distance across the surface like there's very little friction. weird because when not pressing any buttons on the ground the player really expects to not move at all" | friction | **fixed 2026-11-18 — built (D48)**: a sprint with no direction held brakes at `groundAcceleration` (24 m/s²) instead of coasting on `groundDrag`. Probe: post-burst coast **6.93 m / 1.25 s → 1.37 m / 0.35 s**. Evidence `docs/tasks/2026-11-18_movement-probe.md`; her replay is the closing evidence |
| 2026-11-18 | "wall climbing bug: when i'm up on the wall and on the edge where the mantle lands, if i press space to jump- it's like the mantle and climbing position locks go in effect again, even that it seems i'm not looking at the wall at all- i'm above the wall- then the camera locks and spins the camera 180 degrees backwards or back to that mantle position" | friction | **fixed 2026-11-18 — built (D48)**: `MantlePoint.Covers` now requires her feet to be on the outward side of the authored face, and the mantle camera never turns yaw more than 90°. Probe: Space on the landing was `Climb` + `Mantle` with a **180.0°** turn → now `Air`, **0.0°**, and a grab from the approach step still starts the climb; guard mutated out goes red. Evidence `docs/tasks/2026-11-18_movement-probe.md` |
| 2026-11-18 | "walk bobbing: … no matter what i tune in the settings, the actual frequency of bobs doesn't change. changing the smoothing and exponent seem affect the amplitude but not the frequency. the problem of weird looking bobs is high frequency, frequency of this subtle movement feedback needs to be lower" | polish | **fixed 2026-11-18 — built (D48)**: `FeedbackProfile.bobFrequency` (cycles/s, default 1.6) now drives the pose phase; it was `speed × 1.6` turns/m. Probe: camera **6.47 Hz → 1.47 Hz**, and **3.24 Hz** when the setting is doubled at runtime. Her rate is one asset edit; evidence `docs/tasks/2026-11-18_movement-probe.md` |

| 2026-11-22 | Starter kit looked like basic grey pieces | blocks-use | Corridor look accepted as reference; fixed-list prototype is not the production kit. Shared authoring system proposed. |

## Taste debt

Defaults the agent took on taste decisions, and the decision each still needs. A default that later costs
a rework is acceptable — the point is that the rework is *planned*, not discovered. Every human pass opens
by clearing this list.

| Date | Defaulted in | Value taken | Decision it needs |
|---|---|---|---|
| 2026-11-06 | P0 scaffold (mode A) | Working slug `action-adventure`; project name not chosen | Theme + game title (PLAN §8 Q2) |
| 2026-11-12 | Movement sandbox | Provisional values: walk 5 m/s, ground acceleration 24 m/s², jump height 1.4 m, gravity −22 m/s², mouse sensitivity 0.08, climb speed 3.2 m/s, wall reach 1.05 m, flight speed 6 m/s, flight acceleration 18 m/s² | Chloe playtests and retunes movement feel |
| 2026-11-13 | Dash replaces free-fly | Provisional: dash speed 16 m/s, dash duration 0.16 s, cooldown 0.45 s, 1 air dash (refreshed on ground), mantle 0.28 s — chosen for legibility, not tuned | She decides the movement set; retune after her next playtest |
| 2026-11-13 | Motor rewrite (offload) | Walk **5 → 3.2 m/s** (a feel change she has not played), sprint 6.0, crouch 1.8, prone 0.9; keys `C` crouch / `Ctrl` prone / `E` climb / `Space` wall-jump / `F` dash; eye heights 1.62 / 1.15 / 0.55; camera clamps ±35° climb, ±20° yaw + ±35° pitch hang, ±45° prone, ±8° mantle drift; mantle exit momentum 1.7 m/s; no-input dash = straight up; climb roll 5° | Her playtest: these are legibility defaults, and the walk-speed cut and the keys are the two most likely to be argued with |
| 2026-11-13 | Mode B round 1 | Climb 4.2 m/s and mantle 0.5 s fast-pull-then-settle are **hers** (D25). The default set around them is not: proposed keys `C` crouch / `Ctrl` prone / `Space` wall-jump / `E` climb, FOV 75 base → sprint+dash 82, climb 78, prone 72, camera clamps ±35 climb / ±20 hang / ±45 prone, shake amplitudes | Confirm or change in the next playtest; the keys are the ones most likely to be argued with |
| 2026-11-17 | her playtest (P8) | The six stance/camera/feel rows above are **answered and now built** (T1–T5): keys are her scheme, sprint is momentum-driven, dash horizontal-only, marker scrapped, every speed +30 %, mantle exit projected. Cleared from this list | — |
| 2026-11-17 | **her own data tuning, committed `248b962`** | stand 1.68, eye stand 1.54, eye prone 0.45, crouch 2.3, prone 1.2, `groundDrag` 3, bob amp 0.03 / reference 8 | These are hers now, not debt: they arrived as file edits. Her remaining calls in the same files: `mantlePitchBudget` (10; 0 = no mantle pitch), `lookSmoothing` (0.05; 0 = raw), `climbStandoff` (0.38), `slideEyeHeight` (0.85) |
| 2026-11-17 | Feel-pass numbers I chose to make §11 buildable, now in the build | bob **0.035 m** at walk · stance blend **0.18 s** · prone hold **0.22 s** · `groundDrag` **3.5** · `sprintExitSpeed` **4.0** · sprint steer **220 °/s** · slide **4.5 m/s / 8° / cap 9 / friction 6+0.25v / steer 90 °/s / capsule 1.0** · amber approach **stair 1.2 m + 2.4 m** · slide ramp **32.3°** | Her replay says which of these move; all of them are one asset edit |
| 2026-11-17 | **Transition grace (D28)** | `coyoteTime` 0.10 · `slideLandBuffer` 0.10 · `jumpBufferTime` 0.10 | **ACCEPTED 2026-11-17** — "i'm satisfied with the movement like this for now". Closed by her instruction, not tuned: nothing is planned against it, and each value is still one asset edit if it comes back |
| 2026-11-17 | Feel-pass defaults I take to make §11 buildable (original list) | walk bob **0.035 m at walk, scaling with speed, suppressed in crouch/prone/air**; stance transition **0.18 s**; slide numbers (**trigger 4.5 m/s**, flat friction **6 m/s²**, downhill accel **gravity × sin(slope)**, cap **9 m/s**, crouch-height capsule **1.0 m**); prone hold threshold **0.22 s**; the amber approach step **2.6 m** (no-input dash left this row — her Q‑C answer made it camera forward, hers) | Any of these that your next playtest reads as wrong is a change, not a debate — say which and T-numbers move |
| 2026-11-17 | Tower interior showcase | Temporary neutral grey structural materials, with amber/cyan landmarks | Visual review may tune the palette; the chosen 1:4 flare is hers |
| 2026-11-18 | **Pursuer numbers (offload)** — since this pass they live in `Data/PursuerProfile.asset`, not in code | health 90 · wind-up **1.0 s** · swing 0.26 · recover 0.55 · cooldown 0.7 · reach **2.2 m** · arc **±55°** · damage **18** · move 2.2 m/s · commit 2.6 m / drop 3.6 m · flee below 40 % · disengage 8 m or 3 s unseen or 6 s out of the exchange · stance 0.80 m core (0.97 m shell, measured) rearing to 1.60 m core (**1.73 m shell, measured**) · legs 0.80 + 0.74 + 0.18 · foot circle 0.72 m standing / 0.50 m reared | She fights it once and moves them; D46 makes the wind-up the fight's dominant number and it starts generous on purpose |
| 2026-11-18 | **Pursuer look (offload)** | Block-body primitives, one emissive core sphere plus a point light, rig built at runtime — nothing visible in the editor until play mode | **APPROVED 2026-11-18** — "it looks cute ! i think they're adorable (not a problem about if they should look like a proper scary enemy, just my taste, it's fine)". Not scheduled; a creature look is not wanted now |
| 2026-11-18 | **Pursuer animation** | Procedural only — gait, rear-up, strike, stagger, collapse all solved in code | **superseded 2026-11-22 (D50)**: the discrete actions become `.anim` clips on a rigged body; the gait stays procedural. Neither the rig nor the clips exist yet (`PLAN.md` §13.7) |
| 2026-11-18 | **Pursuer audio** | None; arrival is a core-light pulse only | Her audio direction (DESIGN §13 is TBD); "the sound of its feet" has no asset behind it |
| 2026-11-18 | **Bob frequency fix (D48)** | `bobFrequency` **1.6 cycles/s** | Her rate: one asset edit (`FeedbackProfile.bobFrequency`). 1.6 was chosen as the lowest rate that still reads as a step cycle at walk; anything faster reintroduces what she called "high frequency" |
| 2026-11-23 | **Cable profiles (offload)** | span radius 0.022 / sag 0.55 / budget 1.2 per m · tray radius 0.030 / sag 0.10 / budget 0.9 · loop radius 0.020 / sag 0.42 / budget 0.9; fixture density **0.70 m/m** | Her eye on density and silhouette against the accepted study; the study measures **7.57 m/m**, 10.7× denser, so this is the first look question. Each profile is one asset edit (`CableSpan`, `CableTrayBend`, `CableReturnLoop`) |
| 2026-11-23 | **Alert timings (offload)** | transition 0.7 s · blink 1.45 Hz · pulse depth 0.5 · Search strip 1.4 · alert strip 2.0 / streak 3.2 / lamp 1.5 / service 1.0 | Her verdict on the transition and pulse; all in `TowerAlertProfile.asset`, one edit each |
| 2026-11-23 | **Entry blockout defaults (offload)** | one band: corridor → turn → ribbed run → 8 × 8 m terrace with a 1.1 m parapet → service room; landmark marker at `(12, 4, 16)` | Footprint, pocket count, landmark identity/placement and whether the route rises are hers (open questions 15 and 7) |
| 2026-11-23 | **Service ledge and mantle (fixture, offload)** | 1.2 m cube in the room, mantle exit on its top, normal local `(0,0,-1)` | Fixture affordance, not a design decision; confirm the ledge reads as a ledge and the mantle is where she would try it |

## Needs her eyes — design / satisfaction review

| # | Item | What needs deciding | Status |
|---|---|---|---|
| 1 | The body itself (`01_PursuerArena`, play it) | Does it read as the machine in DESIGN §5.1 — 1 m crouched on five splayed legs, the core light as its face — or does it read as scaffolding? | **APPROVED 2026-11-18** — "it looks cute ! i think they're adorable" |
| 2 | The rear-up and the strike | Does the rise read as **legs pushing the core up** (the design's one rule) or as a body stretching? Does the striking limb's fold-back tell her where the arc comes from from the side? | pending — rear now tops at 1.667 m shell; leg length and `rearFootCircleRadius` are the levers |
| 3 | The gait, now that it stands | Do the steps read as deliberate, or twitchy? Stride, step duration, lift and foot radius are hers in the profile asset | pending — she is tuning it |
| 4 | The flee to the ceiling | Is "it leaves the floor and waits" readable as a release, and is 6 s out of the exchange the right patience before it comes back? | pending |
| 5 | The tuning rig (F1 overlay, T command mode) | Is the overlay readable at play size, and does click-a-face do what she expects on walls and ceilings? | pending |
| 6 | Corridor/room look study | Dark structural surfaces and low working light accepted as baseline; no further polish of this prototype. | closed |
| 7 | Production alert preview | Full red takeover, including every environmental emissive; judge pulse and readability in the reusable fixture system. | **built 2026-11-23** — pending her verdict on the transition and pulse (`TowerAlertProfile`); stills/clip in `Assets/Screenshots/tower-authoring/` |
| 8 | Cable authoring | Maintain accepted density, vary shape, and prove the anchors and mounts stay attached. | **built 2026-11-23** — attachment is gate-proven (0.0000 m endpoint error); independent check 2026-11-23 measures **0.70 m/m vs the study's 7.57 m/m**, so the density question is real and hers |
| 9 | `EntryBlockout` draft | Does the route read as the lower-entry slice, does the terrace carry a landmark sightline, and is the one-band draft worth extending? | **pending** — scene open, palette preview; no encounter yet |

## Evidence

Current only, from the last measured passes; numbers and commands in the session logs and task docs.

- **Tower authoring gate (2026-11-23, `Run Authoring Gate`):** **ok: true** — 3 cable families, 4 runs, 1 hanging
  attachment, worst endpoint offset **0.0000 m**, deterministic repeat, bad anchor rejected, pin stable across a
  reseed, orphan lock rejected, rotated mantle accepted / original direction rejected, **8.29 m** cable over
  **11.77 m** corridor (**0.70 m/m**), 1 seam, both extra sections `ok: true` —
  `Logs/TowerAuthoring/authoring-gate.json`.
- **Alert gate (2026-11-23, edit-mode evaluator on each built scene):** at Pursuit — entry **5 lights / 0 warm /
  0 unbound / 0 warm emissives / 40 fixtures**; service **4 / 0 / 0 / 0 / 31**; validation **3 / 0 / 0 / 0 / 23**.
  Calm restored after each probe. Stills and 2.4 s clips: `Assets/Screenshots/tower-authoring/`; proof reports
  `Logs/TowerAuthoring/<section>-proof.json`.
- **Mantle rotation, play mode (`EntryBlockout`):** one `MantlePoint` registered with `EntryNormal (-1,0,0)` — the
  room is placed at yaw 90 from a local normal of `(0,0,-1)` — and the alert controller reported 40 fixtures at
  Calm in the same run.
- **Hand-authored preservation (2026-11-23):** a probe with `TowerStableBinding` (`run-a:wall-bracket`) survived
  `Rebuild Active Section` and was then removed; scene saved after both edits.
- **Independent verification (2026-11-23, second pass):** the menu gate re-ran byte-identical (`ok:true`); three
  recipes validate (3/4/5 placements, 4/4/5 cables), scene `recipeRevision` equals recipe SHA-256, placement JSON
  is deterministic; at Pursuit entry/service/validation show **0 warm lights, 0 non-red emissives, 0 lights or
  emissives outside the controller** (40/5/35, 31/4/27, 23/3/20) and calm restores at 0.0000; six recipe mutants, three
  fixture mutants (unbound light/emissive, baked light), orphan binding and direct `Generated` reference are
  refused, a valid binding resolves; play mode registers 1 mantle at `(-1,0,0)` and 40 fixtures at Calm.
  **Cable density 0.70 m/m vs the accepted study's 7.57 m/m (10.7× sparser)**; the alert state is per section.
  Probes: `docs/tasks/2026-11-23_tower-authoring-verification.md`.

- **Movement gate (2026-11-18, in the open editor on `99_MovementSandbox`):** **15 checks, 15 pass** —
  `docs/tasks/2026-11-18_movement-probe.json` (raw) and `docs/tasks/2026-11-18_movement-probe.md` (commands, table).
  Pre-fix run **8 failed / 5 passed**: no-input coast 6.93 m / 1.25 s, `Climb` + `Mantle` and a 180.0° turn at the
  mantle landing, bob 6.47 Hz with no frequency field. After: coast 1.37 m / 0.35 s, `Air` and 0.0°, bob 1.47 Hz at
  the shipped 1.6 and 3.24 Hz when the setting is doubled at runtime. Mutating the mantle-yaw guard out made exactly
  that one check fail (180° → 360°), then was restored.

- **Pursuer gate (2026-11-18 10:55, inside the open editor via MCP):** **24 checks, 24 passed, 0 failed** —
  `Logs/pursuer-probe.json`. The same probe ran 22/22 in a headless player build three times before the tuning
  pass; the two new checks cover the profile asset and the walking height. Commands in
  `docs/tasks/2026-11-17_pursuer-build.md`.
- **Measured through the current run:** stand 0.970 m shell · **walking shell height min/mean 0.970 m** (the crawl
  is gone) · rear 1.667 m shell (capped by the planted feet — the design's rule) · 9 steps in 1.6 s with ≥4 planted
  and ≤1 leg in flight · wind-up 1.001 s · dodge 2.361 m out of the arc, swing spent, health unchanged · strike 18
  in, 18 configured · flee `floor` → `ceiling` (up.y −1.00) in 0.883 s · return to `floor` 7.12 s after she left ·
  death collapse to 0.350 m.
- **Click resolver, verified in the open editor (edit mode):** rays from the player camera hit `Floor` and
  `Wall North` and resolve their authored surfaces; the `Pursuer Debug` object's body, brain, surface set and camera
  are wired, and the body points at `PursuerProfile.asset`.
- **Compile:** 0 `error CS` on the same builds (`Logs/build-probe-player22.log`).
- **Scenes:** `01_PursuerArena.unity`, `99_MovementSandbox.unity` (regenerable from `MovementSandboxBuilder`), the
  untracked `00_TowerInteriorExperiment.unity`, and the three generated authoring scenes
  `ValidationSection.unity`, `ServiceBend.unity`, `EntryBlockout.unity` (all built from recipes, not hand-edited).
  None of the authoring scenes contains a player, pursuer or playable encounter.
- **Player build:** `Builds/pursuer-probe/PursuerProbe.x86_64`, 108 MB, **gitignored** (`/Builds/`) — a probe
  artifact, not an itch.io deliverable.
- **Animation:** 0 `.anim` assets still. The pursuer's discrete actions are scheduled as clips on a rigged body
  (D50); that rig does not exist yet, and its gait stays procedural.
- **Accepted corridor look study:** `11d4432`, `00_TowerLookTest.unity` and `Assets/Screenshots/look/`. Visual reference only. The authoring system now has runtime evidence (gate, alert audit, proof captures); the study itself was not regenerated, and its measured cable density is **7.57 m/m** against the fixture's `0.70 m/m` (independent check 2026-11-23).

## Documents

| Doc | Role | Authority |
|---|---|---|
| `docs/DESIGN.md` | the design as it is; edited in place, `TBD` marks open slots | claims to win over any other project file that disagrees, and is never edited as a log — no dates, no revision lines, `TBD` for every open slot. Whether its uncommitted-code-derived numbers still hold is re-checked against the artifact, not against this table. |
| `docs/DECISIONS.md` | reasoning, alternatives, dates behind a choice | history; a decision here does not override DESIGN.md |
| `docs/PLAN.md` | the build plan | intent; superseded where DESIGN.md differs |
| `docs/TOWER_AUTHORING_ARCHITECTURE.md` | reusable section builder, cable authoring and alert lighting architecture | tooling architecture; §5 is the as-built state (built 2026-11-23) and supersedes the planning-only status |
| `docs/features/*.md` | what is built, and how it was verified | state of a system as built |
| `docs/features/tower-authoring.md` | the as-built catalog, cable families, alert controller, sections, markers, mantle emission, validation rules and evidence | state of the tower authoring tooling as built 2026-11-23 |
| `docs/sessions/*.md` | one file per session: the dated record — requirements, status as it changed, evidence, superseded next-actions | history; consolidated into this file at each close, never authoritative for current state |
| `docs/tasks/*.md` | the probes behind one change: commands and their numbers | evidence for the session that wrote it |
| `docs/features/pursuer.md` | the radial five-leg body as built: files, the rules it holds, starting values, what this pass does not do | state of that system as built |
| `docs/tasks/2026-11-17_pursuer-build.md` | the headless gate's command pair, the 22 checks, and the seven bugs the gate caught | evidence for the 2026-11-18 offload |
| `docs/tasks/2026-11-18_movement-probe.md` + `.json` | the movement gate: how to run it, the 15 checks, the before/after numbers and the mutation | evidence for the 2026-11-18 defect pass (D48) |
| `docs/tasks/2026-11-23_tower-authoring-verification.md` + `results.json` + probes | the independent tower authoring verification: commands, per-check numbers, the density comparison and the gaps | evidence for the 2026-11-23 second pass |

**Design-vs-build gap found 2026-11-13:** DESIGN.md §3.6 says the player is "stationary and vulnerable"
while linking. `HackConsole` does not enforce that — the player can walk away mid-hack and the progress
simply pauses out of range. Either the code enforces the cost or DESIGN.md drops the claim; that is a
design decision, not a mechanical one.

## Working tree after the authoring build

The authoring milestones are committed (`545a848`, `8f46d93`; docs `fdf5388`). Still outside the plan and
untouched: existing changes to `Assets/Settings/`, `ProjectSettings/` and `00_TowerKitWorkbench.unity`; the
untracked `00_TowerInteriorExperiment` showcase, older tower captures and materials, `notes.md`, and the
intermediate `Assets/Screenshots/tower-authoring/*_transition_NN.png` frames (the clips are committed).

After the build, at **09:26 on 2026-11-23**, the four fixture prefabs and `ValidationSection.unity` were re-saved
by the open editor. The prefabs are semantically identical (0 differing normalized blocks); the scene gained three
URP `UniversalAdditionalLightData` components on prefab-instance lights, and `ValidationCatalog.asset` pins the new
dependency hashes. Commit or revert these deliberately; they are not part of the docs verification commit.

## Nothing shared

Single-author repo (Chloe); the ledger stays tracked in `docs/` beside its session logs. A second writer has been
active in this tree repeatedly, so a future session should re-read `git log` before treating this file's prose as
the newest statement in the repo — the commits are the newest statement.

## Design document open decisions (hers to edit)

The current `TBD` slots in `docs/DESIGN.md` are the design unknown list; they replace this ledger as the
place to look for "what is not decided about the game". Open questions above that are scope/schedule rather
than design (playable scope, cuts, asset scope, submission language) stay here.

## Handoff

The tower authoring milestones are built and committed on `motor-rewrite` (`545a848`, `8f46d93`; session
`docs/sessions/2026-11-23_tower-section-builder.md`, system doc `docs/features/tower-authoring.md`). An
independent verification pass is recorded in `docs/sessions/2026-11-23_tower-authoring-verification.md` and
`docs/tasks/2026-11-23_tower-authoring-verification.md`: the code, alert, mantle and negative-case checks pass,
but **cable density is 0.70 m/m against the study's 7.57 m/m** and the alert state is per section rather than
tower-wide. The editor was left on `ValidationSection`, clean and out of play mode; `EntryBlockout` remains the
review target. The next move is her look at that draft and the alert transition, with density judged first, then
the pursuer encounter (D50 rig and clips). The look study, workbench and unrelated working-tree changes were left
alone. Still unverified: the human Scene View walk, batch parity, the rebuild-preservation replay, the critical
path with the real motor, reduced-flash, and support-move/reopen.
