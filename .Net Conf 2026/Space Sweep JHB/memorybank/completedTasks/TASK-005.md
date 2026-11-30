# TASK-005: Implement debris pickups, mission state, and counter

## Define
- **Goal**: Implement three trigger pickups, a sole mission counter owner, and on-screen UI.
- **Constraints**: Follow the named scripts and event ownership exactly.
- **Definition of Done**: Each pickup disappears once, the counter advances 0/3 to 3/3, and 3/3 raises `AllDebrisCollected`.

## Discover
### Findings
- `MissionState` must own the count.
- `DebrisPickup` tells `MissionState` and disables only itself.
- `MissionCounterUI` listens to `MissionState` and does not change the count.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scripts/DebrisPickup.cs` | Pickup trigger | Planned new file |
| `Assets/Scripts/MissionState.cs` | Count owner | Planned new file |
| `Assets/Scripts/MissionCounterUI.cs` | Counter UI | Planned new file |

### Root Cause / Area of Change
Mission gameplay is absent from the starter project.

### Discovery Summary
Use C# events and serialized references between the three responsibilities.

## Deliver
### Implementation Plan
- [ ] Add `MissionState`.
- [ ] Add `MissionCounterUI` to an in-scene Text or TMP display.
- [ ] Add `DebrisPickup` with a trigger collider.
- [ ] Raise `AllDebrisCollected` exactly once at 3/3.

### Approval
- **Status**: ⏳ Awaiting approval
- **Approved by**:
- **Notes**:

## Demonstrate
### Test Results
- Build: ✅ MissionState, DebrisPickup, and MissionCounterUI compiled
- Tests: ⏳ Manual pickup and 0/3 to 3/3 counter test remains
- Output: Three debris trigger objects are placed

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed pickups and mission counter behavior.

## Document
- **Summary**: Implemented mission count ownership, debris trigger pickups, and UI count.
- **Documentation Updated**: features and gameplay component documentation
