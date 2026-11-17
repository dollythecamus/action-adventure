# 2026-11-17 · T7–T8 — the dash's own speed, and the transition grace

Mode B, session `local-5265f39c6ad62db566d0e4d32ad9ce73b6f15e08f36d329b651eec2c1e82467b`. Plan: `docs/PLAN.md` §12,
decisions: `docs/DECISIONS.md` D28. Commits: `6320b97` (code + asset + `DESIGN.md`), then the docs commit on top of it.

## What was built

| T7 | `DashState` keeps its speed in `PlanarVelocity` (as every other state does) and publishes `Pose.Speed = HorizontalSpeed` |
|---|---|
| T8 | `coyoteTime` / `slideLandBuffer` / `jumpBufferTime` = 0.10 s each · `MotorContext.CoyoteLeft`, `SlideIntentLeft`, `JumpIntentLeft` · `MotorContext.Jump(height, assist)` as the one jump · clocks ticked only by `PlayerMotor.Update` · latches zeroed entering any state other than `Locomotion`/`Air` · `MotorAssistKind` + the readout's `assist` line |

## How it was measured

Compile: `refresh_unity {"compile":"request","mode":"force","wait_for_ready":true}` → `Library/ScriptAssemblies/Assembly-CSharp.dll`
rebuilt at **18:46:57**, `grep -c 'error CS' Logs/Editor.log` → **0** (whole file, not just since the last run).

Probes ran in play mode over the MCP bridge (`127.0.0.1:8089`, v10.0.0), driven with
`scripts/unity_mcp_http.py --code-file <probe>.cs`. **They drive the state seam** — `PlayerMotor.ChangeState` to select the
state, then `IMotorState.Tick(context, synthesisedInput, 0.016)` with fields set directly — which is the same seam the
2026-11-17 feel-pass probes used. **This is a call-site measurement, not the device path.** The press paths that changed
(`Space` in `AirState`, `Ctrl` in `AirState`) read `MotorInput.Read` unchanged; injected *held* keys do not land at this
editor's frame rate (measured 14:35 the same day), so they were not re-proven here. `Shift`'s dash path *was* driven
through the public intent (`StartDash`) rather than the device.

### T7 — the readout stops lying

```
T7 start: state=Locomotion grounded=True started=True
hSpeedAfterStart=26.00   planar=(0.00, 0.00, 26.00)
poseSpeedAfterTick=26.00 hSpeedAfterTick=26.00
```

`StartDash(forward)` → `DashState.Enter` → `PlanarVelocity` **26.00** in the shared field, which is what
`MotorDebugHud` prints. One `Tick(0.016)` later `Pose.Speed` reads **26.00** (it is published per tick, as before).
Handover value: `dashSpeed 26 × dashExitRetain 0.32` = **8.32** — unchanged code, arithmetic, not a new measurement.

### T8 — the grace, one behaviour per line

| Probe | Setup | Result | Reading |
|---|---|---|---|
| coyote fires | `Air`, `Grounded=false`, `CoyoteLeft=0.08`, `VerticalVelocity=-2`, `JumpPressed` | **vY 7.50**, `CoyoteJumps=1`, `assist=Coyote` | the launch happened; 7.85 minus one gravity step (22 × 0.016) |
| coyote refuses | same, `CoyoteLeft=0` | vY **-2.35**, `CoyoteJumps=0` | one tick of gravity, no launch |
| one jump per leave | inside the window, two presses with a reset between | first **7.50**, second **-0.85**, `CoyoteJumps=1` | the grace is spent by `Jump()`, so no double jump |
| buffered jump | `Grounded=true`, `VerticalVelocity=-3`, `JumpIntentLeft=0.05`, no press | **vY 7.85**, `BufferedJumps=1`, **no** `Locomotion` request | it launches on the touchdown frame and stays in `Air` |
| lands normally | same, `JumpIntentLeft=0` | vY **-1.35**, `BufferedJumps=0` | the buffer is what made the difference |
| air latch set | `Air`, 6.00 m/s, `CtrlHeld` | `SlideIntentLeft=`**0.10** | the latch is armed |
| air latch cleared | same, `CtrlHeld=false` | `SlideIntentLeft=`**0.00** | releasing cancels, per her "holding" |
| touchdown consumes it | latch armed, then `Locomotion` + `Grounded` + same held snapshot (no fresh edge) | **state `Slide`**, tier `Crouch`, speed **6.00** | the slide starts on the landing |
| control, no latch | same landing, `SlideIntentLeft=0` | state `Locomotion`, speed 5.62 | the latch is load-bearing |
| old edge path intact | grounded, 6.00 m/s, `CtrlPressed` | state `Slide`, speed 6.00 | the pre-existing entry still works |

### The clock, live

A 45-frame trace via `EditorApplication.update` (printed `G`/`A` + `CoyoteLeft` + y) after a +12 m teleport:

```
G0.100@9.3  A0.000@7.9  A0.000@7.7  A0.000@7.7 … A0.000@4.1
```

Refill on the ground reads **0.100** and holds there for as long as she stands (`G0.100` repeated in an earlier trace);
in the air it reads **0.000**. The step from 0.100 to 0.000 in one frame is the **frame length, not a defect**: the first
frame after an MCP call is clamped at `Time.maximumDeltaTime` **0.333 s**, which is 3× the grace, so the whole window is
spent in one tick. Consequence for the next pass: this editor cannot resolve a 0.10 s decay curve at clamped frame
lengths — the *consumers* were therefore verified at a fixed `dt = 0.016`, and any probe that wants the curve must lower
`maximumDeltaTime` for the run and restore it afterwards.

## State after the pass

- Play mode exited cleanly; `Application.isPlaying=False`, the player transform is back at the scene value and the scene is
  not dirty (`manage_scene get_active` → `isDirty:false` at the end).
- `git status --porcelain -uall` before the docs commit: the ten code/asset/doc files of this pass, plus her five
  `ProjectSettings/*` edits and `notes.md` — **hers, untouched, not committed**.
- Not verified: the device path (above), and **feel** — no human has played a 0.10 s grace.
