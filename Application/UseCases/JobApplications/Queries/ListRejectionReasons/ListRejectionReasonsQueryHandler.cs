using Application.CQRSInterfaces;

namespace Application.UseCases.JobApplications.Queries.ListRejectionReasons
{
    internal sealed class ListRejectionReasonsQueryHandler( IJobApplicationReadRepository jobApplicationReadRepository )
        : IQueryHandlerWithResult<ListRejectionReasonsQuery, IReadOnlyList<RejectionReasonResult>>
    {
        public async Task<OperationResult<IReadOnlyList<RejectionReasonResult>>> HandleAsync(
            ListRejectionReasonsQuery query )
        {
            IReadOnlyList<RejectionReasonResult> reasons =
                await jobApplicationReadRepository.ListRejectionReasonsAsync();

            return OperationResult<IReadOnlyList<RejectionReasonResult>>.Success( reasons );
        }
    }
}