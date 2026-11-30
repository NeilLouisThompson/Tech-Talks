# Space Sweep Gameplay

## Overview

The player drives an astronaut in a 10×10 arena, collects three debris items, opens the north airlock, and reaches it to stop and complete the mission.

## Business Rules

- `MissionState` owns the debris count and accepts collection only until 3/3.
- `MissionState` raises `AllDebrisCollected` once at 3/3.
- `DebrisPickup` disables only the debris root it collected.
- `AirlockController` swaps the closed and open models and raises `AirlockReached`.
- `PlayerController` stops only after `AirlockReached`.
- `WinPopupUI` shows "Mission Complete" and "Code debris collected: 3/3" only after `AirlockReached` with all three items collected.
- At a valid 3/3 win, `WinPopupUI` hides the astronaut visual and emits confetti and explosion particle bursts.
- The Restart button and R key reload the active scene, returning the counter to 0/3 and closing the airlock.

## Data Flow

1. `PlayerController` reads the existing `Move` Input Action and sets Rigidbody velocity and rotation.
2. `DebrisPickup` detects the astronaut trigger and calls `MissionState.CollectDebris()`.
3. `MissionState` updates the count and notifies `MissionCounterUI`.
4. At 3/3, `MissionState` raises `AllDebrisCollected`.
5. `AirlockController` opens the north airlock and enables its reach trigger.
6. The trigger raises `AirlockReached`; `PlayerController` stops the Rigidbody.
7. `WinPopupUI` confirms the 3/3 count, reveals the completion panel, hides the astronaut visual, and emits the confetti/explosion celebration. Restart or R reloads the scene.

## Key Files

| File | Role |
|------|------|
| `Assets/Scripts/PlayerController.cs` | Car-like movement and airlock stop |
| `Assets/Scripts/ChaseCamera.cs` | Detached smooth camera |
| `Assets/Scripts/FloatAndSpin.cs` | Astronaut visual float |
| `Assets/Scripts/DebrisPickup.cs` | Trigger collection |
| `Assets/Scripts/DebrisSpin.cs` | Debris visual spin and bob |
| `Assets/Scripts/MissionState.cs` | Sole count owner and events |
| `Assets/Scripts/MissionCounterUI.cs` | Screen counter |
| `Assets/Scripts/AirlockController.cs` | Airlock swap and reached event |
| `Assets/Scripts/WinPopupUI.cs` | Completion panel, scene restart, and valid-win celebration |
| `Assets/Scenes/SampleScene.unity` | Arena and object wiring |

## Edge Cases

- No key input produces no forward or reverse velocity.
- Reverse uses a lower speed than forward.
- Turning works with or without forward/reverse input.
- The completion panel stays hidden until the astronaut reaches the open airlock at 3/3.
- Confetti and the bot explosion occur only after the astronaut reaches the open airlock at 3/3.
- Restarting reloads the scene, restoring pickups, the 0/3 count, and closed airlock.
- Camera movement is separate from astronaut visual float.
- The camera has no collider, Rigidbody, or raycasts.
