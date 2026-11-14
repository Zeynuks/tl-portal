using Application.CQRSInterfaces;

namespace Application.UseCases.Candidates.Queries.GetCandidate
{
    internal sealed class GetCandidateQueryHandler( ICandidateReadRepository repository )
        : IQueryHandlerWithResult<GetCandidateQuery, CandidateResult>
    {
        public async Task<OperationResult<CandidateResult>> HandleAsync( GetCandidateQuery query )
        {
            CandidateResult? candidate = await repository.GetByIdAsync( query.Id );

            return candidate is null
                ? OperationResult<CandidateResult>.Failure( OperationError.NotFound )
                : OperationResult<CandidateResult>.Success( candidate );
        }
    }
}