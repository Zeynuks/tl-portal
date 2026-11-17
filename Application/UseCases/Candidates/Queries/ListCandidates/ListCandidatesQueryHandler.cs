using Application.CQRSInterfaces;
using Domain.Identity;

namespace Application.UseCases.Candidates.Queries.ListCandidates
{
    internal sealed class ListCandidatesQueryHandler( ICandidateReadRepository candidateReadRepository )
        : IQueryHandlerWithResult<ListCandidatesQuery, IReadOnlyList<CandidateResult>>
    {
        public async Task<OperationResult<IReadOnlyList<CandidateResult>>> HandleAsync( ListCandidatesQuery query )
        {
            EmailAddress? email = null;
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 ||
                 ( query.Email is not null && !EmailAddress.TryCreate( query.Email, out email ) ) )
            {
                return OperationResult<IReadOnlyList<CandidateResult>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<CandidateResult> candidates =
                await candidateReadRepository.ListAsync( email, query.Offset, query.Limit );

            return OperationResult<IReadOnlyList<CandidateResult>>.Success( candidates );
        }
    }
}