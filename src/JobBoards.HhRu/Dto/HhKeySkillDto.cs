using System.Text.Json.Serialization;

namespace JobBoards.HhRu.Dto;

/// <summary>
/// DTO ключевого навыка из API hh.ru.
/// </summary>
public sealed class HhKeySkillDto
{
    /// <summary>Название навыка.</summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}
