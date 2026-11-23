# Project ledger — action-adventure

Updated: 2026-11-22 23:20 (-03) · branch `motor-rewrite`; HEAD `c88d93e` is a **docs commit** (the movement-defect
pass + ledger) on top of `9403bb4` (her pursuer-gait data), `426500e` (the movement-defect pass, D48) and `dd76712`
(the tower-kit workbench, another workstream) · last session log:
`docs/sessions/2026-11-22_tower-slice-look-and-pursuer-clips.md`

**How this file works.** It holds only what is true about the project **now**. Each session writes its
own log in `docs/sessions/` and, at that session's close, consolidates it into this file; the log stays
behind as the dated record. So there are no dated status blocks here, no stacked verifications, no
superseded next-actions — those live in the session logs and in git. Reasoning and her verbatim wording:
`docs/DECISIONS.md`. Intent and schedule: `docs/PLAN.md`. What the game *is*: `docs/DESIGN.md`.

## Status

**Active**, working a slice-first plan against a hard deadline. The movement work is **closed and
accepted** — the motor rewrite plus eight feel rounds, her verdict 2026-11-17: "i'm satisfied with the
movement like this for now". Branch `motor-rewrite` holds all of it — **41 commits ahead of `main`, 0 behind, not merged**, and
21 of those commits are **unpushed** against `origin/motor-rewrite` (both counts re-measured by the
nightly review 2026-11-18 21:00; the 30/10 this line carried before were stale). The merge is hers
(`mode-b-2026-11-13` is the revert point).

The next build is fixed by D31–D34: **one playable tower slice** — the lower-tower entry / first-terrace
district, routed as a rising sequence of dense terrace pockets with a landmark visible ahead, with **one
melee pursuer** in its initial encounter. The same slice is the level-design assignment's subject (D35),
authored Markdown-first (D36). **No playable tower scene exists yet**: the only new scene is the
non-playable `00_TowerInteriorExperiment` showcase, untracked and deliberately outside Build Settings.
What runs today is still the movement sandbox and its prototype slice.

**The level work changed shape on 2026-11-22 (D49).** She saw the four starter kit prefabs — Deck, Link, Wall,
Portal — and rejected them: "i see the kit. it sucks. it's just the most basic boring grey pieces. needs better". Her
order inverts the kit-then-level sequence: build the first slice with the pieces we want on it and find the aesthetic
there, then extract the kit from it. `PLAN.md` §13 is the plan (phases T1–T6, ~36–44 h), and its first step decides
the look on rendered captures of one pocket rather than on description. The four prefabs stay in the tree as
fixtures and are replaced at T2, not before.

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

**Tower level build · `PLAN.md` §13 · T1 second pass is built, waiting on her verdict of the corridor.** Her 2026-11-22 direction replaced the
style pick with two rules (D51 infrastructure nobody explains, D52 the structure is the interface), and T1 renders
one pocket three times over three surface treatments — structural mass / maintained machine / bone casing — in a calm
and a hunted state. `Assets/Editor/TowerLookProbe.cs` generates `00_TowerLookTest.unity` (524 objects, 30 material
assets under `Assets/_Project/Materials/LookTest/`) and writes **12 captures** to `Assets/Screenshots/look/`,
`Logs/tower-look-probe.json` for the counts. Compile clean; the harness is regenerable from
**Action Adventure → Tower Look → Build + Render (T1)**. What it is **not**: finished art — the geometry is
primitives, so the captures test direction, lighting and the alert language, not the finish.

**Second pass (D53–D55), built 2026-11-23 00:2x.** Her corrections replaced the three-surface comparison with one
dark corridor wing: 2.4 m wide, T-junction, lowered ceiling, a full-height hiding crevice with jambs and threshold, a
ladder that reaches a ceiling hatch, denser floor plating, cables on trays and ceiling runs with wall-to-wall spans and
**no poles at all**. The alert is now a sequence — warm work light drops, floor line goes red, streaks light, all red
lights blink on alternating phase — rendered as a **6-second clip** (`Assets/Screenshots/look/tower_alert_transition.mp4`)
plus five stills. 225 objects, 0 `error CS`.

