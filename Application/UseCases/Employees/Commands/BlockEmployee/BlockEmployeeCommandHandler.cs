using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Commands.BlockEmployee
{
    internal sealed class BlockEmployeeCommandHandler(
        EmployeeAccountOperations accounts,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<BlockEmployeeCommand>
    {
        public Task<OperationResult> HandleAsync( BlockEmployeeCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await accounts.FindAsync( command.Id ) is not { } employee )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( !await accounts.CanDisableAsync( employee.Account, command.ActorId ) )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                if ( employee.Account.Block().IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await accounts.ClearManagementAsync( command.Id );
                await accounts.RevokeSessionsAsync( employee.Account.Id, clock.GetUtcNow().UtcDateTime );

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}