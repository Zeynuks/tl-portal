using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.JobApplications.Commands.MoveJobApplication
{
    internal sealed class MoveJobApplicationCommandHandler(
        IJobApplicationRepository jobApplicationRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<MoveJobApplicationCommand>
    {
        public Task<OperationResult> HandleAsync( MoveJobApplicationCommand command )
        {
            if ( command.ExpectedSequence < 1 || command.StageId == Guid.Empty )
            {
                return Task.FromResult( OperationResult.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                JobApplication? application =
                    await jobApplicationRepository.GetForUpdateAsync( command.Id, command.ActorId, isAdmin );
                if ( application is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                PipelineStage? stage =
                    await jobApplicationRepository.GetStageAsync( application.VacancyId, command.StageId );
                if ( stage is null )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                Result transition = application.MoveTo(
                    stage,
                    command.ExpectedSequence,
                    command.ActorId,
                    clock.GetUtcNow().UtcDateTime,
                    command.Feedback
                );
                if ( transition.IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}