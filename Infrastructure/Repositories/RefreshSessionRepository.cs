using Application.UseCases.Identity;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class RefreshSessionRepository( TlPortalDbContext db ) : IRefreshSessionRepository
    {
        public Task<RefreshSession?> GetByTokenHashAsync( string tokenHash )
        {
            return db.RefreshSessions.SingleOrDefaultAsync( item => item.TokenHash == tokenHash );
        }

        public Task<bool> HasActiveSessionAsync( Guid accountId, Guid sessionId, DateTime now )
        {
            return (
                from session in db.RefreshSessions
                join account in db.Accounts on session.AccountId equals account.Id
                where session.Id == sessionId && session.AccountId == accountId &&
                      session.RevokedAt == null && session.ExpiresAt > now && account.Status == UserStatus.Active
                select session.Id
            ).AnyAsync();
        }

        public async Task<IReadOnlyList<RefreshSession>> ListUnrevokedSessionsAsync( Guid accountId )
        {
            return await db.RefreshSessions
                .Where( session => session.AccountId == accountId && session.RevokedAt == null )
                .ToListAsync();
        }

        public void Add( RefreshSession session )
        {
            db.RefreshSessions.Add( session );
        }
    }
}