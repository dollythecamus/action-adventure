# M4 — tower authoring built and verified

- **Closed:** 2026-11-23 (-03)
- **Scope:** the reusable section/cable/alert system her M3 verdict asked for, built and independently verified.
- **Outcome:** built, gate green, two real gaps named. Awaiting her review of `EntryBlockout`.

## Tasks in scope

| Date | Request | Result |
|---|---|---|
| 2026-11-23 morning | "Build systems that can be used to create the levels… write this plan for architecture" | `TOWER_AUTHORING_ARCHITECTURE.md`: shared section data, regeneration ownership, anchored cables, all-red fixture system. Read-only review against her request and Unity source; gates tightened so orphan locks, warm fixtures, rotated mantles and all three cable families are refused or required |
| 2026-11-23 | Build milestones 1–4 | `TowerSectionCatalog` (5 parts, catalog rev 2), recipe/scene builder, `TowerStableBinding`, cable runs with three profiles and baked meshes, alert controller with fixture binding, palette, batch entry point, proof renderer |
| 2026-11-23 | Build the sections | `ValidationSection`, `ServiceBend`, `EntryBlockout` with a declared seam; hand-authored roots survive rebuilds; unbound light, orphan binding, direct reference into `Generated` and stale revision all refuse publish |
| 2026-11-23 | Verify independently | Gate re-run byte-identical, three recipes valid, revisions match recipe hashes, alert audit clean at Pursuit, mantle rotation resolved, play mode sane |

## Decisions

The architecture's own rules are decisions in substance even without D-numbers: one clock per section (contradicted by the build), generated-vs-hand-authored ownership split, stable IDs instead of scene references, fail-closed validation on every unknown or stale key, the catalogue as a versioned asset rather than code.

D50 (clips vs procedural gait) remained the only open pursuer decision in this milestone's scope and was not touched here.

## Evidence

- `evidence/authoring-gate.json` — `ok: true`; cable endpoint error 0.0000 m; deterministic repeat; mutants refused.
- `evidence/*-proof.json`, `evidence/*.svg` — per-scene proof output; these under-report `cableCount`, `cableLength`, `catalogRevision` and `seed` as zero.
- `evidence/2026-11-23_tower-authoring-verification.md` — the full command list and every measured number.
- `evidence/probe_*.cs`, `evidence/results.json` — the independent pass's probes and raw results.
- Commits: `52d51eb` (plan), `545a848`, `8f46d93` (build), `9b0ee91` (gates tightened), `fdf5388`, `e9ce1f4`, `3693411`, `abe3640` (docs and verification).

## Known gaps, carried forward

1. **Cable density is 0.70 m/m against the accepted study's 7.57 m/m** — 10.7× sparser. The architecture's own density gate is not met; the profiles and attachments are sound.
2. **The alert is per section, not per loaded tower.** Two loaded sections can disagree during Pursuit; a section loaded mid-alert starts Calm.
3. The proof renderer's JSON is incomplete and contains no fixture audit; those numbers were reproduced by hand in the verification pass.

## Not verified

Hand-driven Scene-view place/swap/Undo, the batch entry point (the editor held the project), the hand-authored rebuild replay, the critical path with the real motor, reduced-flash rendering, support-move/reopen.

## Archived out

The three planning-gate tables as originally written, the first two section builds as superseded passes, and the cable-density study as an aspiration that the build did not reach.
