using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.JobApplications.Queries.GetVacancyKanban
{
    internal sealed class GetVacancyKanbanQueryHandler(
        IJobApplicationReadRepository applications,
        IUserRepository users
    ) : IQueryHandlerWithResult<GetVacancyKanbanQuery, IReadOnlyList<KanbanColumnResult>>
    {
        public async Task<OperationResult<IReadOnlyList<KanbanColumnResult>>> HandleAsync( GetVacancyKanbanQuery query )
        {
            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<KanbanColumnResult>? columns = await applications.GetKanbanAsync(
                query.VacancyId,
                query.ActorId,
                isAdmin
            );

            return columns is null
                ? OperationResult<IReadOnlyList<KanbanColumnResult>>.Failure( OperationError.NotFound )
                : OperationResult<IReadOnlyList<KanbanColumnResult>>.Success( columns );
        }
    }
}