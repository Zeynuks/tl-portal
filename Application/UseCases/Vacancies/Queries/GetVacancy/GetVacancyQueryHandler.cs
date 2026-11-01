using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Vacancies.Queries.GetVacancy
{
    internal sealed class GetVacancyQueryHandler( IVacancyReadRepository vacancies, IUserRepository users )
        : IQueryHandlerWithResult<GetVacancyQuery, VacancyResult>
    {
        public async Task<OperationResult<VacancyResult>> HandleAsync( GetVacancyQuery query )
        {
            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            VacancyResult? vacancy = await vacancies.GetByIdAsync( query.Id, query.ActorId, isAdmin );

            return vacancy is null
                ? OperationResult<VacancyResult>.Failure( OperationError.NotFound )
                : OperationResult<VacancyResult>.Success( vacancy );
        }
    }
}