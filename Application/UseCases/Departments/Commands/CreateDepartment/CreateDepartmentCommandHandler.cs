using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.CreateDepartment
{
    internal sealed class CreateDepartmentCommandHandler( IDepartmentStore store )
        : ICommandHandlerWithResult<CreateDepartmentCommand, DepartmentResult>
    {
        public async Task<OperationResult<DepartmentResult>> HandleAsync( CreateDepartmentCommand command )
        {
            if ( string.IsNullOrWhiteSpace( command.Name ) )
            {
                return OperationResult<DepartmentResult>.Failure( OperationError.Invalid );
            }

            Department department = Department.Create( command.Name, null );
            store.Add( department );
            if ( !await store.SaveAsync() )
            {
                return OperationResult<DepartmentResult>.Failure( OperationError.Conflict );
            }

            return OperationResult<DepartmentResult>.Success(
                new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId )
            );
        }
    }
}