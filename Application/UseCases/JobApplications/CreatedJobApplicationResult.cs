namespace Application.UseCases.JobApplications
{
    public sealed record CreatedJobApplicationResult(
        Guid Id,
        Guid CandidateId,
        Guid VacancyId,
        Guid SourceId,
        Guid RecruiterEmployeeId,
        Guid MentorEmployeeId,
        Guid CurrentStageId
    );
}