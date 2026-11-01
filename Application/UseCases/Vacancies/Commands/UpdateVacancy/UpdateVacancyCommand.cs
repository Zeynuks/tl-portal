namespace Application.UseCases.Vacancies.Commands.UpdateVacancy
{
    public sealed record UpdateVacancyCommand( Guid Id, Guid ActorId, VacancyDetails Details );
}