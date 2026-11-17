using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Auth.Commands.Login
{
    internal sealed class LoginCommandHandler(
        IUserRepository userRepository,
        IIdentitySecrets secrets,
        SessionIssuer issuer,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<LoginCommand, SessionResult>
    {
        public Task<OperationResult<SessionResult>> HandleAsync( LoginCommand command )
        {
            if ( !EmailAddress.TryCreate( command.Email, out EmailAddress? address ) )
            {
                return Task.FromResult( OperationResult<SessionResult>.Failure( OperationError.Unauthorized ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                User? user = await userRepository.GetByEmailAsync( address );
                if ( user?.Status != UserStatus.Active || !secrets.VerifyPassword( user, command.Password ) )
                {
                    return OperationResult<SessionResult>.Failure( OperationError.Unauthorized );
                }

                SessionResult session = issuer.Issue( user.Id, null, clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<SessionResult>.Success( session );
            } );
        }
    }
}