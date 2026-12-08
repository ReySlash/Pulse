# Mutation testing

Mutation testing is a local, on-demand review tool for evaluating whether AI-written tests detect meaningful behavioral regressions. It is not a CI check, pull-request gate, coverage target, or replacement for unit, integration, and end-to-end testing.

## On-demand command

From the repository root, install or restore the pinned local tool and run the Projects mutation scope with:

```bash
./scripts/run-mutation-tests.sh
```

The command targets `apps/api/src/Modules/Projects/Domain` and `apps/api/src/Modules/Projects/Application`. Reports are written under `artifacts/mutation/projects`, which is a local review artifact and should not be committed unless a specific review requires it.

Additional Stryker.NET options can be passed through the wrapper. For example:

```bash
./scripts/run-mutation-tests.sh --verbosity trace --log-to-file
```

The first run establishes a baseline score and records surviving mutants. No mutation-score threshold is enforced.

## Contract-first review workflow

The failure-modes catalog is the source of truth for test generation and production changes. Use the following sequence during an AI-assisted review:

1. Review the source/module and enumerate potential failure modes under boundary conditions, equivalence classes, null or empty values, and business contract violations. Record the current behavior, expected contract, risk, and whether the contract is confirmed or pending.
2. Generate or update tests only for failure modes marked `Confirmed`. Do not modify production code in this step. Each generated test identifies its failure-mode ID and uses Arrange, Act, and Assert sections.
3. If confirmed-contract tests fail, change production code only when the failing test is aligned with a confirmed contract. Make the smallest production change required.
4. Review every surviving mutant and classify it as exactly one of `Actionable`, `Equivalent`, `Non-actionable`, or `Pending decision`.
5. Add tests only for previously `Actionable` mutants supported by a confirmed contract or an established observable rule. Leave equivalent, non-actionable, and decision-dependent mutants alive unless the contract changes.

The initial catalog is [Projects failure modes](../modules/Projects/failure-modes.md). Pending decisions must not be converted into tests or production behavior by inference.

## Scope and exclusions

The initial scope intentionally excludes persistence models and configurations, migrations, infrastructure adapters, controllers, generated files, and unrelated modules. Those layers remain covered by their applicable unit, integration, or API tests.

The normal backend test command remains required independently of mutation testing:

```bash
dotnet test apps/api.tests/api.tests.csproj --configuration Release
```
