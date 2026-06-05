# Examples

Practical usage patterns for JobBoards.

## Console application

See [`samples/ConsoleQuickStart`](../samples/ConsoleQuickStart).

```bash
dotnet run --project samples/ConsoleQuickStart
dotnet run --project samples/ConsoleQuickStart -- zarplata
```

Minimal registration without ASP.NET:

```csharp
var services = new ServiceCollection();
services.AddLogging(b => b.AddConsole());

services.AddHhRuJobBoard(new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["BaseUrl"] = "https://api.hh.ru",
        ["UserAgent"] = "MyApp/1.0 (me@example.com)"
    })
    .Build());

await using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IJobBoardClient>();
```

## ASP.NET Core Web API

See [`samples/AspNetCoreExample`](../samples/AspNetCoreExample).

```bash
dotnet run --project samples/AspNetCoreExample
```

Endpoints:

```http
GET http://localhost:5080/vacancies/search?keyword=C%23&city=1&pageSize=5
GET http://localhost:5080/vacancies/by-url?url=https://hh.ru/vacancy/123456789
```

## Inject `IJobBoardClient` in a service

```csharp
public sealed class VacancyQueryService(IJobBoardClient client)
{
    public Task<VacancySearchResult> SearchDevelopersAsync(CancellationToken ct) =>
        client.SearchAsync(new VacancySearchParams
        {
            Keyword = ".NET",
            City = "113", // Russia (hh.ru)
            Employment = EmploymentType.Full,
            PageSize = 50
        }, ct);
}
```

## Parse vacancy ID from a shared link

Useful for import flows where users paste a browser URL:

```csharp
try
{
    var id = client.ParseIdFromUrl(userInput);
    var vacancy = await client.GetByIdAsync(id, ct);
}
catch (JobBoardException ex) when (ex.ErrorCode == "invalid_vacancy_url")
{
    // Show validation error to user
}
```

Supported URL variants (hh.ru):

- `https://hh.ru/vacancy/123456789`
- `https://novosibirsk.hh.ru/vacancy/123456789`
- `https://hh.ru/vacancy/123456789?source=feed&location=CATALOG`

## Handle API errors

```csharp
try
{
    var result = await client.SearchAsync(params, ct);
}
catch (JobBoardRateLimitException ex)
{
    var delay = ex.RetryAfter ?? TimeSpan.FromSeconds(60);
    // Schedule retry
}
catch (JobBoardException ex) when (ex.StatusCode == 403)
{
    // Check User-Agent configuration
}
catch (JobBoardException ex)
{
    logger.LogError(ex, "Job board error {Code}", ex.ErrorCode);
}
```

`GetByIdAsync` returns `null` for HTTP 404 (vacancy removed or unknown id) without throwing.

## Pack and reference locally

```bash
dotnet pack -c Release -o ./artifacts
dotnet add package JobBoards.HhRu --source ./artifacts
```

Or project reference during development:

```xml
<ProjectReference Include="..\src\JobBoards.HhRu\JobBoards.HhRu.csproj" />
```

## Offline demonstration

When live API is unavailable, URL parsing and unit tests still validate library behavior:

```csharp
var id = client.ParseIdFromUrl("https://hh.ru/vacancy/999888777");
Assert.Equal("999888777", id);
```

Run tests:

```bash
dotnet test --filter "FullyQualifiedName~ParseIdFromUrl"
dotnet test --filter "FullyQualifiedName~Mapper"
```
