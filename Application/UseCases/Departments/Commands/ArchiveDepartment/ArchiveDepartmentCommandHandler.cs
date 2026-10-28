using Application.CQRSInterfaces;
using Domain.Organization;

namespace Application.UseCases.Departments.Commands.ArchiveDepartment
{
    internal sealed class ArchiveDepartmentCommandHandler(
        IDepartmentRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider )
        : ICommandHandlerWithResult<ArchiveDepartmentCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ArchiveDepartmentCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                Department? department = await repository.GetByIdAsync( command.Id );
                if ( department is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                bool hasEmployeesOrVacancies = await repository.HasEmployeesOrVacanciesAsync( department.Id );
                if ( department.Archive( hasEmployeesOrVacancies, timeProvider.GetUtcNow().UtcDateTime ).IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}