namespace JobBoards.ZarplataRu.Options;

/// <summary>
/// Настройки клиента zarplata.ru API.
/// </summary>
/// <remarks>
/// zarplata.ru использует движок hh.ru, поэтому API практически идентичен.
/// </remarks>
public sealed class ZarplataRuOptions
{
    /// <summary>
    /// Базовый URL API zarplata.ru.
    /// </summary>
    /// <value>По умолчанию <c>https://api.zarplata.ru</c>.</value>
    public string BaseUrl { get; set; } = "https://api.zarplata.ru";

    /// <summary>
    /// Опциональный API-ключ для аутентификации.
    /// Базовый поиск работает без него.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// Значение заголовка <c>User-Agent</c>.
    /// </summary>
    /// <value>По умолчанию <c>InterviewCoder/1.0</c>.</value>
    public string UserAgent { get; set; } = "InterviewCoder/1.0";
}
