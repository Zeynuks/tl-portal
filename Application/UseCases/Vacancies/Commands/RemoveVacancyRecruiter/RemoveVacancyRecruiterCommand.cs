namespace Application.UseCases.Vacancies.Commands.RemoveVacancyRecruiter
{
    public sealed record RemoveVacancyRecruiterCommand( Guid VacancyId, Guid ActorId, Guid EmployeeId );
}