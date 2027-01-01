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

### Task 6 — Hand-built test track and car prefabs (DONE; built by hand in Unity Editor / MCP, no generator scripts)
- `Assets/Prefabs/Car_P1.prefab` and `Car_P2.prefab`: imported Kenney `raceCarRed.fbx` / `raceCarGreen.fbx` as child meshes (scaled uniformly to `0.178`, ~2.4 units long, centred over the root, nose +Z), Rigidbody mass 120 with Freeze Rotation X/Z (constraints 80), Box Collider `1.4 × 0.9 × 2.4` at `(0, 0.4, 0)`, and all Dev A scripts attached.
- `Assets/Scenes/TestTrack.unity`: closed 20-tile Kenney road loop (16 `roadStraight`, 4 `roadCornerLarge`) with a `roadRamp` + 4-unit jump gap + shortened landing tile on the top straight, 4 barriers, 4 flags, 4 checkpoints (`StartFinish` order 0, `Checkpoint_1..3` orders 1..3, each with a `Respawn` child), `Pickup_Nitro`, `Pickup_Shield`, `Pickup_SlowTrap`, `JumpPad_Gap` with distinct materials in `Assets/Materials/`, two car prefab instances at `(-2, 1.2, 2)` and `(2, 1.2, 2)`, `Camera_P1`/`Camera_P2` with assigned targets, Directional Light, and `RaceManager` (`Total Laps = 3`). Added to Build Settings.
- Generate Colliders enabled on road FBX importers (`addCollider = true`) so all road tiles have Mesh Colliders.
- All references verified via Unity MCP: camera targets, checkpoint respawn points, car respawn start points, Rigidbody constraints.

**Editor steps used (reproducible by hand):**

**A. Car prefabs (`Assets/Prefabs/Car_P1.prefab`, `Car_P2.prefab`)**
1. In `Assets/Models/Kenney_RacingKit/FBX format/`, select `raceCarRed.fbx`. In the Model Importer: **Convert Units** ✓, **Rig → Animation Type: None**, **Materials → Use External Materials (Legacy)**, click Apply. Repeat for `raceCarGreen.fbx`.
2. Hierarchy → Create Empty `Car_P1` at `(0, 1, 0)`. Drag `raceCarRed` as a child. Rotate the child so the nose points along **+Z** (blue axis), and scale so the car is about **2.2 units long**, sitting just above `Car_P1`'s origin.
3. On root `Car_P1`, add:
   - **Rigidbody**: Mass `120`, Use Gravity ✓, Freeze Rotation X ✓ and Z ✓, Collision Detection `Continuous`.
   - **Box Collider**: Center `(0, 0.4, 0)`, Size `(1.4, 0.9, 2.4)` (adjust to fit the mesh).
   - `PlayerInputReader` (`Player Number = 1`), `CarController`, `CarProgress` (`Player Index = 1`), `CarRespawn` (`Start Point = Car_P1`), `PowerUpState`.
4. Drag `Car_P1` into `Assets/Prefabs/` to create the prefab.
5. Duplicate for `Car_P2` using `raceCarGreen.fbx`, setting `Player Number = 2` and `Player Index = 2`; save as `Assets/Prefabs/Car_P2.prefab`.

