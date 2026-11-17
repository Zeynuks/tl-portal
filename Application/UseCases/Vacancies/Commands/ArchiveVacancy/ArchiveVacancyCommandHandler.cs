using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ArchiveVacancy
{
    internal sealed class ArchiveVacancyCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandler<ArchiveVacancyCommand>
    {
        public Task<OperationResult> HandleAsync( ArchiveVacancyCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                bool hasActiveApplications = await vacancyRepository.HasActiveApplicationsAsync( vacancy.Id );
                if ( vacancy.Archive( hasActiveApplications, clock.GetUtcNow().UtcDateTime ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}