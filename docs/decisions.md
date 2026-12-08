# Architecture and product decisions

## Platform deployable name `recommend` (cmdemo1-system #1513)

- **Date:** 2026-12-08
- **Status:** Accepted

**Context:** The cmdemo1 platform enforces a 10-character deployable slug. System apply #1513 registers
this app as **`recommend`**, not `recommendations`.

**Decision:** `pipeline.json` uses `deployable: "recommend"`, Octopus project `cmdemo1-recommend`
(Projects-1181, lifecycle Lifecycles-854: TDD automatic, UAT promoted), and container image
`acrcmdemo1chu4gq.azurecr.io/cmdemo1/recommend:{version}`. Database and acceptance packages keep the
`Recommendations.*` package IDs at the same version.

**Consequence:** TDD placeholder URL until first release:
`https://ca-cmdemo1-tdd-recommend.graybush-19a6e13b.southcentralus.azurecontainerapps.io`.
SQL schema scripts 043–050 are idempotent on the **shared work-orders database** per environment.

## Octopus release OIDC (`cmdemo1-recommend`)

- **Date:** 2026-12-08
- **Status:** Accepted

**Context:** Automated Octopus releases from `build.yml` on `environment: release` require a
repo-scoped Octopus OIDC trust (`cmdemo1-recommendations-release` on service account Users-782).

**Decision:** Keep the existing release pipeline unchanged. Do not reuse another application’s OIDC
identity, service account, or credentials, and do not add new permission grants from this repo.
Release automation proceeds only after Jeffrey-approved Octopus trust exists for this repository.

**Consequence:** UAT promotion follows the standard `build.yml` → `std-release` → Octopus lifecycle
path. Octopus trust `ServiceAccountOidcIdentitys-163` (`cmdemo1-recommendations-release`, Users-782)
was added by Jeffrey on 2026-12-08. Octopus project slug: **`cmdemo1-recommend`** in space
`cmdemo1 demo` (Spaces-355).

## Azure federated credentials (release blocker)

- **Date:** 2026-12-08
- **Status:** Open (platform)

**Context:** Image push and Azure deploy steps need federated credentials for deploy identity
`cmdemo1-recommend` and ACR push identity `github-release-recommendations`.

**Decision:** Do not work around missing trusts from this repository. Ship green builds and releases
so deploy succeeds as soon as a subscription **Owner** runs the platform seed.

## Spec feature 3 library scope (usage counts)

- **Date:** 2026-12-08
- **Status:** Accepted

**Context:** Spec section 8 item 3 delivers the library model, admin writes, and S13 list/detail without rollup fields.

**Decision:** Defer Open, Awaiting Decision, Accepted Current and Completed Current on library rows to spec item 22 (live rollups). Feature 3 UI lists Library ID, name, pillar, default priority and active only.

## Recommendation Library UI structure (feature 3 / CRAP gate)

- **Date:** 2026-12-12
- **Status:** Accepted

**Context:** Splitting library list/edit into many Blazor child components multiplied uncovered
`BuildRenderTree` methods (Coverlet excludes `*.g.cs`), which failed std-ci CRAP (threshold 6).

**Decision:** Keep two routable pages with inline markup. Move grouping, edit mapping, navigation after
save, and reference-list option shaping into `Core/Model/RecommendationLibrary/` with unit tests.

**Consequence:** Fewer generated render methods; list/edit behavior is testable without bUnit component
graphs.

## Master branch protection (std-drift)

- **Date:** 2026-12-08
- **Status:** Accepted

**Context:** cmdemo1-system promotion to UAT expects the repository default branch to require a pull
request and the `ci / Pipeline result` (and repo `Build result`) status checks, matching other
deployables.

**Decision:** Applied repository ruleset `default-branch` (PR required on `master`, required checks:
`Build result`, `secret-scan`, `NuGet package gate`, `Refactoring rationale`, `ci / Pipeline result`),
matching `cmdemo1-workorders`.
