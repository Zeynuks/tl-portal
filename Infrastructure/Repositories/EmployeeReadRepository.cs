using Application.UseCases.Employees;
using Domain.Identity;
using Domain.Organization;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class EmployeeReadRepository( TlPortalDbContext db ) : IEmployeeReadRepository
    {
        public async Task<IReadOnlyList<EmployeeResult>> ListAsync( int offset, int limit )
        {
            List<EmployeeProfile> employees = await db.EmployeeProfiles.AsNoTracking()
                .Where( employee => db.Accounts.Any( account => account.Id == employee.AccountId ) )
                .OrderBy( employee => EF.Property<string>( employee, "LastName" ) )
                .ThenBy( employee => EF.Property<string>( employee, "FirstName" ) )
                .ThenBy( employee => employee.Id )
                .Skip( offset )
                .Take( limit )
                .ToListAsync();

            Guid[] accountIds = employees.Select( employee => employee.AccountId ).ToArray();
            Dictionary<Guid, User> accounts = await db.Accounts.AsNoTracking().Include( account => account.Roles )
                .Where( account => accountIds.Contains( account.Id ) )
                .ToDictionaryAsync( account => account.Id );
            IReadOnlyDictionary<RoleName, Guid> roles =
                await db.Roles.ToDictionaryAsync( role => role.Code, role => role.Id );

            return employees.Where( employee => accounts.ContainsKey( employee.AccountId ) )
                .Select( employee => EmployeeResult.From( employee, accounts[ employee.AccountId ], roles ) )
                .ToArray();
        }

        public async Task<EmployeeResult?> GetByIdAsync( Guid id )
        {
            EmployeeProfile? employee =
                await db.EmployeeProfiles.AsNoTracking().SingleOrDefaultAsync( item => item.Id == id );
            if ( employee is null )
            {
                return null;
            }

            User? account = await db.Accounts.AsNoTracking().Include( item => item.Roles )
                .SingleOrDefaultAsync( item => item.Id == employee.AccountId );
            if ( account is null )
            {
                return null;
            }

            Dictionary<RoleName, Guid> roles = await db.Roles.ToDictionaryAsync( role => role.Code, role => role.Id );

            return EmployeeResult.From( employee, account, roles );
        }
    }
}