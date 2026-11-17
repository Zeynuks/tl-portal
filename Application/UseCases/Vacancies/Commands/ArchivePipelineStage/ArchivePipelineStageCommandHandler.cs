using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ArchivePipelineStage
{
    internal sealed class ArchivePipelineStageCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<ArchivePipelineStageCommand>
    {
        public Task<OperationResult> HandleAsync( ArchivePipelineStageCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( !vacancy.Stages.Any( stage => stage.Id == command.StageId ) )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                bool hasActiveApplications = await vacancyRepository.HasActiveApplicationsAtStageAsync(
                    vacancy.Id,
                    command.StageId
                );
                if ( vacancy.ArchiveStage( command.StageId, hasActiveApplications, clock.GetUtcNow().UtcDateTime )
                    .IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}