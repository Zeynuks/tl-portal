using Application.CQRSInterfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.CreateDepartment
{
    internal sealed class CreateDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<CreateDepartmentCommand, DepartmentResult>
    {
        public Task<OperationResult<DepartmentResult>> HandleAsync( CreateDepartmentCommand command )
        {
            if ( string.IsNullOrWhiteSpace( command.Name ) )
            {
                return Task.FromResult( OperationResult<DepartmentResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                Department department = Department.Create( command.Name, null );
                departmentRepository.Add( department );
                await unitOfWork.CommitAsync();

                return OperationResult<DepartmentResult>.Success(
                    new DepartmentResult( department.Id, department.Name, department.ManagerEmployeeId )
                );
            } );
        }
    }
}