# Projects module mutation analysis

This report records the review of the Projects mutation-testing output against the confirmed contracts in [failure-modes.md](./failure-modes.md).

Source report: `artifacts/mutation/projects/reports/mutation-report.json`

## Latest verification run

After adding the actionable-mutant tests, the Projects mutation command completed successfully with the following results:

- Command: `./scripts/run-mutation-tests.sh`
- Tests discovered by Stryker: **82**
- Mutants killed: **154**
- Mutants survived: **15**
- Timeouts: **0**
- Errors: **0**
- Mutation score: **85.56%**
- Focused Projects tests: **82 passed, 0 failed**

The latest run killed all meaningful actionable gaps identified after the baseline run. The remaining survivors are intentional exception-message mutations (`677–680`, `696`, `759`, `768`, `777`, `802`, `837`, `882`, `898`), the equivalent regex-options mutation (`884`), and the equivalent duplicate replacement-validation mutations (`771`, `776`). Mutant IDs changed after validation logic moved into domain value objects; the current IDs above supersede the IDs in the historical baseline table below.

The generated reports are available as [JSON](../../../artifacts/mutation/projects/reports/mutation-report.json) and [HTML](../../../artifacts/mutation/projects/reports/mutation-report.html).

## Baseline survivor classification

The following table records the original survivor review that drove the test-writing iteration. Its mutant IDs belong to the pre-value-object-refactor baseline and are retained for historical traceability.

