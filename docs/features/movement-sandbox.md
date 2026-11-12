# Movement sandbox — exploratory prototype

**Status:** built 2026-11-12 · prototype, not approved final movement feel. Source: `Assets/_Project/Scenes/99_MovementSandbox.unity`; editor-scene generator: `Assets/Editor/MovementSandboxBuilder.cs`; controller: `Assets/_Project/Scripts/Player/SandboxMovementController.cs`.

Chloe authorized starting implementation with movement and a sandbox instead of first locking the five puzzle mechanics. The first comparison prototypes **wall climbing** and **sustained flight** in two nearby, generic-blockout routes. Her explicit feel direction for this comparison is **precise/readable control**. This is a scoped movement prototype only—not approval of the remaining gameplay scope or the superseded deadline schedule.

## Open the prototype

Open `Assets/_Project/Scenes/99_MovementSandbox.unity` in Unity 6000.6.3f1 and press Play. It is enabled as build scene index 1; the existing sample scene remains index 0. No external asset pack is required.

## Controls

- `WASD` / arrow keys: move; mouse: look.
- `Space`: jump when on the ground.
- Hold `E` near the amber wall; `W/S` move vertically and `A/D` traverse sideways.
- Press `F` to toggle flight; `WASD` steer, `Space` rise, `Left Ctrl` or `C` descend. Press `F` again to return to ground movement.
- `Esc`: release/re-lock the mouse.

The amber wall/landing route isolates climbing. The cyan stepped platforms form the flight route. Height markers and contrasting block colours make the comparison legible without importing art.

## Implementation notes

- The prototype uses one `CharacterController` mover and the project's active Input System. Flight and climbing are exclusive movement modes, not separate colliders or competing mover components.
- Current starting values live as serialized fields on `SandboxMovementController` and are provisional feel defaults; retune after play feedback. They are not final design decisions.
- The movement code is a disposable gym implementation: it does not yet replace the planned production `PlayerMotor`, cover all six brief-required traversal verbs, or establish the final player prefab.

## Verification and limits

- Unity Editor compiled the added runtime and editor scripts; no C# compiler errors were present in `Logs/Editor.log` after generation.
- The editor built and saved the scene through `Action Adventure/Build Movement Sandbox`; its console confirmed `Movement sandbox built at Assets/_Project/Scenes/99_MovementSandbox.unity with climb and flight comparison routes.`
- The scene opened in Play mode with one player, `CharacterController`, movement component, camera, climb route and flight route; runtime console had no C# exception. A Game-view capture is in `docs/tasks/2026-11-12_movement-sandbox-spawn.png`.
- Flight-toggle keyboard injection reached the actual controller `Update` and returned `FlightEnabled=True`. An attempted repeated-frame synthetic-motion probe was not reliable and is **not** counted as proof that either movement route feels good. Chloe still needs to physically try climb and flight; feel, camera readability and route fun are unvalidated.

## Next

Chloe tries both routes in Play mode and says which one is more interesting, what feels unclear or awkward, and whether one should feed puzzle routes. Iterate movement from that feedback. Keep full playable scope/schedule, security design, and puzzle-mechanic definitions out of this bounded prototype until separately re-scoped.
