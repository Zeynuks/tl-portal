using Application.UseCases.JobApplications;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class JobApplicationRepository( TlPortalDbContext db ) : IJobApplicationRepository
    {
        public Task<bool> ExistsAsync( Guid candidateId, Guid vacancyId )
        {
            return db.JobApplications.AnyAsync( application =>
                application.CandidateId == candidateId && application.VacancyId == vacancyId
            );
        }

        public Task<JobApplication?> GetForUpdateAsync( Guid id, Guid actorId, bool isAdmin )
        {
            return JobApplicationAccess.ForStaff( db, actorId, isAdmin, canWrite: true )
                .Include( application => application.StageHistory )
                .Include( application => application.Decision )
                .SingleOrDefaultAsync( application => application.Id == id );
        }

        public Task<PipelineStage?> GetStageAsync( Guid vacancyId, Guid stageId )
        {
            return db.PipelineStages.SingleOrDefaultAsync( stage =>
                stage.VacancyId == vacancyId && stage.Id == stageId );
        }

        public Task<bool> RejectionReasonExistsAsync( Guid id )
        {
            return db.RejectionReasons.AnyAsync( reason => reason.Id == id );
        }

        public void Add( JobApplication application )
        {
            db.JobApplications.Add( application );
        }

        public void AddNote( ApplicationNote note )
        {
            db.ApplicationNotes.Add( note );
        }
    }
}