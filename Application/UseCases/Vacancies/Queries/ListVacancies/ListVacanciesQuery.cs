using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Queries.ListVacancies
{
    public sealed record ListVacanciesQuery(
        Guid ActorId,
        string? Search,
        VacancyStatus? Status,
        Guid? DepartmentId,
        Guid? RecruiterEmployeeId,
        int Offset,
        int Limit
    );
}