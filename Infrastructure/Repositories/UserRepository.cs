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
    }
}