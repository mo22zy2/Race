# Handoff — Multiplayer 3D Racing Game (Unity 2022.3.62f2 LTS, URP)

## Status
- Team: Dev A (setup, car control, cameras, checkpoints, laps, power-ups, test track), then Dev B (tracks, menus, HUD, audio, VFX, testing, report).
- Section: CS (General) Sec 5 → Track 1: SkyRoads World 5-3, Track 2: SkyRoads World 6-1 (per `AGENTS.md` and the course specification).

## Done
### Task 1 — Project setup
- Unity 2022.3.62f2 LTS with URP 14.0.12, TextMeshPro, Particle System.
- `.gitignore` (Unity template), `.gitattributes` (Git LFS with 3D/audio/image/PDF), Git LFS installed and initialized, `.meta` files visible.
- Folders: `Assets/Scripts`, `Assets/Prefabs`, `Assets/Models`, `Assets/Materials`, `Assets/Audio`, `Assets/VFX`, `Assets/UI`, `Assets/Scenes`.
- Imported CC0 Kenney.nl assets (FBX + textures + license):
  - `Assets/Models/Kenney_CarKit/` — https://kenney.nl/assets/car-kit (45 assets; `race.fbx`, `race-future.fbx`, `hatchback-sports.fbx`, karts, etc.)
  - `Assets/Models/Kenney_RacingKit/` — https://kenney.nl/assets/racing-kit (110 assets; race cars, modular road/bridge/ramp pieces, barriers, flags)
- Unity MCP installed: `com.coplaydev.unity-mcp` in `Packages/manifest.json`, local server `http://127.0.0.1:8080/mcp`, configured in `~/.config/opencode/opencode.json` as `unityMCP`, auto-start enabled. No world-builder/level-generator scripts were added.

### Task 2 — Car control and input (completed)
- `Assets/Scripts/PlayerInputReader.cs` — reads P1 `W/A/S/D` and P2 arrow keys with `Input.GetKey`; no InputManager axis clashes.
- `Assets/Scripts/CarController.cs` — Rigidbody arcade driving (accelerate, brake/reverse, speed-dependent steering, lateral grip, downforce, grounded raycast), speed in km/h for HUD, jump impulse and respawn reset helpers, collision event for SFX.
- Verified in `SampleScene` with a hand-placed car and ground cube.

### Task 3 — Split-screen follow cameras (completed)
- `Assets/Scripts/SplitScreenFollowCamera.cs` — assigns left/right `Camera.rect` by player index, smoothly follows the assigned car's position and heading, and disables a second `AudioListener`.
- Verified in `SampleScene` via Unity MCP: `Car_P2` (P2 input), `Main Camera` (P1, left half), `Camera_P2` (P2, right half); P2's `AudioListener` reported `enabled = false` at runtime; no compile/console errors.

### Task 4 — Checkpoints, respawn, RaceManager (completed, awaiting gameplay test)
- `Assets/Scripts/Checkpoint.cs` — trigger gate placed by hand; `orderIndex = 0` is the start/finish line, `1..N-1` are intermediate checkpoints; forwards its order and respawn point to `CarProgress`.
- `Assets/Scripts/CarProgress.cs` — ordered checkpoint validation, lap counting, race time, progress score, distance to next checkpoint, last respawn point, and `LapCompleted` / `RaceFinished` events.
- `Assets/Scripts/CarRespawn.cs` — when the car drops below `fallThresholdY`, resets it to `LastRespawnPoint` (or `startPoint`), snaps its follow camera, and raises `Respawned` for SFX.
- `Assets/Scripts/RaceManager.cs` — finds hand-placed checkpoints and cars, computes live positions and display lap, tracks `RaceTime`, disables car controls on finish, and exposes `WinnerDecided`.
- All 7 scripts validate with 0 warnings/0 errors via Unity MCP `validate_script`.

### Task 5 — Power-ups (completed, awaiting gameplay test)
- `Assets/Scripts/PowerUpType.cs` — enum `Nitro`, `Shield`, `SlowTrap`.
- `Assets/Scripts/PowerUpState.cs` — per-car effect timers and `CarController.SpeedMultiplier` (nitro ×1.55 for 3 s; slow ×0.55 for 3 s; shield 6 s blocks slow traps and clears an active slow); raises `EffectApplied`.
- `Assets/Scripts/PowerUpPickup.cs` — trigger tile with `PowerUpType`, hides its collider/visual and reappears after `respawnTime`; raises `PickedUp`.
- `Assets/Scripts/JumpPad.cs` — trigger pad launching a car with `launchImpulse` + forward boost; raises `Launched`.
- All 11 scripts in `Assets/Scripts/` compile cleanly with Roslyn against Unity 2022.3.62f2 assemblies (0 errors).

