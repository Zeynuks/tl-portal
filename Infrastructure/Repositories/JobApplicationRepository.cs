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

        public void Add( JobApplication application )
        {
            db.JobApplications.Add( application );
        }
    }
}