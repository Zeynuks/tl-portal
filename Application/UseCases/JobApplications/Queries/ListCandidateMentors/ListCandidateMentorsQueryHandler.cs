using Application.CQRSInterfaces;

namespace Application.UseCases.JobApplications.Queries.ListCandidateMentors
{
    internal sealed class ListCandidateMentorsQueryHandler(
        ICandidateMentorReadRepository candidateMentorReadRepository
    )
        : IQueryHandlerWithResult<ListCandidateMentorsQuery, IReadOnlyList<CandidateMentorResult>>
    {
        public async Task<OperationResult<IReadOnlyList<CandidateMentorResult>>> HandleAsync(
            ListCandidateMentorsQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<CandidateMentorResult>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<CandidateMentorResult> list =
                await candidateMentorReadRepository.ListAsync( query.Offset, query.Limit );

            return OperationResult<IReadOnlyList<CandidateMentorResult>>.Success( list );
        }
    }
}