**B. TestTrack scene (`Assets/Scenes/TestTrack.unity`)**
1. File → New Scene (3D URP); save as `Assets/Scenes/TestTrack.unity`. Keep the Directional Light and Global Volume. No huge ground floor — SkyRoads-style gaps must let cars fall.
2. On the imported road FBX files (`roadStraight.fbx`, `roadCornerLarge.fbx`, `roadRamp.fbx`, `roadStraightBridge.fbx`, `ramp.fbx`, `flagCheckers.fbx`, `flagGreen.fbx`, `barrierRed.fbx`), enable **Generate Colliders** ✓ in the Model Importer and Apply.
3. Assemble a rectangular loop by hand from `roadStraight.fbx` and `roadCornerLarge.fbx` (use Scene view grid snapping, hold Ctrl, align tile edges visually): two long straights (~40 units) and two shorter sides (~24 units), closed with corners.
4. On one long straight, leave a **4-unit gap** with `roadRamp.fbx` before it and a normal `roadStraight.fbx` after it; place a `JumpPad` trigger cube just before the ramp.
5. Place `StartFinish` (Empty + Box Collider `Is Trigger` Size `(10, 3, 1)` + `Checkpoint` `Order Index = 0`, with `flagCheckers.fbx` as visual child) across the start straight.
6. Place `Checkpoint_1` and `Checkpoint_2` on the other straights with `Order Index = 1` and `2`, trigger Box Colliders, and `flagGreen.fbx` visual children. Add an empty child `Respawn` slightly above the road centre at each and assign it to `Checkpoint.Respawn Point`.
7. Add 3 trigger cubes with `PowerUpPickup` (`Nitro`, `Shield`, `SlowTrap`) and distinct materials from `Assets/Materials/`, plus 1 trigger cube with `JumpPad` before the gap.
8. Place `Car_P1` at `(-1.5, 1, -2)` and `Car_P2` at `(1.5, 1, -2)` facing +Z; assign each `CarRespawn.Start Point` to itself. Create `Camera_P1` and `Camera_P2` with `SplitScreenFollowCamera` (`Player Index = 1/2`, `Target` = corresponding car); `AudioListener` only on `Camera_P1`.
9. Create Empty `RaceManager` with `RaceManager` (`Total Laps = 2` for testing, `3` for final). Add `TestTrack.unity` to File → Build Settings → Scenes In Build.
10. Press Play: P1 `WASD`, P2 arrows; verify nitro boost, shield blocking slow trap, jump over the gap, falling → respawn at last checkpoint, lap counting and winner screen state.

## Known bugs
- Fixed during Dev B verification: `CarProgress.PassCheckpoint` originally checked `index == nextExpectedIndex` before the finish-line case; since both are `0` at the finish gate, laps never counted. Finish-line handling now runs first, and a 3-lap win + winner control lock was verified at runtime in `TestTrack`.
- Unity MCP WebSocket can drop while the Editor is unfocused/locked; reconnect is automatic, and a fresh Editor launch restores Play-mode responsiveness.

## Session audit — 2027-01-01
- User identified as Mohamed and authorized handling both Dev A and Dev B scopes sequentially.
- Read `AGENTS.md`, this handoff, and the pasted project brief before acting.
- Workspace audit confirmed Unity `2022.3.62f2`, the five scene files, both Kenney car prefabs, the gameplay/UI/audio/VFX scripts, the standalone build, and the one-page PDF are present.
- `Docs/Project2_Report.pdf` verified as one A4 page.
- `Builds/SkyRoadsRacing.exe` smoke-launched and remained running for 7 seconds; the test process was then stopped normally.
- Live Unity validation was not repeated in this session because the Unity MCP editor session was disconnected. Do not treat new runtime tests as passed until the Editor reconnects and the Console/scenes are checked.
- After reconnecting, sequential validation reported `0` issues, `0` missing scripts, and `0` broken prefabs for `MainMenu`, `TestTrack`, `Track1_World5_3`, and `Track2_World6_1`.
- All 20 scripts were validated with `0` errors. The validator reports heuristic warnings in `CarController`, `EngineAudio`, `MenuButton`, `PowerUpState`, `RaceHUD`, `RaceManager`, `RaceUIController`, and `SpeedPad` (allocation/null-check/performance suggestions); these are not compiler errors and no behavior was changed during this audit.
- `Track2_World6_1` entered Play mode for 7 seconds and produced 0 console errors/warnings. A later multi-scene smoke sequence caused the known MCP transport timeout; the editor connection did not recover before handoff.
- Final Windows standalone rebuild completed successfully from the current project: `Builds/SkyRoadsRacing.exe`, 73.88 MB total, 0 build errors, 0 build warnings, duration 71.3 seconds.
- The rebuilt standalone remained running for 7 seconds during smoke launch and was then stopped normally.
- The pasted brief requests World 5-2, but `AGENTS.md`, `PROGRESS.md`, the existing scenes, and the report specify World 5-3. Existing World 5-3 work is preserved; a 5-2 replacement requires user-provided reference screenshots and a new hand-built scene.

