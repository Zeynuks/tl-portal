using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Vacancies.Queries.GetVacancy
{
    internal sealed class GetVacancyQueryHandler(
        IVacancyReadRepository vacancyReadRepository,
        IUserRepository userRepository
    )
        : IQueryHandlerWithResult<GetVacancyQuery, VacancyResult>
    {
        public async Task<OperationResult<VacancyResult>> HandleAsync( GetVacancyQuery query )
        {
            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            VacancyResult? vacancy = await vacancyReadRepository.GetByIdAsync( query.Id, query.ActorId, isAdmin );

            return vacancy is null
                ? OperationResult<VacancyResult>.Failure( OperationError.NotFound )
                : OperationResult<VacancyResult>.Success( vacancy );
        }
    }
}