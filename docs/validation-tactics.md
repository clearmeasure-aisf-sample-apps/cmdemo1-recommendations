# Validation Tactics Checklist

Mirrors every validation tactic found in `/tmp/cmdemo1-workorders`. Status reflects the skeleton PR content landed on `cursor/skeleton-full-14ca` (`/tmp/wt-skeleton-full`), which carries the full gate set adapted from workorders: PrivateBuild, AcceptanceTests, build scripts, CI workflows, analyzers, DbUp migrations, BuildGates, OpenFeature flags, ObjectMother builders, arch diagrams, and baselines.

| # | Tactic | File path(s) in workorders | Status in this repo |
|---|--------|---------------------------|---------------------|
| 1 | PrivateBuild.ps1 | `PrivateBuild.ps1` (root) | Present |
| 2 | AcceptanceTests.ps1 | `AcceptanceTests.ps1` (root) | Present |
| 3 | build.ps1 / BuildFunctions | `build.ps1`, `BuildFunctions.ps1` (root) | Present |
| 4 | CI Integration Build — SQL container | `.github/workflows/build.yml` job `build-linux` (SQL-Container on ubuntu-latest) | Present |
| 5 | CI Integration Build — SQLite | `.github/workflows/build.yml` job `build-sqlite` | Present |
| 6 | CI Integration Build — ARM SQLite | `.github/workflows/build.yml` job `integration-build-arm` (ubuntu-24.04-arm) | Present |
| 7 | CI Integration Build — Windows LocalDB | `.github/workflows/build.yml` job `build-windows` (windows-latest, LocalDB) | Present |
| 8 | Code Analysis (format/analyzers + TreatWarningsAsErrors) | `.github/workflows/build.yml` job `code-analysis`; `build.ps1` `/p:TreatWarningsAsErrors=true /p:MSBuildTreatAllWarningsAsErrors=true /p:EnforceCodeStyleInBuild` | Present |
| 9 | Qodana static analysis | `.github/workflows/build.yml` job `qodana`; `qodana.yaml`, `qodana.sarif.json` (root) | Present |
| 10 | Acceptance Tests — standard (6 shards) | `.github/workflows/build.yml` job `acceptance-tests`; `AcceptanceTests.ps1`; `src/AcceptanceTests/acceptance-shards.json` | Present |
| 11 | Acceptance Tests — ARM SQLite | `.github/workflows/build.yml` job `acceptance-tests-arm` | Present |
| 12 | Build result aggregator | `.github/workflows/build.yml` job `build-result` | Present |
| 13 | Secret scan (gitleaks) | `.github/workflows/secret-scan.yml` | Present |
| 14 | NuGet package gate | `.github/workflows/nuget-package-gate.yml`, `scripts/nuget/approved-new-packages.txt`, `scripts/nuget/Test-NewNuGetPackages.ps1` | Present |
| 15 | TDD SQL dependency budget | `.github/workflows/tdd-sql-dependency-budget.yml`, `scripts/appinsights/Invoke-SqlDependencyBudget.ps1`, `src/UnitTests/BuildGates/SqlDependencyBudgetAlertTests.cs` | Present |
| 16 | Render diagrams (PlantUML) | `.github/workflows/render-diagrams.yml`, `arch/*.puml` | Present |
| 17 | Refactoring rationale gate | `.github/workflows/refactoring-rationale.yml`, `scripts/refactoring/Test-RefactoringRationale.ps1` | Present |
| 18 | TreatWarningsAsErrors | `build.ps1` compile step `/p:TreatWarningsAsErrors=true /p:MSBuildTreatAllWarningsAsErrors=true` | Present |
| 19 | Pinned AnalysisLevel | `global.json` (root), `NuGet.Config` (root) | Present |
| 20 | NpoAnalyzers | `src/Analyzers/ClearMeasure.NpoAnalyzers/` (analyzer project referenced across the solution); `global.json`, `NuGet.Config` (root) | Partial |
| 21 | N+1 / LinqContraband gate | `src/UnitTests/BuildGates/` (N+1/LinqContraband test files under UnitTests) | Missing |
| 22 | SQL dependency budget scripts | `scripts/appinsights/Invoke-SqlDependencyBudget.ps1`, `src/UnitTests/BuildGates/SqlDependencyBudgetAlertTests.cs` | Present |
| 23 | Size and nesting gates | `src/UnitTests/BuildGates/` (size/nesting gate tests); refactoring-rationale workflow | Present |
| 24 | Dead-code / duplication gates | `scripts/dead-code/Invoke-DeadCodeGates.ps1`, `src/UnitTests/UnitTests.csproj` filter `DuplicationGateTests\|UnusedPackageGateTests` | Present |
| 25 | CRAP gate | `scripts/crap/run-crap-audit.ps1`, `scripts/crap/crap-gate-threshold.json`, `scripts/crap/assert-core-cobertura.ps1`, `scripts/crap/flatten-cobertura.csx`, `scripts/crap/rollup-file-scores.csx`; `crap-baseline.json` (root) | Present |
| 26 | Suppression budget | `scripts/quality/SuppressionBudget.ps1` | Present |
| 27 | DbUp migrations | `src/Database/scripts/Update/` (DbUp migration scripts); `build.ps1` MigrateDatabaseLocal (`ClearMeasure.Bootcamp.Database.dll`) | Present |
| 28 | Onion / CQRS ArchUnit tests | `src/UnitTests/Architecture/` (Onion/CQRS architecture tests); `build_metrics.py --architecture` | Present |
| 29 | ObjectMother / builders | `src/UnitTests/ObjectMother.cs`; `src/UnitTests/TestSupport/` (builder classes) | Present |
| 30 | OpenFeature flags | `src/Core/FeatureFlags/`, `src/DataAccess/FeatureFlags/` (OpenFeature flag definitions in domain/application layers) | Present |
| 31 | Mermaid / arch diagrams | `arch/*.puml`, `arch/*.mmd`, refactoring-rationale workflow (Before/After mermaid), docs/architecture-guardrails.md | Present |
| 32 | Coverage baseline | `coverage-baseline.json` (root), `coverlet.runsettings` (root), `codecov.yml` (root) | Present |
| 33 | std-ci / pipeline.json | `pipeline.json` (root); `.github/workflows/build.yml` ci job referencing `std-ci.yml@std-v1.4` | Present |

