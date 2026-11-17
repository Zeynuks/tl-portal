using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter
{
    internal sealed class AssignVacancyRecruiterCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork
    ) : ICommandHandler<AssignVacancyRecruiterCommand>
    {
        public Task<OperationResult> HandleAsync( AssignVacancyRecruiterCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( !await vacancyRepository.IsActiveRecruiterAsync( command.EmployeeId ) ||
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