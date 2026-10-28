using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite
{
    internal sealed class ResendCandidateInviteCommandHandler(
        ICandidateInvitationRepository invitations,
        IUserRepository users,
        InvitationIssuer issuer,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<ResendCandidateInviteCommand, InvitationResult>
    {
        public async Task<OperationResult<InvitationResult>> HandleAsync( ResendCandidateInviteCommand command )
        {
            OperationResult<Delivery> result = await unitOfWork.InTransactionAsync( async () =>
            {
                CandidateInvitation? invitation = await invitations.GetByIdAsync( command.InvitationId );
                if ( invitation is null ||
                     ( invitation.IssuedByAccountId != command.ActorId &&
                       !await users.HasRoleAsync( command.ActorId, RoleName.Admin ) ) )
                {
                    return OperationResult<Delivery>.Failure( OperationError.NotFound );
                }

                User? account = await users.GetByIdAsync( invitation.AccountId );
                if ( account?.Status != UserStatus.Invited )
                {
                    return OperationResult<Delivery>.Failure( OperationError.Conflict );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                IReadOnlyList<CandidateInvitation> open = await invitations.GetUnacceptedInvitationsAsync( account.Id );
                if ( !invitation.AllowsResend( now ) ||
                     open.Any( item => !item.AllowsResend( now ) ) )
                {
                    return OperationResult<Delivery>.Failure( OperationError.RateLimited );
                }

                foreach ( CandidateInvitation previous in open )
                {
                    previous.Revoke( now );
                }

                Delivery delivery = issuer.Issue( account, invitation.IssuedByAccountId, now );
                await unitOfWork.CommitAsync();

                return OperationResult<Delivery>.Success( delivery );
            } );

            return await issuer.SendAsync( result );
        }
    }
}