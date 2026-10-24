using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.CandidateInvitations.Commands.ActivateCandidate
{
    internal sealed class ActivateCandidateCommandHandler( CandidateInvitationService service )
        : ICommandHandlerWithResult<ActivateCandidateCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ActivateCandidateCommand command )
        {
            return service.ActivateAsync( command.Token, command.Code, command.Password );
        }
    }
}