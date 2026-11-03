using System.ComponentModel.DataAnnotations;

namespace Contracts.VacancyDtos
{
    public sealed record VacancyRequest(
        Guid DepartmentId,
        Guid HiringManagerEmployeeId,
        [Required] string Title,
        [Required] string Description,
        [Required] string Requirements,
        decimal? SalaryMin,
        decimal? SalaryMax,
        [Required] string WorkMode
    );

    public sealed record VacancyRecruiterDto( Guid EmployeeId, string FirstName, string LastName );

    public sealed record VacancyDto(
        Guid Id,
        Guid DepartmentId,
        Guid HiringManagerEmployeeId,
        string Title,
        string Description,
        string Requirements,
        decimal? SalaryMin,
        decimal? SalaryMax,
        string WorkMode,
        string Status,
        IReadOnlyList<Guid> RecruiterEmployeeIds
    );
}