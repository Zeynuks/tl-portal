using Domain.Recruitment;

namespace Application.UseCases.JobApplications
{
    public interface IJobApplicationRepository
    {
        Task<bool> ExistsAsync( Guid candidateId, Guid vacancyId );
        Task<JobApplication?> GetForUpdateAsync( Guid id, Guid actorId, bool isAdmin );
        Task<PipelineStage?> GetStageAsync( Guid vacancyId, Guid stageId );
        Task<bool> RejectionReasonExistsAsync( Guid id );
        void Add( JobApplication application );
        void AddNote( ApplicationNote note );
    }
}