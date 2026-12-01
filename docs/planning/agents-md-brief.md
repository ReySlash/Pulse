# AGENTS.md collaboration contract

Define a repository-level `AGENTS.md` that tells future agents how to work with the owner and contribute safely to Pulse. The file should make collaboration predictable while preserving the project’s approved branch, review, testing, and deployment workflow.

## In scope

- All repository agents, including coding, documentation, research, review, testing, and release agents.
- How agents should communicate progress, assumptions, blockers, and completion.
- How agents should inspect project context before changing code or documentation.
- How agents should use feature branches, `preview`, pull requests, CI, and `main`.
- When agents may edit files, request confirmation, commit changes, and push branches.
- Minimum expectations for testing, documentation, security, and deployment changes.
- How agents should handle unrelated worktree changes and avoid destructive actions.

## Open questions

None.

## Decisions

- Agents may commit and push only when the user explicitly requests those actions. Preparing or editing files does not authorize a commit or push.
- Agents should provide concise progress updates during multi-step work and finish with a structured handoff covering the outcome, changed files, validation performed, commit and push status, blockers, and the next action.
- Agents should wait for the user to name or approve the feature branch and starting point before creating or switching branches.
- Agents should pause before any uncertain decision rather than silently choosing among materially different interpretations.
- Agents should attempt safe fixes for validation failures within the requested scope, rerun the relevant checks, and report remaining failures or unavailable checks in the handoff.
- All destructive or hard-to-reverse actions require explicit confirmation. This includes deleting data or files, rewriting shared Git history, force pushing, changing production infrastructure, rotating secrets, and sending external messages.

## Planned AGENTS.md structure

- Purpose and repository context.
- Required context inspection before work begins.
- Communication expectations and structured handoff format.
- Scope, assumptions, uncertainty, and clarification rules.
- Branch and pull request workflow for feature branches, `preview`, and `main`.
- Commit and push authorization.
- Validation, safe fixes, and reporting of unavailable checks.
- Documentation, security, secrets, and deployment boundaries.
- Worktree hygiene and explicit confirmation for destructive actions.

## Result

The approved contract is implemented in the repository root as [`AGENTS.md`](../../AGENTS.md).
