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
    ) : ICommandHandler<AssignVacancyRecruiterCommand>
    {
        public Task<OperationResult> HandleAsync( AssignVacancyRecruiterCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( !await vacancies.IsActiveRecruiterAsync( command.EmployeeId ) ||
                     vacancy.AssignRecruiter( command.EmployeeId ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}