using Application.UseCases.JobApplications;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class CandidateMentorReadRepository( TlPortalDbContext db ) : ICandidateMentorReadRepository
    {
        public async Task<IReadOnlyList<CandidateMentorResult>> ListAsync( int offset, int limit )
        {
            return await ActiveEmployees.WithRole( db, RoleName.Mentor )
                .OrderBy( employee => EF.Property<string>( employee, "LastName" ) )
                .ThenBy( employee => EF.Property<string>( employee, "FirstName" ) )
                .ThenBy( employee => employee.Id )
                .Skip( offset )
                .Take( limit )
                .Select( employee => new CandidateMentorResult(
                    employee.Id,
                    EF.Property<string>( employee, "FirstName" ),
                    EF.Property<string>( employee, "LastName" )
                ) )
                .ToArrayAsync();
        }
    }
}