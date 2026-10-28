using Domain.Identity;
using Domain.Organization;

namespace Application.UseCases.Employees
{
    public sealed record EmployeeResult(
        Guid Id,
        Guid AccountId,
        Guid DepartmentId,
        string FirstName,
        string LastName,
        string Email,
        string? Phone,
        Guid? AvatarFileId,
        UserStatus Status,
        IReadOnlyList<RoleName> Roles
    )
    {
        public static EmployeeResult From(
            EmployeeProfile profile,
            User account,
            IReadOnlyDictionary<RoleName, Guid> roles
        )
        {
            HashSet<Guid> assignedRoles = account.Roles.Select( role => role.RoleId ).ToHashSet();

            return new EmployeeResult(
                profile.Id,
                account.Id,
                profile.DepartmentId,
                profile.Name.FirstName,
                profile.Name.LastName,
                account.Email.Value,
                profile.Phone,
                profile.AvatarFileId,
                account.Status,
                roles.Where( role => assignedRoles.Contains( role.Value ) )
                    .Select( role => role.Key )
                    .Order()
                    .ToArray()
            );
        }
    }
}