# Space Sweep: Project Brief

## Setup
- Mode: NEW project.
- This folder contains a Unity 3D starter template. The game does not exist yet.
- This brief is the project spec.
- First, only check the template, assets, scene and MCP connection. Do not create a new project at this step.
- Keep the template's Unity version and render pipeline.
- Do not install new packages.
- Write C# that compiles in the template's Unity version.

## Step 1: List the assets
List what you find in Assets/GameAssets/, including each model's size. If anything is missing or different from this list, ask me. Do not create replacements.

| Asset | Expected |
|---|---|
| Astronaut | Two .NET bots on a rocket. Name it "astronaut". |
| Code debris | 3 items: data cube, memory chip, code crystal |
| Airlock | 2 models: closed and open, same size |
| Wall | 1 modular wall segment, 2 units long |
| Floor | 1 seamless texture. One tile = 2×2 panels |

## Arena
- Floor: one plane, 10×10 units, centred at (0, 0, 0).
- Tile the floor texture 5×5 so the panels line up. No stretching, no seams.
- Arena edges are at x = ±5 and z = ±5.

## Walls and airlock
- Place the walls along all four edges of the arena, so they fill each edge from corner to corner.
- Each wall and the airlock is 2 units long along the edge and 0.5 units thick, centred on the edge line.
- Scale uniformly. Do not stretch. If heights don't match, tell me.
- The airlock sits in the middle of the north edge. Every other edge position is filled with walls.
- Corners: add one 0.5 × 0.5 corner cap at each of the 4 arena corners. The corner caps are the only extra pieces.
- Put all walls, the airlock and the corner caps under one parent called "Walls".
- Use box colliders on all of them.

## Start and placement
- The astronaut starts at the centre of the map, facing north (+Z).
- Debris: 3 items, each at the centre of a different tile.
- Debris must not be on the centre tile or on the tile just inside the airlock.
- Astronaut: about 1.5 units long.
- Debris: about 0.5 to 0.8 units.

## Look
- Background: deep navy to purple, set as the camera's background colour. No skybox needed.
- Flat ambient light, not from the sky, so the dark background doesn't tint the scene. Keep a bright directional light.
- Style: soft and toy-like, in purple, magenta and sky blue.

## Controls (drive like a car)
- W: forward, in the direction the nose points.
- S: reverse, slower than forward.
- A / D: turn left / right.
- Turning on the spot is allowed.
- Steer while moving (W+A, W+D).
- No key pressed: stop.
- The astronaut moves. The world never moves to fake motion.
- The nose always points the way it drives. If the model faces the wrong way, rotate it inside a parent object.
- Use a Rigidbody on the astronaut root: no gravity, rotation locked except turning, high drag, velocity set from input in FixedUpdate. Walls stop it.
- Use the input system the template already uses. Tell me which one you chose.

## Camera (chase cam)
- Behind and slightly above the astronaut, looking ahead.
- Follows the astronaut's position and turns with it. Turning only, no tilt or roll.
- Smooth, with a slight delay.
- Not a child of the astronaut. A separate script moves it in LateUpdate.
- Passes through walls. No collider, no Rigidbody, no raycasts.
- Does not bob with the astronaut's float.

## Gameplay
1. Collect 3 debris items. Each has a trigger collider. The astronaut triggers the pickup. Each disappears when collected.
2. Counter on screen: 0/3, 1/3, 2/3, 3/3.
3. At 3/3, swap the closed airlock for the open one.
4. Reaching the open airlock stops the astronaut. The completion popup comes in a later ticket.

## Architecture
Each script has one job. Do not merge them. Do not add scripts beyond this list without asking me first.

- **PlayerController** (astronaut root): reads input and sets Rigidbody velocity in FixedUpdate. Listens for AirlockReached and stops. It does not touch the camera, the counter or the airlock.
- **FloatAndSpin** (astronaut visual child): the float animation only. It never touches the Rigidbody root.
- **ChaseCamera**: moves in LateUpdate and follows the astronaut's position and turn. Not a child of the astronaut. No collider.
- **DebrisPickup** (each debris item): a trigger. On pickup it tells MissionState, then disables itself. It does not count and does not open anything.
- **DebrisSpin** (each debris item's visual child): the slow spin and bob, with its own timing.
- **MissionState** (one object in the scene): owns the count from 0/3 to 3/3. At 3/3 it raises one event: AllDebrisCollected. No other script holds the count.
- **MissionCounterUI**: shows the count on screen. It listens to MissionState and does not change the count.
- **AirlockController**: listens for AllDebrisCollected and swaps the closed airlock for the open one. Optional soft pulse when it opens. When the astronaut reaches the open airlock, it raises AirlockReached.
- **WinPopup** (later ticket): listens to AirlockReached. It changes no other script.

Rules:
- Scripts talk through C# events or serialized references. Do not search the scene for other scripts at runtime.
- Only MissionState holds the debris count.
- A new feature is a new script that listens to an existing event. Changing an existing script needs a reason I have named.

## Animation (script-based, subtle)
- Astronaut: gentle float, also while moving. Animate the visual child object, never the Rigidbody root.
- Debris: slow spin and bob, each with its own timing.
- Airlock (optional): soft pulse when it opens.
- No Animator, no Timeline. Triggers still work.

## Inspector settings
Expose these as serialized fields: forward speed, reverse speed, turn speed, camera distance, camera height, camera follow speed, camera turn speed, float speed and height, spin speed.

## Out of scope
Completion popup (separate ticket, see Architecture), camera collision, mouse camera, jumping, drifting physics, levels, enemies, sound, menus, save data.

## Code
Small, simple and easy to read.

## Done when I can check it in Unity

**Layout**
- [ ] Floor: one 10×10 plane at (0, 0, 0), tiled 5×5, no seams
- [ ] Walls and airlock fill all four edges, all 2 units long, all lined up with the tiles
- [ ] 4 corner caps, no gap at any outer corner
- [ ] Astronaut about 1.5 units long, debris smaller

**Controls**
- [ ] W, S, A and D work, including turning while standing still
- [ ] W+A and W+D steer in curves
- [ ] No key pressed: the astronaut stops
- [ ] The nose always points where it drives

**Camera**
- [ ] Stays behind the astronaut and turns smoothly, no tilt
- [ ] Passes through walls with no stutter, snapping or jumping
- [ ] Does not bob with the float

**World**
- [ ] In Scene view, only the astronaut moves
- [ ] Walls stop the astronaut, including at the corners
- [ ] Astronaut starts at the centre of the map, facing north

**Architecture**
- [ ] Each script does only the job listed above
- [ ] Only MissionState holds the debris count
- [ ] Debris and airlock logic work without the camera or the UI knowing about them

**Gameplay**
- [ ] Each debris item disappears; the counter goes 1/3, 2/3, 3/3
- [ ] At 3/3 the airlock opens
- [ ] Reaching the open airlock stops the astronaut
- [ ] Float, spin and bob run the whole time

Do not claim anything works unless it was verified in Unity.
