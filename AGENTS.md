# Project: Multiplayer 3D Racing Game (Unity)

## Team
Two developers working SEQUENTIALLY: Dev A finishes first, then Dev B continues.
At the start of a session, ask me whether I am Dev A or Dev B.
Then read this file and HANDOFF.md before doing anything.

## Requirements (mandatory)
- 2-player local split-screen on one keyboard (P1: WASD, P2: arrows)
- 2 tracks, each its own Scene, with start, finish, laps and win/lose state
  - Track 1: SkyRoads World 5 - Level 3
  - Track 2: SkyRoads World 6 - Level 1
  - Adapt their gaps and obstacles into loop tracks. Ask me for screenshots; never guess the layout.
- Imported 3D models for cars and environment (Kenney.nl), no primitive cars
- Power-ups: nitro, jump pad, shield, slow trap
- Checkpoints, lap tracking, respawn at last checkpoint after falling
- SFX: engine, pickup, collision. Particle VFX: nitro flames, tire smoke
- UI: Main Menu, Track Selection, How to Play (controls and power-ups), Pause, Winner Screen
- HUD per player: speed, lap, position, timer
- All text in correct English
- 1-page PDF report: asset links, each C# script's role, each member's contribution

## Hard rules
- NEVER write runtime or Editor scripts that generate levels, roads, vehicles or scenes.
  We build all scenes by hand in the Unity Editor. Give step-by-step Editor instructions.
- Do not hand-edit .unity or .prefab files.
- Use Rigidbody-based arcade physics, not WheelCollider.
- Small, single-purpose scripts in Assets/Scripts/.

## Dev A tasks (in order)
1. Project setup: Unity LTS, folders, .gitignore, Git LFS for large assets, visible .meta files
2. CarController and input for 2 players
3. Split-screen follow cameras
4. Checkpoints, respawn, RaceManager (laps, positions, winner)
5. Power-ups
6. A simple hand-built test track and car prefabs

## Dev B tasks (start only after Dev A's handoff)
1. Verify Dev A's work runs; report bugs before adding features
2. Build Track 1 and Track 2 using the existing prefabs
3. Menus and HUD
4. SFX and VFX
5. Testing, build, PDF report

## How to work
- One task at a time. Make a short plan, implement, then tell me how to test it in Unity.
- Wait for my confirmation that it works, then commit with a clear message.
- After each script, explain it briefly and ask me one question about it,
  because each of us has an individual oral defense.
- Push back if I ask for something that breaks a requirement or is bad engineering.

## Handoff
After every task, update HANDOFF.md: what is done, scripts and their roles,
public APIs and events Dev B should use, how to test, known bugs, what is next,
and who did what (for the report).