using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Departments;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;

namespace Application.UseCases.Employees.Commands.UpdateEmployee
{
    internal sealed class UpdateEmployeeCommandHandler(
        EmployeeAccountOperations accounts,
        IUserRepository users,
        IIdentitySecrets secrets,
        TimeProvider clock,
        IRoleRepository roleRepository,
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<UpdateEmployeeCommand, EmployeeResult>
    {
        public Task<OperationResult<EmployeeResult>> HandleAsync( UpdateEmployeeCommand command )
        {
            if ( !PersonName.TryCreate( command.FirstName, command.LastName, out PersonName? name ) ||
                 EmployeeRoles.Parse( command.Roles ) is not { } requestedRoles )
            {
                return Task.FromResult( OperationResult<EmployeeResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await accounts.FindAsync( command.Id ) is not { } employee )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.NotFound );
                }

                if ( await departmentRepository.GetByIdAsync( command.DepartmentId ) is null )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Invalid );
                }

                IReadOnlyDictionary<RoleName, Guid> roleIds = await roleRepository.GetRolesAsync();
                if ( !requestedRoles.Contains( RoleName.Admin ) &&
                     !await accounts.CanRemoveAdminAsync( employee.Account, command.ActorId,
                         roleIds[ RoleName.Admin ] ) )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Conflict );
                }

                User account = employee.Account;
                if ( !EmailAddress.TryCreate( command.Email ?? account.Email.Value, out EmailAddress? email ) )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Invalid );
                }

                if ( email != account.Email && await users.EmailExistsAsync( email ) )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Conflict );
                }

                string? hash = null;
                if ( command.Password is not null )
                {
                    if ( !AccountPassword.TryCreate( command.Password, out AccountPassword? password ) )
                    {
                        return OperationResult<EmployeeResult>.Failure( OperationError.Invalid );
                    }

                    hash = secrets.HashPassword( account, password );
                }

                if ( hash is not null || email != account.Email )
                {
                    account.UpdateCredentials( email, hash );
                    await accounts.RevokeSessionsAsync( account.Id, clock.GetUtcNow().UtcDateTime );
                }

                if ( employee.Profile.DepartmentId != command.DepartmentId )
                {
                    await accounts.ClearManagementAsync( employee.Profile.Id );
                }

                employee.Profile.Update( command.DepartmentId, name, command.Phone );
                EmployeeRoles.Apply( employee.Account, requestedRoles, roleIds );
                await unitOfWork.CommitAsync();

                return OperationResult<EmployeeResult>.Success( EmployeeResult.From( employee.Profile, employee.Account,
                    roleIds ) );
            } );
        }
    }
}