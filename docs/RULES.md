# Rules

How documents in this project are written, and how sessions have run so far. The documentation rules
below are what the live set was rewritten against. They apply to this repository only: they are not a
skill, they are not meant to travel to other projects, and no other repo is held to them.

## Workflow — decision pending

The two modes below are the record of how sessions have run in this project, not a standing
instruction. How agent and human workflows change is under review, and nothing here should be applied
to a session Chloe has specified differently. Until that is decided:

- **Chloe decides per session.** Whatever she asks for at the start of a task session governs that
  session — whether it is an agent pass, a human pass, neither, or something else.
- **No workflow judgement is deferred to the agent.** If a session does not say how to run, ask; do not
  infer a mode from the headings in this file.
- **The documentation rules still hold.** Rules 1–14 describe the documents, not the workflow, and they
  apply to every session regardless of how it runs.

The open decision is tracked in `STATE.md`.

## Premise

Taste is the human's. A designer's taste shapes a project even in its scaffolding — which mechanic gets
polished, what the numbers feel like, which corner of the level is worth the detour. When the agent fills
that space silently the game still *works* and feels like nobody's. So the work splits:

- **Agent pass** — requirements → code → docs → assembly, fast, one plan milestone at a time. Target: the
  project standing at roughly seventy percent, complete but unpolished.
- **Human pass** — the last thirty percent, where feel, look, balance, pacing and theme live, driven by her
  decisions, delivered as many small changes that accumulate.

Neither mode is allowed to do the other's job. An agent pass that quietly chooses the feel is a defect;
a human pass that spends its time on boilerplate is a waste of her attention.

## Mode A — agent pass (as practised so far)

Historically: any session not called as a human pass.

**One milestone per session.** Loop, in order, no step skipped:

1. **Know** — read `reference/ASSIGNMENT.md`, the milestone in `PLAN.md`, and `STATE.md` (what is built,
   the next action, open questions, taste debt). Restate the scope in one line before acting.
2. **Execute** — build exactly that scope. Not the next milestone, not a preview of it.
3. **Verify** — run the gate in `verification/GATES.md` **through the entry point the player or grader
   uses** (input → component → system). A gate passed by calling a method directly is unverified.
   Numbers, not adjectives: the count, the delta, the log line.
4. **Write state** — `STATE.md` (built, next action, open questions, debt), the system's document under
   `systems/`, and the milestone's evidence. Written this session, not remembered for the next.
5. **Stop** — report what passed and what did not, name one next action. Do not roll into the next
   milestone.

Rules inside mode A:

- Each session starts from files, never from remembered context. `STATE.md` is the only bridge between
  sessions, so a session that ends without updating it breaks the chain.
- A failed gate is reported as failed with its observed numbers, never as "mostly done".
- **Taste decisions are not made here.** When the scope needs one, take the default the plan already names,
  apply it, and log it as taste debt. If the gate itself depends on the taste decision, stop and ask — that
  is the one case where mode A halts.
- **A defaulted taste decision may later be expensive to undo, and that is accepted.** Mode A is the fast
  mode; if a human pass decides differently the affected part gets rebuilt, possibly largely. Log the
  default anyway, because the point of the log is that the rework is *planned* rather than discovered at
  the end.
- No new scope: an idea that arrives mid-milestone goes to open questions or the cut list.

## Mode B — human pass (as practised so far)

Historically: she named it — "human pass", "design/tuning session", "let's feel it out".

Agent duties:

1. **Ask first, build second.** Turn her intent into named, testable decisions; each option gets a
   recommendation and its cost in time or risk. Batch questions into one form per round — never one
   question per turn.
2. **Never decide taste silently**, not even to keep momentum. "Which looks better" is her call even when
   one answer is obviously cheaper.
3. **One change at a time, verified one at a time, committed once per tuning session.** Take a checkpoint
   before the session's first change, make the changes in sequence, verify each as it lands, and close with
   a single commit listing them. The checkpoint is what makes the session revertible as a whole without
   burying her history in thirty one-line commits.
4. **Consistency over novelty.** When a change establishes a pattern — readability, response time, a
   silhouette rule — apply it everywhere it belongs in the same pass. One polished boss beside two rough
   ones is worse than three consistent ones.
5. **Record the decisions** in `DECISIONS.md`: the choice, her reasoning in her words, and what it replaced.
   This is also code-walkthrough material — it explains *why* the numbers are what they are.

The bias to apply when she asks for changes: simpler · fewer knobs · clearer · more fun · avoids the thing
that feels off even when it is technically correct.

## Decision classes

Every decision the work needs falls into exactly one class:

| Class | Examples | Who decides | Where it is recorded |
|---|---|---|---|
| **Mechanical** | engine version, file layout, pooling strategy, where a collider goes, package choice | Agent | one line in `STATE.md` or the system document |
| **Taste** | damage numbers, cooldowns, camera height, health, level proportions, which verb feels good, boss pacing, palette, theme, difficulty ramp, UI placement | **Human only** | `DECISIONS.md`, or the taste-debt table while defaulted |
| **Out of scope** | anything the brief does not ask for and the plan does not carry | Agent logs, never builds | open questions / cut list |

