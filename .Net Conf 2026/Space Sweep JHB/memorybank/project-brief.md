# Project Brief — Space Sweep

_The intended scope and decisions for this project, captured before gameplay code exists. Update this file only when a decision changes; record the change in the Decision Log._

## Purpose

- **Problem:** Create a compact 3D collection game in a Unity starter project.
- **Target users:** Not specified in the brief.

## MVP Scope

### In scope

- Use the supplied Unity 3D starter template, Unity version, render pipeline, and assets. Do not install packages or create replacement assets.
- Build a 10×10 arena with a tiled floor, perimeter walls, a centered north airlock, and four corner caps.
- Place the astronaut at the arena center facing north. Use W/S to drive and A/D to steer, with slower reverse and stationary turning.
- Use a root Rigidbody without gravity, lock rotation except turning, and set velocity from input in `FixedUpdate`.
- Use a detached, smooth chase camera that follows in `LateUpdate`, does not bob, and has no collision logic.
- Collect three debris items. `MissionState` alone owns the count and raises `AllDebrisCollected` once. The UI displays the count.
- Swap the closed airlock for the open airlock after all debris is collected. Reaching it raises `AirlockReached` and stops the astronaut.
- After all three debris items are collected and the astronaut reaches the open airlock, show a "Mission Complete" screen with the 3/3 result and restart controls.
- On a valid 3/3 win, hide the astronaut visual and emit excessive confetti and bot-explosion effects.
- Add subtle script-based float, spin, and bob motion. Do not use Animator or Timeline.
- Keep the listed responsibilities for `PlayerController`, `FloatAndSpin`, `ChaseCamera`, `DebrisPickup`, `DebrisSpin`, `MissionState`, `MissionCounterUI`, `AirlockController`, and `WinPopupUI`.
- Use C# events or serialized references. Do not find other scripts in the scene at runtime. Do not add scripts beyond the list without approval.
- Verify the result in Unity. Do not claim behavior works until it has been checked there.

### Out of scope

- Camera collision, mouse camera, jumping, drifting physics, levels, enemies, sound, menus, and save data.
- New packages and replacement assets.

## Technical Decisions

| Area | Decision | Notes |
|------|----------|-------|
| Language / runtime | C# / Unity 6.3.19f1 | Keep the starter version |
| Framework(s) | Unity 3D, URP 17.3.0 | Keep the starter render pipeline |
| Architecture | Single Unity scene with separate scripts per responsibility | Use serialized references and C# events |
| Data / storage | Runtime-only mission count | No persistence or database |
| Integrations | None planned | No external APIs |
| Auth | None | No user accounts |
| Hosting & deployment | Unity Editor verification | Target platform is not specified |
| CI/CD | Not specified | No CI system is selected |
| Testing | Verify acceptance criteria in Unity | Automated test expectations are not specified |
| Conventions | Small, readable C# scripts; one job per script; no runtime scene search | Preserve exact event and count ownership rules |

## Constraints

- Use the existing Input System and do not install packages.
- Keep the template's Unity version and URP.
- Do not move the world to fake player motion.
- Do not scale models non-uniformly.
- Keep the camera separate from the astronaut and do not add camera collision.
- The source mesh dimensions do not match all requested wall and airlock dimensions under uniform scaling; resolve this before building the perimeter.

## Asset Inspection Notes

The FBX dimensions below are source-geometry bounds in raw FBX coordinates, ordered X×Y×Z. They were decoded without importing or modifying the scene. The Unity-imported renderer bounds are not yet verified: Unity's asset component query could not load these FBX files, and no model `.meta` importer settings were present during inspection.

| Asset | File size | Source bounds (X×Y×Z) |
|-------|-----------|-----------------------|
| `Character/Character.fbx` | 372,304 bytes | 0.9995×0.8745×0.5737 |
| `Debries_Cube/Debries_Cube.fbx` | 405,168 bytes | 0.9995×0.9556×0.9146 |
| `Debries_RAM/Debries_RAM.fbx` | 340,064 bytes | 0.9995×0.3530×0.3511 |
| `Debries_Crystal/Debries_Crystal.fbx` | 356,752 bytes | 0.6577×0.9360×0.8188 |
| `Airlock_Closed/Airlock_Closed.fbx` | 319,264 bytes | 0.9995×0.7827×0.6382 |
| `Airlock_Open/Airlock_Open.fbx` | 320,320 bytes | 0.9995×0.8013×0.6470 |
| `Wall/Wall.fbx` | 279,984 bytes | 0.9995×0.3247×0.1567 |
| `floor-texture-seamless.png` | 1,730,913 bytes | 1254×1254 pixels |

Assuming X is the edge-length axis and the source coordinates map 1:1 to Unity units, scaling the wall and airlocks uniformly to 2 units long gives wall thickness about 0.313, closed-airlock thickness about 1.277, and open-airlock thickness about 1.294. Wall height is about 0.649 after scaling; the airlock heights are about 1.565 and 1.603. The airlocks are close in size but not identical. These values do not meet the requested 0.5 thickness or matching heights.

## Open Questions

| # | Question | Status | Answer |
|---|----------|--------|--------|
| 1 | How should the wall and airlock dimensions be reconciled with the requested 2-unit length and 0.5-unit thickness while keeping uniform scale? | Open — blocks perimeter layout | User said to do the best possible; propose a constraint-preserving compromise in TASK-002 |
| 2 | Which build target and CI/CD system should be used? | Open | Not specified in the brief |
| 3 | Who is the target audience? | Open | Not specified in the brief |

## Decision Log

| Date | Decision | Reason | Replaces |
|------|----------|--------|----------|
| 2026-11-24 | Initial brief | Project setup | — |
| 2026-11-24 | Use best effort with supplied assets; do not replace or non-uniformly scale them | User direction; exact perimeter compromise remains for TASK-002 | — |
| 2026-11-24 | Add a completion screen after reaching the open airlock at 3/3 | TASK-008; use existing Unity UI and Input System, with scene reload for restart | — |