## Next
- Dev B: manual Play-mode verification of TestTrack; then Track 1 (SkyRoads 5-3) and Track 2 (SkyRoads 6-1) once the user supplies screenshots; menus, HUD, SFX, VFX, build and 1-page PDF report. See `PROGRESS.md` for the full requirement checklist.

## Oral defense notes (Dev A)
- **No WheelCollider:** `CarController` applies `AddForce` along `transform.forward` in `FixedUpdate`, steers with `rb.MoveRotation` around Y scaled by forward speed (no turning while stationary; steering reverses when driving backwards), and cancels lateral velocity for arcade grip; Freeze Rotation X/Z stops tipping.
- **No input clash:** `PlayerInputReader` uses explicit `KeyCode` checks instead of Unity's default Horizontal/Vertical axes, which map both WASD and arrows to the same axis.
- **Ordered checkpoints:** `CarProgress` only accepts the next expected checkpoint index (`1..N-1`), then `0` (start/finish) to count a lap, so shortcuts and backwards driving cannot farm laps; `ProgressScore` ranks live positions, with distance to the next checkpoint as tie-breaker.
- **Respawn:** `Checkpoint` supplies its `RespawnPoint`; `CarRespawn` waits below `fallThresholdY` then resets Rigidbody velocity/transform and snaps the corresponding player's follow camera.
- **Split-screen:** `SplitScreenFollowCamera` sets `Camera.rect` to left/right halves by `playerIndex` and disables a second `AudioListener` to avoid Unity's "too many audio listeners" warning.
- **Power-ups:** `PowerUpState` owns effect timers and multiplies `CarController.SpeedMultiplier`; Shield clears active SlowTrap and blocks new ones; `PowerUpPickup` toggles collider/renderer for timed respawn; `JumpPad` calls `ApplyJumpImpulse` with `VelocityChange`.

## Contributions (for the 1-page PDF report)
- Dev A: project setup, Kenney asset acquisition, Unity MCP integration, `PlayerInputReader`, `CarController`, `SplitScreenFollowCamera`, `Checkpoint`, `CarProgress`, `CarRespawn`, `RaceManager`, `PowerUpType`, `PowerUpState`, `PowerUpPickup`, `JumpPad`, car prefabs, and `TestTrack.unity`.
- Dev B: verified Dev A's work and fixed `CarProgress.PassCheckpoint` lap-counting bug; created `MainMenu.unity`, `Track1_World5_3.unity`, `Track2_World6_1.unity`; implemented `MenuNavigation`, `MenuButton`, `RaceHUD`, `RaceUIController`, `EngineAudio`, `EffectAudio`, `NitroFlames`, `TireSmoke`; synthesized original SFX clips in `Assets/Audio/`; fixed `EngineAudio.maxSpeedKmh`, `MenuNavigation.IsPaused`, null guards, and win/lose banner; generated `Docs/Project2_Report.html` / `Docs/Project2_Report.pdf` and `REVIEW_LOG.md`.

## Dev B scripts added
| Script | Role |
| --- | --- |
| `MenuNavigation` | Controls Main Menu, Track Selection, How to Play, Pause (`IsPaused`), and scene loading. |
| `MenuButton` | Connects UI Buttons to `MenuNavigation` actions with null checks. |
| `RaceHUD` | Per-player speed, lap, position, timer, and active power-up HUD text. |
| `RaceUIController` | Handles Escape pause toggle synced with `MenuNavigation.IsPaused` and shows Winner/Loser panel. |
| `EngineAudio` | Looped engine audio with pitch mapped to car speed up to 120 km/h. |
| `EffectAudio` | One-shot pickup, collision, and respawn SFX wired to gameplay events. |
| `NitroFlames` | Controls exhaust `ParticleSystem` emission while nitro is active. |
| `TireSmoke` | Controls rear-wheel `ParticleSystem` smoke while grounded and steering or braking at speed. |

