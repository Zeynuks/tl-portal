using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ArchiveVacancy
{
    internal sealed class ArchiveVacancyCommandHandler(
        IVacancyRepository vacancies,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<ArchiveVacancyCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ArchiveVacancyCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                bool hasActiveApplications = await vacancies.HasActiveApplicationsAsync( vacancy.Id );
                if ( vacancy.Archive( hasActiveApplications, clock.GetUtcNow().UtcDateTime ).IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}