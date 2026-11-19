using Application.UseCases.Identity;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class PermissionRepository( TlPortalDbContext db ) : IPermissionRepository
    {
        public Task<Permission[]> ListAsync()
        {
            return db.Permissions.OrderBy( permission => permission.Code ).ToArrayAsync();
        }

        public Task<Permission?> GetByCodeAsync( PermissionName code )
        {
            return db.Permissions.SingleOrDefaultAsync( permission => permission.Code == code );
        }

        public Task<bool> HasPermissionAsync( Guid accountId, PermissionName permission )
        {
            return (
                from assignment in db.AccountRoles
                join grant in db.RolePermissions on assignment.RoleId equals grant.RoleId
                join item in db.Permissions on grant.PermissionId equals item.Id
                where assignment.AccountId == accountId && item.Code == permission
                select item.Id
            ).AnyAsync();
        }
    }
}