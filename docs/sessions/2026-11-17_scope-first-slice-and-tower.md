# Session log — action-adventure

**Date:** 2026-11-17 (Tue) 19:07 → 20:57 · **session:** `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` and `local-6f8fb2a581b129ce31bffe371d17cd4841716d00fd59029f43773e7188d21607` · **mode:** Offloading + one batched choice form
**Subject:** the first playable slice chosen, and the full-height tower showcase built

> One file per session. This is the dated record — requirements as they arrived, status as it changed,
> evidence as it was measured, next-actions as they were superseded — and it is **not** the project's
> current state. That is `../PROJECT_LEDGER.md`, rewritten from logs like this one at each close.
> Blocks moved here verbatim on 2026-11-17 when the ledger was split; the wording is the session's own.

**Produced:** D29 and D31–D38 in `DECISIONS.md`, `PLAN.md` §§5–6 (slice-first, the 103–171 h estimate, D38's daily pace), and the non-playable `00_TowerInteriorExperiment.unity` showcase (six districts, 180 m span, 84 renderers, 0 validation issues). The commits after 20:07 (`19cc2f8`, `be8dc38`, `e4029ad`, `884b47f`, `8617afb`) are this stream continuing and **were never written into the ledger** — the ledger's head was 50 minutes behind HEAD when it was split.

---

- **2026-11-17 19:07** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · Mode B tower-level direction: dense, varied terraces along the interior walls; routes discovered among the density rather than continuous curved walks or a sparse, obvious path; secondary wall openings/rooms; occasional outward reaches at landmark points; top objective; destruction of the tower near the ending and the final boss in the ruins. Recorded in `DESIGN.md` §§1, 6, 8 and `DECISIONS.md` D29. Specific layouts and landmark identities remain open.

---

- **2026-11-17 19:30** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · Proposed post-movement direction: "I suggest we go ahead with starting creating the scene and levels, and also elaborating enemies. then we work on building each of these systems deeper." Record this as the focus to consider in the scope/schedule re-baseline, not yet as an implementation phase list; the plan's re-baseline gate still requires scope, cuts and phases to be set against 2026-12-04.
- **2026-11-17 19:33** · session `local-6f8fb2a581b129ce31bffe371d17cd4841716d00fd59029f43773e7188d21607` · Offload a bounded tower scene experiment from D29: new full-height non-playable showcase scene; user chose pronounced 1:4 bottom-to-top radius flare. Preserve the current design document and do not add the scene to build settings.
- **2026-11-17 19:47** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · First playable scope chosen: "One playable tower slice (one scene/level blockout) plus the enemy roles needed for it; deepen both after"; the full-height experiment stays "a separate non-playable reference experiment" and the playable slice is planned separately. Exact slice/roles and the scope/cut/gate re-baseline remain open.
- **2026-11-17 19:54** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · First playable slice location selected in the choice form: "Lower-tower entry / first terrace district". Footprint/layout and enemy-role details remain open.
- **2026-11-17 20:01** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · First encounter role chosen: "One melee pursuer". This does not settle identity, silhouette, attack strategy, later enemy roles, or the full roster.
- **2026-11-17 20:07** · session `local-e0589e90c8aeada1d7ca40eb0ab5ccd35f02e67777bd524a07f4af5d71cb77c3` · First-slice route shape selected: "Rising sequence of dense terrace pockets with a landmark visible ahead (clearer ascent, less backtracking)". Exact footprint, connections, landmark identity/placement remain open.
- **2026-11-17 20:04** · session `local-6f8fb2a581b129ce31bffe371d17cd4841716d00fd59029f43773e7188d21607` · Resume the full-height tower showcase: user requested a real closed interior and experimentation with different layouts. Interpret the shell as fully enclosing the atrium while preserving its upward/downward sightline. Layout comparison format/count awaits one scope choice. Unity editor reports the saved scene is clean; do not overwrite/discard any subsequent designer edits.

---

**Status (2026-11-17 19:30, this session):** The new scene/level and enemy-first sequence is recorded as Chloe's proposed direction for the re-baseline, not as a revised phase list. The plan still requires scope, cuts and gates before gameplay implementation. No Unity scene or code changed; unrelated Unity settings and `notes.md` remain untouched.

---

**Status (2026-11-17 19:42, this session):** Offloaded showcase scene built from D29, with Chloe's approved 1:4 flare and full-height view. Six districts span 180 m, with radii 30–120 m, 32 terrace spurs, 22 wall panels, 5 wall rooms/openings, and 20 landmark pieces. Unity scene validation: 0 issues; 84 renderers, 0 missing materials, 1 camera, 2 lights. The scene is not playable and was deliberately left out of Build Settings. Camera capture reviewed; its temporary screenshot assets were removed from `Assets/`. Unrelated ProjectSettings edits and `notes.md` remain untouched.

---

**Status (2026-11-17 20:07, this session):** `DECISIONS.md` D31–D34, `PLAN.md`, and `DESIGN.md` record the one-slice scope, lower-tower entry / first-terrace location, single melee-pursuer encounter, and rising dense-pocket route toward a visible landmark; commits: `79e2490`, `3fc3299`, `6bcb75c`, `f41dbf7`. No playable-scene or enemy implementation was done. Exact footprint/connections, landmark identity/placement, pursuer behavior, wider roster, assignment mapping, cuts and phase gates remain open. The `motor-rewrite` merge remains Chloe's separate decision. The tower experiment and pre-existing Unity settings / `notes.md` changes were left untouched and uncommitted.

---

## Next action at the time

**Next action (2026-11-17 20:07):** **Re-baseline post-movement scope and schedule against 2026-12-04.** D31–D34 set one lower-tower entry / first-terrace scene/level blockout, rising through dense pockets toward a visible landmark, with one melee pursuer in its initial encounter. The full-height non-playable tower experiment remains a separate reference. Still open: exact footprint/connections, landmark identity/placement, pursuer behavior, wider enemy roster, assignment mapping, cuts and phase gates. **Separately, the `motor-rewrite` → `main` merge is Chloe's decision** and is not being taken here. Still open from earlier rounds: whether a slide should ever be jumpable.

---

## Last verified

2026-11-17 19:32 (-03) — **status question answered from the plan, read-only on code.** Measured this pass: one scene exists
(`Assets/_Project/Scenes/99_MovementSandbox.unity`), **0 `.anim` assets**, and **no player build anywhere in the tree** (no
`*.x86_64`, `*.exe`, `Build*/`, `*_Data/`), so the itch.io/`P1x` delivery gate has nothing behind it yet. Deadline
2026-12-04 is **17 days** out. Two stale plan lines corrected in place: §6's schedule row still read "Next: Chloe's playtest
and movement feedback", and §5 still called the climb/flight sandbox "the only approved prototype" with "her playtest is
next" — the movement sprint is done and accepted.

## Uncommitted-state notes as written at the time (cross-session)

## Scope/schedule re-baseline is pending

The complete 2026-12-04 playable scope and phase schedule remain unbaselined. D21 authorizes only the bounded climb/flight movement sandbox; do not treat D22's mechanics-first direction as approval for unrelated implementation. D22 makes the current frame a robot-AI-controlled place with brain-interface hacking, movement and robot enemies; previous coexistence/observation/AI-ecology ideas are optional subtext. D19/D20 are superseded where they constrained play to observation or restoring a safe channel. Five optional mechanics and robot-enemy/boss designs remain open. Quaternius is still the eventual base, but exact package contents/import are unverified. Three pre-existing working-tree changes remain untouched: `ProjectSettings/Packages/com.unity.probuilder/Settings.json` (modified), `ProjectSettings/QualitySettings.asset` (modified), and `notes.md` (untracked). **2026-11-13:** a fourth path appeared — `ProjectSettings/URPProjectSettings.asset` gained one field (`m_ProjectSettingFolderPath: URPDefaultResources`) written by the running editor during this session; it is not hers and was deliberately left uncommitted. **2026-11-17:** two more `ProjectSettings` paths appeared. `ProjectSettings.asset` gained `runInBackground: 1`, which **I
set** through a probe so the play loop would tick while the editor was unfocused (it was not ticking, and the first two
play-mode requests were silently dropped) — harmless for a prototype, not hers, and revertible in one line.
`TimeManager.asset` was rewritten by the editor into `serializedVersion: 2` on its own. Both left uncommitted.

**Also not mine:** `Assets/_Project/Scenes/99_MovementSandbox.unity` shows 445 changed lines of URP re-serialization (`UniversalAdditionalLightData` added to the lights) that the editor wrote on its own refresh while the scripts were being added; the committed scene at `601f221` is the one she played, and the scene regenerates from `MovementSandboxBuilder` in one menu click either way. Left uncommitted rather than committed under my name.
