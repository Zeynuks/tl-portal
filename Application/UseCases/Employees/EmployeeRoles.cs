using Domain.Identity;

namespace Application.UseCases.Employees
{
    internal static class EmployeeRoles
    {
        public static HashSet<RoleName>? Parse( IReadOnlyList<string>? names )
        {
            if ( names is null || names.Count is < 1 or > 3 )
            {
                return null;
            }

            HashSet<RoleName> roles = [ ];
            foreach ( string name in names )
            {
                if ( !Enum.TryParse( name, true, out RoleName role ) ||
                     role is not (RoleName.Admin or RoleName.Recruiter or RoleName.Mentor) ||
                     !string.Equals( name, role.ToString(), StringComparison.OrdinalIgnoreCase ) ||
                     !roles.Add( role ) )
                {
                    return null;
                }
            }

            return roles;
        }

        public static void Apply( User account, HashSet<RoleName> requestedRoles,
            IReadOnlyDictionary<RoleName, Guid> roles )
        {
            HashSet<Guid> requestedIds = [ .. requestedRoles.Select( role => roles[ role ] ) ];
            Guid[] removedIds =
            [
                .. account.Roles
                    .Select( role => role.RoleId )
                    .Where( id => !requestedIds.Contains( id ) )
            ];

            foreach ( Guid id in removedIds )
            {
                account.RemoveRole( id );
            }

            foreach ( Guid id in requestedIds )
            {
                account.AssignRole( id );
            }
        }
    }
}