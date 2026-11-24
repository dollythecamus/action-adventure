# Tower Kit — first authoring workbench

> **Currency 2026-11-23:** this is the earlier four-prefab workbench. The reusable section builder, cables and alert now live in `docs/features/tower-authoring.md`; the four starter prefabs here remain fixtures, not the production kit.

Open `Assets/_Project/Scenes/00_TowerKitWorkbench.unity`, then **Action Adventure → Tower Kit → Open Palette**. Drag `Terrace Bands/Band` from the Hierarchy into **Active band**. Select **Deck**, **Link**, **Wall**, or **Portal**, choose a yaw, and click **Place in Scene view**. The wire preview snaps to a 0.5 m grid at the band's height. Keep the band and its parent at unit scale so the preview matches the piece. Click to place, Esc to stop, and use Unity Undo to remove the last placement. Move or duplicate pieces with the ordinary Unity tools. To inspect one band alone, select it and use Unity's Scene Visibility isolation.

**Add and select terrace band** creates a sibling group at the elevation you enter; it does not create a route to it. The workbench itself contains one example pocket with five linked instances of the four starter prefabs under `Assets/_Project/TowerKit/`. These plain dimensions are test fixtures, not decisions about the playable level. Pieces have simple box colliders; the portal has separate jamb and lintel colliders. The **Create Workbench** menu generates the starter assets and a scene if the scene doesn't already exist. It does not replace the showcase or touch Build Settings.

## Evidence

Unity 6000.6.3f1: the menu created the workbench. A live editor probe reopened the saved scene additively, found one band with **5 pieces, all 5 linked to prefab sources**, then exercised the palette's placement and Undo methods: **5 → 6 → 5**. Snapping a sample cursor position returned **(1.00, 4.00, −1.00)** on the 4 m band plane. The probe did not drive the Scene view mouse, inspect the rendered preview, or exercise visibility isolation. First use by Chloe is the usability gate.

## Not part of this workbench

No tower shell, height target, upper-band layout, playable route test, mantle points, enemies, or actual gameplay functions. The later level pass decides what the first playable pocket does. It will need explicit cross-band routes, and the wider upper bands need more pockets and connections to avoid thinning out.
