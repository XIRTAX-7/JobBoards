using System.Text.Json.Serialization;

namespace JobBoards.HhRu.Dto;

/// <summary>
/// DTO ответа на поиск вакансий из API hh.ru (GET /vacancies).
/// </summary>
public sealed class HhVacancySearchResponseDto
{
    /// <summary>Список вакансий на текущей странице.</summary>
    [JsonPropertyName("items")]
    public List<HhVacancyDto> Items { get; init; } = [];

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
