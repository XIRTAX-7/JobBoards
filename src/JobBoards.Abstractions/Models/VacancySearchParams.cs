namespace JobBoards.Abstractions.Models;

/// <summary>
/// Параметры поиска вакансий, независимые от конкретного job board.
/// </summary>
public sealed class VacancySearchParams
{
    /// <summary>Ключевое слово / поисковый запрос.</summary>
    public string? Keyword { get; init; }

    /// <summary>
    /// Название города или числовой ID региона (зависит от реализации клиента).
    /// Для hh.ru — числовой ID (например, "1" = Москва, "2" = СПб, "113" = Россия).
    /// </summary>
    public string? City { get; init; }

    /// <summary>Минимальная желаемая зарплата.</summary>
    public decimal? SalaryFrom { get; init; }

    /// <summary>Максимальная желаемая зарплата.</summary>
    public decimal? SalaryTo { get; init; }

    /// <summary>Тип занятости для фильтрации.</summary>
    public EmploymentType? Employment { get; init; }

    /// <summary>Номер страницы (0-based).</summary>
    public int Page { get; init; } = 0;

    /// <summary>Количество элементов на странице.</summary>
    public int PageSize { get; init; } = 20;
}
