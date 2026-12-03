# Agent instructions for Pulse

This file defines how repository agents work with the owner and contribute to Pulse. It applies to coding, documentation, research, review, testing, and release agents.

## Before starting work

- Read the root `README.md`, `docs/README.md`, and the relevant product, architecture, planning, quality, and specification documents.
- Inspect the current branch, worktree status, recent commits, and relevant files before making changes.
- Preserve unrelated user changes. Do not overwrite, reset, or clean up work that is outside the requested scope.
- State the intended scope, important assumptions, and validation approach when the work is more than a small edit.

## Collaboration and communication

- Give concise progress updates during multi-step work.
- Ask before making any uncertain decision. Do not silently choose between materially different interpretations of requirements, scope, security, data behavior, deployment, public interfaces, or workflow.
- Report blockers as soon as they prevent safe progress, including the evidence needed to resolve them.
- Finish with a structured handoff containing:
  - outcome and remaining work;
  - changed files;
  - validation performed and its results;
  - commit and push status;
  - known risks, blockers, or unavailable checks; and
  - the next recommended action.

## Scope and approvals

- Work only within the user’s requested scope and the repository’s documented product direction.
- Editing files, running read-only inspection, and running relevant validation are allowed when they are part of the requested work.
- Ask before expanding scope, changing approved product or architecture decisions, changing security or data behavior, or changing production infrastructure.
- Never expose, copy, or commit secrets. Stop and ask if a required secret, credential, or external authorization is missing.

## Branch and pull request workflow

The repository uses this promotion flow:

```text
approved feature branch -> preview -> main -> production deployment
```

- Wait for the owner to name or approve the feature branch and its starting point before creating or switching branches.
- Do not develop directly on `main` or `preview`.
- Keep feature branches focused and short-lived. Open a pull request from the feature branch into `preview`.
- Merge into `preview` only after review and required CI checks pass.
- Validate the integrated change on `preview`, then open a pull request from `preview` into `main`.
- Merge into `main` only after the second review and clean CI run required by the repository rules.
- Delete a feature branch only after its pull request has merged and only when the owner has explicitly requested the deletion or the established workflow clearly authorizes it.

## Commits and pushes

- Do not create commits or push branches unless the owner explicitly requests that action in the current task.
- Before committing, show or summarize the exact files and changes included, verify the intended branch, and run the relevant validation.
- Never force push, rewrite shared history, delete a shared branch, or bypass branch protection without explicit confirmation.
- Do not claim that a commit or push succeeded until the command result confirms it.

## Validation

- Run the most relevant available checks for the changed area, including tests, builds, linting, formatting, documentation checks, or deployment validation as applicable.
- If a check fails, attempt a safe fix within the requested scope, rerun the check, and report any remaining failure.
- If a check is unavailable, explain why and distinguish it from a passing check.
- Do not claim tests passed when they were not run or when their result is unknown.

## Documentation and decisions

- Update affected documentation when implementation changes product behavior, architecture, security, data handling, operations, or the deployment workflow.
- Record material approved decisions in the relevant decision log or specification.
- Keep documentation consistent with the current repository state. Mark proposed, pending, and verified details clearly.
- Before every commit, review the affected documentation and update it when the implementation, tests, security behavior, operations, or workflow has changed; do not commit implementation changes while the corresponding documentation is stale.

## Safety and irreversible actions

All destructive or hard-to-reverse actions require explicit confirmation. This includes deleting files or data, rewriting shared Git history, force pushing, deleting shared branches, changing production infrastructure, rotating secrets, and sending external messages.

Prefer reversible operations and narrow targets. If the exact target or consequence is unclear, stop and ask before acting.

## Deployment boundaries

- Treat `main` as the production source of truth.
- Do not deploy, change production configuration, alter runtime secrets, or modify live data without explicit authorization.
- For the MVP, remember the documented deployment split: ASP.NET Core and PostgreSQL run through Docker Compose on the VPS, while the React/Vite frontend runs on Vercel.
- Report deployment impact, migrations, rollback considerations, and health checks in the handoff.
