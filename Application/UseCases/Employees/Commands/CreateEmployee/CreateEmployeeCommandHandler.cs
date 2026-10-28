using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Departments;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Organization;

namespace Application.UseCases.Employees.Commands.CreateEmployee
{
    internal sealed class CreateEmployeeCommandHandler(
        IEmployeeRepository employees,
        IUserRepository users,
        IRoleRepository roles,
        IDepartmentRepository departments,
        IIdentitySecrets secrets,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<CreateEmployeeCommand, EmployeeResult>
    {
        public Task<OperationResult<EmployeeResult>> HandleAsync( CreateEmployeeCommand command )
        {
            if ( !EmailAddress.TryCreate( command.Email, out EmailAddress? email ) ||
                 !PersonName.TryCreate( command.FirstName, command.LastName, out PersonName? name ) ||
                 !AccountPassword.TryCreate( command.Password, out AccountPassword? password ) ||
                 EmployeeRoles.Parse( command.Roles ) is not { } requestedRoles )
            {
                return Task.FromResult( OperationResult<EmployeeResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await departments.GetByIdAsync( command.DepartmentId ) is null )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Invalid );
                }

                if ( await users.EmailExistsAsync( email ) )
                {
                    return OperationResult<EmployeeResult>.Failure( OperationError.Conflict );
                }

                IReadOnlyDictionary<RoleName, Guid> roleIds = await roles.GetRolesAsync();
                User account = User.Create( email );
                EmployeeRoles.Apply( account, requestedRoles, roleIds );
                account.Activate( secrets.HashPassword( account, password ), clock.GetUtcNow().UtcDateTime );
                EmployeeProfile profile =
                    EmployeeProfile.Create( account.Id, command.DepartmentId, name, command.Phone, null );
                users.Add( account );
                employees.Add( profile );
                await unitOfWork.CommitAsync();

                return OperationResult<EmployeeResult>.Success( EmployeeResult.From( profile, account, roleIds ) );
            } );
        }
    }
}