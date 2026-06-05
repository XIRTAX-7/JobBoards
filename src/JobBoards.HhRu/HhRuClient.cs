using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using JobBoards.Abstractions.Exceptions;
using JobBoards.Abstractions.Interfaces;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu.Dto;
using JobBoards.HhRu.Mapping;
using JobBoards.HhRu.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobBoards.HhRu;

/// <summary>
/// Клиент публичного API hh.ru для поиска вакансий без OAuth-авторизации.
/// </summary>
/// <remarks>
/// Документация API: https://api.hh.ru/openapi/redoc
/// Регистрируется через <see cref="ServiceCollectionExtensions.AddHhRuJobBoard"/>.
/// </remarks>
public sealed class HhRuClient : IJobBoardClient
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<HhRuOptions> _options;
    private readonly ILogger<HhRuClient> _logger;

    /// <summary>
    /// Regex для парсинга ID вакансии из URL hh.ru.
    /// Поддерживает:
    /// - https://hh.ru/vacancy/123456789
    /// - https://novosibirsk.hh.ru/vacancy/123456789
    /// - https://hh.ru/vacancy/123456789?source=feed
    /// </summary>
    private static readonly Regex VacancyUrlPattern = new(
        @"^https?://(?:[a-z0-9\-]+\.)?hh\.ru/vacancy/(\d+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Словарь городов России с их идентификаторами hh.ru.
    /// Ключ — нормализованное название города (нижний регистр), значение — числовой ID.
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
    /// Создаёт экземпляр <see cref="HhRuClient"/>.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент, настроенный для hh.ru.</param>
    /// <param name="options">Настройки клиента.</param>
    /// <param name="logger">Логгер.</param>
    public HhRuClient(HttpClient httpClient, IOptions<HhRuOptions> options, ILogger<HhRuClient> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<VacancySearchResult> SearchAsync(VacancySearchParams searchParams, CancellationToken cancellationToken = default)
    {
        var url = BuildSearchUrl(searchParams);

        _logger.LogDebug("Выполняется поиск вакансий hh.ru по URL: {Url}", url);

        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        var dto = await response.Content
            .ReadFromJsonAsync<HhVacancySearchResponseDto>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (dto is null)
        {
            _logger.LogWarning("hh.ru вернул null при поиске вакансий");
            return new VacancySearchResult
            {
                Items = [],
                Total = 0,
                Page = searchParams.Page,
                PageSize = searchParams.PageSize
            };
        }

        _logger.LogDebug("hh.ru вернул {Count} вакансий из {Total}", dto.Items.Count, dto.Found);

        return HhRuMapper.MapToSearchResult(dto);
    }

    /// <inheritdoc/>
    public async Task<Vacancy?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var url = $"vacancies/{Uri.EscapeDataString(id)}";

        _logger.LogDebug("Получение вакансии hh.ru по ID: {Id}", id);

        using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);

        if (response.StatusCode is HttpStatusCode.NotFound)
        {
            _logger.LogDebug("Вакансия hh.ru с ID {Id} не найдена", id);
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        var dto = await response.Content
            .ReadFromJsonAsync<HhVacancyDto>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (dto is null)
        {
            _logger.LogWarning("hh.ru вернул null для вакансии ID={Id}", id);
            return null;
        }

        return HhRuMapper.MapToVacancy(dto);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Поддерживаемые форматы URL hh.ru:
    /// <list type="bullet">
    ///   <item><c>https://hh.ru/vacancy/123456789</c></item>
    ///   <item><c>https://novosibirsk.hh.ru/vacancy/123456789</c> — региональный поддомен</item>
    ///   <item><c>https://hh.ru/vacancy/123456789?source=feed&amp;location=CATALOG</c> — query-параметры игнорируются</item>
    /// </list>
    /// </remarks>
    public async Task<Vacancy?> GetByUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        var id = ParseIdFromUrl(url);

        _logger.LogDebug("Получение вакансии hh.ru по URL: {Url} (ID={Id})", url, id);

        return await GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Поддерживаемые форматы URL hh.ru:
    /// <list type="bullet">
    ///   <item><c>https://hh.ru/vacancy/123456789</c></item>
    ///   <item><c>https://novosibirsk.hh.ru/vacancy/123456789</c> — региональный поддомен игнорируется</item>
    ///   <item><c>https://hh.ru/vacancy/123456789?source=feed</c> — query-параметры игнорируются</item>
    /// </list>
    /// </remarks>
    /// <exception cref="JobBoardException">
    /// Выбрасывается если URL не является валидным URL вакансии hh.ru.
    /// </exception>
    public string ParseIdFromUrl(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        var match = VacancyUrlPattern.Match(url);

        if (!match.Success)
        {
            throw new JobBoardException(
                $"URL '{url}' не является валидным URL вакансии hh.ru. " +
                $"Ожидаемый формат: https://hh.ru/vacancy/{{id}} или https://{{region}}.hh.ru/vacancy/{{id}}",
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
        AppendParam("employment", HhRuMapper.MapEmploymentToHhParam(p.Employment));
        AppendParam("page", p.Page.ToString(System.Globalization.CultureInfo.InvariantCulture));
        AppendParam("per_page", p.PageSize.ToString(System.Globalization.CultureInfo.InvariantCulture));

        // Только с зарплатой, если задан от
        if (p.SalaryFrom.HasValue)
        {
            AppendParam("only_with_salary", "true");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Преобразует название города или строковый ID в числовой идентификатор области hh.ru.
    /// </summary>
    private static string? ResolveAreaId(string? city)
    {
        if (city is null) return null;

        // Если уже числовой ID — используем как есть
        if (city.All(char.IsDigit)) return city;

        // Пробуем найти в словаре
        return CityAreaIds.TryGetValue(city, out var areaId) ? areaId : null;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        switch (response.StatusCode)
        {
            case HttpStatusCode.NotFound:
                throw new JobBoardNotFoundException(
                    $"Ресурс hh.ru не найден: {response.RequestMessage?.RequestUri}",
                    errorCode: "not_found");

            case HttpStatusCode.TooManyRequests:
            {
                TimeSpan? retryAfter = null;
                if (response.Headers.RetryAfter?.Delta is { } delta)
                    retryAfter = delta;

                throw new JobBoardRateLimitException(
                    "Превышен лимит запросов к API hh.ru",
                    retryAfter: retryAfter,
                    errorCode: "rate_limit_exceeded");
            }

            case HttpStatusCode.Forbidden:
                throw new JobBoardException(
                    "Доступ к API hh.ru запрещён. Проверьте заголовок User-Agent.",
                    statusCode: 403,
                    errorCode: "forbidden");

            case HttpStatusCode.BadRequest:
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                throw new JobBoardException(
                    $"Некорректный запрос к API hh.ru: {body}",
                    statusCode: 400,
                    errorCode: "bad_request");
            }

            default:
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    throw new JobBoardException(
                        $"Ошибка API hh.ru: HTTP {(int)response.StatusCode}. Ответ: {body}",
                        statusCode: (int)response.StatusCode,
                        errorCode: "api_error");
                }
                break;
        }
    }
}
