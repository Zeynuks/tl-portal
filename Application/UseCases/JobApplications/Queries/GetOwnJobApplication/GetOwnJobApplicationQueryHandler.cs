using Application.CQRSInterfaces;

namespace Application.UseCases.JobApplications.Queries.GetOwnJobApplication
{
    internal sealed class GetOwnJobApplicationQueryHandler( IJobApplicationReadRepository jobApplicationReadRepository )
        : IQueryHandlerWithResult<GetOwnJobApplicationQuery, CandidateJobApplicationDetail>
    {
        public async Task<OperationResult<CandidateJobApplicationDetail>> HandleAsync( GetOwnJobApplicationQuery query )
        {
            CandidateJobApplicationDetail? detail =
                await jobApplicationReadRepository.GetCandidateAsync( query.Id, query.ActorId );

            return detail is null
                ? OperationResult<CandidateJobApplicationDetail>.Failure( OperationError.NotFound )
                : OperationResult<CandidateJobApplicationDetail>.Success( detail );
        }
    }
}