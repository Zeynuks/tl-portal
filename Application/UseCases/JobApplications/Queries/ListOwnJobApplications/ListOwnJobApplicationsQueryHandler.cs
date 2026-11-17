using Application.CQRSInterfaces;

namespace Application.UseCases.JobApplications.Queries.ListOwnJobApplications
{
    internal sealed class ListOwnJobApplicationsQueryHandler(
        IJobApplicationReadRepository jobApplicationReadRepository
    )
        : IQueryHandlerWithResult<ListOwnJobApplicationsQuery, IReadOnlyList<JobApplicationSummary>>
    {
        public async Task<OperationResult<IReadOnlyList<JobApplicationSummary>>> HandleAsync(
            ListOwnJobApplicationsQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<JobApplicationSummary>>.Failure( OperationError.Invalid );
            }

            IReadOnlyList<JobApplicationSummary> list =
                await jobApplicationReadRepository.ListCandidateAsync( query.ActorId, query.Offset, query.Limit );

            return OperationResult<IReadOnlyList<JobApplicationSummary>>.Success( list );
        }
    }
}