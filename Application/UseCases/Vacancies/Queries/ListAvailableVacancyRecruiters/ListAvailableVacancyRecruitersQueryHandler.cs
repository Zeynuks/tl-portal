using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Vacancies.Queries.ListAvailableVacancyRecruiters
{
    internal sealed class ListAvailableVacancyRecruitersQueryHandler(
        IVacancyReadRepository vacancies,
        IUserRepository users
    ) : IQueryHandlerWithResult<ListAvailableVacancyRecruitersQuery, IReadOnlyList<VacancyRecruiterResult>>
    {
        public async Task<OperationResult<IReadOnlyList<VacancyRecruiterResult>>> HandleAsync(
            ListAvailableVacancyRecruitersQuery query
        )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<VacancyRecruiterResult>>.Failure( OperationError.Invalid );
            }

            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<VacancyRecruiterResult>? recruiters = await vacancies.ListAvailableRecruitersAsync(
                query.VacancyId,
                query.ActorId,
                isAdmin,
                query.Offset,
                query.Limit
            );

            return recruiters is null
                ? OperationResult<IReadOnlyList<VacancyRecruiterResult>>.Failure( OperationError.NotFound )
                : OperationResult<IReadOnlyList<VacancyRecruiterResult>>.Success( recruiters );
        }
    }
}