using Application.CQRSInterfaces;
using Domain.Identity;

namespace Application.UseCases.Candidates.Commands.UnblockCandidate
{
    internal sealed class UnblockCandidateCommandHandler(
        CandidateAccountOperations accounts,
        IUnitOfWork unitOfWork
    ) : ICommandHandler<UnblockCandidateCommand>
    {
        public Task<OperationResult> HandleAsync( UnblockCandidateCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                OperationResult<User> result = await accounts.FindAsync( command.Id, command.ActorId );
                if ( result.Error is { } error )
                {
                    return OperationResult.Failure( error );
                }

                User account = result.Value!;
                if ( account.Unblock().IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}