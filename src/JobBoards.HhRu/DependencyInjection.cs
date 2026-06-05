using JobBoards.Abstractions.Interfaces;
using JobBoards.HhRu.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JobBoards.HhRu;

/// <summary>
/// Методы расширения для регистрации клиента hh.ru в DI-контейнере.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует клиент hh.ru API.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">
    /// Секция конфигурации, соответствующая <see cref="HhRuOptions"/>
    /// (например, <c>configuration.GetSection("JobBoards:HhRu")</c>).
    /// </param>
    /// <returns>Коллекция сервисов для цепочки вызовов.</returns>
    /// <example>
    /// <code>
    /// services.AddHhRuJobBoard(configuration.GetSection("JobBoards:HhRu"));
    /// </code>
    /// </example>
    public static IServiceCollection AddHhRuJobBoard(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<HhRuOptions>(configuration);

        services.AddHttpClient<HhRuClient>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<HhRuOptions>>().Value;

            client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + '/');

            // hh.ru требует заголовок User-Agent с контактными данными
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", opts.UserAgent);
            client.DefaultRequestHeaders.TryAddWithoutValidation("HH-User-Agent", opts.UserAgent);

            client.DefaultRequestHeaders.Accept.TryParseAdd("application/json");
        });

        services.AddScoped<IJobBoardClient, HhRuClient>();

        return services;
    }
}
