using System.Text.Json.Serialization;

namespace JobBoards.ZarplataRu.Dto;

/// <summary>
/// DTO ответа на поиск вакансий из API zarplata.ru (GET /vacancies).
/// </summary>
public sealed class ZpVacancySearchResponseDto
{
    /// <summary>Список вакансий на текущей странице.</summary>
    [JsonPropertyName("items")]
    public List<ZpVacancyDto> Items { get; init; } = [];

    /// <summary>Общее количество найденных вакансий.</summary>
    [JsonPropertyName("found")]
    public int Found { get; init; }

    /// <summary>Текущий номер страницы (0-based).</summary>
    [JsonPropertyName("page")]
    public int Page { get; init; }

    /// <summary>Количество элементов на странице.</summary>
    [JsonPropertyName("per_page")]
    public int PerPage { get; init; }

    /// <summary>Общее количество страниц.</summary>
    [JsonPropertyName("pages")]
    public int Pages { get; init; }
}
