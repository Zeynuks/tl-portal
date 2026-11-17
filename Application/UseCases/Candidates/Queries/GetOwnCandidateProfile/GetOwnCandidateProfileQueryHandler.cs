using Application.CQRSInterfaces;

namespace Application.UseCases.Candidates.Queries.GetOwnCandidateProfile
{
    internal sealed class GetOwnCandidateProfileQueryHandler( ICandidateReadRepository candidateReadRepository )
        : IQueryHandlerWithResult<GetOwnCandidateProfileQuery, CandidateResult>
    {
        public async Task<OperationResult<CandidateResult>> HandleAsync( GetOwnCandidateProfileQuery query )
        {
            CandidateResult? candidate = await candidateReadRepository.GetByAccountIdAsync( query.AccountId );

            return candidate is null
                ? OperationResult<CandidateResult>.Failure( OperationError.NotFound )
                : OperationResult<CandidateResult>.Success( candidate );
        }
    }
}