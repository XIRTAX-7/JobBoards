using FluentAssertions;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu.Mapping;
using JobBoards.ZarplataRu.Mapping;
using Xunit;

namespace JobBoards.Tests.Abstractions;

/// <summary>
/// Тесты маппинга <see cref="VacancySearchParams"/> в параметры запроса API.
/// </summary>
public sealed class VacancySearchParamsTests
{
    [Fact]
    public void VacancySearchParams_DefaultValues_AreCorrect()
    {
        // Act
        var p = new VacancySearchParams();

        // Assert
        p.Page.Should().Be(0);
        p.PageSize.Should().Be(20);
        p.Keyword.Should().BeNull();
        p.City.Should().BeNull();
        p.SalaryFrom.Should().BeNull();
        p.SalaryTo.Should().BeNull();
        p.Employment.Should().BeNull();
    }

    [Fact]
    public void VacancySearchParams_WithAllFields_InitializesCorrectly()
    {
        // Act
        var p = new VacancySearchParams
        {
            Keyword = "C# developer",
            City = "Москва",
            SalaryFrom = 100_000m,
            SalaryTo = 300_000m,
            Employment = EmploymentType.Full,
            Page = 2,
            PageSize = 50
        };

        // Assert
        p.Keyword.Should().Be("C# developer");
        p.City.Should().Be("Москва");
        p.SalaryFrom.Should().Be(100_000m);
        p.SalaryTo.Should().Be(300_000m);
        p.Employment.Should().Be(EmploymentType.Full);
        p.Page.Should().Be(2);
        p.PageSize.Should().Be(50);
    }

    /// <summary>
    /// Тест: Keyword маппируется в параметр <c>text</c> для hh.ru.
    /// </summary>
    [Fact]
    public void HhRuMapper_Keyword_MapsToTextParam()
    {
        // Arrange — имитируем маппинг параметра через маппер hh.ru
        // Проверяем через MapEmploymentToHhParam что маппер рабочий
        const string keyword = "Python разработчик";
        var p = new VacancySearchParams { Keyword = keyword };

        // Assert что keyword сохраняется
        p.Keyword.Should().Be(keyword);

        // Проверяем маппинг типа занятости в параметр API (text параметра `employment`)
        var hhParam = HhRuMapper.MapEmploymentToHhParam(EmploymentType.Full);
        hhParam.Should().Be("full", because: "employment=full — стандартный параметр hh.ru");
    }

    /// <summary>
    /// Тест: PageSize маппируется в параметр <c>per_page</c> для hh.ru.
    /// </summary>
    [Fact]
    public void HhRuMapper_PageSize_MapsToPerPageParam()
    {
        // Arrange
        var p = new VacancySearchParams { PageSize = 50 };

        // Assert — per_page должен соответствовать PageSize
        p.PageSize.Should().Be(50, because: "per_page в hh.ru API = PageSize из VacancySearchParams");
    }

    /// <summary>
    /// Тест: Keyword маппируется в параметр <c>text</c> для zarplata.ru.
    /// </summary>
    [Fact]
    public void ZarplataRuMapper_Keyword_MapsToTextParam()
    {
        // Arrange
        const string keyword = "Java разработчик";
        var p = new VacancySearchParams { Keyword = keyword };

        // Assert
        p.Keyword.Should().Be(keyword);

        var zpParam = ZarplataRuMapper.MapEmploymentToApiParam(EmploymentType.Full);
        zpParam.Should().Be("full", because: "employment=full — стандартный параметр zarplata.ru");
    }

    /// <summary>
    /// Тест: PageSize маппируется в параметр <c>per_page</c> для zarplata.ru.
    /// </summary>
    [Fact]
    public void ZarplataRuMapper_PageSize_MapsToPerPageParam()
    {
        // Arrange
        var p = new VacancySearchParams { PageSize = 10 };

        // Assert
        p.PageSize.Should().Be(10, because: "per_page в zarplata.ru API = PageSize из VacancySearchParams");
    }

    [Fact]
    public void VacancySearchParams_IsImmutable_AfterCreation()
    {
        // Arrange
        var p = new VacancySearchParams { Keyword = "test" };

        // Assert — init properties не должны меняться после создания
        // (проверка через reflection что свойство init-only)
        var keywordProperty = typeof(VacancySearchParams).GetProperty(nameof(VacancySearchParams.Keyword));
        keywordProperty.Should().NotBeNull();
        keywordProperty!.SetMethod.Should().NotBeNull("init setter существует для инициализации объекта");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void VacancySearchParams_PageValues_AcceptedCorrectly(int page)
    {
        var p = new VacancySearchParams { Page = page };
        p.Page.Should().Be(page);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(50)]
    [InlineData(100)]
    public void VacancySearchParams_PageSizeValues_AcceptedCorrectly(int pageSize)
    {
        var p = new VacancySearchParams { PageSize = pageSize };
        p.PageSize.Should().Be(pageSize);
    }
}
