# 2026-11-18 — movement probe: three defects reproduced, fixed, and gated

Session `local-dc9072aa9498c7c7a6c841c3d83c97a903b070d46274dfd8c7aaa7eeef1fb7f7`. Branch `motor-rewrite`.
Unity 6000.6.3f1, the **open editor** on `99_MovementSandbox` (nothing was rebuilt; the probe adds itself at
runtime through `SessionState`, so the scene on disk is never modified).

## How to run it

```
Action Adventure → Run Movement Probe (Play Mode)        # menu, in the open editor

# equivalent through the MCP-for-Unity bridge (127.0.0.1:8089):
EditorApplication.ExecuteMenuItem("Action Adventure/Run Movement Probe (Play Mode)")
```

The probe writes `Logs/movement-probe.json` and leaves play mode on its own. **Compile first and wait for
`EditorApplication.isCompiling == false`** — a run started while the editor was still importing began with dead
input (every synthetic key press was lost, the dash never started and the run aborted before the report). One
failed attempt of exactly that shape happened this session; the recipe above is the one that works.

The runtime half is `Assets/_Project/Scripts/Player/MovementProbe.cs`; the menu is
`Assets/Editor/MovementProbeRunner.cs`. A player build would need the component in its scene and the
`-movementProbe -probeOut <path>` arguments; no probe scene is generated yet, so this gate is editor-only.

## Result

Final: **15 checks, 15 passed, 0 failed** (`Logs/movement-probe.json`, kept as the evidence beside this doc).
Each report was reproduced before any code changed; the "before" column is that run.

| Check | Before | After |
|---|---|---|
| `dash.started_on_shift_with_no_direction` | pass | pass |
| `dash.left_the_burst_as_a_sprint` | pass | pass |
| `dash.no_input_stops_on_the_ground` | **fail — 6.93 m** | pass — **1.37 m** |
| `dash.no_input_stop_is_quick` | **fail — 1.25 s** | pass — **0.35 s** |
| `dash.no_input_falls_back_to_walk` | pass | pass |
| `climb.authored_point_found` | pass | pass |
| `climb.no_regrab_on_the_mantle_landing` | **fail — Climb + Mantle seen** | pass — neither |
| `climb.space_jumps_instead` | **fail — Air never seen** | pass — Air |
| `camera.no_mantle_spin_at_the_exit` | **fail — 180.0° turn** | pass — 0.0° |
| `climb.still_starts_at_the_authored_face` | pass | pass |
| `camera.mantle_never_turns_past_90_degrees` | not written | pass — climbs, looks back, tops out, view 180° → 180° |
| `bob.frequency_setting_exists` | **fail — no field** | pass — `bobFrequency = 1.6` |
| `bob.frequency_is_the_shipped_setting` | **fail — 6.47 Hz** | pass — 1.47 Hz measured (phase 1.59 Hz) |
| `bob.frequency_is_not_the_old_speed_rate` | **fail — 6.47 Hz ≈ speed × 1.6** | pass — 1.47 Hz |
| `bob.frequency_follows_a_second_setting` | not reachable | pass — 1.47 Hz → 3.24 Hz when the setting went 1.6 → 3.2 |

Raw values from the final run:

```
dash_burst_m 4.769 · dash_no_input_slide_m 1.373 · dash_no_input_stop_s 0.350 · tier after burst Sprint → Walk
mantle exit stand (-7.00, 5.32, 8.90) · yaw 0.0 → 0.0 · states Air
mantle guard: climbed 0.482 s, view 180.0 → 180.0
bob camera amplitude 0.040 m at 1.6 Hz, 0.021 m at 3.2 Hz · phase 1.585 / 3.167 Hz
```

## Mutation — proving the new guard check can fail

The mantle-yaw guard was commented out and the probe re-run: **1 failed, 14 passed**, the red check exactly
`camera.mantle_never_turns_past_90_degrees` — “view went 180° → 360.0°”. The guard was restored and the final
green run above re-ran on the restored tree. (The three original reports were their own before/after evidence:
the pre-fix run failed 8 checks.)

## What this does not prove

- **How any of it feels.** The probe measures state, distance, time and camera rate; it cannot judge whether
  1.37 m of stop reads as friction or as a wall, nor whether 1.6 Hz is the bob rate she wants. Her replay is the
  closing evidence.
- **The sprint-with-input glide.** `groundDrag` is untouched on purpose; a player who holds a direction still
  coasts. That is the momentum tier by design and was not part of the report.
- **A player build.** The gate ran in the editor. The probe supports `-movementProbe` but no scene/build path
  ships it yet.
- **Other authored mantle points.** The fix is in `MantlePoint.Covers`, so every point inherits it; only the
  climb wall's point and the approach step were driven by this probe.
