using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Employees;
using Application.UseCases.Employees.Commands.CreateEmployee;
using Application.UseCases.Employees.Commands.UpdateEmployee;
using Domain.Common;
using Domain.Identity;
using Domain.Organization;

namespace Application.UseCases.Services
{
    internal sealed class EmployeeService(
        IEmployeeStore employees,
        IIdentityStore identity,
        IDepartmentStore departments,
        IIdentitySecrets secrets,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
    {
        public Task<OperationResult<EmployeeResult>> CreateAsync( CreateEmployeeCommand command )
        {
            if ( !EmailAddress.TryCreate( command.Email, out EmailAddress? email ) ||
                 !PersonName.TryCreate( command.FirstName, command.LastName, out PersonName? name ) ||
                 !AccountPassword.TryCreate( command.Password, out AccountPassword? password ) ||
                 ParseRoles( command.Roles ) is not { } requestedRoles )
            {
                return Task.FromResult( OperationResult<EmployeeResult>.Failure( OperationError.Invalid ) );
            }

            return identity.InTransactionAsync( async () =>
            {
                if ( await departments.FindAsync( command.DepartmentId ) is null )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Invalid );
                }

                if ( await identity.EmailExistsAsync( email ) )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Conflict );
                }

                IReadOnlyDictionary<RoleName, Guid> roles = await employees.GetRolesAsync();
                User account = User.Create( email );
                SetRoles( account, requestedRoles, roles );
                account.Activate( secrets.HashPassword( account, password ), clock.GetUtcNow().UtcDateTime );
                EmployeeProfile profile = EmployeeProfile.Create( account.Id, command.DepartmentId, name, command.Phone, null );
                identity.Add( account );
                employees.Add( profile );
                await unitOfWork.CommitAsync();

                return OperationResult<EmployeeResult>.Success( EmployeeResult.From( profile, account, roles ) );
            } );
        }

        public Task<OperationResult<EmployeeResult>> UpdateAsync( UpdateEmployeeCommand command )
        {
            if ( !PersonName.TryCreate( command.FirstName, command.LastName, out PersonName? name ) ||
                 ParseRoles( command.Roles ) is not { } requestedRoles )
            {
                return Task.FromResult( OperationResult<EmployeeResult>.Failure( OperationError.Invalid ) );
            }

            return identity.InTransactionAsync( async () =>
            {
                if ( await employees.FindAsync( command.Id ) is not { } employee )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.NotFound );
                }

                if ( await departments.FindAsync( command.DepartmentId ) is null )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Invalid );
                }

                IReadOnlyDictionary<RoleName, Guid> roles = await employees.GetRolesAsync();
                if ( !requestedRoles.Contains( RoleName.Admin ) &&
                     !await CanRemoveAdminAsync( employee.Account, command.ActorId, roles[ RoleName.Admin ] ) )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Conflict );
                }

                if ( employee.Profile.DepartmentId != command.DepartmentId )
                {
                    await ClearManagementAsync( employee.Profile.Id );
                }

                employee.Profile.Update( command.DepartmentId, name, command.Phone );
                SetRoles( employee.Account, requestedRoles, roles );
                await unitOfWork.CommitAsync();

                return OperationResult<EmployeeResult>.Success( EmployeeResult.From( employee.Profile, employee.Account, roles ) );
            } );
        }

        public Task<OperationResult<bool>> ChangeStatusAsync( Guid id, Guid actorId, bool block )
        {
            return identity.InTransactionAsync( async () =>
            {
                if ( await employees.FindAsync( id ) is not { } employee )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( block && !await CanDisableAsync( employee.Account, actorId ) )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                Result change = block ? employee.Account.Block() : employee.Account.Unblock();
                if ( change.IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                if ( block )
                {
                    await ClearManagementAsync( id );
                    await RevokeSessionsAsync( employee.Account.Id, clock.GetUtcNow().UtcDateTime );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }

        public Task<OperationResult<bool>> ArchiveAsync( Guid id, Guid actorId )
        {
            return identity.InTransactionAsync( async () =>
            {
                if ( await employees.FindAsync( id ) is not { } employee )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( !await CanDisableAsync( employee.Account, actorId ) )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                employee.Account.Archive( now );
                await ClearManagementAsync( id );
                await RevokeSessionsAsync( employee.Account.Id, now );
                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }

        private async Task<bool> CanDisableAsync( User account, Guid actorId )
        {
            if ( account.Id == actorId )
            {
                return false;
            }

            Guid adminRoleId = await identity.GetRoleIdAsync( RoleName.Admin );

            return await CanRemoveAdminAsync( account, actorId, adminRoleId );
        }

        private async Task<bool> CanRemoveAdminAsync( User account, Guid actorId, Guid adminRoleId )
        {
            if ( account.Roles.All( role => role.RoleId != adminRoleId ) )
            {
                return true;
            }

            return account.Id != actorId &&
                   ( account.Status != UserStatus.Active || await employees.HasOtherActiveAdminAsync( account.Id, adminRoleId ) );
        }

        private async Task ClearManagementAsync( Guid employeeId )
        {
            IReadOnlyList<Department> managed = await employees.FindManagedDepartmentsAsync( employeeId );
            foreach ( Department department in managed )
            {
                department.ClearManager();
            }
        }

        private async Task RevokeSessionsAsync( Guid accountId, DateTime now )
        {
            IReadOnlyList<RefreshSession> sessions = await employees.ListUnrevokedSessionsAsync( accountId );
            foreach ( RefreshSession session in sessions )
            {
                session.Revoke( now );
            }
        }

        private static HashSet<RoleName>? ParseRoles( IReadOnlyList<string>? names )
        {
            if ( names is null || names.Count is < 1 or > 3 )
            {
                return null;
            }

            HashSet<RoleName> roles = [ ];
            foreach ( string name in names )
            {
                if ( !Enum.TryParse( name, ignoreCase: true, out RoleName role ) ||
                     role is not ( RoleName.Admin or RoleName.Recruiter or RoleName.Mentor ) ||
                     !string.Equals( name, role.ToString(), StringComparison.OrdinalIgnoreCase ) ||
                     !roles.Add( role ) )
                {
                    return null;
                }
            }

            return roles;
        }

        private static void SetRoles( User account, HashSet<RoleName> requestedRoles, IReadOnlyDictionary<RoleName, Guid> roles )
        {
            HashSet<Guid> requestedIds = requestedRoles.Select( role => roles[ role ] ).ToHashSet();
            Guid[] removedIds = account.Roles.Select( role => role.RoleId ).Where( id => !requestedIds.Contains( id ) ).ToArray();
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