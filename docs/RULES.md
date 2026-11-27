## Documentation rules

For editing documentation files or code comments in this repo.

### Purpose

Documentation exists to carry what the code and the git history cannot. Every line is read into an
agent's context, so every line costs attention. A line earns its place only if a future reader would
otherwise get something wrong or spend real time rediscovering it. When in doubt, leave it out.

### Write this

1. **Failure modes with the literal error.** Name the exact message, log line or symptom and the
   condition that produces it. An agent can act on a quoted error; it cannot act on "this can break".
2. **Workarounds and pins with a removal condition.** If a version is pinned or a bug is worked around,
   name the upstream cause (issue, commit, version) and end with the condition for deleting it: "drop
   this once X ships Y". A workaround without that clause is a fossil.
3. **Negative space.** State what is deliberately not done, not exposed, not managed or not fixed, with
   the reason. This stops a later editor from correcting something that was left alone on purpose.
4. **Ordering and timing.** Record anything that only works in a specific sequence or after a delay:
   initialization order, reload-before-restart, a race that was observed. These are cheap to write and
   expensive to rediscover.
5. **Cross-system couplings.** Record any place where a change in one system silently affects another:
   a value that must match across two files, a tool that reads another tool's output, a format that two
   modules depend on. Write it at both ends, linking rather than restating.

### Do not write this

6. **Labels that restate the next line.** A comment that repeats what the code or option name already
   says is noise. Comment the reason, never the action.
7. **The same policy told in several places.** A policy lives in one file and is linked from the rest.
   Five comments narrating one decision mean five edits when it changes, and one of them will be missed.
8. **Chronology in a state document.** Dated status blocks, scratchpads and "previously…" notes belong
   to git. A state document holds only what is true now.
9. **Plans or descriptions of work that no longer exists.** When a feature is reverted or dropped, its
   docs are deleted or archived in the same pass. Nothing in the living set may point at them.
10. **Dead references.** Every link and file path in a doc resolves. A reference that cannot be
    resolved, including across repos, says so explicitly or is removed.
11. **Restated rules per harness or agent.** Shared instructions (secrets, staging paths, verification)
    live once and are imported or linked. Do not copy them into each agent's own file.

### Structure

12. **One home, no repetition, no appending.** Each fact lives in one file; documents are edited, never
    appended to. Link across files instead of restating.
13. **Present state only.** `DESIGN.md`, `STATE.md`, `PLAN.md` and `systems/` are written in the present
    tense. No dated status blocks, no "superseded on…", no "previously…". History is git.
14. **Decisions: choice + reason, nothing else.** Her own words when the reason was taste. No edit dates,
    no revision narration, no deliberation. Superseded entries go to `archive/superseded/`.
15. **Evidence does not live in the living set.** `STATE.md` says what is true and links the milestone
    review (`archive/M<n>/review.md`). Numbers, probes and transcripts stay in that milestone's
    `evidence/`.
16. **Numbers live in the data assets.** A number may appear in a document only where the prose is
    meaningless without it, and only next to the `.asset` or `.json` field it comes from, which is
    authoritative. Prefer naming the field over quoting the value.
17. **`TBD` is the only placeholder.** "Still open", "left open", "to decide later" become `TBD` or a
    question in `STATE.md`.
18. **System documents describe structure, never narrative.** Files and entry points, data assets,
    contracts and invariants, what the system refuses, limits, and the failure modes, couplings and
    ordering constraints above. No history, no evidence, no plans.
19. **`PLAN.md` holds milestones, not steps.** No per-task plans in `PLAN.md`.

### Process

20. **Docs commits at milestones only.** Never mix documentation with code. A docs pass is one docs commit.
21. **One review per milestone**, in `archive/M<n>/`, with its evidence.
22. **Task logs.** Written only when Chloe asks at task end, five to fifteen lines, request → result,
    committed docs-only, absorbed into the milestone review and moved to `archive/M<n>/logs/`.
23. **Every task ships its definition `.asset`** for anything tunable; documents point at it.
24. **Naming and size.** lowercase-kebab filenames, one subject each, roughly two hundred lines before
    splitting, relative links from the docs root.
25. **Language: English.** Portuguese only where a requirement demands it — the brief verbatim.

### Before saving any doc or comment

Ask three things: would a reader get something wrong without this line, does this fact already live
somewhere else, and will this still be true after the next change? If the answers are no, yes and no,
delete it.