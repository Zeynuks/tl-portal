using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.ArchivePipelineStage
{
    internal sealed class ArchivePipelineStageCommandHandler(
        IVacancyRepository vacancies,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandlerWithResult<ArchivePipelineStageCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( ArchivePipelineStageCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( !vacancy.Stages.Any( stage => stage.Id == command.StageId ) )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                bool hasActiveApplications = await vacancies.HasActiveApplicationsAtStageAsync(
                    vacancy.Id,
                    command.StageId
                );
                if ( vacancy.ArchiveStage( command.StageId, hasActiveApplications, clock.GetUtcNow().UtcDateTime )
                    .IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}