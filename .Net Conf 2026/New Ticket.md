StartTask TASK-008

# Winning screen

## Goal
Show a "Mission Complete" screen when the astronaut reaches the open airlock.

## Requirements
- Shows only after all 3 debris items are collected
  and the astronaut reaches the open airlock
- Title: "Mission Complete"
- Shows the result: "Code debris collected: 3/3"
- Restart button reloads the scene (R key also works)
- Astronaut movement stops while the screen is visible
- Style: soft, toy-like, purple / magenta / sky blue, matching the game
- Use the UI system already in the project. No new packages.

## Don't change
Movement, camera, arena, walls or counter.

## Done when I can verify in Unity
- [ ] Before 3/3: reaching the airlock shows no screen
- [ ] At 3/3: reaching the open airlock shows "Mission Complete"
- [ ] The screen shows 3/3
- [ ] W, A, S and D don't move the astronaut while it's visible
- [ ] Restart (button or R) resets the game to 0/3 with a closed airlock

Don't claim anything works unless it was verified.