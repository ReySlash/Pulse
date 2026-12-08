# Projects mutation contract decisions

Resolve the remaining contract decisions identified during mutation analysis of the Projects module. The outcome will make the two key-prefix boundary mutants eligible for confirmed-contract test coverage and keep the failure-mode catalog, mutation report, and test-writing workflow consistent.

## In scope

- Confirm the approved credential key-prefix length range of 1–64 characters, inclusive.
- Record the decision in the Projects failure-mode catalog and mutation-analysis report.
- Reclassify the two pending mutants, `750` and `752`, once the decision is accepted.
- Keep production code, tests, mutation configuration, and CI behavior unchanged during this planning step.

## Current evidence

- `IngestionCredentialEntity.ValidateKeyPrefix` currently accepts lengths from 1 through 64 inclusive.
- The persistence model also limits `KeyPrefix` to 64 characters.
- The failure-mode catalog leaves key-prefix rules beyond the current length constraint as an open question.
- Mutation `750` changes the lower bound to reject length 1.
- Mutation `752` changes the upper bound to reject length 64.

## Decision

Credential key prefixes must contain between 1 and 64 characters, inclusive, after trimming surrounding whitespace.

### Consequence

One-character and 64-character prefixes are valid boundary values. Mutants `750` and `752` become `Actionable` and move into the next test-writing iteration. The open key-prefix question can be removed from the failure-mode catalog.

## Completed implementation

- The boundary contract is explicitly accepted: 1–64 characters, inclusive, after trimming.
- [x] Updated the failure-mode catalog with the decision and rationale.
- [x] Reclassified mutants `750` and `752` as `Actionable` in the mutation-analysis report.
- [x] Updated the report summary to 32 actionable mutants and 0 pending decisions.
