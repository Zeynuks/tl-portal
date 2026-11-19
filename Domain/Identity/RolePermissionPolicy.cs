using System.Collections.Frozen;

namespace Domain.Identity
{
    public static class RolePermissionPolicy
    {
        private static readonly FrozenDictionary<RoleName, FrozenSet<PermissionName>> _allowedPermissionsByRole =
            new Dictionary<RoleName, FrozenSet<PermissionName>>
            {
                [ RoleName.Admin ] = FrozenSet.ToFrozenSet(
                [
                    PermissionName.DepartmentManage,
                    PermissionName.EmployeeManage,
                    PermissionName.CandidateInvitationManage,
                    PermissionName.VacancyManage,
                    PermissionName.ApplicationManage,
                    PermissionName.CandidateCatalog,
                    PermissionName.ApplicationView,
                    PermissionName.CandidateDocumentView,
                    PermissionName.CandidateDocumentManage
                ] ),

                [ RoleName.Recruiter ] = FrozenSet.ToFrozenSet(
                [
                    PermissionName.CandidateInvitationManage,
                    PermissionName.VacancyManage,
                    PermissionName.ApplicationManage,
                    PermissionName.CandidateCatalog,
                    PermissionName.ApplicationView,
                    PermissionName.CandidateDocumentView,
                    PermissionName.CandidateDocumentManage
                ] ),

                [ RoleName.Mentor ] = FrozenSet.ToFrozenSet(
                [
                    PermissionName.ApplicationView,
                    PermissionName.CandidateDocumentView
                ] ),

                [ RoleName.Candidate ] = FrozenSet.ToFrozenSet(
                [
                    PermissionName.OwnApplicationView,
                    PermissionName.OwnCandidateProfile,
                    PermissionName.CandidateDocumentView,
                    PermissionName.CandidateDocumentManage
                ] )
            }.ToFrozenDictionary();

        public static bool CanGrant( RoleName role, PermissionName permission )
        {
            return _allowedPermissionsByRole.TryGetValue( role, out var allowedPermissions )
                   && allowedPermissions.Contains( permission );
        }

        public static IReadOnlySet<PermissionName> GetAllowedPermissions( RoleName role )
        {
            return _allowedPermissionsByRole.TryGetValue( role, out var allowedPermissions )
                ? allowedPermissions
                : FrozenSet<PermissionName>.Empty;
        }
    }
}