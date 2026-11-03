using Domain.Recruitment;

namespace Application.UseCases.Vacancies
{
    public interface IVacancyRepository
    {
        Task<Vacancy?> GetByIdAsync( Guid id, Guid actorId, bool isAdmin );
        Task<bool> HasActiveApplicationsAsync( Guid vacancyId );
        Task<bool> HasActiveApplicationsForRecruiterAsync( Guid vacancyId, Guid employeeId );
        Task<bool> HasActiveApplicationsAtStageAsync( Guid vacancyId, Guid stageId );
        Task<Guid?> GetRecruiterEmployeeIdAsync( Guid accountId );
        Task<bool> IsActiveRecruiterAsync( Guid employeeId );
        void Add( Vacancy vacancy );
    }
}