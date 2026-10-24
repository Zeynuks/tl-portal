using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite
{
    internal sealed class ResendCandidateInviteCommandHandler( CandidateInvitationService service )
        : ICommandHandlerWithResult<ResendCandidateInviteCommand, InvitationResult>
    {
        public Task<OperationResult<InvitationResult>> HandleAsync( ResendCandidateInviteCommand command )
        {
            return service.ResendAsync( command.ActorId, command.InvitationId );
        }
    }
}