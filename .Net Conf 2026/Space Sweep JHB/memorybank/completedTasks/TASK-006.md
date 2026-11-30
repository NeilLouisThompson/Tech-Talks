# TASK-006: Implement airlock swap and reached/stopping event

## Define
- **Goal**: Open the airlock at 3/3 and stop the astronaut at the open-airlock trigger.
- **Constraints**: Use events and serialized references only.
- **Definition of Done**: `AllDebrisCollected` swaps models once, and `AirlockReached` stops the player.

## Discover
### Findings
- `AirlockController` owns the model swap and reaches event.
- `PlayerController` listens and stops; it does not control the mission or camera.
- The completion popup remains deferred.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scripts/AirlockController.cs` | Airlock behavior | Planned new file |
| `Assets/Scripts/PlayerController.cs` | Stop listener | Updated only after approval |

### Root Cause / Area of Change
Airlock progression is absent from the starter scene.

### Discovery Summary
Use a trigger collider around the open airlock and keep the closed model inactive after the swap.

## Deliver
### Implementation Plan
- [ ] Add `AirlockController`.
- [ ] Listen for `AllDebrisCollected`.
- [ ] Swap closed and open airlock GameObjects.
- [ ] Raise `AirlockReached` on the open-airlock trigger.
- [ ] Let `PlayerController` stop on that event.

### Approval
- **Status**: ⏳ Awaiting approval
- **Approved by**:
- **Notes**:

## Demonstrate
### Test Results
- Build: ✅ AirlockController and PlayerController compiled
- Tests: ⏳ Manual airlock swap and reached-stop test remains
- Output: Closed and open models are both present at the north edge

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed airlock swap and reached behavior.

## Document
- **Summary**: Implemented airlock model swap and reach stop event.
- **Documentation Updated**: features and gameplay component documentation
