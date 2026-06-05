using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using JobBoards.Abstractions.Exceptions;
using JobBoards.Abstractions.Interfaces;
using JobBoards.Abstractions.Models;
using JobBoards.ZarplataRu.Dto;
using JobBoards.ZarplataRu.Mapping;
using JobBoards.ZarplataRu.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobBoards.ZarplataRu;

/// <summary>
/// Клиент публичного API zarplata.ru для поиска вакансий без OAuth-авторизации.
/// </summary>
/// <remarks>
/// zarplata.ru использует тот же движок, что и hh.ru,
/// поэтому API практически идентично: те же эндпоинты, те же поля ответов.
/// Регистрируется через <see cref="ServiceCollectionExtensions.AddZarplataRuJobBoard"/>.
/// </remarks>
public sealed class ZarplataRuClient : IJobBoardClient
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<ZarplataRuOptions> _options;
    private readonly ILogger<ZarplataRuClient> _logger;

    /// <summary>
    /// Regex для парсинга ID вакансии из URL zarplata.ru.
    /// Поддерживает:
    /// - https://zarplata.ru/vacancy/131062255
    /// - https://novosibirsk.zarplata.ru/vacancy/131062255
    /// - https://zarplata.ru/vacancy/131062255?location=RAINBOW_CATALOG&amp;source=feed
    /// </summary>
    private static readonly Regex VacancyUrlPattern = new(
        @"^https?://(?:[a-z0-9\-]+\.)?zarplata\.ru/vacancy/(\d+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Словарь городов с их идентификаторами для zarplata.ru (аналогично hh.ru).
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> CityAreaIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["москва"] = "1",
        ["moscow"] = "1",
        ["санкт-петербург"] = "2",
        ["спб"] = "2",
        ["saint-petersburg"] = "2",
        ["st. petersburg"] = "2",
        ["новосибирск"] = "4",
        ["екатеринбург"] = "3",
        ["казань"] = "88",
        ["нижний новгород"] = "66",
        ["красноярск"] = "54",
        ["челябинск"] = "104",
        ["омск"] = "68",
        ["самара"] = "78",
        ["уфа"] = "99",
        ["ростов-на-дону"] = "76",
        ["волгоград"] = "24",
        ["краснодар"] = "53",
        ["пермь"] = "72",
        ["воронеж"] = "26",
        ["россия"] = "113"
    };

    /// <summary>
    /// Создаёт экземпляр <see cref="ZarplataRuClient"/>.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент, настроенный для zarplata.ru.</param>
    /// <param name="options">Настройки клиента.</param>
    /// <param name="logger">Логгер.</param>
    public ZarplataRuClient(HttpClient httpClient, IOptions<ZarplataRuOptions> options, ILogger<ZarplataRuClient> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<VacancySearchResult> SearchAsync(VacancySearchParams searchParams, CancellationToken cancellationToken = default)
    {
        var url = BuildSearchUrl(searchParams);

        _logger.LogDebug("Выполняется поиск вакансий zarplata.ru по URL: {Url}", url);

        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        var dto = await response.Content
            .ReadFromJsonAsync<ZpVacancySearchResponseDto>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (dto is null)
        {
            _logger.LogWarning("zarplata.ru вернул null при поиске вакансий");
            return new VacancySearchResult
            {
                Items = [],
                Total = 0,
                Page = searchParams.Page,
                PageSize = searchParams.PageSize
            };
        }

        _logger.LogDebug("zarplata.ru вернул {Count} вакансий из {Total}", dto.Items.Count, dto.Found);

        return ZarplataRuMapper.MapToSearchResult(dto);
    }

    /// <inheritdoc/>
    public async Task<Vacancy?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var url = $"vacancies/{Uri.EscapeDataString(id)}";

        _logger.LogDebug("Получение вакансии zarplata.ru по ID: {Id}", id);

        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);

        if (response.StatusCode is HttpStatusCode.NotFound)
        {
            _logger.LogDebug("Вакансия zarplata.ru с ID {Id} не найдена", id);
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        var dto = await response.Content
            .ReadFromJsonAsync<ZpVacancyDto>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (dto is null)
        {
            _logger.LogWarning("zarplata.ru вернул null для вакансии ID={Id}", id);
            return null;
        }

        return ZarplataRuMapper.MapToVacancy(dto);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Поддерживаемые форматы URL zarplata.ru:
    /// <list type="bullet">
    ///   <item><c>https://zarplata.ru/vacancy/131062255</c></item>
    ///   <item><c>https://novosibirsk.zarplata.ru/vacancy/131062255</c> — региональный поддомен</item>
    ///   <item><c>https://zarplata.ru/vacancy/131062255?location=RAINBOW_CATALOG&amp;source=feed</c> — query-параметры игнорируются</item>
    /// </list>
    /// </remarks>
    public async Task<Vacancy?> GetByUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        var id = ParseIdFromUrl(url);

        _logger.LogDebug("Получение вакансии zarplata.ru по URL: {Url} (ID={Id})", url, id);

        return await GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Поддерживаемые форматы URL zarplata.ru:
    /// <list type="bullet">
    ///   <item><c>https://zarplata.ru/vacancy/131062255</c></item>
    ///   <item><c>https://novosibirsk.zarplata.ru/vacancy/131062255</c> — региональный поддомен игнорируется</item>
    ///   <item><c>https://zarplata.ru/vacancy/131062255?location=RAINBOW_CATALOG&amp;source=feed</c> — query-параметры игнорируются</item>
    /// </list>
    /// </remarks>
    /// <exception cref="JobBoardException">
    /// Выбрасывается если URL не является валидным URL вакансии zarplata.ru.
    /// </exception>
    public string ParseIdFromUrl(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        var match = VacancyUrlPattern.Match(url);

        if (!match.Success)
        {
            throw new JobBoardException(
                $"URL '{url}' не является валидным URL вакансии zarplata.ru. " +
                $"Ожидаемый формат: https://zarplata.ru/vacancy/{{id}} или https://{{region}}.zarplata.ru/vacancy/{{id}}",
                errorCode: "invalid_vacancy_url");
        }

        return match.Groups[1].Value;
    }

    private string BuildSearchUrl(VacancySearchParams p)
    {
        var sb = new StringBuilder("vacancies?");
        var first = true;

        void AppendParam(string name, string? value)
        {
            if (value is null) return;
            if (!first) sb.Append('&');
            sb.Append(Uri.EscapeDataString(name));
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(value));
            first = false;
        }

        AppendParam("text", p.Keyword);
        AppendParam("area", ResolveAreaId(p.City));
        AppendParam("salary", p.SalaryFrom?.ToString("F0", System.Globalization.CultureInfo.InvariantCulture));
        AppendParam("employment", ZarplataRuMapper.MapEmploymentToApiParam(p.Employment));
        AppendParam("page", p.Page.ToString(System.Globalization.CultureInfo.InvariantCulture));
        AppendParam("per_page", p.PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture));

        if (p.SalaryFrom.HasValue)
        {
            AppendParam("only_with_salary", "true");
        }

        // Если задан API-ключ, добавляем его
        var apiKey = _options.Value.ApiKey;
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            AppendParam("api_key", apiKey);
        }

        return sb.ToString();
    }

    private static string? ResolveAreaId(string? city)
    {
        if (city is null) return null;

        if (city.All(char.IsDigit)) return city;

        return CityAreaIds.TryGetValue(city, out var areaId) ? areaId : null;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        switch (response.StatusCode)
        {
            case HttpStatusCode.NotFound:
                throw new JobBoardNotFoundException(
                    $"Ресурс zarplata.ru не найден: {response.RequestMessage?.RequestUri}",
                    errorCode: "not_found");

            case HttpStatusCode.TooManyRequests:
            {
                TimeSpan? retryAfter = null;
                if (response.Headers.RetryAfter?.Delta is { } delta)
                    retryAfter = delta;

                throw new JobBoardRateLimitException(
                    "Превышен лимит запросов к API zarplata.ru",
                    retryAfter: retryAfter,
                    errorCode: "rate_limit_exceeded");
            }

            case HttpStatusCode.Forbidden:
                throw new JobBoardException(
                    "Доступ к API zarplata.ru запрещён. Проверьте заголовок User-Agent и API-ключ.",
                    statusCode: 403,
                    errorCode: "forbidden");

            case HttpStatusCode.BadRequest:
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                throw new JobBoardException(
                    $"Некорректный запрос к API zarplata.ru: {body}",
                    statusCode: 400,
                    errorCode: "bad_request");
            }

            default:
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    throw new JobBoardException(
                        $"Ошибка API zarplata.ru: HTTP {(int)response.StatusCode}. Ответ: {body}",
                        statusCode: (int)response.StatusCode,
                        errorCode: "api_error");
                }
                break;
        }
    }
}
