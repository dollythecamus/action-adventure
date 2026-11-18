# Session log — action-adventure

**Date:** 2026-11-06 (Fri), continuing past midnight to 11-07 00:35 · **session:** `20261106_204821_4957cccd`, same chat · **mode:** agent pass for the scaffold, planning only for gameplay
**Subject:** the brief, the new repo, the working-method trial

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`, rewritten from logs like this one at each close.
> Blocks moved here verbatim on 2026-11-17 when the ledger was split; the wording is the session's own.

**Produced:** `docs/ASSIGNMENT.md` (brief transcribed verbatim — no LMS screenshot exists), the repo from the URP blank template, `docs/WORKING_RULES.md` rev 1, plan revision 2 (mid-December deadline, itch.io page, fresh code, imported art). **Not done:** no gameplay code; no mode named until she named one.

---

- **2026-11-06 20:48** · session `20261106_204821_4957cccd` · Brief received in chat (18 bullet rows,
  transcribed verbatim to `docs/ASSIGNMENT.md`; no LMS screenshot exists, the pasted text is the source of
  record). Hardware/system requirements are unusually specific compared to `hero-shooter`: three bosses,
  Timeline-style cutscenes, **diegetic/spatial UI only**, six named traversal verbs, diegetic start and save,
  epic endgame, +5 free mechanics, free theme.

---

- **2026-11-06 20:52** · same session · Clarification from Chloe: "similar to hero-shooter in the way we will
  work on it, but it's a different project." So: new repository, new game, same working method — no
  continuation of the hero-shooter content.

- **2026-11-06 23:59** · same session · **Working-method trial**: two modes — (A) agent pass, one plan phase
  per session, autonomous to ~70 % of the project; (B) human pass, called by her, where taste decisions are
  asked and recorded, backed by a single-window design surface for tunable numbers. Written to
  `docs/WORKING_RULES.md`. Explicitly **not** project execution — no gameplay code until she names a mode.

---

## Decisions taken

- 2026-11-06 — Project is a **new repo** at `/home/chloe/projects/action-adventure`, not a branch or a
  folder of `hero-shooter`. Working slug `action-adventure`; renameable until the first push, after the theme
  is chosen.
- 2026-11-06 — Created from the **URP blank template** (`com.unity.template.urp-blank-17.2.1.tgz`) by
  extraction, not by `-createProject`, because only explicit templates exist on disk (see `unity-maestro`
  `references/headless-project-creation.md`).
- 2026-11-06 — Dropped the template's `collab-proxy` and `visualscripting`; added ProBuilder, Cinemachine and
  MCP for Unity, plus the built-in modules a 3D game needs (`particlesystem`, `ui`, `physics`, `animation`,
  `audio`, `video`, `ai`, `uielements`, `imgui`, `jsonserialize`). Rationale: `hero-shooter` proved a missing
  `com.unity.modules.*` entry breaks compilation (`UnityEngine.ParticleSystem` did not exist until the module
  was added).
- 2026-11-06 — `Packages/manifest.json` keeps `com.unity.cinemachine: 3.1.7` while the editor resolves its
  bundled **6.6.0** (`Packages/packages-lock.json`, `source: builtin`). 6.6.0 is the Cinemachine 3.x API
  (`CinemachineCamera`, `CinemachineFollow`, `CinemachineThirdPersonFollow` all present under
  `Library/PackageCache/com.unity.cinemachine@1b8d58983403/Runtime/`). P1 code must use the 3.x names.

---

## Working-rules trial v1 and the plan answers (11-07 00:05 → 00:35)

- **2026-11-07 00:05** · same session · Working-rules trial v1 answers (hers): **Q7** log the taste default
  and continue — a later taste decision may force a large rework, which is acceptable because mode A is the
  fast mode; **Q8** the design surface covers non-numeric choices too, including menus and HUD with arbitrary
  written text, all through the one interface; **Q9** one commit per tuning session (not one per change);
  **Q10** the rules stay local to this project while on trial, and are reviewed against results before being
  applied to other projects. Folded into `docs/WORKING_RULES.md` as revision 1.
  **Q10 superseded 2026-11-08**: she asked for the rules to be written as a skill usable in other sessions —
  the skill is `two-mode-work` (SKILL.md + `templates/WORKING_RULES.md` + `references/design-surface.md`).
  Adoption remains opt-in per project: the skill refuses to retrofit itself onto a project that has not
  adopted the modes, so "usable elsewhere" never became "silently applied everywhere".

- **2026-11-07 00:35** · same session · Plan answers (Q1–Q6): deadline **mid-December, no presentations**;
  wants an **itch.io page** and a **design document coherent with the theme and the decisions**; theme, the
  five free mechanics and the art/animation approach deferred to a **mode B session 2026-11-08 10:00**; builds
  **Linux + Windows**; code **written fresh** (no reuse from `hero-shooter`); art imported rather than authored,
  but must not look like programmer art. Applied as `docs/PLAN.md` revision 2.

## Key dates as recorded at the time

| Date | Weekday | What | Who set it |
|---|---|---|---|
| 2026-11-08 10:00 | Sunday | **Mode B #1** — theme, art family, 5 mechanics, core loop. Slot passed without the session running; superseded 2026-11-13 | hers, 2026-11-07 |
| ~2026-12-15 | Tuesday | **Superseded deadline assumption** — prior "mid December" interpretation | agent, 2026-11-07; superseded 2026-11-10 by Dec 4 |

Moved out of the ledger's key-dates table on 2026-11-17: it keeps only dates that still gate work.
