namespace JobBoards.Abstractions.Exceptions;

/// <summary>
/// Базовое исключение для ошибок при работе с job board API.
/// </summary>
public class JobBoardException : Exception
{
    /// <summary>HTTP-статус код ответа, если применимо.</summary>
    public int? StatusCode { get; }

    /// <summary>Код ошибки из API job board, если предоставлен.</summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// Создаёт новый экземпляр <see cref="JobBoardException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="statusCode">HTTP-статус код.</param>
    /// <param name="errorCode">Код ошибки API.</param>
    /// <param name="innerException">Исходное исключение.</param>
    public JobBoardException(
        string message,
        int? statusCode = null,
        string? errorCode = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}
