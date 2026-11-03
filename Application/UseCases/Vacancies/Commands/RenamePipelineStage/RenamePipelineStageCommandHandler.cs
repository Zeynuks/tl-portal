using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.RenamePipelineStage
{
    internal sealed class RenamePipelineStageCommandHandler(
        IVacancyRepository vacancies,
        IUserRepository users,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<RenamePipelineStageCommand, bool>
    {
        public Task<OperationResult<bool>> HandleAsync( RenamePipelineStageCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( string.IsNullOrWhiteSpace( command.Name ) )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                if ( !vacancy.Stages.Any( stage => stage.Id == command.StageId ) )
                {
                    return OperationResult<bool>.Failure( OperationError.NotFound );
                }

                if ( vacancy.RenameStage( command.StageId, command.Name ).IsFailure )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }
    }
}