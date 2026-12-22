using Domain.Recruitment;

namespace Application.UseCases.Candidates
{
    public interface ICandidateRepository
    {
        Task<Candidate?> GetByIdAsync( Guid id );
        Task<Candidate?> GetByAccountIdAsync( Guid accountId );
        void Add( Candidate candidate );

        Task DeleteAsync( Candidate candidate );
    }
}