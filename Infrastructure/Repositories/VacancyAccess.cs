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
    }
}