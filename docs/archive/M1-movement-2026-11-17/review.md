# M1 — movement accepted

- **Closed:** 2026-11-17 19:15 (-03)
- **Scope:** from the bounded climb/flight prototype to the movement layer Chloe accepted; the motor that every later system stands on.
- **Outcome:** accepted, not final. Her words: "i'm satisfied with the movement like this for now."

## Tasks in scope

| Date | Request | Result |
|---|---|---|
| 2026-11-12 | A bounded climb/flight sandbox to compare the two verbs | `99_MovementSandbox.unity` built from an editor generator; one `CharacterController`; probe-verified headless; **not played** |
| 2026-11-13 20:28 | First playtest | Verdict "awkward and bad": climbing cannot top out, free-fly is the wrong shape. Both fixed the same day — climb mantles onto the ledge, flight becomes a bounded dash |
| 2026-11-13 20:28 | "Keep testing but also developing more of the features" | First slice code added inside the sandbox: hack console → security door → two sentries → data spike, with HP and respawn |
| 2026-11-13 21:19 | Second playtest | Climb/mantle inconsistent, climb too slow against the mantle, dash disorienting, test wall ambiguous. She asked for a real motor architecture, the full verb set, per-state camera constraints and in-view feedback |
| 2026-11-13 21:45 | "Halt, don't build now. Just write plans." | Plans only: the authored-mantle contract, the data model, per-verb spec, implementation sequence |
| 2026-11-13 22:39 → 23:59 | Build the pass offloaded | Eight-state motor, authored mantle points, editor tooling, two data assets; probe pass found and fixed four real defects |
| 2026-11-13 20:3x | A design document that reads as true | `DESIGN.md` created: skeleton filled from existing decisions, edited in place, `TBD` for open slots |
| 2026-11-16 | Status pass | Nothing had moved: no player build anywhere, no enemy content for the animation deliverable, no level-design document |
| 2026-11-17 13:12 | P8 played — her change list | `PLAN.md` §11 and D27 from her words: key map, no sprint key, horizontal dash, +30 % speeds, blended stances, mantle in her column, a slide state |
| 2026-11-17 14:35 → 19:05 | Offload the phases | T1–T8 built and probed round by round: key map, momentum sprint, horizontal dash, slide with its two exits, corner state readout, coyote time, landing latch, jump buffer |
| 2026-11-17 19:15 | Verdict plus docs | Accepted; `DESIGN.md` §3.7 movement schema written; `§15` corrected to the values the assets carry; both profile scripts rewritten as clean data sheets |
| 2026-11-17 21:15 | Docs are unreadable — split history from state | `PROJECT_LEDGER.md` reduced to current state; one log per session; line-preservation check on the split |

## Decisions

D21 (bounded prototype authorized), D22 (mechanics-first direction), D23 (cross-class requirements), D25 (hybrid verb scope and architecture), D26 (mantles authored at the level, climbability gated on that data), D27 (her key map and feel rules), D28 (three grace windows with four anti-double-jump rules), D30 (data assets describe numbers, never provenance).

## Evidence

- `evidence/movement-probe.json` — the later 15-check gate (kept here because it is the same system's gate; first run 2026-11-18).
- `evidence/2026-11-13_motor-rewrite.md`, `evidence/2026-11-17_feel-pass.md`, `evidence/2026-11-17_transition-grace.md` — commands and raw numbers per round.
- `evidence/2026-11-13_movement-and-slice.md` — the first slice's probe numbers.
- Commits: `c7fad4f` (remote, D23), `dd33b7e` (DESIGN), `601f221` / `cc597b1` / `a174a48` (mantle + dash + slice), `83ff772` (motor rewrite), `6320b97` (T7/T8), `248b962` (her tuning, committed as hers), `8617afb` (D38 pace).

## Not verified at close

- The physical key path for the new map: states were driven through the intent seam and synthesised snapshots at an editor running ~10 fps.
- Feel on the final build was accepted on her word, not measured; the last playtest was against the T7/T8 build.
- The `motor-rewrite` → `main` merge was never taken and remains open.

## Archived out

The climb/flight sandbox controller and its document (`movement-sandbox.md`, `superseded/`), the runtime ledge probe and its rules, and the six tuning phases as executed (`PLAN.md` §10–§12).