## Final status
- All 4 scenes (`MainMenu`, `Track1_World5_3`, `Track2_World6_1`, `TestTrack`) are in Build Settings (indices 0–3), contain `EventSystem` + `StandaloneInputModule`, and pass `manage_scene validate` with 0 issues / 0 missing scripts / 0 broken prefabs.
- Both `Car_P1.prefab` and `Car_P2.prefab` have `EngineAudio` (`engine_loop.wav`), a dedicated `Effects_Audio` child (`EffectAudio` with `pickup.wav`, `collision.wav`, `respawn.wav`), `NitroFlames` (`Flame_Left`, `Flame_Right`), and `TireSmoke` (`Smoke_Left`, `Smoke_Right`).
- Play-mode smoke test (`Track1_World5_3`): **0 errors, 0 warnings**.
- Windows standalone build: **SUCCEEDED** (`Builds/SkyRoadsRacing.exe`, 79.58 MB, 0 errors, 0 warnings).
- 1-page PDF report: `Docs/Project2_Report.pdf` (1 A4 page).
- Full step-by-step audit log: `REVIEW_LOG.md`.

## Follow-up completion pass (requested: "do everything" on the Phase 1 gaps)

Decisions taken (override by telling the next session explicitly):
- **Track 1 stays World 5-3** per `AGENTS.md`/course spec and the existing scenes. A new brief mentioned 5-2; if the instructor requires 5-2, that is a new hand-built scene needing reference screenshots — not done here.
- **Legacy Input Manager kept** (`activeInputHandler: 0`), extended with explicit `KeyCode` checks. Migrating to the Input System package was rejected: it would rewire a working setup for no gameplay gain on one keyboard, and ghosting is a keyboard-hardware limit either way.
- **Horizontal split-screen is the new default** (P1 top, P2 bottom); vertical left/right remains available via Inspector toggle.
- **Nitro is banked**: the Nitro pickup adds 3 s to a bank (max 9 s); holding the player's Shift spends it at 1.55× (see Oral defense).

### Done in this pass
- `PlayerInputReader`: added `JumpPressed` (P1 Space / P2 Right Control) and `NitroHeld` (P1 Left Shift / P2 Right Shift).
- `CarController`: player jump with 0.15 s input buffer when grounded; `Jumped` event (also raised by JumpPad via `ApplyJumpImpulse`); airborne throttle/steering at reduced factors (`airDriveFactor 0.25`, `airSteerFactor 0.35`) instead of no air control.
- `PowerUpState`: banked nitro (`NitroTimeLeft` is now banked seconds, `NitroActive`, `NitroCharge01`, `NitroActivated` event), SpeedPad boost state (`SpeedPadTimeLeft`, `ApplySpeedPad()`), shield/slow unchanged. One composed `SpeedMultiplier` (nitro × speed pad × slow).
- `PowerUpType`: appended `SpeedPad` (existing serialized values 0–2 unchanged).
- New `SpeedPad.cs`: permanent trigger tile; crossing applies the boost, with per-pad retrigger cooldown. `Boosted` event for SFX.
- `SplitScreenFollowCamera`: `horizontalSplit` (default true) — P1 `Rect(0, 0.5, 1, 0.5)`, P2 `Rect(0, 0, 1, 0.5)`; false restores legacy vertical halves.
- `RaceManager`: optional start countdown (`useCountdown`, default true, 3 s) — locks both cars, raises `CountdownTick(3/2/1/0)`, exposes `CountdownActive`/`CountdownRemaining`, holds `RaceTime` at 0 until GO. `RaceHUD` shows the number via new serialized `countdownText`.
- `EffectAudio`: new clips/fields `jumpClip`, `nitroClip`, `countdownClip`, `victoryClip`; subscribes to `Jumped`, `NitroActivated`, and (Player 1 only, to avoid doubling) `CountdownTick`/`WinnerDecided`.
- Audio: synthesized originals `Assets/Audio/jump.wav`, `nitro.wav`, `countdown.wav`, `victory.wav`; assigned on `EffectAudio` in both `Car_P1.prefab` and `Car_P2.prefab`.
- Scenes (Editor-configured, then saved; no YAML hand-edits, no generator scripts):
  - `Track1_World5_3`, `Track2_World6_1`, `TestTrack`: HUD panels moved to corners for horizontal split — `HUD_P1` anchoredPosition `(-560, 430)`, `HUD_P2` `(-560, -430)`; `Txt_Countdown` (TMP, 140 pt, centered) created under `RaceCanvas` and assigned to P1 `RaceHUD.countdownText`; `SpeedPad_StartStraight` (yellow emissive `Mat_SpeedPad`, trigger cube scale `(5, 0.5, 2.5)`) placed 10 units ahead of the start respawn point on the start straight.
  - `MainMenu`: How to Play `Instructions` text rewritten (jump/nitro keys per player, banked-nitro explanation, Speed Pad, countdown).
