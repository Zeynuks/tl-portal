using Application.CQRSInterfaces;
using Application.UseCases.Employees;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.JobApplications.Queries.ListAssignedRecruiters
{
    internal sealed class ListAssignedRecruitersQueryHandler(
        IJobApplicationReadRepository jobApplicationReadRepository,
        IUserRepository userRepository
    )
        : IQueryHandlerWithResult<ListAssignedRecruitersQuery, EmployeeOptionResult[]>
    {
        public async Task<OperationResult<EmployeeOptionResult[]>> HandleAsync( ListAssignedRecruitersQuery query )
        {
            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            EmployeeOptionResult[]? result = await jobApplicationReadRepository.ListAssignedRecruitersAsync(
                query.VacancyId,
                query.ActorId,
                isAdmin
            );

            return result is null
                ? OperationResult<EmployeeOptionResult[]>.Failure( OperationError.NotFound )
                : OperationResult<EmployeeOptionResult[]>.Success( result );
        }
    }
}