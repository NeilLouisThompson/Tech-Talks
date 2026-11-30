# TASK-009: Add win confetti and bot explosion

## Define
- **Goal**: Add a visual celebration when the astronaut wins: excessive confetti and a bot explosion effect after reaching the open airlock at 3/3.
- **Constraints**: Use existing Unity, URP, and UI packages; do not install packages or create replacement assets. Keep the 3/3 win rule unchanged. Do not move or alter the arena, camera, movement, counter, airlock, or popup behavior.
- **Definition of Done**:
  - Reaching the airlock before 3/3 creates no confetti and no bot explosion.
  - Reaching the airlock at 3/3 shows the existing Mission Complete panel and triggers the confetti and explosion effects.
  - The astronaut visual is visibly removed or replaced by the explosion; the player remains stopped and restart behavior remains functional.
  - Effects are visually excessive without blocking the completion UI or restart controls.
  - The behavior is verified in Unity Play Mode.

## Discover
### Findings
- The valid win path is `WinPopupUI.Show()`: it only opens the popup when `MissionState.DebrisCount == 3` after `AirlockReached`.
- `PlayerController.StopAtAirlock()` already stops movement and is invoked by the same airlock event.
- `AstronautVisual` is a separate child GameObject, so it can be hidden without moving or destroying the Rigidbody root.
- No confetti, explosion, particle, or effect assets exist in the project.
- `WinPopupUI` already owns the valid-win popup behavior and is the smallest responsible place to trigger a win celebration.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scripts/WinPopupUI.cs` | Valid-win response | Add astronaut visual removal and runtime particle celebration effects |
| `Assets/Scenes/SampleScene.unity` | Scene wiring | Serialize the astronaut visual reference on `WinPopupUI` |
| `memorybank/features.md` | Feature status | Document confetti and bot explosion behavior |
| `memorybank/architecture.md` | Module/data flow | Document the win celebration in `WinPopupUI` |
| `memorybank/components/space-sweep-gameplay.md` | Gameplay behavior | Document valid-win effect sequencing |
| `memorybank/activeTasks/TASK-009.md` | Task tracking | Record discovery, approval, implementation, verification, and documentation |
| `memorybank/ticket-progress.md` | Ticket status | Track TASK-009 through D5 phases |

### Root Cause / Area of Change
The win panel exists, but valid wins have no celebration or bot-visual destruction effect.

### External Research
- Relevant docs/updates: None needed; Unity runtime ParticleSystem APIs are sufficient.
- Package updates available: None; no packages will be added.

### Discovery Summary
Extend `WinPopupUI` only. At the existing 3/3 win branch, hide the serialized astronaut visual and create or play an intense, colorful confetti burst plus a bright explosion burst at the bot position. Runtime particles avoid package, asset, and new-script changes.

## Deliver
### Implementation Plan
- [ ] Add serialized astronaut-visual and win-celebration configuration references to `WinPopupUI`, with runtime fallback particle systems that need no external assets.
- [ ] In the existing valid 3/3 win branch, hide the astronaut visual and emit an excessive confetti burst plus an explosion burst.
- [ ] Wire the astronaut visual in `SampleScene.unity`.
- [ ] Compile and verify in Unity: no effects before 3/3, effects and visual removal at 3/3, popup/restart remain usable.
- [ ] Update directly related feature, architecture, and gameplay documentation.

### Approval
- **Status**: ✅ Approved
- **Approved by**: User
- **Notes**: Approved to add valid-win confetti and bot explosion effects by extending WinPopupUI.

### Changes Made
- Added valid-win confetti and bot-explosion particle bursts to `WinPopupUI`.
- Hiding `AstronautVisual` occurs only in the existing 3/3 win branch.
- Wired the astronaut visual and burst counts into `SampleScene`.

### Review
- **Reviewer**: Self
- **Iterations**: 1
| # | Severity | Finding | File | Resolution |
|---|----------|---------|------|------------|
| 1 | Info | No external particle assets or new scripts are needed. | `WinPopupUI.cs` | Runtime ParticleSystems keep the change self-contained. |

## Demonstrate
### Test Results
- Build: `dotnet build .\Assembly-CSharp.csproj --no-restore` succeeded with 0 warnings and 0 errors.
- Tests: No automated test files are present.
- Output: Unity validation tooling could not resolve the JHB editor project path, so manual Unity Play Mode verification is required.

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed all Play Mode checks pass.

## Document
- **Summary**: Extended the valid-win popup flow with runtime confetti and bot-explosion particle bursts, and hid the astronaut visual only at 3/3.
- **Documentation Updated**: Updated `project-brief.md`, `features.md`, `architecture.md`, and `components/space-sweep-gameplay.md`. `project-context.md`, `setup.md`, `integrations.md`, and `changelog.md`: N/A.
