# 2026-11-17 — melee pursuer: probe recipe and numbers

Session `20261117_224017_af98130b`. Branch `motor-rewrite`. Unity 6000.6.3f1, headless (`-batchmode
-nographics`), no editor window (her choice: "headless batchmode: compile plus an automated play-mode probe").

Everything below was read out of the running player, not from the editor. The gate is one command pair; the
player it builds is the arena itself, so the thing measured is the thing a player runs.

## Commands

```bash
# 1. compile + generate the arena scene + build the probe player  (~4-5 min, shader variants on first run)
steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec \
  /home/chloe/Unity/Hub/Editor/6000.6.3f1/Editor/Unity -batchmode -nographics \
  -logFile Logs/build-probe-player22.log -projectPath /home/chloe/projects/action-adventure \
  -executeMethod PursuerArenaBuilder.BuildProbePlayer'

# 2. run it
steam-run bash -c 'LD_LIBRARY_PATH=/usr/lib64:/usr/lib exec \
  ./Builds/pursuer-probe/PursuerProbe.x86_64 -batchmode -nographics -pursuerProbe \
  -probeOut Logs/pursuer-probe.json -logFile Logs/pursuer-probe-final.log'
```

Why those wrappers: the editor binary alone fails on `libpango-1.0.so.0`; under `steam-run` alone
`UnityShaderCompiler` fails on `libtinfo.so.6` and every shader import times out; the `LD_LIBRARY_PATH` prefix
is what makes the compiler connect (the same fix the Hub wrapper carries in `~/nixos/home/programs/unity.nix`).

Scene build alone (no player): `-executeMethod PursuerArenaBuilder.BuildFromCommandLine`. Menu equivalent:
`Action Adventure → Build Pursuer Arena`.

## Result

`Logs/pursuer-probe.json` — **22 checks, 22 passed, 0 failed**; probe exit code **0**. Reproduced three times
across the last three builds with the same verdicts.

| Check | Result |
|---|---|
| `stance.five_feet_planted` | planted=5 |
| `stance.feet_on_surface` | every foot within 0.08 m of `floor` |
| `stance.standing_height_is_one_metre` | shell top 0.970 m |
| `input.synthetic_keyboard_drives_the_motor` | 2.053 m on a held W, peak 4.16 m/s |
| `gait.steps_taken` | 9 steps in 1.6 s of chase |
| `gait.four_feet_stay_planted` | minimum planted feet = 4 of 5 |
| `gait.one_leg_at_a_time` | max simultaneous steps = 1 |
| `gait.body_follows_its_feet` | core travelled 4.120 m |
| `telegraph.committed_to_a_wind_up` | state=attack, phase=WindUp |
| `telegraph.wind_up_is_generous` | 1.000 s |
| `telegraph.body_rears` | raise peaked at 1.00 (shell top 1.733 m) |
| `telegraph.core_light_commits` | alert level 2 |
| `dodge.arc_was_swung` | swings 0 → 2, Swing phase observed |
| `dodge.movement_during_wind_up_evades` | health 82 → 82 while moving 2.288 m through the wind-up |
| `dodge.swing_is_spent` | lastSwingHit=false, Recover phase observed |
| `strike.standing_still_gets_hit` | health 64 → 46 |
| `strike.damage_matches_the_strategy` | 18 taken, 18 configured |
| `flee.enters_flee_when_badly_damaged` | 37.8 % health → state=flee |
| `flee.goes_where_she_cannot_follow` | `floor` → `ceiling` (up.y = −1.00) |
| `flee.returns_when_she_disengages` | back on `floor` after 7.10 s |
| `death.player_attack_kills_it` | dead after 3 data spikes |
| `death.collapses_on_the_surface` | shell top 0.350 m |

Other measured values: flee transition 0.867 s (`floor` → `ceiling`), hit latency 1.533 s from standing in front
to the arc landing, `dodge_swing_window_s` 0.817 s.

## What the run does not prove

- **How it looks.** No frame was rendered (`-nographics`). The block body, the leg splay at stand height and the
  claw sweep are unreviewed by eye — the ledger carries that as a row for her.
- **Play feel.** The wind-up, the reach and the flee threshold are agent defaults; nobody has fought it.
- **The console ending.** Out of scope this pass; `PursuerBody.Shutdown()` exists and is unwired.
- **`.anim` clips.** Locomotion, rear, strike and collapse are procedural (her call this pass).
- **Arrival sound.** Only the core-light pulse exists; DESIGN's "sound of its feet" has no asset.

## Bugs this gate caught (kept because each is a trap worth remembering)

1. A stance sampled mid-chase reads as a gait defect → park the brain for stance checks.
2. A strike that starts while a leg is stepping puts three feet down, not four → strikes begin only from a
   fully planted stance, and gait steps stop while any strike phase is active.
3. Measuring a wind-up and *then* pressing the dodge key measures the window after it closed → press as you
   measure.
4. Distance-only disengage never fires in a 14 m arena → distance, unseen, or six seconds outside the exchange.
5. `-batchmode` runs ~50 000 fps; a CharacterController's per-frame delta falls below its skin width and it
   reports zero velocity, so the player looks frozen while the motor reads 4.16 m/s → cap the probe at 60 fps.
6. A queued Input System state event is not held across headless frames → re-queue held keys with an explicit
   `InputSystem.Update()` from an execution-order-front `Update`; leave mouse presses on the automatic path, or
   the forced update eats the "pressed this frame" edge.
7. A dodge that strafes past `attackExitDistance` makes the brain abort, so "not hit" passes with no swing to be
   hit by → release the key mid-wind-up and require a counted swing plus an observed Swing and Recover phase.

## Tuning pass (2026-11-18) — the crawl fix, the profile asset, the debug rig

Her eyes found the walk crawling. The reach limit that enforces "legs drive the body" was being applied every
frame, so a lagging foot pulled the core down. It now applies to the rear only, and an over-stretched foot is
pulled toward the body instead.

Verified with the *editor* run of the same probe (an open editor no longer blocks the gate):

- rebuild the scene: menu `Action Adventure → Build Pursuer Arena`
- run the gate: menu `Action Adventure → Run Pursuer Probe (play mode)` → `Logs/pursuer-probe.json`

Result: **24 checks, 24 passed, 0 failed** (two new: `tuning.reads_the_profile_asset`,
`gait.stands_while_walking`).

| Value | Before | After |
|---|---|---|
| shell top while walking (min) | crawling, ~0.1–0.2 m core | **0.970 m** (min and mean) |
| shell top standing | 0.970 m | 0.970 m |
| shell top at full rear | 1.733 m | **1.667 m** (feet at stand radius now cap it — by design) |
| checks | 22 | **24** |

Also verified through MCP in the open editor, edit mode: the click resolver's raycast from the player camera hits
`Floor` and `Wall North` and finds their `WalkableSurface` (labels `floor`, `wall north`), and the scene's
`Pursuer Debug` object has body, brain, surface set and camera all wired, with the body pointing at
`PursuerProfile.asset`.

Not verified: the overlay's appearance and the click feel — those need her, in play mode.
