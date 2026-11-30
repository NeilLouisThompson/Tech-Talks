---
date: '2026-11-24'
sections_completed:
  - Technology Stack & Versions
  - Testing Rules
  - Code Quality & Style Rules
status: 'implemented'
---

# Project Context for AI Agents

_This file contains the planned rules that agents must follow. It is based on the confirmed project brief, not on completed gameplay code._

## Technology Stack & Versions

- Unity 6.3.19f1.
- C# scripts in a Unity 3D project.
- Universal Render Pipeline 17.3.0.
- Existing Input System 1.19.0. Do not install packages.
- Existing Unity UI package 2.0.0 is available for the counter.

## Critical Implementation Rules

### Language-Specific Rules

- Keep scripts small and readable. Each script has one job.
- Use C# events or serialized references for communication.
- Do not search the scene for other scripts at runtime.
- Only `MissionState` owns the debris count.

### Framework-Specific Rules

- Preserve the template's Unity version and URP.
- `PlayerController` sets Rigidbody velocity in `FixedUpdate`; the root has no gravity and permits only turning rotation.
- Animate visual children, never the player Rigidbody root.
- Move the separate chase camera in `LateUpdate`. Do not add a camera collider, Rigidbody, raycasts, or collision logic.
- Do not use Animator or Timeline.
- Do not add scripts beyond the approved architecture list without asking.

### Testing Rules

- Verify the requested behavior in Unity before claiming it works.
- Check compilation and the smallest relevant tests after changes.
- The brief does not define automated test coverage or a CI system.

### Code Quality & Style Rules

- Use the existing Input System and package set.
- Do not stretch models non-uniformly or create replacement assets.
- Keep responsibilities and event ownership as specified in `project-brief.md`.
- Keep the world stationary; only the astronaut moves.

### Development Workflow Rules

- Follow the D5 workflow in `.github/copilot-instructions.md`.
- Do not implement before the user approves the task plan.
- Stop for human verification before marking a task complete.

### Critical "Don't-Miss" Rules

- Keep the camera independent of the astronaut visual bob.
- Pickup scripts notify `MissionState`; they do not hold or change the count themselves.
- `WinPopupUI` displays completion only after `AirlockReached` and a 3/3 mission count; it does not own or change the count.
- Restarting reloads the active scene to reset mission state and airlock visuals.
- Resolve the wall/airlock dimension conflict before laying out the perimeter.

---

## Usage Guidelines

**For AI agents:** Read this file before implementation. Prefer these project rules over generic practices.

**For humans maintaining this file:** Keep it lean and update it from the real project after scaffolding is complete.

Last Updated: 2026-11-24
