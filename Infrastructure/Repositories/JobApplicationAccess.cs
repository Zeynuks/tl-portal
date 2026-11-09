using Domain.Identity;
using Domain.Organization;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal static class JobApplicationAccess
    {
        public static IQueryable<JobApplication> ForStaff(
            TlPortalDbContext db,
            Guid actorId,
            bool isAdmin,
            bool canWrite
        )
        {
            if ( isAdmin )
            {
                return db.JobApplications;
            }

            IQueryable<EmployeeProfile> recruiters = ActiveEmployees.WithRole( db, RoleName.Recruiter )
                .Where( employee => employee.AccountId == actorId );
            IQueryable<EmployeeProfile> mentors = ActiveEmployees.WithRole( db, RoleName.Mentor )
                .Where( employee => employee.AccountId == actorId );

            return db.JobApplications.Where( application =>
                recruiters.Any( recruiter => recruiter.Id == application.RecruiterEmployeeId ) ||
                ( !canWrite && mentors.Any( mentor => mentor.Id == application.MentorEmployeeId ) )
            );
        }

        public static IQueryable<JobApplication> ForCandidate( TlPortalDbContext db, Guid actorId )
        {
            return db.JobApplications.Where( application => db.Candidates.Any( candidate =>
                candidate.Id == application.CandidateId && candidate.AccountId == actorId
            ) );
        }
    }
}