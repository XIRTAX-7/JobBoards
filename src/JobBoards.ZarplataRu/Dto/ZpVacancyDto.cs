using System.Text.Json.Serialization;

namespace JobBoards.ZarplataRu.Dto;

/// <summary>
/// DTO справочного элемента zarplata.ru.
/// </summary>
public sealed class ZpDictionaryItemDto
{
    /// <summary>Идентификатор элемента справочника.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Название элемента.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

/// <summary>
/// DTO работодателя из API zarplata.ru.
/// </summary>
public sealed class ZpEmployerDto
{
    /// <summary>Идентификатор работодателя.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Название компании-работодателя.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>URL страницы работодателя.</summary>
    [JsonPropertyName("alternate_url")]
    public string? AlternateUrl { get; init; }
}

/// <summary>
/// DTO ключевого навыка из API zarplata.ru.
/// </summary>
public sealed class ZpKeySkillDto
{
    /// <summary>Название навыка.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

/// <summary>
/// DTO вакансии из API zarplata.ru (GET /vacancies/{id}).
/// </summary>
/// <remarks>
/// zarplata.ru использует движок hh.ru, структура ответа идентична.
/// </remarks>
public sealed class ZpVacancyDto
{
    /// <summary>Идентификатор вакансии.</summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>Название вакансии.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Описание вакансии в формате HTML.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Зарплата.</summary>
    [JsonPropertyName("salary")]
    public ZpSalaryDto? Salary { get; init; }

    /// <summary>Работодатель.</summary>
    [JsonPropertyName("employer")]
    public ZpEmployerDto? Employer { get; init; }

    /// <summary>Ключевые навыки.</summary>
    [JsonPropertyName("key_skills")]
    public List<ZpKeySkillDto>? KeySkills { get; init; }

    /// <summary>Ссылка на страницу вакансии.</summary>
    [JsonPropertyName("alternate_url")]
    public string? AlternateUrl { get; init; }

    /// <summary>Дата публикации в формате ISO 8601.</summary>
    [JsonPropertyName("published_at")]
    public string? PublishedAt { get; init; }

    /// <summary>Тип занятости (справочный элемент).</summary>
    [JsonPropertyName("employment")]
    public ZpDictionaryItemDto? Employment { get; init; }

    /// <summary>Профессиональные роли.</summary>
    [JsonPropertyName("professional_roles")]
    public List<ZpDictionaryItemDto>? ProfessionalRoles { get; init; }

    /// <summary>Область/регион.</summary>
    [JsonPropertyName("area")]
    public ZpDictionaryItemDto? Area { get; init; }
}
