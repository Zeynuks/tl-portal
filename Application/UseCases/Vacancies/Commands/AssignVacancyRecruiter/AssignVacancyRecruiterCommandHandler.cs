using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter
{
    internal sealed class AssignVacancyRecruiterCommandHandler(
        IVacancyRepository vacancies,
        IUserRepository users,
        IUnitOfWork unitOfWork
    ) : ICommandHandlerWithResult<AssignVacancyRecruiterCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( AssignVacancyRecruiterCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( !await vacancies.IsActiveRecruiterAsync( command.EmployeeId ) ||
                     vacancy.AssignRecruiter( command.EmployeeId ).IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}