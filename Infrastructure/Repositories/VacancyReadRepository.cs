using Application.UseCases.Vacancies;
using Application.UseCases.Vacancies.Queries.ListVacancies;
using Domain.Identity;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class VacancyReadRepository( TlPortalDbContext db ) : IVacancyReadRepository
    {
        public async Task<IReadOnlyList<VacancyResult>> ListAsync( ListVacanciesQuery query, bool isAdmin )
        {
            IQueryable<Vacancy> vacancies = VacancyAccess.ForActor( db, query.ActorId, isAdmin ).AsNoTracking();
            if ( !string.IsNullOrWhiteSpace( query.Search ) )
            {
                string search = query.Search.Trim()
                    .Replace( "!", "!!", StringComparison.Ordinal )
                    .Replace( "%", "!%", StringComparison.Ordinal )
                    .Replace( "_", "!_", StringComparison.Ordinal );
                vacancies = vacancies.Where( vacancy => EF.Functions.ILike( vacancy.Title, $"%{search}%", "!" ) );
            }

            if ( query.Status is { } status )
            {
                vacancies = vacancies.Where( vacancy => vacancy.Status == status );
            }

            if ( query.DepartmentId is { } departmentId )
            {
                vacancies = vacancies.Where( vacancy => vacancy.DepartmentId == departmentId );
            }

            if ( query.RecruiterEmployeeId is { } recruiterId )
            {
                vacancies = vacancies.Where( vacancy =>
                    vacancy.Recruiters.Any( recruiter => recruiter.EmployeeId == recruiterId ) );
            }

            List<Vacancy> page = await vacancies.OrderByDescending( vacancy => vacancy.CreatedAt )
                .ThenBy( vacancy => vacancy.Id )
                .Skip( query.Offset )
                .Take( query.Limit )
                .Include( vacancy => vacancy.Recruiters )
                .ToListAsync();

            return page.Select( VacancyResult.From ).ToArray();
        }

        public async Task<IReadOnlyList<PipelineStageResult>?> ListStagesAsync( Guid vacancyId, Guid actorId,
            bool isAdmin )
        {
            return await VacancyAccess.ForActor( db, actorId, isAdmin ).AsNoTracking()
                .Where( vacancy => vacancy.Id == vacancyId )
                .Select( vacancy => vacancy.Stages
                    .OrderBy( stage => stage.Position )
                    .Select( stage =>
                        new PipelineStageResult( stage.Id, stage.Name, stage.Position, stage.ArchivedAt ) )
                    .ToArray() )
                .SingleOrDefaultAsync();
        }

        public async Task<IReadOnlyList<VacancyRecruiterResult>?> ListAvailableRecruitersAsync(
            Guid vacancyId,
            Guid actorId,
            bool isAdmin,
            int offset,
            int limit
        )
        {
            IQueryable<Vacancy> vacancy = VacancyAccess.ForActor( db, actorId, isAdmin )
                .Where( item => item.Id == vacancyId );
            if ( !await vacancy.AnyAsync() )
            {
                return null;
            }

            return await ActiveEmployees.WithRole( db, RoleName.Recruiter )
                .Where( employee => vacancy.Any( item =>
                    !item.Recruiters.Any( recruiter => recruiter.EmployeeId == employee.Id ) ) )
                .OrderBy( employee => EF.Property<string>( employee, "LastName" ) )
                .ThenBy( employee => EF.Property<string>( employee, "FirstName" ) )
                .ThenBy( employee => employee.Id )
                .Skip( offset )
                .Take( limit )
                .Select( employee => new VacancyRecruiterResult(
                    employee.Id,
                    EF.Property<string>( employee, "FirstName" ),
                    EF.Property<string>( employee, "LastName" )
                ) )
                .ToListAsync();
        }

        public async Task<VacancyResult?> GetByIdAsync( Guid id, Guid actorId, bool isAdmin )
        {
            Vacancy? vacancy = await VacancyAccess.ForActor( db, actorId, isAdmin ).AsNoTracking()
                .Include( item => item.Recruiters )
                .SingleOrDefaultAsync( item => item.Id == id );

            return vacancy is null ? null : VacancyResult.From( vacancy );
        }
    }
}