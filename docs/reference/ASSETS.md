# Assets

Where the art comes from, and what has actually been checked. The per-source comparison that produced
this conclusion is in `archive/superseded/asset-candidates.md`.

## The decision

Quaternius is the premade base, with a procedural identity layer on top — VFX, shaders, some procedural
geometry and animated visuals. In her words: "having Quaternius as a solid base. add to that the
procedural identity with VFX shaders / some procedural geometry / animated visuals. understand that it
adds to scope but procedural visuals are a particular interest that i like to explore."

The base carries ordinary environment pieces; the procedural layer carries the tower's identity, which is
why the kit's character is authored rather than imported. The layer knowingly adds scope and is bounded
against the deadline like everything else.

## Families considered

| Family | Why it was in the running |
|---|---|
| **Quaternius** (Modular Sci-Fi Megakit, Sci-Fi Essentials, Ultimate Space Kit) | CC0, broad environment coverage plus props and animated robot enemies, low-poly and Unity-shaped. Chosen as the base. |
| **Kenney** (Space Kit, Modular Space Kit, Space Station Kit, skyboxes, sci-fi sounds) | CC0, clean low-poly, wide audio coverage. Playful style reads less industrial; no established character-animation coverage. |
| **KayKit** (Space Base Bits) | CC0, 48+ optimized models, base pieces and support objects; Unity compatibility stated. First-person scale and animation coverage unestablished. |
| **OpenGameArt singles** (sci-fi soldier, JC Sounds) | Individual CC0 or CC-BY pieces. The soldier is more detailed than the low-poly environment candidates; CC-BY needs attribution tracking. |
| **ambientCG** | CC0 PBR surfaces, HDRIs and 3D assets — material and lighting support, not a coherent low-poly family. |
| **Built from scratch** | Maximum coherence, highest labour risk. Rejected as the base; the procedural identity layer is the deliberate small part of it that survives. |

Alternative strategies were compared and are recorded with them: a curated mix of separate assets, a
hybrid of premade foundation plus original signature pieces, ProBuilder blockout-first geometry, and a
VFX/spatial-presence approach to the machine bodies. The hybrid is what the decision chose.

## What has never been checked

- **No candidate pack was downloaded, and nothing was imported.** The project contains no imported pack;
  every surface in it is a primitive, a ProBuilder block or an editor-built fixture.
- No asset-level Unity import, material or shader conversion, animation retarget, runtime performance
  measurement, or sound audition has been performed.
- No licence record has been written for a specific version. Exact pack and version remain open
  ([STATE.md](../STATE.md)).
- Whether any pack's pieces cohere with the accepted corridor look is unjudged, because the look was
  settled on primitives.
