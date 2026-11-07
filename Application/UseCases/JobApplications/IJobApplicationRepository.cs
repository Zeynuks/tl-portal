using Domain.Recruitment;

namespace Application.UseCases.JobApplications
{
    public interface IJobApplicationRepository
    {
        Task<bool> ExistsAsync( Guid candidateId, Guid vacancyId );
        void Add( JobApplication application );
    }
}