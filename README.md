# JobBoards

[![CI](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml/badge.svg)](https://github.com/XIRTAX-7/JobBoards/actions/workflows/ci.yml)

**English:** [README.en.md](README.en.md)

.NET-библиотека для получения вакансий с российских job board и нормализации их в единую доменную модель. Подходит и для портфолио, и для реального использования: общие абстракции, DI, типизированные ошибки, парсинг URL и unit-тесты.

**Поддерживаемые провайдеры:** [hh.ru](https://hh.ru) · [Zarplata.ru](https://zarplata.ru)

> **Важно:** публичные API job board могут ограничивать доступ (HTTP 403). Unit-тесты работают offline; live-запросы в samples могут падать — это ожидаемо.

## Быстрый старт

```bash
git clone https://github.com/XIRTAX-7/JobBoards.git
cd JobBoards
dotnet build JobBoards.slnx
dotnet test JobBoards.slnx
```

### Установка пакетов (после публикации в NuGet)

```bash
dotnet add package JobBoards.HhRu
# или
dotnet add package JobBoards.ZarplataRu
```

Для локальной разработки — ссылка на проекты из `src/`.

## Использование

### Регистрация через DI (ASP.NET Core)

```csharp
builder.Services.AddHhRuJobBoard(
    builder.Configuration.GetSection("JobBoards:HhRu"));
```

`appsettings.json`:

```json
{
  "JobBoards": {
    "HhRu": {
      "BaseUrl": "https://api.hh.ru",
      "UserAgent": "MyApp/1.0 (contact@example.com)"
    }
  }
}
```

hh.ru требует осмысленный заголовок `User-Agent` с контактными данными.

### Поиск вакансий

```csharp
public class VacancyService(IJobBoardClient client)
{
    public async Task<VacancySearchResult> SearchAsync(CancellationToken ct)
    {
        return await client.SearchAsync(new VacancySearchParams
        {
            Keyword = "C# developer",
            City = "1",       // Москва (area id hh.ru)
            SalaryFrom = 150_000,
            PageSize = 20
        }, ct);
    }
}
```

### Получение вакансии по URL

```csharp
var vacancy = await client.GetByUrlAsync(
    "https://hh.ru/vacancy/123456789?source=feed");

// Или только парсинг ID (без HTTP-запроса):
var id = client.ParseIdFromUrl("https://novosibirsk.hh.ru/vacancy/123456789");
```

## Пакеты

| Пакет | Описание |
|-------|----------|
| `JobBoards.Abstractions` | `IJobBoardClient`, модели, исключения |
| `JobBoards.HhRu` | клиент API hh.ru + DI-расширения |
| `JobBoards.ZarplataRu` | клиент API Zarplata.ru + DI-расширения |

## Возможности

- **Единый контракт** — один интерфейс `IJobBoardClient` для всех провайдеров
- **Нормализованная модель** — `Vacancy`, `SalaryRange`, `EmploymentType` независимо от источника
- **DI из коробки** — `AddHhRuJobBoard` / `AddZarplataRuJobBoard` с `IOptions`
- **Парсинг URL** — извлечение ID из полных ссылок (региональные поддомены, query-параметры)
- **Типизированные ошибки** — `JobBoardException`, `JobBoardNotFoundException`, `JobBoardRateLimitException`
- **XML-документация** — публичный API задокументирован для IDE и NuGet

## Что реализовано

Проект демонстрирует:

1. **Абстракция провайдеров** — общий `IJobBoardClient` поверх разных API job board
2. **Маппинг DTO → domain** — отдельные DTO-слои и мапперы в общую модель `Vacancy`
3. **HttpClient + DI** — typed clients, привязка options, structured logging
4. **Обработка ошибок** — маппинг HTTP-статусов (404, 403, 429) в доменные исключения
5. **Покрытие тестами** — мапперы, парсинг URL (валидные/невалидные), валидация параметров поиска
6. **NuGet-ready** — `dotnet pack` собирает пакеты `JobBoards.*` с символами

## Примеры

| Проект | Описание |
|--------|----------|
| [`samples/ConsoleQuickStart`](samples/ConsoleQuickStart) | Минимальное консольное приложение: поиск + получение по URL |
| [`samples/AspNetCoreExample`](samples/AspNetCoreExample) | Web API: `/vacancies/search` и `/vacancies/by-url` |

```bash
dotnet run --project samples/ConsoleQuickStart
dotnet run --project samples/AspNetCoreExample
```

## Документация

- [Архитектура](docs/architecture.md)
- [Поддерживаемые job board](docs/supported-job-boards.md)
- [Конфигурация](docs/configuration.md)
- [Примеры](docs/examples.md)

## Сборка и тесты

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet pack -c Release -o ./artifacts
```

## Лицензия

MIT — см. [LICENSE](LICENSE).
