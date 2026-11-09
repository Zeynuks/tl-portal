using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.JobApplications.Queries.GetStaffJobApplication
{
    internal sealed class GetStaffJobApplicationQueryHandler(
        IJobApplicationReadRepository applications,
        IUserRepository users )
        : IQueryHandlerWithResult<GetStaffJobApplicationQuery, StaffJobApplicationDetail>
    {
        public async Task<OperationResult<StaffJobApplicationDetail>> HandleAsync( GetStaffJobApplicationQuery query )
        {
            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            StaffJobApplicationDetail? detail = await applications.GetStaffAsync( query.Id, query.ActorId, isAdmin );

            return detail is null
                ? OperationResult<StaffJobApplicationDetail>.Failure( OperationError.NotFound )
                : OperationResult<StaffJobApplicationDetail>.Success( detail );
        }
    }
}