# Contributing

Thank you for your interest in JobBoards!

## Development setup

1. Clone the repository
2. Install [.NET 10 SDK](https://dotnet.microsoft.com/download)
3. Build and test:

```bash
dotnet restore
dotnet build
dotnet test
```

## Project structure

```text
src/          Library projects (NuGet-packable)
tests/        Unit tests (xUnit + FluentAssertions)
samples/      Runnable examples
docs/         Detailed documentation
```

## Adding a new job board provider

1. Create `src/JobBoards.{ProviderName}/` project referencing `JobBoards.Abstractions`
2. Implement `IJobBoardClient`
3. Add DTOs and a mapper to `Vacancy`
4. Add `ServiceCollectionExtensions` with `Add{Provider}JobBoard`
5. Add unit tests for mapper and URL parsing
6. Update [docs/supported-job-boards.md](docs/supported-job-boards.md)

## Code style

- Follow existing naming and patterns in the codebase
- Enable nullable reference types; avoid suppressions without reason
- Document public API with XML comments
- `.editorconfig` at the repository root defines formatting rules

## Pull requests

1. Fork and create a feature branch
2. Ensure `dotnet build` and `dotnet test` pass
3. Update documentation if you change public API or configuration
4. Describe what changed and why in the PR description

## Reporting issues

Include:

- .NET version (`dotnet --version`)
- Provider (hh.ru / Zarplata.ru)
- Steps to reproduce
- Expected vs actual behavior
- API response body if applicable (redact secrets)

## License

By contributing, you agree that your contributions will be licensed under the [MIT License](LICENSE).
