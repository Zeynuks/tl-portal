using Application.UseCases.Identity;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class UserRepository( TlPortalDbContext db ) : IUserRepository
    {
        public Task<User?> GetByIdAsync( Guid id )
        {
            return db.Accounts.SingleOrDefaultAsync( user => user.Id == id );
        }

        public Task<User?> GetByEmailAsync( EmailAddress email )
        {
            return db.Accounts.SingleOrDefaultAsync( user => user.Email == email );
        }

        public Task<bool> EmailExistsAsync( EmailAddress email )
        {
            return db.Accounts.IgnoreQueryFilters().AnyAsync( user => user.Email == email );
        }

        public Task<bool> HasRoleAsync( Guid accountId, RoleName role )
        {
            return (
                from assignment in db.AccountRoles
                join item in db.Roles on assignment.RoleId equals item.Id
                where assignment.AccountId == accountId && item.Code == role
                select item.Id
            ).AnyAsync();
        }

        public Task<User?> GetByIdWithRolesAsync( Guid id )
        {
            return db.Accounts.Include( account => account.Roles ).SingleOrDefaultAsync( account => account.Id == id );
        }

        public Task<bool> HasOtherActiveAdminAsync( Guid accountId, Guid adminRoleId )
        {
            return db.Accounts.AnyAsync( account =>
                account.Id != accountId && account.Status == UserStatus.Active &&
                account.Roles.Any( role => role.RoleId == adminRoleId ) );
        }

        public void Add( User account )
        {
            db.Accounts.Add( account );
        }

        public async Task<CurrentAccountResult?> GetCurrentAccountAsync( Guid accountId )
        {
            User? account = await db.Accounts.AsNoTracking().SingleOrDefaultAsync(
                item => item.Id == accountId && item.Status == UserStatus.Active
            );
            if ( account is null )
            {
                return null;
            }

            string? name = await db.EmployeeProfiles
                .Where( employee => employee.AccountId == accountId )
                .Select( employee => EF.Property<string>( employee, "FirstName" ) + " " +
                    EF.Property<string>( employee, "LastName" ) )
                .SingleOrDefaultAsync();
            name ??= await db.Candidates
                .Where( candidate => candidate.AccountId == accountId )
                .Select( candidate => EF.Property<string>( candidate, "FirstName" ) + " " +
                    EF.Property<string>( candidate, "LastName" ) )
                .SingleOrDefaultAsync();
            IQueryable<Guid> roles = db.AccountRoles
                .Where( item => item.AccountId == accountId )
                .Select( item => item.RoleId );
            RoleName[] codes = await db.Roles
                .Where( role => roles.Contains( role.Id ) )
                .Select( role => role.Code )
                .ToArrayAsync();
            PermissionName[] permissions = await db.Permissions
                .Where( item => db.RolePermissions.Any( grant =>
                    grant.PermissionId == item.Id && roles.Contains( grant.RoleId ) ) )
                .Select( item => item.Code )
                .ToArrayAsync();

            return new CurrentAccountResult(
                accountId,
                name ?? account.Email.Value,
                codes.Select( code => code.ToString() ).ToArray(),
                permissions.Select( code => code.ToString() ).ToArray()
            );
        }
    }
}