# Progress Tracker — Multiplayer 3D Racing Game

Section: CS (General) Sec 5 · Track 1: SkyRoads World 5-3 · Track 2: SkyRoads World 6-1
Engine: Unity 2022.3.62f2 LTS (URP 14.0.12) · Skills: Dev A then Dev B (sequential)

## Requirement checklist
| # | Requirement | Status | Where / Notes |
| --- | --- | --- | --- |
| 1 | 2-player local split-screen, one keyboard (P1 WASD, P2 arrows) | DONE | `PlayerInputReader`, `SplitScreenFollowCamera`, `Car_P1.prefab`, `Car_P2.prefab` |
| 2 | Track 1 scene (SkyRoads 5-3) with start, finish, laps, win/lose | BLOCKED | Needs SkyRoads 5-3 screenshots from user (never guess layout) |
| 3 | Track 2 scene (SkyRoads 6-1) with start, finish, laps, win/lose | BLOCKED | Needs SkyRoads 6-1 screenshots from user |
| 4 | Simple hand-built test track (Dev A) | DONE | `Assets/Scenes/TestTrack.unity`, in Build Settings |
| 5 | Real imported 3D car models (no primitives) | DONE | Kenney `raceCarRed.fbx`, `raceCarGreen.fbx` in `Assets/Prefabs/` |
| 6 | Real imported 3D environment assets, hand-assembled | DONE | Kenney Racing Kit road/corner/ramp/barrier/flag pieces in `TestTrack.unity` |
| 7 | Power-ups: nitro, jump pad, shield, slow trap | DONE | `PowerUpType`, `PowerUpState`, `PowerUpPickup`, `JumpPad`; 4 tiles in TestTrack |
| 8 | Checkpoints + respawn at last checkpoint after falling | DONE | `Checkpoint`, `CarProgress`, `CarRespawn`, `RaceManager` |
| 9 | Engine, pickup and collision SFX | TODO | Dev B task 4 |
| 10 | Particle VFX: nitro flames + tire smoke | TODO | Dev B task 4 |
| 11 | Main Menu | TODO | Dev B task 3 |
| 12 | Track Selection | TODO | Dev B task 3 |
| 13 | How to Play / Controls screen (correct English) | TODO | Dev B task 3 |
| 14 | Pause screen | TODO | Dev B task 3 |
| 15 | Winner Screen (win/lose state) | TODO | Dev B task 3 |
| 16 | Per-player HUD: speed, lap, position, timer | TODO | Dev B task 3 |
| 17 | All text in correct English | IN PROGRESS | Code comments and HANDOFF.md verified; UI text pending |
| 18 | No world-builder / AI scene generator scripts | VERIFIED | All scenes/prefabs hand-assembled via Unity Editor + MCP; only runtime gameplay scripts in `Assets/Scripts/` |
| 19 | 1-page PDF report: asset links, script roles, contributions | TODO | Dev B task 5 |

## Dev A tasks
1. Project setup, folders, `.gitignore`, Git LFS, visible `.meta`, Unity MCP — DONE (commit `2645b08`)
2. `PlayerInputReader` + `CarController` — DONE (`2645b08`)
3. `SplitScreenFollowCamera` — DONE (`73e5d71`)
4. `Checkpoint`, `CarProgress`, `CarRespawn`, `RaceManager` — DONE (`ec9e236`)
5. `PowerUpType`, `PowerUpState`, `PowerUpPickup`, `JumpPad` — DONE (`d2ec61b`)
6. Car prefabs + hand-built `TestTrack.unity` — DONE (`8a551a7` + next commit)

## Dev B tasks
1. Verify Dev A's work in Unity, report bugs before adding features — DONE (found and fixed finish-line lap bug in `CarProgress.PassCheckpoint`; verified 3-lap finish, winner control lock, and power-up timers via Unity runtime test)
2. Build Track 1 and Track 2 from screenshots — BLOCKED (waiting for SkyRoads 5-3 / 6-1 screenshots)
3. Menus and HUD — TODO
4. SFX and VFX — TODO
5. Testing, build, 1-page PDF report — TODO

## Assets imported (CC0)
- `https://kenney.nl/assets/car-kit` → `Assets/Models/Kenney_CarKit/`
- `https://kenney.nl/assets/racing-kit` → `Assets/Models/Kenney_RacingKit/`

## Known issues
- Unity MCP WebSocket can drop during Play mode; it reconnects automatically. Use Editor UI / Play mode for gameplay testing.
- Unity Play-mode MCP calls are reliable after a fresh Editor launch; `execute_code` compiles in-memory and can reset Play-mode state between calls, so runtime tests should initialize state within one call.
- Manual keyboard driving test of `TestTrack` still recommended for final sign-off.
