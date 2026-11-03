using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ChangeVacancyStatus
{
    public sealed record ChangeVacancyStatusCommand( Guid VacancyId, Guid ActorId, VacancyStatus Status );
}