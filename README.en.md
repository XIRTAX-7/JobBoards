# JobBoards

[![CI](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml/badge.svg)](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml) · [Русский](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/README.md) · [Release 1.0.1](https://github.com/XIRTAX-7/JobBoards/releases/tag/v1.0.1)

JobBoards is a .NET 10 library for searching hh.ru and Zarplata.ru. Both clients map API responses to the same `Vacancy` model. Use `IJobBoardClient` to search, fetch a vacancy by ID or URL, or extract the ID from a link offline.

## Installation

Download the three `.nupkg` files from the release into one directory. Reference the provider you need. It brings in `JobBoards.Abstractions` with the interfaces, models and exceptions.

```xml
<PackageReference Include="JobBoards.HhRu" Version="1.0.1" />
```

For Zarplata.ru, use `JobBoards.ZarplataRu`. From the project directory, restore using the path to your downloads and nuget.org for Microsoft dependencies.

```bash
dotnet restore --source ./packages --source https://api.nuget.org/v3/index.json
```

## ASP.NET Core

Set your application name and a monitored contact address in `appsettings.json`. hh.ru may return HTTP 403 if contact details are missing.

```json
{
  "JobBoards": {
    "HhRu": { "UserAgent": "MyApp/1.0 (contact@example.com)" },
    "ZarplataRu": { "UserAgent": "MyApp/1.0 (contact@example.com)" }
  }
}
```

This `Program.cs` uses hh.ru. For Zarplata.ru replace `HhRu` with `ZarplataRu` in the namespace, registration method and configuration section. Set the optional token using `JobBoards__ZarplataRu__ApiKey`.

```csharp
using JobBoards.Abstractions.Interfaces;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHhRuJobBoard(builder.Configuration.GetSection("JobBoards:HhRu"));

var app = builder.Build();
app.MapGet("/vacancies", (IJobBoardClient client, CancellationToken ct) =>
    client.SearchAsync(new VacancySearchParams
    {
        Keyword = "C# developer",
        City = "1",
        PageSize = 20
    }, ct));
app.Run();
```

To use both providers, register both and resolve the concrete `HhRuClient` and `ZarplataRuClient` types. Resolving a single `IJobBoardClient` returns the last registration.

## Vacancy links

```csharp
var id = client.ParseIdFromUrl("https://novosibirsk.hh.ru/vacancy/123456789?source=feed");
var vacancy = await client.GetByIdAsync(id, ct);
```

Use `GetByUrlAsync` to combine these operations. A missing vacancy (HTTP 404) returns `null`. Invalid link formats raise `JobBoardException` with code `invalid_vacancy_url`. HTTP 429 raises `JobBoardRateLimitException` with an optional `RetryAfter` value.

## Build from source

Install the .NET 10 SDK. Unit tests run offline. The samples make live API requests.

```bash
dotnet restore JobBoards.slnx
dotnet build JobBoards.slnx -c Release --no-restore
dotnet test JobBoards.slnx -c Release --no-build
dotnet pack JobBoards.slnx -c Release --no-build -o ./artifacts
dotnet run --project samples/ConsoleQuickStart -- zarplata
dotnet run --project samples/AspNetCoreExample
```

Documentation · [Configuration](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/configuration.md) · [Examples](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/examples.md) · [Providers](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/supported-job-boards.md) · [Architecture](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/architecture.md)

[MIT](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/LICENSE) · [Changelog](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/CHANGELOG.md)
