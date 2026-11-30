# Space Sweep

Space Sweep is a planned, small 3D arena game about driving an astronaut to collect three pieces of code debris and reach an airlock. The project uses the supplied Unity starter template and assets; gameplay implementation is not part of this harness setup.

## Planned Tech Stack

- Unity 6.3.19f1
- Universal Render Pipeline 17.3.0
- C# and the existing Unity Input System 1.19.0
- No new packages

## Development Workflow (D5)

All development follows the D5 agentic workflow with continuous progress tracking.

| Command | Description |
|---------|-------------|
| `StartTask TASK-XXXX` | Start a new task through the D5 phases |
| `ReviewTasks` | Review incomplete tasks and resume where you left off |

### Agent Configuration

| File | Purpose |
|------|---------|
| `.github/copilot-instructions.md` | D5 workflow, task tracking, and phase gates |
| `agents.md` | Behavioral guidelines for agents |
| `memorybank/project-context.md` | Planned stack, coding rules, and constraints |
| `.github/skills/` | Agent skills, including `generate-project-context` |

### Documentation (Memory Bank)

| File | Contents |
|------|----------|
| `memorybank/project-brief.md` | Original scope, decisions, and open questions |
| `memorybank/architecture.md` | Planned scene structure, modules, and data flow |
| `memorybank/features.md` | Planned gameplay features |
| `memorybank/integrations.md` | External services and APIs |
| `memorybank/setup.md` | Local development setup |
| `memorybank/project-context.md` | Rules for AI agents |
| `memorybank/ticket-progress.md` | Status tracker for tickets |
| `memorybank/changelog.md` | Ad-hoc changes outside task files |
| `memorybank/components/` | Per-feature documentation |

### Component Documentation

| File | Purpose |
|------|---------|
| `memorybank/components/_index.md` | Component documentation guide and template |
