using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite
{
    internal sealed class RevokeCandidateInviteCommandHandler( CandidateInvitationService service )
        : ICommandHandlerWithResult<RevokeCandidateInviteCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( RevokeCandidateInviteCommand command )
        {
            return service.RevokeAsync( command.ActorId, command.InvitationId );
        }
    }
}