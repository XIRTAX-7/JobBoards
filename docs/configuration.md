# Configuration

Both providers use the standard .NET Options pattern bound from `IConfiguration`.

## hh.ru — `HhRuOptions`

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `BaseUrl` | `string` | `https://api.hh.ru` | API base URL |
| `UserAgent` | `string` | `JobBoards/1.0` | Sent as `User-Agent` and `HH-User-Agent` |

### appsettings.json

```json
{
  "JobBoards": {
    "HhRu": {
      "BaseUrl": "https://api.hh.ru",
      "UserAgent": "MyCompany.MyApp/1.0 (hr@mycompany.com)"
    }
  }
}
```

### Registration

```csharp
builder.Services.AddHhRuJobBoard(
    builder.Configuration.GetSection("JobBoards:HhRu"));
```

hh.ru [requires](https://api.hh.ru/openapi/redoc) a descriptive User-Agent with contact email. Without it, API may respond with HTTP 403:

```json
{
  "errors": [{ "type": "forbidden" }],
  "request_id": "..."
}
```

## Zarplata.ru — `ZarplataRuOptions`

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `BaseUrl` | `string` | `https://api.zarplata.ru` | API base URL |
| `UserAgent` | `string` | `JobBoards/1.0` | HTTP User-Agent header |
| `ApiKey` | `string?` | `null` | Optional Bearer token |

### appsettings.json

```json
{
  "JobBoards": {
    "ZarplataRu": {
      "BaseUrl": "https://api.zarplata.ru",
      "UserAgent": "MyCompany.MyApp/1.0 (hr@mycompany.com)",
      "ApiKey": ""
    }
  }
}
```

### Registration

```csharp
builder.Services.AddZarplataRuJobBoard(
    builder.Configuration.GetSection("JobBoards:ZarplataRu"));
```

When `ApiKey` is set, the client adds `Authorization: Bearer {ApiKey}`.

## Environment variables

Options bind with the usual `__` separator:

```bash
export JobBoards__HhRu__UserAgent='MyApp/1.0 (dev@example.com)'
export JobBoards__ZarplataRu__ApiKey='your-key-here'
```

## Search parameters — `VacancySearchParams`

Shared across providers (each client maps to provider-specific query params):

| Property | Type | Description |
|----------|------|-------------|
| `Keyword` | `string?` | Search text |
| `City` | `string?` | Numeric area ID or a recognized city name. Unknown names omit the area filter. |
| `SalaryFrom` | `decimal?` | Sends `salary` and `only_with_salary=true` |
| `SalaryTo` | `decimal?` | Reserved. Neither provider sends this field. |
| `Employment` | `EmploymentType?` | Full, Part, Contract, … |
| `Page` | `int` | Zero-based page index (default `0`) |
| `PageSize` | `int` | Items per page (default `20`) |

## Sample configuration

See [`samples/AspNetCoreExample/appsettings.json`](../samples/AspNetCoreExample/appsettings.json) for a complete working example.
