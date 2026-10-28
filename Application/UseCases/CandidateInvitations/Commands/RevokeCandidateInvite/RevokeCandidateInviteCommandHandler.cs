using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite
{
    internal sealed class RevokeCandidateInviteCommandHandler(
        ICandidateInvitationRepository invitations,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<RevokeCandidateInviteCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( RevokeCandidateInviteCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                CandidateInvitation? invitation = await invitations.GetByIdAsync( command.InvitationId );
                if ( invitation is null ||
                     ( invitation.IssuedByAccountId != command.ActorId &&
                       !await users.HasRoleAsync( command.ActorId, RoleName.Admin ) ) )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( invitation.AcceptedAt.HasValue )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                invitation.Revoke( clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}