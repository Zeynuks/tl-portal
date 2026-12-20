using Application.CQRSInterfaces;
using Application.Interfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.JobApplications.Commands.AddStageFeedback
{
    internal sealed class AddStageFeedbackCommandHandler(
        IJobApplicationRepository jobApplicationRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork
    )
        : ICommandHandler<AddStageFeedbackCommand>
    {
        public Task<OperationResult> HandleAsync( AddStageFeedbackCommand command )
        {
            if ( command.Sequence < 2 || string.IsNullOrWhiteSpace( command.Feedback ) )
            {
                return Task.FromResult( OperationResult.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                JobApplication? application = await jobApplicationRepository.GetForUpdateAsync(
                    command.Id,
                    command.ActorId,
                    isAdmin
                );
                if ( application is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                if ( application.AddStageFeedback( command.Sequence, command.ActorId, command.Feedback ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}