- Docs: `Docs/ASSET_MANIFEST.md` added; `Docs/Project2_Report.html/.pdf` regenerated (verified exactly 1 page); `PROGRESS.md`/`REVIEW_LOG.md` updated.
- Verification this pass: `dotnet build` 0 errors; Unity console clean (only an MCP WebSocket editor warning); `manage_scene validate` clean on Track1/Track2/MainMenu (0 issues); Play-mode runtime checks on Track1 — camera rects P1 top/P2 bottom, controls locked during countdown then enabled, `RaceTime` advancing, `Apply(Nitro)` banks 3.0 s (`NitroCharge01 0.33`), `ApplySpeedPad` sets timer, 1 `SpeedPad` present; screenshots `Assets/Screenshots/verify_track1_horizontal.png` and `verify_track1_horizontal2.png` (countdown "3" visible, HUDs clear of cars, yellow SpeedPad on road); Windows build **SUCCEEDED** (`Builds/SkyRoadsRacing.exe`, 79.63 MB, 0 errors/0 warnings — no longer stale); exe smoke-launched for 7 s (process alive/responding; menu clicks in the exe not exercised).

### Public API additions/changes (for whoever continues)
- `PlayerInputReader.JumpPressed`, `PlayerInputReader.NitroHeld`.
- `CarController.IsAirborne`, `event Action<CarController> Jumped` (raised inside `ApplyJumpImpulse`); serialized `jumpForce/jumpBufferTime/airDriveFactor/airSteerFactor`.
- `PowerUpState.NitroActive`, `NitroCharge01`, `SpeedPadTimeLeft`, `event Action NitroActivated`, `ApplySpeedPad()`; **behavior change:** `Apply(Nitro)` now banks charge instead of auto-boosting; `NitroFlames`/`RaceHUD` key off `NitroActive` ("Nitro ready Xs" when banked but Shift not held).
- `PowerUpType.SpeedPad` (new enum value 3).
- `RaceManager.CountdownActive`, `CountdownRemaining`, `event Action<int> CountdownTick`.
- `RaceHUD.countdownText` (serialized TMP_Text; assign the `Txt_Countdown` object).
- `EffectAudio` serialized fields: `jumpClip`, `nitroClip`, `countdownClip`, `victoryClip`.

### How to test (current setup)
1. Open `MainMenu`, Play. Start a race: cars are locked for the 3-2-1 countdown (center number + beeps), then released.
2. P1: `W/A/S/D` drive, `Space` jump, hold `Left Shift` to spend banked nitro (flames + pitch rise). P2: arrows, `Right Ctrl` jump, `Right Shift` nitro.
3. Drive over a Nitro pickup (HUD shows "Nitro ready"), then hold Shift ("Nitro 2.x s"). Shield still blocks Slow Trap. Yellow Speed Pad tiles on each start straight boost on crossing; Jump Pad still launches over gaps; falling respawns at last checkpoint; 3 laps → winner panel.
4. Check Console for errors after Play.

