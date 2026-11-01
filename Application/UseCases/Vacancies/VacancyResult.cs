using Domain.Recruitment;

namespace Application.UseCases.Vacancies
{
    public sealed record VacancyResult(
        Guid Id,
        Guid DepartmentId,
        Guid HiringManagerEmployeeId,
        string Title,
        string Description,
        string Requirements,
        decimal? SalaryMin,
        decimal? SalaryMax,
        WorkMode WorkMode,
        VacancyStatus Status,
        IReadOnlyList<Guid> RecruiterEmployeeIds
    )
    {
        public static VacancyResult From( Vacancy vacancy )
        {
            return new VacancyResult(
                vacancy.Id,
                vacancy.DepartmentId,
                vacancy.HiringManagerEmployeeId,
                vacancy.Title,
                vacancy.Description,
                vacancy.Requirements,
                vacancy.Salary.Minimum,
                vacancy.Salary.Maximum,
                vacancy.WorkMode,
                vacancy.Status,
                vacancy.Recruiters
                    .Select( recruiter => recruiter.EmployeeId )
                    .Order()
                    .ToArray()
            );
        }
    }
}