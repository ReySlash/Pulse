# Development and deployment workflow

This workflow defines how Pulse changes move from implementation to production. The initial repository CI workflow is in place and will grow as application source and test projects are added.

## Branches

- `main` is the production branch. It contains only changes that have passed review and the required CI checks on `preview`.
- `preview` is the shared review and integration branch. It is the branch used to validate the combined application before production promotion.
- Feature branches are short-lived branches created from `preview`. Use a descriptive name such as `feature/authentication` (or `authentication` when the repository convention requires the shorter form).

Do not develop directly on `main` or `preview`. Keep feature branches focused on one feature, fix, or documentation change.

## Preview branch rules

Protect `preview`, but keep it less restrictive than `main` because it is the integration branch:

- Require pull requests before merging.
- Require conversation resolution before merging.
- Require the repository validation, backend, and frontend application CI status checks; add unit-test and integration-test checks as those projects are added.
- Require one approval when an independent reviewer is available; otherwise add this requirement when the review process has a second collaborator.
- Require the branch to be up to date before merging when that option is available.
- Do not allow force pushes or branch deletion.
- Do not require a production deployment to succeed before merging into `preview`.

The first commit on `preview` establishes the branch baseline. The current baseline is commit `772fc88`, which contains the agent collaboration rules and planning brief. After that, feature branches should be created from the latest `preview` commit.

## Promotion flow

1. Create a feature branch from the latest `preview`.
2. Implement the change and add or update the relevant tests and documentation.
3. Push the feature branch and open a pull request into `preview`.
4. Review the pull request and wait for all required CI checks to pass. The current CI validates repository files, Markdown links, whitespace, the frontend lint/build, and the backend restore/build; it will be extended with unit and integration tests and deployment-artifact validation.
5. Merge the approved pull request into `preview`.
6. Validate the integrated change using the preview environment. The `preview` branch deploys only the frontend to a Vercel preview URL; there is no preview API or database, so preview frontend traffic uses the configured production API and production authentication controls.
7. When the integrated change is acceptable, open a pull request from `preview` into `main`.
8. Require review and a clean CI run again, then merge the pull request into `main`.
9. Deploy the `main` commit using the production deployment procedure: publish the frontend to Vercel, deploy the API and PostgreSQL Compose stack to the new VPS, and route the API through the old VPS Nginx ingress. Verify the health checks and release smoke test.
10. Delete the feature branch after its pull request has merged, both locally and on GitHub. Keep `main` and `preview` as long-lived branches.

## Pull request rules

- The source branch must be up to date with its target before merge.
- Required checks must pass; do not merge by bypassing CI.
- A pull request should describe the user or operational outcome, testing performed, deployment impact, and any migration or rollback considerations.
- Changes to approved product scope, data handling, security behavior, or deployment architecture must update the affected documentation and decision log in the same pull request.
- Keep the `preview` to `main` pull request focused on the reviewed integrated state; do not add unrelated feature work directly to it.

## Release and rollback

- The commit merged to `main` is the release candidate and the source of truth for production deployment.
- Record the deployed commit in the deployment notes or release record once the production deployment procedure exists.
- If production verification fails, stop the rollout, follow the documented rollback procedure, and open a follow-up fix branch from the appropriate current branch. Do not rewrite shared branch history.

## Current repository state

The repository currently contains the product, architecture, quality, MVP planning documentation, agent instructions, the React/Vite frontend, the ASP.NET Core API foundation, Docker Compose configuration, health checks, and repository/application CI. M1 deployment is verified: `preview` produces frontend-only Vercel previews, `main` serves the production Vercel frontend and deploys the API/PostgreSQL stack to the new VPS behind the old VPS Nginx ingress. Branch-protection verification and the full operational runbook remain follow-up work.
