# action-adventure

UNICAP *Level Design e Programação 3D* — Action/Adventure assignment (brief received 2026-11-06).
A separate project and a separate game from `hero-shooter`; the working method is the same (agent drives
the editor and code, Chloe plays, gates each phase).

**Status:** the movement sprint is built and accepted, and the first enemy now exists — the radial five-leg
pursuer from DESIGN §5.1 runs in its own arena scene (`01_PursuerArena`, headless probe 22/22) but is not yet
placed in a slice or wired to a console. No other gameplay is implemented. **Deadline: 2026-12-04 (Friday)**; the whole-project scope/schedule remains unbaselined. Current direction (D22): a robot-AI-controlled place; a human with an embodied brain interface hacks environmental systems, moves through levels and defeats robot enemies. Fun movement, hacking and combat mechanics are the focus; the narrative is lean, and earlier coexistence/body-wire/AI-ecology ideas are optional undercurrent only. The movement sandbox is the only authorized gameplay prototype; Chloe's playtest is next. Quaternius remains the eventual premade base, but no pack was imported; exact assets wait for scope re-baselining.

Reading order:

1. `docs/ASSIGNMENT.md` — the brief verbatim (pt-BR), its English translation, and the 18-row checklist.
2. `docs/DESIGN.md` — the design document. States the design as it is, edited in place, no changelog;
   `TBD` marks every slot Chloe has not decided yet. Read this as true about the game.
3. `docs/PLAN.md` — architecture, requirement-to-system map, the dated scope/schedule state, and remaining decisions.
4. `docs/PROJECT_LEDGER.md` — what is true right now: status, next action, decisions, evidence.
5. `docs/WORKING_RULES.md` — the two working modes (agent pass / human pass), decision classes, taste debt.
   In trial; supersedes nothing until she confirms it.
6. `docs/ASSET_CANDIDATES.md` — source-verified comparison; Quaternius base chosen; exact pack and identity choices remain open.
7. `docs/features/movement-sandbox.md` — controls, scope, verification and current limitations of the climb/flight prototype.

Engine: **Unity 6000.6.3f1**, URP 17.6.0, Input System 1.19.0, Cinemachine (editor bundles 6.6.0),
Timeline 6.6.0, ProBuilder 6.1.2, AI Navigation 2.0.12, MCP for Unity v10.0.0.
Build targets installed: Linux x86_64, Windows x86_64, Android.

The `Library/`, `Logs/`, `Temp/` and `UserSettings/` directories are local and ignored.
