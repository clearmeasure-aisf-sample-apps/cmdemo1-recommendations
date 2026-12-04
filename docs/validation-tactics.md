# Validation Tactics Checklist

Mirrors every validation tactic found in `/tmp/cmdemo1-workorders`. Status reflects this repo (`/tmp/wt-skeleton-docs`), which currently contains only `.git` and `README.md` — no source, scripts, or CI configuration exists yet.

| # | Tactic | File path(s) in workorders | Status in this repo |
|---|--------|---------------------------|---------------------|
| 1 | PrivateBuild.ps1 | `PrivateBuild.ps1` (root) | Missing |
| 2 | AcceptanceTests.ps1 | `AcceptanceTests.ps1` (root) | Missing |
| 3 | build.ps1 / BuildFunctions | `build.ps1`, `BuildFunctions.ps1` (root) | Missing |
| 4 | CI Integration Build — SQL container | `.github/workflows/build.yml` job `build-linux` (SQL-Container on ubuntu-latest) | Missing |
| 5 | CI Integration Build — SQLite | `.github/workflows/build.yml` job `build-sqlite` | Missing |
| 6 | CI Integration Build — ARM SQLite | `.github/workflows/build.yml` job `integration-build-arm` (ubuntu-24.04-arm) | Missing |
| 7 | CI Integration Build — Windows LocalDB | `.github/workflows/build.yml` job `build-windows` (windows-latest, LocalDB) | Missing |
| 8 | Code Analysis (format/analyzers + TreatWarningsAsErrors) | `.github/workflows/build.yml` job `code-analysis`; `build.ps1` `/p:TreatWarningsAsErrors=true /p:MSBuildTreatAllWarningsAsErrors=true /p:EnforceCodeStyleInBuild` | Missing |
| 9 | Qodana static analysis | `.github/workflows/qodana.yml`, `qodana.yaml`, `qodana.sarif.json` (root) | Missing |
| 10 | Acceptance Tests — standard (6 shards) | `.github/workflows/build.yml` job `acceptance-tests`; `AcceptanceTests.ps1`; `src/AcceptanceTests/acceptance-shards.json` | Missing |
| 11 | Acceptance Tests — ARM SQLite | `.github/workflows/build.yml` job `acceptance-tests-arm` | Missing |
| 12 | Build result aggregator | `.github/workflows/build.yml` job `build-result` | Missing |
| 13 | Secret scan (gitleaks) | `.github/workflows/secret-scan.yml` | Missing |
| 14 | NuGet package gate | `.github/workflows/nuget-package-gate.yml`, `scripts/nuget/approved-new-packages.txt`, `scripts/nuget/Test-NewNuGetPackages.ps1` | Missing |
| 15 | TDD SQL dependency budget | `.github/workflows/tdd-sql-dependency-budget.yml`, `scripts/appinsights/Invoke-SqlDependencyBudget.ps1`, `src/UnitTests/BuildGates/SqlDependencyBudgetAlertTests.cs` | Missing |
| 16 | Render diagrams (PlantUML) | `.github/workflows/render-diagrams.yml`, `arch/*.puml` | Missing |
| 17 | Refactoring rationale gate | `.github/workflows/refactoring-rationale.yml`, `scripts/refactoring/Test-RefactoringRationale.ps1` | Missing |
| 18 | TreatWarningsAsErrors | `build.ps1` compile step `/p:TreatWarningsAsErrors=true /p:MSBuildTreatAllWarningsAsErrors=true` | Missing |
| 19 | Pinned AnalysisLevel | `global.json` (root), `NuGet.Config` (root) | Missing |
| 20 | NpoAnalyzers | `global.json`, `NuGet.Config` (root) — analyzer package pinning | Missing |
| 21 | N+1 / LinqContraband gate | `src/UnitTests/BuildGates/` (N+1/LinqContraband test files under UnitTests) | Missing |
| 22 | SQL dependency budget scripts | `scripts/appinsights/Invoke-SqlDependencyBudget.ps1`, `src/UnitTests/BuildGates/SqlDependencyBudgetAlertTests.cs` | Missing |
| 23 | Size and nesting gates | `src/UnitTests/BuildGates/` (size/nesting gate tests); refactoring-rationale workflow | Missing |
| 24 | Dead-code / duplication gates | `scripts/dead-code/Invoke-DeadCodeGates.ps1`, `src/UnitTests/UnitTests.csproj` filter `DuplicationGateTests\|UnusedPackageGateTests` | Missing |
| 25 | CRAP gate | `scripts/crap/run-crap-audit.ps1`, `scripts/crap/crap-gate-threshold.json`, `scripts/crap/assert-core-cobertura.ps1`, `scripts/crap/flatten-cobertura.csx`, `scripts/crap/rollup-file-scores.csx`; `crap-baseline.json` (root) | Missing |
| 26 | Suppression budget | `scripts/quality/SuppressionBudget.ps1` | Missing |
| 27 | DbUp migrations | `src/Database/` (DbUp migration scripts); `build.ps1` MigrateDatabaseLocal (`ClearMeasure.Bootcamp.Database.dll`) | Missing |
| 28 | Onion / CQRS ArchUnit tests | `src/UnitTests/BuildGates/` or `src/UnitTests/` architecture test files; `build_metrics.py --architecture` | Missing |
| 29 | ObjectMother / builders | `src/UnitTests/` (ObjectMother pattern builder classes) | Missing |
| 30 | OpenFeature flags | `src/` (OpenFeature flag definitions in domain/application layers) | Missing |
| 31 | Mermaid / arch diagrams | `arch/*.puml`, refactoring-rationale workflow (Before/After mermaid), docs/architecture.md | Missing |
| 32 | Coverage baseline | `coverage-baseline.json` (root), `coverlet.runsettings` (root), `codecov.yml` (root) | Missing |
| 33 | std-ci / pipeline.json | `pipeline.json` (root); `.github/workflows/build.yml` ci job referencing `std-ci.yml@std-v1.4` | Missing |