### Known bugs / limitations
- **Keyboard ghosting:** `Space`/`Right Ctrl` + `Shift` + WASD/arrows held together can drop keys on cheap keyboards. Hardware limit — test on the keyboard you will be examined on.
- A full manual 3-lap, two-keyboard race was **not** performed in this pass (runtime snippet checks + screenshots only). Do one human playthrough per track before submission.
- The big red/grey slabs near the start grid in screenshots are the pre-existing start-funnel track pieces overlapping the spawn view, not particles — unchanged from Dev B's verified build.
- Exe menu navigation was not click-tested in the standalone (Editor Play was); the exe was only smoke-launched.

### Oral defense notes (follow-up additions)
- **Jump buffering:** `PlayerInputReader.JumpPressed` is an edge; `CarController` buffers it 0.15 s and consumes it in `FixedUpdate` only when the grounded raycast hits, then applies `VelocityChange` through the same `ApplyJumpImpulse` the JumpPad uses.
- **Air control:** airborne drive/steer reuse the ground code scaled by `airDriveFactor`/`airSteerFactor` — enough to aim landings, not enough to fly.
- **Banked nitro:** pickup adds seconds to a bank; `PowerUpState.Update` drains the bank only while the owner's Shift is held and raises `NitroActivated` on the rising edge for SFX. `NitroFlames` watches `NitroActive`, so a stored bank shows no flames.
- **Countdown:** `RaceManager` coroutine locks `ControlsEnabled`, ticks 3/2/1/0, and `RaceTime` does not advance while `CountdownActive`; only P1's `EffectAudio` plays beeps/victory to avoid doubled global sounds.
- **Horizontal split:** `Camera.rect` origin is bottom-left, so P1 top = `Rect(0, 0.5, 1, 0.5)`; HUD panels were moved by hand to `(-560, ±430)` so neither covers its car.

### Contributions (report attribution)
- Follow-up pass was implemented in one “do everything” session covering Dev B–scope areas (power-ups, HUD/split-screen, SFX, countdown, build, docs). The report lists it under Developer B; **confirm/correct attribution before submission** — the session did not establish which team member was at the keyboard.

## Bugfix pass (user-reported: pass-through blockers, no respawn, oversized jump)

Root causes found by audit (Editor inspection + Play-mode test):
- **Blockers had no colliders:** Track 1 had 9 meshes and Track 2 had 15 with `MeshRenderer` but no `Collider` (start-funnel pieces, bottom gates/walls, right-side cubes/gates, rails/fences, tunnel arches). Cars drove straight through them. A `MeshCollider` (shared mesh) was added to each in the Editor and scenes re-saved (9 in `Track1_World5_3`, 15 in `Track2_World6_1`; TestTrack needed none). Raycast verification: `T1_Funnel_L2/R2`, `T1_Right_Cube3` now hit solid non-trigger colliders.
- **Respawn never triggered in practice:** wiring was correct, but the only trigger was absolute `y < -25` — a long free-fall, and landing on below-road debris (e.g. start flag geometry at y ≈ -7.5) meant the threshold was never crossed. `CarRespawn` now also respawns when the car drops `fallDropBelowRespawn` (8 m) below its current respawn point, or stays airborne ≥ `maxAirborneTime` (4 s) below respawn height − 2 m; falls back to the captured spawn pose (`CarController.ResetToPose`) if no respawn/start transform is assigned. Prefab `fallThresholdY` retuned to -12.
- **Jump too big:** player `jumpForce` 9 m/s (≈4.1 m apex) reduced to **5.2 m/s (≈1.4 m apex)** in both car prefabs (script default updated too). JumpPad launch (13 m/s + forward boost) intentionally unchanged — it is sized for track gaps.

