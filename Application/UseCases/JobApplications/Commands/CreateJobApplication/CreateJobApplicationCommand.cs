namespace Application.UseCases.JobApplications.Commands.CreateJobApplication
{
    public sealed record CreateJobApplicationCommand(
        Guid ActorId,
        string CandidateEmail,
        Guid VacancyId,
        Guid SourceId,
        Guid RecruiterEmployeeId,
        Guid MentorEmployeeId
    );
}