## Additional gates/scripts found under scripts/ and UnitTests/BuildGates

| # | Tactic | File path(s) in workorders | Status in this repo |
|---|--------|---------------------------|---------------------|
| 34 | build_metrics.py (metrics publisher, never gates) | `scripts/ci/build_metrics.py` | Present |
| 35 | AptResilience.ps1 (Playwright browser setup for acceptance) | `scripts/ci/AptResilience.ps1` | Present |
| 36 | Write-BuildFacts.ps1 | `scripts/Write-BuildFacts.ps1` | Present |
| 37 | setup-dev-env.ps1 / setup-dev-env.sh | `scripts/setup-dev-env.ps1`, `scripts/setup-dev-env.sh` | Present |
| 38 | Add-private-build script | `.github/private-build/add-private-build.ps1` | Present |
| 39 | Octopus package publish | `build.ps1` Package-Everything (OctopusDotNetCli, dotnet-octo pack) | Present |
| 40 | CodeQL security gate | `.github/workflows/build.yml` job `codeql` (advanced security-extended, gate "No high or critical alerts") | Present |
| 41 | Acceptance shard balance assertion | `build.ps1` Assert-AcceptanceShardBalance; CI job `acceptance-tests-coverage-check` | Present |
| 42 | Release workflow | `.github/workflows/build.yml` job `release` (std-release.yml@std-v1.4) | Present |
| 43 | Factory wake workflow | `.github/workflows/factory-wake.yml` | Present |
| 44 | PR environment artifacts | `.github/workflows/pr-environment-artifacts.yml`, `pr-environment.yml` | Present |
| 45 | Publish image workflow | `.github/workflows/publish-image.yml` | Present |
| 46 | Copilot setup steps | `.github/workflows/copilot-setup-steps.yml` | Present |
| 47 | Architecture workflow | `.github/workflows/architecture.yml` | Present |
