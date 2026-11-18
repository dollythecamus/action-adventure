# Session log — action-adventure

**Date:** 2026-11-17 (Tue) 21:15 → · **session:** `local-8b900d09f7ec2f0adea3f1bd0d99d96cc12a659d135cbc17c34558d8c1e5dbb3` · **mode:** Offloading (documentation work, no game work)
**Subject:** split the ledger into current-state-only + one log per session

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`.

---

## Requirement (hers, verbatim, 21:15)

> "hi, go into action-adventure project and see that the project documentation looks messy now. i'm
> seeing tons of status update history one on top of the other- it's not making sense to read.
> i want a change to these documents as well as our projects that use documentation (in skill
> project-ledger) to separate 'history update logs' from 'actual current state of a project'
> history update logs can be one per session, inside a folder- then when the work from that session is
> ending, use the logs written in that session to update toward 'actual current state of project' written
> in PROJECT_LEDGER.md"

Scope taken: this project's documents plus the `project-ledger` skill (so every project that uses it
follows the same split). Other projects' existing ledgers are **not** rewritten in this session — the
skill carries a lazy-migration rule, applied the next time each project is touched.

## What the file looked like when this started

`docs/PROJECT_LEDGER.md`, 689 lines, measured this session:

- **14 stacked `**Status (timestamp)**` blocks** at the head, newest first, covering 2026-11-13 21:45 →
  2026-11-17 20:07 — every one still fully written out, none superseded in place.
- **5 `**Next action**` blocks**, 4 of them marked superseded but left in the body.
- **2 separate `## Last verified` headings** and 11 dated verification entries under them.
- **5 `## Evidence` sections** for the same day.
- The head was **50 minutes behind HEAD**: the commits after 20:07 (`19cc2f8`, `be8dc38`, `e4029ad`,
  `884b47f`, `8617afb` — D35–D38, the full-brief estimate, D38's daily pace) were never written into the
  ledger at all.

## What changed

Split into two file types, mechanically (a script sliced the old file by line range — no retyping, no
paraphrase):

- `docs/sessions/` — **10 session logs**, one per session/date stream: 11-06 setup, 11-08 skill, 11-10
  story, 11-12 prototype, 11-13 playtests + motor rewrite, 11-13 design document, 11-16 re-verification,
  11-17 P8 change list, 11-17 feel pass + grace, 11-17 scope + tower showcase. Each has a header (date,
  session id, mode, subject, what it produced) and carries its blocks verbatim.
- `docs/PROJECT_LEDGER.md` — rewritten to **251 lines** of current state only: how the file works,
  status (3 short paragraphs), one next action + stopping point, phase list, scope in force, key dates,
  open questions, one line per decision that still moves status, the Issues table, Taste debt, current
  evidence, documents, uncommitted, "nothing shared", handoff. No dated status blocks anywhere.

Two corrections made during the split, both recorded here rather than silently:

1. **The head was stale.** D35–D38 and `PLAN.md` §6's estimate and *Next* row were read from the newest
   commits and are what the new `Status` / `Next action` / `Scope in force` state — the ledger now says
   what HEAD says, not what the 20:07 block said.
2. **Six Issues rows still read `open`** although her 2026-11-17 verdict ("i'm satisfied with the
   movement like this for now") closed the movement loop. They are now
   `**accepted 2026-11-17** — closed by her movement verdict, not scheduled`, with the evidence text
   kept. **0 open issues remain.** No row was deleted.

## Also committed this session

`Assets/_Project/Data/MovementProfile.asset` was dirty with two eye heights she tuned in the editor at
21:06 — `eyeCrouch` 1.15 → 1.10 and `slideEyeHeight` 0.85 → 0.75. Committed on its own, naming the
numbers, per D30's standing rule that her `.asset` edits are hers: never reverted, never re-asked.

## Verification

- **Line-preservation check (the one that matters):** every non-blank line of the 689-line file was
  looked up in the new ledger plus the ten session files. 581 non-blank lines; **14 not found, each
  accounted for by name**: the old `Updated:` line (superseded), 3 headings (`## Requirements log`,
  `## 2026-11-12 requirement and verification`, the duplicate `## Last verified`), the old phase-list
  line (rewritten), and the 6 Issues rows whose status cell changed. Nothing else went missing — the
  check is a set lookup per line, not an eyeball pass.
- **Branch state measured:** `motor-rewrite` = `8617afb`, **30 ahead / 0 behind** `main`, and **10
  commits unpushed** against `origin/motor-rewrite`. HEAD is docs-only for the newest commits.
- **Deadline arithmetic:** `2026-12-04 − 2026-11-17 = 17 days`.
- **Not verified:** nothing about the game. No code, scene, prefab or asset was touched; the two eye
  heights were committed as found, not played. No compile was run this session — the 0 `error CS` mark
  quoted in the ledger is the 19:12:32 build, not a re-run.

## Open at close

- Her `motor-rewrite` → `main` merge decision, and the 10 unpushed commits that go with it.
- The slice's footprint/connections, landmark identity, pursuer identity, and the cut/phase split — all
  hers, listed in the ledger's open questions.
- Other projects' ledgers are not yet migrated; the skill now carries the rule and the recipe.