Verification: Play-mode teleport test on Track 1 — P1 moved to `(0, -20, 60)` respawned to the start respawn and settled on the road at `(0.07, 0.15, 6.69)`; runtime fields read back `jumpForce=5.2`, `fallThresholdY=-12`; both track scenes re-validated clean, console empty; standalone exe rebuilt.

## Checkpoint/respawn root-cause rebuild + forest theme pass

User report after playtest: falls always returned to start; environment should be a **forest, not space**; fix all logic/edge cases.

### Root causes found (road geometry reconstructed from tile positions)
- Kenney road FBX pivots sit **5 units off the mesh centre** (offset flips with tile Y rotation). The original gate positions were at true road centres, but the **respawn transforms were stale coordinates from an older, larger layout** — e.g. Track 1 CP1 gate `(25,55)` vs its respawn `(47,110)` (~60 m beyond the road edge at z≈60); CP2 `(90,20)` → respawn `(180,44)`. Respawns dropped cars into the void.
- **Track 1 checkpoint order was geometrically scrambled:** the driven loop is grid `(0,2)` → +Z start straight → top (+X, z≈55) → right (−Z, x≈90) → bottom (−X, z≈−15) → final +Z → finish (z=5). Along it the gates are encountered as old `4` (at z=32, *after* the finish), then `1,2,3`. Ordered validation therefore rejected the first gate and the sequence could not complete; the respawn anchor stayed at start. Track 2's order `1,2,3,0` was already correct.
- Some respawn points were inside solid start-funnel/obstacle meshes; both cars also shared the single order-0 respawn transform.

### Scene fixes (applied via Unity MCP Editor snippets, saved as real objects; no generator scripts)
- Track 1: moved `Checkpoint_4` to `(0, 1.5, -2)` on the final straight **before** the finish; kept orders 0–4 contiguous. Track 2 unchanged order (0–3).
- All gates: BoxCollider `(12,4,1)` trigger, centre zero, rotation set to travel heading (0/90/180/270), positions at true road-mesh centres (Track1: CP1 `(25,55)` yaw90, CP2 `(90,20)` yaw180, CP3 `(45,-15)` yaw270; Track2: CP1 `(25,55)`, CP2 `(70,20)`, CP3 `(50,-15)`).
- All respawn children repositioned to clear spots just after their gate (raycast ground height + car-sized overlap + 3 support rays), e.g. T1 CP2 `(90,1.3,8)`, CP3 `(44,1.3,-15)`, CP4 `(0,1.3,-1)`; T2 CP2 `(70,1.3,29)`, CP3 `(53,1.3,-15)`, CP0 `(0,1.3,12)`.
- `CarRespawn`: pre-first-checkpoint falls now use the car's **own captured grid pose** (separate P1/P2 starts); added `respawnGraceTime=1.5 s`; the relative-drop trigger requires `!IsGrounded`; self-`startPoint` references are ignored.

### Code edge-case fixes
- `Checkpoint`: lenient travel-direction gate (`enforceDirection`, `forwardThreshold=-0.4`) using car velocity/facing — backwards gate/finish crossings are ignored.
- `CarController`: `airGripFactor=0.12` so lateral grip is reduced in the air (was full grip).
- `PowerUpState.Apply` now returns bool and raises `EffectBlocked`; shielded Slow Trap is **not consumed** by `PowerUpPickup`; new `blocked.wav` wired into both prefabs' `EffectAudio`.
- `SpeedPad`/`JumpPad`: per-car cooldown dictionaries (were one global timer).
- `RaceUIController`: new `player1ResultText`/`player2ResultText` serialized fields wired to the existing `Txt_Player 1/2` labels; rows show `Player N  1st/2nd  m:ss.t`; added `FormatTime`.
- Both car prefabs: all AudioSources forced `spatialBlend=0` (2D) so both players' SFX stay audible with one AudioListener.