The test for a taste decision: *would a different designer plausibly choose differently, and would the
player feel the difference?* If both are yes, it is hers.

## Taste debt

Mode A inevitably moves through space that is hers. That is acceptable **only if it is visible**:

- Every default taken for a taste decision is added to `STATE.md`'s taste-debt table the same session: what
  was defaulted, the value taken, the decision it needs, and the asset that owns it.
- The debt list is the agenda for the next human pass. A human pass opens by clearing it — confirming,
  changing or explicitly accepting each line.
- An accepted default becomes a `DECISIONS.md` entry and leaves the table. Nothing is deleted silently.

## The design surface (mode B's tool)

The bottleneck of a human pass is not ideas, it is *reaching* the thing that needs changing. So mode B
needs one window, not an asset hunt — and it is a **design surface, not a numbers table**: everything the
designer governs lives in it, including the arbitrary text she wants written.

Three tabs, one window:

- **Values** — every tunable number, grouped by system: ability cooldowns and damage, weapon stats, enemy
  health/speed/aggro ranges, boss phase thresholds, motor numbers, puzzle timings.
- **Choices** — non-numeric decisions: booleans, enums and flags. Which arena opens first, a verb toggled
  on or off, a boss's phase order, difficulty mode, which slot a verb occupies.
- **Text** — authored strings, whatever they are: menu labels, HUD copy, diegetic signs, boss names, the
  dialogue lines that are not yet a full node. Because of this tab, **no UI string is ever typed into a
  prefab**: world-space canvases read their copy from a string asset, so the window can write it and the
  same string exists in exactly one place.

Rules for the window: editable while playing, applied to the running instance; every entry shows its asset
path; reset-to-default per entry and per system; a diff export, so a tuning session ends as one commit. It
only exists if the data is data — numbers on `ScriptableObject` definitions, flags and enums on those same
definitions, strings in the string asset. It is a mode-B tool, built when a human pass actually needs it.

## Chaining sessions

- One milestone per session. Session boundaries are where context windows reset, and the pattern above
  makes that reset harmless: files in, milestone out, files written.
- The next session's first act is the **resume procedure** — `STATE.md` → `PLAN.md` → `git status` →
  verify the last claim → state the next action — which also catches a half-finished milestone.
- A human pass may span systems rather than milestones; it still ends by writing state and committing.

## How documents are written

Fourteen rules. They are what the live set is; a document that breaks one is a defect, not a style.

1. **One home, no repetition, no appending.** Each fact lives in one file; documents are edited, never
   appended to. Link across files instead of restating.
2. **Present state only.** `DESIGN.md`, `STATE.md`, `PLAN.md` and `systems/` are written in the present
   tense. No dated status blocks, no "superseded on…", no "previously…". History is git.
3. **Decisions: choice + reason, nothing else.** Her own words when the reason was taste. No edit dates, no
   revision narration, no deliberation. Superseded entries go to `archive/superseded/`.
4. **Evidence does not live in the living set.** `STATE.md` says what is true and links the milestone review
   (`archive/M<n>/review.md`). Numbers, probes and transcripts stay in that milestone's `evidence/`.
5. **Numbers live in the data assets.** A number may appear in a document only where the prose is
   meaningless without it, and only next to the `.asset` or `.json` field it comes from, which is
   authoritative. Prefer naming the field over quoting the value.
6. **`TBD` is the only placeholder.** "Still open", "left open", "to decide later" become `TBD` or a
   question in `STATE.md`.
7. **System documents describe structure, never narrative.** Files and entry points, data assets, contracts
   and invariants, what the system refuses, limits. No history, no evidence, no plans.
8. **Docs commits at milestones only.** Never mix documentation with code. A docs pass is one docs commit.
9. **Naming and size.** lowercase-kebab filenames, one subject each, roughly two hundred lines before
   splitting, relative links from the docs root.
10. **Language: English.** Portuguese only where a requirement demands it — the brief verbatim.
11. **Task logs.** Written only when Chloe asks at task end, five to fifteen lines, request → result,
    committed docs-only, absorbed into the milestone review and moved to `archive/M<n>/logs/`.
12. **`PLAN.md` holds milestones, not steps.** No per-task plans in `PLAN.md`.
13. **One review per milestone**, in `archive/M<n>/`, with its evidence.
14. **Every task ships its definition `.asset`** for anything tunable; documents point at it.

## What this does not change

- The brief's checklist stays the grading truth (`reference/ASSIGNMENT.md`, 18 rows plus the two
  cross-class rows).
- The plan stays intent, state stays state, and neither restates the other.
- Commit is part of done, and a milestone's documents are written in that milestone's session.
- Anything unfinished at the end of a milestone goes to the cut list, never forward.
