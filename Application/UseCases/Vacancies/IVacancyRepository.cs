using Domain.Recruitment;

namespace Application.UseCases.Vacancies
{
    public interface IVacancyRepository
    {
        Task<Vacancy?> GetByIdAsync( Guid id, Guid actorId, bool isAdmin );
        Task<bool> HasActiveApplicationsAtStageAsync( Guid vacancyId, Guid stageId );
        Task<Guid?> GetRecruiterEmployeeIdAsync( Guid accountId );
        void Add( Vacancy vacancy );
    }
}