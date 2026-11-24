# Session 2026-11-17 — melee pursuer decisions (mode B, decisions-only)

Branch `motor-rewrite` · checkpoint tag `tuning/2026-11-17-pursuer` = `834f592` (docs-only HEAD, pre-session tree).
Scope: `PROJECT_LEDGER.md` open question 8 — the initial pursuer's identity and behaviour. **No build step.**

## What was read before asking

`DESIGN.md` in full (§3.7 movement schema, §5 enemies, §12 animation, §15 starting values), `PLAN.md` §6,
`PROJECT_LEDGER.md`, `DECISIONS.md` D29–D38, `WORKING_RULES.md`, and the code that bounds the design:
`Assets/_Project/Scripts/Player/MotorStates/` (eight states, **no wall run**), `MovementProfile.asset`,
`PlayerCameraRig.cs` (eye height fallback 1.62 m), `Enemies/SentryDrone.cs` (the prototype body).

Three facts drove the questions:

1. **Player eye is 1.62 m**, so a 1 m machine with all feet level sits below her comfortable view and every cue
   is under her eye line.
2. **She cannot follow it.** `ClimbState` exists only at authored mantle points (§3.7) and no wall-run state
   exists, so a wall/ceiling path is a strictly one-way advantage.
3. **Pillar 4** ("a player who dies should always be able to say what she saw coming") collides with a body
   that has no readable front.

## Round 1 — answers, verbatim option text

| # | Decision | Option she picked |
|---|---|---|
| Q1 | Height and posture | "1 m standing, and it rears to ~1.8 m to strike — it's small until it commits, and the rear-up is itself the warning. Costs one held pose per attack, but the rise is the thing her eye catches." |
| Q2 | How she reads intent | "A core light/eye that fixes on her before any limb commits, plus the limb winding up. Readable at a glance from any angle, but risks feeling like a UI cue bolted onto a body." |
| Q3 | Armed-limb layout | "Spread evenly around the body — there is no safe side, so flanking is a real risk and she has to read which limb is winding up rather than assume a back." |
| Q4 | Strike surfaces | "It can strike from any surface it's standing on — including arriving on a wall beside her and slashing down. Much stronger pressure and it makes the wall path matter in combat, but she has no answer to it until the ranged/magic weapons and wall-run exist." |
| Q5 | How the encounter ends | "Melee kill, but a console in the encounter can also shut it down — so the same fight teaches both the weapon and the link, at the cost of one more console and wiring." |

## Recorded

- `docs/DECISIONS.md` **D39–D43** (one entry per choice, her option text quoted verbatim, what each replaces,
  and the consequences each forces on the build).
- `docs/DESIGN.md` **§5.1 The radial five-leg pursuer** (new), §5's TBD narrowed, **§12** names Enemy 2 and its
  action list.
- `docs/PROJECT_LEDGER.md`: status, open question 8 narrowed to the link window, decision line added.

## Consequences that came out of the answers, not out of the questions

- **The rear-up must be procedural, not a clip.** Q1 asks for a 1.8 m strike posture; the body's orientation is
  solved from its feet. An animation override would break the one rule that makes the body legible, and one
  clip cannot serve a floor, a wall and a ceiling. So the rear is the legs pushing the core up, solved in
  surface-local space.
- **A wall strike is only legal when its arc reaches her** — which puts it inside her own melee reach. This is
  what lets Q4 be built before the ranged weapon and wall run exist; without it the machine attacks from
  positions she has no answer to.
- **Arrival must be announced on every surface**, ceiling included, because she cannot follow it there.
- **Q3 creates the need for Q5's console.** With no safe side, a player who cannot win the exchange has no
  retreat; the console is her only non-combat answer. That is also why the two answers are in tension below.
- **Q5 collides with §3.6.** The link costs ~1.6 s standing still, in front of a machine that can arrive from
  above. Reachable at all times makes the link never survivable; unreachable makes the alternative not exist.
  **Unresolved and blocking the encounter's layout** — round 2.

