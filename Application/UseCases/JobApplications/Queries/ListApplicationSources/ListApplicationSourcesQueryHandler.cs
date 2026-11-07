using Application.CQRSInterfaces;

namespace Application.UseCases.JobApplications.Queries.ListApplicationSources
{
    internal sealed class ListApplicationSourcesQueryHandler( IApplicationSourceRepository sources )
        : IQueryHandlerWithResult<ListApplicationSourcesQuery, IReadOnlyList<ApplicationSourceResult>>
    {
        public async Task<OperationResult<IReadOnlyList<ApplicationSourceResult>>> HandleAsync(
            ListApplicationSourcesQuery query )
        {
            IReadOnlyList<ApplicationSourceResult> list = await sources.ListAsync();

            return OperationResult<IReadOnlyList<ApplicationSourceResult>>.Success( list );
        }
    }
}