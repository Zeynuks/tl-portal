using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Commands.ArchiveEmployee
{
    internal sealed class ArchiveEmployeeCommandHandler(
        EmployeeAccountOperations accounts,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<ArchiveEmployeeCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ArchiveEmployeeCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await accounts.FindAsync( command.Id ) is not { } employee )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( !await accounts.CanDisableAsync( employee.Account, command.ActorId ) )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                employee.Account.Archive( now );
                await accounts.ClearManagementAsync( command.Id );
                await accounts.RevokeSessionsAsync( employee.Account.Id, now );
                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}