## Taken as mechanical (agent's call, recorded in DESIGN §5.1, veto-able)

- Walkable surfaces are **authored in the level**, not raycast-discovered — the same discipline as climbing
  being gated on mantle-point data.
- Gait keeps four feet planted and re-seats targets one at a time off the longest-stretched leg.
- It is `EnemyBrain` + a melee-slash attack strategy, sharing search/chase/attack/flee/return with the sentry.
- It carries `.anim` clips for its discrete actions **and** procedural locomotion, so it counts toward the
  animation deliverable (3 enemies, 8 actions) whichever way the rubric reads procedural animation.
- All numbers (health, speed, damage, wind-up, arc, reach) are tuning, not design; they start as defaults and
  are hers to move later.

## Round 2 — answers, verbatim option text

| # | Decision | What she picked |
|---|---|---|
| Q1 | The console's link window | **Replaced by a larger decision** (see D44). Her words: "we'll rework the hacking links when we get to it. actually a much more pressing decision which is currently just assumed is a combat system- i'd actually severely limit combat and have this game focused more on movement and stealth mechanics core loops. and direct combat being one of risk and non rewarding besides eliminating one immediate threat. we'll continue defining the core loop forward" |
| Q2 | Flee behaviour | "It goes where she can't: badly damaged, it climbs onto a wall or the ceiling and waits, then returns when she disengages. The surface rule becomes the flee behaviour and it's instantly readable. Costs a way to force it down — the encounter must give her one, or it stalls." |
| Q3 | Dodge rule | "The wind-up is the dodge window: dash or move during it and the arc misses, so the fight is timing. Keeps 'movement is the argument' true in combat. Costs a wind-up she must learn, so it has to start generous." |

## What round 2 produced

- **D44 — combat is a cost, not a reward.** Checked against `docs/ASSIGNMENT.md` first, because "severely limit
  combat" could have stranded a graded row: the brief mandates melee/ranged/magic, ranged+melee enemies with the
  five-state FSM, and three boss fights, but never mandates combat be frequent or rewarded. Compatible — with
  weight moved onto the boss arenas, which become the only mandatory combat and carry the weapon depth.
- **D45 — flee goes vertical**; the cost she named ("or it stalls") is discharged by D44: leaving is a legitimate
  end to the encounter, so a stalled fight is the game offering her the exit.
- **D46 — the wind-up is the dodge window**; the arc does not track her, and an evaded slash must be visibly
  spent or she cannot tell she escaped.
- The **link window** is deferred with the hacking rework, not answered.

## Reconciliation applied this session

| File | Change |
|---|---|
| `DECISIONS.md` | D39–D46 added; D43's open clause rewritten in place to **deferred**, pointing at D44 |
| `DESIGN.md` §1 | combat named as a cost in the high concept |
| `DESIGN.md` §3.4 | combat set reframed as deliberately thin; weapons exist for the brief and the bosses |
| `DESIGN.md` §4 | the moment-to-moment loop now leads with reading and stealth; §4's three-rung reward ladder replaced — the loop never rewards combat; stealth named as the spine |
| `DESIGN.md` §5 | "an enemy is an obstacle, not a prize"; each body judged on readability and how many ways past it the room offers; perception decides whether a district becomes a fight |
| `DESIGN.md` §5.1 | dodge rule and the vertical flee added |
| `PLAN.md` §4 | row 10 (core loop) and row 17 (+5 mechanics — stealth is now the natural candidate) |
| `PROJECT_LEDGER.md` | status, open questions 8/11/12/13, decision line, next action |

## Still open after this session (hers)

1. **Stealth and perception model** — now load-bearing; owns the hacking-link rework, and with it the console's
   window in this encounter.
2. **The loop's payoff** — combat pays nothing, so what the loop rewards a player with has no decision yet.
3. **Boss combat depth** — the three arenas now carry all mandatory combat.
4. **Pursuer tuning numbers** — health, speed, damage, wind-up, arc, reach; a later human pass once playable.

Nothing was built. No code was touched.
