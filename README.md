# action-adventure

UNICAP *Level Design e Programação 3D* — Action/Adventure assignment (brief received 2026-11-06).
A separate project and a separate game from `hero-shooter`; the working method is the same (agent drives
the editor and code, Chloe plays, gates each phase).

**Status:** P0 — scaffold only. Unity 6000.6.3f1 + URP project imports clean, folder tree in place, docs
written. No gameplay code yet. **Deadline: 2026-12-04 (Friday)**; the old 2026-12-15 schedule is superseded and
must be re-baselined before implementation. Current direction: observation/puzzle-led—inspect the environment/interface, interpret clues and solve access puzzles, handle occasional human-built security encounters, then observe the AI—anchored on restoring a safe observation channel. Required melee/ranged enemy behaviors and three bosses remain assignment requirements; their placement and scope are unresolved. Quaternius is the premade base plus procedurally animated, arthropod-inspired AI machine bodies that interact, avoid human settlements and form remote settlements. Resource gathering/transport is the first observed behavior; material design and props are deferred until playable scope is clear, and the goal/niche remain unresolved. Exact Quaternius pack/version remains open; no pack was downloaded or imported. Expanded research is in `docs/ASSET_CANDIDATES.md`; see `docs/PLAN.md` and `docs/DECISIONS.md`.

Reading order:

1. `docs/ASSIGNMENT.md` — the brief verbatim (pt-BR), its English translation, and the 18-row checklist.
2. `docs/PLAN.md` — architecture, requirement-to-system map, the dated scope/schedule state, and remaining decisions.
3. `docs/PROJECT_LEDGER.md` — what is true right now: status, next action, decisions, evidence.
4. `docs/WORKING_RULES.md` — the two working modes (agent pass / human pass), decision classes, taste debt.
   In trial; supersedes nothing until she confirms it.
5. `docs/ASSET_CANDIDATES.md` — source-verified comparison; Quaternius base chosen; exact pack and identity choices remain open.
6. `docs/features/movement-sandbox.md` — controls, scope, verification and current limitations of the climb/flight prototype.

Engine: **Unity 6000.6.3f1**, URP 17.6.0, Input System 1.19.0, Cinemachine (editor bundles 6.6.0),
Timeline 6.6.0, ProBuilder 6.1.2, AI Navigation 2.0.12, MCP for Unity v10.0.0.
Build targets installed: Linux x86_64, Windows x86_64, Android.

The `Library/`, `Logs/`, `Temp/` and `UserSettings/` directories are local and ignored.
