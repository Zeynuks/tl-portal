using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Queries.ListVacancies
{
    internal sealed class ListVacanciesQueryHandler( IVacancyReadRepository vacancies, IUserRepository users )
        : IQueryHandlerWithResult<ListVacanciesQuery, IReadOnlyList<VacancyResult>>
    {
        public async Task<OperationResult<IReadOnlyList<VacancyResult>>> HandleAsync( ListVacanciesQuery query )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 ||
                 ( query.Status is { } status && !Enum.IsDefined( status ) ) )
            {
                return OperationResult<IReadOnlyList<VacancyResult>>.Failure( OperationError.Invalid );
            }

            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<VacancyResult> results = await vacancies.ListAsync( query, isAdmin );

            return OperationResult<IReadOnlyList<VacancyResult>>.Success( results );
        }
    }
}