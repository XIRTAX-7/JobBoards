using JobBoards.Abstractions.Interfaces;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu;
using JobBoards.ZarplataRu;

var builder = WebApplication.CreateBuilder(args);

var jobBoardsSection = builder.Configuration.GetSection("JobBoards");
var defaultProvider = jobBoardsSection["DefaultProvider"] ?? "HhRu";

switch (defaultProvider)
{
    case "ZarplataRu":
        builder.Services.AddZarplataRuJobBoard(jobBoardsSection.GetSection("ZarplataRu"));
        break;
    default:
        builder.Services.AddHhRuJobBoard(jobBoardsSection.GetSection("HhRu"));
        break;
}

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "JobBoards AspNetCoreExample",
    provider = defaultProvider,
    endpoints = new[]
    {
        "GET /vacancies/search?keyword=C%23&city=1&page=0&pageSize=10",
        "GET /vacancies/by-url?url=https://hh.ru/vacancy/123456789"
    }
}));

app.MapGet("/vacancies/search", async (
    IJobBoardClient client,
    string? keyword,
    string? city,
    int page = 0,
    int pageSize = 20,
    CancellationToken cancellationToken = default) =>
{
    try
    {
        var result = await client.SearchAsync(new VacancySearchParams
        {
            Keyword = keyword,
            City = city,
            Page = page,
            PageSize = pageSize
        }, cancellationToken);

        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            title: "Job board API error",
            statusCode: ex is JobBoards.Abstractions.Exceptions.JobBoardException jbe && jbe.StatusCode.HasValue
                ? jbe.StatusCode.Value
                : StatusCodes.Status502BadGateway);
    }
});

app.MapGet("/vacancies/by-url", async (
    IJobBoardClient client,
    string url,
    CancellationToken cancellationToken = default) =>
{
    if (string.IsNullOrWhiteSpace(url))
        return Results.BadRequest(new { error = "Query parameter 'url' is required." });

    try
    {
        var vacancy = await client.GetByUrlAsync(url, cancellationToken);
        return vacancy is null ? Results.NotFound() : Results.Ok(vacancy);
    }
    catch (JobBoards.Abstractions.Exceptions.JobBoardException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            title: "Invalid vacancy URL or API error",
            statusCode: ex.StatusCode ?? StatusCodes.Status400BadRequest);
    }
});

app.Run();
