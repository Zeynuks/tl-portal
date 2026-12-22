using Application.CQRSInterfaces;
using Application.UseCases.CandidateInvitations;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates.Commands.RemoveCandidate
{
    internal sealed class RemoveCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        ICandidateReadRepository candidateReadRepository,
        IUserRepository userRepository,
        ICandidateInvitationRepository invitationRepository,
        IRefreshSessionRepository sessionRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandler<RemoveCandidateCommand>
    {
        public Task<OperationResult> HandleAsync( RemoveCandidateCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                Candidate? candidate = await candidateRepository.GetByIdAsync( command.Id );
                User? account = candidate is null ? null : await userRepository.GetByIdAsync( candidate.AccountId );
                if ( candidate is null || account is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                CandidateDependencies? dependencies = await candidateReadRepository.GetDependenciesAsync( command.Id );
                CandidateRemoval expected = command.Archive ? CandidateRemoval.Archive : CandidateRemoval.Delete;
                if ( account.Id == command.ActorId || dependencies?.GetRemoval() != expected )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                if ( command.Archive )
                {
                    await ArchiveAsync( account );
                }
                else
                {
                    await candidateRepository.DeleteAsync( candidate );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }

        private async Task ArchiveAsync( User account )
        {
            DateTime now = clock.GetUtcNow().UtcDateTime;
            account.Archive( now );
            foreach ( CandidateInvitation invitation in await invitationRepository.GetUnacceptedInvitationsAsync( account.Id ) )
            {
                invitation.Revoke( now );
            }

            foreach ( RefreshSession session in await sessionRepository.ListUnrevokedSessionsAsync( account.Id ) )
            {
                session.Revoke( now );
            }
        }
    }
}