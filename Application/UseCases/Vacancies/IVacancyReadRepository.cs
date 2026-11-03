using Application.UseCases.Vacancies.Queries.ListVacancies;

namespace Application.UseCases.Vacancies
{
    public interface IVacancyReadRepository
    {
        Task<IReadOnlyList<VacancyResult>> ListAsync( ListVacanciesQuery query, bool isAdmin );
        Task<IReadOnlyList<PipelineStageResult>?> ListStagesAsync( Guid vacancyId, Guid actorId, bool isAdmin );

        Task<IReadOnlyList<VacancyRecruiterResult>?> ListAvailableRecruitersAsync(
            Guid vacancyId,
            Guid actorId,
            bool isAdmin,
            int offset,
            int limit
        );

        Task<VacancyResult?> GetByIdAsync( Guid id, Guid actorId, bool isAdmin );
    }
}