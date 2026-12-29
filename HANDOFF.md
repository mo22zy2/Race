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

## Script roles (so far)
| Script | Role |
| --- | --- |
| `PlayerInputReader` | Per-player keyboard input (P1 WASD, P2 arrows) as throttle and steer in `[-1, 1]`. |
| `CarController` | Rigidbody arcade physics for one car; exposes speed, boost multiplier, jump impulse, respawn reset, and collision event. |
| `SplitScreenFollowCamera` | Half-screen camera viewport and smooth follow/look-ahead for one player; ensures only one active AudioListener. |

## Public API / events for Dev B
- `PlayerInputReader.playerNumber` (1 or 2, serialized), `Throttle`, `Steer`.
- `CarController.SpeedKmh` (float, for HUD speedometer), `IsGrounded`, `SpeedMultiplier` (set by power-ups), `ControlsEnabled`, `ApplyJumpImpulse(Vector3)`, `ResetToTransform(Transform)`, `event Action<Collision> CollisionOccurred`.
- `SplitScreenFollowCamera.playerIndex` (1 or 2), `target` (car Transform), `SnapToTarget()` (call after respawn so camera jumps with the car).

## How to test (current setup)
- Open `Assets/Scenes/SampleScene.unity` and press Play: two views side by side, left follows P1 (`WASD`), right follows P2 (arrow keys). Both cars can be driven independently without affecting each other.

## Known bugs
- None. Note: MCP `manage_camera screenshot` with `include_image=true` timed out once and dropped the WebSocket; the bridge reconnected automatically. Avoid large embedded screenshots through the MCP bridge.

## Next
- Finish Task 2 verification, then Task 3 (split-screen follow cameras), Task 4 (checkpoints, respawn, RaceManager), Task 5 (power-ups), Task 6 (hand-built test track and car prefabs with step-by-step Editor instructions).

## Contributions (for the 1-page PDF report)
- Dev A: project setup, Kenney asset acquisition, Unity MCP integration, `PlayerInputReader`, `CarController`, `SplitScreenFollowCamera`, upcoming Dev A scripts and test track instructions.
- Dev B: not started yet.
