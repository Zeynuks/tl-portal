using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Identity;

namespace Application.UseCases.Services
{
    public sealed record SessionResult(
        string AccessToken,
        DateTime AccessExpiresAt,
        string RefreshToken,
        DateTime RefreshExpiresAt
    );

    public sealed class AuthService(
        IIdentityStore store,
        IIdentitySecrets secrets,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
    {
        public Task<OperationResult<SessionResult>> LoginAsync( string email, string password )
        {
            if ( !EmailAddress.TryCreate( email, out EmailAddress? address ) )
            {
                return Task.FromResult( OperationResult<SessionResult>.Failure( OperationError.Unauthorized ) );
            }

            return store.InTransactionAsync( async () =>
            {
                User? user = await store.FindAccountAsync( address );
                if ( user?.Status != UserStatus.Active || !secrets.VerifyPassword( user, password ) )
                {
                    return OperationResult<SessionResult>.Failure( OperationError.Unauthorized );
                }

                return await IssueAsync( user, null, clock.GetUtcNow().UtcDateTime );
            } );
        }

        public Task<OperationResult<SessionResult>> RefreshAsync( string token )
        {
            return store.InTransactionAsync( async () =>
            {
                RefreshSession? session = await store.FindSessionAsync( secrets.HashToken( token ) );
                DateTime now = clock.GetUtcNow().UtcDateTime;
                if ( session is null || !session.IsActive( now ) )
                {
                    return OperationResult<SessionResult>.Failure( OperationError.Unauthorized );
                }

                User? user = await store.FindAccountAsync( session.AccountId );
                if ( user?.Status != UserStatus.Active )
                {
                    return OperationResult<SessionResult>.Failure( OperationError.Unauthorized );
                }

                return await IssueAsync( user, session, now );
            } );
        }

        public Task<OperationResult<bool>> LogoutAsync( string token )
        {
            return store.InTransactionAsync( async () =>
            {
                RefreshSession? session = await store.FindSessionAsync( secrets.HashToken( token ) );
                if ( session is not null )
                {
                    session.Revoke( clock.GetUtcNow().UtcDateTime );
                    await unitOfWork.CommitAsync();
                }

                return OperationResult<bool>.Success( true );
            } );
        }

        private async Task<OperationResult<SessionResult>> IssueAsync( User user, RefreshSession? previous, DateTime now )
        {
            string token = secrets.GenerateToken();
            RefreshSession session = RefreshSession.Start( user.Id, secrets.HashToken( token ), now.AddDays( 7 ), now );
            previous?.ReplaceWith( session, now );
            store.Add( session );
            await unitOfWork.CommitAsync();
            DateTime accessExpiresAt = now.AddMinutes( 15 );

            return OperationResult<SessionResult>.Success(
                new SessionResult( secrets.CreateAccessToken( user, accessExpiresAt ), accessExpiresAt, token, session.ExpiresAt )
            );
        }
    }
}