# action-adventure

UNICAP *Level Design e Programação 3D* — Action/Adventure assignment (brief received 2026-11-06).
A separate project and a separate game from `hero-shooter`; the working method is the same (agent drives
the editor and code, Chloe plays, gates each phase).

**Status:** P0 — scaffold only. Unity 6000.6.3f1 + URP project imports clean, folder tree in place, docs
written. No gameplay code yet. Deadline is "mid-December" (plan assumes **2026-12-15**), no presentation; the
graded surface is a **build + design document + itch.io page**. Next: **mode B #1 on 2026-11-08 10:00** decides
theme, art family, the five free mechanics and the core loop — see `docs/MODE_B_2026-11-08.md`.

Reading order:

1. `docs/ASSIGNMENT.md` — the brief verbatim (pt-BR), its English translation, and the 18-row checklist.
2. `docs/PLAN.md` — architecture, requirement→system map, the 11 phases and their gates, decision list,
   cut list, risks.
3. `docs/PROJECT_LEDGER.md` — what is true right now: status, next action, decisions, evidence.
4. `docs/WORKING_RULES.md` — the two working modes (agent pass / human pass), decision classes, taste debt.
   In trial; supersedes nothing until she confirms it.

Engine: **Unity 6000.6.3f1**, URP 17.6.0, Input System 1.19.0, Cinemachine (editor bundles 6.6.0),
Timeline 6.6.0, ProBuilder 6.1.2, AI Navigation 2.0.12, MCP for Unity v10.0.0.
Build targets installed: Linux x86_64, Windows x86_64, Android.

The `Library/`, `Logs/`, `Temp/` and `UserSettings/` directories are local and ignored.
