using System.Text.Json.Serialization;

namespace JobBoards.HhRu.Dto;

/// <summary>
/// DTO справочного элемента hh.ru (тип занятости, тип вакансии и т.д.).
/// </summary>
public sealed class HhDictionaryItemDto
{
    /// <summary>Идентификатор элемента справочника.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Название элемента.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

/// <summary>
/// DTO вакансии из API hh.ru (GET /vacancies/{id}).
/// </summary>
public sealed class HhVacancyDto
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
    public HhSalaryDto? Salary { get; init; }

    /// <summary>Работодатель.</summary>
    [JsonPropertyName("employer")]
    public HhEmployerDto? Employer { get; init; }

    /// <summary>Ключевые навыки.</summary>
    [JsonPropertyName("key_skills")]
    public List<HhKeySkillDto>? KeySkills { get; init; }

    /// <summary>Ссылка на страницу вакансии.</summary>
    [JsonPropertyName("alternate_url")]
    public string? AlternateUrl { get; init; }

    /// <summary>Дата публикации в формате ISO 8601.</summary>
    [JsonPropertyName("published_at")]
    public string? PublishedAt { get; init; }

    /// <summary>Тип занятости (справочный элемент).</summary>
    [JsonPropertyName("employment")]
    public HhDictionaryItemDto? Employment { get; init; }

    /// <summary>Профессиональные роли.</summary>
    [JsonPropertyName("professional_roles")]
    public List<HhDictionaryItemDto>? ProfessionalRoles { get; init; }

    /// <summary>Адрес.</summary>
    [JsonPropertyName("area")]
    public HhDictionaryItemDto? Area { get; init; }
}
