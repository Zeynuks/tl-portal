using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.JobApplications.Commands.DecideJobApplication
{
    internal sealed class DecideJobApplicationCommandHandler(
        IJobApplicationRepository jobApplicationRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
        : ICommandHandler<DecideJobApplicationCommand>
    {
        public Task<OperationResult> HandleAsync( DecideJobApplicationCommand command )
        {
            if ( !Enum.TryParse( command.Outcome, ignoreCase: true, out ApplicationOutcome outcome ) ||
                 !string.Equals( command.Outcome, outcome.ToString(), StringComparison.OrdinalIgnoreCase ) ||
                 ( outcome == ApplicationOutcome.Rejected ) != command.RejectionReasonId.HasValue )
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

                if ( command.RejectionReasonId is { } reasonId &&
                     !await jobApplicationRepository.RejectionReasonExistsAsync( reasonId ) )
                {
                    return OperationResult.Failure( OperationError.Invalid );
                }

                if ( application.Finalize( outcome, command.RejectionReasonId, command.ActorId,
                        clock.GetUtcNow().UtcDateTime ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.Conflict );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}