using Application.CQRSInterfaces;
using Domain.Identity;

namespace Application.UseCases.Candidates.Commands.BlockCandidate
{
    internal sealed class BlockCandidateCommandHandler(
        CandidateAccountOperations accounts,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandler<BlockCandidateCommand>
    {
        public Task<OperationResult> HandleAsync( BlockCandidateCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                OperationResult<User> result = await accounts.FindAsync( command.Id, command.ActorId );
                if ( result.Error is { } error )
                {
                    return OperationResult.Failure( error );
                }

                User account = result.Value!;
                if ( account.Block().IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await accounts.RevokeSessionsAsync( account.Id, clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}