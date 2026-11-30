# TASK-008: Add Mission Complete screen

## Define
- **Goal**: Show a "Mission Complete" screen when the astronaut reaches the open airlock, but only after all three debris items are collected.
- **Constraints**: Use the existing UI system and packages. Do not change movement, camera, arena, walls, or counter. Do not claim Unity behavior works unless verified in Unity.
- **Definition of Done**:
  - Before 3/3, reaching the airlock shows no completion screen.
  - At 3/3, reaching the open airlock shows "Mission Complete" and "Code debris collected: 3/3".
  - W, A, S, and D do not move the astronaut while the screen is visible.
  - Restart button or R reloads the scene and resets the game to 0/3 with a closed airlock.
  - Visual style is soft and toy-like, using purple, magenta, and sky blue to match the game.
  - Behavior is verified in Unity.

## Discover
### Findings
- `MissionState` owns the debris count and exposes `DebrisCount`; `AirlockController` opens at 3/3 and raises `AirlockReached` when the astronaut reaches the open-airlock trigger.
- `PlayerController` already stops the Rigidbody on `AirlockReached`; movement changes are not needed.
- The scene has an existing Screen Space Overlay `MissionCounterCanvas` using `UnityEngine.UI.Text` and the existing Unity UI package. No EventSystem or button is currently in the scene.
- `Assets/Scenes/SampleScene.unity` is enabled in build settings, so the restart action can reload the active scene.
- The existing Input System Move action handles WASD. The `R` restart key can be read through the Input System without changing the movement action or its bindings.
- No automated test files are present; project verification is performed in Unity.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scripts/WinPopupUI.cs` | Completion UI behavior | New script; listens for airlock arrival, displays completion state, handles restart button and R |
| `Assets/Scenes/SampleScene.unity` | Game scene | Add styled hidden completion panel, its title/result/restart button, and UI input EventSystem |
| `memorybank/project-brief.md` | Scope record | Update the completion popup from deferred to in-scope |
| `memorybank/project-context.md` | Agent constraints | Remove the obsolete deferred-popup note |
| `memorybank/features.md` | Feature status | Document the implemented win popup |
| `memorybank/architecture.md` | Module/data flow | Document the popup listener and restart responsibility |
| `memorybank/components/space-sweep-gameplay.md` | Gameplay behavior | Document completion and restart flow |
| `memorybank/activeTasks/TASK-008.md` | Task tracking | Record discovery, approved plan, review, verification, and documentation |
| `memorybank/ticket-progress.md` | Ticket status | Track TASK-008 through D5 phases |

### Root Cause / Area of Change
The airlock and player stop are implemented, but no UI listens to `AirlockReached` and no restart control exists.

### External Research
- Relevant docs/updates: None needed; existing Unity UI and Input System APIs cover the requested behavior.
- Package updates available: None; no packages will be added.

### Discovery Summary
Add a dedicated UI behavior script that subscribes to `AirlockReached`, confirms 3/3 via `MissionState`, and reveals an initially hidden panel. The existing player stop event satisfies the movement requirement. Restart button and R reload the active scene. Use the existing overlay canvas and add the EventSystem input module required for button interaction.

## Deliver
### Implementation Plan
- [x] Add `WinPopupUI` to an always-active scene object. Subscribe/unsubscribe to `AirlockReached`, show the panel only when `MissionState.DebrisCount` is 3, and route both the button and R key to reloading the active scene.
- [x] Add an initially hidden, soft toy-like purple/magenta/sky-blue completion panel to the existing canvas, with the exact title, result text, and restart button. Add an EventSystem with the existing Input System UI module so the button can be clicked.
- [x] Compile scripts in the JHB Unity Editor and inspect the saved scene wiring.
- [x] Verify in Unity Play Mode: no popup before 3/3, popup at the open airlock after 3/3, exact 3/3 result, no movement while visible, and both restart methods reset to 0/3 with a closed airlock.
- [x] Update the directly related project brief, context, feature, architecture, and gameplay component documentation.

### Approval
- **Status**: ✅ Approved
- **Approved by**: User
- **Notes**: Approved implementation plan on 2026-11-24.
### Changes Made
- Added `WinPopupUI` to listen for arrival and display the 3/3 completion result; R and the button reload the active scene.
- Added the hidden completion panel and Unity Input System UI EventSystem to `SampleScene`.
### Review
- **Reviewer**: Self
- **Iterations**: 1; reviewed code and serialized scene against the approved plan, no blocking findings.
| # | Severity | Finding | File | Resolution |
|---|----------|---------|------|------------|
| 1 | Info | Unity YAML has trailing spaces on intentionally empty serialized values; `git diff --check` reports them. | `Assets/Scenes/SampleScene.unity` | Left Unity-generated serialization unchanged. |

## Demonstrate
### Test Results
- Build: Unity Editor 6.3.19f1 compiled the scripts; Console showed 0 errors. One unrelated Account API warning was present.
- Tests: No automated test files are present. User confirmed all five Play Mode acceptance checks pass on 2026-11-24.
- Output: Saved scene has an inactive completion panel, exact required text, serialized gameplay/UI references, and an EventSystem with `InputSystemUIInputModule`.
### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User reported “All checks pass” and “looks good.”

## Document
- **Summary**: Added and user-verified the Mission Complete screen, result text, movement stop behavior, and scene-reload restart controls.
- **Documentation Updated**: Updated `project-brief.md`, `project-context.md`, `features.md`, `architecture.md`, `components/space-sweep-gameplay.md`, and `ticket-progress.md`. `setup.md`, `integrations.md`, and `changelog.md`: N/A.
