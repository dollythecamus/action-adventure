# Working rules — two modes

Revision 0 · 2026-11-06 · status: **TRIAL**, applies to this project only until it has survived a few
phases. Written from Chloe's 2026-11-06 brief; open points are marked **OWED** and are questions in
`docs/PROJECT_LEDGER.md`.

## Premise

Taste is the human's. A designer's taste shapes a project even in its scaffolding — which mechanic gets
polished, what the numbers feel like, which corner of the level is worth the detour. When the agent fills
that space silently the game still *works* and feels like nobody's. So the work splits:

- **Agent pass** — requirements → code → docs → assembly, fast, one plan phase at a time. Target: the
  project standing at ~70 %, complete but unpolished.
- **Human pass** — the last 30 %, where feel, look, balance, pacing and theme live, driven by her
  decisions, delivered as many small changes that accumulate.

Neither mode is allowed to do the other's job. An agent pass that quietly chooses the feel is a defect;
a human pass that spends its time on boilerplate is a waste of her attention.

## Mode A — agent pass (the default)

Trigger: any session that is not explicitly called as a human pass.

**One phase per session.** Loop, in order, no step skipped:

1. **Know** — read `docs/ASSIGNMENT.md`, the phase in `docs/PLAN.md`, and `docs/PROJECT_LEDGER.md`
   (status, next action, open questions, taste debt). Restate the scope in one line before acting.
2. **Execute** — build exactly that phase. Not the next one, not a preview of it.
3. **Verify** — run the phase's gate from the plan, **through the entry point the player or grader
   uses** (input → component → system). A gate passed by calling a method directly is unverified.
   Numbers, not adjectives: the count, the delta, the log line.
4. **Write state** — ledger (`Status`, `Next action`, `Evidence`, uncommitted files), the system's
   `docs/features/<system>.md`, and `docs/tasks/<date>_<phase>.md` holding the probe commands, the
   values they returned and the bugs the gate caught. Written this session, not remembered for the next.
5. **Commit and stop** — commit the phase and its docs, report what passed and what did not, name one
   next action. Do not roll into the next phase.

Rules inside mode A:

- Each session starts from files, never from remembered context. The ledger is the only bridge between
  sessions, so the session that ends without updating it breaks the chain.
- A failed gate is reported as failed with its observed numbers, never as "mostly done".
- **Taste decisions are not made here.** When the phase needs one, take the default the plan already
  names, apply it, and log it as taste debt (below). If the phase's own gate depends on the taste
  decision, stop and ask — that is the one case where mode A halts.
- No new scope: an idea that arrives mid-phase goes to `Open questions` or the plan's cut list.

## Mode B — human pass (she calls it)

Trigger: she says so — "human pass", "design/tuning session", "let's feel it out".

Purpose: the taste layer, and the stream of small changes that add up to a better game.

Agent duties:

1. **Ask first, build second.** Turn her intent into named, testable decisions; each option gets a
   recommendation and its cost in time or risk. Batch questions into one form per round — never one
   question per turn.
2. **Never decide taste silently**, not even to keep momentum. "Which looks better" is her call even
   when one answer is obviously cheaper.
3. **One change at a time, each committed separately**, so any single change can be reverted alone.
   Verification: she plays it; the agent probes what she cannot see (object counts, damage deltas,
   state transitions, framerate).
4. **Consistency over novelty.** When a change establishes a pattern (readability, response time, a
   silhouette rule), apply it everywhere it belongs in the same pass. One polished boss beside two
   rough ones is worse than three consistent ones.
5. **Record the decisions** in `docs/DECISIONS.md`: date, the choice, her reasoning, and what the
   choice replaced. This is also code-walkthrough material — it explains *why* the numbers are what
   they are.

The bias to apply when she asks for changes: simpler · fewer knobs · clearer · more fun · avoids the
thing that feels off even when it is technically correct.

## Decision classes — the load-bearing rule

Every decision the work needs falls into exactly one class:

| Class | Examples | Who decides | Where it is recorded |
|---|---|---|---|
| **Mechanical** | engine version, file layout, pooling strategy, where a collider goes, package choice | Agent | one line in the ledger or the feature doc |
| **Taste** | damage numbers, cooldowns, camera height, health, level proportions, which verb feels good, boss pacing, palette, theme, difficulty ramp, UI placement | **Human only** | `docs/DECISIONS.md` (mode B) or the taste-debt list (mode A default) |
| **Out of scope** | anything the brief does not ask for and the plan does not carry | Agent logs, never builds | `Open questions` / cut list |

The test for a taste decision: *would a different designer plausibly choose differently, and would the
player feel the difference?* If both are yes, it is hers.

## Taste debt

Mode A inevitably moves through space that is hers. That is acceptable **only if it is visible**:

- Every default taken for a taste decision is appended to `## Taste debt` in the ledger the same session:
  `date · what was defaulted · the value taken · the decision it needs`.
- The debt list is the agenda for the next human pass. A human pass always opens by clearing it —
  confirming, changing or explicitly accepting each line.
- A default that is accepted becomes a `docs/DECISIONS.md` entry and leaves the list. Nothing is deleted
  silently.

## The design surface (mode B's tool)

The bottleneck of a human pass is not ideas, it is *reaching* the numbers. So mode B needs one window,
not an asset hunt:

- **One editor window** listing every globally editable design value, grouped by system: ability
  cooldowns and damage, weapon stats, enemy health/speed/aggro ranges, boss phase thresholds, player
  motor numbers (jump height, dash distance, wall-run duration, grapple speed), puzzle timings.
- **Editable while playing**, applied to the running instance so a change is felt in the same second.
- **Every value shows its asset path**, so a number on screen is traceable to the thing that owns it.
- **Reset to default** per value and per system, and a **diff export** so a tuning session ends as one
  commit of changed numbers, not as lost inspector edits.
- It only exists if the data is data: every tunable lives on a `ScriptableObject` definition and the
  window reads them through one interface (`IDesignTunable`). Hardcoded numbers are the reason this tool
  cannot be built later, so the "data over hardcode" plan rule is what buys it.
- **OWED:** whether the surface covers non-numeric design choices too (which arena opens first, a verb
  toggled on/off), or stays numbers-only for the first trial.

It is a mode-B tool: built when a human pass actually needs it, not during assembly. Earliest useful
point in this project is after P2, when the definitions exist.

## Chaining sessions

- One phase per session. Session boundaries are where context windows reset, and the pattern above makes
  that reset harmless: files in, phase out, files written.
- The next session's first act is the **resume procedure** (ledger → plan → `git status` → verify the
  last claim → state the next action), which also catches a half-finished phase.
- A human pass may span systems rather than phases; it still ends by writing state and committing.

## What this does not change

- The brief's requirement checklist stays the grading truth (`docs/ASSIGNMENT.md`, 18 rows).
- The plan stays the intent; the ledger stays the state; neither restates the other.
- Commit is part of done, and the docs of a phase are written in that phase's session.
- Anything unfinished at the end of a phase goes to the cut list, never forward.
