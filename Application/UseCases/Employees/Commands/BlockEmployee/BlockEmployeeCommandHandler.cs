using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Commands.BlockEmployee
{
    internal sealed class BlockEmployeeCommandHandler(
        EmployeeAccountOperations accounts,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<BlockEmployeeCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( BlockEmployeeCommand command )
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

                if ( employee.Account.Block().IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await accounts.ClearManagementAsync( command.Id );
                await accounts.RevokeSessionsAsync( employee.Account.Id, clock.GetUtcNow().UtcDateTime );

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}