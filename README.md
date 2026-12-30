# JobBoards

[![CI](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml/badge.svg)](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml) · [English](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/README.en.md) · [Релиз 1.0.1](https://github.com/XIRTAX-7/JobBoards/releases/tag/v1.0.1)

Библиотека для .NET 10 ищет вакансии на hh.ru и Zarplata.ru и приводит ответы обоих API к модели `Vacancy`. Через `IJobBoardClient` можно искать вакансии, получать детали по ID или ссылке и извлекать ID из ссылки без сетевого запроса.

## Установка

Скачайте три файла `.nupkg` из релиза в один каталог. Добавьте в проект нужный клиент. Он автоматически подключит `JobBoards.Abstractions` с интерфейсами, моделями и исключениями.

```xml
<PackageReference Include="JobBoards.HhRu" Version="1.0.1" />
```

Для Zarplata.ru укажите `JobBoards.ZarplataRu`. В каталоге проекта восстановите пакеты, подставив путь к скачанным файлам. Второй источник нужен для зависимостей Microsoft.

```bash
dotnet restore --source ./packages --source https://api.nuget.org/v3/index.json
```

## ASP.NET Core

Укажите имя приложения и рабочий адрес для связи в `appsettings.json`. Без контактных данных hh.ru может ответить HTTP 403.

```json
{
  "JobBoards": {
    "HhRu": { "UserAgent": "MyApp/1.0 (contact@example.com)" },
    "ZarplataRu": { "UserAgent": "MyApp/1.0 (contact@example.com)" }
  }
}
```

Пример `Program.cs` для hh.ru. Для Zarplata.ru замените `HhRu` на `ZarplataRu` в пространстве имён, методе регистрации и имени секции. При необходимости задайте ключ через переменную окружения `JobBoards__ZarplataRu__ApiKey`.

```csharp
using JobBoards.Abstractions.Interfaces;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHhRuJobBoard(builder.Configuration.GetSection("JobBoards:HhRu"));

var app = builder.Build();
app.MapGet("/vacancies", (IJobBoardClient client, CancellationToken ct) =>
    client.SearchAsync(new VacancySearchParams
    {
        Keyword = "C# developer",
        City = "1",
        PageSize = 20
    }, ct));
app.Run();
```

Если нужны оба провайдера, зарегистрируйте оба и запрашивайте конкретные типы `HhRuClient` и `ZarplataRuClient`. При запросе одного `IJobBoardClient` контейнер вернёт последний зарегистрированный клиент.

## Работа со ссылками

```csharp
var id = client.ParseIdFromUrl("https://novosibirsk.hh.ru/vacancy/123456789?source=feed");
var vacancy = await client.GetByIdAsync(id, ct);
```

Метод `GetByUrlAsync` объединяет эти операции. Если вакансия отсутствует (HTTP 404), клиент возвращает `null`. При неверном формате ссылки возникает `JobBoardException` с кодом `invalid_vacancy_url`. Для HTTP 429 предусмотрен `JobBoardRateLimitException` с необязательным `RetryAfter`.

## Сборка из исходников

Установите SDK .NET 10. Тесты работают без доступа к сайтам вакансий. Примеры отправляют реальные запросы.

```bash
dotnet restore JobBoards.slnx
dotnet build JobBoards.slnx -c Release --no-restore
dotnet test JobBoards.slnx -c Release --no-build
dotnet pack JobBoards.slnx -c Release --no-build -o ./artifacts
dotnet run --project samples/ConsoleQuickStart -- zarplata
dotnet run --project samples/AspNetCoreExample
```

Документация · [Настройки](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/configuration.md) · [Примеры](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/examples.md) · [Провайдеры](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/supported-job-boards.md) · [Архитектура](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/docs/architecture.md)

[MIT](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/LICENSE) · [История изменений](https://github.com/XIRTAX-7/JobBoards/blob/v1.0.1/CHANGELOG.md)
