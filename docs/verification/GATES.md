# Gates

The three runnable gates. Each one is the only proof a system works: it returns a machine-readable
report, and a gate is passed by the report, not by an adjective. Reports are written to `Logs/`, which is
ignored by git; the copy that survives is the one in the milestone's `evidence/`.

A gate that cannot be run from a build entry point is not a gate. Where a headless path exists it is
given, because it is the reproducible one.

## Movement

**Command.** In the editor, open `99_MovementSandbox.unity` and run **Action Adventure → Run Movement
Probe (Play Mode)**; the runner enters play mode, runs the probe and leaves play mode on its own.

Headless equivalent: launch the player build with `-movementProbe -probeOut <path>`.

**Pass criterion.** Every check in the report passes. The gate covers the eight states' transitions, the
dash's direction and speed at several pitches, the sprint handover, the mantle landing at her own column,
the stance capsule and eye blend, headroom refusal, the three grace windows with their zeroing rules, and
the readout's assisted-jump line. Each check carries its measured value in the report.

**Report.** `Logs/movement-probe.json`. The copy of record is
`archive/M1-movement-2026-11-17/evidence/movement-probe.json`, with the commands and the before/after
numbers in the [M1 review](../archive/M1-movement-2026-11-17/review.md) and the [M2 review](../archive/M2-pursuer-2026-11-18/review.md).

## Pursuer

**Command.** In the editor, open `01_PursuerArena.unity` and run **Action Adventure → Run Pursuer Probe
(play mode)**.

Headless equivalent, from the repo root:

```
steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec \
  <unity-editor>/Unity -batchmode -nographics -logFile Logs/build-probe-player.log \
  -projectPath "$PWD" -executeMethod PursuerArenaBuilder.BuildProbePlayer'

steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec \
  ./Builds/pursuer-probe/PursuerProbe.x86_64 -batchmode -nographics -pursuerProbe \
  -probeOut "$PWD/Logs/pursuer-probe.json" -logFile "$PWD/Logs/pursuer-probe-final.log"'
```

**Pass criterion.** Exit code 0; exit 1 means a check failed and exit 2 means the watchdog fired. The
probe asserts the body's stance and walking height, the gait's planted-foot count, the rear cap, the
wind-up duration, that a dodge leaves the arc spent with her health unchanged, the damage in and out, the
flee to an overhead face and the return, the profile asset being wired, and the surface set.

Two harness facts: `-batchmode` runs unthrottled, so the probe caps the frame rate (an uncapped
`CharacterController` move is smaller than its skin width and reports zero velocity); and a held input
state is not preserved across frames headless, so held keys are re-queued from an early execution-order
update.

**Report.** `Logs/pursuer-probe.json`. The copy of record is
`archive/M2-pursuer-2026-11-18/evidence/pursuer-probe.json`, with the defects it caught in the
[M2 review](../archive/M2-pursuer-2026-11-18/review.md).

## Tower authoring

**Command.** **Action Adventure → Tower Authoring → Run Authoring Gate.** It reads recipes and the catalog
only; it builds no scene and needs no play mode. `Rebuild Fixtures And Sections` must have run at least
once, because the gate validates against the catalog revision and the recipe hashes on disk.

Batch equivalent: `TowerAuthoringBatch.Execute` with `-towerCommand validate -towerRecipe
Assets/_Project/TowerAuthoring/Recipes/<section>.json -towerRevision <n> -towerReport <path>`; it exits
non-zero on errors.

**Pass criterion.** The report's `ok` is true, which requires: three cable profile families present with at
least one attachment, every cable endpoint coincident with its anchor, a deterministic repeat of the same
input, a broken anchor refused, a pinned run stable across a reseed, an orphan lock refused, a rotated
mantle accepted with its original direction rejected, density within the profile budget, and each section
plus its declared seam validating. Per-scene alert audits (no warm, unbound or non-red fixture at Pursuit)
are separate from the gate and were reproduced by hand — see the
[M4 review](../archive/M4-tower-authoring-2026-11-23/review.md).

**Report.** `Logs/TowerAuthoring/authoring-gate.json`, with per-section proof renders beside it. The copy
of record is `archive/M4-tower-authoring-2026-11-23/evidence/authoring-gate.json`.

## What the gates do not cover

Feel, look and readability — those are Chloe's verdicts at a milestone. The gates also do not cover the
physical input path for every verb (the probes drive the intent seam and synthetic edges), the human
Scene-view workflow for the authoring tools, or batch parity with the palette. Each milestone review names
what it did not verify at close.
