# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [0.1.0] - 2026-12-03

### Added
- Initial public release: solution scaffolding, Clean Architecture layers, Blazor project, test projects,
  common templates and .NET SDK validation.

### Fixed
- Generation no longer fails when the output path is relative (the default, `bsf --name MyApp`) or contains spaces.
- Generated `global.json` pins the SDK of the selected framework instead of always .NET 9, and is written before
  the solution is created. The generated `README.md` lists the matching SDK.
- Generated `Directory.Build.props` no longer forces C# 13, which the .NET 8 SDK does not support, and references
  `Microsoft.Extensions.*` 8.0.1 so that .NET 8 Blazor projects restore without package downgrade errors.
- `SdkCheckerService`: no longer throws on blank lines in `dotnet --list-sdks` output; also recognises .NET 10 SDKs.

### Changed
- CI: .NET 10 SDK in the NuGet vulnerability scan, least-privilege workflow permissions, Dependabot for GitHub Actions.
- Dependencies: Scriban 7.6.1 (security fixes), stable System.CommandLine and NetAnalyzers.
- Package: README and release notes link included in the NuGet package; removed redundant `bsf.exe` content entry.
