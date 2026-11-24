# Gameplay slice — hack console, security door, sentry drones

**Status:** built 2026-11-13, verified by probe, **not yet played by a human**. Prototype-only: block
bodies, provisional numbers, no art pass.

Built because Chloe's read after the first playtest was that movement in an empty gym will keep
feeling awkward until there is something to do with it: "the awkward will be more filled out when
there's stuff to do with all the planned mechanics". This is the first vertical slice of D22's loop —
a place controlled by robot AI, a human with a brain interface hacking systems, and robot enemies.

## What exists

| Piece | Script | What it does |
|---|---|---|
| Hack console | `Assets/_Project/Scripts/Systems/HackConsole.cs` | Stand within 3.2 m, hold `Q`, link resolves over 1.6 s. Completion opens its door and disarms every wired sentry. World-space status label (no canvas). |
| Security door | `Assets/_Project/Scripts/Systems/SecurityDoor.cs` | Barrier that lifts 3.2 m over 0.9 s and disables its collider. |
| Sentry drone | `Assets/_Project/Scripts/Enemies/SentryDrone.cs` | Hovers at chest height, patrols two anchors, chases within 14 m sight, damages on contact every 0.9 s, dies at 0 HP, can be disarmed by a hack (drops and greys out). |
| Player combat | `Assets/_Project/Scripts/Player/PlayerCombat.cs` | `LMB` data spike: 16 m raycast, 14 damage, 0.28 s cooldown. 100 HP, dies, respawns at spawn after 1.2 s. |

Layout: the console sits at `(12, 1.1, -3)` in front of a walled vault; the door at `(12, 1.5, 1)`;
the vault walls form a room with a green goal pad inside; two sentries patrol between the console and
the door. The vault is open-topped and the walls are 3 m, so climbing or dashing over them is a valid
alternate route — deliberate for now, a candidate for gating later.

## Decisions taken while building (agent's, per the ledger's decision rules)

- **`Q` for the hack, not `E`.** `E` is already held for climbing, and every vertical face is
  climbable, so one key doing both would misfire at the console.
- **Contact damage is a horizontal test.** A 3D distance check with a body hovering at 1.5 m only
  fires when the player stands directly underneath the drone — measured, then fixed.
- **The drone stops closing at contact range.** Continuously walking into the player shoved the
  `CharacterController` ~16 m across the map during the contact probe.
- **Data spike is a raycast, not a projectile.** Cheapest thing that proves "the player can defeat a
  robot"; a projectile is a later decision, not an assumption.
- **No UI canvas.** Standing rule: UI is authored as prefabs. The one read needed here (is the console
  linked?) is a world-space `TextMesh`, so nothing is built in code that a screen would later replace.

## Verification

Probe commands and numbers: `docs/tasks/2026-11-13_movement-and-slice.md`. Summary:

- Contact damage: player 100 → 52 HP over 4 contact events; drone state `patrol → chase`.
- Attack: 3 spikes, drone 30 → 16 → 2 → 0, destroyed, `Kills=1`.
- Hack: progress 0.50 at 0.8 s of a 1.6 s hold; completion sets `IsHacked`, opens the door
  (`blocker.enabled=false`, door rises 1.5 → 4.70), disarms the wired drone (`State=disarmed`, body
  drops 0.85 m), and the label reads `LINK ESTABLISHED / vault open`.

## Limits

- Nothing here has been played by anyone. Combat feel, drone speed, hack duration and the contact
  damage rate are all guesses.
- The drones do not navigate — they move in a straight line and have no obstacle avoidance, so they
  can walk into the vault walls.
- No death feedback beyond the console log and the respawn.
- The slice is not wired to any win condition; reaching the vault is not detected yet.
