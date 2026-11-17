using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.JobApplications.Queries.ListStaffJobApplications
{
    internal sealed class ListStaffJobApplicationsQueryHandler(
        IJobApplicationReadRepository jobApplicationReadRepository,
        IUserRepository userRepository
    )
        : IQueryHandlerWithResult<ListStaffJobApplicationsQuery, IReadOnlyList<StaffJobApplicationSummary>>
    {
        public async Task<OperationResult<IReadOnlyList<StaffJobApplicationSummary>>> HandleAsync(
            ListStaffJobApplicationsQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<StaffJobApplicationSummary>>.Failure( OperationError.Invalid );
            }

            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<StaffJobApplicationSummary> list = await jobApplicationReadRepository.ListStaffAsync(
                query.ActorId,
                isAdmin,
                query.VacancyId,
                query.CandidateId,
                query.StageId,
                query.ActiveOnly,
                query.Offset,
                query.Limit
            );

            return OperationResult<IReadOnlyList<StaffJobApplicationSummary>>.Success( list );
        }
    }
}