**Separate gameplay workstream: define the core loop forward** (D44 — her words: "we'll continue defining the core loop forward"). The
slice's blockout is now built *for* a movement-and-stealth loop, so the stealth/perception model and what the
loop pays a player with come before the blockout, not after it.

Then the rest of the *Next* row of `PLAN.md` §6, now minus its pursuer: the slice's blockout and the pursuer's
placement in its initial encounter are T3 and T5 of §13, so they are no longer separate next actions. Neither is a go
taken by this pass — starting T1 is hers to say, and T2–T6 each wait on her gate.

Also hers, separately: the **`motor-rewrite` → `main` merge**.

**Her movement replay** (2026-11-18) is the closing evidence for the three defects fixed under D48; the gate and
its numbers are `docs/tasks/2026-11-18_movement-probe.md`. No new movement round is scheduled — only her verdict
on the fixes, and `bobFrequency` (1.6) is one asset edit if it is not the rate she wants.

**Stopping point:** the slice blockout opens and runs with its route shape, or the first thing that
needs her decision is reached.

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
- **First playable slice: entry blockout → integrated encounter** — **next**, planned as `PLAN.md` §13 (T1 look
  pocket → T2 vocabulary → T3 blockout → T4 art pass → T5 pursuer → T6 the graded document). Scope set by D31–D34;
  look direction, footprint, landmark and the pursuer's modification open.
- **Level-design blueprint and design deliverable** — on the same slice (D35), Markdown-first (D36), written at
  `PLAN.md` §13 T6 after the slice's art pass; the class's own rubric and prior deliverable are still unchecked.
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
14. **Tower art direction** — which reference look the pieces take, and per dimension (surface, palette, lighting,
    silhouette, detail budget). Decides T1's gate and everything derived from it (D49; `PLAN.md` §13.3, §13.12 Q1).
15. **Slice footprint, pocket count and the landmark** — both were already open (questions 6 and 7); `PLAN.md` §13
    answers them by building T3 rather than on paper, so her calls arrive with geometry in front of her.
16. **What the pursuer modification changes** — proportions, plating, whether the silhouette survives being seen
    from below, above and across a terrace (D50). Asked when the slice's geometry exists, not before.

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

| 2026-11-22 | "i see the kit. it sucks. it's just the most basic boring grey pieces. needs better" | blocks-use | **accepted 2026-11-22 — scheduled** (D49): `PLAN.md` §13 T1–T2 replace the four starter prefabs; the look is decided on rendered captures of one pocket, per dimension, before the vocabulary is frozen. The prefabs stay in the tree as fixtures until T2 |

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

## Needs her eyes — design / satisfaction review

