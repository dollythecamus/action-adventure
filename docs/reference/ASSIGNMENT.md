# Assignment brief

Source: received in chat from Chloe, 2026-11-06, pasted from the course brief.
No LMS screenshot was supplied, so the pasted text below **is** the source of record. Kept in the
language and spelling it arrived in.

**Not stated in the brief** (do not assume): deadline, assessment format, team size, build target,
engine version, minimum playtime. The ones that still matter are open questions in [STATE.md](../STATE.md).

## Original (pt-BR, verbatim)

```
Mecânicas que devem ter no jogo - Action/Adventure

Jogo linear com história e cutscenes;

Dialogo de personagens;

Tutorial jogável;

Camera do Player em First person; (Melee, Range Magia);

Inimigos Range/Melee (FSM) - Procura, Ataca, Persegue, Corre, foge;

3 Boss Fights diferentes (em arenas espalhadas pelo mapa do jogo)

Player deve resolver puzzles, para abrir passagens, ganhar itens;

Implementar Interfaces (Diegéticas e Spatial apenas);

Personagens, Ul, cenário - tudo animado;

Core Loop Coerente;

O jogo pode ser low polly (mas não no nível minecraft/Roblox, pode ser voxel)

Iluminação coerente com o cenário, FOG, Ambient Occlusion, Occlusion Culling. Post Processing, Skybox.

Dever ser utilizado cinemachine, shaders. particulas

Mecanicas de correr pela parede, pulo duplo, prediction Jump, impacto, dash, grabhook em inimigos, itens, locais especificos para subir ou descer.

Start e Save game Diegetico

O jogo deve ter um end game épico sejam criativos.

+5 mecânicas que o aluno quiser a escolha do aluno

Tema livre, respeitando o gênero do jogo.
```

## Translation (en)

```
Mechanics the game must have — Action/Adventure

Linear game with story and cutscenes;

Character dialogue;

Playable tutorial;

Player camera in first person; (Melee, Ranged, Magic);

Ranged/Melee enemies (FSM) — Searches, Attacks, Chases, Runs, flees;

3 different boss fights (in arenas spread across the game's map)

Player must solve puzzles, to open passages, gain items;

Implement Interfaces (Diegetic and Spatial only);

Characters, UI, scenery — all animated;

Coherent core loop;

The game may be low poly (but not at Minecraft/Roblox level, voxel is allowed)

Lighting coherent with the scenery, FOG, Ambient Occlusion, Occlusion Culling. Post Processing, Skybox.

Cinemachine, shaders, particles must be used

Wall-running, double jump, prediction jump, impact, dash, grabbook on enemies, items, specific places to climb or descend.

Diegetic start and save game

The game must have an epic end game — be creative.

+5 mechanics of the student's choice

Free theme, respecting the game's genre.
```

## Requirement checklist

18 bullets in the brief → 18 rows. `#` matches the order in the original. What satisfies each row is
[PLAN.md](../PLAN.md)'s map; how a row is graded, only the brief says.

| # | Requirement | Graded system |
|---|---|---|
| 1 | Linear game with story and cutscenes | Scene chain driven by one flow controller + Timeline sequences |
| 2 | Character dialogue | Data-driven dialogue runner (nodes as SO/JSON), typewriter, speaker swap |
| 3 | Playable tutorial | Gated step director that teaches each traversal verb then releases the player |
| 4 | First-person camera (melee, ranged, magic) | FP camera rig + three weapon strategies behind one interface |
| 5 | Ranged/Melee enemies, FSM: search, attack, chase, run, flee | One brain + `StateMachine` + swappable attack strategy ("one brain, two bodies") |
| 6 | 3 different boss fights in arenas spread over the map | Boss brain with phase table; 3 prefabs + 3 arena scenes |
| 7 | Puzzles to open passages and gain items | Puzzle actuator/socket pattern: pressure, key item, hook target, sequence |
| 8 | Interfaces diegetic and spatial **only** | World-space canvases bound to objects; **no screen-space HUD** — health shown on the body/weapon |
| 9 | Characters, UI, scenery all animated | Animator controllers on rigged characters; tweened UI; animated environment props |
| 10 | Coherent core loop | Loop documented + tuning in ScriptableObjects (TTK, cooldowns, boss phases) |
| 11 | Low poly, not Minecraft/Roblox, voxel allowed | Blockout + low-poly kit, flat/PBR-lite materials, no photoreal attempts |
| 12 | Coherent lighting, fog, AO, occlusion culling, post, skybox | URP volume profile (fog/AO/bloom/tonemap), baked lighting, occlusion bake |
| 13 | Cinemachine, shaders, particles | CM virtual cameras per context; 2–3 Shader Graph shaders; particle/VFX systems |
| 14 | Wall run, double jump, prediction jump, impact, dash, grabbook on enemies/items/traversal points | Motion verbs as motor states; one grapple with three target types |
| 15 | Diegetic start and save | In-world terminal starts the run; in-world shrine saves; one save file with version |
| 16 | Epic end game, creative | Final sequence: scripted finale arena + timed escape/final boss phase |
| 17 | +5 mechanics of the student's choice | Five mechanics pinned before they are built |
| 18 | Free theme, genre-respecting | Action/Adventure theme decision |

Notes that change how this is built:

- **Row 8 is a constraint, not a feature.** "Diegetic and spatial only" forbids the usual health bar /
  ammo counter fixed to the screen. Every readout must live in the world or on the character. This is
  the single most distinctive row in the brief and the easiest one to lose points on by accident, so
  the HUD rule is written into the architecture rules, not left to discipline.
- **Row 14 + row 17 interact.** Six traversal verbs are mandatory and the student adds five more
  mechanics on top; if the five chosen are also traversal, the motor becomes one large system. The
  recommended five are chosen to spread across other systems.
- **Row 9 is the schedule risk**, not row 12: "everything animated" needs rigged characters, and rigging
  is the one thing that cannot be blockout-cheap.