## Additional gates/scripts found under scripts/ and UnitTests/BuildGates

| # | Tactic | File path(s) in workorders | Status in this repo |
|---|--------|---------------------------|---------------------|
| 34 | build_metrics.py (metrics publisher, never gates) | `scripts/ci/build_metrics.py` | Missing |
| 35 | AptResilience.ps1 (Playwright browser setup for acceptance) | `scripts/ci/AptResilience.ps1` | Missing |
| 36 | Write-BuildFacts.ps1 | `scripts/Write-BuildFacts.ps1` | Missing |
| 37 | setup-dev-env.ps1 / setup-dev-env.sh | `scripts/setup-dev-env.ps1`, `scripts/setup-dev-env.sh` | Missing |
| 38 | Add-private-build script | `.github/private-build/add-private-build.ps1` | Missing |
| 39 | Octopus package publish | `build.ps1` Package-Everything (OctopusDotNetCli, dotnet-octo pack) | Missing |
| 40 | CodeQL security gate | `.github/workflows/build.yml` job `code-analysis` CodeQL advanced security-extended, gate "No high or critical alerts" | Missing |
| 41 | Acceptance shard balance assertion | `build.ps1` Assert-AcceptanceShardBalance; CI job `acceptance-tests-coverage-check` | Missing |
| 42 | Release workflow | `.github/workflows/build.yml` job `release` (std-release.yml@std-v1.4) | Missing |
| 43 | Factory wake workflow | `.github/workflows/factory-wake.yml` | Missing |
| 44 | PR environment artifacts | `.github/workflows/pr-environment-artifacts.yml`, `pr-environment.yml` | Missing |
| 45 | Publish image workflow | `.github/workflows/publish-image.yml` | Missing |
| 46 | Copilot setup steps | `.github/workflows/copilot-setup-steps.yml` | Missing |
| 47 | Architecture workflow | `.github/workflows/architecture.yml` | Missing |
