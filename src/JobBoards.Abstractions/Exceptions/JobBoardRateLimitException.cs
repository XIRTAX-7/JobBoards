namespace JobBoards.Abstractions.Exceptions;

/// <summary>
/// Исключение, выбрасываемое при превышении лимита запросов к API (HTTP 429).
/// </summary>
public sealed class JobBoardRateLimitException : JobBoardException
{
    /// <summary>
    /// Время, через которое можно повторить запрос (если предоставлено сервером).
    /// </summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>
    /// Создаёт новый экземпляр <see cref="JobBoardRateLimitException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="retryAfter">Время до следующей попытки.</param>
    /// <param name="errorCode">Код ошибки API.</param>
    /// <param name="innerException">Исходное исключение.</param>
    public JobBoardRateLimitException(
        string message,
        TimeSpan? retryAfter = null,
        string? errorCode = null,
        Exception? innerException = null)
        : base(message, statusCode: 429, errorCode, innerException)
    {
        RetryAfter = retryAfter;
    }
}
