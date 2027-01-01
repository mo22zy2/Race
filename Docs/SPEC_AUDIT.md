# Project 2 Spec Audit — CS (General) Section 5

Assigned references (official table): **Track 1 = SkyRoads World 5-3**, **Track 2 = World 6-1**.
Every mandatory/task requirement mapped to where it lives in this project.

## Mandatory requirements

| # | Requirement | Status | Evidence |
| --- | --- | --- | --- |
| 1 | ≥2 players simultaneously, local split-screen, shared keyboard | DONE | Horizontal split-screen (P1 top / P2 bottom; legacy vertical optional). P1: WASD + Space + Left Shift. P2: Arrows + Right Ctrl + Right Shift. `PlayerInputReader`, `SplitScreenFollowCamera`, `Car_P1.prefab`, `Car_P2.prefab` |
| 2 | ≥2 complete tracks, own Scene each, start/finish/win-lose, based on assigned SkyRoads levels | DONE | `Assets/Scenes/Track1_World5_3.unity` (5-3), `Assets/Scenes/Track2_World6_1.unity` (6-1), adapted from decoded `ROADS.LZS` layouts (see `PROGRESS.md`). Start/finish gates (checkpoint order 0), laps, winner/loser state via `RaceManager`/`RaceUIController` |
| 3 | Real imported 3D cars (no primitives); scenes manually assembled from real assets | DONE | Kenney `raceCarRed.fbx`/`raceCarGreen.fbx` (Racing Kit, CC0) inside both car prefabs; tracks hand-assembled in the Editor from Kenney modular road/corner/ramp/barrier/flag pieces. Environment dressing added from Kenney Space Kit (CC0) models under an `Environment` root in each track scene |
| 4 | Functional power-ups / interactive tiles affecting performance | DONE | Nitro (banked, spent with held Shift), Shield (blocks Slow Trap), Slow Trap, Jump Pad, Speed Pad — `PowerUpState`, `PowerUpPickup`, `JumpPad`, `SpeedPad`; tiles placed in all track scenes |
| 5 | No AI "World Builder"/scene-generator scripts | VERIFIED | `Assets/Scripts/` contains only small runtime gameplay/UI/audio scripts (20). No script spawns levels, roads, or vehicles; all scenes/prefabs were assembled in the Unity Editor. Dev-time Editor snippets used to configure components left no shipped generator code |
| 6 | All UI/instructions in correct English | DONE | Main Menu, Track Selection, How to Play, Pause, Winner screen; per-player HUD (speed, lap, position, timer, power-up). Audited text in scenes |

## Additional graded tasks (6 marks)

| Task | Status | Evidence |
| --- | --- | --- |
| Checkpoint & respawn system, lap counting, fall → last checkpoint | DONE | Ordered checkpoints (`Checkpoint`/`CarProgress`), laps + winner (`RaceManager`), fall respawn with drop/airborne triggers (`CarRespawn`). Play-verified: teleport below track respawns at start checkpoint |
| SFX: engine, pickup, collision (+ jump, nitro, countdown, victory) | DONE | 8 synthesized WAVs in `Assets/Audio/`, `EngineAudio` (speed-pitch loop) + `EffectAudio` event-driven one-shots on both car prefabs |
| VFX: ≥2 particle systems tied to gameplay | DONE | Nitro flames (`NitroFlames` → emits only while `NitroActive`) and tire smoke (`TireSmoke`) `ParticleSystem`s on both car prefabs |
| In-game How to Play / Controls screen (both players + every power-up) | DONE | `MainMenu` Instructions panel: P1/P2 keys, nitro/shield/slow trap/jump pad/speed pad, checkpoints/respawn/laps/countdown/pause |
| 1-page PDF report: asset links, script roles, member contributions | DONE | `Docs/Project2_Report.pdf` (verified 1 page), source `Docs/Project2_Report.html`; full asset/license list in `Docs/ASSET_MANIFEST.md` |

## Creativity extras present

- Space/neon theme: procedural twilight skybox, floating tracks over the void, Space Kit rock/crystal/satellite/hangar environment dressing.
- Banked-nitro driving skill mechanic, start countdown with locked controls and beeps, per-player power-up HUD labels.

## Known limitations (stated honestly)

- Keyboard ghosting is a hardware limit when both players hold many keys (notably Shift/Ctrl + WASD/arrows).
- A full human two-keyboard race per track is recommended before submission (automated Play-mode checks + screenshots were used during development).
- Track 1 remains World 5-3 per the official section table; a stray "5-2" mention in an early brief was superseded by this table.
