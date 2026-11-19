using Application.UseCases.Identity;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class RoleRepository( TlPortalDbContext db ) : IRoleRepository
    {
        public Task<Role[]> ListWithPermissionsAsync()
        {
            return db.Roles.Include( role => role.Permissions )
                .OrderBy( role => role.Code )
                .ToArrayAsync();
        }

        public Task<Role?> GetWithPermissionsAsync( RoleName code )
        {
            return db.Roles.Include( role => role.Permissions )
                .SingleOrDefaultAsync( role => role.Code == code );
        }

        public Task<Guid> GetRoleIdAsync( RoleName role )
        {
            return db.Roles.Where( item => item.Code == role ).Select( item => item.Id ).SingleAsync();
        }

        public async Task<IReadOnlyDictionary<RoleName, Guid>> GetRolesAsync()
        {
            return await db.Roles.ToDictionaryAsync( role => role.Code, role => role.Id );
        }
    }
}