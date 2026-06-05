using JobBoards.Abstractions.Models;
using JobBoards.ZarplataRu.Dto;

namespace JobBoards.ZarplataRu.Mapping;

/// <summary>
/// Маппер из DTO zarplata.ru в доменные модели <see cref="JobBoards.Abstractions"/>.
/// </summary>
public static class ZarplataRuMapper
{
    /// <summary>
    /// Маппинг zarplata.ru ответа на поиск вакансий в доменную модель <see cref="VacancySearchResult"/>.
    /// </summary>
    /// <param name="dto">DTO ответа поиска.</param>
    /// <returns>Нормализованный результат поиска.</returns>
    public static VacancySearchResult MapToSearchResult(ZpVacancySearchResponseDto dto) => new()
    {
        Items = [.. dto.Items.Select(MapToVacancy)],
        Total = dto.Found,
        Page = dto.Page,
        PageSize = dto.PerPage
    };

    /// <summary>
    /// Маппинг DTO вакансии zarplata.ru в доменную модель <see cref="Vacancy"/>.
    /// </summary>
    /// <param name="dto">DTO вакансии.</param>
    /// <returns>Нормализованная вакансия.</returns>
    public static Vacancy MapToVacancy(ZpVacancyDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Name,
        Description = dto.Description,
        Salary = dto.Salary is not null
            ? new SalaryRange
            {
                From = dto.Salary.From,
                To = dto.Salary.To,
                Currency = dto.Salary.Currency,
                Gross = dto.Salary.Gross
            }
            : null,
        Employer = dto.Employer?.Name,
        Skills = dto.KeySkills is { Count: > 0 }
            ? [.. dto.KeySkills.Select(k => k.Name)]
            : [],
        Url = dto.AlternateUrl ?? string.Empty,
        PublishedAt = dto.PublishedAt is not null
            ? DateTimeOffset.Parse(dto.PublishedAt, System.Globalization.CultureInfo.InvariantCulture)
            : null,
        Employment = MapEmployment(dto.Employment?.Id)
    };

    /// <summary>
    /// Маппинг идентификатора типа занятости zarplata.ru в <see cref="EmploymentType"/>.
    /// </summary>
    /// <param name="zpEmploymentId">
    /// Идентификатор из справочника zarplata.ru (аналогично hh.ru):
    /// <list type="bullet">
    ///   <item><term>full</term><description>Полная занятость</description></item>
    ///   <item><term>part</term><description>Частичная занятость</description></item>
    ///   <item><term>contract</term><description>Проектная работа / контракт</description></item>
    ///   <item><term>volunteer</term><description>Волонтёрство</description></item>
    ///   <item><term>probation</term><description>Стажировка</description></item>
    /// </list>
    /// </param>
    /// <returns>Тип занятости или <c>null</c>, если не распознан.</returns>
    public static EmploymentType? MapEmployment(string? zpEmploymentId) =>
        zpEmploymentId?.ToLowerInvariant() switch
        {
            "full" => EmploymentType.Full,
            "part" => EmploymentType.Part,
            "contract" => EmploymentType.Contract,
            "volunteer" => EmploymentType.Volunteer,
            "probation" => EmploymentType.Probation,
            _ => null
        };

    /// <summary>
    /// Маппинг <see cref="EmploymentType"/> в строковый идентификатор API zarplata.ru.
    /// </summary>
    /// <param name="employmentType">Тип занятости.</param>
    /// <returns>Строковый идентификатор для параметра запроса.</returns>
    public static string? MapEmploymentToApiParam(EmploymentType? employmentType) =>
        employmentType switch
        {
            EmploymentType.Full => "full",
            EmploymentType.Part => "part",
            EmploymentType.Contract => "contract",
            EmploymentType.Volunteer => "volunteer",
            EmploymentType.Probation => "probation",
            null => null,
            _ => null
        };
}
