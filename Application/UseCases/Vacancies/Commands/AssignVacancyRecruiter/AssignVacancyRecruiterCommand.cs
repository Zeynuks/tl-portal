namespace Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter
{
    public sealed record AssignVacancyRecruiterCommand( Guid VacancyId, Guid ActorId, Guid EmployeeId );
}