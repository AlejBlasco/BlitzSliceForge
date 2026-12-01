# Contributing

Thanks for your interest in BlitzSliceForge!

## Getting started

1. Fork the repository and create a branch from `master`.
2. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
3. Build and run the tests:

   ```bash
   dotnet build -c Release
   dotnet test -c Release
   ```

## Guidelines

- The build treats warnings as errors; please keep it warning-free.
- Add or update unit tests for any behaviour change.
- Follow the existing code style (`.editorconfig`).
- Use [Conventional Commits](https://www.conventionalcommits.org/) for commit messages
  (`feat:`, `fix:`, `ci:`, `docs:`, ...).
- Keep pull requests focused and describe the motivation in the PR description.

## Reporting bugs and requesting features

Use the issue templates. For security problems, see [SECURITY.md](SECURITY.md).
