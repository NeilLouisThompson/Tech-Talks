# TASK-004: Implement astronaut driving and detached chase camera

## Define
- **Goal**: Implement W/S/A/D driving, stationary turning, and a separate smooth chase camera.
- **Constraints**: Use the existing Input System; no camera physics or scene-search logic.
- **Definition of Done**: The player Rigidbody responds in FixedUpdate and the camera follows in LateUpdate without bob or tilt.

## Discover
### Findings
- The existing Input System asset exposes a WASD-bound `Move` action.
- Player and camera must remain separate objects.
- The visual model must be a child of the Rigidbody root.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scripts/PlayerController.cs` | Player control | Planned new file |
| `Assets/Scripts/ChaseCamera.cs` | Camera control | Planned new file |

### Root Cause / Area of Change
No gameplay scripts exist in the starter template.

### Discovery Summary
Use one input system action asset and one Rigidbody root.

## Deliver
### Implementation Plan
- [ ] Add `PlayerController`.
- [ ] Add `ChaseCamera`.
- [ ] Expose forward, reverse, turn, camera distance, height, follow, and turn serialized fields.
- [ ] Stop the Rigidbody on `AirlockReached`.

### Approval
- **Status**: ⏳ Awaiting approval
- **Approved by**:
- **Notes**:

## Demonstrate
### Test Results
- Build: ✅ PlayerController and ChaseCamera compiled
- Tests: ⏳ Manual Play Mode driving and camera test remains
- Output: Astronaut visual and chase camera are configured in the scene

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed movement and chase camera behavior.

## Document
- **Summary**: Implemented Input System movement and the detached chase camera.
- **Documentation Updated**: architecture and gameplay component documentation
