namespace JobBoards.HhRu.Options;

/// <summary>
/// Настройки клиента hh.ru API.
/// </summary>
public sealed class HhRuOptions
{
    /// <summary>
    /// Базовый URL API hh.ru.
    /// </summary>
    /// <value>По умолчанию <c>https://api.hh.ru</c>.</value>
    public string BaseUrl { get; set; } = "https://api.hh.ru";

    /// <summary>
    /// Значение заголовка <c>User-Agent</c>.
    /// hh.ru требует включить контактный email разработчика.
    /// </summary>
    /// <value>По умолчанию <c>InterviewCoder/1.0</c>.</value>
    public string UserAgent { get; set; } = "InterviewCoder/1.0";
}
