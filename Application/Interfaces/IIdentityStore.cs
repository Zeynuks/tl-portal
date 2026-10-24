using Domain.Identity;
using Domain.Recruitment;

namespace Application.Interfaces
{
    public interface IIdentityStore
    {
        Task<User?> FindAccountAsync( Guid id );
        Task<User?> FindAccountAsync( EmailAddress email );
        Task<bool> EmailExistsAsync( EmailAddress email );
        Task<Guid> GetRoleIdAsync( RoleName role );
        Task<bool> HasRoleAsync( Guid accountId, RoleName role );
        Task<bool> HasPermissionAsync( Guid accountId, string permission );
        Task<CandidateInvitation?> FindInvitationAsync( Guid id );
        Task<CandidateInvitation?> FindInvitationAsync( string tokenHash );
        Task<IReadOnlyList<CandidateInvitation>> GetUnacceptedInvitationsAsync( Guid accountId );
        Task<RefreshSession?> FindSessionAsync( string tokenHash );
        void Add( User account );
        void Add( Candidate candidate );
        void Add( CandidateInvitation invitation );
        void Add( RefreshSession session );
        Task<T> InTransactionAsync<T>( Func<Task<T>> action );
    }
}