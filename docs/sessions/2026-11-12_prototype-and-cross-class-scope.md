# Session log — action-adventure

**Date:** 2026-11-12 (Thu), reviewed again at 21:1x · **session:** `local-8da597a4…`, `local-307c58e4…`; the review pass is unrecorded · **mode:** Offloading for the prototype, per her switch
**Subject:** the movement prototype authorized, D22 re-focus, D23 cross-class requirements, the sandbox build

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`, rewritten from logs like this one at each close.
> Blocks moved here verbatim on 2026-11-17 when the ledger was split; the wording is the session's own.

**Produced:** the bounded climb/flight sandbox `99_MovementSandbox.unity`, D21, D22, D23, and the D23 docs block. **Not done:** no player build, feel unplayed.

---

- **2026-11-12 09:51** · session `local-8da597a43bdddcaf529fe73f9857e11c3dc16102114a011f6fa4f2af29cb9dc3` · Chloe switched this project session from Integration to Offloading and authorized a bounded movement prototype now instead of waiting to specify the five puzzle mechanics. Her choices: compare climb and flight in a sandbox; prioritize precise/readable control. This is a scoped exception, not full scope/schedule approval. See D21 and `docs/features/movement-sandbox.md`.
- **2026-11-12 14:34** · session `local-307c58e4d74f380fbadb54aa5f1ef5d022699a0ace912563035732d1cdd1b71b` · Chloe narrowed the narrative to a robot-AI-controlled place; a human with a brain interface hacks systems, moves through levels and defeats robot enemies. She wants fun and cool mechanics to be the focus and narrative construction not to constrain gameplay. Earlier themes are optional undercurrent. Recorded as D22; supersedes the current-story constraints in D4, D6, D8–D10, D19 and D20. D21's bounded movement prototype remains the only authorized gameplay implementation.
- **2026-11-12 15:15** · session current · **Two new cross-class requirements** (D23): (a) a **level design** assignment — a design document arguing for a level, with blueprints; (b) a **3D animation** assignment — **3 enemy characters in 3D, 1 of them a boss, 8 animated actions distributed across the three**. Both use this project as the final product. The initial project requirements came from the programming class; these two come from separate classes. **Prioritization strategy**: concentrate polish on the animation-class characters (especially the boss among them) and the level-design document; deliberately reduce polish/scope on the other 2 programming-class bosses to protect delivery of these specific requirements. See D23 in `docs/DECISIONS.md`.

---

## Review pass (21:1x) and the sandbox build

2026-11-12 21:1x (-03) — nightly review, read-only. The D23 block above is real: `docs/DECISIONS.md`
(20:39:52), `docs/PLAN.md` (20:39:57) and this ledger (20:38:40) all carry it, written by session
`20261112_203728_b5f03e` whose only prompt is at 20:37 — so the "15:15" time on that requirements line is
wrong, the content is not. HEAD `8c74756` (14:38) and `0fcd607` (10:10) both land today; nothing was
committed after D23. Working tree: `ProjectSettings/Packages/com.unity.probuilder/Settings.json`,
`ProjectSettings/QualitySettings.asset`, `docs/{DECISIONS,PLAN,PROJECT_LEDGER}.md` modified and `notes.md`
untracked — the three pre-existing paths plus today's two docs writes. The Unity play-mode evidence is the
authoring session's, not re-run here.

2026-11-12 — Unity 6000.6.3f1 open Editor compiled the new scripts and built/saved `Assets/_Project/Scenes/99_MovementSandbox.unity`. MCP reported the scene active and clean with one player movement controller; Play mode reported a grounded player at (-7.00, 0.05, 0.00), and the Game view showed the two traversal routes and readable control sign. C# compile errors: 0; play-mode C# exceptions: 0. Flight-toggle probe: injected F edge reached controller Update and set `FlightEnabled=True`. Movement-route feel and actual human play remain unverified. Unity's `GPUResidentDrawer` unsupported-platform warning is present. Unrelated changes to ProBuilder settings, quality settings and `notes.md` remain untouched.
