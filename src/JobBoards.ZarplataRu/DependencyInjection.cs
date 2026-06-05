using JobBoards.Abstractions.Interfaces;
using JobBoards.ZarplataRu.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JobBoards.ZarplataRu;

/// <summary>
/// Методы расширения для регистрации клиента zarplata.ru в DI-контейнере.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует клиент zarplata.ru API.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">
    /// Секция конфигурации, соответствующая <see cref="ZarplataRuOptions"/>
    /// (например, <c>configuration.GetSection("JobBoards:ZarplataRu")</c>).
    /// </param>
    /// <returns>Коллекция сервисов для цепочки вызовов.</returns>
    /// <example>
    /// <code>
    /// services.AddZarplataRuJobBoard(configuration.GetSection("JobBoards:ZarplataRu"));
    /// </code>
    /// </example>
    public static IServiceCollection AddZarplataRuJobBoard(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ZarplataRuOptions>(configuration);

        services.AddHttpClient<ZarplataRuClient>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<ZarplataRuOptions>>().Value;

            client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + '/');

            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", opts.UserAgent);
            client.DefaultRequestHeaders.Accept.TryParseAdd("application/json");

            // Если задан API-ключ, добавляем его в заголовок авторизации
            if (!string.IsNullOrWhiteSpace(opts.ApiKey))
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {opts.ApiKey}");
            }
        });

        services.AddScoped<IJobBoardClient, ZarplataRuClient>();

        return services;
    }
}
