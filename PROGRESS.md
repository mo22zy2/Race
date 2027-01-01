# Progress Tracker — Multiplayer 3D Racing Game

Section: CS (General) Sec 5 · Track 1: SkyRoads World 5-3 · Track 2: SkyRoads World 6-1
Engine: Unity 2022.3.62f2 LTS (URP 14.0.12) · Skills: Dev A then Dev B (sequential)

## Requirement checklist
| # | Requirement | Status | Where / Notes |
| --- | --- | --- | --- |
| 1 | 2-player local split-screen, one keyboard (P1 WASD, P2 arrows) | DONE | Horizontal split default (P1 top / P2 bottom, vertical optional): `PlayerInputReader`, `SplitScreenFollowCamera`, `Car_P1.prefab`, `Car_P2.prefab` |
| 2 | Track 1 scene (SkyRoads 5-3) with start, finish, laps, win/lose | DONE | Based on decoded original `ROADS.LZS` road 14 (see Reference Sources below) |
| 3 | Track 2 scene (SkyRoads 6-1) with start, finish, laps, win/lose | DONE | Based on decoded original `ROADS.LZS` road 15 |
| 4 | Simple hand-built test track (Dev A) | DONE | `Assets/Scenes/TestTrack.unity`, in Build Settings |
| 5 | Real imported 3D car models (no primitives) | DONE | Kenney `raceCarRed.fbx`, `raceCarGreen.fbx` in `Assets/Prefabs/` |
| 6 | Real imported 3D environment assets, hand-assembled | DONE | Kenney Racing Kit road/corner/ramp/barrier/flag pieces in `TestTrack.unity` |
| 7 | Power-ups: nitro, jump pad, shield, slow trap, speed pad | DONE | `PowerUpType`, `PowerUpState` (banked nitro spent with held Shift), `PowerUpPickup`, `JumpPad`, `SpeedPad`; tiles in all track scenes |
| 8 | Checkpoints + respawn at last checkpoint after falling | DONE | `Checkpoint`, `CarProgress`, `CarRespawn`, `RaceManager` |
| 9 | Engine, pickup, collision, jump, nitro, countdown and victory SFX | DONE | `EngineAudio`, `EffectAudio` (dedicated `Effects_Audio` child) + 8 synthesized WAV clips in `Assets/Audio/` wired on `Car_P1` & `Car_P2` |
| 10 | Particle VFX: nitro flames + tire smoke | DONE | `NitroFlames`, `TireSmoke` + 4 `ParticleSystem` children wired on `Car_P1` & `Car_P2` with runtime styling |
| 11 | Main Menu | DONE | `MainMenu.unity` built with `EventSystem`, in Build Settings (index 0), validated 0 issues |
| 12 | Track Selection | DONE | Panel + `MenuButton` targets wired to `Track1_World5_3` and `Track2_World6_1` |
| 13 | How to Play / Controls screen (correct English) | DONE | Panel & English instructions verified in `MainMenu.unity` |
| 14 | Pause screen | DONE | `RaceUIController` + `MenuNavigation.IsPaused` fix applied, `EventSystem` added |
| 15 | Winner Screen (win/lose state) | DONE | Displays both Winner and Loser (`Player X Wins! / Player Y Loses`) |
| 16 | Per-player HUD: speed, lap, position, timer | DONE | `RaceHUD` wired in all 3 track scenes with live power-up countdown timers |
| 17 | All text in correct English | DONE | Code, HUD, menus, and How to Play text audited |
| 18 | No world-builder / AI scene generator scripts | VERIFIED | All scenes/prefabs hand-assembled via Unity Editor + MCP; only runtime gameplay scripts in `Assets/Scripts/` |
| 19 | 1-page PDF report: asset links, script roles, contributions | DONE | `Docs/Project2_Report.pdf` (1 A4 page, exported from `Docs/Project2_Report.html`) |

## Dev A tasks
1. Project setup, folders, `.gitignore`, Git LFS, visible `.meta`, Unity MCP — DONE (commit `2645b08`)
2. `PlayerInputReader` + `CarController` — DONE (`2645b08`)
3. `SplitScreenFollowCamera` — DONE (`73e5d71`)
4. `Checkpoint`, `CarProgress`, `CarRespawn`, `RaceManager` — DONE (`ec9e236`)
5. `PowerUpType`, `PowerUpState`, `PowerUpPickup`, `JumpPad` — DONE (`d2ec61b`)
6. Car prefabs + hand-built `TestTrack.unity` — DONE (`8a551a7` + next commit)

