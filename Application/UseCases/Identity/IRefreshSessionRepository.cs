using Domain.Identity;

namespace Application.UseCases.Identity
{
    public interface IRefreshSessionRepository
    {
        Task<RefreshSession?> GetByTokenHashAsync( string tokenHash );
        Task<bool> HasActiveSessionAsync( Guid accountId, Guid sessionId, DateTime now );
        Task<IReadOnlyList<RefreshSession>> ListUnrevokedSessionsAsync( Guid accountId );
        void Add( RefreshSession session );
    }
}