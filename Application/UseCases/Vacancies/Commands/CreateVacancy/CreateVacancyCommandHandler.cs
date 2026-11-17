using Application.CQRSInterfaces;
using Application.UseCases.Departments;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.CreateVacancy
{
    internal sealed class CreateVacancyCommandHandler(
        IVacancyRepository vacancyRepository,
        IDepartmentRepository departmentRepository,
        IUserRepository userRepository,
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
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Guid? recruiterId =
                    isAdmin ? null : await vacancyRepository.GetRecruiterEmployeeIdAsync( command.ActorId );
                if ( !isAdmin && recruiterId is null )
                {
                    return OperationResult<VacancyResult>.Failure( OperationError.Forbidden );
                }

                if ( !await departmentRepository.CanManageDepartmentAsync(
                         details.HiringManagerEmployeeId,
                         details.DepartmentId
                     ) )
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

                vacancyRepository.Add( vacancy );
                await unitOfWork.CommitAsync();

                return OperationResult<VacancyResult>.Success( VacancyResult.From( vacancy ) );
            } );
        }
    }
}