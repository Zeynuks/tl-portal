using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite
{
    internal sealed class CreateCandidateInviteCommandHandler( CandidateInvitationService service )
        : ICommandHandlerWithResult<CreateCandidateInviteCommand, InvitationResult>
    {
        public Task<OperationResult<InvitationResult>> HandleAsync( CreateCandidateInviteCommand command )
        {
            return service.IssueAsync( command.ActorId, command.Email, command.FirstName, command.LastName );
        }
    }
}