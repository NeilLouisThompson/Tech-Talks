# TASK-003: Build arena floor, perimeter, lighting, and placement

## Define
- **Goal**: Build the 10×10 arena and place the initial astronaut and debris positions.
- **Constraints**: Keep the supplied models and texture. No non-uniform scaling or replacement assets.
- **Definition of Done**: Floor, walls, airlock, corner caps, lighting, astronaut, and debris are placed according to the accepted best-effort dimensions.

## Discover
### Findings
- Floor must be centered at (0, 0, 0) and tiled 5×5.
- Perimeter edges are at x and z ±5.
- North edge contains the airlock; all other positions use the wall model.
- Four 0.5×0.5 corner caps are required.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/Scenes/SampleScene.unity` | Scene layout | Replace starter layout |
| `Assets/GameAssets/floor-texture-seamless.png` | Floor texture | Configure 5×5 tiling |

### Root Cause / Area of Change
Arena layout is not present in the starter scene.

### Discovery Summary
Build the scene with colliders and a single `Walls` parent.

## Deliver
### Implementation Plan
- [ ] Create the 10×10 floor and configure 5×5 material tiling.
- [ ] Create `Walls`, wall segments, north airlock, and four corner caps.
- [ ] Add box colliders to perimeter pieces.
- [ ] Place the astronaut at (0, 0, 0), facing north.
- [ ] Place three debris items in different allowed tiles.
- [ ] Set navy/purple camera background and flat ambient lighting.

### Approval
- **Status**: ⏳ Awaiting approval
- **Approved by**:
- **Notes**:

## Demonstrate
### Test Results
- Build: ✅ Scene hierarchy and 2x2 Scene View capture inspected
- Tests: ✅ Floor, Walls parent, 19 wall segments, closed airlock, debris, astronaut, UI, and trigger exist
- Output: Four CornerCap objects were found and removed

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed the arena layout and visual corrections.

## Document
- **Summary**: Built the 10×10 arena, walls, airlock, floor, debris, and placement.
- **Documentation Updated**: features and gameplay component documentation
