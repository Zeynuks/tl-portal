namespace Application.UseCases.Vacancies.Queries.ListAvailableVacancyRecruiters
{
    public sealed record ListAvailableVacancyRecruitersQuery( Guid VacancyId, Guid ActorId, int Offset, int Limit );
}