using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Auth.Commands.Refresh
{
    internal sealed class RefreshCommandHandler(
        IUserRepository userRepository,
        IRefreshSessionRepository refreshSessionRepository,
        IIdentitySecrets secrets,
        SessionIssuer issuer,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<RefreshCommand, SessionResult>
    {
        public Task<OperationResult<SessionResult>> HandleAsync( RefreshCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                RefreshSession? session =
                    await refreshSessionRepository.GetByTokenHashAsync( secrets.HashToken( command.Token ) );
                DateTime now = clock.GetUtcNow().UtcDateTime;
                if ( session is null || !session.IsActive( now ) )
                {
                    return OperationResult<SessionResult>.Failure( OperationError.Unauthorized );
                }

                User? user = await userRepository.GetByIdAsync( session.AccountId );
                if ( user?.Status != UserStatus.Active )
                {
                    return OperationResult<SessionResult>.Failure( OperationError.Unauthorized );
                }

                SessionResult renewed = issuer.Issue( user.Id, session, now );
                await unitOfWork.CommitAsync();

                return OperationResult<SessionResult>.Success( renewed );
            } );
        }
    }
}