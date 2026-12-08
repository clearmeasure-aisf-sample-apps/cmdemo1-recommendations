# Architecture and product decisions

## Octopus release OIDC (cmdemo1-recommendations)

- **Date:** 2026-12-08
- **Status:** Accepted

**Context:** Automated Octopus releases from `build.yml` on `environment: release` require a
repo-scoped Octopus OIDC trust (`cmdemo1-recommendations-release` on service account Users-782).

**Decision:** Keep the existing release pipeline unchanged. Do not reuse another application’s OIDC
identity, service account, or credentials, and do not add new permission grants from this repo.
Release automation proceeds only after Jeffrey-approved Octopus trust exists for this repository.

**Consequence:** UAT promotion follows the standard `build.yml` → `std-release` → Octopus lifecycle
path. Octopus trust `ServiceAccountOidcIdentitys-163` (`cmdemo1-recommendations-release`, Users-782)
was added by Jeffrey on 2026-12-08. Octopus project slug: `cmdemo1-recommendations` in space
`cmdemo1 demo` (Spaces-355).
