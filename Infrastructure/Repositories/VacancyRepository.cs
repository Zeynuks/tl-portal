using Application.UseCases.Vacancies;
using Domain.Identity;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class VacancyRepository( TlPortalDbContext db ) : IVacancyRepository
    {
        public Task<Vacancy?> GetByIdAsync( Guid id, Guid actorId, bool isAdmin )
        {
            return VacancyAccess.ForActor( db, actorId, isAdmin )
                .Include( vacancy => vacancy.Recruiters )
                .Include( vacancy => vacancy.Stages )
                .AsSplitQuery()
                .SingleOrDefaultAsync( vacancy => vacancy.Id == id );
        }

        public Task<bool> HasActiveApplicationsAsync( Guid vacancyId )
        {
            return ActiveApplications( vacancyId ).AnyAsync();
        }

        public Task<bool> HasActiveApplicationsForRecruiterAsync( Guid vacancyId, Guid employeeId )
        {
            return ActiveApplications( vacancyId )
                .AnyAsync( application => application.RecruiterEmployeeId == employeeId );
        }

        public Task<bool> HasActiveApplicationsAtStageAsync( Guid vacancyId, Guid stageId )
        {
            return ActiveApplications( vacancyId ).AnyAsync( application =>
                application.StageHistory
                    .OrderByDescending( transition => transition.SequenceNumber )
                    .Select( transition => ( Guid? )transition.ToStageId )
                    .FirstOrDefault() == stageId
            );
        }

        public Task<Guid?> GetRecruiterEmployeeIdAsync( Guid accountId )
        {
            return ActiveEmployees.WithRole( db, RoleName.Recruiter )
                .Where( employee => employee.AccountId == accountId )
                .Select( employee => ( Guid? )employee.Id )
                .SingleOrDefaultAsync();
        }

        public Task<bool> IsActiveRecruiterAsync( Guid employeeId )
        {
            return ActiveEmployees.WithRole( db, RoleName.Recruiter ).AnyAsync( employee => employee.Id == employeeId );
        }

        public void Add( Vacancy vacancy )
        {
            db.Vacancies.Add( vacancy );
        }

        private IQueryable<JobApplication> ActiveApplications( Guid vacancyId )
        {
            return db.JobApplications.Where( application =>
                application.VacancyId == vacancyId && application.Decision == null );
        }
    }
}