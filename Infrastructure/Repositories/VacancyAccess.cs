using Domain.Identity;
using Domain.Organization;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal static class VacancyAccess
    {
        public static IQueryable<Vacancy> ForActor( TlPortalDbContext db, Guid actorId, bool isAdmin )
        {
            if ( isAdmin )
            {
                return db.Vacancies;
            }

            return db.Vacancies.Where( vacancy => vacancy.Recruiters.Any( recruiter =>
                db.EmployeeProfiles.Any( employee =>
                    employee.Id == recruiter.EmployeeId && employee.AccountId == actorId )
            ) );
        }

        public static IQueryable<EmployeeProfile> ActiveRecruiters( TlPortalDbContext db )
        {
            return
                from employee in db.EmployeeProfiles
                join account in db.Accounts on employee.AccountId equals account.Id
                join assignment in db.AccountRoles on account.Id equals assignment.AccountId
                join role in db.Roles on assignment.RoleId equals role.Id
                where account.Status == UserStatus.Active && role.Code == RoleName.Recruiter
                select employee;
        }
    }
}