using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Commands.UnblockEmployee
{
    internal sealed class UnblockEmployeeCommandHandler( EmployeeAccountOperations accounts, IUnitOfWork unitOfWork )
        : ICommandHandlerWithResult<UnblockEmployeeCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( UnblockEmployeeCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await accounts.FindAsync( command.Id ) is not { } employee )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( employee.Account.Unblock().IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}