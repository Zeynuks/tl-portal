using Application.CQRSInterfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.ArchiveDepartment
{
    internal sealed class ArchiveDepartmentCommandHandler(
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider )
        : ICommandHandler<ArchiveDepartmentCommand>
    {
        public Task<OperationResult> HandleAsync( ArchiveDepartmentCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                Department? department = await departmentRepository.GetByIdAsync( command.Id );
                if ( department is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                bool hasEmployeesOrVacancies = await departmentRepository.HasEmployeesOrVacanciesAsync( department.Id );
                if ( department.Archive( hasEmployeesOrVacancies, timeProvider.GetUtcNow().UtcDateTime ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}