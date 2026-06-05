using JobBoards.Abstractions.Models;

namespace JobBoards.Abstractions.Interfaces;

/// <summary>
/// Контракт клиента для взаимодействия с job board.
/// </summary>
public interface IJobBoardClient
{
    /// <summary>
    /// Выполняет поиск вакансий по заданным параметрам.
    /// </summary>
    /// <param name="searchParams">Параметры поиска.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Страница результатов поиска.</returns>
    /// <exception cref="JobBoards.Abstractions.Exceptions.JobBoardException">
    /// Выбрасывается при ошибке API job board.
    /// </exception>
    Task<VacancySearchResult> SearchAsync(VacancySearchParams searchParams, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает полную информацию о вакансии по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор вакансии в источнике (числовой ID).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Вакансия или <c>null</c>, если не найдена.</returns>
    /// <exception cref="JobBoards.Abstractions.Exceptions.JobBoardException">
    /// Выбрасывается при ошибке API job board.
    /// </exception>
    Task<Vacancy?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает полную информацию о вакансии по полному URL страницы.
    /// Метод внутри вызывает <see cref="ParseIdFromUrl"/> для извлечения ID,
    /// затем делает запрос к API.
    /// </summary>
    /// <param name="url">
    /// Полный URL вакансии, например:
    /// <c>https://hh.ru/vacancy/123456789</c> или
    /// <c>https://novosibirsk.hh.ru/vacancy/123456789?source=feed</c>.
    /// </param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Вакансия или <c>null</c>, если не найдена (HTTP 404).</returns>
    /// <exception cref="JobBoards.Abstractions.Exceptions.JobBoardException">
    /// Выбрасывается если URL не принадлежит данному job board или имеет неверный формат.
    /// </exception>
    Task<Vacancy?> GetByUrlAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Извлекает числовой идентификатор вакансии из полного URL страницы.
    /// </summary>
    /// <param name="url">
    /// Полный URL вакансии, например:
    /// <c>https://hh.ru/vacancy/123456789</c> или
    /// <c>https://novosibirsk.hh.ru/vacancy/123456789?source=feed&amp;location=CATALOG</c>.
    /// Региональные поддомены и query-параметры игнорируются.
    /// </param>
    /// <returns>Числовой ID вакансии в виде строки, например <c>"123456789"</c>.</returns>
    /// <exception cref="JobBoards.Abstractions.Exceptions.JobBoardException">
    /// Выбрасывается если:
    /// <list type="bullet">
    ///   <item>URL не принадлежит данному job board (неверный домен)</item>
    ///   <item>URL не содержит сегмента <c>/vacancy/{id}</c></item>
    ///   <item>URL имеет некорректный формат (не валидный URI)</item>
    /// </list>
    /// </exception>
    string ParseIdFromUrl(string url);
}
