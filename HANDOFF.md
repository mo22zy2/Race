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

### Task 2 — Car control and input (in progress, awaiting Unity test confirmation)
- `Assets/Scripts/PlayerInputReader.cs` — reads P1 `W/A/S/D` and P2 arrow keys with `Input.GetKey`; no InputManager axis clashes.
- `Assets/Scripts/CarController.cs` — Rigidbody arcade driving (accelerate, brake/reverse, speed-dependent steering, lateral grip, downforce, grounded raycast), speed in km/h for HUD, jump impulse and respawn reset helpers, collision event for SFX.

## Script roles (so far)
| Script | Role |
| --- | --- |
| `PlayerInputReader` | Per-player keyboard input (P1 WASD, P2 arrows) as throttle and steer in `[-1, 1]`. |
| `CarController` | Rigidbody arcade physics for one car; exposes speed, boost multiplier, jump impulse, respawn reset, and collision event. |

## Public API / events for Dev B
- `PlayerInputReader.playerNumber` (1 or 2, serialized), `Throttle`, `Steer`.
- `CarController.SpeedKmh` (float, for HUD speedometer), `IsGrounded`, `SpeedMultiplier` (set by power-ups), `ControlsEnabled`, `ApplyJumpImpulse(Vector3)`, `ResetToTransform(Transform)`, `event Action<Collision> CollisionOccurred`.

## How to test (current task)
1. In Unity, open `Assets/Scenes/SampleScene.unity` (or a temporary test scene).
2. Create a flat ground cube scaled `(30, 1, 30)` at `(0, -0.5, 0)` with a Box Collider.
3. Create a car GameObject with a Rigidbody (mass 120, use gravity, freeze rotation X and Z) and Box Collider; attach `PlayerInputReader` (`Player Number = 1`) and `CarController`.
4. Press Play: `W/S` accelerates/brakes/reverses, `A/D` steers, car stays upright and does not slide sideways.

## Known bugs
- None reported yet. Unity MCP bridge connection to be verified after Editor relaunch.

## Next
- Finish Task 2 verification, then Task 3 (split-screen follow cameras), Task 4 (checkpoints, respawn, RaceManager), Task 5 (power-ups), Task 6 (hand-built test track and car prefabs with step-by-step Editor instructions).

## Contributions (for the 1-page PDF report)
- Dev A: project setup, Kenney asset acquisition, Unity MCP integration, `PlayerInputReader`, `CarController`, upcoming Dev A scripts and test track instructions.
- Dev B: not started yet.
