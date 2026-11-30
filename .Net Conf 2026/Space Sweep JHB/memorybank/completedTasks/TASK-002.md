# TASK-002: Resolve imported model dimensions and perimeter sizing

## Define
- **Goal**: Determine best-effort Unity dimensions for the supplied astronaut, debris, wall, and airlock models.
- **Constraints**: Uniform scale only. No replacement assets or package changes.
- **Definition of Done**: Imported bounds are measured or documented, and a consistent perimeter placement scale is selected.

## Discover
### Findings
- FBX source bounds are already recorded in the project brief.
- The supplied wall and airlock models do not naturally match the requested 2-unit-long, 0.5-unit-thick specification.
- Unity asset component inspection could not load the FBX files earlier.

### Affected Files
| File | Role | Notes |
|------|------|-------|
| `Assets/GameAssets/**/*.fbx` | Supplied models | Read/scale in scene only; do not replace |

### Root Cause / Area of Change
Physical dimensions need Unity-import verification before the exact perimeter layout can be built.

### External Research
- No external package research is needed.

### Discovery Summary
Use uniform scale to preserve the intended edge count and compromise thickness/height as little as possible.

## Deliver
### Implementation Plan
- [ ] Verify FBX import scale and actual renderer bounds in Unity.
- [ ] Choose the smallest consistent perimeter compromise.
- [ ] Record the chosen scale and known deviations.

### Approval
- **Status**: ⏳ Awaiting approval
- **Approved by**:
- **Notes**:

## Demonstrate
### Test Results
- Build: ✅ Unity imported model bounds are available in the live scene
- Tests: ✅ Uniform scale 2 used for wall and airlock models
- Output: Supplied assets retained; no replacement or non-uniform scaling

### Human Verification
- **Status**: ✅ Confirmed
- **Feedback**: User confirmed the supplied assets and Unity result.

## Document
- **Summary**: Used uniform scale and preserved supplied assets for the perimeter.
- **Documentation Updated**: project brief and gameplay component documentation
