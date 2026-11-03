using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Common;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ChangeVacancyStatus
{
    internal sealed class ChangeVacancyStatusCommandHandler(
        IVacancyRepository vacancies,
        IUserRepository users,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<ChangeVacancyStatusCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ChangeVacancyStatusCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( command.Status is not (VacancyStatus.Open or VacancyStatus.Paused or VacancyStatus.Closed) )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                if ( vacancy.Status == command.Status )
                {
                    return OperationResult<bool>.Success( true );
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
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}