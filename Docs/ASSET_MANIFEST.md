# Asset Manifest — SkyRoads Racing

Every non-code asset shipped in the build, its source, license, and where it is used.
No asset source or license below is guessed: Kenney kits are CC0 as published on
kenney.nl; the SkyRoads material is reference only (layout inspiration, no original
game art/data shipped); all audio was synthesized for this project.

| Asset | Source (exact URL) | License | Used in project |
| --- | --- | --- | --- |
| Kenney Car Kit | https://kenney.nl/assets/car-kit | CC0 1.0 (dedicated to public domain by Kenney) | `Assets/Models/Kenney_CarKit/` — reference/imported vehicle-related models |
| Kenney Racing Kit | https://kenney.nl/assets/racing-kit | CC0 1.0 (dedicated to public domain by Kenney) | `Assets/Models/Kenney_RacingKit/` — `raceCarRed.fbx` / `raceCarGreen.fbx` player cars (`Assets/Prefabs/Car_P1.prefab`, `Car_P2.prefab`), modular road/corner/ramp/barrier/flag pieces assembled by hand in `TestTrack`, `Track1_World5_3`, `Track2_World6_1` |
| Kenney Nature Kit | https://kenney.nl/assets/nature-kit (downloaded via OpenGameArt mirror: https://opengameart.org/content/nature-kit, file `Nature Kit (2.1).zip`, 10,537,521 bytes) | CC0 1.0 (dedicated to public domain by Kenney) | `Assets/Models/Kenney_NatureKit/` (329 FBX + `License.txt`) — forest environment placed explicitly in the Editor under a `Forest` root in every track scene: 85 valley trees (pines/oaks), 45 bushes, 26 rocks, 10 grass-topped floating islands with ~25 trees, plus grass ground plane; custom forest materials in `Assets/Materials/Nature/` |
| Kenney Space Kit | https://kenney.nl/assets/space-kit (downloaded via OpenGameArt mirror: https://opengameart.org/content/space-kit-remade, file `spacekit_2.0.zip`) | CC0 1.0 (dedicated to public domain by Kenney) | `Assets/Models/Kenney_SpaceKit/` (FBX format, 153 models + `License.txt`) — large/small rock meshes retained as distant boulders/mesas under the `Environment` root; the earlier crystals/satellite dishes/hangar were removed when the theme changed to forest |
| SkyRoads (reference) | https://www.skyroads.org/ | Reference only — original game by Binary Emotions; no original assets shipped | Layout reference: World 5-3 and World 6-1 adapted into closed loops (see `PROGRESS.md`) |
| SkyRoads-Codex (reference data) | https://github.com/ammaarreshi/SkyRoads-Codex | Reverse-engineered port / reference repository — used for level-structure data only, no original game art shipped | Decoded `ROADS.LZS` road layout data informing Track 1 / Track 2 design |
| Engine loop + SFX (`engine_loop.wav`, `pickup.wav`, `collision.wav`, `respawn.wav`, `jump.wav`, `nitro.wav`, `countdown.wav`, `victory.wav`) | Synthesized in-project (Python `wave`/`math`, original code) | Original work for this project, royalty-free | `Assets/Audio/` — engine/pickup/collision/respawn wired earlier; jump/nitro/countdown/victory added in the follow-up pass and assigned on both car prefabs (`EffectAudio`) |
| `Mat_SkyRoads_Sky.mat` | Created in Unity Editor (Procedural Skybox) | Original project asset | Twilight space skybox on menu/track cameras |
| `Mat_SpeedPad.mat` | Created in Unity Editor (URP Lit, yellow emissive) | Original project asset | `SpeedPad_StartStraight` tile visual in all three track scenes |
| `Mat_Nitro.mat`, `Mat_Shield.mat`, `Mat_SlowTrap.mat`, `Mat_JumpPad.mat`, `Mat_Flame.mat`, `Mat_Smoke.mat` | Created in Unity Editor | Original project assets | Pickup/pad trigger tiles and particle systems on the car prefabs |
| TextMeshPro fonts/resources | Unity package `com.unity.textmeshpro` 3.0.7 (`Packages/manifest.json`) | Unity Companion License (bundled with Unity) | All menu/HUD text |
| Universal Render Pipeline | Unity package `com.unity.render-pipelines.universal` 14.0.12 | Unity Companion License | Rendering for all scenes |
| Unity MCP (`com.coplaydev.unity-mcp`) | https://github.com/CoplayDev/unity-mcp | Development tooling only (Editor bridge used to inspect/configure scenes during development) | Not a runtime gameplay dependency; no world-builder/level-generator scripts are shipped |
