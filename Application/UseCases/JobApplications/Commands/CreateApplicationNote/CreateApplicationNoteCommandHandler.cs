using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.JobApplications.Commands.CreateApplicationNote
{
    internal sealed class CreateApplicationNoteCommandHandler(
        IJobApplicationRepository jobApplicationRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<CreateApplicationNoteCommand, ApplicationNoteResult>
    {
        public Task<OperationResult<ApplicationNoteResult>> HandleAsync( CreateApplicationNoteCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await userRepository.HasRoleAsync( command.ActorId, RoleName.Admin );
                JobApplication? application = await jobApplicationRepository.GetForUpdateAsync(
                    command.ApplicationId,
                    command.ActorId,
                    isAdmin
                );
                if ( application is null )
                {
                    return OperationResult<ApplicationNoteResult>.Failure( OperationError.NotFound );
                }

                Result<ApplicationNote> result = ApplicationNote.Write(
                    application.Id,
                    command.ActorId,
                    command.Body,
                    clock.GetUtcNow().UtcDateTime
                );
                if ( result.IsFailure )
                {
                    return OperationResult<ApplicationNoteResult>.Failure( OperationError.Invalid );
                }

                ApplicationNote note = result.Value();
                jobApplicationRepository.AddNote( note );
                await unitOfWork.CommitAsync();

                return OperationResult<ApplicationNoteResult>.Success(
                    new ApplicationNoteResult( note.Id, note.AuthorAccountId, note.Body, note.CreatedAt )
                );
            } );
        }
    }
}