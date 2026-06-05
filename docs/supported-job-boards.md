# Supported job boards

Capability matrix for implemented providers.

| Provider | Search | GetById | GetByUrl | Salary | Skills | Auth |
|----------|:------:|:-------:|:--------:|:------:|:------:|------|
| [hh.ru](https://hh.ru) | yes | yes | yes | yes | yes | `User-Agent` (required) |
| [Zarplata.ru](https://zarplata.ru) | yes | yes | yes | yes | partial | Optional API key (`Bearer`) |

## hh.ru

- **API docs:** https://api.hh.ru/openapi/redoc
- **Base URL:** `https://api.hh.ru`
- **Package:** `JobBoards.HhRu`
- **Registration:** `services.AddHhRuJobBoard(configuration.GetSection("JobBoards:HhRu"))`
- **URL pattern:** `https://{region}.hh.ru/vacancy/{id}`
- **City filter:** numeric area id (e.g. `1` = Moscow) or common city names (`москва`, `спб`, …)
- **Notes:** Public API may return HTTP 403 without a proper `User-Agent` header

## Zarplata.ru

- **API:** HH-compatible engine (`https://api.zarplata.ru`)
- **Package:** `JobBoards.ZarplataRu`
- **Registration:** `services.AddZarplataRuJobBoard(configuration.GetSection("JobBoards:ZarplataRu"))`
- **URL pattern:** `https://zarplata.ru/vacancy/{id}`
- **Skills:** mapped when present in API response; search results may omit full skill lists
- **Notes:** `ApiKey` is optional for basic read operations

## Choosing a provider

Register **one** `IJobBoardClient` implementation per DI container scope. To use multiple providers in one application, register keyed services or resolve concrete client types (`HhRuClient`, `ZarplataRuClient`) separately.

## Future providers

Planned pattern: one NuGet package per provider + optional meta-package `JobBoards` referencing all clients.

See [CONTRIBUTING.md](../CONTRIBUTING.md) for implementation guidelines.
