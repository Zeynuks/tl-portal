using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Common;
using Domain.Recruitment;

namespace Application.UseCases.Vacancies.Commands.AddPipelineStage
{
    internal sealed class AddPipelineStageCommandHandler(
        IVacancyRepository vacancyRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandlerWithResult<AddPipelineStageCommand, PipelineStageResult>
    {
        public Task<OperationResult<PipelineStageResult>> HandleAsync( AddPipelineStageCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancyRepository.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<PipelineStageResult>.Failure( OperationError.NotFound );
                }

                if ( string.IsNullOrWhiteSpace( command.Name ) || command.Position <= 0 )
                {
                    return OperationResult<PipelineStageResult>.Failure( OperationError.Invalid );
                }

                Result<PipelineStage> created = vacancy.AddStage( command.Name, command.Position );
                if ( created.IsFailure )
                {
                    return OperationResult<PipelineStageResult>.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult<PipelineStageResult>.Success( PipelineStageResult.From( created.Value() ) );
            } );
        }
    }
}