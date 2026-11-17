using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Auth.Commands.Logout
{
    internal sealed class LogoutCommandHandler(
        IRefreshSessionRepository refreshSessionRepository,
        IIdentitySecrets secrets,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<LogoutCommand>
    {
        public Task<OperationResult> HandleAsync( LogoutCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                RefreshSession? session =
                    await refreshSessionRepository.GetByTokenHashAsync( secrets.HashToken( command.Token ) );
                if ( session is not null )
                {
                    session.Revoke( clock.GetUtcNow().UtcDateTime );
                    await unitOfWork.CommitAsync();
                }

                return OperationResult.Success;
            } );
        }
    }
}