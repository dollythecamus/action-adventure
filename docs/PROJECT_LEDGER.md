# Project ledger — action-adventure

Updated: 2026-11-07 00:40 (-03) · session `20261106_204821_4957cccd` (default profile)

**Status:** P0 scaffold complete and committed (`fbc2333`, plus the two docs commits). Unity 6000.6.3f1 URP
project imports clean (**0 `error CS`**, `Logs/import-1.log`, `import-2.log`), folder tree in place. **No
gameplay code exists.** Plan revision 2 is calendar-bound: deadline **mid-December, assumed 2026-12-15 (Tue)**,
no presentation, graded surface = build + design document + itch.io page. Working-method trial in force
(`docs/WORKING_RULES.md` rev 1); no project execution until she calls a mode.

**Next action:** reschedule **Mode B #1** — the slot booked for 2026-11-08 10:00 passed without the session
running (checked 2026-11-08 21:08). Agenda is ready and unchanged: `docs/MODE_B_2026-11-08.md`. Nothing in the
project moves before it.

Stage list (from `docs/PLAN.md` §6):
P0 scaffold — **done** · Mode B #1 — next · P1 movement gym — remaining · P2 combat — remaining ·
P3 puzzles — remaining · P4 narrative — remaining · P5 bosses — remaining · P6 diegetic UI + save — remaining ·
P7 art & animation — remaining · P8 endgame — remaining · P9 lighting & polish — remaining ·
P10 design document + itch page — remaining · P11 freeze & submit — remaining.

## Key dates

| Date | Weekday | What | Who set it |
|---|---|---|---|
| 2026-11-08 10:00 | Sunday | **Mode B #1** — theme, art family, 5 mechanics, core loop. **Slot passed without the session running** (checked 2026-11-08 21:08); needs a new time | hers, 2026-11-07 |
| ~2026-12-15 | Tuesday | **Deadline — "mid December", exact date unconfirmed** | course brief; the date is an assumption until she confirms |

## Requirements log

- **2026-11-06 20:48** · session `20261106_204821_4957cccd` · Brief received in chat (18 bullet rows,
  transcribed verbatim to `docs/ASSIGNMENT.md`; no LMS screenshot exists, the pasted text is the source of
  record). Hardware/system requirements are unusually specific compared to `hero-shooter`: three bosses,
  Timeline-style cutscenes, **diegetic/spatial UI only**, six named traversal verbs, diegetic start and save,
  epic endgame, +5 free mechanics, free theme.
- **2026-11-06 20:52** · same session · Clarification from Chloe: "similar to hero-shooter in the way we will
  work on it, but it's a different project." So: new repository, new game, same working method — no
  continuation of the hero-shooter content.

- **2026-11-06 23:59** · same session · **Working-method trial**: two modes — (A) agent pass, one plan phase
  per session, autonomous to ~70 % of the project; (B) human pass, called by her, where taste decisions are
  asked and recorded, backed by a single-window design surface for tunable numbers. Written to
  `docs/WORKING_RULES.md`. Explicitly **not** project execution — no gameplay code until she names a mode.

## Decisions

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

- **2026-11-08 21:08** · same session · She asked for the two-mode rules to be promoted into a **skill**
  (`two-mode-work`) so other sessions load them. Written with the per-project adoption rule and a bootstrap
  template; the local `docs/WORKING_RULES.md` stays the project's own copy, not a mirror.
  Same check: the **mode B #1 slot (2026-11-08 10:00) passed without the session running** — no decision
  recorded, no `mode-b/2026-11-08` tag, tree clean. It needs a new time.

## Open questions (hers)

1. **Exact deadline date** — "sometime mid December"; plan assumes 2026-12-15.
2. **Mode B #1** (2026-11-08 10:00): theme + art family, five mechanics, core loop.
3. **Design document language** — PT-BR, English, or both.

## Evidence

- `Logs/import-1.log` → `Exiting batchmode successfully now!`, `grep -c "error CS"` = 0; `Library/` = 1.1 G;
  `Packages/packages-lock.json` = 43 packages.
- `Logs/import-2.log` → same two checks after the folder tree was created (`.meta` files generated).
- `Assets/_Project/**` folder tree exists; `Assets/Settings/` holds the template's URP PC/Mobile assets and
  volume profile.

## Nothing blocked, nothing shared

Single-author repo (Chloe). No second workstream, so the ledger stays tracked in `docs/`.

## Taste debt

| Date | Defaulted in | Value taken | Decision it needs |
|---|---|---|---|
| 2026-11-06 | P0 scaffold (mode A) | Working slug `action-adventure`; project name not chosen | Theme + game title (PLAN §8 Q2) |

## Issues

_none raised yet._
