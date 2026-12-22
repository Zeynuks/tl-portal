using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates
{
    public interface ICandidateReadRepository
    {
        Task<IReadOnlyList<CandidateResult>> ListAsync( EmailAddress? email, int offset, int limit );
        Task<CandidateResult?> GetByIdAsync( Guid id );
        Task<CandidateResult?> GetByAccountIdAsync( Guid accountId );

        Task<CandidateDependencies?> GetDependenciesAsync( Guid id );
    }
}