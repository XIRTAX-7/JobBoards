using System.Text.Json.Serialization;

namespace JobBoards.ZarplataRu.Dto;

/// <summary>
/// DTO зарплаты из API zarplata.ru.
/// </summary>
public sealed class ZpSalaryDto
{
    /// <summary>Минимальная зарплата.</summary>
    [JsonPropertyName("from")]
    public decimal? From { get; init; }

    /// <summary>Максимальная зарплата.</summary>
    [JsonPropertyName("to")]
    public decimal? To { get; init; }

    /// <summary>Код валюты (RUR, USD, EUR и т.д.).</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary><c>true</c> — gross (до вычета налогов), <c>false</c> — net.</summary>
    [JsonPropertyName("gross")]
    public bool? Gross { get; init; }
}
