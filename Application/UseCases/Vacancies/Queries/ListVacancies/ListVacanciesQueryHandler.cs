using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Queries.ListVacancies
{
    internal sealed class ListVacanciesQueryHandler(
        IVacancyReadRepository vacancyReadRepository,
        IUserRepository userRepository
    )
        : IQueryHandlerWithResult<ListVacanciesQuery, IReadOnlyList<VacancyResult>>
    {
        public async Task<OperationResult<IReadOnlyList<VacancyResult>>> HandleAsync( ListVacanciesQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 ||
                 ( query.Status is { } status && !Enum.IsDefined( status ) ) )
            {
                return OperationResult<IReadOnlyList<VacancyResult>>.Failure( OperationError.Invalid );
            }

            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<VacancyResult> results = await vacancyReadRepository.ListAsync( query, isAdmin );

            return OperationResult<IReadOnlyList<VacancyResult>>.Success( results );
        }
    }
}