using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.CandidateInvitations.Commands.InviteExistingCandidate
{
    internal sealed class InviteExistingCandidateCommandHandler(
        ICandidateRepository candidateRepository,
        IUserRepository userRepository,
        ICandidateInvitationRepository candidateInvitationRepository,
        InvitationIssuer issuer,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<InviteExistingCandidateCommand, InvitationResult>
    {
        public async Task<OperationResult<InvitationResult>> HandleAsync( InviteExistingCandidateCommand command )
        {
            OperationResult<Delivery> result = await unitOfWork.InTransactionAsync( async () =>
            {
                Candidate? candidate = await candidateRepository.GetByIdAsync( command.CandidateId );
                User? account = candidate is null ? null : await userRepository.GetByIdAsync( candidate.AccountId );
                if ( account is null )
                {
                    return OperationResult<Delivery>.Failure( OperationError.NotFound );
                }

                if ( account.Status != UserStatus.Invited ||
                     ( await candidateInvitationRepository.GetUnacceptedInvitationsAsync( account.Id ) ).Count > 0 )
                {
                    return OperationResult<Delivery>.Failure( OperationError.Conflict );
                }

                Delivery delivery = issuer.Issue( account, command.ActorId, clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<Delivery>.Success( delivery );
            } );

            return await issuer.SendAsync( result );
        }
    }
}