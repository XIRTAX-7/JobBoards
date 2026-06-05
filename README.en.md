# JobBoards

[![CI](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml/badge.svg)](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml)

**Русский:** [README.md](README.md)

A .NET library that fetches job vacancies from Russian job boards and normalizes them into a single domain model. Built for portfolio and production use: shared abstractions, DI integration, typed errors, URL parsing, and unit tests.

**Supported providers:** [hh.ru](https://hh.ru) · [Zarplata.ru](https://zarplata.ru)

> **Note:** Public job board APIs may restrict access (HTTP 403). Unit tests run offline; live API calls in samples may fail — that is expected.

## Quick start

```bash
git clone https://github.com/XIRTAX-7/JobBoards.git
cd JobBoards
dotnet build JobBoards.slnx
dotnet test JobBoards.slnx
```

### Install packages (when published to NuGet)

```bash
dotnet add package JobBoards.HhRu
# or
dotnet add package JobBoards.ZarplataRu
```

For local development, reference projects from `src/`.

## Usage

### Register with DI (ASP.NET Core)

```csharp
builder.Services.AddHhRuJobBoard(
    builder.Configuration.GetSection("JobBoards:HhRu"));
```

`appsettings.json`:

```json
{
  "JobBoards": {
    "HhRu": {
      "BaseUrl": "https://api.hh.ru",
      "UserAgent": "MyApp/1.0 (contact@example.com)"
    }
  }
}
```

hh.ru requires a descriptive `User-Agent` header with contact information.

### Search vacancies

```csharp
public class VacancyService(IJobBoardClient client)
{
    public async Task<VacancySearchResult> SearchAsync(CancellationToken ct)
    {
        return await client.SearchAsync(new VacancySearchParams
        {
            Keyword = "C# developer",
            City = "1",       // Moscow (hh.ru area id)
            SalaryFrom = 150_000,
            PageSize = 20
        }, ct);
    }
}
```

### Get vacancy by URL

```csharp
var vacancy = await client.GetByUrlAsync(
    "https://hh.ru/vacancy/123456789?source=feed");

// Or parse ID only (no HTTP call):
var id = client.ParseIdFromUrl("https://novosibirsk.hh.ru/vacancy/123456789");
```

## Packages

| Package | Description |
|---------|-------------|
| `JobBoards.Abstractions` | `IJobBoardClient`, models, exceptions |
| `JobBoards.HhRu` | hh.ru API client + DI extensions |
| `JobBoards.ZarplataRu` | Zarplata.ru API client + DI extensions |

## Features

- **Unified contract** — one `IJobBoardClient` interface for all providers
- **Normalized model** — `Vacancy`, `SalaryRange`, `EmploymentType` regardless of source API
- **DI-ready** — `AddHhRuJobBoard` / `AddZarplataRuJobBoard` with `IOptions`
- **URL parsing** — extract vacancy IDs from full page URLs (regional subdomains, query params)
- **Typed errors** — `JobBoardException`, `JobBoardNotFoundException`, `JobBoardRateLimitException`
- **XML documentation** — public API documented for IDE tooltips and NuGet

## What I built

This project demonstrates:

1. **Provider abstraction** — shared `IJobBoardClient` over heterogeneous job board APIs
2. **DTO → domain mapping** — separate DTO layers per provider with mappers to a common `Vacancy` model
3. **HttpClient + DI** — typed clients, options binding, structured logging
4. **Error handling** — HTTP status mapping (404, 403, 429) to domain exceptions
5. **Test coverage** — mapper tests, URL parsing (valid/invalid), search params validation
6. **NuGet-ready packaging** — `dotnet pack` produces `JobBoards.*` packages with symbols

## Samples

| Project | Description |
|---------|-------------|
| [`samples/ConsoleQuickStart`](samples/ConsoleQuickStart) | Minimal console app: search + get by URL |
| [`samples/AspNetCoreExample`](samples/AspNetCoreExample) | Web API with `/vacancies/search` and `/vacancies/by-url` |

```bash
dotnet run --project samples/ConsoleQuickStart
dotnet run --project samples/AspNetCoreExample
```

## Documentation

- [Architecture](docs/architecture.md)
- [Supported job boards](docs/supported-job-boards.md)
- [Configuration](docs/configuration.md)
- [Examples](docs/examples.md)

## Build & test

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet pack -c Release -o ./artifacts
```

## License

MIT — see [LICENSE](LICENSE).
