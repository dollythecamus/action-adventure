# Tower look harness — T1

The first look test for the tower's terrace pieces: one pocket, built three times over three surface treatments,
each captured in a calm and a hunted state.

**Run it:** **Action Adventure → Tower Look → Build + Render (T1)** in the open editor. It refuses to run if the
active scene is dirty or if play mode is on, builds `Assets/_Project/Scenes/00_TowerLookTest.unity` from
`Assets/Editor/TowerLookProbe.cs`, writes 12 PNGs to `Assets/Screenshots/look/`, and a summary to
`Logs/tower-look-probe.json`. The harness is the source of truth: the scene is regenerable and the captures are its
output, not hand-made assets.

**What one pocket contains.** Deck 14 × 11 m on a 4 m band, 6 m walls, ceiling, parapet with posts, a recessed portal
with a frame. Structural relief per treatment (pilasters and beams / a proud panel grid with trim rails and bolts /
grooves, a chamfered beam and a skirt). Human scale: crates, drums, two cable spools on their side, a workbench with a
tool board and a practical lamp, and a ladder against the back wall. Infrastructure: three poles with crossarms and
insulators, a four-cable spine between adjacent poles, two drops per pole to the nearest wall anchors, six slack
loops, four ceiling runs, nine hanging attachments, four conduits and three junction boxes.

**The two identity rules it tests** (`DESIGN.md` §11):

1. *Infrastructure nobody explains* — the cabling is dense and only partly traceable, the hanging boxes serve something
   off-screen, and none of it is in the walking line.
2. *The structure is the interface* — an emissive strip along the base of every wall, three streaks along the wall's
   length, and four red point lights. Calm is strip 0.25 / streak 0.1 / lights 0.15; hunted is strip 4.75 / streak
   6.1 / lights 2.2–3.1 with a wider range. Only emissive intensity and light intensity change between the states.

**Three treatments.** A *structural mass* (dark, desaturated, metallic 0.1), B *maintained machine* (mid grey-blue,
metallic 0.65, cyan work light, hazard bands), C *bone casing* (pale, metallic 0.18, rust vents, warm lamp).
Materials are saved assets under `Assets/_Project/Materials/LookTest/` — an earlier run created them in memory and the
saved scene would have reopened with every surface magenta.

**Evidence (2026-11-22 23:53).** 524 objects, 30 material assets, 12 captures at 1600 × 900 with 4× MSAA, 0
`error CS`. Post: URP volume with Neutral tonemapping, bloom (threshold 1.15, intensity 0.7), vignette, contrast +12,
saturation −6, exposure +0.55. Fog exponential-squared at 0.012.

**What it is not.** The geometry is primitives, so the captures test direction, lighting and the alert language —
not finish. Cable terminations are still approximate (some ends float or clip), the practical lamp has no readable
fixture, and nothing here is a candidate for the kit until T2 authors real pieces.
