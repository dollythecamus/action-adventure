# Project ledger — action-adventure

Updated: 2026-11-06 21:00 (-03) · session `20261106_204821_4957cccd` (default profile)

**Status:** P0 scaffold complete and committed. Unity 6000.6.3f1 URP project created headless from the
`urp-blank` template, imported twice with **0 `error CS`** (`Logs/import-1.log`, `Logs/import-2.log`), folder
tree created, docs written. **No gameplay code exists.** Plan is not calendar-bound: the deadline is not in
the brief. A working-method trial (`docs/WORKING_RULES.md`, two modes) is in force from 2026-11-06 23:59 —
no project execution until she calls a mode; **revision 1** (2026-11-07 00:05) folds in her answers Q7–Q10.

**Next action:** P1 — the movement gym (`99_Gym.unity`: first-person rig + six traversal verbs), which starts
only after Chloe answers `docs/PLAN.md` §8 Q1–Q6 and says go.

Stage list (from `docs/PLAN.md` §6):
P0 scaffold — **done** · P1 movement — next · P2 combat — remaining · P3 puzzles — remaining ·
P4 narrative — remaining · P5 bosses — remaining · P6 diegetic UI + save — remaining ·
P7 animation & art — remaining · P8 endgame — remaining · P9 lighting & polish — remaining ·
P10 freeze & submit — remaining.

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

## Open questions (hers to answer — `docs/PLAN.md` §8)

1. Deadline + assessment format (presentation + oral code walkthrough?).
2. Theme (recommendation: vertical ruin-city).
3. Animation source (recommendation: Mixamo rigs).
4. The five free-choice mechanics (recommendation: plan §5 A–E).
5. Build targets / itch.io upload.
6. Reuse stance: copy-and-adapt `hero-shooter` primitives vs write fresh (recommendation: copy-and-adapt).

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
