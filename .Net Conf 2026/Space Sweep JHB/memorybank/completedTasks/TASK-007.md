# TASK-007: Add visual motion and verify the full scene

## Define
- **Goal**: Add float, spin/bob, and optional airlock pulse, then verify the complete experience.
- **Constraints**: Script animation only; no Animator or Timeline.
- **Definition of Done**: All required motion runs, relevant compilation passes, and manual Unity behavior checks are recorded.

## Discover
### Findings
- `FloatAndSpin` animates only the astronaut visual child.
- `DebrisSpin` animates each debris visual child with its own timing.
- Optional airlock pulse remains inside `AirlockController`.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scripts/FloatAndSpin.cs` | Astronaut float | Planned new file |
| `Assets/Scripts/DebrisSpin.cs` | Debris motion | Planned new file |

### Root Cause / Area of Change
No script-based visual motion exists.

### Discovery Summary
Keep motion transforms separate from player and mission state logic.

## Deliver
### Implementation Plan
- [ ] Add `FloatAndSpin`.
- [ ] Add `DebrisSpin` to every debris visual child.
- [ ] Expose float speed/height and spin speed fields.
- [ ] Compile and run relevant Unity checks.
- [ ] Present manual verification points without claiming untested behavior.

### Approval
- **Status**: ⏳ Awaiting approval
- **Approved by**:
- **Notes**:

## Demonstrate
### Test Results
- Build: ✅ All eight scripts and the scene refresh compiled
- Tests: ✅ Scene view no longer shows gray corner pieces
- Output: Astronaut visual and both airlock models are rotated 180 degrees

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed Scene and Play Mode behavior after the visual corrections.

## Document
- **Summary**: Added astronaut float and debris spin/bob; removed gray corner objects and rotated gate and astronaut visuals.
- **Documentation Updated**: project brief, features, architecture, and gameplay component documentation
