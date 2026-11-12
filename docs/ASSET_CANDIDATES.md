# Asset candidates and alternatives — decision research

**Status:** D15 chooses Quaternius as the premade base plus procedural visuals. D16 explores arthropod-inspired, segmented, procedural machine bodies; D17 chooses resource gathering/transport as the first observed behavior; D18 defers the material/props until playable scope is re-baselined (D19 has since set the high-level loop emphasis). AI goals/niche remain unresolved. Exact Quaternius pack/version is open. No candidate pack was downloaded or imported. Other libraries are fallback options if exact coverage or fit is insufficient.

## Decision frame

The chosen direction is sci-fi coexistence, with body/wire horror as an occasional motif. The first playable objective is one human interface site; the non-hostile AI species must remain visually distinct from human-built security systems. The assignment also requires visible character animation, spatial VFX and sound, so an environment-only kit is not sufficient by itself.

The Kenney images show objects beyond room modules.[1][2][14]

The Quaternius images include an environment set and a separate props/enemies set.[6][10]

## Publisher previews

**Kenney — Space Kit**

![Kenney Space Kit preview](https://kenney.nl/media/pages/assets/space-kit/36a64be063-1677698965/preview.png)

**Kenney — Modular Space Kit**

![Kenney Modular Space Kit preview](https://kenney.nl/media/pages/assets/modular-space-kit/7b9c52d41e-1771146080/preview.png)

**Quaternius — Modular Sci-Fi Megakit, free Standard preview**

![Quaternius Modular Sci-Fi Megakit preview](https://quaternius.com/assets/images/fullres/modularscifimegakit/standard.jpg)

**Quaternius — Sci-Fi Essentials Kit**

![Quaternius Sci-Fi Essentials Kit preview](https://quaternius.com/assets/images/fullres/scifiessentialskit.jpg)

**KayKit — Space Base Bits**

![KayKit Space Base Bits preview](https://img.itch.zone/aW1hZ2UvMjIwOTA3MS8xMzA2MzI4My5wbmc=/original/IKM9EU.png)

**OpenGameArt — individual sci-fi soldier**

![OpenGameArt sci-fi soldier preview](https://opengameart.org/sites/default/files/Screen2_0.jpg)

## More candidates

| Candidate | Verified offering | Fit and watch-outs |
|---|---|---|
| **Quaternius: Modular Sci-Fi Megakit + Sci-Fi Essentials** | Both packs are listed as CC0 by the publishers.[6][10] The environment kit lists 277 models total; OpenGameArt's Standard download has 190.[6][19] The complementary Essentials kit has 65 total, with a 37-model Standard download.[10][11] It includes animated robot enemies, textured guns, animated screens and crates.[10][11] | Likely premade foundation to evaluate first: environment kit for human facilities, selective props/security assets, plus procedurally animated, arthropod-inspired AI machine bodies as a small custom identity layer. The full 65-model Essentials source project is separate from the 37-model Standard download; verify the exact version/contents and Unity URP fit. Keep human-built security visually distinct from the AI species. No pack version/import is approved yet. |
| **Kenney: Space Kit** | 150 3D files; CC0.[14] | Broader than the two Kenney station-focused sets: the preview includes small spacecraft, stations/structures, terrain/rocks and props. The clear, playful low-poly style may feel less industrial; the page does not establish character-animation coverage. |
| **KayKit: Space Base Bits** | 48+ low-poly optimized models, textured with a gradient atlas; FBX, OBJ and glTF; CC0; the creator lists Unity compatibility.[9] | Includes base pieces and visible support objects/vehicles, rather than only room walls. Preview is bright, chunky and isometric-looking; first-person scale/readability and animated-character coverage are not established. |
| **Kenney: Skyboxes Space + Development Essentials** | Five CC0 space skyboxes and 15 CC0 texture files.[4][5] | Supporting assets rather than an environment/character kit; potentially useful for backgrounds and prototypes. Verify texture resolution and URP material setup before importing. |
| **Quaternius: Ultimate Space Kit** | 92 models; animated and textured; FBX, OBJ, Blend and glTF; CC0.[7] | More of a broad space-game kit (characters, enemies, vegetation, planets and spacecraft). The preview is colorful/playful; inspect which characters could serve as humans/security without visually merging them with the autonomous AI. |
| **OpenGameArt: Sci-fi soldier (single asset)** | One CC0 3D listing describes three skins and three head types.[16] | The preview reads as a detailed armored humanoid with a weapon-like arm, not a distributed presence. It might suit a human security role, but it looks more realistic than the low-poly environment candidates; rigging/animation and Unity import remain unverified. |
| **Kenney: Sci-fi Sounds** | 70 separate normalized OGG sound files; CC0.[3][17] | A clean-license audio source alongside a 3D set. Listen before adoption; whether the effects support the game's quiet coexistence tone is a taste decision. |
| **JC Sounds: Sci-Fi Pack Vol. 1** | OpenGameArt listing specifies CC-BY 4.0 and covers 10 sound categories, including engines, energy weapons, doors and loopable ambience.[18] | An alternative if sound samples fit better than Kenney's; attribution is required, so asset tracking/credits must include it. No need to choose the licence approach yet. |
| **ambientCG** | A broad library of PBR surfaces, HDRIs and 3D assets; downloadable assets are CC0.[8][13][15] | Useful for selected materials or lighting support, not a cohesive low-poly game-art family; photoreal surfaces may clash unless deliberately stylized. |
| **OpenGameArt: Sci-Fi Sound Effects Library (hold)** | The page describes 33 effects in MP3 and WAV and asks for attribution, but the licence field was not visible in the retrieved text.[12] | Keep as a research lead only; do not use until its exact licence is checked directly. This is why “free download” and “known usable licence” must stay separate. |

## Approaches beyond choosing one premade pack

| Approach | How it could work here | Cost / risk |
|---|---|---|
| **Curated mix of separate assets** | Combine selected environment, prop, audio and texture pieces from different CC0 sources instead of taking one large pack wholesale. | More variety and more control over the human/AI distinction; more time matching style, scale, import settings and asset-level licences. |
| **Hybrid: premade foundation + a small original signature layer** | Use a modular kit for ordinary walls/rooms, then make only the distinctive interface hardware, a few security silhouettes, and the AI species' spatial animated presence ourselves. | Good balance of coverage and identity; still needs focused Blender/Unity/VFX work. Keep the bespoke list tiny until the deadline re-baseline. |
| **ProBuilder / blockout-first geometry** | Build spaces from the ProBuilder tools already in the project, then replace only high-visibility pieces if needed. | Fast and controllable for layout/mechanics; can look like greybox if shipped without a deliberate material, lighting and shape pass. Not a substitute for the character-animation requirement. |
| **Procedural or shader/VFX-first AI presence** | Treat the AI as moving, spatial patterns/signals with sound and legible character-like actions rather than importing humanoid models. | Strongly preserves non-humanoid identity; needs custom behavior/animation and careful staging, so it is not automatically cheaper than a character pack. |
| **Everything made from scratch** | Model, texture, rig/animate, sound and integrate the whole visual set ourselves. | Maximum coherence and control, but the highest labor risk against the 2026-12-04 deadline and the assignment's many required systems. Only assess it against a much smaller agreed scope. |

These strategies are now context, not equal candidates: D15 chooses Quaternius as the premade base plus a procedural identity layer. The dominant target and technique remain open. Keep other library sources as fallbacks only if Quaternius package contents/fit leave a gap; do not import any pack until the playable scope is re-baselined.

## What has not been checked

No candidate files were downloaded during this comparison. No asset-level Unity import, material/shader conversion, animation retarget, runtime performance, sample audition or final licence-record check has been performed. Before import, validate the exact downloaded version and asset licences, then test only a small representative sample in the project.

## Sources

[1] https://kenney.nl/assets/modular-space-kit — Kenney Modular Space Kit
[2] https://kenney.nl/assets/space-station-kit — Kenney Space Station Kit
[3] https://kenney.nl/assets/sci-fi-sounds — Kenney Sci-fi Sounds
[4] https://kenney.nl/assets/skyboxes-space — Kenney Skyboxes Space
[5] https://kenney.nl/assets/development-essentials — Kenney Development Essentials
[6] https://quaternius.com/packs/modularscifimegakit.html — Quaternius Modular Sci-Fi Megakit
[7] https://quaternius.com/packs/ultimatespacekit.html — Quaternius Ultimate Space Kit
[8] https://polyhaven.com/license — Poly Haven Asset License
[9] https://kaylousberg.itch.io/space-base-bits — KayKit Space Base Bits
[10] https://quaternius.com/packs/scifiessentialskit.html — Quaternius Sci-Fi Essentials Kit
[11] https://opengameart.org/content/sci-fi-essentials-kit — OpenGameArt Sci-Fi Essentials Kit
[12] https://opengameart.org/content/sci-fi-sound-effects-library — OpenGameArt Sci-Fi Sound Effects Library
[13] https://docs.ambientcg.com/license — ambientCG License
[14] https://kenney.nl/assets/space-kit — Kenney Space Kit
[15] https://ambientcg.com — ambientCG asset library
[16] https://opengameart.org/content/sci-fi-soldier — OpenGameArt Sci-fi Soldier
[17] https://opengameart.org/content/sci-fi-sounds — OpenGameArt Kenney Sci-Fi Sounds
[18] https://opengameart.org/content/jc-sounds-sci-fi-pack-vol-1 — OpenGameArt JC Sounds Sci-Fi Pack Vol. 1
[19] https://opengameart.org/content/modular-sci-fi-megakit — OpenGameArt Modular Sci-Fi Megakit
