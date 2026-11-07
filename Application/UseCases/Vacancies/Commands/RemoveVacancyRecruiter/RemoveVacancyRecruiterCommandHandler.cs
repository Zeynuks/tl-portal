using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.RemoveVacancyRecruiter
{
    internal sealed class RemoveVacancyRecruiterCommandHandler(
        IVacancyRepository vacancies,
        IUserRepository users,
        IUnitOfWork unitOfWork
    ) : ICommandHandler<RemoveVacancyRecruiterCommand>
    {
        public Task<OperationResult> HandleAsync( RemoveVacancyRecruiterCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                bool hasActiveApplications = await vacancies.HasActiveApplicationsForRecruiterAsync(
                    vacancy.Id,
                    command.EmployeeId
                );
                if ( vacancy.RemoveRecruiter( command.EmployeeId, hasActiveApplications ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}