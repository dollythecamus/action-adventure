# Level Kit Phase 4

- Request: an editable M5 pocket with two routes and live security; Chloe owns the acceptance verdict.
- [Security Pocket](../../../Assets/LevelKit/Scenes/Security%20Pocket.unity) joins the exposed approach and prone vent at Service Landing.
- Terminals use typed scene targets for door open, vent open/close and sensor disable. The player camera needs `LevelKitTerminalInput`; its hold/range and the sensor timing/cone use the [Security Pocket Profile](../../../Assets/LevelKit/Data/Security%20Pocket%20Profile.asset).
- The pocket pursuer reads the sensor with local sight off. Disabling the sensor stops new detections, not the pursuer's existing chase timeout.
- Phase 3 fixtures follow Calm → Search → Pursuit → Calm in Play. Door, gate and sensor status lenses show device state separately.
- Unity 6000.6.3f1 compiled; Play Mode ran both routes with scripted input through the existing motor, checked passage collision, covered line of sight, sensor disable and live lighting.
- Retargeted and moved a fixture in a scene copy, then saved, closed and reopened it; both edits and an unrelated terminal reference persisted.
- Motor and TowerAuthoring are unchanged. No standalone build or human playtest was run.
