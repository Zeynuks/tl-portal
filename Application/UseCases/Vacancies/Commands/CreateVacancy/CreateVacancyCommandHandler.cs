using Application.CQRSInterfaces;
using Application.UseCases.Departments;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.CreateVacancy
{
    internal sealed class CreateVacancyCommandHandler(
        IVacancyRepository vacancies,
        IDepartmentRepository departments,
        IUserRepository users,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<CreateVacancyCommand, VacancyResult>
    {
        public Task<OperationResult<VacancyResult>> HandleAsync( CreateVacancyCommand command )
        {
            VacancyDetails details = command.Details;
            if ( !details.TryGetValues( out SalaryRange? salary, out WorkMode workMode ) )
            {
                return Task.FromResult( OperationResult<VacancyResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Guid? recruiterId = isAdmin ? null : await vacancies.GetRecruiterEmployeeIdAsync( command.ActorId );
                if ( !isAdmin && recruiterId is null )
                {
                    return OperationResult<VacancyResult>.Failure( OperationError.Forbidden );
                }

                if ( !await departments.CanManageDepartmentAsync( details.HiringManagerEmployeeId,
                        details.DepartmentId ) )
                {
                    return OperationResult<VacancyResult>.Failure( OperationError.Invalid );
                }

                Vacancy vacancy = Vacancy.Create(
                    details.DepartmentId,
                    details.HiringManagerEmployeeId,
                    details.Title,
                    details.Description,
                    details.Requirements,
                    salary,
                    workMode
                );
                if ( recruiterId is { } employeeId )
                {
                    vacancy.AssignRecruiter( employeeId );
                }

                vacancies.Add( vacancy );
                await unitOfWork.CommitAsync();

                return OperationResult<VacancyResult>.Success( VacancyResult.From( vacancy ) );
            } );
        }
    }
}