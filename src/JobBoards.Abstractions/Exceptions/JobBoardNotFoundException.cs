namespace JobBoards.Abstractions.Exceptions;

/// <summary>
/// Исключение, выбрасываемое когда вакансия или ресурс не найдены (HTTP 404).
/// </summary>
public sealed class JobBoardNotFoundException : JobBoardException
{
    /// <summary>
    /// Создаёт новый экземпляр <see cref="JobBoardNotFoundException"/>.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="errorCode">Код ошибки API.</param>
    /// <param name="innerException">Исходное исключение.</param>
    public JobBoardNotFoundException(
        string message,
        string? errorCode = null,
        Exception? innerException = null)
        : base(message, statusCode: 404, errorCode, innerException)
    {
    }
}
