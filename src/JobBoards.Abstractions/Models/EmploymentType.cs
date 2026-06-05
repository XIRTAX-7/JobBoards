namespace JobBoards.Abstractions.Models;

/// <summary>
/// Тип занятости для вакансии.
/// </summary>
public enum EmploymentType
{
    /// <summary>Полная занятость.</summary>
    Full,

    /// <summary>Частичная занятость.</summary>
    Part,

    /// <summary>Контрактная работа.</summary>
    Contract,

    /// <summary>Волонтёрская деятельность.</summary>
    Volunteer,

    /// <summary>Стажировка / испытательный период.</summary>
    Probation
}