## Dev B tasks
1. Verify Dev A's work in Unity, report bugs before adding features — DONE (found and fixed finish-line lap bug in `CarProgress.PassCheckpoint`; verified 3-lap finish, winner control lock, and power-up timers via Unity runtime test)
2. Build Track 1 and Track 2 from decoded SkyRoads reference data — DONE
3. Menus and HUD — DONE (incl. horizontal split HUD corners + countdown number in follow-up pass)
4. SFX and VFX — DONE (incl. jump/nitro/countdown/victory SFX in follow-up pass)
5. Testing, build, 1-page PDF report — DONE (standalone rebuilt after follow-up pass; 1 human 2-keyboard playthrough per track still recommended)

## SkyRoads reference sources (authoritative, not guessed)
- Reference data: original SkyRoads DOS `ROADS.LZS` from `https://github.com/ammaarreshi/SkyRoads-Codex` (reverse-engineered native port with bundled original game assets). Road index 14 = World 5-3 (237 rows × 7 columns, gravity 8); road index 15 = World 6-1 (201 rows × 7 columns, gravity 8). Decoded with the repository's documented LZSS stream format (`BitReader` + back-references, widths `(5,8,10)`).
- **World 5-3 features to adapt into a loop:** narrow funnel start widening to 7 lanes; S-curve corridors with diamond holes (rows 22–89); a 2-row full-width gap (rows 90–91); long straight with alternating full-width cube barriers and speed/kill strips (rows 92–131); central cube diamond funnel (rows 132–152); checkerboard kill/boost bands (rows 163–179); tunnel gauntlet with alternating barriers (rows 180–225); narrowing finish funnel (rows 226–236).
- **World 6-1 features to adapt into a loop:** narrow funnel start; twin side-tunnel rails with periodic cube gates (rows 25–63); checkerboard speed-strip field (rows 65–80); second funnel with central cube obstacles (rows 81–98); central accelerator/oxygen diamond with a full-width gap (rows 103–139); narrow outer-rail finish (rows 140–160).
- Adaptation rule per AGENTS.md: linear levels are converted into **closed loop tracks** preserving their distinctive gaps, obstacles and rhythm, built by hand in Unity from Kenney Racing Kit modules.

## Assets imported (CC0)
- `https://kenney.nl/assets/car-kit` → `Assets/Models/Kenney_CarKit/`
- `https://kenney.nl/assets/racing-kit` → `Assets/Models/Kenney_RacingKit/`
- `https://kenney.nl/assets/space-kit` (via OpenGameArt mirror) → `Assets/Models/Kenney_SpaceKit/` — environment dressing (rocks, crystals, satellite dishes, hangar) placed under `Environment` roots in all track scenes. Full spec mapping: `Docs/SPEC_AUDIT.md`

## Known issues
- Unity MCP WebSocket can drop during Play-mode `execute_code`; runtime verification was done with a temporary self-test component + `Editor.log` (removed afterward). Use Editor UI / Play mode for manual gameplay testing.
- Manual two-keyboard race per track still recommended for final sign-off (automated tests covered checkpoint order/laps/winner and fall respawn).
- New jump/nitro keys (`Space`/`Right Ctrl` + `Shift`) can exceed cheap-keyboard ghosting limits when both players hold many keys — test on the exam keyboard.
- Start-grid area is visually cluttered by pre-existing funnel/barrier slabs (all now solid); optional cleanup: move grid back ~4 m.
- Follow-up passes (horizontal split, jump/nitro, `SpeedPad`, countdown, checkpoint/respawn rebuild, forest theme) are documented in `HANDOFF.md`; attribution should be confirmed before submission.

## Final pass — checkpoint/respawn + forest (DONE)
- Fixed Track 1 checkpoint ordering (`Checkpoint_4` moved before finish), relocated all stale/off-track respawn points to supported clear spots after each gate, robust 12×4×1 gate triggers with travel direction, per-car grid respawn + grace timer.
- Edge fixes: backwards-gate rejection, air grip, shielded-trap non-consumption + block SFX, per-car pad cooldowns, results times, 2D audio.
- Forest theme: Kenney Nature Kit (CC0) — 85 trees + 45 bushes + 26 rocks + 10 grass islands per track scene, daytime sky/fog; Space Kit rocks retained as boulders.
- Verified: 14/14 edit-mode logic assertions; Play self-test 3-lap winner + fall respawn PASS; scenes validate; build 80.23 MB 0 errors/0 warnings.