| Mutant        | Function / Symbol                                       | Mutation                                                   | Potential Uncovered Behavior                                         | Classification | Why                                                                                               | Next Test Iteration? |
| ------------- | ------------------------------------------------------- | ---------------------------------------------------------- | -------------------------------------------------------------------- | -------------- | ------------------------------------------------------------------------------------------------- | -------------------- |
| 761           | `SlugPattern`                                           | Removes `RegexOptions.CultureInvariant`                    | Culture-sensitive regex behavior                                     | Equivalent     | The pattern is ASCII-only and input is normalized invariantly.                                    | No                   |
| 768           | `ProjectEntity.ChangeSlug`                              | Removes `Touch(now)`                                       | Slug changes do not update `UpdatedAt`                               | Actionable     | Violates metadata lifecycle behavior under PRJ-C-002.                                             | Yes                  |
| 773           | `ProjectEntity.Archive`                                 | Removes early return                                       | Repeated archive changes `UpdatedAt`                                 | Actionable     | Violates idempotent archive behavior under PRJ-E-002.                                             | Yes                  |
| 774           | `ProjectEntity.Archive`                                 | Removes `Touch(now)`                                       | First archive does not update its audit timestamp                    | Actionable     | State transitions must update lifecycle timestamps.                                               | Yes                  |
| 780           | `NormalizeAndValidateSlug`                              | Removes null guard                                         | Null slug becomes an uncontrolled failure                            | Actionable     | Violates PRJ-N-001.                                                                               | Yes                  |
| 786           | `NormalizeAndValidateSlug`                              | Changes minimum check to `<= 1`                            | Valid one-character slug is rejected                                 | Actionable     | Violates the confirmed 1–100 slug contract, PRJ-B-001.                                            | Yes                  |
| 788           | `NormalizeAndValidateSlug`                              | Changes maximum check to `>= 100`                          | Valid 100-character slug is rejected                                 | Actionable     | Violates PRJ-B-001.                                                                               | Yes                  |
| 792           | `NormalizeAndValidateSlug`                              | Removes exception message                                  | Validation wording changes                                           | Non-actionable | Exact exception text is not contractual.                                                          | No                   |
| 798           | `ValidateDisplayName`                                   | Changes minimum check to `<= 1`                            | Valid one-character display name is rejected                         | Actionable     | Violates PRJ-B-002.                                                                               | Yes                  |
| 800           | `ValidateDisplayName`                                   | Changes maximum check to `>= 200`                          | Valid 200-character display name is rejected                         | Actionable     | Violates PRJ-B-002.                                                                               | Yes                  |
| 803           | `ValidateDisplayName`                                   | Removes exception message                                  | Validation wording changes                                           | Non-actionable | Exact exception text is not contractual.                                                          | No                   |
| 805           | `ValidateHealthUrl`                                     | Removes null guard                                         | Null URL becomes an uncontrolled failure                             | Actionable     | Violates PRJ-N-001.                                                                               | Yes                  |
| 808           | `ValidateHealthUrl`                                     | Weakens URL conditions                                     | URLs with user information or invalid hosts may be accepted          | Actionable     | Violates the public HTTPS contract, PRJ-B-003.                                                    | Yes                  |
| 809 `Timeout` | `ValidateHealthUrl`                                     | Weakens HTTPS and absolute-URI logic                       | Invalid or non-HTTPS URLs may be accepted                            | Actionable     | Targets confirmed PRJ-B-003 behavior and needs a bounded rerun.                                   | Yes                  |
| 810           | `ValidateHealthUrl`                                     | Changes URI validity and scheme checks from OR to AND      | Non-HTTPS URLs may pass                                              | Actionable     | Directly violates PRJ-B-003.                                                                      | Yes                  |
| 817           | `ValidateHealthUrl`                                     | Replaces empty-user-info check with null check             | Valid URLs may be rejected or user-info handling may change          | Actionable     | User information is forbidden while ordinary public URLs must remain valid.                       | Yes                  |
| 821           | `ValidateHealthUrl`                                     | Removes exception message                                  | URL validation wording changes                                       | Non-actionable | Exact text is not contractual.                                                                    | No                   |
| 831           | `IsDisallowedHost`                                      | Negates `IsLoopback`                                       | Loopback hosts may be accepted                                       | Actionable     | Violates the SSRF-related portion of PRJ-B-003.                                                   | Yes                  |
| 833           | `IsDisallowedHost`                                      | Forces the IPv4 branch for all addresses                   | IPv6 local addresses may pass                                        | Actionable     | Violates PRJ-B-003.                                                                               | Yes                  |
| 840           | `IsDisallowedHost`                                      | Broadens the `172.x` private range condition               | Public `172.x` addresses may be rejected                             | Actionable     | Violates public/private destination boundaries in PRJ-B-003.                                      | Yes                  |
| 841           | `IsDisallowedHost`                                      | Reverses the `172` equality condition                      | Private/public classification becomes incorrect                      | Actionable     | Violates PRJ-B-003.                                                                               | Yes                  |
| 848           | `IsDisallowedHost`                                      | Changes the `192.168` conjunction to OR logic              | Unrelated public addresses may be rejected                           | Actionable     | Violates PRJ-B-003.                                                                               | Yes                  |
| 725           | `IngestionCredentialEntity.Revoke`                      | Removes revocation error message                           | Error wording changes                                                | Non-actionable | Exact text is not specified.                                                                      | No                   |
| 728           | `IngestionCredentialEntity.Revoke`                      | Reverses the optional replacement check                    | Normal revocation without replacement may fail                       | Actionable     | Existing credentials must remain revocable, including without replacement; relevant to PRJ-C-010. | Yes                  |
| 729           | `IngestionCredentialEntity.Revoke`                      | Changes same-project/environment validation from OR to AND | Invalid replacement links may be accepted                            | Actionable     | Violates PRJ-C-009.                                                                               | Yes                  |
| 736           | `IngestionCredentialEntity.ReplaceWith`                 | Removes null replacement guard                             | Null replacement produces an uncontrolled failure                    | Actionable     | Violates PRJ-N-004.                                                                               | Yes                  |
| 737           | `IngestionCredentialEntity.ReplaceWith`                 | Changes scope validation from OR to AND                    | Invalid replacement scope may be accepted                            | Actionable     | Violates PRJ-C-009.                                                                               | Yes                  |
| 742           | `IngestionCredentialEntity.ReplaceWith`                 | Removes the `Revoke` call                                  | Replacement leaves the old credential active                         | Actionable     | Violates immutable replacement history, PRJ-C-005.                                                | Yes                  |
| 743           | `IngestionCredentialEntity.ReplaceWith`                 | Removes exception message                                  | Error wording changes                                                | Non-actionable | Exact text is not contractual.                                                                    | No                   |
| 746           | `ValidateKeyPrefix`                                     | Removes null guard                                         | Null prefix produces an uncontrolled failure                         | Actionable     | Violates deterministic validation under PRJ-N-002.                                                | Yes                  |
| 750           | `ValidateKeyPrefix`                                     | Changes minimum length to `<= 1`                           | One-character prefixes are rejected                                  | Actionable     | Violates the confirmed inclusive 1–64 character contract, PRJ-B-006.                              | Yes                  |
| 752           | `ValidateKeyPrefix`                                     | Changes maximum length to `>= 64`                          | A 64-character prefix is rejected                                    | Actionable     | Violates the confirmed inclusive 1–64 character contract, PRJ-B-006.                              | Yes                  |
| 756           | `ValidateKeyHash`                                       | Removes null guard                                         | Null hash produces an uncontrolled failure                           | Actionable     | Violates PRJ-N-002.                                                                               | Yes                  |
| 759           | `ValidateKeyHash`                                       | Removes exception message                                  | Error wording changes                                                | Non-actionable | Exact text is not contractual.                                                                    | No                   |
| 654           | `UpdateProjectCommandHandler.HandleAsync`               | Changes the all-null check                                 | Valid single-field updates may be rejected                           | Actionable     | Violates confirmed partial-update behavior and PRJ-C-002.                                         | Yes                  |
| 656           | `UpdateProjectCommandHandler.HandleAsync`               | Requires both display name and slug                        | Valid single-field updates are rejected                              | Actionable     | Violates the mutable project update contract.                                                     | Yes                  |
| 662           | `UpdateProjectCommandHandler.HandleAsync`               | Removes empty-update error message                         | Error wording changes                                                | Non-actionable | The 400 outcome is contractual; exact wording is not.                                             | No                   |
| 678           | `ArchiveProjectCommandHandler.HandleAsync`              | Removes `project.Archive(...)`                             | Archive command does not archive                                     | Actionable     | Violates lifecycle behavior and PRJ-C-004.                                                        | Yes                  |
| 679           | `ArchiveProjectCommandHandler.HandleAsync`              | Removes repository update call                             | Archive may not be persisted                                         | Actionable     | Observable persistence behavior would violate the archive contract.                               | Yes                  |
| 680           | `ArchiveProjectCommandHandler.HandleAsync`              | Removes `SaveChangesAsync`                                 | Archive may not be committed                                         | Actionable     | Observable persistence behavior would violate the archive contract.                               | Yes                  |
| 702           | `ReplaceProductionCredentialCommandHandler.HandleAsync` | Changes project/environment rejection from OR to AND       | Staging credentials may be replaced through the production operation | Actionable     | Violates deferred staging operations under PRJ-E-003.                                             | Yes                  |
| 644           | `ProjectNotFoundException`                              | Removes exception message                                  | Not-found text changes                                               | Non-actionable | The contract concerns not-found behavior, not exact wording.                                      | No                   |
| 645           | `CredentialNotFoundException`                           | Removes exception message                                  | Credential not-found text changes                                    | Non-actionable | Exact wording is unspecified; cross-project hiding is the relevant contract.                      | No                   |

