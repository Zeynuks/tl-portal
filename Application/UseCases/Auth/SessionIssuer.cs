using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Auth
{
    internal sealed class SessionIssuer(
        IRefreshSessionRepository refreshSessionRepository,
        IIdentitySecrets secrets
    )
    {
        public SessionResult Issue( Guid accountId, RefreshSession? previous, DateTime now )
        {
            string token = secrets.GenerateToken();
            RefreshSession session =
                RefreshSession.Start( accountId, secrets.HashToken( token ), now.AddDays( 7 ), now );
            previous?.ReplaceWith( session, now );
            refreshSessionRepository.Add( session );
            DateTime accessExpiresAt = now.AddMinutes( 15 );

            return new SessionResult(
                secrets.CreateAccessToken( session, accessExpiresAt ),
                accessExpiresAt,
                token,
                session.ExpiresAt
            );
        }
    }
}