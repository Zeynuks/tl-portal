using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.RenamePipelineStage
{
    internal sealed class RenamePipelineStageCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandler<RenamePipelineStageCommand>
    {
        public Task<OperationResult> HandleAsync( RenamePipelineStageCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( string.IsNullOrWhiteSpace( command.Name ) )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                if ( !vacancy.Stages.Any( stage => stage.Id == command.StageId ) )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( vacancy.RenameStage( command.StageId, command.Name ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}