## Historical baseline summary

- Total surviving mutants: **42**
- Actionable: **32**
- Equivalent: **1**
- Non-actionable: **9**
- Pending decision: **0**
- Additional timeout reviewed: **1**, classified as Actionable

### Historical next test-writing iteration

The actionable mutants are:

`768, 773, 774, 780, 786, 788, 798, 800, 805, 808, 809, 810, 817, 831, 833, 840, 841, 848, 728, 729, 736, 737, 742, 746, 750, 752, 756, 654, 656, 678, 679, 680, 702`

## Latest run summary

- 82 tests discovered by Stryker
- 154 killed
- 15 survived
- 0 timeouts
- 0 errors
- 85.56% mutation score
- 82 focused tests passed

The latest run has no remaining actionable mutants. The 15 survivors are classified as follows:

- 12 non-actionable exception-message mutations: `677–680`, `696`, `759`, `768`, `777`, `802`, `837`, `882`, `898`
- 1 equivalent regex-options mutation: `884`
- 2 equivalent duplicate replacement-validation mutations: `771`, `776`

No additional test-writing iteration is required for the current confirmed contracts. The historical baseline table and classification remain above for traceability; its IDs and totals must not be compared directly with the latest run because the value-object refactor changed mutation numbering and reduced the tested source surface.