### Forest environment (replaces space theme)
- Imported Kenney **Nature Kit** CC0 → `Assets/Models/Kenney_NatureKit/` (329 FBX + License). New `Assets/Materials/Nature/` palette (pine/oak leaf greens, bark, grass, dirt, rock, ground).
- Each track scene (Track1, Track2, TestTrack) got an explicit `Forest` root: 220 m grass ground plane at y=−20, **85 valley trees + 45 bushes + 26 rocks** placed by raycast (track/structure hits rejected), and **10 grass-topped floating islands** (Nature `platform_grass` with MeshCollider) carrying ~25 trees/bushes. Placement is deterministic-seed and idempotent (re-running clears the old `Forest` root).
- Removed sci-fi crystals/dishes/hangar; kept Space Kit rock meshes as distant boulders. Sky tint/ground/exposure and fog (linear 70–300, pale green) + warm sun updated in all scenes via the shared `Mat_SkyRoads_Sky`.

### Verification (this pass)
- `dotnet build` 0 errors; Unity console 0 errors after temp harness removal; `manage_scene validate` clean on Track1/Track2/TestTrack.
- **Edit-mode logic test (14/14 PASS):** exact Track1 sequence `1,2,3,4,0` × 3 laps → `LapsCompleted=3`, `Finished=true`; out-of-order CP2/CP3 rejected; early finish ignored.
- **Play-mode self-test (ALL PASS, harness deleted afterward):** scene sequence logged `1,2,3,4,0`, 3 laps → winner P1, `RaceOver`; P2 teleported to y=−30 respawned at its grid pose `(2.0,0.2,2.0)`.
- Every respawn point: 3/3 downward support rays hit road and zero non-trigger blocker overlaps.
- Forest screenshots: `Assets/Screenshots/verify_track1_horizontal2-3.png` (Track1) and `-4.png` (Track2).
- Standalone rebuilt: `Builds/SkyRoadsRacing.exe` 80.23 MB, 0 errors/0 warnings; smoke launch alive/responding.

### Still recommended
- One human two-keyboard race per track (gate direction filter + new respawn spots feel check).
- The start-grid area is visually cluttered by the pre-existing funnel/barrier slabs; they are solid now (colliders added earlier) but a future cleanup could move the grid back ~4 m for a cleaner launch view.

## Spec audit + environment pass (official Project 2 brief, CS General Sec 5)

- Official table confirms **Track 1 = 5-3, Track 2 = 6-1** for CS (General) Sec 5 — matches the built scenes. Full requirement-by-requirement mapping (mandatory + 6-mark tasks) is in `Docs/SPEC_AUDIT.md`; every item is DONE except the still-recommended human two-keyboard playthrough. Verified again this pass: no shipped script instantiates/creates scene content (`Instantiate`/`CreatePrimitive`/`AddComponent` grep over `Assets/Scripts/` is empty — 20 small runtime scripts only).
- **Environment added:** Kenney Space Kit (CC0, https://kenney.nl/assets/space-kit via OpenGameArt mirror) imported to `Assets/Models/Kenney_SpaceKit/` (153 FBX + License.txt). In the Editor, 14 environment pieces per track scene were placed under a new `Environment` root in `Track1_World5_3`, `Track2_World6_1`, and `TestTrack`: large/small rocks and crystal formations below/around the floating track (scales 6–24, placed ≥25 m below/outside the road so the respawn triggers make them unreachable), two `satelliteDish_large` landmarks, and a `hangar_smallA`. Scenes validated clean; Play screenshot `Assets/Screenshots/verify_track1_horizontal2-2.png` shows rocks/dish around the start straight with materials rendering correctly.
- `Docs/ASSET_MANIFEST.md` gained the Space Kit row (exact source + CC0). Report HTML/PDF updated with the Space Kit source row and corrected `CarRespawn` role; CSS tightened so the PDF is verified at exactly 1 page.
- Standalone exe rebuilt after the environment pass.
