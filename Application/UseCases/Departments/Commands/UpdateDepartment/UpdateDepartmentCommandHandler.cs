using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.UpdateDepartment
{
    internal sealed class UpdateDepartmentCommandHandler( IDepartmentStore store )
        : ICommandHandlerWithResult<UpdateDepartmentCommand, DepartmentResult>
    {
        public async Task<OperationResult<DepartmentResult>> HandleAsync( UpdateDepartmentCommand command )
        {
            if ( string.IsNullOrWhiteSpace( command.Name ) )
            {
                return OperationResult<DepartmentResult>.Failure( OperationError.Invalid );
            }

            Department? department = await store.FindAsync( command.Id );
            if ( department is null )
            {
                return OperationResult<DepartmentResult>.Failure( OperationError.NotFound );
            }

            if ( command.ManagerEmployeeId is Guid employeeId &&
                 !await store.CanManageDepartmentAsync( employeeId, department.Id ) )
            {
                return OperationResult<DepartmentResult>.Failure( OperationError.Invalid );
            }

            department.Update( command.Name, command.ManagerEmployeeId );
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