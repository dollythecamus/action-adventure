# Prototype slice

Four scripts in `Assets/_Project/Scripts/` that proved the loop's shape before the tower existed:
hack a console, open a door, disarm sentries, kill something with the data spike. They are **dormant
prototypes inside `99_MovementSandbox`**, kept because they still run and still demonstrate the loop;
they are not under development and nothing in the tower work depends on them.

| Script | What it does |
|---|---|
| `Systems/HackConsole.cs` | Stand in reach, hold `Q`, and a progress figure advances over the console's hold time. Completion sets `IsHacked`, opens its door and disarms every wired sentry. Status is a world-space label, not a canvas. |
| `Systems/SecurityDoor.cs` | A barrier that lifts over its own duration and disables its collider. |
| `Enemies/SentryDrone.cs` | Hovers at chest height, patrols two anchors, chases on sight, damages on contact, dies at zero health, and can be disarmed by a hack — it drops and greys out. |
| `Player/PlayerCombat.cs` | The data spike: a short-range raycast, fixed damage and cooldown, plus health, death and respawn at spawn. |

They are the only combat and interaction code in the project. `PlayerCombat` names no body: `IDamageable`
is what it hits, and both the sentry and the pursuer implement it.

## Limits, including one design gap

- **The link's cost is not enforced.** Design says she stands still while linking (DESIGN §3.6);
  `HackConsole` only checks range, so walking away pauses progress instead of breaking the link. Either
  the code enforces the cost or the design drops the claim. `HackConsole` is the prototype the real link
  will be built from, so the gap is recorded here and carried in [STATE.md](../STATE.md).
- **No navigation.** The sentries move in a straight line with no obstacle avoidance and can walk into
  walls.
- **No win condition.** Reaching the vault is not detected.
- **Never played by a human.** Damage, drone speed, hold time and contact rate are guesses; the numbers
  live in the scripts, not in an asset, because these scripts are not on the tuning surface.
- **Blockout bodies.** The sentry is primitives and the player combat is a raycast with no visual.
