using FluentAssertions;
using JobBoards.Abstractions.Models;
using JobBoards.ZarplataRu.Dto;
using JobBoards.ZarplataRu.Mapping;
using Xunit;

namespace JobBoards.Tests.ZarplataRu;

/// <summary>
/// Тесты маппера zarplata.ru.
/// </summary>
public sealed class ZarplataRuMapperTests
{
    #region MapToVacancy

    [Fact]
    public void MapToVacancy_FullDto_MapsAllFields()
    {
        // Arrange
        var dto = new ZpVacancyDto
        {
            Id = "67890",
            Name = "Fullstack Developer",
            Description = "<p>Описание</p>",
            Salary = new ZpSalaryDto
            {
                From = 100_000m,
                To = 200_000m,
                Currency = "RUR",
                Gross = false
            },
            Employer = new ZpEmployerDto
            {
                Id = "777",
                Name = "ООО Компания",
                AlternateUrl = "https://zarplata.ru/employer/777"
            },
            KeySkills =
            [
                new ZpKeySkillDto { Name = "JavaScript" },
                new ZpKeySkillDto { Name = "React" }
            ],
            AlternateUrl = "https://zarplata.ru/vacancy/67890",
            PublishedAt = "2024-01-15T09:00:00+0300",
            Employment = new ZpDictionaryItemDto { Id = "full", Name = "Полная занятость" }
        };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Id.Should().Be("67890");
        vacancy.Title.Should().Be("Fullstack Developer");
        vacancy.Description.Should().Be("<p>Описание</p>");
        vacancy.Salary.Should().NotBeNull();
        vacancy.Salary!.From.Should().Be(100_000m);
        vacancy.Salary.To.Should().Be(200_000m);
        vacancy.Salary.Currency.Should().Be("RUR");
        vacancy.Salary.Gross.Should().BeFalse();
        vacancy.Employer.Should().Be("ООО Компания");
        vacancy.Skills.Should().BeEquivalentTo(["JavaScript", "React"]);
        vacancy.Url.Should().Be("https://zarplata.ru/vacancy/67890");
        vacancy.PublishedAt.Should().NotBeNull();
        vacancy.PublishedAt!.Value.Year.Should().Be(2024);
        vacancy.Employment.Should().Be(EmploymentType.Full);
    }

    [Fact]
    public void MapToVacancy_NullSalary_ReturnsSalaryNull()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", Salary = null };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Salary.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullKeySkills_ReturnsEmptySkills()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", KeySkills = null };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Skills.Should().BeEmpty();
    }

    [Fact]
    public void MapToVacancy_EmptyKeySkills_ReturnsEmptySkills()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", KeySkills = [] };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Skills.Should().BeEmpty();
    }

    [Fact]
    public void MapToVacancy_EmploymentPart_MapsToPartEnum()
    {
        // Arrange
        var dto = new ZpVacancyDto
        {
            Id = "1",
            Name = "Dev",
            Employment = new ZpDictionaryItemDto { Id = "part" }
        };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().Be(EmploymentType.Part);
    }

    [Fact]
    public void MapToVacancy_NullEmployment_ReturnsNullEmployment()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", Employment = null };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullPublishedAt_ReturnsNullPublishedAt()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", PublishedAt = null };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.PublishedAt.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullAlternateUrl_ReturnsEmptyUrl()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", AlternateUrl = null };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Url.Should().BeEmpty();
    }

    [Fact]
    public void MapToVacancy_NullEmployer_ReturnsNullEmployer()
    {
        // Arrange
        var dto = new ZpVacancyDto { Id = "1", Name = "Dev", Employer = null };

        // Act
        var vacancy = ZarplataRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employer.Should().BeNull();
    }

    #endregion

    #region MapToSearchResult

    [Fact]
    public void MapToSearchResult_FullDto_MapsAllFields()
    {
        // Arrange
        var dto = new ZpVacancySearchResponseDto
        {
            Found = 500,
            Page = 1,
            PerPage = 10,
            Items =
            [
                new ZpVacancyDto { Id = "10", Name = "Junior Dev" },
                new ZpVacancyDto { Id = "20", Name = "Middle Dev" }
            ]
        };

        // Act
        var result = ZarplataRuMapper.MapToSearchResult(dto);

        // Assert
        result.Total.Should().Be(500);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.Items.Should().HaveCount(2);
        result.Items[0].Id.Should().Be("10");
        result.Items[1].Id.Should().Be("20");
    }

    [Fact]
    public void MapToSearchResult_EmptyItems_ReturnsEmptyList()
    {
        // Arrange
        var dto = new ZpVacancySearchResponseDto
        {
            Found = 0,
            Page = 0,
            PerPage = 20,
            Items = []
        };

        // Act
        var result = ZarplataRuMapper.MapToSearchResult(dto);

        // Assert
        result.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }

    #endregion

    #region MapEmployment

    [Theory]
    [InlineData("full", EmploymentType.Full)]
    [InlineData("FULL", EmploymentType.Full)]
    [InlineData("part", EmploymentType.Part)]
    [InlineData("contract", EmploymentType.Contract)]
    [InlineData("volunteer", EmploymentType.Volunteer)]
    [InlineData("probation", EmploymentType.Probation)]
    public void MapEmployment_KnownIds_MapsCorrectly(string id, EmploymentType expected)
    {
        var result = ZarplataRuMapper.MapEmployment(id);
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown")]
    public void MapEmployment_UnknownOrNullId_ReturnsNull(string? id)
    {
        var result = ZarplataRuMapper.MapEmployment(id);
        result.Should().BeNull();
    }

    #endregion

    #region MapEmploymentToApiParam

    [Theory]
    [InlineData(EmploymentType.Full, "full")]
    [InlineData(EmploymentType.Part, "part")]
    [InlineData(EmploymentType.Contract, "contract")]
    [InlineData(EmploymentType.Volunteer, "volunteer")]
    [InlineData(EmploymentType.Probation, "probation")]
    public void MapEmploymentToApiParam_KnownTypes_MapsCorrectly(EmploymentType type, string expected)
    {
        var result = ZarplataRuMapper.MapEmploymentToApiParam(type);
        result.Should().Be(expected);
    }

    [Fact]
    public void MapEmploymentToApiParam_Null_ReturnsNull()
    {
        var result = ZarplataRuMapper.MapEmploymentToApiParam(null);
        result.Should().BeNull();
    }

    #endregion
}
