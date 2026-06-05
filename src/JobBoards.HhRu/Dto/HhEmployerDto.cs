using System.Text.Json.Serialization;

namespace JobBoards.HhRu.Dto;

/// <summary>
/// DTO работодателя из API hh.ru.
/// </summary>
public sealed class HhEmployerDto
{
    /// <summary>Идентификатор работодателя.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Название компании-работодателя.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>URL страницы работодателя на hh.ru.</summary>
    [JsonPropertyName("alternate_url")]
    public string? AlternateUrl { get; init; }
}
