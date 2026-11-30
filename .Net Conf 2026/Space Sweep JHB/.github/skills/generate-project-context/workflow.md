# Generate Project Context Workflow

This skill creates or updates `memorybank/project-context.md`, a concise rules document for agents.

## Initialization

1. Find the project root from the current workspace or Git root.
2. Use `memorybank/project-context.md` as the default output path.
3. If context already exists, ask whether to update it or start fresh.
4. If `memorybank/project-brief.md` exists and little or no gameplay code exists, use brief mode. Use its confirmed decisions and official documentation for version-specific rules. Set `status: 'from_brief'`.
5. After real code exists, run this workflow again. Replace brief-based rules with rules from the code and report any differences.
6. Set the current date and begin discovery.

## Step-execution Rules

- Complete one step at a time.
- Stop at each checkpoint and wait for user input.
- Capture only rules that agents might otherwise get wrong.

## Step 1 — Discover

Scan:

1. Stack signals: Unity version, packages, and runtimes.
2. Configuration: project settings, build settings, tests, and CI.
3. Source tree: scripts, naming, and architecture.
4. Existing agent rules and memorybank documents.

Present the findings to the user.

### Checkpoint

Wait for confirmation before drafting rules.

## Step 2 — Generate Rules

For each category, draft 3–8 concise rules, present them, and wait for approval before saving:

1. Technology Stack & Versions.
2. Language-Specific Rules.
3. Framework-Specific Rules.
4. Testing Rules.
5. Code Quality & Style Rules.
6. Development Workflow Rules.
7. Critical "Don't-Miss" Rules.

## Step 3 — Finalize

- Remove duplicates, vague statements, and contradictions.
- Use direct, imperative wording.
- Add the usage footer and update the date.
- Show the final summary to the user.
