using Application.CQRSInterfaces;

namespace Application.UseCases.Employees.Commands.UnblockEmployee
{
    internal sealed class UnblockEmployeeCommandHandler( EmployeeAccountOperations accounts, IUnitOfWork unitOfWork )
        : ICommandHandler<UnblockEmployeeCommand>
    {
        public Task<OperationResult> HandleAsync( UnblockEmployeeCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                if ( await accounts.FindAsync( command.Id ) is not { } employee )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( employee.Account.Unblock().IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}