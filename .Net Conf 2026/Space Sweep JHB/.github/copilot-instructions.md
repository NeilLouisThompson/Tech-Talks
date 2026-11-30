# Space Sweep - GitHub Copilot Instructions

## Prerequisites — Always Load Project Context

Before any planning, discovery, or implementation work, read `memorybank/project-context.md` in full. It is the authoritative source for the planned stack, coding conventions, testing, and constraints.

## D5 Agentic Workflow

All development tasks must follow the phases below in order.

> **Critical:** Do not write application code before the user approves the implementation plan. Stop at every approval or human-verification checkpoint. Never skip task tracking.

### StartTask Command

When the user says `StartTask TASK-XXXX` or similar:

1. Ask for the ticket details if they are not provided.
2. Define the goal, constraints, and Definition of Done with the user.
3. Create `memorybank/activeTasks/TASK-XXXX.md` from the task template below.
4. Add or update the ticket in `memorybank/ticket-progress.md` with status `🔍 Discovery`.
5. Complete each D5 phase in order.

### ReviewTasks Command

When the user says `ReviewTasks` or similar:

1. Read `memorybank/ticket-progress.md`.
2. For each ticket not marked `✅ Done`, read its task file if one exists. A `🗂️ Backlog` ticket has not started.
3. Show a table with ticket, title, status, and next step or blocker.
4. Ask which task to resume, update, or close.
5. Resume from that task's current phase.

### 1. Define — Goal, Constraints, and Definition of Done

- Capture the ticket ID (`TASK-XXXX`), goal, constraints, and measurable acceptance criteria.
- Record them in the task file.
- Set `memorybank/ticket-progress.md` to `🔍 Discovery`.

### 2. Discover

- Read `memorybank/project-context.md` and `memorybank/project-brief.md`.
- Read relevant docs in `memorybank/components/`.
- Trace relevant code, assets, settings, tests, and data flow.
- Use official documentation for external research when needed. Do not install packages unless the user approves a change to the no-new-packages constraint.
- Update the task file progressively with findings, affected files, root cause or feature area, and a draft plan.
- Set ticket status to `📋 Awaiting Approval`.
- Do not edit application code during Discover.

### 3. Deliver — The Smallest Possible Change

#### PLAN

- Document the smallest coherent change set in the task file.
- **Stop and present the plan. Wait for explicit user approval before implementing.**

#### IMPLEMENT

- Set ticket status to `🚧 In Progress`.
- Implement one planned change at a time.
- After each change, run the smallest relevant build or test.
- Fix failures before continuing. Stop if progress stalls twice on one item or scope must change; ask the user.
- Do not add scripts, packages, or architecture beyond the approved plan and project brief.

#### REVIEW

- Set ticket status to `🔎 In Review`.
- Review the full task diff against the plan and Definition of Done.
- Check correctness, edge cases, project rules, tests, and hygiene.
- Record findings in the task file. Fix blocking findings, then rerun relevant checks.
- Do not apply non-blocking suggestions without approval.

### 4. Demonstrate — Verify the Change

- Set ticket status to `🧪 Testing`.
- Run relevant tests and builds; record actual output in the task file.
- Do not claim Unity behavior works unless it was verified in Unity.
- **Stop and present results. Ask the user to verify manually. Do not proceed until they confirm.**
- If the user reports a problem, fix it and repeat the relevant checks.

### 5. Document — Prepare the Change for Review

- Set ticket status to `📝 Documenting`.
- Summarize changes in the task file.
- Check whether the task affects `features.md`, `architecture.md`, `integrations.md`, `setup.md`, `project-brief.md`, `components/`, or `project-context.md`. Update relevant docs and record `N/A` for unaffected docs.
- Keep project documentation aligned with the actual code and the confirmed brief.
- Log unrelated ad-hoc changes in `memorybank/changelog.md`.
- Set the ticket to `✅ Done` and move its task file to `memorybank/completedTasks/`.

## Task Tracking File Template

Create `memorybank/activeTasks/TASK-XXXX.md`:

```markdown
# TASK-XXXX: [Title]

## Define
- **Goal**:
- **Constraints**:
- **Definition of Done**:

## Discover
### Findings
### Affected Files
| File | Role | Notes |
|------|------|-------|
### Root Cause / Area of Change
### External Research
- Relevant docs/updates:
- Package updates available:
### Discovery Summary

## Deliver
### Implementation Plan
- [ ] Change 1
### Approval
- **Status**: ⏳ Awaiting approval / ✅ Approved / ❌ Rejected
- **Approved by**:
- **Notes**:
### Changes Made
### Review
- **Reviewer**:
- **Iterations**:
| # | Severity | Finding | File | Resolution |
|---|----------|---------|------|------------|

## Demonstrate
### Test Results
- Build:
- Tests:
- Output:
### Human Verification
- **Status**: ⏳ Awaiting / ✅ Confirmed / 🔄 Iteration needed
- **Feedback**:

## Document
- **Summary**:
- **Documentation Updated**:
```