| # | Item | What needs deciding | Status |
|---|---|---|---|
| 1 | The body itself (`01_PursuerArena`, play it) | Does it read as the machine in DESIGN §5.1 — 1 m crouched on five splayed legs, the core light as its face — or does it read as scaffolding? | **APPROVED 2026-11-18** — "it looks cute ! i think they're adorable" |
| 2 | The rear-up and the strike | Does the rise read as **legs pushing the core up** (the design's one rule) or as a body stretching? Does the striking limb's fold-back tell her where the arc comes from from the side? | pending — rear now tops at 1.667 m shell; leg length and `rearFootCircleRadius` are the levers |
| 3 | The gait, now that it stands | Do the steps read as deliberate, or twitchy? Stride, step duration, lift and foot radius are hers in the profile asset | pending — she is tuning it |
| 4 | The flee to the ceiling | Is "it leaves the floor and waits" readable as a release, and is 6 s out of the exchange the right patience before it comes back? | pending |
| 5 | The tuning rig (F1 overlay, T command mode) | Is the overlay readable at play size, and does click-a-face do what she expects on walls and ceilings? | pending |
| 6 | ~~Surface A / B / C~~ | **answered 2026-11-22:** A, and it may go darker still. B and C dropped (D53). | closed |
| 7 | ~~The alert as a still~~ | **answered 2026-11-22:** a still does not answer it. She wants the **transition** — low working light, then all red lights blinking (D54). Rendered as a 6 s clip. | closed |
| 8 | ~~The infrastructure density~~ | **answered 2026-11-22:** right as it is; "density ok. not more than this" (D55). | closed |
| 9 | **The corridor wing** (`corridor_lowlight`, `corridor_rising`, `corridor_alert`) | Does a 2.4 m corridor with a lowered stretch read as the tower, and is the low-light state lit well enough to be worth losing? | **pending 2026-11-23** |
| 10 | **`tower_alert_transition.mp4`** | Watch the 6 s change: does the warm light dropping and every red light blinking sell *being hunted*? Too fast, too slow, too bright? | **pending 2026-11-23** |
| 11 | **`turn_alert`** | The T junction: does the path read as continuing rather than ending? It is the weakest frame of the set — the corner mass eats the view. | **pending 2026-11-23** |
| 12 | **`alcove_alert`** | The hiding crevice: would she step into it, and is it dark enough that something could be in there? | **pending 2026-11-23** |

## Evidence

Current only, from the last measured passes; numbers and commands in the session logs and task docs.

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
- **Scenes:** `01_PursuerArena.unity` (new, regenerable from `PursuerArenaBuilder`), `99_MovementSandbox.unity`
  (regenerable from `MovementSandboxBuilder`), the untracked `00_TowerInteriorExperiment.unity`.
- **Player build:** `Builds/pursuer-probe/PursuerProbe.x86_64`, 108 MB, **gitignored** (`/Builds/`) — a probe
  artifact, not an itch.io deliverable.
- **Animation:** 0 `.anim` assets still. The pursuer's discrete actions are scheduled as clips on a rigged body
  (D50); that rig does not exist yet, and its gait stays procedural.
- **T1 look pocket (2026-11-22 23:53, `Action Adventure → Tower Look → Build + Render (T1)`)**: three islands,
  **524 objects**, **30 saved materials**, **12 captures** at 1600×900, 0 `error CS`. Per island: deck 14×11 m at a
  4 m band, 6 m walls, ceiling, parapet, portal; 3 poles with crossarms and insulators, 4 spine cables, 2 drops per
  pole, 6 slack loops, 4 ceiling runs, 9 hanging attachments, 4 conduits, 3 junction boxes; the alert layer = base
  strip on every wall, 3 streaks, 4 red point lights. Calm and hunted differ only in emissive intensity and light
  intensity. Scene saved with asset materials (in-memory materials would reopen magenta).
- **Clock:** deadline 2026-12-04 is **16 days** out (measured 2026-11-18 00:45).

## Documents

| Doc | Role | Authority |
|---|---|---|
| `docs/DESIGN.md` | the design as it is; edited in place, `TBD` marks open slots | claims to win over any other project file that disagrees, and is never edited as a log — no dates, no revision lines, `TBD` for every open slot. Whether its uncommitted-code-derived numbers still hold is re-checked against the artifact, not against this table. |
| `docs/DECISIONS.md` | reasoning, alternatives, dates behind a choice | history; a decision here does not override DESIGN.md |
| `docs/PLAN.md` | the build plan | intent; superseded where DESIGN.md differs |
| `docs/features/*.md` | what is built, and how it was verified | state of a system as built |
| `docs/sessions/*.md` | one file per session: the dated record — requirements, status as it changed, evidence, superseded next-actions | history; consolidated into this file at each close, never authoritative for current state |
| `docs/tasks/*.md` | the probes behind one change: commands and their numbers | evidence for the session that wrote it |
| `docs/features/pursuer.md` | the radial five-leg body as built: files, the rules it holds, starting values, what this pass does not do | state of that system as built |
| `docs/tasks/2026-11-17_pursuer-build.md` | the headless gate's command pair, the 22 checks, and the seven bugs the gate caught | evidence for the 2026-11-18 offload |
| `docs/tasks/2026-11-18_movement-probe.md` + `.json` | the movement gate: how to run it, the 15 checks, the before/after numbers and the mutation | evidence for the 2026-11-18 defect pass (D48) |

**Design-vs-build gap found 2026-11-13:** DESIGN.md §3.6 says the player is "stationary and vulnerable"
while linking. `HackConsole` does not enforce that — the player can walk away mid-hack and the progress
simply pauses out of range. Either the code enforces the cost or DESIGN.md drops the claim; that is a
design decision, not a mechanical one.

## Uncommitted at last checkpoint

`git status --porcelain -uall` at the 2026-11-22 close, before that day's docs commit → **53 paths**, 48 of them carried
over from 2026-11-18 and none of those mine; the five new ones are that session's four doc edits and its log.

- **Hers, committed 2026-11-18 as its own commit (`9403bb4`):** `Assets/_Project/Data/PursuerProfile.asset` —
  gait `stepStride` 0.42 → **0.24**, `stepDuration` 0.18 → **0.10**, `stepLift` 0.11 → **0.25**, `stepCooldown`
  0.04 → **0.07**, `turnRate` 7 → **12**. Her own tuning, untouched by any fix.
- **Hers, untouched:** the five `ProjectSettings/*` edits (`Packages/com.unity.probuilder/Settings.json`,
  `ProjectSettings.asset`, `QualitySettings.asset`, `TimeManager.asset`, `URPProjectSettings.asset`) and the
  untracked `notes.md`.
- **Unity rewrites on import, not edits of anyone's:** `Assets/Settings/*` (three URP assets),
  `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/UnityConnectSettings.asset`.
- **The tower showcase, built by an earlier offloaded session, untracked:** `00_TowerInteriorExperiment.unity`,
  `Assets/_Project/Materials/TowerExperiment/*` (five materials), `Assets/Screenshots/*` (eleven captures), plus
  the folder `.meta` files Unity created (`Assets/Resources.meta`, `Materials.meta`). Not in Build Settings.

**A second workstream committed into this tree during the session** (`dd76712`, tower kit + D47, its DESIGN §8 and
PLAN status edits) and left its tower-kit statement in `Next action` uncommitted. This ledger's docs commit adopts
that paragraph as current state, attributed to `docs/sessions/2026-11-18_tower-kit.md`; nothing of it was rewritten.

## Nothing shared

Single-author repo (Chloe); the ledger stays tracked in `docs/` beside its session logs. A second writer has been
active in this tree repeatedly, so a future session should re-read `git log` before treating this file's prose as
the newest statement in the repo — the commits are the newest statement.

## Design document open decisions (hers to edit)

The current `TBD` slots in `docs/DESIGN.md` are the design unknown list; they replace this ledger as the
place to look for "what is not decided about the game". Open questions above that are scope/schedule rather
than design (playable scope, cuts, asset scope, submission language) stay here.

## Handoff (last session)

- **Changed:** planning and design documents only — no code, no scene, no prefab touched. `PLAN.md` gains §13 (tower
  level build: the inversion, the "grey" diagnosis, phases T1–T6, the gate table, her six decisions). `DESIGN.md`
  §5.1 gains the pursuer's body-modification slot and §12 its switch from procedural actions to `.anim` clips.
  `DECISIONS.md` gains D49 (kit extracted from the slice) and D50 (pursuer clips; gait stays procedural).
- **Verified:** nothing to verify mechanically — the only claims are arrows in a plan. What was measured is the
  starting state: HEAD `c88d93e`, no commit since 2026-11-18, editor closed 18:58 that day, 41 commits ahead of
  `main` / 21 unpushed, 48 dirty paths, `Assets/Project/TowerKit` holding four prefabs and no materials of their own.
- **Not verified:** whether the three reference looks in T1 are achievable at the stated cost (the material set has
  never been authored), and every aesthetic claim in §13.3 is a proposal until she sees captures.
- **Next:** her read of the corridor wing (rows 9–12 under *Needs her eyes*) — the corridor itself, the 6-second
  alert clip, the turn and the crevice. Then T2 extracts the piece vocabulary from this wing (`PLAN.md` §13.4): the
  corridor pieces are straight run, corner, junction, alcove, lowered-ceiling section and the floor-hatch alternate.
- **What T1 did not do, said plainly:** the geometry is primitives, so nothing in the captures is authored art; the
  pieces still have to be modelled in T2. Two things I would fix before showing her anything again — cable
  terminations (several still float or clip) and a readable fixture for the practical lamp.
