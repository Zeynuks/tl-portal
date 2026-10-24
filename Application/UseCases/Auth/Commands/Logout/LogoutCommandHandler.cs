using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Auth.Commands.Logout
{
    internal sealed class LogoutCommandHandler( AuthService service )
        : ICommandHandlerWithResult<LogoutCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( LogoutCommand command )
        {
            return service.LogoutAsync( command.Token );
        }
    }
}