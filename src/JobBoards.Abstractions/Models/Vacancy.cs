namespace JobBoards.Abstractions.Models;

/// <summary>
/// Доменная модель вакансии, нормализованная из любого источника job board.
/// </summary>
public sealed class Vacancy
{
    /// <summary>Уникальный идентификатор вакансии в источнике.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Название вакансии.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Полное описание вакансии (HTML или plain text).</summary>
    public string? Description { get; init; }

    /// <summary>Диапазон зарплаты.</summary>
    public SalaryRange? Salary { get; init; }

    /// <summary>Название работодателя.</summary>
    public string? Employer { get; init; }

    /// <summary>Список ключевых навыков.</summary>
    public IReadOnlyList<string> Skills { get; init; } = [];

    /// <summary>Ссылка на страницу вакансии.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>Дата и время публикации вакансии.</summary>
    public DateTimeOffset? PublishedAt { get; init; }

    /// <summary>Тип занятости.</summary>
    public EmploymentType? Employment { get; init; }
}

/// <summary>
/// Диапазон зарплаты для вакансии.
/// </summary>
public sealed class SalaryRange
{
    /// <summary>Минимальная зарплата.</summary>
    public decimal? From { get; init; }

    /// <summary>Максимальная зарплата.</summary>
    public decimal? To { get; init; }

    /// <summary>Код валюты (например, RUR, USD).</summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Если <c>true</c> — зарплата указана до вычета налогов (gross),
    /// если <c>false</c> — после (net).
    /// </summary>
    public bool? Gross { get; init; }
}
