# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Fixed
- `SdkCheckerService`: no longer throws on blank lines in `dotnet --list-sdks` output; also recognises .NET 10 SDKs.

### Changed
- CI: .NET 10 SDK in the NuGet vulnerability scan, least-privilege workflow permissions, Dependabot for GitHub Actions.
- Dependencies: Scriban 7.6.1 (security fixes), stable System.CommandLine and NetAnalyzers.
- Package: README and release notes link included in the NuGet package; removed redundant `bsf.exe` content entry.

## [0.1.0]

### Added
- Initial public release: solution scaffolding, Clean Architecture layers, Blazor project, test projects,
  common templates and .NET SDK validation.
