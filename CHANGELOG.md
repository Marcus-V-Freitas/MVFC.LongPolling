# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/)
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [2.0.0] - 2026-12-27

### Added

- Added multi-targeting support for `net9.0`, `net10.0`, and `net11.0` in `MVFC.LongPolling`.
- Added `aspire.config.json` and `Aspire.Hosting.Dotnet` for Aspire AppHost configuration.

### Changed

- Updated default `TargetFramework` in `Directory.Build.props` to `net11.0` for playground and test projects.
- Migrated `MVFC.LongPolling.Playground.AppHost` from `Aspire.AppHost.Sdk` to `Microsoft.NET.Sdk` with `AddDotnetProject`.
- Updated NuGet dependencies (`Microsoft.Extensions.*` to `11.0.1`, `Aspire.*` to `17.0.2`, `StackExchange.Redis` to `3.6.0`, `Refit` to `18.2.1`, `MVFC.Aspire.Helpers.Redis` to `15.1.0`, `MVFC.Pack.Analyzers` to `5.0.1`, `MessagePack` to `4.1.2`, `xunit.v3` to `4.0.4`, `FluentAssertions` to `7.0.0`, `MinVer` to `8.0.0`, `YamlDotNet` to `18.1.2`, etc.).
- Updated `AspireFixture` to use `RestService.ForGenerated<ILongPollingApiService>`, `ValueTask.FromResult<Exception?>(null)` for `ExceptionFactory`, and explicit `SystemTextJsonContentSerializer` configuration.

---

## [1.1.3] - 2026-10-31

### Changed

- Migrated NuGet publishing authentication in CI/CD pipeline to OpenID Connect (OIDC) via `NuGet/login@v1`.
- Configured GitHub Actions `release` environment and explicit workflow permissions (`id-token: write`, `packages: write`, `contents: read`).

---

## [1.1.2] - 2026-10-31

### Added

- Configured `Microsoft.Testing.Platform` test runner in `global.json`.
- Enabled central package transitive pinning (`CentralPackageTransitivePinningEnabled`) in `Directory.Packages.props`.

### Changed

- Updated NuGet package dependencies (`StackExchange.Redis`, `Microsoft.Extensions.*`, `Aspire.*`, `xunit.v3`, `FluentAssertions`, `NSubstitute`, `coverlet.collector`, `MinVer`, etc.).
- Replaced `SonarAnalyzer.CSharp` with `MVFC.Pack.Analyzers`.
- Enhanced `LongPollingService` channel lock and ready signal dictionary lookups with case-insensitive string comparison (`StringComparer.OrdinalIgnoreCase`).
- Updated Aspire AppHost SDK to 13.6.0 and enabled `AspireUseCliBundle` in Playground.
- Standardized private constant naming conventions in `LongPollingService` and adjusted analyzer severity rule in `.editorconfig`.
- Configured asset controls (`PrivateAssets` / `IncludeAssets`) for test runner and code coverage dependencies.
- Simplified coverage test arguments in `build.cake`.

---

## [1.1.1] - 2026-06-25

### Changed

- Updated NuGet package dependencies.

## [1.1.0] - 2026-04-03

### Added

- Automated versioning with **MinVer**.

### Changed

- Standardized project properties and build configurations in `Directory.Build.props`.
- Enhanced CI/CD pipeline with automated maintenance and cleanup of GitHub Releases.

### Fixed

- Improved build reliability through automated tag/release cleanup on pipeline failures.

---

## [1.0.9] - 2026-03-21

### Fixed

- Resolved a race condition in `WaitUntilReadyAsync` within `LongPollingService` that was causing integration test flakiness.

---

## [1.0.8] - 2026-03-21

### Changed

- CI/CD workflow refinements for automated publishing and coverage reporting
- Minor adjustments to Codecov configuration for status checks precision

## [1.0.7] - 2026-03-15

### Added

- Targeted tests reaching 100% line and branch coverage.
- Coordinated concurrency and reflection-based race condition tests.

### Fixed

- Fixed `SemaphoreFullException` during concurrent lock cancellation by separating lock release from reference decrement.
- Improved `ChannelLockEntry` reference counting safety to prevent memory leaks on failed acquisitions.

---

## [1.0.6] - 2026-03-13

### Fixed

- Fix CI/CD build scripts for improved coverage reporting automation.

---

## [1.0.5] - 2026-03-13

### Added

- Expanded test suite to achieve 100% code coverage.
- New test scenarios for Redis exception handling.

### Changed

- Refined CI/CD build scripts for improved coverage reporting automation.

---

## [1.0.4] - 2026-02-22

### Changed

- Applied C# / .NET 2026 best practices (`.editorconfig`, analyzers, naming conventions).

---

## [1.0.3] - 2026-02-22

### Changed

- Internal improvements to lock handling for safer concurrent scenarios.
- Reduced package icon size.

### Removed

- Unnecessary code cleanup.

---

## [1.0.2] - 2026-02-22

### Added

- New test scenarios illustrating more complex, real-world usage patterns.

---

## [1.0.1] - 2026-02-22

### Added

- CI/CD pipeline configured for automated build and NuGet publishing.

---

## [1.0.0] - 2026-02-22

### Added

- Initial commit of the `MVFC.LongPolling` project.

---

[2.0.0]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.1.3...v2.0.0
[1.1.3]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.1.2...v1.1.3
[1.1.2]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.1.1...v1.1.2
[1.1.1]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.9...v1.1.0
[1.0.9]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.8...v1.0.9
[1.0.8]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.7...v1.0.8
[1.0.7]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.6...v1.0.7
[1.0.6]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.5...v1.0.6
[1.0.5]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.4...v1.0.5
[1.0.4]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.3...v1.0.4
[1.0.3]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.2...v1.0.3
[1.0.2]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/Marcus-V-Freitas/MVFC.LongPolling/releases/tag/v1.0.0
