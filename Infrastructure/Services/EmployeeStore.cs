using Application.Interfaces;
using Application.UseCases.Employees;
using Domain.Identity;
using Domain.Organization;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    internal sealed class EmployeeStore( TlPortalDbContext db ) : IEmployeeStore
    {
        private IQueryable<EmployeeProfile> VisibleProfiles => db.EmployeeProfiles.Where(
            employee => db.Accounts.Any( account => account.Id == employee.AccountId )
        );

        public async Task<IReadOnlyList<EmployeeResult>> ListAsync( int offset, int limit )
        {
            List<EmployeeProfile> employees = await VisibleProfiles.AsNoTracking()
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
            IReadOnlyDictionary<RoleName, Guid> roles = await GetRolesAsync();

            return employees.Where( employee => accounts.ContainsKey( employee.AccountId ) )
                .Select( employee => EmployeeResult.From( employee, accounts[ employee.AccountId ], roles ) )
                .ToArray();
        }

        public async Task<EmployeeResult?> GetAsync( Guid id )
        {
            (EmployeeProfile Profile, User Account)? employee = await FindAsync( id );

            return employee is { } item
                ? EmployeeResult.From( item.Profile, item.Account, await GetRolesAsync() )
                : null;
        }

        public async Task<(EmployeeProfile Profile, User Account)?> FindAsync( Guid id )
        {
            EmployeeProfile? employee = await db.EmployeeProfiles.SingleOrDefaultAsync( item => item.Id == id );
            if ( employee is null )
            {
                return null;
            }

            User? account = await db.Accounts.Include( item => item.Roles )
                .SingleOrDefaultAsync( item => item.Id == employee.AccountId );

            return account is null ? null : ( employee, account );
        }

        public async Task<IReadOnlyDictionary<RoleName, Guid>> GetRolesAsync()
        {
            return await db.Roles.ToDictionaryAsync( role => role.Code, role => role.Id );
        }

        public Task<bool> HasOtherActiveAdminAsync( Guid accountId, Guid adminRoleId )
        {
            return db.Accounts.AnyAsync( account =>
                account.Id != accountId && account.Status == UserStatus.Active &&
                account.Roles.Any( role => role.RoleId == adminRoleId ) );
        }

        public async Task<IReadOnlyList<Department>> FindManagedDepartmentsAsync( Guid employeeId )
        {
            return await db.Departments.Where( department => department.ManagerEmployeeId == employeeId ).ToListAsync();
        }

        public async Task<IReadOnlyList<RefreshSession>> ListUnrevokedSessionsAsync( Guid accountId )
        {
            return await db.RefreshSessions.Where( session => session.AccountId == accountId && session.RevokedAt == null )
                .ToListAsync();
        }

        public void Add( EmployeeProfile employee )
        {
            db.EmployeeProfiles.Add( employee );
        }
    }
}