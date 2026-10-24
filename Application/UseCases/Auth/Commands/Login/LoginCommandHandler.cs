using Application.CQRSInterfaces;
using Application.UseCases.Services;

namespace Application.UseCases.Auth.Commands.Login
{
    internal sealed class LoginCommandHandler( AuthService service )
        : ICommandHandlerWithResult<LoginCommand, SessionResult>
    {
        public Task<OperationResult<SessionResult>> HandleAsync( LoginCommand command )
        {
            return service.LoginAsync( command.Email, command.Password );
        }
    }
}