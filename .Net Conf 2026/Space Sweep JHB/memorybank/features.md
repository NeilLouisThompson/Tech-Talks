# Features

## Active Features

| Feature | Description | Status |
|---------|-------------|--------|
| Arena | 10×10 tiled floor, perimeter walls, north airlock | ✅ Implemented |
| Astronaut driving | W/S forward and reverse; A/D steering and turning in place | ✅ Implemented |
| Chase camera | Separate, smooth follow camera with no collision or bob | ✅ Implemented |
| Visual motion | Astronaut float; individual debris spin and bob | ✅ Implemented |
| Debris collection | Three trigger pickups disappear when collected | ✅ Implemented |
| Mission counter | Display 0/3 through 3/3; `MissionState` owns count | ✅ Implemented |
| Airlock progression | Open at 3/3; reaching it stops the astronaut and raises an event | ✅ Implemented |
| Win popup | Show "Mission Complete" and the 3/3 result after reaching the open airlock; Restart and R reload the scene | ✅ Implemented |
| Win celebration | At a valid 3/3 win, hide the astronaut visual and emit intense confetti and explosion particle bursts | ✅ Implemented |
