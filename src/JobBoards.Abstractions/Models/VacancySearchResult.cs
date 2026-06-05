namespace JobBoards.Abstractions.Models;

/// <summary>
/// Результат поиска вакансий с пагинацией.
/// </summary>
public sealed class VacancySearchResult
{
    /// <summary>Список вакансий на текущей странице.</summary>
    public IReadOnlyList<Vacancy> Items { get; init; } = [];

    /// <summary>Общее число найденных вакансий (по всем страницам).</summary>
    public int Total { get; init; }

    /// <summary>Текущий номер страницы (0-based).</summary>
    public int Page { get; init; }

    /// <summary>Количество элементов на странице.</summary>
    public int PageSize { get; init; }
}
