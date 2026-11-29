# Level Kit — quick start

Open **Window > Level Kit** in any ordinary scene. Each catalog card shows a prefab preview, name, dimensions and tags. Use **All tags** to narrow the grid (try **Vent**, **Thin** or **Surface Prop**), and combine it with Search and the group, access, width and height filters. Search also matches tags. Switch from **Kit order** to **Name A–Z** to browse alphabetically. [Complete Index](Complete%20Index.md) lists every family and variant. **Ping prefab** shows the selected asset in the Project window; ordinary prefab drag/drop works with Level Kit closed.

## Build with the ghost

1. Pick an **Enclosed Corridor**, click **Place in Scene View**, and move the cursor over the scene. The cyan ghost starts in free placement. **Work plane Y** sets the elevation. With the placement brush active in the Scene View, press **Q** to lower or **E** to raise it by one grid length, even with grid snapping off. Mesh props still follow the surface under the cursor. **Yaw** accepts any angle; **R / Shift+R** turn the ghost in either direction.
2. Turn on **Grid (G)** for repeated lengths and **Angle (T)** for repeated turns. Both are independent and stay at the top of the window while you browse. The initial grid is **0.50 m** in world X/Z and the initial angle step is **15°**; edit either increment there. Use **G** and **T** with the brush active to switch snapping on and off without leaving the Scene View. Changing the angle does not move the cursor, and the grid does not change the angle. **Placement pivot** can put any marked opening under the cursor without moving the prefab's authored origin.
3. **Click** once to place and stop. **Shift+click** places the selected prefab and keeps the same orientation and settings on the brush for the next copy. **Esc** stops. Try placing a different width or height at an angle with both snaps off; there is no join check.
4. To revise, select a structural piece or one of its children. Change **Clear width** or **Height preset** on a foundation variant, or choose another catalog entry and click **Use Catalog Choice**. The orange preview shows replacement geometry at the same root pose. **Apply Swap / Resize** leaves neighbors where they are. Matching overrides are retained where Unity can carry them over; a partial preview cannot predict hierarchy changes. Compare with Unity **Undo / Redo**, then save and reopen as usual.

## Build a room from parts

Open [Modular Kit Review](Scenes/Modular%20Kit%20Review.unity) to see a pocket built from independent floors, walls and a ceiling. In the catalog, search **Floor**, **Wall Panel**, or **Ceiling**. With yaw 0°, the slabs extend along local **+Z** from the middle of the edge under the cursor. The floor top and ceiling underside sit at **Work plane Y** (0 m by default). Set it to the intended ceiling elevation before placing the ceiling. A wall's base sits on the plane and its interior face runs through the cursor; the thickness extends toward local **+Z**, even after rotating. Floor/ceiling pairs of the same footprint can swap thickness without moving the finished face.

Search **Step**, **Stairs**, or **Ramp** for elevation changes. These are pure geometry: no entry or exit landing, so place **In** or **Out** flush against a floor edge. Ramps come in 30°, 45°, 60° and 75° variants; 60° and 75° are steeper than the motor's 48° slope limit, so they read as slides or barriers rather than walks. Ramps have closed 1 m side walls; stairs and steps are open-sided. The review scene's lanes are to the right of the starting pocket, including a 1 m vent lane; move **Player Start** to a lane entrance to compare it directly.

## Paint an existing wall climbable

1. In the Level Kit window click **Paint Climb**. In the Scene View, click the vertical wall from the side you want the player to climb. Click a walkable landing above and behind the face, in line with the marked region. Aim well inside the landing so the standing capsule clears the lip. The tool looks for solid footing on the approach and exit. Hide any roof that blocks the view using the Hierarchy eye.
2. Press **Esc** to leave the tool. Select **Painted Climb** to see the grab side, reach band, approach, and exit. Move the **Approach** or **Mantle Exit** handles to tune the route. Edit the **Box Collider** on the marker to resize the region; the wall's collider is separate. The Level Kit window warns if a marker lacks support, headroom, or is outside grab range.
3. Use **Erase Climb** and click the region from its marked side, or select its marker and click **Erase Selected Region**. Unity Undo restores it. The edit belongs to that scene instance, not the prefab asset. Play the review scene from its default start: walk toward the central wall, tap **Space** once near the center, then keep holding **W** until you reach the landing.

## Dress actual geometry

Search **Cable Saddle**, **Ceiling Cable Hanger**, or **Surface Marker**, choose **Place in Scene View**, and aim at a visible floor, wall or ceiling. The prop uses the point under the cursor, including on hand-built mesh with no collider. Floor placement stays upright; walls and ceilings mount to the face. Set **Twist** or use **R / Shift+R**; use **Normal offset** to lift or recess the contact point. **Angle** also works for twist. The position grid is off for mesh props so it cannot move them off the hit face. No mesh hit means no ghost and no placement. You can edit the placed prefab normally in the Hierarchy.

