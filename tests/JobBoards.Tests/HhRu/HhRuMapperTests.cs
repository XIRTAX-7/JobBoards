using FluentAssertions;
using JobBoards.Abstractions.Models;
using JobBoards.HhRu.Dto;
using JobBoards.HhRu.Mapping;
using Xunit;

namespace JobBoards.Tests.HhRu;

/// <summary>
/// Тесты маппера hh.ru.
/// </summary>
public sealed class HhRuMapperTests
{
    #region MapToVacancy

    [Fact]
    public void MapToVacancy_FullDto_MapsAllFields()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "12345",
            Name = "Senior C# Developer",
            Description = "<p>Описание вакансии</p>",
            Salary = new HhSalaryDto
            {
                From = 150_000m,
                To = 250_000m,
                Currency = "RUR",
                Gross = true
            },
            Employer = new HhEmployerDto
            {
                Id = "999",
                Name = "Тестовая Компания",
                AlternateUrl = "https://hh.ru/employer/999"
            },
            KeySkills =
            [
                new HhKeySkillDto { Name = "C#" },
                new HhKeySkillDto { Name = ".NET" },
                new HhKeySkillDto { Name = "SQL" }
            ],
            AlternateUrl = "https://hh.ru/vacancy/12345",
            PublishedAt = "2024-03-14T10:00:00+0300",
            Employment = new HhDictionaryItemDto { Id = "full", Name = "Полная занятость" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Id.Should().Be("12345");
        vacancy.Title.Should().Be("Senior C# Developer");
        vacancy.Description.Should().Be("<p>Описание вакансии</p>");
        vacancy.Salary.Should().NotBeNull();
        vacancy.Salary!.From.Should().Be(150_000m);
        vacancy.Salary.To.Should().Be(250_000m);
        vacancy.Salary.Currency.Should().Be("RUR");
        vacancy.Salary.Gross.Should().BeTrue();
        vacancy.Employer.Should().Be("Тестовая Компания");
        vacancy.Skills.Should().BeEquivalentTo(["C#", ".NET", "SQL"]);
        vacancy.Url.Should().Be("https://hh.ru/vacancy/12345");
        vacancy.PublishedAt.Should().NotBeNull();
        vacancy.PublishedAt!.Value.Year.Should().Be(2024);
        vacancy.Employment.Should().Be(EmploymentType.Full);
    }

    [Fact]
    public void MapToVacancy_NullSalary_ReturnsSalaryNull()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Salary = null
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Salary.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullKeySkills_ReturnsEmptySkills()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            KeySkills = null
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Skills.Should().BeEmpty();
    }

    [Fact]
    public void MapToVacancy_EmptyKeySkills_ReturnsEmptySkills()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            KeySkills = []
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Skills.Should().BeEmpty();
    }

    [Fact]
    public void MapToVacancy_EmploymentFull_MapsToFullEnum()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = new HhDictionaryItemDto { Id = "full", Name = "Полная занятость" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().Be(EmploymentType.Full);
    }

    [Fact]
    public void MapToVacancy_EmploymentPart_MapsToPartEnum()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = new HhDictionaryItemDto { Id = "part" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().Be(EmploymentType.Part);
    }

    [Fact]
    public void MapToVacancy_EmploymentContract_MapsToContractEnum()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = new HhDictionaryItemDto { Id = "contract" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().Be(EmploymentType.Contract);
    }

    [Fact]
    public void MapToVacancy_EmploymentVolunteer_MapsToVolunteerEnum()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = new HhDictionaryItemDto { Id = "volunteer" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().Be(EmploymentType.Volunteer);
    }

    [Fact]
    public void MapToVacancy_EmploymentProbation_MapsToProbationEnum()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = new HhDictionaryItemDto { Id = "probation" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().Be(EmploymentType.Probation);
    }

    [Fact]
    public void MapToVacancy_UnknownEmployment_ReturnsNullEmployment()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = new HhDictionaryItemDto { Id = "unknown_type" }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullEmployment_ReturnsNullEmployment()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employment = null
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employment.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullPublishedAt_ReturnsNullPublishedAt()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            PublishedAt = null
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.PublishedAt.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_NullAlternateUrl_ReturnsEmptyUrl()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            AlternateUrl = null
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Url.Should().BeEmpty();
    }

    [Fact]
    public void MapToVacancy_NullEmployer_ReturnsNullEmployer()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employer = null
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employer.Should().BeNull();
    }

    [Fact]
    public void MapToVacancy_EmployerWithNullName_ReturnsNullEmployer()
    {
        // Arrange
        var dto = new HhVacancyDto
        {
            Id = "1",
            Name = "Developer",
            Employer = new HhEmployerDto { Id = "999", Name = null }
        };

        // Act
        var vacancy = HhRuMapper.MapToVacancy(dto);

        // Assert
        vacancy.Employer.Should().BeNull();
    }

    #endregion

    #region MapToSearchResult

    [Fact]
    public void MapToSearchResult_FullDto_MapsAllFields()
    {
        // Arrange
        var dto = new HhVacancySearchResponseDto
        {
            Found = 1000,
            Page = 2,
            PerPage = 20,
            Pages = 50,
            Items =
            [
                new HhVacancyDto { Id = "1", Name = "Dev 1" },
                new HhVacancyDto { Id = "2", Name = "Dev 2" }
            ]
        };

        // Act
        var result = HhRuMapper.MapToSearchResult(dto);

        // Assert
        result.Total.Should().Be(1000);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(20);
        result.Items.Should().HaveCount(2);
        result.Items[0].Id.Should().Be("1");
        result.Items[1].Id.Should().Be("2");
    }

    [Fact]
    public void MapToSearchResult_EmptyItems_ReturnsEmptyList()
    {
        // Arrange
        var dto = new HhVacancySearchResponseDto
        {
            Found = 0,
            Page = 0,
            PerPage = 20,
            Items = []
        };

        // Act
        var result = HhRuMapper.MapToSearchResult(dto);

        // Assert
        result.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }

    #endregion

    #region MapEmployment

    [Theory]
    [InlineData("full", EmploymentType.Full)]
    [InlineData("FULL", EmploymentType.Full)]
    [InlineData("Full", EmploymentType.Full)]
    [InlineData("part", EmploymentType.Part)]
    [InlineData("contract", EmploymentType.Contract)]
    [InlineData("volunteer", EmploymentType.Volunteer)]
    [InlineData("probation", EmploymentType.Probation)]
    public void MapEmployment_KnownIds_MapsCorrectly(string id, EmploymentType expected)
    {
        var result = HhRuMapper.MapEmployment(id);
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown")]
    [InlineData("temporary")]
    public void MapEmployment_UnknownOrNullId_ReturnsNull(string? id)
    {
        var result = HhRuMapper.MapEmployment(id);
        result.Should().BeNull();
    }

    #endregion

    #region MapEmploymentToHhParam

    [Theory]
    [InlineData(EmploymentType.Full, "full")]
    [InlineData(EmploymentType.Part, "part")]
    [InlineData(EmploymentType.Contract, "contract")]
    [InlineData(EmploymentType.Volunteer, "volunteer")]
    [InlineData(EmploymentType.Probation, "probation")]
    public void MapEmploymentToHhParam_KnownTypes_MapsCorrectly(EmploymentType type, string expected)
    {
        var result = HhRuMapper.MapEmploymentToHhParam(type);
        result.Should().Be(expected);
    }

    [Fact]
    public void MapEmploymentToHhParam_Null_ReturnsNull()
    {
        var result = HhRuMapper.MapEmploymentToHhParam(null);
        result.Should().BeNull();
    }

    #endregion
}
