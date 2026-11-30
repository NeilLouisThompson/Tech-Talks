# Architecture

## Project Structure

Planned for one Unity scene in the supplied URP project:

- Arena: one floor plane, edge walls, airlocks, and four corner caps.
- Player: Rigidbody root with a visual child.
- Camera: separate chase-camera object.
- Mission: one `MissionState` object, three debris pickups, a counter UI, and a completion popup.
- Airlock: closed and open models controlled by `AirlockController`.

## Key Modules

| Module | Responsibility |
|--------|----------------|
| `PlayerController` | Read input, set Rigidbody velocity, stop on `AirlockReached` |
| `FloatAndSpin` | Animate only the astronaut visual child |
| `ChaseCamera` | Smoothly follow player position and turn in `LateUpdate` |
| `DebrisPickup` | Trigger collection, notify `MissionState`, disable itself |
| `DebrisSpin` | Spin and bob one debris visual |
| `MissionState` | Own the sole debris count and raise `AllDebrisCollected` |
| `MissionCounterUI` | Display the count from `MissionState` |
| `AirlockController` | Swap airlock models and raise `AirlockReached` |
| `WinPopupUI` | Show the completion UI after `AirlockReached` at 3/3; hide the astronaut visual and emit confetti/explosion effects; reload the active scene from Restart or R |

## Data Flow

Input System actions drive `PlayerController`, which sets the astronaut Rigidbody velocity. `DebrisPickup` notifies `MissionState`; the state updates `MissionCounterUI` and raises `AllDebrisCollected` at 3/3. `AirlockController` swaps models, then raises `AirlockReached` when the open-airlock trigger is reached. `PlayerController` listens and stops. Visual animation scripts affect only their visual transforms.

`WinPopupUI` listens to `AirlockReached`, checks that `MissionState` is at 3/3, then reveals the completion panel and triggers its win-only celebration: hide the astronaut visual and emit runtime confetti and explosion particle bursts. Its Restart button and R key reload the active scene, resetting the runtime mission count and closed-airlock state.

Mission data is runtime-only. Scripts communicate through C# events or serialized references; runtime scene searches are not allowed.

## Planned Scene Constraints

- The astronaut root starts at (0, 0, 0), facing +Z.
- The floor is 10×10 units at (0, 0, 0), with texture tiling 5×5.
- The camera is not a child of the player and has no collider, Rigidbody, or raycasts.
- Perimeter layout is blocked pending a decision on the source model dimensions.
