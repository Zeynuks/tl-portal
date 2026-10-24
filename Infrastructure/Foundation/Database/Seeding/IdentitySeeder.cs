using Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Foundation.Database.Seeding
{
    internal static class IdentitySeeder
    {
        internal static void Seed( TlPortalDbContext context )
        {
            if ( !context.Database.GetAppliedMigrations().Any() )
            {
                return;
            }

            List<Role> roles = context.Roles.ToList();
            bool permissionExists = context.Permissions.Any(
                permission => permission.Code == Permission.ManageCandidateInvitations
            );

            Apply( context, roles, permissionExists );
            context.SaveChanges();
        }

        internal static async Task SeedAsync( TlPortalDbContext context, CancellationToken cancellationToken )
        {
            IEnumerable<string> appliedMigrations = await context.Database.GetAppliedMigrationsAsync( cancellationToken );
            if ( !appliedMigrations.Any() )
            {
                return;
            }

            List<Role> roles = await context.Roles.ToListAsync( cancellationToken );
            bool permissionExists = await context.Permissions.AnyAsync(
                permission => permission.Code == Permission.ManageCandidateInvitations,
                cancellationToken
            );

            Apply( context, roles, permissionExists );
            await context.SaveChangesAsync( cancellationToken );
        }

        private static void Apply( TlPortalDbContext context, List<Role> roles, bool permissionExists )
        {
            foreach ( RoleName code in Enum.GetValues<RoleName>() )
            {
                if ( roles.Any( role => role.Code == code ) )
                {
                    continue;
                }

                Role role = Role.Create( code );
                roles.Add( role );
                context.Roles.Add( role );
            }

            if ( permissionExists )
            {
                return;
            }

            Permission permission = Permission.Create(
                Permission.ManageCandidateInvitations,
                "Управление приглашениями кандидатов"
            );
            context.Permissions.Add( permission );

            foreach ( Role role in roles.Where( role => role.Code is RoleName.Admin or RoleName.Recruiter ) )
            {
                role.GrantPermission( permission.Id );
            }
        }
    }
}