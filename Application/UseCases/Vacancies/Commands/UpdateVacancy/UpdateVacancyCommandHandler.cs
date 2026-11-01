using Application.CQRSInterfaces;
using Application.UseCases.Departments;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.UpdateVacancy
{
    internal sealed class UpdateVacancyCommandHandler(
        IVacancyRepository vacancies,
        IDepartmentRepository departments,
        IUserRepository users,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<UpdateVacancyCommand, VacancyResult>
    {
        public Task<OperationResult<VacancyResult>> HandleAsync( UpdateVacancyCommand command )
        {
            VacancyDetails details = command.Details;
            if ( !details.TryGetValues( out SalaryRange? salary, out WorkMode workMode ) )
            {
                return Task.FromResult( OperationResult<VacancyResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.Id, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<VacancyResult>.Failure( OperationError.NotFound );
                }

                if ( !await departments.CanManageDepartmentAsync( details.HiringManagerEmployeeId,
                        details.DepartmentId ) )
                {
                    return OperationResult<VacancyResult>.Failure( OperationError.Invalid );
                }

                vacancy.UpdateDetails(
                    details.DepartmentId,
                    details.HiringManagerEmployeeId,
                    details.Title,
                    details.Description,
                    details.Requirements,
                    salary,
                    workMode
                );
                await unitOfWork.CommitAsync();

                return OperationResult<VacancyResult>.Success( VacancyResult.From( vacancy ) );
            } );
        }
    }
}