## Script roles (so far)
| Script | Role |
| --- | --- |
| `PlayerInputReader` | Per-player keyboard input (P1 WASD, P2 arrows) as throttle and steer in `[-1, 1]`. |
| `CarController` | Rigidbody arcade physics for one car; exposes speed, boost multiplier, jump impulse, respawn reset, and collision event. |
| `SplitScreenFollowCamera` | Half-screen camera viewport and smooth follow/look-ahead for one player; ensures only one active AudioListener. |
| `Checkpoint` | Trigger gate that registers ordered checkpoint passage and supplies a safe respawn transform. |
| `CarProgress` | One car's checkpoint order, lap count, race time, progress score and finish events. |
| `CarRespawn` | Fall detection and respawn at the last passed checkpoint. |
| `RaceManager` | Race laps, live positions, timer, winner/lose state and events for the HUD. |
| `PowerUpType` | Enum of the three collectible/hazard types. |
| `PowerUpState` | Per-car power-up timers, speed multiplier and shield blocking. |
| `PowerUpPickup` | Trigger-based collectible/hazard with timed respawn. |
| `JumpPad` | Trigger-based launch pad using `CarController.ApplyJumpImpulse`. |

## Public API / events for Dev B
- `PlayerInputReader.playerNumber` (1 or 2, serialized), `Throttle`, `Steer`.
- `CarController.SpeedKmh` (float, for HUD speedometer), `IsGrounded`, `SpeedMultiplier` (set by power-ups), `ControlsEnabled`, `ApplyJumpImpulse(Vector3)`, `ResetToTransform(Transform)`, `event Action<Collision> CollisionOccurred`.
- `SplitScreenFollowCamera.playerIndex` (1 or 2), `target` (car Transform), `SnapToTarget()` (call after respawn so camera jumps with the car).
- `Checkpoint.orderIndex`, `respawnPoint`.
- `CarProgress.PlayerIndex`, `LapsCompleted`, `Finished`, `FinishPlace`, `RaceTime`, `LastRespawnPoint`, `ProgressScore`, `DistanceToNextCheckpoint`, `event Action<CarProgress> LapCompleted`, `event Action<CarProgress> RaceFinished`.
- `CarRespawn.Respawned` (event), `startPoint`, `fallThresholdY`.
- `RaceManager.RaceTime`, `RaceOver`, `Winner`, `TotalLaps`, `GetPosition(CarProgress)` (1 or 2), `GetDisplayLap(CarProgress)`, `event Action<CarProgress> LapCompleted`, `event Action<CarProgress> WinnerDecided`.
- `PowerUpState.NitroTimeLeft`, `ShieldTimeLeft`, `SlowTimeLeft`, `HasShield`, `Apply(PowerUpType)`, `ClearAll()`, `event Action<PowerUpType> EffectApplied`.
- `PowerUpPickup.Type`, `event Action<PowerUpState, PowerUpType> PickedUp`; `JumpPad.event Action<CarController> Launched`.

## How to test (current setup)
- `SampleScene` now has a temporary two-car test setup wired via Unity MCP (save it with Ctrl+S in Unity if you want to keep it):
  - Both cars have `CarProgress` + `CarRespawn` (`car` = P1, `Car_P2` = P2).
  - `RaceManager` with `Total Laps = 2`.
  - `StartFinish` gate (`orderIndex = 0`, trigger box at z = 2) and `Checkpoint_1` (`orderIndex = 1`, trigger box at z = 12).
- Press Play: drive each car through `Checkpoint_1` first, then back through `StartFinish` to complete a lap; after 2 laps, controls lock and the first finisher is the winner. Drive off the ground cube to verify respawn at `Checkpoint_1` (or the start gate before any checkpoint).
- To test power-ups: add `PowerUpState` to both cars; place trigger cubes with `PowerUpPickup` set to `Nitro`, `Shield` and `SlowTrap`, plus a pad with `JumpPad`. Drive over each: nitro raises top speed, slow lowers it, shield blocks slow traps, and the jump pad launches the car into the air.

## Known bugs
- None in game scripts. Unity MCP WebSocket can drop while the Editor is unfocused/locked; reconnect is automatic, but avoid large embedded screenshots through MCP.

## Next
- Finish Task 2 verification, then Task 3 (split-screen follow cameras), Task 4 (checkpoints, respawn, RaceManager), Task 5 (power-ups), Task 6 (hand-built test track and car prefabs with step-by-step Editor instructions).

## Contributions (for the 1-page PDF report)
- Dev A: project setup, Kenney asset acquisition, Unity MCP integration, `PlayerInputReader`, `CarController`, `SplitScreenFollowCamera`, `Checkpoint`, `CarProgress`, `CarRespawn`, `RaceManager`, `PowerUpType`, `PowerUpState`, `PowerUpPickup`, `JumpPad`, upcoming test track instructions.
- Dev B: not started yet.
