namespace Application.UseCases.Vacancies.Commands.ArchiveVacancy
{
    public sealed record ArchiveVacancyCommand( Guid VacancyId, Guid ActorId );
}