using JobBoards.Abstractions.Interfaces;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu;
using JobBoards.ZarplataRu;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

// Choose provider: "hh" or "zarplata"
var providerName = args.Length > 0 ? args[0].ToLowerInvariant() : "hh";

var services = new ServiceCollection();
services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information));

var useZarplata = providerName is "zarplata" or "zp";
if (useZarplata)
{
    services.AddZarplataRuJobBoard(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["BaseUrl"] = "https://api.zarplata.ru",
            ["UserAgent"] = "JobBoards-Sample/1.0 (your-email@example.com)"
        })
        .Build());
}
else
{
    services.AddHhRuJobBoard(new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["BaseUrl"] = "https://api.hh.ru",
            ["UserAgent"] = "JobBoards-Sample/1.0 (your-email@example.com)"
        })
        .Build());
}

await using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var client = scope.ServiceProvider.GetRequiredService<IJobBoardClient>();

Console.WriteLine($"JobBoards ConsoleQuickStart — provider: {providerName}");
Console.WriteLine(new string('-', 60));

try
{
    // 1. Search vacancies
    Console.WriteLine("Searching for 'C# developer' vacancies...");
    var searchResult = await client.SearchAsync(new VacancySearchParams
    {
        Keyword = "C# developer",
        City = "1", // Moscow (hh.ru area id)
        PageSize = 3
    });

    Console.WriteLine($"Found {searchResult.Total} vacancies (showing {searchResult.Items.Count}):");
    foreach (var item in searchResult.Items)
    {
        PrintVacancySummary(item);
    }

    // 2. Get vacancy by URL (uses first result if available)
    if (searchResult.Items.Count > 0 && !string.IsNullOrEmpty(searchResult.Items[0].Url))
    {
        Console.WriteLine();
        Console.WriteLine($"Fetching full vacancy by URL: {searchResult.Items[0].Url}");
        var vacancy = await client.GetByUrlAsync(searchResult.Items[0].Url);
        if (vacancy is not null)
        {
            PrintVacancyDetails(vacancy);
        }
    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine();
    Console.WriteLine("API request failed (this is expected if the public API is restricted):");
    Console.WriteLine(ex.Message);
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine("Demonstrating URL parsing (works offline):");
    var sampleUrl = useZarplata
        ? "https://zarplata.ru/vacancy/123456789?source=feed"
        : "https://hh.ru/vacancy/123456789?source=feed";
    Console.WriteLine($"  URL: {sampleUrl}");
    Console.WriteLine($"  Parsed ID: {client.ParseIdFromUrl(sampleUrl)}");
}

static void PrintVacancySummary(Vacancy v)
{
    var salary = v.Salary is { } s
        ? $"{s.From:N0}–{s.To:N0} {s.Currency}"
        : "not specified";
    Console.WriteLine($"  [{v.Id}] {v.Title} — {v.Employer ?? "unknown employer"} ({salary})");
}

static void PrintVacancyDetails(Vacancy v)
{
    Console.WriteLine(new string('-', 60));
    Console.WriteLine($"Title:    {v.Title}");
    Console.WriteLine($"Employer: {v.Employer}");
    Console.WriteLine($"URL:      {v.Url}");
    Console.WriteLine($"Skills:   {(v.Skills.Count > 0 ? string.Join(", ", v.Skills) : "—")}");
    Console.WriteLine($"Published:{v.PublishedAt?.ToString("u") ?? "—"}");
    if (v.Description?.Length > 200)
        Console.WriteLine($"Description (truncated): {v.Description[..200]}...");
    else if (v.Description is not null)
        Console.WriteLine($"Description: {v.Description}");
}
