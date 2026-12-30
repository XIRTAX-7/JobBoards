# Architecture

JobBoards is a multi-provider .NET library for reading job vacancies from external APIs. The design separates shared contracts from provider-specific implementations.

## Layers

```text
┌─────────────────────────────────────────────────────────┐
│  Consumer app (your service, sample, CLI)               │
│  Depends on: IJobBoardClient via DI                     │
└──────────────────────────┬──────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────┐
│  JobBoards.Abstractions                                 │
│  IJobBoardClient · Vacancy · VacancySearchParams        │
│  JobBoardException hierarchy                            │
└──────────────────────────┬──────────────────────────────┘
                           │
         ┌─────────────────┴─────────────────┐
         ▼                                   ▼
┌─────────────────┐               ┌─────────────────────┐
│ JobBoards.HhRu  │               │ JobBoards.ZarplataRu│
│ HhRuClient      │               │ ZarplataRuClient    │
│ HhRuMapper      │               │ ZarplataRuMapper    │
│ Hh*Dto          │               │ Zp*Dto              │
└────────┬────────┘               └──────────┬──────────┘
         │                                   │
         └─────────────────┬─────────────────┘
                           ▼
                  External HTTP APIs
```

## Why Abstractions?

`JobBoards.Abstractions` defines the **stable surface** that application code depends on:

- **`IJobBoardClient`** — search, get by id, get by URL, parse URL
- **`Vacancy`** — normalized domain model (title, salary, skills, employer, …)
- **Exceptions** — predictable error types instead of raw HTTP details

Provider packages (`JobBoards.HhRu`, `JobBoards.ZarplataRu`) are optional NuGet dependencies. An app that only needs hh.ru does not pull in Zarplata.ru code.

## Adding a new provider

1. **New project** under `src/JobBoards.{Name}/` referencing Abstractions
2. **DTO types** matching the provider's JSON schema (internal or public as needed)
3. **Mapper** — static or instance class converting DTO → `Vacancy` / `VacancySearchResult`
4. **Client** — implements `IJobBoardClient`, uses `HttpClient`, maps HTTP errors
5. **DI extension** — `Add{Name}JobBoard(IServiceCollection, IConfiguration section)`
6. **Tests** — mapper unit tests, URL parsing tests (no live API required)

Keep provider-specific logic (area IDs, auth headers, URL regex) inside the client implementation.

## DTO mapping

Each provider returns different JSON shapes. Mappers centralize translation:

| Source field (example) | Target (`Vacancy`) |
|------------------------|-------------------|
| `name` / `title`       | `Title`           |
| `alternate_url`        | `Url`             |
| `salary.from/to`       | `Salary.From/To`  |
| `key_skills[].name`    | `Skills`          |
| `employment.id`        | `EmploymentType`  |

Unknown or missing fields map to `null` or empty collections — never throw during mapping.

## Error handling

Clients inspect HTTP status before deserialization:

| HTTP status | Exception | Notes |
|-------------|-----------|-------|
| 404 (get by id) | Returns `null` | Vacancy not found |
| 404 (search/other) | `JobBoardNotFoundException` | Resource missing |
| 403 | `JobBoardException` (`forbidden`) | Often invalid/missing User-Agent |
| 429 | `JobBoardRateLimitException` | Includes `RetryAfter` when present |
| 400 | `JobBoardException` (`bad_request`) | Invalid query parameters |
| Other non-success | `JobBoardException` (`api_error`) | Message includes response body |

Invalid vacancy URLs throw `JobBoardException` with `ErrorCode = invalid_vacancy_url` from `ParseIdFromUrl`.

## HttpClient and DI

Providers register a typed `HttpClient` via `IHttpClientFactory`:

- Base address from options
- Default headers (`User-Agent`, `Accept`, plus `HH-User-Agent` for hh.ru or optional `Authorization` for Zarplata.ru)
- Concrete clients are transient. The `IJobBoardClient` registration is scoped.

This enables logging, test doubles, and resilient HTTP configuration in consuming applications.

## Testing strategy

- **Unit tests** cover mappers, URL parsing and search parameter defaults without network access
- **Samples** demonstrate live API usage; may fail when APIs restrict access
- **CI** builds, tests and packs pushes and pull requests targeting `main` or `master`

See [supported-job-boards.md](supported-job-boards.md) for per-provider capability matrix.
