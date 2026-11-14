using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.CandidateInvitations.Commands.InviteExistingCandidate
{
    internal sealed class InviteExistingCandidateCommandHandler(
        ICandidateRepository candidates,
        IUserRepository users,
        ICandidateInvitationRepository invitations,
        InvitationIssuer issuer,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<InviteExistingCandidateCommand, InvitationResult>
    {
        public async Task<OperationResult<InvitationResult>> HandleAsync( InviteExistingCandidateCommand command )
        {
            OperationResult<Delivery> result = await unitOfWork.InTransactionAsync( async () =>
            {
                Candidate? candidate = await candidates.GetByIdAsync( command.CandidateId );
                User? account = candidate is null ? null : await users.GetByIdAsync( candidate.AccountId );
                if ( account is null )
                {
                    return OperationResult<Delivery>.Failure( OperationError.NotFound );
                }

                if ( account.Status != UserStatus.Invited ||
                     ( await invitations.GetUnacceptedInvitationsAsync( account.Id ) ).Count > 0 )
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