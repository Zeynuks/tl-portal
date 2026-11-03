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

        public Task<bool> HasActiveApplicationsAtStageAsync( Guid vacancyId, Guid stageId )
        {
            return db.JobApplications.AnyAsync( application =>
                application.VacancyId == vacancyId &&
                application.Decision == null &&
                application.StageHistory
                    .OrderByDescending( transition => transition.SequenceNumber )
                    .Select( transition => ( Guid? )transition.ToStageId )
                    .FirstOrDefault() == stageId
            );
        }

        public Task<Guid?> GetRecruiterEmployeeIdAsync( Guid accountId )
        {
            return (
                from employee in db.EmployeeProfiles
                join account in db.Accounts on employee.AccountId equals account.Id
                join assignment in db.AccountRoles on account.Id equals assignment.AccountId
                join role in db.Roles on assignment.RoleId equals role.Id
                where employee.AccountId == accountId && account.Status == UserStatus.Active &&
                      role.Code == RoleName.Recruiter
                select ( Guid? )employee.Id
            ).SingleOrDefaultAsync();
        }

        public void Add( Vacancy vacancy )
        {
            db.Vacancies.Add( vacancy );
        }
    }
}