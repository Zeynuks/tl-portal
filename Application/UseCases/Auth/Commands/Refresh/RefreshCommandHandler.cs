using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Auth.Commands.Refresh
{
    internal sealed class RefreshCommandHandler( AuthService service )
        : ICommandHandlerWithResult<RefreshCommand, SessionResult>
    {
        public Task<OperationResult<SessionResult>> HandleAsync( RefreshCommand command )
        {
            return service.RefreshAsync( command.Token );
        }
    }
}