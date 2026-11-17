using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.MovePipelineStage
{
    internal sealed class MovePipelineStageCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandler<MovePipelineStageCommand>
    {
        public Task<OperationResult> HandleAsync( MovePipelineStageCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( command.Position <= 0 )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                PipelineStage? stage = vacancy.Stages.SingleOrDefault( item => item.Id == command.StageId );
                if ( stage is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                PipelineStage? displaced = vacancy.Stages.SingleOrDefault( item =>
                    item.Id != stage.Id && item.Position == command.Position
                );
                if ( stage.ArchivedAt is not null || displaced?.ArchivedAt is not null )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                int originalPosition = stage.Position;
                if ( displaced is not null )
                {
                    HashSet<int> occupied = vacancy.Stages.Select( item => item.Position ).ToHashSet();
                    int sparePosition = Enumerable.Range( 1, occupied.Count + 1 )
                        .First( position => !occupied.Contains( position ) );
                    vacancy.MoveStage( displaced.Id, sparePosition );
                    await unitOfWork.CommitAsync();
                }

                vacancy.MoveStage( stage.Id, command.Position );
                await unitOfWork.CommitAsync();

                if ( displaced is not null )
                {
                    vacancy.MoveStage( displaced.Id, originalPosition );
                    await unitOfWork.CommitAsync();
                }

                return OperationResult.Success;
            } );
        }
    }
}