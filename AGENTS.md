# Agent instructions for Pulse

These instructions apply to coding, documentation, research, review, testing, and release work in Pulse.

## Communication

- Give short, precise answers and progress updates.
- Lead with the outcome; include only the detail needed to make a decision.
- State assumptions, scope, validation, blockers, and risks clearly.
- Ask before making an uncertain product, security, data, public-interface, infrastructure, or workflow decision.
- After each implementation increment, explain what changed, show the relevant diff, report actual validation results, and stop for owner review.

## Before starting work

- Read `README.md`, this file, and the relevant documents under `docs/product/`.
- Inspect the current branch, worktree status, recent commits, and relevant files.
- Preserve unrelated user changes.
- Work only within the requested scope and confirmed product direction.

## Product and architecture

- Use GitHub Issues as the source of truth for user stories and acceptance criteria.
- Work incrementally through small, independently testable vertical slices.
- Prefer minimal APIs and the simplest design that satisfies confirmed requirements.
- Let architecture evolve from demonstrated need; do not add layers, abstractions, patterns, or infrastructure for hypothetical future use.
- Do not recreate the archived implementation by default.
- Keep product documentation non-technical and concise. Do not create large specifications or duplicate issue requirements in Markdown.

## Development workflow

Use the following cycle:

```text
/backlog -> /story -> optional /failure-modes -> /pair -> optional /mutation-review -> review and delivery
```

- `/backlog` organizes small vertical user stories without acceptance criteria or implementation details.
- `/story` refines one story and waits for owner approval.
- `/failure-modes` analyzes one small behavior without changing files.
- `/pair` implements one approved story through small test-driven cycles and never commits.
- `/mutation-review` analyzes surviving mutants without changing files.
- Do not independently execute an entire story.
- Stop when a decision is needed, a test fails unexpectedly, or the owner needs to review the increment.

## Git and delivery

- Do not create or switch branches without owner approval for the branch and starting point.
- Do not develop directly on `main` or `preview`.
- Keep feature branches focused and short-lived.
- Do not commit or push unless the owner explicitly requests it in the current task.
- Before a commit, summarize the exact files and changes, verify the branch, and run relevant validation.
- Never force-push, rewrite shared history, bypass branch protection, or delete branches without explicit approval.
- Do not claim a commit, push, merge, or deployment succeeded without confirmed command output.

## Validation

- Run the most relevant available build, test, lint, formatting, documentation, and deployment checks for the change.
- Report passing, failing, skipped, unavailable, and blocked checks separately.
- Never claim tests passed when they were not run or their result is unknown.
- If a check fails, attempt a safe in-scope fix and rerun it; report remaining failures.

## Safety and secrets

- Never expose, copy, or commit secrets, credentials, tokens, or private data.
- Ask before changing security or data behavior.
- Destructive or hard-to-reverse actions require explicit confirmation, including deleting files or data, rewriting history, force-pushing, deleting shared branches, changing production infrastructure, rotating secrets, and sending external messages.
- Prefer narrow, reversible operations. If the target or consequence is unclear, stop and ask.

## Production boundaries

- Treat `main` as the production source of truth.
- Do not deploy, change production configuration, alter runtime secrets, or modify live data without explicit authorization.
- Report deployment impact, migrations, rollback considerations, health checks, and unavailable operational checks in the handoff.

## Handoff

Finish work with:

- outcome and remaining work;
- changed files;
- validation and results;
- commit and push status; and
- known risks, blockers, and recommended next action.

## Approved backlog context

Pulse is a private, single-owner operations dashboard for production applications, beginning with Kinetiq. The MVP covers availability, request performance, and exceptions; GitHub Issues are the source of truth for the approved story stack.

Expensive product decisions identified during backlog discovery include owner account provisioning and recovery, telemetry and ingestion-key contracts, metric aggregation and time ranges, availability-incident thresholds, raw-data retention, and exception-detail navigation.

Current story stack:

- [#17](https://github.com/ReySlash/Pulse/issues/17) through [#25](https://github.com/ReySlash/Pulse/issues/25), in numeric order.
