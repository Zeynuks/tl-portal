using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Common;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ChangeVacancyStatus
{
    internal sealed class ChangeVacancyStatusCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandler<ChangeVacancyStatusCommand>
    {
        public Task<OperationResult> HandleAsync( ChangeVacancyStatusCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( command.Status is not (VacancyStatus.Open or VacancyStatus.Paused or VacancyStatus.Closed) )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                if ( vacancy.Status == command.Status )
                {
                    return OperationResult.Success;
                }

                Result change = command.Status switch
                {
                    VacancyStatus.Open => vacancy.Open(),
                    VacancyStatus.Paused => vacancy.Pause(),
                    VacancyStatus.Closed => vacancy.Close(),
                    _ => throw new ArgumentOutOfRangeException( nameof( command ) )
                };
                if ( change.IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}