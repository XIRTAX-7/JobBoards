using FluentAssertions;
using JobBoards.Abstractions.Exceptions;
using JobBoards.HhRu;
using JobBoards.HhRu.Options;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace JobBoards.Tests.HhRu;

/// <summary>
/// Тесты парсинга ID вакансии из URL hh.ru.
/// </summary>
public sealed class HhRuParseIdFromUrlTests
{
    private readonly HhRuClient _client;

    public HhRuParseIdFromUrlTests()
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("https://api.hh.ru/") };
        var options = Options.Create(new HhRuOptions());
        var logger = NullLogger<HhRuClient>.Instance;
        _client = new HhRuClient(httpClient, options, logger);
    }

    #region Корректные URL

    [Theory]
    [InlineData("https://hh.ru/vacancy/123456789", "123456789")]
    [InlineData("https://hh.ru/vacancy/1", "1")]
    [InlineData("https://hh.ru/vacancy/999999999", "999999999")]
    public void ParseIdFromUrl_StandardUrl_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("https://novosibirsk.hh.ru/vacancy/131062255", "131062255")]
    [InlineData("https://moscow.hh.ru/vacancy/100000001", "100000001")]
    [InlineData("https://spb.hh.ru/vacancy/200000002", "200000002")]
    [InlineData("https://yekaterinburg.hh.ru/vacancy/300000003", "300000003")]
    public void ParseIdFromUrl_RegionalSubdomain_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("https://hh.ru/vacancy/123456789?source=feed", "123456789")]
    [InlineData("https://hh.ru/vacancy/123456789?source=feed&location=CATALOG", "123456789")]
    [InlineData("https://hh.ru/vacancy/123456789?utm_source=email&utm_medium=vacancy", "123456789")]
    [InlineData("https://novosibirsk.hh.ru/vacancy/131062255?location=RAINBOW_CATALOG&source=feed", "131062255")]
    public void ParseIdFromUrl_UrlWithQueryParams_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("http://hh.ru/vacancy/123456789", "123456789")]
    [InlineData("HTTP://HH.RU/vacancy/123456789", "123456789")]
    public void ParseIdFromUrl_HttpAndCaseInsensitive_ReturnsCorrectId(string url, string expectedId)
    {
        var id = _client.ParseIdFromUrl(url);
        id.Should().Be(expectedId);
    }

    #endregion

    #region Невалидные URL

    [Theory]
    [InlineData("https://zarplata.ru/vacancy/123")]
    [InlineData("https://headhunter.ru/vacancy/123")]
    [InlineData("https://example.com/vacancy/123")]
    public void ParseIdFromUrl_WrongPlatformUrl_ThrowsJobBoardException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<JobBoardException>()
           .WithMessage("*hh.ru*")
           .And.ErrorCode.Should().Be("invalid_vacancy_url");
    }

    [Theory]
    [InlineData("https://hh.ru/employer/123")]
    [InlineData("https://hh.ru/resume/123abc")]
    [InlineData("https://hh.ru/")]
    [InlineData("https://hh.ru/search/vacancy")]
    public void ParseIdFromUrl_NonVacancyPath_ThrowsJobBoardException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<JobBoardException>()
           .And.ErrorCode.Should().Be("invalid_vacancy_url");
    }

    [Theory]
    [InlineData("https://hh.ru/vacancy/abc")]
    [InlineData("https://hh.ru/vacancy/")]
    [InlineData("https://hh.ru/vacancy")]
    public void ParseIdFromUrl_NoNumericId_ThrowsJobBoardException(string url)
    {
        var act = () => _client.ParseIdFromUrl(url);
        act.Should().Throw<JobBoardException>();
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://hh.ru/vacancy/123")]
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
}
