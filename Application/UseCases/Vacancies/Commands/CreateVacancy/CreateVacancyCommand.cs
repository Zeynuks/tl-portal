namespace Application.UseCases.Vacancies.Commands.CreateVacancy
{
    public sealed record CreateVacancyCommand( Guid ActorId, VacancyDetails Details );
}