If a roof blocks the surface you want, hide that roof in the Scene View with the Hierarchy eye. This does not deactivate it or change collision in Play mode.

## Dress and preview a tower wing

Open [Tower Look](Scenes/Tower%20Look.unity) by itself for Play, or open it additively to inspect it without closing your scene. The route starts in a low-lit corridor, turns into a through-room with service recesses, then climbs to a second corner. The player rig is the same one as in Foundation. For a review close to the climb, move **Player Start** to the flat approach facing the climb face.

1. Filter the catalog by **Tower Look**. Place a **Caged Work Lamp** and **Steady Wall-Base Rail** on actual shell faces. Rotate the rail with **Twist** and change local **Scale X** for the span; end it at the turn or opening. The **Three-Streak Rail** adds the pursuit layer. Put fixture instances under one GameObject with **Level Kit Look Preview**. Structure and cables need not be children of the preview root.
2. Place a **Bracketed Cable Tray**, **Cable Saddle** or **Ceiling Cable Hanger** on structure. Place an **Editable Cable Span** and move its Start and End handles, or assign visible supports' attachment transforms in the Inspector so the span follows them. Use the midpoint handle or **Bow** for slack, and vary strand count, spacing and drop direction. Keep the bottom of the silhouette above the walk or beside it. These props do not provide collision or traversal.
3. Select **Tower Look Preview** and use **Calm → Search → Pursuit → Calm** in the Inspector, in Edit or Play mode. Search lights the wall base without changing the warm lamps. Pursuit turns the lamps and their visible lenses red, adds the three streaks and pulses alternating fixtures. Enable **Reduced Flash** for steady pursuit lighting. **Stop Edit Preview** returns to the authored lights; the preview is not an encounter and does not serialize alert into the scene.
4. Dress the second corner with another support and run. Move one support and check the cable follows instead of floating. Save, reopen and review at player height. Compare the calm floor, concealment, and climb lip with the same route in pursuit before increasing light or cable density.

## Play the taller climb

1. Open [Tall Climb Review](Scenes/Tall%20Climb%20Review.unity) and press **Play**. Walk toward the contrasting center stripe with **W**. Tap **Space once** on the approach, release it, and keep holding **W** through the pull-up. Release **W** on the landing. **Esc** frees the cursor.
2. Place your own **Tall Climb Connector** and a **Player Start · Existing Motor** on the lower floor just before the stripe, facing it. Player Start places the existing player prefab or moves the scene's single motor. Try the straight placement and a rotated copy. The connector has a **2.45 m** rise in every shell variant. Continue your next piece from the elevated **Out** opening; the outlet is open by design, so connect it or cap it if the upper floor should end there.
3. Select the climb and use **Scene Guides** to see the grab side, feet-height band, approach and exit, plus the standing envelope. Also toggle the optional opening outlines, floor seams, colliders, and stand/crouch/prone guides. The outlines describe geometry; Play is the clearance and feel check. The **Short Stepped Mantle** remains available for a 1.5 m rise.

[Foundation](Scenes/Foundation.unity) is the original editable pocket with the saved hand-tuned climb. To try an enclosure change without changing that reference, save a copy and swap **01 Enclosed Corridor** for **Open Terrace / Bridge**. Compare both from the player camera, then Undo or keep the one that suits the route.

## Build and play two routes

Open [Route Options](Scenes/Route%20Options.unity), or save a copy to revise. The split and merge are ordinary **T Junction** instances; both paths end in the same room behind an open frame.

- **Visible approach:** Walk straight across the guarded bridge. At the first contrasting lip, jump with **Space** and keep moving forward. A missed jump lands in the recessed floor; jump toward either lip to get back out.
- **Covered bypass:** Turn right at the service-mouth strip. Tap **Ctrl** before the first low entrance. At the smaller duct, stop, hold **Ctrl** to go prone, then crawl around the two elbows and under the solid panels. Stay prone until you reach the taller junction at the end; tap **Ctrl** and turn toward the same destination frame. The bars in the destination recess are sight-only.

For a revision, remove one branch in your copy and reconnect it using two different pieces from the index. The branch opening and vent outlets are selectable placement pivots. Use **Openings**, **Colliders** and **Route guides** to check where the shell is solid, where the apertures end and where a turn's tangent points. Stand at the bridge and check the bypass is hidden; then crawl it and check that the cover doesn't block the exit. You can add or move **Player Start** near either route for shorter iterations.
