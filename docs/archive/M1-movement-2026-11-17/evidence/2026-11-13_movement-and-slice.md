# 2026-11-13 — movement fixes + first gameplay slice

Session `local-151191a7ee6a16325423b78a36786e6f00ce0fb5bec6d0fba8a2f428bbf3c6b3`.
Drove by Chloe's playtest verdict and her instruction to keep developing the planned mechanics.

## What changed

| File | Change |
|---|---|
| `Assets/_Project/Scripts/Player/SandboxMovementController.cs` | Climb mantles onto the ledge; free-fly toggle removed, replaced by `F` directional dash with air charges and cooldown; `StartDash(Vector3)` exposed as intent |
| `Assets/_Project/Scripts/Player/PlayerCombat.cs` | New: data spike raycast, HP, respawn |
| `Assets/_Project/Scripts/Enemies/SentryDrone.cs` | New: patrol/chase/contact-damage/die/disarm |
| `Assets/_Project/Scripts/Systems/HackConsole.cs` | New: hold-`Q` hack that opens a door and disarms sentries |
| `Assets/_Project/Scripts/Systems/SecurityDoor.cs` | New: lifting barrier |
| `Assets/Editor/MovementSandboxBuilder.cs` | Builds the slice (vault, door, console, two sentries) and wires every reference |
| `Assets/_Project/Scenes/99_MovementSandbox.unity` | Regenerated: 15 → 30 root children |

## Probe commands

The editor was open with the project (GUI editor holds `Temp/UnityLockfile`), so everything ran against
the live editor over MCP for Unity v10 on **port 8089** (dayboard owns 8080):

```
PY=/home/chloe/.cache/uv/archive-v0/QTXP89Mi4iBL5njm/bin/python
SCRIPTS=/var/lib/hermes/.hermes/skills/unity-maestro/scripts
export MCP_UNITY_BASE=http://127.0.0.1:8089          # the port the operator's launch line names
$PY $SCRIPTS/unity_mcp_http.py health
$PY $SCRIPTS/unity_mcp_http.py refresh_unity '{"mode":"force","scope":"all","compile":"request","wait_for_ready":true}'
$PY $SCRIPTS/unity_mcp_http.py read_console '{"types":["error"],"count":10,"format":"plain"}'
$PY $SCRIPTS/unity_mcp_http.py execute_menu_item '{"menu_path":"Action Adventure/Build Movement Sandbox"}'
$PY $SCRIPTS/unity_mcp_http.py manage_editor '{"action":"play"}'
$PY $SCRIPTS/unity_mcp_http.py --code-file /tmp/probe.cs
```

Probes were CodeDom C# 6: no `using` directives and no closures that reference a later local — fully
qualify (`UnityEngine.InputSystem.LowLevel.KeyboardState`), and use plain reflection field reads
rather than `Func<>` helpers.

## Results

| Check | Command shape | Result |
|---|---|---|
| Compile | `read_console types=["error"]` | 0 `error CS` (only the pre-existing `GPUResidentDrawer` platform warning) |
| Play mode entry | `manage_editor play` | enters, 0 exceptions |
| Scene wiring | reflection over every `[SerializeField]` ref | `missing=[]` across movement, combat, console, door, both sentries |
| Mantle reach | `TryGetLedgeTarget` at y = 0.5 / 2.0 / 3.3 / 4.0 / 4.6 | none / none / none / **ledge y=5.32** / **ledge y=5.32** |
| Mantle outcome | `BeginMantle` then 2 s | from `(-7, 4.00, 7.30)` → `(-7.000, 5.320, 8.070)`, `grounded=True` |
| Dash direction | `StartDash((0, 0.7071, 0.7071))` with a 45°-up view | `_dashDirection=(0.000, 0.707, 0.707)` |
| Dash is bounded | slowed clock (`Time.timeScale=0.2`) to sample the arc | start `y=0.05` → apex `y=3.064` at `z=2.997` → settles `y=0.080`, `grounded=True`; no hover |
| Dash key path | injected `F` edge (`QueueStateEvent`) | `DashesStarted` 0 → 1 |
| Contact damage | player parked beside `Sentry 2` for 3 s | 100 → 52 HP, `DamageEvents=4`, drone `patrol → chase` |
| Defeat a drone | 3 × `FireDataSpike()` while aimed | 30 → 16 → 2 → 0 HP, object destroyed, `Kills=1` |
| Hack chain | `AdvanceHack(0.8)` then `(0.9)` on a 1.6 s hold | progress 0.50 at 0.8 s; then `IsHacked=True`, `door.IsOpen=True`, `blocker.enabled=False`, door `1.50 → 4.70`, drone `State=disarmed` (dropped 0.85), label `LINK ESTABLISHED / vault open` |

## Defects this pass found and fixed

1. `HackConsole` used a method group as a property (`error CS0428`) — first compile caught it.
2. `FindFirstObjectByType` is obsolete in 6000.6.3f1 → `FindAnyObjectByType`.
3. Sentry contact was a 3D distance test against a body hovering at 1.5 m, so it only fired when the
   player stood directly underneath → changed to horizontal.
4. A drone closing to zero distance shoved the `CharacterController` ~16 m across the map during the
   contact probe → it now stops at contact range.

## What the numbers do not prove

Nothing here was played by a human. Dash distance vs platform spacing, mantle feel ("climbing" vs
"teleport"), drone speed, hack duration and contact damage rate are unvalidated. The editor also ran at
~0.1 s frames during probing, which is why the dash arc needed `Time.timeScale=0.2` to sample.

## Noise, not ours

`ProjectSettings/URPProjectSettings.asset` gained one field (`m_ProjectSettingFolderPath:
URPDefaultResources`) written by the running editor during this session. Left uncommitted.
`notes.md` and the two pre-existing `ProjectSettings` edits are Chloe's and untouched.
