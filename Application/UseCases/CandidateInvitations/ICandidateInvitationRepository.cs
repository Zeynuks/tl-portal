using Domain.Identity;

namespace Application.UseCases.CandidateInvitations
{
    public interface ICandidateInvitationRepository
    {
        Task<CandidateInvitation?> GetByIdAsync( Guid id );
        Task<CandidateInvitation?> GetByTokenHashAsync( string tokenHash );
        Task<IReadOnlyList<CandidateInvitation>> GetUnacceptedInvitationsAsync( Guid accountId );
        void Add( CandidateInvitation invitation );

        Task<CandidateInvitation?> GetLatestByAccountIdAsync( Guid accountId );
    }
}