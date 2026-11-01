using Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Foundation.Database.Seeding
{
    internal static class IdentitySeeder
    {
        private static readonly (string Code, string Description, RoleName[] Roles)[] _defaultPermissions =
        [
            ( Permission.ManageCandidateInvitations,
                "Управление приглашениями кандидатов",
                [ RoleName.Admin, RoleName.Recruiter ]
            ),
            ( Permission.ManageDepartments, "Управление подразделениями", [ RoleName.Admin ] ),
            ( Permission.ManageEmployees, "Управление сотрудниками", [ RoleName.Admin ] ),
            ( Permission.ManageVacancies, "Управление вакансиями", [ RoleName.Admin, RoleName.Recruiter ] )
        ];

        internal static void Seed( TlPortalDbContext context )
        {
            if ( !context.Database.GetAppliedMigrations().Any() )
            {
                return;
            }

            List<Role> roles = context.Roles.ToList();
            List<string> permissionCodes = context.Permissions.Select( permission => permission.Code ).ToList();

            Apply( context, roles, permissionCodes );
            context.SaveChanges();
        }

        internal static async Task SeedAsync( TlPortalDbContext context, CancellationToken cancellationToken )
        {
            IEnumerable<string> appliedMigrations =
                await context.Database.GetAppliedMigrationsAsync( cancellationToken );
            if ( !appliedMigrations.Any() )
            {
                return;
            }

            List<Role> roles = await context.Roles.ToListAsync( cancellationToken );
            List<string> permissionCodes = await context.Permissions.Select( permission => permission.Code )
                .ToListAsync( cancellationToken );

            Apply( context, roles, permissionCodes );
            await context.SaveChangesAsync( cancellationToken );
        }

        private static void Apply( TlPortalDbContext context, List<Role> roles, List<string> permissionCodes )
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

            foreach ( ( string code, string description, RoleName[] grantedRoles ) in _defaultPermissions )
            {
                if ( permissionCodes.Contains( code ) )
                {
                    continue;
                }

                Permission permission = Permission.Create( code, description );
                context.Permissions.Add( permission );

                foreach ( Role role in roles.Where( role => grantedRoles.Contains( role.Code ) ) )
                {
                    role.GrantPermission( permission.Id );
                }
            }
        }
    }
}