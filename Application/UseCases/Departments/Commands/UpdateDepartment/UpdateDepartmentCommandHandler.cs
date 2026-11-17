using Application.CQRSInterfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.UpdateDepartment
{
    internal sealed class UpdateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<UpdateDepartmentCommand, DepartmentResult>
    {
        public Task<OperationResult<DepartmentResult>> HandleAsync( UpdateDepartmentCommand command )
        {
            if ( string.IsNullOrWhiteSpace( command.Name ) )
            {
                return Task.FromResult( OperationResult<DepartmentResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                Department? department = await departmentRepository.GetByIdAsync( command.Id );
                if ( department is null )
                {
                    return OperationResult<DepartmentResult>.Failure( OperationError.NotFound );
                }

                if ( command.ManagerEmployeeId is Guid employeeId &&
                     !await departmentRepository.CanManageDepartmentAsync( employeeId, department.Id ) )
                {
                    return OperationResult<DepartmentResult>.Failure( OperationError.Invalid );
                }

                department.Update( command.Name, command.ManagerEmployeeId );
                await unitOfWork.CommitAsync();

                return OperationResult<DepartmentResult>.Success(
                    new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId )
                );
            } );
        }
    }
}