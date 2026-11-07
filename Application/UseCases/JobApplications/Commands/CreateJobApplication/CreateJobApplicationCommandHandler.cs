using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Application.UseCases.Chats;
using Application.UseCases.Employees;
using Application.UseCases.Identity;
using Application.UseCases.Vacancies;
using Domain.Common;
using Domain.Communication;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.JobApplications.Commands.CreateJobApplication
{
    internal sealed class CreateJobApplicationCommandHandler(
        IJobApplicationRepository applications,
        IApplicationSourceRepository sources,
        ICandidateRepository candidates,
        IVacancyRepository vacancies,
        IEmployeeRepository employees,
        IUserRepository users,
        IChatThreadRepository chats,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<CreateJobApplicationCommand, CreatedJobApplicationResult>
    {
        public Task<OperationResult<CreatedJobApplicationResult>> HandleAsync( CreateJobApplicationCommand command )
        {
            if ( !EmailAddress.TryCreate( command.CandidateEmail, out EmailAddress? email ) )
            {
                return Task.FromResult(
                    OperationResult<CreatedJobApplicationResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                bool isAdmin = await users.HasRoleAsync( command.ActorId, RoleName.Admin );
                Vacancy? vacancy = await vacancies.GetByIdAsync( command.VacancyId, command.ActorId, isAdmin );
                if ( vacancy is null )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.NotFound );
                }

                User? account = await users.GetByEmailAsync( email );
                Candidate? candidate = account is null ? null : await candidates.GetByAccountIdAsync( account.Id );
                if ( account is null || candidate is null )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.NotFound );
                }

                if ( account.Status == UserStatus.Blocked ||
                     await applications.ExistsAsync( candidate.Id, vacancy.Id ) )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.Conflict );
                }

                if ( !await sources.ExistsAsync( command.SourceId ) )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.Invalid );
                }

                Guid? recruiter =
                    await employees.FindActiveAccountIdAsync( command.RecruiterEmployeeId, RoleName.Recruiter );
                Guid? mentor = await employees.FindActiveAccountIdAsync( command.MentorEmployeeId, RoleName.Mentor );
                if ( recruiter is not { } recruiterId || mentor is not { } mentorId )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.Invalid );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                Result<JobApplication> created = JobApplication.Create(
                    candidate.Id,
                    vacancy,
                    command.SourceId,
                    command.RecruiterEmployeeId,
                    command.MentorEmployeeId,
                    command.ActorId,
                    now
                );
                if ( created.IsFailure )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.Conflict );
                }

                JobApplication application = created.Value();
                Result<ChatThread> chat = ChatThread.Create( application.Id, account.Id, recruiterId, mentorId, now );
                if ( chat.IsFailure )
                {
                    return OperationResult<CreatedJobApplicationResult>.Failure( OperationError.Invalid );
                }

                applications.Add( application );
                chats.Add( chat.Value() );
                await unitOfWork.CommitAsync();

                return OperationResult<CreatedJobApplicationResult>.Success(
                    new CreatedJobApplicationResult(
                        application.Id,
                        application.CandidateId,
                        application.VacancyId,
                        application.SourceId,
                        application.RecruiterEmployeeId,
                        application.MentorEmployeeId,
                        application.StageHistory.Single().ToStageId
                    )
                );
            } );
        }
    }
}