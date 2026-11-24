# M3 — the tower's look

- **Closed:** 2026-11-23 00:30 (-03), accepted the same morning
- **Scope:** what a terrace pocket should look like, answered by building one — first as three treatments, then as one corridor wing after her verdict.
- **Outcome:** accepted as reference, not as a level. Her words: "ok this is fine for corridors and rooms." Then: stop polishing, build systems.

## Tasks in scope

| Date | Request | Result |
|---|---|---|
| 2026-11-22 23:20 | "I see the kit. It sucks… let's start with the first slice of the tower" | `PLAN.md` §13 (phases T1–T6, the diagnosis of "grey", the piece vocabulary, the gate table); the pursuer's animation-clip requirement recorded in DESIGN |
| 2026-11-22 23:40 | Her aesthetic direction, two messages | Two rules replace my three invented styles: *infrastructure nobody explains* (D51) and *the structure is the interface* (D52). Recorded in DESIGN §10–§11 and §13.3 |
| 2026-11-22 23:53 | Build and render T1 | One pocket × three surface treatments × two states; 12 captures at 1600×900; 524 objects; 30 saved material assets |
| 2026-11-23 00:30 | Her verdict on T1 | One corridor wing instead of three rooms, on the darkest treatment: 2.4 m corridor, T-junction, chamber, hiding crevice, lowered ceiling, no poles, cable tray, plating; alert as a three-step transition (D53–D55) |
| 2026-11-23 morning | Her acceptance | "Fine for corridors and rooms", all lights and emissives red at alert, cables improved but need more shapes — then the real instruction: build reusable systems, not polish |

## Decisions

D49 (the kit is extracted from the slice, not designed before it), D50 (discrete actions become `.anim` clips; the gait stays procedural), D51, D52, D53, D54, D55, D56 (accept the corridor reference and build authoring systems).

D51 and D52 are the project's art direction and outlive every scene built here; D53–D55 are the concrete choices inside one wing.

## Evidence

- `evidence/look-study.md` — the study record as written at the time (frozen; its captures are the reference, its prose is history).
- `evidence/tower-look-probe.json` — harness output.
- Captures: `Assets/Screenshots/look/` (first pass, 12 stills) and `Assets/Screenshots/tower-authoring/` (second pass, stills plus the 6 s transition clip).
- Commits: `bd834d1` (T1 pocket, three surfaces), `11d4432` (corridor wing, no poles, alert as a transition).

## Not verified at close

- Finish: the geometry is primitives, so the captures test direction and lighting, not final art.
- Cable density was not yet compared numerically with the study; M4 later measured it as 10.7× sparser.
- The alert was judged by eye, not by a flash or accessibility check.

## Archived out

The three-treatment first pass and its material set; the pole-based infrastructure; the room-based layout. All remain in `Assets/` as captures and in git as history.
