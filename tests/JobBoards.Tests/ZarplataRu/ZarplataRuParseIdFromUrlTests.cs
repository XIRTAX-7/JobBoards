using FluentAssertions;
using JobBoards.Abstractions.Exceptions;
using JobBoards.ZarplataRu;
using JobBoards.ZarplataRu.Options;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace JobBoards.Tests.ZarplataRu;

/// <summary>
/// Тесты парсинга ID вакансии из URL zarplata.ru.
/// </summary>
public sealed class ZarplataRuParseIdFromUrlTests
{
    private readonly ZarplataRuClient _client;

    public ZarplataRuParseIdFromUrlTests()
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://api.zarplata.ru/") };
        var options = Options.Create(new ZarplataRuOptions());
        var logger = NullLogger<ZarplataRuClient>.Instance;
        _client = new ZarplataRuClient(httpClient, options, logger);
    }

    #region Корректные URL

    [Theory]
    [InlineData("https://zarplata.ru/vacancy/131062255", "131062255")]
    [InlineData("https://zarplata.ru/vacancy/1", "1")]
    [InlineData("https://zarplata.ru/vacancy/999999999", "999999999")]
    public void ParseIdFromUrl_StandardUrl_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("https://novosibirsk.zarplata.ru/vacancy/131062255", "131062255")]
    [InlineData("https://moscow.zarplata.ru/vacancy/100000001", "100000001")]
    [InlineData("https://spb.zarplata.ru/vacancy/200000002", "200000002")]
    [InlineData("https://ekaterinburg.zarplata.ru/vacancy/300000003", "300000003")]
    public void ParseIdFromUrl_RegionalSubdomain_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("https://zarplata.ru/vacancy/131062255?location=RAINBOW_CATALOG&source=feed", "131062255")]
    [InlineData("https://zarplata.ru/vacancy/131062255?source=feed", "131062255")]
    [InlineData("https://zarplata.ru/vacancy/131062255?utm_source=email&utm_medium=vacancy", "131062255")]
    [InlineData("https://novosibirsk.zarplata.ru/vacancy/131062255?location=RAINBOW_CATALOG&source=feed", "131062255")]
    public void ParseIdFromUrl_UrlWithQueryParams_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("http://zarplata.ru/vacancy/123456789", "123456789")]
    [InlineData("HTTP://ZARPLATA.RU/vacancy/123456789", "123456789")]
    public void ParseIdFromUrl_HttpAndCaseInsensitive_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    #endregion

    #region Невалидные URL

    [Theory]
    [InlineData("https://hh.ru/vacancy/123")]
    [InlineData("https://headhunter.ru/vacancy/123")]
    [InlineData("https://example.com/vacancy/123")]
    public void ParseIdFromUrl_WrongPlatformUrl_ThrowsJobBoardException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<JobBoardException>()
           .WithMessage("*zarplata.ru*")
           .And.ErrorCode.Should().Be("invalid_vacancy_url");
    }

    [Theory]
    [InlineData("https://zarplata.ru/employer/123")]
    [InlineData("https://zarplata.ru/resume/123abc")]
    [InlineData("https://zarplata.ru/")]
    [InlineData("https://zarplata.ru/search/vacancy")]
    public void ParseIdFromUrl_NonVacancyPath_ThrowsJobBoardException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<JobBoardException>()
           .And.ErrorCode.Should().Be("invalid_vacancy_url");
    }

    [Theory]
    [InlineData("https://zarplata.ru/vacancy/abc")]
    [InlineData("https://zarplata.ru/vacancy/")]
    [InlineData("https://zarplata.ru/vacancy")]
    public void ParseIdFromUrl_NoNumericId_ThrowsJobBoardException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<JobBoardException>();
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://zarplata.ru/vacancy/123")]
    [InlineData("")]
    public void ParseIdFromUrl_InvalidFormat_ThrowsException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<Exception>();
    }

    [Fact]
    public void ParseIdFromUrl_NullUrl_ThrowsArgumentException()
    {
        var act = () => _client.ParseIdFromUrl(null!);
        act.Should().Throw<ArgumentException>();
    }

    #endregion

    #region Кросс-платформенные тесты

    [Fact]
    public void ParseIdFromUrl_HhRuUrl_ThrowsOnZarplataClient()
    {
        // Убеждаемся что клиент zarplata.ru не принимает URL hh.ru
        var act = () => _client.ParseIdFromUrl("https://hh.ru/vacancy/123456789");
        act.Should().Throw<JobBoardException>()
           .And.ErrorCode.Should().Be("invalid_vacancy_url");
    }

    #endregion
}
