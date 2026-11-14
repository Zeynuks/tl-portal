using Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Foundation.Database.Seeding
{
    internal static class IdentitySeeder
    {
        private static readonly (PermissionName Code, string Description, RoleName[] Roles)[] _defaultPermissions =
        [
            ( PermissionName.CandidateInvitationManage,
                "Управление приглашениями кандидатов",
                [ RoleName.Admin, RoleName.Recruiter ]
            ),
            ( PermissionName.DepartmentManage, "Управление подразделениями", [ RoleName.Admin ] ),
            ( PermissionName.EmployeeManage, "Управление сотрудниками", [ RoleName.Admin ] ),
            ( PermissionName.VacancyManage, "Управление вакансиями", [ RoleName.Admin, RoleName.Recruiter ] ),
            ( PermissionName.ApplicationManage, "Управление откликами", [ RoleName.Admin, RoleName.Recruiter ] ),
            ( PermissionName.ApplicationView, "Просмотр откликов",
                [ RoleName.Admin, RoleName.Recruiter, RoleName.Mentor ] ),
            ( PermissionName.OwnApplicationView, "Просмотр своих откликов", [ RoleName.Candidate ] ),
            ( PermissionName.CandidateDocumentView,
                "Просмотр документов кандидата",
                [ RoleName.Admin, RoleName.Recruiter, RoleName.Mentor, RoleName.Candidate ]
            ),
            ( PermissionName.CandidateDocumentManage,
                "Управление документами кандидата",
                [ RoleName.Admin, RoleName.Recruiter, RoleName.Candidate ]
            ),
            ( PermissionName.CandidateCatalog, "Каталог кандидатов", [ RoleName.Admin, RoleName.Recruiter ] ),
            ( PermissionName.OwnCandidateProfile, "Свой профиль кандидата", [ RoleName.Candidate ] )
        ];

        internal static void Seed( TlPortalDbContext context )
        {
            if ( !context.Database.GetAppliedMigrations().Any() )
            {
                return;
            }

            List<Role> roles = context.Roles.ToList();
            List<PermissionName> permissionCodes = context.Permissions.Select( permission => permission.Code ).ToList();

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
            List<PermissionName> permissionCodes = await context.Permissions.Select( permission => permission.Code )
                .ToListAsync( cancellationToken );

            Apply( context, roles, permissionCodes );
            await context.SaveChangesAsync( cancellationToken );
        }

        private static void Apply( TlPortalDbContext context, List<Role> roles, List<PermissionName> permissionCodes )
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

            foreach ( ( PermissionName code, string description, RoleName[] grantedRoles ) in _defaultPermissions )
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