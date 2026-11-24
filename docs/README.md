# action-adventure

A first-person action/adventure for UNICAP *Level Design e Programação 3D*: a human with an embodied
brain interface climbs, dashes and slides up the inside of a machine-run tower, hacking its systems
instead of fighting them.

**Engine.** Unity (`ProjectSettings/ProjectVersion.txt`), URP, Input System, Cinemachine, Timeline,
ProBuilder, AI Navigation. Windows and Linux builds.

**Open and run.** Open the folder in Unity Hub with the editor version in `ProjectSettings/ProjectVersion.txt`.
The editor menus are under **Action Adventure**: `Build Movement Sandbox` regenerates the movement scene
(hand edits there do not survive), `Run Movement Probe (Play Mode)` runs the movement gate, and
`Tower Authoring → Open Palette` is the level authoring surface. The gates are in
[verification/GATES.md](verification/GATES.md).

**Docs.**

| File | What it is |
|---|---|
| [DESIGN.md](DESIGN.md) | the game as designed; `TBD` marks every open slot |
| [STATE.md](STATE.md) | what exists and is verified now, the next action, open questions, debt |
| [PLAN.md](PLAN.md) | remaining milestones and the requirement → system map |
| [DECISIONS.md](DECISIONS.md) | live decisions: choice, reason, what each replaced |
| [RULES.md](RULES.md) | how these documents are written; the workflow section is a pending decision |
| [systems/](systems/) | the motor, the pursuer, tower authoring, the prototype slice |
| [verification/GATES.md](verification/GATES.md) | the three runnable gates |
| [reference/](reference/) | the assignment brief and the asset sourcing record |
| [archive/](archive/) | frozen milestone reviews, logs and evidence; dead links inside are deliberate |

**Milestone.** M5 — closing the tower authoring draft. `STATE.md` owns what that means today.
