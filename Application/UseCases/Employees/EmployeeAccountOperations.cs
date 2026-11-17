using Application.UseCases.Departments;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Organization;

namespace Application.UseCases.Employees
{
    internal sealed class EmployeeAccountOperations(
        IEmployeeRepository employeeRepository,
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IRefreshSessionRepository refreshSessionRepository,
        IDepartmentRepository departmentRepository
    )
    {
        public async Task<(EmployeeProfile Profile, User Account)?> FindAsync( Guid id )
        {
            EmployeeProfile? profile = await employeeRepository.GetByIdAsync( id );
            if ( profile is null )
            {
                return null;
            }

            User? account = await userRepository.GetByIdWithRolesAsync( profile.AccountId );

            return account is null ? null : ( profile, account );
        }

        public async Task<bool> CanDisableAsync( User account, Guid actorId )
        {
            if ( account.Id == actorId )
            {
                return false;
            }

            Guid adminRoleId = await roleRepository.GetRoleIdAsync( RoleName.Admin );

            return await CanRemoveAdminAsync( account, actorId, adminRoleId );
        }

        public async Task<bool> CanRemoveAdminAsync( User account, Guid actorId, Guid adminRoleId )
        {
            if ( account.Roles.All( role => role.RoleId != adminRoleId ) )
            {
                return true;
            }

            return account.Id != actorId &&
                   ( account.Status != UserStatus.Active ||
                     await userRepository.HasOtherActiveAdminAsync( account.Id, adminRoleId ) );
        }

        public async Task ClearManagementAsync( Guid employeeId )
        {
            IReadOnlyList<Department> managed = await departmentRepository.FindManagedDepartmentsAsync( employeeId );
            foreach ( Department department in managed )
            {
                department.ClearManager();
            }
        }

        public async Task RevokeSessionsAsync( Guid accountId, DateTime now )
        {
            IReadOnlyList<RefreshSession> sessions =
                await refreshSessionRepository.ListUnrevokedSessionsAsync( accountId );
            foreach ( RefreshSession session in sessions )
            {
                session.Revoke( now );
            }
        }
    }
}